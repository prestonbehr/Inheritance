using System;
using System.Collections.Generic;

class ListingActivity : Activity
{
    private List<string> _prompts;
    private Random _random;

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you list good things in your life"
        )
    {
        _prompts = new List<string>();

        _prompts.Add("Who are people that you appreciate?");
        _prompts.Add("What are personal strengths of yours?");
        _prompts.Add("Who are people that you helped this week?");
        _prompts.Add("When have you felt the Holy Ghost this month?");
        _prompts.Add("Who are some of your personal heroes?");

        _random = new Random();
    }

    public string GetRandomPrompt()
    {
        int number = _random.Next(_prompts.Count);

        return _prompts[number];
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("List as many answers as you can");
        Console.WriteLine();

        Console.WriteLine(GetRandomPrompt());

        Console.WriteLine();
        Console.Write("You may begin in ");

        ShowCountdown(5);

        Console.WriteLine();
        Console.WriteLine();

        int count = 0;

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");

            string answer = Console.ReadLine();

            count = count + 1;
        }

        Console.WriteLine();
        Console.WriteLine("You listed " + count + " items");

        DisplayEndingMessage();
    }
}