using OpenGrind.Core;
using OpenGrind.LLM;
using OpenGrind.Runner;

namespace OpenGrind.Session;

/// What to interview on and how: the setup screen's choices.
public sealed record InterviewSetup
{
    public ProblemDossier Problem { get; set; }
    public CodeLanguage Language { get; set; }
    /// 30, 45 or 60 in the app; any positive number works.
    public double DurationMinutes { get; set; }
    public Strictness Strictness { get; set; }
    public IOMode Mode { get; set; }
    /// "Random interview": the problem's identity (its title) stays hidden until the report, as in a real interview where you don't
    /// choose the problem.
    public bool IsRandom { get; set; }
    public string InterviewerName { get; set; }
    public string? CandidateName { get; set; }
    /// An interview, or Learn. Never `Practice`: practice runs no session.
    public SessionKind Kind { get; set; }
    /// Learn: the learner's earlier problems from History, for the teacher to connect to.
    public List<PriorProblem> PriorProblems { get; set; }
    /// The question's board data. The setup fills it when the page has it; null: nothing is drawn.
    public BoardData? Board { get; set; }
    /// Help: the attempt the teacher joins. Set it with kind `Help`; the engine joins from it.
    public HelpSeed? Help { get; set; }
    /// Learn: how the teacher runs the lesson. Read only when `Kind` is `Learn`; help is always Socratic and an interview has no style.
    public TeachingStyle Teaching { get; set; } = TeachingStyle.Socratic;

    public InterviewSetup(
        ProblemDossier problem, CodeLanguage language = CodeLanguage.Python, double durationMinutes = 45,
        Strictness strictness = Strictness.Standard, IOMode mode = IOMode.Voice, bool isRandom = false,
        string interviewerName = "Sam", string? candidateName = null, SessionKind kind = SessionKind.Interview,
        List<PriorProblem>? priorProblems = null)
    {
        if (kind == SessionKind.Practice) throw new ArgumentException("Practice runs no InterviewSession", nameof(kind));
        Problem = problem; Language = language; DurationMinutes = durationMinutes;
        Strictness = strictness; Mode = mode; IsRandom = isRandom;
        InterviewerName = interviewerName; CandidateName = candidateName; Kind = kind;
        PriorProblems = priorProblems ?? [];
    }

    public SessionPurpose Purpose => Kind.Purpose ?? SessionPurpose.Interview;
    /// Learn's teacher and rules: a lesson, or help (a lesson joined mid-attempt).
    public bool IsLearn => Kind is SessionKind.Learn or SessionKind.Help;
    public bool IsHelp => Kind == SessionKind.Help;
    /// Whose model speaks: Learn's teacher, and in a Build round the teacher's model too. In the Build mocks the
    /// interview's fast talker named later stages and twists early and handed over the design; the teacher's model didn't.
    public bool SpeaksWithTeacher => IsLearn || Problem.IsBuildRound;

    /// A setup from the user's saved defaults (`OpenGrindSettings.Interview`).
    public static InterviewSetup Of(ProblemDossier problem, InterviewDefaults defaults, bool isRandom = false) =>
        new(problem, defaults.Language, defaults.DurationMinutes, defaults.Strictness, defaults.Mode, isRandom,
            defaults.InterviewerName, defaults.CandidateName);

    /// The title the interviewer's prompts carry in a random interview, so it can't name the problem out loud.
    public const string HiddenTitle = "Today's problem";

    /// The engine's configuration. In a random interview the dossier's title is replaced by `HiddenTitle`: the talker's prompt includes
    /// the title, and an interviewer that knows it tends to say it ("Today we'll do Trapping Rain Water"). Nothing else in the prompts
    /// identifies the problem. The report is written from the real dossier.
    public InterviewConfig EngineConfig
    {
        get
        {
            var dossier = Problem;
            if (IsRandom) dossier = dossier with { Title = HiddenTitle };
            // Learn has no strictness: the teacher's prompts don't use it, and standard keeps every interviewer-only rule that reads
            // it (demanding's late hints) out of the way.
            var config = new InterviewConfig(
                dossier, Language, DurationMinutes, InterviewerName, CandidateName, Mode, IsLearn ? Strictness.Standard : Strictness,
                purpose: Purpose, priorProblems: IsLearn ? PriorProblems : [], board: Board);
            // A help session with no seed joins an empty attempt rather than a lesson's opening.
            if (IsHelp) config.Help = Help ?? new HelpSeed("");
            if (Kind == SessionKind.Learn) config.TeachingStyle = Teaching;
            return config;
        }
    }
}

/// What the interview room shows about the problem. In a random interview the identity is hidden until the session has finished (the
/// report reveals it).
public sealed record ProblemPresentation
{
    /// The problem's title, or "Mystery problem" while hidden.
    public string Title { get; set; }
    public Difficulty Difficulty { get; set; }
    public bool IsIdentityHidden { get; set; }
    /// The statement, examples and constraints are always available here; the room shows them once `EngineSnapshot.ProblemRevealed`
    /// is true (the interviewer has presented the problem).
    public string Statement { get; set; }
    public List<Example> Examples { get; set; }
    public List<string> Constraints { get; set; }
    /// Diagrams drawn under the examples.
    public List<StatementFigure> Figures { get; set; }
    /// A SQL question's task, whose tables the statement draws.
    public SQLTask? Sql { get; set; }
    /// What the editor starts with in the interview language.
    public string StarterCode { get; set; }

    public const string HiddenTitle = "Mystery problem";

    /// What the room shows for `setup`. `revealIdentity` false hides a random interview's identity (its title); it has no effect on a
    /// chosen problem.
    public ProblemPresentation(InterviewSetup setup, bool revealIdentity)
    {
        var dossier = setup.Problem;
        var hidden = setup.IsRandom && !revealIdentity;
        Title = hidden ? HiddenTitle : dossier.Title;
        Difficulty = dossier.Difficulty;
        IsIdentityHidden = hidden;
        // A Build round shows the spec as its format presents it, from the stage it opens on: the first, or in a lesson that
        // goes by its steps every stage (`InterviewConfig.OpeningBuildStage`).
        var stage = setup.EngineConfig.OpeningBuildStage;
        Statement = dossier.BuildRound is { } round ? BuildSpec.Markdown(dossier, round.Format, stage, setup.Language) : dossier.Statement;
        Examples = dossier.BuildRound is { } r ? BuildSpec.Examples(dossier, r.Format, stage) : dossier.Examples;
        Constraints = dossier.Constraints;
        Figures = dossier.StatementFigures;
        Sql = dossier.Sql;
        StarterCode = dossier.BuildRound is not null
            ? ProblemCatalog.BuildRoundStarter(dossier, setup.Language, stage)
            : ProblemCatalog.StarterCode(dossier, setup.Language);
    }
}

/// The collaborators an interview runs with. One value can serve every interview in the app.
public sealed record SessionServices
{
    /// Where the four chat models come from.
    public abstract record ModelsSource
    {
        private ModelsSource() { }

        /// Built from the settings and the key store when the session prepares, so a missing key becomes a `SessionBlocker` the setup
        /// screen can show (the app and the CLI).
        public sealed record Factory(APIKeyStore Keys, HTTPTransport? Transport = null) : ModelsSource;
        /// Given directly: tests and dry runs pass `ScriptedChatModel`s.
        public sealed record Provided(ChatModels Models) : ModelsSource;
    }

    /// Makes one interview's ears and mouth (see `SpeechPortsFactory`).
    public delegate Task<SpeechPorts> SpeechPortsFactoryType(IOMode mode, IInterviewClock clock);
    /// Which of `roles` can be used, per the providers' model lists.
    public delegate Task<Dictionary<ModelRole, ModelCheckResult>> ModelCheckType(OpenGrindSettings settings, List<ModelRole> roles);
    /// A client for `role` on `settings.Models[role]`.
    public delegate IChatModel ModelSwitchType(ModelRole role, OpenGrindSettings settings);

    public ModelsSource Models { get; set; }
    /// The speech machinery; null is fine for text mode and required otherwise, unless `SpeechPorts` supplies the ears and mouth.
    public SpeechStack? Speech { get; set; }
    /// Ears and mouth supplied by the caller instead of `Speech`: the CLI's simulated speech, tests, a file-fed input. Called once per
    /// interview at `Start()`, with the session's mode and clock (the ports must use that clock). When set, `Speech` isn't used at
    /// all: no speech models, no voice, no phrase pre-rendering (the engine still asks the mouth to prepare its phrases) and no
    /// microphone permission.
    public SpeechPortsFactoryType? SpeechPortsFactory { get; set; }
    /// Runs the candidate's code; null disables the Run button's effect (the engine says so).
    public ICodeRunner? Runner { get; set; }
    /// Where sessions are saved; null saves nothing (dry runs).
    public SessionStore? Store { get; set; }
    /// The interview clock, shared by the engine and the ears.
    public IInterviewClock Clock { get; set; }
    /// What the settings' engine settings start from (the demo turns the phase guards off).
    public EngineSettings BaseEngineSettings { get; set; }
    /// How long the talker may go without a request before its prompt cache is re-primed (`TalkerCacheKeeper`). Claude's cache
    /// lives 5 minutes; 4 leaves time for the round trip.
    public double TalkerCacheIdleLimit { get; set; }
    /// Checks the chosen models against each provider's list before the start (`ModelAvailabilityChecker`). Null: the live checker
    /// for `Factory` models, none for `Provided` ones (tests and the demo pass a fake).
    public ModelCheckType? ModelCheck { get; set; }
    /// Makes a role's client for another model when the room switches after a failure. Null: `ChatModelFactory` for `Factory`
    /// models; `Provided` ones can't switch without it.
    public ModelSwitchType? ModelSwitch { get; set; }
    /// Records runs for a lesson's board: pass one only when its `CanRecord()` said yes, since the session's
    /// prompts are fixed from it at once. Null records nothing, and a lesson has no try.
    public IRunRecorder? RunRecorder { get; set; }
    /// Where roles that run through the plan go, and as whom: set by the app for a session whose settings were filled from the plan
    /// (`ModelSettings.Applying`). Null when the person isn't signed in or the plan has no address.
    public PlanAccess? Plan { get; set; }

    public SessionServices(
        ModelsSource models, SpeechStack? speech = null, SpeechPortsFactoryType? speechPorts = null, ICodeRunner? runner = null,
        SessionStore? store = null, IInterviewClock? clock = null, double talkerCacheIdleLimit = 240, EngineSettings? baseEngineSettings = null,
        ModelCheckType? modelCheck = null, ModelSwitchType? modelSwitch = null, IRunRecorder? runRecorder = null, PlanAccess? plan = null)
    {
        Models = models; Speech = speech; SpeechPortsFactory = speechPorts; Runner = runner;
        Store = store; Clock = clock ?? new SystemClock(); TalkerCacheIdleLimit = talkerCacheIdleLimit;
        BaseEngineSettings = baseEngineSettings ?? new EngineSettings(); ModelCheck = modelCheck; ModelSwitch = modelSwitch;
        RunRecorder = runRecorder;
        Plan = plan;
    }

    /// The check preparation runs: `ModelCheck`, else the live one for models built from keys.
    internal ModelCheckType? EffectiveModelCheck
    {
        get
        {
            if (ModelCheck is { } check) return check;
            if (Models is not ModelsSource.Factory factory) return null;
            return (settings, roles) => new ModelAvailabilityChecker().Check(roles, settings, factory.Keys);
        }
    }

    /// How a switch after a failure makes its client: `ModelSwitch`, else the factory.
    internal ModelSwitchType? EffectiveModelSwitch
    {
        get
        {
            if (ModelSwitch is { } switcher) return switcher;
            if (Models is not ModelsSource.Factory factory) return null;
            var plan = Plan;
            return (role, settings) => new ChatModelFactory(settings, factory.Keys, factory.Transport, plan).MakeModel(role);
        }
    }

    /// The real thing: credential-store keys, the local code runner and the standard directories.
    ///
    /// - Parameter speech: the app's shared `SpeechStack`; null for text-only use (the CLI's text interviews never load a speech model).
    public static SessionServices Live(OpenGrindPaths? paths = null, APIKeyStore? keys = null, SpeechStack? speech = null, LocalCodeRunner? runner = null) =>
        new(new ModelsSource.Factory(keys ?? new APIKeyStore()), speech, runner: runner ?? new LocalCodeRunner(), store: new SessionStore(paths ?? OpenGrindPaths.Standard));
}

/// One interview's ears and mouth, when the caller supplies them (`SessionServices.SpeechPortsFactory`).
public sealed record SpeechPorts
{
    /// The ears; required in `Voice` mode, ignored otherwise. The session puts them behind a `MicrophoneGate`, so muting works as
    /// with the real microphone.
    public ISpeechInput? Input { get; set; }
    public ISpeechOutput Output { get; set; }
    /// Where the mouth plays, for the barge-in rules; null leaves the engine's default (speakers, the cautious one).
    public OutputRoute? Route { get; set; }

    public SpeechPorts(ISpeechInput? input, ISpeechOutput output, OutputRoute? route = null)
    {
        Input = input; Output = output; Route = route;
    }
}
