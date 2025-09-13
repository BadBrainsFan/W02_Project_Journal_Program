// Entry.cs
using System;
using System.Collections.Generic;

public class Entry
{
    private static readonly List<string> Prompts = new List<string>
    {
        "Who was the most interesting person I interacted with today?",
        "What was the best part of my day?",
        "How did I see the hand of the Lord in my life today?",
        "What was the strongest emotion I felt today?",
        "If I had one thing I could do over today, what would it be?",
        "What are you most grateful for today?",
        "What is one thing you learned today?"
    };

    public string Date { get; set; }
    public string Prompt { get; set; }
    public string Response { get; set; }

    public void WriteEntry()
    {
        Date = DateTime.Now.ToShortDateString();
        Prompt = GetRandomPrompt();

        Console.WriteLine($"\nPrompt: {Prompt}");
        Console.Write("Your response: ");
        Response = Console.ReadLine();
        Console.WriteLine("Entry saved.");
    }

    public void Display()
    {
        Console.WriteLine($"\nDate: {Date}");
        Console.WriteLine($"Prompt: {Prompt}");
        Console.WriteLine($"Response: {Response}");
    }

    private string GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(Prompts.Count);
        return Prompts[index];
    }
}