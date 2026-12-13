using UnityEngine;

public class CoolingSystemController : MechanicalSceneController
{
    protected override string SystemName => "STEERING SYSTEM";

    protected override string[] LessonTitles => new string[]
        {
        "Cooling System Overview",
        "Water Pump",
        "Radiator",
        "Cooling Fan",
        "Thermostat"
    };

    protected override string[] LessonTexts => new string[]
     {
        "The cooling system controls engine temperature and prevents overheating.",
        "The water pump circulates coolant throughout the engine and radiator.",
        "The radiator removes heat from the coolant before it returns to the engine.",
        "The cooling fan helps airflow through the radiator to reduce coolant temperature.",
        "The thermostat controls coolant flow according to engine temperature."
    };

    protected override QuizQuestion[] Questions => new QuizQuestion[]
    {
        new QuizQuestion(
            "What is the main purpose of the cooling system?",
            "Increase engine speed",
            "Control engine temperature",
            "Increase fuel consumption",
            1
        ),

        new QuizQuestion(
            "Which component circulates coolant?",
            "Water Pump",
            "Radiator",
            "Air Filter",
            0
        ),

        new QuizQuestion(
            "What removes heat from the coolant?",
            "Battery",
            "Radiator",
            "Alternator",
            1
        ),

        new QuizQuestion(
            "What helps airflow through the radiator?",
            "Cooling Fan",
            "Fuel Pump",
            "Clutch",
            0
        )
    };

    protected override void AnimateSystem(float time)
    {
        if (modelRoot == null) return;

        // Rotate around the X-axis only
        Quaternion rotation = Quaternion.Euler(0f, 0f, time * 35f);

        modelRoot.localPosition = originalPosition;
        modelRoot.localRotation = originalRotation * rotation;
    }
}