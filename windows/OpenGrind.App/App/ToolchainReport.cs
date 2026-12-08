// Ported in part: the rows and their words, from the code runner's detection and, on Windows, the runtimes it downloads.
using OpenGrind.Core;

namespace OpenGrind.App;

/// Which languages can run code on this PC, for onboarding, the setup screen's language picker and Settings. Detection is the runner's; this adds what
/// to show for a language that is missing, or that this PC didn't answer about in time.
public sealed record ToolchainReport
{
    /// `DownloadBytes`: nothing on this PC runs it, and the app downloads its runtime the first time it is needed, this big.
    public sealed record Row(CodeLanguage Language, string? Version = null, bool Unchecked = false, bool IsUnavailable = false, long? DownloadBytes = null)
    {
        public bool IsInstalled => Version is not null;
        public bool IsMissing => Version is null && !Unchecked && !IsUnavailable && DownloadBytes is null;
        /// "Python 3.14.7", "Couldn't check just now", "Downloads when first used (13 MB)", "Not on Windows yet" or "Not found".
        public string Detail => Version ?? (IsUnavailable ? "Not on Windows yet" : Unchecked ? "Couldn't check just now"
            : DownloadBytes is { } bytes ? $"Downloads when first used ({ToolchainReport.Megabytes(bytes)})" : "Not found");
        /// A command that installs it; none for a language that may well be there, or that can't run here yet.
        public string? InstallCommand => IsMissing ? ToolchainReport.InstallCommandFor(Language) : null;
    }

    public List<Row> Rows { get; }

    public ToolchainReport(IEnumerable<Row> rows)
    {
        Rows = [.. rows];
    }

    /// What the runner found: an installed toolchain's version, else a runtime it downloads when first used, else unchecked or missing.
    public static ToolchainReport Of(OpenGrind.Runner.ToolchainDetection detection, Func<CodeLanguage, long?> downloadBytes) =>
        new(CodeLanguage.Programming.Select(language =>
        {
            if (detection.Toolchains.FirstOrDefault(t => t.Language == language) is { } toolchain) return new Row(language, toolchain.Version);
            if (downloadBytes(language) is { } bytes) return new Row(language, DownloadBytes: bytes);
            return new Row(language, Unchecked: detection.Unchecked.Contains(language));
        }));

    /// "13 MB", "216 MB": a download's size, as the rows say it.
    public static string Megabytes(long bytes) => $"{Math.Max(1, (int)Math.Round(bytes / 1_000_000.0))} MB";

    /// Every programming language, none of them able to run code here: before the runner has looked.
    public static ToolchainReport NotOnWindowsYet() =>
        new(CodeLanguage.Programming.Select(language => new Row(language, IsUnavailable: true)));

    public List<CodeLanguage> Installed => [.. Rows.Where(r => r.IsInstalled).Select(r => r.Language)];
    public List<CodeLanguage> Missing => [.. Rows.Where(r => r.IsMissing).Select(r => r.Language)];
    /// Installed, or not known to be missing: what a picker offers and a run may try (the run looks again).
    public List<CodeLanguage> Runnable => [.. Rows.Where(r => !r.IsMissing && !r.IsUnavailable).Select(r => r.Language)];
    public bool IsComplete => !Rows.Any(r => r.Unchecked);

    /// The same advice a failed run's message gives, as a command alone so it can be copied.
    public static string InstallCommandFor(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "winget install Python.Python.3.13",
        CodeLanguage.Cpp => "winget install Microsoft.VisualStudio.2022.BuildTools",
        CodeLanguage.Java => "winget install Microsoft.OpenJDK.21",
        CodeLanguage.JavaScript => "winget install OpenJS.NodeJS.LTS",
        _ => "",
    };
}
