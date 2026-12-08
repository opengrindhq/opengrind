import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// The final quiet check as the session makes it at the end of an interview.
@Suite("Quiet checks in the session")
struct QuietCheckSessionTests {
    static let heard = "def has_pair_with_gap(nums, k):\n    return False\n"
    static let onScreen = "def has_pair_with_gap(nums, k):\n    seen = set(nums)\n    return k in seen\n"

    static func started(root: URL, runner: FakeCodeRunner) async throws -> InterviewSession {
        let (models, _) = InterviewSessionTests.scriptedModels()
        let setup = InterviewSetup(problem: Fixtures.dossier(), language: .python, durationMinutes: 45, mode: .text)
        let session = InterviewSessionTests.session(setup: setup, models: models, root: root, runner: runner)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        try await eventually("the problem is revealed") { await session.latestSnapshot?.problemRevealed == true }
        await session.codeChanged(Self.heard)
        session.setCodeSource { Self.onScreen }
        return session
    }

    @Test func theSavedReportInputHasTheFinalCheckOfTheScreenCode() async throws {
        let temp = TemporaryDirectory()
        let runner = FakeCodeRunner()
        let session = try await Self.started(root: temp.url, runner: runner)
        let result = try await session.end(generateReport: false)
        #expect(runner.runCodes == [Self.onScreen], "the code on screen, which the engine never heard")
        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory).id)
        let input = try #require(saved.reportInput)
        let final = try #require(input.quietChecks?.last)
        #expect(final.isFinal && final.fromTheirRun == nil)
        #expect(final.at == input.elapsed, "stamped at the end, not when it finished")
        #expect(final.brief.passedEveryTest)
        let logged = try saved.events().contains { if case .quietCheck(let c) = $0.kind { c.isFinal } else { false } }
        #expect(logged)
    }

    @Test func aQuitSkipsTheFinalCheck() async throws {
        let temp = TemporaryDirectory()
        let runner = FakeCodeRunner()
        let session = try await Self.started(root: temp.url, runner: runner)
        let result = try await session.end(generateReport: false, quitting: true)
        #expect(runner.runCodes.isEmpty)
        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory).id)
        #expect(saved.reportInput?.quietChecks == [], "checks were on; none was made")
    }

    /// History's "Write Report" resolves the citations in the saved session too: a quote the model
    /// wrote itself, with nothing cited, is dropped.
    @Test func historysWriteReportDropsAnInventedQuote() async throws {
        let temp = TemporaryDirectory()
        let session = try await Self.started(root: temp.url, runner: FakeCodeRunner())
        await session.send("Can the list be empty?")
        try await InterviewSessionTests.waitForTranscript(session, count: 2, speaker: .interviewer)
        let result = try await session.end(generateReport: false)
        let id = try #require(result.directory).id
        var written = Fixtures.report
        written.dimensions[0].evidence.append(Report.EvidenceQuote(minute: 3, quote: "I always test the empty list", comment: "Made up."))
        let json = String(decoding: try JSONEncoder().encode(written), as: UTF8.self)
        let model = ScriptedChatModel(script: .sequence([.init(json, usage: Usage(inputTokens: 10, outputTokens: 10))]))
        let store = SessionStore(root: temp.url)
        let report = try await store.writeReport(id: id, generator: try ReportGenerator(), model: model)
        #expect(report.dimensions[0].evidence.map(\.quote) == ["Can the list be empty?"])
        #expect(report.quoteCheck == Report.QuoteCheck(checked: 2, dropped: 1, dimensionsWithoutQuote: []))
        let saved = try store.load(id: id)
        #expect(saved.report?.quoteCheck == report.quoteCheck)
        let notices = try saved.events().compactMap { e -> String? in if case .notice(let n) = e.kind { n.message } else { nil } }
        #expect(notices.contains("The report's quotes: 1 of 2 cited nothing in the session, dropped"))
    }
}
