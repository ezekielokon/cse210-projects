using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities  = new List<Activity>();

        activities.Add(new Running(DateTime.Today.AddDays(-2), 30, 4.8)); 
        activities.Add(new Cycling(DateTime.Today.AddDays(-1), 45, 20.0));
        activities.Add(new Swimming(DateTime.Today, 40, 20));

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        } 
    }
}