// Ported whole. The pure rules (the stages, what Start waits for, the Connecting card's rows, an "again"'s choices) are outside
// `#if !OG_PURE`, so OpenGrind.App.Tests compiles and tests them.
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The start sheet for one question, or a random pick: the session, the format, the language, how an interview runs, what is
/// still missing, and starting, which for Learn and Interview runs `InterviewSession.Prepare()` behind a short "Connecting…" checklist and then
/// `Start()`. The same model drives help's sheet.
public sealed partial class SetupModel : Observable
{
    public abstract record StageType
    {
        private StageType() { }

        public sealed record Choosing : StageType;
        /// Reading the dossier, or checking the key.
        public sealed record Loading : StageType;
        /// `Prepare()` is running; `Preparation` has the checklist.
        public sealed record Preparing : StageType;
        /// Prepared with warnings the user should see before starting.
        public sealed record Ready(List<string> Warnings) : StageType;
        public sealed record Blocked(SessionBlocker Blocker) : StageType;
        public sealed record Failed(string Message) : StageType;
        /// `Start()` is running; the room opens next.
        public sealed record Starting : StageType;
    }

#if !OG_PURE
    public Guid Id { get; } = Guid.NewGuid();
    public CatalogEntry Entry { get; }
    /// The problem's identity stays hidden: "Mystery problem · Medium".
    public bool IsRandom { get; }
    /// A system design question: no language, and Practice is the screen they came from.
    public SystemDesignDifficulty? DesignLevel { get; }
    public bool IsDesign => DesignLevel is not null;
    /// A SQL question: answered in SQL, so there is no language to choose.
    public bool IsSQL => Entry.IsSQL;

    private SessionKind kind;
    /// Learn, Practice or Interview: the button that opened the sheet, and changeable on it. Remembered as soon as it is chosen, except in
    /// System Design, which has no Practice to come back to as the default.
    public SessionKind Kind
    {
        get => kind;
        set
        {
            if (kind == value) return;
            kind = value;
            if (!IsDesign && value != SessionKind.Help) app?.UpdateSettings(s => s.Interview.Kind = value);
            // Learn and Interview never run a format that is a round alone: the sheet moves to the first that has an Interview, so the
            // Interview tile is never off where the format can't be changed (Learn has no Format row).
            if (value != SessionKind.Practice) LeavePracticeOnlyFormat();
            app?.PreloadSpeech(value, mode, voice);
            Changed(nameof(Kind));
        }
    }
    private CodeLanguage language;
    public CodeLanguage Language { get => language; set => Set(ref language, value); }
    /// A Build question's format: Practice runs any of them, an Interview implementation or classic. Learn is staged.
    private BuildFormat buildFormat = BuildFormat.Implementation;
    public BuildFormat BuildFormat { get => buildFormat; set => Set(ref buildFormat, value); }
    /// A converted low-level design question: a project in a language, and a round of fixed length.
    public bool IsBuild => Entry.IsBuild;
    /// A Codebase question's part of the sheet: its format, Fast or Strong, and the project's languages. In an online assessment, part 2's app
    /// task in the Assessment format.
    public CodebaseStartModel? Codebase { get; }
    /// An online assessment's sheet: both parts, picked as it opened and never named. `Entry` is part 2's app task, `Language` part 1's.
    public AssessmentRunSheet? Run { get; }
    private bool isCheckingKey;
    /// Start is checking the person's own key.
    public bool IsCheckingKey { get => isCheckingKey; private set => Set(ref isCheckingKey, value); }
    private string? keyCheckNote;
    /// Start went ahead without knowing whether a key works: the provider couldn't be reached in time. Said quietly.
    public string? KeyCheckNote { get => keyCheckNote; private set => Set(ref keyCheckNote, value); }
    private double durationMinutes;
    public double DurationMinutes { get => durationMinutes; set => Set(ref durationMinutes, value); }
    private Strictness strictness;
    public Strictness Strictness { get => strictness; set => Set(ref strictness, value); }
    /// How Learn's teacher runs the lesson, as last chosen. Start sends `TeachingToStart`, never this alone.
    private TeachingStyle teaching;
    public TeachingStyle Teaching { get => teaching; set => Set(ref teaching, value); }
    private IOMode mode;
    public IOMode Mode
    {
        get => mode;
        set
        {
            if (Set(ref mode, value)) app?.PreloadSpeech(kind, value, voice);
        }
    }
    private VoiceSettings voice;
    public VoiceSettings Voice { get => voice; set => Set(ref voice, value); }
    private StageType stage = new StageType.Choosing();
    public StageType Stage { get => stage; private set => Set(ref stage, value); }
    private PreparationProgress? preparation;
    public PreparationProgress? Preparation { get => preparation; private set => Set(ref preparation, value); }
    /// When this preparation began: the Connecting card's clock counts from it.
    public DateTimeOffset? PreparationStarted { get; private set; }

    public MicrophoneLevelMeter Meter { get; } = new();
    public OutputRouteWatcher Route { get; } = new();

    private readonly AppModel? app;
    /// Help's start sheet: the attempt the teacher joins (`IHelpedAttempt`). The same checks and Connecting card as Learn's
    /// setup; Start puts the help room over this attempt instead of opening a room of its own. Held weakly, as the Mac does.
    private readonly WeakReference<IHelpedAttempt>? helpFor;
    public IHelpedAttempt? HelpFor => helpFor is { } link && link.TryGetTarget(out var attempt) ? attempt : null;
    /// Made for help: stays so if the attempt goes (the weak link above), so Start never turns into a session of its own.
    private readonly bool madeForHelp;
    public bool IsHelp => madeForHelp;
    private InterviewSession? session;
    private CancellationTokenSource? stateTask;
    /// Set when another problem replaced this screen. Every step of `Start()` checks it after its awaits, so a start already under way never
    /// opens a room for a problem the user left.
    public bool IsDiscarded { get; private set; }
#endif

    /// The lengths offered, in minutes.
    public static readonly double[] Durations = [30, 45, 60];

    /// An online assessment's sheet: its name, and the two parts in one line, never the questions.
    public const string RunTitle = "Online assessment";
    public const string RunParts = "Coding · 45 min, then App task · 60 min";

#if !OG_PURE
    /// `kind`: the session the button that opened the sheet starts; null is the one last chosen. `prefill`: an "again" from an attempt: its
    /// session, format, language, talk mode, length and strictness.
    public SetupModel(AppModel app, CatalogEntry entry, bool isRandom, SystemDesignDifficulty? designLevel = null, IHelpedAttempt? help = null,
        SessionKind? kind = null, StartPrefill? prefill = null, AssessmentRunSheet? run = null)
    {
        this.app = app;
        Run = run;
        helpFor = help is null ? null : new WeakReference<IHelpedAttempt>(help);
        madeForHelp = help is not null;
        Entry = entry;
        IsRandom = isRandom;
        DesignLevel = designLevel;
        var defaults = app.Settings.Interview;
        var wanted = prefill?.Kind ?? kind ?? defaults.Kind;
        this.kind = designLevel is not null && wanted == SessionKind.Practice ? SessionKind.Interview : wanted;
        language = entry.IsSQL ? CodeLanguage.Sql : ResolvedLanguage(prefill?.Language ?? defaults.Language, app.Toolchains?.Runnable);
        var minutes = prefill?.DurationMinutes ?? defaults.DurationMinutes;
        durationMinutes = Durations.Contains(minutes) ? minutes : 45;
        strictness = prefill?.Strictness ?? defaults.Strictness;
        teaching = prefill?.Teaching ?? defaults.Teaching;
        // Talk and read is help's alone: a Learn or Interview sheet that finds it remembered opens in voice, as the person talks.
        var remembered = prefill?.Mode ?? defaults.Mode;
        mode = app.Options.Demo ? IOMode.Text : help is null ? remembered.OfferedOrNearest : remembered;
        voice = app.Settings.Voice with { };
        if (entry.IsBuild)
        {
            var offered = entry.Formats;
            buildFormat = (prefill?.BuildFormat is { } chosen && offered.Contains(chosen) ? chosen : (BuildFormat?)null)
                ?? app.BuildFormatFor(entry.Id, offered) ?? BuildFormat.Implementation;
        }
        if (entry.IsCodebase && help is null)
        {
            var offered = entry.CodebaseFormats;
            var format = run is not null ? CodebaseFormat.Assessment
                : (prefill?.CodebaseFormat is { } chosen && offered.Contains(chosen) ? chosen : (CodebaseFormat?)null)
                ?? app.CodebaseFormatFor(entry.Id, offered) ?? CodebaseFormat.OnYourOwn;
            var part = new CodebaseStartModel(entry, format) { PreferredLanguage = prefill?.Language };
            Codebase = part;
            // A Codebase Interview is typed or aloud: aloud, unless typed was the last choice.
            if (!app.Options.Demo) mode = remembered == IOMode.Text ? IOMode.Text : IOMode.Voice;
        }
        if (help is not null)
        {
            this.kind = SessionKind.Help;
            language = help.HelpLanguage;
        }
        // The run is fixed: part 1 in Practice's room, part 2 in the Assessment format, which is a round alone.
        if (run is not null) this.kind = SessionKind.Practice;
        if (this.kind != SessionKind.Practice) LeavePracticeOnlyFormat();
        // The person is about to start: the speech models load while they choose (`AppModel.PreloadSpeech`).
        app.PreloadSpeech(this.kind, mode, voice);
    }

    // Teaching style

    /// Whether the sheet has a Teaching row: a Learn lesson on a question whose kind has its walkthrough built. Today that is a
    /// system design question (HLD, ML and GenAI), a DSA question, a SQL one or a Build round; not a Codebase question. Widen
    /// the walkthrough to another kind here, and only here.
    public bool OffersTeachingStyle =>
        Kind == SessionKind.Learn && !Entry.IsCodebase && Run is null && (IsDesign || IsSQL || IsBuild || Entry.Domain == "dsa");

    /// The style Start sends: the one chosen where the row is offered, Socratic everywhere else, so a remembered Walkthrough
    /// never starts a lesson style that isn't built for the question.
    public TeachingStyle TeachingToStart => OffersTeachingStyle ? Teaching : TeachingStyle.Socratic;

    // Formats

    /// Whether the sheet has a Format row: a Codebase question's formats, or a Build question's outside Learn (which is staged).
    public bool HasFormats => Run is null && (Codebase is not null ? Codebase.Entry.CodebaseFormats.Count > 1 : IsBuild && Entry.Formats.Count > 1 && Kind != SessionKind.Learn);
#endif

    /// A format that is a round alone, with no Interview: machine coding and Assessment.
    public static bool IsPracticeOnly(BuildFormat format) => !BuildRoundNotes.InterviewFormats.Contains(format);
    public static bool IsPracticeOnly(CodebaseFormat format) => !CodebaseRoundNotes.InterviewFormats.Contains(format);

#if !OG_PURE
    /// The format chosen has no Interview, so the Interview tile is off while it is chosen.
    public bool FormatIsPracticeOnly => Codebase is not null ? IsPracticeOnly(Codebase.Format) : IsBuild && IsPracticeOnly(BuildFormat);

    /// The session tiles: the question's rooms in their order, without a system design question's Practice (its Practice is
    /// the board itself) and without help.
    public List<SessionKind> Kinds
    {
        get
        {
            // An online assessment has no Session row: the run is fixed.
            if (Run is not null) return [SessionKind.Practice];
            // A random pick is an interview: Learn or Practice would name the question in the room.
            if (IsRandom) return [SessionKind.Interview];
            return [.. new[] { SessionKind.Learn, SessionKind.Practice, SessionKind.Interview }.Where(k =>
            {
                if (IsDesign) return k != SessionKind.Practice && Entry.Supports(k);
                if (Codebase is not null) return k == SessionKind.Practice || (k == SessionKind.Interview && Entry.Supports(SessionKind.Interview));
                return Entry.Supports(k);
            })];
        }
    }

    /// Why a session tile can't be chosen now, or null when it can.
    public string? KindUnavailable(SessionKind kind)
    {
        if (kind != SessionKind.Interview || Kind != SessionKind.Practice || !FormatIsPracticeOnly) return null;
        return $"{Codebase?.Format.Title ?? BuildFormat.Title} is a round alone, so it has no interview.";
    }

    /// Chooses a Codebase format. An Interview keeps to the formats it can run.
    public void Choose(CodebaseFormat format)
    {
        if (Codebase is not { } codebase || (Kind == SessionKind.Interview && IsPracticeOnly(format))) return;
        codebase.Format = format;
    }

    /// Chooses a Build format. An Interview keeps to the formats it can run.
    public void Choose(BuildFormat format)
    {
        if (!IsBuild || (Kind == SessionKind.Interview && IsPracticeOnly(format))) return;
        BuildFormat = format;
    }

    private void LeavePracticeOnlyFormat()
    {
        if (Codebase is { } codebase && IsPracticeOnly(codebase.Format)
            && Entry.CodebaseFormats.Where(f => !IsPracticeOnly(f)).Select(f => (CodebaseFormat?)f).FirstOrDefault() is { } firstFormat)
        {
            codebase.Format = firstFormat;
        }
        if (IsBuild && IsPracticeOnly(BuildFormat) && Entry.Formats.Where(f => !IsPracticeOnly(f)).Select(f => (BuildFormat?)f).FirstOrDefault() is { } first)
        {
            BuildFormat = first;
        }
    }

    /// The languages the Language row offers: the project's own for a Codebase question once it is read, every programming language otherwise,
    /// and none in SQL or System Design.
    // An online assessment's Language row is part 1's: every coding language; the Framework row is part 2's.
    public List<CodeLanguage> Languages => Run is not null ? [.. CodeLanguage.Programming] : Codebase is { } codebase ? (codebase.Frameworks.Count == 0 ? codebase.Languages : []) : IsDesign || IsSQL ? [] : [.. CodeLanguage.Programming];

    /// What is still missing before Start, as the sheet's "Before you start" rows show it. Read where it is drawn, so every key, download and
    /// setting it depends on is seen.
    public SessionReadiness Readiness(AppModel app)
    {
        if (Run is { } run && Codebase is { } runPart)
        {
            return app.CodebaseReadiness(CodebaseFormat.Assessment).Adding(runPart.FrameworkState).AddingRun(app.AssessmentReadiness(run, Language));
        }
        if (Codebase is { } codebase)
        {
            var readiness = Kind == SessionKind.Interview ? app.CodebaseInterviewReadiness(codebase.Format, CodebaseMode, Voice) : app.CodebaseReadiness(codebase.Format);
            return readiness.Adding(codebase.FrameworkState);
        }
        return app.SessionReadiness(Kind, Mode, Voice, speaksWithTeacher: SpeaksWithTeacher);
    }

    /// A Codebase Interview's way of talking: typed, or aloud.
    public IOMode CodebaseMode => Mode == IOMode.Text ? IOMode.Text : IOMode.Voice;

    /// Whether a session needs a model at all: Practice doesn't, but a With AI format's assistant does.
    public bool NeedsModels => Codebase is { } codebase ? Kind == SessionKind.Interview || codebase.Format.WithAI : Kind != SessionKind.Practice;

    // What the screen shows

    /// "Mystery problem", or the title.
    public string Title => Run is not null ? RunTitle : IsRandom ? ProblemPresentation.HiddenTitle : Entry.Title;

    public bool IsBusy => IsCheckingKey || Codebase?.IsStarting == true || Stage is StageType.Loading or StageType.Preparing or StageType.Starting;

    /// Whether the microphone check may be opened: not while connecting or starting, when the interview's own voice-processing input is coming
    /// up and two inputs would compete.
    public bool AllowsAudioCheck => AllowsAudioCheckIn(Stage);
#endif

    /// `AllowsAudioCheck` for a stage. (Swift's `allowsAudioCheck(in:)`, named apart from the property.)
    public static bool AllowsAudioCheckIn(StageType stage) => stage is StageType.Choosing or StageType.Blocked or StageType.Failed;

#if !OG_PURE
    /// Modes the demo can run: it has no speech stack, so text only.
    public List<IOMode> AvailableModes => app?.Options.Demo == true ? [IOMode.Text] : OfferedModes;

    /// The tiles the screen draws: Learn and Interview offer three modes; help's start sheet adds talk and read.
    public List<IOMode> OfferedModes => IsHelp ? [.. Enum.GetValues<IOMode>()] : [.. IOMode.Offered];

    public string InterviewerName => app?.Settings.Interview.InterviewerName ?? "Sam";

    // Before Start

    /// The teacher's model speaks: Learn, and every Build round (`InterviewSetup.SpeaksWithTeacher`).
    public bool SpeaksWithTeacher => Kind.SpeaksWithTeacher || IsBuild;
#endif

    /// Whether Start may be pressed: Practice always; Learn and Interview once nothing is missing. Only the button asks; `Start()` itself
    /// doesn't, so tours and the demo start as they always did.
    public static bool CanStart(SessionKind kind, SessionReadiness readiness) => kind == SessionKind.Practice || readiness.IsReady;

#if !OG_PURE
    /// The sheet's Start: anything that needs no model always; the rest once nothing is missing. An app task waits for its framework
    /// either way.
    public bool CanStart(SessionReadiness readiness) => CanStart(NeedsModels, readiness, Codebase?.WaitsForFramework == true);
#endif

    /// `CanStart` for a session that needs models or not. (Swift's `canStart(needsModels:readiness:)`.)
    public static bool CanStart(bool needsModels, SessionReadiness readiness, bool waitsForFramework = false) =>
        !waitsForFramework && !readiness.BlocksEveryStart && (!needsModels || readiness.IsReady);

    /// The line beside a disabled Start: "Add the key and download the voice to start."
    public static string? WaitingLine(SessionReadiness readiness, bool downloading)
    {
        var parts = readiness.Items.Select(item => item.Fix switch
        {
            SessionReadiness.Fix.ChatKey => item.Title.EndsWith("use the plan", StringComparison.Ordinal)
                ? (item.Title.StartsWith("Check", StringComparison.Ordinal) ? "check the key or use the plan" : "add a key or use the plan")
                : (item.Title.StartsWith("Check", StringComparison.Ordinal) ? "check the key" : "add the key"),
            SessionReadiness.Fix.ModelSettings => "finish the model settings",
            SessionReadiness.Fix.PlanSignIn => "sign in or use your own key",
            SessionReadiness.Fix.PlanBuy => "get a plan or use your own key",
            SessionReadiness.Fix.PlanUsedUp => "buy a pack or use your own key",
            SessionReadiness.Fix.PlanFixPayment => "fix the payment or use your own key",
            SessionReadiness.Fix.PlanUnknown u => u.Checking ? "wait for the plan's check" : "check your plan again or use your own key",
            SessionReadiness.Fix.PlanSignInAgain => "sign in again or use your own key",
            SessionReadiness.Fix.PlanRefused => "use your own key",
            SessionReadiness.Fix.PlanUpdateRequired => "update the app or use your own key",
            SessionReadiness.Fix.PlanNoAssistant => "use your own key",
            SessionReadiness.Fix.VoiceDownload => downloading ? "wait for the voice download" : "download the voice",
            SessionReadiness.Fix.FrameworkRuntime => "install what the framework runs on",
            SessionReadiness.Fix.FrameworkPackages p => p.Packages is SessionReadiness.Framework.PackagesType.Downloading ? "wait for the packages" : "download the packages",
            SessionReadiness.Fix.Toolchain t => $"install {t.Language.DisplayName}",
            SessionReadiness.Fix.AssessmentTests a => a.Checking ? "wait for the tests" : "download the tests",
            _ => "allow the microphone",
        }).ToList();
        if (parts.Count == 0) return null;
        var joined = parts.Count == 1 ? parts[0] : string.Join(", ", parts.Take(parts.Count - 1)) + " and " + parts[^1];
        return char.ToUpperInvariant(joined[0]) + joined[1..] + " to start.";
    }

    /// The readiness item that answers `blocker`, if any: a blocked card whose item goes away was fixed elsewhere.
    public static string? ReadinessItemID(SessionBlocker blocker) => blocker switch
    {
        SessionBlocker.MissingAPIKey or SessionBlocker.ApiKeyRejected => "chatKey",
        SessionBlocker.ModelConfiguration => "modelSettings",
        SessionBlocker.SpeechModelsMissing => "voiceDownload",
        SessionBlocker.MicrophoneDenied => "microphone",
        // Signing in or buying shows as the plan row's going, so the card goes back too.
        SessionBlocker.Plan => "plan",
        _ => null,
    };

    /// Whether a card blocked by `blocker` should go back to the choices: what readiness said was missing for it, and no longer is. Only on that
    /// change, never because readiness never saw the problem (a key refused by the server that the key field hasn't heard of).
    public static bool BlockerFixed(SessionBlocker blocker, SessionReadiness old, SessionReadiness @new)
    {
        if (ReadinessItemID(blocker) is not { } id) return false;
        return old.ItemWith(id) is not null && @new.ItemWith(id) is null;
    }

#if !OG_PURE
    /// Readiness changed while the screen shows: a blocked card whose cause was just fixed (a key saved, a download finished) goes back to the
    /// choices, where Start lights up. Never starts.
    public async Task ReadinessChanged(SessionReadiness old, SessionReadiness @new)
    {
        if (Stage is not StageType.Blocked blocked || !BlockerFixed(blocked.Blocker, old, @new)) return;
        await Cancel();
    }

    /// The blocked card's "Download speech models": the voice download for this setup, then back to the choices, where the Before you start
    /// box shows its progress.
    public async Task DownloadVoiceInstead()
    {
        app?.StartVoiceDownload(Mode, Voice);
        await Cancel();
    }
#endif

    /// The preferred language if its toolchain can run (or detection hasn't finished), else the first that can. A language that can't run
    /// would make Run useless.
    public static CodeLanguage ResolvedLanguage(CodeLanguage preferred, List<CodeLanguage>? installed)
    {
        if (installed is null || installed.Count == 0 || installed.Contains(preferred)) return preferred;
        return installed[0];
    }

#if !OG_PURE
    /// Called when toolchain detection finishes after the screen opened.
    public void ToolchainsDetected(ToolchainReport report)
    {
        if (Stage is not StageType.Choosing || IsDesign || IsSQL) return;
        Language = ResolvedLanguage(Language, report.Runnable);
    }

    /// Opens the microphone level meter (voice mode's audio check), only when allowed. Never in practice.
    public async Task CheckMicrophone()
    {
        if (Kind == SessionKind.Practice || !AllowsAudioCheck || !Mode.HearsSpeech || app is null) return;
        await app.Factories.OpenMicrophone(Meter);
        // Opening it may have asked Windows for the microphone.
        app.RefreshMicrophone();
    }

    // The interviewer's notes

    private ProblemDossier? inspectedDossier;
    /// The dossier while the inspector is open over the sheet.
    public ProblemDossier? InspectedDossier { get => inspectedDossier; set => Set(ref inspectedDossier, value); }

    /// Whether the sheet offers the interviewer's notes: a named question's Learn or Interview, where there is an interviewer.
    public bool OffersNotes => !IsRandom && !IsDesign && Codebase is null && !IsHelp && Kind != SessionKind.Practice;

    public async Task InspectDossier()
    {
        if (app is null) return;
        try
        {
            InspectedDossier = await app.LoadDossier(Entry.Id);
        }
        catch (Exception error)
        {
            app.AppProblem = error.Message;
        }
    }

    // Starting

    public async Task Start()
    {
        if (madeForHelp && HelpFor is null)
        {
            Stage = new StageType.Failed("The page this help was for has been closed, so there is nothing to help with.");
            return;
        }
        if (IsBusy || IsDiscarded) return;
        // A key the provider refuses is found now, with one free request, and its row says so with the fix.
        if (NeedsModels && await KeyRefused()) return;
        if (IsDiscarded) return;
        if (Run is not null)
        {
            if (app is not null) await app.BeginAssessmentRun(this);
            return;
        }
        if (Codebase is { } codebasePart)
        {
            // Looked up again now: Start may come before the sheet's own lookup, and a random practice has its question here too.
            if (Kind == SessionKind.Practice && codebasePart.Kept is null && app is not null) codebasePart.Kept = await app.KeptCodebase(Entry.Id);
            StartCodebase(codebasePart);
            return;
        }
        if (Kind == SessionKind.Practice)
        {
            await StartPractice();
            return;
        }
        if (app is not { } owner || IsBusy || IsDiscarded) return;
        Meter.Stop();
        // The interview's own audio engine comes up next; a sample would talk over it.
        owner.StopVoiceSample();
        Stage = new StageType.Loading();
        Preparation = null;
        PreparationStarted = null;
        ProblemDossier dossier;
        try
        {
            // Help is on the attempt's own problem, already loaded, in the round it teaches.
            if (HelpFor is { } attempt)
            {
                if (attempt.HelpDossier is not { } round)
                {
                    Stage = new StageType.Failed("This question has no interviewer's notes yet, so help can't join it.");
                    return;
                }
                dossier = round;
                Language = attempt.HelpLanguage;
            }
            else
            {
                dossier = await owner.LoadDossier(Entry.Id);
            }
        }
        catch (Exception error)
        {
            if (Stage is not StageType.Loading) return;
            Stage = new StageType.Failed(LoadFailure(error));
            return;
        }
        // The board: used when the question's page has `board`; without it nothing is drawn for the session. Read before the
        // guards below, so a Cancel during the read is still seen.
        var id = Entry.Id;
        var repo = owner.Repo;
        var board = await Task.Run(() => repo?.BoardData(id));
        if (IsDiscarded)
        {
            Abandon();
            return;
        }
        // Cancel on the Connecting card while the tests were fetched: that was the answer.
        if (Stage is not StageType.Loading) return;
        if (dossier.IsBuild && !IsHelp)
        {
            if (dossier.ForBuildRound(Kind == SessionKind.Learn ? BuildFormat.Implementation : BuildFormat) is not { } round)
            {
                Stage = new StageType.Failed("This question has no interviewer's notes yet, so it opens in Practice only.");
                return;
            }
            dossier = round;
        }
        // Help remembers only how to talk: the language and the rest are the practice's, not a choice made here.
        var defaults = owner.Settings.Interview;
        owner.RememberChoices(IsDesign || IsSQL || IsHelp ? defaults.Language : Language,
            IsHelp ? defaults.DurationMinutes : DurationMinutes,
            IsHelp ? defaults.Strictness : Strictness,
            OffersTeachingStyle ? Teaching : defaults.Teaching, Mode, Voice);
        var setup = new InterviewSetup(
            dossier, Language, dossier.BuildRound?.Format.Minutes ?? DurationMinutes, Strictness, Mode,
            IsRandom, owner.Settings.Interview.InterviewerName, owner.Settings.Interview.CandidateName, Kind,
            Kind.SpeaksWithTeacher ? owner.PriorProblems(dossier.Id) : []);
        setup.Teaching = TeachingToStart;
        // A Codebase room draws on no board, as its Interview doesn't.
        setup.Board = dossier.IsCodebaseRound ? null : board;
        if (HelpFor is { } helped)
        {
            // Read now, as Start is pressed: the code on screen, its runs and hints, and what History has of the question.
            setup.Help = await owner.HelpSeed(helped);
            if (IsDiscarded)
            {
                Abandon();
                return;
            }
            if (Stage is not StageType.Loading) return;
        }
        if (setup.Board is null) Log.Notice($"{id}'s page has no board data: nothing is drawn for this session");
        // An undecided choice is written down now, so a key pasted later doesn't move what this person runs on.
        owner.SettleChoice();
        var settings = owner.Settings with { Voice = Voice with { } };
        // On the plan, the plan's table fills every role for this session only.
        try
        {
            settings = await owner.SessionSettings(settings);
        }
        catch (PlanSessionError error) when (error.Failure is { } failure)
        {
            // The plan said no: its own card, with its fix (sign in again, see options, use my own key), not a bare Try again.
            if (Stage is not StageType.Loading) return;
            Stage = new StageType.Blocked(new SessionBlocker.Plan(failure));
            return;
        }
        catch (Exception error)
        {
            if (Stage is not StageType.Loading) return;
            Stage = new StageType.Failed(error.Message);
            return;
        }
        if (IsDiscarded)
        {
            Abandon();
            return;
        }
        if (Stage is not StageType.Loading) return;
        var services = owner.Services(setup);
        // Help in a Codebase room: the room runs the tests and keeps the work log, as for its Interview; the session saves itself.
        if (dossier.IsCodebaseRound) services.Runner = null;
        var made = new InterviewSession(setup, settings, services);
        session = made;
        // Ask and Never leave the report (or Learn's summary) to the end screen; only Always writes it as the session ends. One setting for
        // both.
        await made.SetReportAtEnd(settings.ReportAfterInterview == ReportPolicy.Always);
        Stage = new StageType.Preparing();
        Preparation = new PreparationProgress(Mode);
        PreparationStarted = DateTimeOffset.Now;
        Observe(made.StateUpdates());
        Log.Notice($"Preparing {(IsRandom ? "a random interview" : Entry.Id)}{(Kind == SessionKind.Learn ? " to learn" : Kind == SessionKind.Help ? " for help" : "")} ({Format.Mode(Mode)}, {Language.DisplayName})");
        await made.Prepare();
        if (IsDiscarded)
        {
            Abandon();
            return;
        }
        var state = made.State;
        Preparation = state.Preparation;
        switch (state.Status)
        {
            case SessionStatus.Ready:
                var warnings = state.Preparation.Warnings;
                if (warnings.Count == 0)
                {
                    await Begin();
                }
                else
                {
                    foreach (var warning in warnings) Log.Notice($"Preparation warning: {warning}");
                    Stage = new StageType.Ready(warnings);
                }
                break;
            case SessionStatus.Blocked blocked:
                Log.Notice($"Preparation blocked: {blocked.Blocker.Message}");
                StopObserving();
                // The session may just have asked for the microphone: readiness then sees the refusal, and its card goes back to the choices
                // once it's allowed.
                if (blocked.Blocker is SessionBlocker.MicrophoneDenied) owner.RefreshMicrophone();
                Stage = new StageType.Blocked(blocked.Blocker);
                break;
            case SessionStatus.Cancelled:
                StopObserving();
                Stage = new StageType.Choosing();
                break;
            default:
                StopObserving();
                Stage = new StageType.Failed("Preparation ended unexpectedly.");
                break;
        }
    }

    /// Practice: read the dossier and open the practice room. Nothing to prepare, so nothing can block it: no key, no speech models, no
    /// microphone, no model call.
    private async Task StartPractice()
    {
        if (app is null || IsBusy || IsDiscarded) return;
        Meter.Stop();
        Stage = new StageType.Loading();
        ProblemDossier dossier;
        try
        {
            dossier = await app.LoadDossier(Entry.Id);
        }
        catch (Exception e)
        {
            if (Stage is not StageType.Loading) return;
            Stage = new StageType.Failed(LoadFailure(e));
            return;
        }
        // Cancel on the Connecting card while the tests were fetched: that was the answer.
        if (Stage is not StageType.Loading) return;
        Stage = new StageType.Choosing();
        if (IsDiscarded) return;
        if (!IsSQL) app.UpdateSettings(s => s.Interview.Language = Language);
        // The room opens on the format chosen here, and the question's page remembers it.
        if (IsBuild) app.BuildFormatChoice[Entry.Id] = BuildFormat;
        if (!IsRandom) app.StandOnQuestion(Entry.Id);
        app.EnterPractice(dossier, Language, IsRandom);
    }

    /// A Codebase question: its room, through the app's own Codebase start, with the sheet's choices.
    private void StartCodebase(CodebaseStartModel sheet)
    {
        if (app is not { } owner) return;
        // A practice kept on this question isn't thrown away by Start alone: the sheet asks first (its Resume card).
        if (AsksBeforeStartingFresh(Kind, sheet.Kept is not null))
        {
            sheet.AsksToDiscard = true;
            return;
        }
        sheet.Kind = Kind == SessionKind.Interview ? SessionKind.Interview : SessionKind.Practice;
        sheet.Mode = CodebaseMode;
        sheet.IsRandom = IsRandom;
        if (!IsRandom) owner.CodebaseFormatChoice[Entry.Id] = sheet.Format;
        if (Kind == SessionKind.Interview)
        {
            // The voice picked on the sheet is the room's, as for every other interview.
            owner.UpdateSettings(s => s.Voice = Voice);
            if (!owner.Options.Demo) owner.UpdateSettings(s => s.Interview.Mode = RememberedMode(CodebaseMode, s.Interview.Mode));
        }
        if (Kind == SessionKind.Interview) owner.StartCodebaseInterviewFromSheet(sheet);
        else if (sheet.Format.WithAI) owner.StartCodebaseFromSheet(sheet);
        else owner.OpenCodebaseRoom(Entry.Id, sheet.Format, CodebaseAssistantModel.Fast, sheet);
    }

    /// What a Codebase Interview's two-way choice leaves remembered: Voice over a remembered "Text in, voice out" keeps it, since both talk
    /// aloud and the other interviews offer the third; anything else is the choice made.
    public static IOMode RememberedMode(IOMode chosen, IOMode remembered) => chosen == IOMode.Voice && remembered != IOMode.Text ? remembered : chosen;

    /// The roles whose models this session uses: the interviewer's (or the teacher's) and the report's, and a With AI format's assistant, with
    /// the thinker's model behind its Strong.
    public List<ModelRole> ModelRoles
    {
        get
        {
            var roles = new List<ModelRole>();
            if (Kind != SessionKind.Practice) roles.AddRange([SpeaksWithTeacher ? ModelRole.Teacher : ModelRole.Talker, ModelRole.Thinker, ModelRole.Report]);
            if (Codebase is { } codebase && codebase.Format.WithAI)
            {
                roles.Add(ModelRole.Assistant);
                if (codebase.Format.Assistant?.StrongOnRequest == true) roles.Add(ModelRole.Thinker);
            }
            return roles;
        }
    }

    /// Start's key check: true when the provider refused one of the person's own keys. The key's field then says so, and the sheet's "Before
    /// you start" shows the row with its fix in place of starting.
    private async Task<bool> KeyRefused()
    {
        if (app is null) return false;
        IsCheckingKey = true;
        try
        {
            var check = await app.CheckKeysAtStart(ModelRoles);
            KeyCheckNote = check.Unreached.Count == 0 ? null
                : $"Couldn't reach {string.Join(" or ", check.Unreached.Select(a => a.Provider.DisplayName).Order(StringComparer.Ordinal))} to check the key, so this starts without the check.";
            return check.Refused is not null;
        }
        finally
        {
            IsCheckingKey = false;
        }
    }
#endif

    /// What Start says when the dossier can't be read. Not downloaded and offline says so on its own; anything else is the problem's.
    public static string LoadFailure(Exception error) =>
        error is ProblemLibraryError.NotDownloaded ? error.Message : $"The problem couldn't be loaded: {error.Message}";

    /// Start over a practice kept on the question asks first: starting fresh throws the kept one away. An Interview leaves it be. (Swift's
    /// sits beside its Codebase start; here it is outside what the tests can't compile.)
    public static bool AsksBeforeStartingFresh(SessionKind kind, bool hasKept) => kind == SessionKind.Practice && hasKept;

#if !OG_PURE
    /// Start, after reading the warnings the preparation gave.
    public async Task StartAnyway()
    {
        if (Stage is not StageType.Ready || IsDiscarded) return;
        await Begin();
    }

    private async Task Begin()
    {
        if (app is not { } owner || session is not { } made) return;
        // The level meter's plain input tap must be closed before the interview's voice-processing input opens.
        Meter.Stop();
        Stage = new StageType.Starting();
        // A system design page's drawing is told to the engine before it starts, so the teacher's first turn sees it.
        if (HelpFor is { HelpDesign: not null } design) made.SetJoinBoard(design.HelpHandover.BoardPicture);
        try
        {
            await made.Start();
        }
        catch (Exception error)
        {
            StopObserving();
            if (IsDiscarded)
            {
                Abandon();
                return;
            }
            if (made.State.Status is SessionStatus.Blocked blocked)
            {
                if (blocked.Blocker is SessionBlocker.MicrophoneDenied) owner.RefreshMicrophone();
                Stage = new StageType.Blocked(blocked.Blocker);
            }
            else
            {
                Stage = new StageType.Failed(error.Message);
            }
            return;
        }
        StopObserving();
        if (IsDiscarded)
        {
            // Started for a problem the user has already left: end it quietly and remove it, rather than pulling them into a live room.
            Log.Notice("Start finished after the setup was left; ending that interview");
            await ThrowAway(made, owner.Store);
            session = null;
            return;
        }
        if (HelpFor is { } attempt)
        {
            // The code on screen as the room opens, not the debounced copy the practice last heard.
            if (attempt is PracticeModel practice && practice.Build is null) _ = await practice.CurrentCode();
            if (IsDiscarded || !owner.CanEnterHelp(attempt))
            {
                // The attempt is gone or finished since Start was pressed: no help room over nothing.
                Log.Notice("Help started after its attempt had gone; ending that session");
                await ThrowAway(made, owner.Store);
                session = null;
                Stage = new StageType.Choosing();
                owner.HelpStart = null;
                return;
            }
        }
        // A Codebase room keeps its own room: the teacher joins it at the right, as its Interview's interviewer does.
        if (HelpFor is PracticeModel { Codebase: not null } codebasePractice)
        {
            session = null;
            Stage = new StageType.Choosing();
            owner.EnterCodebaseHelp(made, codebasePractice);
            return;
        }
        Log.Notice("Interview started");
        var joining = HelpFor is { } joined ? (joined, joined.HelpHandover) : ((IHelpedAttempt, HelpHandover)?)null;
        var room = new InterviewModel(made, made.State, owner.Settings, owner.Options.Demo, owner.Store, joining);
        room.WriteReportAgain = id => owner.WriteReport(id);
        room.RememberLessonSpeed = speed => owner.UpdateSettings(s => s.LessonSpeed = speed);
        room.CodeReadTimeout = owner.RoomCodeReadTimeout;
        session = null;
        Stage = new StageType.Choosing();
        if (HelpFor is { } over)
        {
            owner.EnterHelp(room, over);
        }
        else
        {
            // The question's page goes under the room, so leaving it lands there; a random pick keeps its secret.
            if (!IsRandom) owner.StandOnQuestion(Entry.Id, design: IsDesign);
            owner.EnterRoom(room);
        }
    }

    /// Ends a session nobody will see and deletes what it saved.
    private static async Task ThrowAway(InterviewSession session, SessionStore store)
    {
        await session.Cancel();
        if (session.State.Directory is { } directory)
        {
            try { store.Delete(Path.GetFileName(directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))); }
            catch { }
        }
    }

    /// Stops preparing and returns to the choices.
    public async Task Cancel()
    {
        var made = session;
        session = null;
        StopObserving();
        if (made is not null) await made.Cancel();
        Stage = new StageType.Choosing();
        Preparation = null;
        PreparationStarted = null;
    }

    /// The blocker can be got around in text mode: make a new text session (mode is fixed per session; see docs/mac/modules/session.md
    /// § Preparation).
    public async Task ContinueInTextMode()
    {
        await Cancel();
        Mode = IOMode.Text;
        await Start();
    }

    /// Called synchronously when another problem replaces this screen, before `Discard()` runs, so a `Start()` suspended at any await sees it
    /// when it resumes.
    public void MarkDiscarded() => IsDiscarded = true;

    /// The screen is going away (another problem was chosen): release the microphone and any half-prepared session.
    public async Task Discard()
    {
        IsDiscarded = true;
        Meter.Stop();
        Route.Stop();
        if (session is not null && Stage is not StageType.Starting) await Cancel();
    }

    /// `Start()` resumed after the screen was left, before the room existed.
    private void Abandon()
    {
        var made = session;
        session = null;
        StopObserving();
        Stage = new StageType.Choosing();
        if (made is not null && app?.Store is { } store) _ = ThrowAway(made, store);
    }

    /// Takes the session's preparation as it moves, on the thread the sheet runs on (the window's).
    private void Observe(IAsyncEnumerable<SessionState> states)
    {
        StopObserving();
        var cancel = new CancellationTokenSource();
        stateTask = cancel;
        _ = Pump(states, cancel.Token);
    }

    private async Task Pump(IAsyncEnumerable<SessionState> states, CancellationToken token)
    {
        try
        {
            await foreach (var state in states.WithCancellation(token)) Preparation = state.Preparation;
        }
        catch (OperationCanceledException) { }
    }

    private void StopObserving()
    {
        stateTask?.Cancel();
        stateTask = null;
    }
#endif
}

/// What an "again" carries onto the start sheet from the attempt it repeats: the session, the format, the language, how it
/// talked, the length and the strictness. The sheet still shows each, and any can be changed before Start.
public sealed record StartPrefill(SessionKind? Kind = null, CodeLanguage? Language = null, IOMode? Mode = null, double? DurationMinutes = null,
    Strictness? Strictness = null, TeachingStyle? Teaching = null, BuildFormat? BuildFormat = null, CodebaseFormat? CodebaseFormat = null)
{
    /// An attempt's choices. Help ran over a practice, so it repeats as Practice; a practice's talk mode and length aren't choices it made, so
    /// they stay the person's last ones.
    public static StartPrefill Of(SessionRecord record)
    {
        var kind = record.Kind == SessionKind.Help ? SessionKind.Practice : record.Kind;
        return new StartPrefill(kind, record.Language == CodeLanguage.Sql ? null : record.Language,
            kind == SessionKind.Practice ? null : record.Mode,
            kind == SessionKind.Interview ? record.DurationMinutes : null,
            kind == SessionKind.Interview ? record.Strictness : null,
            // A lesson from before there were two styles was Socratic.
            kind == SessionKind.Learn ? record.Teaching ?? TeachingStyle.Socratic : null,
            record.BuildFormat, record.CodebaseFormat);
    }

    /// A History row's choices: as its record's, with what the practice file adds. A Codebase Interview is kept as a Codebase attempt,
    /// and an attempt that switched language ends in the one it was finished in.
    public static StartPrefill Of(SessionHistoryEntry entry)
    {
        var prefill = Of(entry.Record);
        if (entry.Practice is not { } practice) return prefill;
        if (entry.Kind == SessionKind.Interview) prefill = prefill with { Kind = SessionKind.Interview, Mode = entry.Record.Mode };
        if (practice.FinalLanguage is { } finished && finished != CodeLanguage.Sql) prefill = prefill with { Language = finished };
        return prefill with { BuildFormat = practice.BuildFormat ?? prefill.BuildFormat, CodebaseFormat = practice.CodebaseFormat ?? prefill.CodebaseFormat };
    }
}

/// The "Connecting…" card's three rows: the session's preparation steps folded into what a person cares about, whatever the mode.
public sealed record ConnectingRow
{
    public enum KindType { Speech, Claude, Runner }

    public abstract record StateType
    {
        private StateType() { }

        public sealed record Pending : StateType;
        public sealed record Running : StateType;
        public sealed record Done : StateType;
        public sealed record Skipped(string Why) : StateType;
        public sealed record Warning(string Why) : StateType;
        public sealed record Failed(string Why) : StateType;
    }

    public KindType Kind { get; set; }
    public StateType State { get; set; }
    /// Who answers the session: "Claude", "Gemini", "OpenGrind plan". The models' row is named for it.
    public string ModelsName { get; set; } = "Claude";
    public KindType Id => Kind;
    public string Title => Kind == KindType.Claude ? ModelsName : Kind.Title;

    public ConnectingRow(KindType kind, StateType state, string modelsName = "Claude")
    {
        Kind = kind; State = state; ModelsName = modelsName;
    }

    /// The warning or failure text, if any.
    public string? Reason => State switch
    {
        StateType.Warning w => w.Why,
        StateType.Failed f => f.Why,
        _ => null,
    };

    /// The rows for a preparation in progress. A row whose steps don't apply to the mode (speech in text mode) says so instead of disappearing,
    /// so the card's shape is stable.
    public static List<ConnectingRow> Rows(PreparationProgress progress, string modelsName = "Claude") =>
        [.. Enum.GetValues<KindType>().Select(kind =>
        {
            var states = kind.Steps.Select(step => progress[step]).OfType<PreparationProgress.StepState>().ToList();
            return new ConnectingRow(kind, Combined(states, kind), modelsName);
        })];

    /// Where the connecting has got, for the loading orb's second line: "Step 2 of 3 · Claude", counting the rows that apply, at the first one
    /// still running. Null when none is running.
    public static string? StepLine(List<ConnectingRow> rows)
    {
        var applying = rows.Where(r => r.State is not StateType.Skipped).ToList();
        var at = applying.FindIndex(r => r.State is StateType.Running);
        if (at < 0) return null;
        return $"Step {at + 1} of {applying.Count} · {applying[at].Title}";
    }

    /// How long the speech row runs before its parts and its clock show: a fast computer is done before then and sees no change.
    public const double PartsAfter = 2;

    /// Whether `row` shows its parts and its clock, `elapsed` seconds into the preparation. Only the speech row has parts, and only while it
    /// runs: loading the models can take a minute on a slow computer, and a lone spinner that long looks stuck.
    public static bool ShowsParts(ConnectingRow row, double elapsed) =>
        row.Kind == KindType.Speech && row.State is StateType.Running && elapsed >= PartsAfter;

    /// The speech row's parts, in order, each with its own state: the steps that apply to the mode, skipped ones left out.
    public static List<ConnectingPart> SpeechParts(PreparationProgress progress) =>
        [.. KindType.Speech.Steps.SelectMany(step =>
        {
            if (progress[step] is not { } state || state is PreparationProgress.StepState.Skipped) return Array.Empty<ConnectingPart>();
            int? percent = state is PreparationProgress.StepState.Running { Fraction: { } fraction } && fraction > 0
                ? (int)Math.Floor(Math.Min(fraction, 1) * 100) : null;
            return [new ConnectingPart(step, Combined([state], KindType.Speech), percent)];
        })];

    /// "0:07", "1:15": the clock beside the speech row.
    public static string ElapsedText(double seconds)
    {
        var whole = Math.Max(0, (int)seconds);
        return $"{whole / 60}:{whole % 60:00}";
    }

    private static StateType Combined(List<PreparationProgress.StepState> states, KindType kind)
    {
        if (states.Count == 0) return new StateType.Skipped(kind == KindType.Speech ? "Not needed in text mode" : "Not needed");
        foreach (var state in states) if (state is PreparationProgress.StepState.Failed failed) return new StateType.Failed(failed.Message);
        if (states.Any(s => s is PreparationProgress.StepState.Running)) return new StateType.Running();
        if (states.Any(s => s is PreparationProgress.StepState.Pending))
        {
            return states.All(s => s is PreparationProgress.StepState.Pending) ? new StateType.Pending() : new StateType.Running();
        }
        foreach (var state in states) if (state is PreparationProgress.StepState.Warning warning) return new StateType.Warning(warning.Message);
        if (states.All(s => s is PreparationProgress.StepState.Skipped) && states[0] is PreparationProgress.StepState.Skipped skipped)
        {
            return new StateType.Skipped(skipped.Reason);
        }
        return new StateType.Done();
    }
}

/// One part of the speech row, listed under it while it loads.
public sealed record ConnectingPart
{
    public PreparationProgress.StepKind Step { get; set; }
    public ConnectingRow.StateType State { get; set; }
    /// How far a counted part has got (the models loaded, the stock lines rendered), while it runs.
    public int? Percent { get; set; }
    public PreparationProgress.StepKind Id => Step;

    public ConnectingPart(PreparationProgress.StepKind step, ConnectingRow.StateType state, int? percent = null)
    {
        Step = step; State = state; Percent = percent;
    }

    public string Title => Step switch
    {
        PreparationProgress.StepKind.SpeechModels => "Loading the speech models",
        PreparationProgress.StepKind.Voice => "Warming up the voice",
        PreparationProgress.StepKind.Phrases => "Preparing the usual lines",
        PreparationProgress.StepKind.Microphone => "Microphone access",
        _ => Step.Title,
    };
}

public static class SetupModelExtensions
{
    extension(ConnectingRow.KindType kind)
    {
        public string Title => kind switch
        {
            ConnectingRow.KindType.Speech => "Speech models",
            ConnectingRow.KindType.Claude => "Claude",
            _ => "Code runner",
        };

        public List<PreparationProgress.StepKind> Steps => kind switch
        {
            ConnectingRow.KindType.Speech =>
                [PreparationProgress.StepKind.SpeechModels, PreparationProgress.StepKind.Voice, PreparationProgress.StepKind.Phrases, PreparationProgress.StepKind.Microphone],
            ConnectingRow.KindType.Claude =>
                [PreparationProgress.StepKind.ChatModels, PreparationProgress.StepKind.ModelCheck, PreparationProgress.StepKind.Connection, PreparationProgress.StepKind.PromptCache],
            _ => [PreparationProgress.StepKind.Runner],
        };
    }
}
