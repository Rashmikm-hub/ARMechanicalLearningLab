using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class TransmissionSystemController : MonoBehaviour
{
    [Header("Model")]
    public Transform modelRoot;
    public string homeSceneName = "HomeScene";

    [Header("Transmission Parts")]
    public Transform gearSelectorAssembly;
    public Transform synchronizerAssembly;
    public Transform mainGearAssembly;
    public Transform transmissionHousing;
    public Transform counterShaftAssembly;
    public Transform outputShaftAssembly;
    public Transform gearAssembly;

    [Header("Model Rotation")]
    public bool enableAutoRotation = true;
    public float autoRotationSpeed = 12f;

    [Header("Power Demo")]
    public float inputSpeed = 120f;
    public Vector3 shaftRotationAxis = Vector3.forward;
    public bool startPowerDemoOnPlay = false;

    [Header("Gear Selector Demo")]
    public Vector3 selectorMovementAxis = Vector3.right;
    public float selectorMovementDistance = 0.08f;
    public float selectorMovementSpeed = 0.5f;

    private Canvas canvas;

    private GameObject mainPanel;
    private GameObject lessonPanel;
    private GameObject quizPanel;

    private GameObject currentPanel;

    private Button panelToggleButton;
    private Text panelToggleLabel;

    private bool panelVisible = true;
    private bool powerDemoRunning = false;
    private bool selectorDemoRunning = false;
    private bool modelRotating = true;

    private Vector3 selectorStartPosition;
    private bool selectorPositionSaved = false;
    private float selectorTimer = 0f;

    private int currentLesson = 0;
    private int currentQuestion = 0;
    private int score = 0;
    private bool questionAnswered = false;

    private Text lessonTitleText;
    private Text lessonDescriptionText;

    private Text questionText;
    private Text questionNumberText;
    private Text quizFeedbackText;
    private Text scoreText;

    private Button[] answerButtons;
    private Text[] answerLabels;

    private readonly string[] lessonTitles =
    {
        "Gear Selector Assembly",
        "Synchronizer Assembly",
        "Main Gear Assembly",
        "Transmission Housing",
        "Counter Shaft Assembly",
        "Output Shaft Assembly",
        "Gear Assembly"
    };

    private readonly string[] lessonDescriptions =
    {
        "The gear selector mechanism helps the driver select the required gear.",
        "The synchronizer helps match the speeds of rotating parts before engagement.",
        "The main gear assembly contains gears that help provide different gear ratios.",
        "The transmission housing covers and supports the internal transmission components.",
        "The counter shaft transfers rotation through a group of gears.",
        "The output shaft transfers rotational power from the transmission to the next drivetrain component.",
        "The gear assembly works together to provide different transmission ratios."
    };

    private readonly string[] questions =
    {
        "What is the main purpose of a transmission system?",
        "Which assembly helps the driver select a gear?",
        "What is the purpose of a synchronizer?",
        "Which shaft transfers power from the transmission?",
        "What is the function of the transmission housing?"
    };

    private readonly string[,] answers =
    {
        {
            "Change speed and torque",
            "Store fuel",
            "Cool the engine",
            "Charge the battery"
        },
        {
            "Gear Selector Assembly",
            "Output Shaft Assembly",
            "Transmission Housing",
            "Counter Shaft Assembly"
        },
        {
            "Match rotating speeds",
            "Increase fuel pressure",
            "Cool transmission oil",
            "Stop the engine"
        },
        {
            "Output Shaft",
            "Gear Selector",
            "Synchronizer",
            "Transmission Housing"
        },
        {
            "Protect and support components",
            "Store engine fuel",
            "Control vehicle lights",
            "Cool the radiator"
        }
    };

    private readonly int[] correctAnswers = { 0, 0, 0, 0, 0 };

    // ------------------------------------------------
    // START
    // ------------------------------------------------

    private void Start()
    {
        modelRotating = enableAutoRotation;

        if (gearSelectorAssembly != null)
        {
            selectorStartPosition = gearSelectorAssembly.localPosition;
            selectorPositionSaved = true;
        }

        CreateUI();

        if (startPowerDemoOnPlay)
        {
            powerDemoRunning = true;
        }
    }

    private void Update()
    {
        if (modelRoot != null && modelRotating)
        {
            modelRoot.Rotate(
                Vector3.up,
                autoRotationSpeed * Time.deltaTime,
                Space.World
            );
        }

        if (powerDemoRunning)
        {
            RunPowerDemo();
        }

        if (selectorDemoRunning)
        {
            RunSelectorDemo();
        }
    }

    // ------------------------------------------------
    // CREATE UI
    // ------------------------------------------------

    private void CreateUI()
    {
        GameObject canvasObject = new GameObject("TransmissionCanvas");

        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        CreateMainPanel();
        CreateLessonPanel();
        CreateQuizPanel();

        // This button is outside all panels.
        // Therefore, it remains visible when a panel is hidden.
        CreateFloatingPanelButton();

        ShowMain();
    }

    private GameObject CreatePanel(string panelName)
    {
        GameObject panel = new GameObject(panelName);
        panel.transform.SetParent(canvas.transform, false);

        RectTransform rect = panel.AddComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(960, 1500);
        rect.anchoredPosition = Vector2.zero;

        Image background = panel.AddComponent<Image>();
        background.color = new Color(0.04f, 0.09f, 0.16f, 0.96f);

        return panel;
    }

    private Text CreateText(
        Transform parent,
        string text,
        Vector2 position,
        Vector2 size,
        int fontSize)
    {
        GameObject obj = new GameObject("Text");
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text textComponent = obj.AddComponent<Text>();

        textComponent.text = text;
        textComponent.font =
            Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        textComponent.fontSize = fontSize;
        textComponent.color = Color.white;
        textComponent.alignment = TextAnchor.MiddleCenter;
        textComponent.horizontalOverflow = HorizontalWrapMode.Wrap;
        textComponent.verticalOverflow = VerticalWrapMode.Overflow;

        return textComponent;
    }

    private Button CreateButton(
        Transform parent,
        string buttonText,
        Vector2 position,
        Vector2 size,
        UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = new GameObject(buttonText + "Button");
        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.AddComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.10f, 0.35f, 0.60f, 1f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        Text label = CreateText(
            buttonObject.transform,
            buttonText,
            Vector2.zero,
            size,
            28
        );

        label.fontStyle = FontStyle.Bold;

        return button;
    }

    // ------------------------------------------------
    // FLOATING PANEL ON/OFF BUTTON
    // ------------------------------------------------

    private void CreateFloatingPanelButton()
    {
        GameObject buttonObject = new GameObject("FloatingPanelToggle");

        buttonObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = buttonObject.AddComponent<RectTransform>();

        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);

        rect.anchoredPosition = new Vector2(-25f, -25f);
        rect.sizeDelta = new Vector2(260f, 85f);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.05f, 0.55f, 0.35f, 1f);

        panelToggleButton = buttonObject.AddComponent<Button>();
        panelToggleButton.targetGraphic = image;
        panelToggleButton.onClick.AddListener(TogglePanel);

        panelToggleLabel = CreateText(
            buttonObject.transform,
            "PANEL OFF",
            Vector2.zero,
            new Vector2(260f, 85f),
            26
        );

        panelToggleLabel.fontStyle = FontStyle.Bold;
    }

    private void UpdatePanelToggleText()
    {
        if (panelToggleLabel != null)
        {
            panelToggleLabel.text =
                panelVisible ? "PANEL OFF" : "PANEL ON";
        }
    }

    private void TogglePanel()
    {
        if (currentPanel == null)
        {
            return;
        }

        panelVisible = !panelVisible;

        currentPanel.SetActive(panelVisible);

        UpdatePanelToggleText();
    }

    // ------------------------------------------------
    // MAIN PANEL
    // ------------------------------------------------

    private void CreateMainPanel()
    {
        mainPanel = CreatePanel("TransmissionMainPanel");

        // Move the main menu to the bottom of the screen.
        RectTransform panelRect = mainPanel.GetComponent<RectTransform>();

        panelRect.anchorMin = new Vector2(0.5f, 0f);
        panelRect.anchorMax = new Vector2(0.5f, 0f);
        panelRect.pivot = new Vector2(0.5f, 0f);
        panelRect.sizeDelta = new Vector2(960, 850);
        panelRect.anchoredPosition = new Vector2(0, 20);

        CreateText(
            mainPanel.transform,
            "TRANSMISSION SYSTEM",
            new Vector2(0, 340),
            new Vector2(850, 65),
            38
        );

        CreateText(
            mainPanel.transform,
            "AR MECHANICAL LEARNING LAB",
            new Vector2(0, 280),
            new Vector2(850, 45),
            23
        );

        CreateButton(
            mainPanel.transform,
            "Start Learning",
            new Vector2(0, 170),
            new Vector2(650, 75),
            ShowLessons
        );

        CreateButton(
            mainPanel.transform,
            "Power Transmission Demo",
            new Vector2(0, 75),
            new Vector2(650, 75),
            TogglePowerDemo
        );

        CreateButton(
            mainPanel.transform,
            "Gear Shifting Demo",
            new Vector2(0, -20),
            new Vector2(650, 75),
            ToggleSelectorDemo
        );

        CreateButton(
            mainPanel.transform,
            "Rotate Model ON / OFF",
            new Vector2(0, -115),
            new Vector2(650, 75),
            ToggleModelRotation
        );

        CreateButton(
            mainPanel.transform,
            "Start Quiz",
            new Vector2(0, -210),
            new Vector2(650, 75),
            StartQuiz
        );

        CreateButton(
            mainPanel.transform,
            "Home",
            new Vector2(0, -330),
            new Vector2(650, 75),
            GoHome
        );
    }

    // ------------------------------------------------
    // LESSON PANEL
    // ------------------------------------------------

    private void CreateLessonPanel()
    {
        lessonPanel = CreatePanel("TransmissionLessonPanel");

        CreateText(
            lessonPanel.transform,
            "TRANSMISSION LESSONS",
            new Vector2(0, 590),
            new Vector2(850, 100),
            40
        );

        lessonTitleText = CreateText(
            lessonPanel.transform,
            "",
            new Vector2(0, 350),
            new Vector2(850, 100),
            34
        );

        lessonDescriptionText = CreateText(
            lessonPanel.transform,
            "",
            new Vector2(0, 100),
            new Vector2(800, 300),
            27
        );

        CreateButton(
            lessonPanel.transform,
            "Previous",
            new Vector2(-230, -350),
            new Vector2(210, 80),
            PreviousLesson
        );

        CreateButton(
            lessonPanel.transform,
            "Next",
            new Vector2(0, -350),
            new Vector2(210, 80),
            NextLesson
        );

        CreateButton(
            lessonPanel.transform,
            "Menu",
            new Vector2(230, -350),
            new Vector2(210, 80),
            ShowMain
        );

        CreateButton(
            lessonPanel.transform,
            "Home",
            new Vector2(0, -560),
            new Vector2(650, 85),
            GoHome
        );
    }

    // ------------------------------------------------
    // QUIZ PANEL
    // ------------------------------------------------

    private void CreateQuizPanel()
    {
        quizPanel = CreatePanel("TransmissionQuizPanel");

        CreateText(
            quizPanel.transform,
            "TRANSMISSION QUIZ",
            new Vector2(0, 590),
            new Vector2(850, 100),
            40
        );

        questionNumberText = CreateText(
            quizPanel.transform,
            "",
            new Vector2(0, 480),
            new Vector2(850, 60),
            25
        );

        questionText = CreateText(
            quizPanel.transform,
            "",
            new Vector2(0, 350),
            new Vector2(820, 160),
            29
        );

        answerButtons = new Button[4];
        answerLabels = new Text[4];

        for (int i = 0; i < 4; i++)
        {
            int index = i;

            answerButtons[i] = CreateButton(
                quizPanel.transform,
                "",
                new Vector2(0, 130 - i * 135),
                new Vector2(750, 95),
                () => SelectAnswer(index)
            );

            answerLabels[i] =
                answerButtons[i].GetComponentInChildren<Text>();
        }

        quizFeedbackText = CreateText(
            quizPanel.transform,
            "",
            new Vector2(0, -430),
            new Vector2(800, 70),
            25
        );

        scoreText = CreateText(
            quizPanel.transform,
            "",
            new Vector2(0, -490),
            new Vector2(800, 60),
            25
        );

        CreateButton(
            quizPanel.transform,
            "Next Question",
            new Vector2(0, -570),
            new Vector2(400, 75),
            NextQuestion
        );

        // Menu and Home buttons
        CreateButton(
            quizPanel.transform,
            "Menu",
            new Vector2(-230, -680),
            new Vector2(250, 75),
            ShowMain
        );

        CreateButton(
            quizPanel.transform,
            "Home",
            new Vector2(230, -680),
            new Vector2(250, 75),
            GoHome
        );
    }

    // ------------------------------------------------
    // PANEL NAVIGATION
    // ------------------------------------------------

    private void HideAllPanels()
    {
        mainPanel.SetActive(false);
        lessonPanel.SetActive(false);
        quizPanel.SetActive(false);
    }

    private void ShowMain()
    {
        StopDemos();

        HideAllPanels();

        currentPanel = mainPanel;
        panelVisible = true;

        currentPanel.SetActive(true);

        UpdatePanelToggleText();
    }

    private void ShowLessons()
    {
        StopDemos();

        HideAllPanels();

        currentPanel = lessonPanel;
        panelVisible = true;

        currentPanel.SetActive(true);

        currentLesson = 0;

        UpdateLesson();
        UpdatePanelToggleText();
    }

    private void GoHome()
    {
        StopDemos();

        SceneManager.LoadScene(homeSceneName);
    }

    // ------------------------------------------------
    // LESSON FUNCTIONS
    // ------------------------------------------------

    private void UpdateLesson()
    {
        lessonTitleText.text =
            (currentLesson + 1) + ". " + lessonTitles[currentLesson];

        lessonDescriptionText.text =
            lessonDescriptions[currentLesson];
    }

    private void NextLesson()
    {
        currentLesson++;

        if (currentLesson >= lessonTitles.Length)
        {
            currentLesson = 0;
        }

        UpdateLesson();
    }

    private void PreviousLesson()
    {
        currentLesson--;

        if (currentLesson < 0)
        {
            currentLesson = lessonTitles.Length - 1;
        }

        UpdateLesson();
    }

    // ------------------------------------------------
    // QUIZ FUNCTIONS
    // ------------------------------------------------

    private void StartQuiz()
    {
        StopDemos();

        HideAllPanels();

        currentPanel = quizPanel;
        panelVisible = true;

        currentPanel.SetActive(true);

        currentQuestion = 0;
        score = 0;

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].gameObject.SetActive(true);
        }

        UpdateQuestion();
        UpdatePanelToggleText();
    }

    private void UpdateQuestion()
    {
        questionAnswered = false;

        questionNumberText.text =
            "Question " + (currentQuestion + 1) +
            " / " + questions.Length;

        questionText.text = questions[currentQuestion];

        quizFeedbackText.text = "";
        scoreText.text = "Score: " + score;

        for (int i = 0; i < 4; i++)
        {
            answerLabels[i].text =
                answers[currentQuestion, i];

            answerButtons[i].interactable = true;

            answerButtons[i].GetComponent<Image>().color =
                new Color(0.10f, 0.35f, 0.60f, 1f);
        }
    }

    private void SelectAnswer(int selectedAnswer)
    {
        if (questionAnswered)
        {
            return;
        }

        questionAnswered = true;

        if (selectedAnswer == correctAnswers[currentQuestion])
        {
            score++;

            quizFeedbackText.text = "Correct Answer!";
            quizFeedbackText.color = Color.green;
        }
        else
        {
            quizFeedbackText.text =
                "Incorrect! Correct answer: " +
                answers[currentQuestion, correctAnswers[currentQuestion]];

            quizFeedbackText.color = Color.yellow;
        }

        scoreText.text = "Score: " + score;

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].interactable = false;
        }
    }

    private void NextQuestion()
    {
        if (!questionAnswered)
        {
            quizFeedbackText.text =
                "Please select an answer first.";

            quizFeedbackText.color = Color.yellow;

            return;
        }

        currentQuestion++;

        if (currentQuestion >= questions.Length)
        {
            ShowQuizResult();
        }
        else
        {
            UpdateQuestion();
        }
    }

    private void ShowQuizResult()
    {
        questionNumberText.text = "QUIZ COMPLETED";

        questionText.text =
            "Your final score is " + score +
            " / " + questions.Length;

        quizFeedbackText.text =
            "Well done! Keep learning.";

        quizFeedbackText.color = Color.green;

        scoreText.text = "Final Score: " + score;

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].gameObject.SetActive(false);
        }
    }

    // ------------------------------------------------
    // MODEL ROTATION
    // ------------------------------------------------

    private void ToggleModelRotation()
    {
        modelRotating = !modelRotating;
    }

    // ------------------------------------------------
    // POWER TRANSMISSION DEMO
    // ------------------------------------------------

    private void TogglePowerDemo()
    {
        powerDemoRunning = !powerDemoRunning;
        selectorDemoRunning = false;
    }

    private void RunPowerDemo()
    {
        float rotationAmount = inputSpeed * Time.deltaTime;

        RotatePart(counterShaftAssembly, rotationAmount);
        RotatePart(outputShaftAssembly, rotationAmount * 0.7f);
        RotatePart(mainGearAssembly, rotationAmount * 0.5f);
        RotatePart(gearAssembly, rotationAmount * 0.4f);
    }

    private void RotatePart(Transform part, float amount)
    {
        if (part != null)
        {
            part.Rotate(
                shaftRotationAxis.normalized,
                amount,
                Space.Self
            );
        }
    }

    // ------------------------------------------------
    // GEAR SELECTOR DEMO
    // ------------------------------------------------

    private void ToggleSelectorDemo()
    {
        selectorDemoRunning = !selectorDemoRunning;
        powerDemoRunning = false;

        if (gearSelectorAssembly != null && !selectorPositionSaved)
        {
            selectorStartPosition = gearSelectorAssembly.localPosition;
            selectorPositionSaved = true;
        }

        if (!selectorDemoRunning && gearSelectorAssembly != null &&
            selectorPositionSaved)
        {
            gearSelectorAssembly.localPosition = selectorStartPosition;
        }

        selectorTimer = 0f;
    }

    private void RunSelectorDemo()
    {
        if (gearSelectorAssembly == null)
        {
            return;
        }

        selectorTimer += Time.deltaTime * selectorMovementSpeed;

        float movement = Mathf.PingPong(
            selectorTimer,
            selectorMovementDistance
        );

        gearSelectorAssembly.localPosition =
            selectorStartPosition +
            selectorMovementAxis.normalized * movement;
    }

    // ------------------------------------------------
    // STOP DEMOS
    // ------------------------------------------------

    private void StopDemos()
    {
        powerDemoRunning = false;
        selectorDemoRunning = false;

        if (gearSelectorAssembly != null && selectorPositionSaved)
        {
            gearSelectorAssembly.localPosition = selectorStartPosition;
        }
    }
}