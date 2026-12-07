using System;

class Program
{
    static void Main(string[] args)
    {
        // Create a list to store all activities
        List<Activity> activities = new List<Activity>();

        // Create a running activity
        Running running = new Running(
            new DateTime(2026, 11, 3), 30, 5.0);

        // Create a cycling activity
        Cycling cycling = new Cycling(
            new DateTime(2026, 11, 4), 45, 20.0);

        // Create a swimming activity
        Swimming swimming = new Swimming(
            new DateTime(2026, 11, 5), 40, 30);

        // Add all activities to the same list
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display the summary of each activity
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}