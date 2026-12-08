import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// An online assessment's run: the two clocks on a fake clock, each part handed in once, and what the rooms and History show.
@MainActor
@Suite("Online assessment")
struct AssessmentRunTests {
    /// A run whose hand-ins only count.
    final class Counts {
        var part1 = 0
        var part2 = 0
    }

    static func run(_ clock: ManualClock, counts: Counts) -> AssessmentRun {
        let run = AssessmentRun(language: .python, clock: clock)
        run.handInPart1 = { counts.part1 += 1; return true }
        run.endPart2 = { counts.part2 += 1; return true }
        return run
    }

    @Test func part1AtZeroJudgesAndSavesOnce() async {
        let clock = ManualClock()
        let counts = Counts()
        let run = Self.run(clock, counts: counts)
        run.begin()
        #expect(run.remaining == 45 * 60)
        clock.advance(by: 44 * 60)
        #expect(run.remaining == 60)
        let timer = run.timer
        clock.advance(by: 60)
        await timer?.value
        #expect(counts.part1 == 1)
        #expect(run.stage == .between)
        await run.submitPart1()
        #expect(counts.part1 == 1, "handed in once")
    }

    @Test func earlySubmitDoesTheSame() async {
        let clock = ManualClock()
        let counts = Counts()
        let run = Self.run(clock, counts: counts)
        run.begin()
        clock.advance(by: 10 * 60)
        let timer = run.timer
        await run.submitPart1()
        #expect(counts.part1 == 1)
        #expect(run.stage == .between)
        clock.advance(by: 60 * 60)
        await timer?.value
        #expect(counts.part1 == 1, "the clock's hand-in doesn't come too")
    }

    @Test func part2sClockDoesntRunOnTheBetweenCard() async {
        let clock = ManualClock()
        let counts = Counts()
        let run = Self.run(clock, counts: counts)
        run.begin()
        await run.submitPart1()
        clock.advance(by: 3 * 60 * 60)
        #expect(run.stage == .between)
        #expect(run.remaining == 60 * 60)
        #expect(run.timer == nil)
        run.startPart2()
        #expect(run.remaining == 60 * 60, "unused part 1 time isn't carried over, and the gap isn't counted")
        clock.advance(by: 30 * 60)
        #expect(run.remaining == 30 * 60)
    }

    @Test func part2AtZeroSubmitsAndSaves() async {
        let clock = ManualClock()
        let counts = Counts()
        let run = Self.run(clock, counts: counts)
        run.begin()
        await run.submitPart1()
        run.startPart2()
        let timer = run.timer
        clock.advance(by: 60 * 60)
        await timer?.value
        #expect(counts.part2 == 1)
        #expect(run.stage == .ended)
        await run.endAssessment()
        #expect(counts.part2 == 1, "ended once")
    }

    @Test func handingInPart1JudgesEveryTestAndSavesItsRun() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let runner = RecordingRunner(passes: false)
        let run = AssessmentRun(language: .python, clock: ManualClock())
        let model = PracticeModel(
            problem: PracticeFixtures.dossier(), language: .python, isRandom: true, settings: OpenGrindSettings(), runner: runner,
            store: store, clock: ManualClock(), appIsDark: false, assessment: run)
        model.codeSource = { "def f(): pass" }
        let id = try #require(await model.handInAssessmentPart())
        #expect(runner.calls.count == 1)
        #expect(runner.calls[0].tests.contains("hidden1"), "every test, hidden ones included")
        let saved = try store.load(id: id)
        #expect(saved.entry.record.run == run.mark(part: 1))
        #expect(saved.entry.record.run?.minutes == 45)
        #expect(saved.entry.practice?.targetMinutes == 45)
        #expect(await model.handInAssessmentPart() == id, "once")
        #expect(runner.calls.count == 1)
    }

    @Test func leavingInPart1SavesPart1Only() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let run = AssessmentRun(language: .python, clock: ManualClock())
        let model = PracticeModel(
            problem: PracticeFixtures.dossier(), language: .python, isRandom: true, settings: OpenGrindSettings(), runner: RecordingRunner(),
            store: store, clock: ManualClock(), appIsDark: false, assessment: run)
        model.codeSource = { nil }
        run.begin()
        #expect(await model.leaveRequest() == .ask(.assessment), "Back asks once, even with nothing typed")
        run.stop()
        _ = await model.finish()
        let history = store.history()
        #expect(history.count == 1, "part 1 as it stood; part 2 never started")
        #expect(history.first?.record.run?.part == 1)
        #expect(history.first?.practice?.runs == 0, "saved as it is, not judged")
        let rows = AssessmentRunRows.rows(history)
        guard case .run(_, let part1, let part2)? = rows.first else { Issue.record("one run row"); return }
        #expect(part1 != nil && part2 == nil)
        #expect(AssessmentRunRows.line(part2) == "Not started")
    }

    @Test func hintsSolutionAndAskSamArentOffered() {
        let run = AssessmentRun(language: .python, clock: ManualClock())
        let model = PracticeModel(
            problem: PracticeFixtures.dossier(), language: .python, isRandom: true, settings: OpenGrindSettings(), runner: RecordingRunner(),
            store: nil, clock: ManualClock(), appIsDark: false, assessment: run)
        #expect(model.hints.isEmpty)
        #expect(model.nextHint == nil)
        model.openSolution()
        #expect(model.solutionStage == .hidden && !model.solutionOpen)
        #expect(!model.acceptsHelp)
        #expect(model.timer.targetMinutes == 45)
        #expect(!model.statementProblem.isIdentityHidden, "the room names its question; only the sheet hides it")
        // The same question outside a run has all three.
        let plain = PracticeFixtures.model()
        #expect(!plain.hints.isEmpty)
    }

    @Test func aFailedPart1SaveKeepsTheRoom() async {
        let clock = ManualClock()
        var saves = 0
        let run = AssessmentRun(language: .python, clock: clock)
        run.handInPart1 = { saves += 1; return saves > 1 }
        run.begin()
        let timer = run.timer
        clock.advance(by: 45 * 60)
        await timer?.value
        #expect(run.stage == .part1, "the save failed: no between card")
        #expect(run.timer == nil, "the clock doesn't hand in again")
        await run.submitPart1()
        #expect(run.stage == .between)
        #expect(saves == 2)
    }

    @Test func aRunLeftEndedStaysEnded() async {
        let run = AssessmentRun(language: .python, clock: ManualClock())
        run.handInPart1 = { [weak run] in run?.stop(); return true }
        run.begin()
        await run.submitPart1()
        #expect(run.stage == .ended)
    }

    /// A runner whose first call waits until it is let go, as a slow run does.
    final class GatedRunner: CodeRunner, @unchecked Sendable {
        private let inner = RecordingRunner(passes: true)
        private let gate = AsyncStream<Void>.makeStream()
        private var first = true
        var calls: [(code: String, tests: [String])] { inner.calls }

        func release() { gate.continuation.yield() }
        func availableLanguages() async -> [CodeLanguage] { CodeLanguage.programming }
        func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
            if first {
                first = false
                for await _ in gate.stream { break }
            }
            return await inner.run(code: code, language: language, dossier: dossier, tests: tests)
        }
    }

    @Test func handingInWaitsForARunGoingThenJudges() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let runner = GatedRunner()
        let run = AssessmentRun(language: .python, clock: ManualClock())
        let model = PracticeModel(
            problem: PracticeFixtures.dossier(), language: .python, isRandom: true, settings: OpenGrindSettings(), runner: runner,
            store: store, clock: ManualClock(), appIsDark: false, assessment: run)
        model.codeSource = { "def f(): pass" }
        model.run()
        #expect(model.isRunningCode)
        let handIn = Task { await model.handInAssessmentPart() }
        try await eventually("the hand-in is waiting on the run") { model.codeTask != nil }
        runner.release()
        let id = try #require(await handIn.value)
        #expect(runner.calls.count == 2, "the run in flight, then the hand-in's own judging")
        let saved = try store.load(id: id)
        #expect(saved.entry.practice?.runs == 2, "the late result isn't lost")
        #expect(saved.entry.practice?.lastRun?.passedEveryTest == true)
    }

    @Test func twoPartsMakeOneRow() {
        let id = UUID()
        func entry(_ name: String, part: Int?, at seconds: TimeInterval) -> SessionHistoryEntry {
            var record = SessionRecord.practice(
                startedAt: Date(timeIntervalSince1970: seconds), problem: AppFixtures.dossier(), isRandom: true, language: .python,
                targetMinutes: 45, candidateName: nil, settings: OpenGrindSettings())
            record.run = part.map { AssessmentRunMark(id: id, part: $0, minutes: $0 == 1 ? 45 : 60) }
            let practice = PracticeOutcome(
                endedAt: Date(), timeTaken: 38 * 60, timerUsed: false, targetMinutes: 45, lastRun: nil, lastSubmit: nil, runs: 0, submits: 0,
                finalCode: "", hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
            return SessionHistoryEntry(id: name, directory: URL(filePath: "/tmp/\(name)"), record: record, outcome: nil, practice: practice)
        }
        // Newest first, as History reads them: part 2, another session, part 1.
        let rows = AssessmentRunRows.rows([entry("p2", part: 2, at: 300), entry("other", part: nil, at: 200), entry("p1", part: 1, at: 100)])
        #expect(rows.count == 2)
        guard case .run(let runID, let part1, let part2) = rows[0] else { Issue.record("the run first"); return }
        #expect(runID == id && part1?.id == "p1" && part2?.id == "p2")
        #expect(rows[1].id == "other")
        #expect(AssessmentRunRows.line(part1) == "\(AppFixtures.dossier().title) · Not run · 38 of 45 min")
        #expect(AssessmentRunRows.line(part2).hasSuffix("38 of 60 min"), "the part's own minutes")
        // The row's title opens the run's page, which reads both parts: neither ran its tests, so neither is counted.
        #expect(HistoryPage(token: rows[0].id) == .run(id))
        let page = AssessmentRunData.make(part1: part1, part2: part2, attempt: nil, reviewed: false)
        #expect(page.headline == "No tests judged")
        #expect(page.line == "Part 1 wasn't submitted, so nothing in it was judged. Part 2 wasn't submitted, so nothing in it was judged.")
        #expect(page.parts.map(\.minutesUsed) == [38, 38] && page.allowedMinutes == 105)
    }

    @Test(.enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func drawsFromEveryQuestionWhateverExploreShows() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        // Explore on DSA alone: the app tasks are off its list, and still part 2's pool.
        app.exploreScreenModel().show(category: "dsa")
        #expect(app.visibleProblems.allSatisfy { !AppModel.isAssessmentApp($0) })
        #expect(app.canStartAssessmentRun())
        let pick = try #require(app.pickAssessmentRun())
        #expect(AppModel.isAssessmentCoding(pick.part1) && AppModel.isAssessmentApp(pick.part2))
    }
}
