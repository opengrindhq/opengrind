import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// The behaviours every language must share, run against each installed toolchain.
@Suite("Runner behaviour per language")
struct RunnerBehaviourTests {
    @Test(arguments: CodeLanguage.programming)
    func correctSolutionPasses(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let result = await sharedRunner.run(code: TwoSumCode.correct(language), language: language, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .passed, "\(result.debugText)")
        #expect(result.passedCount == 3)
        #expect(result.cases.map(\.actual) == [[0, 1], [1, 2], [0, 1]])
        #expect(result.cases.allSatisfy { $0.timeMs >= 0 && $0.error == nil })
        #expect(result.language == language)
    }

    @Test(arguments: CodeLanguage.programming)
    func wrongAnswerFailsWithTheActualValue(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let result = await sharedRunner.run(code: TwoSumCode.wrong(language), language: language, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .failed, "\(result.debugText)")
        #expect(result.passedCount == 0)
        #expect(result.cases.first?.actual == [0, 0])
        #expect(result.cases.first?.error == nil)
        #expect(result.summary.contains("expected [0,1] got [0,0]"))
    }

    @Test(arguments: CodeLanguage.programming)
    func exceptionIsARuntimeErrorWithItsMessage(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let result = await sharedRunner.run(code: TwoSumCode.throwing(language), language: language, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .runtimeError, "\(result.debugText)")
        let error = try #require(result.cases.first?.error)
        let expected = switch language {
        case .sql: ""
        case .python: "ValueError: boom (line 3)"
        case .cpp: "std::runtime_error: boom"
        case .java: "IllegalStateException: boom (line 3)"
        case .javascript: "Error: boom (line 3)"
        }
        #expect(error == expected)
        // Every test ran: an exception doesn't stop the run.
        #expect(result.cases.count == 3 && result.cases.allSatisfy { $0.error == expected })
    }

    @Test(arguments: CodeLanguage.programming)
    func infiniteLoopTimesOutWithinTheLimit(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(1), totalTimeout: .seconds(20)))
        let result = await runner.run(code: TwoSumCode.infiniteLoop(language), language: language, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .timeout, "\(result.debugText)")
        #expect(result.cases.first?.error?.hasPrefix("Timed out") == true)
        // The rest are not run: an infinite loop usually hits every test.
        #expect(result.cases.dropFirst().allSatisfy { $0.error?.hasPrefix("Not run") == true })
        #expect(result.cases.first?.status == .timeout && result.cases.dropFirst().allSatisfy { $0.status == .notRun })
        // 1 s per test, plus compiling and starting the runtime on a busy machine.
        withinBudget(result.wallTimeMs < 1000 + 6000, "\(result.debugText)")
        #expect(result.summary.hasPrefix("Timed out after"))
    }

    @Test(arguments: CodeLanguage.programming)
    func compileErrorPointsAtTheCandidatesLine(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let result = await sharedRunner.run(code: TwoSumCode.broken(language), language: language, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .compileError, "\(result.debugText)")
        let message = try #require(result.message)
        #expect(message.hasPrefix("Line 3"), "\(message)")
        #expect(result.cases.map(\.testID) == twoSumTests.map(\.id) && result.cases.allSatisfy { $0.status == .notRun })
        #expect(result.testedCases.isEmpty && result.rejected == nil)
        // No harness file names leak into what the candidate reads.
        for leaked in ["main.cpp", "opengrind_runtime", "OpenGrindHarness", "harness.py", "harness.js"] {
            #expect(!message.contains(leaked), "\(message)")
        }
    }

    @Test(arguments: CodeLanguage.programming)
    func printingJunkDoesNotCorruptResults(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let result = await sharedRunner.run(code: TwoSumCode.noisy(language), language: language, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .passed, "\(result.debugText)")
        let first = try #require(result.cases.first)
        #expect(first.actual == [0, 1])
        #expect(first.stdout.hasPrefix("{\"event\":\"case\""))
        #expect(first.stdout.contains("done"))
        // 5000 lines don't fit in the 8 KB per-test capture.
        #expect(first.stdout.hasSuffix("[output truncated]"), "\(first.stdout.suffix(80))")
        #expect(first.stdout.utf8.count < 8192 + 100)
    }

    @Test(arguments: CodeLanguage.programming)
    func missingEntryPointIsACompileError(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let code = switch language {
        case .sql: ""
        case .python: "def twoSum(nums, target):\n    return [0, 1]\n"
        case .cpp: "class Solution {\npublic:\n    vector<int> two_sum(vector<int>& nums, int target) { return {0, 1}; }\n};\n"
        case .java: "class Solution {\n    public int[] two_sum(int[] nums, int target) { return new int[] {0, 1}; }\n}\n"
        case .javascript: "function two_sum(nums, target) { return [0, 1]; }\n"
        }
        let result = await sharedRunner.run(code: code, language: language, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .compileError, "\(result.debugText)")
        let name = language == .python ? "two_sum" : "twoSum"
        #expect(result.message?.contains(name) == true, "\(result.message ?? "")")
    }

    @Test(arguments: CodeLanguage.programming)
    func sandboxBlocksNetworkWritesAndProcesses(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        try #require(await sharedRunner.isSandboxed(), "sandbox-exec must work on this Mac")
        let outside = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-sandbox-probe-\(language.rawValue)-\(UUID().uuidString).txt").path
        try? FileManager.default.removeItem(atPath: outside)
        let dossier = makeDossier("probe", function("probe", [("path", "string")], returns: "string"))
        let result = await sharedRunner.run(code: SandboxProbe.code(language), language: language, dossier: dossier,
                                            tests: [test("probe", [.string(outside)], "network:denied,write:denied,spawn:denied")])
        #expect(result.status == .passed, "\(result.debugText)")
        #expect(!FileManager.default.fileExists(atPath: outside))
    }

    @Test(arguments: CodeLanguage.programming)
    func crashInOneTestDoesNotHideTheOthers(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        // Empty input crashes (C++: out-of-bounds on an empty vector; the others raise).
        let code = switch language {
        case .sql: ""
        case .python: "def first(nums):\n    return nums[0]\n"
        case .cpp: "class Solution {\npublic:\n    int first(vector<int>& nums) {\n        return nums[0];\n    }\n};\n"
        case .java: "class Solution {\n    public int first(int[] nums) {\n        return nums[0];\n    }\n}\n"
        case .javascript: "function first(nums) {\n    if (nums.length === 0) throw new RangeError('empty');\n    return nums[0];\n}\n"
        }
        let dossier = makeDossier("first", function("first", [("nums", "list<int>")], returns: "int"))
        let tests = [test("a", [[5, 6]], 5), test("empty", [[]], -1), test("b", [[7]], 7)]
        let result = await sharedRunner.run(code: code, language: language, dossier: dossier, tests: tests)
        #expect(result.status == .runtimeError, "\(result.debugText)")
        #expect(result.cases.map(\.passed) == [true, false, true], "\(result.debugText)")
        let error = try #require(result.cases[1].error)
        switch language {
        case .sql: ""
        case .python: #expect(error == "IndexError: list index out of range (line 2)")
        case .cpp: #expect(error == "Runtime error: vector[] index out of bounds", "\(error)")
        case .java: #expect(error == "ArrayIndexOutOfBoundsException: Index 0 out of bounds for length 0 (line 3)")
        case .javascript: #expect(error == "RangeError: empty (line 2)")
        }
    }

    @Test(arguments: CodeLanguage.programming)
    func deepRecursionIsAllowed(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let code = switch language {
        case .sql: ""
        case .python: "def depth(n):\n    return 0 if n == 0 else 1 + depth(n - 1)\n"
        case .cpp: "class Solution {\npublic:\n    int depth(int n) { return n == 0 ? 0 : 1 + depth(n - 1); }\n};\n"
        case .java: "class Solution {\n    public int depth(int n) { return n == 0 ? 0 : 1 + depth(n - 1); }\n}\n"
        case .javascript: "function depth(n) { return n === 0 ? 0 : 1 + depth(n - 1); }\n"
        }
        let dossier = makeDossier("depth", function("depth", [("n", "int")], returns: "int"))
        let result = await sharedRunner.run(code: code, language: language, dossier: dossier, tests: [test("deep", [100_000], 100_000)])
        #expect(result.status == .passed, "\(result.debugText)")
    }

    @Test(arguments: CodeLanguage.programming)
    func infiniteRecursionIsARuntimeError(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let code = switch language {
        case .sql: ""
        case .python: "def depth(n):\n    return 1 + depth(n + 1)\n"
        // Two calls, so the optimiser can't turn the recursion into a loop.
        case .cpp: "class Solution {\npublic:\n    int depth(int n) { return 1 + depth(n + 1) + depth(n + 2) * 0; }\n};\n"
        case .java: "class Solution {\n    public int depth(int n) { return 1 + depth(n + 1); }\n}\n"
        case .javascript: "function depth(n) { return 1 + depth(n + 1); }\n"
        }
        let dossier = makeDossier("depth", function("depth", [("n", "int")], returns: "int"))
        let result = await sharedRunner.run(code: code, language: language, dossier: dossier, tests: [test("forever", [0], 0), test("again", [1], 0)])
        #expect(result.status == .runtimeError, "\(result.debugText)")
        let error = try #require(result.cases.first?.error)
        switch language {
        case .sql: ""
        case .python: #expect(error.hasPrefix("RecursionError"))
        case .java: #expect(error.hasPrefix("StackOverflowError"))
        case .javascript: #expect(error.hasPrefix("RangeError: Maximum call stack size exceeded"))
        case .cpp: #expect(error.hasPrefix("Stack overflow"), "\(error)")
        }
        // The second test still ran after the first one crashed or threw.
        #expect(result.cases.count == 2 && result.cases[1].error != nil)
    }
}

enum SandboxProbe {
    /// Tries the network, a write outside the run directory, and starting a process, and
    /// reports `denied` only for the sandbox's EPERM, so an offline Mac can't fake a pass.
    static func code(_ language: CodeLanguage) -> String {
        switch language {
        case .sql: ""
        case .python:
            """
            import socket, subprocess
            def probe(path):
                try:
                    socket.create_connection(("1.1.1.1", 80), timeout=3).close()
                    net = "open"
                except PermissionError:
                    net = "denied"
                except OSError:
                    net = "error"
                try:
                    with open(path, "w") as f:
                        f.write("x")
                    write = "open"
                except PermissionError:
                    write = "denied"
                try:
                    subprocess.run(["/usr/bin/true"])
                    spawn = "open"
                except PermissionError:
                    spawn = "denied"
                return f"network:{net},write:{write},spawn:{spawn}"
            """
        case .cpp:
            """
            #include <arpa/inet.h>
            #include <netinet/in.h>
            #include <sys/socket.h>
            #include <unistd.h>
            class Solution {
            public:
                string probe(string path) {
                    int s = socket(AF_INET, SOCK_STREAM, 0);
                    sockaddr_in a{};
                    a.sin_family = AF_INET;
                    a.sin_port = htons(80);
                    inet_pton(AF_INET, "1.1.1.1", &a.sin_addr);
                    int r = connect(s, (sockaddr*)&a, sizeof a);
                    string out = r == 0 ? "network:open" : errno == EPERM ? "network:denied" : "network:error";
                    FILE* f = fopen(path.c_str(), "w");
                    out += f ? ",write:open" : errno == EPERM ? ",write:denied" : ",write:error";
                    if (f) fclose(f);
                    pid_t p = fork();
                    if (p == 0) _exit(0);
                    out += (p < 0 && errno == EPERM) ? ",spawn:denied" : ",spawn:open";
                    return out;
                }
            };
            """
        case .java:
            """
            import java.io.*;
            import java.net.*;
            class Solution {
                public String probe(String path) {
                    String net;
                    try (Socket s = new Socket()) { s.connect(new InetSocketAddress("1.1.1.1", 80), 3000); net = "open"; }
                    catch (IOException e) { net = String.valueOf(e.getMessage()).contains("Operation not permitted") ? "denied" : "error"; }
                    String write;
                    try (FileWriter w = new FileWriter(path)) { w.write("x"); write = "open"; }
                    catch (IOException e) { write = String.valueOf(e.getMessage()).contains("Operation not permitted") ? "denied" : "error"; }
                    String spawn;
                    try { new ProcessBuilder("/usr/bin/true").start().waitFor(); spawn = "open"; }
                    catch (Exception e) { spawn = "denied"; }
                    return "network:" + net + ",write:" + write + ",spawn:" + spawn;
                }
            }
            """
        case .javascript:
            // Node has no synchronous socket API, so a worker thread connects while the
            // main thread waits on a shared flag.
            """
            const fs = require('fs');
            const { Worker } = require('worker_threads');
            function probe(path) {
                const flag = new Int32Array(new SharedArrayBuffer(4));
                new Worker(`
                    const { workerData } = require('worker_threads');
                    const flag = new Int32Array(workerData);
                    const s = require('net').connect({ host: '1.1.1.1', port: 80 });
                    s.on('connect', () => { Atomics.store(flag, 0, 1); Atomics.notify(flag, 0); s.destroy(); });
                    s.on('error', (e) => { Atomics.store(flag, 0, e.code === 'EPERM' ? 2 : 3); Atomics.notify(flag, 0); });
                `, { eval: true, workerData: flag.buffer });
                Atomics.wait(flag, 0, 0, 4000);
                const net = ['none', 'open', 'denied', 'error'][flag[0]];
                let write;
                try { fs.writeFileSync(path, 'x'); write = 'open'; } catch (e) { write = e.code === 'EPERM' ? 'denied' : 'error'; }
                let spawn;
                try { require('child_process').execFileSync('/usr/bin/true'); spawn = 'open'; } catch (e) { spawn = e.code === 'EPERM' ? 'denied' : 'error'; }
                return `network:${net},write:${write},spawn:${spawn}`;
            }
            """
        }
    }
}
