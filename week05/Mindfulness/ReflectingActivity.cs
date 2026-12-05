using System;
using System.Collections.Generic;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;

    public ReflectingActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on a time when you showed strength or resilience. Consider what you learned from that experience.")
    {
        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something difficult.",
            "Think of a time when you helped another person.",
            "Think of a time when you kept going after a setback.",
            "Think of a time when you did something you initially thought was impossible."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "What did you learn about yourself?",
            "Who else helped or encouraged you?",
            "What did you do that took courage?",
            "How did you feel before, during, and after?",
            "What might you do differently next time?",
            "How can you use what you learned in the future?",
            "What does this experience say about your values?"
        };
    }

    public override void Run()
    {
        DisplayStartingMessage();
        DisplayPrompt();
        ShowSpinner(4);

        DateTime end = DateTime.Now.AddSeconds(Duration);
        HashSet<string> askedQuestions = new HashSet<string>();

        while (DateTime.Now < end)
        {
            DisplayQuestions(askedQuestions, end);
        }

        DisplayEndingMessage();
    }

    public void DisplayPrompt()
    {
        Console.WriteLine("\n" + GetRandomPrompt());
    }

    public void DisplayQuestions(HashSet<string> askedQuestions, DateTime end)
    {
        string question = GetRandomQuestion(askedQuestions);
        Console.WriteLine("\n" + question);

        int secondsLeft = Math.Max(
            1, (int)Math.Ceiling((end - DateTime.Now).TotalSeconds));
        ShowSpinner(Math.Min(8, secondsLeft));
    }

    public string GetRandomQuestion(HashSet<string> askedQuestions)
    {
        List<string> availableQuestions = _questions.FindAll(
            question => !askedQuestions.Contains(question));

        if (availableQuestions.Count == 0)
        {
            askedQuestions.Clear();
            availableQuestions = new List<string>(_questions);
        }

        string question =
            availableQuestions[Random.Shared.Next(availableQuestions.Count)];
        askedQuestions.Add(question);

        return question;
    }

    public string GetRandomPrompt()
    {
        if (_prompts.Count == 0)
        {
            _prompts.Add("Recall a moment when you showed patience or kindness.");
        }

        int index = Random.Shared.Next(_prompts.Count);
        string prompt = _prompts[index];
        _prompts.RemoveAt(index);

        return prompt;
    }
}