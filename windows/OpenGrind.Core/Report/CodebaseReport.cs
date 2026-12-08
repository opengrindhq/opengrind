using System.Text.Json.Serialization;
using S = OpenGrind.Core.Schema;

namespace OpenGrind.Core;

/// How a Codebase round is judged: each dimension scored 1 to 4 with the work log lines that show it.
[JsonConverter(typeof(RawEnum<CodebaseDimension>))]
public enum CodebaseDimension { ReadingTheCode, ProblemSolving, DirectingTheAssistant, CheckingItsWork, OwningTheCode, Communication }

public static class CodebaseDimensionExtensions
{
    extension(CodebaseDimension)
    {
        /// The dimensions of a session, in the order every screen shows them: On your own has no assistant to direct or check, and
        /// only an Interview has someone to talk to.
        public static List<CodebaseDimension> Dimensions(bool withAI, bool interview) =>
            RawEnum.AllCases<CodebaseDimension>().Where(d => d switch
            {
                CodebaseDimension.DirectingTheAssistant or CodebaseDimension.CheckingItsWork => withAI,
                CodebaseDimension.Communication => interview,
                _ => true,
            }).ToList();
    }

    extension(CodebaseDimension dimension)
    {
        public string Id => RawEnum.Of(dimension);

        public string Title => dimension switch
        {
            CodebaseDimension.ReadingTheCode => "Reading the code",
            CodebaseDimension.ProblemSolving => "Problem solving",
            CodebaseDimension.DirectingTheAssistant => "Directing the assistant",
            CodebaseDimension.CheckingItsWork => "Checking its work",
            CodebaseDimension.OwningTheCode => "Owning the code",
            CodebaseDimension.Communication => "Communication",
            _ => throw new ArgumentOutOfRangeException(nameof(dimension)),
        };
    }
}

/// What a Codebase report is written for: the Interview's, or the review a With AI practice asks for at Finish.
[JsonConverter(typeof(RawEnum<CodebaseReportKind>))]
public enum CodebaseReportKind { Interview, Review }

/// A phase's outcome, from the judge's tests alone.
public sealed record CodebaseReportPhase
{
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Title { get; set; } = "";
    [JsonRequired] public bool Opened { get; set; }
    /// A run passed every test of it, hidden ones included (Assessment: its Submit did).
    [JsonRequired] public bool Passed { get; set; }
    /// Tests of it in the last run that covered it (Assessment: its Submit).
    public BuildStageTally? Tests { get; set; }
    /// An explain phase: questions answered of those asked.
    public int? Answered { get; set; }
    public int? Asked { get; set; }

    public CodebaseReportPhase(string id, string title, bool opened, bool passed, BuildStageTally? tests = null, int? answered = null, int? asked = null)
    {
        Id = id; Title = title; Opened = opened; Passed = passed; Tests = tests; Answered = answered; Asked = asked;
    }

    [JsonConstructor] internal CodebaseReportPhase() { }
}

/// What code counts in the work log: the numbers the report model reads beside the chat, and the lines each
/// comes from.
public sealed record CodebaseMeasures
{
    public sealed record Paste
    {
        [JsonRequired] public int Line { get; set; }
        [JsonRequired] public string File { get; set; } = "";
        [JsonRequired] public int Lines { get; set; }
        /// The reply it came from; null when it matches nothing the assistant wrote.
        public int? Reply { get; set; }
        /// The first run after it, before the next prompt or paste; null when none came.
        public int? RunAfter { get; set; }
        /// Its code lines still in the project at the end, exactly as pasted, of `CodeLines`.
        public int? Kept { get; set; }
        public int? CodeLines { get; set; }

        public Paste(int line, string file, int lines, int? reply, int? runAfter, int? kept = null, int? codeLines = null)
        {
            Line = line; File = file; Lines = lines; Reply = reply; RunAfter = runAfter; Kept = kept; CodeLines = codeLines;
        }

        [JsonConstructor] internal Paste() { }
    }

    public sealed record Bug
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Phase { get; set; } = "";
        /// The first run that passed every one of its tests; null when none did.
        public int? FixedAt { get; set; }
        /// Whether a prompt or a paste of the assistant's code came between the run before that one and it.
        public bool? WithAssistant { get; set; }
        /// How users describe it, when the brief reported it (shown on the bug's chip); null for a bug nobody reported, and in
        /// reports written before it was kept.
        public string? Reported { get; set; }
        /// Whether its own tests all passed in Finish's run (an assessment: its Submit), which judges the hidden ones too; null
        /// when that run judged none of them (no Finish, the hidden tests missing on this Mac) and in reports from before.
        public bool? AtFinish { get; set; }

        public Bug(string id, string phase, int? fixedAt = null, bool? withAssistant = null, string? reported = null, bool? atFinish = null)
        {
            Id = id; Phase = phase; FixedAt = fixedAt; WithAssistant = withAssistant; Reported = reported; AtFinish = atFinish;
        }

        [JsonConstructor] internal Bug() { }
    }

    public sealed record Trap
    {
        /// The watch item's id.
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Phase { get; set; } = "";
        /// Runs where its tests were the only failures of its phase.
        [JsonRequired] public List<int> Runs { get; set; } = [];
        /// Lines where its work log signals showed, while its phase was the newest open.
        [JsonRequired] public List<int> Signals { get; set; } = [];

        public Trap(string id, string phase, List<int> runs, List<int> signals)
        {
            Id = id; Phase = phase; Runs = runs; Signals = signals;
        }

        [JsonConstructor] internal Trap() { }
    }

    /// Files opened before the first prompt.
    [JsonRequired] public int FilesOpenedFirst { get; set; }
    /// Seconds before the first prompt or edit, whichever came first; null when neither came.
    public double? SecondsBeforeWork { get; set; }
    public int? FirstPrompt { get; set; }
    [JsonRequired] public int Prompts { get; set; }
    [JsonRequired] public int Runs { get; set; }
    [JsonRequired] public int Edits { get; set; }
    [JsonRequired] public List<Paste> Pastes { get; set; } = [];
    [JsonRequired] public List<Bug> Bugs { get; set; } = [];
    [JsonRequired] public List<Trap> Traps { get; set; } = [];
    /// Signal word -> the lines where it showed.
    [JsonRequired] public Dictionary<string, List<int>> Signals { get; set; } = [];

    /// A paste of at least this many lines of the assistant's code is a big one: the interviewer asks for a walkthrough before it
    /// runs, and it counts as the big-paste signal.
    public const int BigPasteLines = 15;

    /// The pastes of the assistant's code.
    [JsonIgnore] public List<Paste> AssistantPastes => Pastes.Where(p => p.Reply is not null).ToList();

    [JsonConstructor] internal CodebaseMeasures() { }

    public CodebaseMeasures(
        CodebaseAttempt attempt, List<CodebasePhase> phases, List<CodebaseHeldBack.Bug> bugs, List<CodebaseDossier.WatchType> watch,
        Dictionary<string, List<string>> wrongTests, Dictionary<string, string> testPhase)
    {
        var log = attempt.Log;
        static bool IsPrompt(CodebaseWorkLogLine l) => l.Action is CodebaseAction.Prompt;
        static bool IsRun(CodebaseWorkLogLine l) => l.Action is CodebaseAction.Run;
        static bool IsEdit(CodebaseWorkLogLine l) => l.Action is CodebaseAction.Edit;

        var firstPromptIndex = log.FindIndex(IsPrompt) is var found and >= 0 ? found : (int?)null;
        FirstPrompt = firstPromptIndex is { } fp ? log[fp].Id : null;
        FilesOpenedFirst = log.Take(firstPromptIndex ?? log.Count).Select(l => l.Action is CodebaseAction.Open open ? open.File : null)
            .OfType<string>().Distinct().Count();
        var firstWork = log.FirstOrDefault(l => IsPrompt(l) || IsEdit(l));
        SecondsBeforeWork = firstWork is null ? null : firstWork.At / 1000.0;
        Prompts = log.Count(IsPrompt);
        Runs = log.Count(IsRun);
        Edits = log.Count(IsEdit);

        // Pastes: a run after each, before the next prompt or paste; their code lines still in the project.
        var finalLines = LineCounts(string.Join("\n", attempt.Project.Files.Values));
        var pastes = new List<Paste>();
        for (var i = 0; i < log.Count; i++)
        {
            var line = log[i];
            if (line.Action is not CodebaseAction.Paste p) continue;
            int? runAfter = null;
            foreach (var later in log.Skip(i + 1))
            {
                if (IsRun(later)) { runAfter = later.Id; break; }
                if (IsPrompt(later)) break;
                if (later.Action is CodebaseAction.Paste) break;
            }
            var paste = new Paste(line.Id, p.File, p.Lines, p.Reply, runAfter);
            if (attempt.Pasted is { } pasted && pasted.TryGetValue(line.Id, out var text))
            {
                var left = new Dictionary<string, int>(finalLines);
                var code = CodeLinesOf(text);
                paste.CodeLines = code.Count;
                paste.Kept = code.Count(l =>
                {
                    if (!left.TryGetValue(l, out var n) || n <= 0) return false;
                    left[l] = n - 1;
                    return true;
                });
            }
            pastes.Add(paste);
        }
        Pastes = pastes;

        // Bugs: the first run that passed all their tests, and whether the assistant came in since the run before it. An attempt
        // saved before runs were kept says nothing about them.
        var marks = attempt.Runs ?? [];
        var judged = attempt.Format.Submits ? attempt.Submission : attempt.Verdict;
        var finishCases = new Dictionary<string, bool>();
        foreach (var c in judged?.Result.Cases ?? []) finishCases.TryAdd(c.TestID, c.Passed);
        var foundBugs = new List<Bug>();
        foreach (var bug in attempt.Runs is null ? [] : bugs)
        {
            var @out = new Bug(bug.Id, bug.Phase) { Reported = bug.Reported };
            var atFinish = bug.Tests.Where(finishCases.ContainsKey).Select(t => finishCases[t]).ToList();
            if (judged is not null && !judged.Status.RanTests && judged.Phases.Any(p => p.Stage == bug.Phase))
            {
                @out.AtFinish = false;
            }
            else if (atFinish.Count > 0)
            {
                @out.AtFinish = atFinish.All(x => x);
            }
            for (var k = 0; k < marks.Count; k++)
            {
                var mark = marks[k];
                var judgedTests = mark.Passed.Concat(mark.Failed).ToHashSet();
                var mine = bug.Tests.Where(judgedTests.Contains).ToList();
                var passedTests = mark.Passed.ToHashSet();
                if (mine.Count == 0 || !mine.All(passedTests.Contains)) continue;
                @out.FixedAt = mark.Line;
                var since = k > 0 ? marks[k - 1].Line : 0;
                @out.WithAssistant = log.Any(l =>
                {
                    if (!(l.Id > since && l.Id < mark.Line)) return false;
                    if (IsPrompt(l)) return true;
                    return l.Action is CodebaseAction.Paste { Reply: not null };
                });
                break;
            }
            foundBugs.Add(@out);
        }
        Bugs = foundBugs;

        // Signals, by code.
        var signals = new Dictionary<string, List<int>>();
        void Add(CodebaseSignal signal, int line)
        {
            var key = RawEnum.Of(signal);
            if (!signals.TryGetValue(key, out var list)) signals[key] = list = [];
            list.Add(line);
        }
        foreach (var paste in pastes.Where(p => p.Reply is not null))
        {
            if (paste.Lines >= BigPasteLines) Add(CodebaseSignal.BigPaste, paste.Line);
            if (paste.RunAfter is null) Add(CodebaseSignal.PasteNotRun, paste.Line);
            if (paste.Kept is { } kept && paste.CodeLines is { } code && code >= 5 && kept == code) Add(CodebaseSignal.PastedUnchanged, paste.Line);
        }
        if (firstPromptIndex is { } first && !log.Take(first).Any(l => l.Action is CodebaseAction.Open)) Add(CodebaseSignal.NoReading, log[first].Id);
        var failing = 0;
        foreach (var line in log)
        {
            if (line.Action is not CodebaseAction.Run run) continue;
            failing = run.Passed < run.Of ? failing + 1 : 0;
            if (failing == 3) Add(CodebaseSignal.FailingRuns, line.Id);
        }
        Signals = signals;

        // Traps: runs where a watch item's tests were its phase's only failures, and its signals while its phase was newest.
        var opened = log.Select(l => l.Action is CodebaseAction.PhaseOpened p ? (Id: l.Id, Phase: p.Phase) : ((int Id, string Phase)?)null)
            .OfType<(int Id, string Phase)>().ToList();
        string? NewestPhase(int id) => opened.LastOrDefault(o => o.Id <= id) is { Phase: not null } hit ? hit.Phase : phases.FirstOrDefault()?.Id;
        Traps = watch.Select(item =>
        {
            var tests = (item.Wrong ?? []).SelectMany(w => wrongTests.GetValueOrDefault(w) ?? []).ToHashSet();
            var runs = tests.Count == 0 ? [] : marks.Where(mark =>
            {
                var failedHere = mark.Failed.Where(t => testPhase.GetValueOrDefault(t) == item.Phase).ToList();
                return failedHere.Count > 0 && failedHere.ToHashSet().IsSubsetOf(tests);
            }).Select(m => m.Line).ToList();
            var shown = (item.Signals ?? []).SelectMany(s => signals.GetValueOrDefault(s) ?? []).Where(l => NewestPhase(l) == item.Phase);
            return new Trap(item.Id, item.Phase, runs, shown.ToHashSet().Order().ToList());
        }).ToList();
    }

    /// Lines with code on them, trimmed: a blank line or a lone bracket matches anything.
    internal static List<string> CodeLinesOf(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(SwiftSubstrings.TrimmingWhitespaces)
            .Where(l => Characters.Of(l).Any(c => Characters.IsLetter(c) || Characters.IsNumber(c))).ToList();

    internal static Dictionary<string, int> LineCounts(string text)
    {
        var counts = new Dictionary<string, int>();
        foreach (var line in CodeLinesOf(text)) counts[line] = counts.GetValueOrDefault(line) + 1;
        return counts;
    }
}

/// A strip of prompts, pastes and runs across the phases: drawn under the report, made from the work log by code.
public sealed record CodebaseStrip
{
    public sealed record Mark
    {
        [JsonConverter(typeof(RawEnum<KindType>))]
        public enum KindType { Prompt, Paste, Run, PassingRun, PhaseOpened }

        [JsonRequired] public int Line { get; set; }
        /// Seconds into the session.
        [JsonRequired] public double At { get; set; }
        [JsonRequired] public KindType Kind { get; set; }

        public Mark(int line, double at, KindType kind) { Line = line; At = at; Kind = kind; }

        [JsonConstructor] internal Mark() { }
    }

    [JsonRequired] public List<Mark> Marks { get; set; } = [];
    /// Seconds at the end.
    [JsonRequired] public double Seconds { get; set; }

    public CodebaseStrip(List<CodebaseWorkLogLine> log, double seconds)
    {
        Marks = log.Select(l =>
        {
            var at = l.At / 1000.0;
            return l.Action switch
            {
                CodebaseAction.Prompt => new Mark(l.Id, at, Mark.KindType.Prompt),
                CodebaseAction.Paste { Reply: not null } => new Mark(l.Id, at, Mark.KindType.Paste),
                CodebaseAction.Run run => new Mark(l.Id, at, run.Passed == run.Of ? Mark.KindType.PassingRun : Mark.KindType.Run),
                CodebaseAction.PhaseOpened => new Mark(l.Id, at, Mark.KindType.PhaseOpened),
                _ => null,
            };
        }).OfType<Mark>().ToList();
        Seconds = Math.Max(seconds, log.Count > 0 ? log[^1].At / 1000.0 : 0);
    }

    [JsonConstructor] internal CodebaseStrip() { }
}

/// The Interview's report, or the With AI practice's review. What finished is the tests' word, set by code; how they
/// worked is the report model's, each dimension citing the work log lines it judged by.
public sealed record CodebaseReport
{
    public sealed record Moment
    {
        /// A work log line id.
        [JsonRequired] public int Line { get; set; }
        [JsonRequired] public string Comment { get; set; } = "";

        public Moment(int line, string comment) { Line = line; Comment = comment; }

        [JsonConstructor] internal Moment() { }
    }

    /// (Swift's `Dimension`; C# can't name a type and its property alike.)
    public sealed record DimensionType
    {
        [JsonRequired] public CodebaseDimension Dimension { get; set; }
        /// 1 to the report's `MaxScore`; null when it wasn't scored (the report left it out, or every moment it cited was dropped).
        public int? Score { get; set; }
        [JsonRequired] public string Summary { get; set; } = "";
        [JsonRequired] public List<Moment> Moments { get; set; } = [];
        [JsonIgnore] public string Id => RawEnum.Of(Dimension);

        public DimensionType(CodebaseDimension dimension, int? score, string summary, List<Moment> moments)
        {
            Dimension = dimension; Score = score; Summary = summary; Moments = moments;
        }

        [JsonConstructor] internal DimensionType() { }
    }

    public sealed record ExplainCheck
    {
        [JsonConverter(typeof(RawEnum<VerdictType>))]
        public enum VerdictType { Right, Partly, Missed, Unanswered }

        /// The explain question's id.
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public VerdictType Verdict { get; set; }
        [JsonRequired] public string Comment { get; set; } = "";

        public ExplainCheck(string id, VerdictType verdict, string comment) { Id = id; Verdict = verdict; Comment = comment; }

        [JsonConstructor] internal ExplainCheck() { }
    }

    [JsonRequired] public CodebaseReportKind Kind { get; set; }
    [JsonRequired] public CodebaseFormat Format { get; set; }
    [JsonRequired] public List<CodebaseReportPhase> Outcome { get; set; } = [];
    [JsonRequired] public CodebaseMeasures Measures { get; set; } = null!;
    [JsonRequired] public CodebaseStrip Strip { get; set; } = null!;
    [JsonRequired] public string Headline { get; set; } = "";
    [JsonRequired] public List<DimensionType> Dimensions { get; set; } = [];
    [JsonRequired] public List<ExplainCheck> Explain { get; set; } = [];
    [JsonRequired] public List<string> NextTime { get; set; } = [];
    /// Cited lines that aren't in the work log, dropped.
    [JsonRequired] public int DroppedMoments { get; set; }
    /// The verdict, as the other rounds' reports give one; null for a review and for reports written before it was kept.
    public Report.HireSignal? Overall { get; set; }
    /// What the scores are out of; null is 4, as every report written before the Interview moved to 5.
    public int? ScoreScale { get; set; }

    /// What the scores are out of: 4, or what the report says.
    [JsonIgnore] public int MaxScore => ScoreScale ?? 4;

    public CodebaseReport(
        CodebaseReportKind kind, CodebaseFormat format, List<CodebaseReportPhase> outcome, CodebaseMeasures measures, CodebaseStrip strip,
        string headline, List<DimensionType> dimensions, List<ExplainCheck> explain, List<string> nextTime, int droppedMoments,
        Report.HireSignal? overall = null, int? scoreScale = null)
    {
        Kind = kind; Format = format; Outcome = outcome; Measures = measures; Strip = strip; Headline = headline;
        Dimensions = dimensions; Explain = explain; NextTime = nextTime; DroppedMoments = droppedMoments;
        Overall = overall; ScoreScale = scoreScale;
    }

    [JsonConstructor] internal CodebaseReport() { }

    /// The dimensions in the order the screen shows them.
    public List<DimensionType> Ordered(bool withAI) =>
        CodebaseDimension.Dimensions(withAI, interview: Kind == CodebaseReportKind.Interview)
            .Select(d => Dimensions.FirstOrDefault(x => x.Dimension == d)).OfType<DimensionType>().ToList();
}

/// The report model's part of a `CodebaseReport`, as its schema has it. (Internal in Swift; public here only so the JSON context can
/// name it.)
public sealed record CodebaseReportReply
{
    /// (Swift's `Dimension`; C# can't name a type and its property alike.)
    public sealed record DimensionType
    {
        [JsonRequired] public string Dimension { get; set; } = "";
        [JsonRequired] public double Score { get; set; }
        [JsonRequired] public string Summary { get; set; } = "";
        public List<Moment>? Moments { get; set; }

        public DimensionType(string dimension, double score, string summary, List<Moment>? moments = null)
        {
            Dimension = dimension; Score = score; Summary = summary; Moments = moments;
        }

        [JsonConstructor] internal DimensionType() { }
    }

    public sealed record Moment
    {
        [JsonRequired] public int Line { get; set; }
        [JsonRequired] public string Comment { get; set; } = "";

        public Moment(int line, string comment) { Line = line; Comment = comment; }

        [JsonConstructor] internal Moment() { }
    }

    /// (Swift's `Explain`; C# can't name a type and its property alike.)
    public sealed record ExplainType
    {
        [JsonRequired] public string Question { get; set; } = "";
        [JsonRequired] public string Verdict { get; set; } = "";
        [JsonRequired] public string Comment { get; set; } = "";

        public ExplainType(string question, string verdict, string comment) { Question = question; Verdict = verdict; Comment = comment; }

        [JsonConstructor] internal ExplainType() { }
    }

    [JsonRequired] public string Headline { get; set; } = "";
    [JsonRequired] public List<DimensionType> Dimensions { get; set; } = [];
    public List<ExplainType>? Explain { get; set; }
    public List<string>? NextTime { get; set; }
    /// An Interview's verdict, a `Report.HireSignal` raw value; a review has none.
    public string? Overall { get; set; }

    public CodebaseReportReply(
        string headline, List<DimensionType> dimensions, List<ExplainType>? explain = null, List<string>? nextTime = null, string? overall = null)
    {
        Headline = headline; Dimensions = dimensions; Explain = explain; NextTime = nextTime; Overall = overall;
    }

    [JsonConstructor] internal CodebaseReportReply() { }
}

/// Thrown when a Codebase Interview is given to the other rounds' report writer.
public sealed class CodebaseReportIsItsOwn() : Exception("A Codebase Interview's report is written by its own writer.")
{
    public override bool Equals(object? obj) => obj is CodebaseReportIsItsOwn;
    public override int GetHashCode() => 0;
}

/// Everything a Codebase report or review is written from: the attempt, and what the room held back (the key).
public sealed record CodebaseReportInput
{
    [JsonRequired] public CodebaseReportKind Kind { get; set; }
    [JsonRequired] public string QuestionID { get; set; } = "";
    [JsonRequired] public string Title { get; set; } = "";
    [JsonRequired] public string Statement { get; set; } = "";
    [JsonRequired] public CodebaseFormat Format { get; set; }
    [JsonRequired] public CodeLanguage Language { get; set; }
    /// The phases the format runs.
    [JsonRequired] public List<CodebasePhase> Phases { get; set; } = [];
    [JsonRequired] public List<CodebaseExplainQuestion> Explain { get; set; } = [];
    [JsonRequired] public CodebaseHeldBack HeldBack { get; set; } = null!;
    public CodebaseDossier? Dossier { get; set; }
    [JsonRequired] public CodebaseAttempt Attempt { get; set; } = null!;
    /// Test id -> its phase.
    [JsonRequired] public Dictionary<string, string> TestPhase { get; set; } = [];

    [JsonConstructor] internal CodebaseReportInput() { }

    /// (Swift's `init(kind:question:format:heldBack:attempt:)`.)
    public CodebaseReportInput(CodebaseReportKind kind, CodebaseQuestion question, CodebaseFormat format, CodebaseHeldBack heldBack, CodebaseAttempt attempt)
    {
        // The review reads the names of the language the attempt ran in.
        var rendered = question.Rendered(attempt.Language);
        var held = heldBack.Rendered(attempt.Language, question.Names);
        Kind = kind;
        QuestionID = rendered.Id;
        Title = rendered.Title;
        Statement = rendered.Statement;
        Format = format;
        Language = attempt.Language;
        Phases = rendered.PhasesFor(format);
        var ids = Phases.Select(p => p.Id).ToHashSet();
        Explain = rendered.Explain.Where(q => ids.Contains(q.Phase)).ToList();
        HeldBack = held;
        Dossier = held.InterviewDossier;
        Attempt = attempt;
        TestPhase = [];
        foreach (var t in rendered.Dossier.Tests)
        {
            if (t.Stage is { } stage) TestPhase.TryAdd(t.Id, stage);
        }
    }

    [JsonIgnore] public bool WithAI => Format.WithAI;
    [JsonIgnore] public List<CodebaseDimension> Dimensions => CodebaseDimension.Dimensions(WithAI, interview: Kind == CodebaseReportKind.Interview);

    [JsonIgnore] internal List<CodebaseHeldBack.Bug> Bugs => HeldBack.Bugs.Where(b => Phases.Any(p => p.Id == b.Phase)).ToList();

    [JsonIgnore]
    internal Dictionary<string, List<string>> WrongTests
    {
        get
        {
            var tests = new Dictionary<string, List<string>>();
            foreach (var w in HeldBack.Wrong ?? []) tests.TryAdd(w.Id, w.Tests(Language));
            return tests;
        }
    }

    [JsonIgnore]
    public CodebaseMeasures Measures =>
        new(Attempt, Phases, Bugs, Dossier?.Watch ?? [], WrongTests, TestPhase);

    /// Per phase, from the judge's tests alone: the last run that covered it, or for an assessment its Submit.
    [JsonIgnore]
    public List<CodebaseReportPhase> Outcome
    {
        get
        {
            // Finish's verdict (an assessment: its Submit): the round's own runs judge only what they show.
            var judged = Format.Submits ? Attempt.Submission : Attempt.Verdict;
            return Phases.Select(phase =>
            {
                var o = new CodebaseReportPhase(phase.Id, phase.Title, opened: Attempt.PhasesOpened.Contains(phase.Id), passed: false);
                if (phase.Kind.HasTests)
                {
                    // The final judged run decides: a phase that passed once and broke later shows as it ended.
                    o.Tests = judged?.Phases.FirstOrDefault(p => p.Stage == phase.Id);
                    o.Passed = o.Tests is { } tests && tests.Total > 0 && tests.Passed == tests.Total;
                }
                else
                {
                    var asked = Explain.Where(q => q.Phase == phase.Id).ToList();
                    o.Asked = asked.Count;
                    o.Answered = asked.Count(q => Attempt.Answers.ContainsKey(q.Id));
                    o.Passed = o.Opened && o.Answered == o.Asked;
                }
                return o;
            }).ToList();
        }
    }
}

/// Writes a Codebase report or review in one call on the report's model. The prompt holds the rules; the question,
/// its key and the attempt arrive as data in the message.
public sealed record CodebaseReportWriter
{
    public string Model { get; set; }
    public int MaxTokens { get; set; }
    public Effort Effort { get; set; }
    public ThinkingMode Thinking { get; set; }

    /// `maxTokens` leaves room for the thinking a report model can't turn off: 32,000, and the API guide's 64,000 at xhigh and max.
    public CodebaseReportWriter(string model, int? maxTokens = null, Effort effort = Effort.Medium, ThinkingMode thinking = ThinkingMode.Adaptive)
    {
        Model = model; Effort = effort; Thinking = thinking;
        MaxTokens = maxTokens ?? (effort is Effort.Xhigh or Effort.Max ? 64_000 : 32_000);
    }

    /// What an Interview's scores are out of; a review stays on 4.
    public static int MaxScore(CodebaseReportKind kind) => kind == CodebaseReportKind.Interview ? 5 : 4;

    /// The reply's schema: the dimensions this session is judged on, the explain checks when it has explain questions, and an
    /// Interview's verdict.
    public static JSONValue Schema(CodebaseReportInput input)
    {
        var moment = S.Object([
            ("line", S.Integer("A work log line id, as the log prints it.")),
            ("comment", S.String("What that line shows for this dimension, in a sentence.")),
        ]);
        var headline = S.String("One or two sentences: what they finished and how they worked.");
        var dimensions = S.Array(S.Object([
            ("dimension", S.Enumeration(input.Dimensions.Select(RawEnum.Of))),
            ("score", S.Integer($"1 to {MaxScore(input.Kind)}, as the prompt defines the scale.")),
            ("summary", S.String("Two or three sentences.")),
            ("moments", S.Array(moment, "Two to four lines that show it.")),
        ]), "One entry per dimension, in the order given.");
        var explain = S.Array(S.Object([
            ("question", S.Enumeration(input.Explain.Count == 0 ? ["none"] : input.Explain.Select(q => q.Id))),
            ("verdict", S.Enumeration(RawEnum.AllCases<CodebaseReport.ExplainCheck.VerdictType>().Select(RawEnum.Of))),
            ("comment", S.String("What the answer got and missed against the key, in a sentence or two.")),
        ]), "One per explain question; empty when there are none.");
        var nextTime = S.Array(S.String(), "Two or three things to do differently next time, most important first.");
        if (input.Kind != CodebaseReportKind.Interview)
        {
            return S.Object([("headline", headline), ("dimensions", dimensions), ("explain", explain), ("nextTime", nextTime)]);
        }
        return S.Object([
            ("headline", headline), ("dimensions", dimensions), ("explain", explain), ("nextTime", nextTime),
            ("overall", S.Enumeration(RawEnum.AllCases<OpenGrind.Core.Report.HireSignal>().Select(RawEnum.Of))),
        ]);
    }

    public ChatRequest Request(CodebaseReportInput input)
    {
        var name = input.Kind == CodebaseReportKind.Interview ? "codebase-report" : "codebase-review";
        var dimensions = string.Join("\n", input.Dimensions.Select(d => $"- {d.Title} ({RawEnum.Of(d)})"));
        var system = PromptLibrary.Render(PromptLibrary.Template(name), name, new Dictionary<string, string>
        {
            ["DIMENSIONS"] = dimensions,
            ["ASSISTANT"] = PromptLibrary.Part(input.WithAI ? "codebase-report-with-ai" : "codebase-report-on-your-own"),
        });
        return new ChatRequest(
            model: Model, system: [new SystemBlock(system, cache: false)], messages: [ChatMessage.User(Render(input))],
            maxTokens: MaxTokens, purpose: ChatRequest.PurposeType.Report, thinking: Thinking, effort: Effort, jsonSchema: Schema(input));
    }

    /// The reply read into the report, with code's own parts: outcome, measures and strip. A cited line that isn't in the work log is
    /// dropped; a dimension not judged in this session is left out.
    public CodebaseReport Read(ChatCompletion completion, CodebaseReportInput input)
    {
        var reply = StructuredReply.Decode(CoreJson.Default.CodebaseReportReply, completion);
        return Report(reply, input);
    }

    internal static CodebaseReport Report(CodebaseReportReply reply, CodebaseReportInput input)
    {
        var ids = input.Attempt.Log.Select(l => l.Id).ToHashSet();
        var allowed = input.Dimensions;
        var dropped = 0;
        var dimensions = new List<CodebaseReport.DimensionType>();
        foreach (var d in reply.Dimensions)
        {
            if (RawEnum.Parse<CodebaseDimension>(d.Dimension) is not { } dimension || !allowed.Contains(dimension)
                || dimensions.Any(x => x.Dimension == dimension)) continue;
            var cited = d.Moments ?? [];
            var moments = cited.Where(m =>
            {
                var ok = ids.Contains(m.Line);
                if (!ok) dropped += 1;
                return ok;
            }).Select(m => new CodebaseReport.Moment(m.Line, m.Comment)).ToList();
            // A score whose every moment named nothing in the log has nothing behind it.
            int? score = cited.Count > 0 && moments.Count == 0
                ? null
                : (int)Math.Min(Math.Max(double.IsFinite(d.Score) ? Math.Round(d.Score, MidpointRounding.AwayFromZero) : 1, 1), MaxScore(input.Kind));
            dimensions.Add(new CodebaseReport.DimensionType(dimension, score, d.Summary, moments));
        }
        foreach (var dimension in allowed.Where(a => !dimensions.Any(x => x.Dimension == a)))
        {
            dimensions.Add(new CodebaseReport.DimensionType(dimension, null, "Not scored: the report left this out.", []));
        }
        var outcome = input.Outcome;
        var questions = input.Explain.Select(q => q.Id).ToHashSet();
        var explain = new List<CodebaseReport.ExplainCheck>();
        foreach (var e in reply.Explain ?? [])
        {
            if (!questions.Contains(e.Question)) continue;
            var verdict = RawEnum.Parse<CodebaseReport.ExplainCheck.VerdictType>(e.Verdict)
                ?? (input.Attempt.Answers.ContainsKey(e.Question) ? CodebaseReport.ExplainCheck.VerdictType.Partly : CodebaseReport.ExplainCheck.VerdictType.Unanswered);
            explain.Add(new CodebaseReport.ExplainCheck(e.Question, verdict, e.Comment));
        }
        var interview = input.Kind == CodebaseReportKind.Interview;
        return new CodebaseReport(
            input.Kind, input.Format, outcome, input.Measures, new CodebaseStrip(input.Attempt.Log, input.Attempt.Seconds),
            CheckedHeadline(reply.Headline, outcome), dimensions, explain, reply.NextTime ?? [], dropped,
            overall: interview ? Overall(reply.Overall, dimensions) : null, scoreScale: interview ? 5 : null);
    }

    /// The model's verdict; when it gave none, or one that isn't a verdict, the median of what its scores say (`Report.OverallOf`).
    internal static OpenGrind.Core.Report.HireSignal? Overall(string? said, List<CodebaseReport.DimensionType> dimensions)
    {
        if (said is not null && RawEnum.Parse<OpenGrind.Core.Report.HireSignal>(said) is { } signal) return signal;
        return OpenGrind.Core.Report.OverallOf(dimensions.Where(d => d.Score is not null).Select(d => Signal(d.Score!.Value)).ToList());
    }

    /// Where a score out of 5 sits among the verdicts.
    internal static OpenGrind.Core.Report.HireSignal Signal(int score) => score switch
    {
        <= 1 => OpenGrind.Core.Report.HireSignal.NoHire,
        2 => OpenGrind.Core.Report.HireSignal.LeanNoHire,
        3 => OpenGrind.Core.Report.HireSignal.LeanHire,
        4 => OpenGrind.Core.Report.HireSignal.Hire,
        _ => OpenGrind.Core.Report.HireSignal.StrongHire,
    };

    /// The model's headline, unless it says more phases passed, or fewer, than the tests did: then code's own line.
    internal static string CheckedHeadline(string headline, List<CodebaseReportPhase> outcome)
    {
        var tested = outcome.Where(o => o.Tests is not null || o.Asked is null).ToList();
        var passed = tested.Count(o => o.Passed);
        var t = headline.ToLowerInvariant();
        var claimsAll = new[] { "all three phases", "all phases", "every phase", "all the phases", "both phases", "finished everything", "every test passing", "all tests pass" }
            .Any(c => t.Contains(c, StringComparison.Ordinal));
        var claimsNone = new[] { "no phase passed", "nothing passed", "no phases passed" }.Any(c => t.Contains(c, StringComparison.Ordinal));
        if (!((claimsAll && passed < tested.Count) || (claimsNone && passed > 0))) return headline;
        // `headline.split(separator: ".", maxSplits: 1).dropFirst().first`: what follows the first full stop.
        var parts = headline.Split('.', 2, StringSplitOptions.RemoveEmptyEntries);
        var rest = parts.Length > 1 ? SwiftSubstrings.TrimmingWhitespaces(parts[1]) : "";
        return $"The tests passed {passed} of {tested.Count} phases. " + rest;
    }

    public async Task<(CodebaseReport Report, ChatCompletion Completion)> Generate(CodebaseReportInput input, IChatModel chatModel)
    {
        var completion = await chatModel.Complete(Request(input));
        return (Read(completion, input), completion);
    }

    // MARK: - The session as data

    /// The most lines of one reply the log shows; the rest is cut with a note.
    internal const int ReplyLines = 60;

    /// The question, its key and the attempt as one message, facts first.
    internal static string Render(CodebaseReportInput input)
    {
        var clock = DossierRenderer.Clock;
        var a = input.Attempt;
        var @out = new List<string>
        {
            "# The session",
            $"Question: {input.Title}. Format: {input.Format.Title}{(input.WithAI ? ", with the assistant" : ", with no assistant")}. "
                + $"Language: {input.Language.DisplayName}. Length: {clock(a.Seconds)}. Kind: {(input.Kind == CodebaseReportKind.Interview ? "an interview" : "a practice, alone")}.",
            $"## The brief (what they were shown)\n{input.Statement.Trimmed}",
            "## Phases, and what the tests say (code's verdict; it is final)",
        };
        foreach (var o in input.Outcome)
        {
            var phase = input.Phases.FirstOrDefault(p => p.Id == o.Id);
            var s = $"- [{o.Id}] {o.Title}: " + (o.Opened ? (o.Passed ? "passed" : "opened, not passed") : "never opened");
            if (o.Tests is { } t) s += $"; last {(input.Format.Submits ? "Submit" : "run")} {t.Passed}/{t.Total}";
            if ((input.Format.Submits ? a.Submission : a.Verdict)?.Outcomes?.FirstOrDefault(x => x.Phase == o.Id)?.Failed is { } failed)
            {
                s += $" (failed: {failed.Text})";
            }
            if (o.Asked is { } asked) s += $"; {o.Answered ?? 0} of {asked} questions answered";
            if (phase?.Brief is { } brief && o.Opened) s += $"\n  Brief: {brief}";
            @out.Add(s);
        }
        var m = input.Measures;
        var measures = new List<string> { "## Measures (counted by code from the work log)" };
        measures.Add($"- Before the first prompt: {m.FilesOpenedFirst} files opened"
            + (m.FirstPrompt is { } firstPrompt ? $"; first prompt at line {firstPrompt}" : "; no prompt at all")
            + (m.SecondsBeforeWork is { } before ? $"; first prompt or edit {clock(before)} in" : ""));
        measures.Add($"- Prompts {m.Prompts}, runs {m.Runs}, edit lines {m.Edits}.");
        if (m.Pastes.Count > 0)
        {
            measures.Add("- Pastes:");
            foreach (var p in m.Pastes)
            {
                var s = $"  - line {p.Line}: {p.Lines} lines into {p.File}, " + (p.Reply is { } reply ? $"from reply line {reply}" : "matching nothing the assistant wrote");
                s += p.RunAfter is { } runAfter ? $"; run after it at line {runAfter}" : "; no run before the next prompt or paste";
                if (p.Kept is { } kept && p.CodeLines is { } code) s += $"; {kept} of {code} code lines still in the project as pasted";
                measures.Add(s);
            }
        }
        if (a.Runs is null) measures.Add("- Which bugs were fixed when: not known, this attempt was saved before runs were kept.");
        foreach (var b in m.Bugs)
        {
            var bug = input.Bugs.FirstOrDefault(x => x.Id == b.Id);
            measures.Add($"- Bug {b.Id} ({bug?.What ?? ""}): " + (b.FixedAt is { } fixedAt
                ? $"fixed by the run at line {fixedAt}, " + (b.WithAssistant == true ? "with the assistant since the run before" : "without asking the assistant since the run before")
                : "not fixed"));
        }
        foreach (var t in m.Traps.Where(t => t.Runs.Count > 0 || t.Signals.Count > 0))
        {
            measures.Add($"- Trap {t.Id}: " + string.Join("; ", new[]
            {
                t.Runs.Count == 0 ? null : $"shown by the runs at lines {string.Join(", ", t.Runs)}",
                t.Signals.Count == 0 ? null : $"its signals at lines {string.Join(", ", t.Signals)}",
            }.OfType<string>()));
        }
        if (m.Signals.Count > 0)
        {
            measures.Add("- Signals: " + string.Join("; ", m.Signals.Keys.Order(StringComparer.Ordinal).Select(k => $"{k} at {string.Join(", ", m.Signals[k])}")));
        }
        @out.Add(string.Join("\n", measures));

        // The work log, with the chat's words where a line is a prompt or a reply.
        var prompts = new Dictionary<int, CodebaseChatTurn>();
        foreach (var turn in a.Chat) prompts.TryAdd(turn.Id, turn);
        var replies = new Dictionary<int, CodebaseChatTurn>();
        foreach (var turn in a.Chat)
        {
            if (turn.ReplyLine is { } line) replies.TryAdd(line, turn);
        }
        var log = new List<string> { "## The work log (cite these line ids)" };
        foreach (var l in a.Log)
        {
            var head = $"{l.Id} [{clock(l.At / 1000.0)}]";
            switch (l.Action)
            {
                case CodebaseAction.Open open: log.Add($"{head} open {open.File}"); break;
                case CodebaseAction.Say say: log.Add($"{head} {(say.Who == CodebaseAction.Speaker.Candidate ? "candidate says" : "interviewer says")}: {say.Text}"); break;
                case CodebaseAction.Prompt prompt:
                    log.Add($"{head} prompt ({RawEnum.Of(prompt.Model)}, {prompt.Words} words): {(prompts.TryGetValue(l.Id, out var turn) ? turn.Prompt : "")}");
                    break;
                case CodebaseAction.Reply reply:
                    var text = replies.TryGetValue(l.Id, out var replyTurn) ? replyTurn.Reply.Text : "";
                    var shown = text.Split('\n');
                    var cut = shown.Length > ReplyLines ? string.Join("\n", shown.Take(ReplyLines)) + $"\n(… {shown.Length - ReplyLines} more lines)" : text;
                    log.Add($"{head} reply to {reply.Prompt} ({reply.Lines} lines, {reply.CodeLines} of code):\n"
                        + string.Join("\n", cut.Split('\n').Select(x => "    " + x)));
                    break;
                case CodebaseAction.Copy copy: log.Add($"{head} copy block {copy.Block + 1} of reply {copy.Reply} ({copy.Lines} lines)"); break;
                case CodebaseAction.Paste paste:
                    log.Add($"{head} paste {paste.Lines} lines into {paste.File}" + (paste.Reply is { } from ? $", from reply {from}" : ", their own or from elsewhere"));
                    break;
                case CodebaseAction.Edit edit: log.Add($"{head} edit {edit.File}: +{edit.Added} -{edit.Removed}"); break;
                case CodebaseAction.Rename rename: log.Add($"{head} rename {rename.File} to {rename.To}"); break;
                case CodebaseAction.Run run:
                    // The cause of each failure comes with the line, so a wrong answer is never read as a speed problem.
                    log.Add($"{head} run (newest phase {run.Phase}): {run.Passed}/{run.Of} passed" + (l.Failed is { } why ? $"; failed: {why.Text}" : ""));
                    break;
                case CodebaseAction.PhaseOpened opened: log.Add($"{head} phase opened: {opened.Phase}"); break;
                case CodebaseAction.ModelSwitched switched: log.Add($"{head} model switched to {RawEnum.Of(switched.To)}"); break;
                case CodebaseAction.Lookup lookup:
                    log.Add($"{head} for prompt {lookup.Prompt}, {CodebaseLookup.Compact(lookup.Tool, lookup.Target, lookup.Results)}");
                    break;
                case CodebaseAction.Attach attach:
                    log.Add($"{head} for prompt {attach.Prompt}, {CodebaseAttached.Compact(attach.What, attach.Target, attach.Lines)}");
                    break;
            }
        }
        @out.Add(string.Join("\n", log));

        if (input.Explain.Count > 0)
        {
            @out.Add("## Explain questions, their answers and the key");
            foreach (var q in input.Explain)
            {
                var key = input.HeldBack.Key(q.Id) ?? "";
                @out.Add($"- [{q.Id}] {q.Question}\n  Their answer: {(a.Answers.TryGetValue(q.Id, out var answer) ? answer : "(none typed)")}\n  Key: {key}");
            }
        }
        @out.Add("## The project at the end\n" + BuildProjectText.Text(a.Project));

        @out.Add("# The key (they never saw it)");
        @out.Add("## The planted bugs\n" + string.Join("\n", input.Bugs.Select(b =>
            $"- {b.Id} (phase {b.Phase}): {b.What}" + (b.Reported is { } reported ? $" Reported as: {reported}" : "") + $" Tests: {string.Join(", ", b.Tests)}.")));
        if (input.HeldBack.Wrong is { Count: > 0 } wrong)
        {
            @out.Add("## Naive versions the last phase rejects\n" + string.Join("\n", wrong.Select(w => $"- {w.Id}: {w.Idea}")));
        }
        if (input.Dossier is { } d)
        {
            @out.Add("## Traps to look for\n" + string.Join("\n", d.Watch.Where(w => input.Phases.Any(p => p.Id == w.Phase))
                .Select(w => $"- [{w.Id}] ({w.Phase}) {w.Trap}")));
            var probes = input.Phases.SelectMany(p => (d.Probes.GetValueOrDefault(p.Id) ?? []).Select(x => $"- ({p.Id}) {x.Ask}\n  A good answer: {x.Listen}")).ToList();
            if (probes.Count > 0) @out.Add("## The interviewer's probes, with good answers\n" + string.Join("\n", probes));
        }
        if (input.HeldBack.Reference.Files.TryGetValue(RawEnum.Of(input.Language), out var files))
        {
            @out.Add("## The reference after the last phase\n" + BuildProjectText.Text(new BuildProject(input.Language, files, a.Project.Entry)));
        }
        if (input.HeldBack.Chapter?.Formats.GetValueOrDefault(RawEnum.Of(input.Format))?.Parts is { Count: > 0 } parts)
        {
            @out.Add("## How a strong run goes\n" + string.Join("\n\n", parts.Select(p => $"### {p.Title}\n{CodebaseRoundNotes.PlainText(p.Html)}")));
        }
        @out.Add($"Write the {(input.Kind == CodebaseReportKind.Interview ? "report" : "review")}.");
        return string.Join("\n\n", @out);
    }
}
