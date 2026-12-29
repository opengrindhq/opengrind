import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// The JavaScript recorder, on small code written for these tests, under the runner's sandbox.
@Suite("Trace recorder, JavaScript", .serialized)
struct TraceRecorderJavaScriptTests {
    let recorder = TraceRecorder(runner: sharedRunner, limits: .forTests)
    let dossier = makeDossier("total", function("total", [("nums", "list<int>")], returns: "int"))
    let nums: [JSONValue] = [.array([.int(1), .int(2), .int(3)])]

    static let correct = "function total(nums) {\n    let s = 0;\n    for (const x of nums) {\n        s += x;\n    }\n    return s;\n}\n"
    /// An off-by-one: the loop stops one short, so [1, 2, 3] gives 3, not 6.
    static let offByOne = "function total(nums) {\n    let s = 0;\n    for (let i = 0; i < nums.length - 1; i++) {\n        s += nums[i];\n    }\n    return s;\n}\n"
    /// Reads one past the end, and undefined has no method, so it throws at the last pass.
    static let raises = "const total = (nums) => {\n    let s = 0;\n    for (let i = 0; i <= nums.length; i++) {\n        s += nums[i].valueOf();\n    }\n    return s;\n};\n"

    func request(_ code: String, solution: String = "yours", stops: Bool = false) -> RunRecordRequest {
        RunRecordRequest(code: code, language: .javascript, solution: solution, test: "example-2", args: nums, stops: stops)
    }

    func frames(_ trace: JSONValue) -> [JSONValue] { trace["frames"]?.arrayValue ?? [] }

    @Test func canRecordWhenThereIsANodeWithItsInspector() async throws {
        try await requireInstalled(.javascript)
        #expect(await recorder.canRecord(.javascript))
    }

    @Test func aCorrectSolutionIsRecordedWithItsAnswer() async throws {
        try await requireInstalled(.javascript)
        let outcomes = await recorder.record([request(Self.correct)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(6))
        #expect(trace["result"] == .int(6))
        #expect(trace["solution"] == .string("yours") && trace["test"] == .string("example-2"))
        #expect(trace["entry"] == .string("total") && trace["language"] == .string("javascript"))
        let all = frames(trace)
        #expect(all.first?["enter"]?["text"] == .string("total([1, 2, 3])"))
        #expect(all.filter { $0["loop"] != nil }.compactMap { $0["loop"] } == [.int(0), .int(1), .int(2)])
        #expect(all.last?["exit"] == .int(6) && all.last?["line"] == .int(6))
        #expect(all.allSatisfy { $0["error"] == nil })
    }

    @Test func anOffByOneIsRecordedWithTheWrongAnswerItGave() async throws {
        try await requireInstalled(.javascript)
        let outcomes = await recorder.record([request(Self.offByOne)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(3))
        #expect(trace["result"] == .int(3))
        #expect(frames(trace).filter { $0["loop"] != nil }.count == 2)   // two passes, not three
        #expect(trace["roles"]?["total"]?["index"]?["i"] == .array([.string("nums")]))
    }

    @Test func aRunThatThrowsKeepsItsTraceUpToTheErrorWhenAsked() async throws {
        try await requireInstalled(.javascript)
        let outcomes = await recorder.record([request(Self.raises, stops: true)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == nil)
        #expect(trace["result"] == nil)
        let last = try #require(frames(trace).last)
        #expect(last["error"] == .string("TypeError: Cannot read properties of undefined (reading 'valueOf')"))
        #expect(last["line"] == .int(4))
        #expect(frames(trace).dropLast().allSatisfy { $0["error"] == nil })
        #expect(frames(trace).allSatisfy { $0["exit"] == nil })
    }

    @Test func aRunThatThrowsWithoutStopsIsRefused() async throws {
        try await requireInstalled(.javascript)
        let outcomes = await recorder.record([request(Self.raises)], dossier: dossier)
        guard case .refused(let code, let why)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(code == "error")
        #expect(why.contains("TypeError"))
    }

    @Test func everyRequestOfACallIsAnsweredInOrder() async throws {
        try await requireInstalled(.javascript)
        let started = ContinuousClock.now
        let outcomes = await recorder.record(
            [request(Self.offByOne), request(Self.raises), request(Self.correct, solution: "running-sum")], dossier: dossier)
        let elapsed = ContinuousClock.now - started
        #expect(outcomes.count == 3)
        guard case .recorded(_, let first) = outcomes[0], case .refused("error", _) = outcomes[1],
              case .recorded(let third, let last) = outcomes[2] else { Issue.record("\(outcomes)"); return }
        #expect(first == .int(3) && last == .int(6))
        #expect(third["solution"] == .string("running-sum"))
        withinBudget(elapsed < .seconds(2), "\(elapsed)")
    }

    @Test func aCallWithPythonAndJavaScriptAnswersEachInItsPlace() async throws {
        try await requireInstalled(.javascript)
        try await requireInstalled(.python)
        let python = RunRecordRequest(code: TraceRecorderTests.correct, solution: "running-sum", test: "example-2", args: nums, stops: false)
        let outcomes = await recorder.record([request(Self.offByOne), python], dossier: dossier)
        guard case .recorded(let mine, let wrong) = outcomes[0], case .recorded(let theirs, let right) = outcomes[1] else {
            Issue.record("\(outcomes)"); return
        }
        #expect(mine["language"] == .string("javascript") && wrong == .int(3))
        #expect(theirs["language"] == .string("python") && right == .int(6))
    }

    @Test func aRunTooLongToStepIsRefusedWithTheRecordersCode() async throws {
        try await requireInstalled(.javascript)
        let code = "function total(nums) {\n    let i = 0;\n    while (i < 5000) {\n        i++;\n    }\n    return i;\n}\n"
        let outcomes = await recorder.record([request(code)], dossier: dossier)
        guard case .refused(let reason, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(reason == "too-long")
    }

    @Test func aLoopThatNeverEndsIsRefusedAndNotLeftRunning() async throws {
        try await requireInstalled(.javascript)
        let code = "function total(nums) {\n    let s = 0;\n    while (true) s++;\n}\n"
        let started = ContinuousClock.now
        let outcomes = await recorder.record([request(code, stops: true)], dossier: dossier)
        guard case .refused(let reason, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(reason == "too-long")
        #expect(ContinuousClock.now - started < .seconds(60), "ended, not left running")
    }

    @Test func aProcessThatOutlastsTheBackstopGivesRanOut() async throws {
        try await requireInstalled(.javascript)
        // A callback is not stepped, so a loop inside one is never seen: only the backstop can end it.
        let slow = TraceRecorder(runner: sharedRunner, limits: .init(seconds: 60, wall: .milliseconds(600)))
        let code = "function total(nums) {\n    return nums.map((x) => { while (true) {} })[0];\n}\n"
        let started = ContinuousClock.now
        let outcomes = await slow.record([request(code, stops: true)], dossier: dossier)
        guard case .refused(let reason, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(reason == "ranOut")
        #expect(ContinuousClock.now - started < .seconds(60), "ended by the backstop, not left to run")
    }

    @Test func aReturnFromInsideAForOfLoopLeavesWithItsValue() async throws {
        try await requireInstalled(.javascript)
        // V8 has no place to stop at such a return: the recorder reads its value before it runs.
        let code = "function total(nums) {\n    for (const x of nums) {\n        if (x > 1) return x * 10;\n    }\n    return -1;\n}\n"
        let outcomes = await recorder.record([request(code)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(20))
        #expect(frames(trace).last?["exit"] == .int(20) && frames(trace).last?["line"] == .int(3))
        // One whose value would mean calling something again is refused rather than guessed.
        let calls = "function twice(x) {\n    return x * 2;\n}\nfunction total(nums) {\n    for (const x of nums) {\n        if (x > 1) return twice(x);\n    }\n    return -1;\n}\n"
        guard case .refused("unsupported", _)? = await recorder.record([request(calls)], dossier: dossier).first else {
            Issue.record("not refused"); return
        }
    }

    @Test func aTreeIsTheHarnesssNodesAndARecursionEntersEachCall() async throws {
        try await requireInstalled(.javascript)
        let depth = makeDossier("depth", function("max_depth", [("root", "TreeNode")], returns: "int"))
        let code = "function maxDepth(root) {\n    if (root === null) return 0;\n    return 1 + Math.max(maxDepth(root.left), maxDepth(root.right));\n}\n"
        let args: [JSONValue] = [.array([.int(3), .int(9), .int(20)])]
        let outcomes = await recorder.record(
            [RunRecordRequest(code: code, language: .javascript, solution: "yours", test: "example-1", args: args, stops: false)], dossier: depth)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(2))
        let all = frames(trace)
        #expect(all.compactMap { $0["enter"]?["text"] }.first == .string("maxDepth(3)"))
        #expect(all.filter { $0["enter"] != nil }.count == 7)   // the root, its two children, and their four empty sides
        let made = all.first?["new"]?.objectValue?.values.first { $0["kind"] == .string("object") }
        #expect(made?["type"] == .string("TreeNode"))
        #expect(all.last?["exit"] == .int(2))
    }

    // MARK: - A class question

    /// Tally, written for these tests: the test makes it, adds 2 and 5, and asks the total.
    static let tally = "class Tally {\n    constructor() {\n        this.seen = [];\n        this.count = 0;\n    }\n\n    add(x) {\n        this.seen.push(x);\n        this.count += 1;\n    }\n\n    total() {\n        let s = 0;\n        for (const x of this.seen) {\n            s += x;\n        }\n        return s;\n    }\n}\n"

    @Test func aClassRunIsRecordedCallByCall() async throws {
        try await requireInstalled(.javascript)
        let outcomes = await recorder.record([Tally.request(Self.tally, .javascript)], dossier: Tally.dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == Tally.answer)
        #expect(trace["result"] == Tally.answer)
        #expect(trace["entry"] == .string("Tally"))
        #expect(bottomCalls(trace).map { $0.enter["text"] } == Tally.texts)
        #expect(bottomCalls(trace).map(\.exit).last == .int(7))
    }

    @Test func theObjectComesFirstAndKeepsItsId() async throws {
        try await requireInstalled(.javascript)
        let outcomes = await recorder.record([Tally.request(Self.tally, .javascript)], dossier: Tally.dossier)
        guard case .recorded(let trace, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        let firsts = bottomCalls(trace).compactMap { $0.enter["args"]?.arrayValue?.first?.arrayValue }
        #expect(firsts.count == Tally.texts.count)
        #expect(Set(firsts.map { $0.first }) == [.string("this")], "\(firsts)")
        #expect(Set(firsts.map { $0.last }).count == 1, "\(firsts)")
    }

    @Test func nothingAfterTheLastCallIsRecorded() async throws {
        try await requireInstalled(.javascript)
        let outcomes = await recorder.record([Tally.request(Self.tally, .javascript)], dossier: Tally.dossier)
        guard case .recorded(let trace, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        let called = Set((trace["frames"]?.arrayValue ?? []).compactMap { $0["enter"]?["fn"]?.stringValue })
        #expect(called == ["constructor", "add", "total"], "\(called)")   // the constructor by the language's own name
        #expect(trace["frames"]?.arrayValue?.last?["exit"] == .int(7))
    }

    @Test func catalogMedianIsRecorded() async throws {
        try await requireInstalled(.javascript)
        let example = try Median.example("js")
        let request = RunRecordRequest(code: example.code, language: .javascript, solution: "two-heaps", test: "example-1", args: example.args, stops: false)
        let outcomes = await recorder.record([request], dossier: Median.dossier)
        Median.check(outcomes.first, language: "javascript", calls: example.calls, expected: example.expected)
    }
}
