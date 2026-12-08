using OpenGrind.Session;

namespace OpenGrind.App;

/// The one line under a question's start strip: what to do next, said only when there is something to say. Pure, so each
/// rule is tested without a window. `rows` are the kinds of this question's own History rows, newest first (a help session has no row of
/// its own).
public static class StartNudge
{
    public sealed record Line(SessionKind Kind, string Lead, string Next)
    {
        public string Text => Lead + " " + Next;
    }

    /// A coding, SQL or Build question: first match wins.
    public static Line? Next(QuestionStatus status, List<SessionKind> rows, Func<SessionKind, bool> supports)
    {
        if (status == QuestionStatus.Solved && !rows.Contains(SessionKind.Interview) && supports(SessionKind.Interview))
        {
            return new Line(SessionKind.Interview, "Solved on your own.", "Next: try it as an interview.");
        }
        if (rows.Count > 0 && rows[0] == SessionKind.Learn && status != QuestionStatus.Solved && supports(SessionKind.Practice))
        {
            return new Line(SessionKind.Practice, "You learned this.", "Next: practice it on your own.");
        }
        if (status == QuestionStatus.SolvedWithHelp && supports(SessionKind.Practice))
        {
            return new Line(SessionKind.Practice, "Solved with help.", "Next: solve it on your own.");
        }
        if (status == QuestionStatus.Attempted && !rows.Contains(SessionKind.Learn) && supports(SessionKind.Learn))
        {
            return new Line(SessionKind.Learn, "Tried, not solved yet.", "Next: learn it with a mentor.");
        }
        return null;
    }

    /// A system design question has no marks: a lesson done and no interview yet.
    public static Line? NextOnDesign(List<SessionKind> rows, Func<SessionKind, bool> supports)
    {
        if (!rows.Contains(SessionKind.Learn) || rows.Contains(SessionKind.Interview) || !supports(SessionKind.Interview)) return null;
        return new Line(SessionKind.Interview, "You learned this.", "Next: try it as an interview.");
    }
}
