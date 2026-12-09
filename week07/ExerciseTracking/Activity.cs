using System;

public abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    public DateTime GetDate()
    {
        return _date;
    }

    public int GetMinutes()
    {
        return _minutes;
    }

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public string GetSummary()
    {
        string date = _date.ToString("dd MMM yyyy");
        string activityName = GetType().Name;

        return $"{date} {activityName} ({_minutes} min) - " +
            $"Distance {GetDistance():F1} miles, " +
            $"Speed {GetSpeed():F1} mph, " +
            $"Pace: {GetPace():F2} min per mile";
    }
}
