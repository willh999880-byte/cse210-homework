using System;

class Program
{
    static void Main()
    {

        Activity activity1 = new Running(12.0);
        Activity activity2 = new Biking(300.0);
        Activity activity3 = new Swimming(400);
        List<Activity> activities = [];
        activities.Add(activity1);
        activities.Add(activity2);
        activities.Add(activity3);

        foreach(Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }

    }
}