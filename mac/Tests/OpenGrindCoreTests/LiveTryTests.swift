import Foundation
import Synchronization
import Testing
@testable import OpenGrindCore

/// A recorder for tests: answers each request with `answer`, after `gate` when one is set, and keeps what it was asked.
final class FakeRunRecorder: RunRecorder {
    private let asked = Mutex<[[RunRecordRequest]]>([])
    private let answer: @Sendable (RunRecordRequest) -> RunRecordOutcome
    private let accepting: Bool
    let gate: Gate?

    init(gate: Gate? = nil, accepting: Bool = false, answer: @escaping @Sendable (RunRecordRequest) -> RunRecordOutcome) {
        self.gate = gate; self.accepting = accepting; self.answer = answer
    }

    var requests: [[RunRecordRequest]] { asked.withLock { $0 } }

    func canRecord() async -> Bool { true }

    func record(_ requests: [RunRecordRequest], dossier: ProblemDossier) async -> [RunRecordOutcome] {
        asked.withLock { $0.append(requests) }
        if let gate { await gate.wait() }
        return requests.map(answer)
    }

    func accepts(_ actual: JSONValue, expected: JSONValue, args: [JSONValue], dossier: ProblemDossier) async -> Bool {
        accepting || actual == expected
    }
}

/// The board page for tests: answers each call with `answer` and keeps the calls, in order, as JSON.
final class FakeBoardPage: Sendable {
    private let calls = Mutex<[JSONValue]>([])
    private let answer: @Sendable (JSONValue) -> String?

    init(answer: @escaping @Sendable (JSONValue) -> String?) { self.answer = answer }

    var ops: [JSONValue] { calls.withLock { $0 } }
    /// Each call as "op" or "trace forget" or "trace <solution> <test>".
    var said: [String] {
        ops.map { op in
            let name = op["op"]?.stringValue ?? "?"
            if op["forget"] != nil { return "forget" }
            if let run = op["run"] { return "\(name) \(run["solution"]?.stringValue ?? "") \(run["test"]?.stringValue ?? "")" }
            if let cue = op["cue"]?.stringValue { return "\(name) \(cue)" }
            return name
        }
    }

    var call: BoardPageCall {
        { [self] op in
            let data = try! JSONEncoder().encode(BoardRequest(id: "t", op: op))
            let json = try! JSONValue.parse(data)
            calls.withLock { $0.append(json) }
            guard let text = answer(json) else { return nil }
            return try? JSONDecoder().decode(BoardResponse.self, from: Data(text.utf8))
        }
    }
}

final class Done: Sendable { let flag = Mutex(false) }

enum LiveTry {
    /// A trace of `solution` on `test` that returns `result`, or stops with `error`.
    static func trace(_ solution: String, _ test: String, result: JSONValue? = nil, error: String? = nil) -> JSONValue {
        var last: [String: JSONValue] = ["line": 3]
        if let error { last["error"] = .string(error) }
        var t: [String: JSONValue] = ["format": 1, "solution": .string(solution), "test": .string(test), "language": "python",
                                      "entry": "has_pair_with_gap", "frames": [["line": 2], .object(last)]]
        if let result { t["result"] = result }
        return .object(t)
    }

    static let held = #"{"v":1,"id":"t","ok":true,"held":{"solution":"yours","test":"ex1","walk":{"steps":"loop","loop":0},"steps":2,"shows":["nums","variables"]}}"#
    static let ok = #"{"v":1,"id":"t","ok":true}"#

    /// A failing run: ex1 (visible) wrong with false, and a longer visible one wrong too; the hidden one passes.
    static let failing = RunResult(status: .failed, language: .python, cases: [
        CaseResult(testID: "ex1", passed: false, visible: true, args: [[1, 5, 3], 2], expected: true, actual: false, outcome: .wrong),
        CaseResult(testID: "ex2", passed: false, visible: true, args: [[1, 5, 3, 9, 11], 2], expected: true, actual: false, outcome: .wrong),
        CaseResult(testID: "zero-k", passed: true, visible: false, args: [[4, 4], 0], expected: true, actual: true),
    ], wallTimeMs: 40)

    /// The fixture question with a second, longer example, so a code run can fail two tests the learner saw.
    static var dossier: ProblemDossier {
        var d = Fixtures.dossier
        d.tests.insert(TestCase(id: "ex2", args: [[1, 5, 3, 9, 11], 2], expected: true, visible: true), at: 1)
        return d
    }

    static func lessonFacts() throws -> JSONValue {
        let (facts, _) = try workedLines(room: .lesson, needs: { $0.tests }, count: 1)
        return facts
    }

    static func harness(recorder: FakeRunRecorder?, page: FakeBoardPage?, result: RunResult = failing) async throws -> CueHarness {
        let h = try CueHarness(facts: try lessonFacts(), purpose: .learn, mode: .text, recorder: recorder,
                               runner: FakeCodeRunner(result: result), dossier: dossier)
        var client = ClientInfo.current
        for verb in ["run", "step", "try"] where !client.verbs.contains(verb) { client.verbs.append(verb) }
        await h.engine.useBoardClient(client)
        if let page { await h.engine.setBoardPage(page.call) }
        try await h.startThroughIntro()
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return False")
        return h
    }
}

/// Live try, the host's side: the learner's run after a failed code run, try's runs, the record flag in the rights
/// and the sheet, and the board calls they use. The recorder and the page are fakes.
@Suite(.serialized) struct LiveTryTests {
    // MARK: - Which test is recorded

    @Test func theShortestFailingTestTheLearnerSawIsRecorded() {
        guard case .record(let c) = InterviewEngine.yoursPlan(LiveTry.failing, recordable: true) else { Issue.record("no record"); return }
        #expect(c.map(\.testID) == ["ex1", "ex2"], "every failing test seen, up to three, shortest first")
        #expect(InterviewEngine.yoursPlan(LiveTry.failing, recordable: false) == .forget, "another language gets no run and no line")
        #expect(InterviewEngine.yoursPlan(Fixtures.allPassRun, recordable: true) == .forget)
        // No example fails: the hidden test the room shows.
        guard case .record(let hidden) = InterviewEngine.yoursPlan(Fixtures.passingRun, recordable: true) else { Issue.record("no record"); return }
        #expect(hidden.map(\.testID) == ["zero-k"])
        // Every failing test seen ran out of time: none, ranOut, on the first of them.
        let slow = RunResult(status: .timeout, language: .python, cases: [
            CaseResult(testID: "ex1", passed: false, visible: true, args: [[1], 2], expected: true, actual: nil, outcome: .timeout),
        ], wallTimeMs: 40)
        #expect(InterviewEngine.yoursPlan(slow, recordable: true) == .noRun(test: "ex1", why: "ranOut"))
        // A tie goes to the earlier in run order.
        let tie = RunResult(status: .failed, language: .python, cases: [
            CaseResult(testID: "a", passed: false, visible: true, args: [[1], 2], expected: true, actual: false, outcome: .error),
            CaseResult(testID: "b", passed: false, visible: true, args: [[2], 1], expected: true, actual: false, outcome: .wrong),
        ], wallTimeMs: 1)
        guard case .record(let first) = InterviewEngine.yoursPlan(tie, recordable: true) else { Issue.record("no record"); return }
        #expect(first.map(\.testID) == ["a", "b"])
        // At most three, by length of arguments whatever the run order.
        let many = RunResult(status: .failed, language: .python, cases: [[1, 2, 3, 4], [1], [1, 2, 3], [1, 2]].enumerated().map { i, nums in
            CaseResult(testID: "t\(i)", passed: false, visible: true, args: [.array(nums.map { .int(Int64($0)) }), 1], expected: true,
                       actual: false, outcome: .wrong)
        }, wallTimeMs: 1)
        guard case .record(let three) = InterviewEngine.yoursPlan(many, recordable: true) else { Issue.record("no record"); return }
        #expect(three.map(\.testID) == ["t1", "t3", "t2"])
    }

    // MARK: - The learner's run

    @Test func aFailedCodeRunRecordsTheirRunAndTellsTheVoice() async throws {
        let recorder = FakeRunRecorder { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: false), actual: false) }
        let page = FakeBoardPage { op in op["run"] != nil ? LiveTry.held : LiveTry.ok }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        #expect(page.said == ["forget", "trace yours ex1"], "forget goes before the trace of every code run")
        #expect(recorder.requests.count == 1 && recorder.requests[0].map(\.test) == ["ex1", "ex2"], "one call for every test it may send")
        let request = try #require(recorder.requests.first?.first)
        #expect(request.solution == "yours" && request.test == "ex1" && request.stops && request.args == [[1, 5, 3], 2])
        let run = try #require(page.ops.last?["run"])
        #expect(run["args"] == ["nums": [1, 5, 3], "k": 2] && run["expected"] == true && run["walk"] == nil)
        try await h.typed("Why?", replies: "Let's look.")
        let line = "Their code's run, for run yours on ex1: 2 steps, a pass of a loop each (nums, variables). It returns false, and ex1 expects true."
        #expect(h.state(h.talkerRequests.count - 1).contains(line), "\(h.state(h.talkerRequests.count - 1))")
        #expect(await h.engine.yoursForThinker.map(\.line) == [line], "the thinker gets it once, with the run")
    }

    @Test func aRunThatStopsSaysTheError() {
        let held = BoardHeld.Held(solution: "yours", test: "ex1", walk: .init(steps: "call", fn: "go"), steps: 4, shows: ["nums"])
        let line = YoursWords.held(held, trace: LiveTry.trace("yours", "ex1", error: "IndexError: list index out of range"), expected: 10)
        #expect(line == "Their code's run, for run yours on ex1: 4 steps, a call of go each (nums). It stops with IndexError: list index out of range, and ex1 expects 10.")
    }

    @Test func aClassRunSaysACallTheTestMakesEach() {
        let held = BoardHeld.Held(solution: "yours", test: "ex1", walk: .init(steps: "call"), steps: 4, shows: ["calls"])
        let line = YoursWords.held(held, trace: LiveTry.trace("yours", "ex1", result: [nil, 3]), expected: [nil, 2])
        #expect(line?.contains("4 steps, a call the test makes each (calls)") == true, "\(line ?? "")")
    }

    /// A class question: Tally's test, its calls and their inputs.
    static var classDossier: ProblemDossier {
        var d = LiveTry.dossier
        d.signature = .design(DesignSignature(className: "Tally", constructor: [], methods: []))
        d.tests = [TestCase(id: "ex1", args: [["Tally", "add", "total"], [[], [2], []]], expected: [nil, nil, 2], visible: true)]
        return d
    }

    @Test func aClassQuestionIsTriedOnItsTests() async throws {
        let recorder = FakeRunRecorder { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: [nil, nil, 2]), actual: [nil, nil, 2]) }
        let page = FakeBoardPage { op in
            switch op["op"]?.stringValue {
            case "args": #"{"v":1,"id":"t","ok":true,"args":{"cue":"try ex1","ok":true,"solution":"set","test":"ex1","held":false}}"#
            case "trace": #"{"v":1,"id":"t","ok":true,"held":{"solution":"set","test":"ex1","walk":{"steps":"call"},"steps":3,"shows":["calls"]}}"#
            default: LiveTry.ok
            }
        }
        let tried = await InterviewEngine.tryRun("try ex1", page: page.call, recorder: recorder, dossier: Self.classDossier, yours: nil)
        #expect(tried == .ready)
        let stored = Self.classDossier.tests[0]
        #expect(recorder.requests.first?.map(\.args) == [stored.args])
        let run = try #require(page.ops.last?["run"])
        #expect(run["args"] == ["calls": stored.args[0], "inputs": stored.args[1]] && run["expected"] == stored.expected)
    }

    @Test func aClassQuestionIsNotTriedOnGivenValues() async {
        let recorder = FakeRunRecorder { _ in .refused(code: "error", why: "") }
        let page = FakeBoardPage { op in
            op["op"]?.stringValue == "args"
                ? #"{"v":1,"id":"t","ok":true,"args":{"cue":"try calls = 1","ok":true,"solution":"set","test":"given","held":false,"args":{"calls":1}}}"# : LiveTry.ok
        }
        let tried = await InterviewEngine.tryRun("try calls = 1", page: page.call, recorder: recorder, dossier: Self.classDossier, yours: nil)
        #expect(tried == .failed("a class question is tried on its tests"))
        #expect(recorder.requests.isEmpty)
    }

    @Test func aPassingRunOrAnotherLanguageSendsForgetAlone() async throws {
        let recorder = FakeRunRecorder { _ in .refused(code: "error", why: "") }
        let page = FakeBoardPage { _ in LiveTry.ok }
        let h = try await LiveTry.harness(recorder: recorder, page: page, result: Fixtures.allPassRun)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        try await eventually("forget sent") { page.said == ["forget"] }
        #expect(recorder.requests.isEmpty)
        #expect(await h.engine.yoursLineNow == nil)
    }

    @Test func aRefusalOrAnAcceptedAnswerSaysWhyNoRunCame() async throws {
        let refusing = FakeRunRecorder { _ in .refused(code: "too-long", why: "2,000 lines") }
        let page = FakeBoardPage { _ in LiveTry.ok }
        let h = try await LiveTry.harness(recorder: refusing, page: page)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        #expect(await h.engine.yoursLineNow == "Their code has no run to step on ex1: it runs too many lines to step.")
        #expect(page.said == ["forget"])

        let accepting = FakeRunRecorder(accepting: true) { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: true), actual: true) }
        let page2 = FakeBoardPage { _ in LiveTry.ok }
        let h2 = try await LiveTry.harness(recorder: accepting, page: page2)
        await h2.engine.runTests()
        await h2.engine.runNewsTold()
        #expect(await h2.engine.yoursLineNow == "Their code has no run to step on ex1: it gave the expected answer when run again.")
        #expect(page2.said == ["forget"], "a run that passes is not sent")
    }

    @Test func thePageRefusingTheRunSaysThereIsNothingToStep() async throws {
        let recorder = FakeRunRecorder { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: false), actual: false) }
        let page = FakeBoardPage { op in
            op["run"] != nil ? #"{"v":1,"id":"t","ok":true,"held":{"ok":false,"code":"unbound-name","at":"data.run.steps","hint":"nothing to step"}}"# : LiveTry.ok
        }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        #expect(await h.engine.yoursLineNow == "Their code has no run to step on ex1: it runs no loop pass and no repeated call on that test.")
    }

    /// The shortest failing test has nothing to step (a slip that never enters the loop): the next one is sent, after one forget.
    @Test func nothingToStepOnTheShortestTestSendsTheNextOne() async throws {
        let recorder = FakeRunRecorder { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: false), actual: false) }
        let held = #"{"v":1,"id":"t","ok":true,"held":{"solution":"yours","test":"ex2","walk":{"steps":"loop","loop":0},"steps":4,"shows":["nums"]}}"#
        let page = FakeBoardPage { op in
            switch op["run"]?["test"]?.stringValue {
            case "ex1"?: #"{"v":1,"id":"t","ok":true,"held":{"ok":false,"code":"unbound-name","at":"data.run.steps","hint":"nothing to step"}}"#
            case "ex2"?: held
            default: LiveTry.ok
            }
        }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        #expect(page.said == ["forget", "trace yours ex1", "trace yours ex2"])
        #expect(recorder.requests.count == 1)
        #expect(await h.engine.yoursLineNow == "Their code's run, for run yours on ex2: 4 steps, a pass of a loop each (nums). It returns false, and ex2 expects true.")
    }

    /// Another refusal is final: a run the page can't show on the shortest test sends no other.
    @Test func anotherRefusalSendsNoOtherTest() async throws {
        let recorder = FakeRunRecorder { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: false), actual: false) }
        let page = FakeBoardPage { op in
            op["run"] != nil ? #"{"v":1,"id":"t","ok":true,"held":{"ok":false,"code":"too-many","at":"row.strips[].cells","hint":"too wide"}}"# : LiveTry.ok
        }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        #expect(page.said == ["forget", "trace yours ex1"])
        #expect(await h.engine.yoursLineNow?.hasPrefix("Their code has no run to step on ex1") == true)
    }

    /// The screen has the run's result at once; what the models are told of it waits at most 1.5 seconds, and a recording that
    /// lands later is told when it lands.
    @Test func theNewsWaitsAtMostAMomentAndALateRunIsToldWhenItLands() async throws {
        let gate = Gate()
        let recorder = FakeRunRecorder(gate: gate) { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: false), actual: false) }
        let page = FakeBoardPage { op in op["run"] != nil ? LiveTry.held : LiveTry.ok }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        let engine = h.engine
        let result = await engine.runTests()
        let shown = await engine.currentSnapshot().latestRun
        #expect(result != nil && shown == result, "the screen has the result as Run returns")
        try await eventually("recording asked") { !recorder.requests.isEmpty }
        #expect(await engine.testRuns.isEmpty, "the run's news is held from the models")
        #expect(await engine.latestRun == nil)
        try await h.advance(by: 1.5)
        try await eventually("news told") { await engine.testRuns.count == 1 }
        #expect(await engine.latestRun == result)
        #expect(await engine.yoursLineNow == nil)
        gate.open()
        try await eventually("late run told") { await engine.yoursLineNow != nil }
    }

    /// Two code runs in a row while the first's news is held: the models are told of both, in run order.
    @Test func heldNewsIsToldInRunOrder() async throws {
        let gate = Gate()
        let recorder = FakeRunRecorder(gate: gate) { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: false), actual: false) }
        let page = FakeBoardPage { op in op["run"] != nil ? LiveTry.held : LiveTry.ok }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        let engine = h.engine
        await engine.runTests()
        await engine.codeChanged("def has_pair_with_gap(nums, k):\n    return None")
        await engine.runTests()
        #expect(await engine.testRuns.isEmpty)
        try await eventually("first recording asked") { recorder.requests.count == 1 }
        try await h.advance(by: 1.5)
        try await eventually("first told") { await engine.testRuns.count == 1 }
        // The second's hold starts once the first is told, but its recording waits for the first's to end, so the page's calls
        // keep their order; its news still goes when its own hold ends.
        #expect(recorder.requests.count == 1)
        // The second's hold starts on its own after the first is told: time moves until it has ended, so an advance made before
        // its timer was set can't strand it (seen once in a loaded run, 28 Nov).
        try await eventually("second told") {
            if await engine.testRuns.count == 2 { return true }
            try? await h.advance(by: 0.5)
            return false
        }
        let codes = await engine.testRuns.map(\.code)
        #expect(codes == ["def has_pair_with_gap(nums, k):\n    return False", "def has_pair_with_gap(nums, k):\n    return None"], "\(codes)")
        gate.open()
        try await eventually("second recording asked once the first ended") { recorder.requests.count == 2 }
        try await eventually("the second's run sent") { page.said.last == "trace yours ex1" }
        // The first's recording ended after the second code run began: none of it reached the page.
        #expect(page.said == ["forget", "forget", "trace yours ex1"], "\(page.said)")
        #expect(recorder.requests.last?.first?.code == "def has_pair_with_gap(nums, k):\n    return None")
        await engine.runNewsTold()
    }

    @Test func withNoRecorderNothingIsRecordedAndTryIsWithheld() async throws {
        let page = FakeBoardPage { _ in LiveTry.ok }
        let h = try await LiveTry.harness(recorder: nil, page: page)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        #expect(page.said.isEmpty)
        try await h.typed("What if it's 3 and 3?", replies: "Let's try [BOARD try nums = 3 3] that.")
        #expect(await h.drawnTags().isEmpty)
        #expect(h.guardNotes().contains { $0.contains("no-right") && $0.contains("records no run") }, "\(h.guardNotes())")
    }

    // MARK: - try

    @Test func tryOnSaidValuesRecordsTheSolutionAndThenGoes() async throws {
        let recorder = FakeRunRecorder { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: true), actual: true) }
        let page = FakeBoardPage { op in
            switch op["op"]?.stringValue {
            case "args": #"{"v":1,"id":"t","ok":true,"args":{"cue":"try nums = 3 3, k = 0","ok":true,"solution":"set","test":"given","held":false,"args":{"nums":[3,3],"k":0}}}"#
            case "trace": #"{"v":1,"id":"t","ok":true,"held":{"solution":"set","test":"given","walk":{"steps":"loop","loop":0},"steps":1,"shows":["set"]}}"#
            default: LiveTry.ok
            }
        }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        try await h.typed("What if it's 3 and 3, with k 0?", replies: "Let's see [BOARD try nums = 3 3, k = 0] what it does.")
        try await eventually("try drawn") { await h.drawnTags() == ["[BOARD try nums = 3 3, k = 0]"] }
        #expect(page.said == ["args try nums = 3 3, k = 0", "trace set given"], "a try never sends forget")
        let request = try #require(recorder.requests.first)
        #expect(request.map(\.solution) == ["set"] && request[0].test == "given" && request[0].args == [[3, 3], 0] && !request[0].stops)
        #expect(page.ops.last?["run"]?["expected"] == true, "an approach's own answer on given values")
    }

    @Test func tryOnTheirCodeSaysTheFirstSolutionsAnswer() async throws {
        let recorder = FakeRunRecorder { r in
            .recorded(trace: LiveTry.trace(r.solution, r.test, result: r.solution == "yours" ? false : true), actual: r.solution == "yours" ? false : true)
        }
        let page = FakeBoardPage { op in
            switch op["op"]?.stringValue {
            case "args": #"{"v":1,"id":"t","ok":true,"args":{"cue":"try nums = 3 3","ok":true,"solution":"yours","test":"given","held":false,"args":{"nums":[3,3],"k":2}}}"#
            case "trace": LiveTry.held
            default: LiveTry.ok
            }
        }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        await h.engine.runTests()
        await h.engine.runNewsTold()
        try await h.typed("What about 3 and 3?", replies: "Let's see [BOARD try nums = 3 3] yours.")
        try await eventually("try drawn") { await h.drawnTags().contains("[BOARD try nums = 3 3]") }
        let request = try #require(recorder.requests.last)
        #expect(request.map(\.solution) == ["yours", "brute"], "their code, and the first solution for the right answer")
        #expect(request[0].code == "def has_pair_with_gap(nums, k):\n    return False" && request[0].stops)
        #expect(page.ops.last?["run"]?["expected"] == true)
        #expect(!page.said.dropFirst(2).contains("forget"))
    }

    @Test func aTryWithNoRunIsDroppedAndTold() async throws {
        let recorder = FakeRunRecorder { _ in .refused(code: "too-long", why: "") }
        let page = FakeBoardPage { op in
            op["op"]?.stringValue == "args"
                ? #"{"v":1,"id":"t","ok":true,"args":{"cue":"try zero-k","ok":true,"solution":"set","test":"zero-k","held":false}}"# : LiveTry.ok
        }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        try await h.typed("And the other test?", replies: "Let's see [BOARD try zero-k] it.")
        try await eventually("dropped") { h.guardNotes().contains { $0.contains("not-run") } }
        #expect(await h.drawnTags().isEmpty)
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(h.talkerRequests.count - 1).contains("not-run: the run is too long, too big or too deep to step"))
    }

    @Test func aTryThePageRefusesIsToldAsItsRefusal() async throws {
        let recorder = FakeRunRecorder { _ in .refused(code: "error", why: "") }
        let page = FakeBoardPage { op in
            op["op"]?.stringValue == "args"
                ? #"{"v":1,"id":"t","ok":true,"args":{"cue":"try m = 1","ok":false,"code":"bad-target","hint":"m is no parameter"}}"# : LiveTry.ok
        }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        try await h.typed("Say m is 1?", replies: "Let's see [BOARD try m = 1] it.")
        // The args call answers on its own time: the next turn is asked once the refusal is in.
        try await eventually("refused") { await h.engine.tries["try m = 1"].map { $0 != .asking } ?? false }
        try await h.typed("Okay.", replies: "Go on.")
        #expect(await h.drawnTags().isEmpty)
        #expect(h.state(h.talkerRequests.count - 1).contains("bad-target: m is no parameter"))
        #expect(recorder.requests.isEmpty)
    }

    @Test func aTryStillRecordingAtItsWordWaitsAMomentThenDrops() async throws {
        let gate = Gate()
        let recorder = FakeRunRecorder(gate: gate) { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: true), actual: true) }
        let page = FakeBoardPage { op in
            op["op"]?.stringValue == "args"
                ? #"{"v":1,"id":"t","ok":true,"args":{"cue":"try zero-k","ok":true,"solution":"set","test":"zero-k","held":false}}"# : LiveTry.held
        }
        let h = try await LiveTry.harness(recorder: recorder, page: page)
        try await h.typed("And the other test?", replies: "Let's see [BOARD try zero-k] it. [BOARD note \"k\"] Done.")
        try await eventually("recording asked") { !recorder.requests.isEmpty }
        #expect(await h.drawnTags().isEmpty, "the try and the cue after it wait")
        try await h.advance(by: 1.5)
        try await eventually("dropped") { h.guardNotes().contains { $0.contains("not-run") && $0.contains("not ready in time") } }
        try await eventually("the note goes") { await h.drawnTags() == ["[BOARD note \"k\"]"] }
        gate.open()
    }

    @Test func aSavedSessionKeepsNoWrongIdeasCode() {
        var dossier = Fixtures.dossier
        dossier.wrongApproaches = [WrongApproach(id: "one-side", idea: "Look up x + k only.", whyWrong: "It misses x - k.",
                                                 counterexample: "nums 5 3, k 2", probe: "Which side?", referencePython: "def f():\n    pass\n")]
        let saved = dossier.savedForHistory
        #expect(saved.wrongApproaches.map(\.referencePython) == [nil])
        #expect(saved.wrongApproaches.map(\.idea) == dossier.wrongApproaches.map(\.idea))
        #expect(saved.solutionLadder == dossier.solutionLadder, "the approaches keep their code")
    }

    // MARK: - Rights, sheet and prompts

    @Test func tryAndRunsComeOnlyWithTheRecordFlag() throws {
        var client = ClientInfo.current
        client.verbs += ["try"]
        let has = BoardHas(tests: true, estimates: false, figures: false, stages: false)
        #expect(CueRights.verbs(room: .lesson, has: has, policy: .teaching, client: client, records: true).contains("try"))
        #expect(!CueRights.verbs(room: .lesson, has: has, policy: .teaching, client: client).contains("try"))
        #expect(!CueRights.verbs(room: .interview, has: has, policy: .inputsWhenHelpful, client: client, records: true).contains("try"))

        var config = InterviewConfig(dossier: Fixtures.dossier, purpose: .learn, board: BoardData(facts: try LiveTry.lessonFacts()))
        #expect(!CueRights.records(config))
        config.recordsRuns = true
        #expect(CueRights.records(config))
        config.purpose = .interview
        #expect(!CueRights.records(config), "a lesson's only")
        config.purpose = .learn
        var tally = Fixtures.dossier
        tally.signature = .design(DesignSignature(className: "Tally", constructor: [], methods: []))
        config.dossier = tally
        #expect(CueRights.records(config), "a class question's run is its test")
        config.dossier = Fixtures.designDossier
        #expect(!CueRights.records(config), "a system design question has no run")
    }

    @Test func theSheetListsRunAndStepWithNoStoredRunsWhenItRecords() throws {
        guard case .object(var facts) = try LiveTry.lessonFacts() else { return }
        facts["runs"] = []
        let plain = SessionSheet(facts: SheetFacts(json: .object(facts)), room: .lesson, verbs: ClientInfo.unrecordedVerbs)
        #expect(!plain.listedVerbs.contains("run"))
        let recording = SessionSheet(facts: SheetFacts(json: .object(facts)), room: .lesson, verbs: ClientInfo.current.verbs, records: true)
        #expect(recording.listedVerbs.contains("run") && recording.listedVerbs.contains("step"))
        let yours = try PromptLibrary.part("board-runs-yours")
        #expect(try TalkerPrompt.cuesPart(recording).contains(yours))
        #expect(!(try TalkerPrompt.cuesPart(plain).contains(yours)))
        print("board-runs-yours: \(yours.unicodeScalars.count) characters; the lesson part with it: \(try TalkerPrompt.cuesPart(recording).unicodeScalars.count)")
    }

    @Test func aRecordingLessonsPromptsCarryTheRulesForTheirRun() throws {
        var config = InterviewConfig(dossier: Fixtures.dossier, purpose: .learn, board: BoardData(facts: try LiveTry.lessonFacts()))
        let line = try PromptLibrary.part("board-runs-yours-thinker")
        let yours = try PromptLibrary.part("board-runs-yours")
        #expect(!(try TalkerPrompt(config: config).systemPrompt.contains(yours)))
        #expect(!(try ThinkerSession(config: config).systemPrompt.contains(line)))
        config.recordsRuns = true
        #expect(try TalkerPrompt(config: config).systemPrompt.contains(yours))
        #expect(try ThinkerSession(config: config).systemPrompt.contains(line))
    }

    @Test func theThinkerLogsTheirRunAfterTheTestRuns() {
        var update = ThinkerUpdate(reasons: [.testRun], elapsed: 70, totalDuration: 2700, phase: .coding, phaseElapsed: 10, phaseBudget: 0,
                                   hintLevelGiven: 0, newTranscript: [], code: nil, language: .python,
                                   testRuns: [TestRunRecord(at: 65, code: "x", result: LiveTry.failing)])
        update.yours = [(65, "Their code's run, for run yours on ex1: 2 steps.")]
        let lines = update.logLines()
        #expect(lines.last == "[1:05] Their code's run, for run yours on ex1: 2 steps.", "\(lines)")
    }

    // MARK: - The board calls

    @Test func theTraceForgetAndArgsCallsAreWrittenAsTheSchemaSays() throws {
        func json(_ op: BoardRequest.Op) throws -> JSONValue { try JSONValue.parse(JSONEncoder().encode(BoardRequest(id: "7", op: op))) }
        let run = BoardRequest.recordedRun(solution: "yours", test: "ex1", args: ["nums": [1]], expected: 2, trace: ["format": 1])
        #expect(try json(.trace(run: run)) == ["v": 1, "id": "7", "op": "trace", "run": ["solution": "yours", "test": "ex1", "args": ["nums": [1]], "expected": 2, "trace": ["format": 1]]])
        #expect(try json(.forget) == ["v": 1, "id": "7", "op": "trace", "forget": "yours"])
        #expect(try json(.args(cue: "try nums = 4 4")) == ["v": 1, "id": "7", "op": "args", "cue": "try nums = 4 4"])
    }

    @Test func theHeldAndArgsAnswersAreRead() throws {
        func decode(_ text: String) throws -> BoardResponse { try JSONDecoder().decode(BoardResponse.self, from: Data(text.utf8)) }
        let held = try decode(LiveTry.held)
        #expect(held.held == .holds(.init(solution: "yours", test: "ex1", walk: .init(steps: "loop", loop: 0), steps: 2, shows: ["nums", "variables"])))
        let refused = try decode(#"{"v":1,"id":"7","ok":true,"held":{"ok":false,"code":"unbound-name","at":"data.run.steps","hint":"nothing"}}"#)
        #expect(refused.held == .refused(code: "unbound-name", at: "data.run.steps", hint: "nothing"))
        let will = try decode(#"{"v":1,"id":"7","ok":true,"args":{"cue":"try nums = 4 4","ok":true,"solution":"yours","test":"given","held":false,"args":{"nums":[4,4]}}}"#)
        #expect(will.args == .will(cue: "try nums = 4 4", solution: "yours", test: "given", held: false, args: ["nums": [4, 4]]))
        let stored = try decode(#"{"v":1,"id":"7","ok":true,"args":{"cue":"try example-3","ok":true,"solution":"walk","test":"example-3","held":true}}"#)
        #expect(stored.args == .will(cue: "try example-3", solution: "walk", test: "example-3", held: true, args: nil))
        let no = try decode(#"{"v":1,"id":"7","ok":true,"args":{"cue":"try m = 1","ok":false,"code":"bad-target","hint":"no m"}}"#)
        #expect(no.args == .refused(BoardResult(cue: "try m = 1", ok: false, code: "bad-target", hint: "no m")))
        let report = try JSONDecoder().decode(BoardReport.self, from: Data(
            #"{"through":3,"focus":null,"figures":[],"text":"","run":{"solution":"yours","test":"ex1","step":1,"last":2,"text":"Run yours"}}"#.utf8))
        #expect(report.run?.solution == "yours")
        // forget answers with the report: a run of theirs it took off is gone from it.
        let forgot = try decode(#"{"v":1,"id":"7","ok":true,"report":{"through":3,"focus":null,"figures":[],"text":""}}"#)
        #expect(forgot.report != nil && forgot.report?.run == nil)
    }
}
