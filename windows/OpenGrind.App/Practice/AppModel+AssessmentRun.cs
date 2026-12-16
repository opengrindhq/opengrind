// Ported whole. Every question is read from Explore's query with no filter (the Mac's `visibleProblems`), Medium only, since that is all the run
// draws.
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// An online assessment's part of the start sheet: the two questions, picked as the sheet opens and never named, and what each has fetched.
/// Before you start names exactly what both parts need from these.
public sealed class AssessmentRunSheet(CatalogEntry part1, CatalogEntry part2) : Observable
{
    /// Part 1's coding question, and part 2's app task (also the sheet's `Entry`).
    public CatalogEntry Part1 { get; } = part1;
    public CatalogEntry Part2 { get; } = part2;
    private ProblemDossier? part1Dossier;
    /// Part 1's question with its tests, once read.
    public ProblemDossier? Part1Dossier { get => part1Dossier; set => Set(ref part1Dossier, value); }
    private CodebaseQuestion? part2Question;
    /// Part 2's app task with its hidden tests, once read.
    public CodebaseQuestion? Part2Question { get => part2Question; set => Set(ref part2Question, value); }
    private bool fetchFailed;
    /// A fetch failed: the tests aren't here, and Try again fetches them.
    public bool FetchFailed { get => fetchFailed; set => Set(ref fetchFailed, value); }
    /// A fetch is going.
    public bool IsFetching { get; set; }

    /// Both parts' tests are here: null while they are fetched, false when they couldn't be.
    public bool? TestsHere => Part1Dossier is not null && Part2Question is not null ? true : FetchFailed ? false : null;
}

public sealed partial class AppModel
{
    // What the run draws from

    /// A coding question part 1 can be (`AssessmentRunPick.IsCoding`).
    public static bool IsAssessmentCoding(CatalogEntry entry) => AssessmentRunPick.IsCoding(entry);

    /// An app task part 2 can be (`AssessmentRunPick.IsApp`).
    public static bool IsAssessmentApp(CatalogEntry entry) => AssessmentRunPick.IsApp(entry);

    private (int Revision, List<CatalogEntry> Entries)? assessmentEntriesCache;

    /// Every question a part can be, whatever Explore is filtered to (`AssessmentRunPick.Entries`), read once per catalog: the menu's check asks
    /// on every key press.
    private List<CatalogEntry> AssessmentEntries()
    {
        if (Repo is not { } repo) return [];
        if (assessmentEntriesCache is { } kept && kept.Revision == CatalogRevision) return kept.Entries;
        var entries = AssessmentRunPick.Entries(repo);
        assessmentEntriesCache = (CatalogRevision, entries);
        return entries;
    }

    /// The menu's Online assessment…: nothing else open, and a Medium coding question and a Medium app task to draw.
    public bool CanStartAssessmentRun()
    {
        if (!CanStartSomethingNew || IsNavigationHeld || IsSheetUp) return false;
        var all = AssessmentEntries();
        return all.Any(e => IsAssessmentCoding(e) && e.Difficulty == AssessmentRunPick.Difficulty)
            && all.Any(e => IsAssessmentApp(e) && e.Difficulty == AssessmentRunPick.Difficulty);
    }

    /// The two parts' picks from every question, by the run's rules (`AssessmentRunPick.Pick`).
    public (CatalogEntry Part1, CatalogEntry Part2)? PickAssessmentRun(DateTimeOffset? now = null) =>
        AssessmentRunPick.Pick(AssessmentEntries(), AssessmentRunPick.PastOf(History), now ?? DateTimeOffset.UtcNow, Status);

    // The sheet

    /// Online assessment… (Ctrl+Alt+Shift+R): the run's start sheet, both parts picked now and hidden.
    public void StartAssessmentRun()
    {
        if (!IsWindowFree || !CanStartAssessmentRun() || PickAssessmentRun() is not { } pick) return;
        ReplaceSetup(new SetupModel(this, pick.Part2, isRandom: true, kind: SessionKind.Practice, run: new AssessmentRunSheet(pick.Part1, pick.Part2)));
    }

    /// Reads both parts with their tests, and part 2's frameworks for the Framework row and Before you start. Again on Try again.
    public async Task LoadAssessmentRun(SetupModel setup)
    {
        if (setup.Run is not { } run || setup.Codebase is not { } sheet || run.IsFetching) return;
        run.IsFetching = true;
        run.FetchFailed = false;
        try
        {
            ProblemDossier? dossier = null;
            CodebaseQuestion? question = null;
            try { dossier = await LoadDossier(run.Part1.Id); } catch { }
            try { question = await LoadCodebaseQuestion(run.Part2.Id); } catch { }
            run.Part1Dossier = dossier is not null && !TestsMissing.Contains(dossier.Id) ? dossier : null;
            run.Part2Question = question is { TestsMissing: false } ? question : null;
            run.FetchFailed = run.Part1Dossier is null || run.Part2Question is null;
            if (question is not null && sheet.Languages.Count == 0) await ApplyStartLanguages(sheet, question);
        }
        finally { run.IsFetching = false; }
    }

    /// Before you start's own rows for the run: the coding language's toolchain, and both parts' tests.
    public SessionReadiness.AssessmentReadiness AssessmentReadiness(AssessmentRunSheet run, CodeLanguage language) =>
        new(language, Toolchains is { } report ? report.Runnable.Contains(language) : null, run.TestsHere);

    // The run

    /// The sheet's Start: both parts are made now, part 2's session with its assistant and project, and part 1's room opens with its clock.
    /// Nothing is fetched or checked between the parts. A part that can't be made keeps the sheet up with why.
    public async Task BeginAssessmentRun(SetupModel setup, IInterviewClock? clock = null)
    {
        if (setup.Run is not { } sheet || setup.Codebase is not { } codebase || sheet.Part1Dossier is not { } dossier || sheet.Part2Question is not { } question
            || codebase.IsStarting || !CanStartSomethingNew) return;
        codebase.IsStarting = true;
        codebase.Failure = null;
        CodebaseSession part2;
        try
        {
            var assistant = await Factories.CodebaseAssistant(this, CodebaseFormat.Assessment);
            if (!ReferenceEquals(setup, Setup)) return;
            var language = ChosenCodebaseLanguage(question, codebase);
            part2 = new CodebaseSession(question, CodebaseFormat.Assessment, language, Runner, assistant: assistant);
        }
        catch (Exception error)
        {
            codebase.Failure = error.Message;
            return;
        }
        finally { codebase.IsStarting = false; }
        UpdateSettings(s => s.Interview.Language = setup.Language);
        var run = new AssessmentRun(setup.Language, clock) { Part2 = part2 };
        ReplaceSetup(null);
        var practice = new PracticeModel(dossier, setup.Language, isRandom: true, Settings, Runner, Store, assessment: run);
        WireAssessmentRun(run);
        Log.Notice($"Online assessment started: part 1 on {dossier.Id} ({setup.Language.DisplayName}), part 2 on {question.Id}");
        ShowPractice(practice);
        run.Begin();
    }

    /// What the run's clock and buttons do through the app: part 1 handed in, part 2 ended.
    private void WireAssessmentRun(AssessmentRun run)
    {
        var weakApp = new WeakReference<AppModel>(this);
        var weakRun = new WeakReference<AssessmentRun>(run);
        run.HandInPart1 = async () =>
        {
            if (!weakApp.TryGetTarget(out var app) || !weakRun.TryGetTarget(out var current) || app.Practice is not { } practice
                || !ReferenceEquals(practice.Assessment, current)) return false;
            await practice.HandInAssessmentPart();
            // A failed save leaves the attempt unfinished, with its reason on screen: the room stays.
            if (!practice.IsFinished) return false;
            _ = app.ReloadHistory();
            return true;
        };
        run.EndPart2 = async () =>
        {
            if (!weakApp.TryGetTarget(out var app) || !weakRun.TryGetTarget(out var current) || app.Practice is not { } practice
                || !ReferenceEquals(practice.Assessment, current)) return false;
            await practice.Finish();
            if (!ReferenceEquals(app.Practice, practice)) return true;
            // A failed save keeps the room open with its reason, so the work isn't lost.
            if (practice.SavedSessionID is null && !practice.IsFinished) return false;
            app.LeavePractice();
            return true;
        };
    }

    /// The between card's Start part 2: the app task's room in the Assessment format, its clock starting now.
    public void StartAssessmentPart2()
    {
        if (Practice is not { } old || old.Assessment is not { } run || run.Stage != AssessmentRun.StageType.Between || run.Part2 is not { } prepared) return;
        CodebaseSession session;
        try
        {
            // Its own time starts now: the session made at Start would count the gap.
            session = prepared.Fresh(prepared.Language, new SystemClock());
        }
        catch (Exception error)
        {
            AppProblem = $"Part 2 couldn't be opened: {error.Message}";
            return;
        }
        run.Part2 = null;
        old.Close();
        ClearPractice();
        var next = new PracticeModel(session.Question.Dossier, session.Language, isRandom: true, Settings, Runner, Store,
            testsMissing: session.Question.TestsMissing, codebase: session, assessment: run);
        WireCodebaseRoom(next);
        Log.Notice($"Online assessment: part 2 started on {session.Question.Id} ({session.Language.DisplayName})");
        run.StartPart2();
        ShowPractice(next);
    }

    /// The room's Finish in a run: part 1's asks first (Submit part 1), part 2's is End assessment.
    public async Task FinishAssessmentPart(PracticeModel practice)
    {
        if (practice.Assessment is not { } run) return;
        switch (run.Stage)
        {
            case AssessmentRun.StageType.Part1: run.IsConfirmingHandIn = true; break;
            case AssessmentRun.StageType.Part2: await run.EndAssessment(); break;
        }
    }
}
