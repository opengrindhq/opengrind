import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The report pages' shared blocks: History's page tokens, the verdict scale's steps, the skill rows and the sparkline's scale. The
/// sessions read here are the report-look tour's synthetic samples, so nothing is a real session.
@Suite("Report blocks")
@MainActor
struct ReportBlocksTests {
    private func store() -> SessionStore {
        SessionStore(paths: OpenGrindPaths(root: TemporaryDirectory("opengrind-blocks").url))
    }

    @Test func aHistoryPageTokenRoundTrips() {
        let id = UUID()
        #expect(HistoryPage(token: "progress") == .progress)
        #expect(HistoryPage(token: HistoryPage.run(id).token) == .run(id))
        #expect(HistoryPage.run(id).token == AssessmentRunRows.Row.run(id: id, part1: nil, part2: nil).id, "the row's id is the page's token")
        #expect(HistoryPage(token: "run-not-a-uuid") == nil)
        #expect(HistoryPage(token: UUID().uuidString) == nil, "a session's id is no page")
        #expect(HistoryPage.progress.title == "Your progress" && HistoryPage.run(id).title == "Online assessment")
    }

    @Test func historyKeepsAPageWhileItHasSomethingToShow() {
        let store = store()
        let ids = ReportLookTour.saveSamples(store)
        let history = store.history()
        #expect(HistoryPage.keeps(ids.coding, in: history))
        #expect(!HistoryPage.keeps(UUID().uuidString, in: history), "a deleted session goes")
        #expect(HistoryPage.keeps("progress", in: history), "Your progress has no session of its own")
        #expect(!HistoryPage.keeps(HistoryPage.run(UUID()).token, in: history), "a run with no part left goes")
    }

    @Test func historyOpensYourProgressAndARunsPage() {
        #expect(HistoryPage.showsProgress && HistoryPage.opensRunPage)
    }

    @Test func theVerdictScaleHasFiveStepsAndStrongNoHireIsTheFirst() {
        #expect(VerdictScale.names.count == 5)
        #expect(VerdictScale.step(.strongNoHire) == 0 && VerdictScale.step(.noHire) == 0)
        #expect(VerdictScale.step(.leanNoHire) == 1 && VerdictScale.step(.leanHire) == 2)
        #expect(VerdictScale.step(.hire) == 3 && VerdictScale.step(.strongHire) == 4)
    }

    @Test func aScoreFillsItsSegmentsWithinTheBar() {
        #expect(SkillScoreRows.filled(3, of: 5) == 3)
        #expect(SkillScoreRows.filled(7, of: 4) == 4 && SkillScoreRows.filled(-1, of: 5) == 0 && SkillScoreRows.filled(nil, of: 5) == 0)
        #expect(SkillScoreRows.spokenScore(3, of: 4) == "3 out of 4")
    }

    @Test func theChangeSaysUpDownOrNone() {
        #expect(SkillScoreRows.changeText(2) == "▲ 2")
        #expect(SkillScoreRows.changeText(-1) == "▼ 1")
        #expect(SkillScoreRows.changeText(0) == "—")
        #expect(SkillScoreRows.changeText(nil) == nil, "no earlier report: nothing to compare")
    }

    @Test func skillRowsCarryTheChangeAndTheLineUpToThisReport() throws {
        let store = store()
        let ids = ReportLookTour.saveSamples(store)
        let saved = try store.load(id: ids.coding)
        let report = try #require(saved.report)
        let earlier = try #require(EarlierScores.interview(before: ids.coding, date: saved.entry.date, problemID: saved.entry.problem.id,
                                                           in: store.history(), store: store))
        #expect(earlier.overall == .leanNoHire, "the earlier report's verdict comes with its scores")
        let day = 86_400.0
        let date = saved.entry.date
        let history = [
            SkillTrendPoint(date: date.addingTimeInterval(-2 * day), scores: [.problemSolving: 2]),
            SkillTrendPoint(date: date.addingTimeInterval(-day), scores: [.problemSolving: 3]),
            SkillTrendPoint(date: date, scores: [.problemSolving: 4]),
            SkillTrendPoint(date: date.addingTimeInterval(day), scores: [.problemSolving: 1]),
        ]
        let rows = SkillScoreRow.rows(report, format: .coding, date: date, earlier: earlier, history: history)
        #expect(rows.count == report.dimensions.count)
        let first = try #require(rows.first)
        #expect(first.id == report.dimensionsInRubricOrder(for: .coding).first?.dimension.rawValue)
        #expect(first.change == first.score.map { $0 - (earlier.scores[first.id] ?? 0) })
        let solving = try #require(rows.first { $0.id == RubricDimension.problemSolving.rawValue })
        #expect(solving.trend == [2, 3, solving.score!], "earlier points, then this report; a later report and this one's own point are left out")
        #expect(SkillScoreRows.trendHeading(rows) == "Last 3")
        #expect(SkillScoreRows.trendHeading([]) == nil)
    }

    @Test func anOldReportsLineReachesBackFromItNotFromToday() throws {
        let store = store()
        let now = Date()
        // Fifteen made-up coding reports, a day apart, the newest yesterday.
        let ids = (0..<15).map { day in
            ReportLookTour.save(store, dossier: ReportLookTour.codingDossier, started: now.addingTimeInterval(Double(day - 15) * 86_400),
                                report: ReportLookTour.codingReport(scores: [2, 3, 3, 2, 3], overall: .leanHire), transcript: [], runs: [])
        }
        let history = store.history()
        let old = try #require(history.first { $0.id == ids[4] })
        let newest = SkillTrendPoint.reportIDs(format: .coding, round: .hld, before: nil, window: 12, in: history)
        #expect(newest == Array(ids.suffix(12).reversed()), "the newest twelve, newest first")
        #expect(!newest.contains { ids.prefix(3).contains($0) }, "with no date, an old report's earlier ones fall outside the window")
        let before = SkillTrendPoint.reportIDs(format: .coding, round: .hld, before: old.date, window: 12, in: history)
        #expect(before == Array(ids.prefix(4).reversed()), "the reports before it, not itself or anything newer")
        #expect(SkillTrendPoint.reportIDs(format: .coding, round: .hld, before: old.date, window: 2, in: history) == [ids[3], ids[2]])
    }

    @Test func aSparklineSitsOnItsOwnScale() {
        #expect(SkillTrendPoint.height(1, of: 5) == 0 && SkillTrendPoint.height(5, of: 5) == 1)
        #expect(SkillTrendPoint.height(4, of: 4) == 1 && SkillTrendPoint.height(3, of: 5) == 0.5)
        #expect(SkillTrendPoint.height(9, of: 5) == 1 && SkillTrendPoint.height(0, of: 5) == 0, "kept within the line")
    }

    @Test func practicePagesExportOnlyTheirFolder() {
        #expect(PageExport().isEmpty)
        #expect(PageExport(folder: URL(fileURLWithPath: "/tmp")).items.map(\.title) == ["Show in Finder"])
        #expect(PageExport(markdown: {}, folder: URL(fileURLWithPath: "/tmp")).items.map(\.title) == ["Export as Markdown…", "Show in Finder"])
    }

    @Test func pageKindsHaveTheirTags() {
        #expect(PageKind.allCases.map(\.tag) == ["INTERVIEW", "PRACTICE", "LEARN", "ASSESSMENT", "PROGRESS"])
    }

    @Test func aCodebaseSkillsLineKeepsToOneKindAndScale() throws {
        let store = store()
        _ = ReportLookTour.saveAttemptSamples(store)
        let history = store.history()
        let review = try #require(history.first { $0.record.codebaseFormat != nil && $0.practice?.codebaseInterview != true
            && SessionDirectory(url: $0.directory).readCodebaseReport() != nil })
        let format = try #require(review.record.codebaseFormat)
        let onFour = EarlierScores.codebaseHistory(interview: false, format: format, scale: 4, in: history)
        #expect(onFour.count == 2, "the tour saves two reviews")
        #expect(onFour.map(\.date) == onFour.map(\.date).sorted(), "oldest first")
        #expect(EarlierScores.codebaseHistory(interview: false, format: format, scale: 5, in: history).isEmpty, "no review is on 5")
        #expect(EarlierScores.codebaseHistory(interview: false, format: format, scale: 4, window: 1, in: history).count == 1)
        let latest = try #require(onFour.last)
        let earlier = EarlierScores.codebaseHistory(interview: false, format: format, scale: 4, before: latest.date, in: history)
        #expect(earlier.map(\.date) == [onFour[0].date], "only the reviews before it, not itself")
    }
}
