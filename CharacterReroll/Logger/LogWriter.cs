using System.Collections.Concurrent;

namespace CharacterReroll.Logger;

public class LogWriter
{
    private readonly ConcurrentQueue<string> _queue = new();
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private bool _endRequested = false;
    private readonly Task _worker;
    public string Path { get; }

    public LogWriter(string path)
    {
        Path = path;
        Console.WriteLine(path);
        Program.RerollProgram?.StartLogText(this);
        _worker = ProcessQueueAsync();
    }

    public void Log(string message) => _queue.Enqueue($"{message}{Environment.NewLine}");

    private async Task ProcessQueueAsync()
    {
        while (!_endRequested || !_queue.IsEmpty)
        {
            if (_queue.TryDequeue(out var entry))
            {
                await _semaphore.WaitAsync();
                try { await File.AppendAllTextAsync(Path, entry); }
                finally { _semaphore.Release(); }
            }
            else await Task.Delay(50);
        }
    }

    public async Task ShutdownAsync()
    {
        _endRequested = true;
        await _worker;
    }
}
