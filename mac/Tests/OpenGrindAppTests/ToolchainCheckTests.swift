import Foundation
import OpenGrindCore
import OpenGrindRunner
import Synchronization
import Testing
@testable import OpenGrindApp

/// A look for the toolchains that a busy Mac didn't answer in time is never shown as "Not found" (28 Nov): Settings says it couldn't
/// check, the start sheet keeps the learner's language, the look is tried again, and Check again really looks again.
@MainActor
@Suite("Toolchains a busy Mac didn't answer about")
struct ToolchainCheckTests {
    final class Looks: Sendable {
        private let count = Mutex(0)
        let unanswered: Int
        init(unanswered: Int) { self.unanswered = unanswered }
        var made: Int { count.withLock { $0 } }

        func look() -> ToolchainDetection {
            let n = count.withLock { $0 += 1; return $0 }
            let found = [Toolchain(language: .cpp, version: "Apple clang 21.0.0", executable: "/usr/bin/false")]
            return n <= unanswered
                ? ToolchainDetection(toolchains: found, unchecked: [.python])
                : ToolchainDetection(toolchains: found + [Toolchain(language: .python, version: "Python 3.14.7", executable: "/usr/bin/false")])
        }
    }

    private static func runner(_ looks: Looks) -> LocalCodeRunner {
        LocalCodeRunner(configuration: LocalCodeRunner.Configuration(sandbox: false), locate: { looks.look() }, sandboxProbe: { false })
    }

    @Test func aLanguageNotCheckedIsNeitherInstalledNorMissing() {
        let report = ToolchainReport(toolchains: [], unchecked: [.python])
        let python = report.rows[0]
        #expect(python.language == .python)
        #expect(python.detail == "Couldn't check just now")
        #expect(python.installCommand == nil, "no install command for a language that may well be there")
        #expect(!report.missing.contains(.python))
        #expect(!report.installed.contains(.python))
        #expect(report.runnable == [.python])
        #expect(SetupModel.resolvedLanguage(preferred: .python, installed: report.runnable) == .python)
        #expect(!report.isComplete)
    }

    @Test func anUnansweredLookIsTriedAgainUntilItAnswers() async throws {
        let temp = TemporaryDirectory()
        let looks = Looks(unanswered: 1)
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]), runner: Self.runner(looks))
        app.toolchainRetryDelays = [.zero, .zero]
        // The launch's own look runs too; this one waits for it and then looks again.
        await app.detectToolchains()
        try await eventually { !app.isCheckingToolchains && app.toolchains?.isComplete == true }
        #expect(app.toolchains?.installed.contains(.python) == true)
        #expect(app.toolchains?.missing.isEmpty == false, "Java and Node are really missing here")
    }

    /// The app's own look gave up with Python unanswered; a Run's look answers later. The app learns of it: Settings shows Python,
    /// and lessons get their live try, with no Check again.
    @Test func aLaterLookByARunPutsWhatItFoundOnScreen() async throws {
        let temp = TemporaryDirectory()
        let looks = Looks(unanswered: 1)
        let runner = Self.runner(looks)
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]), runner: runner)
        app.toolchainRetryDelays = []
        try await eventually("the app's own look ended") { app.toolchainsCheckedAt != nil && !app.isCheckingToolchains }
        #expect(app.toolchains?.isComplete == false)
        #expect(!app.canRecordRuns)
        _ = await runner.detection()  // what a Run does first
        try await eventually("the app heard the later look") { app.toolchains?.installed.contains(.python) == true }
        try await eventually("the live try is back") { app.canRecordRuns }
    }

    @Test func checkAgainLooksAgain() async throws {
        let temp = TemporaryDirectory()
        let looks = Looks(unanswered: 0)
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]), runner: Self.runner(looks))
        try await eventually { app.toolchainsCheckedAt != nil && !app.isCheckingToolchains }
        let before = looks.made
        await app.detectToolchains()
        #expect(looks.made == before + 1)
    }
}
