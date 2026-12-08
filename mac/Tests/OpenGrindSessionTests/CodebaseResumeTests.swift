import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// A Codebase practice kept to resume: what `resume.json` and `codebase.json` keep, what History reads of them, older records,
/// Finish into the kept folder, and a session brought back as it was.
@MainActor
@Suite("Codebase: keeping a practice to resume")
struct CodebaseResumeTests {
    /// Passes every example, so a run opens the next phase.
    struct PassingRunner: CodeRunner {
        func availableLanguages() async -> [CodeLanguage] { [.python] }
        func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
            let cases = tests.map { CaseResult(testID: $0.id, passed: true, visible: $0.visible, args: $0.args, expected: $0.expected, actual: $0.expected) }
            return RunResult(status: .passed, language: language, cases: cases, wallTimeMs: 2)
        }
    }

    /// Explain two questions, then fix, then build.
    static func question() -> CodebaseQuestion {
        var dossier = Fixtures.dossier(id: "cb-resume", title: "Resume fixture")
        dossier.tests = [
            TestCase(id: "fix-example", args: [1], expected: "one", visible: true, stage: "fix"),
            TestCase(id: "build-example", args: [2], expected: "two", visible: true, stage: "build"),
        ]
        return CodebaseQuestion(
            id: "cb-resume", title: "Resume fixture", summary: "", difficulty: .medium, track: "projects", topic: "engines", statement: "The brief.",
            formats: [.codeReading, .assessment, .onYourOwn],
            phases: [
                CodebasePhase(id: "explain", title: "Explain the code", kind: .explain, brief: "Answer them."),
                CodebasePhase(id: "fix", title: "Fix the bugs", kind: .fix, brief: "Fix them."),
                CodebasePhase(id: "build", title: "Build it", kind: .build, brief: "Build it."),
            ],
            start: [.python: BuildProject(language: .python, files: ["solution.py": "import pkg\n", "pkg/a.py": "x = 1\n"], entry: "solution.py")],
            explain: [
                CodebaseExplainQuestion(id: "e1", phase: "explain", question: "What does a.py hold?"),
                CodebaseExplainQuestion(id: "e2", phase: "explain", question: "Who reads it?"),
            ],
            methodPhases: [:], dossier: dossier, testsMissing: false)
    }

    /// A session that answered, ran once (opening build) and was 90 seconds in.
    static func worked(clock: ManualClock = ManualClock()) async throws -> CodebaseSession {
        let session = try CodebaseSession(question: question(), format: .onYourOwn, language: .python, runner: PassingRunner(), clock: clock)
        session.open(file: "pkg/a.py")
        try session.answer("e1", "A number.")
        try session.answer("e2", "solution.py.")
        session.edit(file: "pkg/a.py", text: "x = 2\n")
        clock.advance(by: 60)
        _ = await session.run()
        clock.advance(by: 30)
        return session
    }

    static func resume(_ session: CodebaseSession) -> CodebaseResume {
        CodebaseResume(
            step: session.progress.openCount, steps: session.phases.count, seconds: 90, gatePassed: session.progress.passed,
            openFiles: ["pkg/a.py", "solution.py"], activeFile: "pkg/a.py", answerDrafts: ["e1": "A number, edited"],
            revealedKeys: ["e1": "The count."], reading: ["README.md"], helpSessions: ["help-1"], kickoffClosed: true,
            updatedAt: Date(timeIntervalSince1970: 1_800_000_000))
    }

    @Test func aKeptPracticeRoundTrips() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let session = try await Self.worked()
        let resume = Self.resume(session)
        let started = Date(timeIntervalSince1970: 1_799_990_000)
        let directory = try store.keepCodebasePractice(
            session.attempt(), resume: resume, question: session.question, startedAt: started, candidateName: nil, settings: OpenGrindSettings())
        #expect(!FileManager.default.fileExists(atPath: directory.practiceURL.path), "nothing counts until it is finished")
        let entry = try #require(store.history().first)
        #expect(entry.kept == resume && !entry.isComplete && entry.openLabel == "Resume practice")
        #expect(entry.record.codebaseFormat == .onYourOwn && entry.record.startedAt == started)
        let kept = try #require(store.keptCodebasePractice(question: "cb-resume"))
        #expect(kept.attempt == session.attempt() && kept.resume == resume && kept.entry.id == directory.id)
        // Kept again: the same folder, the newer attempt.
        session.edit(file: "solution.py", text: "import pkg\nprint(1)\n")
        let again = try store.keepCodebasePractice(
            session.attempt(), resume: resume, question: session.question, startedAt: started, candidateName: nil, settings: OpenGrindSettings(),
            into: directory)
        #expect(again.id == directory.id && store.history().count == 1)
        #expect(store.keptCodebasePractice(question: "cb-resume")?.attempt.project.files["solution.py"] == "import pkg\nprint(1)\n")
        #expect(store.keptCodebasePractice(question: "another") == nil)
    }

    @Test func oldRecordsStillLoad() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let session = try await Self.worked()
        // A Codebase attempt saved before practices were kept: no resume.json, read as before.
        let saved = try store.saveCodebasePractice(session.attempt(), question: session.question, startedAt: Date(), candidateName: nil, settings: OpenGrindSettings())
        let entry = try #require(store.history().first)
        #expect(entry.kept == nil && entry.isComplete && entry.openLabel == "Open attempt")
        #expect(saved.readCodebase() != nil && store.keptCodebasePractice(question: "cb-resume") == nil)
        // A resume.json left beside a practice.json (a Finish cut short) doesn't make a finished attempt unfinished.
        try saved.writeResume(Self.resume(session))
        #expect(store.history().first?.kept == nil)
    }

    @Test func finishingAKeptPracticeSavesIntoItsFolder() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let session = try await Self.worked()
        let kept = try store.keepCodebasePractice(
            session.attempt(), resume: Self.resume(session), question: session.question, startedAt: Date(), candidateName: nil, settings: OpenGrindSettings())
        _ = await session.finish()
        let finished = try store.saveCodebasePractice(
            session.attempt(), question: session.question, startedAt: Date(), candidateName: nil, settings: OpenGrindSettings(), helpSessions: ["help-1"],
            kept: kept)
        #expect(finished.id == kept.id && store.history().count == 1)
        let entry = try #require(store.history().first)
        #expect(entry.isComplete && entry.kept == nil && entry.practice?.helpSessions == ["help-1"])
        #expect(!FileManager.default.fileExists(atPath: kept.resumeURL.path))
        #expect(finished.readCodebase()?.log == session.log.lines, "the work log reads the whole practice")
    }

    @Test func resumeRestoresTheSession() async throws {
        let session = try await Self.worked()
        let attempt = session.attempt()
        let clock = ManualClock(now: 5)
        let resumed = try CodebaseSession(question: Self.question(), format: .onYourOwn, language: .python, runner: PassingRunner(), clock: clock)
        try resumed.resume(from: attempt, gatePassed: session.progress.passed, revealedKeys: ["e1": "The count."])
        #expect(resumed.project == session.project)
        #expect(resumed.progress.openCount == 3 && resumed.progress.passed == ["fix"])
        #expect(resumed.progress.answers == ["e1": "A number.", "e2": "solution.py."])
        #expect(resumed.log.lines == session.log.lines && resumed.runMarks == session.runMarks && resumed.pasted == session.pasted)
        #expect(resumed.lastRun?.result == session.lastRun?.result && resumed.lastRun?.at == session.lastRun?.at)
        #expect(resumed.lastRun?.dossier.tests.map(\.id) == ["fix-example"], "the run's own phases")
        #expect(resumed.revealedKeys == ["e1": "The count."])
        // The clock carries on from 90 seconds: the next line is after the last one.
        clock.advance(by: 10)
        resumed.open(file: "solution.py")
        #expect(resumed.log.lines.last?.at == 100_000)
        #expect(resumed.attempt().seconds == 100)
    }

    static func assistant() -> CodebaseAssistantModels {
        CodebaseAssistantModels(fast: .init(client: ScriptedChatModel("It holds a number."), model: "m"))
    }

    /// The assistant keeps its chat; a reply still coming when the practice was kept ends there, cut short, so Continue carries it on.
    @Test func theChatComesBackAndAReplyStillComingEndsCutShort() async throws {
        let asked = try CodebaseSession(question: Self.question(), format: .codeReading, language: .python, runner: PassingRunner(), assistant: Self.assistant())
        try await asked.ask("What does a.py hold?")
        var attempt = asked.attempt()
        #expect(attempt.chat.count == 1 && attempt.chat[0].state == .done)
        let resumed = try CodebaseSession(question: Self.question(), format: .codeReading, language: .python, runner: PassingRunner(), assistant: Self.assistant())
        try resumed.resume(from: attempt, gatePassed: [])
        #expect(resumed.chat == attempt.chat)
        attempt.chat[0].state = .streaming
        let cut = try CodebaseSession(question: Self.question(), format: .codeReading, language: .python, runner: PassingRunner(), assistant: Self.assistant())
        try cut.resume(from: attempt, gatePassed: [])
        #expect(cut.chat.first?.state == .done && cut.chat.first?.cut == .early)
    }

    @Test func resumeRefusesAnotherAttempt() async throws {
        let attempt = try await Self.worked().attempt()
        let other = try CodebaseSession(question: Self.question(), format: .codeReading, language: .python, runner: PassingRunner(), assistant: Self.assistant())
        #expect(throws: CodebaseSessionError.notThisAttempt) { try other.resume(from: attempt, gatePassed: []) }
        let begun = try CodebaseSession(question: Self.question(), format: .onYourOwn, language: .python, runner: PassingRunner())
        begun.open(file: "pkg/a.py")
        #expect(throws: CodebaseSessionError.notThisAttempt) { try begun.resume(from: attempt, gatePassed: []) }
    }

    /// A reply kept before its first word comes back failed: it is asked again, never sent back as an empty message, and has nothing
    /// to Continue.
    @Test func aReplyKeptBeforeItsFirstWordComesBackFailedAndIsNeverSent() async throws {
        let asked = try CodebaseSession(question: Self.question(), format: .codeReading, language: .python, runner: PassingRunner(), assistant: Self.assistant())
        try await asked.ask("What does a.py hold?")
        var attempt = asked.attempt()
        attempt.chat[0].state = .streaming
        attempt.chat[0].raw = ""
        attempt.chat[0].replyLine = nil
        attempt.log.removeAll { $0.action.kind == "reply" }
        let client = ScriptedChatModel("It holds a number.")
        let resumed = try CodebaseSession(
            question: Self.question(), format: .codeReading, language: .python, runner: PassingRunner(),
            assistant: CodebaseAssistantModels(fast: .init(client: client, model: "m")))
        try resumed.resume(from: attempt, gatePassed: [])
        #expect(resumed.chat[0].state == .failed(CodebaseSessionError.stoppedEmpty.localizedDescription))
        #expect(!resumed.log.lines.contains { $0.action.kind == "reply" })
        await #expect(throws: CodebaseSessionError.nothingToContinue) { try await resumed.continueReply() }
        try await resumed.ask("And who reads it?")
        let sent = try #require(client.requests.last)
        #expect(!sent.messages.contains { $0.role == .assistant }, "the empty reply isn't sent back")
        #expect(resumed.chat.last?.state == .done)
    }

    /// A reply kept part way comes back cut short, with its reply line in the work log, so Continue carries it on.
    @Test func aReplyKeptPartWayComesBackCutWithItsReplyLine() async throws {
        let asked = try CodebaseSession(question: Self.question(), format: .codeReading, language: .python, runner: PassingRunner(), assistant: Self.assistant())
        try await asked.ask("What does a.py hold?")
        var attempt = asked.attempt()
        attempt.chat[0].state = .streaming
        attempt.chat[0].replyLine = nil
        attempt.log.removeAll { $0.action.kind == "reply" }
        let resumed = try CodebaseSession(question: Self.question(), format: .codeReading, language: .python, runner: PassingRunner(), assistant: Self.assistant())
        try resumed.resume(from: attempt, gatePassed: [])
        let turn = try #require(resumed.chat.first)
        #expect(turn.state == .done && turn.cut == .early)
        let line = try #require(turn.replyLine)
        #expect(resumed.log.lines.contains { $0.id == line && $0.action.kind == "reply" })
        try await resumed.continueReply()
        #expect(resumed.chat.first?.cut == nil)
    }

    /// An assessment's Submit comes back: its count of hidden tests stays, and Finish doesn't hand it in again.
    @Test func submitsVerdictComesBack() async throws {
        let session = try CodebaseSession(question: Self.question(), format: .assessment, language: .python, runner: PassingRunner(), assistant: Self.assistant())
        session.edit(file: "pkg/a.py", text: "x = 2\n")
        _ = try await session.submit()
        let resumed = try CodebaseSession(question: Self.question(), format: .assessment, language: .python, runner: PassingRunner(), assistant: Self.assistant())
        try resumed.resume(from: session.attempt(), gatePassed: [])
        #expect(resumed.submission?.result == session.submission?.result && resumed.submission?.at == session.submission?.at)
        #expect(resumed.attempt().submission == session.attempt().submission)
        #expect(await resumed.finish()?.result == session.submission?.result, "Finish keeps the Submit it has")
    }
}
