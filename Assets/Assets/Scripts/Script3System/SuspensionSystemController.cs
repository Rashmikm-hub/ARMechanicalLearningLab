using UnityEngine;

public class SuspensionSystemController : MechanicalSceneController
{
    protected override string SystemName => "SUSPENSION SYSTEM";

    protected override string[] LessonTitles => new string[]
    {
        "Introduction to Suspension",
        "Main Components",
        "Working Principle",
        "Importance of Suspension"
    };

    protected override string[] LessonTexts => new string[]
    {
        "The suspension system connects the vehicle body to its wheels. It provides comfort and helps maintain vehicle stability.",

        "Main components include springs, shock absorbers, control arms and suspension links.",

        "When a wheel moves over an uneven road, the spring absorbs the movement. The shock absorber controls the bouncing.",

        "The suspension system improves passenger comfort, vehicle handling and tyre contact with the road."
    };

    protected override QuizQuestion[] Questions => new QuizQuestion[]
    {
        new QuizQuestion("What is the main purpose of a suspension system?",
            "Improve comfort and stability", "Increase engine power", "Store fuel", 0),

        new QuizQuestion("Which component absorbs road shocks?",
            "Spring", "Radiator", "Battery", 0),

        new QuizQuestion("What controls spring bouncing?",
            "Shock absorber", "Fuel pump", "Alternator", 0),

        new QuizQuestion("Which component connects wheel and vehicle body?",
            "Control arm", "Fuel tank", "Exhaust pipe", 0),

        new QuizQuestion("What does suspension help maintain?",
            "Tyre contact with road", "Fuel temperature", "Engine oil level", 0)
    };

    protected override void AnimateSystem(float time)
    {
        if (modelRoot == null) return;

        // Rotate around the X-axis only
        Quaternion rotation = Quaternion.Euler( 0f, 0f, time * 35f);

        modelRoot.localPosition = originalPosition;
        modelRoot.localRotation = originalRotation * rotation;
    }
}