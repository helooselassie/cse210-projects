// A bad habit to avoid. Each time you record it you lose points.
public class NegativeGoal : Goal
{
    private int _timesSlipped;

    public NegativeGoal(string name, string description, int penalty)
        : base(name, description, penalty)
    {
        _timesSlipped = 0;
    }

    public NegativeGoal(string name, string description, int penalty, int timesSlipped)
        : base(name, description, penalty)
    {
        _timesSlipped = timesSlipped;
    }

    public override int RecordEvent()
    {
        _timesSlipped++;
        return -_points;
    }

    // Like an eternal goal, there is no finish line for a habit.
    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {_shortName} ({_description}) -- Slipped {_timesSlipped} time(s), -{_points} each";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal|{_shortName}|{_description}|{_points}|{_timesSlipped}";
    }
}
