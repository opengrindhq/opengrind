using System.Text.RegularExpressions;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What a Practice room holds for a question converted to a blueprint: the format, the project and how far the attempt has got.
/// `PracticeModel+Build.cs` is what moves it, and talks to the editor.
public sealed partial class BuildRoom : Observable
{
    public BuildFormat Format { get; }
    public BuildBlueprint Blueprint { get; }
    public ProblemDossier Problem { get; }
    /// The project on screen, in the current language. Its active file's text can be up to 300 ms behind the page.
    private BuildFiles files;
    public BuildFiles Files { get => files; set { files = value; Changed(nameof(Files)); } }
    private BuildProgress progress;
    public BuildProgress Progress { get => progress; set { progress = value; Changed(nameof(Progress)); } }
    /// What the current language started from, to tell the candidate's own work from it.
    public BuildFiles Starter { get; set; }
    /// Classic: how many of `Reveals` have been shown.
    private int revealed;
    public int Revealed { get => revealed; set => Set(ref revealed, value); }
    /// The dossier the last run used: its signature and tests are the narrowed ones.
    public ProblemDossier? RunDossier { get; set; }
    /// What the last run opened, if anything.
    public BuildProgress.Change LastChange { get; set; } = new BuildProgress.Change.None();
    /// Whether the last run passed everything it covered, twist or live change included.
    public bool LastRunPassed { get; set; }
    /// Whether a list should step on from this room: the attempt is solved, the last run didn't just open the live change or a twist stage,
    /// which the candidate hasn't seen yet, and it passed. A run that fails on the twist leaves the room open.
    public bool StepsOnWhenSolved => Progress.CountsAsSolved && !Progress.HasMoreToOpen && LastChange is BuildProgress.Change.None && LastRunPassed;
    /// Something the strip says in place of a result.
    private string? notice;
    public string? Notice { get => notice; set => Set(ref notice, value); }
    /// A file operation the path rules refused.
    private string? fileProblem;
    public string? FileProblem { get => fileProblem; set => Set(ref fileProblem, value); }
    /// The solution is open in the problem panel, as a system design room opens it: Brief and Solution tabs, the panel wide.
    private bool solutionOpen;
    public bool SolutionOpen { get => solutionOpen; set => Set(ref solutionOpen, value); }
    /// Of the two tabs, the solution is the one on screen.
    private bool readsSolution;
    public bool ReadsSolution { get => readsSolution; set => Set(ref readsSolution, value); }
    /// The step on screen, from 1, or every step at once.
    private int solutionStep = 1;
    public int SolutionStep { get => solutionStep; set => Set(ref solutionStep, value); }
    private bool showsAllSteps;
    public bool ShowsAllSteps { get => showsAllSteps; set => Set(ref showsAllSteps, value); }
    /// A chapter figure opened over the room.
    private ExpandedFigure? expandedFigure;
    public ExpandedFigure? ExpandedFigure { get => expandedFigure; set { expandedFigure = value; Changed(nameof(ExpandedFigure)); } }

    /// This format's solution chapter; empty when the question has no solution yet.
    public List<BuildChapter.Part> ChapterParts => Blueprint.ChapterParts(Format);

    public bool HasSolution => ChapterParts.Count > 0;

    /// The chapter in the reader's code language among the reference's two (Python when theirs isn't one), read a step at a time as the
    /// question page's Solutions tab reads it.
    public BuildSolution Solution(CodeLanguage language)
    {
        var reference = Reference(language);
        return new BuildSolution(ChapterParts, BuildChapter.CodeLanguage(RawEnum.Of(language)), reference?.Files, reference?.Entry);
    }

    public List<BuildSolution.Step> SolutionSteps(CodeLanguage language) => Solution(language).Steps;

    /// One step as a page, or the whole chapter with the reference code at its foot. Written once per language and step.
    public string SolutionPage(CodeLanguage language, int? step)
    {
        var solution = Solution(language);
        var key = $"{solution.Language}/{(step is { } s ? s.ToString() : "all")}";
        if (pages.TryGetValue(key, out var page)) return page;
        page = solution.Page(step);
        pages[key] = page;
        return page;
    }

    /// The reference project in the language the chapter's code is shown in, and its entry file.
    private (Dictionary<string, string> Files, string Entry)? Reference(CodeLanguage language)
    {
        var shown = BuildChapter.CodeLanguage(RawEnum.Of(language));
        if (!Blueprint.Reference.TryGetValue(shown, out var referenceFiles) || referenceFiles.Count == 0) return null;
        if (RawEnum.Parse<CodeLanguage>(shown) is not { } code) return null;
        return (referenceFiles, BuildProject.EntryFile(code, Problem.Signature));
    }

    private readonly Dictionary<string, string> pages = [];

    public BuildDraftStore? Store { get; }
    public CancellationTokenSource? SaveCancel { get; set; }
    public double? FirstUnsavedAt { get; set; }
    /// The project, the reveals and the stages as the room opened: a resumed draft left as it was is not work of this sitting.
    private readonly (Dictionary<string, string> Files, int Revealed, BuildProgress Progress) opened;

    public BuildRoom(ProblemDossier problem, BuildBlueprint blueprint, BuildFormat format, CodeLanguage language, BuildDraftStore? store, bool testsMissing)
    {
        Format = format;
        Blueprint = blueprint;
        Problem = problem;
        Store = store;
        var entry = BuildProject.EntryFile(language, problem.Signature);
        var draft = store?.Load(problem.Id, format, language, entry);
        progress = new BuildProgress(blueprint, format, testsMissing, draft?.State.Stage, draft?.State.SkippedStages ?? []);
        var starter = StarterFiles(problem, format, language, progress.Scope);
        Starter = starter;
        // A copy: an edit changes the files in place, and the starter is what they are compared with.
        files = draft?.Files ?? starter with { };
        revealed = Math.Min(draft?.State.Revealed ?? 0, MakeReveals(blueprint).Count);
        opened = (new Dictionary<string, string>(files.Project.Files), revealed, progress with { });
    }

    /// Something changed since the room opened: a file, a reveal, a stage skipped or reached.
    public bool IsChangedSinceOpening => Differ(Files.Project.Files, opened.Files) || Revealed != opened.Revealed || !SameProgress(Progress, opened.Progress);

    /// Further on than a fresh start: a stage passed, skipped or reached.
    public bool HasProgress => !SameProgress(Progress, new BuildProgress(Blueprint, Format, Progress.TestsMissing));

    /// `BuildProgress` compared as the Mac's value is: its lists by their items.
    private static bool SameProgress(BuildProgress a, BuildProgress b) =>
        a.Stage == b.Stage && a.Skipped.SequenceEqual(b.Skipped) && a.Passed.SequenceEqual(b.Passed) && a.TestsMissing == b.TestsMissing
        && Equals(a.LatestFullRun, b.LatestFullRun);

    /// Classic: everything an interviewer would only say when asked, in the order it is drawn out.
    public sealed record Reveal(string Id, string Line, string? Answer)
    {
        /// The candidate's question, or the interviewer's twist; `Answer` is null for a twist, which is asked of the candidate.
        public List<string> ListenFor { get; init; } = [];
    }

    /// Requirements a classic round tells without being asked.
    public List<BuildRequirement> Told
    {
        get
        {
            var main = Blueprint.MainStages.Select(s => s.Id).ToHashSet();
            return [.. Blueprint.Requirements.Where(r => main.Contains(r.Stage) && r.Volunteer == true)];
        }
    }

    public List<Reveal> Reveals => MakeReveals(Blueprint);

    private static List<Reveal> MakeReveals(BuildBlueprint blueprint)
    {
        var main = blueprint.MainStages.Select(s => s.Id).ToHashSet();
        var asked = blueprint.Requirements.Where(r => main.Contains(r.Stage) && r.Volunteer != true).Select(r => new Reveal($"r-{r.Id}", r.Ask, r.Answer));
        var twists = blueprint.Twists.Select(t => new Reveal($"t-{t.Id}", t.Say, null) { ListenFor = t.ListenFor });
        return [.. asked, .. twists];
    }

    /// The candidate has code of their own here: any file differs from the starter (whitespace at the ends aside).
    public bool IsProjectEdited => Differ(Files.Project.Files, Starter.Project.Files);

    private static bool Differ(Dictionary<string, string> a, Dictionary<string, string> b)
    {
        if (!a.Keys.ToHashSet().SetEquals(b.Keys)) return true;
        return a.Any(pair => pair.Value.Trim() != (b.GetValueOrDefault(pair.Key) ?? "").Trim());
    }

    // Starters

    /// A project starts as just the entry file. A coding format shows the methods reached so far; classic only a place to sketch, since its
    /// methods are shown when the candidate wants to run something.
    public static BuildFiles StarterFiles(ProblemDossier problem, BuildFormat format, CodeLanguage language, string? scope)
    {
        var entry = BuildProject.EntryFile(language, problem.Signature);
        var code = format == BuildFormat.Classic ? ClassicNote(language) : ProblemCatalog.StarterCode(problem.ForBuildStage(scope), language);
        return new BuildFiles(new BuildProject(language, new Dictionary<string, string> { [entry] = code }, entry));
    }

    public static string ClassicNote(CodeLanguage language)
    {
        var comment = language == CodeLanguage.Python ? "#" : "//";
        return $"{comment} Sketch your classes here. Run adds the class the tests call, if you want to try something.\n\n";
    }

    /// The class the tests call, with every main stage's method, for a classic candidate who asks to run.
    public string ClassicClassCode(CodeLanguage language) => ProblemCatalog.StarterCode(Problem.ForBuildStage(null), language);
}

/// Where an error points: which file, which line.
public sealed partial record BuildErrorLocation(string Path, int Line)
{
    /// "Line 3: …" and "(line 3)" are the entry file; "models/spot.cpp line 3: …" and "(models.py line 3)" name another.
    public static BuildErrorLocation? Find(string text, BuildProject project) =>
        ErrorLines.Links(text).FirstOrDefault() is { } link ? At(link, project) : null;

    /// Where a link in an error goes in the project, or null when the file isn't one of its files.
    public static BuildErrorLocation? At(ErrorLineLink link, BuildProject project)
    {
        var path = link.Path ?? project.Entry;
        return project.Files.ContainsKey(path) ? new BuildErrorLocation(path, link.Line) : null;
    }

    /// The first place a run's errors point at: the compiler's or the runtime's message, then the first test that raised.
    public static BuildErrorLocation? Find(RunResult result, BuildProject project)
    {
        if (result.Message is { } message && Find(message, project) is { } found) return found;
        foreach (var failed in result.Cases.Where(c => c.RanAndFailed))
        {
            if (failed.Error is { } error && Find(error, project) is { } there) return there;
        }
        return null;
    }
}

/// One stage in the results strip.
public sealed record BuildStageRow(string Id, int Number, string Title, List<bool> Ticks)
{
    public int Passed => Ticks.Count(t => t);
}

public sealed partial class BuildRoom
{
    /// The last run by stage: what the strip ticks.
    public List<BuildStageRow> StageRows(RunResult result)
    {
        if (RunDossier is not { } dossier) return [];
        var stageOfTest = new Dictionary<string, string>();
        foreach (var test in dossier.Tests) if (test.Stage is { } stage && !stageOfTest.ContainsKey(test.Id)) stageOfTest[test.Id] = stage;
        var rows = new List<BuildStageRow>();
        for (var index = 0; index < Blueprint.Stages.Count; index++)
        {
            var stage = Blueprint.Stages[index];
            var ticks = result.TestedCases.Where(c => stageOfTest.GetValueOrDefault(c.TestID) == stage.Id).Select(c => c.Passed).ToList();
            if (ticks.Count > 0) rows.Add(new BuildStageRow(stage.Id, index + 1, stage.Title, ticks));
        }
        return rows;
    }

    /// What the last run opened, in words for the strip.
    public string? OpenedLine => LastChange switch
    {
        BuildProgress.Change.Opened opened => Blueprint.Stages.FirstOrDefault(s => s.Id == opened.Next) is { } stage ? $"{stage.Title} is open." : null,
        BuildProgress.Change.LiveChangeOpened => "The live change is open.",
        _ => null,
    };

    /// A passing run with nothing left to open, in words for the strip: the last stage is done too.
    public string? FinishedLine
    {
        get
        {
            if (!Format.TestsJudge || !LastRunPassed || LastChange is not BuildProgress.Change.None || Progress.HasMoreToOpen) return null;
            if (Progress.CountsAsSolved) return "Every stage passed.";
            if (Progress.Skipped.Count > 0) return "The last stage passed, with a stage skipped.";
            return null;
        }
    }

    /// The statement panel's page: the blueprint as this format presents it.
    public StatementContent Statement(CodeLanguage language) => Format switch
    {
        BuildFormat.Classic => new StatementContent(markdown: Blueprint.Scenario.Opener),
        BuildFormat.MachineCoding => BuildBrief.MachineCoding(this, language),
        _ => BuildBrief.Implementation(this, language),
    };

    /// The methods the current stage adds, ready to paste, when it adds any to a project already started.
    public string? NewMethodStubs(CodeLanguage language)
    {
        if (Progress.CurrentStage is not { } stage) return null;
        // The first stage's methods are in the starter already.
        if (stage.Id == Blueprint.Stages.FirstOrDefault()?.Id && Format == BuildFormat.Implementation) return null;
        var names = BuildBrief.Methods(stage.Id, Problem).Select(m => m.Name).ToList();
        if (names.Count == 0) return null;
        return ProblemCatalog.MethodStubs(Problem, names, language);
    }
}

/// The blueprint as Markdown for the statement panel. Nothing beyond the stages reached is written, so nothing can leak.
public static class BuildBrief
{
    public static List<DesignSignature.Method> Methods(string stage, ProblemDossier problem)
    {
        if (problem.Signature is not Signature.Design design || problem.Build is not { } build) return [];
        return [.. design.Value.Methods.Where(m => build.MethodStages.GetValueOrDefault(m.Name) == stage)];
    }

    /// The name as this language calls it: the signature's names are snake_case, and only Python keeps them.
    public static string MethodName(string name, CodeLanguage language)
    {
        if (language == CodeLanguage.Python) return name;
        var parts = name.Split('_', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return name;
        return parts[0] + string.Concat(parts.Skip(1).Select(p => char.ToUpperInvariant(p[0]) + p[1..]));
    }

    private static string Requirements(string stage, BuildBlueprint blueprint) =>
        string.Join("\n", blueprint.Requirements.Where(r => r.Stage == stage).Select(r => $"- {r.Text}"));

    private static string MethodList(string stage, BuildRoom room, CodeLanguage language) =>
        string.Join("\n", Methods(stage, room.Problem).Select(method =>
        {
            var @params = string.Join(", ", method.Params.Select(p => MethodName(p.Name, language)));
            var about = room.Blueprint.MethodNotes.TryGetValue(method.Name, out var note) ? $" {note}" : "";
            return $"- `{MethodName(method.Name, language)}({@params})`{about}";
        }));

    private static string? Section(string title, string body) => body.Length == 0 ? null : $"### {title}\n\n{body}";

    private static List<string> StageBlock(BuildStage stage, BuildRoom room, CodeLanguage language) =>
        new List<string?> { stage.Goal, Section("Requirements", Requirements(stage.Id, room.Blueprint)), Section("Methods", MethodList(stage.Id, room, language)) }
            .OfType<string>().ToList();

    public static StatementContent Implementation(BuildRoom room, CodeLanguage language)
    {
        if (room.Progress.CurrentStage is not { } stage) return new StatementContent(markdown: room.Blueprint.Scenario.Brief);
        var parts = new List<string> { room.Blueprint.Scenario.Brief };
        if (room.Blueprint.Twists.FirstOrDefault(t => t.Stage == stage.Id) is { } twist) parts.Add($"> {twist.Say}");
        parts.Add($"## {stage.Title}");
        parts.AddRange(StageBlock(stage, room, language));
        if (room.NewMethodStubs(language) is { } stubs) parts.Add($"### Add to your class\n\n```\n{stubs}```");
        foreach (var earlier in room.Progress.Reached.SkipLast(1).Reverse())
        {
            parts.Add($"## Earlier: {earlier.Title}");
            parts.AddRange(StageBlock(earlier, room, language));
        }
        var narrowed = room.Problem.ForBuildStage(stage.Id);
        return new StatementContent(markdown: string.Join("\n\n", parts)) { Examples = narrowed.Examples };
    }

    public static StatementContent MachineCoding(BuildRoom room, CodeLanguage language)
    {
        var parts = new List<string> { room.Blueprint.Scenario.Brief };
        if (room.Progress.IsLiveChangeOpen && room.Progress.CurrentStage is { } stage && room.Blueprint.LiveChange is { } twist)
        {
            parts.Add("## Live change");
            parts.Add($"> {twist.Say}");
            parts.AddRange(StageBlock(stage, room, language).Skip(1));
            if (room.NewMethodStubs(language) is { } stubs) parts.Add($"### Add to your class\n\n```\n{stubs}```");
        }
        foreach (var main in room.Blueprint.MainStages)
        {
            parts.Add($"## {main.Title}");
            parts.AddRange(StageBlock(main, room, language));
        }
        var narrowed = room.Problem.ForBuildStage(room.Progress.Scope);
        return new StatementContent(markdown: string.Join("\n\n", parts)) { Examples = narrowed.Examples };
    }
}
