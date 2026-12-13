using UnityEngine;

public class TransmissionSystemController : MechanicalSceneController
{
    protected override string SystemName => "TRANSMISSION SYSTEM";

    protected override string[] LessonTitles => new string[]
    {
        "Introduction to Transmission",
        "Main Components",
        "Working Principle",
        "Gear Ratios"
    };

    protected override string[] LessonTexts => new string[]
    {
        "The transmission system transfers engine power to the driving wheels and provides different gear ratios.",

        "Main components include the input shaft, output shaft, countershaft, gears and synchronizers.",

        "Engine power enters through the input shaft. Selected gears transfer power to the output shaft.",

        "Low gears provide higher torque, while higher gears allow the vehicle to travel faster at lower engine speeds."
    };

    protected override QuizQuestion[] Questions => new QuizQuestion[]
    {
        new QuizQuestion("What is the main function of transmission?",
            "Transfer engine power to wheels", "Cool engine oil", "Store fuel", 0),

        new QuizQuestion("Which shaft receives engine power?",
            "Input shaft", "Output shaft", "Axle only", 0),

        new QuizQuestion("Which gear provides higher torque?",
            "Low gear", "High gear", "Neutral", 0),

        new QuizQuestion("What does the output shaft do?",
            "Transfers power towards the drivetrain", "Stores coolant", "Controls engine temperature", 0),

        new QuizQuestion("What is the purpose of gear ratios?",
            "Change speed and torque", "Change tyre colour", "Increase fuel capacity", 0)
    };

    protected override void AnimateSystem(float time)
    {
        modelRoot.localRotation =
            originalRotation *
            Quaternion.Euler(0, Mathf.Sin(time * 0.8f) * 3f, 0);
    }
}