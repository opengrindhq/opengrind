import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// A Codebase room names the files of its own language (note of 27 Nov 2026), in the model the room saves too:
/// every way a room is made, the practice, the start over and the Interview, goes through `codebasePractice`.
@MainActor
@Suite("Codebase: names in the room")
struct CodebaseNamesRoomTests {
    /// The fixture question with a brief that names a file through a marker, in Python and Java.
    private static func question() -> CodebaseQuestion {
        var question = Codebase.question()
        question.statement = "Read {{path:main}} first, then call `{{sig:ping_all}}`."
        question.dossier.statement = question.statement
        question.names = CodebaseNames(folder: "pkg", files: ["main": .init(paths: ["java": "Main.java"])], calls: ["ping_all": ["who"]])
        question.start[.java] = BuildProject(language: .java, files: ["Main.java": "class Main {}\n"], entry: "Main.java")
        return question
    }

    private func open(_ language: CodeLanguage, _ temp: TemporaryDirectory) async throws -> (AppModel, PracticeModel) {
        let app = RoomFixtures.app(root: temp.url)
        app.settings.interview.codebaseLanguage = language
        try await app.enterCodebase(Self.question(), format: .onYourOwn, model: .fast)
        let practice = try #require(app.practice)
        practice.codeSource = { nil }
        practice.projectSource = { nil }
        return (app, practice)
    }

    @Test func aRoomsProblemAndTaskReadTheNamesOfItsLanguage() async throws {
        let temp = TemporaryDirectory()
        let (app, java) = try await open(.java, temp)
        #expect(java.problem.statement == "Read Main.java first, then call `pingAll(who)`.")
        #expect(java.codebase?.question.statement == java.problem.statement)
        java.close()
        app.clearPractice()
    }

    @Test func startingOverInAnotherLanguageReadsThatLanguagesNames() async throws {
        let temp = TemporaryDirectory()
        let (app, java) = try await open(.java, temp)
        java.requestLanguage(.python)
        try await eventually { app.practice !== java }
        let python = try #require(app.practice)
        #expect(python.problem.statement == "Read pkg/main.py first, then call `ping_all(who)`.")
        #expect(python.codebase?.question.statement == python.problem.statement)
        python.close()
        app.clearPractice()
    }

    /// The Interview's room is made by the same call, with the link to the interviewer; the record it saves carries the filled brief.
    @Test func theInterviewsRoomIsMadeFromTheSessionsFilledQuestionToo() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        let session = try CodebaseSession(question: Self.question(), format: .onYourOwn, language: .java, runner: FailingHiddenRunner())
        let practice = app.codebasePractice(session)
        #expect(practice.problem.statement == "Read Main.java first, then call `pingAll(who)`.")
        #expect(practice.language == .java)
        practice.close()
    }

    /// The question's page reads the brief in the language the room would open in, and follows a change of it.
    @Test func theQuestionPageFollowsTheLanguageOfTheLastRoom() {
        let page = QuestionPageData()
        page.codebase = Self.question()
        page.codebaseLanguage = .java
        #expect(page.statement?.markdown == "Read Main.java first, then call `pingAll(who)`.")
        page.codebaseLanguage = .python
        #expect(page.statement?.markdown == "Read pkg/main.py first, then call `ping_all(who)`.")
    }
}
