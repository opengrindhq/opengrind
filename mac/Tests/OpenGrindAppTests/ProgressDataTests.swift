import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Your progress's figures: which tab a report is on, the radar's earlier report, the weakest and most improved skills and the verdicts.
/// The sessions read here are the report-look tour's synthetic samples, so nothing is a real session.
@Suite("Your progress")
@MainActor
struct ProgressDataTests {
    private func store() -> SessionStore {
        SessionStore(paths: OpenGrindPaths(root: TemporaryDirectory("opengrind-progress").url))
    }

    private static let day = 86_400.0

    private static func report(_ days: Double, _ scores: [Int], _ overall: Report.HireSignal? = .leanNoHire) -> ProgressReport {
        let ids = ProgressTrack.coding.skills.map(\.id)
        return ProgressReport(id: "r\(days)", date: Date(timeIntervalSince1970: 1_000_000_000 + days * day),
                              scores: Dictionary(uniqueKeysWithValues: zip(ids, scores)), overall: overall)
    }

    @Test func theTourSamplesMakeACodingAndASystemDesignTab() {
        let store = store()
        _ = ReportLookTour.saveSamples(store)
        #expect(ReportLookTour.saveProgressSamples(store).map(\.id) == [HistoryPage.progressToken])
        let tabs = ProgressData.load(history: store.history(), store: store)
        #expect(tabs.map(\.track) == [.coding, .systemDesign])
        let coding = tabs[0]
        #expect(coding.reports.count == 7, "four from the reports' tour, three weeks back from Your progress's")
        #expect(coding.reports.map(\.date) == coding.reports.map(\.date).sorted(), "oldest first")
        #expect(coding.summary.hasPrefix("7 interviews · "))
        // The latest is an hour old, so the one four weeks back is a little under 28 days older: the oldest stands in.
        #expect(coding.compared?.id == coding.reports.first?.id)
        #expect(coding.weakest == ProgressData.Weakest(skill: ProgressSkill(id: "testing", name: "Testing"), score: 2, flatFor: 3))
        #expect(coding.weakestNote == "Flat for 3 reports.")
        #expect(coding.mostImproved?.skill.name == "Coding" && coding.mostImproved?.from == 2 && coding.mostImproved?.to == 5)
        #expect(coding.verdicts.count == 7 && coding.verdictNote == "Last: Lean hire.")
        #expect(coding.radar.count == 5 && coding.lines.count == 5)
    }

    @Test func aTrackIsTheReportsFormatRoundAndLanguage() {
        let store = store()
        let ids = ReportLookTour.saveSamples(store)
        let history = store.history()
        #expect(history.first { $0.id == ids.coding }.flatMap(ProgressTrack.of) == .coding)
        #expect(history.first { $0.id == ids.design }.flatMap(ProgressTrack.of) == .systemDesign)
        let practice = ReportLookTour.saveAttemptSamples(store).first { $0.name == "practice" }?.id
        #expect(store.history().first { $0.id == practice }.flatMap(ProgressTrack.of) == nil, "a practice has no report")
        #expect(ProgressTrack.codebase.skills.count == CodebaseDimension.allCases.count)
    }

    @Test func aCodebaseReportShowsOnlyOnFive() throws {
        let store = store()
        let id = try #require(ReportLookTour.saveAttemptSamples(store).first { $0.name == "codebase" }?.id)
        let history = store.history()
        let entry = try #require(history.first { $0.id == id })
        let onFive = SessionDirectory(url: entry.directory).readCodebaseReport()?.maxScore == 5
        #expect(ProgressData.load(history: history, store: store).contains { $0.track == .codebase } == onFive)
    }

    @Test func theRadarComparesWithTheLatestReportFourWeeksOlder() {
        let reports = [Self.report(0, [1, 1, 1, 1, 1]), Self.report(10, [2, 2, 2, 2, 2]), Self.report(20, [3, 3, 3, 3, 3]), Self.report(50, [4, 4, 4, 4, 4])]
        #expect(ProgressData(track: .coding, reports: reports).compared?.id == "r20.0", "the newest one 28 days or more before the latest")
        #expect(ProgressData(track: .coding, reports: Array(reports.prefix(3))).compared?.id == "r0.0", "none that old: the oldest")
        #expect(ProgressData(track: .coding, reports: [reports[0]]).compared == nil, "one report: nothing to compare")
    }

    @Test func mostImprovedIsTheLargestRiseAndNoneWhenNothingRose() {
        let rose = ProgressData(track: .coding, reports: [Self.report(0, [2, 2, 3, 3, 3]), Self.report(30, [3, 4, 3, 2, 3])])
        #expect(rose.mostImproved == ProgressData.Improved(skill: ProgressSkill(id: "coding", name: "Coding"), from: 2, to: 4,
                                                           since: rose.reports[0].date))
        let flat = ProgressData(track: .coding, reports: [Self.report(0, [3, 3, 3, 3, 3]), Self.report(30, [3, 2, 3, 3, 3])])
        #expect(flat.mostImproved == nil)
        #expect(flat.weakest?.skill.id == "coding" && flat.weakest?.flatFor == 1 && flat.weakestNote == nil)
    }

    @Test func theVerdictsAreTheLastTenAndSayWhenTheyAgree() {
        let reports = (0..<12).map { Self.report(Double($0), [3, 3, 3, 3, 3], $0 >= 10 ? .hire : .leanNoHire) }
        let data = ProgressData(track: .coding, reports: reports)
        #expect(data.verdicts.count == 10 && data.verdicts.first?.id == "r2.0")
        #expect(data.verdictNote == "Hire in the last 2.")
        #expect(ProgressData(track: .coding, reports: [Self.report(0, [3, 3, 3, 3, 3], .strongNoHire)]).verdictNote == "Last: No hire.")
    }

    @Test func aSkillNeedsTwoReportsForALine() {
        var second = Self.report(5, [3, 3, 3, 3, 3])
        second.scores["testing"] = nil
        let data = ProgressData(track: .coding, reports: [Self.report(0, [2, 2, 2, 2, 2]), second])
        #expect(data.lines.map(\.skill.id) == ["problemSolving", "coding", "complexity", "communication"])
        #expect(data.lines.first?.values == [2, 3])
    }
}
