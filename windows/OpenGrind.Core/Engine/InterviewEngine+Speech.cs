namespace OpenGrind.Core;

/// Ears and mouth: speech-input events, end of turn, speculative starts, barge-in, and
/// playback events.
public sealed partial class InterviewEngine
{
    // MARK: - Ears

    internal void HandleInput(SpeechInputEvent raw)
    {
        if (raw is SpeechInputEvent.Level level)
        {
            NoteInputLevel(level.Value);
            return;
        }
        // The log keeps what the recogniser heard; everything else reads big-O as notation
        // ("time complexity is often" → O(n), "what would each add cost?" "n login" → n log n:
        // ComplexityPhrases, given the interviewer's last line).
        Log(new SessionEvent.KindType.SpeechInput(raw));
        if (raw is SpeechInputEvent.RoomMeasured measured)
        {
            Room = measured.Value;
            RoomSettled();
            Publish();
            return;
        }
        SpeechInputEvent @event = raw switch
        {
            SpeechInputEvent.Transcript e => new SpeechInputEvent.Transcript(RewriteHeard(e.Text), e.Start, e.End),
            SpeechInputEvent.Partial e => new SpeechInputEvent.Partial(RewriteHeard(e.Text), e.At),
            _ => raw,
        };
        if (!Started || Ended) return;
        if (PausedAt is not null)
        {
            FinishPausedTurn(@event);
            return;
        }
        switch (@event)
        {
            case SpeechInputEvent.SpeechStarted e:
                SpeechStarted(e.At);
                break;
            case SpeechInputEvent.Partial e:
                if (Turn is null) SpeechStarted(e.At);
                if (Turn is { } partialTurn) partialTurn.Partial = e.Text;
                LastCandidateSpokeAt = Elapsed;
                if (Turn?.Overlap == true) EvaluateBargeIn();
                break;
            case SpeechInputEvent.Paused e:
                Paused(e.At);
                break;
            case SpeechInputEvent.Resumed e:
            {
                if (Turn is not { } t) { SpeechStarted(e.At); break; }
                t.Speaking = true;
                t.PauseAt = null;
                t.Score = null;
                Turn = t;
                LastCandidateSpokeAt = Elapsed;
                if (Run is { } r && r.Speculative && !r.IsEarlyCarryOn) CancelRun(r, restore: false);
                break;
            }
            case SpeechInputEvent.TurnScore e:
            {
                if (Turn is not { } t || t.Speaking) break;
                t.Score = e.Probability;
                Turn = t;
                MaybeStartSpeculative();
                Evaluate();
                break;
            }
            case SpeechInputEvent.Transcript e:
            {
                if (Turn is not { } t) break;
                t.Decoded = e.Text;
                t.DecodedEnd = e.End;
                Turn = t;
                if (Run is { } r && r.Speculative && !r.IsEarlyCarryOn && r.TurnText != e.Text.Trimmed) CancelRun(r, restore: false);
                MaybeStartSpeculative();
                Evaluate();
                break;
            }
            case SpeechInputEvent.Problem e:
                Notice(EngineNotice.KindType.SpeechProblem, e.Message);
                break;
            case SpeechInputEvent.Evidence e:
                if (Turn is { } evidenceTurn) evidenceTurn.Evidence = e.Value;
                break;
            case SpeechInputEvent.Level or SpeechInputEvent.RoomMeasured:
                break;
        }
        Publish();
    }

    /// With the interview paused, the turn it caught may still finish: its words up to the next
    /// silence were said to the interviewer. Nothing is decided until `resume()`.
    internal void FinishPausedTurn(SpeechInputEvent @event)
    {
        if (Turn is not { } t || PausedWork.TurnSealed) return;
        switch (@event)
        {
            case SpeechInputEvent.Partial e:
                t.Partial = e.Text;
                break;
            case SpeechInputEvent.Paused e:
                t.Speaking = false;
                t.PauseAt = e.At;
                t.PauseDetectedAt = Now;
                t.Score = null;
                break;
            case SpeechInputEvent.TurnScore e:
                t.Score = e.Probability;
                break;
            case SpeechInputEvent.Evidence e:
                t.Evidence = e.Value;
                break;
            case SpeechInputEvent.Transcript e:
                t.Decoded = e.Text;
                t.DecodedEnd = e.End;
                if (t.Speaking)
                {
                    t.Speaking = false;
                    t.PauseAt = e.End;
                    t.PauseDetectedAt = Now;
                }
                PausedWork.TurnSealed = true;
                break;
            case SpeechInputEvent.SpeechStarted or SpeechInputEvent.Resumed:
                PausedWork.TurnSealed = true;
                break;
            case SpeechInputEvent.Problem or SpeechInputEvent.Level or SpeechInputEvent.RoomMeasured:
                break;
        }
        Turn = t;
    }

    /// What the candidate said with big-O written as notation, read against the interviewer's
    /// last line (an answer to "what would each add cost?" is about complexity).
    internal string RewriteHeard(string text)
    {
        var question = Transcript.LastOrDefault(e => e.Speaker == Speaker.Interviewer && e.Text.Length > 0)?.Text;
        return ComplexityPhrases.Rewrite(text, after: question);
    }

    /// The microphone level for the room's meter. Not logged (it arrives ~15 times a second and
    /// says nothing a replay needs). A level-only change publishes at most every
    /// `inputLevelInterval`; any other event's snapshot carries the latest level anyway.
    internal void NoteInputLevel(float level)
    {
        if (!Started || Ended) return;
        InputLevel = Math.Min(1, Math.Max(0, float.IsFinite(level) ? level : 0));
        if (!(Now - LastLevelPublishAt >= Settings.InputLevelInterval)) return;
        LastLevelPublishAt = Now;
        Publish();
    }

    internal void SpeechStarted(double at)
    {
        LastCandidateSpokeAt = Elapsed;
        CandidateSounds += 1;
        if (Turn is { } t)
        {
            // A new onset inside a paused turn is a resumption.
            t.Speaking = true;
            t.PauseAt = null;
            t.Score = null;
            Turn = t;
            if (Run is { } r && r.Speculative && !r.IsEarlyCarryOn) CancelRun(r, restore: false);
            return;
        }
        var interviewerTalking = Utterance is { } u ? !u.StopRequested : false;
        Turn = new CandidateTurn(startedAt: at, overlap: interviewerTalking);
        if (interviewerTalking)
        {
            EvaluateBargeIn();
        }
        else if (Run is { } run && !run.Speculative)
        {
            // They kept talking after we declared end of turn, before any reply was heard.
            if (run.Trigger == RunTrigger.CandidateTurn) ReplyOwed = run.Latency with { };
            CancelRun(run, restore: true);
            Log(new SessionEvent.KindType.BargeIn("falseEndOfTurn", ""));
        }
    }

    internal void Paused(double at)
    {
        if (Turn is not { } t) return;
        t.Speaking = false;
        t.PauseAt = at;
        t.PauseDetectedAt = Now;
        t.Score = null;
        Turn = t;
        Evaluate();
    }

    /// The candidate paused while the interviewer is still talking: either it was real
    /// speech (take over) or a backchannel/echo to forget. Run by every `evaluate` while the
    /// paused turn is still over the line, so it sees the re-decode when that arrives.
    ///
    /// The streaming recogniser gives no partial for most short phrases, and the pause comes
    /// before the re-decode: committing the turn then threw a short answer away.
    /// Without words to decide on, the turn waits for its re-decode; one with too few to stop the
    /// line stays a turn, judged when the line ends.
    internal void ResolveOverlapAtPause(CandidateTurn t, Utterance u)
    {
        var decoded = t.HasFreshTranscript(tolerance: Settings.TranscriptTolerance);
        var text = t.BestText(tolerance: Settings.TranscriptTolerance);
        var line = u.DisplayText + " " + u.SpokenText;
        var decision = Settings.BargeIn.Decide(
            route: Settings.OutputRoute, speechDuration: (t.PauseAt ?? Now) - t.StartedAt, partial: text, interviewerLine: line);
        switch (decision)
        {
            case BargeInPolicy.Decision.TakeOver:
                // The line's echo through the speakers: words only the re-decode heard, and unsure
                // ones. It used to stop the line and be dropped as echo a moment later (12 Nov: up to
                // four stops a minute, each followed by the cut sentence said again).
                if (decoded && Settings.EchoFilter.OverLineReason(route: Settings.OutputRoute, evidence: t.Evidence) is { } reason)
                {
                    Turn = null;
                    SendInput(new InputCommand.CommitTurn());
                    DropFragment(t, text, reason);
                    Log(new SessionEvent.KindType.BargeIn(RawEnum.Of(BargeInPolicy.Decision.Echo), text));
                    return;
                }
                // The re-decode is the first look at the words, and noise that became words has no
                // partial: the noise filter judges it as it would a finished turn before it stops the line.
                if (decoded && FragmentVerdictOf(t, text) is FragmentVerdict.Noise noise)
                {
                    Turn = null;
                    SendInput(new InputCommand.CommitTurn());
                    DropFragment(t, text, noise.Reason);
                }
                else
                {
                    TakeOver();
                }
                break;
            case BargeInPolicy.Decision.KeepListening:
                // Not decisive yet: wait for the re-decode, and keep what it hears if it hears anything.
                // Only a re-decode with no words at all is a turn of nothing.
                if (!(decoded && text.Length == 0)) return;
                Turn = null;
                SendInput(new InputCommand.CommitTurn());
                Log(new SessionEvent.KindType.BargeIn(RawEnum.Of(decision), text));
                break;
            case BargeInPolicy.Decision.Backchannel:
            case BargeInPolicy.Decision.Echo:
                Turn = null;
                SendInput(new InputCommand.CommitTurn());
                Log(new SessionEvent.KindType.BargeIn(RawEnum.Of(decision), text));
                break;
        }
    }

    // MARK: - End of turn

    internal void EvaluateTurnEnd()
    {
        if (Turn is not { } t || t.Speaking || t.Overlap || t.PauseAt is not { } pauseAt) return;
        // Push-to-talk: while the key is held a pause is only a pause; the release ends the turn.
        if (Settings.PushToTalk && TalkHeld && !t.Released) return;
        var silence = Now - pauseAt;
        var text = t.Decoded ?? t.Partial;
        var required = t.Released ? 0 : Settings.TurnPolicy.RequiredSilence(score: t.Score, text: text, phase: Phase);
        if (silence < required)
        {
            ScheduleWake(pauseAt + required);
            return;
        }
        // Prefer the accurate re-decode; wait a little for it before falling back to the partial.
        if (!t.HasFreshTranscript(tolerance: Settings.TranscriptTolerance) && silence < required + Settings.TranscriptWait)
        {
            ScheduleWake(pauseAt + required + Settings.TranscriptWait);
            return;
        }
        DeclareEndOfTurn(t);
    }

    internal void DeclareEndOfTurn(CandidateTurn t)
    {
        Turn = null;
        SendInput(new InputCommand.CommitTurn());
        var text = t.BestText(tolerance: Settings.TranscriptTolerance);
        var pauseAt = t.PauseAt ?? Now;
        // The empty, listening-noise, echo and noise branches keep an early carry-on: on speakers every echo tail would
        // otherwise drop the next stretch the lesson had already asked for.
        if (text.Length == 0)
        {
            if (Run is { } r && r.Speculative && !r.IsEarlyCarryOn) CancelRun(r, restore: false);
            GoOnAfterFalseCut(t);
            return;
        }
        // A listening noise that started over the interviewer's line isn't a turn.
        if (t.BeganDuringInterviewer && Settings.BargeIn.IsBackchannel(text))
        {
            if (Run is { } r && r.Speculative && !r.IsEarlyCarryOn) CancelRun(r, restore: false);
            Log(new SessionEvent.KindType.BargeIn("backchannel", text));
            GoOnAfterFalseCut(t);
            return;
        }
        // The interviewer's own voice back through the speakers, ending as its line ended.
        if (Utterance is null && Settings.EchoFilter.EchoReason(
                route: Settings.OutputRoute, beganDuringLine: t.BeganDuringInterviewer,
                endedAfterLine: ElapsedAt(pauseAt) - LastInterviewerLineEnd, text: text, evidence: t.Evidence,
                line: LastInterviewerLine) is { } echoReason)
        {
            if (Run is { } r && r.Speculative && !r.IsEarlyCarryOn) CancelRun(r, restore: false);
            DropFragment(t, text, echoReason);
            GoOnAfterFalseCut(t);
            return;
        }
        switch (FragmentVerdictOf(t, text))
        {
            case FragmentVerdict.Turn:
                break;
            case FragmentVerdict.Noise noise:
            {
                if (Run is { } r && r.Speculative && !r.IsEarlyCarryOn) CancelRun(r, restore: false);
                DropFragment(t, text, noise.Reason);
                GoOnAfterFalseCut(t);
                return;
            }
            case FragmentVerdict.Unclear unclear:
            {
                // A word that may answer the question just asked: the talker hears it as unclear,
                // to answer or check ("Seven?"), instead of waiting for an answer it was given.
                if (Run is { } r) CancelRun(r, restore: false);
                DropFragment(t, text, unclear.Reason + ", passed on as unclear");
                LastCandidateSpokeAt = ElapsedAt(pauseAt);
                var unclearLatency = new TurnLatency(trigger: RawEnum.Of(RunTrigger.CandidateTurn))
                {
                    SpeechEndedAt = pauseAt, PauseDetectedAt = t.PauseDetectedAt, EndOfTurnAt = Now,
                };
                StartRun(RunTrigger.CandidateTurn, events: [$"[possibly said: \"{text}\" (unclear)]"], latency: unclearLatency);
                return;
            }
        }
        if (t.Evidence?.MeanVoice is { } voice && text.SpokenWords.Count > Settings.NoiseFilter.MaxWords)
        {
            SessionVoices.Add(voice);
            if (SessionVoices.Count > 25) SessionVoices.RemoveRange(0, SessionVoices.Count - 25);
        }
        AppendTranscript(new TranscriptEntry(Speaker.Candidate, text, start: ElapsedAt(t.StartedAt), end: ElapsedAt(pauseAt)));
        LastCandidateSpokeAt = ElapsedAt(pauseAt);
        NoteThinkingTimeRequest(text);
        // A walkthrough, or a stepped lesson's explanation: "okay" or "got it" in the gap is listening, not a turn. Nothing is asked; the lesson goes on after
        // the beat, with the next stretch it may already have asked for.
        if (CarryingOn && Settings.BargeIn.IsBackchannel(text) && !Settings.TurnPolicy.AsksForThinkingTime(text))
        {
            if (Run is { } early && !early.IsEarlyCarryOn) CancelRun(early, restore: false);
            Log(new SessionEvent.KindType.BargeIn("backchannel", text));
            // Its first sound cancelled an answer still being written to their question (`SpeechStarted`): answer it now.
            if (ReplyOwed is not null) AnswerOwedReply();
            return;
        }
        // Words of theirs: what they say now replaces a step they picked and haven't heard yet.
        Walk?.PickedPending = null;
        StepAnswerHeard(text);

        // Reuse the speculative request only if it answers this exact text under the same
        // directives and the same "Not yet:" line (it was computed with this turn counted, but
        // an edit since may have changed what the guards would accept).
        if (Run is { } run && run.Speculative && run.TurnText == text
            && DirectiveKey(run.Directives).SequenceEqual(DirectiveKey(DirectivesForTurn(extra: [.. Directives(forTurn: text),
                .. LostDirectives(LostStateForTurn(text))])))
            && run.MoveNote == PhaseGuards.Note(PhaseFacts()))
        {
            run.Speculative = false;
            run.Latency.EndOfTurnAt = Now;
            Run = run;
            CommitSpeculative();
        }
        else
        {
            if (Run is { } r) CancelRun(r, restore: false);
            var latency = new TurnLatency(trigger: RawEnum.Of(RunTrigger.CandidateTurn))
            {
                SpeechEndedAt = pauseAt, PauseDetectedAt = t.PauseDetectedAt, EndOfTurnAt = Now,
            };
            StartRun(RunTrigger.CandidateTurn, extra: text, latency: latency);
        }
        RequestThinker(ThinkerUpdate.Reason.CandidateTurn, delay: Settings.ThinkerSchedule.TurnDebounce);
    }

    /// Starts the talker at a confident pause on the re-decoded text. Nothing is spoken
    /// until end of turn; if the candidate resumes, the request is cancelled.
    internal void MaybeStartSpeculative()
    {
        if (!Settings.SpeculativeStart || Turn is not { } t || t.Speaking || t.Overlap || t.PauseAt is not { } pauseAt
            || !t.HasFreshTranscript(tolerance: Settings.TranscriptTolerance) || t.Decoded?.Trimmed is not { } text
            || Utterance is not null || Stall is not null || (Settings.PushToTalk && TalkHeld)
            || FragmentVerdictOf(t, text) is not FragmentVerdict.Turn
            || !Settings.TurnPolicy.ShouldStartSpeculatively(score: t.Score, text: text, phase: Phase))
            return;
        if (Run is { } r)
        {
            // An early carry-on stays until end of turn says whether this was words.
            if (!r.Speculative || r.IsEarlyCarryOn || r.TurnText == text) return;
            CancelRun(r, restore: false);
        }
        var latency = new TurnLatency(trigger: RawEnum.Of(RunTrigger.CandidateTurn), speculative: true)
        {
            SpeechEndedAt = pauseAt, PauseDetectedAt = t.PauseDetectedAt,
        };
        StartRun(RunTrigger.CandidateTurn, extra: text, speculative: true, latency: latency);
    }

    internal List<string> DirectiveKey(List<Directive> directives) => directives.Select(d => d.Text).ToList();

    /// Whether this turn is words, noise, or unclear (`NoiseFilter`), judged on the evidence that
    /// came with its fresh transcript and on what was just asked. Push-to-talk turns always
    /// count: holding the key says it was meant.
    ///
    /// Swift's `fragmentVerdict(_:text:)`: the C# name can't be the type's.
    internal FragmentVerdict FragmentVerdictOf(CandidateTurn t, string text)
    {
        if (Settings.PushToTalk || !t.HasFreshTranscript(tolerance: Settings.TranscriptTolerance)) return new FragmentVerdict.Turn();
        var context = new FragmentContext(answersQuestion: AnswersQuestion(t), sessionVoices: SessionVoices);
        return Settings.NoiseFilter.Verdict(text, t.Evidence, context);
    }

    /// The turn began within `NoiseFilter.answerWindow` of an interviewer's line that ended in a
    /// question, with nothing said since and not over a line.
    internal bool AnswersQuestion(CandidateTurn t)
    {
        if (Utterance is not null || t.BeganDuringInterviewer
            || Transcript.LastOrDefault(e => e.Speaker != Speaker.Event) is not { } last || last.Speaker != Speaker.Interviewer)
            return false;
        var line = TrimmingQuestionEnd(last.Text);
        return line.EndsWith('?') && ElapsedAt(t.StartedAt) - (last.End ?? last.Start) <= Settings.NoiseFilter.AnswerWindow;
    }

    /// `trimmingCharacters(in: .whitespacesAndNewlines.union(CharacterSet(charactersIn: "\"'”’)")))`.
    private static string TrimmingQuestionEnd(string text)
    {
        static bool Trimmed(char c) => char.IsWhiteSpace(c) || c is '"' or '\'' or '”' or '’' or ')';
        int start = 0, end = text.Length;
        while (start < end && Trimmed(text[start])) start++;
        while (end > start && Trimmed(text[end - 1])) end--;
        return text[start..end];
    }

    /// The speech that cancelled a reply as a false end of turn came to nothing: answer the
    /// words before it, which are pending in the conversation. Without this they waited for
    /// the next real turn (a recorded Learn session: "can you show it to me on
    /// board", then a dropped "Okay.", then 20 s of silence until "Hello, are you there?").
    ///
    /// With no reply owed, an opening nobody heard is: it is asked for again (`askForOwedIntro`).
    internal void AnswerOwedReply()
    {
        if (ReplyOwed is not { } owed)
        {
            AskForOwedIntro();
            return;
        }
        if (Run is not null || Utterance is not null) return;
        ReplyOwed = null;
        var latency = new TurnLatency(trigger: RawEnum.Of(RunTrigger.CandidateTurn))
        {
            SpeechEndedAt = owed.SpeechEndedAt, PauseDetectedAt = owed.PauseDetectedAt, EndOfTurnAt = Now,
        };
        StartRun(RunTrigger.CandidateTurn, directives: DrawDirective(forTurn: string.Join(" ", Conversation.Pending)), latency: latency);
    }

    /// A turn that stopped the interviewer's line has turned out not to be speech: echo, noise,
    /// a listening noise or nothing. The interviewer carries on from the sentence it was cut in,
    /// instead of waiting in silence for words that never came. On speakers in a recorded Learn
    /// session, seven of eight stops were the line's own echo, and each left the room
    /// silent until the learner spoke ("Why do you pause?"). Not again within `falseCutGap`, so
    /// a room whose echo keeps cutting the line can't loop; then it waits, as before.
    internal void GoOnAfterFalseCut(CandidateTurn t)
    {
        if (!t.CutTheLine || ReplyOwed is not null || Run is not null || Utterance is not null || Stall is not null
            || PausedAt is not null || !(Elapsed - LastFalseCutGoOn >= FalseCutGap))
        {
            AnswerOwedReply();
            return;
        }
        LastFalseCutGoOn = Elapsed;
        Conversation.Withdraw(CutsInMark);
        Log(new SessionEvent.KindType.BargeIn("falseCut", ""));
        StartRun(RunTrigger.AfterFalseCut, directives: [new Directive.FinishFalselyCutLine()]);
    }

    internal const double FalseCutGap = 10;
    /// What a take-over puts in the conversation after the cut line.
    internal const string CutsInMark = "[cuts in]";

    internal void DropFragment(CandidateTurn t, string text, string reason)
    {
        DroppedFragments.Add(new DroppedFragment(ElapsedAt(t.StartedAt), text, reason, t.Evidence!));
        if (DroppedFragments.Count > 20) DroppedFragments.RemoveRange(0, DroppedFragments.Count - 20);
        Log(new SessionEvent.KindType.FragmentDropped(text, reason));
    }

    // MARK: - Push-to-talk

    /// The talk key (or the room's hold button) went down or up. Up ends the turn as soon as
    /// its text is in: no silence to wait out, no turn score to wait for. Only with
    /// `EngineSettings.pushToTalk`; the session gates the microphone itself.
    public Task SetTalkHeld(bool held) => Actor.Run(() =>
    {
        if (!Settings.PushToTalk || held == TalkHeld) return;
        TalkHeld = held;
        if (!Started || Ended || Turn is not { } t) return;
        if (held)
        {
            // Pressed again before the turn went out: it carries on.
            t.Released = false;
        }
        else
        {
            t.Released = true;
            if (t.Speaking)
            {
                t.Speaking = false;
                t.PauseAt = Now;
                t.PauseDetectedAt = Now;
                t.Score = null;
            }
        }
        Turn = t;
        Evaluate();
    });

    // MARK: - Barge-in

    internal void EvaluateBargeIn()
    {
        if (Turn is not { } t || !t.Overlap || Utterance is not { } u || u.StopRequested) return;
        // A reply that is read (the person talks, nothing is spoken) is never cut by speech: it is on screen in a second or two,
        // nobody is interrupted, and a half-shown reply is worth nothing. Their words become their turn when it finishes.
        if (Deps.SpeechOutput is null) return;
        if (u.AudibleAt is null)
        {
            AbandonUnheardReply();
            return;
        }
        // Holding the talk key over the interviewer is asking for the floor, not an echo.
        if (Settings.PushToTalk)
        {
            TakeOver();
            return;
        }
        if (!t.Speaking && t.PauseAt is not null)
        {
            ResolveOverlapAtPause(t, u);
            return;
        }
        var decision = Settings.BargeIn.Decide(
            route: Settings.OutputRoute, speechDuration: Now - t.StartedAt, partial: t.LiveText,
            interviewerLine: u.DisplayText + " " + u.SpokenText);
        if (decision == BargeInPolicy.Decision.TakeOver) TakeOver();
    }

    /// The candidate started talking after end of turn but before the reply was audible:
    /// the end of turn was premature. Drop the reply without a trace and keep their words.
    internal void AbandonUnheardReply()
    {
        if (Utterance is not { } u) return;
        if (Run is { } r && r.UtteranceID == u.Id) CancelRun(r, restore: false);
        Utterance = null;
        u.Continuation?.Finish();
        if (Deps.SpeechOutput is { } output) Actor.Spawn(async () => await output.Stop(u.Id));
        SendInput(new InputCommand.InterviewerSpeaking(false));
        Transcript.RemoveAll(e => e.Id == u.TranscriptID);
        if (u.Prepared is { } p) Conversation.Restore(p);
        // Nobody heard the opening: it is still owed, and the reply to their words carries it (`introOwed`).
        if (Turn is { } t) { t.Overlap = false; Turn = t; }
        Log(new SessionEvent.KindType.BargeIn("beforeAudio", Turn?.LiveText ?? ""));
    }

    /// The candidate takes the floor: stop the line now; history gets only what was heard.
    internal void TakeOver()
    {
        if (Utterance is not { } u || u.StopRequested) return;
        u.StopRequested = true;
        Utterance = u;
        if (Run is { } r && r.UtteranceID == u.Id) CancelRun(r, restore: false);
        if (Turn is { } t) { t.Overlap = false; t.CutTheLine = true; Turn = t; }
        // Pending content follows the interviewer's (truncated) line in history.
        Conversation.Add(CutsInMark);
        Log(new SessionEvent.KindType.BargeIn("takeOver", Turn?.LiveText ?? ""));
        if (Deps.SpeechOutput is { } output)
        {
            SendInput(new InputCommand.InterviewerSpeaking(false));
            Actor.Spawn(async () => await output.Stop(u.Id));
        }
        else
        {
            FinalizeUtterance(heardSpoken: u.HeardSpoken, completed: false);
        }
    }

    // MARK: - Mouth

    internal void HandlePlayback(PlaybackEvent @event)
    {
        switch (@event)
        {
            case PlaybackEvent.Started e:
            {
                if (BackchannelIDs.Contains(e.Id)) return;
                Log(new SessionEvent.KindType.Playback(@event));
                if (Utterance is not { } u || u.Id != e.Id || u.AudibleAt is not null) return;
                u.AudibleAt = Now;
                Utterance = u;
                // `latestLatency` is a copy of the run's (or the line's) latency, as Swift's struct is.
                if (Run is { } r && r.UtteranceID == e.Id)
                {
                    r.Latency.FirstAudioAt = Now;
                    LatestLatency = r.Latency with { };
                }
                else
                {
                    if (u.Latency is { } latency) latency.FirstAudioAt = Now;
                    LatestLatency = u.Latency is { } l ? l with { } : null;
                }
                if (u.IsIntro) ProblemRevealed = true;
                WalkLineSounded(u);
                ShowDueDrawings();
                break;
            }
            case PlaybackEvent.Progress e:
                if (Utterance?.Id != e.Id) return;
                Utterance!.HeardSpoken = e.HeardText;
                ShowDueDrawings();
                break;
            case PlaybackEvent.Finished e:
            {
                if (BackchannelIDs.Remove(e.Id)) return;
                Log(new SessionEvent.KindType.Playback(@event));
                if (Utterance is not { } u || u.Id != e.Id) return;
                FinalizeUtterance(heardSpoken: e.HeardText, completed: e.Completed && !u.StopRequested, endedByMouth: true);
                break;
            }
        }
        Publish();
    }
}
