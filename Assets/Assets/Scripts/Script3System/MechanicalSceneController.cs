using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public abstract class MechanicalSceneController : MonoBehaviour
{
    [Header("Model")]
    public Transform modelRoot;

    [Header("Navigation")]
    public string homeSceneName = "HomeScene";

    [Header("UI Settings")]
    public float panelHeight = 620f;
    public int titleFontSize = 45;
    public int bodyFontSize = 36;

    protected Canvas canvas;
    protected GameObject mainPanel;
    protected GameObject quizPanel;

    protected Text lessonTitle;
    protected Text lessonDescription;
    protected Text questionText;
    protected Text feedbackText;
    protected Text scoreText;

    protected Button[] answerButtons = new Button[3];

    protected int lessonIndex = 0;
    protected int questionIndex = 0;
    protected int score = 0;
    protected int selectedAnswer = -1;

    protected bool answered = false;
    protected bool demoRunning = false;

    protected Vector3 originalPosition;
    protected Quaternion originalRotation;

    protected abstract string SystemName { get; }
    protected abstract string[] LessonTitles { get; }
    protected abstract string[] LessonTexts { get; }
    protected abstract QuizQuestion[] Questions { get; }

    protected virtual void Start()
    {
        if (modelRoot != null)
        {
            originalPosition = modelRoot.localPosition;
            originalRotation = modelRoot.localRotation;
        }

        SetupBackground();
        CreateEventSystem();
        CreateUI();

        ShowLesson();
    }

    protected virtual void Update()
    {
        if (demoRunning && modelRoot != null)
        {
            AnimateSystem(Time.time);
        }
    }

    protected abstract void AnimateSystem(float time);

    protected void SetupBackground()
    {
        Camera cam = Camera.main;

        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
        }
    }
    protected void CreateEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventObject = new GameObject("EventSystem");
            eventObject.AddComponent<EventSystem>();
            eventObject.AddComponent<StandaloneInputModule>();
        }
    }

    protected void CreateUI()
    {
        GameObject canvasObject = new GameObject("MechanicalCanvas");

        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        CreateHeader();
        CreateMainPanel();
        CreateQuizPanel();
        CreateFloatingButton();
    }

    protected void CreateHeader()
    {
        Text header = CreateText(
            canvas.transform,
            SystemName,
            titleFontSize,
            TextAnchor.MiddleCenter,
            Color.white
        );

        RectTransform rect = header.rectTransform;

        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0.5f, 1);

        // Move title closer to the top
        rect.anchoredPosition = new Vector2(0, -8);

        rect.sizeDelta = new Vector2(0, 90);
    }

    protected void CreateMainPanel()
    {
        mainPanel = CreatePanel(
            "LearningPanel",
            new Color(0.04f, 0.08f, 0.17f, 0.98f)
        );

        SetBottomPanel(mainPanel, 750f);

        // Lesson title
        lessonTitle = CreateText(
            mainPanel.transform,
            "",
            38,
            TextAnchor.MiddleCenter,
            Color.white
        );

        SetRect(
            lessonTitle.rectTransform,
            new Vector2(0.05f, 0.82f),
            new Vector2(0.95f, 0.97f)
        );

        // Lesson description
        lessonDescription = CreateText(
            mainPanel.transform,
            "",
            29,
            TextAnchor.MiddleCenter,
            Color.white
        );

        SetRect(
            lessonDescription.rectTransform,
            new Vector2(0.06f, 0.55f),
            new Vector2(0.94f, 0.82f)
        );

        // Previous button
        CreateButton(
            mainPanel.transform,
            "PREVIOUS",
            new Vector2(0.05f, 0.35f),
            new Vector2(0.45f, 0.48f),
            PreviousLesson
        );

        // Next button
        CreateButton(
            mainPanel.transform,
            "NEXT",
            new Vector2(0.55f, 0.35f),
            new Vector2(0.95f, 0.48f),
            NextLesson
        );

        // Quiz button
        CreateButton(
            mainPanel.transform,
            "START QUIZ",
            new Vector2(0.05f, 0.19f),
            new Vector2(0.45f, 0.32f),
            OpenQuiz
        );

        // Home button
        CreateButton(
            mainPanel.transform,
            "HOME",
            new Vector2(0.55f, 0.19f),
            new Vector2(0.95f, 0.32f),
            GoHome
        );

        // Animation button
        CreateButton(
            mainPanel.transform,
            "DEMO ANIMATION",
            new Vector2(0.20f, 0.03f),
            new Vector2(0.80f, 0.16f),
            ToggleDemo
        );
    }

   
protected void CreateQuizPanel()
    {
        quizPanel = CreatePanel(
            "QuizPanel",
            new Color(0.04f, 0.08f, 0.17f, 0.98f)
        );

        SetBottomPanel(quizPanel, 750f);

        // Score
        scoreText = CreateText(
            quizPanel.transform,
            "",
            23,
            TextAnchor.MiddleCenter,
            Color.white
        );

        SetRect(scoreText.rectTransform,
            new Vector2(0.05f, 0.92f),
            new Vector2(0.95f, 0.99f));

        // Question
        questionText = CreateText(
            quizPanel.transform,
            "",
            29,
            TextAnchor.MiddleCenter,
            Color.white
        );

        SetRect(questionText.rectTransform,
            new Vector2(0.05f, 0.76f),
            new Vector2(0.95f, 0.92f));

        // Feedback
        feedbackText = CreateText(
            quizPanel.transform,
            "",
            22,
            TextAnchor.MiddleCenter,
            Color.yellow
        );

        SetRect(feedbackText.rectTransform,
            new Vector2(0.05f, 0.68f),
            new Vector2(0.95f, 0.76f));

        // Three answer buttons
        for (int i = 0; i < 3; i++)
        {
            int answerNumber = i;

            float top = 0.64f - (i * 0.15f);
            float bottom = top - 0.12f;

            answerButtons[i] = CreateButton(
                quizPanel.transform,
                "Answer " + (i + 1),
                new Vector2(0.08f, bottom),
                new Vector2(0.92f, top),
                () => SelectAnswer(answerNumber)
            );
        }

        // Submit
        CreateButton(
            quizPanel.transform,
            "SUBMIT",
            new Vector2(0.04f, 0.025f),
            new Vector2(0.32f, 0.13f),
            SubmitAnswer
        );

        // Next Question
        CreateButton(
            quizPanel.transform,
            "NEXT",
            new Vector2(0.35f, 0.025f),
            new Vector2(0.65f, 0.13f),
            NextQuestion
        );

        // Menu
        CreateButton(
            quizPanel.transform,
            "MENU",
            new Vector2(0.68f, 0.025f),
            new Vector2(0.96f, 0.13f),
            ShowLearningPanel
        );

        quizPanel.SetActive(false);
    }

    protected void CreateFloatingButton()
    {
        Button button = CreateButton(
            canvas.transform,
            "PANEL ON/OFF",
            new Vector2(0.72f, 0.91f),
            new Vector2(0.98f, 0.97f),
            TogglePanel
        );
    }

    protected GameObject CreatePanel(string panelName, Color color)
    {
        GameObject panel = new GameObject(panelName);

        panel.transform.SetParent(canvas.transform, false);

        Image image = panel.AddComponent<Image>();
        image.color = color;

        return panel;
    }

    protected void SetBottomPanel(GameObject panel, float height)
    {
        RectTransform rect = panel.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.pivot = new Vector2(0.5f, 0);
        rect.anchoredPosition =new Vector2(0,100);
        rect.sizeDelta = new Vector2(0, height);
    }

    protected Text CreateText(
        Transform parent,
        string value,
        int size,
        TextAnchor alignment,
        Color color)
    {
        GameObject obj = new GameObject("Text");

        obj.transform.SetParent(parent, false);

        Text text = obj.AddComponent<Text>();

        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        return text;
    }

    protected Button CreateButton(
        Transform parent,
        string label,
        Vector2 min,
        Vector2 max,
        UnityEngine.Events.UnityAction action)
    {
        GameObject obj = new GameObject(label + "Button");

        obj.transform.SetParent(parent, false);

        Image image = obj.AddComponent<Image>();
        image.color = new Color(0.12f, 0.30f, 0.52f, 1);

        Button button = obj.AddComponent<Button>();
        button.onClick.AddListener(action);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Text text = CreateText(
            obj.transform,
            label,
            25,
            TextAnchor.MiddleCenter,
            Color.white
        );

        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = Vector2.zero;
        text.rectTransform.offsetMax = Vector2.zero;

        return button;
    }

    protected void SetRect(
        RectTransform rect,
        Vector2 min,
        Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    protected void ShowLesson()
    {
        if (LessonTitles.Length == 0) return;

        lessonTitle.text = LessonTitles[lessonIndex];
        lessonDescription.text = LessonTexts[lessonIndex];
    }

    protected void PreviousLesson()
    {
        lessonIndex--;

        if (lessonIndex < 0)
            lessonIndex = 0;

        ShowLesson();
    }

    protected void NextLesson()
    {
        lessonIndex++;

        if (lessonIndex >= LessonTitles.Length)
            lessonIndex = LessonTitles.Length - 1;

        ShowLesson();
    }

    protected void OpenQuiz()
    {
        mainPanel.SetActive(false);
        quizPanel.SetActive(true);

        questionIndex = 0;
        score = 0;

        ShowQuestion();
    }

    protected void ShowQuestion()
    {
        if (questionIndex >= Questions.Length)
        {
            questionText.text = "Quiz Completed!";
            feedbackText.text = "Final Score: " + score + " / " + Questions.Length;

            foreach (Button button in answerButtons)
                button.gameObject.SetActive(false);

            return;
        }

        QuizQuestion q = Questions[questionIndex];

        questionText.text =
            "Question " + (questionIndex + 1) + "\n" + q.question;

        for (int i = 0; i < 3; i++)
        {
            answerButtons[i].gameObject.SetActive(true);

            answerButtons[i].GetComponentInChildren<Text>().text =
                q.options[i];

            answerButtons[i].interactable = true;
        }

        feedbackText.text = "";
        scoreText.text = "Score: " + score;

        selectedAnswer = -1;
        answered = false;
    }

    protected void SelectAnswer(int number)
    {
        if (answered) return;

        selectedAnswer = number;
        feedbackText.text = "Answer selected. Press Submit.";
    }

    protected void SubmitAnswer()
    {
        if (answered || selectedAnswer == -1) return;

        answered = true;

        QuizQuestion q = Questions[questionIndex];

        if (selectedAnswer == q.correctAnswer)
        {
            score++;
            feedbackText.text = "Correct Answer!";
        }
        else
        {
            feedbackText.text = "Incorrect. Correct answer: " +
                                q.options[q.correctAnswer];
        }

        foreach (Button button in answerButtons)
            button.interactable = false;

        scoreText.text = "Score: " + score;
    }

    protected void NextQuestion()
    {
        if (!answered) return;

        questionIndex++;
        ShowQuestion();
    }

    protected void ShowLearningPanel()
    {
        quizPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    protected void TogglePanel()
    {
        bool visible = mainPanel.activeSelf || quizPanel.activeSelf;

        mainPanel.SetActive(!visible);
        quizPanel.SetActive(false);
    }

    protected void ToggleDemo()
    {
        if (modelRoot == null)
        {
            Debug.LogError("MODEL ROOT IS NOT ASSIGNED!");
            return;
        }

        demoRunning = !demoRunning;

        Debug.Log("Suspension Demo: " + (demoRunning ? "STARTED" : "STOPPED"));

        if (!demoRunning)
        {
            modelRoot.localPosition = originalPosition;
            modelRoot.localRotation = originalRotation;
        }
    }

    protected void GoHome()
    {
        SceneManager.LoadScene(homeSceneName);
    }

    [System.Serializable]
    public class QuizQuestion
    {
        public string question;
        public string[] options;
        public int correctAnswer;

        public QuizQuestion(
            string q,
            string a,
            string b,
            string c,
            int correct)
        {
            question = q;
            options = new string[] { a, b, c };
            correctAnswer = correct;
        }
    }
}