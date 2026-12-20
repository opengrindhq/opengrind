import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// The Java recorder, on small code written for these tests, under the runner's sandbox.
@Suite("Trace recorder, Java", .serialized)
struct TraceRecorderJavaTests {
    // The wall is a hang catcher, not a budget: the recorder's own 3 s clock must end a run that never stops, and it only starts
    // once the JVMs are up, which on a busy PC (a CI runner, another suite's compilers and debuggers) can take longer than 8 s.
    let recorder = TraceRecorder(runner: sharedRunner, limits: .init(seconds: 3, wall: .seconds(60)))
    let dossier = makeDossier("total", function("total", [("nums", "list<int>")], returns: "int"))
    let nums: [JSONValue] = [.array([.int(1), .int(2), .int(3)])]

    static let correct = """
        class Solution {
            public int total(int[] nums) {
                int s = 0;
                for (int x : nums) {
                    s += x;
                }
                return s;
            }
        }
        """
    /// An off-by-one: the loop stops one short, so [1, 2, 3] gives 3, not 6.
    static let offByOne = """
        class Solution {
            public int total(int[] nums) {
                int s = 0;
                for (int i = 0; i < nums.length - 1; i++) {
                    s += nums[i];
                }
                return s;
            }
        }
        """
    /// Reads one past the end, so it throws at the last pass.
    static let raises = """
        class Solution {
            public int total(int[] nums) {
                int s = 0;
                for (int i = 0; i <= nums.length; i++) {
                    s += nums[i];
                }
                return s;
            }
        }
        """

    func request(_ code: String, solution: String = "yours", stops: Bool = false) -> RunRecordRequest {
        RunRecordRequest(code: code, language: .java, solution: solution, test: "example-2", args: nums, stops: stops)
    }

    func frames(_ trace: JSONValue) -> [JSONValue] { trace["frames"]?.arrayValue ?? [] }

    @Test func canRecordWhenThereIsAJDK() async throws {
        try await requireInstalled(.java)
        #expect(await recorder.canRecord(.java))
    }

    @Test func aCorrectSolutionIsRecordedWithItsAnswer() async throws {
        try await requireInstalled(.java)
        let started = ContinuousClock.now
        let outcomes = await recorder.record([request(Self.correct)], dossier: dossier)
        let elapsed = ContinuousClock.now - started
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(6))
        #expect(trace["result"] == .int(6))
        #expect(trace["solution"] == .string("yours") && trace["test"] == .string("example-2"))
        #expect(trace["entry"] == .string("total") && trace["language"] == .string("java"))
        let all = frames(trace)
        #expect(all.first?["enter"]?["text"] == .string("total([1, 2, 3])"))
        #expect(all.compactMap { $0["loop"] } == [.int(0), .int(1), .int(2)])
        #expect(all.last?["exit"] == .int(6) && all.last?["line"] == .int(7))
        #expect(all.allSatisfy { $0["error"] == nil })
        // The cache is built by an earlier test or here; a warm record is well under the board's 1.5 s.
        if await recorder.canRecord(.java) { print("Java record took \(elapsed)") }
    }

    @Test func anOffByOneIsRecordedWithTheWrongAnswerItGave() async throws {
        try await requireInstalled(.java)
        let outcomes = await recorder.record([request(Self.offByOne)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(3))
        #expect(trace["result"] == .int(3))
        #expect(frames(trace).filter { $0["loop"] != nil }.count == 2)   // two passes, not three
        #expect(trace["roles"]?["total"]?["index"]?["i"] == .array([.string("nums")]))
    }

    @Test func aRunThatThrowsKeepsItsTraceUpToTheErrorWhenAsked() async throws {
        try await requireInstalled(.java)
        let outcomes = await recorder.record([request(Self.raises, stops: true)], dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == nil)
        #expect(trace["result"] == nil)
        let last = try #require(frames(trace).last)
        #expect(last["error"] == .string("ArrayIndexOutOfBoundsException: Index 3 out of bounds for length 3"))
        #expect(last["line"] == .int(5))
        #expect(frames(trace).dropLast().allSatisfy { $0["error"] == nil })
    }

    @Test func aRunThatThrowsWithoutStopsIsRefused() async throws {
        try await requireInstalled(.java)
        let outcomes = await recorder.record([request(Self.raises)], dossier: dossier)
        guard case .refused(let code, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(code == "error")
    }

    @Test func codeThatDoesNotCompileIsRefused() async throws {
        try await requireInstalled(.java)
        let outcomes = await recorder.record([request("class Solution { public int total(int[] nums) { return x; } }")], dossier: dossier)
        guard case .refused(let code, let why)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(code == "error" && why.contains("does not compile"))
    }

    @Test func aRecordAfterOneThatDoesNotCompileIsRecorded() async throws {
        try await requireInstalled(.java)
        let broken = request("class Solution { public int total(int[] nums) { return x; } }")
        let outcomes = await recorder.record([broken, request(Self.correct), broken, request(Self.offByOne)], dossier: dossier)
        guard case .refused("error", _) = outcomes[0], case .recorded(_, .int(6)) = outcomes[1],
              case .refused("error", _) = outcomes[2], case .recorded(_, .int(3)) = outcomes[3] else { Issue.record("\(outcomes)"); return }
    }

    @Test func everyRequestOfACallIsAnsweredInOrderInOneProcess() async throws {
        try await requireInstalled(.java)
        _ = await recorder.canRecord(.java)   // the cache, built once
        let started = ContinuousClock.now
        let outcomes = await recorder.record(
            [request(Self.offByOne), request(Self.raises), request(Self.correct, solution: "running-sum")], dossier: dossier)
        let elapsed = ContinuousClock.now - started
        #expect(outcomes.count == 3)
        guard case .recorded(_, let first) = outcomes[0], case .refused("error", _) = outcomes[1],
              case .recorded(let third, let last) = outcomes[2] else { Issue.record("\(outcomes)"); return }
        #expect(first == .int(3) && last == .int(6))
        #expect(third["solution"] == .string("running-sum"))
        withinBudget(elapsed < .seconds(4), "\(elapsed)")
    }

    @Test func aCallWithPythonAndJavaGoesToEachRecorder() async throws {
        try await requireInstalled(.java)
        try await requireInstalled(.python)
        let python = RunRecordRequest(code: TraceRecorderTests.correct, solution: "running-sum", test: "example-2", args: nums, stops: false)
        let outcomes = await recorder.record([request(Self.offByOne), python], dossier: dossier)
        guard case .recorded(let java, _) = outcomes[0], case .recorded(let py, _) = outcomes[1] else { Issue.record("\(outcomes)"); return }
        #expect(java["language"] == .string("java") && py["language"] == .string("python"))
    }

    @Test func aRunTooLongToStepIsRefusedWithTheRecordersCode() async throws {
        try await requireInstalled(.java)
        let code = """
            class Solution {
                public int total(int[] nums) {
                    int i = 0;
                    while (i < 5000) {
                        i++;
                    }
                    return i;
                }
            }
            """
        let outcomes = await recorder.record([request(code)], dossier: dossier)
        guard case .refused(let reason, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(reason == "too-long")
    }

    @Test func aRunThatNeverStopsIsTooSlow() async throws {
        try await requireInstalled(.java)
        // One call into the library that never comes back to a line of the code: the recorder's own clock ends it.
        let code = """
            class Solution {
                public int total(int[] nums) {
                    java.util.stream.IntStream.iterate(0, x -> x + 1).filter(x -> x < 0).findFirst();
                    return 0;
                }
            }
            """
        let outcomes = await recorder.record([request(code)], dossier: dossier)
        guard case .refused(let reason, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(reason == "too-slow")
    }

    @Test func treesAreObjectsAndCallsEnterWithTheirValues() async throws {
        try await requireInstalled(.java)
        let depth = makeDossier("max_depth", function("max_depth", [("root", "TreeNode")], returns: "int"))
        let code = """
            class Solution {
                public int maxDepth(TreeNode root) {
                    if (root == null) return 0;
                    return 1 + Math.max(maxDepth(root.left), maxDepth(root.right));
                }
            }
            """
        let request = RunRecordRequest(code: code, language: .java, solution: "yours", test: "example-1",
                                       args: [[3, 9, 20, .null, .null, 15, 7]], stops: false)
        let outcomes = await recorder.record([request], dossier: depth)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(3))
        let enters = frames(trace).compactMap { $0["enter"]?["text"]?.stringValue }
        #expect(enters.prefix(3) == ["maxDepth(3)", "maxDepth(9)", "maxDepth(null)"])
        let root = frames(trace).first?["new"]?["o2"]
        #expect(root?["type"] == .string("TreeNode") && root?["fields"]?["val"] == .int(3))
    }

    @Test func aNullPointerStopsWithItsOwnWordsAndACaughtErrorGoesOn() async throws {
        try await requireInstalled(.java)
        let code = """
            class Solution {
                public static int total(int[] nums) {
                    int s = 0;
                    try {
                        Integer.parseInt("x");
                    } catch (NumberFormatException e) {
                        s = -1;
                    }
                    int[] none = null;
                    return s + first(none);
                }

                static int first(int[] a) {
                    return a[0];
                }
            }
            """
        let outcomes = await recorder.record([request(code, stops: true)], dossier: dossier)
        guard case .recorded(let trace, nil)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        let all = frames(trace)
        #expect(all.contains { $0["line"] == .int(7) && $0["set"]?["s"] == .int(-1) })
        #expect(all.last?["line"] == .int(14))
        #expect(all.last?["error"] == .string("NullPointerException: Cannot load from int array because \"a\" is null"))
    }

    @Test func aLoopOnOneLineStillHasItsPasses() async throws {
        try await requireInstalled(.java)
        let code = """
            class Solution {
                public int total(int[] nums) {
                    int s = 0;
                    for (int i = 0; i < nums.length; i++) s += nums[i];
                    return s;
                }
            }
            """
        let outcomes = await recorder.record([request(code)], dossier: dossier)
        guard case .recorded(let trace, .int(6))? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(frames(trace).compactMap { $0["loop"] } == [.int(0), .int(1), .int(2)])
    }

    @Test func theLearnersOwnTreeNodeIsTheOneUsed() async throws {
        try await requireInstalled(.java)
        let depth = makeDossier("max_depth", function("max_depth", [("root", "TreeNode")], returns: "int"))
        let code = """
            class TreeNode {
                int val;
                TreeNode left, right;
                TreeNode(int val) { this.val = val; }
            }

            class Solution {
                public int maxDepth(TreeNode root) {
                    if (root == null) return 0;
                    return 1 + Math.max(maxDepth(root.left), maxDepth(root.right));
                }
            }
            """
        let request = RunRecordRequest(code: code, language: .java, solution: "yours", test: "example-1",
                                       args: [[1, .null, 2]], stops: false)
        let outcomes = await recorder.record([request], dossier: depth)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == .int(2))
        // The harness built the tree with the learner's class: no frame of its constructor, which ran before the call.
        #expect(frames(trace).first?["enter"]?["fn"] == .string("maxDepth"))
    }

    @Test func aClassThatRunsNoLineOfItsOwnIsRefused() async throws {
        try await requireInstalled(.java)
        let design = makeDossier("counter", .design(DesignSignature(className: "Counter", constructor: [], methods: [])))
        let request = RunRecordRequest(code: "class Counter {}\n", language: .java, solution: "yours", test: "example-1",
                                       args: [["Counter"], [[]]], stops: false)
        let outcomes = await recorder.record([request], dossier: design)
        guard case .refused("error", let why)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(why == "Counter ran no line of its own")
    }

    @Test func aWarmRecordReachesTheBoardInTime() async throws {
        try await requireInstalled(.java)
        _ = await recorder.canRecord(.java)   // the cache, built once
        for _ in 0..<3 {
            let started = ContinuousClock.now
            let outcomes = await recorder.record([request(Self.correct)], dossier: dossier)
            let elapsed = ContinuousClock.now - started
            guard case .recorded = outcomes.first else { Issue.record("\(outcomes)"); return }
            print("A warm Java record took \(elapsed)")
            withinBudget(elapsed < .milliseconds(1500), "\(elapsed)")
        }
    }

    @Test func aFreePortIsALoopbackPort() {
        let port = JavaRecorderCache.freeLoopbackPort()
        #expect(port != nil && port! > 0)
    }

    // MARK: - A class question

    /// Tally, written for these tests: the test makes it, adds 2 and 5, and asks the total.
    static let tally = "import java.util.*;\n\nclass Tally {\n    private List<Integer> seen;\n    private int count;\n\n    public Tally() {\n        seen = new ArrayList<>();\n        count = 0;\n    }\n\n    public void add(int x) {\n        seen.add(x);\n        count += 1;\n    }\n\n    public int total() {\n        int s = 0;\n        for (int x : seen) {\n            s += x;\n        }\n        return s;\n    }\n}\n"

    @Test func aClassRunIsRecordedCallByCall() async throws {
        try await requireInstalled(.java)
        let outcomes = await recorder.record([Tally.request(Self.tally, .java)], dossier: Tally.dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        #expect(actual == Tally.answer)
        #expect(trace["result"] == Tally.answer)
        #expect(trace["entry"] == .string("Tally"))
        #expect(bottomCalls(trace).map { $0.enter["text"] } == Tally.texts)
        #expect(bottomCalls(trace).map(\.exit).last == .int(7))
    }

    @Test func theObjectComesFirstAndKeepsItsId() async throws {
        try await requireInstalled(.java)
        let outcomes = await recorder.record([Tally.request(Self.tally, .java)], dossier: Tally.dossier)
        guard case .recorded(let trace, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        let firsts = bottomCalls(trace).compactMap { $0.enter["args"]?.arrayValue?.first?.arrayValue }
        #expect(firsts.count == Tally.texts.count)
        #expect(Set(firsts.map { $0.first }) == [.string("this")], "\(firsts)")
        #expect(Set(firsts.map { $0.last }).count == 1, "\(firsts)")
    }

    @Test func nothingAfterTheLastCallIsRecorded() async throws {
        try await requireInstalled(.java)
        let outcomes = await recorder.record([Tally.request(Self.tally, .java)], dossier: Tally.dossier)
        guard case .recorded(let trace, _)? = outcomes.first else { Issue.record("\(outcomes)"); return }
        let called = Set((trace["frames"]?.arrayValue ?? []).compactMap { $0["enter"]?["fn"]?.stringValue })
        #expect(called == ["Tally", "add", "total"], "\(called)")   // the constructor by the language's own name
        #expect(trace["frames"]?.arrayValue?.last?["exit"] == .int(7))
    }

    @Test func catalogMedianIsRecorded() async throws {
        try await requireInstalled(.java)
        let example = try Median.example("java")
        let request = RunRecordRequest(code: example.code, language: .java, solution: "two-heaps", test: "example-1", args: example.args, stops: false)
        let outcomes = await recorder.record([request], dossier: Median.dossier)
        Median.check(outcomes.first, language: "java", calls: example.calls, expected: example.expected)
    }
}
