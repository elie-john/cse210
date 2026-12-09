
namespace EternalQuest;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(
        string shortName,
        string description,
        int points,
        int target,
        int bonus,
        int amountCompleted = 0)
        : base(shortName, description, points)
    {
        if (target <= 0)
        {
            throw new ArgumentException("Target must be greater than zero.");
        }

        if (bonus < 0)
        {
            throw new ArgumentException("Bonus cannot be negative.");
        }

        if (amountCompleted < 0 || amountCompleted > target)
        {
            throw new ArgumentException("Invalid completion progress.");
        }

        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _amountCompleted++;

        int earnedPoints = Points;

        if (_amountCompleted == _target)
        {
            earnedPoints += _bonus;
        }

        return earnedPoints;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";

        return $"{status} {ShortName} ({Description}) " +
               $"Completed {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{ShortName}|{Description}|{Points}|" +
               $"{_target}|{_bonus}|{_amountCompleted}";
    }
}
