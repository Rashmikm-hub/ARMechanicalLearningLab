using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FuelSceneController : MonoBehaviour
{
    public GameObject fuelModel;
    public Camera arCamera;
    public string homeSceneName = "HomeScene";

    [Header("Model Settings")]
    public float modelDistance = 1.8f;
    public float modelHeight = 0.45f;
    public float modelScaleMultiplier = 0.7f;

    private Canvas canvas;
    private GameObject mainPanel, learningPanel, quizPanel;

    private Text learningText, questionText, feedbackText, scoreText;
    private Button[] answerButtons = new Button[3];

    private int learningIndex, questionIndex, score, selectedAnswer = -1;

    private readonly string[] lessons =
    {
        "FUEL SYSTEM\n\nThe fuel system stores and supplies fuel to the engine in the correct quantity and pressure.",
        "FUEL TANK\n\nThe fuel tank stores fuel safely before it is delivered to the engine.",
        "FUEL PUMP\n\nThe fuel pump moves fuel from the tank towards the engine.",
        "FUEL FILTER AND FUEL LINES\n\nThe filter removes dirt and contaminants. Fuel lines carry fuel between system components.",
        "FUEL INJECTOR\n\nThe injector delivers a controlled spray of fuel into the engine."
    };

    private readonly string[] questions =
    {
        "What is the main purpose of the fuel tank?",
        "Which component moves fuel from the tank?",
        "What is the purpose of a fuel filter?"
    };

    private readonly string[,] answers =
    {
        { "Store fuel", "Cool the engine", "Stop the wheels" },
        { "Radiator", "Fuel pump", "Brake caliper" },
        { "Remove contaminants", "Increase tyre pressure", "Charge the battery" }
    };

    private readonly int[] correct = { 0, 1, 0 };

    private Color normalButtonColor = new Color(0.12f, 0.25f, 0.48f, 1f);
    private Color selectedButtonColor = new Color(0.15f, 0.48f, 0.85f, 1f);

    void Start()
    {
        if (arCamera == null)
            arCamera = Camera.main;

        PlaceModelInFrontOfCamera();
        BuildUI();
        ShowMain();
    }

    // MODEL POSITION AND SCALE

    void PlaceModelInFrontOfCamera()
    {
        if (fuelModel == null || arCamera == null)
        {
            Debug.LogWarning("Fuel model or AR Camera is not assigned.");
            return;
        }

        fuelModel.transform.position =
            arCamera.transform.position +
            arCamera.transform.forward * modelDistance +
            arCamera.transform.up * modelHeight;

        fuelModel.transform.localScale *= modelScaleMultiplier;
    }

    // CREATE UI

    void BuildUI()
    {
        GameObject canvasObject = new GameObject(
            "FuelCanvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        // MAIN PANEL - BOTTOM

        mainPanel = CreatePanel(
            "MainPanel",
            canvas.transform,
            new Vector2(0.5f, 0f),
            new Vector2(0.9f, 0.34f),
            new Vector2(0.5f, 0f)
        );

        mainPanel.GetComponent<RectTransform>().anchoredPosition =
            new Vector2(0, 200);

        CreateText(
            "Title",
            mainPanel.transform,
            "FUEL SYSTEM",
            52,
            new Vector2(0.5f, 0.83f),
            new Vector2(0.9f, 0.16f)
        );

        CreateButton(
            "Start Learning",
            mainPanel.transform,
            new Vector2(0.5f, 0.60f),
            () =>
            {
                learningIndex = 0;
                ShowLearning();
            },
            760, 125
        );

        CreateButton(
            "Start Quiz",
            mainPanel.transform,
            new Vector2(0.5f, 0.36f),
            () =>
            {
                questionIndex = 0;
                score = 0;
                ShowQuiz();
            },
            760, 125
        );

        CreateButton(
            "Home",
            mainPanel.transform,
            new Vector2(0.5f, 0.12f),
            () => SceneManager.LoadScene(homeSceneName),
            760, 115
        );

        // LEARNING PANEL

        learningPanel = CreatePanel(
            "LearningPanel",
            canvas.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.9f, 0.65f),
            new Vector2(0.5f, 0.5f)
        );

        learningText = CreateText(
            "LessonText",
            learningPanel.transform,
            "",
            38,
            new Vector2(0.5f, 0.58f),
            new Vector2(0.84f, 0.58f)
        );

        CreateButton(
            "Previous",
            learningPanel.transform,
            new Vector2(0.22f, 0.16f),
            () =>
            {
                learningIndex = Mathf.Max(0, learningIndex - 1);
                UpdateLesson();
            },
            260
        );

        CreateButton(
            "Next",
            learningPanel.transform,
            new Vector2(0.78f, 0.16f),
            () =>
            {
                learningIndex = Mathf.Min(lessons.Length - 1, learningIndex + 1);
                UpdateLesson();
            },
            260
        );

        CreateButton(
            "Close",
            learningPanel.transform,
            new Vector2(0.5f, 0.06f),
            ShowMain,
            260
        );

        // QUIZ PANEL

        quizPanel = CreatePanel(
            "QuizPanel",
            canvas.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.9f, 0.68f),
            new Vector2(0.5f, 0.5f)
        );

        questionText = CreateText(
            "QuestionText",
            quizPanel.transform,
            "",
            38,
            new Vector2(0.5f, 0.78f),
            new Vector2(0.84f, 0.22f)
        );

        for (int i = 0; i < 3; i++)
        {
            int answerIndex = i;

            answerButtons[i] = CreateButton(
                "Answer" + (i + 1),
                quizPanel.transform,
                new Vector2(0.5f, 0.55f - i * 0.13f),
                () => SelectAnswer(answerIndex),
                760, 105
            );
        }

        feedbackText = CreateText(
            "Feedback",
            quizPanel.transform,
            "",
            30,
            new Vector2(0.5f, 0.13f),
            new Vector2(0.85f, 0.1f)
        );

        scoreText = CreateText(
            "Score",
            quizPanel.transform,
            "",
            28,
            new Vector2(0.5f, 0.22f),
            new Vector2(0.85f, 0.08f)
        );

        CreateButton(
            "Submit",
            quizPanel.transform,
            new Vector2(0.28f, 0.045f),
            SubmitAnswer,
            260, 85
        );

        CreateButton(
            "Next Question",
            quizPanel.transform,
            new Vector2(0.72f, 0.045f),
            NextQuestion,
            300, 85
        );

        CreateButton(
            "Close Quiz",
            quizPanel.transform,
            new Vector2(0.5f, -0.045f),
            ShowMain,
            260, 75
        );
    }

    // PANEL CREATION

    GameObject CreatePanel(
        string name,
        Transform parent,
        Vector2 anchor,
        Vector2 size,
        Vector2 pivot)
    {
        GameObject go = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Image)
        );

        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();

        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;

        rt.sizeDelta = new Vector2(
            1080 * size.x,
            1920 * size.y
        );

        rt.anchoredPosition = Vector2.zero;

        // Dark navy with transparency
        go.GetComponent<Image>().color =
            new Color(0.04f, 0.09f, 0.20f, 0.88f);

        return go;
    }

    // TEXT CREATION

    Text CreateText(
        string name,
        Transform parent,
        string value,
        int fontSize,
        Vector2 anchor,
        Vector2 size)
    {
        GameObject go = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Text),
            typeof(Outline)
        );

        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();

        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);

        rt.sizeDelta = new Vector2(
            1080 * size.x,
            1920 * size.y
        );

        rt.anchoredPosition = Vector2.zero;

        Text t = go.GetComponent<Text>();

        t.text = value;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = fontSize;
        t.fontStyle = FontStyle.Bold;
        t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.resizeTextForBestFit = true;
        t.resizeTextMinSize = 22;
        t.resizeTextMaxSize = fontSize;

        Outline outline = go.GetComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.9f);
        outline.effectDistance = new Vector2(2, -2);

        return t;
    }

    // BUTTON CREATION

    Button CreateButton(
        string label,
        Transform parent,
        Vector2 anchor,
        UnityEngine.Events.UnityAction action,
        float width = 650,
        float height = 115)
    {
        GameObject go = new GameObject(
            label.Replace(" ", "") + "Button",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();

        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
        rt.anchoredPosition = Vector2.zero;

        Image img = go.GetComponent<Image>();
        img.color = normalButtonColor;

        Button b = go.GetComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(action);

        Text txt = CreateText(
            "Label",
            go.transform,
            label,
            32,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.95f, 0.9f)
        );

        txt.raycastTarget = false;

        return b;
    }

    // MAIN AND LEARNING

    void ShowMain()
    {
        mainPanel.SetActive(true);
        learningPanel.SetActive(false);
        quizPanel.SetActive(false);
    }

    void ShowLearning()
    {
        mainPanel.SetActive(false);
        learningPanel.SetActive(true);
        quizPanel.SetActive(false);

        UpdateLesson();
    }

    void UpdateLesson()
    {
        learningText.text =
            "LESSON " + (learningIndex + 1) +
            " / " + lessons.Length +
            "\n\n" + lessons[learningIndex];
    }

    // QUIZ

    void ShowQuiz()
    {
        mainPanel.SetActive(false);
        learningPanel.SetActive(false);
        quizPanel.SetActive(true);

        DisplayQuestion();
    }

    void DisplayQuestion()
    {
        selectedAnswer = -1;

        feedbackText.text = "";
        scoreText.text = "Score: " + score + " / " + questions.Length;

        if (questionIndex >= questions.Length)
        {
            questionText.text =
                "QUIZ COMPLETED!\nYour final score: " +
                score + " / " + questions.Length;

            foreach (Button b in answerButtons)
                b.gameObject.SetActive(false);

            return;
        }

        questionText.text =
            (questionIndex + 1) + ". " + questions[questionIndex];

        for (int i = 0; i < 3; i++)
        {
            answerButtons[i].gameObject.SetActive(true);
            answerButtons[i].GetComponentInChildren<Text>().text =
                answers[questionIndex, i];

            answerButtons[i].GetComponent<Image>().color =
                normalButtonColor;

            answerButtons[i].interactable = true;
        }
    }

    void SelectAnswer(int index)
    {
        selectedAnswer = index;

        for (int i = 0; i < 3; i++)
        {
            answerButtons[i].GetComponent<Image>().color =
                (i == index) ? selectedButtonColor : normalButtonColor;
        }

        feedbackText.text = "Selected. Press Submit.";
    }

    void SubmitAnswer()
    {
        if (questionIndex >= questions.Length || selectedAnswer < 0)
        {
            feedbackText.text = "Please select an answer.";
            return;
        }

        bool right = selectedAnswer == correct[questionIndex];

        if (right)
            score++;

        feedbackText.text = right
            ? "CORRECT! +1 MARK"
            : "INCORRECT. Correct answer: " +
              answers[questionIndex, correct[questionIndex]];

        scoreText.text =
            "Score: " + score + " / " + questions.Length;

        foreach (Button b in answerButtons)
            b.interactable = false;
    }

    void NextQuestion()
    {
        if (questionIndex >= questions.Length)
        {
            ShowMain();
            return;
        }

        questionIndex++;

        if (questionIndex >= questions.Length)
        {
            DisplayQuestion();

            feedbackText.text = "Quiz completed!";
            scoreText.text =
                "FINAL SCORE: " + score + " / " + questions.Length;
        }
        else
        {
            DisplayQuestion();
        }
    }
}
