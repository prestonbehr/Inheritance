using System;

class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly"
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.Write("Breathe in ");

            ShowCountdown(4);

            Console.WriteLine();

            if (DateTime.Now < endTime)
            {
                Console.Write("Breathe out ");

                ShowCountdown(4);

                Console.WriteLine();
            }
        }

        DisplayEndingMessage();
    }
}