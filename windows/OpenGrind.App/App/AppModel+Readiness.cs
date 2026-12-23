// Ported in part: whether the person's own roles could run (`ownKeyReadiness`), which decides whether the plan or their keys are used when nothing was
// chosen, the voice download, and the toolchains from the code runner (`SessionReadiness` is in Setup/). The Mac asks Apple's recogniser about itself
// before the voice download decides what to fetch (`askAboutAppleIfChosen`); Windows has none to ask.
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Whether the person's own roles could be built now, with their keys and servers and no plan involved. The Mac builds the chat models with stand-in
/// keys and reads what fails; here the same three questions are asked directly, since the chat clients are not on Windows yet.
public abstract record OwnKeyReadinessResult
{
    private OwnKeyReadinessResult() { }
    public sealed record Ready : OwnKeyReadinessResult;
    /// A key a provider refused when it was checked this launch.
    public sealed record RejectedKey(APIKeyAccount Account) : OwnKeyReadinessResult;
    public sealed record MissingKey(APIKeyAccount Account) : OwnKeyReadinessResult;
    /// A role the settings can't run (a server with no address, a role with no model), in words.
    public sealed record SettingsProblem(string Why) : OwnKeyReadinessResult;
}

public sealed partial class AppModel
{
    /// Keys accepted by the start sheet's check this run, with the key's change count when it was: a key is not asked about again until changed.
    private readonly Dictionary<APIKeyAccount, int> keysAcceptedThisRun = [];
    /// How long the start sheet's key check waits for a provider.
    public TimeSpan KeyCheckTimeout { get; set; } = TimeSpan.FromSeconds(5);

    /// The start sheet's key check: each of the person's own keys that `roles` use, checked with the provider's free request as
    /// Start is pressed, all at once and at most a few seconds each. A key accepted once is not asked about again this run, until it is changed.
    /// Only a provider's refusal stops Start: the key's field then says so and readiness shows its row with the fix. An answer that doesn't come
    /// (offline, a timeout) lets the session start, and is named in `Unreached`. Nothing is asked on the plan, in the demo, or of a key that isn't
    /// stored.
    public async Task<(APIKeyAccount? Refused, List<APIKeyAccount> Unreached)> CheckKeysAtStart(List<ModelRole> roles)
    {
        if (Options.Demo || UsesPlan) return (null, []);
        var accounts = new List<APIKeyAccount>();
        foreach (var role in roles)
        {
            if (settings.Models[role].Provider.KeyAccount is not { } account || !account.Provider.RequiresKey || accounts.Contains(account)) continue;
            var controller = KeyController(account);
            if (!controller.IsKeyStored || (keysAcceptedThisRun.TryGetValue(account, out var seen) && seen == controller.KeyChanges)) continue;
            accounts.Add(account);
        }
        var verifier = Factories.KeyVerifier;
        var timeout = KeyCheckTimeout;
        var results = await Task.WhenAll(accounts.Select(async account => (Account: account, Check: await KeyController(account).CheckAtStart(verifier, timeout))));
        foreach (var (account, check) in results)
        {
            if (check == APIKeyController.StartCheck.Accepted) keysAcceptedThisRun[account] = KeyController(account).KeyChanges;
        }
        var refused = results.Where(r => r.Check == APIKeyController.StartCheck.Refused).Select(r => (APIKeyAccount?)r.Account).FirstOrDefault();
        var unreached = results.Where(r => r.Check == APIKeyController.StartCheck.Unreached).Select(r => r.Account).ToList();
        return (refused, unreached);
    }

    /// The speech models a `mode` session would load with Settings' recogniser and `voice` (Settings' by default) that aren't on disk, in download
    /// order.
    public List<ModelManager.Model> MissingVoiceModels(IOMode mode = IOMode.Voice, VoiceSettings? voice = null)
    {
        if (mode == IOMode.Text) return [];
        return MissingVoiceModels(SpeechDownloads, mode, settings.Recognition, voice ?? settings.Voice);
    }

    /// As `MissingVoiceModels`, but null while nothing has made the speech stack, so a screen that only hints at a download (the mode tiles)
    /// never makes it.
    public List<ModelManager.Model>? MissingVoiceModelsIfKnown(IOMode mode, VoiceSettings? voice = null)
    {
        if (mode == IOMode.Text) return [];
        if (SpeechDownloadsIfMade is not { } downloads) return null;
        return MissingVoiceModels(downloads, mode, settings.Recognition, voice ?? settings.Voice);
    }

    private static List<ModelManager.Model> MissingVoiceModels(SpeechDownloads downloads, IOMode mode, RecognitionSettings recognition, VoiceSettings voice) =>
        global::OpenGrind.App.SessionReadiness.SpeechModels(mode, recognition, voice, downloads.Downloaded, downloads.AppleInstalledIfKnown, downloads.IsAvailable)
            .Where(m => !downloads.IsDownloaded(m)).ToList();

    /// Starts the voice download for `mode` in the background (`SpeechDownloads.DownloadVoice`): progress in `SpeechDownloads.Voice`, the
    /// sidebar's status line, and carried on at the next launch if it doesn't finish.
    public void StartVoiceDownload(IOMode mode = IOMode.Voice, VoiceSettings? voice = null)
    {
        var models = MissingVoiceModels(mode, voice);
        if (models.Count == 0) return;
        SpeechDownloads.DownloadVoice(models);
    }

    /// At launch: carries on with a voice download asked for before and not finished, for the models a voice session still needs with today's
    /// settings (`SpeechDownloads.ResumeIfAsked`). Only on a person's own launch (`LaunchOptions.ResumesDownloads`); never makes the speech
    /// stack when nothing was asked.
    public void ResumeVoiceDownloadIfAsked()
    {
        if (!ResumesVoiceDownload(Options, SpeechDownloads.AskedModels(Defaults))) return;
        SpeechDownloads.ResumeIfAsked(MissingVoiceModels(IOMode.Voice));
    }

    /// Settings → Voice changed the recogniser or the voice: models asked for that a voice session no longer loads aren't fetched again. Nothing
    /// to do while no speech stack is made: the next launch's resume checks the same.
    public void ForgetUnneededVoiceModels(SpeechDownloads downloads) => downloads.ForgetAsked(MissingVoiceModels(IOMode.Voice));

    /// Whether a launch with `options` carries on with the models `asked` at an earlier one.
    public static bool ResumesVoiceDownload(LaunchOptions options, List<ModelManager.Model> asked) => options.ResumesDownloads && asked.Count > 0;

    public OwnKeyReadinessResult OwnKeyReadiness(bool speaksWithTeacher)
    {
        // As `InterviewSession.init` does: the teacher's model speaks in the talker's place.
        var roles = new List<ModelRole> { speaksWithTeacher ? ModelRole.Teacher : ModelRole.Talker, ModelRole.Thinker, ModelRole.Report };
        var accounts = new List<APIKeyAccount>();
        foreach (var role in roles)
        {
            if (settings.Models[role].Provider.KeyAccount is { } account && !accounts.Contains(account)) accounts.Add(account);
        }
        foreach (var account in accounts)
        {
            var controller = KeyController(account);
            if (controller.Status is APIKeyController.StatusType.Rejected && account.Provider.RequiresKey) return new OwnKeyReadinessResult.RejectedKey(account);
        }
        foreach (var role in roles)
        {
            var choice = settings.Models[role];
            if (choice.Model.Trim(' ', '\t').Length == 0) return new OwnKeyReadinessResult.SettingsProblem($"The {role.DisplayName.ToLowerInvariant()} has no model.");
            if (choice.Provider.UsesConfiguredServer)
            {
                if (settings.Provider.BaseURL(choice.Provider) is null) return new OwnKeyReadinessResult.SettingsProblem($"{choice.Provider.DisplayName} has no address.");
                continue;
            }
            if (choice.Provider.KeyAccount is { } account && choice.Provider.RequiresKey && !KeyController(account).IsKeyStored) return new OwnKeyReadinessResult.MissingKey(account);
        }
        return new OwnKeyReadinessResult.Ready();
    }
}

public sealed partial class AppModel
{
    // Toolchains

    private ToolchainReport? toolchains;
    /// Null until detection finishes.
    public ToolchainReport? Toolchains
    {
        get => toolchains;
        private set => Set(ref toolchains, value);
    }

    private DateTimeOffset? toolchainsCheckedAt;
    /// When the toolchains were last looked for, and whether a look is under way: a Check again that finds the same languages still shows it looked.
    public DateTimeOffset? ToolchainsCheckedAt
    {
        get => toolchainsCheckedAt;
        private set => Set(ref toolchainsCheckedAt, value);
    }

    private bool isCheckingToolchains;
    public bool IsCheckingToolchains
    {
        get => isCheckingToolchains;
        private set => Set(ref isCheckingToolchains, value);
    }

    /// Looks for the toolchains: at launch, and again on Check again. A language nothing on this PC runs is one the runner downloads when it is
    /// first needed: it reads as such, never as missing. The first look also starts Python's quiet download, so Practice runs at
    /// once.
    public async Task DetectToolchains()
    {
        if (IsCheckingToolchains) return;
        IsCheckingToolchains = true;
        try
        {
            if (Toolchains is not null) await Runner.Redetect();
            var detection = await Runner.Detection();
            var runtimes = OpenGrind.Runner.RuntimeStore.Shared;
            Toolchains = ToolchainReport.Of(detection, language => runtimes.State(language) switch
            {
                OpenGrind.Runner.RuntimeState.Missing missing => missing.Bytes,
                OpenGrind.Runner.RuntimeState.Downloading downloading => downloading.Total,
                OpenGrind.Runner.RuntimeState.Failed => runtimes.Pin(language)?.Bytes,
                _ => null,
            });
            ToolchainsCheckedAt = DateTimeOffset.Now;
            if (!detection.Toolchains.Any(t => t.Language == CodeLanguage.Python)) runtimes.Prefetch(CodeLanguage.Python);
        }
        catch (Exception e)
        {
            Log.Error($"Toolchains: {e.Message}");
            Toolchains ??= ToolchainReport.NotOnWindowsYet();
        }
        finally { IsCheckingToolchains = false; }
    }

    // Updates

    private SyncClient.UpdateStatus updateStatus = new SyncClient.UpdateStatus.Current();
    /// What the signed pointer says about this version: current, an update to offer, or one that is required (`RefreshUpdateStatus`).
    public SyncClient.UpdateStatus UpdateStatus
    {
        get => updateStatus;
        set => Set(ref updateStatus, value);
    }

    private bool updateBannerDismissed;
    /// "Later" on the update banner: hidden until the next launch.
    public bool UpdateBannerDismissed
    {
        get => updateBannerDismissed;
        set => Set(ref updateBannerDismissed, value);
    }

    /// The one updater: started first by `StartUp`, asked by the recovery screen. The package's own only on a person's own launch (`SparkleUpdater`); tours,
    /// tests and launches with a data root of their own have none.
    public IUpdaterHook Updater { get; }

    // The first screen

    private bool isOnboardingPresented;
    /// The first screen is up, over the whole window: what you are preparing for (`FirstLaunchView`).
    public bool IsOnboardingPresented
    {
        get => isOnboardingPresented;
        set => Set(ref isOnboardingPresented, value);
    }

    /// The first screen is done with: what was chosen is kept, or with null ("Just looking around") whatever was there stays.
    public void CompleteOnboarding(Preparing? chosen = null)
    {
        if (chosen is not null) UpdateSettings(s => s.Preparing = chosen);
        Defaults.OnboardingDone = true;
        if (Defaults.Persist) Defaults.Save();
        IsOnboardingPresented = false;
    }

    /// Help → Welcome to OpenGrind…: the first screen again, with what was chosen. Never over a room or a sheet.
    public void PresentWelcome()
    {
        if (!IsWindowFree) return;
        IsOnboardingPresented = true;
    }

    /// The window's XamlRoot, for the dialogs a pane opens (set by `RootView`).
    public Microsoft.UI.Xaml.XamlRoot? XamlRoot { get; set; }

    /// The window came back to the front: the microphone's privacy switch is read again, and a plan bought in the browser is seen now, where the plan is on screen.
    ///
    /// A window left open for days would otherwise show the list and counts from launch: the catalog is checked again once the last check is an
    /// hour old (the server publishes hourly), or ten minutes after one that failed, never during a session. Flags are tried whatever the
    /// catalog's state, so they never wait on it.
    public void BecameActive()
    {
        SendFlags();
        CheckShareNotices();
        RefreshMicrophone();
        if (CanStartSomethingNew && CatalogSyncState.IsDue(CatalogSync, LastSyncAttempt, DateTimeOffset.Now)) _ = SyncCatalog();
        if (Account is null || !OffersPlan) return;
        var planOnScreen = (CurrentSection == Section.Settings && SettingsPane is SettingsPane.Models or SettingsPane.Account) || PlanSheet is not null || PlanBuy is not null
            || IsOnboardingPresented || IsAccountPopoverPresented || (Setup is not null && UsesPlan);
        if (planOnScreen) _ = RefreshPlan();
    }
}
