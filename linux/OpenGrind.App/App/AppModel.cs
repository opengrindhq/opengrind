using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Runner;
using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// The only ways the app builds the AI side: an interview's collaborators, the speech stack, and the microphone level meter.
public sealed record AIFactories
{
    public Func<AppModel, InterviewSetup, SessionServices> SessionServices { get; set; }
    public Func<OpenGrindPaths, SpeechStack> SpeechStack { get; set; }
    public Func<MicrophoneLevelMeter, Task> OpenMicrophone { get; set; }
    public APIKeyVerifier? KeyVerifier { get; set; }

    public AIFactories(
        Func<AppModel, InterviewSetup, SessionServices> sessionServices,
        Func<OpenGrindPaths, SpeechStack> speechStack,
        Func<MicrophoneLevelMeter, Task> openMicrophone,
        APIKeyVerifier? keyVerifier = null)
    {
        SessionServices = sessionServices;
        SpeechStack = speechStack;
        OpenMicrophone = openMicrophone;
        KeyVerifier = keyVerifier;
    }

    static AIFactories() => MicrophonePrivacy.Install();

    public static AIFactories Live => new(
        sessionServices: (app, setup) => app.LiveServices(setup),
        speechStack: paths => SpeechTestHooks.Stack(paths.Audio),
        openMicrophone: meter => meter.Start());
}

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
        public sealed record SystemDesignQuestion(string Id) : Route;
        public sealed record Story(string Id) : Route;
    }

    public static AppModel? Current { get; internal set; }

    public LaunchOptions Options { get; }

    /// A build that isn't a packaged Linux release (AppImage or system install), so it runs from where it was built.
    public static bool IsDevelopmentBuild()
    {
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APPIMAGE"))) return false;
        if (string.Equals(Environment.GetEnvironmentVariable("OPENGRIND_PACKAGED"), "1", StringComparison.Ordinal)) return false;
        var baseDir = AppContext.BaseDirectory;
        return !baseDir.StartsWith("/opt/opengrind", StringComparison.Ordinal) && !baseDir.StartsWith("/usr/", StringComparison.Ordinal);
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
            // M5 adds Linux release keys and update feed URL in formats/linux-update.schema.json + PointerPayload.Linux.
            return ServerConfig.Decode(copy.ToArray()) is { } server
                ? CatalogConfig.Standard(root, server).HeldPointer()?.Payload.Windows?.Update
                : null;
        }
        catch { return null; }
    }

    public LocalDefaults Defaults { get; }
    public OpenGrindPaths Paths { get; }
    public APIKeyStore Keys { get; }
    internal IAccountStoring AccountStore { get; }
    private readonly SettingsStore settingsStore;
    private readonly Dictionary<APIKeyAccount, APIKeyController> keyControllers;

    public AIFactories Factories { get; set; } = AIFactories.Live;
    public bool PreloadsSpeech { get; set; } = true;
    private SpeechStack? speechStack;

    public AppModel(LaunchOptions options)
    {
        Current = this;
        Options = options;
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
        appearance = Options.Appearance ?? settings.Appearance;
        colorTheme = OpenGrind.App.ColorTheme.Named(Options.Accent ?? (settings.Accent.Length == 0 ? null : settings.Accent));
        OpenGrind.App.ColorTheme.Current = colorTheme;
        LoadRecentPlaces();
        MakeRooms();
        ReadRooms();
        if (!Options.IsTour) networkWatch = new NetworkWatch(NetworkChanged);
        isOnboardingPresented = !IsRecovery && (Options.ForceOnboarding || (!Options.IsTour && !Defaults.OnboardingDone));
        account = AccountStore.Load();
        planSession.Set(account?.Session ?? "", account?.AccountID);
        plan = account is null ? null : planCache.Load();
        if (!IsRecovery) ResumeVoiceDownloadIfAsked();
    }

    public SpeechStack Speech() => speechStack ??= Factories.SpeechStack(Paths);

    public void PreloadSpeech(SessionKind kind, IOMode mode, VoiceSettings voice)
    {
        if (!PreloadsSpeech || Options.Demo || kind == SessionKind.Practice || mode == IOMode.Text) return;
        Speech().Preload(mode, voice, Settings.Recognition);
    }

    private VoiceSamplePlayer? voiceSamplePlayer;
    private SpeechDownloads? speechDownloadsTracker;
    private bool speechDownloadsMade;
    private MicrophoneAuthorization? microphone;
    private Type? lastVoiceStage;

    /// Runs something later on the UI thread; immediately when no UI loop is active (headless unit tests).
    internal static Action<Action> OnWindowThread() => work =>
    {
        try
        {
            if (Avalonia.Application.Current is null) { work(); return; }
            Dispatcher.UIThread.Post(work);
        }
        catch { work(); }
    };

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

    public bool CanPlayVoiceSample => CanStartSomethingNew;
    public void StopVoiceSample() => voiceSamplePlayer?.Stop();

    public SpeechDownloads SpeechDownloads
    {
        get
        {
            if (speechDownloadsTracker is { } made) return made;
            var later = OnWindowThread();
            var tracker = new SpeechDownloads(Speech(), Defaults, later);
            speechDownloadsTracker = tracker;
            tracker.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(SpeechDownloads.Downloaded)) Changed(nameof(SpeechDownloads));
                else if (e.PropertyName == nameof(SpeechDownloads.Voice) && tracker.Voice.GetType() != lastVoiceStage)
                {
                    lastVoiceStage = tracker.Voice.GetType();
                    Changed(nameof(SpeechDownloads));
                }
            };
            later(() =>
            {
                speechDownloadsMade = true;
                Changed(nameof(SpeechDownloads));
            });
            return tracker;
        }
    }

    public MicrophoneAuthorization Microphone => microphone ??= SpeechStack.MicrophoneAuthorizationNow;

    public void RefreshMicrophone()
    {
        var now = SpeechStack.MicrophoneAuthorizationNow;
        if (now == Microphone) return;
        microphone = now;
        Changed(nameof(Microphone));
    }

    public async Task RequestMicrophone()
    {
        if (SpeechStack.MicrophoneAuthorizationNow == MicrophoneAuthorization.NotDetermined) _ = await SpeechStack.RequestMicrophoneAccess();
        RefreshMicrophone();
    }

    public SpeechDownloads? SpeechDownloadsIfMade => speechDownloadsMade ? speechDownloadsTracker : null;

    public SessionServices Services(InterviewSetup setup) => Factories.SessionServices(this, setup);

    public SessionServices LiveServices(InterviewSetup setup) => new(
        new SessionServices.ModelsSource.Factory(Keys),
        speech: setup.Mode == IOMode.Text ? null : Speech(),
        runner: Runner,
        store: Store,
        plan: PlanAccess);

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

    public List<PriorProblem> PriorProblems(string excluding)
    {
        var format = Entry(excluding)?.Domain == "system-design" || SystemDesign.Listing(excluding) is not null ? SessionFormat.SystemDesign
            : Entry(excluding)?.IsBuild == true ? SessionFormat.Build : SessionFormat.Coding;
        return SessionStore.PriorProblems(History.Where(e => e.Problem.SessionFormat == format).ToList(), excluding,
            id => Entry(id)?.Topics.Select(TopicName).ToList() ?? []);
    }

    // Runner, sessions, rooms & explore state

    private LocalCodeRunner? runner;
    public LocalCodeRunner Runner => runner ??= new LocalCodeRunner();
    private SessionStore? store;
    public SessionStore Store => store ??= new SessionStore(Paths);
    private BuildDraftStore? buildDrafts;
    public BuildDraftStore BuildDrafts => buildDrafts ??= new BuildDraftStore(Paths);

    public List<SessionHistoryEntry> History { get; private set; } = [];
    private int historyRevision;

    public async void ReloadHistory()
    {
        var sessions = Store;
        var read = await Task.Run(() =>
        {
            try { return sessions.History(); }
            catch (Exception e) { Log.Error($"History couldn't be read: {e.Message}"); return []; }
        });
        History = read;
        HistoryRead = true;
        historyRevision += 1;
        Changed(nameof(History));
    }

    private List<string> historyPath = [];
    public List<string> HistoryPath
    {
        get => historyPath;
        set
        {
            historyPath = [.. value];
            Changed(nameof(HistoryPath));
        }
    }

    public void OpenReport(string sessionID)
    {
        var reports = CurrentSection == Section.History ? [.. HistoryPath] : new List<string>();
        if (reports.LastOrDefault() != sessionID) reports.Add(sessionID);
        Navigate(new LibraryPlace(Section.History, reports: reports));
    }

    public void ForgetReport(string id) => HistoryPath = [.. HistoryPath.Where(open => open != id)];

    public bool IsGone(string id) => Repo is { } repo && repo.Rid(id) is null && SystemDesign.Listing(id) is null;

    /// Nothing is open over the library (rooms land in Milestones 3 & 4).
    public bool CanStartSomethingNew => true;
    public bool IsSheetUp =>
        IsOnboardingPresented || ListSheet is not null || IsSignInPresented || PlanSheet is not null || IsKeySheetPresented || AsksToClearGoal;
    public LibraryPlace? RoomStartedFrom { get; set; }

    public bool CanGoBackCommand => FullSolution is not null || (!IsSheetUp && CanGoBack);

    public void GoBackCommand()
    {
        if (FullSolution is not null) FullSolution = null;
        else if (!IsSheetUp) Back();
    }

    // Explore & Cards

    public ExploreModel? ExploreModel { get; private set; }

    public ExploreModel ExploreScreenModel()
    {
        if (ExploreModel is { } kept) return kept;
        var made = new ExploreModel(this, ExploreSubjectMemory.ForData(Options.DataRoot, Defaults));
        ExploreModel = made;
        return made;
    }

    private ExploreModel? RandomList => CurrentSection == Section.Explore && Path.Count == 0 ? ExploreModel : null;
    public List<CatalogEntry> RandomCandidates() => RandomList?.ListedEntries() ?? [];
    public bool CanStartRandom(SessionKind kind) => RandomList?.ListedModes.Contains(kind) ?? true;
    public bool CanStartAssessmentRun() => false;
    public void StartAssessmentRun() { }

    public void StartRandom(SessionKind kind, List<string>? from = null) =>
        StartRandom(kind, from is null ? RandomCandidates() : [.. from.Select(Entry).OfType<CatalogEntry>()]);

    public void StartRandomInterview(List<string>? from = null) => StartRandom(SessionKind.Interview, from);

    public void StartRandom(SessionKind kind, List<CatalogEntry> among)
    {
        if (!IsWindowFree) return;
        var pool = among.Where(e => e.Supports(kind)).ToList();
        var last = History.FirstOrDefault(e => e.IsComplete)?.Problem.Id;
        if (RandomPick.Choose([.. pool.Select(e => (e.Id, Status(e.Id)))], kind, last) is not { } id) return;
        OpenQuestion(id);
    }

    public const string OpenCardKey = "openCard";
    public sealed record OpenCard(string Id, string? Deck);
    private OpenCard? openCard;
    public string? OpenCardID => openCard?.Id;
    public QuestionDeck? OpenCardDeck => openCard is { } card ? Deck(card.Id, card.Deck) : null;
    public RoomsModel Rooms { get; private set; } = null!;
    public Dictionary<string, CardMarkRecord> Marks => Rooms.Marks;
    private readonly RoomsMemoryStore memoryRooms = new();
    private int statusRevision;
    public int StatusRevision { get => statusRevision; private set => Set(ref statusRevision, value); }

    private void MakeRooms()
    {
        Rooms = new RoomsModel(() => Repo, () => UserStore is { } user ? new UserRoomsStorage(user) : memoryRooms)
        {
            Updated = () => StatusRevision += 1,
        };
        Rooms.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(RoomsModel.StoryDates))
            {
                storyDates = Rooms.StoryDates;
                roomsRevision += 1;
                return;
            }
            if (e.PropertyName != nameof(RoomsModel.Marks)) return;
            cardMarks = Rooms.Marks;
            roomsRevision += 1;
            Changed(nameof(Marks));
        };
    }

    public bool IsCard(string id) => Entry(id)?.Domain == "fundamentals";
    public bool IsStory(string id) => Entry(id)?.Domain == "behavioural";

    private Dictionary<string, string> CardMemo(string id, IEnumerable<string> shown, string? title, Dictionary<string, int>? places = null) => new()
    {
        [OpenCardKey] = id,
        [QuestionDeck.MemoKey] = KeepDeck(new QuestionDeck(shown.Where(IsCard), id, title, showsBar: false, places)),
    };

    public void ShowCard(string id, List<string> among, string? title, Dictionary<string, int>? places = null)
    {
        foreach (var (key, value) in CardMemo(id, among, title, places)) SetMemo(key, value);
        NoteRecentPlace(new Route.Question(id));
        if (Progress.Goal is null && Path.LastOrDefault() is Route.List worked && Progress.LastList != worked.Id)
            UpdateProgress(p => p with { LastList = worked.Id });
    }

    public void CloseCard()
    {
        SetMemo(OpenCardKey, null);
        SetMemo(QuestionDeck.MemoKey, null);
    }

    public void StepCard(int step)
    {
        if (OpenCardID is not { } id) return;
        var deck = Deck(id, openCard?.Deck);
        if ((step < 0 ? deck.Before(id) : deck.After(id)) is { } target) SetMemo(OpenCardKey, target);
    }

    public void SettleOpenCard(List<string> among, string? title, Dictionary<string, int>? places = null)
    {
        if (OpenCardID is not { } id) return;
        if (among.Contains(id)) SetMemo(QuestionDeck.MemoKey, CardMemo(id, among, title, places)[QuestionDeck.MemoKey]);
        else CloseCard();
    }

    public void OpenRow(string id, List<string> among, string? title, bool toggles = true, Dictionary<string, int>? places = null)
    {
        if (IsCard(id))
        {
            if (id != OpenCardID) ShowCard(id, among, title, places);
            else if (toggles) CloseCard();
        }
        else if (IsStory(id)) OpenQuestion(id, among.Where(IsStory).ToList(), title, places: places);
        else OpenQuestion(id);
    }

    public string? OpenRandomListed(List<string> ids, string? title, Func<List<string>, string?>? pick = null)
    {
        pick ??= list => list.Count == 0 ? null : list[Random.Shared.Next(list.Count)];
        var notDone = ids.Where(id => !IsDone(id)).ToList();
        if (pick(notDone.Count == 0 ? ids : notDone) is not { } id) return null;
        OpenRow(id, ids, title, toggles: false);
        return id;
    }

    public void OpenListRow(string id, string listID, List<string> among, string? title, bool toggles = true, Dictionary<string, int>? places = null)
    {
        if (IsCard(id) || IsStory(id)) OpenRow(id, among, title, toggles, places);
        else OpenQuestion(id, listID);
    }

    public void OpenCardInExplore(string id)
    {
        var explore = ExploreScreenModel();
        if (CurrentSection == Section.Explore && Path.Count == 0 && explore.Kind == ExploreLayout.KindType.Cards && explore.ListedIDs().Contains(id))
        {
            ShowCard(id, explore.ListedIDs(), explore.CategoryName);
            return;
        }
        var here = Place with { Explore = explore.Choices };
        explore.ShowCard(id);
        var memo = CardMemo(id, explore.ListedIDs(), explore.CategoryName);
        Navigate(new LibraryPlace(Section.Explore, memo: memo, explore: explore.Choices), here);
        NoteRecentPlace(new Route.Question(id));
    }

    // The place on screen

    private Section section = Section.Home;
    public Section CurrentSection => section;

    private PageSolution? fullSolution;
    public PageSolution? FullSolution { get => fullSolution; set => Set(ref fullSolution, value); }

    private List<ShareNotice> shareNotices = [];
    public List<ShareNotice> ShareNotices { get => shareNotices; set => Set(ref shareNotices, value); }

    private Experience? shareDone;
    public Experience? ShareDone { get => shareDone; set => Set(ref shareDone, value); }

    public IQuestionMatching? QuestionMatcher { get; set; }
    public List<Route> Path { get; private set; } = [];

    private bool asksToClearGoal;
    public bool AsksToClearGoal { get => asksToClearGoal; set => Set(ref asksToClearGoal, value); }

    private ListSheet? listSheet;
    public ListSheet? ListSheet { get => listSheet; set => Set(ref listSheet, value); }

    private PlanBuyRequest? planBuy;
    public PlanBuyRequest? PlanBuy { get => planBuy; set => Set(ref planBuy, value); }

    private bool isSignOutConfirmPresented;
    public bool IsSignOutConfirmPresented { get => isSignOutConfirmPresented; set => Set(ref isSignOutConfirmPresented, value); }

    private CommunityClient.Login? linkConflict;
    public CommunityClient.Login? LinkConflict { get => linkConflict; set => Set(ref linkConflict, value); }

    private bool isAccountPopoverPresented;
    public bool IsAccountPopoverPresented { get => isAccountPopoverPresented; set => Set(ref isAccountPopoverPresented, value); }

    public bool PlanIsSample { get; set; }
    private bool samplePlanSessionRunning;
    public bool SamplePlanSessionRunning { get => samplePlanSessionRunning; set => Set(ref samplePlanSessionRunning, value); }

    // What you have done and chosen

    internal UserStore? UserStore { get; private set; }
    internal UserProgressStore? ProgressStore { get; private set; }
    private ICustomTestStoring? customTestStore;
    public ICustomTestStoring CustomTestStore => customTestStore ??= UserStore is { } user ? new UserRoomsStorage(user) : new RoomsMemoryStore();
    private LocalProgress progress = new();
    private LocalProgress lastSavedProgress = new();
    private int marksRevision;

    private string? userNotice;
    public string? UserNotice { get => userNotice; set => Set(ref userNotice, value); }

    public LaunchGuard.Decision LaunchDecision { get; }
    private readonly LaunchGuard? launchGuard;
    public string PreviousLaunchStep { get; }
    public bool IsRecovery => LaunchDecision == LaunchGuard.Decision.Recovery || TourShowsRecovery;

    private bool tourShowsRecovery;
    public bool TourShowsRecovery { get => tourShowsRecovery; set => Set(ref tourShowsRecovery, value); }

    public Uri RecoveryAPIBase => ApiBase;
    public Uri PrivacyPolicyURL => new(ApiBase.AbsoluteUri.TrimEnd('/') + "/privacy");

    public void FirstScreenShown()
    {
        if (IsRecovery) return;
        launchGuard?.ReachedFirstScreen();
    }

    public void ForgetCrashes() => launchGuard?.ReachedFirstScreen();

    public LocalProgress Progress
    {
        get => progress;
        set
        {
            if (ReferenceEquals(value, progress)) return;
            var old = progress;
            progress = value;
            if (!old.Marks.SequenceEqual(value.Marks)) marksRevision += 1;
            Changed(nameof(Progress));
            SaveProgress();
        }
    }

    public void UpdateProgress(Func<LocalProgress, LocalProgress> change) => Progress = change(progress);
    public bool ProgressIsReadOnly => ProgressStore is not { CanSave: true };

    private void SaveProgress()
    {
        if (ProgressStore is not { } checkedStore) return;
        if (!checkedStore.CanSave)
        {
            if (UserNotice is null) UserNotice = UserStore?.NoticeText() ?? new UserProgressError.SavingPaused().Message;
            return;
        }
        try
        {
            if (checkedStore.Save(progress, lastSavedProgress)) lastSavedProgress = progress;
        }
        catch (Exception e) { Log.Error($"user.db: {e.Message}"); }
    }

    // The look

    private AppAppearance appearance;
    public AppAppearance Appearance
    {
        get => appearance;
        set
        {
            if (!Set(ref appearance, value)) return;
            if (Options.Appearance is null && !Options.IsTour && settings.Appearance != value) UpdateSettings(p => p.Appearance = value);
        }
    }

    private ColorTheme colorTheme;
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
    public OpenGrindSettings Settings => settings;

    public bool ReducesAnimations => settings.ReducesAnimations(lowEnd: !Options.IsTour && lowEndMachine.Value);
    private static readonly Lazy<bool> lowEndMachine = new(() => LowEndMachine.Current || GraphicsAdapter.DrawsInSoftware());

    public string? SettingsProblem { get; private set; }

    private string? appProblem;
    public string? AppProblem { get => appProblem; set => Set(ref appProblem, value); }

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
        if (settings.Appearance != appearance && Options.Appearance is null) Appearance = settings.Appearance;
        if (Options.Accent is null && settings.Accent != colorTheme.Id && ColorTheme.All.Any(t => t.Id == settings.Accent)) ColorTheme = ColorTheme.Named(settings.Accent);
        Motion.SetReduced(ReducesAnimations);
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

    public APIKeyController KeyController(APIKeyAccount account) => keyControllers[account];
    public APIKeyController ClaudeKey => KeyController(APIKeyAccount.Anthropic);

    // The catalog

    public CatalogRepository? Repo { get; private set; }
    public SystemDesignModel SystemDesign { get; } = new();
    public CatalogFile? CatalogFile { get; private set; }
    public SyncClient? SyncClient { get; private set; }

    private int catalogRevision;
    public int CatalogRevision { get => catalogRevision; private set => Set(ref catalogRevision, value); }

    private bool isPreparingCatalog;
    public bool IsPreparingCatalog { get => isPreparingCatalog; private set => Set(ref isPreparingCatalog, value); }

    public Task<bool>? PagesFill { get; private set; }

    private bool isCatalogOpening = true;
    public bool IsCatalogOpening { get => isCatalogOpening; private set => Set(ref isCatalogOpening, value); }

    private bool historyRead;
    public bool HistoryRead { get => historyRead; private set => Set(ref historyRead, value); }

    private LoadingHold? loadingHold;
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
    public CatalogSyncState CatalogSync { get => catalogSync; private set => Set(ref catalogSync, value); }

    public DateTimeOffset? LastSyncAttempt { get; private set; }
    public DateTimeOffset? LastAccountCheck { get; private set; }
    public bool HasNetwork { get; private set; } = true;
    public bool CatalogUnreachable { get; private set; }
    private NetworkWatch? networkWatch;

    // Quitting

    public static readonly TimeSpan QuitReportGrace = TimeSpan.FromSeconds(12);

    public async Task<bool> ShouldQuit()
    {
        if (await PrepareForQuit() is not { } reason) return true;
        if (Options.IsTour || Options.SnapshotDirectory is not null) return true;
        return await ConfirmQuitWithoutDraft(reason);
    }

    public static string QuitWithoutDraftText(string reason)
    {
        var trimmed = reason.Trim();
        var sentence = trimmed.Length == 0 ? "" : ".!?".Contains(trimmed[^1]) ? trimmed : trimmed + ".";
        return $"{sentence} If you quit now, what you changed since it was last saved is lost.";
    }

    public Func<string, Task<bool>> ConfirmQuitWithoutDraft { get; set; } = _ => Task.FromResult(true);

    public Task<string?> PrepareForQuit(TimeSpan? grace = null)
    {
        _ = grace;
        Rooms?.KeepDraftsNow();
        return Task.FromResult<string?>(null);
    }
}
