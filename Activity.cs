using System;
using System.Threading;

class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();

        Console.WriteLine("Welcome to the " + _name);
        Console.WriteLine();

        Console.WriteLine(_description);
        Console.WriteLine();

        Console.Write("How long in seconds would you like for your session? ");

        string answer = Console.ReadLine();

        _duration = int.Parse(answer);

        Console.Clear();

        Console.WriteLine("Get ready");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done");

        ShowSpinner(3);

        Console.WriteLine();
        Console.WriteLine("You completed " + _duration + " seconds of the " + _name);

        ShowSpinner(3);
    }

    public int GetDuration()
    {
        return _duration;
    }

    public void ShowSpinner(int seconds)
    {
        string[] spinner = new string[4];

        spinner[0] = "|";
        spinner[1] = "/";
        spinner[2] = "-";
        spinner[3] = "\\";

        DateTime endTime = DateTime.Now.AddSeconds(seconds);

        int number = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(spinner[number]);

            Thread.Sleep(250);

            Console.Write("\b \b");

            number = number + 1;

            if (number == 4)
            {
                number = 0;
            }
        }
    }

    public void ShowCountdown(int seconds)
    {
        for (int number = seconds; number > 0; number--)
        {
            Console.Write(number);

            Thread.Sleep(1000);

            Console.Write("\b \b");
        }
    }
}


