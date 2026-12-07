using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonusPoints) : base(name, description, points)
    {
        _target = targetCount;
        _amountCompleted = 0;
        _bonus = bonusPoints;
    }

    public ChecklistGoal(string name, string description, int points, int targetCount, int amountCompleted, int bonusPoints) : base(name, description, points)
    {
        _target = targetCount;
        _amountCompleted = amountCompleted;
        _bonus = bonusPoints;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }
        _amountCompleted++;
        int earned = GetPoints();
        if (IsComplete())
        {
            earned += _bonus;
            Console.WriteLine($" Bonus! You finished '{GetName()}' and earned {_bonus} extra points!");
            
        }
        return earned;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }
    
 public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- completed {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_target}|{_amountCompleted}|{_bonus}";
    }

   
}