// Exceeded requirements: Added a log that tracks how many times each activity was performed during the session and displays the totals when the user quits.using System;
using System;
class Program
{
    static int _breathingCount = 0;
    static int _reflectingCount = 0;
    static int _listingCount = 0;

    static void Main(string[] args)
    {
        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();
                    _breathingCount++;
                    break;
                case "2":
                    ReflectingActivity reflecting = new ReflectingActivity();
                    reflecting.Run();
                    _reflectingCount++;
                    break;
                case "3":
                    ListingActivity listing = new ListingActivity();
                    listing.Run();
                    _listingCount++;
                    break;
                case "4":
                    ShowLog();
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    Thread.Sleep(2000);
                    break;
            }
        }
    }

    static void ShowLog()
    {
        Console.WriteLine();
        Console.WriteLine("Activity Log:");
        Console.WriteLine($"Breathing Activity: {_breathingCount} time(s)");
        Console.WriteLine($"Reflecting Activity: {_reflectingCount} time(s)");
        Console.WriteLine($"Listing Activity: {_listingCount} time(s)");
        Console.WriteLine();
    }
}