import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// `setReportAtEnd(_:)`, which the app sets from Settings → Interview: without it the session
/// writes the report as before (the CLI, every other test); with it off, the interview's end,
/// however it comes, saves everything, publishes the estimate and spends nothing.
@Suite("Report at the end")
struct ReportAtEndTests {
    static func reportCalls(_ model: ScriptedChatModel) -> Int { model.requests.filter { $0.purpose == .report }.count }

    @Test(.timeLimit(.minutes(10)))
    func offEndsWithoutTheReportUntilAsked() async throws {
        let temp = TemporaryDirectory()
        let (session, scripted) = SessionEndingTests.session(report: .init(Fixtures.reportJSON), root: temp.url)
        await session.setReportAtEnd(false)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let result = try await session.end()
        #expect(result.report == nil)
        #expect(result.outcome.reportError == nil && result.outcome.reportFailure == nil, "a skip, not a failure")
        #expect(Self.reportCalls(scripted) == 0)
        let estimate = try #require(await session.state.reportEstimate)
        #expect(estimate.choice == OpenGrindSettings().models.report)
        #expect(estimate.inputTokens > 1_000)

        let report = try await session.retryReport()
        #expect(report.overall == Fixtures.report.overall)
        #expect(Self.reportCalls(scripted) == 1)
    }

    @Test(.timeLimit(.minutes(10)))
    func anExplicitAnswerWins() async throws {
        let temp = TemporaryDirectory()
        let (session, scripted) = SessionEndingTests.session(report: .init(Fixtures.reportJSON), root: temp.url)
        await session.setReportAtEnd(false)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let result = try await session.end(generateReport: true)
        #expect(result.report != nil)
        #expect(Self.reportCalls(scripted) == 1)
        #expect(await session.state.reportEstimate != nil, "published under every setting")
    }

    /// Time up: the engine ends the interview itself, and the setting still holds.
    @Test(.timeLimit(.minutes(10)))
    func theEngineEndingTheInterviewFollowsIt() async throws {
        let temp = TemporaryDirectory()
        let clock = ManualClock()
        let (session, scripted) = SessionEndingTests.session(report: .init(Fixtures.reportJSON), root: temp.url, minutes: 1, clock: clock)
        await session.setReportAtEnd(false)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        // Time passes on the session's clock until the engine ends it.
        try await eventually("the session finished") {
            if case .finished = await session.state.status { return true }
            clock.advance(by: 5)
            return false
        }
        try await eventually("the engine ended the interview") {
            if case .finished = await session.state.status { true } else { false }
        }
        let result = try await session.end()
        #expect(result.outcome.endReason == .timeUp)
        #expect(result.report == nil)
        #expect(Self.reportCalls(scripted) == 0)
        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory).id)
        #expect(saved.reportInput != nil && saved.report == nil && saved.entry.isComplete)
    }

    @Test(.timeLimit(.minutes(10)))
    func theDefaultStillWritesIt() async throws {
        let temp = TemporaryDirectory()
        let (session, scripted) = SessionEndingTests.session(report: .init(Fixtures.reportJSON), root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let result = try await session.end()
        #expect(result.report != nil)
        #expect(Self.reportCalls(scripted) == 1)
    }

    @Test func theSettingDefaultsToAskAndIsRemembered() throws {
        #expect(OpenGrindSettings().reportAfterInterview == .ask)
        let temp = TemporaryDirectory()
        let store = SettingsStore(fileURL: temp.url.appending(path: "settings.json"))
        var settings = OpenGrindSettings()
        settings.reportAfterInterview = .never
        try store.save(settings)
        #expect(try store.load().reportAfterInterview == .never)
        // A file from before the setting reads as Ask.
        try Data(#"{"version": 2, "showCaptions": false}"#.utf8).write(to: store.fileURL)
        #expect(try store.load().reportAfterInterview == .ask)
    }
}
