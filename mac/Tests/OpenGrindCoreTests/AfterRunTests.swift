import Foundation
import Testing
@testable import OpenGrindCore

/// Learn's answer to a code run: the teacher speaks at the first opening after a run, once;
/// a failed run whose run of theirs the page holds asks for it on the board; the learner writing a reply or back in their code
/// keeps the floor; an interview stays silent. The recorder and the page are fakes.
@Suite(.serialized) struct AfterRunTests {
    static let passedWords = "Their run just passed every test"
    static let failedWords = "Their run just failed (the event line"
    static let yoursWords = "put it up in this reply with run yours"

    /// Every test of the lesson's question passes.
    static let passing = RunResult(status: .passed, language: .python, cases: LiveTry.dossier.tests.map {
        CaseResult(testID: $0.id, passed: true, visible: $0.visible, args: $0.args, expected: $0.expected, actual: $0.expected)
    }, wallTimeMs: 40)

    /// A report with the learner's run on the board, as the page answers a cue that put it up.
    static let yoursOnBoard = BoardReport(through: 1, focus: "yours", figures: [], text: "",
                                          run: .init(solution: "yours", test: "ex1", step: 0, last: 2, text: "Run yours on ex1"))

    static func harness(result: RunResult = LiveTry.failing, purpose: SessionPurpose = .learn) async throws -> (CueHarness, FakeBoardPage) {
        let recorder = FakeRunRecorder { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: false), actual: false) }
        let page = FakeBoardPage { op in op["run"] != nil ? LiveTry.held : LiveTry.ok }
        if purpose == .learn { return (try await LiveTry.harness(recorder: recorder, page: page, result: result), page) }
        let h = try CueHarness(facts: try LiveTry.lessonFacts(), purpose: purpose, mode: .text, runner: FakeCodeRunner(result: result),
                               dossier: LiveTry.dossier)
        try await h.startThroughIntro()
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return False")
        return (h, page)
    }

    /// The directives of the talker's request `i`.
    static func directives(_ h: CueHarness, _ i: Int) -> String {
        let state = h.state(i)
        guard let at = state.range(of: "Directives (do these now):") else { return "" }
        return String(state[at.upperBound...])
    }

    @Test func aFailedRunIsAnsweredOnceWithTheirRunOnTheBoard() async throws {
        let (h, _) = try await Self.harness()
        await h.engine.runTests()
        await h.engine.runNewsTold()
        let before = h.talkerRequests.count
        h.talker.enqueue("It returned false on ex1. [BOARD run yours] What will the first pass do?")
        try await h.advance(by: 3)
        try await eventually("the teacher answered the run") {
            let run = await h.engine.run
            return h.talkerRequests.count == before + 1 && run == nil
        }
        let asked = Self.directives(h, before)
        #expect(asked.contains(Self.failedWords) == false && asked.contains(Self.yoursWords), "\(asked)")
        // Once: no second unprompted reply, and their next turn carries no run directive.
        try await h.advance(by: 20)
        #expect(h.talkerRequests.count == before + 1)
        try await h.typed("Hmm, the first pass?", replies: "Yes, what happens there?")
        #expect(!Self.directives(h, before + 1).contains("Their run just"))
    }

    @Test func aFullPassIsAcknowledgedAndTheLessonMovesOn() async throws {
        let (h, page) = try await Self.harness(result: Self.passing)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        let before = h.talkerRequests.count
        h.talker.enqueue("All passing. What does it cost?")
        try await h.advance(by: 3)
        try await eventually("the teacher answered the run") { h.talkerRequests.count == before + 1 }
        #expect(Self.directives(h, before).contains(Self.passedWords), "\(h.state(before))")
        #expect(page.said == ["forget"])
    }

    @Test func aFailedRunWithNoRunOfTheirsPointsAtTheFailure() async throws {
        let (h, _) = try await Self.harness()
        await h.engine.runTests()
        await h.engine.runNewsTold()
        // Their run is already on the board: a pointer, not run yours again.
        await h.engine.boardReport(Self.yoursOnBoard)
        let before = h.talkerRequests.count
        h.talker.enqueue("Look at ex1: what came back?")
        try await h.advance(by: 3)
        try await eventually("the teacher answered the run") { h.talkerRequests.count == before + 1 }
        let asked = Self.directives(h, before)
        #expect(asked.contains(Self.failedWords) && !asked.contains(Self.yoursWords), "\(asked)")
    }

    @Test func aReplyBeingWrittenKeepsTheFloorAndItsTurnCarriesTheRun() async throws {
        let (h, _) = try await Self.harness()
        await h.engine.runTests()
        await h.engine.runNewsTold()
        let before = h.talkerRequests.count
        try await h.advance(by: 1)
        await h.engine.draftActivity()
        try await h.advance(by: 4)
        await h.engine.draftActivity()
        try await h.advance(by: 4)
        #expect(h.talkerRequests.count == before, "nothing said while they write")
        try await h.typed("Why does mine fail?", replies: "[BOARD run yours] Let's watch it.")
        #expect(Self.directives(h, before).contains(Self.yoursWords))
        try await h.advance(by: 20)
        #expect(h.talkerRequests.count == before + 1, "answered once")
    }

    @Test func backInTheirCodeTheyKeepTheFloorAndTheOldRunGoes() async throws {
        let (h, page) = try await Self.harness()
        await h.engine.runTests()
        await h.engine.runNewsTold()
        try await eventually("their run held") { await h.engine.yoursHeld != nil }
        let before = h.talkerRequests.count
        try await h.advance(by: 1)
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return True")
        try await h.advance(by: 10)
        #expect(h.talkerRequests.count == before, "nothing said while they fix it")
        try await eventually("the page let go of their run") { page.said == ["forget", "trace yours ex1", "forget"] }
        #expect(await h.engine.yoursHeld == nil)
        #expect(await h.engine.yoursLineNow == nil)
        // Their turn still answers the run, now with no run of theirs to put up.
        try await h.typed("Is that better?", replies: "Run it and see.")
        let asked = Self.directives(h, before)
        #expect(asked.contains(Self.failedWords) && !asked.contains(Self.yoursWords), "\(asked)")
    }

    /// The page takes their run off the board on forget and answers with its report, which the models' board line then follows.
    @Test func anEditTakesTheirRunOffTheBoard() async throws {
        let recorder = FakeRunRecorder { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: false), actual: false) }
        let cleared = #"{"v":1,"id":"t","ok":true,"report":{"through":1,"focus":null,"figures":[],"text":""}}"#
        let page = FakeBoardPage { op in op["run"] != nil ? LiveTry.held : op["forget"] != nil ? cleared : LiveTry.ok }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        await h.engine.boardReport(Self.yoursOnBoard)
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return True")
        try await eventually("the page's report has no run") { await h.engine.boardReportLatest?.run == nil }
        #expect(page.said == ["forget", "trace yours ex1", "forget"])
        // An edit with nothing of theirs held sends nothing more.
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return None")
        try await h.advance(by: 1)
        #expect(page.said.count == 3)
    }

    /// Run 2 starts before run 1's reaction is said: nothing is said about run 1, and the reply that comes answers run 2.
    @Test func aNewRunSupersedesTheReactionToTheOneBefore() async throws {
        let recorder = FakeRunRecorder { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: false), actual: false) }
        let page = FakeBoardPage { op in op["run"] != nil ? LiveTry.held : LiveTry.ok }
        let runner = FakeCodeRunner(result: LiveTry.failing)
        let h = try CueHarness(facts: try LiveTry.lessonFacts(), purpose: .learn, mode: .text, recorder: recorder, runner: runner,
                               dossier: LiveTry.dossier)
        var client = ClientInfo.current
        for verb in ["run", "step", "try"] where !client.verbs.contains(verb) { client.verbs.append(verb) }
        await h.engine.useBoardClient(client)
        await h.engine.setBoardPage(page.call)
        try await h.startThroughIntro()
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return False")
        await h.engine.runTests()
        await h.engine.runNewsTold()
        let before = h.talkerRequests.count
        try await h.advance(by: 1)
        // Run 2, held in the runner past the moment run 1's reaction was due.
        let gate = Gate()
        runner.setResult(Self.passing)
        runner.hold(nextCalls: [gate])
        let second = Task { await h.engine.runTests() }
        try await eventually("run 2 started") { await h.engine.runReaction == nil }
        try await h.advance(by: 4)
        #expect(h.talkerRequests.count == before, "nothing said about run 1 while run 2 runs")
        gate.open()
        _ = await second.value
        await h.engine.runNewsTold()
        h.talker.enqueue("All passing now. What does it cost?")
        try await h.advance(by: 3)
        try await eventually("run 2 answered") { h.talkerRequests.count == before + 1 }
        let asked = Self.directives(h, before)
        #expect(asked.contains(Self.passedWords) && !asked.contains("Their run just failed"), "\(asked)")
    }

    /// A heard reply clears only the reaction to the run it carried.
    @Test func aReplyToAnOlderRunLeavesTheNewerReaction() async throws {
        let (h, _) = try await Self.harness()
        await h.engine.runTests()
        await h.engine.runNewsTold()
        await h.engine.runTests()
        await h.engine.runNewsTold()
        let current = try #require(await h.engine.runReaction)
        await h.engine.runAnswered(by: [.ranTests(passed: false, yours: false, run: current.id - 1)])
        #expect(await h.engine.runReaction == current)
        await h.engine.runAnswered(by: [.ranTests(passed: false, yours: false, run: current.id)])
        #expect(await h.engine.runReaction == nil)
    }

    @Test func aWaitAnswersTheRun() async throws {
        let (h, _) = try await Self.harness()
        await h.engine.runTests()
        await h.engine.runNewsTold()
        let before = h.talkerRequests.count
        h.talker.enqueue("[WAIT]")
        try await h.advance(by: 3)
        try await eventually("asked") {
            let run = await h.engine.run
            return h.talkerRequests.count == before + 1 && run == nil
        }
        try await h.advance(by: 20)
        #expect(h.talkerRequests.count == before + 1)
        #expect(await h.engine.runReaction == nil)
    }

    @Test func anInterviewWatchesRunsInSilence() async throws {
        let (h, _) = try await Self.harness(purpose: .interview)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        let before = h.talkerRequests.count
        try await h.advance(by: 10)
        #expect(h.talkerRequests.count == before)
        try await h.typed("Hmm.", replies: "Take your time.")
        #expect(!Self.directives(h, before).contains("Their run just"))
    }
}
