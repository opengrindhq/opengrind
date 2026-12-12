namespace OpenGrind.Core;

/// What the lost switch of a Socratic lesson or help knows (`InterviewEngine+Lost.cs`). Swift copies it as a value: copy it
/// with `Copy()` before changing a copy.
internal sealed record LostState
{
    /// The step or stage the signs are counted in (`InterviewEngine.LostScope`); empty before the first count.
    public string Scope { get; set; } = "";
    /// The signs counted in it, worded for the log.
    public List<string> Signals { get; set; } = [];
    /// The switch: the teacher explains and asks nothing, and a question that ends a reply isn't said.
    public bool On { get; set; } = false;
    public double OnAt { get; set; } = 0;
    /// Learner turns counted, and their count when the switch came on and when the stuck flag last counted.
    public int Turns { get; set; } = 0;
    public int TurnsAtOn { get; set; } = 0;
    public int StuckCountedAt { get; set; } = -1;
    /// The learner turn counted last, so a request that answers it counts it once: a speculative request counts its turn
    /// before the transcript has it. Cleared by a heard teacher line.
    public string? LastTurn { get; set; }
    /// How many times they asked to be taught rather than asked, and whether they asked the teacher to do the sums. Both
    /// hold for the rest of the session.
    public int TeachRequests { get; set; } = 0;
    public bool DoesTheMath { get; set; } = false;
    /// Heard replies in a row that ended on a question (the backstop), and how many questions are still exempt from that
    /// count. A stepped lesson sets it as a step opens (`StepOpened`): the deciding question and its one follow-up.
    public int QuestionsInARow { get; set; } = 0;
    public int ExemptQuestions { get; set; } = 0;
    /// The teacher asked, and they haven't spoken, typed or drawn since.
    public LostWait? Wait { get; set; }

    public LostState() { }

    /// A copy whose list can change on its own, as Swift's value copy.
    public LostState Copy() => this with { Signals = [.. Signals] };
}

/// A wait after a teacher's question. Changed only by a `with` copy.
internal sealed record LostWait
{
    /// When the question was heard.
    public double Since { get; init; }
    /// Its long silence was counted as a sign.
    public bool SilenceCounted { get; init; } = false;
    /// The first silence nudge gave the answer.
    public bool Answered { get; init; } = false;
    /// A second long silence holds the lesson: no more nudges until they speak, type or draw.
    public bool Held { get; init; } = false;

    public LostWait(double since) { Since = since; }
}

/// What a change to the lost state logs.
internal abstract record LostChange
{
    private LostChange() { }

    public sealed record Switched(bool On, string Why) : LostChange;
    public sealed record Note(string Text) : LostChange;
}

/// The lost switch, the silence hold, the standing requests and the question backstop of a Socratic lesson and of help. The
/// prompts said all of this and the teacher kept asking (85 to 100% of the replies of real lessons ended on a question), so
/// the engine counts the signs and tells it (`LostSettings`).
///
/// - Two signs in one step (one stage when the lesson has no steps) turn the switch on: a turn that says they don't follow,
///   a long silence after a teacher's question, the second mentor's stuck flag (not in help or Your turn). While on, every
///   request is told to explain and ask nothing, and a question that ends a reply isn't said. A right answer (the second mentor records one), a question
///   of their own, or the next step or stage turns it off.
/// - After a teacher's question, the first silence nudge gives the answer, and a second long silence holds the lesson.
/// - "Just teach me" and "do the math" stand for the rest of the session, as lines in the live state.
/// - After replies in a row that ended on a question, the next is told to explain.
public sealed partial class InterviewEngine
{
    /// A Socratic lesson or help: Learn or help, never a walkthrough before Your turn.
    internal bool LostApplies => Settings.Lost.Enabled && Teaching && !Walking;

    /// Where the signs are counted: the lesson's step when it has steps, else the stage.
    /// From Your turn on (a stepped lesson's code step, a walkthrough the learner took over) it is the stage again: the
    /// coding has no steps.
    internal string LostScope => Walk is { YourTurn: false, Current: { } i } ? $"step {i + 1}" : RawEnum.Of(Phase);

    /// The word for that scope, as the live state says it.
    internal string LostUnit => Walk is null ? "stage" : Walk.YourTurn ? "stage" : "step";

    // MARK: - The state

    /// The state as a request that answers `turn` sees it: that turn counted, if it isn't yet.
    internal LostState LostStateForTurn(string? turn)
    {
        var s = Lost.Copy();
        LostSync(s);
        if (turn is not null && turn.Trimmed.Length > 0 && s.LastTurn != turn) LostApply(turn, s);
        return s;
    }

    /// A new step or stage: its signs start again, and the switch goes off.
    internal List<LostChange> LostSync(LostState s)
    {
        var scope = LostScope;
        if (s.Scope == scope) return [];
        var was = s.On;
        var first = s.Scope.Length == 0;
        s.Scope = scope;
        s.Signals = [];
        s.On = false;
        return was && !first ? [new LostChange.Switched(false, $"the {LostUnit} changed")] : [];
    }

    /// A learner turn: their words may be a sign, a standing request, or a question of their own that turns the switch off.
    internal List<LostChange> LostApply(string text, LostState s)
    {
        var changes = LostSync(s);
        s.Turns += 1;
        s.LastTurn = text;
        s.Wait = null;
        var l = Settings.Lost;
        var teach = l.AsksToBeTaught(text);
        var math = l.AsksForTheMath(text);
        if (teach)
        {
            s.TeachRequests += 1;
            changes.Add(new LostChange.Note($"standing request {s.TeachRequests}: teach rather than ask (\"{text.Trimmed}\")"));
        }
        if (math && !s.DoesTheMath)
        {
            s.DoesTheMath = true;
            changes.Add(new LostChange.Note($"standing request: the teacher does the sums (\"{text.Trimmed}\")"));
        }
        if (l.SoundsLost(text))
        {
            changes.AddRange(LostSignal($"said \"{text.Trimmed}\"", s));
        }
        else if (s.On && !teach && !math && Settings.DirectQuestions.AsksTheInterviewer(text, Phase))
        {
            changes.AddRange(LostOff("they asked something themselves", s));
        }
        return changes;
    }

    /// One sign: the second in a step turns the switch on.
    internal List<LostChange> LostSignal(string why, LostState s)
    {
        s.Signals.Add(why);
        if (s.On || s.Signals.Count < Settings.Lost.SignalsToSwitch) return [];
        s.On = true;
        s.OnAt = Elapsed;
        s.TurnsAtOn = s.Turns;
        return [new LostChange.Switched(true, string.Join("; ", s.Signals))];
    }

    internal List<LostChange> LostOff(string why, LostState s)
    {
        if (!s.On) return [];
        s.On = false;
        s.Signals = [];
        return [new LostChange.Switched(false, why)];
    }

    /// Logs what changed: the switch as its own event, the rest as notes.
    internal void LogLost(List<LostChange> changes)
    {
        foreach (var change in changes)
        {
            switch (change)
            {
                case LostChange.Switched c: Log(new SessionEvent.KindType.LostSwitch(c.On, c.Why)); break;
                case LostChange.Note n: LogGuard(n.Text); break;
            }
        }
    }

    // MARK: - What moves it

    /// Their words reached the transcript.
    internal void LostHeard(string text)
    {
        if (!LostApplies) return;
        LogLost(LostApply(text, Lost));
    }

    /// The step or stage moved on (`SetPhase`; a lesson on steps calls it as a step opens).
    internal void LostScopeMoved()
    {
        if (!LostApplies) return;
        LogLost(LostSync(Lost));
    }

    /// A notebook came: its stuck flag is a sign, once a learner turn; a right answer it records since the switch came on
    /// turns it off.
    internal void LostNotebook(Notebook n)
    {
        if (!LostApplies) return;
        var s = Lost.Copy();
        var changes = LostSync(s);
        var right = n.Evidence.Any(e => e.Polarity == Notebook.EvidenceNote.PolarityType.Positive && e.Minute * 60 >= s.OnAt);
        if (s.On && s.Turns > s.TurnsAtOn && right)
        {
            changes.AddRange(LostOff("the second mentor judged an answer right", s));
        }
        else if (n.Flags.Stuck >= Settings.Lost.Stuck && s.StuckCountedAt != s.Turns && !Config.IsHelp && Walk?.YourTurn != true)
        {
            // Not in help or Your turn: being stuck while writing code is normal there.
            s.StuckCountedAt = s.Turns;
            changes.AddRange(LostSignal($"the second mentor's stuck flag at {(int)Math.Round(n.Flags.Stuck * 100, MidpointRounding.AwayFromZero)}%", s));
        }
        Lost = s;
        LogLost(changes);
    }

    /// A teacher line was heard: the backstop counts a reply that ended on a question, and a question starts a wait.
    internal void LostLineHeard(Utterance u, string heard)
    {
        if (!LostApplies || u.IsIntro) return;
        Lost.LastTurn = null;
        if (!EndsOnAQuestion(heard))
        {
            Lost.QuestionsInARow = 0;
            return;
        }
        if (Lost.ExemptQuestions > 0) Lost.ExemptQuestions -= 1; else Lost.QuestionsInARow += 1;
        // Each question has its own wait: its first silence nudge tells, a second holds.
        Lost.Wait = new LostWait(Elapsed);
    }

    // MARK: - Silence

    /// Before a silence nudge: a wait their activity ended is gone; a held one stops the nudges; a long silence in it is a
    /// sign, once. Returns true while the lesson holds.
    internal bool LostSilenceHolds()
    {
        if (!LostApplies || Lost.Wait is not { } w) return false;
        var activity = new[]
        {
            LastCandidateSpokeAt, LastTypedAt ?? double.NegativeInfinity, LastDrewAt ?? double.NegativeInfinity,
            LastDraftedAt ?? double.NegativeInfinity,
        }.Max();
        if (activity > w.Since)
        {
            Lost.Wait = null;
            return false;
        }
        if (w.Held) return true;
        if (Phase == Phase.WrapUp || w.SilenceCounted) return false;
        var quiet = Elapsed - new[] { w.Since, LastInterviewerLineEnd, ThinkingPauseUntil }.Max();
        if (!(quiet >= Settings.Lost.Silence)) return false;
        Lost.Wait = w with { SilenceCounted = true };
        var s = Lost.Copy();
        var changes = LostSync(s);
        changes.AddRange(LostSignal($"silent {(int)Math.Round(quiet, MidpointRounding.AwayFromZero)} s after a question", s));
        Lost = s;
        LogLost(changes);
        return false;
    }

    internal enum LostNudgeType { None, Answer, Hold }

    /// A silence nudge is due: after a teacher's question, the first gives the answer and the second holds the lesson.
    internal LostNudgeType LostNudge()
    {
        if (!LostApplies || Lost.Wait is not { } w || Phase == Phase.WrapUp) return LostNudgeType.None;
        if (!w.Answered)
        {
            Lost.Wait = w with { Answered = true };
            return LostNudgeType.Answer;
        }
        Lost.Wait = w with { Held = true };
        LogGuard("the lesson holds: a second long silence after the teacher's question; no nudge until they speak, type or draw");
        return LostNudgeType.Hold;
    }

    // MARK: - What the teacher is told

    /// The directives of a request made in this state: explain while lost, or after replies in a row that asked. None beside
    /// the nudge that gives the answer, which says as much.
    internal List<Directive> LostDirectives(LostState s, List<Directive>? given = null)
    {
        List<Directive> overrun = StepOverrun ? [OverrunExitDue ? new Directive.StepOverrunExit() : new Directive.StepOverrun()] : [];
        if (!LostApplies || (given ?? []).Contains(new Directive.AnswerYourQuestion())) return overrun;
        if (s.On) return [new Directive.ExplainWhileLost(), .. overrun];
        if (s.QuestionsInARow >= Settings.Lost.QuestionsInARow) return [new Directive.ExplainNext(), .. overrun];
        return overrun;
    }

    /// The standing requests, as lines of the live state.
    internal List<string> LostStanding(LostState s)
    {
        if (!LostApplies) return [];
        var lines = new List<string>();
        if (s.TeachRequests == 1)
        {
            lines.Add("Standing request: they asked you to teach them rather than ask them. From now on ask at most one question "
                + $"a {LostUnit}, the one that decides it, and explain the rest.");
        }
        else if (s.TeachRequests >= 2)
        {
            lines.Add("Standing request: they asked again to be taught, not asked. Ask them no more questions: explain each "
                + "point, and let them ask you.");
        }
        if (s.DoesTheMath)
        {
            lines.Add("Standing request: they asked you to do the sums. Work every number out yourself and say it with its "
                + "working; never ask them to calculate.");
        }
        return lines;
    }
}
