using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>
        {
            new BreathingActivity(),
            new ReflectionActivity(),
            new ListingActivity()
        };

        Dictionary<string, int> log = new Dictionary<string, int>();
        foreach (Activity a in activities)
        {
            log[a.GetName()] = 0;
        }

        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine(" 1. Start breathing activity");
            Console.WriteLine(" 2. Start reflecting activity");
            Console.WriteLine(" 3. Start listing activity");
            Console.WriteLine(" 4. Show session");
            Console.WriteLine(" 5. Quit");
            Console.Write("Select a choice from the menu:");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                case "2":
                case "3":
                    Activity selected = activities[int.Parse(choice) - 1];
                    selected.Run();
                    log[selected.GetName()]++;
                    break;
                case "4":
                Console.WriteLine("\nSession log:");
                foreach (var entry in log)
                {
                    Console.WriteLine($" {entry.Key}: {entry.Value} time(s)");
                }
                Console.WriteLine("\nPress Enter to return to the menu.");
                Console.ReadLine();
                break;

                case "5":
                    running = false;
                    break;
            }
        }
    }
}