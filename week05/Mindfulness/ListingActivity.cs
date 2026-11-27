using System;
using System.Collections.Generic;
using System.Threading;

public class ListingActivity : Activity
{
    private UniquePicker _promptPicker;

    public ListingActivity()
        : base("Listing Activity",
               "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _promptPicker = new UniquePicker(new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        });
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {_promptPicker.Next()} ---");
        Console.WriteLine();
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        int itemCount = CollectItems(endTime);

        Console.WriteLine();
        Console.WriteLine($"You listed {itemCount} items!");

        DisplayEndingMessage();
    }

    // Reads keys one at a time instead of using ReadLine, because ReadLine
    // would keep waiting for Enter after the time is up
    private int CollectItems(DateTime endTime)
    {
        // Throw away anything typed during the countdown
        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }

        int itemCount = 0;
        string currentItem = "";
        Console.Write("> ");

        while (DateTime.Now < endTime)
        {
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(50);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                if (!string.IsNullOrWhiteSpace(currentItem))
                {
                    itemCount++;
                }
                currentItem = "";

                if (DateTime.Now < endTime)
                {
                    Console.Write("> ");
                }
            }
            else if (key.Key == ConsoleKey.Backspace)
            {
                if (currentItem.Length > 0)
                {
                    currentItem = currentItem.Substring(0, currentItem.Length - 1);
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                currentItem += key.KeyChar;
                Console.Write(key.KeyChar);
            }
        }

        // An item typed but not yet submitted when time ran out still counts
        if (!string.IsNullOrWhiteSpace(currentItem))
        {
            itemCount++;
            Console.WriteLine();
        }

        return itemCount;
    }
}