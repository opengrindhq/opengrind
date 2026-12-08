namespace OpenGrind.Core;

/// When the thinker runs, as a pure value: the engine says what happened and asks
/// whether to run now, so a real session's trigger times can be replayed through the same rules
/// (`ThinkerCadenceReplayTests`; the numbers are in docs/mac/modules/core.md § The thinker's cadence).
///
/// - A candidate turn asks for a run `turnDebounce` later (another turn pushes it back), and no
///   sooner than `minTurnInterval` after the previous run of any kind. The first turn after the
///   problem is presented isn't held.
/// - A test run asks for one now; a phase change after `turnDebounce`; a stall now, ahead of
///   anything else. These aren't held: turns waiting for the interval go with them.
/// - An edit asks for one after `codeChangeDebounce` of quiet, if the thinker hasn't seen the code;
///   coding runs at least every `codingPeriod`. A settled whiteboard picture is treated the same
///   way, on its own timer, if the thinker hasn't seen the board.
/// - A quiet check's changed result asks for one now, held like a candidate turn to
///   `minTurnInterval` after the previous run.
/// - With `minRunInterval` set, no run but a stall comes sooner than that after the previous one.
/// - One run in flight. Requests meanwhile wait for it and go out together, with all their reasons.
internal sealed record ThinkerCadence
{
    public ThinkerSchedule Schedule { get; set; }
    public List<ThinkerUpdate.Reason> Reasons { get; private set; } = [];
    public double? DueAt { get; private set; }
    public double LastRunAt { get; private set; } = double.NegativeInfinity;
    public double? CodeChangeDue { get; private set; }
    public double? BoardChangeDue { get; private set; }
    /// Runs that included a candidate turn.
    public int TurnRuns { get; private set; } = 0;

    public ThinkerCadence(ThinkerSchedule schedule) { Schedule = schedule; }

    public abstract record Decision
    {
        private Decision() { }

        /// Run now, for these reasons.
        public sealed record Run(List<ThinkerUpdate.Reason> Reasons) : Decision
        {
            /// Swift's synthesized `==`: the reasons by content.
            public bool Equals(Run? other) => other is not null && Reasons.SequenceEqual(other.Reasons);

            public override int GetHashCode() => HashCode.Combine(Reasons.Count);
        }
        /// Nothing yet; check again at this time.
        public sealed record Wait(double Until) : Decision;
        public sealed record Idle : Decision;
    }

    /// Asks for a run `delay` seconds after `now`; returns when it is due. A later request
    /// pushes an earlier one back (debounce), except that a stall keeps the earliest time.
    public double Request(ThinkerUpdate.Reason reason, double at, double delay)
    {
        var now = at;
        if (!Reasons.Contains(reason)) Reasons.Add(reason);
        var due = now + delay;
        if (reason == ThinkerUpdate.Reason.Stall)
        {
            DueAt = Math.Min(DueAt ?? due, due);
        }
        else if (!Reasons.Contains(ThinkerUpdate.Reason.Stall) || DueAt is null)
        {
            DueAt = due;
        }
        return DueAt ?? due;
    }

    /// The editor changed at `now`; returns when the quiet period ends.
    public double CodeChanged(double at)
    {
        var due = at + Schedule.CodeChangeDebounce;
        CodeChangeDue = due;
        return due;
    }

    /// The whiteboard settled into a new picture at `now`; returns when the quiet period ends.
    /// Pictures arrive only after the board has been still for a moment, but a candidate who
    /// draws, pauses and draws again sends several: the thinker sees the last.
    public double BoardChanged(double at)
    {
        var due = at + Schedule.CodeChangeDebounce;
        BoardChangeDue = due;
        return due;
    }

    /// - Parameters:
    ///   - inFlight: a thinker run hasn't answered yet.
    ///   - codeUnsent: the editor holds code the thinker hasn't seen.
    ///   - boardUnsent: the whiteboard has changed since the thinker last saw it.
    public Decision Check(double at, bool inFlight, Phase phase, bool codeUnsent, bool boardUnsent = false)
    {
        var now = at;
        if (CodeChangeDue is { } codeDue && now >= codeDue)
        {
            CodeChangeDue = null;
            if (codeUnsent) Request(ThinkerUpdate.Reason.CodeChanged, now, 0);
        }
        if (BoardChangeDue is { } boardDue && now >= boardDue)
        {
            BoardChangeDue = null;
            if (boardUnsent) Request(ThinkerUpdate.Reason.BoardChanged, now, 0);
        }
        if (phase == Phase.Coding && DueAt is null && !inFlight && now - LastRunAt >= Schedule.CodingPeriod)
        {
            Request(ThinkerUpdate.Reason.Periodic, now, 0);
        }
        if (DueAt is not { } due || inFlight) return new Decision.Idle();
        if (now < due) return new Decision.Wait(due);
        // A floor under every run but a stall (a Codebase interview's): its work log asks for a run on every
        // prompt, paste and run, and the requests that wait go out together.
        if (Schedule.MinRunInterval > 0 && !Reasons.Contains(ThinkerUpdate.Reason.Stall) && now < LastRunAt + Schedule.MinRunInterval)
        {
            return new Decision.Wait(LastRunAt + Schedule.MinRunInterval);
        }
        if (TurnRuns > 0 && Reasons.All(r => r == ThinkerUpdate.Reason.CandidateTurn) && now < LastRunAt + Schedule.MinTurnInterval)
        {
            return new Decision.Wait(LastRunAt + Schedule.MinTurnInterval);
        }
        // A quiet check's result is held the same way, from the very first run: it comes from typing
        // that stopped, and wakes left unspaced would follow every pause in their coding.
        if (Reasons.Contains(ThinkerUpdate.Reason.QuietCheck)
            && Reasons.All(r => r == ThinkerUpdate.Reason.CandidateTurn || r == ThinkerUpdate.Reason.QuietCheck)
            && now < LastRunAt + Schedule.MinTurnInterval)
        {
            return new Decision.Wait(LastRunAt + Schedule.MinTurnInterval);
        }
        var ran = Reasons;
        Reasons = [];
        DueAt = null;
        LastRunAt = now;
        if (ran.Contains(ThinkerUpdate.Reason.CandidateTurn)) TurnRuns += 1;
        return new Decision.Run(ran);
    }
}
