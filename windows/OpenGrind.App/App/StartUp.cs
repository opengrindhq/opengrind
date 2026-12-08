// Ported in part: no bringing in of old progress files. The Mac had earlier versions with files of their own (`LegacyImport`); Windows has none, so a launch
// here opens user.db and that's all.
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What starts an update. The installer takes this over at release; until then nothing updates, and the recovery screen says so.
public interface IUpdaterHook
{
    /// Called first at launch, before any database is opened, so a broken version can still receive its fix.
    void Start();
    bool CanUpdate { get; }
    void CheckNow();
}

/// No updater: tests, tours, and every build until the installer exists.
public sealed class NoUpdater : IUpdaterHook
{
    public void Start() { }
    public bool CanUpdate => false;
    public void CheckNow() { }
}

/// The launch, in this order: count the launch, start the updater, open user.db, and only then let anything else read. Each step is
/// recorded, so a launch that dies leaves the name of the step it died in.
public sealed class StartUp
{
    public static class Step
    {
        public const string Begin = "begin";
        public const string Updater = "updater";
        public const string UserDatabase = "user-db";
        public const string Screen = "first-screen";
    }

    public LaunchGuard.Decision Decision { get; set; }
    /// The step the launch before this one stopped at.
    public string PreviousStep { get; set; }
    public LaunchGuard? LaunchGuard { get; set; }
    public UserStore? User { get; set; }
    public string Version { get; set; }
    /// Old files the import couldn't read or parts it couldn't bring in, in words for the person.
    public List<string> ImportNotes { get; set; } = [];
    /// Old progress files wait to be brought into a new user.db. Never set here: see the note at the top of the file.
    public bool ImportPending { get; set; }

    public StartUp(LaunchGuard.Decision decision, string previousStep, LaunchGuard? launchGuard, UserStore? user, string version)
    {
        Decision = decision;
        PreviousStep = previousStep;
        LaunchGuard = launchGuard;
        User = user;
        Version = version;
    }

    public static string AppVersion => ClientVersion.Current;

    /// Launches with a data root of their own (tests, tours, the demo) don't count crashes: none of them reaches a first screen.
    public static StartUp Run(OpenGrindPaths paths, bool countsCrashes, IUpdaterHook updater, string? version = null)
    {
        version ??= AppVersion;
        var state = countsCrashes ? new LaunchGuard(paths.LaunchStateFile, version) : null;
        var (decision, previous) = state?.Begin() ?? (LaunchGuard.Decision.Normal, "");
        var startUp = new StartUp(decision, previous, state, null, version);
        state?.Step(Step.Updater);
        updater.Start();
        if (decision == LaunchGuard.Decision.Recovery) return startUp;
        state?.Step(Step.UserDatabase);
        startUp.User = OpenUser(paths, state);
        return startUp;
    }

    /// Opens user.db. Null when it can't be opened at all, which the rest of the app treats as progress that isn't kept.
    public static UserStore? OpenUser(OpenGrindPaths paths, LaunchGuard? state)
    {
        try
        {
            var user = UserStore.Open(new UserStoreConfig(paths.Root, UserSchema.Bundled()));
            state?.Step("catalog");
            return user;
        }
        catch (Exception e)
        {
            Log.Error($"user.db: {e.Message}");
            return null;
        }
    }
}

/// What the person is told about user.db, in the words the banner shows.
public static class UserNoticeText
{
    public static string Text(UserNotice notice) => notice switch
    {
        UserNotice.NewerThanApp => "Your progress was saved by a newer OpenGrind than this one. It shows, but nothing you do will be saved until you update OpenGrind.",
        UserNotice.RestoredFromSnapshot n => $"Your progress file was damaged and has been put back as it was on {Stamp(n.Date)}. The damaged file was kept.",
        UserNotice.RestoredAfterLoss n => $"Your progress file was missing and has been put back as it was on {Stamp(n.Date)}.",
        UserNotice.DamagedNoSnapshot n => $"Your progress file was damaged and no earlier copy could be used, so OpenGrind started a new one from your older progress files and saved sessions. The damaged file was kept as {n.DamagedFile}.",
        UserNotice.MigrationFailed => "OpenGrind couldn't update your progress file, so it left it exactly as it was. Progress is set aside and nothing is saved until the next launch, when it will try again.",
        UserNotice.NotEnoughSpace => "There isn't enough free space to update your progress safely. It shows, but changes aren't saved until you free some space and open OpenGrind again.",
        UserNotice.CannotOpen n => $"Your progress file couldn't be opened ({n.Reason}). Nothing is saved until the next launch.",
        _ => "",
    };

    /// "9 Nov 2026, 14:05": the date abbreviated, the time short.
    private static string Stamp(DateTimeOffset date) => date.ToLocalTime().ToString("d MMM yyyy, HH:mm", System.Globalization.CultureInfo.CurrentCulture);
}

public static class UserStoreExtensions
{
    extension(UserStore store)
    {
        /// Everything the person should read about user.db at launch, in order, as one message.
        public string? NoticeText(IEnumerable<string>? extra = null)
        {
            var lines = store.Notices.Select(UserNoticeText.Text).Concat(extra ?? []).ToList();
            return lines.Count == 0 ? null : string.Join("\n", lines);
        }
    }
}
