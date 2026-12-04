public abstract class Goal
{
    protected string _shortName;
    protected string _description;
    protected int _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }

    // Returns the points earned (can be negative for a NegativeGoal).
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    // Text written to the save file. Starts with the class name so
    // GoalManager knows which kind of goal to rebuild on load.
    public abstract string GetStringRepresentation();

    // Most goals look the same in the list, so ChecklistGoal is the only
    // one that overrides this.
    public virtual string GetDetailsString()
    {
        string box = IsComplete() ? "[X]" : "[ ]";
        return $"{box} {_shortName} ({_description})";
    }
}
