import Foundation
import Testing
@testable import OpenGrindCore

/// A Codebase report's scale and verdict: a report written before they were kept reads as it did (out of 4, no verdict), and one
/// that keeps them reads them back.
@Suite("Codebase report scale")
struct CodebaseReportScaleTests {
    /// A small made-up report: one scored dimension, no work log.
    static func report(overall: Report.HireSignal? = nil, scoreScale: Int? = nil) -> CodebaseReport {
        let attempt = CodebaseAttempt(
            question: "q", format: .codeReading, language: .java, project: BuildProject(language: .java, files: [:], entry: "Main.java"),
            phasesOpened: [], phasesPassed: [], answers: [:], chat: [], log: [], lastRun: nil, submission: nil, seconds: 120)
        return CodebaseReport(
            kind: .interview, format: .codeReading, outcome: [],
            measures: CodebaseMeasures(attempt: attempt, phases: [], bugs: [], watch: [], wrongTests: [:], testPhase: [:]),
            strip: CodebaseStrip(log: [], seconds: 120), headline: "Sample headline.",
            dimensions: [CodebaseReport.Dimension(dimension: .problemSolving, score: 3, summary: "Sample summary.", moments: [])],
            explain: [], nextTime: [], droppedMoments: 0, overall: overall, scoreScale: scoreScale)
    }

    private static func fields(_ report: CodebaseReport) throws -> [String: Any] {
        try #require(JSONSerialization.jsonObject(with: try JSONEncoder().encode(report)) as? [String: Any])
    }

    @Test func anOldReportIsOutOfFourWithNoVerdict() throws {
        let old = Self.report()
        let keys = try Self.fields(old).keys
        #expect(!keys.contains("overall") && !keys.contains("scoreScale"), "nothing new is written for a report that has neither")
        let read = try JSONDecoder().decode(CodebaseReport.self, from: try JSONEncoder().encode(old))
        #expect(read.overall == nil && read.scoreScale == nil)
        #expect(read.maxScore == 4)
        #expect(read == old)
    }

    @Test func aReportOnFiveKeepsItsScaleAndVerdict() throws {
        let report = Self.report(overall: .leanHire, scoreScale: 5)
        let fields = try Self.fields(report)
        #expect(fields["overall"] as? String == "leanHire" && fields["scoreScale"] as? Int == 5)
        let read = try JSONDecoder().decode(CodebaseReport.self, from: try JSONEncoder().encode(report))
        #expect(read.overall == .leanHire && read.maxScore == 5)
        #expect(read == report)
    }
}
