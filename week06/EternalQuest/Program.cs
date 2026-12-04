using System;

// How this program goes beyond the core requirements:
//
// 1. Levels. Every 1000 points moves you up a level, and each level has a
//    title (from Wandering Pilgrim up to Ninja Unicorn). The level shows
//    with your score, and you get a "LEVEL UP" message when you cross a line.
//
// 2. Negative goals. NegativeGoal is a fourth kind of goal for habits you
//    want to break. Recording one costs points (the score never drops
//    below zero), it counts how many times you slipped, and it can lose
//    you a level. It shows as [!] in the goal list.
//
// 3. Safer saving and loading. Bad numbers are asked for again instead of
//    crashing, and a damaged save file is rejected without erasing the
//    goals you already have in memory.

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the EternalQuest Project.");

        GoalManager manager = new GoalManager();
        manager.Start();

        Console.WriteLine("Keep going. See you next time.");
    }
}