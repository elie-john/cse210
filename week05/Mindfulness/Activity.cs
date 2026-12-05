using System;
using System.Threading;

public abstract class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public string Name { get { return _name; } }
    public string Description { get { return _description; } }
    public int Duration { get { return _duration; } }

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public abstract void Run();

    public void DisplayStartingMessage()
    {
        Console.WriteLine("\nWelcome to the " + _name + ".");
        Console.WriteLine(_description);
        Console.Write("How long, in seconds, would you like for your session? ");

        int seconds;
        while (!int.TryParse(Console.ReadLine(), out seconds) || seconds <= 0)
        {
            Console.Write("Please enter a whole number greater than zero: ");
        }

        _duration = seconds;
        Console.WriteLine("\nGet ready...");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done! You completed " + _duration +
                          " seconds of the " + _name + ".");
        ShowSpinner(2);
    }

    public void ShowSpinner(int seconds)
    {
        char[] spinner = { '|', '/', '-', '\\' };
        DateTime end = DateTime.Now.AddSeconds(seconds);
        int index = 0;

        while (DateTime.Now < end)
        {
            Console.Write(spinner[index % spinner.Length]);
            Thread.Sleep(150);
            Console.Write("\b ");
            index++;
        }

        Console.WriteLine();
    }

    public void ShowCountDown(int seconds)
    {
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            Console.Write(remaining);
            Thread.Sleep(1000);
            Console.Write("\b ");
        }
    }
}