import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Leaving while help is starting or turning off: Finish waits for the turn-off, so the attempt keeps "with help";
/// the start sheet holds Finish; a start that finds its attempt gone joins nothing; deleting an attempt deletes its help sessions.
@MainActor
@Suite("Help when stuck, leaving")
struct HelpLeavingTests {
    private func practiceApp(_ temp: TemporaryDirectory) -> (AppModel, PracticeModel) {
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let practice = PracticeFixtures.model(runner: RecordingRunner(), store: app.store)
        app.showPractice(practice)
        practice.codeSource = { "typed" }
        practice.handleEditorEvent(.change("typed"))
        return (app, practice)
    }

    /// What the sheet's Start makes, on the demo's scripted teacher, put over the practice.
    private func joinHelp(_ app: AppModel, _ practice: PracticeModel) async throws -> InterviewModel {
        var setup = InterviewSetup(problem: practice.problem, language: practice.language, mode: .text, kind: .help)
        setup.help = await practice.helpSeed(earlier: [], past: [])
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(DemoInterview.models(for: setup.problem, language: .python, learn: true)),
                                      runner: RecordingRunner(), store: app.store))
        await session.prepare()
        try await session.start()
        let room = InterviewModel(session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true,
                                  store: app.store, joining: (practice, practice.helpHandover))
        room.codeReadTimeout = hangLimit
        room.codeSource = { "typed" }
        app.enterHelp(room, over: practice)
        return room
    }

    /// Finish pressed while Turn off help is still ending its session: it waits, and the attempt is saved with the help on it.
    @Test(.timeLimit(.minutes(10)))
    func finishDuringATurnOffWaitsAndKeepsWithHelp() async throws {
        let temp = TemporaryDirectory()
        let (app, practice) = practiceApp(temp)
        _ = try await joinHelp(app, practice)
        let off = Task { await app.turnOffHelp() }
        try await eventually { app.isTurningOffHelp }
        #expect(app.holdsRoomActions, "Finish and ⌘. wait while help is turning off")
        await app.finishPractice()
        _ = await off.value
        let history = app.store.history()
        let attempt = try #require(history.first { $0.isPractice })
        let help = try #require(history.first { $0.isHelp })
        #expect(attempt.practice?.helpSessions == [help.id], "the attempt was saved after the help session was noted on it")
        #expect(!app.isTurningOffHelp && !app.holdsRoomActions)
    }

    /// Quit does the same: it waits for a turn-off in flight, then saves the practice with the help on it.
    @Test(.timeLimit(.minutes(10)))
    func quitDuringATurnOffWaitsAndKeepsWithHelp() async throws {
        let temp = TemporaryDirectory()
        let (app, practice) = practiceApp(temp)
        _ = try await joinHelp(app, practice)
        let off = Task { await app.turnOffHelp() }
        try await eventually { app.isTurningOffHelp }
        _ = await app.prepareForQuit()
        _ = await off.value
        let attempt = try #require(app.store.history().first { $0.isPractice })
        #expect(attempt.hadHelp)
    }

    /// The help start sheet holds the practice's Finish; once it is closed Finish works again.
    @Test(.enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"), .timeLimit(.minutes(10)))
    func theStartSheetHoldsFinish() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let id = try #require(app.allEntries(limit: 1).first?.id)
        app.enterPractice(problem: try await app.loadDossier(id: id), language: .python, isRandom: false)
        let practice = try #require(app.practice)
        practice.codeSource = { nil }
        app.askForHelp(practice)
        try #require(app.helpStart != nil)
        #expect(app.holdsRoomActions)
        await app.finishPractice()
        #expect(app.practice === practice && !practice.isFinished, "Finish did nothing beneath the sheet")
        await app.closeHelpStart()
        #expect(!app.holdsRoomActions)
        #expect(app.canEnterHelp(practice))
        await app.finishPractice()
        #expect(app.practice == nil)
        #expect(!app.canEnterHelp(practice), "a start that comes back after the practice has gone joins nothing")
    }

    /// An attempt's help sessions go with it, not left hidden, counted and seeding the next help.
    @Test(.timeLimit(.minutes(10)))
    func deletingAnAttemptDeletesItsHelpSessions() async throws {
        let temp = TemporaryDirectory()
        let (app, practice) = practiceApp(temp)
        _ = try await joinHelp(app, practice)
        await app.turnOffHelp()
        await app.finishPractice()
        await app.reloadHistory()
        let attempt = try #require(app.store.history().first { $0.isPractice })
        #expect(app.store.history().count == 2)
        app.deleteSession(attempt.id)
        #expect(app.store.history().isEmpty, "the help session went with its attempt")
    }
}
