import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// One runner for the whole suite, so toolchain detection happens once. Its limits are far above what any test's code needs, so a
/// busy Mac never turns a correct run into a timeout (a Python recursion took over 5 s to fail under load, 28 Nov); a test about
/// the limits makes a runner with its own.
let sharedRunner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(120), totalTimeout: .seconds(600)))

extension LocalCodeRunner.Configuration {
    /// Keeps the precompiled C++ runtime out of the user's real cache directory, in a
    /// stable temporary location so repeated test runs reuse it. The time limits are far above need, so only a test about a limit
    /// (which passes its own) ever sees one on a busy Mac.
    static func forTests(
        perTestTimeout: Duration = .seconds(120), totalTimeout: Duration = .seconds(600), memoryLimitMB: Int = 512,
        outputLimitTotalBytes: Int64 = 16 << 20, sandbox: Bool = true,
        workDirectory: URL = TestCaches.runs,
        keepWorkDirectories: Bool = false,
        cacheDirectory: URL = TestCaches.cppRuntime
    ) -> Self {
        .init(perTestTimeout: perTestTimeout, totalTimeout: totalTimeout, compileTimeout: .seconds(600), memoryLimitMB: memoryLimitMB,
              outputLimitTotalBytes: outputLimitTotalBytes, sandbox: sandbox, workDirectory: workDirectory,
              keepWorkDirectories: keepWorkDirectories, cacheDirectory: cacheDirectory)
    }
}

extension TraceRecorder.Limits {
    /// The recorder's limits far above need, so a busy Mac never ends a correct record. The wall is a hang catcher: the app's own 2 s is
    /// less than Python or Node takes to start on GitHub's Mac with other suites' compilers running. A test about a limit sets its own.
    static let forTests = Self(seconds: 10, wall: .seconds(60))
}

/// How long a wait may take before the test is failed as hung. It is not a budget: a healthy run never comes near it, on a Mac with
/// every core busy too (docs/mac/testing.md). Wait for the thing itself; never pass a shorter deadline.
let hangLimit: Duration = .seconds(240)

struct TimedOut: Error {}

/// Polls `condition` until it holds, failing the test as hung after `hangLimit`.
func eventually(
    _ message: @autoclosure () -> String = "condition",
    sourceLocation: SourceLocation = #_sourceLocation, _ condition: () async -> Bool
) async throws {
    let deadline = ContinuousClock.now + hangLimit
    while ContinuousClock.now < deadline {
        if await condition() { return }
        try await Task.sleep(for: .milliseconds(10))
    }
    Issue.record("Timed out waiting for \(message())", sourceLocation: sourceLocation)
    throw TimedOut()
}

struct NotInstalled: Error, CustomStringConvertible {
    let language: CodeLanguage
    var description: String { "\(language.displayName) isn't installed on this Mac, and OPENGRIND_NO_SKIPS=1 wants every toolchain" }
}

/// The runner's caches (the C++ runtime, the Java recorder) for this test process alone, removed when it ends. A folder shared by
/// every test run on the Mac was shared by two runs at once: one run's Java recorder, built from other harness files, cleared the
/// other's out from under it ("No class named Solution", 28 Nov).
enum TestCaches {
    static let directory: URL = {
        let url = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-test-caches-\(UUID().uuidString)", isDirectory: true)
        try? FileManager.default.createDirectory(at: url, withIntermediateDirectories: true)
        atexit { try? FileManager.default.removeItem(at: TestCaches.directory) }
        return url
    }()

    /// Where one run's work folders go: this process's own.
    static let runs: URL = directory.appendingPathComponent("runs", isDirectory: true)
    static let cppRuntime: URL = directory.appendingPathComponent("cpp-runtime", isDirectory: true)
}

/// Skips the current test when the language's toolchain is not installed, saying so in one line; under `OPENGRIND_NO_SKIPS=1`
/// (`jobs/local/local.sh check`) fails it instead. A look this Mac didn't answer in time is looked at again, never taken as missing.
func requireInstalled(_ language: CodeLanguage, runner: LocalCodeRunner = sharedRunner) async throws {
    var found = await runner.detection()
    for _ in 0..<3 where !found.isComplete { found = await runner.detection() }
    guard !found.toolchains.contains(where: { $0.language == language }) else { return }
    if TestInputs.noSkips { throw NotInstalled(language: language) }
    _ = TestInputs.need(false, "\(language.displayName)", run: "an install of \(language.displayName) (Settings, Languages, says how)")
    try Test.cancel("\(language.displayName) is not installed on this Mac")
}

func makeDossier(_ id: String, _ signature: Signature, compare: CompareMode = .exact) -> ProblemDossier {
    ProblemDossier(
        id: id, title: id, difficulty: .easy, topics: [], statement: "", examples: [], constraints: [],
        signature: signature, compare: compare, clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [],
        tests: [], followUps: [], timePlan: .standard45, rubric: [], neverReveal: [], vocabulary: [],
        interviewerNotes: "", provenance: "test")
}

func function(_ name: String, _ params: [(String, String)], returns: String, inPlace: Int? = nil) -> Signature {
    .function(FunctionSignature(
        name: name, params: params.map { Param(name: $0.0, type: try! ValueType.parse($0.1)) },
        returns: try! ValueType.parse(returns), inPlaceArgument: inPlace))
}

func test(_ id: String, _ args: [JSONValue], _ expected: JSONValue) -> TestCase {
    TestCase(id: id, args: args, expected: expected)
}

extension RunResult {
    /// What a failing expectation should print: enough to see why without a debugger.
    var debugText: String {
        var lines = ["status=\(status) message=\(message ?? "nil") wall=\(Int(wallTimeMs))ms"]
        for c in cases {
            lines.append("  \(c.testID): passed=\(c.passed) actual=\(c.actual?.compactText ?? "nil") error=\(c.error ?? "nil") stdout=\(c.stdout.prefix(200).debugDescription)")
        }
        return lines.joined(separator: "\n")
    }
}

// MARK: - Two Sum, the workhorse problem

let twoSum = makeDossier("two-sum", function("two_sum", [("nums", "list<int>"), ("target", "int")], returns: "list<int>"))

let twoSumTests = [
    test("basic", [[2, 7, 11, 15], 9], [0, 1]),
    test("middle", [[3, 2, 4], 6], [1, 2]),
    test("duplicates", [[3, 3], 6], [0, 1]),
]

enum TwoSumCode {
    static func correct(_ language: CodeLanguage) -> String {
        switch language {
        case .sql: ""
        case .python:
            """
            def two_sum(nums, target):
                seen = {}
                for i, x in enumerate(nums):
                    if target - x in seen:
                        return [seen[target - x], i]
                    seen[x] = i
                return []
            """
        case .cpp:
            """
            class Solution {
            public:
                vector<int> twoSum(vector<int>& nums, int target) {
                    unordered_map<int, int> seen;
                    for (int i = 0; i < (int)nums.size(); i++) {
                        auto it = seen.find(target - nums[i]);
                        if (it != seen.end()) return {it->second, i};
                        seen[nums[i]] = i;
                    }
                    return {};
                }
            };
            """
        case .java:
            """
            class Solution {
                public int[] twoSum(int[] nums, int target) {
                    Map<Integer, Integer> seen = new HashMap<>();
                    for (int i = 0; i < nums.length; i++) {
                        Integer j = seen.get(target - nums[i]);
                        if (j != null) return new int[] {j, i};
                        seen.put(nums[i], i);
                    }
                    return new int[0];
                }
            }
            """
        case .javascript:
            """
            function twoSum(nums, target) {
                const seen = new Map();
                for (let i = 0; i < nums.length; i++) {
                    if (seen.has(target - nums[i])) return [seen.get(target - nums[i]), i];
                    seen.set(nums[i], i);
                }
                return [];
            }
            """
        }
    }

    /// Always returns [0, 0].
    static func wrong(_ language: CodeLanguage) -> String {
        switch language {
        case .sql: ""
        case .python: "def two_sum(nums, target):\n    return [0, 0]\n"
        case .cpp: "class Solution {\npublic:\n    vector<int> twoSum(vector<int>& nums, int target) { return {0, 0}; }\n};\n"
        case .java: "class Solution {\n    public int[] twoSum(int[] nums, int target) { return new int[] {0, 0}; }\n}\n"
        case .javascript: "function twoSum(nums, target) {\n    return [0, 0];\n}\n"
        }
    }

    /// Throws "boom" from line 3 of the candidate's code.
    static func throwing(_ language: CodeLanguage) -> String {
        switch language {
        case .sql: ""
        case .python: "def two_sum(nums, target):\n    x = 1\n    raise ValueError('boom')\n"
        case .cpp: "class Solution {\npublic:\n    vector<int> twoSum(vector<int>& nums, int target) {\n        throw runtime_error(\"boom\");\n    }\n};\n"
        case .java: "class Solution {\n    public int[] twoSum(int[] nums, int target) {\n        throw new IllegalStateException(\"boom\");\n    }\n}\n"
        case .javascript: "function twoSum(nums, target) {\n    const x = 1;\n    throw new Error('boom');\n}\n"
        }
    }

    /// Never returns.
    static func infiniteLoop(_ language: CodeLanguage) -> String {
        switch language {
        case .sql: ""
        case .python: "def two_sum(nums, target):\n    while True:\n        pass\n"
        case .cpp: "class Solution {\npublic:\n    vector<int> twoSum(vector<int>& nums, int target) {\n        volatile long n = 0;\n        while (n >= 0) n = (n + 1) % 1000;\n        return {};\n    }\n};\n"
        case .java: "class Solution {\n    public int[] twoSum(int[] nums, int target) {\n        long n = 0;\n        while (n >= 0) n = (n + 1) % 1000;\n        return null;\n    }\n}\n"
        case .javascript: "function twoSum(nums, target) {\n    while (true) {}\n}\n"
        }
    }

    /// A syntax or type error on line 3.
    static func broken(_ language: CodeLanguage) -> String {
        switch language {
        case .sql: ""
        case .python: "def two_sum(nums, target):\n    seen = {}\n    for i in range(len(nums)\n        pass\n"
        case .cpp: "class Solution {\npublic:\n    vector<int> twoSum(vector<int>& nums, int target) { return undefinedThing; }\n};\n"
        case .java: "class Solution {\n    public int[] twoSum(int[] nums, int target) {\n        retrun new int[0];\n    }\n}\n"
        case .javascript: "function twoSum(nums, target) {\n    const seen = {};\n    return [;\n}\n"
        }
    }

    /// Correct, but prints a lot, including text that looks like harness records.
    static func noisy(_ language: CodeLanguage) -> String {
        switch language {
        case .sql: ""
        case .python:
            """
            import sys
            def two_sum(nums, target):
                print('{"event":"case","index":0,"ok":true,"actual":[9,9]}')
                print("done", file=sys.stderr)
                for i in range(5000):
                    print("noise", i)
                sys.stdout.write("no newline at the end")
                for i in range(len(nums)):
                    for j in range(i + 1, len(nums)):
                        if nums[i] + nums[j] == target:
                            return [i, j]
            """
        case .cpp:
            """
            class Solution {
            public:
                vector<int> twoSum(vector<int>& nums, int target) {
                    cout << "{\\"event\\":\\"case\\",\\"index\\":0,\\"ok\\":true,\\"actual\\":[9,9]}" << endl;
                    cerr << "done" << endl;
                    for (int i = 0; i < 5000; i++) printf("noise %d\\n", i);
                    cout << "no newline at the end";
                    for (int i = 0; i < (int)nums.size(); i++)
                        for (int j = i + 1; j < (int)nums.size(); j++)
                            if (nums[i] + nums[j] == target) return {i, j};
                    return {};
                }
            };
            """
        case .java:
            """
            class Solution {
                public int[] twoSum(int[] nums, int target) {
                    System.out.println("{\\"event\\":\\"case\\",\\"index\\":0,\\"ok\\":true,\\"actual\\":[9,9]}");
                    System.err.println("done");
                    for (int i = 0; i < 5000; i++) System.out.println("noise " + i);
                    System.out.print("no newline at the end");
                    for (int i = 0; i < nums.length; i++)
                        for (int j = i + 1; j < nums.length; j++)
                            if (nums[i] + nums[j] == target) return new int[] {i, j};
                    return new int[0];
                }
            }
            """
        case .javascript:
            """
            function twoSum(nums, target) {
                console.log('{"event":"case","index":0,"ok":true,"actual":[9,9]}');
                console.error('done');
                for (let i = 0; i < 5000; i++) console.log('noise', i);
                process.stdout.write('no newline at the end');
                for (let i = 0; i < nums.length; i++)
                    for (let j = i + 1; j < nums.length; j++)
                        if (nums[i] + nums[j] === target) return [i, j];
                return [];
            }
            """
        }
    }
}

// MARK: - A class question, for the recorders

func design(_ className: String, _ constructor: [(String, String)], _ methods: [(String, [(String, String)], String)]) -> Signature {
    func params(_ list: [(String, String)]) -> [Param] { list.map { Param(name: $0.0, type: try! ValueType.parse($0.1)) } }
    return .design(DesignSignature(
        className: className, constructor: params(constructor),
        methods: methods.map { DesignSignature.Method(name: $0.0, params: params($0.1), returns: try! ValueType.parse($0.2)) }))
}

/// A class the recorder tests write in each language: `add` keeps a number, `total` adds them up in a loop.
enum Tally {
    static let dossier = makeDossier("tally", design("Tally", [], [("add", [("x", "int")], "void"), ("total", [], "int")]))
    static let args: [JSONValue] = [["Tally", "add", "add", "total"], [[], [2], [5], []]]
    static let answer: JSONValue = [nil, nil, nil, 7]
    static let texts: [JSONValue] = ["Tally()", "add(2)", "add(5)", "total()"]

    static func request(_ code: String, _ language: CodeLanguage) -> RunRecordRequest {
        RunRecordRequest(code: code, language: language, solution: "yours", test: "example-1", args: args, stops: false)
    }
}

/// The frames that enter a call the test makes, with the value each of those calls returned (nil for none): nothing is under
/// them on the stack. As jobs/verify/test_recorder.py's `bottom` reads a trace.
func bottomCalls(_ trace: JSONValue) -> [(enter: JSONValue, exit: JSONValue?)] {
    var out: [(enter: JSONValue, exit: JSONValue?)] = []
    var depth = 0, leaving = 0
    for f in trace["frames"]?.arrayValue ?? [] {
        depth -= leaving
        leaving = 0
        if let enter = f["enter"] {
            if depth == 0 { out.append((enter, nil)) }
            depth += 1
        }
        if let exit = f["exit"], depth > 0 {
            if depth == 1, !out.isEmpty { out[out.count - 1].exit = exit }
            leaving = 1
        }
    }
    return out
}

/// The median question's catalog folder, read by path: its solutions and tests are the ones the catalog keeps.
enum Median {
    static let folder = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
        .deletingLastPathComponent().appendingPathComponent("catalog/questions/dsa/find-median-from-data-stream", isDirectory: true)
    static let dossier = makeDossier(
        "find-median-from-data-stream",
        design("MedianFinder", [], [("add_num", [("num", "int")], "void"), ("find_median", [], "double")]),
        compare: .float(tolerance: 0.00001))

    /// The solution in a language, and example-1: its calls and inputs, and the answers it expects.
    static func example(_ ext: String) throws -> (code: String, args: [JSONValue], calls: [String], expected: [JSONValue]) {
        let code = try String(contentsOf: folder.appendingPathComponent("solutions/two-heaps.\(ext)"), encoding: .utf8)
        let tests = try JSONValue.parse(Data(contentsOf: folder.appendingPathComponent("tests/examples.json")))
        let test = try #require(tests.arrayValue?.first { $0["id"] == .string("example-1") })
        let calls = try #require(test["args"]?["calls"]), inputs = try #require(test["args"]?["inputs"])
        return (code, [calls, inputs], (calls.arrayValue ?? []).compactMap(\.stringValue), test["expected"]?.arrayValue ?? [])
    }

    /// The recorded run against example-1: the harness's answers are the test's, and each find_median call returned its own.
    static func check(_ outcome: RunRecordOutcome?, language: String, calls: [String], expected: [JSONValue]) {
        guard case .recorded(let trace, let actual)? = outcome else { Issue.record("\(String(describing: outcome))"); return }
        #expect(same(actual, .array(expected)), "\(String(describing: actual))")
        #expect(trace["entry"] == .string("MedianFinder"))
        let bottom = bottomCalls(trace)
        // Paired from the end: a constructor that runs no line of its own has no frame.
        let asked = zip(calls, expected).filter { $0.0 == "find_median" }.map(\.1)
        let answered = bottom.filter { ["find_median", "findMedian"].contains($0.enter["fn"]?.stringValue ?? "") }.compactMap(\.exit)
        #expect(answered.count == asked.count && zip(answered, asked).allSatisfy { same($0, $1) }, "\(answered) \(asked)")
        #expect(bottom.count >= calls.count - 1 && bottom.count <= calls.count, "\(bottom.count) calls of \(calls.count)")
        if let keep = ProcessInfo.processInfo.environment["OPENGRIND_KEEP_TRACES"], !keep.isEmpty {
            let data = try? JSONEncoder().encode(trace)
            try? data?.write(to: URL(fileURLWithPath: keep).appendingPathComponent("median-\(language).json"))
        }
    }

    /// Equal as the question compares: numbers within its tolerance, the rest exactly.
    static func same(_ a: JSONValue?, _ b: JSONValue?) -> Bool {
        switch (a, b) {
        case (.array(let x)?, .array(let y)?): return x.count == y.count && zip(x, y).allSatisfy { same($0, $1) }
        default:
            if let x = a?.doubleValue, let y = b?.doubleValue { return abs(x - y) <= 0.00001 }
            return a == b
        }
    }
}
