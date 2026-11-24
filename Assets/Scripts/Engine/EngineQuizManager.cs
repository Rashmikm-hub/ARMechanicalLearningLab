using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EngineQuizManager : MonoBehaviour
{
    public GameObject quizPanel;
    public TMP_Text quizText;

    public Button answerAButton;
    public Button answerBButton;
    public Button answerCButton;
    public Button answerDButton;
    public Button nextQuestionButton;

    private int currentQuestion = 0;
    private int score = 0;
    private int selectedAnswer = -1;

    private string[] questions =
    {
        "1. What is the main function of an engine block?",
        "2. Which component moves up and down inside a cylinder?",
        "3. Which component converts piston movement into rotation?"
    };

    private string[,] answers =
    {
        { "Store fuel", "Hold engine cylinders", "Cool the tyres", "Control brakes" },
        { "Crankshaft", "Camshaft", "Piston", "Valve" },
        { "Spark plug", "Crankshaft", "Radiator", "Air filter" }
    };

    private int[] correctAnswers = { 1, 2, 1 };

    void Start()
    {
        answerAButton.onClick.AddListener(() => SelectAnswer(0));
        answerBButton.onClick.AddListener(() => SelectAnswer(1));
        answerCButton.onClick.AddListener(() => SelectAnswer(2));
        answerDButton.onClick.AddListener(() => SelectAnswer(3));

        nextQuestionButton.onClick.AddListener(NextQuestion);

        ShowQuestion();
    }

    public void OpenQuiz()
    {
        quizPanel.SetActive(true);

        answerAButton.gameObject.SetActive(true);
        answerBButton.gameObject.SetActive(true);
        answerCButton.gameObject.SetActive(true);
        answerDButton.gameObject.SetActive(true);
        nextQuestionButton.gameObject.SetActive(true);

        currentQuestion = 0;
        score = 0;

        ShowQuestion();
    }

    void ShowQuestion()
    {
        selectedAnswer = -1;

        quizText.text = questions[currentQuestion];

        answerAButton.GetComponentInChildren<TMP_Text>().text = "A. " + answers[currentQuestion, 0];
        answerBButton.GetComponentInChildren<TMP_Text>().text = "B. " + answers[currentQuestion, 1];
        answerCButton.GetComponentInChildren<TMP_Text>().text = "C. " + answers[currentQuestion, 2];
        answerDButton.GetComponentInChildren<TMP_Text>().text = "D. " + answers[currentQuestion, 3];
    }

    void SelectAnswer(int answer)
    {
        selectedAnswer = answer;
    }

    void NextQuestion()
    {
        if (selectedAnswer == -1)
        {
            quizText.text = "Please select an answer first.";
            return;
        }

        if (selectedAnswer == correctAnswers[currentQuestion])
            score++;

        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            quizText.text = "QUIZ COMPLETED!\n\nYour Score: "
                            + score + " / " + questions.Length
                            + "\n\nGreat job! Keep learning.";

            answerAButton.gameObject.SetActive(false);
            answerBButton.gameObject.SetActive(false);
            answerCButton.gameObject.SetActive(false);
            answerDButton.gameObject.SetActive(false);
            nextQuestionButton.gameObject.SetActive(false);
        }
    }
    public void CloseQuiz()
    {
        quizPanel.SetActive(false);
    }
}