using System;
using System.Collections.Generic;

public class HistoryManager
{
    private readonly List<string> _history = new();

    public void AddRecord(string operation, double result)
    {
        string record = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss} → {operation} = {result}";
        _history.Add(record);
    }

    public void ShowHistory()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n📜 History-ye Operations:");
        Console.ResetColor();

        if (_history.Count == 0)
        {
            Console.WriteLine("— Hich amaliyati anjam nashode.");
            return;
        }

        for (int i = 0; i < _history.Count; i++)
            Console.WriteLine($"{i + 1}. {_history[i]}");
    }
}
