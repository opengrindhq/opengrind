namespace OpenGrind.Core;

/// Talker turns: building the request, streaming and parsing the reply, filtering and
/// speaking it sentence by sentence, and committing what was heard to history.
public sealed partial class InterviewEngine
{
    // MARK: - Starting a turn

    /// Starts a talker request. Only one exists at a time: a new one cancels the old.
    ///
    /// - Parameters:
    ///   - extra: the candidate turn being answered; it joins history only when committed.
    ///   - events: bracketed events to add first (`[silent for 45 s]`).
    ///   - opener: a stock line to speak immediately, before the model answers (cut-ins).
    ///   - retryOf: the tag a refused reply started with, when this run asks again.
    internal void StartRun(
        RunTrigger trigger, string? extra = null, List<string>? events = null, List<Directive>? directives = null,
        bool speculative = false, string? opener = null, TurnLatency? latency = null, bool isNudge = false,
        ControlTag? retryOf = null)
    {
        if (!Started || Ended) return;
        StartingRun = true;
        if (Utterance is { } u)
        {
            // Should not happen (callers check), but never let two lines overlap.
            if (!u.StopRequested && Deps.SpeechOutput is { } output) Actor.Spawn(() => output.Stop(u.Id));
            FinalizeUtterance(u.HeardSpoken, completed: false);
        }
        if (Run is { } old) CancelRun(old, restore: old.UtteranceID is null && !old.Speculative);
        StartingRun = false;
        if (!speculative)
        {
            ForgetPreflightsNotHeld();
            // Any request the engine makes now is what Go on asked for, or replaces it.
            Walk?.GoOnNow = false;
        }
        // Any reply sent now carries the pending words a false end of turn left owed.
        if (!speculative) ReplyOwed = null;
        foreach (var @event in events ?? []) AddEvent(@event);

        // Until the intro has been heard, whatever is said next is the intro (`introOwed`).
        var carriesIntro = trigger == RunTrigger.Intro || IntroOwed;
        if (carriesIntro && !speculative)
        {
            IntroAskedAtSound = CandidateSounds;
            // `openingUnplayed` describes the latest line of the opening only.
            OpeningUnplayed = false;
        }
        // A Socratic lesson's lost switch and backstop, with the turn being answered counted (`InterviewEngine+Lost.cs`).
        var lostNow = LostStateForTurn(extra);
        var turnDirectives = DirectivesForTurn([.. directives ?? [], .. Directives(extra), .. LostDirectives(lostNow, directives)],
                                               includeCutIn: trigger != RunTrigger.CutIn);
        // Every other request's turn is already in the transcript; a speculative one's isn't yet.
        var state = TurnState(turnDirectives, pendingTurn: speculative ? extra : null);
        // A Codebase interview's history keeps each state short (help keeps its ladder and notes whole): kept whole, the project in it grew every later prompt.
        var prepared = Conversation.Prepare(
            state.Render(), historyState: HoldsHands(Config) ? state.RenderForHistory() : null, extra: extra);
        var request = TalkerPrompt.Request(
            prepared.Messages, Settings.TalkerModel, Settings.TalkerMaxTokens, Settings.TalkerEffort, Settings.TalkerThinking);
        if (!TalkerSeesImages) request = request.ReplacingImages(PictureUnseen);

        RunGeneration += 1;
        var generation = RunGeneration;
        // A copy: the caller's latency stays as it was.
        var lat = latency is { } given ? given with { } : new TurnLatency(RawEnum.Of(trigger));
        lat.Speculative = speculative;
        lat.RequestSentAt = Now;
        var r = new TalkerRun(
            generation: generation, trigger: trigger, speculative: speculative, turnText: extra?.Trimmed,
            prepared: prepared, directives: turnDirectives,
            filter: OutputFilter.NewSession(FilterContext(turnDirectives)), latency: lat);
        r.Opener = opener;
        r.CarriesIntro = carriesIntro;
        if (Walking)
        {
            // A short turn of theirs ("So it's the cache, right?") gets a short answer; a reply that opens a step lifts it.
            if ((trigger == RunTrigger.CandidateTurn || trigger == RunTrigger.Typed) && extra?.Trimmed is { Length: > 0 } turn
                && turn.SpokenWords.Count <= Settings.OutputFilter.ShortTurnWords)
            {
                r.Filter.ShortAnswer = true;
            }
            r.HoldsClosingQuestion = trigger == RunTrigger.CarryOn;
        }
        else if (trigger == RunTrigger.CarryOn && StepCarriesOn)
        {
            // A stepped lesson's stretch of explanation asks nothing; one that opens the next step may end on its question.
            r.HoldsClosingQuestion = true;
        }
        if (LostApplies && lostNow.On)
        {
            // While they're lost, a question that ends the reply isn't said.
            r.HoldsClosingQuestion = true;
            r.CutsClosingQuestion = true;
        }
        r.IsNudge = isNudge;
        r.RetryOf = retryOf;
        r.MoveNote = state.MoveNote;
        r.Repetition = RepetitionGuardFor(trigger, opener, extra);
        r.AskedAtWork = WorkRevision;
        r.AskedAtBoard = BoardRevision;
        r.ToldOutOfRange = Walk?.OutOfRange;
        // A written step's part of the map, held while its question waited: lit by the first reply after the answer was taken.
        if (trigger != RunTrigger.PickedStep && Walk?.Current is { } step && WrittenAnswerTaken(step)) r.MapLight = UnlitPart(step);
        Run = r;
        LastTalkerRequestAt = Elapsed;
        // The note is said once; a speculative request only uses it if it's committed.
        if (!speculative) RepeatNoteDue = false;
        var model = Deps.Talker;
        // The stream is read off the actor, as Swift's static `streamTalker` is; each result hops back to it.
        r.Task = Actor.Spawn(token => Task.Run(() => StreamTalker(model, request, generation, this, token)));
        if (opener is not null) AppendChunk(opener);
        Publish();
    }

    /// The directives for a turn: the caller's, pending one-shots, and the engine's own.
    internal List<Directive> DirectivesForTurn(List<Directive>? extra = null, bool includeCutIn = true)
    {
        List<Directive> all = IntroOwed ? [IntroDirective] : [];
        // Words of theirs before the opening was heard: answer them, then open (`directives(forTurn:)` adds it for a turn being answered).
        if (IntroOwed && !Config.IsHelp && Transcript.Any(e => e.Speaker == Speaker.Candidate)) all.Add(new Directive.AnswerBeforeOpening());
        foreach (var d in (List<Directive>)[.. extra ?? [], .. PendingDirectives, .. ComputedDirectives(includeCutIn)])
        {
            if (!all.Contains(d)) all.Add(d);
        }
        // Not while they ask for a moment ("Sorry, one second"): the okay is all that reply says, and the opening is
        // finished when they're back.
        if (OpeningCut && Phase <= Phase.Clarify && !all.Any(d => d is Directive.FinishFalselyCutLine) && !all.Any(d => d is Directive.FinishCutLine)
            && !all.Any(d => d is Directive.ThinkingTime))
        {
            all.Add(new Directive.FinishCutOpening());
        }
        // A cut-in directive from the caller supersedes the computed one.
        if (all.Any(d => d is Directive.CutIn { OpenerSaid: true }))
        {
            all.RemoveAll(d => d is Directive.CutIn { OpenerSaid: false });
        }
        if (RepeatNoteDue && !all.Any(d => d is Directive.RepeatedLine)) all.Add(new Directive.RepeatedLine());
        return all;
    }

    internal TalkerTurnState TurnState(List<Directive> directives, string? pendingTurn = null)
    {
        var facts = PhaseFacts(pendingTurn: pendingTurn);
        var state = new TalkerTurnState(
            elapsed: Elapsed, totalDuration: TotalSeconds, phase: Phase, phaseElapsed: PhaseElapsed,
            phaseBudget: PhaseGuards.EffectiveBudget(facts), language: Language, code: Code,
            codeEditedAgo: LastTypedAt is { } typed ? Elapsed - typed : (double?)null, lastRun: LatestRun,
            lastRunAgo: TestRuns.Count > 0 ? Elapsed - TestRuns[^1].At : SeedRunAt is { } seed ? Elapsed - seed : (double?)null,
            hintLevelGiven: HintLevelGiven, hintLevels: HintLevels,
            notebook: Notebook, notebookAge: NotebookAt is { } at ? Elapsed - at : (double?)null, clarifications: [.. Clarifications],
            directives: directives.Select(d => d.TextFor(Config.Dossier.Format, Config.Dossier.DesignRound)).ToList(), stallAvailable: StallAvailable);
        state.Format = Config.Dossier.Format;
        state.Round = Config.Dossier.DesignRound;
        state.BuildStageLine = BuildStageLine;
        if (Config.Dossier.IsCodebaseRound)
        {
            state.CodebaseLines = CodebaseLines(forThinker: false);
            // The voice sees only the examples of a run, as the room shows them.
            state.LastRun = CodebaseShownRun(LatestRun);
            var context = FilterContext([]);
            context.HoldsThroughWrapUp = true;
            var filter = OutputFilter;
            var held = context;
            state.DropsNoteLine = line => filter.Leaks(line, held);
        }
        state.DrewAgo = LastDrewAt is { } drew ? Elapsed - drew : null;
        state.LinesWritten = CodeLinesWritten;
        state.StartedIn = LanguageSwitches.Count == 0 ? null : Config.Language;
        state.LastRunAt = TestRuns.Count > 0 ? TestRuns[^1].At : null;
        state.Yours = YoursLineNow;
        state.NotebookCurrent = NotebookIsCurrent;
        state.ShowsDueHint = directives.Any(d => d is Directive.Hint);
        state.MoveNote = PhaseGuards.Note(facts);
        state.DrawingAgo = DrawingAgo;
        state.Untimed = Teaching;
        state.SolutionLine = SolutionLine;
        state.LessonLine = LessonLine();
        state.Standing = LostStanding(LostStateForTurn(pendingTurn));
        TalkerReportOffered = null;
        if (Teaching) state.BoardDrawings = TeachingBoardLine(); else if (Config.UsesCues) state.BoardDrawings = CueBoardLine(forThinker: false);
        state.DrawingProblems = DrawingProblems;
        DrawingProblemsTold = DrawingTrouble.Count;
        state.BoardNews = [.. BoardNews];
        BoardNewsTold = BoardNews.Count;
        return state;
    }

    /// The repetition check for a new reply: none for the intro (nothing to repeat), a line a
    /// pause or a sound that wasn't speech cut (they missed it, so saying it again is the point),
    /// a cut-in whose opener is already playing (the model only adds a question to a stock line),
    /// or a turn that asks the interviewer to say it again, where a repeat is the right answer.
    ///
    /// Swift's `repetitionGuard(for:opener:turnText:)`: in C# a method named `RepetitionGuard` would hide the type.
    internal RepetitionGuard? RepetitionGuardFor(RunTrigger trigger, string? opener, string? turnText)
    {
        var s = Settings.Repetition;
        // A carry-on is checked: a stretch said again is the failure to catch. A picked step is the learner asking to hear it.
        if (!s.Enabled || trigger == RunTrigger.Intro || trigger == RunTrigger.AfterPause || trigger == RunTrigger.AfterFalseCut
            || trigger == RunTrigger.PickedStep || opener is not null) return null;
        if (turnText is not null && s.AsksForRepeat(turnText)) return null;
        var check = new RepetitionGuard(RecentLines(), s.MinWords);
        return check.IsEmpty ? null : check;
    }

    /// What the output filter needs for this reply. The candidate's text is their speech and
    /// the code they wrote, not the starter's lines (`OutputFilter.ownCode`).
    internal OutputFilter.Context FilterContext(List<Directive> directives)
    {
        var level = HintLevelGiven;
        foreach (var d in directives)
        {
            if (d is Directive.Hint hint) level = Math.Max(level, hint.Level);
        }
        var said = string.Join(" ", Transcript.Where(e => e.Speaker == Speaker.Candidate).Select(e => e.Text))
            + "\n" + OpenGrind.Core.OutputFilter.OwnCode(Code, StarterCode) + BuildTextRead + CodebaseTextRead;
        var context = new OutputFilter.Context(Phase, hintLevelReached: level, candidateText: said, recentLines: RecentLines());
        // What they said since the interviewer last spoke.
        var since = new List<string>();
        for (var i = Transcript.Count - 1; i >= 0 && Transcript[i].Speaker != Speaker.Interviewer; i--)
        {
            if (Transcript[i].Speaker == Speaker.Candidate) since.Insert(0, Transcript[i].Text);
        }
        context.LastCandidateTurn = string.Join(" ", since);
        // Help's wrap-up still holds the technique's words back until the solution is shown.
        // A Codebase Interview holds a bug's words back through wrap-up: a bug never found is never named.
        context.HoldsThroughWrapUp = HelpHoldsBack || Config.Dossier.IsCodebaseRound;
        context.Teaching = Teaching;
        context.Walking = Walking;
        return context;
    }

    /// Said when the talker answers a question put to it with [WAIT] twice.
    internal const string DirectQuestionFallback = "Your call. Go with the one you think matters most, and tell me why.";

    /// The phase's neutral line, one not said in the last few lines.
    internal string FallbackLine() =>
        OpenGrind.Core.OutputFilter.FallbackLine(Phase, RecentLines(), Teaching, Walking);

    /// The interviewer's last lines, as many as the repetition guard compares with.
    internal List<string> RecentLines() =>
        Transcript.Where(e => e.Speaker == Speaker.Interviewer && e.Text.Length > 0).TakeLast(Settings.Repetition.Window)
            .Select(e => e.Text).ToList();

    /// Cancels a talker request. `restore` puts its candidate text back into pending
    /// content (for committed requests nobody heard an answer to).
    internal void CancelRun(TalkerRun r, bool restore)
    {
        r.Task?.Cancel();
        if (Run?.Generation == r.Generation) Run = null;
        if (restore) Conversation.Restore(r.Prepared);
    }

    // MARK: - Streaming

    /// Runs off the actor: reads the model stream, parses tags and sentences, and hands
    /// results to the engine. Stops when the engine says the reply is no longer wanted.
    internal static async Task StreamTalker(
        IChatModel model, ChatRequest request, int generation, InterviewEngine engine, CancellationToken cancellation)
    {
        var parser = new TalkerReplyParser();
        var sawToken = false;
        try
        {
            await foreach (var @event in model.Stream(request).WithCancellation(cancellation))
            {
                cancellation.ThrowIfCancellationRequested();
                switch (@event)
                {
                    case ChatEvent.FirstByte:
                        await engine.Actor.Run(() => engine.TalkerFirstByte(generation));
                        break;
                    case ChatEvent.TextDelta delta:
                    {
                        var outputs = parser.Feed(delta.Value);
                        var first = !sawToken;
                        sawToken = true;
                        if (!await engine.Actor.Run(() => engine.TalkerDelta(generation, delta.Value, outputs, first))) return;
                        break;
                    }
                    case ChatEvent.Completed completed:
                    {
                        var outputs = parser.Finish();
                        await engine.Actor.Run(() => engine.TalkerCompleted(generation, outputs, completed.Value));
                        return;
                    }
                }
            }
            cancellation.ThrowIfCancellationRequested();
            await engine.Actor.Run(() => engine.TalkerFailed(generation, new ChatModelError.NoCompletion()));
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            return;
        }
        catch (Exception error)
        {
            // A cancellation not ours (an HTTP timeout throws one) is a failure, as Swift's URLError is.
            if (cancellation.IsCancellationRequested) return;
            await engine.Actor.Run(() => engine.TalkerFailed(generation, error));
        }
    }

    internal void TalkerFirstByte(int generation)
    {
        if (Run is not { } r || r.Generation != generation) return;
        r.Latency.FirstByteAt = Now;
    }

    /// Returns false when the stream should stop (stale, `[WAIT]`, a stall, or a refused move).
    internal bool TalkerDelta(int generation, string raw, List<TalkerReplyParser.Output> outputs, bool firstToken)
    {
        if (Run is not { } r || r.Generation != generation) return false;
        if (firstToken) r.Latency.FirstTokenAt = Now;
        r.Raw += raw;
        foreach (var output in outputs)
        {
            if (Run is not { } current || current.Generation != generation) return false;
            if (current.Speculative)
            {
                // Swift reads `current.buffered` from its copy, before the append.
                var nothingBuffered = current.Buffered.Count == 0;
                current.Buffered.Add(output);
                // A speculative [WAIT] needs nothing more from the model.
                if (output is TalkerReplyParser.Output.Tag { Value: ControlTag.Wait } && nothingBuffered) current.Waited = true;
            }
            else
            {
                Apply(output);
            }
        }
        Publish();
        if (Run is not { } now || now.Generation != generation) return false;
        return !(now.Waited || now.Stalled || now.ClosedEarly);
    }

    internal void TalkerCompleted(int generation, List<TalkerReplyParser.Output> outputs, ChatCompletion completion)
    {
        if (Run is not { } r || r.Generation != generation) return;
        Usage.Record(completion.Usage, completion.Model, ChatRequest.PurposeType.Talker);
        Log(new SessionEvent.KindType.ModelCall(ChatRequest.PurposeType.Talker, completion.Model, completion.Usage, completion.StopReason,
            completion.TimeToFirstToken, completion.TotalTime));
        r.Completion = completion;
        foreach (var output in outputs)
        {
            if (Run is not { } current || current.Generation != generation) return;
            if (current.Speculative) current.Buffered.Add(output); else Apply(output);
        }
        if (Run is { } now && now.Generation == generation && !now.Speculative) FinishRun();
        Publish();
    }

    /// The talker failed after its client's retries (a few seconds at most, `RetryPolicy.lowLatency`).
    ///
    /// The interview pauses, clock and all, and the snapshot carries the failure for the room
    /// to explain, with Retry and Switch model; nothing is spoken in its place. There is no
    /// stock "sorry" line and no backup model: by the user's choice the app never carries on
    /// on a model nobody picked, and a line covering for a model that will fail again only
    /// delays the moment the person learns why. What the candidate said
    /// goes back into the pending turn, so `retryTalker()` asks the same thing again.
    internal void TalkerFailed(int generation, Exception error)
    {
        if (Run is not { } r || r.Generation != generation) return;
        var failure = ModelFailure.Of(error, ChatRequest.PurposeType.Talker, Deps.Talker.ProviderName, Settings.TalkerModel);
        Log(new SessionEvent.KindType.Notice(new EngineNotice(
            Elapsed, EngineNotice.KindType.ModelError, $"The interviewer's model failed ({RawEnum.Of(failure.Kind)}): {failure.Detail}")));
        if (r.Speculative)
        {
            // The committed request at end of turn will ask again, and pause if it fails too.
            Run = null;
            Publish();
            return;
        }
        (RunTrigger Trigger, List<Directive> Directives)? retry = null;
        if (r.Delivered > 0 || r.Stalled)
        {
            // Part of the line was heard: keep it, and ask nothing again on retry.
            FinishRun();
        }
        else
        {
            Run = null;
            if (Utterance is { } u && u.Id == r.UtteranceID)
            {
                // A cut-in opener is already out; close the line on it.
                FinishUtterance([]);
            }
            else if (r.Directives.Any(d => d is Directive.TimeUp))
            {
                // Time is up anyway: close the interview on the stock line rather than pause it.
                SpeakStockLine(Settings.Lines.TimeUpFallback, r.Prepared, [new FinishAction.EndInterview(EndReason.TimeUp)]);
                Publish();
                return;
            }
            else
            {
                Conversation.Restore(r.Prepared);
                if (r.Trigger.IsOwed) retry = (r.Trigger, r.Directives);
            }
        }
        TalkerFailure = failure;
        TalkerRetry = retry;
        _ = Pause();
        // `talkerRetry` says what Retry asks; a line part-heard here stays as it was.
        PausedWork.Ask = null;
        PausedWork.LineCut = false;
    }

    /// Clears a talker failure and resumes the interview: the clock runs again and the failed
    /// request is asked again (on the talker in place now, after `replaceTalker` if the room
    /// switched model).
    public Task RetryTalker() => Actor.Run(() =>
    {
        if (TalkerFailure is null || !Started || Ended) return;
        TalkerFailure = null;
        var retry = TalkerRetry;
        TalkerRetry = null;
        // The retry asks for itself: nothing else (an owed opening) is started as the clock runs again.
        StartingRun = retry is not null;
        _ = Resume();
        StartingRun = false;
        Log(new SessionEvent.KindType.Notice(new EngineNotice(Elapsed, EngineNotice.KindType.ModelError, "Retrying the interviewer's model.")));
        if (retry is { } again)
        {
            StartRun(again.Trigger, directives: again.Directives);
        }
        else
        {
            Publish();
        }
    });

    /// Puts another model in the talker's place for the rest of the interview. Takes effect
    /// on the next request; the conversation, transcript and code are untouched.
    public Task ReplaceTalker(IChatModel model, string modelID, Effort? effort, ThinkingMode thinking, int maxTokens) => Actor.Run(() =>
    {
        if (Run is { } r)
        {
            CancelRun(r, restore: r.UtteranceID is null && !r.Speculative);
            // The engine dropped that request, not their sound: the new model is asked for the opening.
            if (r.CarriesIntro && r.UtteranceID is null) IntroAskedAtSound = null;
            // A line already started ends on what was written: it plays out and is committed, and an opening nobody heard stays owed.
            if (r.UtteranceID is { } id && Utterance?.Id == id && Utterance?.FeedDone == false) FinishUtterance([]);
        }
        var sawImages = TalkerSeesImages;
        Deps.Talker = model;
        Settings.TalkerModel = modelID;
        Settings.TalkerEffort = effort;
        Settings.TalkerThinking = thinking;
        Settings.TalkerMaxTokens = maxTokens;
        // A model that sees differently gets the board its own way (the picture, or the note).
        if (TalkerSeesImages != sawImages) AttachBoardForTalker();
        Log(new SessionEvent.KindType.Notice(new EngineNotice(
            Elapsed, EngineNotice.KindType.ModelError, $"The interviewer's model is now {modelID} ({model.ProviderName}).")));
        Publish();
    });

    /// What a person reads in a notice: the error's own description (`ChatModelError` and
    /// `StructuredReplyError` say what happened and what to do), else its debug text.
    internal static string Describe(Exception error) => error.Message;

    // MARK: - Applying the reply

    /// Commits a speculative request at end of turn: replays what it buffered.
    internal void CommitSpeculative()
    {
        if (Run is not { } r) return;
        r.Speculative = false;
        r.Latency.Speculative = true;
        ReplyOwed = null;
        if (r.Directives.Any(d => d is Directive.RepeatedLine)) RepeatNoteDue = false;
        var buffered = r.Buffered;
        r.Buffered = [];
        var alreadyWaited = r.Waited;
        r.Waited = false;
        if (alreadyWaited)
        {
            Apply(new TalkerReplyParser.Output.Tag(ControlTag.Wait));
            return;
        }
        foreach (var output in buffered)
        {
            if (Run?.Generation != r.Generation) return;
            Apply(output);
        }
        if (Run is { } current && current.Generation == r.Generation && current.Completion is not null) FinishRun();
    }

    internal void Apply(TalkerReplyParser.Output output)
    {
        if (Run is not { } r) return;
        switch (output)
        {
            case TalkerReplyParser.Output.Tag tagged:
            {
                var tag = tagged.Value;
                // The parser reports a tag only when it opens the reply: nothing has been said yet.
                r.Tags.Add(tag);
                switch (tag)
                {
                    case ControlTag.Wait:
                        if (!(r.Delivered == 0 && r.Opener is null && !r.Stalled)) break;
                        if (WaitAnswersADirectQuestion(r))
                        {
                            LogGuard($"[WAIT] to a question for the interviewer (\"{r.TurnText ?? ""}\"): asked again for an answer");
                            AskAgain(r, new Directive.AnswerDirectQuestion(), retryOf: ControlTag.Wait);
                        }
                        else if (r.RetryOf == ControlTag.Wait && r.Directives.Any(d => d is Directive.AnswerDirectQuestion) && Config.Dossier.IsDesign)
                        {
                            // A design interview asked again for an answer and still [WAIT]: the candidate isn't left in silence. Three "do you want X or
                            // Y?" questions in one interview went unanswered until they asked again (13 Dec).
                            LogGuard("[WAIT] again to their question: said the stock answer");
                            Run?.ClosedEarly = true;
                            AppendChunk(DirectQuestionFallback);
                            Run?.Delivered += 1;
                            FinishRun();
                        }
                        else
                        {
                            FinishWaited();
                        }
                        break;
                    case ControlTag.NeedThinker:
                        // Not on the reply that owes the opening: its holding line would pass for the opening. Bare, it gets the stock one.
                        if (r.Delivered == 0 && r.Opener is null && StallAvailable && !r.CarriesIntro
                            && (r.Trigger == RunTrigger.CandidateTurn || r.Trigger == RunTrigger.Typed))
                        {
                            BeginStall();
                        }
                        break;
                    case ControlTag.End or ControlTag.ToCoding or ControlTag.ToTesting or ControlTag.ToFollowUps or ControlTag.ToWrapUp:
                        HandlePhaseRequest(tag);
                        break;
                    case ControlTag.YourTurn:
                        // The learner asked to write it, or took the teacher's offer: the reply hands over in its own words.
                        if (!BeginYourTurn(reason: $"the teacher's {tag.Literal}"))
                        {
                            LogGuard($"ignored {tag.Literal}: no walkthrough with code to hand over, or it was handed over already");
                        }
                        break;
                }
                break;
            }
            case TalkerReplyParser.Output.StrayTag stray:
                r.StrayTags.Add(stray.Text);
                break;
            case TalkerReplyParser.Output.Step step:
                ApplyStep(step.Number);
                break;
            case TalkerReplyParser.Output.LateEnd late:
                HandleLateEnd(late.Text);
                break;
            case TalkerReplyParser.Output.Board board:
                if (r.Waited || r.Stalled || r.ClosedEarly) return;
                // The parser gives a tag just before the sentence it sits in: it is read with that sentence.
                r.WaitingBoards.Add((board.Raw, board.At));
                break;
            case TalkerReplyParser.Output.Sentence sentence:
                if (r.Waited || r.Stalled || r.ClosedEarly) return;
                AcceptWaitingBoards(sentence: sentence.Text);
                Deliver(sentence.Text);
                break;
        }
    }

    /// A `[TO_*]` or `[END]` tag opening the reply: a request the phase guards judge.
    internal void HandlePhaseRequest(ControlTag tag)
    {
        if (Run is not { } r) return;
        switch (PhaseGuards.Verdict(tag, PhaseFacts()))
        {
            case PhaseVerdict.Accept:
                if (tag == ControlTag.End)
                {
                    Run?.EndRequested = true;
                }
                else if (tag.TargetPhase is { } target)
                {
                    SetPhase(target, reason: $"talker {tag.Literal}");
                    Run?.Moved = true;
                }
                break;
            case PhaseVerdict.Ignore:
                break;
            case PhaseVerdict.Refuse refused:
                var reason = refused.Reason;
                LogGuard($"refused {tag.Literal} in {RawEnum.Of(Phase)}: {reason}");
                if (r.Opener is not null)
                {
                    // A cut-in's opener is already playing: let its question through, without the move.
                    return;
                }
                if (r.RetryOf is not null && Config.Dossier.IsDesign && !Stepping && tag == ControlTag.ToWrapUp)
                {
                    // A design interview's wrap-up refused twice, near its close: the retry's words stand, without the move. Said
                    // as "What do you think?", the retry lost its closing question with five minutes left (13 Dec).
                    return;
                }
                if (r.RetryOf is not null)
                {
                    // Refused twice in a row: say the phase's neutral line rather than the reply,
                    // which would announce the move. A stepped lesson's carries on: its refusal says not to ask
                    // where to go next, and "Where would you like to go from here?" was said after it (13 Dec).
                    Run?.ClosedEarly = true;
                    AppendChunk(Stepping ? OutputFilter.FallbackLine(Phase, RecentLines(), walking: true) : FallbackLine());
                    Run?.Delivered += 1;
                    FinishRun();
                    return;
                }
                // Nothing has been said: drop this reply and ask again, saying why. One extra
                // request on this turn, and no line that announces a move the interview won't make.
                AskAgain(r, Stepping ? new Directive.LessonMoveRefused(tag, reason) : new Directive.MoveRefused(tag, Phase, reason), retryOf: tag);
                break;
        }
    }

    /// An `[END]` after the reply's first words, most often after the goodbye. The words around it
    /// are the goodbye and are said; the interview ends after them if the guards would have let
    /// an opening `[END]` through. Before this, such a tag was removed and a talker that always
    /// wrote it there never ended the interview (18 Nov: 7 goodbyes in a row, 11 minutes past
    /// wrap-up). Nothing here asks the talker again: what was said can't be unsaid.
    internal void HandleLateEnd(string raw)
    {
        if (Run is not { } r || r.Waited || r.Stalled || r.ClosedEarly) return;
        if (r.EndRequested) return;
        if (r.Moved)
        {
            // A reply that moved the interview to wrap-up ends on a question for the candidate:
            // the end comes on their answer, not on this reply.
            r.StrayTags.Add(raw);
            return;
        }
        if (r.Delivered == 0 && r.Opener is null)
        {
            // Nothing has been said yet (what came first was cut by the filter), so it is an
            // opening tag: a refusal can still drop the reply and ask again.
            r.Tags.Add(ControlTag.End);
            HandlePhaseRequest(ControlTag.End);
            return;
        }
        switch (PhaseGuards.Verdict(ControlTag.End, PhaseFacts()))
        {
            case PhaseVerdict.Accept:
                Run?.Tags.Add(ControlTag.End);
                Run?.EndRequested = true;
                break;
            case PhaseVerdict.Ignore:
                break;
            case PhaseVerdict.Refuse refused:
                LogGuard($"refused [END] in {RawEnum.Of(Phase)} after words were said: {refused.Reason}; the reply stands and the interview goes on");
                break;
        }
    }

    /// A `[WAIT]` that opens the first reply to a candidate turn asking the interviewer something
    /// (`DirectQuestionSettings`). A turn asking for time to think is left alone: its directive
    /// allows `[WAIT]`.
    internal bool WaitAnswersADirectQuestion(TalkerRun r)
    {
        if (r.RetryOf is not null || !(r.Trigger == RunTrigger.CandidateTurn || r.Trigger == RunTrigger.Typed) || r.TurnText is not { } text
            || Settings.TurnPolicy.AsksForThinkingTime(text)) return false;
        return Settings.DirectQuestions.AsksTheInterviewer(text, Phase);
    }

    /// Drops a reply nothing of which has been said and asks the talker again for the same turn,
    /// with one more directive. The run it starts is never asked again (`retryOf`). Pending events
    /// are still pending (the first run never committed), so they go out once.
    internal void AskAgain(TalkerRun r, Directive directive, ControlTag retryOf)
    {
        CancelRun(r, restore: false);
        var latency = new TurnLatency(RawEnum.Of(r.Trigger))
        {
            SpeechEndedAt = r.Latency.SpeechEndedAt,
            PauseDetectedAt = r.Latency.PauseDetectedAt,
            EndOfTurnAt = r.Latency.EndOfTurnAt,
        };
        List<Directive> directives = [.. r.Directives.Where(d => d is not (Directive.MoveRefused or Directive.LessonMoveRefused)), directive];
        StartRun(r.Trigger, extra: r.TurnText, directives: directives, latency: latency, isNudge: r.IsNudge, retryOf: retryOf);
    }

    /// `[WAIT]`: say nothing. The candidate's words join history; no reply follows them.
    ///
    /// A walkthrough then holds until the learner speaks, types or presses Go on. A carry-on that came to nothing without
    /// a `[WAIT]` (`holds` false) is counted instead: the next one asks again, and a second holds (`NoteEmptyCarryOn`).
    internal void FinishWaited(bool holds = true)
    {
        if (Run is not { } r) return;
        if (r.CarriesIntro && !r.Speculative && IntroOwed)
        {
            // The opening is owed, and asking again could loop: the stock opening is said instead.
            Run = null;
            r.Task?.Cancel();
            RunAnswered(r.Directives);
            LogReply(r, spoken: null);
            LogGuard("the reply that owed the opening said nothing; said the stock opening instead");
            SpeakStockLine(Settings.Lines.IntroFallback, r.Prepared, [new FinishAction.IntroDone()]);
            return;
        }
        Run?.Waited = true;
        RunAnswered(r.Directives);
        Conversation.Commit(r.Prepared, interviewerSaid: null);
        LogReply(r, spoken: null);
        r.Task?.Cancel();
        Run = null;
        if (CarryingOn)
        {
            if (holds) Walk?.Held = true; else NoteEmptyCarryOn();
        }
    }

    /// The reply for the session log, and what the guards removed from it.
    internal void LogReply(TalkerRun r, string? spoken)
    {
        Log(new SessionEvent.KindType.TalkerReply(new TalkerReplyRecord(
            RawEnum.Of(r.Trigger), [.. r.Tags], r.Raw, spoken, [.. r.Filter.Dropped],
            r.Directives.Select(d => d.TextFor(Config.Dossier.Format, Config.Dossier.DesignRound)).ToList(), r.Completion?.StopReason,
            step: r.StepWritten)));
        if (r.StrayTags.Count > 0)
        {
            var counts = new Dictionary<string, int>();
            foreach (var tag in r.StrayTags) counts[tag] = counts.GetValueOrDefault(tag) + 1;
            var list = counts.ToList();
            list.Sort((a, b) => a.Value != b.Value ? b.Value.CompareTo(a.Value) : string.CompareOrdinal(a.Key, b.Key));
            var named = list.Select(p => p.Value > 1 ? $"{p.Key}×{p.Value}" : p.Key);
            LogGuard($"removed {r.StrayTags.Count} tag{(r.StrayTags.Count == 1 ? "" : "s")} not at the start of the reply: "
                     + string.Join(", ", named));
        }
    }

    /// Tags after the reply's last sentence. In a lesson, when that sentence was cut for length, they go with it: a cut opening's
    /// last note ("20K page loads a second") went up alone while its number and the three before it were never said (13 Dec).
    /// An interview's follow the last sentence heard, as a tag before the cut does (round four).
    internal List<PlacedDrawing> TrailingDrawings(TalkerRun finished)
    {
        if (!finished.LastCut || finished.Drawings.Count == 0 || (Config.UsesCues && BoardRoom == BoardRoom.Interview)) return finished.Drawings;
        foreach (var drawing in finished.Drawings.Select(p => p.Drawing))
        {
            LogGuard($"dropped a board tag (its sentence was cut for length): {drawing.Tag}");
            NoteDrawingProblem(drawing.Tag, "not drawn: your reply ran long and the sentence it went with was cut; draw it when you say it, in a shorter reply",
                               thinker: "not drawn: the voice's reply ran long and the sentence it went with was cut; a line that carries a tag is short");
        }
        return [];
    }

    /// `[NEED_THINKER]`: say the stock holding line, force a thinker run, ask again later.
    internal void BeginStall()
    {
        if (Run is null) return;
        Run?.Stalled = true;
        LastStallAt = Elapsed;
        Stall = new StallState(startedAt: Elapsed, notebooksAtStart: NotebooksReceived, failuresAtStart: ThinkerFailures);
        AppendChunk(Settings.Lines.StallLine(StallsSaid));
        StallsSaid += 1;
        RequestThinker(ThinkerUpdate.Reason.Stall, delay: 0);
        FinishRun();
    }

    internal void Deliver(string sentence)
    {
        if (Run is not { } r) return;
        var droppedBefore = r.Filter.Dropped.Count;
        if (r.Filter.Process(sentence) is not { } text)
        {
            if (r.Filter.Dropped.Count > droppedBefore && r.Filter.Dropped[^1] == OutputFilter.DropReason.LengthCap) r.LastCut = true;
            // The filter session records why the sentence was dropped. Cut for length, it takes
            // the drawings tagged for it along: a picture whose words nobody hears is unexplained.
            // On 12 Nov a first reply lost eight sentences to the cap, and its diagram of
            // "retrieval", "ranker" and "rerank" still went up ("What is retrieval? What is ranker?").
            if (r.Filter.Dropped.Count > droppedBefore && r.Filter.Dropped[^1] == OutputFilter.DropReason.LengthCap && r.Drawings.Count > 0)
            {
                // Round four: in an interview on the new board, a tag standing between the last sentence heard and the first one
                // cut ("…from the middle. [BOARD …] What should…?") follows the reply's last sentence, as a tag after it does:
                // what it shows is an input or a one-line note, which needs no words of the cut question. In the round-four
                // interviews the cap often cut a closing question, and one input went with it. A lesson's drawing
                // still goes with its sentence.
                var firstCut = r.Filter.Dropped.Count(d => d == OutputFilter.DropReason.LengthCap) == 1 && r.Delivered > 0
                    && Config.UsesCues && BoardRoom == BoardRoom.Interview;
                if (firstCut) r.BeforeCut = [.. r.BeforeCut, .. r.Drawings.Where(d => d.At == 0)];
                var cut = firstCut ? r.Drawings.Where(d => d.At != 0).ToList() : r.Drawings;
                foreach (var drawing in cut.Select(p => p.Drawing))
                {
                    LogGuard($"dropped a board tag (its sentence was cut for length): {drawing.Tag}");
                    NoteDrawingProblem(drawing.Tag, "not drawn: your reply ran long and the sentence it went with was cut; draw it when you say it, in a shorter reply",
                                       thinker: "not drawn: the voice's reply ran long and the sentence it went with was cut; a line that carries a tag is short");
                }
                r.Drawings = [];
            }
            return;
        }
        r.Delivered += 1;
        r.LastCut = false;
        if (r.Latency.FirstSentenceAt is null) r.Latency.FirstSentenceAt = Now;
        List<string> release = [text];
        List<List<PlacedDrawing>>? releaseTags = null;
        if (r.Repetition is { } check)
        {
            var words = RepetitionGuard.KeyWords(text);
            if (words.Count == 0 && r.Held.Count == 0)
            {
                // "Okay." can't make a repeat on its own: say it now.
            }
            else
            {
                r.Held = [.. r.Held, text];
                r.HeldTags = [.. r.HeldTags, r.Drawings];
                r.Drawings = [];
                r.HeldWords = [.. r.HeldWords, .. words];
                if (check.MightRepeat(r.HeldWords))
                {
                    release = [];
                }
                else
                {
                    // It has gone its own way: say what was held and stop checking.
                    release = r.Held;
                    releaseTags = r.HeldTags;
                    r.Held = [];
                    r.HeldTags = [];
                    r.HeldWords = [];
                    r.Repetition = null;
                }
            }
        }
        if (releaseTags is null)
        {
            foreach (var line in release) SayLine(line);
            return;
        }
        foreach (var (line, tags) in release.Zip(releaseTags))
        {
            Run?.Drawings = tags;
            SayLine(line);
        }
    }

    /// Says a sentence of the reply. A walkthrough's carry-on holds a question until a sentence follows it: a stretch that
    /// ended on one previewed the next step's question ("Which of those keys should send a request?") and left the learner
    /// unsure whether to answer (`SettleClosingQuestion`).
    internal void SayLine(string line)
    {
        if (Run is not { HoldsClosingQuestion: true } r) { AppendChunk(line); return; }
        if (r.ClosingQuestion is { } held)
        {
            r.ClosingQuestion = null;
            var tags = r.Drawings;
            r.Drawings = held.Tags;
            AppendChunk(held.Line);
            r.Drawings = tags;
        }
        if (!EndsOnAQuestion(line)) { AppendChunk(line); return; }
        r.ClosingQuestion = (line, r.Drawings);
        r.Drawings = [];
    }

    /// The reply ended on the question it held. Said when it is all the reply says, at the recap (its one "anything to go
    /// over?"), on the code step (the offer to write it themselves) and on a step that may check in; otherwise it isn't said,
    /// and its drawings go with it.
    internal void SettleClosingQuestion()
    {
        if (Run is not { ClosingQuestion: { } held } r) return;
        r.ClosingQuestion = null;
        var saidMore = r.UtteranceID is { } id && Utterance is { } u && u.Id == id && u.Chunks.Count > 0;
        if (saidMore && (r.CutsClosingQuestion || !ClosingQuestionAllowed(r.Step)))
        {
            LogGuard((r.CutsClosingQuestion ? "a reply ended on a question while they were lost, and it wasn't said: "
                : "a stretch ended on a question and it wasn't said: ") + held.Line);
            foreach (var drawing in held.Tags.Select(p => p.Drawing))
            {
                LogGuard($"dropped a board tag (its sentence, a stretch's closing question, wasn't said): {drawing.Tag}");
            }
            return;
        }
        var trailing = r.Drawings;
        r.Drawings = held.Tags;
        AppendChunk(held.Line);
        r.Drawings = trailing;
    }

    /// At the end of a reply, held sentences are either a repeat (dropped) or not (said).
    /// Returns true if they were a repeat.
    internal bool SettleHeldSentences()
    {
        if (Run is not { } r || r.Held.Count == 0) return false;
        // Swift reads these from its copy of the run, taken before they are cleared.
        var held = r.Held;
        var heldTags = r.HeldTags;
        var heldWords = r.HeldWords;
        r.Held = [];
        r.HeldTags = [];
        r.HeldWords = [];
        if (r.Repetition is { } check && check.Repeats(heldWords))
        {
            LogGuard($"a reply repeated one of the last {Settings.Repetition.Window} lines and wasn't said: "
                     + string.Join(" ", held));
            // What was tagged in them goes too: a picture whose words nobody hears is unexplained.
            foreach (var drawing in heldTags.SelectMany(t => t).Select(p => p.Drawing))
            {
                LogGuard($"dropped a board tag (its sentence repeated a recent line and wasn't said): {drawing.Tag}");
            }
            RepeatNoteDue = true;
            return true;
        }
        // Tags after the reply's last sentence wait for `attachTrailingDrawings`.
        var trailing = r.Drawings;
        foreach (var (line, tags) in held.Zip(heldTags))
        {
            Run?.Drawings = tags;
            SayLine(line);
        }
        Run?.Drawings = trailing;
        return false;
    }

    /// The model has finished (or stalled): close the line, or treat silence as `[WAIT]`.
    internal void FinishRun()
    {
        if (Run?.Speculative != false) return;
        // Tags after the reply's last sentence, then the cues still waiting for a figure this reply never showed.
        AcceptWaitingBoards(sentence: Utterance?.Chunks.LastOrDefault()?.Display ?? "");
        DropCuesWaitingForFigures();
        if (Run is not { } r) return;
        if (SettleHeldSentences() && Utterance is null)
        {
            // Nothing else was said: the repeat counts as `[WAIT]`.
            FinishWaited(holds: !r.Trigger.WalksOn);
            if (r.EndRequested) Actor.Spawn(() => End(EndReason.Completed));
            return;
        }
        SettleClosingQuestion();
        if (CarryingOn && !r.Stalled && r.Delivered == 0 && r.Opener is null && !r.EndRequested && (r.Trigger.WalksOn || r.StepWritten is not null)
            && r.Completion?.StopReason != ChatCompletion.StopReasonType.Refusal)
        {
            // A walkthrough's stretch with nothing sayable (a bare step tag, a reply filtered to nothing, the token cap): no
            // stock line, which would only fill the gap. A bare tag leaves a note, and the next carry-on asks again. It
            // counts as an empty carry-on whatever asked for it, a typed question included: a hold would stop the lesson
            // with nothing said, and two in a row still hold.
            if (r.StepWritten is not null)
            {
                LogGuard($"a reply was only {LessonOutline.Tag(r.StepWritten ?? 0)}: the next stretch asks again for its words");
                Walk?.Note = new Directive.WordlessStep();
            }
            FinishWaited(holds: false);
            return;
        }
        if (!r.Stalled && r.Delivered == 0)
        {
            var filter = r.Filter;
            string? line;
            if (r.Completion?.StopReason == ChatCompletion.StopReasonType.Refusal)
            {
                line = Settings.Lines.Refusal;
            }
            else if (r.Completion?.StopReason == ChatCompletion.StopReasonType.MaxTokens)
            {
                // The output limit came before anything sayable (a long code fence or note to
                // itself). Silence here would read as [WAIT] to a candidate who is waiting.
                line = r.Trigger == RunTrigger.Intro ? (Config.IsHelp ? Settings.Lines.HelpFallback : Settings.Lines.IntroFallback)
                    : r.Directives.Any(d => d is Directive.TimeUp) ? Settings.Lines.TimeUpFallback
                    : FallbackLine();
                LogGuard($"the reply reached the token limit ({Settings.TalkerMaxTokens}) with nothing to say; "
                         + "said a stock line instead");
            }
            else if (filter.Finish() is { } fallback)
            {
                line = fallback;
            }
            else if (r.Opener is not null)
            {
                // A cut-in opener with nothing after it: ask the thinker's question directly.
                line = r.Directives.OfType<Directive.CutIn>().Select(c => c.Line).FirstOrDefault(l => l is not null) ?? FallbackLine();
            }
            else if (r.EndRequested)
            {
                // A bare [END]: the prompt puts it before the goodbye, so say one.
                line = Settings.Lines.Closing;
            }
            else if (r.Tags.Count > 0 && r.Tags[0].TargetPhase is not null)
            {
                var tag = r.Tags[0];
                // A bare [TO_*]: the prompt always has words after a move. A move nobody hears
                // about leaves the candidate waiting (the simulation of 30 Oct went silent for
                // 85 s of wrap-up on fourteen bare [TO_WRAPUP]s), so ask once for the words, then
                // say the phase's neutral line if the move happened.
                if (r.RetryOf is null)
                {
                    LogGuard($"a reply was only {tag.Literal}: asked again for its words");
                    AskAgain(r, new Directive.WordlessMove(tag, Phase, r.Moved), retryOf: tag);
                    return;
                }
                var movedBefore = r.Directives.Any(d => d is Directive.WordlessMove { Moved: true });
                line = r.Moved || movedBefore ? FallbackLine() : null;
            }
            else
            {
                line = null;
            }
            // `run?.filter = filter`: the session is the run's own object, finished in place.
            if (line is not null)
            {
                AppendChunk(line);
                Run?.Delivered += 1;
            }
        }
        if (Run is not { } finished) return;
        if (Utterance is null || finished.UtteranceID is null)
        {
            // Nothing to say at all: same as [WAIT].
            FinishWaited(holds: !finished.Trigger.WalksOn);
            if (finished.EndRequested) Actor.Spawn(() => End(EndReason.Completed));
            return;
        }
        var actions = new List<FinishAction>();
        if (finished.CarriesIntro) actions.Add(new FinishAction.IntroDone());
        // When the clock ran out, that's the reason even if the talker also said [END].
        if (finished.Directives.Any(d => d is Directive.TimeUp)) actions.Add(new FinishAction.EndInterview(EndReason.TimeUp));
        if (finished.EndRequested) actions.Add(new FinishAction.EndInterview(EndReason.Completed));
        if (finished.Stalled) actions.Add(new FinishAction.StallFollowUp());
        List<PlacedDrawing> trailing = [.. finished.BeforeCut, .. TrailingDrawings(finished)];
        if (trailing.Count > 0) AttachTrailingDrawings(trailing);
        LogReply(finished, spoken: Utterance?.DisplayText);
        AskLessonNote(finished);
        // Copies, as Swift's struct assignments are: the run, the line and the latest latency each keep their own.
        Utterance?.Latency = finished.Latency with { };
        LatestLatency = finished.Latency with { };
        if (finished.Stalled || finished.ClosedEarly) finished.Task?.Cancel();
        Run = null;
        FinishUtterance(actions);
    }

    // MARK: - Utterances

    /// Opens a line: a transcript entry, and the chunk stream to the speech output.
    internal void OpenUtterance()
    {
        var entry = new TranscriptEntry(Speaker.Interviewer, "", Elapsed);
        Transcript.Add(entry);
        var r = Run;
        var u = new Utterance(
            id: Guid.NewGuid(), transcriptID: entry.Id, prepared: r?.Prepared, directives: r?.Directives ?? [],
            isIntro: r?.CarriesIntro ?? false, isNudge: r?.IsNudge ?? false, trigger: r?.Trigger);
        u.Step = r?.Step;
        u.ToldOutOfRange = r?.ToldOutOfRange;
        if (Deps.SpeechOutput is not null)
        {
            var source = AsyncStreamSource<string>.Unbounded();
            u.Continuation = source;
            Speak(u.Id, source.Stream);
        }
        Utterance = u;
        Run?.UtteranceID = u.Id;
    }

    /// Adds a sentence to the current line (opening one if needed) and sends it to TTS.
    internal void AppendChunk(string display)
    {
        if (Utterance is null) OpenUtterance();
        ReleaseMapLight();
        if (Utterance is not { } u) return;
        var spoken = Normalizer.Normalize(display);
        var chunk = new Chunk(display, spoken);
        if (Run is { } r && r.UtteranceID == u.Id && r.Drawings.Count > 0)
        {
            // Drawings tagged in or just before this sentence appear as the voice reaches them.
            chunk.Drawings = r.Drawings;
            r.Drawings = [];
        }
        u.Chunks.Add(chunk);
        if (u.Continuation is { } continuation)
        {
            // A sentence with nothing to say ("Hmm.") is shown, not spoken.
            if (spoken.Length > 0) continuation.Yield(spoken);
        }
        else
        {
            // No audio: the line counts as heard the moment it's shown.
            u.HeardSpoken = u.SpokenText;
            if (u.IsIntro) { ProblemRevealed = true; OpeningHeard = true; }
        }
        if (u.Continuation is null && u.Chunks.Count == 1) WalkLineSounded(u);
        if (Run is { } current && current.Latency.SpeechRequestedAt is null && current.UtteranceID == u.Id) current.Latency.SpeechRequestedAt = Now;
        var i = Transcript.FindIndex(e => e.Id == u.TranscriptID);
        if (i >= 0) Transcript[i].Text = u.DisplayText;
        ShowDueDrawings();
    }

    /// No more chunks for this line. Without audio output, it's heard in full right away.
    internal void FinishUtterance(List<FinishAction> actions)
    {
        if (Utterance is not { } u) return;
        u.FeedDone = true;
        u.FinishActions = [.. u.FinishActions, .. actions];
        u.Continuation?.Finish();
        u.Continuation = null;
        if (Deps.SpeechOutput is null) FinalizeUtterance(u.SpokenText, completed: true);
    }

    /// A line the engine says without a model (intro fallback, error line), still committed
    /// to history so the talker knows it was said.
    internal void SpeakStockLine(string text, TalkerConversation.PreparedTurn? prepared, List<FinishAction> actions)
    {
        var entry = new TranscriptEntry(Speaker.Interviewer, "", Elapsed);
        Transcript.Add(entry);
        var u = new Utterance(
            id: Guid.NewGuid(), transcriptID: entry.Id, prepared: prepared, directives: [],
            isIntro: actions.Any(a => a is FinishAction.IntroDone), isNudge: false);
        if (Deps.SpeechOutput is not null)
        {
            var source = AsyncStreamSource<string>.Unbounded();
            u.Continuation = source;
            Speak(u.Id, source.Stream);
        }
        Utterance = u;
        AppendChunk(text);
        FinishUtterance(actions);
    }

    /// The line is over (played out, stopped, or never had audio). Commits what was heard.
    internal void FinalizeUtterance(string heardSpoken, bool completed, bool endedByMouth = false)
    {
        if (Utterance is null) return;
        Utterance.HeardSpoken = heardSpoken;
        ShowDueDrawings(completed: completed);
        if (Utterance is not { } u) return;
        Utterance = null;
        u.Continuation?.Finish();
        if (Run is { } r && r.UtteranceID == u.Id) CancelRun(r, restore: false);

        var full = u.DisplayText;
        var heard = completed ? full : u.DisplayPrefix(heardSpoken);
        LessonLineEnded(u.Id, heard.Length > 0);
        // A stop that lands after the last word of a finished line didn't cut anything off.
        var interrupted = !completed && (heard != full || !u.FeedDone);
        var i = Transcript.FindIndex(e => e.Id == u.TranscriptID);
        if (i >= 0)
        {
            if (heard.Length == 0)
            {
                Transcript.RemoveAt(i);
            }
            else
            {
                var entry = Transcript[i];
                entry.Text = heard;
                entry.PlannedText = interrupted && heard != full ? full : null;
                entry.End = Elapsed;
                entry.Interrupted = interrupted;
                // A copy, as Swift's event holds one: the transcript's entry can still change.
                Log(new SessionEvent.KindType.Transcript(entry with { }));
            }
        }
        if (u.Prepared is { } prepared)
        {
            // The talker remembers what it drew as the tags it wrote, where it wrote them.
            var said = LineWithTags(u.Chunks, drawn: u.Drawn, heardWords: WhitespaceWordCount(heard));
            Conversation.Commit(prepared, interviewerSaid: heard.Length == 0 ? null : (interrupted ? said + " —" : said));
        }
        if (heard.Length > 0)
        {
            DrawingTrouble.RemoveRange(0, Math.Min(DrawingProblemsTold, DrawingTrouble.Count));
            DrawingProblemsTold = 0;
            BoardNews.RemoveRange(0, Math.Min(BoardNewsTold, BoardNews.Count));
            BoardNewsTold = 0;
            if (Config.UsesCues) TeacherRepliesHeard += 1;
            if (TalkerReportOffered is { } offered) TalkerReportThrough = offered;
            WalkLineHeard(u, heard);
            LostLineHeard(u, heard);
            if (u.Drawn.Count > 0)
            {
                RepliesWithoutDrawing = 0;
            }
            else if (heard.SpokenWords.Count >= Settings.DrawNudgeWords)
            {
                RepliesWithoutDrawing += 1;
            }
            PendingDirectives.RemoveAll(d => d.IsOneShot && u.Directives.Contains(d));
            if (u.Directives.Any(d => d is Directive.FinishCutOpening or Directive.FinishFalselyCutLine or Directive.FinishCutLine)) OpeningCut = false;
            RunAnswered(u.Directives);
            foreach (var d in u.Directives)
            {
                if (d is Directive.Hint hint) TeacherGaveHint(hint.Level);
            }
            if (u.Directives.Any(d => d is Directive.CutIn))
            {
                PendingCutIn = null;
                LastCutInAt = Elapsed;
            }
        }
        LastInterviewerLineEnd = Elapsed + ReadingTime(heard);
        LastInterviewerLine = heard;
        LastLineWasNudge = u.IsNudge;
        if (Deps.SpeechOutput is not null && !u.StopRequested) SendInput(new InputCommand.InterviewerSpeaking(false));
        if (u.Latency is { } lineLatency)
        {
            var latency = lineLatency with { };
            if (latency.FirstAudioAt is null && u.AudibleAt is { } audible) latency.FirstAudioAt = audible;
            LatestLatency = latency;
            Log(new SessionEvent.KindType.Latency(latency));
        }
        EndReason? closing = null;
        // The opening is done once some of it was heard: audible, or shown with no voice (`problemRevealed`). One nobody
        // heard is still owed (`introOwed`), and the next reply carries it. An intro cut off while the talker was still
        // writing it has no `.introDone` action yet (actions are attached when the stream ends); without this the phase
        // stayed at intro for the whole interview (found by `opengrind interview --mode text`).
        var introHeard = u.IsIntro && (OpeningHeard || heard.Length > 0);
        if (introHeard)
        {
            FinishIntro();
            // They took the floor after some of it was heard, before it was all said: the next reply finishes it.
            if (interrupted && u.StopRequested && heard.Length > 0 && !Config.IsHelp) OpeningCut = true;
        }
        else if (u.IsIntro && endedByMouth && !u.StopRequested && Turn is null && PausedAt is null)
        {
            // Nobody talked over it and the engine didn't stop it: the voice isn't playing.
            OpeningUnplayed = true;
        }
        foreach (var action in u.FinishActions)
        {
            switch (action)
            {
                case FinishAction.IntroDone:
                    if (introHeard) FinishIntro();
                    break;
                case FinishAction.EndInterview end:
                    if (!interrupted && closing is null) closing = end.Value;
                    break;
                case FinishAction.StallFollowUp:
                    Stall?.LineFinished = true;
                    break;
            }
        }
        if (closing is { } reason) Actor.Spawn(() => End(reason));
        if (Turn is { } t && t.Overlap)
        {
            // They were talking as the line ended: now it's simply their turn.
            t.Overlap = false;
        }
        Evaluate();
    }

    /// Hands a line's sentences to the mouth, or holds them while the room is being measured.
    internal void Speak(Guid id, IAsyncEnumerable<string> chunks)
    {
        if (Deps.SpeechOutput is not { } output) return;
        if (RoomPending)
        {
            HeldLine = (id, chunks);
            return;
        }
        Actor.Spawn(() => output.Speak(id, chunks));
        if (EchoCanReachEars) SendInput(new InputCommand.InterviewerSpeaking(true));
    }

    /// The person talks and reads (ears, no mouth): a reply still has to be read when its last word is on screen, so the silence
    /// timers start after that. Zero when the reply is heard, or when the person types.
    internal double ReadingTime(string line)
    {
        if (Deps.SpeechOutput is not null || Deps.SpeechInput is null) return 0;
        return Math.Min(Settings.Silence.ReadingCap, line.SpokenWords.Count / Settings.Silence.ReadingWordsPerSecond);
    }

    /// The interviewer's voice can come back through the microphone unless it is in the
    /// candidate's ears: the ears raise their thresholds only then (`SpeechInput.setInterviewerSpeaking`).
    /// Unknown routes count as speakers.
    internal bool EchoCanReachEars => Settings.OutputRoute != OutputRoute.Headphones;

    /// The room is measured, or won't be: the held line, if it is still the current one, is
    /// spoken now. One dropped while it waited (the candidate spoke first, a pause) is let go.
    internal void RoomSettled()
    {
        if (!RoomPending) return;
        RoomPending = false;
        RoomWaitUntil = null;
        if (HeldLine is not { } held) return;
        HeldLine = null;
        if (Utterance?.Id != held.Id) return;
        Speak(held.Id, held.Chunks);
    }

    internal void FinishIntro()
    {
        ProblemRevealed = true;
        OpeningHeard = true;
        OpeningUnplayed = false;
        if (Phase == Phase.Intro) SetPhase(Phase.Clarify, reason: "intro done");
    }

    /// Swift's `text.split(whereSeparator: \.isWhitespace).count`: the runs of non-whitespace characters.
    private static int WhitespaceWordCount(string text)
    {
        var count = 0;
        var inWord = false;
        foreach (var c in Characters.Of(text))
        {
            if (Characters.IsWhitespace(c)) { inWord = false; continue; }
            if (!inWord) count += 1;
            inWord = true;
        }
        return count;
    }
}
