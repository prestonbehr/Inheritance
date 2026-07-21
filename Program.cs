using System;

class Program
{
    static void Main(string[] args)
    {
        // I exceeded the requirements by keeping track of how many
        // activities the user completed

        string choice = "";
        int completed = 0;

        while (choice != "4")
        {
            Console.Clear();

            Console.WriteLine("Menu Options");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflection activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");
            Console.Write("Choose an option: ");

            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity activity = new BreathingActivity();

                activity.Run();

                completed = completed + 1;
            }
            else if (choice == "2")
            {
                ReflectionActivity activity = new ReflectionActivity();

                activity.Run();

                completed = completed + 1;
            }
            else if (choice == "3")
            {
                ListingActivity activity = new ListingActivity();

                activity.Run();

                completed = completed + 1;
            }
            else if (choice == "4")
            {
                Console.WriteLine();
                Console.WriteLine("You completed " + completed + " activities");
                Console.WriteLine("Goodbye");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Please choose a number from 1 to 4");
                Console.ReadLine();
            }
        }
    }
}