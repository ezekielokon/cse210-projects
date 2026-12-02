using System;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing", "This activity will help you relax by walking you through breathinng in and out slowly. lear your mind and focus on your breathing.")
    {
    }

    protected override void performActivity()
    {
        while (IsTimeLeft())
        {
            Console.Write("\nBreath in... ");
            ShowCountDown(4);

            if (!IsTimeLeft()) break;

            Console.Write("\nBreath in... ");
            ShowCountDown(6);
        }
    }
}