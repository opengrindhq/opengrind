using System.Diagnostics;
using System.Globalization;
using Avalonia.Controls;

namespace OpenGrind.App;

/// Measures launch milestones in milliseconds since process creation (`app`, `window`, `frame`, `screen`)
/// and optionally writes them to `--startup-bench=<file>` for startup benchmarking.
public static class StartupTimer
{
    private static readonly DateTime created = Process.GetCurrentProcess().StartTime;
    private static readonly Lock gate = new();
    private static readonly List<string> marks = [];
    private static bool framed, screened, written;

    public static void Mark(string step)
    {
        var elapsed = (DateTime.Now - created).TotalMilliseconds;
        lock (gate)
        {
            marks.Add(string.Create(CultureInfo.InvariantCulture, $"{step}={elapsed:0}"));
            if (step == "frame") framed = true;
            if (step == "screen") screened = true;
            if (!framed || !screened || written) return;
            written = true;
            var line = string.Join(" ", marks);
            Log.Notice($"startup ms since the process began: {line}");
            if (BenchFile() is { } file)
            {
                try { File.AppendAllText(file, line + Environment.NewLine); } catch { }
                Environment.Exit(0);
            }
        }
    }

    private static string? BenchFile() =>
        Environment.GetCommandLineArgs().FirstOrDefault(a => a.StartsWith("--startup-bench=", StringComparison.Ordinal)) is { } argument
            ? argument["--startup-bench=".Length..]
            : null;

    /// Marks `"frame"` on the next compositor frame of `topLevel`.
    public static void WatchFirstFrame(TopLevel? topLevel = null)
    {
        if (topLevel is null)
        {
            Mark("frame");
            return;
        }
        topLevel.RequestAnimationFrame(_ => Mark("frame"));
    }
}
