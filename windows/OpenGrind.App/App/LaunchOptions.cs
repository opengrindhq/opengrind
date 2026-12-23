// Ported in part: the data root, the shared tour, snapshots, the appearance and the colour for one launch. Missing: the demo, the other
// tours and checks, the Keychain switch and the rest of LaunchOptions.swift.
using OpenGrind.Session;

namespace OpenGrind.App;

/// What the command line asks of this launch. Nothing here is saved.
public sealed class LaunchOptions
{
    /// Where catalog.db, the settings and the log live. `--data-root=<folder>`, else the person's own (`%LOCALAPPDATA%\OpenGrind`, or the package's `LocalState` when installed: `DataHome`).
    public string DataRoot { get; private set; } = OpenGrind.Runner.DataHome.Root;
    /// `--tour=<tour.json>`: the shared screenshot tour (`shared/tour.json`).
    public string? SharedTour { get; private set; }
    /// `--shell-tour`: the shell's own tour (`ShellTour`), Home and Explore at two window sizes; with `--tour-others` the rest of the library.
    public bool ShellTour { get; private set; }
    public bool TourOthers { get; private set; }
    /// `--snapshots=<dir>`: where the tour's pictures go.
    public string? SnapshotDirectory { get; private set; }
    /// `--appearance=light|dark` for this launch, whatever the setting.
    public AppAppearance? Appearance { get; private set; }
    /// `--accent=<theme id>` for this launch.
    public string? Accent { get; private set; }
    /// `--size=<W>x<H>`: the window's content size in DIPs.
    public (double Width, double Height)? Size { get; private set; }
    /// `--onboarding`: the first screen opens, whether or not it was answered.
    public bool ForceOnboarding { get; private set; }
    /// `--no-credential-store`: keys and the account stay in memory (the Mac's `--no-keychain`).
    public bool NoCredentialStore { get; private set; }
    /// `--demo`: scripted models and no keys: the interview and Learn rooms run without a Claude key (`DemoInterview`).
    public bool Demo { get; private set; }
    /// `--demo-problem=<id>`: the question the demo opens on.
    public string? DemoProblemID { get; private set; }
    /// A data root of its own was asked for.
    public bool DataRootGiven { get; private set; }
    public List<string> Problems { get; } = [];

    public bool IsTour => SharedTour is not null || ShellTour;

    /// Whether this launch may read or write the credential store: only a person's own launch. Every test, tour and snapshot run, and any launch
    /// with a data root of its own, keeps secrets in memory, so a rebuilt app never stops on a prompt. `Secrets` is the only reader of this.
    public bool UsesKeychain => !(NoCredentialStore || DataRootGiven || SnapshotDirectory is not null || SharedTour is not null || ShellTour);

    /// Whether this launch may carry on with a download a person asked for at an earlier launch (the voice download): only a person's own launch,
    /// as for the credential store, and never inside a test run, whatever its options.
    public bool ResumesDownloads => UsesKeychain && !Demo && !IsTestProcess;

    /// The process is a test runner (a test assembly's own xUnit is loaded).
    public static bool IsTestProcess => AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name?.StartsWith("xunit", StringComparison.OrdinalIgnoreCase) == true);

    public static LaunchOptions Parse(string[] arguments)
    {
        var options = new LaunchOptions();
        var dataRootGiven = false;
        for (var i = 0; i < arguments.Length; i++)
        {
            var argument = arguments[i];
            var equals = argument.IndexOf('=');
            var name = equals > 0 ? argument[..equals] : argument;
            string? Value()
            {
                if (equals > 0) return argument[(equals + 1)..];
                return i + 1 < arguments.Length && !arguments[i + 1].StartsWith("--", StringComparison.Ordinal) ? arguments[++i] : null;
            }
            switch (name)
            {
                case "--data-root": if (Value() is { } root) { options.DataRoot = System.IO.Path.GetFullPath(root); dataRootGiven = true; options.DataRootGiven = true; } break;
                case "--onboarding": options.ForceOnboarding = true; break;
                case "--no-credential-store": options.NoCredentialStore = true; break;
                case "--demo": options.Demo = true; break;
                case "--demo-problem": options.DemoProblemID = Value(); break;
                case "--shell-tour": options.ShellTour = true; break;
                case "--tour-others": options.TourOthers = true; break;
                case "--tour": options.SharedTour = Value() is { } tour ? System.IO.Path.GetFullPath(tour) : null; break;
                case "--snapshots": options.SnapshotDirectory = Value() is { } dir ? System.IO.Path.GetFullPath(dir) : null; break;
                case "--appearance":
                    options.Appearance = Value() switch { "light" => AppAppearance.Light, "dark" => AppAppearance.Dark, _ => null };
                    if (options.Appearance is null) options.Problems.Add("--appearance takes light or dark (--appearance=light)");
                    break;
                case "--accent":
                    options.Accent = Value();
                    if (ColorTheme.All.All(t => t.Id != options.Accent))
                    {
                        options.Problems.Add($"--accent takes a colour theme's id ({string.Join(", ", ColorTheme.All.Select(t => t.Id))})");
                        options.Accent = null;
                    }
                    break;
                case "--size":
                    var parts = (Value() ?? "").Split('x');
                    if (parts.Length == 2 && double.TryParse(parts[0], out var w) && double.TryParse(parts[1], out var h)) options.Size = (w, h);
                    break;
            }
        }
        // Every tour runs on a new data root of its own, so it never reads or changes the person's (shared/tour.json).
        if (options.IsTour && !dataRootGiven)
        {
            options.DataRoot = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "OpenGrind-tour-" + Environment.ProcessId);
        }
        Directory.CreateDirectory(options.DataRoot);
        return options;
    }
}
