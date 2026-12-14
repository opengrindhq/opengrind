using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// When the engine refuses a phase change the talker asks for (a phase
/// change and the clock). A `[TO_*]` or `[END]` tag is a request: *when* to move on is the model's
/// judgment, but a request that contradicts the clock or the candidate's progress is refused,
/// whatever model is plugged in.
public sealed record PhaseGuardSettings
{
    /// Off: only the structural rules apply (forward only, not from the intro, no skipping
    /// coding while more than the forced-follow-ups time is left, `[END]` from follow-ups on).
    /// For a scripted talker that follows its script whatever the candidate does (the demo).
    public bool Enabled { get; set; } = true;
    /// `[TO_CODING]` needs this many words of the candidate's own statements since the problem
    /// was presented: questions and bare acknowledgements ("Okay, got it.") don't count. About
    /// a sentence or two of their own on how they'd solve it.
    public int MinApproachWords { get; set; } = 15;
    /// Lines of their own code (beyond the starter's scaffolding) that mean they're already
    /// coding; `[TO_CODING]` then follows them.
    public int CodingLines { get; set; } = 2;
    /// `[TO_FOLLOWUPS]` is refused while more than this share of the plan's coding and testing
    /// time is still ahead of the follow-up window, unless the code is shown to work.
    public double FollowUpsAfterShare { get; set; } = 0.5;
    /// An early finisher keeps getting follow-ups until this share of the interview has passed.
    public double EarliestCloseShare { get; set; } = 2.0 / 3.0;
    /// The candidate says the code is finished ("I'm done", "I think it works"). Each phrase has
    /// to make up a clause of its own (`PhaseGuards.ClausePhrases`): "for the first example that
    /// should work, but the hidden case fails" says nothing of the kind.
    public List<string> DonePhrases { get; set; } = [.. DefaultDonePhrases];
    /// The candidate wants to end the interview ("can we end the interview?", "I have to leave").
    /// Matched the same way, and stricter still: a false positive lifts the guards on `[END]` and
    /// `[TO_WRAPUP]`, so "I want to stop when the two pointers cross" must not count.
    public List<string> StopPhrases { get; set; } = [.. DefaultStopPhrases];
    /// A lesson only: the learner says goodbye or that they're stopping ("Bye for now", "I think I need to stop here"). It lets
    /// a lesson's `[END]` through. Not in an interview, where "stop here" can pause a trace.
    public List<string> GoodbyePhrases { get; set; } = [.. DefaultGoodbyePhrases];

    public static readonly List<string> DefaultGoodbyePhrases =
    [
        "bye", "bye bye", "bye for now", "goodbye", "good bye", "see you", "see you next time", "see you later",
        "talk to you later", "until next time", "i need to stop here", "i have to stop here", "i'll stop here",
        "i will stop here", "i'll stop there",
        "i think i need to stop here", "i think i'll stop here", "that's enough for today", "that's enough for now",
        "that's all for now", "let's pick this up next time", "let's pick it up next time",
        "we ran out of time", "ran out of time", "pick up next time", "pick it up next time", "pick that up next time",
        "to pick up next time", "leave the rest for next time", "let's wrap up", "let's wrap up here", "i'd like to wrap up",
        "i'm fine to wrap up", "i'm happy to wrap up", "i'm ready to wrap up", "i'm good to wrap up", "i'm okay to wrap up",
    ];

    /// About their code, not an answer to the interviewer: "That works." and "That should work."
    /// also answer "Could you assume k is positive?", so they aren't here.
    public static readonly List<string> DefaultDonePhrases =
    [
        "i'm done", "i am done", "i'm all done", "all done", "i think i'm done", "i think i am done", "i'm done here",
        "i think i'm done here", "i'm finished", "i am finished", "i think i'm finished", "i've finished",
        "i have finished", "i'm done coding", "done coding", "finished coding", "i'm done with the code",
        "i'm done with the coding", "that's my solution", "that's my final solution", "that's my final answer",
        "this is my solution", "this is my final solution", "it works", "this works", "i think it works",
        "i think this works", "i think that works", "it should work", "this should work", "i think it should work",
        "that should be it", "it looks correct", "this looks correct", "the code looks correct", "i think it's correct",
        "i think this is correct", "i think the code is correct", "it's done", "it's finished", "the code is done",
        "the code is finished", "i'm happy with it", "i'm happy with this", "i'm happy with the code",
        "i'm ready to test", "i'm ready to test it", "i'm ready for testing",
    ];

    /// Ending the interview or the call, stopping for the day, or having to leave. "Can we stop
    /// here?" isn't one: in coding and testing it is how a trace pauses ("can we stop here? the
    /// rest is the same"), and a weak talker that took it for the end would be believed. A
    /// candidate who does mean it says so when the interviewer checks, or presses End.
    public static readonly List<string> DefaultStopPhrases = MakeDefaultStopPhrases();

    private static List<string> MakeDefaultStopPhrases()
    {
        string[] asks = ["can we", "could we", "may we", "let's", "let us", "is it okay if we", "would it be okay if we",
                         "do you mind if we", "would you mind if we"];
        // Not a bare "wrap up": "let's wrap up" can close a trace as easily as the interview.
        string[] today = ["stop for today", "stop here for today", "end for today", "end it for today", "finish for today",
                          "call it a day"];
        string[] ending = ["stop the interview", "end the interview", "finish the interview", "end this interview",
                           "stop this interview", "end the call", "stop the call", "end this call", "leave the call",
                           "leave the interview", "wrap up the interview", "end the session", "stop the session",
                           "finish the session", "end this session", "stop this session"];
        var interview = ending.Concat(ending.Select(e => e + " here")).ToList();
        string[] wants = ["can i", "could i", "i'd like to", "i would like to", "i want to", "i need to", "i have to",
                          "we should", "we can"];
        string[] leaving = ["i have to", "i need to", "i've got to", "i got to", "i gotta", "i must", "i'll have to",
                            "i'm going to have to", "i'm gonna have to"];
        string[] leave = ["leave", "go", "drop off", "hop off", "head out", "log off", "jump off"];
        var all = asks.SelectMany(a => today.Concat(interview).Select(x => a + " " + x)).ToList();
        all.AddRange(wants.SelectMany(w => interview.Select(x => w + " " + x)).Concat(interview));
        all.AddRange(leaving.SelectMany(l => leave.Select(x => l + " " + x)));
        all.AddRange(["that's all for today", "that's it for today", "call it a day", "that's all i have time for"]);
        return all;
    }

    public PhaseGuardSettings() { }

    /// Swift's synthesized `==`: the phrase lists by content.
    public bool Equals(PhaseGuardSettings? other) =>
        other is not null && Enabled == other.Enabled && MinApproachWords == other.MinApproachWords && CodingLines == other.CodingLines
        && FollowUpsAfterShare == other.FollowUpsAfterShare && EarliestCloseShare == other.EarliestCloseShare
        && DonePhrases.SequenceEqual(other.DonePhrases) && StopPhrases.SequenceEqual(other.StopPhrases)
        && GoodbyePhrases.SequenceEqual(other.GoodbyePhrases);

    public override int GetHashCode() => HashCode.Combine(Enabled, MinApproachWords, CodingLines, FollowUpsAfterShare, EarliestCloseShare);
}

/// What the guards know when a request arrives: the clock, the plan and the candidate's
/// progress, all computed by the engine from facts (no model output).
internal sealed record PhaseFacts
{
    public Phase Phase { get; set; }
    public double Elapsed { get; set; }
    public double Total { get; set; }
    public double PhaseStartedAt { get; set; }
    /// The time plan, scaled to the interview's length (minutes per phase).
    public TimePlan Plan { get; set; }
    /// The hard limits, scaled to the interview's length (seconds left).
    public TimeLimitSettings TimeLimits { get; set; }
    /// Words of the candidate's own statements since the problem was presented, before coding.
    public int ApproachWords { get; set; } = 0;
    /// Lines of their own code in the editor (`OwnCode`).
    public int CodeLinesWritten { get; set; } = 0;
    public RunResult? LastRun { get; set; }
    /// The last run was of the code that is in the editor now.
    public bool LastRunIsOfCurrentCode { get; set; } = false;
    /// The candidate has said the code is finished (from coding on), and hasn't changed it since.
    public bool SaidDone { get; set; } = false;
    /// Candidate turns during testing, the one being answered included.
    public int TestingTurns { get; set; } = 0;
    /// The candidate's latest words ask to end the interview.
    public bool AskedToStop { get; set; } = false;
    /// A lesson: the learner's latest words say goodbye or that they're stopping (`GoodbyePhrases`).
    public bool SaidGoodbye { get; set; } = false;
    public bool TimeUp { get; set; } = false;
    /// Learn: nothing is decided by the clock. Moves follow the work alone, and closing is
    /// open from follow-ups on (`PhaseGuards.verdict`).
    public bool Untimed { get; set; } = false;
    /// Help on a card or a story: no code, no tests and no board, so nothing to wait for before closing (`PhaseGuards.untimedVerdict`).
    public bool TalkOnly { get; set; } = false;
    /// Help: the teacher was asked for, and leaves when they say so, at any stage after the opening (`PhaseGuards.verdict`).
    public bool Helping { get; set; } = false;
    /// System design: the board stands in for the code, and nothing runs (`PhaseGuards.designVerdict`).
    public bool Designing { get; set; } = false;
    /// System design: they have drawn something.
    public bool HasDrawn { get; set; } = false;
    /// A walkthrough: the lesson's steps move the stage, not the tags (`PhaseGuards.walkVerdict`).
    public bool Walking { get; set; } = false;
    /// A walkthrough: the recap has been heard, or the reply being judged opens it.
    public bool AtRecap { get; set; } = false;

    public PhaseFacts(
        Phase phase, double elapsed, double total, double phaseStartedAt, TimePlan plan, TimeLimitSettings timeLimits,
        int approachWords = 0, int codeLinesWritten = 0, RunResult? lastRun = null, bool lastRunIsOfCurrentCode = false,
        bool saidDone = false, int testingTurns = 0, bool askedToStop = false, bool saidGoodbye = false, bool timeUp = false, bool untimed = false,
        bool talkOnly = false, bool helping = false, bool designing = false, bool hasDrawn = false,
        bool walking = false, bool atRecap = false)
    {
        Phase = phase; Elapsed = elapsed; Total = total; PhaseStartedAt = phaseStartedAt; Plan = plan; TimeLimits = timeLimits;
        ApproachWords = approachWords; CodeLinesWritten = codeLinesWritten; LastRun = lastRun;
        LastRunIsOfCurrentCode = lastRunIsOfCurrentCode; SaidDone = saidDone; TestingTurns = testingTurns;
        AskedToStop = askedToStop; SaidGoodbye = saidGoodbye; TimeUp = timeUp; Untimed = untimed; TalkOnly = talkOnly; Helping = helping;
        Designing = designing; HasDrawn = hasDrawn; Walking = walking; AtRecap = atRecap;
    }

    public double Left => Total - Elapsed;
    /// A run of the code in the editor now didn't pass. A runner failure says nothing about
    /// the code, so it doesn't count.
    public bool CurrentCodeFails
    {
        get
        {
            if (!(LastRunIsOfCurrentCode && LastRun is { } run)) return false;
            return !run.PassedEveryTest && run.Status != RunResult.StatusType.Unavailable && run.Status != RunResult.StatusType.InternalError;
        }
    }
    public double PhaseElapsed => Elapsed - PhaseStartedAt;
    public double Budget(Phase phase) => Plan.Minutes(phase) * 60;
    /// The planned follow-up and wrap-up time at the end of the interview.
    public double ClosingWindow => Budget(Phase.FollowUps) + Budget(Phase.WrapUp);
}

/// The engine's answer to a phase request.
internal abstract record PhaseVerdict
{
    private PhaseVerdict() { }

    public sealed record Accept : PhaseVerdict;
    /// Not a move at all (the current phase again, backwards, or during the intro): dropped
    /// without comment, and the rest of the reply is spoken.
    public sealed record Ignore : PhaseVerdict;
    /// Too early: the phase stays, and the talker is told why.
    public sealed record Refuse(string Reason) : PhaseVerdict;
}

/// The rules themselves, as a pure value so every threshold is unit-tested on its own.
internal sealed record PhaseGuards
{
    public PhaseGuardSettings Settings { get; }
    private readonly ClausePhrases done;
    private readonly ClausePhrases stop;
    private readonly ClausePhrases goodbye;
    /// The interviewer's and candidate's names, which are small talk too ("Hi Sam, I'm Alex.").
    private readonly HashSet<string> names;

    public PhaseGuards(PhaseGuardSettings settings, IEnumerable<string>? names = null)
    {
        Settings = settings;
        done = new ClausePhrases(settings.DonePhrases, contrastVoids: true, questionsCount: false);
        stop = new ClausePhrases(settings.StopPhrases, contrastVoids: false, questionsCount: true);
        goodbye = new ClausePhrases(settings.GoodbyePhrases, contrastVoids: true, questionsCount: false);
        this.names = (names ?? []).SelectMany(n => n.ToLowerInvariant().SpokenWords).ToHashSet();
    }

    public PhaseVerdict Verdict(ControlTag tag, PhaseFacts f)
    {
        // A move or [END] opening the greeting is a slip, and the model's next words are often it
        // correcting itself out loud ("No. Intro phase: stay in intro."). Refusing drops the reply
        // and asks once more; ignoring it would let the correction be spoken (18 Nov trial).
        if (f.Phase == Phase.Intro && (tag.TargetPhase is not null || tag == ControlTag.End)) return new PhaseVerdict.Refuse(StillOpening);
        if (!(f.Phase >= Phase.Clarify && f.Phase < Phase.Ended)) return new PhaseVerdict.Ignore();
        // Help has no work to judge before it lets them go: an opening [END] closes the session at any stage.
        if (f.Helping && tag == ControlTag.End) return new PhaseVerdict.Accept();
        if (f.Walking) return WalkVerdict(tag, f);
        if (f.Designing) return DesignVerdict(tag, f);
        if (f.Untimed) return UntimedVerdict(tag, f);
        if (tag == ControlTag.End) return EndVerdict(f);
        if (tag.TargetPhase is not { } target) return new PhaseVerdict.Ignore();
        if (!(target > f.Phase)) return new PhaseVerdict.Ignore();
        // Structural, guards or not: coding can't be skipped while there is time to do it. Code
        // written during the approach is coding done early, not skipped.
        if (f.Phase < Phase.Coding && target > Phase.Coding && f.Left > f.TimeLimits.ForceFollowUpsAt
            && f.CodeLinesWritten < Settings.CodingLines
            && !(Settings.Enabled && target == Phase.WrapUp && f.AskedToStop))
        {
            return new PhaseVerdict.Refuse("they haven't written the code yet");
        }
        if (!Settings.Enabled) return new PhaseVerdict.Accept();
        switch (target)
        {
            case Phase.Coding:
                // Worded so it can't contradict the transcript: the count misses some ways of
                // describing an approach, and a good model told "they haven't said how they'd solve
                // it" right after they did would ask for what it was just given.
                return CodingAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse(ApproachNotTalkedThrough);
            case Phase.Testing:
                return TestingAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse("there's no code in the editor yet");
            case Phase.FollowUps:
                return FollowUpsAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse($"{Clock(f.Left)} are left and {RunState(f)}");
            case Phase.WrapUp:
                return ClosingAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse($"{Clock(f.Left)} are left, which is too early to close");
            default:
                return new PhaseVerdict.Accept();
        }
    }

    /// Learn's rules: the same evidence of work as an interview's, without the clock. Coding
    /// can be skipped only when the learner asks to stop; follow-ups open once the code works or
    /// they say it's done; closing (and `[END]`) opens from follow-ups on, or when they ask to
    /// stop. Nothing is timed, so nothing is refused for being early on the clock.
    private PhaseVerdict UntimedVerdict(ControlTag tag, PhaseFacts f)
    {
        // A card or a story has no work to judge: when they are done with the teacher, closing is theirs to ask for.
        if (f.TalkOnly && (tag == ControlTag.End || (tag == ControlTag.ToWrapUp && f.Phase < Phase.WrapUp))) return new PhaseVerdict.Accept();
        if (tag == ControlTag.End)
        {
            if (f.Phase >= Phase.FollowUps || f.AskedToStop) return new PhaseVerdict.Accept();
            return new PhaseVerdict.Refuse(NotFinished);
        }
        if (tag.TargetPhase is not { } target) return new PhaseVerdict.Ignore();
        if (!(target > f.Phase)) return new PhaseVerdict.Ignore();
        if (f.Phase < Phase.Coding && target > Phase.Coding && f.CodeLinesWritten < Settings.CodingLines
            && !(target == Phase.WrapUp && f.AskedToStop))
        {
            return new PhaseVerdict.Refuse("they haven't written the code yet");
        }
        if (!Settings.Enabled) return new PhaseVerdict.Accept();
        switch (target)
        {
            case Phase.Coding:
                return CodingAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse(ApproachNotTalkedThrough);
            case Phase.Testing:
                return TestingAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse("there's no code in the editor yet");
            case Phase.FollowUps:
                return FollowUpsAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse(RunState(f));
            case Phase.WrapUp:
                return ClosingAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse(NotFinished);
            default:
                return new PhaseVerdict.Accept();
        }
    }

    /// System design: the same evidence of work, with the board in place of the code. The first
    /// picture can't be skipped while there's time for it, the deep dive needs something to go deep
    /// on, and trade-offs open once the deep dive has had a real go or the clock says so. In Learn
    /// nothing is decided by the clock.
    private PhaseVerdict DesignVerdict(ControlTag tag, PhaseFacts f)
    {
        if (tag == ControlTag.End)
        {
            if (f.Untimed) return f.Phase >= Phase.FollowUps || f.AskedToStop ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse(DesignNotFinished);
            return EndVerdict(f);
        }
        if (!(tag.TargetPhase is { } target && target > f.Phase)) return new PhaseVerdict.Ignore();
        if (f.Phase < Phase.Coding && target > Phase.Coding && !DesignDescribed(f) && (f.Untimed || f.Left > f.TimeLimits.ForceFollowUpsAt)
            && !(target == Phase.WrapUp && f.AskedToStop))
        {
            return new PhaseVerdict.Refuse("they haven't drawn or described a design yet");
        }
        if (!Settings.Enabled) return new PhaseVerdict.Accept();
        switch (target)
        {
            case Phase.Coding:
                return DesignStartAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse(RequirementsNotTalkedThrough);
            case Phase.Testing:
                return DeepDiveAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse("they haven't drawn or described a design yet");
            case Phase.FollowUps:
                return TradeoffsAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse("the deep dive has only just started");
            case Phase.WrapUp:
                return ClosingAllowed(f)
                    ? new PhaseVerdict.Accept()
                    : new PhaseVerdict.Refuse(f.Untimed ? DesignNotFinished : $"{Clock(f.Left)} are left, which is too early to close");
            default:
                return new PhaseVerdict.Accept();
        }
    }

    /// A walkthrough's rules: the step in code is the stage, so a move tag is refused. `[END]` closes the lesson once its
    /// recap is reached, or when they ask to stop.
    private PhaseVerdict WalkVerdict(ControlTag tag, PhaseFacts f)
    {
        if (tag == ControlTag.End) return f.AtRecap || f.AskedToStop || f.SaidGoodbye ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse(LessonNotOver);
        return tag.TargetPhase is null ? new PhaseVerdict.Ignore() : new PhaseVerdict.Refuse(WalkMovesBySteps);
    }

    internal const string LessonNotOver = "the lesson isn't over: it hasn't reached its recap, and they haven't asked to stop or said "
        + "goodbye. Carry on with the lesson; don't ask them where to go next";
    internal const string WalkMovesBySteps = "a walkthrough moves by its steps, not by stages: open a new step with its step tag instead";

    internal const string DesignNotFinished = "they haven't finished the design yet (a whole picture, or asking to stop)";
    internal const string RequirementsNotTalkedThrough = "they haven't talked through what it must do yet";

    /// They have drawn something, or said enough in their own words to count as a design.
    public bool DesignDescribed(PhaseFacts f) =>
        f.HasDrawn || f.ApproachWords >= Settings.MinApproachWords * 2;

    public bool DesignStartAllowed(PhaseFacts f)
    {
        var words = f.ApproachWords >= Settings.MinApproachWords || f.HasDrawn;
        if (f.Untimed) return words;
        return words || (f.Phase == Phase.Approach && f.PhaseElapsed > f.Budget(Phase.Approach)) || f.Left <= f.TimeLimits.WarnAt;
    }

    public bool DeepDiveAllowed(PhaseFacts f)
    {
        if (f.Untimed) return DesignDescribed(f);
        return DesignDescribed(f) || (f.Phase == Phase.Coding && f.PhaseElapsed > f.Budget(Phase.Coding)) || f.Left <= f.TimeLimits.ForceFollowUpsAt;
    }

    /// How many turns of theirs count as a real go at the deep dive.
    internal const int DeepDiveTurns = 4;

    /// A real go at the deep dive is its turns and, timed, half its time: a strong candidate's four quick turns took an interview
    /// to trade-offs with twenty minutes left, and they ran out of things to ask (13 Dec).
    public bool TradeoffsAllowed(PhaseFacts f)
    {
        var turns = f.TestingTurns >= DeepDiveTurns;
        if (f.Untimed) return turns || f.AskedToStop;
        var deepDiveHad = f.Phase != Phase.Testing || f.PhaseElapsed >= f.Budget(Phase.Testing) / 2;
        return (turns && deepDiveHad) || f.AskedToStop || f.TimeUp || f.Elapsed >= FollowUpsOpenAt(f);
    }

    /// Why Learn refuses an early close.
    internal const string NotFinished = "they haven't finished the problem yet (code that works, or asking to stop)";

    /// `[END]`: always in wrap-up and once time is up; before that only when closing is
    /// allowed from follow-ups on, or when the candidate asked to stop.
    private PhaseVerdict EndVerdict(PhaseFacts f)
    {
        if (f.Phase == Phase.WrapUp || f.TimeUp || f.Left <= f.Budget(Phase.WrapUp)) return new PhaseVerdict.Accept();
        if (!Settings.Enabled)
        {
            return f.Phase >= Phase.FollowUps ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse($"the interview isn't over: {Clock(f.Left)} are left");
        }
        if (f.AskedToStop) return new PhaseVerdict.Accept();
        if (f.Phase < Phase.FollowUps) return new PhaseVerdict.Refuse($"the interview isn't over: {Clock(f.Left)} are left");
        return ClosingAllowed(f) ? new PhaseVerdict.Accept() : new PhaseVerdict.Refuse($"{Clock(f.Left)} are left, which is too early to close");
    }

    /// They've described an approach, or they're already writing code, or the engine itself
    /// is asking for the move (the approach is over budget, or the time warning is due).
    public bool CodingAllowed(PhaseFacts f)
    {
        var words = f.ApproachWords >= Settings.MinApproachWords || f.CodeLinesWritten >= Settings.CodingLines;
        if (f.Untimed) return words;
        return words || (f.Phase == Phase.Approach && f.PhaseElapsed > f.Budget(Phase.Approach)) || f.Left <= f.TimeLimits.WarnAt;
    }

    /// There is code to test, or coding is over budget (its directive asks for the move), or
    /// follow-ups are about to be forced anyway.
    public bool TestingAllowed(PhaseFacts f)
    {
        if (f.Untimed) return f.CodeLinesWritten >= 1;
        return f.CodeLinesWritten >= 1 || (f.Phase == Phase.Coding && f.PhaseElapsed > f.Budget(Phase.Coding))
            || f.Left <= f.TimeLimits.ForceFollowUpsAt;
    }

    /// Follow-ups may start once the code is shown to work, the candidate says it's finished
    /// and has had a turn in testing, or the clock says so.
    public bool FollowUpsAllowed(PhaseFacts f)
    {
        var earned = f.LastRun?.PassedEveryTest == true || DoneStands(f) || f.AskedToStop;
        if (f.Untimed) return earned;
        return earned || f.TimeUp || f.Elapsed >= FollowUpsOpenAt(f);
    }

    /// "I'm done" stands in for a passing run when there's no run of the current code to go by
    /// (they traced it by hand, haven't run it, or the runner failed). It doesn't overrule a run
    /// of that code that failed: the failing case is what testing is for. Said while coding, it
    /// is what starts testing, so it counts once they have had a turn there; an edit withdraws it.
    public bool DoneStands(PhaseFacts f) =>
        f.SaidDone && f.TestingTurns > 0 && !f.CurrentCodeFails;

    /// When the clock alone opens follow-ups: no more than `followUpsAfterShare` of the plan's
    /// coding and testing time is left before the follow-up and wrap-up window.
    public double FollowUpsOpenAt(PhaseFacts f) =>
        f.Total - f.ClosingWindow - Settings.FollowUpsAfterShare * (f.Budget(Phase.Coding) + f.Budget(Phase.Testing));

    /// Wrap-up may come when only the follow-up and wrap-up budgets are left, when the candidate
    /// asked to stop, or once follow-ups have had their time. A design interview's trade-offs are part of the design, not a
    /// coda: there wrap-up comes only with its own budget left (`CloseOpensAt`).
    public bool ClosingAllowed(PhaseFacts f)
    {
        if (f.Untimed) return f.AskedToStop || f.Phase >= Phase.FollowUps || f.LastRun?.PassedEveryTest == true;
        if (f.TimeUp || f.AskedToStop || f.Left <= (f.Designing ? DesignCloseWindow(f) : f.ClosingWindow)) return true;
        return f.Phase >= Phase.FollowUps && f.Elapsed >= CloseOpensAt(f);
    }

    /// A design interview may close in its last five minutes, or its wrap-up's budget when that is more. At wrap-up's budget
    /// alone, interviewers closing with two to six minutes left were refused up to eight times and said a stock line instead of
    /// their goodbye (13 Dec).
    public const double DesignClosesWithin = 300;

    public double DesignCloseWindow(PhaseFacts f) => Math.Max(f.Budget(Phase.WrapUp), DesignClosesWithin);

    /// In follow-ups: the time from which closing is allowed. Follow-ups get at least their
    /// budget, and an early finisher keeps getting them until `earliestCloseShare` of the
    /// interview has passed (never later than the planned follow-up window).
    ///
    /// A design interview keeps its trade-offs until its close window (`designCloseWindow`): a candidate who reached them early was
    /// told "we're about out of time" with 11 minutes left, and another's interview ended at 31 of 45 (13 Dec). The interview's
    /// probes and wrong roads fill the time.
    public double CloseOpensAt(PhaseFacts f)
    {
        if (f.Designing) return f.Total - DesignCloseWindow(f);
        var start = f.Phase == Phase.FollowUps ? f.PhaseStartedAt : f.Elapsed;
        return Math.Min(f.Total - f.ClosingWindow, Math.Max(start + f.Budget(Phase.FollowUps), Settings.EarliestCloseShare * f.Total));
    }

    /// How long the current phase may run before the engine says it's over budget: the plan's
    /// budget, stretched for testing until follow-ups are allowed and for follow-ups until
    /// closing is, so the engine never tells the talker to move on and then refuses the move.
    public double EffectiveBudget(PhaseFacts f)
    {
        var nominal = f.Budget(f.Phase);
        if (!(Settings.Enabled && !f.Untimed)) return nominal;
        switch (f.Phase)
        {
            case Phase.Testing when f.Designing:
                return TradeoffsAllowed(f) ? nominal : Math.Max(nominal, FollowUpsOpenAt(f) - f.PhaseStartedAt);
            case Phase.Testing when !FollowUpsAllowed(f):
                return Math.Max(nominal, FollowUpsOpenAt(f) - f.PhaseStartedAt);
            case Phase.FollowUps:
                return Math.Max(nominal, CloseOpensAt(f) - f.PhaseStartedAt);
            default:
                return nominal;
        }
    }

    /// One line for the talker's live state when the phase's usual next move would be refused
    /// right now, so a good model doesn't ask for it (null when it would be accepted).
    public string? Note(PhaseFacts f)
    {
        if (!Settings.Enabled || f.Walking) return null;
        if (f.Designing) return DesignNote(f);
        if (f.Untimed) return UntimedNote(f);
        Func<double, string> clock = Clock;
        switch (f.Phase)
        {
            case Phase.Clarify or Phase.Approach:
                if (CodingAllowed(f)) return null;
                return "Not yet: [TO_CODING]. The approach hasn't been talked through yet: ask how they'd solve it, or "
                    + "probe the idea they have. It's accepted once they've described it or started writing code.";
            case Phase.Coding:
                if (TestingAllowed(f)) return null;
                return "Not yet: [TO_TESTING]. There's no code in the editor yet.";
            case Phase.Testing:
                if (FollowUpsAllowed(f)) return null;
                return $"Not yet: [TO_FOLLOWUPS]. {RunState(f).CapitalizingFirstLetter()}; it's accepted once every "
                    + "test passes, once they say they're done (unless a run of their current code fails), or from "
                    + $"{clock(FollowUpsOpenAt(f))}.";
            case Phase.FollowUps:
                if (ClosingAllowed(f)) return null;
                return "Not yet: [TO_WRAPUP] or [END]. It's too early to close; keep asking follow-ups (a variant, "
                    + $"a different constraint, scale, trade-offs). Accepted from {clock(CloseOpensAt(f))}, or if they ask to stop.";
            default:
                return null;
        }
    }

    /// System design's "Not yet:" lines.
    private string? DesignNote(PhaseFacts f)
    {
        switch (f.Phase)
        {
            case Phase.Clarify or Phase.Approach:
                if (DesignStartAllowed(f)) return null;
                return "Not yet: [TO_DESIGN]. They haven't talked through what it must do yet: ask what they'd want to pin down.";
            case Phase.Coding:
                if (DeepDiveAllowed(f)) return null;
                return "Not yet: [TO_DEEP_DIVE]. There's no design on the board or in words yet.";
            case Phase.Testing:
                if (TradeoffsAllowed(f)) return null;
                return "Not yet: [TO_TRADEOFFS]. Keep pushing on the design; it's accepted after a few more of their answers"
                    + (f.Untimed ? "." : $", or from {Clock(FollowUpsOpenAt(f))}.");
            case Phase.FollowUps:
                if (ClosingAllowed(f)) return null;
                return "Not yet: [TO_WRAPUP] or [END]. It's too early to close; keep asking what breaks first, a changed "
                    + "constraint, or what they'd build next." + (f.Untimed ? "" : $" Accepted from {Clock(CloseOpensAt(f))}, or if they ask to stop.");
            default:
                return null;
        }
    }

    /// Learn's "Not yet:" lines: the same moves, with no times in them.
    private string? UntimedNote(PhaseFacts f)
    {
        switch (f.Phase)
        {
            case Phase.Clarify or Phase.Approach:
                if (CodingAllowed(f)) return null;
                return "Not yet: [TO_CODING]. They haven't talked through an approach yet: keep building the idea with "
                    + "them. It's accepted once they've described it or started writing code.";
            case Phase.Coding:
                if (TestingAllowed(f)) return null;
                return "Not yet: [TO_TESTING]. There's no code in the editor yet.";
            case Phase.Testing:
                if (FollowUpsAllowed(f)) return null;
                return $"Not yet: [TO_FOLLOWUPS]. {RunState(f).CapitalizingFirstLetter()}; it's accepted once every "
                    + "test passes or they say they're done (unless a run of their current code fails).";
            default:
                return null;
        }
    }

    /// "the last run passed 20 of 23 tests", for refusals.
    internal static string RunState(PhaseFacts f)
    {
        if (f.LastRun is not { } run) return "they haven't run the tests yet";
        switch (run.Status)
        {
            case RunResult.StatusType.CompileError: return $"their last run {new RunWording(run).Verb}";
            case RunResult.StatusType.Unavailable or RunResult.StatusType.InternalError: return "their last run didn't run";
            default: return $"their last run passed {run.PassedCount} of {run.Cases.Count} tests";
        }
    }

    internal static string Clock(double seconds) => DossierRenderer.Clock(Math.Max(0, seconds));

    /// Why `[TO_CODING]` is refused.
    internal const string StillOpening = "this is the opening: greet them and present the problem first";
    internal const string ApproachNotTalkedThrough = "the approach hasn't been talked through yet";

    // MARK: - Reading the candidate's words

    /// The candidate says the code is finished: a done phrase as a clause of its own, not a
    /// question, and not turned by a later "but", "if" or "actually" (`ClausePhrases`).
    public bool SaysDone(string text) => done.IsSaid(text);

    /// The candidate asks to end the interview: a stop phrase as a clause of its own.
    public bool AsksToStop(string text) => stop.IsSaid(text);

    /// A lesson's learner says goodbye or that they're stopping (`GoodbyePhrases`).
    public bool SaysGoodbye(string text) =>
        goodbye.IsSaid(text) || Sentences(text).Any(sentence => sentence.Clauses.Any(clause =>
        {
            var core = Core(clause);
            return GoodbyeEndings.Any(end => core.Count >= end.Length && core.Skip(core.Count - end.Length).SequenceEqual(end));
        }));

    /// A goodbye that ends a longer clause: "Let's leave the viral video as the one to pick up next time." (13 Dec, a learner's
    /// last words, refused as no goodbye). Only endings that close a session; "for next time" alone also defers one topic.
    internal static readonly string[][] GoodbyeEndings = new[] { "pick up next time", "pick it up next time", "pick that up next time", "out of time",
        "i'll stop there", "i'll stop here", "let's stop there", "let's stop here", "we can stop there", "we can stop here", "before we finish" }
        .Select(p => p.Split(' ')).ToArray();

    /// Words of the candidate's own account of how they'd solve it. Counted: statements, the
    /// statement in a tag question ("That's linear, right?"), and a proposal asked as a question
    /// ("Could I keep a set of the values I've seen?"). Not counted: other questions ("Can it be
    /// empty?", "Can I assume it's sorted?"), and sentences made only of acknowledgements and
    /// small talk ("Okay, got it, thanks.", "Nice to meet you too.", "Let me read through the
    /// problem first."). A floor, not a judge: whether the approach holds up is the talker's call.
    internal static int StatementWords(string text, HashSet<string>? names = null)
    {
        names ??= [];
        var count = 0;
        foreach (var s in Sentences(text))
        {
            var words = s.Words;
            if (words.All(w => SmallTalkWords.Contains(w) || names.Contains(w))) continue;
            if (!s.IsQuestion) { count += words.Count; continue; }
            if (s.Clauses.Count > 1 && s.Clauses[^1] is { } tag && TagQuestions.Contains(string.Join(" ", tag)))
            {
                count += words.Count - tag.Count;
                continue;
            }
            if (Proposes(words)) count += words.Count;
        }
        return count;
    }

    /// `statementWords` with this interview's names as small talk. (Swift's instance `statementWords(_:)`: C# can't hold it beside
    /// the static one.)
    public int StatementWordsWithNames(string text) => StatementWords(text, names);

    /// A question that puts forward their own idea ("Could I keep a set…?", "What if I sort it
    /// first?"), not a clarifying question in the same form ("Can I assume it's sorted?", "Can we
    /// have duplicates?", "Should I return -1?") or a request to start ("Can I start coding?").
    internal static bool Proposes(List<string> question)
    {
        var words = StrippingLeadingFillers(question);
        var opener = ProposalOpeners.FirstOrDefault(o => StartsWith(words, o));
        if (opener is null) return false;
        if (words.Count <= opener.Count) return false;
        var next = words[opener.Count];
        return !NonProposalVerbs.Contains(next);
    }

    /// `words.starts(with: prefix)`.
    private static bool StartsWith(List<string> words, List<string> prefix) =>
        words.Count >= prefix.Count && words.Take(prefix.Count).SequenceEqual(prefix);

    /// A sentence of the candidate's, as clauses of lower-cased words.
    internal sealed record Sentence
    {
        public List<List<string>> Clauses { get; set; }
        public bool IsQuestion { get; set; }
        public List<string> Words => Clauses.SelectMany(c => c).ToList();

        public Sentence(List<List<string>> clauses, bool isQuestion)
        {
            Clauses = clauses; IsQuestion = isQuestion;
        }

        /// Swift's synthesized `==`: the clauses by content.
        public bool Equals(Sentence? other) =>
            other is not null && IsQuestion == other.IsQuestion && Clauses.Count == other.Clauses.Count
            && Clauses.Zip(other.Clauses).All(pair => pair.First.SequenceEqual(pair.Second));

        public override int GetHashCode() => HashCode.Combine(IsQuestion, Clauses.Count);
    }

    /// The candidate's words as sentences of clauses. Sentences end at `.`, `!`, `?`, `…` or a
    /// newline; clauses also at `,`, `;`, `:`, a bracket or a dash, and before a conjunction or
    /// a subordinating word (`clauseOpeners`), which opens the next clause. Text without
    /// punctuation (a streaming partial) is one sentence.
    internal static List<Sentence> Sentences(string text)
    {
        var @out = new List<Sentence>();
        var clauses = new List<List<string>>();
        var clause = new List<string>();
        var word = new System.Text.StringBuilder();
        void EndWord()
        {
            if (word.Length == 0) return;
            var w = word.ToString();
            if (ClauseOpeners.Contains(w) && clause.Count > 0)
            {
                clauses.Add(clause);
                clause = [];
            }
            clause.Add(w);
            word.Clear();
        }
        void EndClause()
        {
            EndWord();
            if (clause.Count > 0) clauses.Add(clause);
            clause = [];
        }
        void EndSentence(bool question)
        {
            EndClause();
            if (clauses.Count > 0) @out.Add(new Sentence(clauses, question));
            clauses = [];
        }
        foreach (var ch in Characters.Of(text.ToLowerInvariant()))
        {
            switch (ch)
            {
                case "'" or "’": word.Append('\''); break;
                case var c when Characters.IsLetter(c) || Characters.IsNumber(c): word.Append(c); break;
                case "?": EndSentence(question: true); break;
                case "." or "!" or "…" or "\n": EndSentence(question: false); break;
                case "," or ";" or ":" or "(" or ")" or "—" or "–": EndClause(); break;
                default: EndWord(); break;
            }
        }
        EndSentence(question: false);
        return @out;
    }

    /// The words of a clause without what can come before or after anything ("okay", "so",
    /// "sorry", "and" before; "now", "please", "today" after), so a phrase matches whatever
    /// surrounds it in speech.
    internal static List<string> Core(List<string> clause)
    {
        var words = StrippingLeadingFillers(clause);
        var end = words.Count;
        while (end > 1)
        {
            if (end > 2 && words[end - 2] == "right" && words[end - 1] == "now")
            {
                end -= 2;
            }
            else if (TrailingFillers.Contains(words[end - 1]))
            {
                end -= 1;
            }
            else
            {
                break;
            }
        }
        return words.Take(end).ToList();
    }

    /// The clause without its leading fillers (always keeping one word).
    internal static List<string> StrippingLeadingFillers(List<string> clause)
    {
        var start = 0;
        while (clause.Count - start > 1)
        {
            var filler = LeadingFillers.FirstOrDefault(f => clause.Count - start >= f.Count && clause.Skip(start).Take(f.Count).SequenceEqual(f) && clause.Count - start > f.Count);
            if (filler is null) break;
            start += filler.Count;
        }
        return clause.Skip(start).ToList();
    }

    /// A clause that sets a scene for the rest of its sentence: "once we find a pair, …", "for
    /// the first example, …", "at index three, …". In front of a done or stop phrase it makes
    /// the phrase part of an explanation.
    internal static bool SetsAScene(List<string> clause)
    {
        var first = StrippingLeadingFillers(clause).FirstOrDefault();
        if (first is null) return false;
        return Subordinators.Contains(first) || ScenePrepositions.Contains(first);
    }

    /// A clause that makes the one before it conditional: "…, if k is positive", "…, when the
    /// pointers cross". "If that's okay (with you)" and "if you don't mind" are only politeness.
    internal static bool Qualifies(List<string> clause)
    {
        var first = StrippingLeadingFillers(clause).FirstOrDefault();
        if (first is null || !Subordinators.Contains(first)) return false;
        var polite = first == "if" && clause.Count <= 6 && clause.Any(PoliteWords.Contains);
        return !polite;
    }

    /// A phrase said as what the candidate means rather than inside an explanation. It must
    /// make up a clause of its own (`core`), and nothing in its sentence may set a scene for it
    /// before or qualify it after: "I want to stop when the two pointers cross", "once we find
    /// it, we can stop", "I've got to go through every coin once" and "for the first example
    /// that should work" are all about the algorithm. With `contrastVoids`, a later clause of
    /// the turn that turns on it voids it too: "that should work, but the hidden case fails",
    /// "I'm done. Actually, let me check k equal to zero." Questions count only with
    /// `questionsCount` ("can we end the interview?" asks to stop; "it works?" isn't a claim).
    ///
    /// Rejected: matching the phrase anywhere in the words (the first version). "I have to drop
    /// the leftmost element" asked to stop and "that should work, but…" said the code was done.
    internal sealed record ClausePhrases
    {
        public HashSet<string> Phrases { get; }
        public bool ContrastVoids { get; }
        public bool QuestionsCount { get; }

        public ClausePhrases(List<string> phrases, bool contrastVoids, bool questionsCount)
        {
            // Trimmed like what is said, so "stop for now" in the list matches "stop for now, please".
            Phrases = phrases.Select(p => string.Join(" ", Core(p.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList()))).ToHashSet();
            ContrastVoids = contrastVoids;
            QuestionsCount = questionsCount;
        }

        public bool IsSaid(string text)
        {
            var sentences = Sentences(text);
            for (var s = 0; s < sentences.Count; s++)
            {
                var sentence = sentences[s];
                var clauses = sentence.Clauses;
                for (var c = 0; c < clauses.Count; c++)
                {
                    var clause = clauses[c];
                    // The question mark belongs to the last clause: "I'm done, does that look okay?"
                    // still says they're done.
                    if (!(QuestionsCount || !sentence.IsQuestion || c < clauses.Count - 1)
                        || !Phrases.Contains(string.Join(" ", Core(clause)))) continue;
                    if (clauses.Take(c).Any(SetsAScene)) continue;
                    if (clauses.Skip(c + 1).Any(Qualifies)) continue;
                    if (ContrastVoids)
                    {
                        var later = clauses.Skip(c + 1).Concat(sentences.Skip(s + 1).SelectMany(x => x.Clauses));
                        if (later.Any(TurnsOn)) continue;
                    }
                    return true;
                }
            }
            return false;
        }
    }

    /// A clause that takes back what came before it: "but…", "except…", "actually…", "wait…".
    internal static bool TurnsOn(List<string> clause) =>
        clause.Count > 0 && ContrastWords.Contains(clause[0]);

    // MARK: Word lists

    /// Start a new clause (`sentences`).
    internal static readonly HashSet<string> ClauseOpeners =
    [
        "and", "but", "because", "since", "except", "unless", "though", "although", "however", "if", "when",
        "whenever", "once", "until", "while",
    ];
    internal static readonly HashSet<string> Subordinators =
    [
        "if", "when", "whenever", "once", "until", "till", "while", "unless", "before", "after", "where", "whereas",
    ];
    /// Open a clause that places what follows at a point of the algorithm or an example.
    internal static readonly HashSet<string> ScenePrepositions = ["at", "for", "in", "on", "with", "by", "from", "during"];
    internal static readonly HashSet<string> ContrastWords =
    [
        "but", "except", "unless", "though", "although", "however", "if", "when", "whenever", "once", "until",
        "while", "wait", "hmm", "hm", "actually", "oops", "apart", "still", "just",
    ];
    /// In a short "if" clause, these make it politeness: "if that's okay", "if you don't mind".
    internal static readonly HashSet<string> PoliteWords = ["okay", "ok", "alright", "right", "fine", "mind", "possible", "works"];
    /// What can come before anything: "Okay, so I'm done", "Sorry, I have to leave".
    internal static readonly List<List<string>> LeadingFillers =
    [
        ["i'm", "sorry"], ["i'm", "afraid"], ["all", "right"], ["to", "be", "honest"], ["i", "mean"], ["okay"], ["ok"],
        ["so"], ["yeah"], ["yes"], ["alright"], ["right"], ["um"], ["uh"], ["er"], ["hmm"], ["hm"], ["well"], ["and"],
        ["but"], ["now"], ["then"], ["great"], ["cool"], ["oh"], ["sorry"], ["actually"], ["honestly"],
        ["unfortunately"], ["look"], ["listen"], ["hey"], ["please"],
    ];
    /// What can come after anything: "I'm done now", "I have to leave early today, sorry", "I
    /// have to go right now". Not "right" or "here" on their own: "now I have to go right" moves a
    /// pointer and "so I have to go here" points at the code, so the phrase lists spell out the
    /// "here" they mean ("end the interview here", "I'm done here").
    internal static readonly HashSet<string> TrailingFillers =
    [
        "now", "please", "already", "finally", "too", "anyway", "today", "early", "sorry", "unfortunately", "actually",
    ];
    /// "…, right?": a statement asking for agreement.
    internal static readonly HashSet<string> TagQuestions =
    [
        "right", "correct", "yeah", "yes", "no", "okay", "ok", "does that make sense", "does that work",
        "would that work", "is that okay", "is that right", "is that correct", "does that sound right",
        "does that sound good", "make sense", "sound good", "sound right",
    ];
    internal static readonly List<List<string>> ProposalOpeners =
    [
        ["could", "i"], ["can", "i"], ["should", "i"], ["could", "we"], ["can", "we"], ["should", "we"],
        ["what", "if", "i"], ["what", "if", "we"], ["how", "about", "using"], ["how", "about", "i"],
        ["how", "about", "we"], ["what", "about", "using"], ["would", "it", "work"], ["would", "it", "be", "okay", "to"],
        ["would", "it", "make", "sense", "to"], ["is", "it", "okay", "if", "i"], ["is", "it", "okay", "to"],
        ["maybe", "i", "could"], ["maybe", "i", "can"], ["i", "could"], ["do", "you", "think", "i", "could"],
    ];
    /// After a proposal opener, these make it a clarifying question or a request to start.
    internal static readonly HashSet<string> NonProposalVerbs =
    [
        "assume", "ask", "get", "have", "expect", "clarify", "confirm", "check", "know", "treat", "take", "handle",
        "worry", "care", "consider", "return", "see", "read", "start", "begin", "go", "write", "code", "be",
        "modify", "mutate", "change", "overwrite",
    ];
    /// Acknowledgements, greetings and talk about reading, thinking or having questions: a
    /// sentence made only of these says nothing about an approach ("Thanks, nice to meet you
    /// too.", "Okay, let me read through the problem statement carefully first.", "No, I don't
    /// have any more questions.", "I think I have an idea.").
    internal static readonly HashSet<string> SmallTalkWords = [.. BargeInPolicy.DefaultBackchannelWords,
        "thanks", "thank", "you", "that", "that's", "makes", "sounds", "good", "great", "perfect", "understood", "so",
        "no", "nope", "fine", "awesome", "nice", "interesting", "hi", "hello", "hey", "meet", "meeting", "glad",
        "pleasure", "too", "having", "me", "i'm", "i'll", "am", "is", "it's", "this", "the", "a", "an", "to", "of",
        "for", "and", "um", "well", "let", "let's", "give", "take", "look", "read", "reading", "through", "over",
        "problem", "statement", "question", "questions", "carefully", "first", "again", "quickly", "quick", "real",
        "second", "sec", "minute", "moment", "think", "about", "morning", "afternoon", "evening", "how", "are",
        "doing", "just", "bit", "little", "here", "ready", "start", "get", "started", "go", "ahead", "be", "will",
        "can", "now", "all", "understand", "clear", "my", "your", "with", "on", "today", "as", "excellent", "excited",
        "there", "have", "any", "more", "don't", "do", "nothing", "else", "idea", "plan",
    ];
}

public sealed partial record RunResult
{
    /// Every test ran and passed. A run with no cases proves nothing.
    [JsonIgnore] public bool PassedEveryTest => Status == StatusType.Passed && Cases.Count > 0 && PassedCount == Cases.Count;
}
