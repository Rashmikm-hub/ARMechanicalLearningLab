using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EngineQuizManager : MonoBehaviour
{
    [Header("Quiz Panel")]
    public GameObject quizPanel;
    public TMP_Text quizTitleText;
    public TMP_Text questionText;
    public TMP_Text feedbackText;

    [Header("Answer Buttons")]
    public Button answerAButton;
    public Button answerBButton;
    public Button answerCButton;

    [Header("Control Buttons")]
    public Button submitButton;
    public Button nextQuestionButton;
    public Button restartButton;
    public Button closeQuizButton;

    [Header("Objects to Hide During Quiz")]
    public GameObject[] objectsToHideDuringQuiz;

    private int currentQuestion = 0;
    private int score = 0;
    private int selectedAnswer = -1;

    private Color normalColor;
    private Color selectedColor = new Color(0.4f, 0.65f, 1f);

    private Color answerAOriginalColor;
    private Color answerBOriginalColor;
    private Color answerCOriginalColor;

    private string[] questions =
    {
        "1. What is the main function of an engine block?",
        "2. Which component moves up and down inside a cylinder?",
        "3. Which component converts piston movement into rotation?"
    };

    private string[,] answers =
    {
        { "Store fuel", "Hold the engine cylinders", "Cool the tyres" },
        { "Crankshaft", "Camshaft", "Piston" },
        { "Spark plug", "Crankshaft", "Radiator" }
    };

    private int[] correctAnswers = { 1, 2, 1 };

    void Start()
    {
        answerAOriginalColor = answerAButton.image.color;
        answerBOriginalColor = answerBButton.image.color;
        answerCOriginalColor = answerCButton.image.color;

        answerAButton.onClick.AddListener(() => SelectAnswer(0));
        answerBButton.onClick.AddListener(() => SelectAnswer(1));
        answerCButton.onClick.AddListener(() => SelectAnswer(2));

        submitButton.onClick.AddListener(SubmitAnswer);
        nextQuestionButton.onClick.AddListener(NextQuestion);
        restartButton.onClick.AddListener(RestartQuiz);
        closeQuizButton.onClick.AddListener(CloseQuiz);

        quizTitleText.text = "ENGINE QUIZ";

        nextQuestionButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
    }

    public void OpenQuiz()
    {
        currentQuestion = 0;
        score = 0;

        foreach (GameObject obj in objectsToHideDuringQuiz)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        quizPanel.SetActive(true);

        answerAButton.gameObject.SetActive(true);
        answerBButton.gameObject.SetActive(true);
        answerCButton.gameObject.SetActive(true);

        ShowQuestion();
    }

    void ShowQuestion()
    {
        selectedAnswer = -1;

        questionText.text = questions[currentQuestion];
        feedbackText.text = "";

        answerAButton.GetComponentInChildren<TMP_Text>().text =
            "A. " + answers[currentQuestion, 0];

        answerBButton.GetComponentInChildren<TMP_Text>().text =
            "B. " + answers[currentQuestion, 1];

        answerCButton.GetComponentInChildren<TMP_Text>().text =
            "C. " + answers[currentQuestion, 2];

        ResetAnswerColors();

        answerAButton.interactable = true;
        answerBButton.interactable = true;
        answerCButton.interactable = true;

        submitButton.gameObject.SetActive(true);
        nextQuestionButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
    }

    void SelectAnswer(int answer)
    {
        selectedAnswer = answer;

        ResetAnswerColors();

        if (answer == 0)
            answerAButton.image.color = selectedColor;
        else if (answer == 1)
            answerBButton.image.color = selectedColor;
        else if (answer == 2)
            answerCButton.image.color = selectedColor;

        feedbackText.text = "Answer selected. Press Submit.";
    }

    void ResetAnswerColors()
    {
        answerAButton.image.color = answerAOriginalColor;
        answerBButton.image.color = answerBOriginalColor;
        answerCButton.image.color = answerCOriginalColor;
    }

    public void SubmitAnswer()
    {
        if (selectedAnswer == -1)
        {
            feedbackText.text = "Please select an answer first.";
            return;
        }

        if (selectedAnswer == correctAnswers[currentQuestion])
        {
            score++;

            feedbackText.text = "Correct! +1 Mark\nCurrent Score: "
                                + score + " / " + questions.Length;
        }
        else
        {
            feedbackText.text = "Incorrect! 0 Marks\nCurrent Score: "
                                + score + " / " + questions.Length;
        }

        answerAButton.interactable = false;
        answerBButton.interactable = false;
        answerCButton.interactable = false;

        submitButton.gameObject.SetActive(false);
        nextQuestionButton.gameObject.SetActive(true);
    }

    public void NextQuestion()
    {
        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            ShowFinalResult();
        }
    }

    void ShowFinalResult()
    {
        questionText.text = "QUIZ COMPLETED!";

        feedbackText.text = "Your Final Score: " + score + " / "
                            + questions.Length
                            + "\n\nGreat job! Keep learning.";

        answerAButton.gameObject.SetActive(false);
        answerBButton.gameObject.SetActive(false);
        answerCButton.gameObject.SetActive(false);

        submitButton.gameObject.SetActive(false);
        nextQuestionButton.gameObject.SetActive(false);

        restartButton.gameObject.SetActive(true);
    }

    public void RestartQuiz()
    {
        currentQuestion = 0;
        score = 0;

        answerAButton.gameObject.SetActive(true);
        answerBButton.gameObject.SetActive(true);
        answerCButton.gameObject.SetActive(true);

        ShowQuestion();
    }

    public void CloseQuiz()
    {
        quizPanel.SetActive(false);

        foreach (GameObject obj in objectsToHideDuringQuiz)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }
}