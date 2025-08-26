using System;
using System.Text;

class Program
{
    static Calculator calculator = new();
    static HistoryManager historyManager = new();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.Title = "Console Calculator - Project";

        while (true)
        {
            DrawHeader();
            ShowMenu();

            Console.Write("\nOption ro vared kon (1-4), 'history' ya 'exit': ");
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase) || input == "0")
                break;

            if (input.Equals("history", StringComparison.OrdinalIgnoreCase) || input == "5")
            {
                Console.Clear();
                historyManager.ShowHistory();
                Pause();
                continue;
            }

            switch (input)
            {
                case "1": PerformOperation("+"); break;
                case "2": PerformOperation("-"); break;
                case "3": PerformOperation("*"); break;
                case "4": PerformOperation("/"); break;
                default:
                    WriteColored(" Option ghalat!", ConsoleColor.Red);
                    Pause();
                    break;
            }
        }

        Console.Clear();
        WriteColored("Program tamom shod. Movafagh bashi! 🌟", ConsoleColor.Green);
        Pause(true);
    }

    static void PerformOperation(string op)
    {
        try
        {
            Console.Clear();
            Console.Write("Adad Aval ro vared kon: ");
            double num1 = double.Parse(Console.ReadLine()!);

            Console.Write("Adad Dovom ro vared kon: ");
            double num2 = double.Parse(Console.ReadLine()!);

            double result = op switch
            {
                "+" => calculator.Add(num1, num2),
                "-" => calculator.Subtract(num1, num2),
                "*" => calculator.Multiply(num1, num2),
                "/" => calculator.Divide(num1, num2),
                _ => 0
            };

            WriteColored($"\n Natije: {result}", ConsoleColor.Yellow);

            historyManager.AddRecord($"{num1} {op} {num2}", result);
        }
        catch (FormatException)
        {
            WriteColored("❌ Faghat Adad Vared Kon!", ConsoleColor.Red);
        }
        catch (DivideByZeroException ex)
        {
            WriteColored($"❌ {ex.Message}", ConsoleColor.Red);
        }
        Pause();
    }

    static void DrawHeader()
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.ForegroundColor = ConsoleColor.White;
        string bar = "".PadRight(50, ' ');
        Console.WriteLine(bar);
        Console.WriteLine("     Console Calculator - Project   ".PadRight(50, ' '));
        Console.WriteLine(bar);
        Console.ResetColor();
        Console.WriteLine();
    }

    static void ShowMenu()
    {
        WriteColored("Menu:", ConsoleColor.Cyan);
        Console.WriteLine("  1) Jam (+)");
        Console.WriteLine("  2) Tafrigh (-)");
        Console.WriteLine("  3) Zarb (*)");
        Console.WriteLine("  4) Taqsim (/)");
        Console.WriteLine("  5) Namayesh History (history)");
        Console.WriteLine("  0) Exit (exit)");
    }

    static void Pause(bool exiting = false)
    {
        Console.Write(exiting ? "\nBaraye baste shodan Enter ro bezan..." : "\nBaraye edame Enter ro bezan...");
        Console.ReadLine();
    }

    static void WriteColored(string text, ConsoleColor color)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = prev;
    }
}
