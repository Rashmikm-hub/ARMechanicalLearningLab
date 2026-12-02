using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BrakeLearningController : MonoBehaviour
{
    [Header("Model")]
    public Transform brakingModel;
    public string homeSceneName = "HomeScene";

    [Header("Animation")]
    public BrakeFluidFlowAnimation fluidAnimation;

    private Canvas canvas;
    private GameObject mainPanel, learnPanel, quizPanel;
    private Text titleText, bodyText, statusText;
    private Text[] answerLabels;
    private int lessonIndex, questionIndex, score;
    private bool answered;
    private Coroutine highlightRoutine;

    private readonly string[] lessonTitles = {
        "1. Brake Pedal & Master Cylinder",
        "2. Hydraulic Pressure",
        "3. Brake Lines",
        "4. Brake Caliper & Pads",
        "5. Brake Rotor"
    };
    private readonly string[] lessonBodies = {
        "When the driver presses the brake pedal, the pedal pushes a piston inside the master cylinder.",
        "The master cylinder pressurises the brake fluid. Because brake fluid is difficult to compress, pressure is transmitted through the hydraulic system.",
        "Pressurised brake fluid travels through the brake lines from the master cylinder towards the brake caliper.",
        "At the caliper, hydraulic pressure pushes the brake pads towards the rotating disc.",
        "The brake pads clamp both sides of the brake rotor. Friction slows the rotor and helps stop the wheel."
    };
    private readonly string[] questions = {
        "Which component creates hydraulic pressure?",
        "What carries pressurised brake fluid?",
        "Which component pushes the brake pads?",
        "What do brake pads clamp?",
        "What slows the wheel?"
    };
    private readonly string[,] answers = {
        {"Master cylinder", "Brake rotor", "Wheel hub"},
        {"Brake lines", "Air filter", "Radiator"},
        {"Brake caliper", "Fuel pump", "Alternator"},
        {"Brake rotor", "Fuel tank", "Battery"},
        {"Friction between pads and rotor", "Fuel flow", "Air pressure"}
    };
    private readonly int[] correct = {0,0,0,0,0};

    void Start()
    {
        if (!fluidAnimation)
            fluidAnimation = FindObjectOfType<BrakeFluidFlowAnimation>();

        ApplyBrakeModelColours();

        BuildUI();
        ShowMain();
    }
    void BuildUI()
    {
        GameObject c = new GameObject("BrakingCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = c.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = c.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        mainPanel = MakePanel("MainPanel", new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(0, -500), new Vector2(940,900));
        AddText(mainPanel.transform, "BRAKING SYSTEM", 48, new Vector2(0,190), new Vector2(820,90));
        AddButton(mainPanel.transform,"Start Learning",new Vector2(0,80),()=>ShowLesson(0));
        AddButton(mainPanel.transform,"Hydraulic Flow Demo",new Vector2(0,-20),RunDemo);
        AddButton(mainPanel.transform,"Start Quiz",new Vector2(0,-120),StartQuiz);
        AddButton(mainPanel.transform,"Home",new Vector2(0,-220),GoHome);

        learnPanel = MakePanel("LearningPanel", new Vector2(.5f,.5f),new Vector2(.5f,.5f), new Vector2(0, -500), new Vector2(940,900));
        titleText = AddText(learnPanel.transform,"",42,new Vector2(0,250),new Vector2(850,110));
        bodyText = AddText(learnPanel.transform,"",32,new Vector2(0,30),new Vector2(820,360));
        statusText = AddText(learnPanel.transform,"",25,new Vector2(0,-210),new Vector2(800,60));
        AddButton(learnPanel.transform,"Previous",new Vector2(-250,-300),()=>ShowLesson(lessonIndex-1),190,80);
        AddButton(learnPanel.transform,"Next",new Vector2(0,-300),()=>ShowLesson(lessonIndex+1),190,80);
        AddButton(learnPanel.transform,"Close",new Vector2(250,-300),ShowMain,190,80);

        quizPanel = MakePanel("QuizPanel",new Vector2(.5f,.5f),new Vector2(.5f,.5f), new Vector2(0, -500), new Vector2(940,900));
        AddText(quizPanel.transform,"BRAKING SYSTEM QUIZ",40,new Vector2(0,350),new Vector2(850,80));
        Text q = AddText(quizPanel.transform,"",34,new Vector2(0,210),new Vector2(830,160));
        Text feedback = AddText(quizPanel.transform,"",26,new Vector2(0,-230),new Vector2(820,80));
        for(int i=0;i<3;i++){
            int choice=i;
            AddButton(quizPanel.transform,"",new Vector2(0,80-i*125),()=>ChooseAnswer(choice),760,95).GetComponentInChildren<Text>().name="Answer"+i;
        }
        answerLabels = new Text[3];

        for (int i = 0; i < 3; i++)
        {
            int choice = i;

            Button btn = AddButton(
                quizPanel.transform,
                "",
                new Vector2(0, 80 - i * 125),
                () => ChooseAnswer(choice),
                760,
                95
            );

            answerLabels[i] = btn.GetComponentInChildren<Text>();
        }
        AddButton(quizPanel.transform,"Next Question",new Vector2(0,-330),()=>NextQuestion(),360,85);
        AddButton(quizPanel.transform,"Close",new Vector2(0,-425),ShowMain,240,75);
        quizQuestionText=q; quizFeedbackText=feedback;
        mainPanel.SetActive(false); learnPanel.SetActive(false); quizPanel.SetActive(false);
    }

    Text quizQuestionText, quizFeedbackText;
    GameObject MakePanel(string n,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size){
        GameObject p=new GameObject(n,typeof(RectTransform),typeof(Image));
        p.transform.SetParent(canvas.transform,false);
        RectTransform r=p.GetComponent<RectTransform>(); r.anchorMin=amin;r.anchorMax=amax;r.pivot=new Vector2(.5f,0.5f);r.anchoredPosition=pos;r.sizeDelta=size;
        p.GetComponent<Image>().color=new Color(.035f,.09f,.16f,.94f); return p;
    }
    Text AddText(Transform parent,string value,int size,Vector2 pos,Vector2 dims){
        GameObject g=new GameObject("Text",typeof(RectTransform),typeof(Text));g.transform.SetParent(parent,false);
        RectTransform r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=dims;
        Text t=g.GetComponent<Text>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=size;t.alignment=TextAnchor.MiddleCenter;t.color=Color.white;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;return t;
    }
    Button AddButton(Transform parent,string label,Vector2 pos,UnityEngine.Events.UnityAction action,int width=700,int height=90){
        GameObject g=new GameObject(label.Replace(" ","")+"Button",typeof(RectTransform),typeof(Image),typeof(Button));g.transform.SetParent(parent,false);
        RectTransform r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=new Vector2(width,height);
        Image im=g.GetComponent<Image>();im.color=new Color(.12f,.34f,.52f,1);
        Button b=g.GetComponent<Button>();b.onClick.AddListener(action);
        Text t=AddText(g.transform,label,30,Vector2.zero,new Vector2(width-20,height-10));return b;
    }
    void ShowMain(){mainPanel.SetActive(true);learnPanel.SetActive(false);quizPanel.SetActive(false);}
    void ShowLesson(int index){
        lessonIndex=Mathf.Clamp(index,0,lessonBodies.Length-1);mainPanel.SetActive(false);learnPanel.SetActive(true);quizPanel.SetActive(false);
        titleText.text=lessonTitles[lessonIndex];bodyText.text=lessonBodies[lessonIndex];statusText.text=$"Lesson {lessonIndex+1} of {lessonBodies.Length}";
    }
    void RunDemo(){if(fluidAnimation)fluidAnimation.PlayFlowDemo();ShowLesson(1);titleText.text="Hydraulic Brake Demonstration";bodyText.text="Watch the red brake-fluid markers travel from the master cylinder through the brake line to the caliper. The caliper then presses the pads against the rotor.";statusText.text="Tap Close to return to the main menu.";}
    void StartQuiz(){score=0;questionIndex=0;answered=false;mainPanel.SetActive(false);quizPanel.SetActive(true);UpdateQuestion();}
    void UpdateQuestion()
    {
        quizQuestionText.text =
            $"Question {questionIndex + 1}/5\n{questions[questionIndex]}";

        quizFeedbackText.text = "";

        for (int i = 0; i < 3; i++)
        {
            answerLabels[i].text = answers[questionIndex, i];
            answerLabels[i].transform.parent
                .GetComponent<Button>().interactable = true;
        }

        answered = false;
    }
    void ChooseAnswer(int choice){if(answered)return;answered=true;bool ok=choice==correct[questionIndex];if(ok)score++;quizFeedbackText.text=ok?"Correct!":"Not quite. Correct answer: "+answers[questionIndex,correct[questionIndex]];}
    void NextQuestion(){if(!answered){quizFeedbackText.text="Choose an answer first.";return;}if(questionIndex<4){questionIndex++;UpdateQuestion();}else{quizQuestionText.text="Quiz completed!";quizFeedbackText.text="Your score: "+score+"/5";}}
    void GoHome(){if(Application.CanStreamedLevelBeLoaded(homeSceneName))SceneManager.LoadScene(homeSceneName);else Debug.LogWarning("Add HomeScene to Build Profiles scene list.");}
    void ApplyBrakeModelColours()
    {
        if (brakingModel == null)
        {
            Debug.LogWarning("Braking Model is not assigned!");
            return;
        }

        foreach (Renderer rend in brakingModel.GetComponentsInChildren<Renderer>(true))
        {
            string partName = rend.gameObject.name.ToLower();

            Color partColor = new Color(0.35f, 0.35f, 0.35f);
            float metallic = 0.7f;
            float smoothness = 0.65f;

            if (partName.Contains("rotor") || partName.Contains("disc"))
            {
                partColor = new Color(0.55f, 0.58f, 0.62f);
                metallic = 0.9f;
            }
            else if (partName.Contains("caliper"))
            {
                partColor = new Color(0.8f, 0.12f, 0.08f);
                metallic = 0.6f;
            }
            else if (partName.Contains("pad"))
            {
                partColor = new Color(0.12f, 0.12f, 0.12f);
                metallic = 0.1f;
            }
            else if (partName.Contains("pipe") || partName.Contains("line"))
            {
                partColor = new Color(0.65f, 0.68f, 0.72f);
                metallic = 0.85f;
            }
            else if (partName.Contains("master"))
            {
                partColor = new Color(0.65f, 0.68f, 0.72f);
                metallic = 0.8f;
            }
            else if (partName.Contains("bolt"))
            {
                partColor = new Color(0.3f, 0.32f, 0.35f);
                metallic = 0.9f;
            }

            Material[] materials = rend.materials;

            foreach (Material mat in materials)
            {
                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", partColor);

                if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", partColor);

                if (mat.HasProperty("_Metallic"))
                    mat.SetFloat("_Metallic", metallic);

                if (mat.HasProperty("_Smoothness"))
                    mat.SetFloat("_Smoothness", smoothness);
            }

            rend.materials = materials;
        }

        Debug.Log("Braking system colours applied!");
    }
}
