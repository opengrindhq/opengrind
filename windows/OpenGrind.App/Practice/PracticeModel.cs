// Ported in part: the attempt (problem, editor, Run through the runner, timer, hints, solution, Finish and its save), a Build room's part, a
// Codebase room's and help. Missing: the whiteboard's pixels (the board isn't on Windows yet, so nothing is drawn or saved).
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What practice takes over from an interview that stops its interviewer (`AppModel.continueWithoutInterviewer`): the same problem, code and
/// language, and the time already spent. Interviews aren't on Windows yet, so nothing makes one; the room still takes it.
public sealed record PracticeHandover(ProblemDossier Problem, bool IsRandom, CodeLanguage Language, string Code, double Elapsed, double TargetMinutes)
{
    /// The interview's session directory, so the attempt can point back to it.
    public string? InterviewSessionID { get; init; }
    /// The interview's last test run (every test), shown in the results strip.
    public RunResult? LastRun { get; init; }
    /// The interview's editor drafts, so a language left behind there isn't lost.
    public EditorDrafts? Drafts { get; init; }
    /// The interview's drawing, and the pane it had on screen.
    public string? BoardScene { get; init; }
    public PanelPane? Pane { get; init; }
}

/// The practice timer: off until started, then counting up towards a target, with pause and reset. Times are on the practice clock (monotonic
/// seconds).
public sealed record PracticeTimer(double TargetMinutes)
{
    public double Accumulated { get; private set; }
    public double? RunningSince { get; private set; }

    public bool IsRunning => RunningSince is not null;
    /// Started at least once since the last reset.
    public bool IsStarted => IsRunning || Accumulated > 0;
    public double Target => TargetMinutes * 60;

    public double Elapsed(double now) => Accumulated + (RunningSince is { } since ? Math.Max(0, now - since) : 0);

    public void Start(double now)
    {
        if (RunningSince is not null) return;
        RunningSince = now;
    }

    public void Pause(double now)
    {
        if (RunningSince is not { } since) return;
        Accumulated += Math.Max(0, now - since);
        RunningSince = null;
    }

    public void Reset()
    {
        Accumulated = 0;
        RunningSince = null;
    }

    /// Time spent in an earlier sitting, stopped until someone starts it again.
    public void Restore(double elapsed)
    {
        Accumulated = Math.Max(0, elapsed);
        RunningSince = null;
    }

    /// Carries on from time already spent elsewhere (an interview), running.
    public void Resume(double elapsed, double now)
    {
        Accumulated = Math.Max(0, elapsed);
        RunningSince = now;
    }
}

/// One practice attempt: the problem, the editor, Run (every test) through the code runner, the timer, hints on request and the solution behind
/// a confirmation. No AI: it is made from a dossier, a runner and a store, and nothing in it can reach a chat model, the speech stack or the
/// microphone.
public sealed partial class PracticeModel : Observable, IEditorPanelHost, IAssessmentHandingIn
{
    public enum SolutionStageType { Hidden, Shown }

    public ProblemDossier Problem { get; }
    /// What the statement panel shows (identity hidden for a random pick).
    public ProblemPresentation Presentation { get; }
    /// The editor's language and each language's draft (PracticeModel+Language.cs).
    private EditorDrafts drafts;
    public EditorDrafts Drafts
    {
        get => drafts;
        set { drafts = value; Changed(nameof(Drafts)); }
    }
    private bool isSwitchingLanguage;
    public bool IsSwitchingLanguage { get => isSwitchingLanguage; set => Set(ref isSwitchingLanguage, value); }
    public bool IsRandom { get; }
    /// A question converted to a blueprint: its format, project and stages. Null for every other question.
    public BuildRoom? Build { get; }
    /// A Codebase question: its session, phases and assistant. Null for every other question.
    public CodebaseRoom? Codebase { get; }
    /// A Codebase Interview: the interviewer beside the same room. Null in Practice.
    public CodebaseInterviewLink? CodebaseInterview { get; }
    /// Help in an On your own Codebase room: the teacher at the right, as an Interview's interviewer sits, while help is on.
    /// Set by the help sheet's Start and cleared by Turn off help; the room itself never makes one.
    private CodebaseInterviewLink? codebaseHelp;
    public CodebaseInterviewLink? CodebaseHelp { get => codebaseHelp; set => Set(ref codebaseHelp, value); }
    /// Turning help off, while its session ends and is saved (`EndCodebaseHelp`).
    public Task<string?>? CodebaseHelpEnding { get; set; }
    /// A Codebase practice kept to resume: its session directory, once the first keep made it (or the kept practice this room resumed).
    /// Finish saves into it (PracticeModel+Resume.cs).
    public SessionDirectory? KeptDirectory { get; set; }
    /// The keep waiting for a pause in the work, and how long that pause is: null keeps only on Back and quitting (a test's room).
    public CancellationTokenSource? KeepTask { get; set; }
    public TimeSpan? KeepPause { get; set; }
    /// Starts this Codebase attempt over in another language (`AppModel.RestartCodebase`): a room is one session in one language, so the app,
    /// which opens rooms, makes the new one. Set when the room opens; false when the room stays (a save that failed).
    public Func<CodeLanguage, Task<bool>>? RestartCodebase { get; set; }
    public EditorController Editor { get; }
    /// The whiteboard, one per attempt (docs/mac/modules/board.md). There is no whiteboard on Windows yet, so nothing is drawn or saved.
    public BoardController Board { get; }
    /// Which of code and board is shown, or has focus in a split.
    public EditorPanelState Panel { get; } = new();
    /// A project room's Search view and Go to file (ProjectSearchView.cs).
    public ProjectFinder Finder { get; } = new();
    /// Back and Forward through a project room's jumps (PracticeModel+Build.cs).
    public NavigationHistory Navigation { get; } = new();
    /// A project room's Markdown files shown as formatted reading text (PracticeModel+Markdown.cs).
    public MarkdownPreviews MarkdownPreviews { get; private set; } = new();
    public DateTimeOffset StartedAt { get; }
    /// The interview this attempt continues, if it began as one.
    public string? ContinuedFrom { get; }
    /// Hints in the order they are given, gentlest first.
    public List<Hint> Hints { get; }
    /// The online assessment this room is a part of: its clock, and no hints, solution or Ask Sam. Null in every other room.
    public AssessmentRun? Assessment { get; }
    /// The person's own tests, on a coding question with a function or class to call (`CustomTests.Offered`). Null in every other room.
    public CustomTestBench? CustomTests { get; }

    public PracticeTimer Timer { get; private set; }
    private List<PracticeHint> hintsShown = [];
    public IReadOnlyList<PracticeHint> HintsShown => hintsShown;
    public SolutionStageType SolutionStage { get; private set; } = SolutionStageType.Hidden;
    public double? SolutionShownAt { get; private set; }
    /// A DSA or SQL solution is open, across the whole room window. A Build room keeps this on `BuildRoom`.
    private bool solutionOpen;
    public bool SolutionOpen { get => solutionOpen; set => Set(ref solutionOpen, value); }
    /// Show solution is asking first, in its flyout: the first open of an attempt marks it as solution shown.
    private bool asksBeforeSolution;
    public bool AsksBeforeSolution { get => asksBeforeSolution; set => Set(ref asksBeforeSolution, value); }
    /// Where the solution is being read, kept while the room is open.
    public SolutionPlace SolutionPlace { get; } = new();
    /// Of the two tabs, the solution is the one on screen.
    private bool readsSolution;
    public bool ReadsSolution { get => readsSolution; set => Set(ref readsSolution, value); }
    /// A run is going, claimed the moment Run is pressed.
    private bool isRunningCode;
    public bool IsRunningCode { get => isRunningCode; set => Set(ref isRunningCode, value); }
    /// The run or Submit going now, so a save waits for its verdict (`WaitForRun`).
    public Task? CodeTask { get; set; }
    /// The last run's result and when, seconds into the attempt.
    private (RunResult Result, double At)? lastResult;
    public (RunResult Result, double At)? LastResult { get => lastResult; set { lastResult = value; Changed(nameof(LastResult)); } }
    public PracticeRunTally? LastRun { get; set; }
    private int runs;
    public int Runs { get => runs; set => Set(ref runs, value); }
    /// Every run as counts, oldest first, saved for the attempt page's timeline.
    public List<PracticeRunTally> RunLog { get; set; } = [];
    /// Every run of the attempt, oldest first, for a help session's seed; a Build room's with its project as one text.
    public List<TestRunRecord> RunRecords { get; set; } = [];
    /// The run that solved the question in this attempt and when; null until one does (`NoteSolve`).
    private SolvedAt? solved;
    public SolvedAt? Solved { get => solved; private set => Set(ref solved, value); }
    /// The newest run whose Accepted moment has been drawn: a redraw, or a switch of tabs, never plays it again.
    public int CelebratedRun { get; set; }
    /// The solve card's moment has played: a later pass after a failing run doesn't play it again.
    public bool SolveCelebrated { get; set; }
    /// When help first joined, in seconds into the attempt (0 for help kept from before a resume); null while none has.
    public double? FirstHelpAt { get; private set; }
    /// The hidden tests aren't on this machine: a Run has only the examples, so passing them solves nothing.
    public bool TestsMissing { get; }
    /// A "Line N" in the results was clicked and its line is marked: the next run or edit takes the mark away.
    public bool MarksErrorLine { get; set; }
    private (int Line, int Column)? cursor;
    public (int Line, int Column)? Cursor { get => cursor; private set { cursor = value; Changed(nameof(Cursor)); } }
    /// The editor's text as its change feed last reported it (300 ms debounce).
    public string LatestCode { get; set; }
    /// Set once the attempt is saved (the History id), or when there was nothing to save.
    private bool isFinished;
    public bool IsFinished { get => isFinished; private set => Set(ref isFinished, value); }
    public string? SavedSessionID { get; private set; }
    private string? saveProblem;
    public string? SaveProblem { get => saveProblem; private set => Set(ref saveProblem, value); }
    public const string DraftProblemPrefix = "Your draft couldn't be saved";

    /// Text as one sentence in the app's own style: one full stop at the end and a straight apostrophe. A system file error already ends with
    /// its own stop and uses a curly apostrophe, which put two stops and two kinds of apostrophe in one sentence.
    public static string AsSentence(string text)
    {
        var sentence = text.Replace('’', '\'').Trim();
        while (sentence.EndsWith('.')) sentence = sentence[..^1];
        return sentence + ".";
    }

    /// A Build draft's save: its reason when it failed, null when one worked (which clears only a draft's own problem).
    public void NoteDraftSave(string? problem)
    {
        if (problem is not null) SaveProblem = AsSentence($"{DraftProblemPrefix}: {problem}");
        else if (SaveProblem?.StartsWith(DraftProblemPrefix, StringComparison.Ordinal) == true) SaveProblem = null;
    }

    /// What Flag offers on this question, set when the room opens. Null hides it.
    public QuestionFlagSubject? FlagOffer { get; set; }
    /// The question's Overview (`CatalogEntry.Overview`), set when the room opens. Null shows none.
    public string? Overview { get; set; }
    /// The flag sheet is up, so Run and Finish wait: Ctrl+Enter is the sheet's Send.
    public bool IsFlagSheetOpen { get; set; }
    /// Reads the editor's current text. The editor page by default; tests replace it.
    public Func<Task<string?>> CodeSource { get; set; }
    /// Reads every file of a Build project. The page by default; tests replace it.
    public Func<Task<Dictionary<string, string>?>> ProjectSource { get; set; }
    public ICodeRunner Runner { get; }
    public SessionStore? Store { get; }
    /// Where the custom tests are kept between visits.
    public ICustomTestStoring? CustomTestStore { get; }
    public CancellationTokenSource? CustomTestSave { get; set; }
    public IInterviewClock Clock { get; }
    public OpenGrindSettings Settings { get; }
    private readonly double openedAt;
    /// Time spent before this room opened (an interview handed over), in seconds.
    private readonly double elapsedBefore;
    private readonly string starterCode;
    public bool Closed { get; private set; }
    /// The timer's reading as the room opened (a resumed Build draft brings its time back, a handed-over interview its clock).
    private readonly double timerAtOpening;
    private readonly bool timerRunningAtOpening;
    /// What the room opened with, so that what was brought in (a handed-over interview's code, a Build draft's hints) isn't counted as this
    /// sitting's work.
    private readonly string codeAtOpening;
    private readonly int hintsAtOpening;
    private readonly bool solutionShownAtOpening;
    private readonly int switchesAtOpening;

    public PracticeModel(
        ProblemDossier problem, CodeLanguage language, bool isRandom, OpenGrindSettings settings, ICodeRunner runner, SessionStore? store,
        IInterviewClock? clock = null, PracticeHandover? handover = null, bool? appIsDark = null, BuildFormat? buildFormat = null,
        BuildDraftStore? buildDrafts = null, bool testsMissing = false, CodebaseSession? codebase = null, CodebaseInterviewLink? interview = null,
        AssessmentRun? assessment = null, CodebaseKept? kept = null, ICustomTestStoring? customTestStore = null)
    {
        Problem = problem;
        Assessment = assessment;
        var startDrafts = handover?.Drafts ?? new EditorDrafts(language, EditorDrafts.StartersFor(problem, settings.Editor.ClampedIndentSize));
        drafts = startDrafts;
        IsRandom = isRandom;
        Settings = settings;
        Runner = runner;
        Store = store;
        CustomTestStore = customTestStore;
        TestsMissing = testsMissing;
        Clock = clock ?? new SystemClock();
        // An online assessment hides its questions on the start sheet only: in the room each part has its own name.
        var setup = new InterviewSetup(problem, language, isRandom: isRandom && assessment is null);
        Presentation = new ProblemPresentation(setup, revealIdentity: false);
        starterCode = startDrafts.Starter(startDrafts.StartLanguage);
        BuildRoom? build = null;
        if (buildFormat is { } format && problem.Build is { } blueprint)
            build = new BuildRoom(problem, blueprint, format, language, buildDrafts, testsMissing);
        Build = build;
        var room = codebase is null ? null : new CodebaseRoom(codebase);
        // A kept practice opens with its tabs, drafts and plan as they were left (its session was resumed before the room was made).
        if (room is not null && kept is not null) room.Restore(kept.Resume);
        Codebase = room;
        CodebaseInterview = interview;
        if (build is null && room is null && OpenGrind.Core.CustomTests.Offered(problem))
        {
            List<CustomTest> savedTests;
            try { savedTests = customTestStore?.CustomTests(problem.Id) ?? []; } catch (Exception) { savedTests = []; }
            CustomTests = new CustomTestBench(problem, savedTests);
        }
        // Classic is the design and the talk: there is nothing a hint about the tests would help with.
        Hints = build?.Format == BuildFormat.Classic || room is not null || (assessment is not null && !AssessmentRunRoom.OffersHints)
            ? [] : [.. problem.Hints.OrderBy(h => h.Level)];
        StartedAt = kept?.StartedAt ?? DateTimeOffset.FromUnixTimeSeconds((long)Math.Round(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0));
        ContinuedFrom = handover?.InterviewSessionID;
        openedAt = Clock.Now;
        elapsedBefore = kept?.Resume.Seconds ?? handover?.Elapsed ?? 0;
        KeptDirectory = kept?.Directory;
        if (kept is not null) HelpSessions.AddRange(kept.Resume.HelpSessions);
        if (HelpSessions.Count > 0) FirstHelpAt = 0;
        var timer = new PracticeTimer((assessment is not null ? AssessmentRun.Minutes(assessment.Part) : (double?)null) ?? handover?.TargetMinutes ?? build?.Format.Minutes ?? (room is not null ? SessionStore.CodebaseMinutes : (double?)null) ?? PracticeTarget.Minutes(problem));
        if (handover is not null) timer.Resume(handover.Elapsed, Clock.Now);
        List<PracticeHint> hintsKept = [];
        var solutionKept = false;
        if (build is not null && buildDrafts is not null
            && buildDrafts.Load(problem.Id, build.Format, language, build.Files.Entry) is { } saved)
        {
            timer.Restore(saved.State.Elapsed);
            // What the draft kept beyond its files: the hints already seen, the solution once shown.
            hintsKept = [.. Hints.Take(saved.State.Hints ?? 0).Select(h => new PracticeHint(h.Level, h.Text, 0))];
            solutionKept = saved.State.SolutionShown == true;
        }
        hintsShown = hintsKept;
        if (solutionKept)
        {
            SolutionStage = SolutionStageType.Shown;
            SolutionShownAt = 0;
            // The solution already shown opens on it, as it did when it was first shown.
            if (build is { HasSolution: true }) { build.SolutionOpen = true; build.ReadsSolution = true; }
        }
        Timer = timer;
        timerAtOpening = timer.Elapsed(Clock.Now);
        timerRunningAtOpening = timer.IsRunning;
        hintsAtOpening = hintsKept.Count;
        solutionShownAtOpening = solutionKept;
        switchesAtOpening = startDrafts.Switches.Count;
        var code = build is not null ? build.Files.Project.Files.GetValueOrDefault(build.Files.Entry) ?? ""
            : room is not null ? room.Files.Project.Files.GetValueOrDefault(room.Files.Entry) ?? "" : handover?.Code ?? starterCode;
        LatestCode = code;
        codeAtOpening = code;
        var dark = appIsDark ?? Palette.IsDark;
        Editor = new EditorController(new EditorConfiguration(code, language, settings.Editor)
        {
            AppIsDark = dark,
            Accent = ColorTheme.Current.EditorAccent,
            ProjectFiles = (build?.Files ?? room?.Files) is { } shown
                ? new EditorConfiguration.Project(shown.Project.Files, shown.ActiveFile, build?.Starter.Project.Files ?? room?.Start) : null,
            // A starter opens where its code goes, code kept from the interview at its end; so does a Build project's file. A Codebase
            // room's file is the repository's own, so it opens at the top.
            Caret = build is not null ? BuildCaret(build) : room is not null ? null : startDrafts.CaretFor(startDrafts.Language, code),
        }) { Settings = settings.Editor };
        var editor = Editor;
        Board = new BoardController(new BoardConfiguration
        {
            Scene = handover?.BoardScene, AppIsDark = dark, Hint = BoardHint.Practice,
        });
        if (handover?.Pane is { } pane) Panel.Shown = pane;
        CodeSource = () => editor.CurrentCode();
        ProjectSource = () => editor.CurrentFiles();
        if (handover?.LastRun is { } run)
        {
            // The interview's Run is practice's Run: every test.
            LastResult = (run, handover.Elapsed);
            LastRun = new PracticeRunTally(run, handover.Elapsed);
        }
        Editor.OnEvent = HandleEditorEvent;
        if (CustomTests is { } bench) bench.OnChange = ScheduleCustomTestSave;
        // A room with a file tree moves through its code by names (PracticeModel+Build.cs).
        if (build is not null || room is not null) Editor.SetSymbols(true);
        StartMarkdownPreviews();
        if (kept is not null && room is not null) RestoreReading(kept.Resume.Reading);
        // The code is theirs to type from the start (a Codebase room gives the editor the keyboard when its kickoff card closes).
        if (room is null && Panel.Shown == PanelPane.Code) Editor.FocusWhenReady();
    }

    // Time

    /// Seconds since the attempt began, the handed-over interview's time included.
    public double AttemptTime => elapsedBefore + Math.Max(0, Clock.Now - openedAt);

    public double TimerElapsed => Timer.Elapsed(Clock.Now);

    public void StartTimer() { Timer.Start(Clock.Now); Changed(nameof(Timer)); }
    public void PauseTimer() { Timer.Pause(Clock.Now); Changed(nameof(Timer)); }
    public void ResetTimer() { Timer.Reset(); Changed(nameof(Timer)); }

    public void ToggleTimer()
    {
        if (Timer.IsRunning) PauseTimer(); else StartTimer();
    }

    /// What the attempt records as its time: the timer's reading when it was used, else how long the room was open.
    public (double Seconds, bool FromTimer) TimeTaken => Timer.IsStarted ? (TimerElapsed, true) : (AttemptTime, false);

    // Hints and the solution

    public Hint? NextHint => hintsShown.Count < Hints.Count ? Hints[hintsShown.Count] : null;

    /// Shows the next hint, one at a time, only when asked.
    public void RevealNextHint()
    {
        if (IsFinished || NextHint is not { } hint) return;
        hintsShown.Add(new PracticeHint(hint.Level, hint.Text, AttemptTime));
        Changed(nameof(HintsShown));
        if (IsHelpOn) helpLink?.HintShown(hint.Level);
    }

    /// The teacher gave hint `level` during help: the ladder moves on to it here too. Not told back to the teacher.
    public void HintGiven(int level)
    {
        while (NextHint is { } hint && hint.Level <= level) hintsShown.Add(new PracticeHint(hint.Level, hint.Text, AttemptTime));
        Changed(nameof(HintsShown));
    }

    /// The solution the panel shows: the optimal step of the ladder, else its last.
    public SolutionStep? Solution => Problem.SolutionLadder.FirstOrDefault(s => s.Optimal) ?? Problem.SolutionLadder.LastOrDefault();

    /// Whether Show solution asks first: the first open of a DSA or SQL attempt that isn't solved, which marks it as solution shown.
    public bool SolutionAsksFirst => Build is null && Codebase is null && Solution is not null && SolutionStage != SolutionStageType.Shown && Solved is null;

    /// "Show solution", at the foot of the problem: a Build room's opens in the problem panel, on the solution; a DSA or SQL one across the
    /// whole room window, on the question. Seen once, the attempt is marked as solution shown. With no solution yet it says so, and nothing
    /// is marked.
    public void OpenSolution()
    {
        if (Assessment is not null && !AssessmentRunRoom.OffersSolution) return;
        if (Build is { } build)
        {
            if (build.HasSolution && SolutionStage != SolutionStageType.Shown && Solved is null)
            {
                SolutionStage = SolutionStageType.Shown;
                SolutionShownAt = AttemptTime;
                build.SolutionStep = 1;
                build.ShowsAllSteps = false;
                if (IsHelpOn) helpLink?.SolutionShown();
            }
            build.SolutionOpen = true;
            build.ReadsSolution = true;
            Changed(nameof(SolutionStage));
            return;
        }
        if (Solution is null) return;
        // Read after the solve, the solution is the review: the attempt was solved without it.
        if (SolutionStage != SolutionStageType.Shown && Solved is null)
        {
            SolutionStage = SolutionStageType.Shown;
            SolutionShownAt = AttemptTime;
            Changed(nameof(SolutionStage));
            if (IsHelpOn) helpLink?.SolutionShown();
        }
        AsksBeforeSolution = false;
        SolutionOpen = true;
        ReadsSolution = true;
    }

    /// Back to the problem alone. The attempt stays marked: Show solution opens it again where it was.
    public void HideSolution()
    {
        if (Build is { } build) { build.SolutionOpen = false; build.ReadsSolution = false; }
        SolutionOpen = false;
        ReadsSolution = false;
    }

    // Running

    public RunSummary? RunSummary
    {
        get
        {
            // A Codebase room draws its own output, which never shows a hidden test's values.
            if (Codebase is not null || LastResult is not { } last) return null;
            if (Build is not { } build) return new RunSummary(last.Result, Problem.Signature);
            var summary = new RunSummary(last.Result, (build.RunDossier ?? Problem).Signature);
            if (!build.Format.TestsJudge)
            {
                // Classic runs for the candidate's own information: nothing here is a verdict.
                summary.Tone = RunSummary.ToneType.Neutral;
                if (last.Result.TestedCases.Count > 0)
                    summary.Headline = $"{last.Result.PassedCount} of {Format.Count(last.Result.TestedCases.Count, "test")} matched. Not part of the verdict.";
            }
            else if ((build.OpenedLine ?? build.FinishedLine) is { } line)
            {
                summary.Headline += $". {line}";
            }
            return summary;
        }
    }

    /// Run: every test, hidden ones included, as in the interview room. There is no separate Submit (docs/mac/ui.md says why). In a Build room,
    /// every test the format has opened.
    public void Run()
    {
        if (Codebase is not null) StartCodebaseRun(null, null);
        else if (Build is not null) StartBuildRun(null, null);
        else Start(null);
    }

    /// One run at a time, claimed at once: a second press while one is going is dropped.
    private void Start(string? code)
    {
        if (IsRunningCode || IsFinished || Closed || IsSwitchingLanguage) return;
        IsRunningCode = true;
        ClearErrorLine();
        CodeTask = RunNow(code);
    }

    /// Waits for the run or Submit going now, if any, so what is saved next has its verdict: a save never races a run.
    public async Task WaitForRun()
    {
        while (IsRunningCode && CodeTask is { } task)
        {
            try { await task; } catch { }
            if (ReferenceEquals(CodeTask, task)) break;
        }
    }

    private async Task RunNow(string? code)
    {
        var text = code ?? await CurrentCode();
        await Perform(text);
    }

    private async Task Perform(string code)
    {
        LatestCode = code;
        StartCustomTests(code);
        RunResult result;
        try { result = await Runner.Run(code, Language, Problem, Problem.Tests); }
        catch (Exception e)
        {
            Log.Error($"Practice run failed: {e.Message}");
            result = new RunResult(RunResult.StatusType.InternalError, Language, [], wallTimeMs: 0, message: e.Message);
        }
        var at = AttemptTime;
        RunLog.Add(new PracticeRunTally(result, at));
        RunRecords.Add(new TestRunRecord(at, code, result));
        LastRun = new PracticeRunTally(result, at);
        LastResult = (result, at);
        IsRunningCode = false;
        Runs += 1;
        NoteSolve();
        Log.Notice($"Practice run: {result.Summary}");
    }

    /// Whether the last run solved the question: every test passed, hidden ones included; in a Build room, every stage with nothing left to
    /// open. A Codebase project is solved by Finish's verdict (`FinishCodebase`), and an online assessment is never celebrated.
    public bool LastRunSolves
    {
        get
        {
            if (Assessment is not null || Codebase is not null) return false;
            if (Build is { } build) return build.StepsOnWhenSolved;
            return !TestsMissing && RunSummary?.Tone == RunSummary.ToneType.Success;
        }
    }

    /// The statement's "Solved" mark: this attempt solved the question. Never in an online assessment or a Codebase Interview.
    public bool ShowsSolved => Solved is not null && Assessment is null && CodebaseInterview is null;

    /// Keeps the first run that solved the question, for the solve card and the statement's Solved mark.
    public void NoteSolve()
    {
        if (Solved is not null || !LastRunSolves) return;
        Solved = new SolvedAt(Runs, LastResult?.At ?? AttemptTime);
    }

    /// Whether a "Line N" in the results can move the caret: the code's one document, or a file of a Build project. A Codebase room's output
    /// has its own file links.
    public bool LinksErrorLine(ErrorLineLink link)
    {
        if (Codebase is not null) return false;
        if (Build is { } build) return BuildErrorLocation.At(link, build.Files.Project) is not null;
        return link.Path is null;
    }

    /// A "Line N" in the results was clicked: the caret goes there and the line is marked until the next run or edit.
    public void RevealErrorLine(ErrorLineLink link)
    {
        if (!LinksErrorLine(link)) return;
        if (Build is { } build)
        {
            if (BuildErrorLocation.At(link, build.Files.Project) is { } location) OpenLocation(location);
        }
        else
        {
            Panel.Shown = PanelPane.Code;
            Editor.RevealLine(null, link.Line);
            MarksErrorLine = true;
        }
    }

    /// Takes the mark of a clicked error line away, if there is one.
    public void ClearErrorLine()
    {
        if (!MarksErrorLine) return;
        MarksErrorLine = false;
        Editor.ClearErrorHighlights();
    }

    // Editor

    /// An event from the editor page. Public so tests can stand in for the page.
    public void HandleEditorEvent(EditorController.Event @event)
    {
        switch (@event)
        {
            case EditorController.Event.Cursor c:
                Cursor = (c.Line, c.Column);
                break;
            case EditorController.Event.Change change:
                LatestCode = change.Code;
                ClearErrorLine();
                break;
            case EditorController.Event.Run run:
                // Ctrl+Enter inside the editor: Run, with the text the page sent.
                if (Build is null && Codebase is null) Start(run.Code);
                break;
            case EditorController.Event.FileChange fileChange:
                ClearErrorLine();
                if (Codebase is not null) { CodebaseEdited(fileChange.Path, fileChange.Code); break; }
                Build?.Files.SetText(fileChange.Code, fileChange.Path);
                NoteBuildEdit();
                break;
            case EditorController.Event.FileRun fileRun:
                if (Codebase is not null) StartCodebaseRun(fileRun.Path, fileRun.Code); else StartBuildRun(fileRun.Path, fileRun.Code);
                break;
            case EditorController.Event.FilePaste paste:
                if (Codebase is not null) { CodebasePasted(paste.Pasted, paste.Path, paste.Code); break; }
                Build?.Files.SetText(paste.Code, paste.Path);
                NoteBuildEdit();
                break;
            case EditorController.Event.FileSelection selected:
                if (Codebase is { } room) room.Selection = selected.Lines is { } lines ? new CodebaseLines(selected.Path, lines.First, lines.Last) : null;
                break;
            case EditorController.Event.FileSource source:
                ShowMarkdownSource(source.Path);
                break;
            case EditorController.Event.FileDefinition definition:
                GoToDefinition(definition.To, definition.Length, definition.From);
                break;
            case EditorController.Event.FileUsages usages:
                ShowUsages(usages.Name, usages.Found);
                break;
            case EditorController.Event.FileHistory history:
                if (history.Back) GoBack(); else GoForward();
                break;
            case EditorController.Event.FileRevert revert:
                AskRevert(revert.Path);
                break;
            case EditorController.Event.DiffClosed closed:
                DiffClosed(closed.Path);
                break;
        }
    }

    /// The editor was given new text by the app (a language switch), not by a keystroke.
    public void NoteCodeOnScreen(string code) => LatestCode = code;

    /// The code on screen: the page's own text, else the last change it reported.
    public async Task<string> CurrentCode()
    {
        if (Closed || await CodeSource() is not { } code) return LatestCode;
        LatestCode = code;
        return code;
    }

    // Finishing

    /// Whether there is anything worth saving: an attempt that only opened the problem and left leaves nothing in History.
    public bool HasWork
    {
        get
        {
            // Opening files and switching tabs is reading, not work: leaving after only that saves nothing. Help on, or ending, is work: the
            // attempt must be saved with its help session, never left behind it. A part of an online assessment reached is always kept:
            // History's row says how far the run got.
            if (Assessment is not null) return true;
            if (Codebase is { } room) return room.HasWork || HelpSessions.Count > 0 || CodebaseHelpLive;
            var codeChanged = Build?.IsProjectEdited ?? LatestCode != starterCode;
            // Help on, or ending, is work: the attempt must be saved with its help session, never left behind it.
            return Runs > 0 || hintsShown.Count > 0 || SolutionStage == SolutionStageType.Shown || Timer.IsStarted || HelpSessions.Count > 0 || codeChanged
                || ContinuedFrom is not null || Drafts.Switches.Count > 0 || Board.HasDrawn || (Build?.Revealed ?? 0) > 0;
        }
    }

    /// Whether this sitting did anything: `HasWork`, except that what the room opened with is not new work: a Build draft brought back, or an
    /// interview's code and clock handed over. Read after the page's text has been read (`CurrentCode`, `SyncFilesFromPage`).
    public bool HasWorkThisSitting
    {
        get
        {
            if (Codebase is not null) return HasWork;
            if (Build is null && ContinuedFrom is null) return HasWork;
            var codeChanged = Build?.IsChangedSinceOpening ?? LatestCode != codeAtOpening;
            var timerChanged = Timer.IsRunning != timerRunningAtOpening || (!Timer.IsRunning && Timer.Elapsed(Clock.Now) != timerAtOpening);
            return codeChanged || Runs > 0 || HelpSessions.Count > 0 || hintsShown.Count != hintsAtOpening
                || (SolutionStage == SolutionStageType.Shown && !solutionShownAtOpening) || timerChanged || Drafts.Switches.Count != switchesAtOpening
                || Board.HasDrawn;
        }
    }

    /// The outcome as it stands, with `code` as the final code.
    public PracticeOutcome Outcome(string finalCode, DateTimeOffset? endedAt = null)
    {
        var taken = TimeTaken;
        var ended = endedAt ?? DateTimeOffset.UtcNow;
        var outcome = new PracticeOutcome(
            DateTimeOffset.FromUnixTimeSeconds((long)Math.Round(ended.ToUnixTimeMilliseconds() / 1000.0)), taken.Seconds, taken.FromTimer, Timer.TargetMinutes,
            Build is not null ? Build.Progress.TallyForHistory : LastRun, null, Runs, 0, finalCode, [.. hintsShown],
            SolutionStage == SolutionStageType.Shown, SolutionShownAt, ContinuedFrom).WithLanguage(Drafts);
        outcome.HelpSessions = HelpSessions.Count == 0 ? null : [.. HelpSessions];
        outcome.RunLog = RunLog.Count == 0 ? null : [.. RunLog];
        if (Build is { } build)
        {
            outcome.BuildFormat = build.Format;
            outcome.StagesPassed = [.. build.Progress.Passed];
            outcome.SkippedStages = build.Progress.Skipped.Count == 0 ? null : [.. build.Progress.Skipped];
            outcome.LiveChangeOpened = build.Progress.IsLiveChangeOpen ? true : null;
        }
        return outcome;
    }

    /// The hand-in judges every test itself in a plain coding room (`IAssessmentHandingIn`).
    public bool JudgesOnHandIn => !Closed && Codebase is null && Build is null;

    /// Every test judged on the code as it is now, as Run judges them, for an online assessment's hand-in.
    public async Task JudgeEveryTest()
    {
        IsRunningCode = true;
        await Perform(await CurrentCode());
    }

    /// Ends the attempt and saves it to History when there is anything to save. Idempotent. Returns the saved session's id; null when nothing
    /// was saved (no work, no store, or the save failed, which `SaveProblem` explains).
    public async Task<string?> Finish()
    {
        if (IsFinished) return SavedSessionID;
        // A Run or Submit still going lands first: its verdict is what the attempt keeps (End assessment, the clock, Back, quitting).
        await WaitForRun();
        if (IsFinished) return SavedSessionID;
        if (Codebase is not null) return await FinishCodebase();
        string code;
        if (Build is { } room)
        {
            await SyncFilesFromPage();
            code = room.Files.Project.Files.GetValueOrDefault(room.Files.Entry) ?? "";
        }
        else
        {
            code = await CurrentCode();
        }
        if (IsFinished) return SavedSessionID;
        if (Timer.IsRunning) PauseTimer();
        IsFinished = true;
        Editor.SetReadOnly(true);
        if (!HasWork || Store is not { } store) return null;
        var record = SessionRecord.Practice(StartedAt, Problem, IsRandom, Drafts.StartLanguage, Timer.TargetMinutes, Settings.Interview.CandidateName, Settings);
        record.BuildFormat = Build?.Format;
        record.Run = Assessment?.Mark(1);
        var outcome = Outcome(code);
        var project = Build?.Files.Project;
        var start = Build?.Starter.Project;
        var otherDrafts = Drafts.OtherDrafts;
        try
        {
            var directory = await Task.Run(() => store.SavePractice(record, outcome, otherDrafts, null, project, start));
            SavedSessionID = directory.Id;
            SaveProblem = null;
            if (Build is { } build)
            {
                build.SaveCancel?.Cancel();
                build.Store?.Clear(Problem.Id, build.Format, Language);
            }
            Log.Notice($"Practice saved: {directory.Id}");
        }
        catch (Exception e)
        {
            SaveProblem = $"The attempt couldn't be saved: {e.Message}";
            Log.Error($"Practice save failed: {e.Message}");
            // Let the user try again.
            IsFinished = false;
            HoldsTyping(ProjectFiles?.ActiveFile ?? "");
        }
        Changed(nameof(SavedSessionID));
        return SavedSessionID;
    }

    /// The room is going away.
    public void Close()
    {
        if (Closed) return;
        if (CodebaseInterview is { Ended: false } link) _ = link.End();
        if (CodebaseHelp is { Ended: false } help) _ = help.EndHelp();
        SaveDraftNow();
        SaveCustomTestsNow();
        KeepTask?.Cancel();
        Closed = true;
        Editor.TearDown();
        Board.TearDown();
    }
}

// MARK: - Custom tests

public sealed partial class PracticeModel
{
    /// The person's tests that read, run beside the question's own: their code and the reference solution at once, on their own
    /// (`CustomTestRun`), so the run of the question's tests, its verdict and its record never see them.
    public void StartCustomTests(string code)
    {
        if (CustomTests is not { } bench) return;
        var tests = bench.Runnable;
        var generation = bench.BeginRun([.. tests.Select(t => t.Id)]);
        if (tests.Count == 0) return;
        var (runner, problem, language) = (Runner, Problem, Language);
        bench.RunTask = RunCustomTests(bench, code, language, problem, tests, runner, generation);
    }

    private static async Task RunCustomTests(CustomTestBench bench, string code, CodeLanguage language, ProblemDossier problem,
        List<(string Id, List<JSONValue> Args)> tests, ICodeRunner runner, int generation)
    {
        List<CustomTestResult> results;
        try { results = await CustomTestRun.Run(code, language, problem, tests, runner); }
        catch (Exception e)
        {
            Log.Error($"Custom tests didn't run: {e.Message}");
            results = [];
        }
        bench.FinishRun(results, generation);
    }

    /// Keeps the custom tests a moment after the last change.
    public void ScheduleCustomTestSave()
    {
        CustomTestSave?.Cancel();
        var cancel = new CancellationTokenSource();
        CustomTestSave = cancel;
        _ = SaveCustomTestsAfter(cancel.Token);
    }

    private async Task SaveCustomTestsAfter(CancellationToken token)
    {
        try { await Task.Delay(TimeSpan.FromMilliseconds(400), token); } catch (OperationCanceledException) { return; }
        if (token.IsCancellationRequested) return;
        SaveCustomTestsNow();
    }

    public void SaveCustomTestsNow()
    {
        CustomTestSave?.Cancel();
        CustomTestSave = null;
        if (CustomTests is not { } bench || CustomTestStore is not { } store) return;
        try { store.SaveCustomTests([.. bench.Tests], Problem.Id, DateTimeOffset.UtcNow); }
        catch (Exception e) { Log.Error($"Custom tests not kept: {e.Message}"); }
    }
}

/// Practice's view choices, remembered between attempts.
public static class PracticeDefaults { }

// MARK: - Help

public sealed partial class PracticeModel : IHelpedAttempt
{
    private bool isHelpOn;
    /// Help when stuck: a help room is on screen over this attempt, which waits under it.
    public bool IsHelpOn { get => isHelpOn; private set => Set(ref isHelpOn, value); }
    /// What the help room tells the attempt about its hints and solution while help is on.
    private HelpLink? helpLink;
    /// The help sessions this attempt kept, which History lists with it and which make it count as helped.
    public List<string> HelpSessions { get; } = [];
    /// A picture of the board taken as help was asked for, which the models see from the start.
    private BoardSnapshot? handoverPicture;

    public string HelpQuestionID => Problem.Id;
    public bool HelpIsRandom => IsRandom;
    public CodeLanguage HelpLanguage => Language;

    /// A coding question as it is; a Build question as its format's round, machine coding as implementation, and none when it has no
    /// interviewer's notes (it has no Learn either). A system design question isn't practised in this room: its page is `SystemDesignPractice`.
    public ProblemDossier? HelpDossier
    {
        get
        {
            if (Build is { } build) return Problem.ForBuildRound(build.Format);
            // A Codebase room: On your own Practice only, once the teacher's notes are loaded. With AI has the assistant, and an Interview an
            // interviewer, already in the room.
            if (Codebase is { } room) return room.Format == CodebaseFormat.OnYourOwn && CodebaseInterview is null ? room.HelpRound : null;
            return Problem.IsDesign ? null : Problem;
        }
    }

    public bool AcceptsHelp => !IsFinished && !IsHelpOn && HelpDossier is not null && (Assessment is null || AssessmentRunRoom.OffersAskSam);

    /// The attempt as it stands, for the teacher to join from: the code on screen (a Build project as one text), the other drafts, every run,
    /// the hints and when, the solution, how long it has been open, a Build attempt's stages, and what History knows of the question
    /// (`earlier`, `past`).
    public async Task<HelpSeed> HelpSeed(List<HelpSeed.EarlierHelp> earlier, List<HelpSeed.PastAttempt> past)
    {
        await Board.CurrentScene();
        handoverPicture = HasDrawing ? await Board.CurrentSnapshot() : null;
        var hints = hintsShown.Select(h => new HelpSeed.HintShown(h.Level, h.At)).ToList();
        if (Codebase is { } codebase)
        {
            await SyncCodebaseFromPage();
            var session = codebase.Session;
            return new HelpSeed(BuildProjectText.Text(session.Project), runs: [.. RunRecords], openSeconds: AttemptTime, earlier: earlier, past: past,
                starter: codebase.HelpRound?.CodebaseRound?.Start, codebase: new HelpSeed.CodebaseWork(session.Log.Lines, session.Progress.Open.Select(p => p.Id).ToList()));
        }
        if (Build is not { } build)
        {
            var code = await CurrentCode();
            return new HelpSeed(code, drafts: Drafts.OtherDrafts, runs: [.. RunRecords], hints: hints, solutionShownAt: SolutionShownAt,
                openSeconds: AttemptTime, earlier: earlier, past: past);
        }
        await SyncFilesFromPage();
        var classic = build.Format == BuildFormat.Classic;
        var attempt = new HelpSeed.BuildAttempt(
            build.Format, classic ? null : build.Progress.Stage ?? build.Blueprint.MainStages.LastOrDefault()?.Id, [.. build.Progress.Skipped],
            classic ? [.. build.Reveals.Take(build.Revealed).Select(r => r.Line)] : []);
        return new HelpSeed(BuildProjectText.Text(build.Files.Project), runs: [.. RunRecords], hints: hints, solutionShownAt: SolutionShownAt,
            openSeconds: AttemptTime, earlier: earlier, past: past, starter: BuildProjectText.Text(build.Starter.Project), build: attempt);
    }

    /// Whether anything is drawn: the page's own count, or the scene it was opened on or last gave (a scene loaded from its file reports no
    /// count until it is touched).
    public bool HasDrawing => Board.ElementCount > 0 || SystemDesignPractice.DrawnElements(Board.LatestScene) > 0;

    /// The editor whole, the drafts, a Build project's files, the problem panel as it is, the drawing and the pane on screen.
    public HelpHandover HelpHandover => new(
        editor: Editor, drafts: Drafts, code: Build is { } build ? BuildProjectText.Text(build.Files.Project) : LatestCode,
        buildFiles: Build?.Files, statement: this, boardScene: HasDrawing ? Board.LatestScene : null,
        boardPicture: HasDrawing ? handoverPicture ?? Board.LastSnapshot : null, pane: Panel.Shown, clock: () => AttemptTime);

    public void HelpJoined(HelpLink link)
    {
        FirstHelpAt ??= AttemptTime;
        IsHelpOn = true;
        helpLink = link;
    }

    /// A run made in the help room: the attempt counts it as its own, stamped on the attempt's clock. A Build run goes through the room's own
    /// rules, so a stage it passes opens here too.
    public void HelpRun(string code, RunResult result)
    {
        var at = AttemptTime;
        RunRecords.Add(new TestRunRecord(at, code, result));
        if (Build is { } build)
        {
            ApplyBuildRun(result, Problem.ForBuildStage(build.Progress.Scope));
            return;
        }
        LatestCode = code;
        LastResult = (result, at);
        Runs += 1;
        LastRun = new PracticeRunTally(result, at);
        RunLog.Add(new PracticeRunTally(result, at));
    }

    /// The help room has gone: the editor is this room's again, with what was written there, every language's draft, a Build project's files as
    /// the room left them, and anything drawn there.
    public async Task HelpEnded(HelpHandback back)
    {
        IsHelpOn = false;
        helpLink = null;
        if (back.Drafts is { } drafts) Drafts = drafts;
        if (back.Code is { } code && Build is null) LatestCode = code;
        Editor.OnEvent = HandleEditorEvent;
        HoldsTyping(ProjectFiles?.ActiveFile ?? "");
        if (back.BoardScene is { } scene) Board.Adopt(scene);
        if (Build is { } build)
        {
            if (back.BuildFiles is { } files) build.Files = files;
            await SyncFilesFromPage();
            LatestCode = build.Files.Project.Files.GetValueOrDefault(build.Files.Entry) ?? "";
            SaveDraftInBackground();
        }
    }

    public void HelpSessionSaved(string? id)
    {
        if (id is not null && !HelpSessions.Contains(id)) HelpSessions.Add(id);
    }
}
