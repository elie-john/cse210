using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by guiding you through slow, steady breaths. Clear your mind and focus on your breathing.")
    {
    }

    public override void Run()
    {
        DisplayStartingMessage();
        DateTime end = DateTime.Now.AddSeconds(Duration);

        while (DateTime.Now < end)
        {
            Console.Write("Breathe in... ");
            int inhaleSeconds = Math.Min(4, SecondsLeft(end));
            ShowCountDown(inhaleSeconds);

            if (DateTime.Now >= end)
            {
                break;
            }

            Console.WriteLine("\nBreathe out...");
            int exhaleSeconds = Math.Min(6, SecondsLeft(end));
            ShowCountDown(exhaleSeconds);
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }

    private int SecondsLeft(DateTime end)
    {
        return Math.Max(1, (int)Math.Ceiling((end - DateTime.Now).TotalSeconds));
    }
}