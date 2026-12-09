
using System;
using System.Globalization;

public abstract class Activity
{
    private DateTime _date;
    private int _length;

    public Activity(DateTime date, int length)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        _date = date;
        _length = length;
    }

    public DateTime GetDate()
    {
        return _date;
    }

    public int GetLength()
    {
        return _length;
    }

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public string GetSummary()
    {
        string date = _date.ToString(
            "dd MMM yyyy",
            CultureInfo.InvariantCulture
        );

        return $"{date} {GetType().Name} ({_length} min): " +
               $"Distance {GetDistance().ToString("F1", CultureInfo.InvariantCulture)} km, " +
               $"Speed {GetSpeed().ToString("F1", CultureInfo.InvariantCulture)} kph, " +
               $"Pace: {GetPace().ToString("F1", CultureInfo.InvariantCulture)} min per km";
    }
}
