import Foundation
import OpenGrindCore
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// A runner that remembers the language of each run.
final class LanguageRunner: CodeRunner {
    private let log = Mutex<[(code: String, language: CodeLanguage)]>([])
    var calls: [(code: String, language: CodeLanguage)] { log.withLock { $0 } }

    func availableLanguages() async -> [CodeLanguage] { CodeLanguage.programming }

    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        log.withLock { $0.append((code, language)) }
        return RunResult(status: .failed, language: language, cases: [], wallTimeMs: 1)
    }
}

/// What the editor shows, for tests standing in for the page.
@MainActor
final class Screen {
    var code: String
    init(_ code: String) { self.code = code }
}

@Suite("Editor drafts")
struct EditorDraftsTests {
    static let starters: [CodeLanguage: String] = [
        .python: "def f():\n    pass\n", .java: "class Solution {\n}\n", .cpp: "class Solution {};\n", .javascript: "function f() {\n}\n",
    ]

    @Test func theStarterSwitchesAtOnceAndOwnCodeAsksFirst() {
        var drafts = EditorDrafts(language: .python, starters: Self.starters)
        #expect(drafts.request(.java, codeOnScreen: "def f():\n    pass\n") == .switchNow(.java))
        #expect(drafts.pending == nil)
        #expect(drafts.request(.java, codeOnScreen: "  def f():\n    pass\n\n\n") == .switchNow(.java), "whitespace at the ends is no edit")
        #expect(drafts.request(.java, codeOnScreen: "def f():\n    return 1\n") == .confirm(.java))
        #expect(drafts.pending == .java)
        drafts.cancel()
        #expect(drafts.pending == nil && drafts.language == .python, "cancelling changes nothing")
        #expect(drafts.request(.python, codeOnScreen: "anything") == .unchanged)
    }

    @Test func anIndentedEmptyBodyLineIsNoEditEitherWay() {
        let java = "class Solution {\n    int f() {\n        \n    }\n}\n"
        let drafts = EditorDrafts(language: .java, starters: [.java: java])
        #expect(!drafts.isEdited(java))
        #expect(!drafts.isEdited(java.replacingOccurrences(of: "{\n        \n", with: "{\n\n")), "the line's spaces gone")
        #expect(!drafts.isEdited(java.replacingOccurrences(of: "{\n        \n", with: "{\n            \n")), "more of them")
        #expect(drafts.isEdited(java.replacingOccurrences(of: "{\n        \n", with: "{\n        x\n")), "a letter typed is an edit")
        #expect(drafts.isEdited(java.replacingOccurrences(of: "    int f()", with: "  int f()")), "indentation inside a line counts")
    }

    @Test func eachLanguageKeepsItsCaret() {
        var drafts = EditorDrafts(language: .python, starters: Self.starters)
        #expect(drafts.caret(for: .python, code: Self.starters[.python]!) == .start, "a starter opens where its code goes")
        let java = drafts.switchTo(.java, leaving: "def f():\n    return 1\n", caret: .at(line: 2, column: 13), at: 30)
        #expect(drafts.caret(for: .java, code: java) == .start)
        let python = drafts.switchTo(.python, leaving: "class Solution { int x; }\n", caret: .at(line: 1, column: 17), at: 60)
        #expect(drafts.caret(for: .python, code: python) == .at(line: 2, column: 13), "back where it was left")
        #expect(drafts.caret(for: .java, code: "class Solution { int x; }\n") == .at(line: 1, column: 17))
        let fresh = EditorDrafts(language: .python, starters: Self.starters)
        #expect(fresh.caret(for: .python, code: "def f():\n    return 2\n") == .end, "code of their own with no place kept: its end")
    }

    @Test func aProjectFileOpensAtItsStartersPlaceOrItsEnd() {
        let starter = "class A:\n    def f(self):\n        pass\n"
        #expect(EditorDrafts.projectCaret(code: starter, starter: starter) == .start, "the starter's own text: where its code goes")
        #expect(EditorDrafts.projectCaret(code: starter.replacingOccurrences(of: "pass\n", with: "pass  \n\n"), starter: starter) == .start, "spaces at a line's end are no edit")
        #expect(EditorDrafts.projectCaret(code: starter.replacingOccurrences(of: "pass", with: "return 1"), starter: starter) == .end, "code of their own: its end")
        #expect(EditorDrafts.projectCaret(code: starter, starter: nil) == .end, "a file the starter has none of is theirs")
    }

    @Test func startersFollowTheIndentSetting() {
        let dossier = AppFixtures.dossier()
        let two = EditorDrafts.starters(for: dossier, indentSize: 2)
        let four = EditorDrafts.starters(for: dossier)
        #expect(four[.java]?.contains("\n    public") == true)
        #expect(two[.java]?.contains("\n  public") == true && two[.java]?.contains("\n    public") == false)
        #expect(two[.python]?.contains("\n  pass") == true)
    }

    @Test func aShownSolutionKeepsNoDraft() {
        var drafts = EditorDrafts(language: .python, starters: Self.starters)
        _ = drafts.switchTo(.java, leaving: "def f():\n    return 1\n", at: 30)
        drafts.showSolution(in: .cpp, at: 60)
        #expect(drafts.language == .cpp && drafts.hasDraft(.python) && !drafts.hasDraft(.java),
                "the solution moving to C++ keeps nothing of Java's screen as a draft; their Python stays")
        #expect(drafts.switches.last?.to == .cpp)
        #expect(drafts.code(for: .python) == "def f():\n    return 1\n")
    }

    @Test func eachLanguageKeepsItsDraftAndComesBackExactly() {
        var drafts = EditorDrafts(language: .python, starters: Self.starters)
        let python = "def f():\n    return 1   \n# trailing\n"
        #expect(drafts.switchTo(.java, leaving: python, at: 60) == Self.starters[.java], "the first visit opens the starter")
        #expect(drafts.hasDraft(.python) && !drafts.hasDraft(.cpp) && !drafts.hasDraft(.java))
        let java = "class Solution { int x; }\n"
        #expect(drafts.switchTo(.cpp, leaving: java, at: 120) == Self.starters[.cpp])
        #expect(drafts.switchTo(.python, leaving: Self.starters[.cpp]!, at: 180) == python, "restored byte for byte")
        #expect(drafts.switchTo(.java, leaving: python, at: 240) == java)
        #expect(drafts.switches.map(\.to) == [.java, .cpp, .python, .java])
        #expect(drafts.switches.map(\.at) == [60, 120, 180, 240])
        #expect(drafts.otherDrafts == [CodeDraft(language: .python, code: python)],
                "C++ was left as its starter: nothing of the candidate's to keep")
        #expect(drafts.startLanguage == .python && drafts.language == .java)
    }
}

@MainActor
@Suite("Changing language in the room", .serialized)
struct InterviewLanguageTests {
    @Test(.timeLimit(.minutes(10)))
    func editedCodeAsksFirstThenTheSessionRunsTheNewLanguage() async throws {
        let runner = LanguageRunner()
        let (room, session) = try await RoomFixtures.startedRoom(runner: runner)
        defer { room.close() }
        try await eventually { room.isLive }
        let screen = Screen("def has_pair_with_gap(nums, k):\n    return True\n")
        room.codeSource = { screen.code }

        room.requestLanguage(.java)
        try await eventually { room.drafts.pending == .java }
        #expect(room.drafts.language == .python, "nothing changes until confirmed")
        room.cancelLanguageSwitch()
        #expect(room.drafts.pending == nil)

        room.requestLanguage(.java)
        try await eventually { room.drafts.pending == .java }
        room.confirmLanguageSwitch()
        try await eventually { room.drafts.language == .java && !room.isSwitchingLanguage }
        #expect(room.drafts.hasDraft(.python))
        try await eventually {
            await session.latestSnapshot?.transcript.contains { $0.text == "[the candidate switched the editor to Java]" } ?? false
        }

        screen.code = room.drafts.starter(for: .java)
        room.runCode()
        try await eventually { runner.calls.count == 1 && !room.isRunningCode }
        #expect(runner.calls.first?.language == .java)

        // Java is still its starter: going back doesn't ask, and the Python code returns.
        room.requestLanguage(.python)
        try await eventually { room.drafts.language == .python && !room.isSwitchingLanguage }
        #expect(room.drafts.pending == nil)
        #expect(room.drafts.otherDrafts.isEmpty)
    }

    @Test(.timeLimit(.minutes(10)))
    func theLanguageCantChangeWhileCodeRuns() async throws {
        let (room, _) = try await RoomFixtures.startedRoom(runner: SlowRunner(delay: .milliseconds(400)))
        defer { room.close() }
        try await eventually { room.isLive }
        room.codeSource = { "def has_pair_with_gap(nums, k):\n    pass\n" }
        room.runCode()
        #expect(!room.canSwitchLanguage)
        room.requestLanguage(.cpp)
        try await eventually { !room.isRunningCode }
        #expect(room.drafts.language == .python)
        #expect(room.canSwitchLanguage)
    }

    @Test(.timeLimit(.minutes(10)))
    func theHandoverToPracticeCarriesTheDrafts() async throws {
        let (room, _) = try await RoomFixtures.startedRoom(runner: LanguageRunner())
        defer { room.close() }
        try await eventually { room.isLive }
        let screen = Screen("def has_pair_with_gap(nums, k):\n    return 1\n")
        room.codeSource = { screen.code }
        room.requestLanguage(.javascript)
        try await eventually { room.drafts.pending == .javascript }
        room.confirmLanguageSwitch()
        try await eventually { room.drafts.language == .javascript && !room.isSwitchingLanguage }
        screen.code = "function hasPairWithGap(nums, k) { return 2; }"

        let handover = try #require(await room.practiceHandover())
        #expect(handover.language == .javascript && handover.code == screen.code)
        let practice = PracticeModel(
            problem: handover.problem, language: handover.language, isRandom: false, settings: OpenGrindSettings(),
            runner: LanguageRunner(), store: nil, handover: handover, appIsDark: false)
        defer { practice.close() }
        #expect(practice.language == .javascript)
        #expect(practice.drafts.code(for: .python) == "def has_pair_with_gap(nums, k):\n    return 1\n")
    }
}

@MainActor
@Suite("Changing language in practice", .serialized)
struct PracticeLanguageTests {
    @Test func theSamePickerAndDraftsAndHistoryRecordsTheSwitch() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let runner = LanguageRunner()
        let clock = ManualClock()
        let model = PracticeFixtures.model(runner: runner, store: store, clock: clock)
        let python = "def has_pair_with_gap(nums, k):\n    return False\n"
        let screen = Screen(python)
        model.codeSource = { screen.code }

        clock.advance(by: 90)
        model.requestLanguage(.cpp)
        try await eventually { model.drafts.pending == .cpp }
        model.confirmLanguageSwitch()
        try await eventually { model.language == .cpp && !model.isSwitchingLanguage }
        let cpp = model.drafts.starter(for: .cpp).replacingOccurrences(of: "{\n        \n    }", with: "{ return false; }")
        screen.code = cpp
        model.run()
        try await eventually { model.runs == 1 && !model.isRunningCode }
        #expect(runner.calls.last?.language == .cpp)

        let id = try #require(await model.finish())
        let entry = try #require(store.history().first { $0.id == id })
        #expect(entry.record.language == .python, "the record keeps the starting language")
        let practice = try #require(entry.practice)
        #expect(practice.finalLanguage == .cpp)
        #expect(practice.languageSwitches == [LanguageSwitch(at: 90, from: .python, to: .cpp)])
        #expect(practice.finalCode == cpp)
        #expect(entry.languageLabel == "Python 3 → C++17")
        #expect(SessionDirectory(url: entry.directory).readDrafts() == [CodeDraft(language: .python, code: python)])
    }

    @Test func switchingFromTheStarterAloneIsWorthSaving() async throws {
        let model = PracticeFixtures.model()
        let screen = Screen(model.drafts.starter(for: .python))
        model.codeSource = { screen.code }
        #expect(!model.hasWork)
        model.requestLanguage(.java)
        try await eventually { model.language == .java && !model.isSwitchingLanguage }
        #expect(model.drafts.pending == nil, "the starter switches without asking")
        #expect(model.hasWork)
        let outcome = model.outcome(finalCode: "x")
        #expect(outcome.finalLanguage == .java && outcome.languageSwitches?.count == 1)
    }

    @Test func anAttemptThatNeverSwitchesRecordsNothingNew() {
        let model = PracticeFixtures.model()
        let outcome = model.outcome(finalCode: "x")
        #expect(outcome.finalLanguage == nil && outcome.languageSwitches == nil)
    }
}
