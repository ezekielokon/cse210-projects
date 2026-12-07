using System;


public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    private static readonly string[] Titles =
    {
        "The Eternal Quest",
        "The Never ending Journey",
        "The Infinite Adventure",
        "The Endless Odyssey",
        "The Perpetual Challenge",
        "Valiant Warrior",
    };

    private int GetLevel()
    {
        return Math.Max(1, _score / 1000);
    }

    private string GetTitle()
    {
       int index = Math.Min(GetLevel() - 1, Titles.Length - 1);
       return Titles[index];
    }

    public void Start()
    {
        int choice = 0;
        while (choice != 6)
        {
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Option:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Select a choice from the menu: ");
           
           if (!int.TryParse(Console.ReadLine(), out choice)) choice = 0;
 
            switch (choice)
            {
                case 1:
                    CreateGoal();
                    break;
                case 2:
                    ListGoals();
                    break;
                case 3:
                    SaveGoals();
                    break;
                case 4:
                    LoadGoals();
                    break;
                case 5:
                    RecordEvent();
                    break;
                case 6:
                    Console.WriteLine("Exiting the program.");
                    break;
                default:
                    Console.WriteLine("Please choose 1-6.");
                    break;
            }
        }
    }

    private void DisplayPlayerInfo()
    {
        Console.WriteLine($"\n=== You have {_score} points level {GetLevel()}:{GetTitle()}===");
    }

    private void CreateGoal()
{
    Console.WriteLine("The types of Goals are:");
    Console.WriteLine("  1. Simple Goal");
    Console.WriteLine("  2. Eternal Goal");
    Console.WriteLine("  3. Checklist Goal");
    Console.Write("Which type of goal would you like to create? ");
    string choice = Console.ReadLine();

    // Add the three prompts here, before the switch
    Console.Write("What is the name of your goal? ");
    string name = Console.ReadLine();

    Console.Write("What is a short description of it? ");
    string description = Console.ReadLine();

    Console.Write("What is the amount of points associated with this goal? ");
    int points = int.Parse(Console.ReadLine());

    switch (choice)
    {
        case "1":
            _goals.Add(new SimpleGoal(name, description, points));
            break;

        case "2":
            _goals.Add(new EternalGoal(name, description, points));
            break;

        case "3":
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
            break;
    

            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                break;
            default:
                Console.WriteLine("Unknown goal type. Goal not created.");
                return;
    }


       Console.WriteLine("Goal created!");
}
    private void ListGoals()
    {
        Console.WriteLine("\nYour goals:");
        if (_goals.Count == 0)
        {
            Console.WriteLine("None yet");
            return;
        }
        for (int i = 0; i < _goals.Count; i++)
        {
    
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal first");
            return;
        }

        ListGoals();
        int number = AskForNumber("Which goal did you accomplish?");
        if (number < 1 || number > _goals.Count)
        {
            Console.WriteLine("That goal doesn't exist.");
            return;
        }

        int oldLevel = GetLevel();

        int earned = _goals[number - 1].RecordEvent();
        _score += earned;

        if (earned >= 0)
        Console.WriteLine($"Congratulations! You earned {earned} points!");
        else
        Console.WriteLine($"Oh no! You lost {Math.Abs(earned)} points. Keep trying!");

        if (GetLevel() > oldLevel)
        Console.WriteLine($"Level Up! ou are now Level {GetLevel()}: {GetTitle()}");
    
    }

    private void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goal saved.");
    }

    private void LoadGoals()
    {
        Console.Write("What is the filename for the goal file?");
        string filename = Console.ReadLine();
        
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i =  1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            string type = parts[0];
            string name = parts[1];
            string description = parts[2];
            int points = int.Parse(parts[3]);

            switch (type)
            {
                case "SimpleGoal":
                     _goals.Add(new SimpleGoal(name, description, points, bool.Parse(parts[4])));
                break;
                case "EternalGoal":
                     _goals.Add(new EternalGoal(name, description, points));
                break;
                case "ChecklistGoal":
                     _goals.Add(new ChecklistGoal(name, description, points, 
                        int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6])));
                break;
                 case "NegativeGoal":
                    _goals.Add(new NegativeGoal(name, description, points));
                break;
            }
        }
        Console.WriteLine("Goals loaded.");
    }

    private int AskForNumber(string prompt)
    {
        int number;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Please enter a whole number: ");
        }
        return number;

    }
             
}
