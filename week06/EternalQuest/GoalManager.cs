public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    private const int PointsPerLevel = 1000;
    private static readonly string[] _levelTitles =
    {
        "Wandering Pilgrim",
        "Steady Walker",
        "Faithful Traveler",
        "Determined Climber",
        "Valiant Seeker",
        "Ninja Unicorn"
    };

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please pick a number from 1 to 6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {GetLevel()}: {GetLevelTitle()}");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (a habit you want to lose)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine() ?? "";

        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            Console.WriteLine("That isn't one of the goal types.");
            return;
        }

        string name = AskForText("What is the name of your goal? ");
        string description = AskForText("What is a short description of it? ");

        if (type == "1")
        {
            int points = AskForNumber("What is the amount of points associated with this goal? ");
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            int points = AskForNumber("What is the amount of points associated with this goal? ");
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            int points = AskForNumber("What is the amount of points for each time you do it? ");
            int target = AskForNumber("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = AskForNumber("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
        {
            int penalty = AskForNumber("How many points do you lose each time you slip? ");
            _goals.Add(new NegativeGoal(name, description, penalty));
        }

        Console.WriteLine("Goal added.");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal first, then you can record progress on it.");
            return;
        }

        ListGoalNames();
        int choice = AskForNumber("Which goal did you accomplish? ");

        if (choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("There is no goal with that number.");
            return;
        }

        Goal goal = _goals[choice - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("That goal is already complete, so no points this time.");
            return;
        }

        int levelBefore = GetLevel();
        int earned = goal.RecordEvent();

        // Don't let a bad habit push the score below zero.
        _score = Math.Max(0, _score + earned);

        if (earned >= 0)
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points.");
        }
        else
        {
            Console.WriteLine($"Oof. You lost {-earned} points. Tomorrow is a new day.");
        }

        Console.WriteLine($"You now have {_score} points.");

        if (GetLevel() > levelBefore)
        {
            Console.WriteLine($"*** LEVEL UP! You are now level {GetLevel()}: {GetLevelTitle()} ***");
        }
        else if (GetLevel() < levelBefore)
        {
            Console.WriteLine($"You dropped back to level {GetLevel()}: {GetLevelTitle()}.");
        }
    }

    public void SaveGoals()
    {
        string fileName = AskForText("What is the filename for the goal file? ");

        try
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine(_score);
                foreach (Goal goal in _goals)
                {
                    writer.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine($"Saved {_goals.Count} goal(s) to {fileName}.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Couldn't save the file: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Couldn't save the file: {ex.Message}");
        }
    }

    public void LoadGoals()
    {
        string fileName = AskForText("What is the filename for the goal file? ");

        if (!File.Exists(fileName))
        {
            Console.WriteLine("That file doesn't exist.");
            return;
        }

        string[] lines = File.ReadAllLines(fileName);

        if (lines.Length == 0 || !int.TryParse(lines[0], out int loadedScore))
        {
            Console.WriteLine("That file doesn't look like a goal file.");
            return;
        }

        // Build into a temporary list so a bad file can't wipe out current goals.
        List<Goal> loadedGoals = new List<Goal>();

        for (int i = 1; i < lines.Length; i++)
        {
            Goal? goal = ParseGoal(lines[i]);

            if (goal == null)
            {
                Console.WriteLine($"Line {i + 1} could not be read, so nothing was loaded.");
                return;
            }

            loadedGoals.Add(goal);
        }

        _score = loadedScore;
        _goals = loadedGoals;
        Console.WriteLine($"Loaded {_goals.Count} goal(s).");
    }

    private Goal? ParseGoal(string line)
    {
        string[] parts = line.Split('|');

        try
        {
            switch (parts[0])
            {
                case "SimpleGoal":
                    return new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]), bool.Parse(parts[4]));
                case "EternalGoal":
                    return new EternalGoal(parts[1], parts[2], int.Parse(parts[3]));
                case "ChecklistGoal":
                    return new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]),
                        int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]));
                case "NegativeGoal":
                    return new NegativeGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]));
                default:
                    return null;
            }
        }
        catch (FormatException)
        {
            return null;
        }
        catch (IndexOutOfRangeException)
        {
            return null;
        }
    }

    private int GetLevel()
    {
        return _score / PointsPerLevel + 1;
    }

    private string GetLevelTitle()
    {
        int index = Math.Min(GetLevel() - 1, _levelTitles.Length - 1);
        return _levelTitles[index];
    }

    private string AskForText(string prompt)
    {
        Console.Write(prompt);
        string text = (Console.ReadLine() ?? "").Trim();

        // The save file uses | as a separator, so keep it out of user text.
        return text.Replace('|', '/');
    }

    private int AskForNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out int number) && number >= 0)
            {
                return number;
            }

            Console.WriteLine("Please enter a whole number, zero or higher.");
        }
    }
}
