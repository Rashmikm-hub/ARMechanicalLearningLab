using UnityEngine;

public class SteeringSystemController : MechanicalSceneController
{
    protected override string SystemName => "STEERING SYSTEM";

    protected override string[] LessonTitles => new string[]
        {
        "Steering System Overview",
        "Steering Wheel",
        "Steering Column",
        "Steering Rack",
        "Tie Rods"
    };

    protected override string[] LessonTexts => new string[]
     {
        "The steering system allows the driver to control the direction of the vehicle.",
        "The steering wheel is used by the driver to turn the vehicle left or right.",
        "The steering column transfers the steering wheel movement to the steering mechanism.",
        "The steering rack converts rotational movement into linear movement.",
        "Tie rods transfer movement from the steering rack to the wheels."
    };

    protected override QuizQuestion[] Questions => new QuizQuestion[]
     {
        new QuizQuestion(
            "What is the main function of the steering system?",
            "Control vehicle direction",
            "Control engine temperature",
            "Increase fuel pressure",
            0
        ),

        new QuizQuestion(
            "Which component is controlled by the driver?",
            "Radiator",
            "Steering Wheel",
            "Brake Disc",
            1
        ),

        new QuizQuestion(
            "What converts rotational movement into linear movement?",
            "Steering Rack",
            "Battery",
            "Water Pump",
            0
        ),

        new QuizQuestion(
            "Which component connects the steering rack to the wheels?",
            "Tie Rods",
            "Pistons",
            "Spark Plugs",
            0
        )
    };

    protected override void AnimateSystem(float time)
    {
        if (modelRoot == null) return;

        float steeringAngle = Mathf.Sin(time * 1.5f) * 18f;

        modelRoot.localRotation =
            originalRotation *
            Quaternion.Euler(0f, steeringAngle, 0f);
    }
}