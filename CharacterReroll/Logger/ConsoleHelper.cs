namespace CharacterReroll.Logger;

public static class ConsoleHelper
{
    public static void WriteLines(params string[] texts)
    {
        foreach (var text in texts)
            Console.WriteLine(text);
    }

    public static void ColorWriteLine(ConsoleColor color, string text)
    {
        var original = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = original;
    }

    public static void ColorWrite(ConsoleColor color, string text)
    {
        var original = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = original;
    }

    public static void ColorWritesLine(params (ConsoleColor, string)[] coloredTexts)
    {
        var original = Console.ForegroundColor;
        foreach (var (color, text) in coloredTexts)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
        }
        Console.WriteLine();
        Console.ForegroundColor = original;
    }
}
