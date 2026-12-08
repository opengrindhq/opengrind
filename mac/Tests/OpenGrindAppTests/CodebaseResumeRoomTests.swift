import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// A Codebase practice kept to resume, in the app: Back keeps it unfinished, Resume opens the room as it was left, Finish on it reads
/// the whole practice, starting fresh asks before it is thrown away, and an Interview is never kept. Every model is a stand-in.
@MainActor
@Suite("Codebase: resuming a practice")
struct CodebaseResumeRoomTests {
    private static let entry = CatalogEntry(
        id: "cb-fixture", title: "Fixture", difficulty: .medium, topics: [], modes: [.practice, .interview], domain: "codebase",
        category: "debug-review", answer: "fix", codebaseFormats: [.inheritedProject, .onYourOwn])

    private func openRoom(_ temp: TemporaryDirectory) async throws -> (AppModel, PracticeModel) {
        let app = RoomFixtures.app(root: temp.url)
        try await app.enterCodebase(Codebase.question(), format: .onYourOwn, model: .fast)
        let practice = try #require(app.practice)
        practice.codeSource = { nil }
        practice.projectSource = { nil }
        return (app, practice)
    }

    /// Works in the room, then leaves it as Back's Leave does: the practice is kept, unfinished.
    private func workAndLeave(_ app: AppModel, _ practice: PracticeModel) async throws -> SessionHistoryEntry {
        let codebase = try #require(practice.codebase)
        practice.handleEditorEvent(.fileChange(path: "pkg/a.py", code: "x = 3\n"))
        codebase.files.open("pkg/a.py")
        codebase.files.open("solution.py")
        codebase.files.open("pkg/a.py")
        codebase.kickoffClosed = true
        codebase.setDraft("none", "a draft of no question is dropped")
        guard case .ask(let words) = await practice.leaveRequest() else { throw Unexpected("Back after work didn't ask") }
        #expect(words == .codebaseKept)
        #expect(await practice.leave(from: app, asked: true))
        #expect(app.practice == nil)
        let entries = app.store.history()
        #expect(entries.count == 1)
        return try #require(entries.first)
    }

    struct Unexpected: Error { let why: String; init(_ why: String) { self.why = why } }

    @Test func backKeepsThePracticeAndResumeRestoresEachPart() async throws {
        let temp = TemporaryDirectory()
        let (app, practice) = try await openRoom(temp)
        let before = try #require(practice.codebase?.session)
        let started = practice.startedAt
        let entry = try await workAndLeave(app, practice)
        let kept = try #require(entry.kept)
        #expect(!entry.isComplete, "unfinished: it counts for nothing yet")
        #expect(kept.openFiles == ["pkg/sheet.py", "pkg/a.py", "solution.py"] && kept.activeFile == "pkg/a.py" && kept.kickoffClosed)
        #expect(kept.step == 1 && kept.steps == 3)
        // What Resume does once the question is read (the fixture isn't in the catalog, so it is handed over as read).
        try await app.enterCodebase(Codebase.question(), format: .inheritedProject, model: .fast, kept: try #require(SessionStore.kept(entry)))
        let resumed = try #require(app.practice)
        let room = try #require(resumed.codebase)
        #expect(room.session.project.files["pkg/a.py"] == "x = 3\n", "the files as edited")
        #expect(room.files.openFiles == kept.openFiles && room.files.activeFile == "pkg/a.py", "the tabs and the file on screen")
        #expect(room.session.log.lines == before.log.lines, "the work log")
        #expect(room.answerDrafts.isEmpty, "only the question's own drafts come back")
        #expect(room.format == .onYourOwn && room.session.language == .python)
        #expect(!room.showsKickoff, "a resumed room opens where it was left, not on the plan")
        #expect(resumed.startedAt == started && resumed.attemptTime >= kept.seconds, "the clock carries on")
        #expect(resumed.keptDirectory?.id == entry.id)
        resumed.close()
        app.clearPractice()
    }

    @Test func finishOnAResumedPracticeReadsTheWholePractice() async throws {
        let temp = TemporaryDirectory()
        let (app, practice) = try await openRoom(temp)
        let entry = try await workAndLeave(app, practice)
        // What Resume does once the question is read (the fixture isn't in the catalog, so it is handed over as read).
        try await app.enterCodebase(Codebase.question(), format: .inheritedProject, model: .fast, kept: try #require(SessionStore.kept(entry)))
        let resumed = try #require(app.practice)
        resumed.codeSource = { nil }
        resumed.projectSource = { nil }
        resumed.handleEditorEvent(.fileChange(path: "solution.py", code: "import pkg\nprint(pkg)\n"))
        let id = try #require(await resumed.finish())
        #expect(id == entry.id, "finished where it was kept")
        let entries = app.store.history()
        #expect(entries.count == 1 && entries.first?.isComplete == true && entries.first?.kept == nil)
        let saved = try #require(SessionDirectory(url: entry.directory).readCodebase())
        #expect(saved.log.contains { if case .edit("pkg/a.py", _, _) = $0.action { true } else { false } }
                && saved.log.contains { if case .edit("solution.py", _, _) = $0.action { true } else { false } },
                "the work log has both sittings")
        resumed.close()
        app.clearPractice()
    }

    @Test func startingFreshAsksBeforeDiscardingTheKeptPractice() async throws {
        let temp = TemporaryDirectory()
        let (app, practice) = try await openRoom(temp)
        let entry = try await workAndLeave(app, practice)
        // Another kept on the same question (a language's Start over keeps one per language).
        let other = try #require(SessionStore.kept(entry))
        _ = try app.store.keepCodebasePractice(
            other.attempt, resume: other.resume, question: Codebase.question(), startedAt: Date(), candidateName: nil, settings: OpenGrindSettings())
        // Start pressed before the sheet's own lookup, on a random pick too: it looks again, and asks.
        let sheet = SetupModel(app: app, entry: Self.entry, isRandom: true, kind: .practice)
        sheet.choose(.onYourOwn)
        let part = try #require(sheet.codebase)
        #expect(part.kept == nil)
        await sheet.start()
        #expect(part.kept != nil && part.asksToDiscard, "Start asks first")
        #expect(app.practice == nil && app.store.history().count == 2, "nothing is thrown away or started yet")
        part.asksToDiscard = false
        #expect(app.store.history().allSatisfy { $0.kept != nil }, "Keep it keeps it")
        await app.discardKeptCodebase(on: part)
        #expect(part.kept == nil && app.store.history().isEmpty, "every kept practice on the question is thrown away once asked")
    }

    @Test func anInterviewIsNotKeptToResume() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let question = Codebase.question()
        let setup = InterviewSetup(problem: CodebaseInterviewRoomTests.dossier(question), language: .python, durationMinutes: 60, mode: .text, kind: .interview)
        let interview = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(CodebaseInterviewRoomTests.models(.init())), runner: nil, store: nil,
                                      baseEngineSettings: DemoInterview.engineSettings))
        await interview.prepare()
        try await interview.start()
        let session = try CodebaseSession(question: question, format: .inheritedProject, language: .python, runner: FailingHiddenRunner(),
                                          clock: ManualClock(), assistant: AppModel.demoAssistant(for: .inheritedProject, pacing: .instant))
        let model = PracticeModel(
            problem: question.dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: FailingHiddenRunner(),
            store: store, clock: ManualClock(), appIsDark: false, codebase: session, interview: CodebaseInterviewLink(interview: interview, codebase: session))
        model.codeSource = { nil }
        model.projectSource = { nil }
        model.codebaseEdited("pkg/a.py", "x = 2\n")
        #expect(!model.keepsToResume)
        guard case .ask(let words) = await model.leaveRequest() else { throw Unexpected("Back after work didn't ask") }
        #expect(words != .codebaseKept, "an Interview ends when it is left")
        #expect(model.keepCodebaseNow() && store.history().isEmpty, "nothing is kept")
        await model.codebaseInterview?.end()
        model.close()
    }

    @Test func theKeptLineSaysHowFarAndWhen() {
        let resume = CodebaseResume(step: 2, steps: 3, seconds: 14 * 60, gatePassed: ["fix"], openFiles: [], activeFile: "a.py",
                                    updatedAt: Date(timeIntervalSince1970: 0))
        #expect(Format.keptLine(format: .onYourOwn, resume: resume, now: Date(timeIntervalSince1970: 2 * 3600 + 5))
                == "On your own · step 2 of 3 · 14 min in · kept 2 hours ago")
        #expect(Format.keptAgo(Date(timeIntervalSince1970: 0), now: Date(timeIntervalSince1970: 30)) == "just now")
        #expect(Format.keptAgo(Date(timeIntervalSince1970: 0), now: Date(timeIntervalSince1970: 86_400 * 3)) == "3 days ago")
    }
}
