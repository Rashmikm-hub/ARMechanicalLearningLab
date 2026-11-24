using UnityEngine;
using TMPro;

public class EngineLearningMode : MonoBehaviour
{
    public GameObject learningPanel;
    public TMP_Text learningText;

    public GameObject previousButton;
    public GameObject nextButton;

    private int currentStep = 0;

    private string[] learningSteps =
    {
        "STEP 1: INTRODUCTION TO ENGINE\n\n" +
        "An internal combustion engine converts fuel energy into mechanical energy. " +
        "It is commonly used in cars and other vehicles.",

        "STEP 2: ENGINE BLOCK AND CYLINDER HEAD\n\n" +
        "The engine block is the main body of the engine. " +
        "It contains the cylinders where pistons move. " +
        "The cylinder head covers the top of the cylinders.",

        "STEP 3: PISTONS AND CONNECTING RODS\n\n" +
        "Pistons move up and down inside the cylinders. " +
        "Connecting rods connect the pistons to the crankshaft.",

        "STEP 4: CRANKSHAFT AND CAMSHAFT\n\n" +
        "The crankshaft converts the pistons' up-and-down movement into rotation. " +
        "The camshaft controls when the engine valves open and close.",

        "STEP 5: HOW THE ENGINE WORKS\n\n" +
        "A four-stroke engine works through four stages: " +
        "Intake, Compression, Power and Exhaust. " +
        "These stages repeat to keep the engine running."
    };

    public void OpenLearning()
    {
        learningPanel.SetActive(true);
        currentStep = 0;
        ShowStep();
    }

    public void NextStep()
    {
        if (currentStep < learningSteps.Length - 1)
        {
            currentStep++;
            ShowStep();
        }
    }

    public void PreviousStep()
    {
        if (currentStep > 0)
        {
            currentStep--;
            ShowStep();
        }
    }

    void ShowStep()
    {
        learningText.text = learningSteps[currentStep];

        previousButton.SetActive(currentStep > 0);
        nextButton.SetActive(currentStep < learningSteps.Length - 1);
    }

    public void CloseLearning()
    {
        learningPanel.SetActive(false);
    }
}