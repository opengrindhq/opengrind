import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// A language switch through the session: what the engine runs, and what is saved.
@Suite("Changing language in a session")
struct LanguageSwitchSessionTests {
    static let python = "def has_pair_with_gap(nums, k):\n    seen = set()\n    return False\n"
    static let java = "class Solution {\n    public boolean hasPairWithGap(int[] nums, int k) {\n        return false;\n    }\n}\n"

    static func session(root: URL, runner: FakeCodeRunner) -> InterviewSession {
        let (models, _) = InterviewSessionTests.scriptedModels()
        return InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), runner: runner, store: SessionStore(root: root)))
    }

    @Test(.timeLimit(.minutes(10)))
    func runsFollowTheLanguageAndEverythingIsSaved() async throws {
        let temp = TemporaryDirectory()
        let runner = FakeCodeRunner(languages: CodeLanguage.programming)
        let session = Self.session(root: temp.url, runner: runner)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)

        await session.codeChanged(Self.python)
        await session.runTests(code: Self.python)
        let javaStarter = ProblemCatalog.starterCode(for: Fixtures.dossier(), language: .java)
        await session.switchLanguage(to: .java, code: javaStarter, leaving: Self.python)
        await session.runTests(code: Self.java)
        #expect(runner.runLanguages == [.python, .java])
        try await eventually("the event line") {
            await session.latestSnapshot?.transcript.contains { $0.text == "[the candidate switched the editor to Java]" } ?? false
        }

        session.setCodeSource { Self.java }
        let result = try await session.end(generateReport: false)
        #expect(result.finalCode == Self.java, "the final code is the language in use at the end")
        #expect(result.outcome.finalLanguage == .java)

        let store = SessionStore(root: temp.url)
        let saved = try store.load(id: try #require(result.directory).id)
        #expect(saved.entry.record.language == .python, "config.json keeps the starting language")
        #expect(saved.entry.language == .java && saved.entry.switchedLanguage)
        let files = try FileManager.default.contentsOfDirectory(atPath: saved.directory.codeDirectory.path)
        #expect(files.contains { $0.hasSuffix(".py") } && files.contains { $0.hasSuffix(".java") })
        #expect(saved.codeSnapshots.last?.language == .java)
        #expect(saved.codeSnapshots.contains { $0.code == Self.python && $0.language == nil })
        #expect(saved.directory.readDrafts() == [CodeDraft(language: .python, code: Self.python)],
                "the Python draft is kept beside the final code")
        let input = try #require(saved.reportInput)
        #expect(input.finalLanguage == .java && input.languageSwitches?.count == 1)

        let events = try saved.events()
        #expect(events.contains { if case .languageChanged(.python, .java) = $0.kind { true } else { false } })
    }

    @Test(.timeLimit(.minutes(10)))
    func anInterviewThatNeverSwitchesSavesNothingNew() async throws {
        let temp = TemporaryDirectory()
        let session = Self.session(root: temp.url, runner: FakeCodeRunner())
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        session.setCodeSource { Self.python }
        let result = try await session.end(generateReport: false)
        #expect(result.outcome.finalLanguage == nil)
        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory).id)
        #expect(!FileManager.default.fileExists(atPath: saved.directory.draftsDirectory.path))
        #expect(saved.entry.language == .python && !saved.entry.switchedLanguage)
        #expect(saved.reportInput?.languageSwitches == nil)
    }

    @Test func codeFilesTakeEachSnapshotsLanguage() throws {
        let temp = TemporaryDirectory()
        let directory = SessionDirectory(url: temp.url)
        try directory.writeCode([
            CodeSnapshot(at: 10, code: "a = 1"), CodeSnapshot(at: 20, code: "int a;", language: .cpp),
        ], language: .python)
        let names = try FileManager.default.contentsOfDirectory(atPath: directory.codeDirectory.path).sorted()
        #expect(names == ["0010.py", "0020.cpp"])
        #expect(directory.readCode(interviewLanguage: .python).map(\.language) == [nil, .cpp])
    }

    @Test func theEndReplacesOnlyAStaleSnapshotOfTheSameLanguage() {
        let pythonLeft = CodeSnapshot(at: 300, code: "py")
        #expect(InterviewSession.timeline([pythonLeft], endingWith: "java", at: 300, language: .java)
            == [pythonLeft, CodeSnapshot(at: 300, code: "java", language: .java)], "the draft left behind stays")
        let staleJava = CodeSnapshot(at: 300, code: "jav", language: .java)
        #expect(InterviewSession.timeline([pythonLeft, staleJava], endingWith: "java", at: 300, language: .java)
            == [pythonLeft, CodeSnapshot(at: 300, code: "java", language: .java)])
    }

    @Test func aPracticeAttemptRecordsTheFinalLanguageAndKeepsItsDrafts() throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        var outcome = PracticeStoreTests.outcome()
        outcome.finalLanguage = .javascript
        outcome.languageSwitches = [LanguageSwitch(at: 120, from: .python, to: .javascript)]
        let directory = try store.savePractice(
            PracticeStoreTests.record(), outcome: outcome, drafts: [CodeDraft(language: .python, code: Self.python)])
        let entry = try #require(store.history().first)
        #expect(entry.practice?.finalLanguage == .javascript)
        #expect(entry.language == .javascript && entry.switchedLanguage)
        #expect(entry.record.language == .python)
        #expect(directory.readDrafts() == [CodeDraft(language: .python, code: Self.python)])
        #expect(FileManager.default.fileExists(atPath: directory.draftsDirectory.appending(path: "solution.py").path))
    }

    @Test func olderOutcomesAndAttemptsReadAsTheStartingLanguage() throws {
        let practice = try SessionJSON.decode(PracticeOutcome.self, from: SessionJSON.encode(PracticeStoreTests.outcome()))
        #expect(practice.finalLanguage == nil && practice.languageSwitches == nil)
        let outcome = try SessionJSON.decode(SessionOutcome.self, from: Data(OlderFilesTests.preSamplingOutcome.utf8))
        #expect(outcome.finalLanguage == nil)
    }
}
