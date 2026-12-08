// What History needs of the app model, until the model itself carries it: the reports open on History's stack, opening one, the question being
// gone from the catalog, the plan's words on an estimate and "Practice again". Windows only: it has no Mac twin.
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    private List<string> historyPath = [];

    /// History's stack: session ids whose reports are open, the last on screen. Part of the `Place`, so Back walks it.
    public List<string> HistoryPath
    {
        get => historyPath;
        set
        {
            historyPath = [.. value];
            Changed(nameof(HistoryPath));
        }
    }

    /// A report in History, from History's list, a question's attempts or a finished session.
    public void OpenReport(string sessionID)
    {
        // A practice kept unfinished has no attempt page yet: it opens as its room, where it was left.
        if (History.FirstOrDefault(e => e.Id == sessionID) is { Kept: not null } kept)
        {
            ResumeCodebase(kept);
            return;
        }
        var reports = CurrentSection == Section.History ? [.. HistoryPath] : new List<string>();
        if (reports.LastOrDefault() != sessionID) reports.Add(sessionID);
        Navigate(new LibraryPlace(Section.History, reports: reports));
    }

    /// A report that was deleted.
    public void ForgetReport(string id) => HistoryPath = [.. HistoryPath.Where(open => open != id)];

    /// A session whose question is no longer in the catalog (removed, or merged into another and not mapped) stays in History, marked. Nothing is
    /// marked while the catalog isn't open.
    public bool IsGone(string id) => Repo is { } repo && repo.Rid(id) is null && SystemDesign.Listing(id) is null;

    /// An estimate for a report or summary, with the plan's own words when it runs on the plan.
    public ReportCostEstimate? Planned(ReportCostEstimate? estimate, bool learn) => estimate?.OnPlan(Plan, learn);

    /// The estimate for writing `input`'s report with the report model in today's settings, on the plan when the plan is in use: what the
    /// Mac's HistoryView works out in place (`ReportCostEstimator.estimate(for:settings:onPlan:)`). Null if the report prompt can't be built.
    public ReportCostEstimate? EstimateReport(ReportInput input) => ReportCostEstimator.Estimate(input, Settings, onPlan: UsesPlan);

    /// "Practice again" and "Interview again" from an attempt or a report: the question's start sheet, filled in from that attempt (its session, format,
    /// language, talk mode and length).
    public void PractiseAgain(string problemID, string? sessionID = null)
    {
        if (!CanStartSomethingNew || Entry(problemID) is not { } entry) return;
        var attempt = sessionID is null ? null : History.FirstOrDefault(e => e.Id == sessionID);
        ShowStartSheet(entry, null, attempt is null ? null : StartPrefill.Of(attempt));
    }
}
