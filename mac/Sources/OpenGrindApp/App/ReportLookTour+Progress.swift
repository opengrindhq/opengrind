import Foundation
import OpenGrindCore
import OpenGrindSession

/// The report-look tour's earlier reports for Your progress: three more coding interviews four, three and two weeks back, so its radar
/// has an outline from four weeks before and each skill's line reaches back. Every number here is made up so the page can be looked at.
@MainActor
extension ReportLookTour {
    /// Saves the earlier reports; gives Your progress's page itself, by name and `historyPath` token ("progress").
    static func saveProgressSamples(_ store: SessionStore) -> [(name: String, id: String)] {
        let now = Date()
        let earlier: [(days: Double, scores: [Int], overall: Report.HireSignal)] = [
            (28, [2, 2, 2, 2, 3], .noHire), (21, [2, 3, 2, 2, 3], .leanNoHire), (14, [2, 3, 2, 3, 3], .leanNoHire),
        ]
        for report in earlier {
            _ = save(store, dossier: codingDossier, started: now.addingTimeInterval(-report.days * 86_400),
                     report: codingReport(scores: report.scores, overall: report.overall), transcript: [], runs: [])
        }
        return [("progress", HistoryPage.progressToken)]
    }
}
