import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// The app's recorder of runs, on small code written for these tests, under the runner's sandbox.
@Suite("Trace recorder")
struct TraceRecorderTests {
    let recorder = TraceRecorder(runner: sharedRunner, limits: .forTests)
    let dossier = makeDossier("total", function("total", [("nums", "list<int>")], returns: "int"))
    let nums: [JSONValue] = [.array([.int(1), .int(2), .int(3)])]

    static let correct = "def total(nums):\n    s = 0\n    for x in nums:\n        s += x\n    return s\n"
    /// An off-by-one: the loop stops one short, so [1, 2, 3] gives 3, not 6.
    static let offByOne = "def total(nums):\n    s = 0\n    for i in range(len(nums) - 1):\n        s += nums[i]\n    return s\n"
    /// Reads one past the end, so it raises at the last pass.
    static let raises = "def total(nums):\n    s = 0\n    for i in range(len(nums) + 1):\n        s += nums[i]\n    return s\n"

    func request(_ code: String, solution: String = "yours", stops: Bool = false) -> RunRecordRequest {
        RunRecordRequest(code: code, solution: solution, test: "example-2", args: nums, stops: stops)
    }

    func frames(_ trace: JSONValue) -> [JSONValue] { trace["frames"]?.arrayValue ?? [] }

    @Test func canRecordWhenThereIsAPython3() async throws {
        try await requireInstalled(.python)
        #expect(await recorder.canRecord())
    }

    @Test func aCorrectSolutionIsRecordedWithItsAnswer() async throws {
        try await requireInstalled(.python)
        let outcomes = await recorder.record([request(Self.correct)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(6))
        #expect(trace["result"] == .int(6))
        #expect(trace["solution"] == .string("yours") && trace["test"] == .string("example-2"))
        #expect(trace["entry"] == .string("total") && trace["language"] == .string("python"))
        // 3 passes of the loop, then the last look at its header and the return: every frame is a line of the code.
        #expect(frames(trace).count >= 5)
        #expect(frames(trace).allSatisfy { $0["error"] == nil })
    }

    @Test func anOffByOneIsRecordedWithTheWrongAnswerItGave() async throws {
        try await requireInstalled(.python)
        let outcomes = await recorder.record([request(Self.offByOne)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(3))
        #expect(trace["result"] == .int(3))
        #expect(frames(trace).filter { $0["loop"] != nil }.count == 2)   // two passes, not three
    }

    @Test func aRunThatRaisesKeepsItsTraceUpToTheErrorWhenAsked() async throws {
        try await requireInstalled(.python)
        let outcomes = await recorder.record([request(Self.raises, stops: true)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == nil)
        #expect(trace["result"] == nil)
        let last = try #require(frames(trace).last)
        #expect(last["error"] == .string("IndexError: list index out of range"))
        #expect(last["line"] == .int(4))
        #expect(frames(trace).dropLast().allSatisfy { $0["error"] == nil })
    }

    @Test func aRunThatRaisesWithoutStopsIsRefused() async throws {
        try await requireInstalled(.python)
        let outcomes = await recorder.record([request(Self.raises)], dossier: dossier)
        guard case .refused(let code, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(code == "error")
    }

    @Test func everyRequestOfACallIsAnsweredInOrderInOneProcess() async throws {
        try await requireInstalled(.python)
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

    @Test func aRunTooLongToStepIsRefusedWithTheRecordersCode() async throws {
        try await requireInstalled(.python)
        let code = "def total(nums):\n    i = 0\n    while i < 5000:\n        i += 1\n    return i\n"
        let outcomes = await recorder.record([request(code)], dossier: dossier)
        guard case .refused(let reason, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(reason == "too-long")
    }

    @Test func aProcessThatOutlastsTheBackstopGivesRanOut() async throws {
        try await requireInstalled(.python)
        // One call into the library that never looks at the clock or the signal: only the backstop can end it.
        let slow = TraceRecorder(runner: sharedRunner, limits: .init(seconds: 60, wall: .milliseconds(400)))
        let code = "def total(nums):\n    return sum(range(10 ** 12))\n"
        let started = ContinuousClock.now
        let outcomes = await slow.record([RunRecordRequest(code: code, solution: "yours", test: "given", args: nums, stops: true)], dossier: dossier)
        guard case .refused(let code, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(code == "ranOut")
        #expect(ContinuousClock.now - started < .seconds(60), "ended by the backstop, not left to run")
    }

    // MARK: - Accepts: the runner's judgement of a test

    @Test func acceptsJudgesByTheQuestionsCompareMode() async {
        let exact = makeDossier("total", dossier.signature)
        #expect(await recorder.accepts(.int(6), expected: .int(6), args: nums, dossier: exact))
        #expect(await recorder.accepts(.double(6.0), expected: .int(6), args: nums, dossier: exact))
        #expect(await !recorder.accepts(.int(3), expected: .int(6), args: nums, dossier: exact))
        let unordered = makeDossier("pairs", dossier.signature, compare: .unorderedList)
        #expect(await recorder.accepts([2, 1, 3], expected: [1, 2, 3], args: nums, dossier: unordered))
        #expect(await !recorder.accepts([2, 1, 3], expected: [1, 2, 3], args: nums, dossier: exact))
        let nested = makeDossier("groups", dossier.signature, compare: .unorderedNested)
        #expect(await recorder.accepts([[2, 1], [3]], expected: [[3], [1, 2]], args: nums, dossier: nested))
    }

    @Test func acceptsKeepsTheFloatTolerance() async {
        let float = makeDossier("mean", dossier.signature, compare: .float(tolerance: 1e-5))
        #expect(await recorder.accepts(.double(2.000001), expected: .double(2), args: nums, dossier: float))
        #expect(await !recorder.accepts(.double(2.001), expected: .double(2), args: nums, dossier: float))
    }

    @Test func acceptsReadsAFingerprintedAnswer() async throws {
        let print = try #require(Fingerprint(of: [1, 2, 3], mode: .exact))
        let expected: JSONValue = .object(["sha256": .string(print.sha256), "bytes": .int(Int64(print.bytes))])
        #expect(await recorder.accepts([1, 2, 3], expected: expected, args: nums, dossier: dossier))
        #expect(await !recorder.accepts([1, 2], expected: expected, args: nums, dossier: dossier))
    }

    @Test func acceptsRunsTheCustomChecker() async throws {
        try await requireInstalled(.python)
        // Any answer that is the sum of the arguments' list, as text or a number.
        let checker = "def check(args, expected, actual):\n    return int(actual) == sum(args[0])\n"
        let custom = makeDossier("total", dossier.signature, compare: .custom(pythonChecker: checker))
        #expect(await recorder.accepts(.string("6"), expected: .int(0), args: nums, dossier: custom))
        #expect(await !recorder.accepts(.int(5), expected: .int(6), args: nums, dossier: custom))
        // A checker that raises accepts nothing, as it fails the test in a run.
        #expect(await !recorder.accepts(.string("six"), expected: .int(6), args: nums, dossier: custom))
        let broken = makeDossier("total", dossier.signature, compare: .custom(pythonChecker: "def check(args, expected, actual:\n"))
        #expect(await !recorder.accepts(.int(6), expected: .int(6), args: nums, dossier: broken))
    }

    @Test func aMissingRequestListAnswersNothing() async {
        #expect(await recorder.record([], dossier: dossier).isEmpty)
    }

    @Test func versionsFromThreeNineAreEnough() {
        #expect(TraceRecorder.atLeast39("Python 3.9.6") && TraceRecorder.atLeast39("Python 3.14.7") && TraceRecorder.atLeast39("Python 3.10.0"))
        #expect(!TraceRecorder.atLeast39("Python 3.8.18") && !TraceRecorder.atLeast39("Python 2.7.18") && !TraceRecorder.atLeast39("Python"))
    }

    // MARK: - A class question

    /// Tally, written for these tests: the test makes it, adds 2 and 5, and asks the total.
    static let tally = "class Tally:\n    def __init__(self):\n        self.seen = []\n        self.count = 0\n\n    def add(self, x):\n        self.seen.append(x)\n        self.count += 1\n\n    def total(self):\n        s = 0\n        for x in self.seen:\n            s += x\n        return s\n"

    @Test func aClassRunIsRecordedCallByCall() async throws {
        try await requireInstalled(.python)
        let outcomes = await recorder.record([Tally.request(Self.tally, .python)], dossier: Tally.dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == Tally.answer)
        #expect(trace["result"] == Tally.answer)
        #expect(trace["entry"] == .string("Tally"))
        #expect(bottomCalls(trace).map { $0.enter["text"] } == Tally.texts)
        #expect(bottomCalls(trace).map(\.exit).last == .int(7))
    }

    @Test func theObjectComesFirstAndKeepsItsId() async throws {
        try await requireInstalled(.python)
        let outcomes = await recorder.record([Tally.request(Self.tally, .python)], dossier: Tally.dossier)
        guard case .recorded(let trace, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        let firsts = bottomCalls(trace).compactMap { $0.enter["args"]?.arrayValue?.first?.arrayValue }
        #expect(firsts.count == Tally.texts.count)
        #expect(Set(firsts.map { $0.first }) == [.string("self")], "\(firsts)")
        #expect(Set(firsts.map { $0.last }).count == 1, "\(firsts)")
    }

    @Test func nothingAfterTheLastCallIsRecorded() async throws {
        try await requireInstalled(.python)
        let outcomes = await recorder.record([Tally.request(Self.tally, .python)], dossier: Tally.dossier)
        guard case .recorded(let trace, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        let called = Set((trace["frames"]?.arrayValue ?? []).compactMap { $0["enter"]?["fn"]?.stringValue })
        #expect(called == ["__init__", "add", "total"], "\(called)")   // the constructor by the language's own name
        #expect(trace["frames"]?.arrayValue?.last?["exit"] == .int(7))
    }

    @Test func catalogMedianIsRecorded() async throws {
        try await requireInstalled(.python)
        let example = try Median.example("py")
        let request = RunRecordRequest(code: example.code, language: .python, solution: "two-heaps", test: "example-1", args: example.args, stops: false)
        let outcomes = await recorder.record([request], dossier: Median.dossier)
        Median.check(outcomes.first, language: "python", calls: example.calls, expected: example.expected)
    }
}
