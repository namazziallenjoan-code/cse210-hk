using System;

class Program
{
    static void Main(string[] args)
    {
       // Creativity and exceeding requirements:
       // 1. A level system allows users to advance every time they earn
       //    another 1,000 points.
       // 2. Motivational messages encourage users to continue working
       //    towards their personal and spiritual goals.
       // 3. The program validates positive number inputs to prevent
       //    invalid goal values.
       // 4. Users can view their score and current level at any time.
          GoalManager manager = new GoalManager();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("       ETERNAL QUEST PROGRAM");
            Console.WriteLine("================================");

            Console.WriteLine($"Score: {manager.GetScore()} points");
            Console.WriteLine($"Level: {manager.GetLevel()}");

            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Create a new goal");
            Console.WriteLine("2. Record an event");
            Console.WriteLine("3. Display goals");
            Console.WriteLine("4. Save goals");
            Console.WriteLine("5. Load goals");
            Console.WriteLine("6. View score and level");
            Console.WriteLine("7. Exit");

            Console.Write("\nSelect an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    break;

                case "2":
                    RecordEvent(manager);
                    break;

                case "3":
                    manager.DisplayGoals();
                    break;

                case "4":
                    manager.SaveGoals("goals.txt");
                    break;

                case "5":
                    manager.LoadGoals("goals.txt");
                    break;

                case "6":
                    DisplayScore(manager);
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Thank you for using Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nChoose a goal type:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Enter your choice: ");
        string type = Console.ReadLine();

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter goal description: ");
        string description = Console.ReadLine();

        int points = ReadPositiveInteger("Enter points for this goal: ");

        switch (type)
        {
            case "1":
                SimpleGoal simpleGoal =
                    new SimpleGoal(name, description, points);

                manager.AddGoal(simpleGoal);
                Console.WriteLine("Simple goal created successfully!");
                break;

            case "2":
                EternalGoal eternalGoal =
                    new EternalGoal(name, description, points);

                manager.AddGoal(eternalGoal);
                Console.WriteLine("Eternal goal created successfully!");
                break;

            case "3":
                int target = ReadPositiveInteger(
                    "Enter the number of times to complete this goal: ");

                int bonus = ReadPositiveInteger(
                    "Enter the completion bonus points: ");

                ChecklistGoal checklistGoal =
                    new ChecklistGoal(name, description, points, target, bonus);

                manager.AddGoal(checklistGoal);
                Console.WriteLine("Checklist goal created successfully!");
                break;

            default:
                Console.WriteLine("Invalid goal type.");
                break;
        }
    }

    static void RecordEvent(GoalManager manager)
    {
        if (manager.GetGoalCount() == 0)
        {
            Console.WriteLine("You have no goals to record yet.");
            return;
        }

        manager.DisplayGoals();

        int goalNumber = ReadPositiveInteger(
            "\nEnter the goal number you accomplished: ");

        manager.RecordEvent(goalNumber - 1);
    }

    static void DisplayScore(GoalManager manager)
    {
        Console.WriteLine("\n===== YOUR ACHIEVEMENTS =====");
        Console.WriteLine($"Total Points: {manager.GetScore()}");
        Console.WriteLine($"Current Level: {manager.GetLevel()}");
        Console.WriteLine("Keep working towards your eternal goals!");
    }

    static int ReadPositiveInteger(string message)
    {
        int number;

        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            if (int.TryParse(input, out number) && number > 0)
            {
                return number;
            }

            Console.WriteLine("Please enter a positive whole number.");
        }
    }
    
}