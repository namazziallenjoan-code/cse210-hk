using System;

class Program
{
    static void Main(string[] args)
    {
         // Creativity features:
    // 1. Tracks how many times each activity is completed.
    // 2. Tracks the total mindfulness time.
    // 3. Uses randomized prompts and questions without repetition
    //    until all available prompts or questions have been used.
    // 4. Includes spinner and countdown animations.
    // 5. Displays a session summary when the user exits.

    int choice = 0;

    int breathingCount = 0;
    int reflectionCount = 0;
    int listingCount = 0;

    int totalTime = 0;

    Console.WriteLine("Welcome to the Mindfulness Program!");
    Console.WriteLine("Take a moment to relax and improve your well-being.");
        
    while (choice != 4)
    {
        Console.WriteLine();
        Console.WriteLine("Menu Options:");
        Console.WriteLine("1. Start Breathing Activity");
        Console.WriteLine("2. Start Reflection Activity");
        Console.WriteLine("3. Start Listing Activity");
        Console.WriteLine("4. Quit");
        Console.Write("Select a choice from the menu: ");

        if (!int.TryParse(Console.ReadLine(), out choice))
        {
            Console.WriteLine("Please enter a valid number.");
            continue;
        }

        switch (choice)
        {
            case 1:
            {
                BreathingActivity activity = new BreathingActivity();
                activity.Run();

                breathingCount++;
                totalTime += GetActivityDuration();

                break;
            }

            case 2:
            {
                ReflectionActivity activity = new ReflectionActivity();
                activity.Run();

                reflectionCount++;
                totalTime += GetActivityDuration();

                break;
            }

            case 3:
            {
                ListingActivity activity = new ListingActivity();
                activity.Run();

                listingCount++;
                totalTime += activity.GetDuration();

                break;
            }

            case 4:
                Console.WriteLine();
                Console.WriteLine("Thank you for using the Mindfulness Program!");
                break;

            default:
                Console.WriteLine("Invalid choice. Please select 1, 2, 3, or 4.");
                break;
        }
    }

    Console.WriteLine();
    Console.WriteLine("========== SESSION SUMMARY ==========");
    Console.WriteLine($"Breathing activities completed: {breathingCount}");
    Console.WriteLine($"Reflection activities completed: {reflectionCount}");
    Console.WriteLine($"Listing activities completed: {listingCount}");
    Console.WriteLine($"Total activities completed: {breathingCount + reflectionCount + listingCount}");
    Console.WriteLine($"Total mindfulness time: {totalTime} seconds");
    Console.WriteLine("=====================================");
    Console.WriteLine("Have a wonderful day!");
}

    // Stores the duration of the most recently completed activity.
    // This value is entered by the user when the activity starts.
    static int GetActivityDuration()
    {
        Console.Write("Enter the duration you used for the completed activity: ");

        int duration;

        while (!int.TryParse(Console.ReadLine(), out duration) || duration <= 0)
        {
            Console.Write("Please enter a valid duration: ");
        }

        return duration;
    }
}

