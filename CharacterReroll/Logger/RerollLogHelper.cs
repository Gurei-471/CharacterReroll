namespace CharacterReroll.Logger;

public static class RerollLogHelper
{
    public static void Log(string message) => Program.CurrentLogWriter?.Log($"{message}");

    public static void LogResult(string result) => Program.ResultLogWriter?.Log($"{result}");
}
