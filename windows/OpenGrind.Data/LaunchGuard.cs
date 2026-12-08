using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Data;

/// Counts launches that didn't reach the first screen. It lives in a small file of its own, outside both
/// databases, because the answer decides whether either may be opened.
public sealed record LaunchGuard(string File, string Version)
{
    public enum Decision
    {
        /// Start as usual.
        Normal,
        /// Two launches in a row stopped early: use the catalog that came with the app, and don't sync.
        BundledCatalog,
        /// Three or more: show the recovery screen and open no database.
        Recovery,
    }

    /// What the file holds.
    public sealed record State(
        int Crashes, string Step, string Version, int? ImportAttempts = null)
    {
        /// Launches since the last first screen.
        [JsonRequired] public int Crashes { get; set; } = Crashes;
        /// The last step a launch reported before it stopped, for the recovery screen's report.
        [JsonRequired] public string Step { get; set; } = Step;
        /// The app version that wrote this, so a new version gets a fresh start.
        [JsonRequired] public string Version { get; set; } = Version;
        /// Tries at bringing the old progress files in that did not finish.
        public int? ImportAttempts { get; set; } = ImportAttempts;
    }

    public const int BundledAt = 2;
    public const int RecoveryAt = 3;

    /// What the file says now, or a clean state when it's missing, unreadable, or from another app version.
    public State Read()
    {
        State? state;
        try { state = JsonSerializer.Deserialize(System.IO.File.ReadAllBytes(File), DataJson.Default.State); } catch { state = null; }
        if (state is null) return new State(0, "", Version, null);
        return state.Version == Version ? state : new State(0, "", Version, null);
    }

    /// Call first thing at launch, before the updater and before any database. Counts this launch, and says what to do.
    public (Decision Decision, string PreviousStep) Begin()
    {
        var state = Read();
        var decision = state.Crashes >= RecoveryAt ? Decision.Recovery : state.Crashes >= BundledAt ? Decision.BundledCatalog : Decision.Normal;
        // The recovery screen keeps the step the failing launches stopped at, however often it is opened.
        Write(new State(state.Crashes + 1, decision == Decision.Recovery ? state.Step : "launch", Version, state.ImportAttempts));
        return (decision, state.Step);
    }

    /// Records how far this launch got. Cheap, so call it before each risky step. Does nothing once the count says recovery.
    public void Step(string name)
    {
        var state = Read();
        if (state.Crashes > RecoveryAt) return;
        state.Step = name;
        Write(state);
    }

    /// A launch that is bringing the old progress files in is slow by nature, so it is not counted as a crash while it runs. It has a
    /// count of its own: after three tries that never finished, the app starts with nothing and says so. Returns the number of this try.
    public int BeginImport()
    {
        var state = Read();
        state.Crashes = 0;
        state.ImportAttempts = (state.ImportAttempts ?? 0) + 1;
        Write(state);
        return state.ImportAttempts ?? 1;
    }

    public void ImportFinished()
    {
        var state = Read();
        state.ImportAttempts = null;
        Write(state);
    }

    public const int ImportTries = 3;

    /// The first screen is up: this launch wasn't a crash.
    public void ReachedFirstScreen()
    {
        var state = Read();
        state.Crashes = 0;
        state.Step = "first-screen";
        Write(state);
    }

    private void Write(State state)
    {
        try
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(File)!);
            AtomicFile.Write(File, JsonSerializer.SerializeToUtf8Bytes(state, DataJson.Default.State));
        }
        catch { }
    }
}
