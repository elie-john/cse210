using System;
using System.Collections.Generic;
using System.Threading;

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by listing as many things as you can in a certain area.")
    {
        _count = 0;
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths you are grateful for?",
            "Who has helped you recently?",
            "What are simple things that make you happy?",
            "What challenges have you overcome?",
            "What places help you feel peaceful?",
            "What skills have you learned?",
            "What good things happened this week?"
        };
    }

    public override void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("\n" + GetRandomPrompt());
        Console.WriteLine("Type an item and press Enter. The timer will stop the activity.");
        ShowSpinner(3);

        List<string> items = GetListFromUser();
        _count = items.Count;

        Console.WriteLine("\nYou listed " + _count + " item(s).");
        DisplayEndingMessage();
    }

    public List<string> GetListFromUser()
    {
        List<string> items = new List<string>();
        DateTime end = DateTime.Now.AddSeconds(Duration);
        string currentItem = "";
        string lastStatus = "";

        while (DateTime.Now < end)
        {
            int secondsRemaining = Math.Max(
                0, (int)Math.Ceiling((end - DateTime.Now).TotalSeconds));

            string status = "Time: " + secondsRemaining + "s | Listed: " +
                            items.Count + " | Item: " + currentItem;
            int lineWidth = Math.Max(1, Console.WindowWidth - 1);

            if (status.Length > lineWidth)
            {
                status = status.Substring(0, lineWidth);
            }

            if (status != lastStatus)
            {
                Console.Write("\r" + status.PadRight(lineWidth));
                lastStatus = status;
            }

            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    if (!string.IsNullOrWhiteSpace(currentItem))
                    {
                        items.Add(currentItem.Trim());
                    }

                    currentItem = "";
                    lastStatus = "";
                }
                else if (key.Key == ConsoleKey.Backspace && currentItem.Length > 0)
                {
                    currentItem = currentItem.Substring(0, currentItem.Length - 1);
                    lastStatus = "";
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    currentItem += key.KeyChar;
                    lastStatus = "";
                }
            }
            else
            {
                Thread.Sleep(50);
            }
        }

        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }

        Console.WriteLine();
        Console.WriteLine("Time is up.");
        return items;
    }

    public string GetRandomPrompt()
    {
        if (_prompts.Count == 0)
        {
            return "Name something positive you noticed today.";
        }

        int index = Random.Shared.Next(_prompts.Count);
        string prompt = _prompts[index];
        _prompts.RemoveAt(index);

        return prompt;
    }
}