using System;

/*
 Exceeding the requirements:
 1. No prompt or question repeats until all of them have been used once in the
    session. The UniquePicker class handles this for the Reflecting and Listing
    activities. The activity objects are created once at startup so the picker
    remembers what was already used while the menu keeps running.
 2. Every finished activity is saved to activity_log.txt by the ActivityLog class.
    The file is loaded when the program starts, and menu option 4 shows each
    session plus the total number of sessions and time spent.
*/

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Mindfulness Project.");


        BreathingActivity breathing = new BreathingActivity();
        ReflectingActivity reflecting = new ReflectingActivity();
        ListingActivity listing = new ListingActivity();
        ActivityLog log = new ActivityLog("activity_log.txt");

        string choice = "";
        while (choice != "5")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity log");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    breathing.Run();
                    log.Record(breathing.GetName(), breathing.GetDuration());
                    break;
                case "2":
                    reflecting.Run();
                    log.Record(reflecting.GetName(), reflecting.GetDuration());
                    break;
                case "3":
                    listing.Run();
                    log.Record(listing.GetName(), listing.GetDuration());
                    break;
                case "4":
                    log.Display();
                    Console.WriteLine();
                    Console.Write("Press enter to go back to the menu.");
                    Console.ReadLine();
                    break;
                case "5":
                    break;
                default:
                    Console.Write("That isn't one of the options. Press enter to try again.");
                    Console.ReadLine();
                    break;
            }
        }


    }
}