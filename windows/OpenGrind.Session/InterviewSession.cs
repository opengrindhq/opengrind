using System.Diagnostics;
using System.Globalization;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Session;

/// One interview, from the setup screen to the saved report: the object the app and the
/// `opengrind` CLI drive.
///
/// ```csharp
/// var session = new InterviewSession(setup, settings, SessionServices.Live(speech: speech));
/// _ = Task.Run(async () => { await foreach (var state in session.StateUpdates()) model.State = state; });   // status, checklist
/// await session.Prepare();                      // keys, connection, cache, models, voice, phrases, runner, mic
/// await session.Start();                        // the interviewer opens
/// _ = Task.Run(async () => { await foreach (var snapshot in session.SnapshotUpdates()) model.Snapshot = snapshot; });
/// await session.CodeChanged(editorText);        // debounced by the editor
/// var run = await session.RunTests(editorText);
/// await session.Send("Can k be zero?");         // typed modes
/// await session.SetMicrophoneMuted(true);
/// var result = await session.End();             // saves, writes the report, returns it
/// ```
///
/// Lifecycle (`SessionStatus`): created → preparing → ready (or blocked, fixable and
/// re-preparable) → running → finishing → finished. The engine may end the interview by
/// itself (the interviewer closes, or time runs out); the session then saves and writes the
/// report on its own, and `End()` returns the same result.
///
/// Preparation never downloads anything and never fails silently: a missing key, missing
/// speech models or a refused microphone become a `SessionBlocker` the setup screen can show
/// (with `TextModeWouldHelp` when a text interview would work instead); problems the interview
/// can live with (no connection warm-up, a fallback voice, no toolchain for the language)
/// become warnings in `PreparationProgress`.
///
/// Swift's `actor`: its code runs on `Actor` (the engine's scheduler, `Platform/EngineActor.cs`), a public method is
/// `Task`-returning, and the reads Swift does with `await session.state` are properties that hop onto it.
public sealed class InterviewSession : IBoardFeedback
{
    public Guid Id { get; }
    public InterviewSetup Setup { get; }
    public OpenGrindSettings Settings { get; }
    /// What the engine runs with: the setup, with the title hidden in a random interview.
    public InterviewConfig EngineConfig { get; }
    /// `Settings.EngineSettings()`, computed once.
    public EngineSettings EngineSettings { get; }
    private readonly SessionServices services;
    internal readonly EngineActor Actor = new();

    private SessionState state;
    private EngineSnapshot? latestSnapshot;
    /// When each phase began, on this PC's clock (seconds), so a lesson's board picture is filed under the phase it was drawn in.
    private readonly List<(double At, Phase Phase)> phaseStarts = [];

    private readonly Broadcast<SessionState> stateBroadcast = new();
    private readonly Broadcast<EngineSnapshot> snapshotBroadcast = new();

    private ChatModels? models;
    private VoiceChoice? voiceChoice;
    /// The turn recogniser preparation settled on (voice mode).
    private RecognizerChoice? recognizerChoice;
    private SpeechIO? io;
    /// Keeps the speech models loaded from preparation until the audio is let go (`SpeechStack.Hold()`).
    private SpeechHold? speechHold;
    private InterviewEngine? engine;
    private SessionRecorder? recorder;
    private SessionDirectory? directory;
    private double? warmUpRoundTrip;
    /// Model calls the engine doesn't see (cache priming, the report), for the cost summary.
    private readonly List<(Usage Usage, string Model, ChatRequest.PurposeType Purpose)> extraCalls = [];
    /// The first cache priming, made while preparing, before the log is open: written to `events.jsonl` when the interview starts.
    private (Usage Usage, string Model, double Seconds)? primingCall;
    private EngineTask? prepareTask;
    private Task<SessionResult>? finishTask;
    private EngineTask? snapshotTask;
    /// Re-primes the talker's prompt cache after long silences, while the interview runs.
    private EngineTask? cacheKeeperTask;
    /// Follows the gate's `SpeechWhileMuted`, for "You're muted".
    private EngineTask? mutedSpeechTask;
    /// Takes "You're muted" down a while after the last speech heard while muted.
    private EngineTask? mutedHintTimer;
    private ReportInput? reportInput;
    private bool engineHasCode;
    /// The report (or summary) call while `Finish` waits on it, so a quit can cancel it.
    private CancellationTokenSource? reportCall;
    private Task<(WriteUp? WriteUp, Exception? Error)>? reportTask;
    /// `End(generateReport: false)` arrived while finishing: the report is abandoned.
    private bool reportSkippedAtQuit;
    /// The final quiet check while `Finish` waits on it, so a quit can cancel it.
    private CancellationTokenSource? finalCheckCall;
    /// The app is quitting: the final quiet check is skipped, as is anything else that can wait.
    private bool quitting;
    /// Whether the report is written when the interview ends and nobody said otherwise (the
    /// engine ending it, or `End()` without an argument); see `SetReportAtEnd(_)`.
    private bool reportAtEnd = true;
    /// The models in use: the settings' at first, then whatever the room switched to after a
    /// failure (`SwitchModel`). The report uses this one, so a switched report model sticks.
    private ModelSettings currentModelsValue;
    /// The talker's cache keeper's client is the one it was started with; a switch stops it.
    private TalkerCacheKeeper? talkerCacheWatcher;
    /// The interviewer's voice level as it leaves the speaker, for the orb (read, never
    /// observed: it changes 60 times a second). Silent in text mode and with supplied ports.
    public VoiceLevelMeter VoiceLevel { get; } = new();
    private readonly Lock inputs = new();
    /// Reads the editor's text when the interview ends; see `SetCodeSource(...)`.
    private (CodeSource Read, TimeSpan Timeout)? codeSource;
    private BoardPageCall? boardPage;
    private BoardSnapshot? joinBoard;
    private Action<int>? hintObserver;

    /// Reads the editor's current text; null when it can't (the page isn't loaded).
    public delegate Task<string?> CodeSource();

    public InterviewSession(InterviewSetup setup, OpenGrindSettings settings, SessionServices services)
    {
        Id = Guid.NewGuid();
        Setup = setup;
        // Learn's teacher speaks in the talker's place (`ModelRole.Voice(for:)`): from here on
        // the session's "talker" is the teacher's model, for the engine, the cache, the model
        // check and a switch after a failure alike. The record keeps it that way, as it ran.
        settings = settings.Copy();
        if (setup.SpeaksWithTeacher) settings.Models.Talker = settings.Models.Teacher;
        Settings = settings;
        this.services = services;
        var config = setup.EngineConfig;
        config.SpeechDictionary = SpeechVocabulary.CleanDictionary(settings.Recognition.Dictionary);
        // A recorder means a Python 3 was found: the rights give a lesson try and its sheet runs.
        if (services.RunRecorder is not null) config.RecordsRuns = true;
        EngineConfig = config;
        var engineSettings = settings.EngineSettings(services.BaseEngineSettings);
        // Push-to-talk is for the microphone; typed turns don't hold a key.
        engineSettings.PushToTalk = settings.Hearing.HoldToTalk && setup.Mode.HearsSpeech;
        // Learn's drawing policy, `teaching`, follows from its purpose (`InterviewConfig.DrawingPolicy`).
        if (setup.IsLearn) engineSettings.AdaptForLearning(sql: setup.Problem.Sql is not null);
        // A lesson's beats follow the room's speed control, from the speed last chosen.
        if (setup.Purpose == SessionPurpose.Learn) engineSettings.Silence.LessonSpeed = LessonSpeed.Nearest(settings.LessonSpeed);
        EngineSettings = engineSettings;
        currentModelsValue = CopyOf(settings.Models);
        state = new SessionState(
            new SessionStatus.Created(), new PreparationProgress(setup.Mode), new ProblemPresentation(setup, revealIdentity: false), false, null,
            null, null, []);
        stateBroadcast.Yield(state.Copy());
    }

    /// A session from the setup screen's choices.
    public InterviewSession(
        ProblemDossier problem, CodeLanguage language, double durationMinutes, Strictness strictness, IOMode mode,
        OpenGrindSettings settings, SessionServices services, bool isRandom = false)
        : this(
            new InterviewSetup(
                problem, language, durationMinutes, strictness, mode, isRandom, settings.Interview.InterviewerName, settings.Interview.CandidateName),
            settings, services) { }

    // MARK: - Reading what Swift reads with `await`

    /// The latest state; also delivered by `StateUpdates()`.
    public SessionState State => Read(() => state.Copy());

    /// The engine's latest snapshot; null before `Start()`.
    public EngineSnapshot? LatestSnapshot => Read(() => latestSnapshot);

    /// The models in use now.
    public ModelSettings CurrentModels => Read(() => currentModelsValue);

    /// The problem as the room may show it.
    public ProblemPresentation Problem => Read(() => state.Problem);

    private T Read<T>(Func<T> read) => Actor.IsOnActor ? read() : Actor.Run(read).GetAwaiter().GetResult();

    // MARK: - Observing

    /// The session's state now and after every change. Any number of subscribers; each gets the
    /// latest state first and then only the newest unread one.
    public IAsyncEnumerable<SessionState> StateUpdates() => stateBroadcast.Subscribe();

    /// The engine's snapshots (transcript, clock, phase, who is speaking, latency, notebook,
    /// usage), from `Start()` until the interview ends, when the stream finishes. Any number of
    /// subscribers; slow ones skip intermediate snapshots.
    public IAsyncEnumerable<EngineSnapshot> SnapshotUpdates() => snapshotBroadcast.Subscribe();

    /// Spend so far: the engine's talker and thinker calls plus cache priming and the report.
    public Task<CostSummary> CostSummary() => Actor.Run(() => new CostSummary(Ledger(latestSnapshot?.Usage ?? new UsageLedger())));

    /// Reply latency so far.
    public Task<LatencySummary> LatencySummary() => Actor.Run(() => new LatencySummary(recorder?.Latencies ?? [], warmUpRoundTrip));

    // MARK: - Preparing

    /// Gets everything ready so the first line is fast: chat models (and the key), the API
    /// connection, the talker's prompt cache, speech models, the voice and its phrase cache,
    /// the code runner and the microphone permission. Progress is in `State.Preparation`.
    ///
    /// Ends in `Ready` or `Blocked`. Call again after the user fixes a blocker; concurrent
    /// calls share one run. Safe to skip: `Start()` prepares if needed.
    public Task Prepare() => Actor.Run(async () =>
    {
        switch (state.Status)
        {
            case SessionStatus.Created or SessionStatus.Blocked:
                break;
            case SessionStatus.Preparing:
                if (prepareTask is { } running) await running.Value;
                return;
            default:
                return;
        }
        state.Preparation = new PreparationProgress(Setup.Mode);
        SetStatus(new SessionStatus.Preparing());
        var task = Actor.Spawn(() => RunPreparation());
        prepareTask = task;
        await task.Value;
    });

    private async Task RunPreparation()
    {
        Step(PreparationProgress.StepKind.ChatModels, new PreparationProgress.StepState.Running(null));
        var built = BuildModels(out var blocker);
        if (blocker is not null)
        {
            Block(PreparationProgress.StepKind.ChatModels, blocker);
            return;
        }
        var chatModels = built!;
        try
        {
            // The engine and the report load these templates later; a missing bundle resource
            // is better found now than at the end of a 45-minute interview.
            _ = new TalkerPrompt(EngineConfig);
            _ = new ThinkerSession(EngineConfig);
            if (Setup.IsLearn) _ = new LearnSummaryGenerator(Settings.ReportGenerator()); else _ = Settings.ReportGenerator();
        }
        catch (Exception error)
        {
            Block(PreparationProgress.StepKind.ChatModels, new SessionBlocker.SetupFailed($"The interviewer's prompts couldn't be loaded: {ErrorText.Describe(error)}"));
            return;
        }
        models = chatModels;
        Step(PreparationProgress.StepKind.ChatModels, new PreparationProgress.StepState.Done(Describe(chatModels)));

        var mode = Setup.Mode;
        var tasks = new List<Task<SessionBlocker?>> { PrepareModelCheck(), PrepareConnection(chatModels) };
        if (mode != IOMode.Text) tasks.Add(PrepareSpeech());
        tasks.Add(PrepareRunner());
        if (mode.HearsSpeech) tasks.Add(PrepareMicrophone());
        var found = (await Task.WhenAll(tasks)).OfType<SessionBlocker>().ToList();
        // Problems text mode can't fix come first: they need the user's attention either way.
        var first = found.FirstOrDefault(b => !b.TextModeWouldHelp) ?? found.FirstOrDefault();
        if (first is not null) SetStatus(new SessionStatus.Blocked(first));
        else SetStatus(new SessionStatus.Ready());
    }

    private ChatModels? BuildModels(out SessionBlocker? blocker)
    {
        blocker = null;
        switch (services.Models)
        {
            case SessionServices.ModelsSource.Provided provided:
                return provided.Models;
            case SessionServices.ModelsSource.Factory factory:
                try
                {
                    return new ChatModelFactory(Settings, factory.Keys, factory.Transport, services.Plan).MakeModels();
                }
                catch (ChatModelFactoryError.MissingAPIKey missing)
                {
                    blocker = new SessionBlocker.MissingAPIKey(missing.Account);
                }
                catch (ChatModelFactoryError error)
                {
                    blocker = new SessionBlocker.ModelConfiguration(error.Message);
                }
                catch (Exception error)
                {
                    blocker = new SessionBlocker.ModelConfiguration(ErrorText.Describe(error));
                }
                return null;
            default:
                throw new InvalidOperationException("A models source this session doesn't know.");
        }
    }

    private static string Describe(ChatModels models) => $"{models.Talker.ProviderName} talker, {models.Thinker.ProviderName} thinker";

    /// Whether each chosen model is in its provider's list for the key (talker, thinker and
    /// report: the roles an interview uses). Runs beside the connection warm-up with a short
    /// timeout, so it adds nothing to the start; only a list that came back without the model,
    /// or a refused key, blocks. No answer is noted quietly and never blocks.
    private async Task<SessionBlocker?> PrepareModelCheck()
    {
        if (services.EffectiveModelCheck is not { } check)
        {
            Step(PreparationProgress.StepKind.ModelCheck, new PreparationProgress.StepState.Skipped("The models are supplied with the session."));
            return null;
        }
        Step(PreparationProgress.StepKind.ModelCheck, new PreparationProgress.StepState.Running(null));
        List<ModelRole> roles = [ModelRole.Talker, ModelRole.Thinker, ModelRole.Report];
        var results = await check(Settings, roles);
        var problems = new List<ModelProblem>();
        foreach (var role in roles)
        {
            if (results.GetValueOrDefault(role) is { BlocksStart: true } result) problems.Add(new ModelProblem(role, Settings.Models[role], result));
        }
        if (problems.Count > 0)
        {
            var blocker = new SessionBlocker.ModelsUnavailable(problems);
            Step(PreparationProgress.StepKind.ModelCheck, new PreparationProgress.StepState.Failed(blocker.Message));
            return blocker;
        }
        // The plan's server has no list to ask: it chooses the models and refuses any other.
        if (roles.All(r => Settings.Models[r].Plan is not null))
        {
            Step(PreparationProgress.StepKind.ModelCheck, new PreparationProgress.StepState.Done("The plan chooses the models"));
            return null;
        }
        var unconfirmed = roles.Where(r => results.GetValueOrDefault(r) is ModelCheckResult.Unknown).ToList();
        Step(PreparationProgress.StepKind.ModelCheck, new PreparationProgress.StepState.Done(
            unconfirmed.Count == 0 ? "In the providers' lists" : $"Not confirmed for {string.Join(", ", unconfirmed.Select(r => r.DisplayName)).ToLowerInvariant()}"));
        return null;
    }

    /// The speech and microphone steps' note when `SessionServices.SpeechPortsFactory` is set.
    private const string PortsSupplied = "The ears and mouth are supplied with the session.";

    /// Connection warm-up, then cache priming. Only the key being refused blocks.
    private async Task<SessionBlocker?> PrepareConnection(ChatModels chatModels)
    {
        var provider = Settings.Models.Talker.Provider;
        // Two gates, not one: a connection can be warmed only where there is somewhere to warm it, and a Claude talker's prompt cache
        // is primed whether or not it is (the plan's server has no model-list route, yet its Claude route has a cache).
        if (chatModels.TalkerWarmsUp)
        {
            Step(PreparationProgress.StepKind.Connection, new PreparationProgress.StepState.Running(null));
            var roundTrip = await chatModels.WarmUp();
            warmUpRoundTrip = roundTrip;
            if (roundTrip is { } seconds)
                Step(PreparationProgress.StepKind.Connection, new PreparationProgress.StepState.Done(string.Format(CultureInfo.InvariantCulture, "{0:F0} ms round trip", seconds * 1000)));
            else
                Step(PreparationProgress.StepKind.Connection, new PreparationProgress.StepState.Warning($"Couldn't reach the {provider.DisplayName} API. The first reply may be slow or fail."));
        }
        else
        {
            Step(PreparationProgress.StepKind.Connection, new PreparationProgress.StepState.Skipped("The talker has no connection to warm up."));
        }

        if (!chatModels.TalkerIsClaude)
        {
            if (chatModels.TalkerWarmsUp)
            {
                // Gemini and OpenAI cache a repeated prefix by themselves from the first real call.
                Step(PreparationProgress.StepKind.PromptCache, new PreparationProgress.StepState.Skipped($"{provider.DisplayName} caches the prompt by itself."));
            }
            else
            {
                Step(PreparationProgress.StepKind.PromptCache, new PreparationProgress.StepState.Skipped("The talker has no prompt cache to prime."));
            }
            return null;
        }
        Step(PreparationProgress.StepKind.PromptCache, new PreparationProgress.StepState.Running(null));
        try
        {
            var started = services.Clock.Now;
            if (await chatModels.PrimeTalkerCache(EngineConfig, EngineSettings) is { } usage)
            {
                // Counted in the cost summary and logged once the log is open, like every other model call.
                extraCalls.Add((usage, EngineSettings.TalkerModel, ChatRequest.PurposeType.Warmup));
                primingCall = (usage, EngineSettings.TalkerModel, services.Clock.Now - started);
                var detail = usage.CacheWriteTokens > 0
                    ? $"{usage.CacheWriteTokens} tokens written"
                    : $"already warm ({usage.CacheReadTokens} tokens)";
                Step(PreparationProgress.StepKind.PromptCache, new PreparationProgress.StepState.Done(detail));
            }
            else
            {
                Step(PreparationProgress.StepKind.PromptCache, new PreparationProgress.StepState.Skipped("Nothing to prime."));
            }
        }
        catch (ChatModelError error) when (Settings.Models.Talker.Plan is not null)
        {
            // On the plan a refusal is the plan's: its own words and fix, never "the key". One that can pass is only a warning.
            if (PlanBlocker(error) is { } blocker)
            {
                Step(PreparationProgress.StepKind.PromptCache, new PreparationProgress.StepState.Failed(blocker.Message));
                return blocker;
            }
            Step(PreparationProgress.StepKind.PromptCache, new PreparationProgress.StepState.Warning(
                $"The prompt cache couldn't be primed ({ErrorText.Describe(error)}); the first reply will be slower."));
        }
        catch (ChatModelError.Http error) when (error.Status is 401 or 403)
        {
            var blocker = new SessionBlocker.ApiKeyRejected($"HTTP {error.Status}: {error.ErrorMessage}");
            Step(PreparationProgress.StepKind.PromptCache, new PreparationProgress.StepState.Failed(blocker.Message));
            return blocker;
        }
        catch (ChatModelError.MissingAPIKey)
        {
            var blocker = new SessionBlocker.MissingAPIKey(APIKeyAccount.Anthropic);
            Step(PreparationProgress.StepKind.PromptCache, new PreparationProgress.StepState.Failed(blocker.Message));
            return blocker;
        }
        catch (Exception error)
        {
            Step(PreparationProgress.StepKind.PromptCache, new PreparationProgress.StepState.Warning(
                $"The prompt cache couldn't be primed ({ErrorText.Describe(error)}); the first reply will be slower."));
        }
        return null;
    }

    /// What a refusal of the plan's while preparing means for the start: a blocker when the session can't run on the plan as it
    /// stands (signed out, nothing left, this account, an old app), null when the first reply may still work (busy, a moment's limit).
    internal static SessionBlocker? PlanBlocker(ChatModelError error)
    {
        PlanFailure failure;
        switch (error)
        {
            case ChatModelError.Http http: failure = PlanFailure.Read(http.Status, http.Type, http.ErrorMessage); break;
            case ChatModelError.MissingAPIKey: failure = new PlanFailure.Unauthorized(); break;
            default: return null;
        }
        return failure switch
        {
            PlanFailure.Unauthorized or PlanFailure.Forbidden or PlanFailure.NoPlan or PlanFailure.UsedUp or PlanFailure.DailyLimit
                or PlanFailure.UpdateRequired => new SessionBlocker.Plan(failure),
            _ => null,
        };
    }

    /// Speech models (voice mode), the voice, and the phrase cache.
    private async Task<SessionBlocker?> PrepareSpeech()
    {
        var mode = Setup.Mode;
        if (services.SpeechPortsFactory is not null)
        {
            foreach (var kind in new[] { PreparationProgress.StepKind.SpeechModels, PreparationProgress.StepKind.Voice, PreparationProgress.StepKind.Phrases })
                Step(kind, new PreparationProgress.StepState.Skipped(PortsSupplied));
            return null;
        }
        if (services.Speech is not { } speech)
        {
            var unavailable = new SessionBlocker.SpeechUnavailable();
            foreach (var kind in new[] { PreparationProgress.StepKind.SpeechModels, PreparationProgress.StepKind.Voice, PreparationProgress.StepKind.Phrases })
                Step(kind, new PreparationProgress.StepState.Failed(unavailable.Message));
            return unavailable;
        }
        // A second preparation (after a blocker) takes a new hold; the old one goes.
        var previousHold = speechHold;
        speechHold = speech.Hold();
        previousHold?.Release();
        if (mode.HearsSpeech)
        {
            // The recogniser in Settings, or a downloaded stand-in with a notice; never a download.
            var recognition = await speech.Recognizer(Settings.Recognition);
            recognizerChoice = recognition;
            var recognizer = recognition.Recognizer ?? recognition.Requested;
            var missing = speech.MissingRequiredModels(mode, recognizer);
            if (recognition.MissingModel is { } missingModel && !missing.Contains(missingModel)) missing.Add(missingModel);
            if (missing.Count > 0)
            {
                var blocker = new SessionBlocker.SpeechModelsMissing(missing);
                Step(PreparationProgress.StepKind.SpeechModels, new PreparationProgress.StepState.Failed(blocker.Message));
                Step(PreparationProgress.StepKind.Voice, new PreparationProgress.StepState.Skipped("Waiting for speech models."));
                Step(PreparationProgress.StepKind.Phrases, new PreparationProgress.StepState.Skipped("Waiting for speech models."));
                return blocker;
            }
            Step(PreparationProgress.StepKind.SpeechModels, new PreparationProgress.StepState.Running(0));
            var failures = await speech.LoadModels(mode, Settings.Voice, recognizer, (done, total) =>
                Actor.Run(() => Step(PreparationProgress.StepKind.SpeechModels, new PreparationProgress.StepState.Running((double)done / Math.Max(total, 1)))));
            var required = SpeechStack.RequiredModels(mode, recognizer).ToHashSet();
            var requiredFailures = failures.Where(f => required.Contains(f.Key))
                .OrderBy(f => RawEnum.Of(f.Key), StringComparer.Ordinal).Select(f => $"{f.Key.DisplayName}: {f.Value}").ToList();
            if (recognizer == TurnRecognizer.Apple)
            {
                try
                {
                    await speech.WarmAppleSpeech();
                }
                catch (Exception error)
                {
                    requiredFailures.Add($"{recognizer.DisplayName}: {ErrorText.Describe(error)}");
                }
            }
            if (requiredFailures.Count > 0)
            {
                var blocker = new SessionBlocker.SpeechModelsFailed(requiredFailures);
                Step(PreparationProgress.StepKind.SpeechModels, new PreparationProgress.StepState.Failed(blocker.Message));
                Step(PreparationProgress.StepKind.Voice, new PreparationProgress.StepState.Skipped("Waiting for speech models."));
                Step(PreparationProgress.StepKind.Phrases, new PreparationProgress.StepState.Skipped("Waiting for speech models."));
                return blocker;
            }
            // TTS models are the voice step's business (it falls back to the system voice).
            HashSet<ModelManager.Model> ttsModels = [ModelManager.Model.PocketTTS, ModelManager.Model.Kokoro];
            var degraded = failures.Keys.Where(k => !ttsModels.Contains(k)).Select(k => k.DisplayName).Order(StringComparer.Ordinal).ToList();
            var warnings = new List<string>();
            if (recognition.FallbackReason is { } reason) warnings.Add(reason);
            if (degraded.Count > 0) warnings.Add($"Running without {string.Join(", ", degraded)}; turn-taking will be less precise.");
            Step(PreparationProgress.StepKind.SpeechModels, warnings.Count == 0
                ? new PreparationProgress.StepState.Done(recognizer.DisplayName)
                : new PreparationProgress.StepState.Warning(string.Join(" ", warnings)));
        }

        // Talk and read has no voice to load and no lines to render: it reads its replies.
        if (!mode.SpeaksAloud) return null;
        Step(PreparationProgress.StepKind.Voice, new PreparationProgress.StepState.Running(null));
        var choice = await speech.Voice(Settings.Voice);
        voiceChoice = choice;
        var voiceName = $"{choice.Engine.EngineID}/{choice.Engine.VoiceID}";
        state.Voice = voiceName;
        state.VoiceFallbackReason = choice.FallbackReason;
        Step(PreparationProgress.StepKind.Voice, choice.FallbackReason is { } fallback
            ? new PreparationProgress.StepState.Warning(fallback) : new PreparationProgress.StepState.Done(voiceName));

        Step(PreparationProgress.StepKind.Phrases, new PreparationProgress.StepState.Running(0));
        var phrases = InterviewPhrases.Phrases(EngineConfig, EngineSettings);
        var rendered = await speech.Prerender(phrases, choice.Engine, (done, total) =>
            Actor.Run(() => Step(PreparationProgress.StepKind.Phrases, new PreparationProgress.StepState.Running((double)done / Math.Max(total, 1)))));
        Step(PreparationProgress.StepKind.Phrases, new PreparationProgress.StepState.Done($"{phrases.Count} lines ready, {rendered} rendered now"));
        return null;
    }

    /// Whether the language can run here, and the runner's one-time warm-up (C++'s
    /// precompiled runtime). A missing toolchain is a warning: the interview works, Run doesn't.
    private async Task<SessionBlocker?> PrepareRunner()
    {
        if (Setup.Problem.IsDesign || Setup.Problem.IsTalk)
        {
            Step(PreparationProgress.StepKind.Runner, new PreparationProgress.StepState.Skipped(
                Setup.Problem.IsTalk ? "Nothing to run: help on this question is talk only." : "Nothing to run in a system design session."));
            return null;
        }
        if (services.Runner is not { } runner)
        {
            Step(PreparationProgress.StepKind.Runner, new PreparationProgress.StepState.Skipped("No code runner in this session."));
            return null;
        }
        Step(PreparationProgress.StepKind.Runner, new PreparationProgress.StepState.Running(null));
        var language = Setup.Language;
        if (!(await runner.AvailableLanguages()).Contains(language))
        {
            Step(PreparationProgress.StepKind.Runner, new PreparationProgress.StepState.Warning($"{language.DisplayName} isn't installed on this PC, so running code won't work."));
            return null;
        }
        if (runner is LocalCodeRunner local && !await local.WarmUp(language))
        {
            Step(PreparationProgress.StepKind.Runner, new PreparationProgress.StepState.Warning($"Warming up {language.DisplayName} failed; the first run may be slow."));
            return null;
        }
        Step(PreparationProgress.StepKind.Runner, new PreparationProgress.StepState.Done(language.DisplayName));
        return null;
    }

    /// Microphone permission (voice mode). Asks the first time; never opens the microphone.
    private async Task<SessionBlocker?> PrepareMicrophone()
    {
        if (services.SpeechPortsFactory is not null)
        {
            Step(PreparationProgress.StepKind.Microphone, new PreparationProgress.StepState.Skipped(PortsSupplied));
            return null;
        }
        Step(PreparationProgress.StepKind.Microphone, new PreparationProgress.StepState.Running(null));
        bool granted;
        switch (SpeechStack.MicrophoneAuthorizationNow)
        {
            case MicrophoneAuthorization.Authorized: granted = true; break;
            case MicrophoneAuthorization.NotDetermined: granted = await SpeechStack.RequestMicrophoneAccess(); break;
            default: granted = false; break;
        }
        if (!granted)
        {
            var denied = new SessionBlocker.MicrophoneDenied();
            Step(PreparationProgress.StepKind.Microphone, new PreparationProgress.StepState.Failed(denied.Message));
            return denied;
        }
        Step(PreparationProgress.StepKind.Microphone, new PreparationProgress.StepState.Done(null));
        return null;
    }

    // MARK: - Running

    /// Starts the interview: creates the session directory (`config.json`, `events.jsonl`),
    /// the audio, and the engine, and has the interviewer open. Prepares first if needed.
    ///
    /// Throws `SessionError.NotReady` with the blocker if preparation didn't succeed,
    /// `AlreadyStarted`, or `StartFailed` if the audio engine or the interview engine
    /// couldn't be created.
    public Task Start() => Actor.Run(async () =>
    {
        switch (state.Status)
        {
            case SessionStatus.Created or SessionStatus.Blocked:
                await Prepare();
                break;
            case SessionStatus.Preparing:
                if (prepareTask is { } running) await running.Value;
                break;
            case SessionStatus.Ready:
                break;
            case SessionStatus.Running or SessionStatus.Finishing or SessionStatus.Finished:
                throw new SessionError.AlreadyStarted();
            default:
                throw new SessionError.NotReady(null);
        }
        switch (state.Status)
        {
            case SessionStatus.Ready: break;
            case SessionStatus.Blocked blocked: throw new SessionError.NotReady(blocked.Blocker);
            case SessionStatus.Running or SessionStatus.Finishing or SessionStatus.Finished: throw new SessionError.AlreadyStarted();
            default: throw new SessionError.NotReady(null);
        }
        if (models is not { } chatModels) throw new SessionError.NotReady(null);
        // Before the first await, so a second caller sees `Running`.
        SetStatus(new SessionStatus.Running());
        try
        {
            await Begin(chatModels);
        }
        catch (Exception error)
        {
            cacheKeeperTask?.Cancel();
            cacheKeeperTask = null;
            engine = null;
            io?.Shutdown();
            io = null;
            recorder?.Close();
            recorder = null;
            // Nothing happened yet: an empty folder would show in History as an interrupted interview.
            if (directory is { } created && services.Store is { } store)
            {
                try { store.Delete(created.Id); } catch { }
            }
            directory = null;
            state.Directory = null;
            // `Begin` throws `StartFailed` itself for its own checks; don't say "couldn't start" twice.
            var message = error is SessionError.StartFailed failed ? failed.Detail : ErrorText.Describe(error);
            SetStatus(new SessionStatus.Blocked(new SessionBlocker.SetupFailed(message)));
            throw new SessionError.StartFailed(message);
        }
    });

    private async Task Begin(ChatModels chatModels)
    {
        var record = new SessionRecord(
            Id, DateTimeOffset.NowInWholeSeconds, new SessionProblem(Setup.Problem), Setup.IsRandom, Setup.Language, Setup.DurationMinutes,
            Setup.Strictness, Setup.Mode, Setup.InterviewerName, Setup.CandidateName, Settings, Setup.Mode.SpeaksAloud ? state.Voice : null)
        {
            Kind = Setup.Kind,
        };
        if (Setup.Kind == SessionKind.Learn) record.Teaching = Setup.Teaching;
        if (services.Store is { } store)
        {
            try
            {
                var created = store.Create(record);
                directory = created;
                state.Directory = created.Url;
                // `Running` was published before the folder existed, and nothing else would
                // publish until the interview ended: the room had no folder all interview.
                Publish();
            }
            catch (Exception error)
            {
                state.SaveProblems.Add($"The session folder couldn't be created: {error.Message}");
            }
        }
        try
        {
            recorder = new SessionRecorder(directory?.EventsURL);
        }
        catch (Exception error)
        {
            state.SaveProblems.Add($"The session log couldn't be opened: {error.Message}");
            recorder = new SessionRecorder(null);
        }
        if (primingCall is { } call)
        {
            primingCall = null;
            Log(new SessionEvent.KindType.ModelCall(ChatRequest.PurposeType.Warmup, call.Model, call.Usage, ChatCompletion.StopReasonType.MaxTokens, null, call.Seconds), 0);
        }

        if (Setup.Mode != IOMode.Text)
        {
            if (services.SpeechPortsFactory is { } makePorts)
            {
                var ports = await makePorts(Setup.Mode, services.Clock);
                if (Setup.Mode.HearsSpeech && ports.Input is null)
                    throw new SessionError.StartFailed("A voice interview needs ears, and the supplied speech ports have none.");
                io = new SpeechIO(ports, Setup.Mode, services.Clock);
            }
            else
            {
                if (services.Speech is not { } speech || (voiceChoice is null && Setup.Mode.SpeaksAloud))
                    throw new SessionError.StartFailed(new SessionBlocker.SpeechUnavailable().Message);
                io = await speech.MakeIO(
                    Setup.Mode, voiceChoice?.Engine, recognizerChoice?.Recognizer, services.Clock, VoiceLevel, Settings.Hearing.Room.InputConfiguration,
                    SpeakingPace.Of(Settings, Setup.Purpose));
            }
            if (EngineSettings.PushToTalk && io?.Input is { } input)
            {
                await input.SetPushToTalk(true);
                state.TalkKey = Settings.Hearing.TalkKey;
            }
            if (io?.Input is { } gate)
            {
                var heard = gate.SpeechWhileMuted;
                mutedSpeechTask = Actor.Spawn(async token =>
                {
                    await foreach (var _ in heard.WithCancellation(token)) HeardWhileMuted();
                });
            }
        }

        var talker = chatModels.Talker;
        TalkerCacheKeeper? keeper = null;
        if (chatModels.TalkerCache is { } cache)
        {
            var watcher = new TalkerCacheKeeper(
                cache, services.Clock, ChatModels.TalkerPrimingRequest(EngineConfig, EngineSettings), outcome => Actor.Run(() => TalkerCacheReprimed(outcome)),
                services.TalkerCacheIdleLimit);
            talker = watcher.Watching(talker);
            keeper = watcher;
            talkerCacheWatcher = watcher;
        }

        var newEngine = new InterviewEngine(
            EngineConfig,
            new EngineDependencies(
                talker, chatModels.Thinker, io?.Input, io?.Output, services.Runner, services.Clock, recorder, services.RunRecorder, chatModels.Drawer),
            state.Problem.StarterCode, EngineSettings);
        engine = newEngine;
        // Help joins with the attempt's code in the engine already: a Run before any edit runs it, not the starter.
        if (Setup.IsHelp) engineHasCode = true;
        Action<int>? observer; BoardPageCall? page; BoardSnapshot? picture;
        lock (inputs) { observer = hintObserver; page = boardPage; picture = joinBoard; }
        if (observer is not null) await newEngine.SetHintObserver(observer);
        if (page is not null) await newEngine.SetBoardPage(page);
        if (picture is not null) await newEngine.SetJoinBoard(picture);
        if (keeper is not null) cacheKeeperTask = Actor.Spawn(token => keeper.Run(token));
        var snapshots = newEngine.Snapshots;
        snapshotTask = Actor.Spawn(async () =>
        {
            await foreach (var snapshot in snapshots) Received(snapshot);
            EngineEnded();
        });
        if (io is not null) await io.Attach(newEngine);
        await newEngine.Start();
    }

    private void Received(EngineSnapshot snapshot)
    {
        latestSnapshot = snapshot;
        if (phaseStarts.Count == 0 || phaseStarts[^1].Phase != snapshot.Phase) phaseStarts.Add((NowSeconds(), snapshot.Phase));
        snapshotBroadcast.Yield(snapshot);
    }

    private static double NowSeconds() => (double)Stopwatch.GetTimestamp() / Stopwatch.Frequency;

    /// The engine's snapshot stream finished: the interview is over, however it ended.
    private void EngineEnded()
    {
        snapshotBroadcast.Finish();
        if (finishTask is not null) return;
        finishTask = Actor.Run(() => Finish(EndReason.Completed, reportAtEnd));
    }

    private bool IsRunning => state.Status is SessionStatus.Running;

    // MARK: - Editor and candidate input

    /// Where the session reads the editor's text when the interview ends, however it ends.
    ///
    /// The editor's change feed is debounced (the app's sends at most every 2 s while typing),
    /// and when the engine ends the interview itself (time up, the interviewer's close) nobody
    /// flushed it: without this the saved final code, and the report's, could be seconds old.
    /// A source that hasn't answered within `timeout` is skipped, so a stuck page can't hold up
    /// the end. Set it any time before the end; null removes it.
    public void SetCodeSource(CodeSource? source, TimeSpan? timeout = null)
    {
        lock (inputs) codeSource = source is null ? null : (source, timeout ?? TimeSpan.FromSeconds(2));
    }

    /// Help on a system design page: the page's picture of the drawing, set before `Start()` so the teacher's first turn sees it.
    public void SetJoinBoard(BoardSnapshot? snapshot)
    {
        lock (inputs) joinBoard = snapshot;
    }

    /// The room's chain of calls to the board page's engine, for the trace and args calls a lesson that records makes.
    /// Set it any time; the engine gets it when it starts, or at once when it is running.
    public void SetBoardPage(BoardPageCall? call)
    {
        lock (inputs) boardPage = call;
        _ = Actor.Run(() => PassBoardPage(call));
    }

    private async Task PassBoardPage(BoardPageCall? call)
    {
        if (engine is { } running) await running.SetBoardPage(call);
    }

    /// The editor's contents changed (debounce keystrokes in the editor, ~300 ms).
    public Task CodeChanged(string code) => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return;
        engineHasCode = true;
        await running.CodeChanged(code);
    });

    /// The whiteboard has been still for a moment after a change: `snapshot` is its picture
    /// for the interviewer's models, `scene` the Excalidraw scene JSON to keep with the
    /// session (`board.excalidraw`, `board.png`; docs/mac/modules/board.md). The interviewer sees
    /// the picture when it next speaks or thinks; it never prompts a line by itself.
    public Task BoardChanged(BoardSnapshot snapshot, string scene) => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return;
        Save("the whiteboard", () => directory?.WriteBoard(scene, snapshot));
        // A lesson keeps the board as each stage ends, for its summary's steps: nothing else saves the board along the way.
        // Filed under the phase of its last stroke, not the one it settled in: the page waits for the board to be still.
        var now = NowSeconds();
        var starts = phaseStarts.Select(s => (At: -(now - s.At), s.Phase)).ToList();
        if (Setup.Kind == SessionKind.Learn && (PhaseOfPictureSettledAt(0, starts) ?? latestSnapshot?.Phase) is { } phase)
        {
            Save("the whiteboard's step", () => directory?.WriteStageBoard(snapshot, phase));
        }
        // A walkthrough keeps it by lesson step too, filed under the step on screen when the picture settled.
        if (Setup.Kind == SessionKind.Learn && latestSnapshot?.Lesson?.Current is { } current)
        {
            Save("the whiteboard's lesson step", () => directory?.WriteStepBoard(snapshot, current + 1));
        }
        await running.BoardChanged(snapshot);
    });

    /// How long the board page waits for the board to be still before it takes a picture (`stillMs` in the page's reporter.js).
    internal const double BoardStillSeconds = 2.0;

    /// The phase a picture that settled at `settled` was drawn in: the one under way `BoardStillSeconds` before, when its last
    /// stroke was at the latest. `starts` are when each phase began, in order, on the same clock.
    internal static Phase? PhaseOfPictureSettledAt(double settled, List<(double At, Phase Phase)> starts)
    {
        var drawn = settled - BoardStillSeconds;
        for (var index = starts.Count - 1; index >= 0; index--)
        {
            if (starts[index].At <= drawn) return starts[index].Phase;
        }
        return starts.Count == 0 ? null : starts[0].Phase;
    }

    /// The board page refused one of the interviewer's drawings; the engine tells the teacher. With `BoardReport` and
    /// `BoardCuesFailed`, what makes the session a `IBoardFeedback`.
    public Task DrawingFailed(string tag, string reason) => Actor.Run(async () =>
    {
        if (engine is { } running) await running.DrawingFailed(tag, reason);
    });

    /// The page took an older mark off to make room for a cue's; the engine tells the teacher.
    public Task BoardTookOff(string cue, string did) => Actor.Run(async () =>
    {
        if (engine is { } running) await running.BoardTookOff(cue, did);
    });

    /// What a cue did beyond what it asked, typed (a figure replaced, a mark taken off and why); the engine tells the models.
    public Task BoardEffects(string cue, List<BoardEffect> effects) => Actor.Run(async () =>
    {
        if (engine is { } running) await running.BoardEffects(cue, effects);
    });

    /// The board page refused a cue after its word was said, with its typed refusal; the engine tells the models.
    public Task DrawingRefused(BoardResult result, int seq) => Actor.Run(async () =>
    {
        if (engine is { } running) await running.DrawingRefused(result, seq);
    });

    /// The new board's report, after it opened or applied a tag of cues: the engine keeps the newest for the
    /// models' board line.
    public Task BoardReport(BoardReport report) => Actor.Run(async () =>
    {
        if (engine is { } running) await running.BoardReport(report);
    });

    /// A tag of cues the page never performed: the call failed, or the page refused it whole. Each cue is told
    /// as a refused drawing, and the tag stops counting as still to be drawn.
    public Task BoardCuesFailed(int seq, List<string> cues, string reason) => Actor.Run(async () =>
    {
        if (engine is { } running) await running.BoardCuesFailed(seq, cues, reason);
    });

    /// The candidate is drawing on the whiteboard (the page sends the first stroke at once,
    /// then at most one every 5 s). Drawing counts as working, as typing does: it holds off
    /// the silence nudges, and starts nothing.
    public Task BoardActivity() => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return;
        await running.BoardActivity();
    });

    /// The candidate edited an unsent reply in the reply box (the room sends at most one every 5 s). Like speech, it holds off
    /// the silence nudges, and starts nothing.
    public Task DraftActivity() => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return;
        await running.DraftActivity();
    });

    /// Runs the candidate's code against the dossier's tests and tells the interviewer.
    ///
    /// - Parameter code: the editor's current text. Pass it: the engine only knows code from
    ///   `CodeChanged`, and a debounced change may not have arrived yet. Without it, and before
    ///   any edit, the starter code runs (so Run on an untouched editor shows the starter failing
    ///   rather than running an empty file).
    public Task<RunResult?> RunTests(string? code = null) => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return null;
        if (code is not null)
        {
            engineHasCode = true;
            await running.CodeChanged(code);
        }
        else if (!engineHasCode)
        {
            engineHasCode = true;
            await running.CodeChanged(state.Problem.StarterCode);
        }
        return await running.RunTests();
    });

    /// A Codebase Interview: a work log line from the room's `CodebaseSession`, for the interviewer.
    public Task CodebaseWork(CodebaseWorkLogLine line, string? prompt = null) => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return;
        await running.CodebaseWork(line, prompt);
    });

    /// A Codebase Interview: the room's Run, with the project it ran as the code the interviewer sees.
    public Task CodebaseRan(RunResult result, ProblemDossier dossier, List<string> passedPhases, string project) => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return;
        engineHasCode = true;
        await running.CodeChanged(project);
        await running.CodebaseRan(result, dossier, passedPhases);
    });

    /// The candidate switched the editor to `language`; `code` is what it now shows (that
    /// language's draft, or its starter the first time) and `leaving` the code the previous
    /// language was left with. The engine logs it, tells the models in one event line, and
    /// runs and judges the new language from then on. A C++ or Java runtime is warmed in the
    /// background, as preparation does for the starting language.
    public Task SwitchLanguage(CodeLanguage language, string code, string? leaving) => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return;
        engineHasCode = true;
        await running.LanguageChanged(language, code, ProblemCatalog.StarterCode(Setup.Problem, language), leaving);
        if (services.Runner is LocalCodeRunner local) _ = Task.Run(() => local.WarmUp(language));
    });

    // MARK: - Help

    /// Told each hint level the teacher gives in a help session, so the room's footer moves on (`InterviewEngine.SetHintObserver`).
    /// Set it any time; the engine gets it when it starts, or at once when it is running.
    public void SetHintObserver(Action<int>? observer)
    {
        lock (inputs) hintObserver = observer;
        _ = Actor.Run(async () =>
        {
            if (engine is { } running) await running.SetHintObserver(observer);
        });
    }

    /// The learner opened hint `level` in the room during help: the teacher's ladder goes on from it.
    public Task HintShown(int level) => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return;
        await running.HintShown(level);
    });

    /// The learner showed the solution in the room during help: the teacher may walk through it from now on.
    public Task SolutionShown() => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return;
        await running.SolutionShown();
    });

    /// A typed message from the candidate: a complete turn (typed modes; also accepted in voice
    /// mode, for a quick note without speaking).
    public Task Send(string text) => Actor.Run(async () =>
    {
        if (!IsRunning || engine is not { } running) return;
        await running.CandidateTyped(text);
    });

    /// Mutes or unmutes the microphone (voice mode; a no-op otherwise). See `MicrophoneGate`.
    public Task SetMicrophoneMuted(bool muted) => Actor.Run(async () =>
    {
        if (io?.Input is not { } input) return;
        await input.SetMuted(muted);
        state.IsMicrophoneMuted = muted;
        if (!muted) StopMutedHint();
        // A mute ends a held turn the way a release does.
        if (muted && state.IsTalkHeld && engine is { } a) await a.SetTalkHeld(false);
        if (!muted && state.IsTalkHeld && engine is { } b) await b.SetTalkHeld(true);
        Publish();
    });

    /// How long "You're muted" stays up after the last speech heard while muted.
    internal const double MutedHintSeconds = 4;

    /// The gate dropped speech because the microphone is muted: say so, for a few seconds.
    private void HeardWhileMuted()
    {
        if (!state.IsMicrophoneMuted || !IsRunning) return;
        mutedHintTimer?.Cancel();
        mutedHintTimer = Actor.Spawn(async token =>
        {
            await Task.Delay(TimeSpan.FromSeconds(MutedHintSeconds), token);
            if (token.IsCancellationRequested) return;
            StopMutedHint();
        });
        if (state.IsTalkingWhileMuted) return;
        state.IsTalkingWhileMuted = true;
        Publish();
    }

    private void StopMutedHint()
    {
        mutedHintTimer?.Cancel();
        mutedHintTimer = null;
        if (!state.IsTalkingWhileMuted) return;
        state.IsTalkingWhileMuted = false;
        Publish();
    }

    /// The talk key or the room's hold button went down or up (push-to-talk; a no-op
    /// otherwise). Down opens the microphone; up ends the turn on the spot.
    public Task SetTalkHeld(bool held) => Actor.Run(async () =>
    {
        if (!EngineSettings.PushToTalk || !IsRunning || io?.Input is not { } input || state.IsTalkHeld == held) return;
        state.IsTalkHeld = held;
        // Down: the engine first, so the speech the gate lets through finds it holding.
        // Up: the gate first, so the ears end the speech before the engine stops waiting for it.
        if (held)
        {
            if (!state.IsMicrophoneMuted && engine is { } down) await down.SetTalkHeld(true);
            await input.SetTalkHeld(true);
        }
        else
        {
            await input.SetTalkHeld(false);
            if (engine is { } up) await up.SetTalkHeld(false);
        }
        Publish();
    });

    /// Freezes the interview clock and silences the interviewer.
    public Task Pause() => Actor.Run(async () =>
    {
        if (engine is { } running) await running.Pause();
    });

    public Task Resume() => Actor.Run(async () =>
    {
        if (engine is { } running) await running.Resume();
    });

    /// The lesson speed chosen in the room (`LessonSpeed`): the voice from its next sentence, and the teacher's beats from the next one
    /// that starts. Lessons only: an interview's pace is the setting's.
    public Task SetLessonSpeed(double speed) => Actor.Run(async () =>
    {
        if (Setup.Purpose != SessionPurpose.Learn) return;
        speed = LessonSpeed.Nearest(speed);
        var pace = SpeakingPace.Lesson(speed);
        if (io?.Output is { } output) await output.SetPace(pace.Rate, pace.SentencePause);
        if (engine is { } running) await running.SetLessonSpeed(speed);
    });

    /// A walkthrough's Go on: the next stretch now, ending a pause or a hold.
    public Task GoOn() => Actor.Run(async () =>
    {
        if (engine is { } running) await running.GoOn();
    });

    /// A walkthrough's step picked in the room's list, numbered from 1.
    public Task PickStep(int number) => Actor.Run(async () =>
    {
        if (engine is { } running) await running.PickStep(number);
    });

    /// A walkthrough's code step: the room put the solution in the editor, read only, in `language`. It is the teacher's code,
    /// so the engine keeps it out of theirs, and the end doesn't read it as theirs either.
    public Task ShowSolution(CodeLanguage language) => Actor.Run(async () =>
    {
        if (engine is { } running) await running.ShowSolution(language);
    });

    /// A walkthrough's Your turn: the learner writes the code themselves, from the starter the room brought back.
    public Task YourTurn() => Actor.Run(async () =>
    {
        if (engine is { } running) await running.YourTurn();
    });

    // MARK: - Model failures

    /// Asks the interviewer's model again after it failed (the room's Retry): the interview
    /// resumes and the failed request goes out again on the same model.
    public Task RetryTalker() => Actor.Run(async () =>
    {
        if (engine is { } running) await running.RetryTalker();
    });

    /// Starts the background analysis again after it stopped on a failure.
    public Task RetryThinker() => Actor.Run(async () =>
    {
        if (engine is { } running) await running.RetryThinker();
    });

    /// Puts `choice` in `role`'s place for the rest of this session (the room's Switch model).
    /// Nothing switches by itself: this runs only when the person picks a model.
    ///
    /// The talker and thinker are swapped inside the engine, which keeps the transcript, the
    /// code and the conversation; a talker failure stays paused until `RetryTalker()`. The
    /// report model is used by the next `RetryReport()`.
    ///
    /// Throws `ChatModelFactoryError` when the new choice can't be built (no key, no
    /// address), or `SessionError.CannotSwitchModel` for supplied models with no switcher.
    public Task SwitchModel(ModelRole role, RoleModel choice) => Actor.Run(async () =>
    {
        if (services.EffectiveModelSwitch is not { } makeModel) throw new SessionError.CannotSwitchModel();
        // The teacher is this session's talker (see the constructor).
        if (role == ModelRole.Teacher) role = ModelRole.Talker;
        var updated = Settings.Copy();
        updated.Models = CopyOf(currentModelsValue);
        updated.Models.Choose(choice, role);
        var model = makeModel(role, updated);
        currentModelsValue = updated.Models;
        switch (role)
        {
            case ModelRole.Talker:
            {
                // The keeper re-primes the old client's cache; the new talker warms its own.
                cacheKeeperTask?.Cancel();
                cacheKeeperTask = null;
                talkerCacheWatcher = null;
                var tuned = updated.EngineSettings(services.BaseEngineSettings);
                if (engine is { } running)
                    await running.ReplaceTalker(model, tuned.TalkerModel, tuned.TalkerEffort, tuned.TalkerThinking, tuned.TalkerMaxTokens);
                break;
            }
            case ModelRole.Thinker:
                if (engine is { } thinking) await thinking.ReplaceThinker(model, updated.Models.Thinker.Model, updated.Models.Thinker.Effort);
                break;
            case ModelRole.Report:
                if (models is { } chatModels) chatModels.Report = model;
                // The report still to write is now this model's to price.
                if (reportInput is { } input) state.ReportEstimate = ReportCostEstimator.Estimate(input, CurrentSettings);
                break;
            case ModelRole.Teacher:
                break;  // mapped to the talker above
            case ModelRole.Assistant:
                break;  // an interview has no assistant yet
        }
        Publish();
    });

    /// A copy of `models` that shares nothing with it, as a Swift value copy.
    private static ModelSettings CopyOf(ModelSettings models) => new OpenGrindSettings { Models = models }.Copy().Models;

    /// The settings with the models in use now.
    private OpenGrindSettings CurrentSettings
    {
        get
        {
            var current = Settings.Copy();
            current.Models = CopyOf(currentModelsValue);
            return current;
        }
    }

    // MARK: - Ending

    /// Ends the interview (if the engine hasn't already), saves everything, writes the report
    /// with the report model, and returns the result. Idempotent: every caller gets the same
    /// result, including when the interviewer ended the interview itself.
    ///
    /// - Parameter generateReport: false skips the report (a dry run, a cancelled session, the
    ///   person's choice); it can be written later with `RetryReport()`. Null follows
    ///   `SetReportAtEnd(_)` (true unless told otherwise). While the session is already
    ///   finishing (the app is quitting during the report), false cancels the report call in
    ///   flight and the outcome says `SessionOutcome.ReportSkippedAtQuit`.
    /// - Parameter quitting: the app is quitting: the final quiet check is skipped (or abandoned,
    ///   while finishing), as the quit waits on this call.
    public Task<SessionResult> End(bool? generateReport = null, bool quitting = false) => Actor.Run(async () =>
    {
        if (quitting)
        {
            this.quitting = true;
            finalCheckCall?.Cancel();
        }
        if (finishTask is { } finishing)
        {
            if (generateReport == false) SkipReport();
            return await finishing;
        }
        if (engine is null) throw new SessionError.NotStarted();
        var write = generateReport ?? reportAtEnd;
        var task = Actor.Run(() => Finish(EndReason.UserEnded, write));
        finishTask = task;
        return await task;
    });

    /// Whether the interview's end writes the report by itself: when the engine ends it (time
    /// up, the interviewer's close) and on `End()` without an argument. True by default (the
    /// CLI, tests); the app sets it from `OpenGrindSettings.ReportAfterInterview`, and when it is
    /// false the session saves everything the report needs, publishes the estimate
    /// (`SessionState.ReportEstimate`) and finishes without it, for `RetryReport()` to write.
    public Task SetReportAtEnd(bool write) => Actor.Run(() => { reportAtEnd = write; });

    /// A quit while the report is being written: cancel the call (the clients stop the HTTP
    /// request when their stream's consumer is cancelled) and let `Finish` save the outcome.
    private void SkipReport()
    {
        if (state.Status is not SessionStatus.Finishing || reportSkippedAtQuit) return;
        reportSkippedAtQuit = true;
        finalCheckCall?.Cancel();
        reportCall?.Cancel();
    }

    /// Abandons the session: before `Start()` it stops preparation and releases the audio;
    /// while running it ends the interview without a report (what was said is still saved),
    /// and while finishing it abandons the report being written.
    public Task Cancel() => Actor.Run(async () =>
    {
        switch (state.Status)
        {
            case SessionStatus.Running or SessionStatus.Finishing:
                try { await End(generateReport: false); } catch { }
                break;
            case SessionStatus.Finished or SessionStatus.Cancelled:
                return;
            default:
                prepareTask?.Cancel();
                if (prepareTask is { } running) await running.Value;
                SetStatus(new SessionStatus.Cancelled());
                LetGoOfSpeech();
                break;
        }
    });

    /// The speech models may go once nothing else holds them (`SpeechIdleRelease`).
    private void LetGoOfSpeech()
    {
        speechHold?.Release();
        speechHold = null;
    }

    /// Leaves a session where nothing happened yet: it ends without a report, then its folder is
    /// deleted, as a start that failed deletes it, so History doesn't list an interview nobody did.
    public Task Discard() => Actor.Run(async () =>
    {
        var id = directory?.Id ?? (state.Directory is { } path ? Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar, '/')) : null);
        await Cancel();
        if (id is not null && services.Store is { } store)
        {
            try { store.Delete(id); } catch { }
        }
        directory = null;
        state.Directory = null;
    });

    /// Writes the report again (after it failed, e.g. offline), saves it and updates the result.
    public Task<Report> RetryReport() => Actor.Run(async () =>
    {
        if (Setup.IsLearn) throw new SessionError.NoReportInput();
        if (await RetryWriteUp() is not WriteUp.ReportCase report) throw new SessionError.NoReportInput();
        return report.Report;
    });

    /// Writes Learn's summary again (after it failed), saves it and updates the result.
    public Task<LearnSummary> RetrySummary() => Actor.Run(async () =>
    {
        if (!Setup.IsLearn || Setup.IsHelp) throw new SessionError.NoReportInput();
        if (await RetryWriteUp() is not WriteUp.SummaryCase summary) throw new SessionError.NoReportInput();
        return summary.Summary;
    });

    private async Task<WriteUp> RetryWriteUp()
    {
        if (state.Status is not SessionStatus.Finished finished || reportInput is not { } input) throw new SessionError.NoReportInput();
        // The published result is never changed: the retry works on a copy.
        var result = finished.Result with { Outcome = finished.Result.Outcome with { } };
        var (writeUp, error) = await WriteReport(input, CancellationToken.None);
        if (error is not null)
        {
            // A failed attempt may still have been billed (a cut-off or refused answer).
            result.Outcome.ReportError = ErrorText.Describe(error);
            result.Outcome.ReportFailure = ReportFailure(error);
            result.Outcome.Cost = CostSummaryNow();
            Save("the outcome", () => directory?.WriteOutcome(result.Outcome));
            SetStatus(new SessionStatus.Finished(result));
            throw new SessionError.ReportFailed(ErrorText.Describe(error));
        }
        result.Apply(writeUp!);
        result.Outcome.ReportError = null;
        result.Outcome.ReportFailure = null;
        result.Outcome.Cost = CostSummaryNow();
        Save("the outcome", () => directory?.WriteOutcome(result.Outcome));
        SetStatus(new SessionStatus.Finished(result));
        return writeUp!;
    }

    private async Task<SessionResult> Finish(EndReason reason, bool generateReport)
    {
        // Help writes no summary: the practice goes on, and nobody would read it.
        generateReport = generateReport && !Setup.IsHelp;
        SetStatus(new SessionStatus.Finishing());
        cacheKeeperTask?.Cancel();
        cacheKeeperTask = null;
        var running = engine ?? throw new InvalidOperationException("finish() without an engine");
        // The code on screen, which the debounced change feed may not have delivered. Before
        // the engine ends it is simply the last change; after (the engine ended the interview
        // itself) the engine takes no more code, so the timeline is corrected below.
        // A walkthrough's solution on screen is the teacher's code, not the code they end with.
        var showsSolution = (await running.CurrentSnapshot()).Lesson?.CodeShown is not null;
        var screenCode = showsSolution ? null : await ReadCodeSource();
        if (screenCode is not null) await running.CodeChanged(screenCode);
        await running.End(reason);
        var snapshot = await running.CurrentSnapshot();
        latestSnapshot = snapshot;
        var input = await running.ReportInput();
        var finalLanguage = input.FinalLanguage;
        if (screenCode is not null && Timeline(
            input.CodeTimeline, screenCode, input.Elapsed, finalLanguage == Setup.Language ? null : finalLanguage) is { } timeline)
        {
            input.CodeTimeline = timeline;
            Log(new SessionEvent.KindType.Code(screenCode), input.Elapsed);
        }
        // The engine saw a hidden title in a random interview; the report names the problem. Saved without the wrong ideas' code.
        input.Config.Dossier = Setup.Problem.SavedForHistory;
        reportInput = input;
        // What the report would cost, for the end screen, before anything is spent on it. Help has none to write.
        state.ReportEstimate = Setup.IsHelp ? null : ReportCostEstimator.Estimate(input, CurrentSettings);
        Publish();
        io?.Shutdown();
        io = null;
        LetGoOfSpeech();
        mutedSpeechTask?.Cancel();
        mutedSpeechTask = null;
        mutedHintTimer?.Cancel();
        mutedHintTimer = null;
        state.IsMicrophoneMuted = false;
        state.IsTalkingWhileMuted = false;
        state.IsTalkHeld = false;

        var language = Setup.Language;
        Save("the transcript", () => directory?.WriteTranscript(input.Transcript));
        Save("the code", () => directory?.WriteCode(input.CodeTimeline, language));
        var drafts = input.OtherDrafts;
        Save("the other languages' drafts", () => directory?.WriteDrafts(drafts));
        if (input.FinalNotebook is { } notebook) Save("the notebook", () => directory?.WriteNotebook(notebook));
        Save("the report input", () => directory?.WriteReportInput(input));

        // The quiet check of the code as it stood at the end, for the report's fact
        // sheet. After the files are saved, so a crash meanwhile still leaves a finished session;
        // the report input is saved again with it. Skipped when the app is quitting.
        if (input.QuietChecks is not null && !quitting && !reportSkippedAtQuit)
        {
            var cts = new CancellationTokenSource();
            finalCheckCall = cts;
            var checks = await running.FinalQuietCheck(screenCode, cts.Token);
            finalCheckCall = null;
            if (checks is not null && !checks.SequenceEqual(input.QuietChecks))
            {
                input.QuietChecks = checks;
                reportInput = input;
                if (!Setup.IsHelp) state.ReportEstimate = ReportCostEstimator.Estimate(input, CurrentSettings);
                Publish();
                Save("the report input", () => directory?.WriteReportInput(input));
            }
        }

        WriteUp? writeUp = null;
        string? reportError = null;
        ModelFailure? reportFailure = null;
        if (generateReport && !reportSkippedAtQuit)
        {
            // Saved before the report call (a minute of Opus) and again after it, so a quit or
            // a crash meanwhile leaves a finished session that History can write the report
            // for, not an "interrupted" one.
            var pending = Outcome(snapshot, input, null, SessionOutcome.ReportPending);
            Save("the outcome", () => directory?.WriteOutcome(pending));
            var cts = new CancellationTokenSource();
            reportCall = cts;
            var task = Actor.Run(() => WriteReport(input, cts.Token));
            reportTask = task;
            var (written, error) = await task;
            if (written is not null) writeUp = written;
            else if (error is not null)
            {
                reportError = ErrorText.Describe(error);
                reportFailure = this.ReportFailure(error);
            }
            reportTask = null;
            reportCall = null;
        }
        if (generateReport && reportSkippedAtQuit && writeUp is null)
        {
            reportError = SessionOutcome.ReportSkippedAtQuit;
            Log(new SessionEvent.KindType.Notice(new EngineNotice(input.Elapsed, EngineNotice.KindType.ModelError, reportError)), input.Elapsed);
        }

        var outcome = Outcome(snapshot, input, null, reportError);
        outcome.ReportFailure = reportFailure;
        var result = new SessionResult(
            new SessionProblem(Setup.Problem), directory, outcome, null, input.Transcript, input.CodeTimeline.LastOrDefault()?.Code,
            input.TestRuns.Count == 0 ? null : input.TestRuns[^1].Result);
        if (writeUp is not null) result.Apply(writeUp);
        outcome = result.Outcome;
        Save("the outcome", () => directory?.WriteOutcome(outcome));
        recorder?.Close();
        state.Problem = new ProblemPresentation(Setup, revealIdentity: true);
        SetStatus(new SessionStatus.Finished(result));
        return result;
    }

    /// Runs the report model, records its usage, logs the call and saves `report.json`; in
    /// Learn, the same for the summary and `summary.json`.
    private async Task<(WriteUp? WriteUp, Exception? Error)> WriteReport(ReportInput input, CancellationToken cancellationToken)
    {
        if (models is not { } chatModels) return (null, new SessionError.NoReportInput());
        try
        {
            var call = new ReportCall(CurrentSettings.ReportGenerator(), chatModels.Report);
            var completion = Setup.IsLearn ? await call.CompleteSummary(input, cancellationToken) : await call.Complete(input, cancellationToken);
            // Billed whether or not it decodes (cut off, refused, unreadable), so it is counted
            // and logged before it is read.
            extraCalls.Add((completion.Usage, completion.Model, ChatRequest.PurposeType.Report));
            Log(ReportCall.LogLine(completion), input.Elapsed);
            if (Setup.IsLearn)
            {
                var (summary, repairs) = call.ReadSummary(completion, input.Elapsed);
                if (repairs is not null) Log(repairs, input.Elapsed);
                Save("the summary", () => directory?.WriteSummary(summary));
                return (new WriteUp.SummaryCase(summary), null);
            }
            var (report, notices) = call.Read(completion, input);
            foreach (var notice in notices) Log(notice, input.Elapsed);
            Save("the report", () => directory?.WriteReport(report));
            return (new WriteUp.ReportCase(report), null);
        }
        catch (Exception error)
        {
            return (null, error);
        }
    }

    /// A report failure sorted for the report screen's card; null for a cancelled call.
    private ModelFailure? ReportFailure(Exception error)
    {
        if (error is OperationCanceledException) return null;
        return ModelFailure.Of(error, ModelRole.Report, currentModelsValue.Report);
    }

    private SessionOutcome Outcome(EngineSnapshot snapshot, ReportInput input, Report? report, string? reportError) =>
        new(DateTimeOffset.NowInWholeSeconds, snapshot.EndReason ?? input.EndReason, input.Elapsed,
            input.PhaseTimeline.LastOrDefault(p => p.Phase != Phase.Ended)?.Phase ?? Phase.NotStarted, report?.Overall,
            reportError, input.TestRuns.Count == 0 ? null : new TestTally(input.TestRuns[^1].Result),
            new CostSummary(Ledger(snapshot.Usage)),
            new LatencySummary(recorder?.Latencies ?? [], warmUpRoundTrip),
            input.LanguageSwitches is null ? null : input.FinalLanguage);

    private CostSummary CostSummaryNow() => new(Ledger(latestSnapshot?.Usage ?? new UsageLedger()));

    /// The editor's text from the code source, or null when there is none, it has no text, or it
    /// doesn't answer within its timeout (real time: the interview clock may be a test's).
    private async Task<string?> ReadCodeSource()
    {
        (CodeSource Read, TimeSpan Timeout)? source;
        lock (inputs) source = codeSource;
        if (source is not { } known) return null;
        var read = Task.Run(async () =>
        {
            try { return await known.Read(); }
            catch { return null; }
        });
        var timer = Task.Delay(known.Timeout);
        var first = await Task.WhenAny(read, timer);
        return first == read ? await read : null;
    }

    /// The code timeline with the editor's text as its last snapshot, or null if it already is.
    /// A snapshot the engine took at the very end (the code it last heard, which the screen had
    /// moved past) is replaced rather than followed, so the end doesn't save two files for one
    /// moment. Empty code is left out, as the engine leaves it out.
    internal static List<CodeSnapshot>? Timeline(List<CodeSnapshot> timeline, string endingWith, double at, CodeLanguage? language = null)
    {
        if (endingWith.Length == 0 || (timeline.Count > 0 && timeline[^1].Code == endingWith)) return null;
        var result = timeline.ToList();
        // Only a snapshot of the same language is a stale copy of this moment: the one before a
        // switch is the draft left behind.
        if (result.Count > 0 && result[^1].At >= at && result[^1].Language == language) result.RemoveAt(result.Count - 1);
        result.Add(new CodeSnapshot(at, endingWith, language));
        return result;
    }

    /// The keeper re-primed the talker's cache (or tried to): counted under `Warmup` in the cost
    /// summary and logged like any model call, so the log still accounts for every token.
    private void TalkerCacheReprimed(TalkerCacheKeeper.Outcome outcome)
    {
        var elapsed = latestSnapshot?.Elapsed ?? 0;
        switch (outcome)
        {
            case TalkerCacheKeeper.Outcome.Primed primed:
                extraCalls.Add((primed.Usage, primed.Model, ChatRequest.PurposeType.Warmup));
                Log(new SessionEvent.KindType.ModelCall(ChatRequest.PurposeType.Warmup, primed.Model, primed.Usage, ChatCompletion.StopReasonType.MaxTokens, null, primed.Seconds), elapsed);
                break;
            case TalkerCacheKeeper.Outcome.Failed failed:
                Log(new SessionEvent.KindType.Notice(new EngineNotice(
                    elapsed, EngineNotice.KindType.ModelError, $"Re-priming the talker's prompt cache failed: {failed.Message}")), elapsed);
                break;
        }
    }

    /// Appends a line to `events.jsonl`. After the session's log is closed (a retried report),
    /// the line is appended through a short-lived sink.
    private void Log(SessionEvent.KindType kind, double elapsed)
    {
        var @event = new SessionEvent(elapsed, services.Clock.Now, kind);
        if (recorder is { IsClosed: false } open)
        {
            open.Record(@event);
        }
        else if (directory?.EventsURL is { } url)
        {
            try
            {
                var sink = new JSONLinesEventSink(url);
                sink.Record(@event);
                sink.Close();
            }
            catch { }
        }
    }

    // MARK: - Helpers

    private UsageLedger Ledger(UsageLedger engineUsage)
    {
        var ledger = engineUsage.Copy();
        foreach (var call in extraCalls) ledger.Record(call.Usage, call.Model, call.Purpose);
        return ledger;
    }

    /// Saving is best effort: a full disk mustn't lose the interview's result in memory.
    private void Save(string what, Action body)
    {
        try
        {
            body();
        }
        catch (Exception error)
        {
            state.SaveProblems.Add($"Couldn't save {what}: {ErrorText.Describe(error)}");
            Publish();
        }
    }

    private void Step(PreparationProgress.StepKind kind, PreparationProgress.StepState stepState)
    {
        state.Preparation[kind] = stepState;
        Publish();
    }

    private void Block(PreparationProgress.StepKind kind, SessionBlocker blocker)
    {
        state.Preparation[kind] = new PreparationProgress.StepState.Failed(blocker.Message);
        var skipped = SkippedReason(blocker);
        foreach (var step in state.Preparation.Steps.Where(s => !s.State.IsFinished))
            step.State = new PreparationProgress.StepState.Skipped(skipped);
        SetStatus(new SessionStatus.Blocked(blocker));
    }

    /// What the steps after a blocked one say: when they'll be checked, which depends on what blocked.
    internal static string SkippedReason(SessionBlocker blocker) => blocker switch
    {
        SessionBlocker.MissingAPIKey missing when missing.Account != APIKeyAccount.Anthropic => "Checked once the key is added.",
        SessionBlocker.MissingAPIKey or SessionBlocker.ApiKeyRejected => "Checked once Claude is set up.",
        SessionBlocker.ModelConfiguration => "Checked once the model settings are fixed.",
        _ => "Not checked.",
    };

    private void SetStatus(SessionStatus status)
    {
        state.Status = status;
        Publish();
    }

    private void Publish() => stateBroadcast.Yield(state.Copy());
}
