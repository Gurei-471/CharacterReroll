using CharacterReroll.Base;
using CharacterReroll.Logger;

namespace CharacterReroll.DebugProgram;

[RerollProgram]
public class TestProgram(Configuration configuration) : RerollBase(configuration)
{
    private static readonly Random random = new();

    private int target = 0;

    public override bool HasSetting => true;

    public override void Setting()
    {
        ConsoleHelper.WriteLines(
            "Use the up/down keys to change the number: 1",
            "Use the left/right keys to change the number: 5"
        );
        Console.WriteLine();

        ConsoleHelper.WriteLines(
            $"Target Value Settings",
            $"Minimum value: 0",
            $"Maximum value: 9"
        );

        string? i = Configuration.CurrentSystemOption["target"];
        Console.Write($"Target value: ");
        if (int.TryParse(i, out int value))
        {
            target = Math.Clamp(value, 0, 9);
            Console.Write(value.ToString("D1"));
        }
        else
        {
            (int left, int top) = Console.GetCursorPosition();
            value = 0;
            bool exit = false;
            do
            {
                Console.SetCursorPosition(left, top);
                Console.Write(value.ToString("D1"));

                ConsoleKeyInfo info = Console.ReadKey(true);
                switch (info.Key)
                {
                    case ConsoleKey.LeftArrow:
                        value += 5;
                        break;
                    case ConsoleKey.UpArrow:
                        value += 1;
                        break;
                    case ConsoleKey.RightArrow:
                        value -= 5;
                        break;
                    case ConsoleKey.DownArrow:
                        value -= 1;
                        break;
                    case ConsoleKey.Enter:
                        target = value;
                        exit = true;
                        break;
                }

                if (value < 0) value += 10;
                else if (value > 9) value -= 10;
            }
            while (!exit);
        }
        Console.WriteLine();
    }

    public override void StartConsoleText()
    {
        ConsoleHelper.WriteLines(
            "This is a test program for Character Reroll framework.",
            $"The target value is set to {target}.",
            "The program generates random numbers between 0 and 9 until the target value is reached."
        );
    }

    public override void StartLogText(LogWriter writer)
    {
        Console.WriteLine("StartLogText called.");
    }

    public override void Reroll()
    {
        int value = random.Next(10);
        string text = $"Generated value: {value}";
        RerollLogHelper.Log(text);
        Console.WriteLine(text);
        if (value >= target)
        {
            RerollLogHelper.LogResult($"[SUCCESS] The generated value matches the target value: {target}");
            Success = true;
        }
    }
}
