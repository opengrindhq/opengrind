import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

@Suite("Naming, spec, toolchains, sandbox profile")
struct SupportTests {
    @Test func camelCase() {
        #expect(Naming.camelCase("two_sum") == "twoSum")
        #expect(Naming.camelCase("get") == "get")
        #expect(Naming.camelCase("add_num_2") == "addNum2")
        #expect(Naming.camelCase("twoSum") == "twoSum")
        #expect(Naming.camelCase("_private_name") == "privateName")
        #expect(Naming.member("two_sum", in: .python) == "two_sum")
        #expect(Naming.member("two_sum", in: .java) == "twoSum")
    }

    @Test func specUsesEachLanguagesNames() {
        let design = Signature.design(DesignSignature(
            className: "MedianFinder", constructor: [],
            methods: [.init(name: "add_num", params: [Param(name: "num", type: .int)], returns: .void),
                      .init(name: "find_median", params: [], returns: .double)]))
        let python = HarnessSpec(signature: design, language: .python, sourceFile: "solution.py", tests: [], outputLimit: 10)
        #expect(python.entry == "MedianFinder")
        #expect(python.methodNames == ["add_num": "add_num", "find_median": "find_median"])
        let java = HarnessSpec(signature: design, language: .java, sourceFile: "MedianFinder.java", tests: [], outputLimit: 10)
        #expect(java.methodNames == ["add_num": "addNum", "find_median": "findMedian"])
        let function = HarnessSpec(signature: twoSum.signature, language: .javascript, sourceFile: "solution.js", tests: twoSumTests, outputLimit: 10)
        #expect(function.entry == "twoSum")
        #expect(function.tests.count == 3)
    }

    @Test func designOperationsAreNormalisedToTheSignaturesNames() {
        let design = Signature.design(DesignSignature(
            className: "MedianFinder", constructor: [],
            methods: [.init(name: "add_num", params: [Param(name: "num", type: .int)], returns: .void)]))
        let args: [JSONValue] = [["MedianFinder", "addNum", "add_num", "mystery"], [[], [1], [2], []]]
        let normalized = HarnessSpec.normalizedArguments(args, for: design)
        #expect(normalized == [["MedianFinder", "add_num", "add_num", "mystery"], [[], [1], [2], []]])
        // Function problems are left alone.
        #expect(HarnessSpec.normalizedArguments([[1, 2], 3], for: twoSum.signature) == [[1, 2], 3])
    }

    @Test func javaOwnListNodeDetectionIgnoresComments() {
        #expect(!JavaAdapter.declaresClass("ListNode", in: "/**\n * class ListNode {\n */\nclass Solution {}"))
        #expect(!JavaAdapter.declaresClass("ListNode", in: "// class ListNode\nclass Solution {}"))
        #expect(!JavaAdapter.declaresClass("ListNode", in: "class ListNodeHelper {}"))
        #expect(JavaAdapter.declaresClass("ListNode", in: "class Solution {}\nclass ListNode { int val; }"))
    }

    @Test func javaOnlyATopLevelListNodeReplacesTheHarnesss() {
        #expect(!JavaAdapter.declaresClass("ListNode", in: "class LRUCache {\n    class ListNode { int key; }\n}"))
        #expect(!JavaAdapter.declaresClass("TreeNode", in: "class Solution {\n    private static class TreeNode { int val; }\n}"))
        // Braces and "class" inside literals and comments don't count.
        #expect(!JavaAdapter.declaresClass("ListNode", in: "class Solution {\n    String s = \"}\"; char c = '}'; /* } */\n    class ListNode {}\n}"))
        #expect(!JavaAdapter.declaresClass("ListNode", in: "class Solution {\n    String s = \"\"\"\n        }\n        \"\"\";\n    class ListNode {}\n}"))
        #expect(!JavaAdapter.declaresClass("ListNode", in: "class Solution { String s = \"class ListNode\"; }"))
        #expect(JavaAdapter.declaresClass("ListNode", in: "class Solution {\n    String s = \"{\";\n}\nclass ListNode { int val; }"))
        #expect(JavaAdapter.declaresClass("TreeNode", in: "public class Solution { int x; }\n\nclass TreeNode {\n    int val; TreeNode left, right;\n}"))
    }

    @Test func javaVersionParsing() {
        #expect(ToolchainLocator.javaVersion("openjdk version \"26.0.2.1\" 2026-08-18\nOpenJDK Runtime Environment") == "26.0.2.1")
        #expect(ToolchainLocator.javaVersion("java version \"1.8.0_402\"") == "1.8.0_402")
        #expect(ToolchainLocator.javaVersion("Unable to locate a Java Runtime.") == nil)
        #expect(ToolchainLocator.javaMajor("1.8.0_402") == 8)
        #expect(ToolchainLocator.javaMajor("11.0.2") == 11)
        #expect(ToolchainLocator.javaMajor("26.0.2.1") == 26)
    }

    @Test func pathEntriesComeBeforeHomebrewAndSystemDirectoriesLast() throws {
        let directory = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-path-\(UUID().uuidString)")
        try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        defer { try? FileManager.default.removeItem(at: directory) }
        let tool = directory.appendingPathComponent("opengrind-fake-tool").path
        FileManager.default.createFile(atPath: tool, contents: Data("#!/bin/sh\n".utf8), attributes: [.posixPermissions: 0o755])
        let found = ToolchainLocator.candidates(named: "opengrind-fake-tool", environment: ["PATH": "/usr/bin:\(directory.path)"], includeSystem: true)
        #expect(found == [tool])
        let pythons = ToolchainLocator.candidates(named: "python3", environment: ["PATH": "/usr/bin:/bin"], includeSystem: true)
        if let system = pythons.firstIndex(of: "/usr/bin/python3"), let brew = pythons.firstIndex(of: "/opt/homebrew/bin/python3") {
            #expect(brew < system)
        }
    }

    @Test func detectedToolchainsAreUsable() async {
        for toolchain in await sharedRunner.toolchains() {
            #expect(FileManager.default.isExecutableFile(atPath: toolchain.executable), "\(toolchain)")
            #expect(!toolchain.version.isEmpty)
            if toolchain.language == .java { #expect(toolchain.compiler != nil) }
            if toolchain.language == .cpp { #expect(toolchain.sysroot != nil) }
        }
    }

    @Test func sandboxProfile() {
        let run = Sandbox.profile(writableDirectory: "/private/var/folders/x/opengrind-run-1", allowProcessCreation: false)
        #expect(run.contains("(deny network*)"))
        #expect(run.contains("(allow file-write* (subpath \"/private/var/folders/x/opengrind-run-1\")"))
        #expect(run.contains("(deny process-fork)"))
        let compile = Sandbox.profile(writableDirectory: "/tmp/a\"b", allowProcessCreation: true)
        #expect(!compile.contains("process-fork"))
        #expect(compile.contains("(subpath \"/tmp/a\\\"b\")"))
    }

    @Test func workspaceUsesTheRealPath() throws {
        let workspace = try Workspace.create(in: FileManager.default.temporaryDirectory)
        defer { workspace.remove() }
        // The temporary directory is under /var, a symlink to /private/var.
        #expect(workspace.path.hasPrefix("/private/"))
        try workspace.write("a.txt", String(repeating: "x", count: 10_000) + "END")
        #expect(workspace.tail("a.txt", limit: 3) == "END")
        #expect(workspace.read("a.txt", limit: 5) == "xxxxx")
        #expect(workspace.read("missing.txt") == nil)
    }

    @Test func childProcessFootprintAndGroupKill() async throws {
        let directory = NSTemporaryDirectory()
        let output = directory + "opengrind-child-\(UUID().uuidString).txt"
        defer { try? FileManager.default.removeItem(atPath: output) }
        let child = try ChildProcess.spawn(.init(
            executable: "/bin/sleep", arguments: ["600"], environment: [:], directory: directory, stdoutPath: output, stderrPath: nil))
        #expect(child.pollExit() == nil)
        #expect(child.groupFootprint() > 0)
        let started = ContinuousClock.now
        let termination = await supervise(child, Watch(deadline: .now + .milliseconds(200)))
        #expect(termination == .killed(.timeout))
        #expect(ContinuousClock.now - started < .seconds(60), "killed at its deadline, not left to sleep its 600 s")
        #expect(child.pollExit() == .signaled(SIGKILL))
    }

    @Test func launchedRunIsNicedAndKeepsItsPid() async throws {
        let workspace = try Workspace.create(in: FileManager.default.temporaryDirectory)
        defer { workspace.remove() }
        let child = try Launcher(sandboxed: false, stackKB: 0).launch(
            Command(executable: "/bin/sleep", arguments: ["600"]), in: workspace, allowProcessCreation: false, cpuSeconds: 60,
            stdout: "out.txt", stderr: nil)
        // sh then nice exec, so the pid is the sleep's once its name says so.
        var name = ""
        for _ in 0..<200 where name != "sleep" {
            var buffer = [CChar](repeating: 0, count: 64)
            proc_name(child.pid, &buffer, 64)
            name = String(cString: buffer)
            if name != "sleep" { try await Task.sleep(for: .milliseconds(10)) }
        }
        #expect(name == "sleep")
        #expect(getpriority(PRIO_PROCESS, id_t(child.pid)) == min(getpriority(PRIO_PROCESS, 0) + 10, 20))
        let termination = await supervise(child, Watch(deadline: .now + .milliseconds(100)))
        #expect(termination == .killed(.timeout))
    }
}
