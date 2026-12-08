import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The Codebase room's language menu (dated note): the project's languages, a switch at once before any work, a
/// start-over question after work, and no menu in help or an Interview. Every model is a stand-in.
@MainActor
@Suite("Codebase: choosing the language")
struct CodebaseLanguageTests {
    /// The fixture project, which comes in Python and now Java too.
    private static func question() -> CodebaseQuestion {
        var question = Codebase.question()
        question.start[.java] = BuildProject(language: .java, files: ["Solution.java": "class Solution {}\n"], entry: "Solution.java")
        return question
    }

    private func openRoom(_ format: CodebaseFormat, _ temp: TemporaryDirectory) async throws -> (AppModel, PracticeModel, Tripwire) {
        let app = RoomFixtures.app(root: temp.url)
        let tripwire = Tripwire(fails: false)
        app.factories = tripwire.factories
        try await app.enterCodebase(Self.question(), format: format, model: .fast)
        let practice = try #require(app.practice)
        practice.codeSource = { nil }
        practice.projectSource = { nil }
        return (app, practice, tripwire)
    }

    @Test func theMenuListsTheProjectsLanguages() async throws {
        let temp = TemporaryDirectory()
        let (_, practice, _) = try await openRoom(.onYourOwn, temp)
        #expect(practice.offeredLanguages == [.python, .java])
        #expect(practice.canSwitchLanguage)
        #expect(!practice.languageStartsOver, "nothing done yet")
        practice.close()
    }

    @Test func beforeAnyWorkAnotherLanguageOpensAtOnce() async throws {
        let temp = TemporaryDirectory()
        let (app, old, tripwire) = try await openRoom(.inheritedProject, temp)
        old.requestLanguage(.java)
        try await eventually { app.practice !== old }
        let next = try #require(app.practice?.codebase)
        #expect(next.session.language == .java)
        #expect(next.format == .inheritedProject, "the same format")
        #expect(next.session.rights != nil, "the assistant came with it")
        #expect(app.store.history().isEmpty, "nothing was done, so nothing is saved")
        #expect(app.settings.interview.codebaseLanguage == .java, "remembered for the next room")
        #expect(tripwire.calls.count == 1, "the assistant was built once, as the room opened, and not again")
        app.practice?.close()
        app.clearPractice()
    }

    @Test func afterWorkTheMenuAsksAndStayingChangesNothing() async throws {
        let temp = TemporaryDirectory()
        let (app, old, _) = try await openRoom(.onYourOwn, temp)
        old.handleEditorEvent(.fileChange(path: "pkg/a.py", code: "x = 3\n"))
        #expect(old.languageStartsOver)
        old.requestLanguage(.java)
        try await eventually { old.drafts.pending == .java }
        #expect(app.practice === old, "the room waits for the answer")
        #expect(app.store.history().isEmpty)
        old.cancelLanguageSwitch()
        #expect(old.drafts.pending == nil)
        #expect(app.practice === old && old.codebase?.session.language == .python)
        old.close()
        app.clearPractice()
    }

    @Test func afterWorkYesKeepsThePracticeAndOpensAFreshRoom() async throws {
        let temp = TemporaryDirectory()
        let (app, old, tripwire) = try await openRoom(.inheritedProject, temp)
        old.handleEditorEvent(.fileChange(path: "pkg/a.py", code: "x = 3\n"))
        old.requestLanguage(.java)
        try await eventually { old.drafts.pending == .java }
        old.confirmLanguageSwitch()
        try await eventually { app.practice !== old && app.practice != nil }
        let next = try #require(app.practice)
        #expect(next.codebase?.session.language == .java)
        #expect(next.codebase?.session.log.lines.isEmpty == true, "a fresh attempt")
        #expect(!next.hasWork)
        try await eventually { app.store.history().count == 1 }
        #expect(app.store.history().first?.kept?.step == 1 && app.store.history().first?.isComplete == false,
                "kept to resume, never judged")
        #expect(tripwire.calls.count == 1, "exactly one assistant build")
        next.close()
        app.clearPractice()
    }

    @Test func helpAndInterviewsLockTheMenu() async throws {
        let temp = TemporaryDirectory()
        let (app, practice, _) = try await openRoom(.onYourOwn, temp)
        #expect(practice.canSwitchLanguage)
        practice.isHelpOn = true
        #expect(!practice.canSwitchLanguage, "off while help is on")
        practice.isHelpOn = false
        #expect(practice.canSwitchLanguage)
        practice.close()
        app.clearPractice()

        let question = Self.question()
        let setup = InterviewSetup(problem: CodebaseInterviewRoomTests.dossier(question), language: .python, durationMinutes: 60, mode: .text, kind: .interview)
        let interview = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(CodebaseInterviewRoomTests.models(CodebaseInterviewRoomTests.Seen())), runner: nil,
                                      store: nil, baseEngineSettings: DemoInterview.engineSettings))
        await interview.prepare()
        try await interview.start()
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: FailingHiddenRunner(), clock: ManualClock())
        let locked = PracticeModel(
            problem: question.dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: FailingHiddenRunner(),
            store: nil, clock: ManualClock(), appIsDark: false, codebase: session, interview: CodebaseInterviewLink(interview: interview, codebase: session))
        locked.restartCodebase = { _ in true }
        #expect(!locked.canSwitchLanguage, "off for a whole Interview")
        await locked.codebaseInterview?.end()
        locked.close()
    }

    @Test func aLanguageTheProjectLacksIsIgnored() async throws {
        let temp = TemporaryDirectory()
        let (app, old, _) = try await openRoom(.onYourOwn, temp)
        old.requestLanguage(.cpp)
        try await Task.sleep(for: .milliseconds(100))  // quiet: nothing more happens
        #expect(app.practice === old && old.drafts.pending == nil)
        old.close()
        app.clearPractice()
    }
}
