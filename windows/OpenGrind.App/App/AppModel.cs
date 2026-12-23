// Ported in part: the sections, routes, the place on screen, the settings, the keys and the account, the appearance and the
// colour theme, the catalog's state and the list sheet and goal question. Missing: sessions, rooms, the setup and start sheet, history, the other
// sheets, the search box and every other part of AppModel.swift the library's other screens and the rooms need.
//
// `Settings` is what the Mac calls `settings` (the models, the voice, the appearance), the file both apps share. `Defaults` is what the Mac
// keeps in UserDefaults (`LocalDefaults`, in `defaults.json`).
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The app's state, which every screen reads and changes. One per window.
public sealed partial class AppModel : Observable
{
    /// The sidebar's places. `Share` is the composer, reached from its own button.
    public enum Section { Home, Explore, Lists, Companies, Feed, History, Settings, Share }

    /// A page pushed inside a section: the back button pops it.
    public abstract record Route
    {
        public sealed record Question(string Id) : Route;
        public sealed record List(string Id) : Route;
        public sealed record Company(string Id) : Route;
        public sealed record Experience(int Id) : Route;
        /// A System Design question's page.
        public sealed record SystemDesignQuestion(string Id) : Route;
        public sealed record Story(string Id) : Route;
    }

    public LaunchOptions Options { get; }

    /// A build that isn't an installed release: no package identity, so it runs from where it was built.
    public static bool IsDevelopmentBuild()
    {
        try { _ = Windows.ApplicationModel.Package.Current.Id; return false; }
        catch { return true; }
    }
    /// The update address the pointer this PC holds names, read from files only (no database), so the updater can start before anything else opens.
    private static string? HeldUpdateAddress(string root)
    {
        try
        {
            using var stream = typeof(AppModel).Assembly.GetManifestResourceStream("formats/server.json");
            if (stream is null) return null;
            using var copy = new MemoryStream();
            stream.CopyTo(copy);
            return ServerConfig.Decode(copy.ToArray()) is { } server ? CatalogConfig.Standard(root, server).HeldPointer()?.Payload.Windows?.Update : null;
        }
        catch { return null; }
    }

    public LocalDefaults Defaults { get; }
    /// Topics on a question's page (View → Show topics on the Mac, an `@AppStorage` every view reads): the page's button and Ctrl+Alt+T flip it.
    public bool ShowTopics => Defaults.ShowTopics;
    public void ToggleShowTopics()
    {
        Defaults.ShowTopics = !Defaults.ShowTopics;
        if (!Options.IsTour) Defaults.Save();
        Changed(nameof(ShowTopics));
    }
    public OpenGrindPaths Paths { get; }
    public APIKeyStore Keys { get; }
    /// Where the signed-in account is kept (`Secrets`): the Credential Manager, or memory for tours and tests.
    internal IAccountStoring AccountStore { get; }
    private readonly SettingsStore settingsStore;
    private readonly Dictionary<APIKeyAccount, APIKeyController> keyControllers;

    /// The only ways the app builds the AI side (`AIFactories`): tests swap them, as the Mac's do.
    public AIFactories Factories { get; set; } = AIFactories.Live;
    /// Whether a question page and the start sheet load the speech models ahead of Start (`PreloadSpeech`). Off in tests, which would
    /// otherwise load this PC's real models.
    public bool PreloadsSpeech { get; set; } = true;
    private SpeechStack? speechStack;

    public AppModel(LaunchOptions options)
    {
        Current = this;
        Options = options;
        // A room came or went: a link kept with "Open when I finish" may open now (`AppModel+Links`). The Mac's are the rooms' didSet.
        PropertyChanged += (_, e) => { if (e.PropertyName is nameof(Interview) or nameof(Practice) or nameof(SystemDesignPractice)) RoomsChanged(); };
        Defaults = LocalDefaults.Load(Options.DataRoot);
        Defaults.Persist = !Options.IsTour;
        Paths = new OpenGrindPaths(Options.DataRoot);
        if (Options.UsesKeychain)
        {
            var root = Options.DataRoot;
            Updater = new SparkleUpdater(() => HeldUpdateAddress(root), PackageUpdates.Facts());
        }
        else
        {
            Updater = new NoUpdater();
        }
        // The launch, in this order: count it, start the updater, open user.db, then the rest.
        var launch = StartUp.Run(Paths, countsCrashes: !Options.DataRootGiven && !Options.IsTour && !Options.Demo, Updater);
        LaunchDecision = launch.Decision;
        launchGuard = launch.LaunchGuard;
        PreviousLaunchStep = launch.PreviousStep;
        UserStore = launch.User;
        ProgressStore = launch.User is null ? null : new UserProgressStore(launch.User);
        if (ProgressStore is { } saved) progress = lastSavedProgress = saved.Load();
        LoadQuestionFlags(launch.User);
        UserNotice = launch.User?.NoticeText(launch.ImportNotes);
        Keys = Secrets.Keys(options);
        AccountStore = Secrets.Account(options);
        keyControllers = Enum.GetValues<APIKeyAccount>().ToDictionary(a => a, a => new APIKeyController(a, Keys));
        settingsStore = new SettingsStore(Paths);
        var (loaded, problem) = settingsStore.LoadOrDefaults();
        settings = loaded;
        SettingsProblem = problem;
        Motion.SetReduced(ReducesAnimations);
        BoardMotion.Reduced = ReducesAnimations;
        appearance = Options.Appearance ?? settings.Appearance;
        colorTheme = OpenGrind.App.ColorTheme.Named(Options.Accent ?? (settings.Accent.Length == 0 ? null : settings.Accent));
        OpenGrind.App.ColorTheme.Current = colorTheme;
        LoadRecentPlaces();
        MakeRooms();
        ReadRooms();
        // A tour decides what the network is.
        if (!Options.IsTour) networkWatch = new NetworkWatch(NetworkChanged);
        // The first screen opens at a person's first launch, and never over a tour. The welcome before it kept the same mark, so someone who closed
        // that one never sees this one.
        isOnboardingPresented = !IsRecovery && (Options.ForceOnboarding || (!Options.IsTour && !Defaults.OnboardingDone));
        account = AccountStore.Load();
        planSession.Set(account?.Session ?? "", account?.AccountID);
        plan = account is null ? null : planCache.Load();
        if (!IsRecovery) ResumeVoiceDownloadIfAsked();
    }

    /// The speech stack, made on first use: only voice modes, the model downloads and the voice settings need it, and a text-only
    /// session should never create one.
    public SpeechStack Speech() => speechStack ??= Factories.SpeechStack(Paths);

    /// Starts loading the speech models a `kind` session in `mode` would use, so its Start finds them warm: they are let go a few minutes
    /// after the last voice session (`SpeechIdleRelease`). Only for Learn, Interview and help in a mode with speech; practice and typed
    /// sessions never make the speech stack. Only models already on disk.
    public void PreloadSpeech(SessionKind kind, IOMode mode, VoiceSettings voice)
    {
        if (!PreloadsSpeech || Options.Demo || kind == SessionKind.Practice || mode == IOMode.Text) return;
        Speech().Preload(mode, voice, Settings.Recognition);
    }

    private VoiceSamplePlayer? voiceSamplePlayer;
    private SpeechDownloads? speechDownloadsTracker;
    /// Set (a moment after) the tracker is made, so the sidebar sees it without making one.
    private bool speechDownloadsMade;
    private MicrophoneAuthorization? microphone;
    private Type? lastVoiceStage;

    /// Runs something later on the window's thread; at once where there is no window (a test).
    private static Action<Action> OnWindowThread()
    {
        var ui = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
        return work =>
        {
            if (ui is null || !ui.TryEnqueue(() => work())) work();
        };
    }

    /// The one voice sample player, made on first use. The demo's plays nothing (the demo makes no sound), so the tour can press it.
    public VoiceSamplePlayer VoiceSample
    {
        get
        {
            if (voiceSamplePlayer is { } made) return made;
            VoiceSamplePlayer player;
            if (Options.Demo)
            {
                player = VoiceSamplePlayer.Silent();
            }
            else
            {
                var stack = Speech();
                player = new VoiceSamplePlayer(new VoiceSamplePlayer.Backend(
                    voice: settings => stack.Voice(settings),
                    makeOutput: engine =>
                    {
                        var speed = Settings.SpeakingSpeed;
                        return Task.Run(() => stack.MakeSampleOutput(engine, speed));
                    }));
            }
            voiceSamplePlayer = player;
            return player;
        }
    }

    /// Samples wait while an interview is open: it owns the audio, and its voice is in use.
    public bool CanPlayVoiceSample => Interview is null && Practice is null;

    /// Stops a sample if one was ever started.
    public void StopVoiceSample() => voiceSamplePlayer?.Stop();

    /// Speech models on disk and downloading, made on first use (it needs the speech stack).
    public SpeechDownloads SpeechDownloads
    {
        get
        {
            if (speechDownloadsTracker is { } made) return made;
            var later = OnWindowThread();
            var tracker = new SpeechDownloads(Speech(), Defaults, later);
            speechDownloadsTracker = tracker;
            // Screens that list what is missing draw again when a model lands or the download changes stage, not on every tick of its progress
            // (the controls that show one listen to the tracker themselves).
            tracker.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(SpeechDownloads.Downloaded)) Changed(nameof(SpeechDownloads));
                else if (e.PropertyName == nameof(SpeechDownloads.Voice) && tracker.Voice.GetType() != lastVoiceStage)
                {
                    lastVoiceStage = tracker.Voice.GetType();
                    Changed(nameof(SpeechDownloads));
                }
            };
            // Not set here: this is often reached while a screen is drawing, which mustn't change what other screens listen to.
            later(() =>
            {
                speechDownloadsMade = true;
                Changed(nameof(SpeechDownloads));
            });
            return tracker;
        }
    }

    /// The microphone permission as last seen: read at launch, when the app comes back to the front (the privacy switch may have changed), and
    /// after the app asks. Listened to, so the start sheet follows it.
    public MicrophoneAuthorization Microphone => microphone ??= SpeechStack.MicrophoneAuthorizationNow;

    /// Reads the microphone permission again; changes it only when it differs.
    public void RefreshMicrophone()
    {
        var now = SpeechStack.MicrophoneAuthorizationNow;
        if (now == Microphone) return;
        microphone = now;
        Changed(nameof(Microphone));
    }

    /// Asks for the microphone if it hasn't been decided (Windows has nothing to ask: the privacy switch is the person's), then reads the answer.
    public async Task RequestMicrophone()
    {
        if (SpeechStack.MicrophoneAuthorizationNow == MicrophoneAuthorization.NotDetermined) _ = await SpeechStack.RequestMicrophoneAccess();
        RefreshMicrophone();
    }

    /// The tracker if something has made it, for screens that show a download only when there is one (the sidebar).
    public SpeechDownloads? SpeechDownloadsIfMade => speechDownloadsMade ? speechDownloadsTracker : null;

    /// The collaborators for one interview, through `Factories`.
    public SessionServices Services(InterviewSetup setup) => Factories.SessionServices(this, setup);

    /// The real collaborators: the demo's scripted models, or the settings' models and keys.
    public SessionServices LiveServices(InterviewSetup setup)
    {
        if (Options.Demo)
        {
            return new SessionServices(
                new SessionServices.ModelsSource.Provided(DemoFailures.Models(setup.Problem, setup.Language, setup.IsLearn, setup.Board, setup.Walks)),
                runner: Runner, store: Store, baseEngineSettings: DemoInterview.EngineSettings,
                modelCheck: DemoFailures.ModelCheck, modelSwitch: DemoFailures.ModelSwitch(setup.Problem, setup.Language, setup.Board));
        }
        // The recorder only once its `CanRecord()` has said yes; until then a lesson records nothing and has no try.
        return new SessionServices(
            new SessionServices.ModelsSource.Factory(Keys), speech: setup.Mode == IOMode.Text ? null : Speech(), runner: Runner, store: Store,
            plan: PlanAccess);
    }

    /// Remembers the setup screen's choices as the next defaults. The caller passes the old value for a choice the sheet didn't offer.
    public void RememberChoices(CodeLanguage language, double durationMinutes, Strictness strictness, TeachingStyle teaching, IOMode mode, VoiceSettings voice) =>
        UpdateSettings(s =>
        {
            s.Interview.Language = language;
            s.Interview.DurationMinutes = durationMinutes;
            s.Interview.Strictness = strictness;
            s.Interview.Teaching = teaching;
            if (!Options.Demo) s.Interview.Mode = mode;
            s.Voice = voice;
        });

    /// The problems in History, for Learn's teacher to connect a new one to: the same kind of session only.
    public List<PriorProblem> PriorProblems(string excluding)
    {
        var format = Entry(excluding)?.Domain == "system-design" || SystemDesign.Listing(excluding) is not null ? SessionFormat.SystemDesign
            : Entry(excluding)?.IsBuild == true ? SessionFormat.Build : SessionFormat.Coding;
        return SessionStore.PriorProblems(History.Where(e => e.Problem.SessionFormat == format).ToList(), excluding,
            id => Entry(id)?.Topics.Select(TopicName).ToList() ?? []);
    }

    // The place on screen

    private Section section = Section.Home;
    public Section CurrentSection => section;

    private PageSolution? fullSolution;
    /// The question page's solution, read across the whole window over the library. Leaving the page closes it.
    public PageSolution? FullSolution
    {
        get => fullSolution;
        set => Set(ref fullSolution, value);
    }

    private List<ShareNotice> shareNotices = [];
    /// The app's own notices about sharing, at the bottom right of the library's page (`ShareNotices`). A value: give back a new list.
    public List<ShareNotice> ShareNotices
    {
        get => shareNotices;
        set => Set(ref shareNotices, value);
    }

    private Experience? shareDone;
    /// The post just shared: Share shows its done screen until the page is left.
    public Experience? ShareDone
    {
        get => shareDone;
        set => Set(ref shareDone, value);
    }

    /// Asks the API's question matcher; tests and tours put a fake here. Null uses the API.
    public IQuestionMatching? QuestionMatcher { get; set; }

    /// The pages pushed on the section's first page.
    public List<Route> Path { get; private set; } = [];
    // What a page remembers and the list sheets

    /// Set to ask whether to clear the goal.
    private bool asksToClearGoal;
    public bool AsksToClearGoal
    {
        get => asksToClearGoal;
        set => Set(ref asksToClearGoal, value);
    }

    /// The sheet of the list and goal flows that is open, if one is.
    private ListSheet? listSheet;
    public ListSheet? ListSheet
    {
        get => listSheet;
        set => Set(ref listSheet, value);
    }

    // The account's sheets, alerts and popover

    private PlanBuyRequest? planBuy;
    /// The buy sheet (`PlanBuySheet`): the two offers, then the wait while paying in the browser, then done; null when it isn't up.
    public PlanBuyRequest? PlanBuy
    {
        get => planBuy;
        set => Set(ref planBuy, value);
    }

    private bool isSignOutConfirmPresented;
    /// "Sign out on this computer?" is asked.
    public bool IsSignOutConfirmPresented
    {
        get => isSignOutConfirmPresented;
        set => Set(ref isSignOutConfirmPresented, value);
    }

    private CommunityClient.Login? linkConflict;
    /// Adding this login answered 409: it already has its own OpenGrind account (`LinkConflictAlert`).
    public CommunityClient.Login? LinkConflict
    {
        get => linkConflict;
        set => Set(ref linkConflict, value);
    }

    private bool isAccountPopoverPresented;
    /// The sidebar's account popover is open.
    public bool IsAccountPopoverPresented
    {
        get => isAccountPopoverPresented;
        set => Set(ref isAccountPopoverPresented, value);
    }

    /// A tour's sample plan: nothing asks the plan's server, so what it set stays as it is.
    public bool PlanIsSample { get; set; }
    private bool samplePlanSessionRunning;
    /// A tour's sample says a session runs on the plan, for Sign out's disabled look (`SampleAccount`).
    public bool SamplePlanSessionRunning
    {
        get => samplePlanSessionRunning;
        set => Set(ref samplePlanSessionRunning, value);
    }

    // What you have done and chosen

    /// user.db, opened first at launch (`StartUp`). Null on the recovery screen, which opens no database.
    internal UserStore? UserStore { get; private set; }
    internal UserProgressStore? ProgressStore { get; private set; }
    private ICustomTestStoring? customTestStore;
    /// The tests a person added to coding questions in Practice: user.db when it is open, else in memory.
    public ICustomTestStoring CustomTestStore => customTestStore ??= UserStore is { } user ? new UserRoomsStorage(user) : new RoomsMemoryStore();
    private LocalProgress progress = new();
    private LocalProgress lastSavedProgress = new();
    private int marksRevision;

    /// What the launch says about your progress file, if anything: shown until dismissed.
    public string? UserNotice
    {
        get => userNotice;
        set => Set(ref userNotice, value);
    }

    private string? userNotice;

    /// What the launch guard decided at the start: normal, the bundled catalog, or recovery.
    public LaunchGuard.Decision LaunchDecision { get; }
    private readonly LaunchGuard? launchGuard;
    /// The step the launch before this one stopped at.
    public string PreviousLaunchStep { get; }
    /// The recovery screen is up: three launches in a row stopped before the first screen.
    public bool IsRecovery => LaunchDecision == LaunchGuard.Decision.Recovery || TourShowsRecovery;

    private bool tourShowsRecovery;
    /// The recovery screen, put up for the shell tour's picture of it.
    public bool TourShowsRecovery
    {
        get => tourShowsRecovery;
        set => Set(ref tourShowsRecovery, value);
    }

    /// Where the recovery screen's report goes. The signed pointer's `apiBase` once there is one (`SyncClient`), else the host in server.json.
    public Uri RecoveryAPIBase => ApiBase;

    /// The privacy policy, a page the API Worker serves beside the API: the same host as `ApiBase`, so a fork's server serves its own.
    public Uri PrivacyPolicyURL => new(ApiBase.AbsoluteUri.TrimEnd('/') + "/privacy");

    /// The first screen is up, so this launch wasn't a crash.
    public void FirstScreenShown()
    {
        if (IsRecovery) return;
        launchGuard?.ReachedFirstScreen();
    }

    /// Forgets the crashes (the recovery screen's Try again, before the app starts again).
    public void ForgetCrashes() => launchGuard?.ReachedFirstScreen();

    /// Marks, your lists, pins, your posts: saved on every change. A value: change a copy and give it back (`UpdateProgress`).
    public LocalProgress Progress
    {
        get => progress;
        set
        {
            if (ReferenceEquals(value, progress)) return;
            var old = progress;
            progress = value;
            if (!old.Marks.SequenceEqual(value.Marks)) marksRevision += 1;
            // Saved first, so a page told of the change reads the new statuses from user.db.
            SaveProgress();
            Changed(nameof(Progress));
        }
    }

    public void UpdateProgress(Func<LocalProgress, LocalProgress> change) => Progress = change(progress);

    /// Whether what you do here can't be kept: user.db isn't open for writing.
    public bool ProgressIsReadOnly => ProgressStore is not { CanSave: true };

    private void SaveProgress()
    {
        if (ProgressStore is not { } checkedStore) return;
        if (!checkedStore.CanSave)
        {
            // Saving waits (a newer app made user.db, or an upgrade failed): say why once, and go on with what is in memory.
            if (UserNotice is null) UserNotice = UserStore?.NoticeText() ?? new UserProgressError.SavingPaused().Message;
            return;
        }
        var store = checkedStore;
        try
        {
            if (!store.Save(progress, lastSavedProgress)) return;
            var before = lastSavedProgress.Marks;
            var changed = progress.Marks.Keys.Union(before.Keys).Where(id => progress.Marks.GetValueOrDefault(id) != before.GetValueOrDefault(id)).ToHashSet();
            lastSavedProgress = progress;
            if (changed.Count > 0)
            {
                store.RefreshStatuses(History, progress.Marks, only: changed);
                StatusRevision += 1;
            }
        }
        catch (Exception e) { Log.Error($"user.db: {e.Message}"); }
    }

    // The look

    private AppAppearance appearance;
    /// Match the system, light or dark: every window follows it at once. `--appearance=` sets it for one launch and is never saved.
    public AppAppearance Appearance
    {
        get => appearance;
        set
        {
            if (!Set(ref appearance, value)) return;
            if (Options.Appearance is null && !Options.IsTour && settings.Appearance != value) UpdateSettings(p => p.Appearance = value);
        }
    }

    /// Light to dark, or dark to light, from what is on screen (the system's look under Match the system): a room's theme switch and Ctrl+Alt+L.
    /// Match the system stays in Settings.
    public void SwitchTheme() => Appearance = Palette.IsDark ? AppAppearance.Light : AppAppearance.Dark;

    private ColorTheme colorTheme;
    /// The colour under the appearance. A switch recolours everything on screen, with nothing reset.
    public ColorTheme ColorTheme
    {
        get => colorTheme;
        set
        {
            if (!Set(ref colorTheme, value)) return;
            OpenGrind.App.ColorTheme.Current = value;
            Palette.Apply(Palette.IsDark);
            if (Options.Accent is null && !Options.IsTour && settings.Accent != value.Id) UpdateSettings(p => p.Accent = value.Id);
        }
    }

    // What you set in Settings

    private OpenGrindSettings settings;
    /// Everything Settings sets, saved to `settings.json` on every change (`UpdateSettings`): the models, the voice, the interview's defaults,
    /// the editor, the sign-in's server. A pane reads it and changes it only through `UpdateSettings`.
    public OpenGrindSettings Settings => settings;

    /// Whether the app's decoration stays still (Settings → Appearance → Reduce animations): your choice, else whether this is a low-end
    /// machine. A tour never asks the machine, so its pictures are the same on every one. `Motion` keeps a copy for the views. A PC that
    /// draws in software counts as low-end here too, whatever its cores (`GraphicsAdapter`).
    /// A choice made skips the machine's check, which asks DXGI for the adapter on the launch path.
    public bool ReducesAnimations => settings.ReduceAnimations ?? settings.ReducesAnimations(lowEnd: !Options.IsTour && lowEndMachine.Value);
    private static readonly Lazy<bool> lowEndMachine = new(() => LowEndMachine.Current || GraphicsAdapter.DrawsInSoftware());

    /// A problem reading or writing settings, shown as a banner. The next settings save that works clears it.
    public string? SettingsProblem { get; private set; }

    /// A link opened the nearest page to the one it named: said under the top row until dismissed or the next move (`AppModel+Links`).
    private string? linkNote;
    public string? LinkNote { get => linkNote; set => Set(ref linkNote, value); }
    /// A link that waits: for the catalog to open at launch, or for the room on screen to go ("Open when I finish").
    private AppLink? waitingLink;
    /// The link whose question is up over a room, and whether leaving for it saves what was done there (Back's Leave) or, with nothing
    /// done, drops it.
    private (AppLink Link, bool Asked)? linkOverRoom;

    /// Something that went wrong with what you did: a download, a vote, a post the server refused. Shown until it is dismissed.
    private string? appProblem;
    public string? AppProblem
    {
        get => appProblem;
        set => Set(ref appProblem, value);
    }

    /// Changes the settings and saves them when something changed. The same moment, every window follows the appearance and the colour. (The
    /// Mac assigns `app.settings`; its `didSet` does this.)
    public void UpdateSettings(Action<OpenGrindSettings> change)
    {
        var before = SettingsStore.Encode(settings);
        var recogniser = settings.Recognition.Model;
        var engine = settings.Voice.Engine;
        change(settings);
        var after = SettingsStore.Encode(settings);
        if (before.AsSpan().SequenceEqual(after)) return;
        SaveSettings();
        if ((settings.Recognition.Model != recogniser || settings.Voice.Engine != engine) && speechDownloadsTracker is { } downloads) ForgetUnneededVoiceModels(downloads);
        if (settings.Appearance != appearance && Options.Appearance is null && !Options.IsTour) Appearance = settings.Appearance;
        if (Options.Accent is null && settings.Accent != colorTheme.Id && ColorTheme.All.Any(t => t.Id == settings.Accent)) ColorTheme = ColorTheme.Named(settings.Accent);
        Motion.SetReduced(ReducesAnimations);
        BoardMotion.Reduced = ReducesAnimations;
        Changed(nameof(Settings));
    }

    private void SaveSettings()
    {
        try
        {
            settingsStore.Save(settings);
            SettingsProblem = null;
        }
        catch (Exception e)
        {
            SettingsProblem = $"Settings couldn't be saved: {e.Message}";
            Log.Error($"settings.json: {e.Message}");
        }
        Changed(nameof(SettingsProblem));
    }

    /// One key field per account (Settings → Keys); the start sheet shares them.
    public APIKeyController KeyController(APIKeyAccount account) => keyControllers[account];
    public APIKeyController ClaudeKey => KeyController(APIKeyAccount.Anthropic);

    // The catalog

    public CatalogRepository? Repo { get; private set; }
    /// System Design's listing, which its question pages read.
    public SystemDesignModel SystemDesign { get; } = new();
    public CatalogFile? CatalogFile { get; private set; }
    public SyncClient? SyncClient { get; private set; }

    private int catalogRevision;
    /// Bumped whenever catalog.db changes: screens read again when it does.
    public int CatalogRevision
    {
        get => catalogRevision;
        private set => Set(ref catalogRevision, value);
    }

    /// catalog.db is being made from the bundled shards (first launch, a damaged file): about a second, without the question pages.
    private bool isPreparingCatalog;
    public bool IsPreparingCatalog
    {
        get => isPreparingCatalog;
        private set => Set(ref isPreparingCatalog, value);
    }

    /// The question pages a first launch adds after its first screen (`CatalogFile.FillPages`); true when it added any. A page's read waits
    /// for it (`PagesReady`).
    public Task<bool>? PagesFill { get; private set; }

    private bool isCatalogOpening = true;
    public bool IsCatalogOpening
    {
        get => isCatalogOpening;
        private set => Set(ref isCatalogOpening, value);
    }

    private bool historyRead;
    /// History has been read once this launch. Until then an empty History says nothing.
    public bool HistoryRead
    {
        get => historyRead;
        private set => Set(ref historyRead, value);
    }

    private LoadingHold? loadingHold;
    /// A tour's stop holding the library in a loading state, to take its picture (`SharedTour`'s `loading:` stops). Never set otherwise.
    public LoadingHold? LoadingHold
    {
        get => loadingHold;
        set
        {
            if (loadingHold == value) return;
            loadingHold = value;
            Changed(nameof(LoadingHold));
            Changed(nameof(CatalogWait));
        }
    }

    private CatalogSyncState catalogSync = new CatalogSyncState.Idle();
    /// Where the catalog stands against the server.
    public CatalogSyncState CatalogSync
    {
        get => catalogSync;
        private set => Set(ref catalogSync, value);
    }

    /// When the last sync began, so a failed one is tried again after a while (`BecameActive`).
    public DateTimeOffset? LastSyncAttempt { get; private set; }
    /// When this launch last asked the API about the account (AccountCheck).
    public DateTimeOffset? LastAccountCheck { get; private set; }

    /// The system sees a network (`NetworkWatch`).
    public bool HasNetwork { get; private set; } = true;

    /// The last catalog request couldn't reach the server. Cleared when one gets through or the network comes back.
    public bool CatalogUnreachable { get; private set; }

    /// Null once `StopWatchingNetwork()` has run (tests, which decide what the network is).
    private NetworkWatch? networkWatch;

    // Quitting

    /// How long a report already being written gets to finish when the app quits.
    public static readonly TimeSpan QuitReportGrace = TimeSpan.FromSeconds(12);

    /// Whether the app may go: everything is saved for quitting, and a Build draft that couldn't be saved asks first.
    public async Task<bool> ShouldQuit()
    {
        if (await PrepareForQuit() is not { } reason) return true;
        if (Options.IsTour || Options.SnapshotDirectory is not null) return true;
        return await ConfirmQuitWithoutDraft(reason);
    }

    /// The question's words: the reason as one sentence, then what quitting loses.
    public static string QuitWithoutDraftText(string reason) =>
        $"{PracticeModel.AsSentence(reason)} If you quit now, what you changed since it was last saved is lost.";

    /// Asks before quitting when a Build draft couldn't be saved; the room promised the draft is kept. Cancel is the default, so Enter and Esc
    /// keep the app open. Swapped in tests.
    public Func<string, Task<bool>> ConfirmQuitWithoutDraft { get; set; } = _ => Task.FromResult(true);

    /// What closing the window does before the app goes, as the Mac's quit does: help still connecting is given up, help on ends so its
    /// practice is back, and a practice attempt is saved as it stands (a Build project stays a draft); an online assessment's clock stops
    /// first. The last strokes of a system design drawing are kept. A live interview is ended without a report, and a report being written
    /// gets `QuitReportGrace`. Returns why a Build draft couldn't be kept, or null.
    public async Task<string?> PrepareForQuit(TimeSpan? grace = null)
    {
        // A story typed and not yet saved waits in user.db for the next visit.
        Rooms?.KeepDraftsNow();
        if (HelpStart is not null) await CloseHelpStart();
        if (Interview?.IsHelp == true || HelpTurnOff is not null) await TurnOffHelp(steppingOn: false);
        if (Practice is { } practice)
        {
            practice.Assessment?.Stop();
            if (practice.Build is not null)
            {
                if (!await practice.FlushBuildDraft()) return practice.SaveProblem ?? PracticeModel.DraftProblemPrefix;
            }
            else if (practice.KeepsToResume)
            {
                // A Codebase practice stays unfinished, to resume.
                if (!await practice.FlushCodebaseKeep()) return practice.SaveProblem ?? PracticeModel.DraftProblemPrefix;
            }
            else
            {
                await practice.Finish();
            }
        }
        await CloseSystemDesign();
        if (Interview is { } interview) await interview.EndForQuit(grace ?? QuitReportGrace);
        return null;
    }
}
