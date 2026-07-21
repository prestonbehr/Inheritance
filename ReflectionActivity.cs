using System;
using System.Collections.Generic;

class ReflectionActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private Random _random;

    public ReflectionActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times when you have shown strength"
        )
    {
        _prompts = new List<string>();

        _prompts.Add("Think of a time when you stood up for someone else");
        _prompts.Add("Think of a time when you did something difficult");
        _prompts.Add("Think of a time when you helped someone in need");
        _prompts.Add("Think of a time when you did something selfless");

        _questions = new List<string>();

        _questions.Add("Why was this experience meaningful to you?");
        _questions.Add("Have you ever done anything like this before?");
        _questions.Add("How did you get started?");
        _questions.Add("How did you feel when it was complete?");
        _questions.Add("What did you learn from this experience?");
        _questions.Add("What did you learn about yourself?");
        _questions.Add("How can you remember this experience in the future?");

        _random = new Random();
    }

    public string GetRandomPrompt()
    {
        int number = _random.Next(_prompts.Count);

        return _prompts[number];
    }

    public string GetRandomQuestion()
    {
        int number = _random.Next(_questions.Count);

        return _questions[number];
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("Think about this prompt");
        Console.WriteLine();

        Console.WriteLine(GetRandomPrompt());

        Console.WriteLine();
        Console.WriteLine("Press enter when you have something in mind");

        Console.ReadLine();

        Console.WriteLine();
        Console.WriteLine("Think about these questions");

        ShowSpinner(3);

        Console.WriteLine();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.WriteLine(GetRandomQuestion());

            ShowSpinner(5);

            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}