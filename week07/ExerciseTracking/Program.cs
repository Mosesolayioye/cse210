using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        // Create one of each activity
        Running run = new Running(new DateTime(2022, 11, 3), 30, 3.0);
        Cycling bike = new Cycling(new DateTime(2022, 11, 3), 30, 12.0);
        Swimming swim = new Swimming(new DateTime(2022, 11, 3), 30, 20);

        // Add them to the same list
        activities.Add(run);
        activities.Add(bike);
        activities.Add(swim);

        // Display summary for each
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}