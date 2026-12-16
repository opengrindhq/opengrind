// Ported in part: opening the practice room (from the start sheet, or straight from Practice), Build formats, stepping on through a list,
// Finish and leaving, and Back from the room with its question. The room's state, which the Mac keeps in AppModel.swift, is here until the rest
// of that file is ported.
using OpenGrind.Core;
using OpenGrind.Runner;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    // The room's state

    /// Runs the candidate's code: runtimes found on this PC or downloaded on demand, each run in a Job Object and an AppContainer.
    private LocalCodeRunner? runner;
    public LocalCodeRunner Runner => runner ??= new LocalCodeRunner();
    /// Saved sessions: one folder each under the data root's `sessions`.
    private SessionStore? store;
    public SessionStore Store => store ??= new SessionStore(Paths);
    private BuildDraftStore? buildDrafts;
    public BuildDraftStore BuildDrafts => buildDrafts ??= new BuildDraftStore(Paths);
    /// The Build format picked on a question's page, for its Practice.
    public Dictionary<string, BuildFormat> BuildFormatChoice { get; } = [];
    /// The Codebase format last started on each question from the start sheet, per question.
    public Dictionary<string, CodebaseFormat> CodebaseFormatChoice { get; } = [];

    /// The interview room (and then its report), which takes over the window.
    private InterviewModel? interview;
    public InterviewModel? Interview
    {
        get => interview;
        private set
        {
            if (!Set(ref interview, value)) return;
            Changed(nameof(CanStartSomethingNew));
        }
    }

    /// A practice attempt (no AI), which takes over the window like the room.
    private PracticeModel? practice;
    public PracticeModel? Practice
    {
        get => practice;
        private set
        {
            if (!Set(ref practice, value)) return;
            Changed(nameof(CanStartSomethingNew));
        }
    }

    /// The open System Design question: it takes the window like a practice room does.
    private SystemDesignPractice? systemDesignPractice;
    public SystemDesignPractice? SystemDesignPractice
    {
        get => systemDesignPractice;
        private set
        {
            if (!Set(ref systemDesignPractice, value)) return;
            Changed(nameof(CanStartSomethingNew));
        }
    }

    /// Help's start sheet over the place it was asked from, while it is open.
    private SetupModel? helpStart;
    public SetupModel? HelpStart { get => helpStart; set => Set(ref helpStart, value); }
    /// The attempt waiting under a help room: off screen, not closed, and saved only once.
    private IHelpedAttempt? attemptUnderHelp;
    public IHelpedAttempt? AttemptUnderHelp { get => attemptUnderHelp; private set => Set(ref attemptUnderHelp, value); }
    /// The practice attempt waiting under a help room, when help joined one.
    public PracticeModel? PracticeUnderHelp => AttemptUnderHelp as PracticeModel;
    /// Turning help off, while it runs: the practice is already back on screen, but the help session is still ending (its final quiet code check
    /// included) and saved only after. Finish and quit await it, so "with help" is never lost.
    public Task<IHelpedAttempt?>? HelpTurnOff { get; set; }
    public bool IsTurningOffHelp => HelpTurnOff is not null;
    /// The attempt's run count and language as help joined, to catch up on what changed in the help room once it has left.
    public (int Runs, CodeLanguage Language)? HelpJoinMark { get; set; }
    /// A card whose answer was revealed in a help room: the card's panel, drawn afresh as help leaves, opens it revealed.
    public string? CardRevealedInHelp { get; set; }
    /// How long a room's end waits to read the editor's code: tests shorten it.
    public TimeSpan RoomCodeReadTimeout { get; set; } = TimeSpan.FromSeconds(2);
    /// The app model of this launch, for the window's own events (quit while an interview runs).
    public static AppModel? Current { get; internal set; }

    /// A question whose room is being opened straight from its Practice button, while its problem is read.
    private string? practiceOpening;
    public string? PracticeOpening { get => practiceOpening; set => Set(ref practiceOpening, value); }

    /// The step on from a finished question of a list or round, while its room shows it.
    private PracticeStep? practiceStep;
    public PracticeStep? PracticeStep { get => practiceStep; set => Set(ref practiceStep, value); }

    /// Nothing is open over the library.
    public bool CanStartSomethingNew => Interview is null && Practice is null && SystemDesignPractice is null;

    /// Back asks this first, when something was done in the room.
    private RoomLeaveWords? roomLeave;
    public RoomLeaveWords? RoomLeave { get => roomLeave; set => Set(ref roomLeave, value); }
    /// A room is being left: Back waits until it has gone.
    private bool isLeavingRoom;
    public bool IsLeavingRoom { get => isLeavingRoom; private set => Set(ref isLeavingRoom, value); }
    /// Where a room was started from when starting it put the question's page on screen (a list, a company, Explore).
    public LibraryPlace? RoomStartedFrom { get; set; }

    /// Every saved session, newest first, read from `sessions` (`SessionStore.History`): what a question's status is made from. History's own
    /// screen isn't on Windows yet; this is what it will read.
    public List<SessionHistoryEntry> History { get; private set; } = [];
    private int historyRevision;

    /// Reads History again, off the window's thread: at launch, after a room saved something, and when the catalog changed.
    public async Task ReloadHistory()
    {
        var sessions = Store;
        var read = await Task.Run(() =>
        {
            try { return sessions.History(); }
            catch (Exception e) { Log.Error($"History couldn't be read: {e.Message}"); return []; }
        });
        // A session of a question that was merged into another shows under the question that stayed.
        var former = OpenGrind.Data.UserStore.Resolve(Repo?.FormerIDs() ?? []);
        foreach (var entry in read)
        {
            if (former.TryGetValue(entry.Record.Problem.Id, out var kept)) entry.Record.Problem.Id = kept;
        }
        History = read;
        historyRevision += 1;
        // user.db keeps an index of attempts and each question's status, so Explore can join on them and a Build question's page can start on
        // the format used last. Marks are read here, now, not before the History scan began.
        ProgressStore?.IndexAttempts(read, former);
        ProgressStore?.RefreshStatuses(read, progress.Marks, former: former);
        StatusRevision += 1;
        HistoryRead = true;
        Changed(nameof(History));
        Changed(nameof(Progress));
    }

    /// Puts a practice room on screen, in place of the start sheet.
    public void ShowPractice(PracticeModel model)
    {
        StopVoiceSample();
        model.FlagOffer = FlagSubject(model.Problem.Id);
        model.Overview = Entry(model.Problem.Id)?.Overview;
        Interview = null;
        // The start sheet goes first: the room's Back reads whether a sheet is up as it is drawn.
        Setup = null;
        Practice = model;
        PracticeStep = null;
    }

    /// Takes the practice room off screen (`LeavePractice` closes it first).
    public void ClearPractice()
    {
        Practice = null;
        PracticeStep = null;
    }

    // The interview room

    /// Puts the interview room on screen, in place of the start sheet.
    public void EnterRoom(InterviewModel model)
    {
        StopVoiceSample();
        model.FlagOffer = FlagSubject(model.Setup.Problem.Id);
        model.Overview = Entry(model.Setup.Problem.Id)?.Overview;
        model.Defaults = Defaults;
        // The start sheet goes first: the room's Back reads whether a sheet is up as it is drawn.
        Setup = null;
        Interview = model;
    }

    /// Puts a help room over the attempt it joined: the attempt leaves the screen, open, and waits. A page under it (one that
    /// makes no attempt) simply stays where it is, under the room.
    public void ShowHelpRoom(InterviewModel room, IHelpedAttempt attempt)
    {
        StopVoiceSample();
        room.FlagOffer = FlagSubject(room.Setup.Problem.Id);
        room.Overview = Entry(room.Setup.Problem.Id)?.Overview;
        room.Defaults = Defaults;
        AttemptUnderHelp = attempt;
        if (ReferenceEquals(attempt, Practice)) Practice = null;
        Interview = room;
        HelpStart = null;
    }

    /// Takes the help room off screen and puts its attempt back, as it was left. Returns it; null when no help room is up.
    public IHelpedAttempt? ClearHelpRoom()
    {
        if (AttemptUnderHelp is not { } under) return null;
        Interview = null;
        AttemptUnderHelp = null;
        if (under is PracticeModel back) Practice = back;
        return under;
    }

    /// The room on screen couldn't be drawn (WinUI can throw as a view is made; no twin, SwiftUI can't). A session never runs on with
    /// nothing on screen: help is turned off and the practice under it comes back; any other room that never showed is closed, which stops
    /// its session; a practice room is left with its draft kept; a design page is closed with its drawing kept. The banner says so.
    public void RoomCouldNotBeDrawn(Exception error)
    {
        Log.Error($"The room couldn't be drawn: {error}");
        if (Interview is { IsHelp: true } && AttemptUnderHelp is not null)
        {
            AppProblem = "Help couldn't open, so it was turned off. Your work is as you left it.";
            _ = TurnOffHelp();
        }
        else if (Interview is not null)
        {
            AppProblem = "The room couldn't open, so that session was stopped.";
            LeaveRoomQuietly();
        }
        else if (Practice is not null)
        {
            AppProblem = "The practice room couldn't open. Your code was kept.";
            LeavePractice();
        }
        else if (SystemDesignPractice is not null)
        {
            AppProblem = "The question couldn't open. Your drawing was kept.";
            _ = CloseSystemDesign();
        }
    }

    /// Takes a finished room off screen without opening its report (the summary's "Interview on this" goes to the setup instead).
    public void LeaveRoomQuietly()
    {
        if (Interview is not { } room) return;
        room.Close();
        Interview = null;
        _ = ReloadHistory();
    }

    /// Takes a closed interview room off screen, leaving the page under it as it was (Back in a room).
    public void ClearInterview() => Interview = null;

    /// Back from the room (after its report) to History, with the session's report open.
    public void LeaveRoom()
    {
        var sessionID = Interview?.SessionDirectoryID;
        Interview?.Close();
        Interview = null;
        ShowAfterRoom(sessionID, () =>
        {
            if (CurrentSection != Section.Explore || Path.Count > 0) Go(Section.Explore);
        });
    }

    /// Out of a room: its saved session's page at once, so the library's last page never shows between the two. `otherwise` runs when nothing
    /// was saved, or the session turns out not to be there once the list has been read again.
    public void ShowAfterRoom(string? sessionID, Action otherwise)
    {
        if (sessionID is not null) OpenReport(sessionID); else otherwise();
        _ = ReloadHistory();
    }

    /// The entry point for "Continue without the interviewer": turns the interview in progress into practice on the same problem, with the same
    /// code and language and the time already used, then stops the interviewer for good.
    ///
    /// The practice room takes the window before the session ends, so the finished interview's report screen never flashes up. The session is
    /// then ended without a report (no report call, and the engine makes no further talker or thinker calls), which leaves it in History as an
    /// interview with no report; the practice attempt points back to it. Returns the practice model, or null when `room` isn't the live
    /// interview on screen.
    public async Task<PracticeModel?> ContinueWithoutInterviewer(InterviewModel room)
    {
        if (!ReferenceEquals(Interview, room) || Practice is not null || !room.IsLive) return null;
        if (await room.PracticeHandover() is not { } handover || !ReferenceEquals(Interview, room) || Practice is not null) return null;
        var model = new PracticeModel(handover.Problem, handover.Language, handover.IsRandom, Settings, Runner, Store, handover: handover,
            customTestStore: CustomTestStore);
        Log.Notice($"Continuing {handover.Problem.Id} as practice at {Format.Clock(handover.Elapsed)}; stopping the interviewer");
        ShowPractice(model);
        await room.StopInterviewerForPractice();
        _ = ReloadHistory();
        return model;
    }

    // Practice

    /// Opens the practice room for a problem the start sheet loaded. No AI is involved: the model gets the dossier, the app's code runner and the
    /// session store, nothing else.
    public void EnterPractice(ProblemDossier problem, CodeLanguage language, bool isRandom)
    {
        if (!CanStartSomethingNew) return;
        // A blueprint needs a program to practise, so SQL never gets here; the format is the one the question page has picked.
        var format = problem.Build is not null ? BuildFormatFor(problem.Id, problem.Build.Formats) : null;
        var model = new PracticeModel(problem, language, isRandom, Settings, Runner, Store, buildFormat: format, buildDrafts: format is null ? null : BuildDrafts,
            testsMissing: TestsMissing.Contains(problem.Id), customTestStore: CustomTestStore);
        Log.Notice($"Practice started on {problem.Id} ({language.DisplayName})");
        ShowPractice(model);
    }

    // Build formats

    /// The format a Build question opens on: the one picked on its page, else the last one used, else the first of implementation, machine
    /// coding and classic that it offers.
    public BuildFormat? BuildFormatFor(string id, List<BuildFormat> offered)
    {
        if (BuildFormatChoice.TryGetValue(id, out var picked) && offered.Contains(picked)) return picked;
        if (ProgressStore?.LastBuildFormat(id) is { } last && offered.Contains(last)) return last;
        return new[] { BuildFormat.Implementation, BuildFormat.MachineCoding, BuildFormat.Classic }.Where(offered.Contains).Cast<BuildFormat?>().FirstOrDefault();
    }

    /// Whether this format has unfinished work for the language the room would open in.
    public bool HasBuildDraft(string id, BuildFormat format) => BuildDrafts.Exists(id, format, Settings.Interview.Language);

    // Opening the room from the Practice button

    /// Whether Practice can open its room now.
    public PracticeStart PracticeStartFor(CatalogEntry entry)
    {
        // A tour stays in the library; the start sheet is one of the screens it checks.
        if (Options.IsTour) return new PracticeStart.Sheet();
        return PracticeStart.Decide(entry.IsSQL, Settings.Interview.Language, Toolchains?.Runnable);
    }

    /// Reads the problem, then puts its page under the room and opens the room, with no sheet. A problem that can't be read (not downloaded and
    /// offline, say) opens its start sheet, which says why at Start and can try again. Leaving the page meanwhile drops it.
    public async void OpenPracticeRoom(string id, CodeLanguage language)
    {
        if (PracticeOpening is not null || !CanStartSomethingNew) return;
        PracticeOpening = id;
        var from = Place;
        ProblemDossier? dossier = null;
        try { dossier = await LoadDossier(id); } catch { }
        PracticeOpening = null;
        if (!CanStartSomethingNew || !Place.IsSame(from)) return;
        if (dossier is null)
        {
            if (Entry(id) is { } entry) ShowStartSheet(entry, SessionKind.Practice);
            return;
        }
        StandOnQuestion(id);
        EnterPractice(dossier, language, false);
    }

    /// Puts the question's page on screen under the room about to open: Back from the room lands there, and the place the room was started
    /// from is the step after.
    public void StandOnQuestion(string id, bool design = false)
    {
        Route page = design ? new Route.SystemDesignQuestion(id) : new Route.Question(id);
        var here = Place;
        if (CurrentSection is Section.Settings or Section.History or Section.Share)
        {
            Open(page, Section.Explore);
            RoomStartedFrom = here;
        }
        else if (Path.LastOrDefault() != page)
        {
            Open(page);
            RoomStartedFrom = here;
        }
    }

    // Stepping on through a list

    /// Every test passed on a question opened from a list or a round: the attempt is saved at once and the room offers the next question. A
    /// question with nothing to step through stays as it was, and Finish ends it.
    public async Task PracticePassed(PracticeModel model)
    {
        if (Practice != model || model.IsRandom || model.IsFinished) return;
        // Only the examples ran: passing them says nothing yet, so Finish stays the person's.
        if (TestsMissing.Contains(model.Problem.Id)) return;
        var deck = Deck(model.Problem.Id);
        if (deck.Ids.Count <= 1 || deck.Title is null) return;
        await model.Finish();
        if (Practice != model || model.SavedSessionID is null) return;
        _ = ReloadHistory();
        PracticeStep = PracticeStepAfter(model.Problem.Id, deck, model.Presentation.Title);
    }

    /// The step on from a question of a list or a round, once its attempt is saved; null for a question opened on its own.
    private PracticeStep? DeckStep(PracticeModel model)
    {
        if (model.IsRandom) return null;
        var deck = Deck(model.Problem.Id);
        if (deck.Ids.Count <= 1 || deck.Title is null) return null;
        return PracticeStepAfter(model.Problem.Id, deck, model.Presentation.Title);
    }

    // The solve card

    /// The Accepted card for a practice room while its last run solved the question (a Codebase project: while Finish's verdict passed every
    /// task). Null in an online assessment, a Codebase Interview, and once a later run fails. Only facts the app keeps.
    public SolveCard? SolveCard(PracticeModel model)
    {
        if (model.Solved is not { } solved || model.Assessment is not null || model.CodebaseInterview is not null) return null;
        if (model.Codebase is null && !model.LastRunSolves) return null;
        var id = model.Problem.Id;
        var past = SolveMoment.PastSolves(History, id, model.SavedSessionID, progress.Marks.GetValueOrDefault(id));
        // Help joined after the solve is no help with it, as with hints.
        var helped = SolveMoment.HelpedBefore(solved.At, model.FirstHelpAt);
        SolveFacts facts;
        if (model.Codebase is { } codebase)
        {
            facts = SolveMoment.ProjectFacts(
                codebase.Session.Progress.Phases.Count, solved.At, model.Runs, codebase.Format.WithAI ? null : helped, past);
        }
        else
        {
            // What was used before the solve: a hint asked for afterwards is no help with it.
            facts = SolveMoment.Facts(
                solved.Run, solved.At, model.HintsShown.Count(h => h.At <= solved.At), model.SolutionStage == PracticeModel.SolutionStageType.Shown,
                helped, past);
        }
        SolveListProgress? listProgress = null;
        if (Path.Count >= 2 && Path[^2] is Route.List list && List(list.Id) is { } view)
        {
            var tally = Tally(view);
            // An attempt not saved yet isn't in History's count: it is solved all the same.
            if (!IsDone(id) && tally.Kinds.FirstOrDefault(k => k.Kind == WorkKindOf(id)) is { } kind) kind.Done += 1;
            listProgress = SolveMoment.ListProgress(ShortName(view), tally);
        }
        var step = PracticeStep;
        return new SolveCard(
            model.Codebase is null ? "Accepted" : "All tasks done", facts, listProgress,
            SolveMoment.TopicLine((Entry(id)?.Topics ?? model.Problem.Topics).Select(TopicName)),
            step?.Next is { } next ? $"Next in {step.ListName}: {next.Title}" : null,
            model.Codebase is null && (model.Build is { } build ? build.HasSolution : model.Solution is not null),
            step?.BackLabel ?? "Finish practice", step is not null);
    }

    /// The card's quiet button: back to the list (the attempt saved itself), or Finish.
    public async void SolveCardQuiet(PracticeModel model)
    {
        if (!ReferenceEquals(Practice, model)) return;
        if (PracticeStep is not null) { PracticeBackToList(); return; }
        if (model.IsFinished) { LeavePractice(); return; }
        await FinishPractice();
    }

    /// Compare with the solution: the solution opens beside the code. Read after the solve, it doesn't count against it.
    public void SolveCardCompare(PracticeModel model) => model.OpenSolution();

    /// The step on from a question of a deck, once its practice is over: the list's name, where it is, its next question still to do.
    public PracticeStep? PracticeStepAfter(string id, QuestionDeck deck, string finished)
    {
        if (deck.Title is not { } name || deck.Counter(id) is not { } counter) return null;
        var next = deck.Ids.SkipWhile(i => i != id).Skip(1).FirstOrDefault(i => !IsDone(i)) is { } nextID && Entry(nextID) is { } entry
            ? new PracticeStep.NextType(nextID, entry.Title) : null;
        var isList = Path.Count >= 2 && Path[^2] is Route.List;
        return new PracticeStep(name, counter.Place, counter.Count, finished, next, isList ? "Back to list" : $"Back to {BackTitle}");
    }

    /// Next: <the next question>. The room goes straight to the next room when it can; one that needs a choice first opens there.
    public async void PracticeGoNext()
    {
        if (Practice is not { IsFinished: true } current || PracticeStep?.Next is not { } next || PracticeOpening is not null || Entry(next.Id) is not { } entry) return;
        if (entry.IsCodebase || PageRoute(next.Id) != new Route.Question(next.Id) || PracticeStartFor(entry) is not PracticeStart.Room room)
        {
            LeaveFinished(current);
            StartSession(next.Id, SessionKind.Practice);
            return;
        }
        PracticeOpening = next.Id;
        ProblemDossier? dossier = null;
        try { dossier = await LoadDossier(next.Id); } catch { }
        PracticeOpening = null;
        if (Practice != current) return;
        LeaveFinished(current);
        if (dossier is not null) EnterPractice(dossier, room.Language, false); else StartSession(next.Id, SessionKind.Practice);
    }

    /// Back to the list, or the page the round was opened from.
    public void PracticeBackToList()
    {
        if (Practice is not { IsFinished: true } current) return;
        LeaveFinished(current);
        Back();
    }

    private void LeaveFinished(PracticeModel model)
    {
        model.Close();
        ClearPractice();
    }

    // Finishing

    /// Finish: saves the attempt (when there is anything to save) and leaves the room, for the attempt's page in History. A failed save keeps the
    /// room open with the reason, so the code isn't lost.
    public async Task FinishPractice()
    {
        // A help turn-off still ending its session is waited for: the attempt is saved only once it counts "with help".
        if (HelpTurnOff is { } turnOff) await turnOff;
        // The same for a Codebase room's help, which ends in the room itself.
        if (Practice?.CodebaseHelpEnding is { } ending) await ending;
        if (Practice is not { } model || HoldsRoomActions) return;
        // An online assessment's Finish is Submit part 1 or End assessment, by the run's own rules.
        if (model.Assessment is not null)
        {
            await FinishAssessmentPart(model);
            return;
        }
        var wasFinished = model.IsFinished;
        var id = await model.Finish();
        if (!ReferenceEquals(Practice, model)) return;
        // Only Finish's own failed save keeps the room open, and that one leaves the attempt unfinished. A draft's problem is no reason to stay.
        if (id is null && !model.IsFinished) return;
        // A Codebase project whose Finish passed every task stays for its card, saved; the card's own buttons leave.
        if (!wasFinished && id is not null && model.Codebase is not null && SolveCard(model) is not null)
        {
            _ = ReloadHistory();
            PracticeStep = DeckStep(model);
            return;
        }
        LeavePractice();
    }

    /// Closes the practice room without saving (after `FinishPractice`, or nothing to save).
    public void LeavePractice()
    {
        if (Practice is not { } model) return;
        var sessionID = model.SavedSessionID;
        var problemID = model.Problem.Id;
        model.Close();
        ClearPractice();
        RoomStartedFrom = null;
        ShowAfterRoom(sessionID, () =>
        {
            if (Entry(problemID) is not null)
            {
                if (Path.LastOrDefault() != new Route.Question(problemID)) Open(new Route.Question(problemID));
            }
            else if (CurrentSection != Section.Explore || Path.Count > 0)
            {
                Go(Section.Explore);
            }
        });
    }
}

public sealed partial class InterviewModel
{
    /// What practice needs from this interview, read while it is still live: the code on screen (the editor's own text, not the debounced feed),
    /// the time used, the length (the practice timer's target) and the last run.
    public async Task<PracticeHandover?> PracticeHandover()
    {
        if (!IsLive) return null;
        var code = await CodeSource() ?? State.Problem.StarterCode;
        // From the session itself: it sets its directory after publishing `.Running` and doesn't publish again, so the room's copy of the state can
        // still lack it.
        var directory = Session.State.Directory is { } path ? System.IO.Path.GetFileName(path) : null;
        var scene = Board.HasDrawn ? await Board.CurrentScene() : null;
        return new PracticeHandover(Setup.Problem, Setup.IsRandom, Drafts.Language, code, Snapshot.Elapsed, Setup.DurationMinutes)
        {
            InterviewSessionID = directory ?? SessionDirectoryID, LastRun = Snapshot.LatestRun, Drafts = Drafts, BoardScene = scene, Pane = Panel.Shown,
        };
    }

    /// Ends the session without a report and closes the room: the interviewer stops (talker, thinker, cache keeper, audio) and no model is called
    /// again.
    public async Task StopInterviewerForPractice()
    {
        try { await Session.End(generateReport: false); }
        catch (Exception error) { Log.Error($"Stopping the interviewer failed: {error.Message}"); }
        Close();
    }
}
