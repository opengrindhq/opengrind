namespace OpenGrind.Core;

/// The thinker: when it runs (`ThinkerCadence`), what it is told, and what the engine does with
/// its notebook.
public sealed partial class InterviewEngine
{
    /// Asks for a thinker run `delay` seconds from now (`ThinkerCadence.request`).
    internal void RequestThinker(ThinkerUpdate.Reason reason, double delay)
    {
        if (!Settings.ThinkerSchedule.Enabled || !Started || Ended || ThinkerFailure is not null) return;
        ThinkerCadence.Request(reason, at: Elapsed, delay: delay);
        if (delay <= 0)
        {
            CheckThinkerSchedule();
        }
        else
        {
            ScheduleWakeAtElapsed(Elapsed + delay);
        }
    }

    internal void CheckThinkerSchedule()
    {
        if (!Settings.ThinkerSchedule.Enabled || ThinkerFailure is not null) return;
        switch (ThinkerCadence.Check(at: Elapsed, inFlight: ThinkerTask is not null, phase: Phase, codeUnsent: Code != ThinkerCodeSent,
                                     boardUnsent: ThinkerBoardRevision != BoardRevision))
        {
            case ThinkerCadence.Decision.Run run: RunThinker(run.Reasons); break;
            case ThinkerCadence.Decision.Wait wait: ScheduleWakeAtElapsed(wait.Until); break;
            case ThinkerCadence.Decision.Idle: break;
        }
    }

    internal void RunThinker(List<ThinkerUpdate.Reason> reasons)
    {
        ThinkerInputRevision = WorkRevision;
        ThinkerInputRuns = TestRuns.Count;

        // Only finished lines: an interviewer line still being spoken may yet be cut short.
        var newEntries = Transcript
            .Where(entry => !ThinkerSentEntries.Contains(entry.Id) && (entry.Speaker != Speaker.Interviewer || entry.End is not null))
            .Select(entry => entry with { }).ToList();
        ThinkerSentEntries.UnionWith(newEntries.Select(e => e.Id));
        var codeUpdate = Code != ThinkerCodeSent ? Code : null;
        ThinkerCodeSent = Code;
        var runs = TestRuns.Skip(ThinkerTestCursor).ToList();
        ThinkerTestCursor = TestRuns.Count;

        var update = new ThinkerUpdate(
            reasons: reasons, elapsed: Elapsed, totalDuration: TotalSeconds, phase: Phase, phaseElapsed: PhaseElapsed,
            phaseBudget: PhaseBudget, hintLevelGiven: HintLevelGiven, newTranscript: newEntries, code: codeUpdate,
            language: Language, startedIn: LanguageSwitches.Count == 0 ? null : Config.Language, testRuns: runs,
            sinceCandidateSpoke: Elapsed - LastCandidateSpokeAt,
            sinceCandidateTyped: LastTypedAt is { } typed ? Elapsed - typed : (double?)null,
            sinceCandidateDrew: LastDrewAt is { } drew ? Elapsed - drew : (double?)null,
            board: BoardForThinker());
        update.Untimed = Teaching;
        update.SolutionLine = SolutionLine;
        update.Format = Config.Dossier.Format;
        update.CaseText = new CaseText(Config.Dossier);
        update.Yours = YoursForThinkerLog();
        update.WorkLines = CodebaseWorkForThinker();
        update.CodebaseLines = CodebaseLines(forThinker: true);
        update.Ladder = CodebaseHelps;
        update.LessonLine = StepsThinkerLine();
        var quiet = QuietCheckForThinker();
        update.QuietCheck = quiet;
        if (quiet is not null)
        {
            ThinkerToldBrief = quiet.Check.Brief;
        }
        else if (runs.Count > 0)
        {
            ThinkerToldBrief = new RunBrief(runs[^1].Result, RunDossier(through: BuildStage));
        }
        update.Round = Config.Dossier.DesignRound;
        if (Config.UsesCues)
        {
            // Told until a run that carried them comes back with a notebook, as the voice's are until a reply is heard.
            update.DrawingProblems = ThinkerTrouble.Select(t => t.Line).ToList();
            ThinkerDrawingProblemsTold = ThinkerTrouble.Count;
            update.BoardNews = [.. ThinkerBoardNews];
            ThinkerBoardNewsTold = ThinkerBoardNews.Count;
        }
        if (Teaching)
        {
            update.MentorDrawings = TeachingBoardLine(forThinker: true);
        }
        else if (Config.UsesCues)
        {
            // The interview thinker writes the interviewer's board tags (round four), so it reads what is on the board too.
            update.MentorDrawings = CueBoardLine(forThinker: true);
        }
        var request = ThinkerSession.Request(
            update, Settings.ThinkerModel, Settings.ThinkerMaxTokens, Settings.ThinkerEffort, Settings.ThinkerThinking);
        if (!ThinkerSeesImages) request = request.ReplacingImages(PictureUnseen);

        ThinkerGeneration += 1;
        var generation = ThinkerGeneration;
        var model = Deps.Thinker;
        ThinkerTask = Actor.Spawn(async token =>
        {
            ChatCompletion? completion = null;
            Exception? failure = null;
            try
            {
                // Off the actor, as Swift's nonisolated `complete` runs.
                completion = await Task.Run(() => model.Complete(request, token));
            }
            catch (Exception error)
            {
                failure = error;
            }
            ThinkerFinished(generation, completion, failure);
        });
    }

    /// Swift's `thinkerFinished(_:_:)` with its `Result`: the completion, or the error the call ended on.
    internal void ThinkerFinished(int generation, ChatCompletion? completion, Exception? failure)
    {
        if (generation != ThinkerGeneration || Ended) return;
        ThinkerTask = null;
        if (completion is not null)
        {
            Usage.Record(completion.Usage, completion.Model, ChatRequest.PurposeType.Thinker);
            Log(new SessionEvent.KindType.ModelCall(ChatRequest.PurposeType.Thinker, completion.Model, completion.Usage,
                completion.StopReason, completion.TimeToFirstToken, completion.TotalTime));
            Notebook? recorded = null;
            try
            {
                recorded = ThinkerSession.Record(completion);
            }
            catch (Exception error)
            {
                // Refused, cut off or unreadable: the error says which, and what to do.
                ThinkerFailures += 1;
                Notice(EngineNotice.KindType.ModelError, Describe(error));
            }
            if (recorded is not null)
            {
                HandleNotebook(recorded);
                ThinkerTrouble.RemoveRange(0, Math.Min(ThinkerDrawingProblemsTold, ThinkerTrouble.Count));
                ThinkerDrawingProblemsTold = 0;
                ThinkerBoardNews.RemoveRange(0, Math.Min(ThinkerBoardNewsTold, ThinkerBoardNews.Count));
                ThinkerBoardNewsTold = 0;
            }
        }
        else if (failure is not null)
        {
            if (failure is OperationCanceledException) return;
            ThinkerFailures += 1;
            // After the client's retries: the analysis stops until the room retries or switches
            // model. The interview goes on; the talker works from the last notebook, if any.
            var modelFailure = ModelFailure.Of(failure, ChatRequest.PurposeType.Thinker, Deps.Thinker.ProviderName,
                                               Settings.ThinkerModel);
            ThinkerFailure = modelFailure;
            Log(new SessionEvent.KindType.Notice(new EngineNotice(
                Elapsed, EngineNotice.KindType.ModelError, $"The background analysis stopped ({RawEnum.Of(modelFailure.Kind)}): {modelFailure.Detail}")));
            Publish();
        }
        Evaluate();
    }

    /// Starts the background analysis again after it stopped on a failure, on the thinker in
    /// place now. The next run catches up on everything since the last one that worked.
    public Task RetryThinker() => Actor.Run(() =>
    {
        if (ThinkerFailure is null || !Started || Ended) return;
        ThinkerFailure = null;
        Log(new SessionEvent.KindType.Notice(new EngineNotice(Elapsed, EngineNotice.KindType.ModelError, "Retrying the background analysis.")));
        RequestThinker(ThinkerUpdate.Reason.CandidateTurn, delay: 0);
        Publish();
    });

    /// Puts another model in the thinker's place for the rest of the interview.
    public Task ReplaceThinker(IChatModel model, string modelID, Effort? effort) => Actor.Run(() =>
    {
        ThinkerTask?.Cancel();
        ThinkerTask = null;
        ThinkerGeneration += 1;
        var sawImages = ThinkerSeesImages;
        Deps.Thinker = model;
        Settings.ThinkerModel = modelID;
        Settings.ThinkerEffort = effort;
        // A model that sees differently is told about the board its own way on its next run.
        if (ThinkerSeesImages != sawImages && Board is not null) ThinkerBoardRevision = 0;
        Log(new SessionEvent.KindType.Notice(new EngineNotice(
            Elapsed, EngineNotice.KindType.ModelError, $"The analysis model is now {modelID} ({model.ProviderName}).")));
        Publish();
    });

    internal void HandleNotebook(Notebook n)
    {
        Notebook = n;
        NotebookAt = Elapsed;
        NotebookRevision = ThinkerInputRevision;
        NotebookRuns = ThinkerInputRuns;
        NotebooksReceived += 1;
        Evidence.AddRange(n.Evidence);
        foreach (var c in n.NewClarifications)
        {
            if (!Clarifications.Contains(c)) Clarifications.Add(c);
        }
        TeacherGaveHint(Math.Min(n.Hint.LevelGiven, HintLevels));
        TakeLadder(n.Ladder);
        if (Phase == Phase.Clarify && !Stepping && n.PhaseAdvice.MoveTo is { } move && move >= Phase.Approach)
        {
            SetPhase(Phase.Approach, reason: $"thinker: {n.PhaseAdvice.Reason}");
        }
        Log(new SessionEvent.KindType.Notebook(n));
        LostNotebook(n);
        if (n.CutIn.Should && n.CutIn.Reason != CutInReason.None)
        {
            // A failing quiet check doesn't stop a cut-in: in coding only a misunderstanding at high
            // confidence passes `cutInAllowed`, and a misread problem shows in their words and code
            // whatever the check says. The thinker prompt keeps the check itself from being the reason.
            if (NotebookIsCurrent)
            {
                PendingCutIn = new CutInCandidate(n.CutIn.Reason, n.CutIn.Line, n.CutIn.Confidence);
            }
            else
            {
                PendingCutIn = null;
                LogGuard($"dropped a {RawEnum.Of(n.CutIn.Reason)} cut-in: the notes were written before the latest code "
                         + "change or test run");
            }
        }
        else
        {
            PendingCutIn = null;
        }
        Publish();
    }

    /// The notebook was written from the latest code and test run. What the engine lets the
    /// notes do on their own (cut in, supply ready lines to say) needs it to be: the candidate's
    /// code may have passed every test since the thinker looked.
    internal bool NotebookIsCurrent => Notebook is not null && NotebookRevision >= WorkRevision;

    /// The notebook has seen the latest test run (edits since don't matter). The bar for a
    /// hint directive: a run can show they're no longer stuck, a keystroke can't, and the editor
    /// sends a change every couple of seconds while they type, so holding hints for every edit
    /// held them for as long as a stuck candidate kept trying things.
    internal bool NotebookCoversLatestRun => Notebook is not null && NotebookRuns >= TestRuns.Count;

    /// The code changed or a test run finished: a cut-in from older notes is dropped. The next
    /// notebook (the thinker runs after edits and runs) raises it again if it still holds.
    internal void DropStaleCutIn(string because)
    {
        if (PendingCutIn is not { } c) return;
        PendingCutIn = null;
        LogGuard($"dropped a {RawEnum.Of(c.Reason)} cut-in: {because} after the notes were written");
    }
}
