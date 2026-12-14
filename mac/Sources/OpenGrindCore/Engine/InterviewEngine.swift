import Foundation

/// Conducts one interview: the clock, the phases, turn-taking, when the interviewer may
/// speak or cut in, and the talker and thinker calls (docs/mac/architecture.md § Engine).
///
/// Inputs arrive as events (speech, playback, editor, model streams, its own 250 ms tick);
/// outputs are calls on the ports plus an `EngineSnapshot` stream for the UI and an
/// append-only session log. All timing goes through the injected `InterviewClock`, so a
/// `ManualClock` drives every rule in tests.
///
/// The engine is the only writer of interview state. Model calls and port calls run in
/// tasks it owns, so a barge-in or a speculative cancel is a `Task.cancel()`.
public actor InterviewEngine {
    // MARK: Configuration

    public nonisolated let config: InterviewConfig
    /// `var` only so a failed model can be swapped for another mid-interview (`replaceTalker`).
    var deps: EngineDependencies
    var settings: EngineSettings
    let talkerPrompt: TalkerPrompt
    /// `var` only for help, whose locked words are freed when the solution is shown (`solutionShown`).
    var outputFilter: OutputFilter

    /// A Codebase interview's voice keeps its hands off (the output filter's rules); no other interview, Learn or Codebase help does.
    static func holdsHands(_ config: InterviewConfig) -> Bool { config.dossier.isCodebaseRound && !config.isLearning }
    let normalizer = SpokenTextNormalizer()
    let plan: TimePlan
    /// The hard limits, scaled to the configured length.
    let timeLimits: TimeLimitSettings
    let phaseGuards: PhaseGuards
    let hintLevels: Int
    /// The editor's starting text in the current language, whose lines are not the candidate's
    /// words (`filterContext`); nil when the caller didn't say, and then comment lines stand in
    /// for it. Replaced when the language changes (`languageChanged`).
    var starterCode: String
    var totalSeconds: TimeInterval { config.durationMinutes * 60 }
    /// Learn: no time limits, phase budgets or strictness,
    /// hints on request, a cut-in only for a misread problem, and no words held back.
    var teaching: Bool { config.isLearning }

    // MARK: Snapshot stream

    /// Snapshots after every change. Buffers only the newest, so a slow consumer skips
    /// intermediate states rather than falling behind. Finishes when the interview ends.
    public nonisolated let snapshots: AsyncStream<EngineSnapshot>
    let snapshotContinuation: AsyncStream<EngineSnapshot>.Continuation

    // MARK: Lifecycle

    var started = false
    var ended = false
    var endReason: EndReason?
    var startClock: TimeInterval = 0
    var pausedAt: TimeInterval?
    var pausedTotal: TimeInterval = 0
    var pausedWork = PausedWork()
    var phase: Phase = .notStarted
    var phaseStartedAt: TimeInterval = 0
    var phaseTimeline: [PhaseMark] = []
    var problemRevealed = false
    /// Some of the opening was heard, or shown with no voice. The statement can be on screen (`problemRevealed`, from the
    /// opening's first audio) before this: a line cut before its first word leaves the opening owed (`introOwed`).
    var openingHeard = false
    var limits = LimitFlags()

    var tickTask: Task<Void, Never>?
    var inputTask: Task<Void, Never>?
    var outputTask: Task<Void, Never>?
    var inputCommandTask: Task<Void, Never>?
    var inputCommands: AsyncStream<InputCommand>.Continuation?
    var wakeTasks: [Int64: Task<Void, Never>] = [:]
    /// Engine-clock time of the last tick (tests wait on it when they move a manual clock).
    var lastTickClock: TimeInterval = 0

    // MARK: Conversation

    var conversation = TalkerConversation()
    var transcript: [TranscriptEntry] = []
    var turn: CandidateTurn?
    var run: TalkerRun?
    var runGeneration = 0
    var utterance: Utterance?
    var backchannelIDs: Set<UUID> = []
    var pendingDirectives: [Directive] = []
    var pendingCutIn: CutInCandidate?
    var latestLatency: TurnLatency?
    var notices: [EngineNotice] = []
    var usage = UsageLedger()
    var lastTalkerRequestAt: TimeInterval?
    /// The last reply was dropped as a repeat; the next request says so (`Directive.repeatedLine`).
    var repeatNoteDue = false
    var progress = CandidateProgress()
    var inputLevel: Float = 0
    var lastLevelPublishAt: TimeInterval = -.infinity
    var room: RoomMeasurement?
    /// The ears are measuring the room, and the first line waits for it: the
    /// interviewer's voice would end the measurement before it had heard anything.
    var roomPending = false
    /// When the first line stops waiting even without a measurement (set once the ears start).
    var roomWaitUntil: TimeInterval?
    /// That line, held back from the mouth until then.
    var heldLine: (id: UUID, chunks: AsyncStream<String>)?
    var droppedFragments: [DroppedFragment] = []
    /// A reply to their turn, cancelled because they seemed to keep talking (a false end of
    /// turn): when the speech after it is nothing, noise or a backchannel, it is still owed
    /// (`answerOwedReply`). Their words are back in the conversation's pending input.
    var replyOwed: TurnLatency?
    /// Onsets of their speech and typed messages so far, to tell an opening their sound stopped from one
    /// that went unheard on its own (`askForOwedIntro`).
    var candidateSounds = 0
    /// `candidateSounds` when the opening was last asked of the model.
    var introAskedAtSound: Int?
    /// The engine is about to start a request itself (inside `startRun`, or a Retry resuming): the owed opening isn't asked meanwhile.
    var startingRun = false
    /// A line of the opening ended unheard by itself: nobody talked over it, and the engine didn't stop, pause or replace it.
    /// The voice isn't playing (`finalizeUtterance`).
    var openingUnplayed = false
    /// They took the floor before the opening was finished: the next reply heard finishes it (`Directive.finishCutOpening`).
    var openingCut = false
    /// Silero's mean over the latest spoken turns of more than two words that counted: the
    /// microphone's own voice, for the noise filter (`FragmentContext.sessionVoices`).
    var sessionVoices: [Float] = []
    /// Push-to-talk: the talk key is held (`setTalkHeld`).
    var talkHeld = false

    // Activity anchors, in interview seconds.
    var lastCandidateSpokeAt: TimeInterval = 0
    var lastTypedAt: TimeInterval?
    /// The last stroke on the whiteboard (or settled picture): drawing counts as working.
    var lastDrewAt: TimeInterval?
    /// The last edit to an unsent reply in the reply box: writing a message is talking.
    var lastDraftedAt: TimeInterval?
    var lastInterviewerLineEnd: TimeInterval = 0
    /// What was heard of that line, for `EchoFilter`.
    var lastInterviewerLine = ""
    var lastLineWasNudge = false
    var lastNudgeAt: TimeInterval = -.infinity
    var lastProactiveAt: TimeInterval = -.infinity
    var thinkingPauseUntil: TimeInterval = 0
    var lastBackchannelAt: TimeInterval = -.infinity
    /// How many backchannels were said, to alternate `StockLines.backchannels`.
    var backchannelsSaid = 0
    var lastCutInAt: TimeInterval = -.infinity
    /// When the interviewer last carried on after a sound that stopped its line wasn't speech.
    var lastFalseCutGoOn: TimeInterval = -.infinity
    var lastStallAt: TimeInterval = -.infinity
    /// How many holding lines the stall has said, so the next one is worded differently.
    var stallsSaid = 0
    var lastErrorLineAt: TimeInterval = -.infinity
    /// The talker failed after its retries; the interview is paused until `retryTalker()`.
    var talkerFailure: ModelFailure?
    /// What `retryTalker()` asks again: the failed request's trigger and directives, or nil
    /// when nothing needs asking (the line was partly heard, or the engine started it itself).
    var talkerRetry: (trigger: RunTrigger, directives: [Directive])?
    /// The thinker failed after its retries; it isn't asked again until `retryThinker()`.
    var thinkerFailure: ModelFailure?
    var stall: StallState?

    // MARK: Code and tests

    var code = ""
    /// The editor's language now: `config.language` until the candidate switches it. Runs,
    /// the talker's live state and the thinker's updates use this one; the frozen system
    /// prompts keep the starting language (`languageChanged`).
    var language: CodeLanguage
    var languageSwitches: [LanguageSwitch] = []
    /// Lines of the candidate's own code (`OwnCode`), kept current with `code`.
    var codeLinesWritten = 0
    var codeTimeline: [CodeSnapshot] = []
    var testRuns: [TestRunRecord] = []
    /// The last code run the models have been told of: what their states and the phase guards read.
    var latestRun: RunResult?
    /// The last code run's result, on the screen (the snapshot's `latestRun`) as soon as it returns. It is ahead of `latestRun`
    /// only while a lesson that records holds the run's news for the learner's run.
    var shownRun: RunResult?
    /// Counts code changes, test results and whiteboard pictures. A notebook is current only if
    /// the thinker took its input at the latest revision (`notebookIsCurrent`).
    var workRevision = 0
    var lastVocabularyAt: TimeInterval = -.infinity
    var vocabularySent: [String] = []

    // MARK: Quiet checks (`InterviewEngine+QuietCheck.swift`)

    var quietChecks: [QuietCheck] = []
    /// The quiet run in flight. It stays set until the run returns, even after a cancel, so
    /// cancelled runs never pile up.
    var quietTask: Task<Void, Never>?
    /// Bumped by every cancel: a run that returns under an older generation is dropped.
    var quietGeneration = 0
    /// When the code will have settled long enough for a check; nil when none is wanted.
    var quietDue: TimeInterval?
    /// What the latest kept check ran, and what the candidate's own latest run ran.
    var lastQuietKey: QuietKey?
    var lastOwnRunKey: QuietKey?
    /// The result of the run `lastOwnRunKey` describes. Not `testRuns.last`, which may be a later
    /// run the runner failed.
    var lastOwnRunResult: RunResult?
    /// The candidate's own runs not yet returned: a quiet run never starts beside one.
    var ownRunsInFlight = 0
    /// The latest result the thinker has been told about (its own run or a quiet check), for
    /// deciding whether a new quiet result is worth waking it for.
    var thinkerToldBrief: RunBrief?
    /// Interview seconds when the interview ended.
    var endedAt: TimeInterval?

    // MARK: Whiteboard

    /// The latest settled picture of the board, and when it arrived (interview seconds).
    var board: BoardSnapshot?
    /// Help on a system design page: the page's picture, given before start (`setJoinBoard`).
    var joinBoard: BoardSnapshot?
    var boardAt: TimeInterval = 0
    /// Counts board pictures; the talker's attachment and the thinker's log are tagged with it.
    var boardRevision = 0
    /// The board revision the thinker was last told about.
    var thinkerBoardRevision = 0
    /// A model that can't see pictures was told once that the candidate drew.
    var talkerToldBoardUnseen = false
    var thinkerToldBoardUnseen = false
    /// What the interviewer has drawn, in order (`InterviewEngine+Drawing.swift`).
    var interviewerDrawings: [InterviewerDrawing] = []
    /// Learn: the teacher's heard replies in a row long enough to explain something that drew
    /// nothing (`EngineSettings.drawNudgeAfter` of them asks for a drawing).
    var repliesWithoutDrawing = 0
    /// Drawings that didn't reach the board, oldest first, until a reply has been told of them
    /// (`noteDrawingProblem`); `drawingProblemsTold` is how many the latest request carried.
    var drawingTrouble: [DrawingProblem] = []
    var drawingProblemsTold = 0
    /// The same drawings for the thinker, which writes tags into its lines, in words true for it: told on each run until one comes
    /// back with a notebook; `thinkerDrawingProblemsTold` is how many the run in flight carried.
    var thinkerTrouble: [DrawingProblem] = []
    var thinkerDrawingProblemsTold = 0
    /// What the board did beyond what a tag asked (a figure replaced, a mark taken off, a tag drawn as its fix or its repair), in
    /// words, told and dropped as `drawingProblems` are; the thinker's copy is told until its run comes back.
    var boardNews: [String] = []
    var boardNewsTold = 0
    var thinkerBoardNews: [String] = []
    var thinkerBoardNewsTold = 0
    /// The pre-flight of each tag kept, by its text, until its drawing goes (`InterviewEngine+Preflight.swift`).
    var preflights: [String: Preflight] = [:]
    /// Repair calls asked in the reply being read and in the session.
    var repairsInReply = 0
    var repairsInSession = 0
    /// The drawer (`InterviewEngine+Drawer.swift`): the draw being asked, at most one; the draws asked this session;
    /// the last draw's number.
    var draws: [PendingDraw] = []
    var drawsAsked = 0
    var drawNumber = 0
    /// The new board: the page's newest report, the report (`BoardReport.told`) the talker was last told (a reply
    /// carrying it was heard) and the one its latest request carries, and the one the thinker was last told.
    var boardReportLatest: BoardReport?
    /// What this build's board performs (`formats/client.json`): the reader and the rights read it. A test may give a session a
    /// verb the bundled copy does not list yet (`useBoardClient`).
    var boardClient = ClientInfo.current
    var talkerReportThrough: String?
    var talkerReportOffered: String?
    var thinkerReportThrough: String?
    /// Learn: the notes fallback's calls not landed yet, by the line they write for (`askLessonNote`).
    var noteAsks: [UUID: NoteAsk] = [:]
    /// Learn: the board's notes column, each line with the step it went up in (from 0; nil outside a walkthrough), in order:
    /// the written summary's notes (`ReportInput.lessonNotes`).
    var lessonNoteLines: [(step: Int?, text: String)] = []
    /// The teacher's replies heard so far: the room tells the page each one, and the page ages its marks (`formats/figure.json`
    /// marks.ageing).
    var teacherRepliesHeard = 0
    /// For each teacher's reply (by its number, the one being said counting as `teacherRepliesHeard + 1`): the addresses of its
    /// cues the reader or the host dropped after reading them, so the page still counts a mark they reach as touched (`formats/figure.json`
    /// marks.ageing, the reply call's aimed in `formats/board.schema.json`). A reply cut off before it counted carries over to the next.
    var teacherAimed: [Int: [String]] = [:]
    /// The ids of published tags of cues the page never performed (its call failed or was refused): not waiting any more.
    var cueSeqsFailed: Set<Int> = []
    /// Figures whose show or put the page refused, with why, until a report has them on the board again: a cue on one of them is
    /// told as following that refusal, not as naming a figure that was never there.
    var refusedFigures: [String: String] = [:]
    /// Every figure id a page report has named in this session: a show of one is a show of a figure made earlier.
    var figuresReported: Set<String> = []
    /// Whether the model was told once that a show of the figure in view changes nothing (`formats/cues.json` reading.idle).
    var toldShowIdle = false
    /// Whether the model was told once that a put of what its figure already shows changes nothing (`formats/cues.json` reading.same).
    var toldSamePut = false
    /// The last point kept, until a cue that is no point is kept (`formats/cues.json` reading.again): its targets, the reply it
    /// was in (`teacherRepliesHeard` then) and `workRevision` then, so a later reply or a change of the work forgets it.
    var lastPoint: (targets: [String], reply: Int, work: Int)?

    // MARK: Live try (`InterviewEngine+Yours.swift`)

    /// The board page's engine, for the trace and args calls; the room sets it (`setBoardPage`). Nil: nothing is recorded.
    var boardPage: BoardPageCall?
    /// Counts the code runs of a session that records: a recording that lands after a newer code run is dropped.
    var yoursGeneration = 0
    /// The line about the learner's run (`formats/sheet.json` yours) and the code run it is of: in the voice's state while that
    /// code run is the last.
    var yoursLine: (generation: Int, line: String)?
    /// Lines about the learner's run not yet in the thinker's log, with when their code run was.
    var yoursForThinker: [(at: TimeInterval, line: String)] = []
    /// The run of theirs the page holds, as its trace call answered: what `run yours` puts up.
    var yoursHeld: BoardHeld.Held?
    /// The code the run of theirs the page holds, or is being recorded, came from: an edit away from it lets the run go
    /// (`forgetYours`).
    var yoursCode: String?
    /// The code run (`yoursGeneration`) whose run of theirs a page report has shown on the board.
    var yoursShownGeneration = 0
    /// Learn: the code run the teacher hasn't answered yet (`InterviewEngine+AfterRun.swift`).
    var runReaction: RunReaction?
    /// How many code runs have been given a reaction, for `RunReaction.id`.
    var runReactionsMade = 0
    /// The code runs whose news waits for the learner's run, told in run order: each waits for the one before it.
    var runNews: Task<Void, Never>?
    /// The one chain of page work about the learner's runs (a forget, a code run's record and trace, a try's record and trace),
    /// so it reaches the page in the order it began: an older recording never lands after a newer code run's forget.
    var yoursChain: Task<Void, Never>?
    /// The code run whose news the models have had. A run of theirs that lands after its news wakes the thinker itself, and a
    /// try on their code is of this run's code.
    var yoursToldGeneration = 0
    /// Each try cue's run, by the cue's text (`formats/cues.json` reading.notRun).
    var tries: [String: TryRun] = [:]
    /// Drawings whose word came while a try in them had no run yet, in order, with when the first stops waiting.
    var heldDrawings: [(drawing: BoardDrawing, until: TimeInterval, at: TimeInterval)] = []

    // MARK: Thinker

    var thinkerSession: ThinkerSession
    var thinkerTask: Task<Void, Never>?
    var thinkerGeneration = 0
    var thinkerCadence: ThinkerCadence
    var thinkerSentEntries: Set<UUID> = []
    var thinkerTestCursor = 0
    var thinkerCodeSent = ""
    var notebook: Notebook?
    var notebookAt: TimeInterval?
    /// `workRevision` when the in-flight thinker run took its input, and when the current
    /// notebook's run did.
    var thinkerInputRevision = 0
    var notebookRevision = 0
    /// How many test runs the in-flight thinker run had seen, and the current notebook's run.
    var thinkerInputRuns = 0
    var notebookRuns = 0
    var notebooksReceived = 0
    var thinkerFailures = 0
    var evidence: [Notebook.EvidenceNote] = []
    var clarifications: [Notebook.NewClarification] = []
    var hintLevelGiven = 0
    /// A staged Build round: the stage open now, which a Run covers with the ones before it. Nil otherwise.
    var buildStage: String?
    /// The stage a passing run last covered (with the ones before it).
    var buildStagePassed: String?

    // MARK: Codebase (`InterviewEngine+Codebase.swift`)

    /// A Codebase Interview: the phases open on their screen, in order. Empty otherwise.
    var codebaseOpen: [String] = []
    /// The planted bugs whose tests a run has passed: their words are no longer held back.
    var codebaseFound: [String] = []
    /// The work log as the room has told it, a line per id (an edit line grows in place).
    var codebaseWork: [CodebaseWorkLogLine] = []
    /// How many work lines the thinker has been told of.
    var codebaseWorkToldThinker = 0
    /// The prompts' words, by prompt line: what they asked the assistant counts as their own words for the held-back check.
    var codebasePrompts: [Int: String] = [:]
    /// Every phase this format runs has passed.
    var codebaseAllPassed = false
    /// The watch items that have shown, by their signals or a run: only these reach the voice.
    var codebaseShownTraps: Set<String> = []
    /// Help in a Codebase room: each bug's step on the hint ladder, as it stands (`takeLadder`). A bug at the last step has had its words said by the teacher's ladder, so they are no longer held back.
    var codebaseLadder: [String: LadderStanding] = [:]
    /// Help in a Codebase room: how far into the room's session the engine's clock started, so a work log line's time reads on it.
    var codebaseOffset: TimeInterval = 0

    // MARK: Walkthrough (`InterviewEngine+Walkthrough.swift`)

    /// A walkthrough lesson as it runs; nil in every other session, Socratic lessons included.
    var walk: WalkState?
    /// A Socratic lesson's or help's lost switch, silence hold, standing requests and backstop (`InterviewEngine+Lost.swift`).
    var lost = LostState()

    // MARK: Help (`InterviewEngine+Help.swift`)

    /// The solution has been shown, at the join or since: help holds nothing back from then on.
    var solutionIsShown = false
    /// Told each hint level the teacher gives (`setHintObserver`).
    var hintObserver: (@Sendable (Int) -> Void)?
    /// When the attempt's last run was, in session seconds (before the join, so at most 0); nil without one.
    var seedRunAt: TimeInterval?

    // MARK: - Init

    /// Loads and renders the talker and thinker prompts; throws if they're missing from the bundle.
    /// `starterCode` is what the editor opens with (`LocalCodeRunner.starterCode` for the
    /// dossier and language), which Core can't generate itself. It has no default: the candidate's
    /// own lines are the code less this, so a session that left it out would count the starter's
    /// notes and names as theirs. An editor that opens empty passes "".
    public init(
        config: InterviewConfig, dependencies: EngineDependencies, settings: EngineSettings = EngineSettings(),
        starterCode: String
    ) throws {
        // With no recorder nothing is recorded, so the sheet lists no try and no run of theirs.
        var config = config
        if dependencies.runRecorder == nil { config.recordsRuns = nil }
        self.config = config
        self.language = config.language
        self.starterCode = starterCode
        self.deps = dependencies
        var settings = settings
        if config.dossier.isDesign {
            // They think aloud while they draw the first picture; the deep dive is a conversation.
            settings.turnPolicy.thinkingAloudPhases = [.coding]
            settings.directQuestions.thinkingAloudPhases = [.coding]
            settings.lines.codingNudge = "Talk me through what you're drawing."
            settings.lines.testingNudge = "What are you weighing up?"
            // An interview's reply ends on its question: cut at the cap, a design interview on the voice's model lost the question
            // in 20 of 53 replies and the candidate had nothing to answer (13 Dec).
            if config.purpose == .interview { settings.outputFilter.keepsClosingQuestion = true }
        }
        if config.dossier.format == .story {
            // They write their story in its fields while help is on: a quiet stretch there is writing, not being stuck.
            settings.lines.codingNudge = "How is the story coming along?"
        }
        if Self.holdsHands(config) { settings.thinkerSchedule.codebaseInterview() }
        let outline = Self.walkOutline(config)
        let asks = outline != nil && !config.teachesAlone
        if outline != nil { asks ? settings.adaptForSteps() : settings.adaptForWalkthrough() } else if config.purpose == .learn { settings.adaptForSocratic() }
        // Without a mouth no sound reaches the ears: the echo rules and the speakers' caution are off from the start.
        if dependencies.speechOutput == nil { settings.outputRoute = .headphones }
        self.settings = settings
        self.talkerPrompt = try TalkerPrompt(config: config)
        self.thinkerSession = try ThinkerSession(config: config)
        self.thinkerCadence = ThinkerCadence(schedule: settings.thinkerSchedule)
        // The teacher names the technique once the learner has found it (or asks for the
        // answer), so nothing is locked; the rest of the filter (praise, narration, length) stays.
        var filterSettings = settings.outputFilter
        filterSettings.ownName = config.interviewerName
        // A Build round's prompts say plainly that they're an AI when sincerely asked.
        filterSettings.honestAboutAI = config.dossier.isBuildRound || config.dossier.isCodebaseRound
        filterSettings.holdsDesignVerdict = (config.dossier.isBuildRound || config.dossier.isCodebaseRound) && !config.isLearning
        filterSettings.holdsHands = Self.holdsHands(config)
        filterSettings.dropsEchoes = config.dossier.isCodebaseRound
        let solutionShown = config.help?.solutionShown ?? false
        self.solutionIsShown = solutionShown
        self.outputFilter = Self.outputFilter(config: config, solutionShown: solutionShown, settings: filterSettings)
        self.plan = config.timePlan
        var limits = settings.timeLimits.scaled(toMinutes: config.durationMinutes)
        // A Codebase round closes on the dossier's wrap-up minutes, not on the coding rounds' reference.
        if config.dossier.isCodebaseRound { limits.forceFollowUpsAt = (config.timePlan.followUps + config.timePlan.wrapUp) * 60 }
        self.timeLimits = limits
        self.phaseGuards = PhaseGuards(
            settings: settings.phaseGuards, names: [config.interviewerName] + (config.candidateName.map { [$0] } ?? []))
        self.hintLevels = config.dossier.hints.map(\.level).max() ?? 0
        // Help's one hint ladder starts from the hints the learner already opened.
        self.hintLevelGiven = min(config.help?.hintLevel ?? 0, config.dossier.hints.map(\.level).max() ?? 0)
        self.buildStage = config.openingBuildStage
        self.codebaseOpen = config.dossier.codebaseRound?.phases.first.map { [$0.id] } ?? []
        (snapshots, snapshotContinuation) = AsyncStream.makeStream(of: EngineSnapshot.self, bufferingPolicy: .bufferingNewest(1))
        self.walk = outline.map { WalkState(outline: $0, asks: asks) }
    }

    // MARK: - Public API

    /// Starts the clock, the ears and the mouth, and has the interviewer open the interview.
    public func start() async {
        guard !started else { return }
        started = true
        startClock = now
        lastTickClock = startClock
        log(.started(problemID: config.dossier.id, language: config.language, durationMinutes: config.durationMinutes,
                     mode: config.mode, strictness: config.strictness, talkerModel: settings.talkerModel,
                     thinkerModel: settings.thinkerModel))
        if config.mode == .voice { log(.outputRoute(route: settings.outputRoute)) }
        setPhase(.intro, reason: "start")
        let joinRun = config.isHelp ? joinAttempt() : nil

        if let output = deps.speechOutput {
            let events = output.events
            outputTask = Task { [weak self] in
                for await event in events {
                    guard let self else { return }
                    await self.handlePlayback(event)
                }
            }
            let phrases = Self.stockPhrases(config: config, settings: settings)
            Task { await output.prepare(phrases: phrases) }
        }
        if let input = deps.speechInput {
            let (commands, continuation) = AsyncStream.makeStream(of: InputCommand.self)
            inputCommands = continuation
            inputCommandTask = Task {
                for await command in commands {
                    switch command {
                    case .commitTurn: await input.commitTurn()
                    case .interviewerSpeaking(let speaking): await input.setInterviewerSpeaking(speaking)
                    case .vocabulary(let terms): await input.setVocabulary(terms)
                    }
                }
            }
            let events = input.events
            inputTask = Task { [weak self] in
                for await event in events {
                    guard let self else { return }
                    await self.handleInput(event)
                }
            }
            vocabularySent = speechVocabulary()
            sendInput(.vocabulary(vocabularySent))
        }
        startTicking()

        roomPending = deps.speechOutput != nil && deps.speechInput?.measuresRoom == true
        if !config.isHelp { conversation.add("[the candidate joins the call]") }
        if let joinRun {
            // Their failing run is recorded first, so the first line can put their own code up, held up to the
            // recording's 1.5 seconds as a code run's news is.
            publish()
            Task { [weak self] in
                await self?.recordYours(after: joinRun.result, code: joinRun.code, language: joinRun.result.language, at: 0)
                await self?.openJoin()
            }
        } else {
            startRun(trigger: .intro, directives: [introDirective])
        }
        publish()

        if let input = deps.speechInput {
            do {
                try await input.start()
                if roomPending {
                    let until = now + settings.roomWaitLimit
                    roomWaitUntil = until
                    scheduleWake(at: until)
                }
            } catch {
                notice(.speechProblem, "The microphone didn't start: \(error.localizedDescription). You can type instead.")
                roomSettled()
            }
        }
    }

    /// The intro hasn't been heard yet. A candidate who speaks before it arrives cancels the
    /// intro request, so the reply that replaces it must still present the problem: otherwise
    /// the statement stays hidden all interview (seen 30 Oct). Here, not in `startRun`, so a
    /// speculative request and its commit agree on the directives.
    ///
    /// The opening counts as done only once some of it was heard (or shown, with no voice). One dropped
    /// before a word was audible is still owed, and is asked for again when nothing else is going on
    /// (`askForOwedIntro`).
    var introOwed: Bool { phase == .intro && !openingHeard && !config.isHelp }

    /// The opening is owed and nothing is happening: no request, no line, nobody talking, the room
    /// settled. A sound that cancelled the opening request and came to nothing left the room silent with
    /// the statement hidden (26 Nov). One fallback chain: ask the model; if it was already asked with no
    /// new sound of theirs since, say the stock opening (no model call, so no paid loop); and if a line of
    /// the opening ended unheard by itself (`openingUnplayed`), show the problem without it.
    func askForOwedIntro() {
        guard started, !ended, introOwed, !startingRun, pausedAt == nil, talkerFailure == nil, talkerRetry == nil, !roomPending,
              run == nil, utterance == nil, turn == nil, stall == nil
        else { return }
        if openingUnplayed {
            openingUnplayed = false
            logGuard("a line of the opening ended unheard with nobody talking over it; the problem is shown without it")
            finishIntro()
            publish()
            return
        }
        if introAskedAtSound == candidateSounds {
            logGuard("the opening was still owed, asked already: said the stock opening")
            let prepared = conversation.prepare(state: turnState(directives: [introDirective]).render())
            speakStockLine(settings.lines.introFallback, committing: prepared, actions: [.introDone])
            publish()
            return
        }
        logGuard("the opening was still owed with nothing going on: asked for it again")
        startRun(trigger: .intro, directives: [introDirective])
    }

    /// The first line of a help session that waited for the learner's run to be recorded.
    func openJoin() {
        guard started, !ended, run == nil, utterance == nil, transcript.allSatisfy({ $0.speaker != .interviewer }) else { return }
        startRun(trigger: .intro, directives: [introDirective])
        publish()
    }

    /// What opens the interview: greet, say how it goes, present the problem. Help opens on the learner's work.
    var introDirective: Directive {
        config.isHelp ? .helpJoin : walking ? .walkIntro(teacherName: config.interviewerName)
            : stepping ? .stepsIntro(teacherName: config.interviewerName)
            : teaching ? .learnIntro(teacherName: config.interviewerName)
            : .intro(interviewerName: config.interviewerName, minutes: Int(config.durationMinutes.rounded()))
    }

    /// Ends the interview now. Stops speech, cancels model calls and finishes the snapshot stream.
    public func end(reason: EndReason = .userEnded) async {
        guard started, !ended else { return }
        ended = true
        endReason = reason
        endedAt = elapsed
        cancelQuietCheck("the interview ended")
        if let r = run { cancelRun(r, restore: false) }
        if let u = utterance {
            if let output = deps.speechOutput { Task { await output.stop(id: u.id) } }
            finalizeUtterance(heardSpoken: u.heardSpoken, completed: u.feedDone && deps.speechOutput == nil)
        }
        thinkerTask?.cancel()
        thinkerTask = nil
        tickTask?.cancel()
        for task in wakeTasks.values { task.cancel() }
        wakeTasks.removeAll()
        if !code.isEmpty && codeTimeline.last?.code != code { snapshotCode() }
        let from = phase
        phase = .ended
        phaseTimeline.append(PhaseMark(phase: .ended, at: elapsed))
        log(.phaseChanged(from: from, to: .ended, reason: reason.rawValue))
        log(.ended(reason: reason))
        publish()
        snapshotContinuation.finish()
        if let input = deps.speechInput { await input.stop() }
        inputCommands?.finish()
        inputTask?.cancel()
        outputTask?.cancel()
    }

    /// Freezes the clock and silences the interviewer until `resume()`, which goes on from what
    /// this stopped. A turn being spoken stays: its words were for the interviewer, so it may
    /// still finish (`finishPausedTurn`).
    public func pause() {
        guard started, !ended, pausedAt == nil else { return }
        pausedAt = now
        var stopped = PausedWork()
        if let r = run {
            if r.utteranceID == nil, !r.speculative, r.trigger.isOwed { stopped.ask = (r.trigger, r.directives) }
            cancelRun(r, restore: r.utteranceID == nil && !r.speculative)
        }
        if let u = utterance {
            let heard = u.displayPrefix(heardSpoken: u.heardSpoken)
            if heard.isEmpty {
                if let trigger = u.trigger, trigger.isOwed || u.prepared?.extra != nil { stopped.ask = (trigger, u.directives) }
            } else if heard != u.displayText || !u.feedDone {
                stopped.lineCut = true
            }
            if let output = deps.speechOutput { Task { await output.stop(id: u.id) } }
            finalizeUtterance(heardSpoken: u.heardSpoken, completed: false)
        }
        pausedWork = stopped
        log(.paused)
        publish()
    }

    public func resume() {
        // A pause for a failed talker ends only through `retryTalker()` (after a switch, too):
        // resuming without asking again would leave the candidate waiting on a silent room.
        guard let pausedAt, talkerFailure == nil else { return }
        let seconds = now - pausedAt
        pausedTotal += seconds
        self.pausedAt = nil
        log(.resumed)
        goOnAfterPause(frozenAt: pausedAt, for: seconds)
        publish()
    }

    /// Their turn ends, or goes on if they are still talking, and then whatever the pause stopped
    /// is asked for again. With nothing stopped, the room just carries on. A stall follows up by
    /// itself once the thinker has answered (`checkStall`).
    private func goOnAfterPause(frozenAt: TimeInterval, for seconds: TimeInterval) {
        let stopped = pausedWork
        pausedWork = PausedWork()
        if var t = turn {
            t.movePast(pauseAt: frozenAt, lasting: seconds)
            turn = t
            if t.speaking, !stopped.turnSealed { return }
            declareEndOfTurn(t)
        } else {
            // The ears would carry what was said during the pause into the next turn.
            sendInput(.commitTurn)
        }
        guard run == nil, utterance == nil, stall == nil else { return }
        if let ask = stopped.ask {
            startRun(trigger: ask.trigger, directives: ask.directives)
        } else if stopped.lineCut {
            startRun(trigger: .afterPause, events: ["[back after a pause]"], directives: [.finishCutLine])
        } else {
            answerOwedReply()
        }
    }

    /// A typed message from the candidate (text modes). It is a complete turn: the
    /// interviewer answers immediately, cutting its own line short if it was mid-sentence.
    public func candidateTyped(_ text: String) {
        let message = text.trimmed
        guard started, !ended, pausedAt == nil, !message.isEmpty else { return }
        walk?.addingTyped = true
        if let u = utterance, !u.stopRequested { takeOver() }
        if let r = run { cancelRun(r, restore: r.utteranceID == nil && !r.speculative) }
        walk?.addingTyped = false
        lastCandidateSpokeAt = elapsed
        candidateSounds += 1
        appendTranscript(TranscriptEntry(speaker: .candidate, text: message, start: elapsed, end: elapsed))
        noteThinkingTimeRequest(message)
        walk?.pickedPending = nil
        stepAnswerHeard(message)
        startRun(trigger: .typed, extra: message)
        requestThinker(.candidateTurn, delay: settings.thinkerSchedule.turnDebounce)
        publish()
    }

    /// The candidate is writing a reply in the reply box and hasn't sent it (the room reports an edit at most every 5 s).
    /// A message being written is the candidate talking, so it holds off the silence nudges, as speech does, and starts
    /// nothing: the nudge's quiet is counted from the last edit.
    public func draftActivity() {
        guard started, !ended else { return }
        lastDraftedAt = elapsed
    }

    /// The editor contents changed (the UI debounces keystrokes). Line breaks are read as `\n` only: a paste or an
    /// imported file may bring `\r\n`, which would reach the models and the report.
    public func codeChanged(_ edited: String) {
        let newCode = CodebaseReply.normalized(edited)
        guard started, !ended, newCode != code else { return }
        // A walkthrough's solution on screen is the teacher's code: not theirs, not snapshotted, not counted.
        guard !showsSolution else { return }
        code = newCode
        codeLinesWritten = OwnCode.count(in: newCode, starter: starterCode)
        lastTypedAt = elapsed
        workRevision += 1
        dropStaleCutIn(because: "the code changed")
        cancelQuietCheck("the code changed")
        scheduleQuietCheck()
        if let ran = yoursCode, ran != newCode { forgetYours(because: "their code changed since the run") }
        if let last = codeTimeline.last {
            if elapsed - last.at >= 10 { snapshotCode() }
        } else {
            snapshotCode()
        }
        scheduleWake(atElapsed: thinkerCadence.codeChanged(at: elapsed))
        updateVocabulary()
        publish()
    }

    /// The candidate switched the editor to another language. `code` is that language's draft
    /// (its starter the first time), `starterCode` its starter, and `leaving` the code the old
    /// language was left with, if the change feed may not have delivered it yet.
    ///
    /// The departing draft is snapshotted, the new language's code replaces the mirror (so code
    /// written counts in the current language only), and the models get one event line. The
    /// cached system prompts are not re-rendered: the live state and the thinker's update name
    /// the language now in use (docs/mac/modules/core.md § Changing language).
    public func languageChanged(to newLanguage: CodeLanguage, code edited: String, starterCode: String, leaving: String? = nil) {
        guard started, !ended, newLanguage != language else { return }
        if showsSolution { return solutionLanguageChanged(to: newLanguage, starterCode: starterCode) }
        let newCode = CodebaseReply.normalized(edited)
        if let left = leaving.map(CodebaseReply.normalized), left != code {
            code = left
            lastTypedAt = elapsed
        }
        if !code.isEmpty && codeTimeline.last.map({ $0.code != code || $0.language != snapshotLanguage }) ?? true {
            snapshotCode()
        }
        let change = LanguageSwitch(at: elapsed, from: language, to: newLanguage)
        language = newLanguage
        languageSwitches.append(change)
        self.starterCode = starterCode
        code = newCode
        codeLinesWritten = OwnCode.count(in: newCode, starter: starterCode)
        lastTypedAt = elapsed
        workRevision += 1
        dropStaleCutIn(because: "the language changed")
        cancelQuietCheck("the language changed")
        scheduleQuietCheck()
        if yoursCode != nil { forgetYours(because: "they changed language since the run") }
        log(.languageChanged(from: change.from, to: change.to))
        if !code.isEmpty { snapshotCode() }
        addEvent(change.eventLine)
        scheduleWake(atElapsed: thinkerCadence.codeChanged(at: elapsed))
        updateVocabulary()
        publish()
    }

    /// Runs the candidate's code against the dossier tests and tells the models about it.
    ///
    /// Their run always has the runner first: a quiet check in flight is cancelled, and none
    /// starts until the models have been told of this one. Returns once the result is on the screen.
    @discardableResult
    public func runTests() async -> RunResult? {
        guard started, !ended else { return nil }
        // The solution on screen is the teacher's: a run of it would be recorded as theirs. The room keeps Run off.
        if showsSolution {
            logGuard("refused a run: the solution on screen is the teacher's code")
            return nil
        }
        guard let runner = deps.codeRunner else {
            notice(.runner, "No code runner is available.")
            return nil
        }
        cancelQuietCheck("their own run started")
        if teaching { supersedeRunReaction() }
        // Counted till the models are told of it, so no quiet check starts beside it.
        ownRunsInFlight += 1
        let runCode = code
        let runLanguage = language
        let runStage = buildStage
        let at = elapsed
        if codeTimeline.last?.code != runCode { snapshotCode() }
        let runDossier = runDossier(through: runStage)
        let result = await Self.execute(
            runner: runner, code: runCode, language: runLanguage, dossier: runDossier, build: config.dossier.isBuildRound,
            signature: config.dossier.signature)
        guard !ended else {
            ownRunsInFlight -= 1
            return result
        }
        // The screen has the result at once. In a lesson that records, what the models are told of it waits for the learner's
        // run, up to 1.5 s, behind any earlier run's news; the caller does not wait for it.
        shownRun = result
        guard recordsRuns, boardPage != nil else {
            tellRun(result, code: runCode, language: runLanguage, stage: runStage, dossier: runDossier, at: at)
            return result
        }
        publish()
        let earlier = runNews
        runNews = Task { [weak self] in
            await earlier?.value
            await self?.recordThenTell(result, code: runCode, language: runLanguage, stage: runStage, dossier: runDossier, at: at)
        }
        return result
    }

    /// The learner's run is recorded first, holding the code run's news up to 1.5 s, then the models are told of the code run.
    private func recordThenTell(_ result: RunResult, code runCode: String, language runLanguage: CodeLanguage, stage runStage: String?,
                                dossier runDossier: ProblemDossier, at: TimeInterval) async {
        await recordYours(after: result, code: runCode, language: runLanguage, at: at)
        guard !ended else {
            ownRunsInFlight -= 1
            return
        }
        tellRun(result, code: runCode, language: runLanguage, stage: runStage, dossier: runDossier, at: at)
    }

    /// Waits until every code run's news has been told (tests, and a caller that needs the models' view).
    func runNewsTold() async {
        while let news = runNews {
            await news.value
            if runNews == news { runNews = nil }
        }
    }

    /// The models are told of a code run: its record, the event line and the thinker's turn. Ends the run's count in flight.
    private func tellRun(_ result: RunResult, code runCode: String, language runLanguage: CodeLanguage, stage runStage: String?,
                         dossier runDossier: ProblemDossier, at: TimeInterval) {
        ownRunsInFlight -= 1
        latestRun = result
        testRuns.append(TestRunRecord(at: at, code: runCode, result: result))
        if !result.isRunnerFailure {
            lastOwnRunKey = QuietKey(code: runCode, language: runLanguage, stage: runStage)
            lastOwnRunResult = result
        }
        workRevision += 1
        dropStaleCutIn(because: "a test run finished")
        log(.testRun(result: result))
        let stages = BuildSpec.tallyLine(result, in: runDossier).map { " (by stage: \($0))" } ?? ""
        addEvent("[ran the tests: \(Self.shortSummary(result))\(stages)]")
        let stageBefore = buildStage
        openNextBuildStage(after: result)
        awaitReaction(to: result, openedStage: buildStage != stageBefore)
        requestThinker(.testRun, delay: 0)
        // An edit made while it ran still gets its check (its edit asked for one, unless that went).
        if code != runCode && quietDue == nil { scheduleQuietCheck() }
        publish()
    }

    /// The tests a run covers: a Build round's through the stage open now (classic: every main
    /// stage), otherwise the dossier's, hidden ones included.
    func runDossier(through stage: String?) -> ProblemDossier {
        config.dossier.isBuildRound ? config.dossier.forBuildStage(through: stage) : config.dossier
    }

    /// One run on the runner, as the candidate's Run makes it: one result per test it was given,
    /// whatever the runner returned.
    static func execute(
        runner: any CodeRunner, code: String, language: CodeLanguage, dossier: ProblemDossier, build: Bool, signature: Signature
    ) async -> RunResult {
        if build {
            let project = BuildProjectText.project(from: code, language: language, signature: signature)
            return await runner.run(project: project, dossier: dossier, tests: dossier.tests).covering(dossier.tests)
        }
        return await runner.run(code: code, language: language, dossier: dossier, tests: dossier.tests).covering(dossier.tests)
    }

    /// The audio route changed (headphones plugged in or out).
    public func setOutputRoute(_ route: OutputRoute) {
        // Nothing plays without a mouth (typed, or talk and read), so the route is no echo risk and doesn't matter.
        guard deps.speechOutput != nil else { return }
        let changed = route != settings.outputRoute
        settings.outputRoute = route
        if started, changed, config.mode == .voice { log(.outputRoute(route: route)) }
        // A line already playing: the ears' thresholds follow the new route now, not at the next line.
        if changed, deps.speechOutput != nil, heldLine == nil, let u = utterance, !u.stopRequested {
            sendInput(.interviewerSpeaking(echoCanReachEars))
        }
    }

    public func currentSnapshot() -> EngineSnapshot { makeSnapshot() }

    /// Everything the report is written from.
    /// Everything the report is written from. Its time is when the interview ended, however
    /// long after that it is asked for. Its quiet checks are those made so far: the session adds
    /// the final one (`finalQuietCheck`).
    public func reportInput() -> ReportInput {
        let end = endedAt ?? elapsed
        var timeline = codeTimeline
        if !code.isEmpty && timeline.last?.code != code {
            timeline.append(CodeSnapshot(at: end, code: code, language: snapshotLanguage))
        }
        return ReportInput(
            config: config, transcript: transcript, codeTimeline: timeline, testRuns: testRuns, evidence: evidence,
            finalNotebook: notebook, phaseTimeline: phaseTimeline, hintLevelGiven: hintLevelGiven, endReason: endReason,
            elapsed: end, languageSwitches: languageSwitches,
            board: board.flatMap { $0.isEmpty ? nil : BoardPicture($0, at: boardAt) },
            quietChecks: quietChecksCanRun ? quietChecks : nil, lessonNotes: lessonNotesForReport)
    }

    // MARK: - Time

    var now: TimeInterval { deps.clock.now }

    /// Interview seconds: pauses excluded, frozen while paused.
    var elapsed: TimeInterval {
        guard started else { return 0 }
        return (pausedAt ?? now) - startClock - pausedTotal
    }

    /// Interview seconds at an engine-clock time.
    func elapsed(at clockTime: TimeInterval) -> TimeInterval {
        max(0, clockTime - startClock - pausedTotal)
    }

    var remaining: TimeInterval { totalSeconds - elapsed }
    var phaseElapsed: TimeInterval { elapsed - phaseStartedAt }

    func budget(_ phase: Phase) -> TimeInterval { plan.minutes(for: phase) * 60 }

    /// The current phase's budget as the engine applies it (`PhaseGuards.effectiveBudget`).
    var phaseBudget: TimeInterval { phaseGuards.effectiveBudget(phaseFacts()) }

    // MARK: - Phases

    func setPhase(_ target: Phase, reason: String) {
        guard target > phase, !ended else { return }
        let from = phase
        phase = target
        phaseStartedAt = elapsed
        phaseTimeline.append(PhaseMark(phase: target, at: elapsed))
        log(.phaseChanged(from: from, to: target, reason: reason))
        lostScopeMoved()
        if [.coding, .testing, .followUps].contains(target) {
            requestThinker(.phaseChange, delay: settings.thinkerSchedule.turnDebounce)
        }
    }

    /// What the phase guards judge a request by, from facts only.
    ///
    /// - Parameter pendingTurn: a candidate turn not yet in the transcript, counted as if it
    ///   were: a speculative request answers a turn before end of turn adds it, and its "Not
    ///   yet:" line and budget must already reflect what that turn says.
    func phaseFacts(pendingTurn: String? = nil) -> PhaseFacts {
        var p = progress
        if let pendingTurn { noteProgress(pendingTurn, into: &p) }
        return PhaseFacts(
            phase: phase, elapsed: elapsed, total: totalSeconds, phaseStartedAt: phaseStartedAt, plan: plan,
            timeLimits: timeLimits, approachWords: p.approachWords, codeLinesWritten: codeLinesWritten,
            lastRun: latestRun, lastRunIsOfCurrentCode: lastRunRecord?.code == code,
            saidDone: p.doneWithCode == code, testingTurns: p.testingTurns, askedToStop: p.askedToStop, saidGoodbye: p.saidGoodbye,
            timeUp: limits.timeUpAt != nil, untimed: teaching, talkOnly: config.dossier.isTalk, helping: config.isHelp, designing: config.dossier.isDesign, hasDrawn: lastDrewAt != nil,
            walking: stepping, atRecap: walk?.atRecap == true || run.flatMap(\.step).map { walk?.outline.steps[$0].isRecap == true } == true)
    }

    // MARK: - Transcript, events, log

    func appendTranscript(_ entry: TranscriptEntry) {
        transcript.append(entry)
        log(.transcript(entry: entry))
        if entry.speaker == .candidate {
            noteProgress(entry.text)
            // Their words lift a hold: the teacher answers, then the lesson goes on.
            walk?.held = false
            walk?.emptyCarryOns = 0
            lostHeard(entry.text)
        }
    }

    /// What the candidate's words say about their progress (`PhaseFacts`).
    func noteProgress(_ text: String) {
        noteProgress(text, into: &progress)
    }

    func noteProgress(_ text: String, into p: inout CandidateProgress) {
        p.note(text, phase: phase, problemRevealed: problemRevealed, code: code, guards: phaseGuards)
    }

    /// A bracketed event the models should see, also shown in the transcript.
    func addEvent(_ text: String) {
        conversation.add(text)
        appendTranscript(TranscriptEntry(speaker: .event, text: text, start: elapsed, end: elapsed))
    }

    func log(_ kind: SessionEvent.Kind) {
        deps.eventSink?.record(SessionEvent(t: elapsed, clock: now, kind: kind))
    }

    /// A guard acted on a model's output (a refused move, stray tags, a repeat, a stale cut-in).
    /// Logged only: the person in the interview never sees these. `SessionEvent` has no kind for
    /// them yet, so they go in the log as notices whose message starts with "Guard:".
    func logGuard(_ message: String) {
        log(.notice(notice: EngineNotice(at: elapsed, kind: .modelError, message: "Guard: " + message)))
    }

    func notice(_ kind: EngineNotice.Kind, _ message: String) {
        let n = EngineNotice(at: elapsed, kind: kind, message: message)
        notices.append(n)
        if notices.count > 20 { notices.removeFirst(notices.count - 20) }
        log(.notice(notice: n))
        publish()
    }

    func sendInput(_ command: InputCommand) {
        inputCommands?.yield(command)
    }

    func snapshotCode() {
        codeTimeline.append(CodeSnapshot(at: elapsed, code: code, language: snapshotLanguage))
        log(.code(text: code))
    }

    /// What a code snapshot records as its language: nil for the interview's own.
    var snapshotLanguage: CodeLanguage? { language == config.language ? nil : language }

    /// The current language, for the editor and the report; the switches so far.
    public func currentLanguage() -> (language: CodeLanguage, switches: [LanguageSwitch]) { (language, languageSwitches) }

    static func shortSummary(_ r: RunResult) -> String {
        switch r.status {
        case .passed, .failed: "\(r.passedCount)/\(r.cases.count) passed"
        case .compileError: RunWording(r).noun
        case .runtimeError: "runtime error, \(r.passedCount)/\(r.cases.count) passed"
        case .timeout: "timed out, \(r.passedCount)/\(r.cases.count) passed"
        case .memoryLimit: "ran out of memory"
        case .unavailable, .internalError: "the runner failed"
        }
    }

    // MARK: - Snapshot

    var interviewerState: InterviewerState {
        if !started || ended || pausedAt != nil { return .idle }
        if utterance != nil { return .speaking }
        if let r = run, !r.speculative { return .thinking }
        return .listening
    }

    func makeSnapshot() -> EngineSnapshot {
        var snapshot = EngineSnapshot(
            phase: phase, isPaused: pausedAt != nil, elapsed: elapsed, remaining: max(0, remaining),
            phaseRemaining: phaseBudget - phaseElapsed, transcript: transcript, interviewer: interviewerState,
            candidateSpeaking: turn?.speaking ?? false, candidatePartial: turn?.partial ?? "",
            problemRevealed: problemRevealed, latestRun: shownRun, hintLevelGiven: hintLevelGiven,
            latestLatency: latestLatency, notebook: notebook, notices: notices, usage: usage, endReason: endReason,
            lastTalkerRequestAt: lastTalkerRequestAt, inputLevel: inputLevel, talkerFailure: talkerFailure,
            thinkerFailure: thinkerFailure, room: room, droppedFragments: droppedFragments)
        snapshot.heardOfLine = utterance.map { $0.displayPrefix(heardSpoken: $0.heardSpoken) }
        snapshot.boardDrawings = interviewerDrawings
        snapshot.teacherReplies = teacherRepliesHeard
        snapshot.teacherAimed = teacherAimed
        snapshot.buildStage = buildStage
        snapshot.lesson = lessonProgress
        return snapshot
    }

    func publish() {
        snapshotContinuation.yield(makeSnapshot())
    }

    // MARK: - Helpers

    /// Every line worth rendering into the phrase cache before an interview, exactly as
    /// `start()` hands it to `SpeechOutput.prepare`: the stock lines (backchannel, cut-in opener,
    /// holding line, nudges, error and fallback lines, closing), the per-phase neutral lines the
    /// output filter and the phase guards fall back to, and the dossier's clarification answers
    /// and hints, each through the TTS normaliser (cache keys are the spoken text), de-duplicated
    /// in order. Public so a session can render the cache before `start()` without mirroring it.
    public static func stockPhrases(config: InterviewConfig, settings: EngineSettings) -> [String] {
        var phrases = settings.lines.all
        phrases += Phase.allCases.flatMap(OutputFilter.fallbackLines)
        if config.teachesAlone, walkOutline(config) != nil { phrases += StockLines.walkthrough.all + OutputFilter.walkFallbackLines }
        phrases += config.dossier.clarifications.map(\.answer)
        phrases += config.dossier.hints.map(\.text)
        let normalizer = SpokenTextNormalizer()
        var seen = Set<String>()
        return phrases.map(normalizer.normalize).filter { seen.insert($0).inserted }
    }

    func updateVocabulary() {
        guard deps.speechInput != nil, elapsed - lastVocabularyAt >= 15 else { return }
        lastVocabularyAt = elapsed
        let terms = speechVocabulary()
        guard terms != vocabularySent else { return }
        vocabularySent = terms
        sendInput(.vocabulary(terms))
    }

    /// The user's dictionary, the dossier's vocabulary, the general interview terms and the
    /// identifiers in the code (the starter code until the editor reports any), in that order
    /// (`SpeechVocabulary.terms`).
    func speechVocabulary() -> [String] {
        SpeechVocabulary.terms(
            dictionary: config.speechDictionary, dossier: config.dossier.vocabulary,
            identifiers: Self.identifiers(in: code.isEmpty ? starterCode : code, limit: 60))
    }

    private static let keywords: Set<String> = [
        "def", "return", "for", "while", "if", "else", "elif", "and", "or", "not", "in", "is", "None", "True", "False",
        "int", "long", "void", "public", "private", "static", "class", "new", "const", "let", "var", "function",
        "auto", "vector", "string", "bool", "boolean", "std", "include", "using", "namespace", "self", "this",
        "import", "from", "range", "len", "break", "continue", "pass", "null", "undefined", "true", "false", "List",
    ]

    /// Distinct identifiers of three or more characters, in order of first use.
    public static func identifiers(in code: String, limit: Int) -> [String] {
        var seen = Set<String>()
        var out: [String] = []
        var current = ""
        func flush() {
            if current.count >= 3, current.first?.isNumber == false, !keywords.contains(current), seen.insert(current).inserted {
                out.append(current)
            }
            current = ""
        }
        for ch in code {
            if ch.isLetter || ch.isNumber || ch == "_" { current.append(ch) } else { flush() }
            if out.count >= limit { break }
        }
        flush()
        return Array(out.prefix(limit))
    }
}
