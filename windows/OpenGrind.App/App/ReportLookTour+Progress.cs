// The report-look tour's earlier reports for Your progress: three more coding interviews four, three and two weeks back, so its radar has an
// outline from four weeks before and each skill's line reaches back. Every number here is made up so the page can be looked at.
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public static partial class ReportLookTour
{
    /// Saves the earlier reports; gives Your progress's page itself, by name and `HistoryPath` token ("progress").
    public static List<(string Name, string Id)> SaveProgressSamples(SessionStore store)
    {
        var now = DateTimeOffset.Now;
        List<(double Days, List<int> Scores, Report.HireSignal Overall)> earlier =
        [
            (28, [2, 2, 2, 2, 3], Report.HireSignal.NoHire), (21, [2, 3, 2, 2, 3], Report.HireSignal.LeanNoHire),
            (14, [2, 3, 2, 3, 3], Report.HireSignal.LeanNoHire),
        ];
        foreach (var report in earlier)
        {
            Save(store, CodingDossier, now.AddSeconds(-report.Days * 86_400), CodingReport(report.Scores, report.Overall), [], []);
        }
        return [("progress", HistoryPage.ProgressToken)];
    }
}
