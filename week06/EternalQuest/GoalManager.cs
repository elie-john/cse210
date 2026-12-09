
using System;
using System.Collections.Generic;
using System.IO;

namespace EternalQuest;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public GoalManager()
    {
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== ETERNAL QUEST =====");
            Console.WriteLine("1. Display Player Information");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Create New Goal");
            Console.WriteLine("4. Record Goal Event");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");

            Console.Write("\nSelect an option: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    DisplayPlayerInfo();
                    break;

                case "2":
                    ListGoalDetails();
                    break;

                case "3":
                    CreateGoal();
                    break;

                case "4":
                    RecordEvent();
                    break;

                case "5":
                    SaveGoals();
                    break;

                case "6":
                    LoadGoals();
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Thank you for playing Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = (_score / 500) + 1;

        Console.WriteLine("\n===== PLAYER INFORMATION =====");
        Console.WriteLine($"Total Points: {_score}");
        Console.WriteLine($"Player Level: {level}");
        Console.WriteLine($"Points to Next Level: {500 - (_score % 500)}");

        Console.WriteLine("\n===== ACHIEVEMENTS =====");

        if (_score >= 100)
        {
            Console.WriteLine("Unlocked: Beginner Achiever");
        }

        if (_score >= 500)
        {
            Console.WriteLine("Unlocked: Dedicated Adventurer");
        }

        if (_score >= 1000)
        {
            Console.WriteLine("Unlocked: Eternal Champion");
        }

        if (_score >= 2500)
        {
            Console.WriteLine("Unlocked: Master of the Quest");
        }

        if (_score < 100)
        {
            Console.WriteLine("Complete goals to unlock your first achievement!");
        }
    }

    public void ListGoalNames()
    {
        Console.WriteLine("\n===== YOUR GOALS =====");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].ShortName}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("\n===== GOAL PROGRESS =====");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("\n===== CREATE A GOAL =====");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Choose the goal type: ");
        string choice = Console.ReadLine() ?? "";

        Console.Write("Enter the goal name: ");
        string name = ReadRequiredText();

        Console.Write("Enter the goal description: ");
        string description = ReadRequiredText();

        int points = GetValidInt("Enter the points for this goal: ", 1);

        switch (choice)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                Console.WriteLine("Simple goal created successfully!");
                break;

            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                Console.WriteLine("Eternal goal created successfully!");
                break;

            case "3":
                int target = GetValidInt("How many times must you complete it? ", 1);
                int bonus = GetValidInt("Enter the completion bonus: ", 0);

                _goals.Add(new ChecklistGoal(
                    name, description, points, target, bonus));

                Console.WriteLine("Checklist goal created successfully!");
                break;

            default:
                Console.WriteLine("Invalid goal type. Goal was not created.");
                break;
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals to record.");
            return;
        }

        Console.WriteLine("\n===== RECORD GOAL EVENT =====");

        ListGoalNames();

        int choice = GetValidInt(
            "Select the goal number: ", 1, _goals.Count);

        Goal selectedGoal = _goals[choice - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("This goal has already been completed!");
            return;
        }

        int earnedPoints = selectedGoal.RecordEvent();

        _score += earnedPoints;

        Console.WriteLine("\nGoal progress recorded successfully!");
        Console.WriteLine($"Points earned: {earnedPoints}");
        Console.WriteLine($"Total score: {_score}");

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("Congratulations! You completed this goal!");
        }

        DisplayPlayerInfo();
    }

    public void SaveGoals()
    {
        using (StreamWriter outputFile = new StreamWriter("goals.txt"))
        {
            outputFile.WriteLine($"SCORE|{_score}");

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Your goals and score have been saved!");
    }

    public void LoadGoals()
    {
        if (!File.Exists("goals.txt"))
        {
            Console.WriteLine("No saved goals file was found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines("goals.txt");

            List<Goal> loadedGoals = new List<Goal>();
            int loadedScore = 0;

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');

                if (parts.Length == 0)
                {
                    continue;
                }

                if (parts[0] == "SCORE" && parts.Length >= 2)
                {
                    loadedScore = int.Parse(parts[1]);
                }
                else if (parts[0] == "SimpleGoal" && parts.Length == 5)
                {
                    loadedGoals.Add(new SimpleGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        bool.Parse(parts[4])
                    ));
                }
                else if (parts[0] == "EternalGoal" && parts.Length == 4)
                {
                    loadedGoals.Add(new EternalGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3])
                    ));
                }
                else if (parts[0] == "ChecklistGoal" && parts.Length == 7)
                {
                    loadedGoals.Add(new ChecklistGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        int.Parse(parts[4]),
                        int.Parse(parts[5]),
                        int.Parse(parts[6])
                    ));
                }
            }

            _goals = loadedGoals;
            _score = loadedScore;

            Console.WriteLine("Goals and score loaded successfully!");
            Console.WriteLine($"Your current score is {_score}.");
        }
        catch (FormatException)
        {
            Console.WriteLine("The saved file contains invalid data.");
        }
        catch (IOException)
        {
            Console.WriteLine("There was a problem reading the saved file.");
        }
    }

    private int GetValidInt(string message, int minimum, int maximum = int.MaxValue)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int number) &&
                number >= minimum && number <= maximum)
            {
                return number;
            }

            Console.WriteLine($"Please enter a number between {minimum} and {maximum}.");
        }
    }

    private string ReadRequiredText()
    {
        while (true)
        {
            string input = Console.ReadLine() ?? "";

            input = input.Replace("|", "/");

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.Write("This field cannot be empty. Try again: ");
        }
    }
}
