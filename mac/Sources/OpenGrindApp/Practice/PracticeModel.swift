import AppKit
import Foundation
import Observation
import OpenGrindCore
import OpenGrindSession

/// What practice takes over from an interview that stops its interviewer
/// (`AppModel.continueWithoutInterviewer(_:)`): the same problem, code and language, and the
/// time already spent.
struct PracticeHandover: Equatable {
    var problem: ProblemDossier
    var isRandom: Bool
    var language: CodeLanguage
    /// The code on screen when the interviewer was stopped.
    var code: String
    /// Interview time already used, in seconds; the practice timer carries on from it.
    var elapsed: TimeInterval
    /// The interview's length, which becomes the timer's target.
    var targetMinutes: Double
    /// The interview's session directory, so the attempt can point back to it.
    var interviewSessionID: String?
    /// The interview's last test run (every test), shown in the results strip.
    var lastRun: RunResult?
    /// The interview's editor drafts, so a language left behind there isn't lost.
    var drafts: EditorDrafts?
    /// The interview's drawing, when anything was drawn, and the pane it had on screen: the practice opens as the room was left.
    var boardScene: String? = nil
    var pane: PanelPane? = nil
}

/// The practice timer: off until started, then counting up towards a target, with pause and
/// reset. Times are on the practice clock (monotonic seconds).
struct PracticeTimer: Equatable {
    var targetMinutes: Double
    private(set) var accumulated: TimeInterval = 0
    private(set) var runningSince: TimeInterval?

    init(targetMinutes: Double) {
        self.targetMinutes = targetMinutes
    }

    var isRunning: Bool { runningSince != nil }
    /// Started at least once since the last reset.
    var isStarted: Bool { isRunning || accumulated > 0 }
    var target: TimeInterval { targetMinutes * 60 }

    func elapsed(at now: TimeInterval) -> TimeInterval {
        accumulated + (runningSince.map { max(0, now - $0) } ?? 0)
    }

    mutating func start(at now: TimeInterval) {
        guard runningSince == nil else { return }
        runningSince = now
    }

    mutating func pause(at now: TimeInterval) {
        guard let since = runningSince else { return }
        accumulated += max(0, now - since)
        runningSince = nil
    }

    mutating func reset() {
        accumulated = 0
        runningSince = nil
    }

    /// Time spent in an earlier sitting, stopped until someone starts it again.
    mutating func restore(_ elapsed: TimeInterval) {
        accumulated = max(0, elapsed)
        runningSince = nil
    }

    /// Carries on from time already spent elsewhere (an interview), running.
    mutating func resume(from elapsed: TimeInterval, at now: TimeInterval) {
        accumulated = max(0, elapsed)
        runningSince = now
    }
}

/// One practice attempt: the problem, the editor, Run (every test) through the code runner, the
/// timer, hints on request and the solution behind a confirmation. No AI: it is made from a
/// dossier, a runner and a store, and nothing in it can reach a chat model, the speech stack
/// or the microphone (`AIFactories`).
@MainActor @Observable
final class PracticeModel: EditorPanelHost, AssessmentHandingIn {
    enum SolutionStage: Equatable {
        case hidden, shown
    }

    let problem: ProblemDossier
    /// What the statement panel shows (identity hidden for a random pick).
    let presentation: ProblemPresentation
    /// The editor's language and each language's draft (PracticeModel+Language.swift).
    var drafts: EditorDrafts
    var isSwitchingLanguage = false
    let isRandom: Bool
    /// A question converted to a blueprint: its format, project and stages. Nil for every other question.
    let build: BuildRoom?
    /// A Codebase question: its session, phases and assistant. Nil for every other question.
    let codebase: CodebaseRoom?
    /// A Codebase Interview: the interviewer beside the same room. Nil in Practice.
    let codebaseInterview: CodebaseInterviewLink?
    /// Help in an On your own Codebase room: the teacher at the right, as an Interview's interviewer sits, while
    /// help is on. Set by the help sheet's Start and cleared by Turn off help; the room itself never makes one.
    var codebaseHelp: CodebaseInterviewLink?
    /// Turning help off, while its session ends and is saved (`endCodebaseHelp`).
    @ObservationIgnored var codebaseHelpEnding: Task<String?, Never>?
    /// A Codebase practice kept to resume: its session directory, once the first keep made it (or the kept practice this room
    /// resumed). Finish saves into it (PracticeModel+Resume.swift).
    @ObservationIgnored var keptDirectory: SessionDirectory?
    /// The keep waiting for a pause in the work, and how long that pause is: nil keeps only on Back and quitting (a test's room).
    @ObservationIgnored var keepTask: Task<Void, Never>?
    @ObservationIgnored var keepPause: Duration?
    /// Starts this Codebase attempt over in another language (`AppModel.restartCodebase`): a room is one session in one language,
    /// so the app, which opens rooms, makes the new one. Set when the room opens; false when the room stays (a save that failed).
    @ObservationIgnored var restartCodebase: (@MainActor (CodeLanguage) async -> Bool)?
    let editor: EditorController
    /// The whiteboard; its scene and last picture are saved with the attempt.
    let board: BoardController
    /// Which of code and board is shown, or has focus in a split.
    let panel = EditorPanelState()
    /// A project room's Search view and Go to file (ProjectSearchView.swift).
    let finder = ProjectFinder()
    /// Back and Forward through a project room's jumps (PracticeModel+Build.swift).
    var navigation = NavigationHistory()
    /// A project room's Markdown files shown as formatted reading text (PracticeModel+Markdown.swift).
    var markdownPreviews = MarkdownPreviews()
    let startedAt: Date
    /// The interview this attempt continues, if it began as one.
    let continuedFrom: String?
    /// Hints in the order they are given, gentlest first.
    let hints: [Hint]
    /// The online assessment this room is a part of: its clock, and no hints, solution or Ask Sam. Nil in every other room.
    let assessment: AssessmentRun?
    /// The person's own tests, on a coding question with a function or class to call (`CustomTests.offered`). Nil in every other room.
    let customTests: CustomTestBench?

    var timer: PracticeTimer
    private(set) var hintsShown: [PracticeHint] = []
    private(set) var solutionStage = SolutionStage.hidden
    private(set) var solutionShownAt: TimeInterval?
    /// A DSA or SQL solution is open, across the whole room window. A Build room keeps this on `BuildRoom`.
    var solutionOpen = false
    /// Show solution is asking first, in its popover: the first open of an attempt marks it as solution shown.
    var asksBeforeSolution = false
    /// Where the solution is being read, kept while the room is open.
    let solutionPlace = SolutionPlace()
    /// Of the two tabs, the solution is the one on screen.
    var readsSolution = false
    /// A run is going, claimed the moment Run is pressed.
    var isRunningCode = false
    /// The run or Submit going now, so a save waits for its verdict (`waitForRun`).
    @ObservationIgnored var codeTask: Task<Void, Never>?
    /// The last run's result and when, seconds into the attempt.
    var lastResult: (result: RunResult, at: TimeInterval)?
    var lastRun: PracticeRunTally?
    var runs = 0
    /// Every run as counts, oldest first, saved for the attempt page's timeline.
    var runLog: [PracticeRunTally] = []
    /// Every run of the attempt, oldest first, for a help session's seed; a Build room's with its project as one
    /// text.
    var runRecords: [TestRunRecord] = []
    /// The run that solved the question in this attempt and when; nil until one does (`noteSolve`).
    private(set) var solved: SolvedAt?
    /// The newest run whose Accepted moment has been drawn: a redraw, or a switch of tabs, never plays it again.
    @ObservationIgnored var celebratedRun = 0
    /// The solve card's moment has played: a later pass after a failing run doesn't play it again.
    @ObservationIgnored var solveCelebrated = false
    /// When help first joined, in seconds into the attempt (0 for help kept from before a resume); nil while none has.
    var firstHelpAt: TimeInterval?
    /// The hidden tests aren't on this Mac: a Run has only the examples, so passing them solves nothing.
    let testsMissing: Bool
    /// A "Line N" in the results was clicked and its line is marked: the next run or edit takes the mark away.
    @ObservationIgnored var marksErrorLine = false
    /// The help sessions joined during this attempt, oldest first.
    private(set) var helpSessions: [String] = []
    /// A help room is on screen over this attempt, which waits under it: Ask Sam hides, and the hints and the solution are told
    /// to the teacher (`helpLink`).
    var isHelpOn = false
    /// While help is on: what the room tells the teacher. Practice itself holds no model; these are the help room's own calls.
    @ObservationIgnored var helpLink: HelpLink?
    private(set) var cursor: (line: Int, column: Int)?
    /// The editor's text as its change feed last reported it (300 ms debounce).
    var latestCode: String
    /// Set once the attempt is saved (the History id), or when there was nothing to save.
    private(set) var isFinished = false
    private(set) var savedSessionID: String?
    private(set) var saveProblem: String?
    static let draftProblemPrefix = "Your draft couldn't be saved"

    /// Text as one sentence in the app's own style: one full stop at the end and a straight apostrophe. A system file error already
    /// ends with its own stop and uses a curly apostrophe, which put two stops and two kinds of apostrophe in one sentence.
    static func asSentence(_ text: String) -> String {
        var sentence = text.replacingOccurrences(of: "\u{2019}", with: "'").trimmingCharacters(in: .whitespacesAndNewlines)
        while sentence.hasSuffix(".") { sentence.removeLast() }
        return sentence + "."
    }

    /// A Build draft's save: its reason when it failed, nil when one worked (which clears only a draft's own problem).
    func noteDraftSave(problem reason: String?) {
        if let reason {
            saveProblem = Self.asSentence("\(Self.draftProblemPrefix): \(reason)")
        } else if saveProblem?.hasPrefix(Self.draftProblemPrefix) == true {
            saveProblem = nil
        }
    }

    /// What Flag offers on this question, set when the room opens. Nil hides it.
    @ObservationIgnored var flagOffer: QuestionFlagSubject?
    /// The question's Overview (`CatalogEntry.overview`), set when the room opens. Nil shows none.
    @ObservationIgnored var overview: String?
    /// The flag sheet is up, so the menu's Run and Finish wait: ⌘↩ is the sheet's Send.
    var isFlagSheetOpen = false
    /// Reads the editor's current text. The editor page by default; tests replace it.
    @ObservationIgnored var codeSource: () async -> String?
    /// Reads every file of a Build project. The page by default; tests replace it.
    @ObservationIgnored var projectSource: () async -> [String: String]?
    /// Read the board's scene and a picture of it at Finish. The page by default; tests replace them.
    @ObservationIgnored var boardSource: () async -> String?
    @ObservationIgnored var boardPictureSource: () async -> BoardSnapshot?
    @ObservationIgnored let runner: any CodeRunner
    @ObservationIgnored let store: SessionStore?
    /// Where the custom tests are kept between visits.
    @ObservationIgnored let customTestStore: (any CustomTestStoring)?
    @ObservationIgnored var customTestSave: Task<Void, Never>?
    @ObservationIgnored let clock: any InterviewClock
    @ObservationIgnored let settings: OpenGrindSettings
    @ObservationIgnored private let openedAt: TimeInterval
    /// Time spent before this room opened (an interview handed over), in seconds.
    @ObservationIgnored private let elapsedBefore: TimeInterval
    @ObservationIgnored private let starterCode: String
    @ObservationIgnored private(set) var closed = false
    /// The timer's reading as the room opened (a resumed Build draft brings its time back, a handed-over interview its clock).
    @ObservationIgnored private var timerAtOpening: TimeInterval = 0
    @ObservationIgnored private var timerRunningAtOpening = false
    /// What the room opened with, so that what was brought in (a handed-over interview's code, a Build draft's hints) isn't
    /// counted as this sitting's work.
    @ObservationIgnored private var codeAtOpening = ""
    @ObservationIgnored private var hintsAtOpening = 0
    @ObservationIgnored private var solutionShownAtOpening = false
    /// The board's picture taken when help was asked for, for the help room to open on.
    @ObservationIgnored private var handoverPicture: BoardSnapshot?
    @ObservationIgnored private var switchesAtOpening = 0

    init(
        problem: ProblemDossier, language: CodeLanguage, isRandom: Bool, settings: OpenGrindSettings,
        runner: any CodeRunner, store: SessionStore?, clock: any InterviewClock = SystemClock(),
        handover: PracticeHandover? = nil, appIsDark: Bool? = nil, buildFormat: BuildFormat? = nil, buildDrafts: BuildDraftStore? = nil,
        testsMissing: Bool = false, codebase session: CodebaseSession? = nil, interview: CodebaseInterviewLink? = nil,
        assessment: AssessmentRun? = nil, kept: CodebaseKept? = nil, customTestStore: (any CustomTestStoring)? = nil
    ) {
        self.problem = problem
        self.assessment = assessment
        let drafts = handover?.drafts ?? EditorDrafts(
            language: language, starters: EditorDrafts.starters(for: problem, indentSize: settings.editor.clampedIndentSize))
        self.drafts = drafts
        self.isRandom = isRandom
        self.settings = settings
        self.runner = runner
        self.store = store
        self.clock = clock
        self.customTestStore = customTestStore
        self.testsMissing = testsMissing
        // An online assessment hides its questions on the start sheet only: in the room each part has its own name.
        let setup = InterviewSetup(problem: problem, language: language, isRandom: isRandom && assessment == nil)
        presentation = ProblemPresentation(setup: setup, revealIdentity: false)
        starterCode = drafts.starter(for: drafts.startLanguage)
        var build: BuildRoom?
        if let buildFormat, let blueprint = problem.build {
            build = BuildRoom(problem: problem, blueprint: blueprint, format: buildFormat, language: language, store: buildDrafts, testsMissing: testsMissing)
        }
        self.build = build
        let codebase = session.map(CodebaseRoom.init)
        // A kept practice opens with its tabs, drafts and plan as they were left (its session was resumed before the room was made).
        if let codebase, let kept { codebase.restore(kept.resume) }
        self.codebase = codebase
        codebaseInterview = interview
        if build == nil, codebase == nil, CustomTests.offered(for: problem) {
            let saved = (try? customTestStore?.customTests(question: problem.id)) ?? []
            customTests = CustomTestBench(problem: problem, saved: saved)
        } else {
            customTests = nil
        }
        // Classic is the design and the talk: there is nothing a hint about the tests would help with.
        hints = build?.format == .classic || codebase != nil || (assessment != nil && !AssessmentRunRoom.offersHints)
            ? [] : problem.hints.sorted { $0.level < $1.level }
        startedAt = kept?.startedAt ?? Date(timeIntervalSince1970: Date().timeIntervalSince1970.rounded())
        continuedFrom = handover?.interviewSessionID
        openedAt = clock.now
        elapsedBefore = kept?.resume.seconds ?? handover?.elapsed ?? 0
        keptDirectory = kept?.directory
        helpSessions = kept?.resume.helpSessions ?? []
        if !(kept?.resume.helpSessions ?? []).isEmpty { firstHelpAt = 0 }
        var timer = PracticeTimer(targetMinutes: assessment.map { AssessmentRun.minutes(part: $0.part) } ?? handover?.targetMinutes ?? build?.format.minutes ?? (codebase != nil ? SessionStore.codebaseMinutes : nil) ?? PracticeTarget.minutes(for: problem))
        if let handover { timer.resume(from: handover.elapsed, at: clock.now) }
        var boardScene = handover?.boardScene
        var hintsKept: [PracticeHint] = []
        var solutionKept = false
        if let build, let store = buildDrafts,
           let saved = store.load(question: problem.id, format: build.format, language: language, entry: build.files.entry) {
            timer.restore(saved.state.elapsed)
            // What the draft kept beyond its files: the hints already seen, the solution once shown, the board.
            hintsKept = hints.prefix(saved.state.hints ?? 0).map { PracticeHint(level: $0.level, text: $0.text, at: 0) }
            solutionKept = saved.state.solutionShown == true
            boardScene = store.board(question: problem.id, format: build.format, language: language)
        }
        hintsShown = hintsKept
        if solutionKept {
            solutionStage = .shown
            solutionShownAt = 0
            // The solution already shown opens on it, as it did when it was first shown.
            if let build, build.hasSolution { build.solutionOpen = true; build.readsSolution = true }
        }
        self.timer = timer
        timerAtOpening = timer.elapsed(at: clock.now)
        timerRunningAtOpening = timer.isRunning
        hintsAtOpening = hintsKept.count
        solutionShownAtOpening = solutionKept
        switchesAtOpening = drafts.switches.count
        let code = build.map { $0.files.project.files[$0.files.entry] ?? "" } ?? codebase.map { $0.files.project.files[$0.files.entry] ?? "" }
            ?? handover?.code ?? starterCode
        latestCode = code
        codeAtOpening = code
        let dark = appIsDark ?? (NSApplication.shared.effectiveAppearance.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua)
        let isProject = build != nil || codebase != nil
        let editor = EditorController(configuration: EditorConfiguration(
            code: code, language: language, settings: settings.editor, appIsDark: dark,
            project: (build?.files ?? codebase?.files).map {
                .init(files: $0.project.files, active: $0.activeFile, starts: build?.starter.project.files ?? codebase?.start)
            },
            // A starter opens where its code goes, code kept from the interview at its end; so does a Build project's file. A Codebase
            // room's file is the repository's own, so it opens at the top.
            caret: build.map { Self.buildCaret($0) } ?? (codebase != nil ? nil : drafts.caret(for: drafts.language, code: code))))
        self.editor = editor
        codeSource = { [weak editor] in await editor?.currentCode() }
        projectSource = { [weak editor] in await editor?.currentFiles() }
        let board = BoardController(configuration: BoardConfiguration(scene: boardScene, appIsDark: dark, hint: .practice))
        self.board = board
        boardSource = { [weak board] in await board?.currentScene() }
        boardPictureSource = { [weak board] in await board?.currentSnapshot() }
        if let handover, let run = handover.lastRun {
            // The interview's Run is practice's Run: every test.
            lastResult = (run, handover.elapsed)
            lastRun = PracticeRunTally(run, at: handover.elapsed)
        }
        editor.onEvent = { [weak self] event in self?.handleEditorEvent(event) }
        customTests?.changed = { [weak self] in self?.scheduleCustomTestSave() }
        // A room with a file tree moves through its code by names (PracticeModel+Build.swift).
        if build != nil || codebase != nil { editor.setSymbols(true) }
        startMarkdownPreviews()
        if let kept, codebase != nil { restoreReading(kept.resume.reading) }
        // Classic is sketched on the board first; the code is there when someone wants it.
        if build?.format == .classic { panel.shown = .board }
        if let pane = handover?.pane { panel.shown = pane }
        // The code is theirs to type from the start (a Codebase room gives the editor the keyboard when its kickoff card closes).
        if codebase == nil, panel.shown == .code { editor.focusWhenReady() }
    }

    // MARK: - Time

    /// Seconds since the attempt began, the handed-over interview's time included.
    var attemptTime: TimeInterval { elapsedBefore + max(0, clock.now - openedAt) }

    var timerElapsed: TimeInterval { timer.elapsed(at: clock.now) }

    func startTimer() { timer.start(at: clock.now) }
    func pauseTimer() { timer.pause(at: clock.now) }
    func resetTimer() { timer.reset() }

    func toggleTimer() {
        if timer.isRunning { pauseTimer() } else { startTimer() }
    }

    /// What the attempt records as its time: the timer's reading when it was used, else how
    /// long the room was open.
    var timeTaken: (seconds: TimeInterval, fromTimer: Bool) {
        timer.isStarted ? (timerElapsed, true) : (attemptTime, false)
    }

    // MARK: - Hints and the solution

    var nextHint: Hint? {
        hintsShown.count < hints.count ? hints[hintsShown.count] : nil
    }

    /// Shows the next hint, one at a time, only when asked.
    func revealNextHint() {
        guard !isFinished, let hint = nextHint else { return }
        hintsShown.append(PracticeHint(level: hint.level, text: hint.text, at: attemptTime))
        if isHelpOn { helpLink?.hintShown(hint.level) }
    }

    /// The teacher gave hint `level` during help: the ladder moves on to it here too. Not told back to the teacher.
    func hintGiven(level: Int) {
        while let hint = nextHint, hint.level <= level {
            hintsShown.append(PracticeHint(level: hint.level, text: hint.text, at: attemptTime))
        }
    }

    /// The solution the panel shows: the optimal step of the ladder, else its last.
    var solution: SolutionStep? {
        problem.solutionLadder.first(where: \.optimal) ?? problem.solutionLadder.last
    }

    /// Whether Show solution asks first: the first open of a DSA or SQL attempt that isn't solved, which marks it as solution shown.
    var solutionAsksFirst: Bool { build == nil && codebase == nil && solution != nil && solutionStage != .shown && solved == nil }

    /// "Show solution", at the foot of the problem: a Build room's opens in the problem panel, on the solution; a DSA or SQL one across
    /// the whole room window, on the question. Seen once, the attempt is marked as solution shown. With no solution yet it says so, and
    /// nothing is marked.
    func openSolution() {
        guard assessment == nil || AssessmentRunRoom.offersSolution else { return }
        if let build {
            if build.hasSolution, solutionStage != .shown, solved == nil {
                solutionStage = .shown
                solutionShownAt = attemptTime
                build.solutionStep = 1
                build.showsAllSteps = false
                if isHelpOn { helpLink?.solutionShown() }
            }
            build.solutionOpen = true
            build.readsSolution = true
            return
        }
        guard solution != nil else { return }
        // Read after the solve, the solution is the review: the attempt was solved without it.
        if solutionStage != .shown, solved == nil {
            solutionStage = .shown
            solutionShownAt = attemptTime
            if isHelpOn { helpLink?.solutionShown() }
        }
        asksBeforeSolution = false
        solutionOpen = true
        readsSolution = true
    }

    /// Back to the problem alone. The attempt stays marked: Show solution opens it again where it was.
    func hideSolution() {
        build?.solutionOpen = false
        build?.readsSolution = false
        solutionOpen = false
        readsSolution = false
    }

    // MARK: - Running

    var runSummary: RunSummary? {
        // A Codebase room draws its own output, which never shows a hidden test's values.
        guard codebase == nil, let last = lastResult else { return nil }
        guard let build else { return RunSummary(last.result, signature: problem.signature) }
        var summary = RunSummary(last.result, signature: (build.runDossier ?? problem).signature)
        if !build.format.testsJudge {
            // Classic runs for the candidate's own information: nothing here is a verdict.
            summary.tone = .neutral
            if !last.result.testedCases.isEmpty {
                summary.headline = "\(last.result.passedCount) of \(Format.count(last.result.testedCases.count, "test")) matched. Not part of the verdict."
            }
        } else if let line = build.openedLine ?? build.finishedLine {
            summary.headline += ". \(line)"
        }
        return summary
    }

    /// Run: every test, hidden ones included, as in the interview room. There is no separate
    /// Submit (docs/mac/ui.md says why). In a Build room, every test the format has opened.
    func run() {
        if codebase != nil { startCodebaseRun(path: nil, code: nil) } else if build != nil { startBuildRun(path: nil, code: nil) } else { start(code: nil) }
    }

    /// One run at a time, claimed at once: a second press while one is going is dropped.
    private func start(code: String?) {
        guard !isRunningCode, !isFinished, !closed, !isSwitchingLanguage else { return }
        isRunningCode = true
        clearErrorLine()
        codeTask = Task {
            let text: String
            if let code { text = code } else { text = await currentCode() }
            await perform(code: text)
        }
    }

    /// Waits for the run or Submit going now, if any, so what is saved next has its verdict: a save never races a run.
    func waitForRun() async {
        while isRunningCode, let task = codeTask {
            await task.value
            if codeTask == task { break }
        }
    }

    private func perform(code: String) async {
        latestCode = code
        startCustomTests(code: code)
        let result = await runner.run(code: code, language: language, dossier: problem, tests: problem.tests)
        let at = attemptTime
        lastResult = (result, at)
        runs += 1
        lastRun = PracticeRunTally(result, at: at)
        runLog.append(PracticeRunTally(result, at: at))
        runRecords.append(TestRunRecord(at: at, code: code, result: result))
        noteSolve()
        Log.notice("Practice run: \(result.summary)", Log.interview)
        isRunningCode = false
    }

    /// Whether the last run solved the question: every test passed, hidden ones included; in a Build room, every stage with nothing
    /// left to open. A Codebase project is solved by Finish's verdict (`finishCodebase`), and an online assessment is never celebrated.
    var lastRunSolves: Bool {
        guard assessment == nil, codebase == nil else { return false }
        if let build { return build.stepsOnWhenSolved }
        return !testsMissing && runSummary?.tone == .success
    }

    /// The statement's "Solved" mark: this attempt solved the question. Never in an online assessment or a Codebase Interview.
    var showsSolved: Bool { solved != nil && assessment == nil && codebaseInterview == nil }

    /// Keeps the first run that solved the question, for the solve card and the statement's Solved mark.
    func noteSolve() {
        guard solved == nil, lastRunSolves else { return }
        solved = SolvedAt(run: runs, at: lastResult?.at ?? attemptTime)
    }

    /// Whether a "Line N" in the results can move the caret: the code's one document, or a file of a Build project. A Codebase room's
    /// output has its own file links.
    func linksErrorLine(_ link: ErrorLineLink) -> Bool {
        if codebase != nil { return false }
        if let build { return BuildErrorLocation.at(link, project: build.files.project) != nil }
        return link.path == nil
    }

    /// A "Line N" in the results was clicked: the caret goes there and the line is marked until the next run or edit.
    func revealErrorLine(_ link: ErrorLineLink) {
        guard linksErrorLine(link) else { return }
        if let build {
            if let location = BuildErrorLocation.at(link, project: build.files.project) { openLocation(location) }
        } else {
            panel.shown = .code
            editor.revealLine(path: nil, line: link.line)
            marksErrorLine = true
        }
    }

    /// Takes the mark of a clicked error line away, if there is one.
    func clearErrorLine() {
        guard marksErrorLine else { return }
        marksErrorLine = false
        editor.clearErrorHighlights()
    }

    // MARK: - Editor

    /// An event from the editor page. Internal so tests can stand in for the page.
    func handleEditorEvent(_ event: EditorController.Event) {
        switch event {
        case .cursor(let line, let column):
            cursor = (line, column)
        case .change(let code):
            latestCode = code
            clearErrorLine()
        case .run(let code):
            // ⌘↩ inside the editor: Run, with the text the page sent.
            start(code: code)
        case .fileChange(let path, let code):
            clearErrorLine()
            if codebase != nil { codebaseEdited(path, code); return }
            build?.files.setText(code, for: path)
            noteBuildEdit()
        case .fileRun(let path, let code):
            if codebase != nil { startCodebaseRun(path: path, code: code); return }
            startBuildRun(path: path, code: code)
        case .filePaste(let path, let pasted, let code):
            if codebase != nil { codebasePasted(pasted, into: path, code: code); return }
            build?.files.setText(code, for: path)
            noteBuildEdit()
        case .fileSelection(let path, let lines):
            codebase?.selection = lines.map { CodebaseLines(path: path, first: $0.first, last: $0.last) }
        case .fileSource(let path):
            showMarkdownSource(path)
        case .fileDefinition(let to, let length, let from):
            goToDefinition(to, length: length, from: from)
        case .fileUsages(let name, let found):
            showUsages(of: name, found)
        case .fileHistory(let back):
            if back { goBack() } else { goForward() }
        case .fileRevert(let path):
            askRevert(path)
        case .diffClosed(let path):
            diffClosed(path)
        }
    }

    /// The editor was given new text by the app (a language switch), not by a keystroke.
    func noteCodeOnScreen(_ code: String) { latestCode = code }

    /// The code on screen: the page's own text, else the last change it reported.
    func currentCode() async -> String {
        guard !closed, let code = await codeSource() else { return latestCode }
        latestCode = code
        return code
    }

    // MARK: - Finishing

    /// Whether there is anything worth saving: an attempt that only opened the problem and
    /// left leaves nothing in History.
    var hasWork: Bool {
        // Opening files and switching tabs is reading, not work: leaving after only that saves nothing.
        // Help on, or ending, is work: the attempt must be saved with its help session, never left behind it.
        // A part of an online assessment reached is always kept: History's row says how far the run got.
        if assessment != nil { return true }
        if let codebase { return codebase.hasWork || !helpSessions.isEmpty || codebaseHelpLive }
        let codeChanged = build?.isProjectEdited ?? (latestCode != starterCode)
        return runs > 0 || !hintsShown.isEmpty || solutionStage == .shown || timer.isStarted || !helpSessions.isEmpty
            || codeChanged || continuedFrom != nil || !drafts.switches.isEmpty || board.hasDrawn || (build?.revealed ?? 0) > 0
    }

    /// Whether this sitting did anything: `hasWork`, except that what the room opened with is not new work: a Build draft brought
    /// back, or an interview's code and clock handed over. Read after the page's text has been read (`currentCode`, `syncFilesFromPage`).
    var hasWorkThisSitting: Bool {
        if codebase != nil { return hasWork }
        guard build != nil || continuedFrom != nil else { return hasWork }
        let codeChanged = build?.isChangedSinceOpening ?? (latestCode != codeAtOpening)
        let timerChanged = timer.isRunning != timerRunningAtOpening || (!timer.isRunning && timer.elapsed(at: clock.now) != timerAtOpening)
        return codeChanged || runs > 0 || !helpSessions.isEmpty || hintsShown.count != hintsAtOpening || (solutionStage == .shown && !solutionShownAtOpening)
            || timerChanged || drafts.switches.count != switchesAtOpening || board.hasDrawn
    }

    /// The outcome as it stands, with `code` as the final code.
    func outcome(finalCode code: String, endedAt: Date = Date()) -> PracticeOutcome {
        let taken = timeTaken
        var outcome = PracticeOutcome(
            endedAt: Date(timeIntervalSince1970: endedAt.timeIntervalSince1970.rounded()), timeTaken: taken.seconds,
            timerUsed: taken.fromTimer, targetMinutes: timer.targetMinutes, lastRun: build.map(\.progress.tallyForHistory) ?? lastRun, lastSubmit: nil,
            runs: runs, submits: 0, finalCode: code, hintsRevealed: hintsShown,
            solutionShown: solutionStage == .shown, solutionShownAt: solutionShownAt, continuedFrom: continuedFrom)
            .withLanguage(drafts)
        outcome.helpSessions = helpSessions.isEmpty ? nil : helpSessions
        outcome.runLog = runLog.isEmpty ? nil : runLog
        if let build {
            outcome.buildFormat = build.format
            outcome.stagesPassed = build.progress.passed
            outcome.skippedStages = build.progress.skipped.isEmpty ? nil : build.progress.skipped
            outcome.liveChangeOpened = build.progress.isLiveChangeOpen ? true : nil
        }
        return outcome
    }

    /// Ends the attempt and saves it to History when there is anything to save. Idempotent.
    /// Returns the saved session's id; nil when nothing was saved (no work, no store, or the
    /// save failed, which `saveProblem` explains).
    @discardableResult
    func finish() async -> String? {
        if isFinished { return savedSessionID }
        // A Run or Submit still going lands first: its verdict is what the attempt keeps (End assessment, the clock, Back, quitting).
        await waitForRun()
        if isFinished { return savedSessionID }
        if codebase != nil { return await finishCodebase() }
        var code = latestCode
        if let build {
            await syncFilesFromPage()
            code = build.files.project.files[build.files.entry] ?? ""
        } else {
            code = await currentCode()
        }
        guard !isFinished else { return savedSessionID }
        if timer.isRunning { pauseTimer() }
        isFinished = true
        editor.setReadOnly(true)
        guard hasWork, let store else { return nil }
        var record = SessionRecord.practice(
            startedAt: startedAt, problem: problem, isRandom: isRandom, language: drafts.startLanguage,
            targetMinutes: timer.targetMinutes, candidateName: settings.interview.candidateName, settings: settings)
        record.buildFormat = build?.format
        record.run = assessment?.mark(part: 1)
        let outcome = outcome(finalCode: code)
        let project = build?.files.project
        let start = build?.starter.project
        let otherDrafts = drafts.otherDrafts
        let boardFiles = await boardToSave()
        do {
            let directory = try await Task.detached { try store.savePractice(record, outcome: outcome, drafts: otherDrafts, board: boardFiles, project: project, start: start) }.value
            savedSessionID = directory.id
            saveProblem = nil
            if let build {
                build.saveTask?.cancel()
                build.store?.clear(question: problem.id, format: build.format, language: language)
            }
            Log.notice("Practice saved: \(directory.id)", Log.interview)
        } catch {
            solved = nil
            saveProblem = "The attempt couldn't be saved: \(error.localizedDescription)"
            Log.error("Practice save failed: \(error.localizedDescription)", Log.interview)
            // Let the user try again.
            isFinished = false
            holdsTyping(in: projectFiles?.activeFile ?? "")
        }
        return savedSessionID
    }

    /// The hand-in judges every test itself in a plain coding room (`AssessmentHandingIn`).
    var judgesOnHandIn: Bool { !closed && codebase == nil && build == nil }

    /// Every test judged on the code as it is now, as Run judges them, for an online assessment's hand-in.
    func judgeEveryTest() async {
        isRunningCode = true
        await perform(code: await currentCode())
    }

    /// A Codebase attempt's Finish: the page's files into the session, the judge's run of every test of the open phases (hidden
    /// ones too, which no run of the round judged), then the attempt with its work log and that verdict, saved as History keeps
    /// every practice (`SessionStore.saveCodebasePractice`). An assessment's verdict is its Submit: Finish submits first if it
    /// wasn't, and nothing more runs after it.
    private func finishCodebase() async -> String? {
        guard let codebase else { return nil }
        await syncCodebaseFromPage()
        guard !isFinished else { return savedSessionID }
        keepExplainDrafts()
        isFinished = true
        editor.setReadOnly(true)
        // An Interview ends here with no report of its own: the attempt's page writes the Codebase report from the work log.
        if let link = codebaseInterview { await link.end() }
        // Help leaves first and is saved as its own session, so the attempt counts as with help.
        await endCodebaseHelp()
        guard hasWork, let store else { return nil }
        if codebase.format.submits ? codebase.session.submission == nil : codebase.session.verdict == nil {
            codebase.isJudging = true
            isRunningCode = true
            await codebase.session.finish()
            codebase.isJudging = false
            isRunningCode = false
        }
        // The card shows only for a Finish that passed every task and was saved: a failed save or a later Finish not all done clears it.
        let judgedDone = codebaseInterview == nil && assessment == nil && codebase.session.isJudgedDone
        let solvedAt = SolvedAt(run: runs, at: attemptTime)
        let attempt = codebase.session.attempt()
        let question = codebase.question
        let (started, name, settings, interview) = (startedAt, settings.interview.candidateName, settings, codebaseInterview != nil)
        let helped = helpSessions
        let run = assessment?.mark(part: 2)
        // A practice kept to resume is finished where it was kept, and no keep still waiting comes after it.
        keepTask?.cancel()
        let kept = keptDirectory
        do {
            let directory = try await Task.detached {
                try store.saveCodebasePractice(
                    attempt, question: question, startedAt: started, candidateName: name, settings: settings, interview: interview, helpSessions: helped,
                    run: run, kept: kept)
            }.value
            savedSessionID = directory.id
            saveProblem = nil
            solved = judgedDone ? (solved ?? solvedAt) : nil
            Log.notice("Codebase practice saved: \(directory.id)", Log.interview)
        } catch {
            solved = nil
            saveProblem = "The attempt couldn't be saved: \(error.localizedDescription)"
            Log.error("Codebase practice save failed: \(error.localizedDescription)", Log.interview)
            isFinished = false
            holdsTyping(in: projectFiles?.activeFile ?? "")
        }
        return savedSessionID
    }

    /// The board as it is at Finish: its scene, and a picture taken now (the last one sent may
    /// be from before the last stroke). Nothing for a board never drawn on, or one left empty.
    func boardToSave() async -> PracticeBoard? {
        guard board.hasDrawn, !closed else { return nil }
        guard let scene = await boardSource() else { return nil }
        let picture = await boardPictureSource()
        guard let picture, !picture.isEmpty else { return nil }
        return PracticeBoard(scene: scene, picture: picture.png)
    }

    /// Reads the board's scene and picture. The page by default; tests replace them.

    /// The room is going away.
    func close() {
        guard !closed else { return }
        if let link = codebaseInterview, !link.ended { Task { await link.end() } }
        if let help = codebaseHelp, !help.ended { Task { _ = await help.endHelp() } }
        saveDraftNow()
        saveCustomTestsNow()
        keepTask?.cancel()
        closed = true
        editor.tearDown()
        board.tearDown()
    }
}

// MARK: - Custom tests

extension PracticeModel {
    /// The person's tests that read, run beside the question's own: their code and the reference solution at once, on their own
    /// (`CustomTestRun`), so the run of the question's tests, its verdict and its record never see them.
    func startCustomTests(code: String) {
        guard let bench = customTests else { return }
        let tests = bench.runnable
        let generation = bench.beginRun(tests.map(\.id))
        guard !tests.isEmpty else { return }
        let (runner, problem, language) = (runner, problem, language)
        bench.task = Task { [weak bench] in
            let results = await CustomTestRun.run(code: code, language: language, dossier: problem, tests: tests, runner: runner)
            bench?.finishRun(results, generation: generation)
        }
    }

    /// Keeps the custom tests a moment after the last change.
    func scheduleCustomTestSave() {
        customTestSave?.cancel()
        customTestSave = Task { [weak self] in
            try? await Task.sleep(for: .milliseconds(400))
            guard !Task.isCancelled else { return }
            self?.saveCustomTestsNow()
        }
    }

    func saveCustomTestsNow() {
        customTestSave?.cancel()
        customTestSave = nil
        guard let bench = customTests, let customTestStore else { return }
        do {
            try customTestStore.saveCustomTests(bench.tests, question: problem.id, at: Date())
        } catch {
            Log.error("Custom tests not kept: \(error.localizedDescription)", Log.interview)
        }
    }
}

/// Practice's view choices, remembered between attempts.
enum PracticeDefaults {}

// MARK: - Help

extension PracticeModel: HelpedAttempt {
    var helpQuestionID: String { problem.id }
    var helpIsRandom: Bool { isRandom }
    var helpLanguage: CodeLanguage { language }

    /// A coding question as it is; a Build question as its format's round, machine coding as implementation, and none when it has
    /// no interviewer's notes (it has no Learn either). A system design question isn't practised in this room: its page is `SystemDesignPractice`.
    var helpDossier: ProblemDossier? {
        if let build { return problem.buildRound(format: build.format) }
        // A Codebase room: On your own Practice only, once the teacher's notes are loaded. With AI has the assistant, and an
        // Interview an interviewer, already in the room.
        if let codebase { return codebase.format == .onYourOwn && codebaseInterview == nil ? codebase.helpRound : nil }
        return problem.isDesign ? nil : problem
    }

    var acceptsHelp: Bool { !isFinished && !isHelpOn && helpDossier != nil && (assessment == nil || AssessmentRunRoom.offersAskSam) }

    /// The attempt as it stands, for the teacher to join from: the code on screen (a Build project as one text), the other drafts,
    /// every run, the hints and when, the solution, how long it has been open, a Build attempt's stages, and what History knows of
    /// the question (`earlier`, `past`).
    func helpSeed(earlier: [HelpSeed.EarlierHelp], past: [HelpSeed.PastAttempt]) async -> HelpSeed {
        _ = await board.currentScene()
        handoverPicture = hasDrawing ? await board.currentSnapshot() : nil
        let hints = hintsShown.map { HelpSeed.HintShown(level: $0.level, at: $0.at) }
        if let codebase {
            await syncCodebaseFromPage()
            let session = codebase.session
            return HelpSeed(
                code: BuildProjectText.text(session.project), runs: runRecords, openSeconds: attemptTime, earlier: earlier, past: past,
                starter: codebase.helpRound?.codebaseRound?.start,
                codebase: .init(log: session.log.lines, open: session.progress.open.map(\.id)))
        }
        guard let build else {
            let code = await currentCode()
            return HelpSeed(
                code: code, drafts: drafts.otherDrafts, runs: runRecords, hints: hints,
                solutionShownAt: solutionShownAt, openSeconds: attemptTime, earlier: earlier, past: past)
        }
        await syncFilesFromPage()
        let classic = build.format == .classic
        let attempt = HelpSeed.BuildAttempt(
            format: build.format, stage: classic ? nil : build.progress.stage ?? build.blueprint.mainStages.last?.id,
            skipped: build.progress.skipped, drawnOut: classic ? build.reveals.prefix(build.revealed).map(\.line) : [])
        return HelpSeed(
            code: BuildProjectText.text(build.files.project), runs: runRecords, hints: hints, solutionShownAt: solutionShownAt,
            openSeconds: attemptTime, earlier: earlier, past: past, starter: BuildProjectText.text(build.starter.project), build: attempt)
    }

    /// Whether anything is drawn: the page's own count, or the scene it was opened on or last gave (a scene loaded from its file
    /// reports no count until it is touched).
    var hasDrawing: Bool { board.elementCount > 0 || SystemDesignPractice.drawnElements(in: board.latestScene) > 0 }

    /// The editor whole, the drafts, a Build project's files, the problem panel as it is, the drawing and the pane on screen.
    var helpHandover: HelpHandover {
        HelpHandover(
            editor: editor, drafts: drafts, code: build.map { BuildProjectText.text($0.files.project) } ?? latestCode,
            buildFiles: build?.files, statement: self, boardScene: hasDrawing ? board.latestScene : nil,
            boardPicture: hasDrawing ? handoverPicture ?? board.lastSnapshot : nil, pane: panel.shown,
            clock: { [weak self] in self?.attemptTime ?? 0 })
    }

    func helpJoined(_ link: HelpLink) {
        if firstHelpAt == nil { firstHelpAt = attemptTime }
        isHelpOn = true
        helpLink = link
    }

    /// A run made in the help room: the attempt counts it as its own, stamped on the attempt's clock. A Build run goes through the
    /// room's own rules, so a stage it passes opens here too.
    func helpRun(code: String, result: RunResult) {
        let at = attemptTime
        runRecords.append(TestRunRecord(at: at, code: code, result: result))
        if let build {
            applyBuildRun(result, dossier: problem.forBuildStage(through: build.progress.scope))
            return
        }
        latestCode = code
        lastResult = (result, at)
        runs += 1
        lastRun = PracticeRunTally(result, at: at)
        runLog.append(PracticeRunTally(result, at: at))
    }

    /// The help room has gone: the editor is this room's again, with what was written there, every language's draft, a Build
    /// project's files as the room left them, and anything drawn there.
    func helpEnded(_ back: HelpHandback) async {
        isHelpOn = false
        helpLink = nil
        if let drafts = back.drafts { self.drafts = drafts }
        if let code = back.code, build == nil { latestCode = code }
        editor.onEvent = { [weak self] event in self?.handleEditorEvent(event) }
        holdsTyping(in: projectFiles?.activeFile ?? "")
        if let scene = back.boardScene { board.adopt(scene: scene) }
        if let build {
            if let files = back.buildFiles { build.files = files }
            await syncFilesFromPage()
            latestCode = build.files.project.files[build.files.entry] ?? ""
            saveDraftInBackground()
        }
    }

    func helpSessionSaved(_ id: String?) {
        if let id, !helpSessions.contains(id) { helpSessions.append(id) }
    }
}
