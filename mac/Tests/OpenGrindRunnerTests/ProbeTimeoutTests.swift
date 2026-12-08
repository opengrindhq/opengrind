import Foundation
import OpenGrindCore
import Synchronization
import Testing
@testable import OpenGrindRunner

/// A probe that gives up waiting on a busy Mac is "not checked yet", never "not installed" and never "no sandbox" (28 Nov): the
/// answer isn't kept, a run looks again, and nothing of the learner's runs unsandboxed because the check didn't answer.
@Suite("Probes that don't answer in time")
struct ProbeTimeoutTests {
    /// Counts the looks; the first `unanswered` of them come back with Python not checked.
    final class Looks: Sendable {
        private let count = Mutex(0)
        let unanswered: Int
        init(unanswered: Int) { self.unanswered = unanswered }
        var made: Int { count.withLock { $0 } }

        func look() -> ToolchainDetection {
            let n = count.withLock { $0 += 1; return $0 }
            return n <= unanswered
                ? ToolchainDetection(toolchains: [], unchecked: [.python])
                : ToolchainDetection(toolchains: [Toolchain(language: .python, version: "Python 3.14.0", executable: "/usr/bin/false")])
        }
    }

    private static let dossier = makeDossier("add", function("add_up", [("a", "int")], returns: "int"))

    @Test func anUnansweredLookIsNotKeptAndARunSaysSoInsteadOfNotInstalled() async {
        let looks = Looks(unanswered: 2)
        let runner = LocalCodeRunner(
            configuration: .forTests(sandbox: false), locate: { looks.look() }, sandboxProbe: { false })
        let first = await runner.detection()
        #expect(first.unchecked == [.python])
        #expect(first.toolchains.isEmpty)
        // Not known to be missing: still offered.
        #expect(await runner.availableLanguages().contains(.python))
        // The next call looks again, and this time Python answers.
        let second = await runner.detection()
        #expect(second.toolchains.map(\.language) == [.python])
        #expect(looks.made == 3)
        // Kept now: no further looks.
        _ = await runner.detection()
        #expect(looks.made == 3)
    }

    @Test func aRunOnALanguageThatWasNotCheckedSaysTheMacDidNotAnswer() async {
        let looks = Looks(unanswered: 100)
        let runner = LocalCodeRunner(configuration: .forTests(sandbox: false), locate: { looks.look() }, sandboxProbe: { false })
        let result = await runner.run(code: "", language: .python, dossier: Self.dossier, tests: [test("t", [1], 1)])
        #expect(result.status == .unavailable)
        #expect(result.message?.contains("isn't installed") == false, "\(result.message ?? "")")
        #expect(result.message?.contains("Couldn't check for Python") == true, "\(result.message ?? "")")
    }

    @Test func aRunWhileTheSandboxCheckHasNotAnsweredDoesNotRunUnsandboxed() async {
        let probes = Mutex(0)
        let runner = LocalCodeRunner(
            configuration: .forTests(sandbox: true),
            toolchains: [Toolchain(language: .python, version: "Python 3.14.0", executable: "/usr/bin/false")],
            locate: { ToolchainDetection(toolchains: []) },
            sandboxProbe: { probes.withLock { $0 += 1 }; return nil })
        let result = await runner.run(code: "", language: .python, dossier: Self.dossier, tests: [test("t", [1], 1)])
        #expect(result.status == .unavailable)
        #expect(result.message?.contains("sandbox") == true, "\(result.message ?? "")")
        #expect(await runner.launcherIfChecked() == nil)
        // Asked again each time, not remembered as "no sandbox".
        #expect(probes.withLock { $0 } >= 2)
    }

    /// A recorded try's answer, judged by a question's own checker: while the sandbox check hasn't answered, the same answer is not
    /// turned down. The check is asked again first, as a Run asks.
    @Test func anUnansweredSandboxCheckNeverTurnsAnAnswerDown() async {
        let probes = Mutex(0)
        let runner = LocalCodeRunner(
            configuration: .forTests(sandbox: true),
            toolchains: [Toolchain(language: .python, version: "Python 3.14.0", executable: "/usr/bin/false")],
            locate: { ToolchainDetection(toolchains: []) },
            sandboxProbe: { probes.withLock { $0 += 1 }; return nil })
        let checker = CompareMode.custom(pythonChecker: "def check(args, expected, actual):\n    return actual == expected\n")
        #expect(await runner.accepts(.int(3), expected: .int(3), args: [], compare: checker))
        #expect(await runner.accepts(.int(4), expected: .int(3), args: [], compare: checker) == false)
        #expect(probes.withLock { $0 } >= 3, "asked again before judging")
    }

    /// A Homebrew Python that doesn't answer: the system's, found after it, is not kept the first time (it may be the older one).
    /// When the same program doesn't answer on the next look too, it is taken as hung for good and the answer is kept, so every Run
    /// doesn't pay for the look again.
    @Test func aCandidateThatHangsTwiceInARowStopsHoldingTheLookOpen() {
        let hung = "/opt/homebrew/bin/python3"
        let system = Toolchain(language: .python, version: "Python 3.9.6", executable: "/usr/bin/python3")
        let look = [ToolchainLocator.Look(language: .python, found: system, timedOut: [hung])]
        #expect(ToolchainLocator.judge(look, hungBefore: []).unchecked == [.python], "the first time, looked for again")
        #expect(ToolchainLocator.judge(look, hungBefore: [hung]).isComplete, "hung on the look before too: the system's Python is kept")
        #expect(ToolchainLocator.judge(look, hungBefore: ["/other"]).unchecked == [.python], "another program hung before: looked for again")
        let missing = [ToolchainLocator.Look(language: .python, found: nil, timedOut: [hung])]
        #expect(ToolchainLocator.judge(missing, hungBefore: [hung]).unchecked == [.python], "with nothing found it is never kept as missing")
    }

    @Test func checkAgainForgetsWhatWasFound() async {
        let looks = Looks(unanswered: 0)
        let runner = LocalCodeRunner(configuration: .forTests(sandbox: false), locate: { looks.look() }, sandboxProbe: { false })
        _ = await runner.detection()
        _ = await runner.detection()
        #expect(looks.made == 1)
        await runner.redetect()
        _ = await runner.detection()
        #expect(looks.made == 2)
    }

    @Test func aRememberedAnswerIsDroppedWhenAProbeInItTimedOut() async {
        let memo = ProbeMemo<Bool>()
        let calls = Mutex(0)
        @Sendable func body() async -> Bool {
            let n = calls.withLock { $0 += 1; return $0 }
            if n == 1 { ProbeWatch.current?.noteTimeout(); return false }
            return true
        }
        #expect(await memo.value(body) == false)
        #expect(await memo.value(body) == true)
        #expect(await memo.value(body) == true)
        #expect(calls.withLock { $0 } == 2)
    }

    /// The probe itself: a tool that outlasts every deadline is noted as a timeout, not as missing; one that exits is an answer.
    @Test(.timeLimit(.minutes(10)))
    func aProbeThatOutlastsItsDeadlinesIsNotedAsATimeout() async {
        let slow = await ProbeWatch.watchingTools { await ToolProbe.run("/bin/sleep", ["30"], deadlines: [.milliseconds(50), .milliseconds(50)]) }
        #expect(slow.value == nil)
        #expect(slow.tools == ["/bin/sleep"], "the program that didn't answer is named")
        let quick = await ProbeWatch.watching { await ToolProbe.run("/usr/bin/false", [], deadlines: [.seconds(120)]) }
        #expect(quick.value?.exit == .exited(1))
        #expect(!quick.timedOut)
        let absent = await ProbeWatch.watching { await ToolProbe.run("/nonexistent/tool", []) }
        #expect(absent.value == nil)
        #expect(!absent.timedOut)
    }
}
