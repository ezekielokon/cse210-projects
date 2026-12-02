using System;

public abstract class Activity
{
    private string _name;
    private string _description;
    private int _duration;
    private DateTime _endTime;

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public string GetName()
    {
        return _name;
    }

    protected int GetDuration()
    {
        return _duration;
    }

    protected bool IsTimeLeft()
    {
        return DateTime.Now < _endTime;
    }

    public void Run()
    {
        DisplayStartingMessage();
        _endTime = DateTime.Now.AddSeconds(_duration);
        performActivity();
        DisplayEndingMessage();
    }

    protected abstract void performActivity();

    private void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name} Activity. \n ");

        _duration = AskForDuration();

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(5);
        Console.WriteLine();
    }

    private int AskForDuration()
    {
        int seconds;
        Console.Write("How long, in seconds, would you like for your session?");
        while (!int.TryParse(Console.ReadLine(), out seconds) || seconds <= 0)
        {
            Console.Write("Please enter a whole number greater than 0:");
        }
        return seconds;
    }

    private void DisplayEndingMessage()
    {
        Console.WriteLine("\n\nWell done!");
        ShowSpinner(3);
        Console.WriteLine($"\nYou have completed another {_duration} seconds of the {_name} Activity.");
        ShowSpinner(4);
    }

    protected void ShowSpinner(int seconds)
    {
        string[] frames = { "|", "/", "_", "\\"};
        DateTime end = DateTime.Now.AddSeconds(seconds);
        int i = 0;

        while (DateTime.Now < end)
        {
            Console.Write(frames[i]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            i = (i + 1) % frames.Length;
        }
    }

    protected void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            string text = i.ToString();
            Console.Write(text);
            Thread.Sleep(1000);
            Console.Write(new string('\b', text.Length) + new string(' ', text.Length) + new string('\b', text.Length));
        }
    }

}