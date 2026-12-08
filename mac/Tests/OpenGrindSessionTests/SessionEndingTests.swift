import Foundation
import OpenGrindCore
import OpenGrindLLM
import Synchronization
import Testing
@testable import OpenGrindSession

/// How an interview ends when something is in the way: a quit while the report is written,
/// the engine ending the interview while the editor's last keystrokes are in flight, and a
/// report written later from History that comes back unreadable.
@Suite("Interview session endings")
struct SessionEndingTests {
    static let intro = InterviewSessionTests.intro

    static func session(
        report: ScriptedChatModel.Response, root: URL, minutes: Double = 45, clock: any InterviewClock = SystemClock()
    ) -> (InterviewSession, ScriptedChatModel) {
        let scripted = SessionRobustnessTests.scripted(report: [report])
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, durationMinutes: minutes, mode: .text),
            settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
                runner: FakeCodeRunner(), store: SessionStore(root: root), clock: clock))
        return (session, scripted)
    }

    // MARK: - Quitting while the report is written

    /// quit-during-report-loses-session (the session's half): the outcome used to be written
    /// only after the report call returned, so a quit during that minute left a session
    /// History called interrupted, and the app had to race a timer to write one itself.
    @Test(.timeLimit(.minutes(10)))
    func anOutcomeIsSavedBeforeTheReportAndAQuitAbandonsTheCall() async throws {
        let temp = TemporaryDirectory()
        let slow = ScriptedChatModel.Response(
            Fixtures.reportJSON, pacing: ScriptedChatModel.Pacing(firstTokenDelay: .seconds(3600), perTokenDelay: .zero))
        let (session, scripted) = Self.session(report: slow, root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)

        let ending = Task { try await session.end() }
        let store = SessionStore(root: temp.url)
        try await eventually("the report call went out") { scripted.requests.contains { $0.purpose == .report } }
        try await eventually("an outcome is on disk while the report is written") { store.history().first?.outcome != nil }
        let pending = try #require(store.history().first)
        #expect(pending.isComplete, "History shows it finished, not interrupted")
        #expect(pending.outcome?.reportError == SessionOutcome.reportPending)
        #expect(pending.outcome?.endReason == .userEnded)
        #expect(await session.state.status == .finishing)

        let quit = ContinuousClock.now
        let result = try await session.end(generateReport: false)
        #expect(ContinuousClock.now - quit < .seconds(60), "the report call is cancelled, not waited for its hour")
        #expect(result.report == nil)
        #expect(result.outcome.reportError == SessionOutcome.reportSkippedAtQuit)
        #expect(try await ending.value == result, "the first caller gets the same result")

        let saved = try store.load(id: try #require(result.directory).id)
        #expect(saved.entry.outcome?.reportError == SessionOutcome.reportSkippedAtQuit)
        #expect(saved.reportInput != nil, "History can write the report later")
        #expect(saved.report == nil)
        let notices = try saved.events().compactMap { event -> String? in
            if case .notice(let notice) = event.kind { notice.message } else { nil }
        }
        #expect(notices.contains(SessionOutcome.reportSkippedAtQuit))
    }

    @Test func anOutcomeWrittenAfterAFinishedReportReplacesThePendingOne() async throws {
        let temp = TemporaryDirectory()
        let (session, _) = Self.session(report: .init(Fixtures.reportJSON), root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let result = try await session.end()
        #expect(result.outcome.reportError == nil)
        #expect(try await session.end(generateReport: false) == result, "a quit after the report changes nothing")
        let outcome = try #require(SessionStore(root: temp.url).history().first?.outcome)
        #expect(outcome.reportError == nil)
        #expect(outcome.overall == .hire)
    }

    // MARK: - The code on screen

    /// final-code-when-engine-ends: on time up or the interviewer's close, the saved final
    /// code was whatever the engine last heard, up to 2 s behind the editor.
    @Test(.timeLimit(.minutes(10)))
    func theCodeOnScreenIsSavedWhenTheEngineEndsTheInterview() async throws {
        let temp = TemporaryDirectory()
        let clock = ManualClock()
        let (session, _) = Self.session(report: .init(Fixtures.reportJSON), root: temp.url, minutes: 1, clock: clock)
        let heard = "def has_pair_with_gap(nums, k):\n    return False\n"
        let onScreen = "def has_pair_with_gap(nums, k):\n    seen = set(nums)\n    return k in seen\n"
        let reads = Mutex(0)
        session.setCodeSource {
            reads.withLock { $0 += 1 }
            return onScreen
        }
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        await session.codeChanged(heard)

        // Past the one-minute limit and the engine's grace, so the engine ends it.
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
        #expect(reads.withLock { $0 } == 1)
        #expect(result.finalCode == onScreen)

        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory).id)
        #expect(saved.codeSnapshots.last?.code == onScreen)
        #expect(saved.reportInput?.codeTimeline.last?.code == onScreen, "the report sees it too")
        #expect(saved.codeSnapshots.contains { $0.code == heard }, "what the engine heard earlier is kept")
        let logged = try saved.events().compactMap { event -> String? in
            if case .code(let text) = event.kind { text } else { nil }
        }
        #expect(logged.last == onScreen)
    }

    @Test(.timeLimit(.minutes(10)))
    func aCodeSourceThatDoesntAnswerIsSkipped() async throws {
        let temp = TemporaryDirectory()
        let (session, _) = Self.session(report: .init(Fixtures.reportJSON), root: temp.url)
        let code = "def has_pair_with_gap(nums, k):\n    return True\n"
        session.setCodeSource(timeout: .milliseconds(100)) {
            try? await Task.sleep(for: .seconds(3600))
            return "never"
        }
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        await session.codeChanged(code)
        let started = ContinuousClock.now
        let result = try await session.end()
        #expect(ContinuousClock.now - started < .seconds(60), "the editor's 100 ms limit, not its hour")
        #expect(result.finalCode == code)
    }

    @Test func theScreensCodeReplacesASnapshotTakenAtTheEnd() {
        let early = CodeSnapshot(at: 100, code: "a")
        let atEnd = CodeSnapshot(at: 300, code: "b")
        #expect(InterviewSession.timeline([early, atEnd], endingWith: "c", at: 300) == [early, CodeSnapshot(at: 300, code: "c")])
        #expect(InterviewSession.timeline([early], endingWith: "c", at: 300) == [early, CodeSnapshot(at: 300, code: "c")])
        #expect(InterviewSession.timeline([early, atEnd], endingWith: "b", at: 300) == nil, "already the last")
        #expect(InterviewSession.timeline([early], endingWith: "", at: 300) == nil, "empty code is left out, as the engine does")
        #expect(InterviewSession.timeline([], endingWith: "c", at: 0) == [CodeSnapshot(at: 0, code: "c")])
    }

    // MARK: - A report written later, from History

    /// write-report-from-history-uncounted: History's Write Report used `ReportGenerator.generate`,
    /// which throws the completion away when it can't be read, so a billed report that came
    /// back cut off was never added to the saved cost.
    @Test func aReportWrittenFromHistoryIsCountedEvenWhenItCantBeRead() async throws {
        let temp = TemporaryDirectory()
        let (session, _) = Self.session(report: .init(Fixtures.reportJSON), root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let ended = try await session.end(generateReport: false)
        let id = try #require(ended.directory).id
        let store = SessionStore(root: temp.url)
        let before = try #require(store.load(id: id).entry.outcome)
        #expect(before.cost.lines.contains { $0.purpose == .report } == false)

        let generator = try OpenGrindSettings().reportGenerator()
        let cut = String(Fixtures.reportJSON.prefix(Fixtures.reportJSON.count / 2))
        let usage = Usage(inputTokens: 18_000, outputTokens: 64_000)
        let cutOff = ScriptedChatModel(script: .sequence([.init(cut, stopReason: .maxTokens, usage: usage)]))
        await #expect(throws: StructuredReplyError.self) {
            try await store.writeReport(id: id, generator: generator, model: cutOff)
        }
        var saved = try store.load(id: id)
        var outcome = try #require(saved.entry.outcome)
        let line = try #require(outcome.cost.lines.first { $0.purpose == .report })
        #expect(line.calls == 1 && line.usage == usage)
        #expect(outcome.cost.totalUSD > before.cost.totalUSD)
        #expect(outcome.reportError?.contains("cut off") == true)
        #expect(saved.report == nil)

        // A second attempt that works is added to the same line.
        let good = ScriptedChatModel(script: .sequence([.init(Fixtures.reportJSON, usage: usage)]))
        let report = try await store.writeReport(id: id, generator: generator, model: good)
        #expect(report == Fixtures.checked(in: saved.directory))
        saved = try store.load(id: id)
        outcome = try #require(saved.entry.outcome)
        #expect(outcome.cost.lines.first { $0.purpose == .report }?.calls == 2)
        #expect(outcome.reportError == nil)
        #expect(outcome.overall == .hire)
        #expect(saved.report == Fixtures.checked(in: saved.directory))
        let calls = try saved.events().compactMap { event -> ChatCompletion.StopReason? in
            if case .modelCall(.report, _, _, let stop, _, _) = event.kind { stop } else { nil }
        }
        #expect(calls == [.maxTokens, .endTurn])
    }

    @Test func aFailedCallFromHistoryChangesNothing() async throws {
        let temp = TemporaryDirectory()
        let (session, _) = Self.session(report: .init(Fixtures.reportJSON), root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let id = try #require(try await session.end(generateReport: false).directory).id
        let store = SessionStore(root: temp.url)
        let before = try store.load(id: id).entry.outcome
        let offline = ScriptedChatModel(script: .sequence([.failure(URLError(.notConnectedToInternet))]))
        await #expect(throws: URLError.self) {
            try await store.writeReport(id: id, generator: try OpenGrindSettings().reportGenerator(), model: offline)
        }
        #expect(try store.load(id: id).entry.outcome == before, "nothing is known to have been billed")
    }
}
