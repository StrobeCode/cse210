using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Running running = new Running("12 Dec 2026", 30, 3.0);

        Cycling cycling = new Cycling("12 Dec 2026", 45, 15.0);

        Swimming swimming = new Swimming("12 Dec 2026", 30, 40);

        List<Activity> activities = new List<Activity>();

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        int totalMinutes = 0;
        double totalDistance = 0;

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());

            totalMinutes += activity.GetMinutes();
            totalDistance += activity.GetDistance();
        }

        // Additional workout summary to exceed requirements
        Console.WriteLine();
        Console.WriteLine("----- Total Workout Summary -----");
        Console.WriteLine($"Total Activities: {activities.Count}");
        Console.WriteLine($"Total Time: {totalMinutes} minutes");
        Console.WriteLine($"Total Distance: {totalDistance:F1} miles");
    }
}