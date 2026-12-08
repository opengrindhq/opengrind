using OpenGrind.Core;

namespace OpenGrind.Session;

/// What a help session is told of the question's past, read from History: each earlier attempt in History's
/// words, and which earlier help sessions to continue from. Plain logic, so the room and the tests read it the same way.
public static class HelpHistory
{
    /// The question's earlier attempts, newest first: how the person met it ("learned", "practised", "interviewed") and how it ended
    /// ("passed", "failed", "passed with help"). Help sessions are not attempts of their own: their practice's outcome says "with
    /// help". Unfinished sessions are left out.
    public static List<HelpSeed.PastAttempt> Past(List<SessionHistoryEntry> history, string question) =>
        history.Where(e => e.Problem.Id == question && e.IsComplete && e.HasOwnRow)
            .OrderByDescending(e => e.Date)
            .Select(entry => new HelpSeed.PastAttempt(How(entry.Kind), Outcome(entry), entry.Date))
            .ToList();

    /// The finished help sessions on the question, oldest first: turning help on again continues their conversation.
    public static List<SessionHistoryEntry> EarlierSessions(List<SessionHistoryEntry> history, string question) =>
        history.Where(e => e.Problem.Id == question && e.IsHelp && e.IsComplete).OrderBy(e => e.Date).ToList();

    internal static string How(SessionKind kind) => kind switch
    {
        SessionKind.Learn => "learned",
        SessionKind.Practice => "practised",
        SessionKind.Interview => "interviewed",
        SessionKind.Help => "helped",
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    internal static string? Outcome(SessionHistoryEntry entry) => QuestionStatus.Of(entry) switch
    {
        QuestionStatus.Solved => "passed",
        QuestionStatus.SolvedWithHelp => entry.Record.Kind == SessionKind.Learn ? null : "passed with help",
        QuestionStatus.Attempted => entry.Record.Kind == SessionKind.Learn ? null : "failed",
        _ => null,
    };
}
