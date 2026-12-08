import Foundation
import OpenGrindCore
import OpenGrindDossier
import Testing
@testable import OpenGrindSession

@Suite("Local progress")
struct LocalProgressTests {
    static let start = Date(timeIntervalSince1970: 1_800_000_000)

    static func record(_ kind: SessionKind, at date: Date) -> SessionRecord {
        var record = SessionRecord(
            sessionID: UUID(), startedAt: date, problem: SessionProblem(id: "coin-change", title: "Coin Change", difficulty: .medium),
            isRandom: false, language: .python, durationMinutes: 45, strictness: .standard, mode: .text, interviewerName: "Sam",
            candidateName: nil, settings: OpenGrindSettings(), voiceUsed: nil)
        record.kind = kind
        return record
    }

    static func run(passed: Int, of total: Int) -> RunResult {
        RunResult(status: passed == total ? .passed : .failed, language: .python, cases: (0..<total).map { i in
            CaseResult(testID: "t\(i)", passed: i < passed, visible: i == 0, args: [], expected: 1, actual: i < passed ? 1 : 2)
        }, wallTimeMs: 10)
    }

    /// A finished practice attempt; `lastRun` nil when nothing was run.
    static func practice(
        at date: Date, passed: Int? = nil, of total: Int = 3, hints: Int = 0, solutionShown: Bool = false
    ) -> SessionHistoryEntry {
        let tally = passed.map { PracticeRunTally(run(passed: $0, of: total), at: 60) }
        let outcome = PracticeOutcome(
            endedAt: date.addingTimeInterval(600), timeTaken: 600, timerUsed: true, targetMinutes: 25, lastRun: tally, lastSubmit: nil,
            runs: tally == nil ? 0 : 1, submits: 0, finalCode: "def coin_change(coins, amount): ...",
            hintsRevealed: (0..<hints).map { PracticeHint(level: $0 + 1, text: "hint", at: 30) }, solutionShown: solutionShown,
            solutionShownAt: solutionShown ? 300 : nil, continuedFrom: nil)
        return SessionHistoryEntry(
            id: UUID().uuidString, directory: URL(fileURLWithPath: "/tmp"), record: record(.practice, at: date), practice: outcome)
    }

    /// An interview or a Learn session; `complete` false when it never finished saving.
    /// `lastPhase` `.wrapUp` is a lesson that reached its end.
    static func session(
        _ kind: SessionKind, at date: Date, passed: Int? = nil, of total: Int = 3, complete: Bool = true, lastPhase: Phase = .coding
    ) -> SessionHistoryEntry {
        let outcome = complete ? SessionOutcome(
            endedAt: date.addingTimeInterval(1800), endReason: .completed, elapsed: 1800, lastPhase: lastPhase, overall: nil,
            reportError: nil, lastRun: passed.map { TestTally(run(passed: $0, of: total)) }, cost: .empty, latency: .empty) : nil
        return SessionHistoryEntry(id: UUID().uuidString, directory: URL(fileURLWithPath: "/tmp"), record: record(kind, at: date), outcome: outcome)
    }

    func status(_ history: [SessionHistoryEntry], mark: LocalProgress.Mark? = nil) -> QuestionStatus {
        QuestionStatus.from(history: history, mark: mark)
    }

    // MARK: - Status from History

    @Test func nothingYetIsNotStarted() {
        #expect(status([]) == .none)
        #expect(status([Self.session(.interview, at: Self.start, passed: 3, complete: false)]) == .none, "an unfinished session doesn't count")
    }

    @Test func aPracticeRunPassingEveryTestIsSolved() {
        #expect(status([Self.practice(at: Self.start, passed: 3)]) == .solved)
        #expect(status([Self.practice(at: Self.start, passed: 2)]) == .attempted)
        #expect(status([Self.practice(at: Self.start)]) == .attempted, "finished without a run")
        #expect(status([Self.practice(at: Self.start, passed: 0, of: 0)]) == .attempted, "a run with no tests proves nothing")
    }

    @Test func oneSessionCountsAsTheWholeRuleSays() {
        let entries = [
            Self.practice(at: Self.start, passed: 3), Self.practice(at: Self.start, passed: 3, hints: 1), Self.practice(at: Self.start, passed: 1),
            Self.session(.interview, at: Self.start, passed: 3), Self.session(.interview, at: Self.start, passed: 2),
            Self.session(.interview, at: Self.start), Self.session(.learn, at: Self.start),
            Self.session(.learn, at: Self.start, lastPhase: .wrapUp),
        ]
        for entry in entries { #expect(QuestionStatus.of(entry) == status([entry])) }
        #expect(QuestionStatus.of(interviewKind: .learn, lastRun: nil, lastPhase: .wrapUp) == .solvedWithHelp)
        #expect(QuestionStatus.of(interviewKind: .learn, lastRun: nil, lastPhase: .approach) == .attempted)
        #expect(QuestionStatus.of(interviewKind: .interview, lastRun: nil, lastPhase: .wrapUp) == .attempted)
    }

    /// A help session's runs are not an attempt: help ending on a pass beside a failing finish leaves the question attempted.
    @Test func aHelpSessionsRunsNeverCount() {
        let history = [Self.session(.help, at: Self.start, passed: 3), Self.practice(at: Self.start.addingTimeInterval(60), passed: 1)]
        #expect(status(history) == .attempted)
        #expect(status([Self.session(.help, at: Self.start, passed: 3)]) == .none, "help alone, with no practice, marks nothing")
    }

    @Test func aHintOrTheSolutionMakesItSolvedWithHelp() {
        #expect(status([Self.practice(at: Self.start, passed: 3, hints: 1)]) == .solvedWithHelp)
        #expect(status([Self.practice(at: Self.start, passed: 3, solutionShown: true)]) == .solvedWithHelp)
        #expect(status([Self.practice(at: Self.start, passed: 2, hints: 2)]) == .attempted)
        #expect(QuestionStatus.solvedWithHelp.isSolved && QuestionStatus.solved.isSolved)
        #expect(!QuestionStatus.attempted.isSolved && !QuestionStatus.none.isSolved)
    }

    @Test func anOlderAttemptWhoseRunCheckedOnlyTheExamplesIsNotSolved() {
        // Before Run and Submit merged (31 Oct 2026), Run checked the examples only; Submit ran
        // every test. Passing the examples is an attempt; a passing Submit is a solve.
        var examplesOnly = Self.practice(at: Self.start, passed: 1, of: 1)
        examplesOnly.practice?.runEveryTest = nil
        #expect(status([examplesOnly]) == .attempted)

        var submitted = examplesOnly
        submitted.practice?.lastSubmit = PracticeRunTally(Self.run(passed: 3, of: 3), at: 500)
        #expect(status([submitted]) == .solved)

        var failedSubmit = examplesOnly
        failedSubmit.practice?.lastSubmit = PracticeRunTally(Self.run(passed: 2, of: 3), at: 500)
        #expect(status([failedSubmit]) == .attempted)
    }

    @Test func anInterviewWhoseLastRunPassedIsSolved() {
        #expect(status([Self.session(.interview, at: Self.start, passed: 3)]) == .solved)
        #expect(status([Self.session(.interview, at: Self.start, passed: 1)]) == .attempted)
        #expect(status([Self.session(.interview, at: Self.start)]) == .attempted, "no run")
    }

    @Test func aLessonLeftEarlyIsTried() {
        #expect(status([Self.session(.learn, at: Self.start, lastPhase: .intro)]) == .attempted)
        #expect(status([Self.session(.learn, at: Self.start, lastPhase: .approach)]) == .attempted)
        #expect(status([Self.session(.learn, at: Self.start, passed: 2)]) == .attempted, "their code failed a test")
        #expect(status([Self.session(.learn, at: Self.start, complete: false)]) == .none)
    }

    @Test func aLessonThatReachedItsEndIsSolvedWithHelp() {
        #expect(status([Self.session(.learn, at: Self.start, lastPhase: .wrapUp)]) == .solvedWithHelp)
    }

    @Test func aLessonWhoseOwnCodePassedIsSolvedWithHelp() {
        #expect(status([Self.session(.learn, at: Self.start, passed: 3, lastPhase: .coding)]) == .solvedWithHelp)
        #expect(status([Self.session(.learn, at: Self.start, passed: 0, of: 0)]) == .attempted, "a run with no tests proves nothing")
    }

    @Test func theBestSessionCounts() {
        let history = [
            Self.session(.interview, at: Self.start.addingTimeInterval(300), passed: 1),
            Self.practice(at: Self.start.addingTimeInterval(200), passed: 3),
            Self.session(.learn, at: Self.start.addingTimeInterval(100), lastPhase: .wrapUp),
        ]
        #expect(status(history) == .solved, "a later failed attempt doesn't undo a solve")
        #expect(status([history[0], history[2]]) == .solvedWithHelp)
    }

    @Test func aNewerManualMarkWinsAnOlderOneDoesnt() {
        let history = [Self.practice(at: Self.start, passed: 3)]
        let newer = LocalProgress.Mark(status: .attempted, at: Self.start.addingTimeInterval(60))
        let older = LocalProgress.Mark(status: .attempted, at: Self.start.addingTimeInterval(-60))
        #expect(status(history, mark: newer) == .attempted, "marked by hand after the session")
        #expect(status(history, mark: older) == .solved, "the session after the mark wins")
        #expect(status([], mark: older) == .attempted, "with no sessions, the mark is all there is")
        #expect(status([], mark: .init(status: .solved, at: Self.start)) == .solved)
        // An unfinished session doesn't make a mark stale.
        let unfinished = [Self.session(.interview, at: Self.start.addingTimeInterval(120), complete: false)]
        #expect(status(unfinished, mark: newer) == .attempted)
    }

    /// A lesson came back as Solved with help over the person's own mark after a failed practice: a session that does no
    /// better than the mark leaves it, and a session before the mark never counts against it.
    @Test func aMarkStandsUntilALaterSessionDoesBetter() {
        let lesson = Self.session(.learn, at: Self.start, lastPhase: .wrapUp)
        let mark = LocalProgress.Mark(status: .attempted, at: Self.start.addingTimeInterval(60))
        let failed = Self.practice(at: Self.start.addingTimeInterval(120), passed: 1)
        #expect(status([lesson, failed], mark: mark) == .attempted, "a session after the mark that does no better keeps it")
        let helped = Self.practice(at: Self.start.addingTimeInterval(120), passed: 3, hints: 1)
        #expect(status([lesson, helped], mark: .init(status: .solvedWithHelp, at: Self.start.addingTimeInterval(60))) == .solvedWithHelp)
        #expect(status([lesson, helped], mark: .init(status: .solved, at: Self.start.addingTimeInterval(60))) == .solved,
            "a later session that does worse doesn't take a Solved mark down")
    }

    @Test func aLaterSessionThatDoesBetterThanTheMarkWins() {
        let mark = LocalProgress.Mark(status: .attempted, at: Self.start)
        #expect(status([Self.practice(at: Self.start.addingTimeInterval(60), passed: 3)], mark: mark) == .solved)
        #expect(status([Self.session(.learn, at: Self.start.addingTimeInterval(60), lastPhase: .wrapUp)], mark: mark) == .solvedWithHelp)
    }

    // MARK: - The file

    @Test func theStoreRoundTrips() throws {
        let temp = TemporaryDirectory()
        let store = LocalProgressStore(file: temp.url.appending(path: "nested/progress.json"))
        #expect(store.load() == LocalProgress(), "no file yet: a fresh start")

        var progress = LocalProgress()
        progress.marks["coin-change"] = .init(status: .solvedWithHelp, at: Self.start)
        progress.myLists = [CatalogLists.List(
            id: "mine-1", name: "Before the onsite", kind: .mine, description: "",
            groups: [.init(name: "Warm-up", items: [.init(id: "coin-change"), .init(id: "trapping-rain-water", tier: .stretch)])])]
        progress.pinnedLists = ["mine-1"]
        progress.pinnedCompanies = ["google"]
        progress.savedExperiences = [7, 5]
        progress.helpfulExperiences = [7]
        progress.reportedExperiences = [9]
        progress.myPosts = [.init(experience: Experience(
            id: 11, company: "google", date: Self.start, precision: "month", name: nil, postedAt: Self.start,
            rounds: [.init(position: 1, kind: "coding", questions: [.init(id: "coin-change"), .init(title: "Robot on a grid")])]),
            status: "held")]
        progress.taps = [.init(question: "coin-change", company: "google", month: "2026-10", round: "coding", at: Self.start)]
        var draft = ShareDraft()
        draft.company = "google"
        draft.date = Self.start
        draft.anonymous = false
        draft.shownName = "ada"
        progress.draft = draft
        progress.goal = .init(title: "Onsite", date: Self.start.addingTimeInterval(86_400 * 30), company: "google")
        progress.lastList = "blind-75"

        try store.save(progress)
        #expect(store.load() == progress)
        #expect(progress.savedPosts == [5, 7])

        // A damaged file reads as a fresh start rather than failing.
        try Data("{ broken".utf8).write(to: store.file)
        #expect(store.load() == LocalProgress())
    }

    @Test func aFreshStartPinsNothing() {
        let fresh = LocalProgress()
        #expect(fresh.pinnedLists.isEmpty)
        #expect(fresh.marks.isEmpty && fresh.myLists.isEmpty && fresh.draft == nil)
        var picked = ShareDraft()
        picked.role = "Software Engineer"
        picked.level = "SDE II"
        picked.family = "software"
        picked.band = "mid"
        picked.leaveLadder()
        #expect(picked.role.isEmpty && picked.level.isEmpty && picked.family == nil && picked.band == nil, "one company's ladder doesn't reach another's post")
        var typed = ShareDraft()
        typed.role = "Data Engineer"
        typed.leaveLadder()
        #expect(typed.role == "Data Engineer", "what you typed stays")
        #expect(ShareDraft().isEmpty)
        var draft = ShareDraft()
        draft.rounds[0].notes = "two coding rounds"
        #expect(!draft.isEmpty)
    }
}
