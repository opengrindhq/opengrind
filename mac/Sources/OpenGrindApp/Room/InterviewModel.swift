import AppKit
import Foundation
import Observation
import OpenGrindCore
import OpenGrindAudio
import OpenGrindLLM
import OpenGrindSession

/// The interview room's state for one running `InterviewSession`: the session state and engine
/// snapshots as they arrive, the editor, test runs, typed input, mute, the debug drawer, and
/// the report once the interview is over.
///
/// Editor and board events go to the session through one ordered queue: a `run` must reach the
/// engine after the `change` the page flushed just before it, two board pictures must arrive in
/// the order they were taken, and separate `Task`s calling the session actor don't promise an
/// order.
@MainActor @Observable
final class InterviewModel: EditorPanelHost {
    let session: InterviewSession
    /// How long the end of the interview waits to read the editor's code before it keeps the code last heard. Tests, whose one main
    /// thread every suite shares, set a hang catcher instead.
    @ObservationIgnored var codeReadTimeout: Duration = .seconds(2) { didSet { readCodeOnEnd() } }
    let setup: InterviewSetup
    let isDemo: Bool
    let editor: EditorController
    /// The whiteboard, one per interview (docs/mac/modules/board.md).
    let board: BoardController
    /// Which of code and board is shown, or has focus in a split.
    let panel = EditorPanelState()
    /// Where the interviewer's voice plays, for the speakers hint.
    let route = OutputRouteWatcher()

    private(set) var state: SessionState
    private(set) var snapshot = EngineSnapshot()
    /// A run is requested or going: set the moment a request is accepted, before it has
    /// travelled through the queue, so a second ⌘↩ or a double click can't queue another.
    private(set) var isRunningCode = false
    /// Run requests received (editor ⌘↩, the button, the menu), including ones ignored because a
    /// run was already going. The demo's shortcut check uses it to spot a double-fired ⌘↩.
    private(set) var runRequests = 0
    /// Runs actually handed to the session.
    private(set) var runsStarted = 0
    private(set) var cursor: (line: Int, column: Int)?
    /// The editor's language and each language's draft (InterviewModel+Language.swift).
    var drafts: EditorDrafts
    var isSwitchingLanguage = false
    /// The reply box. Each edit is reported as activity (`draftChanged`).
    var draft = "" { didSet { if draft != oldValue { draftChanged() } } }
    var showCaptions: Bool
    var showDebugDrawer: Bool
    /// A lesson's speed (`LessonSpeed`), from the room's control: 1× is the tuned lesson pace.
    private(set) var lessonSpeed: Double
    /// Keeps the lesson speed for the next lesson; set by the app.
    @ObservationIgnored var rememberLessonSpeed: ((Double) -> Void)?
    /// A "Line N" in the results was clicked and its line is marked: the next run or edit takes the mark away.
    @ObservationIgnored var marksErrorLine = false
    var isConfirmingEnd = false
    /// Back is taking the room away: its end shows no report screen on the way out.
    var isLeaving = false
    private(set) var dismissedNotices: Set<UUID> = []
    private(set) var costSummary = CostSummary.empty
    private(set) var latencySummary = LatencySummary.empty
    /// When each phase began, in interview seconds, as the room saw it: the transcript's
    /// phase dividers. The engine's own phase marks only reach the report.
    private(set) var phaseStarts: [(phase: Phase, at: TimeInterval)] = []
    /// The finished session read back from disk, for the report view.
    private(set) var savedSession: SavedSession?
    /// The report screen's document for `savedSession`, built once off the main thread when it is read back: it reads the
    /// session log and may compare a project's files, too much to redo on every redraw.
    private(set) var savedDocument: ReportDocument?
    /// Why the report couldn't be read back from disk; the in-memory result is shown instead.
    private(set) var reportLoadProblem: String?
    private(set) var reportRetryProblem: String?
    private(set) var isRetryingReport = false
    /// Writes the report or summary again from what was saved, with today's settings (`AppModel.writeReport(sessionID:)`).
    @ObservationIgnored var writeReportAgain: ((String) async throws -> Void)?
    /// The report was last written from the saved session, not this session's memory: what was saved is the latest word.
    private(set) var reportWrittenAgain = false
    /// Retry, Switch model and the models in use after a model failure (InterviewModel+Failures.swift).
    var failures: RoomFailureState
    /// Settings → Interview's "Report after each interview", as it was when the room opened.
    let reportPolicy: ReportPolicy
    /// The end screen's report choice (InterviewModel+ReportChoice.swift).
    var reportChoice = ReportChoice.undecided
    /// Demo only (the snapshot tour): push-to-talk and the debug drawer's Hearing tab as a voice
    /// interview would show them (InterviewModel+Hearing.swift).
    var previewTalk: (key: TalkKey, held: Bool)?
    var previewHearing: (room: RoomMeasurement?, dropped: [DroppedFragment])?
    /// Talk key presses and releases, in order, to the session.
    @ObservationIgnored var talkQueue: AsyncStream<Bool>.Continuation?
    /// What Flag offers on this question, set when the room opens. Nil hides it.
    @ObservationIgnored var flagOffer: QuestionFlagSubject?
    /// The question's Overview (`CatalogEntry.overview`), set when the room opens. Nil shows none.
    @ObservationIgnored var overview: String?
    /// When the room opened: a hidden question's earlier flags don't count (`flagSubject`).
    @ObservationIgnored let openedAt = Date()
    /// What holds the session still: a sheet over the room (the interview waits and the talk key means nothing), or the
    /// learner's own Pause in a walkthrough. Closing a sheet doesn't end the learner's pause; only Go on does.
    private var roomCovers: Set<RoomCover> = []
    var isRoomCovered: Bool { !roomCovers.subtracting([.pause]).isEmpty }
    /// The learner pressed Pause and hasn't pressed Go on.
    var isPausedByLearner: Bool { roomCovers.contains(.pause) }

    /// Reads the editor's current text. The editor page by default; tests replace it.
    @ObservationIgnored var codeSource: () async -> String?
    @ObservationIgnored private let store: SessionStore
    @ObservationIgnored private var tasks: [Task<Void, Never>] = []
    @ObservationIgnored let editorQueue: AsyncStream<QueueItem>.Continuation
    @ObservationIgnored private var closed = false
    /// The id of the last interviewer drawing put on the board (`EngineSnapshot.boardDrawings`).
    @ObservationIgnored private var drawingsApplied = 0
    @ObservationIgnored private var repliesTold = 0
    /// When the editor last reported an edit, and its text then: whether the candidate is typing
    /// when the interviewer draws (`BoardSwitchPolicy`).
    @ObservationIgnored var lastEditAt: Date?
    /// When the reply box's last edit was told to the session (`draftChanged`).
    @ObservationIgnored private var draftToldAt: Date?
    /// How many reply-box edits were told to the session; tests read it.
    @ObservationIgnored private(set) var draftEditsTold = 0
    @ObservationIgnored var lastEditedCode: String?
    /// A Build round's project: the files, their tabs and the one on screen. Nil in every other session.
    var buildFiles: BuildFiles?
    /// A walkthrough's code step: the language the solution is shown in, read only, while it is on screen. The editor's text is
    /// then the teacher's, not theirs (InterviewModel+Walkthrough.swift).
    var solutionShown: CodeLanguage?
    /// The solution (or reference project) has been put on screen at least once, so Your turn has the editor to give back.
    @ObservationIgnored var solutionPut = false
    /// What they had typed when the solution first went up: their code per language, or a Build lesson's project. Given back
    /// at Your turn; it counts as work for Back meanwhile.
    @ObservationIgnored var keptCode: [CodeLanguage: String] = [:]
    @ObservationIgnored var keptProject: BuildFiles?
    /// The lesson was handed over (Your turn): the starter code is back and Run is on.
    var handedOver = false
    /// The editor work of the code step and Your turn, one after another, so a hand-over can't land under a solution still
    /// being put on screen.
    @ObservationIgnored var solutionWork: Task<Void, Never>?
    /// The board shown at the candidate's next pause, while a drawing waits for it.
    @ObservationIgnored var boardSwitchWait: Task<Void, Never>?
    /// The time, for the board's switch; tests replace it.
    @ObservationIgnored var now: () -> Date = { Date() }
    /// Help: the attempt this room joined (`HelpedAttempt`), and what the room took over from it: its editor,
    /// drafts, Build project, problem panel and drawing are this room's while help is on, and it waits under the room. Nil in
    /// every other session.
    let joined: (any HelpedAttempt)?
    let helpHandover: HelpHandover?
    /// Help's ways out, set by the app: Turn off help (and Back), and Finish, which ends the practice.
    @ObservationIgnored var helpActions: HelpRoomActions?
    /// The editor has gone back to the practice room: nothing here touches it again.
    @ObservationIgnored private(set) var editorHandedBack = false

    /// What travels through the ordered editor queue.
    enum QueueItem {
        case change(String)
        case run(String)
        case language(CodeLanguage, code: String, leaving: String?)
        case board(BoardSnapshot, scene: String)
        case boardActivity
        case draftActivity
        case paused(Bool)
        case goOn
        case lessonSpeed(Double)
        case pickStep(Int)
        case showSolution(CodeLanguage)
        case yourTurn
        case send(String)
    }

    /// - Parameter initialState: `session.state` read just after `start()`, so the room opens with
    ///   the problem presentation and starter code already known.
    init(
        session: InterviewSession, initialState: SessionState, settings: OpenGrindSettings, isDemo: Bool,
        store: SessionStore, joining help: (attempt: any HelpedAttempt, handover: HelpHandover)? = nil
    ) {
        self.session = session
        joined = help?.attempt
        helpHandover = help?.handover
        let handover = help?.handover
        setup = session.setup
        self.isDemo = isDemo
        self.store = store
        showCaptions = settings.showCaptions
        showDebugDrawer = settings.debug.showDrawer
        lessonSpeed = LessonSpeed.nearest(settings.lessonSpeed)
        // The models the session runs with, which on the plan are the plan's (`runsOnPlan`), not Settings' own.
        failures = RoomFailureState(models: session.settings.models)
        // Learn's summary follows the same setting as the report (amended).
        reportPolicy = settings.reportAfterInterview
        state = initialState
        // Learn starts at the board, where the teacher explains; ⌘1 or the tab goes to the code. Help starts where the person was.
        if session.setup.isLearn { panel.shown = help == nil ? .board : handover?.pane ?? .code }
        // System design has only the board, which is why it opens there.
        if session.setup.problem.isDesign {
            panel.shown = .board
            panel.boardOnly = true
        }
        let drafts = handover?.drafts ?? EditorDrafts(
            language: session.setup.language, starters: EditorDrafts.starters(for: session.setup.problem, indentSize: settings.editor.clampedIndentSize))
        self.drafts = drafts
        if initialState.talkKey != nil {
            let (presses, continuation) = AsyncStream.makeStream(of: Bool.self)
            talkQueue = continuation
            tasks.append(Task { [session] in
                for await held in presses { await session.setTalkHeld(held) }
            })
        }
        // Help takes the attempt's editor whole (its web view, with the undo history and the cursor), not a copy of its text.
        // A Build round's project text is the session's own; any other room opens on the language's starter, indented as Settings
        // say, with the caret where the code goes.
        let editor = handover?.editor ?? EditorController(configuration: EditorConfiguration(
            code: session.setup.problem.isBuildRound ? initialState.problem.starterCode : drafts.starter(for: session.setup.language),
            language: session.setup.language, settings: settings.editor,
            appIsDark: NSApplication.shared.effectiveAppearance.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua,
            caret: session.setup.problem.isBuildRound ? nil : .start))
        self.editor = editor
        if let code = handover?.code { lastEditedCode = code }
        codeSource = { [weak editor] in await editor?.currentCode() }
        let appIsDark = NSApplication.shared.effectiveAppearance.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua
        // The demo opens on a sample drawing, so the tour has something to photograph; it is the
        // baseline, so it sends no picture (and the demo's models are scripted anyway).
        board = BoardController(configuration: BoardConfiguration(
            scene: handover?.boardScene ?? (isDemo && !session.setup.problem.isDesign && help == nil ? DemoBoard.scene : nil), appIsDark: appIsDark, bottomInset: PanelArrangement.dockInset,
            hint: session.setup.problem.isDesign ? .designRoom(with: session.setup.interviewerName, learn: session.setup.isLearn)
                : session.setup.problem.isBuildRound ? .buildRoom(with: session.setup.interviewerName, learn: session.setup.isLearn)
                : session.setup.isLearn ? .learn(mentor: session.setup.interviewerName)
                : .interview(interviewer: session.setup.interviewerName)))

        let (events, continuation) = AsyncStream.makeStream(of: QueueItem.self)
        editorQueue = continuation
        editor.onEvent = { [weak self] event in self?.handleEditorEvent(event) }
        board.onEvent = { [weak self] event in self?.handleBoardEvent(event) }
        startObserving(editorEvents: events)
        // However the interview ends (End, quit, time up, the interviewer's close), the session
        // reads the code on screen: the page's change feed can be 2 s behind it.
        readCodeOnEnd()
        if let files = handover?.buildFiles {
            // Help on a Build attempt: its project as it is, already open in the editor it handed across.
            buildFiles = files
            codeSource = { [weak self] in await self?.buildProjectOnScreen() }
        } else if session.setup.problem.isBuildRound {
            openBuildProject(starter: initialState.problem.starterCode)
        }
        if case .story(let story) = handover?.talk {
            // A story's fields are its work: each change goes to the session as an edit does, and the end reads them.
            story.fed = { [weak self] text in self?.editorQueue.yield(.change(text)) }
            codeSource = { [weak story] in await MainActor.run { story?.text } }
        }
        openBoardEngine()
        // A spoken interview's code is the person's to type from the start; a typed one keeps the keyboard in the reply box, and a
        // lesson starts at the board.
        if help == nil, panel.shown == .code, !usesTypedInput { editor.focusWhenReady() }
        // The drawing help came with is the models' to see from the start, as a board change would be.
        if let picture = handover?.boardPicture, let scene = handover?.boardScene { editorQueue.yield(.board(picture, scene: scene)) }
    }

    // MARK: - The new board

    /// A session with board data opens the page's board engine once the page is ready, and hands its first report to the
    /// session. Without board data nothing is called and the board is today's. The open starts the page: with board data the
    /// interviewer draws, and each drawing is tried on the page first with a quarter of a second to answer after its word, which a
    /// page still loading misses, so the first drawing went as read, its refused cues never repaired. A room with no board data
    /// starts it only when shown.
    private func openBoardEngine() {
        guard let data = setup.board else { return }
        let room = CueRights.room(purpose: setup.purpose)
        let session = session
        // The trace and args calls of live try go through the same chain of calls as the cues, in order.
        session.setBoardPage { [weak board] op in await board?.engineCall(op) }
        tasks.append(Task { [weak self] in
            guard let self else { return }
            let response = await self.board.openEngine(room: room, board: data)
            // The room closed before the page was ready: the open was let go, not refused.
            guard !self.closed else { return }
            // A failed or refused open: every cue after it is refused by the page (or its call fails) and told as such.
            if let reason = await BoardPageAnswer.opened(response, feedback: session) {
                Log.error("Board: the new board did not open (\(reason)); its cues will be refused", Log.interview)
            }
        })
    }

    /// A tag of cues reached its word: the page performs it, each cue it refuses is told the way a refused drawing is, and its
    /// report goes to the session (`BoardPageAnswer`, shared with the simulator). The drawing's id is the seq the report counts
    /// through.
    private func applyCues(_ drawing: InterviewerDrawing, tag: CueTag) {
        let session = session
        let heading = noteHeading
        tasks.append(Task { [weak self] in
            guard let self else { return }
            let response = await self.board.engineCall(.cue(seq: drawing.id, tag: tag, heading: heading))
            switch await BoardPageAnswer.applied(response, seq: drawing.id, tag: tag, feedback: session) {
            case .whole(let reason):
                Log.notice("Board: the cues \(tag.text) were not drawn (\(reason))", Log.interview)
            case .performed(let refused):
                for r in refused { Log.notice("Board: the cue \(r.cue) was refused (\(r.reason))", Log.interview) }
            }
        })
    }

    // MARK: - Derived state

    /// The heading a note goes under in a lesson's notes column (`formats/figure.json` engine.column): the step being heard in a
    /// walkthrough, else the stage the room's track shows. Nil outside Learn.
    var noteHeading: String? {
        guard isLearn else { return nil }
        return BoardRequest.noteHeading(lesson: snapshot.lesson, stage: setup.problem.learnStage(snapshot.phase))
    }

    /// A system design session: the board is the work, and there is no code to run.
    var isDesign: Bool { setup.problem.isDesign }
    /// Help on a card or a story: talk only, with the card or the story's fields where the editor is.
    var talk: TalkPlace? { helpHandover?.talk }
    /// Help on a card: the card is the whole problem, so the room has no problem panel beside it.
    var isCardHelp: Bool {
        if case .card = talk { return true }
        return false
    }
    var format: SessionFormat { setup.problem.format }
    /// The kind of system design round, for its stage names.
    var designRound: DesignRound { setup.problem.designRound }

    var isLive: Bool {
        if case .running = state.status { return true }
        return false
    }

    var isFinishing: Bool {
        if case .finishing = state.status { return true }
        return false
    }

    var result: SessionResult? {
        if case .finished(let result) = state.status { return result }
        return nil
    }

    var sessionDirectoryID: String? { state.directory?.lastPathComponent ?? result?.directory?.id }

    /// Demo and tours only: draw the room as another mode would look. The session's own mode never
    /// changes, so nothing opens the microphone or plays audio. Only those scripts set it.
    var previewMode: IOMode?
    var presentedMode: IOMode { previewMode ?? setup.mode }

    var usesTypedInput: Bool { !presentedMode.hearsSpeech }
    var usesMicrophone: Bool { presentedMode.hearsSpeech }
    var interviewerSpeaks: Bool { presentedMode.speaksAloud }
    /// Voice mode on speakers: the mic can hear the interviewer.
    /// Nothing plays when the replies are read, so there is nothing for the microphone to hear (talk and read).
    var showsSpeakersHint: Bool { !isDemo && isLive && usesMicrophone && interviewerSpeaks && route.route != .headphones }

    var clockTone: ClockTone { isLearn ? .normal : ClockTone(remaining: snapshot.remaining) }

    /// A Learn session: the same room without the interview's pressure.
    var isLearn: Bool { setup.isLearn }

    /// The room's time: time left in an interview; in Learn the time spent, shown only when
    /// the learner turns the timer on (`showsLearnTimer`), never coloured.
    var clockText: String? {
        guard isLearn else { return Format.clock(snapshot.remaining) }
        return showsLearnTimer ? Format.clock(snapshot.elapsed) : nil
    }

    /// Where the room's remembered choices live; a test's room gets a suite of its own.
    @ObservationIgnored var defaults = UserDefaults.standard

    /// Learn's optional timer, off by default and remembered.
    var showsLearnTimer: Bool {
        get { access(keyPath: \.showsLearnTimer); return defaults.bool(forKey: RoomDefaults.learnTimerKey) }
        set {
            withMutation(keyPath: \.showsLearnTimer) { defaults.set(newValue, forKey: RoomDefaults.learnTimerKey) }
        }
    }

    /// The dock meter: the microphone's level as the engine last reported it (0…1, at most
    /// 20 times a second), 0 when muted or when the microphone isn't the input.
    var microphoneLevel: Double {
        guard usesMicrophone, !state.isMicrophoneMuted else { return 0 }
        return Double(min(1, max(0, snapshot.inputLevel)))
    }

    /// The interviewer's voice level as it plays, for the orb. Read by the orb's own render
    /// thread every frame; never observed, so it costs SwiftUI nothing.
    var voiceLevel: VoiceLevelMeter? { session.voiceLevel }

    /// The time plan the engine runs on, scaled to this interview's length.
    var timePlan: TimePlan { setup.engineConfig.timePlan }

    /// "6 of 15": whole minutes spent in the current phase, and its planned minutes.
    var phaseProgress: (spent: Int, planned: Int)? {
        let planned = timePlan.minutes(for: snapshot.phase)
        guard planned > 0 else { return nil }
        let spent = max(0, planned * 60 - snapshot.phaseRemaining) / 60
        return (Int(spent.rounded(.down)), Int(planned.rounded()))
    }

    /// Talk and read: the replies are only text, so the caption is how they arrive. It stays until the person answers, and the
    /// captions switch doesn't hide it.
    var readsReplies: Bool { presentedMode == .voiceInTextOut }
    var captionsShown: Bool { showCaptions || readsReplies }

    var caption: TranscriptEntry? {
        guard captionsShown else { return nil }
        return Captions.current(
            transcript: snapshot.transcript, interviewer: snapshot.interviewer, elapsed: snapshot.elapsed, lingers: !readsReplies)
    }

    /// Lines for the transcript: spoken lines with text, and test-run events.
    var transcript: [TranscriptEntry] {
        Captions.transcript(snapshot.transcript, caption: caption)
    }

    /// The transcript with a divider wherever a phase began.
    var transcriptItems: [TranscriptItem] {
        // Learn's first stage covers intro and clarifying: no divider between them.
        TranscriptItem.merge(lines: transcript, phaseStarts: isLearn ? phaseStarts.filter { $0.phase != .clarify } : phaseStarts)
    }

    /// The newest engine notice not yet dismissed (a failed model call, a microphone problem).
    var notice: EngineNotice? {
        snapshot.notices.last { !dismissedNotices.contains($0.id) }
    }

    var runSummary: RunSummary? { snapshot.latestRun.map { RunSummary($0, signature: setup.problem.signature) } }

    /// What the report screen shows: what was saved, or (when nothing could be saved or read
    /// back) the result the session kept in memory.
    var reportDocument: ReportDocument? {
        if let savedDocument { return savedDocument }
        guard let result, reportLoadProblem != nil else { return nil }
        return ReportDocument(result: result, setup: setup, phaseMarks: phaseStarts.map { PhaseMark(phase: $0.phase, at: $0.at) })
    }

    // MARK: - Observing

    private func startObserving(editorEvents: AsyncStream<QueueItem>) {
        let states = session.stateUpdates()
        let snapshots = session.snapshotUpdates()
        tasks.append(Task { [weak self] in
            for await state in states { self?.received(state) }
        })
        tasks.append(Task { [weak self] in
            for await snapshot in snapshots { self?.received(snapshot) }
        })
        tasks.append(Task { [weak self] in
            for await item in editorEvents { await self?.process(item) }
        })
        // The debug drawer's cost and latency come from the session (they include cache
        // priming, which the engine's snapshot doesn't); polled while the drawer is open.
        tasks.append(Task { [weak self] in
            while !Task.isCancelled {
                try? await Task.sleep(for: .seconds(1))
                guard let self, self.showDebugDrawer else { continue }
                await self.refreshSummaries()
            }
        })
    }

    private func received(_ newSnapshot: EngineSnapshot) {
        let phase = newSnapshot.phase
        if phase > .notStarted, phase < .ended, phaseStarts.last?.phase != phase {
            phaseStarts.append((phase, newSnapshot.elapsed))
        }
        snapshot = newSnapshot
        if let lesson = newSnapshot.lesson { follow(lesson) }
        applyDrawings(newSnapshot.boardDrawings)
        applyReplies(newSnapshot)
    }

    /// The teacher's replies heard so far: each new one is told to the page after the cues published before it, and the page
    /// takes off the marks no cue has touched for a while (`formats/figure.json` marks.ageing); its report goes to the session.
    private func applyReplies(_ snapshot: EngineSnapshot) {
        let heard = snapshot.teacherReplies
        guard setup.board != nil, heard > repliesTold else { return }
        let aimed = snapshot.aimed(after: repliesTold)
        repliesTold = heard
        let session = session
        tasks.append(Task { [weak self] in
            guard let self else { return }
            // Heard, drawn or not: told to the page in order once it starts, and no reason to start it.
            let response = await self.board.engineCall(.reply(heard, aimed: aimed), startsPage: false)
            await BoardPageAnswer.replied(response, feedback: session)
        })
    }

    /// Puts the interviewer's new drawings on the board, each once, as their sentences start
    /// (the engine publishes them then). A board not on screen gets a dot on its tab and a line
    /// under the caption, and is shown now or at the candidate's next pause.
    func applyDrawings(_ drawings: [InterviewerDrawing]) {
        let fresh = drawings.filter { $0.id > drawingsApplied }
        guard let last = fresh.last else { return }
        drawingsApplied = last.id
        for drawing in fresh {
            switch drawing.drawing {
            case .cues(let tag): applyCues(drawing, tag: tag)
            case .code(let lines): pointAtCode(lines)
            }
        }
        // The laser leaves nothing that lasts past the line, so it is no news for a board that isn't on screen; nor is a lesson's note, which
        // goes to the notes column to be read when the learner looks.
        if fresh.contains(where: { Self.isNews($0.drawing, notesColumn: isLearn) }) {
            panel.interviewerDrew()
            considerShowingBoard()
        }
    }

    /// Whether a tag of cues puts something on the board that the candidate should look at: any cue but the laser, a clear
    /// and, in a room whose board keeps a notes column, a note with no name (it goes to the column).
    nonisolated static func isNews(_ drawing: BoardDrawing, notesColumn: Bool) -> Bool {
        drawing.cues.contains { cue in
            cue.verb != "point" && cue.verb != "clear" && !(notesColumn && cue.verb == "note" && cue.args["named"] == nil)
        }
    }

    /// Shows the board for a drawing that is still news, now or when the candidate's typing
    /// pauses (`BoardSwitchPolicy`). Internal so tests can call it again after moving `now`.
    func considerShowingBoard() {
        boardSwitchWait?.cancel()
        boardSwitchWait = nil
        guard panel.boardNews, !closed else { return }
        let code = lastEditedCode ?? drafts.starter(for: drafts.language)
        let decision = BoardSwitchPolicy.decide(
            boardOnScreen: panel.boardVisible, codeStep: solutionShown != nil, lastEdit: lastEditAt,
            onlyStarter: !drafts.isEdited(code), now: now())
        switch decision {
        case .stay, .mention:
            break
        case .showBoard:
            showBoardForDrawing()
        case .waitUntil(let date):
            panel.boardNewsWaits = true
            let wait = max(0.05, date.timeIntervalSince(now()))
            boardSwitchWait = Task { [weak self] in
                try? await Task.sleep(for: .seconds(wait))
                guard !Task.isCancelled else { return }
                self?.considerShowingBoard()
            }
        }
    }

    /// The board shown, not focused. Should AppKit pass the keyboard to the board as the
    /// editor hides (the next key view), it is taken back: keys typed there would pick drawing
    /// tools. ⌘1 or "Back to code" gives the editor the keyboard again.
    private func showBoardForDrawing() {
        panel.showBoardForDrawing()
        Log.notice("Board shown for the interviewer's drawing", Log.interview)
        Task { @MainActor [weak self] in
            try? await Task.sleep(for: .milliseconds(30))
            guard let board = self?.board.webView, let window = board.window,
                  let responder = window.firstResponder as? NSView, responder.isDescendant(of: board) else { return }
            window.makeFirstResponder(nil)
        }
    }

    /// "Sam drew on the board", while the interviewer's drawing waits on a board not on screen.
    var drawingMention: String? {
        panel.boardNews ? "\(setup.interviewerName) drew on the board" : nil
    }

    private func received(_ newState: SessionState) {
        let wasLive = isLive
        state = newState
        switch newState.status {
        case .finishing where wasLive:
            Log.notice("Interview finishing; writing the report", Log.interview)
            if joined == nil { editor.setReadOnly(true) }
        case .finished(let result):
            if joined != nil {
                // Help that ended by itself (the teacher's close) goes back to the practice, which is where the person is.
                if !editorHandedBack {
                    isLeaving = true
                    helpActions?.turnOff()
                }
                return
            }
            editor.setReadOnly(true)
            if savedSession == nil {
                Log.notice("Interview finished: \(Format.endReason(result.outcome.endReason)); report \(result.report == nil ? "missing (\(result.outcome.reportError ?? "skipped"))" : "written")", Log.interview)
                // Leaving through Back may have discarded the session already: its folder is gone, and nobody is left to read the report.
                if !isLeaving { Task { await self.loadSavedSession() } }
            }
        default:
            break
        }
    }

    private func refreshSummaries() async {
        costSummary = await session.costSummary()
        latencySummary = await session.latencySummary()
    }

    // MARK: - Editor

    /// An event from the editor page. Internal so tests can stand in for the page.
    func handleEditorEvent(_ event: EditorController.Event) {
        switch event {
        case .cursor(let line, let column):
            cursor = (line, column)
        case .run(let code):
            guard acceptRun() else { return }
            editorQueue.yield(.run(code))
        case .change(let code):
            // The solution on screen is the teacher's: no edit of theirs to tell.
            guard solutionShown == nil else { return }
            clearErrorLine()
            lastEditAt = now()
            lastEditedCode = code
            editorQueue.yield(.change(code))
        case .fileChange(let path, let code), .filePaste(let path, _, let code):
            // The reference project on screen is the teacher's: no edit of theirs to tell.
            guard solutionShown == nil, let bundle = buildFileChanged(path: path, code: code) else { return }
            clearErrorLine()
            lastEditAt = now()
            lastEditedCode = bundle
            editorQueue.yield(.change(bundle))
        case .fileRun(let path, let code):
            guard solutionShown == nil, let bundle = buildFileChanged(path: path, code: code), acceptRun() else { return }
            editorQueue.yield(.run(bundle))
        case .fileSelection, .fileSource, .fileDefinition, .fileUsages, .fileHistory, .fileRevert, .diffClosed:
            // Only a Codebase room cites or asks about selected lines; no interview reads a file as text, moves by names or shows a diff.
            break
        }
    }

    /// An event from the board page. Internal so tests can stand in for the page.
    func handleBoardEvent(_ event: BoardController.Event) {
        guard isLive else { return }
        switch event {
        case .snapshot(let snapshot, let scene):
            editorQueue.yield(.board(snapshot, scene: scene))
        case .activity:
            editorQueue.yield(.boardActivity)
        }
    }

    /// Run (⌘↩ or the button) from outside the editor: the page's current text is the
    /// authority; the debounced change feed may be behind.
    func runCode() {
        guard acceptRun() else { return }
        Task {
            guard let code = await codeSource() else {
                isRunningCode = false
                return
            }
            editorQueue.yield(.run(code))
        }
    }

    /// Counts the request and claims the single run slot; false when a run is already
    /// requested or going (the extra request is dropped, not queued).
    private func acceptRun() -> Bool {
        runRequests += 1
        guard isLive, !isRunningCode, !isSwitchingLanguage, talk == nil, solutionShown == nil else { return false }
        isRunningCode = true
        clearErrorLine()
        return true
    }

    /// Whether a "Line N" in the results can move the caret: the code's one document, or a file of a Build project.
    func linksErrorLine(_ link: ErrorLineLink) -> Bool {
        guard let files = buildFiles else { return link.path == nil }
        return BuildErrorLocation.at(link, project: files.project) != nil
    }

    /// A "Line N" in the results was clicked: the caret goes there and the line is marked until the next run or edit.
    func revealErrorLine(_ link: ErrorLineLink) {
        guard linksErrorLine(link) else { return }
        let path = buildFiles.flatMap { BuildErrorLocation.at(link, project: $0.project)?.path }
        if let path, var files = buildFiles {
            files.open(path)
            buildFiles = files
        }
        panel.shown = .code
        editor.revealLine(path: path, line: link.line)
        marksErrorLine = true
    }

    /// Takes the mark of a clicked error line away, if there is one.
    func clearErrorLine() {
        guard marksErrorLine else { return }
        marksErrorLine = false
        editor.clearErrorHighlights()
    }

    /// Hands a language switch to the session after every edit queued before it.
    func queueLanguageSwitch(to language: CodeLanguage, code: String, leaving: String?) {
        editorQueue.yield(.language(language, code: code, leaving: leaving))
    }

    private func process(_ item: QueueItem) async {
        switch item {
        case .language(let language, let code, let leaving):
            await session.switchLanguage(to: language, code: code, leaving: leaving)
        case .change(let code):
            await session.codeChanged(code)
        case .board(let snapshot, let scene):
            await session.boardChanged(snapshot, scene: scene)
        case .boardActivity:
            await session.boardActivity()
        case .draftActivity:
            await session.draftActivity()
        case .paused(let paused):
            if paused { await session.pause() } else { await session.resume() }
        case .goOn:
            await session.goOn()
        case .lessonSpeed(let speed):
            await session.setLessonSpeed(speed)
        case .pickStep(let number):
            await session.pickStep(number)
        case .showSolution(let language):
            await session.showSolution(language: language)
        case .yourTurn:
            await session.yourTurn()
        case .send(let text):
            await session.send(text)
        case .run(let code):
            // Every change queued before the run has reached the session. The run itself goes
            // on in its own task so later edits aren't held behind it.
            runsStarted += 1
            let session = session
            Task {
                let result = await session.runTests(code: code)
                if let result {
                    Log.notice("Run: \(result.summary)", Log.interview)
                    // Help's runs are the attempt's runs.
                    self.joined?.helpRun(code: code, result: result)
                }
                self.isRunningCode = false
            }
        }
    }

    /// The editor's text, for the session's code source; nil once the room is closed.
    private func codeOnScreen() async -> String? {
        // The solution on screen is the teacher's code, not the code they end with.
        guard !closed, solutionShown == nil else { return nil }
        return await codeSource()
    }

    // MARK: - Candidate input

    /// A reply in the field that `send` would send.
    var hasUnsentReply: Bool { !draft.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty }

    /// The reply box changed. Writing a reply is talking, so the session hears of it (at most every 5 s) and holds its silence
    /// nudge: the interviewer no longer speaks up over a message being written. An emptied box isn't news.
    func draftChanged() {
        guard isLive, hasUnsentReply else { return }
        let time = now()
        if let told = draftToldAt, time.timeIntervalSince(told) < Self.draftActivityEvery { return }
        draftToldAt = time
        draftEditsTold += 1
        editorQueue.yield(.draftActivity)
    }

    static let draftActivityEvery: TimeInterval = 5

    func send() {
        let text = draft.trimmingCharacters(in: .whitespacesAndNewlines)
        guard isLive, !text.isEmpty else { return }
        draft = ""
        // A paused session drops what is typed, so a message ends the learner's own pause first, through the queue that
        // carries the pause, so it can't arrive before it.
        if isPausedByLearner {
            roomCoverChanged(.pause, open: false)
            editorQueue.yield(.send(text))
            return
        }
        Task { await session.send(text) }
    }

    /// Return in the reply box: sends what is written, or, with nothing written, is Go on when the lesson waits for it.
    func submitReply() {
        if hasUnsentReply { send() } else if canGoOn { goOn() }
    }

    // MARK: - A walkthrough

    /// A walkthrough's lesson: its steps, the one heard last, and whether it waits for Go on. Nil in any other session.
    var lesson: LessonProgress? { snapshot.lesson }

    /// The dock shows Go on in place of Pause: the learner paused, or the teacher waits (after a hold, or after each stretch
    /// when the words are read).
    var canGoOn: Bool { isLive && walksNow && (isPausedByLearner || lesson?.waitingForGoOn == true) }

    /// The teacher runs the lesson and carries on by itself: a walkthrough, until Your turn hands it over. Pause and Go on are
    /// its own.
    var walksNow: Bool { stepsNow && lesson?.asks == false }

    /// The lesson is on its steps: a walkthrough, or a stepped Socratic lesson, until the code is theirs. The step list takes
    /// a click.
    var stepsNow: Bool { lesson.map { !$0.yourTurn } ?? false }

    /// Pause: the teacher stops mid-sentence and the clock stops until Go on. A sheet opened and closed meanwhile leaves it paused.
    func pauseLesson() {
        guard isLive, walksNow, !isPausedByLearner else { return }
        roomCoverChanged(.pause, open: true)
    }

    /// Go on: the cut sentence is finished, then the lesson carries on; after a hold or a read stretch, the next stretch now.
    func goOn() {
        guard isLive, walksNow, !isRoomCovered else { return }
        // The engine's Go on ends the pause itself, so only the room's record of it goes here.
        roomCovers.remove(.pause)
        editorQueue.yield(.goOn)
    }

    /// A lesson has the speed control (walkthrough and Socratic); help and interviews don't.
    var hasLessonSpeed: Bool { setup.purpose == .learn }

    /// The room's speed control: the voice within a fraction of a second, mid-sentence, and the teacher's beats from the next
    /// one, and kept for the next lesson.
    func setLessonSpeed(_ speed: Double) {
        guard hasLessonSpeed else { return }
        let speed = LessonSpeed.nearest(speed)
        guard speed != lessonSpeed else { return }
        lessonSpeed = speed
        rememberLessonSpeed?(speed)
        editorQueue.yield(.lessonSpeed(speed))
    }

    func speedUp() { setLessonSpeed(LessonSpeed.faster(than: lessonSpeed)) }
    func slowDown() { setLessonSpeed(LessonSpeed.slower(than: lessonSpeed)) }

    /// A step clicked in the list, from 0: the teacher stops and goes there, out of a pause too.
    func pickStep(_ index: Int) {
        guard isLive, stepsNow, !isRoomCovered, let lesson, lesson.titles.indices.contains(index) else { return }
        roomCovers.remove(.pause)
        editorQueue.yield(.pickStep(index + 1))
    }

    func toggleMute() {
        guard isLive, usesMicrophone else { return }
        let muted = !state.isMicrophoneMuted
        Task { await session.setMicrophoneMuted(muted) }
    }

    func dismiss(_ notice: EngineNotice) {
        dismissedNotices.insert(notice.id)
    }

    // MARK: - A sheet over the room

    /// A sheet over the live room (flagging a question, Keys from the analysis banner, or Back's question) stops the clock and silences the interviewer until it closes.
    /// Through the queue, so a close right after an open can't overtake it. A pause for a failed
    /// model outlasts this: only its retry ends that one (`InterviewEngine.resume`).
    func roomCoverChanged(_ cover: RoomCover, open: Bool) {
        let wasHeld = !roomCovers.isEmpty
        if open { roomCovers.insert(cover) } else { roomCovers.remove(cover) }
        guard roomCovers.isEmpty == wasHeld else { return }
        if open { setTalkHeld(false) }
        editorQueue.yield(.paused(open))
    }

    // MARK: - Ending

    private func readCodeOnEnd() {
        session.setCodeSource(timeout: codeReadTimeout) { [weak self] in await self?.codeOnScreen() }
    }

    /// Whether the candidate has done anything yet: a run, a line said or sent, a reply typed and not yet sent, code of their own
    /// in any language, or a drawing. A typed reply counts so that Back asks, and Keep going lets it be sent.
    func hasCandidateWork() async -> Bool {
        if runsStarted > 0 || board.hasDrawn || hasUnsentReply { return true }
        if snapshot.transcript.contains(where: { $0.speaker == .candidate }) { return true }
        if drafts.available.contains(where: drafts.hasDraft) { return true }
        // What they typed before the solution went up is theirs; the solution on screen is not.
        if !keptCode.isEmpty || keptProject != nil { return true }
        guard solutionShown == nil else { return false }
        let code = await codeSource() ?? drafts.code(for: drafts.language)
        return drafts.isEdited(code)
    }

    func end() {
        // Help's Finish (and ⌘.) ends the practice, not only the help.
        if let helpActions, joined != nil {
            isConfirmingEnd = false
            helpActions.finish()
            return
        }
        guard isLive else { return }
        isConfirmingEnd = false
        Task {
            do {
                _ = try await session.end()
            } catch {
                Log.error("Ending failed: \(error.localizedDescription)", Log.interview)
            }
        }
    }

    /// Quitting: a live interview is ended without a report (a minute of Opus). A report
    /// already being written gets `grace` to finish, then is abandoned: the session cancels
    /// the call and saves the outcome as skipped at quit (it saved one marked pending before
    /// the call, so even a forced quit leaves a finished session). History can write it later.
    func endForQuit(grace: Duration) async {
        let session = session
        if isLive {
            _ = try? await session.end(generateReport: false, quitting: true)
            return
        }
        guard isFinishing else { return }
        let abandon = Task {
            do { try await Task.sleep(for: grace) } catch { return }
            Log.notice("Quit while the report was being written; abandoning it", Log.interview)
            _ = try? await session.end(generateReport: false, quitting: true)
        }
        // Returns when the report is written, or as soon as it has been abandoned.
        _ = try? await session.end()
        abandon.cancel()
    }

    /// The report failed (offline at the end, say): try again. A session that ran on the plan writes it the way History does, with
    /// today's settings (`writeReportAgain`): after "Use my own key" it goes on the person's key, not the plan's client that said 402.
    func retryReport() async {
        guard !isRetryingReport else { return }
        isRetryingReport = true
        reportRetryProblem = nil
        defer { isRetryingReport = false }
        if runsOnPlan, let writeReportAgain, let id = result?.directory?.id {
            do {
                try await writeReportAgain(id)
            } catch {
                reportRetryProblem = error.localizedDescription
            }
            reportWrittenAgain = true
            await loadSavedSession()
            // A failed call is saved on the outcome, which the card shows; only a refusal before any call needs words here.
            if savedSession?.entry.outcome?.reportFailure != nil { reportRetryProblem = nil }
            return
        }
        do {
            if setup.isLearn { _ = try await session.retrySummary() } else { _ = try await session.retryReport() }
            await loadSavedSession()
        } catch {
            reportRetryProblem = error.localizedDescription
        }
    }

    private func loadSavedSession() async {
        guard let id = result?.directory?.id else {
            reportLoadProblem = state.saveProblems.first ?? "The session wasn't saved to disk."
            return
        }
        let store = store
        do {
            let (saved, document) = try await Task.detached { () throws -> (SavedSession, ReportDocument) in
                let saved = try store.load(id: id)
                return (saved, ReportDocument(saved: saved))
            }.value
            savedSession = saved
            savedDocument = document
            reportLoadProblem = nil
        } catch {
            Log.error("The finished session couldn't be read back: \(error.localizedDescription)", Log.interview)
            reportLoadProblem = "The saved session couldn't be read back: \(error.localizedDescription)"
        }
    }

    /// The room is going away.
    func close() {
        guard !closed else { return }
        closed = true
        tasks.forEach { $0.cancel() }
        boardSwitchWait?.cancel()
        editorQueue.finish()
        // A borrowed editor stays the attempt's.
        if helpHandover?.editor == nil { editor.tearDown() }
        board.tearDown()
        if isLive || isFinishing {
            let session = session
            Task { await session.cancel() }
        }
    }
}

/// One row of the room's transcript: a line, or the start of a phase.
enum TranscriptItem: Identifiable, Equatable {
    case line(TranscriptEntry)
    case phase(Phase, at: TimeInterval)

    var id: String {
        switch self {
        case .line(let entry): entry.id.uuidString
        case .phase(let phase, _): "phase-\(phase.rawValue)"
        }
    }

    /// Lines and phase starts in time order; a divider goes before the first line at or after
    /// its phase began. The first phase (the intro) gets no divider: it is where the
    /// transcript starts.
    static func merge(lines: [TranscriptEntry], phaseStarts: [(phase: Phase, at: TimeInterval)]) -> [TranscriptItem] {
        // A divider divides lines. With none yet, as while the first line is on the caption, it would stand alone in an empty panel.
        guard !lines.isEmpty else { return [] }
        var items: [TranscriptItem] = []
        var pending = phaseStarts.dropFirst().makeIterator()
        var next = pending.next()
        for line in lines {
            while let phase = next, phase.at <= line.start {
                items.append(.phase(phase.phase, at: phase.at))
                next = pending.next()
            }
            items.append(.line(line))
        }
        while let phase = next {
            items.append(.phase(phase.phase, at: phase.at))
            next = pending.next()
        }
        return items
    }
}

/// Help's ways out of its room, which the app sets as it puts the room on screen.
struct HelpRoomActions {
    /// Back to the practice room, help off.
    var turnOff: () -> Void
    /// Finish: help off and the practice finished, under the usual rules.
    var finish: () -> Void
}

extension InterviewModel {
    /// A help room: Learn's room joined to a practice attempt.
    var isHelp: Bool { setup.isHelp }

    /// What a help room says about the place it joined: a practice room (code, a real Finish) or a page with nothing to finish
    /// (a design page, a card, a story), where Finish only turns help off.
    var helpIsOnPage: Bool { talk != nil || isDesign }
    var helpFinishLabel: String { helpIsOnPage ? "Done" : "Finish practice" }
    var helpFinishTip: String {
        helpIsOnPage ? "Turn off help and go back to the page (⌘.)" : "Turn off help, then finish and save this attempt to History (⌘.)"
    }
    var helpBackLabel: String { helpIsOnPage ? "Back to the page" : "Back to practice" }
    var helpBackTip: String {
        switch (talk, isDesign) {
        case (.card, _): "Turn off help and go back to the card"
        case (.story, _): "Turn off help and go back to your story, as you wrote it"
        case (nil, true): "Turn off help and go back to the page, with your drawing as it is now"
        case (nil, false): "Turn off help and carry on in the practice room, with your code as it is now"
        }
    }

    /// The editor goes back to the practice room now: no read-only, no tear-down and no events from here on.
    func handBackEditor() {
        editorHandedBack = true
    }
}

/// What holds a live room still: a sheet over it (flag, keys, leave), or a walkthrough learner's own Pause. Each answers only
/// for itself: one going away leaves the room held by the other.
enum RoomCover { case flag, keys, leave, pause }
