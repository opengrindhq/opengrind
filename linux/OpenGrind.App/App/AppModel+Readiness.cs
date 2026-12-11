using Avalonia.Controls;
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

public abstract record OwnKeyReadinessResult
{
    private OwnKeyReadinessResult() { }
    public sealed record Ready : OwnKeyReadinessResult;
    public sealed record RejectedKey(APIKeyAccount Account) : OwnKeyReadinessResult;
    public sealed record MissingKey(APIKeyAccount Account) : OwnKeyReadinessResult;
    public sealed record SettingsProblem(string Why) : OwnKeyReadinessResult;
}

public sealed partial class AppModel
{
    private readonly Dictionary<APIKeyAccount, int> keysAcceptedThisRun = [];
    public TimeSpan KeyCheckTimeout { get; set; } = TimeSpan.FromSeconds(5);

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
            if (check == APIKeyController.StartCheck.Accepted) keysAcceptedThisRun[account] = KeyController(account).KeyChanges;
        var refused = results.Where(r => r.Check == APIKeyController.StartCheck.Refused).Select(r => (APIKeyAccount?)r.Account).FirstOrDefault();
        var unreached = results.Where(r => r.Check == APIKeyController.StartCheck.Unreached).Select(r => r.Account).ToList();
        return (refused, unreached);
    }

    public List<ModelManager.Model> MissingVoiceModels(IOMode mode = IOMode.Voice, VoiceSettings? voice = null)
    {
        if (mode == IOMode.Text) return [];
        return MissingVoiceModels(SpeechDownloads, mode, settings.Recognition, voice ?? settings.Voice);
    }

    public List<ModelManager.Model>? MissingVoiceModelsIfKnown(IOMode mode, VoiceSettings? voice = null)
    {
        if (mode == IOMode.Text) return [];
        if (SpeechDownloadsIfMade is not { } downloads) return null;
        return MissingVoiceModels(downloads, mode, settings.Recognition, voice ?? settings.Voice);
    }

    private static List<ModelManager.Model> MissingVoiceModels(SpeechDownloads downloads, IOMode mode, RecognitionSettings recognition, VoiceSettings voice) =>
        global::OpenGrind.App.SessionReadiness.SpeechModels(mode, recognition, voice, downloads.Downloaded, downloads.AppleInstalledIfKnown, downloads.IsAvailable)
            .Where(m => !downloads.IsDownloaded(m)).ToList();

    public void StartVoiceDownload(IOMode mode = IOMode.Voice, VoiceSettings? voice = null)
    {
        var models = MissingVoiceModels(mode, voice);
        if (models.Count == 0) return;
        SpeechDownloads.DownloadVoice(models);
    }

    public void ResumeVoiceDownloadIfAsked()
    {
        if (!ResumesVoiceDownload(Options, SpeechDownloads.AskedModels(Defaults))) return;
        SpeechDownloads.ResumeIfAsked(MissingVoiceModels(IOMode.Voice));
    }

    public void ForgetUnneededVoiceModels(SpeechDownloads downloads) => downloads.ForgetAsked(MissingVoiceModels(IOMode.Voice));

    public static bool ResumesVoiceDownload(LaunchOptions options, List<ModelManager.Model> asked) => options.ResumesDownloads && asked.Count > 0;

    public OwnKeyReadinessResult OwnKeyReadiness(bool speaksWithTeacher)
    {
        var roles = new List<ModelRole> { speaksWithTeacher ? ModelRole.Teacher : ModelRole.Talker, ModelRole.Thinker, ModelRole.Report };
        var accounts = new List<APIKeyAccount>();
        foreach (var role in roles)
            if (settings.Models[role].Provider.KeyAccount is { } account && !accounts.Contains(account)) accounts.Add(account);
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

    // Toolchains

    private ToolchainReport? toolchains;
    public ToolchainReport? Toolchains { get => toolchains; private set => Set(ref toolchains, value); }

    private DateTimeOffset? toolchainsCheckedAt;
    public DateTimeOffset? ToolchainsCheckedAt { get => toolchainsCheckedAt; private set => Set(ref toolchainsCheckedAt, value); }

    private bool isCheckingToolchains;
    public bool IsCheckingToolchains { get => isCheckingToolchains; private set => Set(ref isCheckingToolchains, value); }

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
    public SyncClient.UpdateStatus UpdateStatus { get => updateStatus; set => Set(ref updateStatus, value); }

    private bool updateBannerDismissed;
    public bool UpdateBannerDismissed { get => updateBannerDismissed; set => Set(ref updateBannerDismissed, value); }

    public IUpdaterHook Updater { get; }

    // The welcome

    private bool isOnboardingPresented;
    public bool IsOnboardingPresented { get => isOnboardingPresented; set => Set(ref isOnboardingPresented, value); }

    public void CompleteOnboarding()
    {
        Defaults.OnboardingDone = true;
        if (Defaults.Persist) Defaults.Save();
        IsOnboardingPresented = false;
    }

    public void PresentWelcome() => IsOnboardingPresented = true;

    /// The window's modal overlay host (`RootView.SheetLayer`), set by `RootView`.
    public Panel? SheetHost { get; set; }

    public void BecameActive()
    {
        SendFlags();
        CheckShareNotices();
        RefreshMicrophone();
        if (CanStartSomethingNew && CatalogSyncState.IsDue(CatalogSync, LastSyncAttempt, DateTimeOffset.Now)) _ = SyncCatalog();
        if (Account is null || !OffersPlan) return;
        var planOnScreen = (CurrentSection == Section.Settings && SettingsPane is SettingsPane.Models or SettingsPane.Account)
            || PlanSheet is not null || PlanBuy is not null || IsOnboardingPresented || IsAccountPopoverPresented
            || (Setup is not null && UsesPlan);
        if (planOnScreen) _ = RefreshPlan();
    }
}
