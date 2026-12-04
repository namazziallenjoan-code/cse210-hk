using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public int GetScore()
    {
        return _score;
    }

    public int GetLevel()
    {
        return (_score / 1000) + 1;
    }

    public void DisplayGoals()
    {
        Console.WriteLine("\nYour Goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void RecordEvent(int goalIndex)
    {
        if (goalIndex >= 0 && goalIndex < _goals.Count)
        {
            int pointsEarned = _goals[goalIndex].RecordEvent();

            _score += pointsEarned;

            Console.WriteLine($"Congratulations! You earned {pointsEarned} points!");
            Console.WriteLine($"Your total score is {_score}.");
        }
        else
        {
            Console.WriteLine("Invalid goal number.");
        }
    }

    public int GetGoalCount()
    {
        return _goals.Count;
    }

    public void SaveGoals(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine($"SCORE|{_score}");

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Your goals and progress have been saved!");
    }

    public void LoadGoals(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("No saved goals were found.");
            return;
        }

        _goals.Clear();
        _score = 0;

        string[] lines = File.ReadAllLines(filename);

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');

            if (parts.Length < 2)
            {
                continue;
            }

            if (parts[0] == "SCORE")
            {
                int.TryParse(parts[1], out _score);
            }
            else
            {
                Goal goal = CreateGoalFromString(parts);

                if (goal != null)
                {
                    _goals.Add(goal);
                }
            }
        }

        Console.WriteLine("Your goals and progress have been loaded!");
    }

    private Goal CreateGoalFromString(string[] parts)
    {
        if (parts.Length < 5)
        {
            return null;
        }

        string type = parts[0];
        string name = parts[1];
        string description = parts[2];

        if (!int.TryParse(parts[3], out int points))
        {
            return null;
        }

        switch (type)
        {
            case "SimpleGoal":
                SimpleGoal simpleGoal = new SimpleGoal(
                    name, description, points);

                if (bool.TryParse(parts[4], out bool isComplete) && isComplete)
                {
                    simpleGoal.RecordEvent();
                }

                return simpleGoal;

            case "EternalGoal":
                EternalGoal eternalGoal = new EternalGoal(
                    name, description, points);

                if (int.TryParse(parts[4], out int eternalCount))
                {
                    for (int i = 0; i < eternalCount; i++)
                    {
                        eternalGoal.RecordEvent();
                    }
                }

                return eternalGoal;

            case "ChecklistGoal":
                if (parts.Length < 7)
                {
                    return null;
                }

                if (!int.TryParse(parts[5], out int target) ||
                    !int.TryParse(parts[6], out int bonus))
                {
                    return null;
                }

                ChecklistGoal checklistGoal = new ChecklistGoal(
                    name, description, points, target, bonus);

                if (int.TryParse(parts[4], out int completedCount))
                {
                    for (int i = 0; i < completedCount; i++)
                    {
                        checklistGoal.RecordEvent();
                    }
                }

                return checklistGoal;

            default:
                return null;
        }
    }
}