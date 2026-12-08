import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindLLM
import OpenGrindRunner

/// What to interview on and how: the setup screen's choices.
public struct InterviewSetup: Sendable, Hashable {
    public var problem: ProblemDossier
    public var language: CodeLanguage
    /// 30, 45 or 60 in the app; any positive number works.
    public var durationMinutes: Double
    public var strictness: Strictness
    public var mode: IOMode
    /// "Random interview": the problem's identity (its title) stays
    /// hidden until the report, as in a real interview where you don't choose the problem.
    public var isRandom: Bool
    public var interviewerName: String
    public var candidateName: String?
    /// An interview, or Learn. Never `.practice`: practice runs no session.
    public var kind: SessionKind
    /// Learn: the learner's earlier problems from History, for the teacher to connect to.
    public var priorProblems: [PriorProblem]
    /// The question's board data. The setup fills it when the page has it; nil: nothing is drawn.
    public var board: BoardData? = nil
    /// Help: the attempt the teacher joins. Set it with kind `.help`; the engine joins from it.
    public var help: HelpSeed? = nil
    /// Learn: how the teacher runs the lesson. Read only when `kind` is `.learn`; help is always Socratic and an interview has no style.
    public var teaching: TeachingStyle = .socratic

    public init(
        problem: ProblemDossier, language: CodeLanguage = .python, durationMinutes: Double = 45,
        strictness: Strictness = .standard, mode: IOMode = .voice, isRandom: Bool = false,
        interviewerName: String = "Sam", candidateName: String? = nil, kind: SessionKind = .interview,
        priorProblems: [PriorProblem] = []
    ) {
        precondition(kind != .practice, "Practice runs no InterviewSession")
        self.problem = problem; self.language = language; self.durationMinutes = durationMinutes
        self.strictness = strictness; self.mode = mode; self.isRandom = isRandom
        self.interviewerName = interviewerName; self.candidateName = candidateName; self.kind = kind
        self.priorProblems = priorProblems
    }

    public var purpose: SessionPurpose { kind.purpose ?? .interview }
    /// Learn's teacher and rules: a lesson, or help (a lesson joined mid-attempt).
    public var isLearn: Bool { kind == .learn || kind == .help }
    public var isHelp: Bool { kind == .help }
    /// Whose model speaks: Learn's teacher, and in a Build round the teacher's model too. In the Build mocks
    /// the interview's fast talker named later stages and twists early and handed over the design; the teacher's model didn't.
    public var speaksWithTeacher: Bool { isLearn || problem.isBuildRound }

    /// A setup from the user's saved defaults (`OpenGrindSettings.interview`).
    public init(problem: ProblemDossier, defaults: InterviewDefaults, isRandom: Bool = false) {
        self.init(
            problem: problem, language: defaults.language, durationMinutes: defaults.durationMinutes,
            strictness: defaults.strictness, mode: defaults.mode, isRandom: isRandom,
            interviewerName: defaults.interviewerName, candidateName: defaults.candidateName)
    }

    /// The title the interviewer's prompts carry in a random interview, so it can't name the
    /// problem out loud.
    public static let hiddenTitle = "Today's problem"

    /// The engine's configuration. In a random interview the dossier's title is replaced by
    /// `hiddenTitle`: the talker's prompt includes the title, and an interviewer that knows it
    /// tends to say it ("Today we'll do Trapping Rain Water"). Nothing else in the prompts
    /// identifies the problem. The report is written
    /// from the real dossier.
    public var engineConfig: InterviewConfig {
        var dossier = problem
        if isRandom { dossier.title = Self.hiddenTitle }
        // Learn has no strictness: the teacher's prompts don't use it, and standard keeps
        // every interviewer-only rule that reads it (demanding's late hints) out of the way.
        var config = InterviewConfig(
            dossier: dossier, language: language, durationMinutes: durationMinutes, interviewerName: interviewerName,
            candidateName: candidateName, mode: mode, strictness: isLearn ? .standard : strictness, purpose: purpose,
            priorProblems: isLearn ? priorProblems : [], board: board)
        // A help session with no seed joins an empty attempt rather than a lesson's opening.
        if isHelp { config.help = help ?? HelpSeed(code: "") }
        if kind == .learn { config.teachingStyle = teaching }
        return config
    }
}

/// What the interview room shows about the problem. In a random interview the identity is
/// hidden until the session has finished (the report reveals it).
public struct ProblemPresentation: Sendable, Hashable {
    /// The problem's title, or "Mystery problem" while hidden.
    public var title: String
    public var difficulty: Difficulty
    public var isIdentityHidden: Bool
    /// The statement, examples and constraints are always available here; the room shows them
    /// once `EngineSnapshot.problemRevealed` is true (the interviewer has presented the problem).
    public var statement: String
    public var examples: [Example]
    public var constraints: [String]
    /// Diagrams drawn under the examples.
    public var figures: [StatementFigure]
    /// A SQL question's task, whose tables the statement draws.
    public var sql: SQLTask?
    /// What the editor starts with in the interview language.
    public var starterCode: String

    public static let hiddenTitle = "Mystery problem"

    /// What the room shows for `setup`. `revealIdentity` false hides a random interview's
    /// identity (its title); it has no effect on a chosen problem.
    public init(setup: InterviewSetup, revealIdentity: Bool) {
        let dossier = setup.problem
        let hidden = setup.isRandom && !revealIdentity
        title = hidden ? Self.hiddenTitle : dossier.title
        difficulty = dossier.difficulty
        isIdentityHidden = hidden
        // A Build round shows the spec as its format presents it, from the stage it opens on: the first, or in a lesson that
        // goes by its steps every stage (`InterviewConfig.openingBuildStage`).
        let stage = setup.engineConfig.openingBuildStage
        statement = dossier.buildRound.map { BuildSpec.markdown(problem: dossier, format: $0.format, stage: stage, language: setup.language) }
            ?? dossier.statement
        examples = dossier.buildRound.map { BuildSpec.examples(problem: dossier, format: $0.format, stage: stage) }
            ?? dossier.examples
        constraints = dossier.constraints
        figures = dossier.statementFigures
        sql = dossier.sql
        starterCode = dossier.buildRound != nil
            ? ProblemCatalog.buildRoundStarter(for: dossier, language: setup.language, through: stage)
            : ProblemCatalog.starterCode(for: dossier, language: setup.language)
    }
}

/// The collaborators an interview runs with. One value can serve every interview in the app.
public struct SessionServices: Sendable {
    /// Where the four chat models come from.
    public enum Models: Sendable {
        /// Built from the settings and the key store when the session prepares, so a missing
        /// key becomes a `SessionBlocker` the setup screen can show (the app and the CLI).
        case factory(APIKeyStore, transport: HTTPTransport = .shared)
        /// Given directly: tests and dry runs pass `ScriptedChatModel`s.
        case provided(ChatModels)
    }

    /// Makes one interview's ears and mouth (see `speechPorts`).
    public typealias SpeechPortsFactory = @Sendable (_ mode: IOMode, _ clock: any InterviewClock) async throws -> SpeechPorts

    public var models: Models
    /// The speech machinery; nil is fine for text mode and required otherwise, unless
    /// `speechPorts` supplies the ears and mouth.
    public var speech: SpeechStack?
    /// Ears and mouth supplied by the caller instead of `speech`: the CLI's simulated speech,
    /// tests, a file-fed input. Called once per interview at `start()`, with the session's
    /// mode and clock (the ports must use that clock). When set, `speech` isn't used at all:
    /// no speech models, no voice, no phrase pre-rendering (the engine still asks the mouth to
    /// prepare its phrases) and no microphone permission.
    public var speechPorts: SpeechPortsFactory?
    /// Runs the candidate's code; nil disables the Run button's effect (the engine says so).
    public var runner: (any CodeRunner)?
    /// Where sessions are saved; nil saves nothing (dry runs).
    public var store: SessionStore?
    /// The interview clock, shared by the engine and the ears.
    public var clock: any InterviewClock
    /// What the settings' engine settings start from (the demo turns the phase guards off).
    public var baseEngineSettings: EngineSettings
    /// How long the talker may go without a request before its prompt cache is re-primed
    /// (`TalkerCacheKeeper`). Claude's cache lives 5 minutes; 4 leaves time for the round trip.
    public var talkerCacheIdleLimit: TimeInterval
    /// Checks the chosen models against each provider's list before the start
    /// (`ModelAvailabilityChecker`). Nil: the live checker for `.factory` models, none for
    /// `.provided` ones (tests and the demo pass a fake).
    public var modelCheck: ModelCheck?
    /// Makes a role's client for another model when the room switches after a failure. Nil:
    /// `ChatModelFactory` for `.factory` models; `.provided` ones can't switch without it.
    public var modelSwitch: ModelSwitch?
    /// Records runs for a lesson's board: pass one only when its `canRecord()` said yes, since the session's
    /// prompts are fixed from it at once. Nil records nothing, and a lesson has no try.
    public var runRecorder: (any RunRecorder)?
    /// Where roles that run through the plan go, and as whom: set by the app for a session whose settings were filled from the plan
    /// (`ModelSettings.applying`). Nil when the person isn't signed in or the plan has no address.
    public var plan: PlanAccess?

    /// Which of `roles` can be used, per the providers' model lists.
    public typealias ModelCheck = @Sendable (_ settings: OpenGrindSettings, _ roles: [ModelRole]) async -> [ModelRole: ModelCheckResult]
    /// A client for `role` on `settings.models[role]`.
    public typealias ModelSwitch = @Sendable (_ role: ModelRole, _ settings: OpenGrindSettings) throws -> any ChatModel

    public init(
        models: Models, speech: SpeechStack? = nil, speechPorts: SpeechPortsFactory? = nil,
        runner: (any CodeRunner)? = nil, store: SessionStore? = nil, clock: any InterviewClock = SystemClock(),
        talkerCacheIdleLimit: TimeInterval = 240, baseEngineSettings: EngineSettings = EngineSettings(),
        modelCheck: ModelCheck? = nil, modelSwitch: ModelSwitch? = nil, runRecorder: (any RunRecorder)? = nil,
        plan: PlanAccess? = nil
    ) {
        self.models = models; self.speech = speech; self.speechPorts = speechPorts; self.runner = runner
        self.store = store; self.clock = clock; self.talkerCacheIdleLimit = talkerCacheIdleLimit
        self.baseEngineSettings = baseEngineSettings; self.modelCheck = modelCheck; self.modelSwitch = modelSwitch
        self.runRecorder = runRecorder
        self.plan = plan
    }

    /// The check preparation runs: `modelCheck`, else the live one for models built from keys.
    var effectiveModelCheck: ModelCheck? {
        if let modelCheck { return modelCheck }
        guard case .factory(let keys, _) = models else { return nil }
        return { settings, roles in await ModelAvailabilityChecker().check(roles, settings: settings, keys: keys) }
    }

    /// How a switch after a failure makes its client: `modelSwitch`, else the factory.
    var effectiveModelSwitch: ModelSwitch? {
        if let modelSwitch { return modelSwitch }
        guard case .factory(let keys, let transport) = models else { return nil }
        let plan = plan
        return { role, settings in try ChatModelFactory(settings: settings, keys: keys, transport: transport, plan: plan).makeModel(for: role) }
    }

    /// The real thing: Keychain keys, the local code runner and the standard directories.
    ///
    /// - Parameter speech: the app's shared `SpeechStack`; nil for text-only use (the CLI's
    ///   text interviews never load a speech model).
    public static func live(
        paths: OpenGrindPaths = .standard, keys: APIKeyStore = APIKeyStore(), speech: SpeechStack? = nil,
        runner: LocalCodeRunner = LocalCodeRunner()
    ) -> SessionServices {
        SessionServices(models: .factory(keys), speech: speech, runner: runner, store: SessionStore(paths: paths))
    }
}

/// One interview's ears and mouth, when the caller supplies them (`SessionServices.speechPorts`).
public struct SpeechPorts: Sendable {
    /// The ears; required in `.voice` mode, ignored otherwise. The session puts them behind a
    /// `MicrophoneGate`, so muting works as with the real microphone.
    public var input: (any SpeechInput)?
    public var output: any SpeechOutput
    /// Where the mouth plays, for the barge-in rules; nil leaves the engine's default
    /// (speakers, the cautious one).
    public var route: OutputRoute?

    public init(input: (any SpeechInput)?, output: any SpeechOutput, route: OutputRoute? = nil) {
        self.input = input; self.output = output; self.route = route
    }
}
