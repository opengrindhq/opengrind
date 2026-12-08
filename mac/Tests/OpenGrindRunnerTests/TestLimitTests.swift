import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// A test's own time limit and a phase's Java stack. A test that sets neither runs as every test always has.
@Suite("A test's own limits")
struct TestLimitTests {
    static let nap = function("nap", [("ms", "int")], returns: "int")
    static let code = "import time\ndef nap(ms):\n    time.sleep(ms / 1000)\n    return ms\n"

    static func limited(_ id: String, _ ms: Int, limit: TestTimeLimit?) -> TestCase {
        TestCase(id: id, args: [.int(Int64(ms))], expected: .int(Int64(ms)), timeMs: limit)
    }

    @Test func aTestsOwnLimitReplacesTheRunnersPerTestLimit() async throws {
        try await requireInstalled(.python)
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(1), totalTimeout: .seconds(2)))
        let tests = [Self.limited("long", 1500, limit: .all(3000)), Self.limited("plain", 10, limit: nil)]
        let result = await runner.run(code: Self.code, language: .python, dossier: makeDossier("nap", Self.nap), tests: tests)
        #expect(result.status == .passed, "\(result.debugText)")
    }

    @Test func aCallThatReturnsOverItsLimitFailsItAsTimedOut() async throws {
        try await requireInstalled(.python)
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(5)))
        let tests = [Self.limited("slow", 400, limit: .perLanguage(["python": 100, "java": 5000])), Self.limited("after", 1, limit: nil)]
        let result = await runner.run(code: Self.code, language: .python, dossier: makeDossier("nap", Self.nap), tests: tests)
        #expect(result.status == .timeout, "\(result.debugText)")
        #expect(result.cases[0].status == .timeout)
        #expect(result.cases[0].error?.hasPrefix("Timed out: took") == true && result.cases[0].error?.hasSuffix("over its limit of 100 ms") == true)
        #expect(result.cases[1].passed, "the tests after it still run")
    }

    @Test func aKilledTestNamesItsOwnLimitNotTheSlack() async throws {
        try await requireInstalled(.python)
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .milliseconds(200)))
        let result = await runner.run(code: Self.code, language: .python, dossier: makeDossier("nap", Self.nap),
                                      tests: [Self.limited("stuck", 4000, limit: .all(300))])
        #expect(result.cases[0].error == "Timed out: took longer than 300 ms", "\(result.debugText)")
    }

    @Test func withoutALimitATestKeepsTheRunnersOwn() async throws {
        try await requireInstalled(.python)
        let runner = LocalCodeRunner(configuration: .forTests(perTestTimeout: .seconds(1)))
        let result = await runner.run(code: Self.code, language: .python, dossier: makeDossier("nap", Self.nap),
                                      tests: [Self.limited("slow", 1500, limit: .perLanguage(["java": 5000]))])
        #expect(result.cases[0].error == "Timed out: took longer than 1 s", "\(result.debugText)")
    }

    @Test func theRunsLimitGrowsByEachLargeTestsLimit() {
        let job = RunJob(configuration: .forTests(perTestTimeout: .seconds(2), totalTimeout: .seconds(10)),
                         toolchain: Toolchain(language: .java, version: "test", executable: "/usr/bin/true"),
                         checkerPython: nil, launcher: Launcher(sandboxed: false, stackKB: 8192))
        let large = TestCase(id: "big", args: [], expected: .null, timeMs: .perLanguage(["java": 3000, "python": 9000]))
        let plain = TestCase(id: "small", args: [], expected: .null)
        #expect(job.perTestTimeout(plain) == .seconds(2))
        #expect(job.perTestTimeout(large) == .seconds(5), "its limit in Java, and room for writing a long answer")
        #expect(job.totalTimeout([plain, large, large]) == .seconds(20))
        #expect(job.totalTimeout([plain]) == .seconds(10))
    }

    @Test func aStackIsSentOnlyWhenAPhaseSetsOne() throws {
        let tests = [TestCase(id: "a", args: [], expected: .null)]
        let plain = try JSONSerialization.jsonObject(with: JSONEncoder().encode(
            HarnessSpec(signature: Self.nap, language: .java, sourceFile: "Solution.java", tests: tests, outputLimit: 10))) as! [String: Any]
        #expect(plain["stackMb"] == nil)
        let small = try JSONSerialization.jsonObject(with: JSONEncoder().encode(
            HarnessSpec(signature: Self.nap, language: .java, sourceFile: "Solution.java", tests: tests, outputLimit: 10, stackMb: 8))) as! [String: Any]
        #expect(small["stackMb"] as? Int == 8)
    }

    @Test func runsOfGroupsMergeIntoOne() {
        let a = RunResult(status: .passed, language: .java, cases: [], message: nil, wallTimeMs: 5)
        let b = RunResult(status: .runtimeError, language: .java, cases: [], message: "StackOverflowError", wallTimeMs: 7)
        let merged = RunJob.merged([a, b], language: .java)
        #expect(merged.status == .runtimeError && merged.message == "StackOverflowError" && merged.wallTimeMs == 12)
    }
}
