using CharacterReroll.Base;
using CharacterReroll.Log;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace CharacterReroll;

public static class Program
{
    public static readonly string DirectoryPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
    public static readonly string ConfigPath = Path.Combine(DirectoryPath, "AppSettings.json");
    public static readonly string PluginPath = Path.Combine(DirectoryPath, "plugin");
    public static readonly string LogPath = Path.Combine(DirectoryPath, "log");
    public static string CurrentLogPath { get; private set; } = string.Empty;
    public static readonly string ResultLogPath = Path.Combine(LogPath, "Result.log");
    public static readonly string LogZipPath = Path.Combine(DirectoryPath, "logzip");
    public static readonly string CurrentZipFile = Path.Combine(LogZipPath, DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".zip");
    
    public static LogWriter? CurrentLogWriter { get; private set; }
    public static LogWriter? ResultLogWriter { get; private set; }

    public static RerollBase? RerollProgram { get; private set; }

    public static async Task NextCurrentLogPath()
    {
        LogWriter? writer = CurrentLogWriter;
        CurrentLogPath = Path.Combine(LogPath, DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".log");
        CurrentLogWriter = new(CurrentLogPath);
        if (writer != null) await writer.ShutdownAsync();
    }

    private static void Main(string[] args)
    {
        ConsoleHelper.WriteLines(
            @" _____ ____  ____   ____                       ",
            @"|_   _|  _ \|  _ \ / ___|                      ",
            @"  | | | |_) | |_) | |  _                       ",
            @"  | | |  _ <|  __/| |_| |                      ",
            @"  |_| |_| \_\_|    \____|                      ",
            @"                                               ",
            @"  ____ _                          _            ",
            @" / ___| |__   __ _ _ __ __ _  ___| |_ ___ _ __ ",
            @"| |   | '_ \ / _` | '__/ _` |/ __| __/ _ \ '__|",
            @"| |___| | | | (_| | | | (_| | (__| ||  __/ |   ",
            @" \____|_| |_|\__,_|_|  \__,_|\___|\__\___|_|   ",
            @"                                               ",
            @" ____                _ _                       ",
            @"|  _ \ ___ _ __ ___ | | |                      ",
            @"| |_) / _ \ '__/ _ \| | |                      ",
            @"|  _ <  __/ | | (_) | | |                      ",
            @"|_| \_\___|_|  \___/|_|_|                      ",
            @"                                               "
        );

        Console.WriteLine();

        Configuration configuration;
        List<Type> classs = [];
        Type? system_class = null;

        {
            Console.WriteLine("Directory initialization...");

            Directory.CreateDirectory(PluginPath);
            Directory.CreateDirectory(LogPath);
            Directory.CreateDirectory(LogZipPath);

            Console.WriteLine("Directory initialized.");
        }

        Console.WriteLine();

        {
            Console.WriteLine("Log initialization...");

            foreach (string file in Directory.GetFiles(LogPath))
            {
                try { File.Delete(file); }
                catch (Exception e)
                {
                    ConsoleHelper.WriteLines(
                        "An error occurred while initializing the log.",
                        $"Error Message: {e.Message}"
                    );
                }
            }

            Console.WriteLine("Log initialized.");
        }

        Console.WriteLine();

        {
            Console.WriteLine("Config loading...");

            configuration = new(ConfigPath);

            Console.WriteLine("Config loaded.");
        }

        Console.WriteLine();

        {
            Console.WriteLine("Plugin loading...");

            List<Assembly> plugins = [];
#if DEBUG
            plugins.Add(Assembly.GetExecutingAssembly());
#endif
            foreach (string path in Directory.GetFiles(PluginPath))
            {
                if (Path.GetExtension(path) != ".dll") continue;
                plugins.Add(Assembly.LoadFile(path));
            }
            
            if (string.IsNullOrEmpty(configuration.System))
            {
                foreach (Assembly plugin in plugins)
                {
                    foreach (Type type in plugin.GetTypes())
                    {
                        if (type.GetCustomAttribute<RerollProgramAttribute>() == null) continue;
                        classs.Add(type);
                    }
                }

                if (classs.Count == 0)
                {
                    Console.WriteLine();
                    ConsoleHelper.WriteLines(
                        "No plugins were found.",
                        "Please place the plugin DLL files in the 'plugin' folder."
                    );
                    return;
                }
            }
            else
            {
                bool exit = false;
                foreach (Assembly plugin in plugins)
                {
                    foreach (Type type in plugin.GetTypes())
                    {
                        if (type.GetCustomAttribute<RerollProgramAttribute>() == null) continue;
                        if (type.FullName == configuration.System)
                        {
                            system_class = type;
                            exit = true;
                            break;
                        }
                    }
                    if (exit) break;
                }

                if (system_class == null)
                {
                    Console.WriteLine();
                    ConsoleHelper.WriteLines(
                        "The specified system does not exist.",
                        "Please place the plugin DLL files in the 'plugin' folder.",
                        $"Or please check the {Path.GetFileName(ConfigPath)} file."
                    );
                    return;
                }
            }
        }

        Console.WriteLine();

        {
            if (system_class == null)
            {
                Console.WriteLine("Select system");
                int top = Console.CursorTop;
                var index = 0;
                bool exit = false;
                for (int i = 0; i < classs.Count; i++) Console.WriteLine();
                do
                {
                    for (int i = 0; i < classs.Count; i++)
                    {
                        Console.SetCursorPosition(0, top + i);
                        Console.Write("{0} {1}", index == i ? ">" : " ", classs[i].FullName);
                    }

                    ConsoleKeyInfo info = Console.ReadKey(true);
                    switch (info.Key)
                    {
                        case ConsoleKey.UpArrow:
                            index = (index - 1 + classs.Count) % classs.Count;
                            break;
                        case ConsoleKey.DownArrow:
                            index = (index + 1) % classs.Count;
                            break;
                        case ConsoleKey.Enter:
                            system_class = classs[index];
                            configuration.System = system_class.FullName!;
                            exit = true;
                            break;
                    }
                }
                while (!exit);
                Console.WriteLine();
            }
            else
            {
                ConsoleHelper.WriteLines(
                    "The system is configured by the configuration.",
                    $"System: {system_class.FullName}"
                );
            }
        }

        Console.WriteLine();

        {
            RerollProgram = (RerollBase)Activator.CreateInstance(system_class!, configuration)!;
            NextCurrentLogPath().Wait();
            ResultLogWriter = new(ResultLogPath);

            if (RerollProgram.HasSetting)
            {
                RerollProgram.Setting();
                Console.WriteLine();
            }

            Console.WriteLine("Reroll started.");
            Console.WriteLine();

            RerollProgram.StartConsoleText();

            RerollMain(configuration).Wait();
        }
    }

    private static async Task RerollMain(Configuration configuration)
    {
        if (RerollProgram == null) return;
        List<Task> rerollTasks = [];
        List<Task> zipTasks = [];

        int roll_conut = 0;
        bool loop = configuration.MaxRerollCount <= 0;

        for (int i = 0; i < configuration.ThreadNumber; i++)
        {
            rerollTasks.Add(
                Task.Run(() =>
                {
                    while (!RerollProgram.Success)
                    {
                        if (!loop && roll_conut > configuration.MaxRerollCount) break;
                        RerollProgram.Reroll();
                        if (!RerollProgram.Success)
                        {
                            roll_conut += 1;
                            if (roll_conut % configuration.ZipCount == 0)
                                zipTasks.Add(ZipLog());
                        }
                    }
                })
            );
        }
        await Task.WhenAll(rerollTasks);
        await Task.WhenAll(zipTasks);
        string text = $"Success on the {roll_conut}th reroll";
        RerollLogHelper.LogResult(text);
        ConsoleHelper.WriteLines(
            "Reroll finished.",
            text
        );
        if (CurrentLogWriter != null) await CurrentLogWriter.ShutdownAsync();
        if (ResultLogWriter != null) await ResultLogWriter.ShutdownAsync();
        ZipHelper.AddEntry(CurrentLogPath);
        ZipHelper.AddEntry(ResultLogPath);
        ZipHelper.Dispose();
    }

    private static async Task ZipLog()
    {
        string path = CurrentLogPath;
        await NextCurrentLogPath();
        ZipHelper.AddEntry(path);
    }
}
