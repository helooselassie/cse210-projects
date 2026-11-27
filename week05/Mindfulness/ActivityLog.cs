using System;
using System.Collections.Generic;
using System.IO;

// Keeps a record of finished activities in a text file, one line per session
public class ActivityLog
{
    private string _filePath;
    private List<string> _entries = new List<string>();

    public ActivityLog(string filePath)
    {
        _filePath = filePath;

        if (File.Exists(_filePath))
        {
            _entries = new List<string>(File.ReadAllLines(_filePath));
        }
    }

    public void Record(string activityName, int seconds)
    {
        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm}|{activityName}|{seconds}";
        _entries.Add(entry);

        try
        {
            File.AppendAllLines(_filePath, new[] { entry });
        }
        catch (IOException)
        {
            Console.WriteLine("Could not save to the log file, but it will still show this session.");
        }
    }

    public void Display()
    {
        Console.Clear();
        Console.WriteLine("Activity log");
        Console.WriteLine();

        int sessionCount = 0;
        int totalSeconds = 0;

        foreach (string entry in _entries)
        {
            string[] parts = entry.Split('|');
            if (parts.Length != 3 || !int.TryParse(parts[2], out int seconds))
            {
                continue;
            }

            Console.WriteLine($"{parts[0]}  {parts[1]}  ({seconds} seconds)");
            sessionCount++;
            totalSeconds += seconds;
        }

        if (sessionCount == 0)
        {
            Console.WriteLine("No activities logged yet.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{sessionCount} sessions, {totalSeconds / 60} minutes {totalSeconds % 60} seconds in total.");
    }
}