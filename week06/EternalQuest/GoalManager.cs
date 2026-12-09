
using System;
using System.Collections.Generic;
using System.IO;

namespace EternalQuest;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    private const string FileName = "goals.txt";

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            DisplayMenu();

            Console.Write("Select an option: ");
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
                    Console.WriteLine("\nThank you for playing Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please choose 1-7.");
                    break;
            }
        }
    }

    private void DisplayMenu()
    {
        Console.WriteLine("\n================================");
        Console.WriteLine("        ETERNAL QUEST");
        Console.WriteLine("================================");
        Console.WriteLine("1. Display Player Information");
        Console.WriteLine("2. List Goals");
        Console.WriteLine("3. Create New Goal");
        Console.WriteLine("4. Record Goal Event");
        Console.WriteLine("5. Save Goals");
        Console.WriteLine("6. Load Goals");
        Console.WriteLine("7. Quit");
        Console.WriteLine("================================");
        Console.WriteLine($"Current Score: {_score}");
    }

    public void DisplayPlayerInfo()
    {
        int level = (_score / 500) + 1;
        int pointsToNextLevel = 500 - (_score % 500);

        Console.WriteLine("\n======= PLAYER INFORMATION =======");
        Console.WriteLine($"Total Points: {_score}");
        Console.WriteLine($"Player Level: {level}");
        Console.WriteLine($"Points to Next Level: {pointsToNextLevel}");

        Console.WriteLine("\n======= ACHIEVEMENTS =======");

        if (_score >= 100)
        {
            Console.WriteLine("[UNLOCKED] Beginner Achiever");
        }

        if (_score >= 500)
        {
            Console.WriteLine("[UNLOCKED] Dedicated Adventurer");
        }

        if (_score >= 1000)
        {
            Console.WriteLine("[UNLOCKED] Eternal Champion");
        }

        if (_score >= 2500)
        {
            Console.WriteLine("[UNLOCKED] Master of the Quest");
        }

        if (_score < 100)
        {
            Console.WriteLine("No achievements unlocked yet.");
            Console.WriteLine("Keep completing goals to earn badges!");
        }

        Console.WriteLine("================================");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("\n======= YOUR GOALS =======");

        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].ShortName}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("\n======= GOAL PROGRESS =======");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        Console.WriteLine($"\nTotal Goals: {_goals.Count}");
    }

    public void CreateGoal()
    {
        Console.WriteLine("\n======= CREATE A GOAL =======");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        int type = GetValidInt("Choose goal type: ", 1, 3);

        Console.Write("Enter goal name: ");
        string name = ReadRequiredText();

        Console.Write("Enter goal description: ");
        string description = ReadRequiredText();

        int points = GetValidInt("Enter points: ", 0);

        switch (type)
        {
            case 1:
                _goals.Add(new SimpleGoal(name, description, points));
                Console.WriteLine("Simple goal created successfully!");
                break;

            case 2:
                _goals.Add(new EternalGoal(name, description, points));
                Console.WriteLine("Eternal goal created successfully!");
                break;

            case 3:
                int target = GetValidInt(
                    "Enter the number of times to complete: ", 1);

                int bonus = GetValidInt(
                    "Enter the completion bonus: ", 0);

                _goals.Add(new ChecklistGoal(
                    name,
                    description,
                    points,
                    target,
                    bonus));

                Console.WriteLine("Checklist goal created successfully!");
                break;
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nYou have no goals to record.");
            return;
        }

        Console.WriteLine("\n======= RECORD GOAL EVENT =======");

        ListGoalNames();

        int choice = GetValidInt(
            "Select a goal number: ", 1, _goals.Count);

        Goal selectedGoal = _goals[choice - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("This goal has already been completed.");
            return;
        }

        int oldScore = _score;

        int earnedPoints = selectedGoal.RecordEvent();

        _score += earnedPoints;

        Console.WriteLine("\nGoal event recorded successfully!");
        Console.WriteLine($"Goal: {selectedGoal.ShortName}");
        Console.WriteLine($"Points Earned: {earnedPoints}");
        Console.WriteLine($"Previous Score: {oldScore}");
        Console.WriteLine($"New Score: {_score}");

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("\nCONGRATULATIONS!");
            Console.WriteLine("You have completed this goal!");
        }

        if (oldScore / 500 < _score / 500)
        {
            Console.WriteLine("\nLEVEL UP!");
            Console.WriteLine($"You are now Level {(_score / 500) + 1}!");
        }

        DisplayPlayerInfo();
    }

    public void SaveGoals()
    {
        string temporaryFile = FileName + ".tmp";

        try
        {
            using (StreamWriter outputFile = new StreamWriter(temporaryFile))
            {
                outputFile.WriteLine($"SCORE|{_score}");

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            File.Move(temporaryFile, FileName, true);

            Console.WriteLine("\nGoals and score saved successfully!");
            Console.WriteLine($"File: {Path.GetFullPath(FileName)}");
        }
        catch (IOException)
        {
            Console.WriteLine("Error: Unable to save your goals.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Error: You do not have permission to save the file.");
        }
        finally
        {
            if (File.Exists(temporaryFile))
            {
                File.Delete(temporaryFile);
            }
        }
    }

    public void LoadGoals()
    {
        if (!File.Exists(FileName))
        {
            Console.WriteLine("\nNo saved goals file was found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(FileName);

            List<Goal> loadedGoals = new List<Goal>();
            int loadedScore = 0;
            bool scoreFound = false;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split('|');

                if (parts[0] == "SCORE")
                {
                    if (scoreFound || parts.Length != 2 ||
                        !int.TryParse(parts[1], out loadedScore) ||
                        loadedScore < 0)
                    {
                        throw new FormatException("Invalid score data.");
                    }

                    scoreFound = true;
                }
                else if (parts[0] == "SimpleGoal" && parts.Length == 5)
                {
                    if (!int.TryParse(parts[3], out int points) ||
                        !bool.TryParse(parts[4], out bool completed))
                    {
                        throw new FormatException("Invalid simple goal data.");
                    }

                    loadedGoals.Add(new SimpleGoal(
                        parts[1], parts[2], points, completed));
                }
                else if (parts[0] == "EternalGoal" && parts.Length == 4)
                {
                    if (!int.TryParse(parts[3], out int points))
                    {
                        throw new FormatException("Invalid eternal goal data.");
                    }

                    loadedGoals.Add(new EternalGoal(
                        parts[1], parts[2], points));
                }
                else if (parts[0] == "ChecklistGoal" && parts.Length == 7)
                {
                    if (!int.TryParse(parts[3], out int points) ||
                        !int.TryParse(parts[4], out int target) ||
                        !int.TryParse(parts[5], out int bonus) ||
                        !int.TryParse(parts[6], out int completed))
                    {
                        throw new FormatException("Invalid checklist data.");
                    }

                    loadedGoals.Add(new ChecklistGoal(
                        parts[1],
                        parts[2],
                        points,
                        target,
                        bonus,
                        completed));
                }
                else
                {
                    throw new FormatException("Unknown or invalid goal data.");
                }
            }

            if (!scoreFound)
            {
                throw new FormatException("Score information is missing.");
            }

            _goals = loadedGoals;
            _score = loadedScore;

            Console.WriteLine("\nGoals loaded successfully!");
            Console.WriteLine($"Goals Loaded: {_goals.Count}");
            Console.WriteLine($"Current Score: {_score}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: The saved file contains invalid data.");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Error: The saved goals contain invalid information.");
        }
        catch (IOException)
        {
            Console.WriteLine("Error: Unable to read the saved file.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Error: You do not have permission to access the file.");
        }
    }

    private int GetValidInt(
        string message,
        int minimum,
        int maximum = int.MaxValue)
    {
        while (true)
        {
            Console.Write(message);

            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int number) &&
                number >= minimum &&
                number <= maximum)
            {
                return number;
            }

            Console.WriteLine(
                $"Please enter a number between {minimum} and {maximum}.");
        }
    }

    private string ReadRequiredText()
    {
        while (true)
        {
            string input = Console.ReadLine() ?? "";

            input = input.Replace("|", "/").Trim();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            Console.Write("This field cannot be empty. Try again: ");
        }
    }
}
