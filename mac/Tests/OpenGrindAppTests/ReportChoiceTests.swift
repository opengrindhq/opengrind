import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Settings → Interview's "Report after each interview" through the room: Ask's question on the
/// end screen, Always and Never (the engine's own ending is in the session's tests), a skipped report written later from History, and a quit at the
/// question. The report model is the demo's scripted one behind a call counter.
@MainActor @Suite("Report choice", .serialized)
struct ReportChoiceTests {
    @Test func theEndConfirmationPromisesWhatTheSettingWillDo() {
        #expect(InterviewModel.endWarning(policy: .always, interviewer: "Sam", isLearn: false) == "Sam will write your report. You can't resume this interview.")
        #expect(InterviewModel.endWarning(policy: .ask, interviewer: "Sam", isLearn: false) == "You'll choose whether Sam writes your report. You can't resume this interview.")
        #expect(InterviewModel.endWarning(policy: .never, interviewer: "Sam", isLearn: false) == "No report will be written. You can write one later from History. You can't resume this interview.")
        #expect(InterviewModel.endWarning(policy: .always, interviewer: "Sam", isLearn: true) == "Sam will write your summary. You can't resume this session.")
    }

    @Test func theFailureCardsEndButtonSaysWhatTheSettingWillDo() {
        #expect(InterviewModel.endHelp(policy: .always, isLearn: false) == "Save the interview as it is and go to the report")
        #expect(InterviewModel.endHelp(policy: .ask, isLearn: false) == "Save the interview as it is and choose whether to write the report")
        #expect(InterviewModel.endHelp(policy: .never, isLearn: false) == "Save the interview as it is. No report will be written")
        #expect(InterviewModel.endHelp(policy: .always, isLearn: true) == "Save the session as it is and go to the summary")
        #expect(InterviewModel.endHelp(policy: .never, isLearn: true) == "Save the session as it is. No summary will be written")
    }

    /// A started text interview whose session and room follow `policy`, as `SetupModel` sets them up.
    static func room(_ policy: ReportPolicy, store: SessionStore) async throws -> (InterviewModel, InterviewSession, ScriptedChatModel) {
        let dossier = AppFixtures.dossier()
        var settings = OpenGrindSettings()
        settings.reportAfterInterview = policy
        let models = DemoInterview.models(for: dossier, language: .python)
        let report = try #require(models.report as? ScriptedChatModel)
        let session = InterviewSession(
            setup: InterviewSetup(problem: dossier, language: .python, durationMinutes: 45, mode: .text), settings: settings,
            services: SessionServices(models: .provided(models), store: store))
        await session.setReportAtEnd(policy == .always)
        await session.prepare()
        try await session.start()
        let room = InterviewModel(session: session, initialState: await session.state, settings: settings, isDemo: true, store: store)
        room.codeReadTimeout = hangLimit
        return (room, session, report)
    }

    static func reportCalls(_ model: ScriptedChatModel) -> Int { model.requests.filter { $0.purpose == .report }.count }

    @Test(.timeLimit(.minutes(10)))
    func askShowsTheEstimateAndWritesOnlyWhenChosen() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let (room, _, report) = try await Self.room(.ask, store: store)
        defer { room.close() }
        try await eventually { room.snapshot.problemRevealed }
        room.end()
        try await eventually { room.result != nil && room.savedSession != nil }
        #expect(room.isAskingForReport)
        #expect(Self.reportCalls(report) == 0, "nothing is spent before the choice")
        let estimate = try #require(room.reportEstimate)
        #expect(estimate.modelName == "Claude Opus 5.5")
        #expect(estimate.buttonTitle().hasPrefix("Write the report (about $"))
        #expect(room.reportDocument?.report == nil)
        #expect(room.reportDocument?.transcript.isEmpty == false, "the parts that need no AI are there")

        await room.chooseWriteReport()
        #expect(Self.reportCalls(report) == 1)
        #expect(!room.isAskingForReport)
        #expect(room.reportDocument?.report?.overall == .leanHire)
        let saved = try store.load(id: try #require(room.sessionDirectoryID))
        #expect(saved.report != nil)
        #expect(saved.entry.outcome?.cost.lines.contains { $0.purpose == .report } == true)
    }

    @Test(.timeLimit(.minutes(10)))
    func skippingLeavesEverythingToWriteItLaterFromHistory() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        let (room, _, report) = try await Self.room(.ask, store: app.store)
        defer { room.close() }
        try await eventually { room.snapshot.problemRevealed }
        room.end()
        try await eventually { room.isAskingForReport && room.savedSession != nil }
        let estimate = try #require(room.reportEstimate)
        room.chooseSkipReport()
        #expect(!room.isAskingForReport)
        #expect(room.missingReportReason?.contains("You skipped the report") == true)
        #expect(Self.reportCalls(report) == 0)

        let id = try #require(room.sessionDirectoryID)
        var saved = try app.store.load(id: id)
        #expect(saved.entry.isComplete)
        #expect(saved.report == nil && saved.entry.outcome?.reportError == nil, "on disk a skip is simply no report")
        #expect(ReportDocument(saved: saved).canWriteReport)
        #expect(!(saved.reportInput?.transcript.isEmpty ?? true))

        // History prices it the same way, from the saved input and today's settings.
        let input = try #require(saved.reportInput)
        let later = try #require(ReportCostEstimator.estimate(for: input, settings: app.settings))
        #expect(later.inputTokens == estimate.inputTokens && later.price == estimate.price)

        try await app.writeReport(sessionID: id)
        saved = try app.store.load(id: id)
        #expect(saved.report?.overall == .leanHire)
        #expect(saved.entry.outcome?.cost.lines.first { $0.purpose == .report }?.calls == 1)
    }

    @Test(.timeLimit(.minutes(10)))
    func alwaysWritesAsTheInterviewEnds() async throws {
        let temp = TemporaryDirectory()
        let (room, _, report) = try await Self.room(.always, store: SessionStore(root: temp.url))
        defer { room.close() }
        #expect(room.writesReportAtEnd)
        room.end()
        try await eventually { room.result != nil }
        #expect(room.result?.report != nil)
        #expect(Self.reportCalls(report) == 1)
        #expect(!room.isAskingForReport)
        #expect(room.reportEstimate != nil, "the finishing screen had the estimate to show")
    }

    @Test(.timeLimit(.minutes(10)))
    func neverWritesNothingAndOffersWriteReport() async throws {
        let temp = TemporaryDirectory()
        let (room, _, report) = try await Self.room(.never, store: SessionStore(root: temp.url))
        defer { room.close() }
        room.end()
        try await eventually { room.result != nil && room.savedSession != nil }
        #expect(room.result?.report == nil)
        #expect(!room.isAskingForReport)
        #expect(room.missingReportReason?.contains("never") == true)
        #expect(Self.reportCalls(report) == 0)
        #expect(room.reportDocument?.canWriteReport == true)

        await room.retryReport()
        #expect(Self.reportCalls(report) == 1)
        #expect(room.reportDocument?.report != nil)
    }

    /// Quitting at the question is a skip: nothing to finish, nothing spent, and History can
    /// write the report.
    @Test(.timeLimit(.minutes(10)))
    func quittingAtTheQuestionSkipsTheReport() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        let (room, _, report) = try await Self.room(.ask, store: app.store)
        defer { room.close() }
        room.end()
        try await eventually { room.isAskingForReport && room.savedSession != nil }
        app.enterRoom(room)
        #expect(!app.needsCleanupBeforeQuit, "the quit isn't held up")
        await app.prepareForQuit(grace: .milliseconds(200))
        #expect(Self.reportCalls(report) == 0)

        let id = try #require(room.sessionDirectoryID)
        let saved = try app.store.load(id: id)
        #expect(saved.entry.isComplete)
        #expect(saved.report == nil)
        #expect(saved.entry.outcome?.reportError == nil, "a skip, not a failure")
        #expect(ReportDocument(saved: saved).canWriteReport)
        try await app.writeReport(sessionID: id)
        #expect(try app.store.load(id: id).report != nil)
    }
}
