namespace OpenGrind.Core;

/// The engine's clock-driven rules: the tick, precise wake-ups, time limits, phase budgets,
/// silence nudges, cut-ins and backchannels.
public sealed partial class InterviewEngine
{
    // MARK: - Tick and wake-ups

    /// Ticks on a fixed grid from the start (every `tickInterval`). If the clock jumps past
    /// several grid points, one tick runs at the new time and the grid resumes after it.
    internal void StartTicking()
    {
        var clock = Deps.Clock;
        var interval = Settings.TickInterval;
        var origin = StartClock;
        TickTask = Actor.Spawn(async ct =>
        {
            var next = origin + interval;
            while (!ct.IsCancellationRequested)
            {
                try { await clock.Sleep(next, ct); } catch { return; }
                // Schedule from the time the tick saw, not a later reading: if the clock moved
                // on meanwhile, the next sleep returns at once and that time gets its own tick.
                var tickedAt = Tick();
                next = origin + Math.Floor((tickedAt - origin) / interval + 1e-9) * interval + interval;
            }
        });
    }

    /// Runs the timing rules; returns the clock time it ran at.
    internal double Tick()
    {
        var at = Now;
        LastTickClock = at;
        Evaluate();
        return at;
    }

    /// Re-runs `evaluate()` at an exact engine-clock time (end of turn, breath pause, ...),
    /// so those rules don't wait for the next tick.
    internal void ScheduleWake(double clockTime)
    {
        if (Ended || !(clockTime > Now)) return;
        var key = (long)Math.Ceiling(clockTime * 1000);
        if (WakeTasks.ContainsKey(key)) return;
        var clock = Deps.Clock;
        WakeTasks[key] = Actor.Spawn(async ct =>
        {
            try { await clock.Sleep(clockTime, ct); } catch { return; }
            Wake(key);
        });
    }

    /// Swift's `scheduleWake(atElapsed:)`: C# can't tell it from `ScheduleWake(at:)` by its label.
    internal void ScheduleWakeAtElapsed(double t)
    {
        ScheduleWake(StartClock + PausedTotal + t);
    }

    internal void Wake(long key)
    {
        WakeTasks.Remove(key);
        Evaluate();
    }

    /// Every timing rule, in priority order. Idempotent: safe to call at any moment.
    internal void Evaluate()
    {
        if (!Started || Ended || PausedAt is not null) return;
        if (RoomWaitUntil is { } until && Now >= until) RoomSettled();
        CheckTimeLimits();
        CheckPhaseBudget();
        if (Turn?.Overlap == true) EvaluateBargeIn();
        CheckCutIn();
        EvaluateTurnEnd();
        MaybeBackchannel();
        CheckStall();
        AskForOwedIntro();
        CheckCarryOn();
        CheckProactive();
        CheckSilence();
        CheckThinkerSchedule();
        CheckQuietCheck();
        if (Code.Length > 0 && CodeTimeline.LastOrDefault() is { } last && last.Code != Code && Elapsed - last.At >= 10) SnapshotCode();
        Publish();
    }

    // MARK: - Time limits and budgets

    internal void CheckTimeLimits()
    {
        if (Phase < Phase.Clarify || Teaching) return;
        var left = Remaining;
        var t = TimeLimits;
        if (left <= t.WarnAt && !Limits.Warned && Phase < Phase.Coding)
        {
            Limits.Warned = true;
            PendingDirectives.Add(new Directive.TimeWarning(Directive.MinutesLeft(t.WarnAt)));
        }
        if (left <= t.ForceFollowUpsAt && !Limits.ForcedFollowUps && Phase < Phase.FollowUps)
        {
            Limits.ForcedFollowUps = true;
            SetPhase(Phase.FollowUps, reason: $"{DossierRenderer.Clock(t.ForceFollowUpsAt)} left");
            PendingDirectives.RemoveAll(d => d.IsTimeWarning);
            PendingDirectives.Add(new Directive.MovedToFollowUps(Directive.MinutesLeft(t.ForceFollowUpsAt)));
        }
        if (left <= Budget(Phase.WrapUp) && !Limits.ForcedWrapUp && Phase < Phase.WrapUp)
        {
            Limits.ForcedWrapUp = true;
            SetPhase(Phase.WrapUp, reason: "wrap-up time");
            PendingDirectives.RemoveAll(d => d.IsTimeWarning || d.IsMovedToFollowUps);
            PendingDirectives.Add(new Directive.MovedToWrapUp());
        }
        if (left <= 0 && Limits.TimeUpAt is null)
        {
            Limits.TimeUpAt = Elapsed;
            PendingDirectives = [new Directive.TimeUp()];
        }
        if (Limits.TimeUpAt is { } upAt && Elapsed - upAt >= t.TimeUpGrace && !Limits.EndScheduled)
        {
            Limits.EndScheduled = true;
            Actor.Spawn(async () => await End(reason: EndReason.TimeUp));
        }
    }

    /// Clarify needs no spoken transition: when its budget is spent the engine moves on.
    ///
    /// Learn has no budget. Its first stage (the problem understood, an example by hand) ends
    /// when the thinker says so, or once the learner has said twice the words an approach needs
    /// (`PhaseGuardSettings.minApproachWords`): a restatement and the start of an idea, in their
    /// own words. The move only names the stage; nothing is said.
    internal void CheckPhaseBudget()
    {
        CheckBuildPhases();
        // A lesson on an outline has its stage follow the lesson's step (`MoveCursor`), not the learner's words.
        if (Phase != Phase.Clarify || Stepping) return;
        if (Teaching)
        {
            if (Progress.ApproachWords >= 2 * Settings.PhaseGuards.MinApproachWords)
            {
                SetPhase(Phase.Approach, reason: "the learner has talked it through");
            }
        }
        else if (PhaseElapsed > Budget(Phase.Clarify))
        {
            SetPhase(Phase.Approach, reason: "clarify budget spent");
        }
    }

    /// Directives the engine adds to any talker turn, from the current state.
    internal List<Directive> ComputedDirectives(bool includeCutIn)
    {
        var d = new List<Directive>();
        // The effective budget: the engine never says "move on" while it would refuse the move.
        if (!Teaching && Phase is Phase.Approach or Phase.Coding or Phase.Testing or Phase.FollowUps && PhaseElapsed > PhaseBudget)
        {
            d.Add(new Directive.OverBudget(Phase));
        }
        // A lesson on an outline has no hint ladder before the code: its steps teach the idea.
        if (!Stepping && Notebook is { } n && NotebookCoversLatestRun && n.Hint.Due && n.Hint.NextLevel is { } level && level > HintLevelGiven
            && HintAllowed(level))
        {
            d.Add(new Directive.Hint(level, n.Hint.Wording));
        }
        if (includeCutIn && PendingCutIn is { } c && CutInAllowed(c, turnLength: null))
        {
            d.Add(new Directive.CutIn(c.Reason, c.Line, false));
        }
        if (RunReactionDirective is { } reaction) d.Add(reaction);
        return d;
    }

    /// Demanding interviewers hold back levels above 2 until the time warning (the last 10
    /// minutes of 45, scaled).
    internal bool HintAllowed(int level)
    {
        if (!(Phase > Phase.Intro)) return false;
        if (Config.Strictness == Strictness.Demanding && level > 2 && Remaining > TimeLimits.WarnAt) return false;
        return true;
    }

    // MARK: - Openings, silence, nudges

    /// Nobody is talking or about to: a moment the interviewer may speak unprompted.
    internal bool IsOpening
    {
        get
        {
            if (Turn is not null || Run is not null || Utterance is not null || Stall is not null || Phase < Phase.Clarify
                || Phase >= Phase.Ended) return false;
            var s = Settings.CutIn.OpeningSilence;
            return Elapsed - LastCandidateSpokeAt >= s && Elapsed - LastInterviewerLineEnd >= s;
        }
    }

    /// Time directives and silent-candidate cut-ins don't wait for the candidate to speak.
    internal void CheckProactive()
    {
        if (!IsOpening) return;
        CheckRunReaction();
        if (Run is not null) return;
        // If the talker let a time directive pass with [WAIT], retry, but not every tick.
        if (PendingDirectives.Any(d => d.IsOneShot) && Elapsed - LastProactiveAt >= Settings.CutIn.ProactiveRetry)
        {
            LastProactiveAt = Elapsed;
            StartRun(RunTrigger.TimeCheck, events: [$"[clock: {DossierRenderer.Clock(Math.Max(0, Remaining))} left]"]);
            return;
        }
        if (PendingCutIn is { } c && CutInAllowed(c, turnLength: null))
        {
            PendingCutIn = null;
            LastCutInAt = Elapsed;
            Log(new SessionEvent.KindType.CutIn(c.Reason, c.Line));
            StartRun(RunTrigger.CutIn, directives: [new Directive.CutIn(c.Reason, c.Line, false)]);
        }
    }

    internal void CheckSilence()
    {
        // A walkthrough's silence, or a stepped lesson's in a step's explanation, is the learner listening: the lesson carries
        // on (`CheckCarryOn`) rather than nudge. A stepped lesson's question that waits is the lost switch's (below).
        if (!IsOpening || CarryingOn) return;
        // After a teacher's question in a Socratic lesson: a long silence is a sign it was lost, and a held lesson waits.
        if (LostSilenceHolds()) return;
        var s = Settings.Silence;
        // A nudge the talker answered with [WAIT] still counts as the last nudge. Drawing on the
        // whiteboard is working, in any phase: people sketch while they explain an approach. A reply
        // being written in the reply box is talking, not silence.
        var anchor = new[] { LastCandidateSpokeAt, LastInterviewerLineEnd, ThinkingPauseUntil, LastNudgeAt, LastDrewAt ?? 0, LastDraftedAt ?? 0 }.Max();
        var afterNudge = LastLineWasNudge || LastNudgeAt > Math.Max(LastCandidateSpokeAt, LastInterviewerLineEnd);
        double threshold;
        string suggestion;
        switch (Phase)
        {
            case Phase.Clarify or Phase.Approach or Phase.FollowUps:
                threshold = afterNudge ? s.RepeatNudgeAfter : s.DiscussionNudgeAfter;
                suggestion = Settings.Lines.DiscussionNudge;
                break;
            case Phase.Coding:
                anchor = Math.Max(anchor, LastTypedAt ?? 0);
                threshold = s.CodingNudgeAfter;
                suggestion = Settings.Lines.CodingNudge;
                break;
            case Phase.Testing:
                anchor = Math.Max(anchor, LastTypedAt ?? 0);
                threshold = afterNudge ? Math.Max(s.RepeatNudgeAfter, s.TestingNudgeAfter) : s.TestingNudgeAfter;
                suggestion = Settings.Lines.TestingNudge;
                break;
            case Phase.WrapUp:
                threshold = s.WrapUpNudgeAfter;
                // A speakable line, not an instruction: the nudge directive offers it as an example,
                // and a small talker said "If they have no questions, thank them and close with"
                // out loud (found by `opengrind simulate`). The tag at the start is talker.md's rule.
                suggestion = ControlTag.End.Literal + " " + Settings.Lines.Closing;
                break;
            default:
                return;
        }
        var quiet = Elapsed - anchor;
        if (!(quiet >= threshold)) return;
        var seconds = (int)Math.Round(quiet, MidpointRounding.AwayFromZero);
        var @event = Config.Dossier.IsDesign && (Phase == Phase.Coding || Phase == Phase.Testing)
            ? $"[no drawing or talking for {DossierRenderer.Clock(seconds)}]"
            : Phase == Phase.Coding || Phase == Phase.Testing
            ? $"[no typing or talking for {DossierRenderer.Clock(seconds)}]"
            : $"[silent for {seconds} s]";
        var lostNudge = LostNudge();
        if (lostNudge == LostNudgeType.Hold) return;
        Log(new SessionEvent.KindType.Nudge(RawEnum.Of(Phase)));
        LastNudgeAt = Elapsed;
        StartRun(RunTrigger.Nudge, events: [@event],
                 directives: lostNudge == LostNudgeType.Answer ? [new Directive.AnswerYourQuestion()] : [new Directive.Nudge(suggestion)],
                 isNudge: true);
    }

    /// "Let me think" pauses the silence timers.
    internal void NoteThinkingTimeRequest(string text)
    {
        if (Settings.TurnPolicy.AsksForThinkingTime(text))
        {
            ThinkingPauseUntil = Math.Max(ThinkingPauseUntil, Elapsed + Settings.Silence.ThinkingTimePause);
        }
    }

    /// Directives that follow from the candidate's words themselves. Derived from the text
    /// (not from state set at end of turn) so a speculative request gets the same ones.
    internal List<Directive> Directives(string? forTurn)
    {
        if (forTurn is not { } text) return [];
        // Their words came before the opening was heard: answer them, then open.
        List<Directive> first = IntroOwed && !Config.IsHelp && text.Trimmed.Length > 0 ? [new Directive.AnswerBeforeOpening()] : [];
        // Nothing to think about before the opening: the reply opens.
        if (first.Count > 0) return [.. first, .. DrawDirective(forTurn: text)];
        if (Settings.TurnPolicy.AsksForThinkingTime(text)) return [.. first, new Directive.ThinkingTime()];
        if (Settings.TurnPolicy.EndsMidThought(text)) return [.. first, new Directive.MidThought()];
        return [.. first, .. DrawDirective(forTurn: text)];
    }

    /// Learn's nudge to teach at the board: when they ask to see something, or when the last
    /// replies explained without drawing (not while they code: the board waits for their pause).
    /// A question with no board data draws nothing, so it is never nudged.
    internal List<Directive> DrawDirective(string forTurn)
    {
        var text = forTurn;
        if (!Teaching || !Config.UsesCues || !Config.DrawingPolicy.IsTeaching) return [];
        if (BoardDrawingPolicy.AsksForADrawing(text)) return [new Directive.Draw(true)];
        // In system design there's no code to wait for: the high-level design is when it draws most.
        Phase[] quiet = Config.Dossier.IsDesign ? [Phase.Intro, Phase.WrapUp] : [Phase.Intro, Phase.Coding, Phase.WrapUp];
        if (quiet.Contains(Phase) || RepliesWithoutDrawing < Settings.DrawNudgeAfter) return [];
        return [new Directive.Draw(false)];
    }

    // MARK: - Cut-ins

    /// The engine-side gate on a cut-in, whatever the thinker thinks.
    internal bool CutInAllowed(CutInCandidate c, double? turnLength)
    {
        var s = Settings.CutIn;
        if (c.Reason == CutInReason.None || !(Elapsed - LastCutInAt >= s.MinInterval)) return false;
        // A learner on a wrong road learns most by testing it, and there is no clock to run
        // out: only a misread problem is worth interrupting, and only before they code it.
        if (Teaching)
        {
            return c.Reason == CutInReason.Misunderstanding && c.Confidence >= s.MinConfidence && Phase is Phase.Clarify or Phase.Approach
                && LatestRun?.PassedEveryTest != true;
        }
        if (c.Reason != CutInReason.TimeLimit && c.Confidence < s.MinConfidence) return false;
        // Code that passes every test (hidden ones too) answers the problem that was asked with
        // an approach that works, whatever the notes say.
        var provenRight = LatestRun?.PassedEveryTest == true;
        switch (c.Reason)
        {
            case CutInReason.Misunderstanding:
                if (Phase is not (Phase.Clarify or Phase.Approach or Phase.Coding) || provenRight) return false;
                return Phase != Phase.Coding || c.Confidence >= s.CodingMisunderstandingConfidence;
            case CutInReason.WrongApproach:
                return Phase == Phase.Approach && PhaseElapsed > Budget(Phase.Approach) && !provenRight;
            case CutInReason.Rambling:
                return Phase is Phase.Clarify or Phase.Approach && (turnLength ?? 0) >= s.RamblingTurnLength;
            case CutInReason.TimeLimit:
                return true;
            case CutInReason.None:
            default:
                return false;
        }
    }

    /// A time-limit cut-in exists while a time directive waits and the candidate holds the floor.
    internal CutInCandidate? TimeLimitCutIn
    {
        get
        {
            var urgent = PendingDirectives.Any(d => d.IsMovedToFollowUps || d is Directive.MovedToWrapUp || d is Directive.TimeUp);
            return urgent ? new CutInCandidate(CutInReason.TimeLimit, null, 1) : null;
        }
    }

    /// Interrupts the candidate at a breath pause inside their turn.
    internal void CheckCutIn()
    {
        if (Turn is not { } t || t.Speaking || t.Overlap || t.PauseAt is not { } pauseAt || Utterance is not null || Run is not null) return;
        var turnLength = pauseAt - t.StartedAt;
        if ((TimeLimitCutIn ?? PendingCutIn) is not { } c || !CutInAllowed(c, turnLength: turnLength)) return;
        var minimum = c.Reason == CutInReason.TimeLimit ? Settings.CutIn.TimeLimitTurnLength : Settings.CutIn.MinTurnLength;
        if (!(turnLength >= minimum)) return;
        var silence = Now - pauseAt;
        var breath = Settings.CutIn.BreathPause;
        if (silence < breath)
        {
            ScheduleWake(pauseAt + breath);
            return;
        }
        if (!t.HasFreshTranscript(tolerance: Settings.TranscriptTolerance) && silence < breath + Settings.TranscriptWait)
        {
            ScheduleWake(pauseAt + breath + Settings.TranscriptWait);
            return;
        }
        DeliverCutIn(c, turn: t);
    }

    internal void DeliverCutIn(CutInCandidate c, CandidateTurn turn)
    {
        var t = turn;
        Turn = null;
        SendInput(new InputCommand.CommitTurn());
        var text = t.BestText(tolerance: Settings.TranscriptTolerance);
        if (text.Length > 0)
        {
            AppendTranscript(new TranscriptEntry(Speaker.Candidate, text, start: ElapsedAt(t.StartedAt), end: ElapsedAt(t.PauseAt ?? Now)));
        }
        LastCandidateSpokeAt = ElapsedAt(t.PauseAt ?? Now);
        if (c.Reason != CutInReason.TimeLimit) PendingCutIn = null;
        LastCutInAt = Elapsed;
        Log(new SessionEvent.KindType.CutIn(c.Reason, c.Line));
        var latency = new TurnLatency(trigger: RawEnum.Of(RunTrigger.CutIn))
        {
            SpeechEndedAt = t.PauseAt, PauseDetectedAt = t.PauseDetectedAt, EndOfTurnAt = Now,
        };
        StartRun(RunTrigger.CutIn, extra: text.Length == 0 ? null : text,
                 directives: [new Directive.CutIn(c.Reason, c.Line, true)],
                 opener: Settings.Lines.CutInOpener, latency: latency);
        RequestThinker(ThinkerUpdate.Reason.CandidateTurn, delay: Settings.ThinkerSchedule.TurnDebounce);
    }

    // MARK: - Backchannels

    /// One "Okay." or "I see." (taking turns) in a long explanation, at a low-score pause, at
    /// most every 20 s.
    internal void MaybeBackchannel()
    {
        var b = Settings.Backchannel;
        var lines = Settings.Lines.Backchannels;
        if (!b.Enabled || lines.Count == 0 || Deps.SpeechOutput is not { } output || !b.Phases.Contains(Phase) || Turn is not { } t
            || t.Speaking || t.Overlap || t.PauseAt is not { } pauseAt || t.BackchannelledAt == pauseAt || t.Score is not { } score
            || !(score < b.MaxScore) || Utterance is not null || Run is not null || !(pauseAt - t.StartedAt >= b.MinTurnLength)
            || !(Elapsed - LastBackchannelAt >= b.MinInterval))
            return;
        var silence = Now - pauseAt;
        var required = Settings.TurnPolicy.RequiredSilence(score: score, text: t.LiveText, phase: Phase);
        if (!(silence < required)) return;
        if (silence < b.DelayAfterPause)
        {
            ScheduleWake(pauseAt + b.DelayAfterPause);
            return;
        }
        t.BackchannelledAt = pauseAt;
        Turn = t;
        LastBackchannelAt = Elapsed;
        var line = lines[BackchannelsSaid % lines.Count];
        BackchannelsSaid += 1;
        var id = Guid.NewGuid();
        BackchannelIDs.Add(id);
        var stream = AsyncStreamSource<string>.Unbounded();
        stream.Yield(Normalizer.Normalize(line));
        stream.Finish();
        Actor.Spawn(async () => await output.Speak(id, stream.Stream));
        Log(new SessionEvent.KindType.Backchannel());
    }

    // MARK: - Stall

    internal void CheckStall()
    {
        if (Stall is not { } s || !s.LineFinished) return;
        if (Turn is not null)
        {
            // They started talking again; their new turn gets the fresh notebook anyway.
            Stall = null;
            return;
        }
        var thinkerAnswered = NotebooksReceived > s.NotebooksAtStart || ThinkerFailures > s.FailuresAtStart;
        if (!(thinkerAnswered || Elapsed - s.StartedAt >= Settings.Stall.Timeout))
        {
            ScheduleWakeAtElapsed(s.StartedAt + Settings.Stall.Timeout);
            return;
        }
        Stall = null;
        if (Run is not null || Utterance is not null) return;
        StartRun(RunTrigger.StallFollowUp, events: ["[waits for your answer]"], directives: [new Directive.AnswerAfterStall()]);
    }

    internal bool StallAvailable =>
        Settings.ThinkerSchedule.Enabled && Elapsed - LastStallAt >= Settings.Stall.MinInterval;
}
