import Foundation
import OpenGrindCore
import OpenGrindRunner
import Synchronization
import Testing
@testable import OpenGrindDossier

// An app task's session on the small fixture app (`shared/fixtures/dossier/codebase-app-page.json`): the framework's runs scripted
// by a fake, then one real run of each framework through the runner.

/// Answers each app run with the next scripted report, made from the test files it was given, and remembers what each run sent.
final class CodebaseFakeAppRunner: CodeRunner {
    struct Call: Sendable {
        var framework: String
        var files: [String: String]
        var tests: [String]
    }

    private let calls = Mutex<[Call]>([])
    private let script = Mutex<[@Sendable (Call) -> AppReport]>([])

    var runs: [Call] { calls.withLock { $0 } }
    /// The next runs' reports, in order; a run past the list passes every test it was given.
    func then(_ reports: (@Sendable (Call) -> AppReport)...) { script.withLock { $0 += reports } }

    func availableLanguages() async -> [CodeLanguage] { [.python, .java, .javascript] }

    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        Issue.record("an app task ran as a project")
        return RunResult(status: .internalError, language: language, cases: [], wallTimeMs: 0)
    }

    func run(app files: [String: String], framework: String, tests: [String]) async -> AppReport {
        let call = Call(framework: framework, files: files, tests: tests)
        calls.withLock { $0.append(call) }
        let next = script.withLock { $0.isEmpty ? nil : $0.removeFirst() }
        return next?(call) ?? CodebaseAppFixture.report(call, failing: [])
    }
}

enum CodebaseAppFixture {
    static let page = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../../shared/fixtures/dossier/codebase-app-page.json")
        .standardized

    static func question() throws -> CodebaseQuestion { try CodebasePage.question(page: Data(contentsOf: page)) }

    /// The fixture's tests by the files that hold them, in Django's names.
    static let django: [String: [String]] = [
        "notes/test_task.py": ["creates-a-note", "lists-notes-newest-first", "rejects-an-empty-title", "archives-a-note"],
        "notes/test_hidden.py": ["rejects-a-blank-title", "keeps-the-title-trimmed", "archiving-an-unknown-note-is-not-found"],
    ]

    /// Django's name for a test id: `Class.test_snake_case`.
    static func djangoName(_ id: String) -> String { "NotesTests.test_" + id.replacingOccurrences(of: "-", with: "_") }

    /// A finished run of the test files `call` was given, every test passing but `failing`, each failure pointing at the service.
    static func report(_ call: CodebaseFakeAppRunner.Call, failing: Set<String>) -> AppReport {
        let ids = call.tests.flatMap { django[$0] ?? [] }
        return AppReport(compiled: true, tests: ids.map { id in
            failing.contains(id)
                ? .init(id: djangoName(id), passed: false, message: "AssertionError: 200 != 201", file: "notes/service.py", line: 12, ms: 3)
                : .init(id: djangoName(id), passed: true, ms: 2)
        }, runMs: 900)
    }
}

@MainActor
@Suite struct CodebaseAppSessionTests {
    static func session(_ format: CodebaseFormat = .onYourOwn, runner: CodebaseFakeAppRunner) throws -> CodebaseSession {
        try CodebaseSession(question: CodebaseAppFixture.question(), format: format, language: .python, runner: runner, clock: ManualClock(),
                            assistant: format.withAI ? CodebasePages.assistant(CodebaseFakeModel()) : nil)
    }

    @Test func aRunSendsTheVisibleTestFilesAndCountsTheFailures() async throws {
        let runner = CodebaseFakeAppRunner()
        runner.then { CodebaseAppFixture.report($0, failing: ["creates-a-note", "lists-notes-newest-first"]) }
        let session = try Self.session(runner: runner)
        #expect(session.framework?.id == "django")
        let run = try #require(await session.run())

        let call = try #require(runner.runs.first)
        #expect(call.framework == "django")
        #expect(call.tests == ["notes/test_task.py"], "Run sends the visible test file only")
        #expect(call.files["notes/test_hidden.py"] == nil)
        #expect(run.dossier.tests.map(\.id) == ["creates-a-note", "lists-notes-newest-first", "rejects-an-empty-title"])
        #expect(run.result.status == .failed)
        #expect(run.opened == nil)
        let line = try #require(session.log.lines.first { if case .run = $0.action { true } else { false } })
        #expect(line.action == .run(phase: "fix", passed: 1, of: 3))
        #expect(line.failed?.counts == [.wrong: 2])
    }

    @Test func aRunThatPassesTheOpenPhaseOpensTheNext() async throws {
        let runner = CodebaseFakeAppRunner()
        runner.then { CodebaseAppFixture.report($0, failing: ["archives-a-note"]) }
        let session = try Self.session(runner: runner)
        let run = try #require(await session.run())
        #expect(run.opened == "build", "the build phase's own failing test doesn't hold the fix phase shut")
        #expect(session.progress.open.map(\.id) == ["fix", "build"])
        #expect(session.log.lines.last?.action == .phaseOpened(phase: "build"))
    }

    @Test func finishRunsTheHiddenTestFilesAndCountsThemUnnamed() async throws {
        let runner = CodebaseFakeAppRunner()
        runner.then { CodebaseAppFixture.report($0, failing: ["keeps-the-title-trimmed"]) }
        let session = try Self.session(runner: runner)
        let verdict = try #require(await session.finish())

        let call = try #require(runner.runs.first)
        #expect(call.tests == ["notes/test_hidden.py", "notes/test_task.py"])
        #expect(call.files["notes/test_hidden.py"] != nil, "the hidden file is merged into the project for this run only")
        #expect(session.project.files["notes/test_hidden.py"] == nil)
        let fix = try #require(verdict.outcomes(order: session.question.phases).first)
        #expect(fix.examples == .init(passed: 3, total: 3))
        #expect(fix.hidden == .init(passed: 1, total: 2))
        #expect(fix.failed?.counts == [.wrong: 1])
        #expect(session.phasesPassed.isEmpty)
    }

    @Test func anAssessmentsSubmitRunsEveryPhase() async throws {
        let runner = CodebaseFakeAppRunner()
        let session = try Self.session(.assessment, runner: runner)
        let run = try await session.submit()
        #expect(Set(run.dossier.tests.map(\.id)) == Set(CodebaseAppFixture.django.values.flatMap { $0 }))
        #expect(runner.runs.first?.tests == ["notes/test_hidden.py", "notes/test_task.py"])
        #expect(session.phasesPassed == ["fix", "build"])
    }

    @Test func aCompileErrorCountsEveryTestAsNotCompiled() async throws {
        let runner = CodebaseFakeAppRunner()
        runner.then { _ in
            AppReport(compiled: false, compileErrors: [.init(file: "notes/service.py", line: 7, message: "SyntaxError: invalid syntax")])
        }
        let session = try Self.session(runner: runner)
        let run = try #require(await session.run())
        #expect(run.result.status == .compileError)
        #expect(run.result.message == "notes/service.py:7: SyntaxError: invalid syntax")
        let line = try #require(session.log.lines.first)
        #expect(line.failed?.counts == [.compile: 3])
        #expect(line.failed?.text == "3 didn't compile")
        let output = CodebaseAppRun.output(try #require(run.report), tests: run.dossier.tests, language: .python)
        #expect(output.map(\.kind) == [.compile])
        #expect(output.first?.title == "notes/service.py:7: SyntaxError: invalid syntax")
    }

    @Test func aTimeoutCountsTheTestsItStoppedAsTooSlow() async throws {
        let runner = CodebaseFakeAppRunner()
        runner.then { _ in
            AppReport(compiled: true, tests: [.init(id: CodebaseAppFixture.djangoName("creates-a-note"), passed: true)], outcome: .timedOut,
                      message: "Stopped: the tests took longer than 1 minute.")
        }
        let session = try Self.session(runner: runner)
        let run = try #require(await session.run())
        #expect(run.result.status == .timeout)
        #expect(session.log.lines.first?.failed?.counts == [.slow: 2])
        let output = CodebaseAppRun.output(try #require(run.report), tests: run.dossier.tests, language: .python)
        #expect(output.map(\.kind) == [.stopped, .passed])
    }

    @Test func theOutputListsFailingTestsFirstWithTheirPlace() async throws {
        let runner = CodebaseFakeAppRunner()
        runner.then { CodebaseAppFixture.report($0, failing: ["rejects-an-empty-title"]) }
        let session = try Self.session(runner: runner)
        let run = try #require(await session.run())
        let output = CodebaseAppRun.output(try #require(run.report), tests: run.dossier.tests, language: .python)
        #expect(output.map(\.title) == ["rejects-an-empty-title", "creates-a-note", "lists-notes-newest-first"])
        #expect(output.first?.place == "notes/service.py:12")
        #expect(output.first?.message == "AssertionError: 200 != 201")
        #expect(!output.contains { $0.title == "archives-a-note" }, "a test of a phase that isn't open isn't listed")
    }

    @Test func aTestsOutputShowsWithItAndTheConsoleOnlyForARunOfVisibleTests() async throws {
        let printed: @Sendable (CodebaseFakeAppRunner.Call) -> AppReport = { call in
            var report = CodebaseAppFixture.report(call, failing: ["rejects-an-empty-title"])
            for index in report.tests.indices { report.tests[index].output = "printed by \(report.tests[index].id)" }
            report.output = report.tests.compactMap(\.output).joined(separator: "\n")
            return report
        }
        let runner = CodebaseFakeAppRunner()
        runner.then(printed, printed)
        let session = try Self.session(runner: runner)
        let run = try #require(await session.run())
        let report = try #require(run.report)
        let output = CodebaseAppRun.output(report, tests: run.dossier.tests.filter(\.visible), language: .python)
        #expect(output.first?.output == "printed by NotesTests.test_rejects_an_empty_title")
        #expect(output.allSatisfy { $0.output != nil })
        #expect(CodebaseAppRun.console(report, tests: run.dossier.tests)?.contains("printed by NotesTests.test_creates_a_note") == true)
        #expect(CodebaseCandidateScreen.describe(run).contains("  printed: printed by NotesTests.test_rejects_an_empty_title"))

        let verdict = try #require(await session.finish())
        let judged = try #require(verdict.report)
        #expect(CodebaseAppRun.console(judged, tests: verdict.dossier.tests) == nil, "a run with hidden tests shows no console")
        let shown = CodebaseAppRun.output(judged, tests: verdict.dossier.tests.filter(\.visible), language: .python)
        #expect(!shown.contains { $0.output?.contains("blank") == true }, "a hidden test's output is never listed")
    }

    @Test func aCrashedRunWithHiddenTestsSaysOnlyWhatStoppedIt() async throws {
        let crashed: @Sendable (CodebaseFakeAppRunner.Call) -> AppReport = { _ in
            AppReport(compiled: true, outcome: .crashed, message: "The tests stopped before reporting (exited(1)).\nBody = {\"hidden\":\"data\"}")
        }
        let runner = CodebaseFakeAppRunner()
        runner.then(crashed, crashed)
        let session = try Self.session(runner: runner)
        let run = try #require(await session.run())
        #expect(run.report?.message?.contains("hidden") == true, "a run of the visible tests keeps the whole message")
        let verdict = try #require(await session.finish())
        #expect(verdict.report?.message == "The tests stopped before reporting (exited(1)).")
        #expect(verdict.result.message == "The tests stopped before reporting (exited(1)).")
    }

    @Test func aSimulatedCandidateSeesTheRunAsTheRoomListsIt() async throws {
        let runner = CodebaseFakeAppRunner()
        runner.then { CodebaseAppFixture.report($0, failing: ["rejects-an-empty-title"]) }
        let session = try Self.session(runner: runner)
        let run = try #require(await session.run())
        let seen = CodebaseCandidateScreen.describe(run)
        #expect(seen.hasPrefix("1 of 3 tests failed (0.9 s)"))
        #expect(seen.contains("FAIL rejects-an-empty-title at notes/service.py:12\n  AssertionError: 200 != 201"))
        #expect(!seen.contains("archives-a-note"))
        let screen = CodebaseCandidateScreen.render(session, opened: [], done: [], promptsLeft: 1, runsLeft: 1)
        #expect(screen.contains("notes/test_task.py (") && screen.contains("lines), read-only test file"))
        var opened: [String] = []
        let edit = CodebaseMove(.edit, file: "notes/test_task.py", text: "")
        #expect(CodebaseSimulation.apply(edit: edit, session: session, opened: &opened) == "notes/test_task.py is a test file you can read but not change")
    }

    @Test func theVisibleTestFilesCantBeChanged() async throws {
        let runner = CodebaseFakeAppRunner()
        let session = try Self.session(runner: runner)
        let file = "notes/test_task.py"
        let before = try #require(session.project.files[file])
        #expect(session.readOnly == [file])
        session.edit(file: file, text: "")
        session.remove(file: file)
        session.rename(file: file, to: "notes/test_mine.py")
        #expect(session.paste("x", into: file, text: "x") == nil)
        #expect(session.project.files[file] == before)
        #expect(session.log.lines.isEmpty)
    }

    @Test func aTestIDIsTheNameInKebabCase() {
        for name in ["createsANote", "test_creates_a_note", "creates a note", "creates-a-note"] {
            #expect(CodebaseAppRun.testID(name) == "creates-a-note")
        }
        #expect(CodebaseAppRun.testID("rejects401WhenNoToken") == CodebaseAppRun.testID("test_rejects_401_when_no_token"))
        #expect(CodebaseAppRun.testID("readsHTTPHeaders") == "reads-http-headers")
        #expect(CodebaseAppRun.testID(reported: "NotesTaskTest.createsANote", language: .java) == "creates-a-note")
        #expect(CodebaseAppRun.testID(reported: "notes > creates a note.", language: .javascript) == "notes-creates-a-note")
    }
}

/// One real run of the fixture task in each framework, through the runner and its sandbox, skipped with the reason when the
/// runtime is missing or the packages can't be downloaded. The start has the task's bugs, so its fix tests fail.
@MainActor
@Suite(.serialized) struct CodebaseAppRealRunTests {
    /// The packages where `AppRunTests` and `jobs/verify/apps_run.py` keep them, so they download once per Mac.
    static let packages = PackageStore(root: URL(fileURLWithPath: ProcessInfo.processInfo.environment["OPENGRIND_PACKAGES"]
        ?? FileManager.default.homeDirectoryForCurrentUser.appending(path: ".cache/opengrind-packages").path))
    static let runner = LocalCodeRunner(configuration: .forTests())

    /// The real runner with the test packages.
    struct Real: CodeRunner {
        func availableLanguages() async -> [CodeLanguage] { await runner.availableLanguages() }
        func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
            await runner.run(code: code, language: language, dossier: dossier, tests: tests)
        }
        func run(app files: [String: String], framework: String, tests: [String]) async -> AppReport {
            guard let stack = Stacks.named(framework) else { return .unavailable(framework) }
            return await runner.run(app: files, stack: stack, tests: tests, packages: packages)
        }
    }

    @Test(arguments: ["django", "express", "spring-boot"])
    func theStartFailsItsFixTestsAndFinishJudges(framework: String) async throws {
        let stack = try #require(Stacks.named(framework))
        if !TestInputs.need(await Self.runner.availableLanguages().contains(stack.language), stack.language.displayName, run: "an install of \(stack.language.displayName)") {
            try Test.cancel("\(stack.language.displayName) is not installed on this Mac")
        }
        do {
            _ = try await Self.packages.provide(stack)
        } catch {
            if TestInputs.noSkips { throw error }
            try Test.cancel("\(stack.name)'s packages couldn't be downloaded: \(error)")
        }
        let session = try CodebaseSession(question: CodebaseAppFixture.question(), format: .onYourOwn, language: stack.language, runner: Real(),
                                          clock: ManualClock())
        let run = try #require(await session.run())
        let report = try #require(run.report)
        #expect(report.outcome == .finished, "\(report.message ?? "")")
        #expect(run.result.testedCases.count == 3, "every visible fix test has a result: \(report.tests.map(\.id))")
        #expect(!run.result.cases.contains { $0.status == .notRun }, "\(report.tests.map(\.id))")
        #expect(run.result.cases.contains { !$0.passed }, "the start's bugs fail a fix test")
        #expect(run.opened == nil)

        let verdict = try #require(await session.finish())
        let fix = try #require(verdict.outcomes(order: session.question.phases).first)
        #expect(fix.hidden.total == 2)
        #expect(!verdict.result.cases.contains { $0.status == .notRun }, "\(verdict.report?.tests.map(\.id) ?? [])")
    }
}
