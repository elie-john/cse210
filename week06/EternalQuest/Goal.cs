
namespace EternalQuest;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public string ShortName
    {
        get { return _shortName; }
    }

    public string Description
    {
        get { return _description; }
    }

    public int Points
    {
        get { return _points; }
    }

    public Goal(string shortName, string description, int points)
    {
        if (string.IsNullOrWhiteSpace(shortName))
        {
            throw new ArgumentException("Goal name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be empty.");
        }

        if (points < 0)
        {
            throw new ArgumentException("Points cannot be negative.");
        }

        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public abstract int RecordEvent();

    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        return $"{_shortName}: {_description}";
    }

    public abstract string GetStringRepresentation();
}
