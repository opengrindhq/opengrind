import Darwin
import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

@Suite("Limits and failure modes")
struct LimitsTests {
    static let hogSignature = function("hog", [("n", "int")], returns: "int")

    @Test(arguments: CodeLanguage.programming)
    func memoryHogHitsTheMemoryLimit(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(10), totalTimeout: .seconds(20), memoryLimitMB: 256))
        let code = switch language {
        case .sql: ""
        case .python: "def hog(n):\n    data = []\n    while True:\n        data.append(b'x' * 10_000_000)\n"
        case .cpp: "class Solution {\npublic:\n    int hog(int n) {\n        vector<string> data;\n        while (true) data.emplace_back(10000000, 'x');\n    }\n};\n"
        case .java: "class Solution {\n    public int hog(int n) {\n        List<int[]> data = new ArrayList<>();\n        while (true) data.add(new int[2_500_000]);\n    }\n}\n"
        case .javascript: "function hog(n) {\n    const data = [];\n    while (true) data.push(new Array(1000000).fill(n));\n}\n"
        }
        let result = await runner.run(code: code, language: language, dossier: makeDossier("hog", Self.hogSignature),
                                      tests: [test("hog", [1], 0), test("next", [2], 0)])
        #expect(result.status == .memoryLimit, "\(result.debugText)")
        #expect(result.cases.first?.error?.hasPrefix("Memory limit exceeded") == true, "\(result.debugText)")
    }

    @Test func outputFloodIsStopped() async throws {
        try await requireInstalled(.cpp)
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(600), totalTimeout: .seconds(600), outputLimitTotalBytes: 1 << 20))
        let code = "class Solution {\npublic:\n    int hog(int n) {\n        while (true) cout << \"spam spam spam\\n\";\n    }\n};\n"
        let result = await runner.run(code: code, language: .cpp, dossier: makeDossier("hog", Self.hogSignature), tests: [test("flood", [1], 0)])
        #expect(result.status == .runtimeError, "\(result.debugText)")
        #expect(result.cases.first?.error?.hasPrefix("Output limit exceeded") == true)
        #expect(result.cases.first?.stdout.hasPrefix("spam spam spam") == true)
        #expect(result.wallTimeMs < 60_000, "stopped by the output limit, not by its 600 s time limit")
    }

    @Test func onlyTheSlowTestTimesOut() async throws {
        try await requireInstalled(.python)
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(1)))
        let code = "def hog(n):\n    while n == 2:\n        pass\n    return n\n"
        let result = await runner.run(code: code, language: .python, dossier: makeDossier("hog", Self.hogSignature),
                                      tests: [test("a", [1], 1), test("slow", [2], 2), test("c", [3], 3)])
        #expect(result.status == .timeout, "\(result.debugText)")
        #expect(result.cases[0].passed)
        #expect(result.cases[1].error == "Timed out: took longer than 1 s")
        #expect(result.cases[2].error == "Not run: stopped after test 2 (timeout)")
        // What a reader goes by: one outcome per test, never the words above.
        #expect(result.cases.map(\.status) == [.passed, .timeout, .notRun])
        #expect(RunBrief(result, in: makeDossier("hog", Self.hogSignature)).notRunIDs == ["c"])
    }

    @Test func theRunAsAWholeHasATimeLimitToo() async throws {
        try await requireInstalled(.python)
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(1), totalTimeout: .milliseconds(1500)))
        // Each test takes 0.6 s: fine alone, too slow together.
        let code = "import time\ndef hog(n):\n    time.sleep(0.6)\n    return n\n"
        let tests = (1...5).map { test("t\($0)", [.int(Int64($0))], .int(Int64($0))) }
        let result = await runner.run(code: code, language: .python, dossier: makeDossier("hog", Self.hogSignature), tests: tests)
        #expect(result.status == .timeout, "\(result.debugText)")
        #expect(result.cases[0].passed, "\(result.debugText)")
        // Which test runs out of time depends on start-up time; the one that does says why,
        // and the rest don't run.
        let stopped = try #require(result.cases.firstIndex { !$0.passed })
        #expect(result.cases[stopped].error == "Timed out: all the tests together took longer than 1.5 s", "\(result.debugText)")
        #expect(result.cases[(stopped + 1)...].allSatisfy { $0.error?.hasPrefix("Not run") == true })
        #expect(result.cases[stopped].status == .timeout && result.cases[(stopped + 1)...].allSatisfy { $0.status == .notRun })
    }

    @Test func durationsReadNaturally() {
        #expect(RunJob.format(.seconds(2)) == "2 s")
        #expect(RunJob.format(.milliseconds(1500)) == "1.5 s")
        #expect(RunJob.format(.milliseconds(750)) == "750 ms")
    }

    @Test func timeoutKillsEveryProcessTheCodeStarted() async throws {
        try await requireInstalled(.python)
        // Without the sandbox the code may start processes; the process group still dies.
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(1), sandbox: false))
        let pidFile = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-pid-\(UUID().uuidString)").path
        defer { try? FileManager.default.removeItem(atPath: pidFile) }
        let code = """
        import subprocess
        def spawn(path):
            child = subprocess.Popen(["/bin/sleep", "30"])
            with open(path, "w") as f:
                f.write(str(child.pid))
            while True:
                pass
        """
        let dossier = makeDossier("spawn", function("spawn", [("path", "string")], returns: "int"))
        let result = await runner.run(code: code, language: .python, dossier: dossier, tests: [test("spawn", [.string(pidFile)], 0)])
        #expect(result.status == .timeout, "\(result.debugText)")
        let pid = try #require(Int32((try? String(contentsOfFile: pidFile, encoding: .utf8)) ?? ""))
        try await eventually("the sleep started by the candidate's code (pid \(pid)) is gone") { kill(pid, 0) != 0 }
    }

    @Test func cancellingTheTaskStopsTheRun() async throws {
        try await requireInstalled(.python)
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(600), totalTimeout: .seconds(600)))
        let started = ContinuousClock.now
        let task = Task {
            await runner.run(code: TwoSumCode.infiniteLoop(.python), language: .python, dossier: twoSum, tests: twoSumTests)
        }
        try await Task.sleep(for: .milliseconds(800))  // waits: lets the run start before the cancel; a cancel before it starts ends the same way
        task.cancel()
        let result = await task.value
        #expect(ContinuousClock.now - started < .seconds(60), "stopped by the cancel, not by its 600 s limit")
        #expect(result.status == .internalError && result.message == "cancelled", "\(result.debugText)")
    }

    @Test func codeThatFailsToLoadFailsEveryTest() async throws {
        try await requireInstalled(.python)
        let code = "raise RuntimeError('bad setup')\n\ndef two_sum(nums, target):\n    return [0, 1]\n"
        let result = await sharedRunner.run(code: code, language: .python, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .runtimeError, "\(result.debugText)")
        #expect(result.message == "RuntimeError: bad setup (line 1)")
        #expect(result.cases.count == 3 && result.cases.allSatisfy { $0.error == "RuntimeError: bad setup (line 1)" })
    }

    @Test func mainGuardDoesNotRunAndTopLevelOutputIsKept() async throws {
        try await requireInstalled(.python)
        let code = TwoSumCode.correct(.python) + "\nprint('loaded')\nif __name__ == '__main__':\n    raise SystemExit('local test code')\n"
        let result = await sharedRunner.run(code: code, language: .python, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .passed, "\(result.debugText)")
        #expect(result.cases.first?.stdout == "loaded\n")
        #expect(result.cases[1].stdout == "")
    }

    @Test func missingToolchainIsUnavailable() async {
        let runner = LocalCodeRunner(toolchains: [])
        // SQL needs no toolchain, so it is the one language a Mac with nothing installed can still run.
        #expect(await runner.availableLanguages() == [.sql])
        let result = await runner.run(code: "", language: .java, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .unavailable)
        #expect(result.message?.contains("brew install openjdk") == true)
    }

    @Test(arguments: CodeLanguage.programming)
    func noTestsStillChecksTheCode(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let good = await sharedRunner.run(code: TwoSumCode.correct(language), language: language, dossier: twoSum, tests: [])
        #expect(good.status == .passed && good.cases.isEmpty, "\(good.debugText)")
        let bad = await sharedRunner.run(code: TwoSumCode.broken(language), language: language, dossier: twoSum, tests: [])
        #expect(bad.status == .compileError, "\(bad.debugText)")
    }

    @Test func concurrentRunsDoNotInterfere() async throws {
        try await requireInstalled(.python)
        let results = await withTaskGroup(of: RunResult.self) { group in
            for i in 0..<8 {
                let code = i.isMultiple(of: 2) ? TwoSumCode.correct(.python) : TwoSumCode.wrong(.python)
                group.addTask { await sharedRunner.run(code: code, language: .python, dossier: twoSum, tests: twoSumTests) }
            }
            return await group.reduce(into: []) { $0.append($1) }
        }
        #expect(results.filter { $0.status == .passed }.count == 4)
        #expect(results.filter { $0.status == .failed }.count == 4)
    }

    @Test func workDirectoriesAreRemoved() async throws {
        try await requireInstalled(.python)
        let root = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-cleanup-\(UUID().uuidString)")
        defer { try? FileManager.default.removeItem(at: root) }
        let runner = LocalCodeRunner(configuration: .forTests(workDirectory: root))
        _ = await runner.run(code: TwoSumCode.correct(.python), language: .python, dossier: twoSum, tests: twoSumTests)
        #expect(try FileManager.default.contentsOfDirectory(atPath: root.path).isEmpty)
    }
}

@Suite("C++ runtime diagnostics")
struct CppDiagnosticsTests {
    @Test func signedOverflowIsNamedWithItsLine() async throws {
        try await requireInstalled(.cpp)
        let code = "class Solution {\npublic:\n    int twice(int x) {\n        return x * 2;\n    }\n};\n"
        let dossier = makeDossier("twice", function("twice", [("x", "int")], returns: "int"))
        let result = await sharedRunner.run(code: code, language: .cpp, dossier: dossier,
                                            tests: [test("big", [2_000_000_000], 4_000_000_000), test("small", [2], 4)])
        #expect(result.cases.map(\.passed) == [false, true], "\(result.debugText)")
        #expect(result.cases[0].error == "Runtime error: signed integer overflow: 2000000000 * 2 cannot be represented in type 'int' (line 4)")
    }

    @Test func nullListNodeAccessIsNamed() async throws {
        try await requireInstalled(.cpp)
        let code = "class Solution {\npublic:\n    int head(ListNode* node) {\n        return node->val;\n    }\n};\n"
        let dossier = makeDossier("head", function("head", [("node", "ListNode")], returns: "int"))
        let result = await sharedRunner.run(code: code, language: .cpp, dossier: dossier, tests: [test("empty", [[]], 0), test("one", [[5]], 5)])
        #expect(result.cases.map(\.passed) == [false, true], "\(result.debugText)")
        #expect(result.cases[0].error == "Runtime error: member access within null pointer of type 'ListNode' (line 4)")
    }

    /// opengrind_hardening.hpp turns EXTENSIVE mode's bare trap into libc++'s message. It leans on two libc++
    /// internal names: if they change, these errors become "a library check failed" and this test says so.
    @Test func aFailedLibraryCheckPrintsItsMessage() async throws {
        try await requireInstalled(.cpp)
        let code = """
        class Solution {
        public:
            int at(vector<int>& nums, int i) {
                if (i < 0) return vector<int>().front();
                return nums[i];
            }
        };

        """
        let dossier = makeDossier("at", function("at", [("nums", "list<int>"), ("i", "int")], returns: "int"))
        let tests = [test("past", [[1, 2, 3], 5], 0), test("empty", [[1], -1], 0), test("fine", [[1, 2, 3], 1], 2)]
        let result = await sharedRunner.run(code: code, language: .cpp, dossier: dossier, tests: tests)
        #expect(result.cases.map(\.passed) == [false, false, true], "\(result.debugText)")
        #expect(result.cases[0].error == "Runtime error: vector[] index out of bounds", "\(result.debugText)")
        #expect(result.cases[1].error == "Runtime error: front() called on an empty vector", "\(result.debugText)")
    }

    /// DEBUG hardening checks the whole tree on every erase: these 100,000 erases took 10.6 s in it, 3 ms without.
    @Test func erasingFromABigSetIsFast() async throws {
        try await requireInstalled(.cpp)
        let code = """
        class Solution {
        public:
            int drain(int n) {
                set<int> s;
                for (int i = 0; i < n; i++) s.insert(i);
                for (int i = 0; i < n; i++) s.erase(i);
                return (int) s.size();
            }
        };

        """
        let dossier = makeDossier("drain", function("drain", [("n", "int")], returns: "int"))
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(2), totalTimeout: .seconds(30)))
        let result = await runner.run(code: code, language: .cpp, dossier: dossier, tests: [test("big", [100_000], 0)])
        #expect(result.status == .passed, "\(result.debugText)")
        #expect((result.cases.first?.timeMs ?? .infinity) < 500, "\(result.debugText)")
    }

    @Test func unsupportedTypeExplainsWhatIsSupported() async throws {
        try await requireInstalled(.cpp)
        let code = "class Solution {\npublic:\n    int count(map<int, int> m) { return m.size(); }\n};\n"
        let dossier = makeDossier("count", function("count", [("m", "list<int>")], returns: "int"))
        let result = await sharedRunner.run(code: code, language: .cpp, dossier: dossier, tests: [test("t", [[1]], 1)])
        #expect(result.status == .compileError)
        #expect(result.message?.contains("can't pass or return a value of type") == true, "\(result.message ?? "")")
        #expect(result.message?.contains("map") == true)
    }

    @Test func redefiningListNodeGetsAHint() async throws {
        try await requireInstalled(.cpp)
        let code = "struct ListNode { int val; ListNode* next; };\nclass Solution {\npublic:\n    int head(ListNode* node) { return node ? node->val : 0; }\n};\n"
        let dossier = makeDossier("head", function("head", [("node", "ListNode")], returns: "int"))
        let result = await sharedRunner.run(code: code, language: .cpp, dossier: dossier, tests: [test("t", [[1]], 1)])
        #expect(result.status == .compileError)
        #expect(result.message?.contains("already defined for you") == true, "\(result.message ?? "")")
    }
}

@Suite("Java specifics")
struct JavaSpecificsTests {
    @Test func publicClassesAndOwnListNodeCompile() async throws {
        try await requireInstalled(.java)
        let code = """
        public class Solution {
            public List<Integer> values(ListNode head) {
                List<Integer> out = new ArrayList<>();
                for (; head != null; head = head.next) out.add(head.val);
                return out;
            }
        }
        class ListNode {
            int val;
            ListNode next;
            ListNode(int val) { this.val = val; }
        }
        """
        let dossier = makeDossier("values", function("values", [("head", "ListNode")], returns: "list<int>"))
        let result = await sharedRunner.run(code: code, language: .java, dossier: dossier, tests: [test("t", [[1, 2]], [1, 2])])
        #expect(result.status == .passed, "\(result.debugText)")
    }

    @Test func staticMethodsWork() async throws {
        try await requireInstalled(.java)
        let code = "class Solution {\n    public static int twice(int x) { return 2 * x; }\n}\n"
        let dossier = makeDossier("twice", function("twice", [("x", "int")], returns: "int"))
        let result = await sharedRunner.run(code: code, language: .java, dossier: dossier, tests: [test("t", [21], 42)])
        #expect(result.status == .passed, "\(result.debugText)")
    }

    @Test func argumentThatDoesNotFitTheDeclaredTypeIsExplained() async throws {
        try await requireInstalled(.java)
        let code = "class Solution {\n    public int twice(int x) { return 2 * x; }\n}\n"
        let dossier = makeDossier("twice", function("twice", [("x", "long")], returns: "long"))
        let result = await sharedRunner.run(code: code, language: .java, dossier: dossier, tests: [test("t", [5_000_000_000], 10_000_000_000)])
        #expect(result.status == .runtimeError, "\(result.debugText)")
        #expect(result.cases.first?.error?.contains("does not fit in an int") == true)
    }
}
