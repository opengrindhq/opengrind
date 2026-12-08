using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Where the end screen's report choice stands. Nothing about it is saved: a session that finished without a report is, on disk, a skipped one
/// (no report, no error), whatever the screen was showing, so quitting before choosing leaves it skipped, with Write report in History.
public enum ReportChoice
{
    /// Not decided on this screen (Always and Never decide by themselves).
    Undecided,
    /// "Write the report" was pressed.
    Write,
    /// "Skip for now" was pressed.
    Skip,
}

/// The end screen's side of Settings → Interview's "Report after each interview".
public sealed partial class InterviewModel
{
    /// What the End confirmation promises, as the setting will have it.
    public static string EndWarning(ReportPolicy policy, string interviewer, bool isLearn)
    {
        var what = isLearn ? "summary" : "report";
        var noResume = $"You can't resume this {(isLearn ? "session" : "interview")}.";
        return policy switch
        {
            ReportPolicy.Always => $"{interviewer} will write your {what}. {noResume}",
            ReportPolicy.Ask => $"You'll choose whether {interviewer} writes your {what}. {noResume}",
            _ => $"No {what} will be written. You can write one later from History. {noResume}",
        };
    }

    /// The End button's tooltip where the failure card offers it, as the setting will have it.
    public static string EndHelp(ReportPolicy policy, bool isLearn)
    {
        var what = isLearn ? "summary" : "report";
        var save = $"Save the {(isLearn ? "session" : "interview")} as it is";
        return policy switch
        {
            ReportPolicy.Always => $"{save} and go to the {what}",
            ReportPolicy.Ask => $"{save} and choose whether to write the {what}",
            _ => $"{save}. No {what} will be written",
        };
    }

    /// What writing the report would cost with the report model in use, once the interview has ended (the session works it out from the saved
    /// report input).
    public ReportCostEstimate? ReportEstimate => State.ReportEstimate;

    /// Whether the end screen offers the choice now: Ask, a finished interview with no report, no failure (the failure card has its own Retry)
    /// and nothing chosen yet.
    public bool IsAskingForReport
    {
        get
        {
            if (ReportPolicy != ReportPolicy.Ask || ReportChoice != ReportChoice.Undecided || Result is not { } result
                || result.Report is not null || result.Summary is not null) return false;
            return result.Outcome.ReportError is null && result.Outcome.ReportFailure is null;
        }
    }

    /// Whether the session writes the report as the interview ends (the finishing screen says so).
    public bool WritesReportAtEnd => ReportPolicy == ReportPolicy.Always;

    /// "Write the report": the session writes it from the input it saved.
    public async Task ChooseWriteReport()
    {
        if (!IsAskingForReport) return;
        ReportChoice = ReportChoice.Write;
        Log.Notice($"{(IsLearn ? "Summary" : "Report")} chosen at the end ({ReportEstimate?.Short ?? "no estimate"})");
        await RetryReport();
    }

    /// "Skip for now": nothing is written; the session is already saved as one without a report.
    public void ChooseSkipReport()
    {
        if (!IsAskingForReport) return;
        ReportChoice = ReportChoice.Skip;
        Log.Notice($"{(IsLearn ? "Summary" : "Report")} skipped at the end ({ReportEstimate?.Short ?? "no estimate"})");
    }

    /// Why there is no report, in the report screen's words, when it was this screen's choice or the setting's; null leaves the saved reason.
    public string? MissingReportReason
    {
        get
        {
            if (Result?.Report is not null || Result?.Summary is not null || Result?.Outcome.ReportError is not null) return null;
            var what = IsLearn ? "summary" : "report";
            if (IsRetryingReport) return WritingReason(ReportEstimate, what);
            if (ReportChoice == ReportChoice.Write) return WritingReason(ReportEstimate, what);
            if (ReportChoice == ReportChoice.Skip)
                return $"You skipped the {what}. Everything it needs is saved: write it now, or later from History.";
            if (ReportPolicy == ReportPolicy.Never)
                return $"Not written: Settings → Interview is set to never write the report or summary. Everything it needs is saved.";
            return null;
        }
    }

    private static string WritingReason(ReportCostEstimate? estimate, string what)
    {
        var model = estimate is { } e ? $" with {e.ModelName} ({e.Short})" : "";
        return $"Writing the {what}{model}. This can take a minute.";
    }
}
