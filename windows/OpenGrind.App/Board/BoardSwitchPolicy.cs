namespace OpenGrind.App;

/// Whether the interviewer's drawing takes the candidate to the board. Only a board that isn't on screen asks the question: the
/// code's tab shown in tabs (a split shows both panes). It is shown when the candidate isn't typing, or hasn't written anything yet; while they
/// type, the mention waits for their next pause. Learn opens on the board and its teacher draws on most turns, so it waits for the pause too:
/// yanked on every drawing, a learner writing code would lose the line they were on. While a lesson's code step has the teacher's code on
/// screen the learner is reading it as it is explained, so a drawing is only mentioned: they look when they want.
public static class BoardSwitchPolicy
{
    /// No edit for this long is a pause. The editor reports an edit 300 ms after the last key and at least every 2 s while keys keep coming, so
    /// 4 s is a stop, not a gap between words.
    public const double Pause = 4;
    /// How long "Back to code Ctrl+1" stays at the board's foot after the board was shown for a drawing, unless the code is shown sooner.
    public const double BackToCodeFor = 10;

    public abstract record Decision
    {
        private Decision() { }
        /// The board is on screen already: nothing to do.
        public sealed record Stay : Decision;
        public sealed record ShowBoard : Decision;
        /// The candidate is typing: the mention now, the board when the pause would end (if no edit comes before then).
        public sealed record WaitUntil(DateTimeOffset Date) : Decision;
        /// The code step's code is on screen: the mention, and no switch.
        public sealed record Mention : Decision;
    }

    /// `codeStep` is that a walkthrough's code step has the teacher's code on screen; `lastEdit` is when the editor last reported an edit (null
    /// before the first one); `onlyStarter` is that the editor holds just the starter code.
    public static Decision Decide(bool boardOnScreen, bool codeStep, DateTimeOffset? lastEdit, bool onlyStarter, DateTimeOffset now)
    {
        if (boardOnScreen) return new Decision.Stay();
        if (codeStep) return new Decision.Mention();
        if (onlyStarter || lastEdit is not { } edit) return new Decision.ShowBoard();
        var pauseEnds = edit.AddSeconds(Pause);
        return now >= pauseEnds ? new Decision.ShowBoard() : new Decision.WaitUntil(pauseEnds);
    }
}
