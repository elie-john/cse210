using System;
using System.IO;

public class Program
{
    // Creativity: completed activities are saved to mindfulness-log.txt so the
    // user can review past sessions. Reflection questions also avoid repeats until
    // the full question list has been used.
    public static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            DisplayMenu();
            string choice = Console.ReadLine();

            if (choice == null)
            {
                running = false;
                continue;
            }

            // Ignore blank input so pressing Enter does not show an error.
            if (string.IsNullOrWhiteSpace(choice))
            {
                continue;
            }

            switch (choice.Trim())
            {
                case "1":
                    RunActivity(new BreathingActivity());
                    break;
                case "2":
                    RunActivity(new ReflectingActivity());
                    break;
                case "3":
                    RunActivity(new ListingActivity());
                    break;
                case "4":
                    ShowHistory();
                    break;
                case "5":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please choose a number from 1 to 5.");
                    break;
            }
        }

        Console.WriteLine("Take care. Thank you for making time to be mindful.");
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("\nMindfulness Program");
        Console.WriteLine("1. Breathing Activity");
        Console.WriteLine("2. Reflection Activity");
        Console.WriteLine("3. Listing Activity");
        Console.WriteLine("4. View session history");
        Console.WriteLine("5. Quit");
        Console.Write("Choose an option: ");
    }

    private static void RunActivity(Activity activity)
    {
        activity.Run();

        string entry = DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                       " | " + activity.Name +
                       " | " + activity.Duration + " seconds";
        File.AppendAllText("mindfulness-log.txt", entry + Environment.NewLine);
    }

    private static void ShowHistory()
    {
        Console.WriteLine("\nSession history");

        if (File.Exists("mindfulness-log.txt"))
        {
            Console.WriteLine(File.ReadAllText("mindfulness-log.txt"));
        }
        else
        {
            Console.WriteLine("No sessions have been recorded yet.");
        }
    }
}