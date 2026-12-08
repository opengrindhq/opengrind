import Foundation
import OpenGrindCore
import OpenGrindSession

/// Where the end screen's report choice stands. Nothing about it is saved: a session that
/// finished without a report is, on disk, a skipped one (no report, no error), whatever the
/// screen was showing, so quitting before choosing leaves it skipped, with Write report in History.
enum ReportChoice: Equatable {
    /// Not decided on this screen (Always and Never decide by themselves).
    case undecided
    /// "Write the report" was pressed.
    case write
    /// "Skip for now" was pressed.
    case skip
}

/// The end screen's side of Settings → Interview's "Report after each interview".
extension InterviewModel {
    /// What the End confirmation promises, as the setting will have it.
    static func endWarning(policy: ReportPolicy, interviewer: String, isLearn: Bool) -> String {
        let what = isLearn ? "summary" : "report"
        let noResume = "You can't resume this \(isLearn ? "session" : "interview")."
        switch policy {
        case .always: return "\(interviewer) will write your \(what). \(noResume)"
        case .ask: return "You'll choose whether \(interviewer) writes your \(what). \(noResume)"
        case .never: return "No \(what) will be written. You can write one later from History. \(noResume)"
        }
    }

    /// The End button's tooltip where the failure card offers it, as the setting will have it.
    static func endHelp(policy: ReportPolicy, isLearn: Bool) -> String {
        let what = isLearn ? "summary" : "report"
        let save = "Save the \(isLearn ? "session" : "interview") as it is"
        switch policy {
        case .always: return "\(save) and go to the \(what)"
        case .ask: return "\(save) and choose whether to write the \(what)"
        case .never: return "\(save). No \(what) will be written"
        }
    }

    /// What writing the report would cost with the report model in use, once the interview has
    /// ended (the session works it out from the saved report input).
    var reportEstimate: ReportCostEstimate? { state.reportEstimate }

    /// Whether the end screen offers the choice now: Ask, a finished interview with no report,
    /// no failure (the failure card has its own Retry) and nothing chosen yet.
    var isAskingForReport: Bool {
        guard reportPolicy == .ask, reportChoice == .undecided, let result, result.report == nil, result.summary == nil else { return false }
        return result.outcome.reportError == nil && result.outcome.reportFailure == nil
    }

    /// Whether the session writes the report as the interview ends (the finishing screen says so).
    var writesReportAtEnd: Bool { reportPolicy == .always }

    /// "Write the report": the session writes it from the input it saved.
    func chooseWriteReport() async {
        guard isAskingForReport else { return }
        reportChoice = .write
        Log.notice("\(isLearn ? "Summary" : "Report") chosen at the end (\(reportEstimate?.short ?? "no estimate"))", Log.interview)
        await retryReport()
    }

    /// "Skip for now": nothing is written; the session is already saved as one without a report.
    func chooseSkipReport() {
        guard isAskingForReport else { return }
        reportChoice = .skip
        Log.notice("\(isLearn ? "Summary" : "Report") skipped at the end (\(reportEstimate?.short ?? "no estimate"))", Log.interview)
    }

    /// Why there is no report, in the report screen's words, when it was this screen's choice
    /// or the setting's; nil leaves the saved reason.
    var missingReportReason: String? {
        guard result?.report == nil, result?.summary == nil, result?.outcome.reportError == nil else { return nil }
        let what = isLearn ? "summary" : "report"
        if isRetryingReport { return Self.writingReason(reportEstimate, what) }
        switch (reportPolicy, reportChoice) {
        case (_, .write):
            return Self.writingReason(reportEstimate, what)
        case (_, .skip):
            return "You skipped the \(what). Everything it needs is saved: write it now, or later from History."
        case (.never, _):
            return "Not written: Settings → Interview is set to never write the report or summary. Everything it needs is saved."
        default:
            return nil
        }
    }

    private static func writingReason(_ estimate: ReportCostEstimate?, _ what: String) -> String {
        let model = estimate.map { " with \($0.modelName) (\($0.short))" } ?? ""
        return "Writing the \(what)\(model). This can take a minute."
    }
}
