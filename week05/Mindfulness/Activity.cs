using System;
using System.Threading;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetDuration()
    {
        return _duration;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        _duration = AskForDuration();

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(4);
        Console.WriteLine();
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!");
        ShowSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
        ShowSpinner(4);
    }

    // Backspaces erase each frame so the spinner stays on one spot
    protected void ShowSpinner(int seconds)
    {
        string[] frames = { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int frameIndex = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(frames[frameIndex]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            frameIndex = (frameIndex + 1) % frames.Length;
        }
    }

    protected void ShowCountDown(int seconds)
    {
        for (int number = seconds; number > 0; number--)
        {
            string text = number.ToString();
            Console.Write(text);
            Thread.Sleep(1000);

            // Erase every digit, in case the number is more than one character
            for (int i = 0; i < text.Length; i++)
            {
                Console.Write("\b \b");
            }
        }
    }

    // Whole seconds left until endTime, never below zero
    protected int GetSecondsLeft(DateTime endTime)
    {
        double secondsLeft = (endTime - DateTime.Now).TotalSeconds;
        return Math.Max(0, (int)Math.Ceiling(secondsLeft));
    }

    private int AskForDuration()
    {
        int seconds;
        Console.Write("How long, in seconds, would you like for your session? ");

        while (!int.TryParse(Console.ReadLine(), out seconds) || seconds <= 0)
        {
            Console.Write("Please enter a whole number greater than zero: ");
        }

        return seconds;
    }
}