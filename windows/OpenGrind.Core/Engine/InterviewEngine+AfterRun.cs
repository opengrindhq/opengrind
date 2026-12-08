namespace OpenGrind.Core;

/// Learn's answer to a code run. A mentor reacts to a run: on a full pass a short word and
/// the lesson's next step, on a failure a pointer to what failed, or their own run put up on the board when the page holds it. The engine asks for that reply at the first opening after the run is told, unless the learner is writing a
/// reply or has gone back to their code; then it rides on their next turn instead. An interview watches runs in silence.
public sealed partial class InterviewEngine
{
    /// Swift's `RunReaction`: C# can't give the type the name of the field that holds it (`RunReaction`).
    internal sealed record RunReactionType
    {
        /// Which code run this answers: each run told gets the next number (`runReactionsMade`).
        public int Id { get; set; }
        /// When the run was told.
        public double At { get; set; }
        public bool Passed { get; set; }
        /// The engine has asked for the reply once by itself; it is not asked for again.
        public bool Asked { get; set; } = false;

        public RunReactionType(int id, double at, bool passed, bool asked = false)
        {
            Id = id; At = at; Passed = passed; Asked = asked;
        }
    }

    /// How long after the last edit to an unsent reply the learner still counts as writing one. The room reports an edit at most
    /// every 5 s (`draftActivity`).
    internal const double DraftingFor = 6;

    /// A code run was told to the models: a lesson owes it a reply. A run that opened a Build stage has its own directive, and a
    /// run that never ran owes nothing.
    internal void AwaitReaction(RunResult result, bool openedStage)
    {
        // A newer run of theirs is already under way: this one is old news by the time anyone could answer it.
        if (!Teaching || result.IsRunnerFailure || openedStage || OwnRunsInFlight != 0)
        {
            RunReaction = null;
            return;
        }
        RunReactionsMade += 1;
        RunReaction = new RunReactionType(id: RunReactionsMade, at: Elapsed, passed: result.PassedEveryTest);
    }

    /// The directive a turn carries while the run is unanswered: their own run is offered while the page holds one of this code
    /// run's that no report has shown on the board.
    internal Directive? RunReactionDirective
    {
        get
        {
            if (RunReaction is not { } r) return null;
            if (r.Passed) return new Directive.RanTests(true, false, r.Id);
            return new Directive.RanTests(false, YoursHeld is not null && YoursShownGeneration != YoursGeneration, r.Id);
        }
    }

    /// At an opening after an unanswered run, the teacher answers it, once. Not while they write a reply (that turn will carry
    /// it) and not once they are back in their code since the run.
    internal void CheckRunReaction()
    {
        if (RunReaction is not { } r || r.Asked || !IsOpening) return;
        if (LastDraftedAt is { } drafted && Elapsed - drafted < DraftingFor) return;
        if (LastTypedAt is { } typed && typed > r.At) return;
        r.Asked = true;
        RunReaction = r;
        LastProactiveAt = Elapsed;
        StartRun(RunTrigger.AfterRun);
    }

    /// A reply that carried the run's directive was heard, or answered `[WAIT]`: that run is answered. A later run's reaction stays.
    internal void RunAnswered(List<Directive> directives)
    {
        if (RunReaction?.Id is not { } current) return;
        foreach (var d in directives)
        {
            if (d is Directive.RanTests ran && ran.Run == current) RunReaction = null;
        }
    }

    /// A new run of theirs started: the reaction to the one before is superseded, and a reply to it that hasn't said a word yet is
    /// dropped, so the teacher never speaks about the old run while the new one runs. The new run brings its own when it is told.
    internal void SupersedeRunReaction()
    {
        RunReaction = null;
        if (Run is { } r && r.Trigger == RunTrigger.AfterRun && r.UtteranceID is null) CancelRun(r, restore: !r.Speculative);
    }

    /// A page report: a run of theirs on the board is seen.
    internal void NoteYoursShown(BoardReport report)
    {
        if (report.Run is { } run && run.Solution == "yours") YoursShownGeneration = YoursGeneration;
    }

    /// Their code changed away from the code the page's run of theirs came from: the page lets go of it and takes it off the
    /// board, and the models stop hearing of it. A recording still in flight is dropped when it lands.
    internal void ForgetYours(string because)
    {
        var reason = because;
        YoursCode = null;
        YoursGeneration += 1;
        YoursLine = null;
        YoursHeld = null;
        if (BoardPage is not { } page) return;
        LogGuard("the learner's run let go: " + reason);
        OnYoursChain(async () =>
        {
            var answer = await page(new BoardRequest.OpType.Forget());
            if (answer?.Report is { } report) await BoardReport(report);
        });
    }
}
