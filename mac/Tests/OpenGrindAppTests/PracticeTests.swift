import Foundation
import OpenGrindCore
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// A runner that answers at once and remembers which tests each call asked for.
final class RecordingRunner: CodeRunner {
    private let log = Mutex<[(code: String, tests: [String])]>([])
    let passes: Bool

    init(passes: Bool = true) {
        self.passes = passes
    }

    var calls: [(code: String, tests: [String])] { log.withLock { $0 } }

    func availableLanguages() async -> [CodeLanguage] { CodeLanguage.programming }

    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        log.withLock { $0.append((code, tests.map(\.id))) }
        let cases = tests.map {
            CaseResult(testID: $0.id, passed: passes, visible: $0.visible, args: $0.args, expected: $0.expected,
                       actual: passes ? $0.expected : .null)
        }
        return RunResult(status: passes ? .passed : .failed, language: language, cases: cases, wallTimeMs: 3)
    }
}

enum PracticeFixtures {
    /// The app fixture with a hidden test and two hints.
    static func dossier() -> ProblemDossier {
        var dossier = AppFixtures.dossier()
        dossier.tests.append(TestCase(id: "hidden1", args: [[1, 2], 5], expected: false, visible: false))
        dossier.tests.append(TestCase(id: "hidden2", args: [[4, 1], 3], expected: true, visible: false))
        dossier.hints = [
            Hint(level: 2, text: "Look up the partner: x - k or x + k.", when: "has the brute force"),
            Hint(level: 1, text: "What do you know about the values you've passed?", when: "stuck"),
        ]
        return dossier
    }

    @MainActor
    static func model(
        runner: any CodeRunner = RecordingRunner(), store: SessionStore? = nil, clock: ManualClock = ManualClock(),
        handover: PracticeHandover? = nil
    ) -> PracticeModel {
        let model = PracticeModel(
            problem: dossier(), language: .python, isRandom: false, settings: OpenGrindSettings(), runner: runner,
            store: store, clock: clock, handover: handover, appIsDark: false)
        model.codeSource = { nil }
        return model
    }
}

@MainActor
@Suite("Practice")
struct PracticeTests {
    @Test func timerStartsOffThenCountsPausesAndResets() {
        let clock = ManualClock()
        let model = PracticeFixtures.model(clock: clock)
        #expect(!model.timer.isStarted)
        #expect(model.timer.targetMinutes == 33, "the fixture's standard plan: approach + coding + testing")
        clock.advance(by: 30)
        #expect(model.timerElapsed == 0, "the timer is optional: off until started")
        model.startTimer()
        clock.advance(by: 90)
        #expect(model.timerElapsed == 90)
        model.pauseTimer()
        clock.advance(by: 600)
        #expect(model.timerElapsed == 90, "paused time doesn't count")
        model.toggleTimer()
        clock.advance(by: 10)
        #expect(model.timerElapsed == 100)
        model.resetTimer()
        #expect(model.timerElapsed == 0 && !model.timer.isStarted)
        #expect(model.timeTaken.fromTimer == false, "a reset timer leaves the room's time as the attempt's")
        #expect(model.timeTaken.seconds == 730)
    }

    @Test func runRunsEveryTest() async throws {
        let runner = RecordingRunner()
        let model = PracticeFixtures.model(runner: runner)
        model.handleEditorEvent(.change("def has_pair_with_gap(nums, k):\n    return True\n"))
        model.run()
        try await eventually { model.runs == 1 && !model.isRunningCode }
        #expect(runner.calls.last?.tests == ["ex1", "hidden1", "hidden2"])
        #expect(runner.calls.last?.code.contains("return True") == true, "the code on screen, from the change feed")
        #expect(model.lastRun?.examplesTotal == 1 && model.lastRun?.hiddenTotal == 2)
        #expect(model.lastRun?.passedEveryTest == true)
        #expect(model.runSummary?.hiddenCount != nil, "the strip shows the hidden tests")
    }

    @Test func customTestsRunBesideTheRealOnesAndStayOutOfTheVerdict() async throws {
        let runner = RecordingRunner()
        let model = PracticeFixtures.model(runner: runner)
        let bench = try #require(model.customTests)
        let good = bench.add()
        #expect(bench.tests.first?.fields == ["[1,5,3]", "2"], "starts from Example 1")
        let broken = bench.add()
        bench.setField(broken, index: 0, text: "[1,")
        bench.doneEditing()
        model.run()
        try await eventually { model.runs == 1 && !model.isRunningCode }
        await bench.task?.value
        #expect(model.lastResult?.result.cases.map(\.testID) == ["ex1", "hidden1", "hidden2"])
        #expect(model.runSummary?.headline == "All 3 tests passed")
        #expect(model.runLog.count == 1 && model.runRecords.count == 1)
        #expect(model.runRecords.first?.result.cases.contains { CustomTests.isCustom($0.testID) } == false)
        #expect(runner.calls.first?.tests == ["ex1", "hidden1", "hidden2"], "the question's own run has only its own tests")
        #expect(runner.calls.dropFirst().allSatisfy { $0.tests == [good] }, "a test that doesn't read is left out")
        #expect(bench.results[good] != nil && bench.results[broken] == nil)
    }

    @Test func oneRunAtATime() async throws {
        let runner = SlowRunner(delay: .milliseconds(300))
        let model = PracticeFixtures.model(runner: runner)
        model.run()
        model.run()
        model.handleEditorEvent(.run("print('again')"))
        #expect(model.isRunningCode)
        try await eventually { !model.isRunningCode }
        #expect(runner.calls == 1)
        #expect(model.runs == 1)
    }

    @Test func commandReturnInTheEditorRunsEveryTest() async throws {
        let runner = RecordingRunner()
        let model = PracticeFixtures.model(runner: runner)
        model.handleEditorEvent(.run("print('page text')"))
        try await eventually { model.runs == 1 && !model.isRunningCode }
        #expect(runner.calls.map(\.code) == ["print('page text')"])
        #expect(runner.calls.first?.tests == ["ex1", "hidden1", "hidden2"])
    }

    @Test func hintsAreHiddenUntilAskedForAndComeOneAtATimeGentlestFirst() {
        let clock = ManualClock()
        let model = PracticeFixtures.model(clock: clock)
        #expect(model.hintsShown.isEmpty)
        clock.advance(by: 120)
        model.revealNextHint()
        #expect(model.hintsShown.map(\.level) == [1])
        #expect(model.hintsShown.first?.at == 120)
        model.revealNextHint()
        model.revealNextHint()
        #expect(model.hintsShown.map(\.level) == [1, 2], "no more than the dossier has")
        #expect(model.nextHint == nil)
    }

    @Test func showSolutionOpensItInTheProblemPanelAndMarksTheAttempt() {
        let clock = ManualClock()
        let model = PracticeFixtures.model(clock: clock)
        #expect(model.solutionStage == .hidden)
        #expect(!model.solutionOpen)
        clock.advance(by: 90)
        model.openSolution()
        #expect(model.solutionStage == .shown)
        #expect(model.solutionOpen && model.readsSolution, "it opens on the Solution tab")
        #expect(model.solution?.name == "Seen set")
        model.readsSolution = false
        model.hideSolution()
        #expect(!model.solutionOpen && !model.readsSolution)
        #expect(model.solutionStage == .shown, "hiding it doesn't unmark the attempt")
        clock.advance(by: 30)
        model.openSolution()
        #expect(model.solutionOpen && model.readsSolution)
    }

    @Test func finishSavesTheAttemptWithEverythingItRecords() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let clock = ManualClock()
        let model = PracticeFixtures.model(runner: RecordingRunner(passes: false), store: store, clock: clock)
        model.codeSource = { "def has_pair_with_gap(nums, k):\n    return False\n" }
        model.startTimer()
        clock.advance(by: 60)
        model.revealNextHint()
        model.run()
        try await eventually { model.runs == 1 && !model.isRunningCode }
        clock.advance(by: 240)
        model.openSolution()
        clock.advance(by: 60)

        let id = try #require(await model.finish())
        #expect(model.isFinished)
        #expect(await model.finish() == id, "finishing twice saves once")
        let entry = try #require(store.history().first)
        #expect(store.history().count == 1)
        #expect(entry.id == id && entry.isPractice)
        let practice = try #require(entry.practice)
        #expect(practice.timeTaken == 360 && practice.timerUsed)
        #expect(practice.targetMinutes == 33)
        #expect(practice.lastRun?.passed == 0 && practice.lastRun?.total == 3)
        #expect(practice.runEveryTest == true && practice.finalTally == practice.lastRun)
        #expect(practice.lastSubmit == nil && practice.submits == 0)
        #expect(practice.finalCode.contains("return False"))
        #expect(practice.hintsRevealed.map(\.level) == [1])
        #expect(practice.solutionShown && practice.solutionShownAt == 300)
        #expect(entry.record.language == .python && entry.record.problem.id == "pair-gap")
    }

    @Test func anUntouchedAttemptSavesNothing() async {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let model = PracticeFixtures.model(store: store)
        #expect(!model.hasWork)
        #expect(await model.finish() == nil)
        #expect(store.history().isEmpty)
        #expect(model.saveProblem == nil)
    }

    @Test func aHandoverCarriesTheCodeTheTimeAndTheLastRun() {
        let clock = ManualClock(now: 500)
        let run = AppFixtures.run([("ex1", true, true), ("h1", false, false)], status: .failed)
        let handover = PracticeHandover(
            problem: PracticeFixtures.dossier(), isRandom: false, language: .java, code: "class Solution {}",
            elapsed: 754, targetMinutes: 45, interviewSessionID: "2026-10-30-1200-pair-gap-abcdef", lastRun: run)
        let model = PracticeModel(
            problem: handover.problem, language: handover.language, isRandom: false, settings: OpenGrindSettings(),
            runner: RecordingRunner(), store: nil, clock: clock, handover: handover, appIsDark: true)
        #expect(model.latestCode == "class Solution {}")
        #expect(model.language == .java)
        #expect(model.timer.isRunning, "the interview's clock was running")
        #expect(model.timer.targetMinutes == 45, "the interview's length is the target")
        clock.advance(by: 6)
        #expect(model.timerElapsed == 760)
        #expect(model.attemptTime == 760)
        #expect(model.lastRun?.hiddenTotal == 1, "the interview's last run is practice's last run")
        #expect(model.runs == 0)
        #expect(model.continuedFrom == "2026-10-30-1200-pair-gap-abcdef")
        #expect(model.hasWork)
    }
}
