// Ported in part: notices and errors, to the debugger and to `log.txt` in the data root. Missing: the unified log's categories and the
// privacy marks of Log.swift.
namespace OpenGrind.App;

public static class Log
{
    /// Set at launch to the data root's `log.txt`.
    public static string? File { get; set; }
    private static readonly Lock gate = new();

    public static void Notice(string message) => Write("notice", message);
    public static void Error(string message) => Write("error", message);

    private static void Write(string level, string message)
    {
        var line = $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss.fff} {level}: {message}";
        System.Diagnostics.Debug.WriteLine(line);
        if (File is not { } path) return;
        lock (gate)
        {
            try { System.IO.File.AppendAllText(path, line + Environment.NewLine); } catch { }
        }
    }
}
