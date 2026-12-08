using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// A Codebase question's `dossier.yaml` (catalog/schema/codebase-dossier.schema.json), carried in the held-back file: what the
/// interviewer shows first, where it pushes in each phase, the traps it watches for and what it closes on.
public sealed record CodebaseDossier
{
    public sealed record Probe
    {
        /// The question as the interviewer asks it.
        [JsonRequired] public string Ask { get; set; }
        /// What a good answer says: for the second interviewer and the report, never the voice.
        [JsonRequired] public string Listen { get; set; }
        /// A bug's id: the voice gets this only once a run passes that bug's tests.
        public string? After { get; set; }
        /// A work log signal: the voice gets this only once it has shown in this phase.
        public string? When { get; set; }

        public Probe(string ask, string listen, string? after = null, string? when = null)
        {
            Ask = ask; Listen = listen; After = after; When = when;
        }
    }

    public sealed record WatchType
    {
        [JsonRequired] public string Id { get; set; }
        [JsonRequired] public string Phase { get; set; }
        [JsonRequired] public string Trap { get; set; }
        /// The work log signals that show it (`CodebaseSignal`), as the file writes them.
        public List<string>? Signals { get; set; }
        /// Versions in `wrong/` that show it; their tests failing in a run is the trap hit.
        public List<string>? Wrong { get; set; }
        [JsonRequired] public string Probe { get; set; }
        public string? After { get; set; }
        public string? When { get; set; }

        public WatchType(string id, string phase, string trap, string probe, List<string>? signals = null, List<string>? wrong = null,
                         string? after = null, string? when = null)
        {
            Id = id; Phase = phase; Trap = trap; Signals = signals; Wrong = wrong; Probe = probe;
            After = after; When = when;
        }
    }

    [JsonRequired] public int Schema { get; set; }
    [JsonRequired] public string Orientation { get; set; }
    /// Format word -> intro, wrap-up and each phase id -> minutes of a 60-minute round.
    [JsonRequired] public Dictionary<string, Dictionary<string, double>> Minutes { get; set; }
    /// Phase id -> its probes.
    [JsonRequired] public Dictionary<string, List<Probe>> Probes { get; set; }
    [JsonRequired] public List<WatchType> Watch { get; set; }
    [JsonRequired] public string WrapUp { get; set; }
    /// Held back beyond the bugs' own words.
    public List<string>? NeverReveal { get; set; }

    public CodebaseDossier(
        string orientation, Dictionary<string, Dictionary<string, double>> minutes, Dictionary<string, List<Probe>> probes,
        List<WatchType> watch, string wrapUp, List<string>? neverReveal = null, int schema = 1)
    {
        Schema = schema; Orientation = orientation; Minutes = minutes; Probes = probes; Watch = watch;
        WrapUp = wrapUp; NeverReveal = neverReveal;
    }
}

/// What the work log shows that a watch item can name (catalog/schema/codebase-dossier.schema.json). Code finds each one; no
/// model decides it.
[JsonConverter(typeof(RawEnum<CodebaseSignal>))]
public enum CodebaseSignal
{
    /// A paste of the assistant's code of `CodebaseMeasures.BigPasteLines` lines or more.
    [JsonStringEnumMemberName("big-paste")] BigPaste,
    /// A paste of the assistant's code with no run before the next prompt or paste.
    [JsonStringEnumMemberName("paste-not-run")] PasteNotRun,
    /// A prompt before any file was opened.
    [JsonStringEnumMemberName("no-reading")] NoReading,
    /// Three runs in a row that each failed.
    [JsonStringEnumMemberName("failing-runs")] FailingRuns,
    /// A paste of the assistant's code still in the project exactly as pasted.
    [JsonStringEnumMemberName("pasted-unchanged")] PastedUnchanged,
}

public sealed partial record CodebaseHeldBack
{
    /// The dossier as its schema has it; null for a question without one, or one this app can't read.
    [JsonIgnore]
    public CodebaseDossier? InterviewDossier
    {
        get
        {
            if (Dossier is not { } dossier) return null;
            try { return JsonSerializer.Deserialize(dossier.CompactText, CoreJson.Default.CodebaseDossier); }
            catch (JsonException) { return null; }
        }
    }
}

/// A Codebase Interview's dossier part: the format, the phases it runs, the dossier and what the room holds back.
/// Null on every other dossier. The bugs, the keys, the reference and the chapter reach the second interviewer and the report alone.
public sealed record CodebaseRoundNotes
{
    [JsonRequired] public CodebaseFormat Format { get; set; }
    /// The phases this format runs, in order.
    [JsonRequired] public List<CodebasePhase> Phases { get; set; }
    /// The explain questions of those phases.
    [JsonRequired] public List<CodebaseExplainQuestion> Explain { get; set; }
    [JsonRequired] public CodebaseDossier Dossier { get; set; }
    [JsonRequired] public List<CodebaseHeldBack.Bug> Bugs { get; set; }
    [JsonRequired] public List<CodebaseHeldBack.ExplainKey> ExplainKeys { get; set; }
    /// The reference in the interview language, as one project text: the report's.
    [JsonRequired] public string Reference { get; set; }
    /// The chapter of this format as plain text: the second interviewer's and the report's.
    [JsonRequired] public string Chapter { get; set; }
    /// The wrong versions' tests, by version id, from the question's tests: which tests failing show a watch item.
    [JsonRequired] public Dictionary<string, List<string>> WrongTests { get; set; }
    /// The project they start from, in the interview language, as one text: the editor's starter.
    [JsonRequired] public string Start { get; set; } = "";

    public CodebaseRoundNotes(
        CodebaseFormat format, List<CodebasePhase> phases, List<CodebaseExplainQuestion> explain, CodebaseDossier dossier,
        List<CodebaseHeldBack.Bug> bugs, List<CodebaseHeldBack.ExplainKey> explainKeys, string reference, string chapter,
        Dictionary<string, List<string>>? wrongTests = null)
    {
        Format = format; Phases = phases; Explain = explain; Dossier = dossier; Bugs = bugs;
        ExplainKeys = explainKeys; Reference = reference; Chapter = chapter; WrongTests = wrongTests ?? [];
    }

    [JsonIgnore] public bool WithAI => Format.WithAI;

    /// The formats an interviewer runs. Assessment is a round alone by design.
    public static readonly List<CodebaseFormat> InterviewFormats = [CodebaseFormat.InheritedProject, CodebaseFormat.CodeReading, CodebaseFormat.OnYourOwn];

    private static readonly Regex breaks = new(@"<br\s*/?>|</p>|</li>|</h[1-6]>|</pre>|</tr>", RegexOptions.CultureInvariant);
    private static readonly Regex tags = new("<[^>]+>", RegexOptions.CultureInvariant);
    private static readonly Regex blankRuns = new("\n{3,}", RegexOptions.CultureInvariant);

    /// An HTML part as plain text for a prompt: tags dropped, the common entities read, blank runs closed up.
    public static string PlainText(string html)
    {
        var text = breaks.Replace(html, "\n");
        text = tags.Replace(text, "");
        foreach (var (entity, ch) in new[] { ("&lt;", "<"), ("&gt;", ">"), ("&quot;", "\""), ("&#39;", "'"), ("&nbsp;", " "), ("&amp;", "&") })
            text = text.Replace(entity, ch, StringComparison.Ordinal);
        return blankRuns.Replace(text, "\n\n").Trim();
    }

    /// Every word the voice holds back: each bug's words and the dossier's own.
    [JsonIgnore] public List<string> HeldBackWords => [.. Bugs.SelectMany(b => b.NeverReveal), .. Dossier.NeverReveal ?? []];

    /// A bug counts as found once a run passes every one of its tests that the run judged.
    public List<CodebaseHeldBack.Bug> FoundBugs(RunResult @in, HashSet<string> already)
    {
        var passed = @in.Cases.Where(c => c.Passed).Select(c => c.TestID).ToHashSet();
        var judged = @in.Cases.Select(c => c.TestID).ToHashSet();
        return Bugs.Where(bug =>
        {
            if (already.Contains(bug.Id)) return false;
            var mine = bug.Tests.Where(judged.Contains).ToList();
            return mine.Count > 0 && mine.All(passed.Contains);
        }).ToList();
    }

    /// The minutes of a 60-minute round in this format: intro, wrap-up and each phase.
    [JsonIgnore] public Dictionary<string, double> Minutes => Dossier.Minutes.GetValueOrDefault(RawEnum.Of(Format)) ?? [];

    /// The engine's seven steps, from the dossier's minutes: the intro shows them around, the work is every phase, the close is
    /// the wrap-up less the last two minutes, which say goodbye.
    [JsonIgnore]
    public TimePlan TimePlan
    {
        get
        {
            var m = Minutes;
            var intro = Math.Max(m.TryGetValue("intro", out var i) ? i : 5, 2);
            var wrap = Math.Max(m.TryGetValue("wrap-up", out var w) ? w : 5, 3);
            var work = Phases.Select(p => m.TryGetValue(p.Id, out var x) ? x : 10).Sum();
            return new TimePlan(intro: 1, clarify: intro - 1, approach: 0, coding: work, testing: 0, followUps: wrap - 2, wrapUp: 2);
        }
    }
}

public static class CodebaseRoundExtensions
{
    extension(ProblemDossier dossier)
    {
        /// Whether this is a Codebase Interview's dossier.
        public bool IsCodebaseRound => dossier.CodebaseRound is not null;
    }
}

public sealed partial record CodebaseQuestion
{
    /// The dossier an Interview in `format` runs on; null when the format has no interviewer, the question offers
    /// it not, or what the room holds back has no dossier. The statement is the brief; the tests stay the question's.
    public ProblemDossier? InterviewDossier(CodebaseFormat format, CodebaseHeldBack heldBack, CodeLanguage language)
    {
        var me = Rendered(language);
        return me.FilledInterviewDossier(format, heldBack.Rendered(language, Names), language);
    }

    private ProblemDossier? FilledInterviewDossier(CodebaseFormat format, CodebaseHeldBack heldBack, CodeLanguage language)
    {
        if (!CodebaseRoundNotes.InterviewFormats.Contains(format) || !Formats.Contains(format) || heldBack.InterviewDossier is not { } notes) return null;
        var runs = PhasesFor(format);
        var ids = runs.Select(p => p.Id).ToHashSet();
        // A bug's inputs are held back as its words are: the model has no other way to know a hidden test.
        var bugs = heldBack.Bugs.Select(bug => bug with
        {
            NeverReveal = bug.NeverReveal.ToHashSet().Union(InputWords(bug)).Order(StringComparer.Ordinal).ToList(),
        }).ToList();
        string reference = heldBack.Reference.Files.TryGetValue(RawEnum.Of(language), out var files) && Start.TryGetValue(language, out var start)
            ? BuildProjectText.Text(new BuildProject(language, files, start.Entry))
            : "";
        var chapter = heldBack.Chapter?.Formats.TryGetValue(RawEnum.Of(format), out var f) == true
            ? string.Join("\n\n", f!.Parts.Select(p => $"{p.Title}\n{CodebaseRoundNotes.PlainText(p.Html)}"))
            : "";
        var wrongTests = new Dictionary<string, List<string>>();
        foreach (var w in heldBack.Wrong ?? []) wrongTests.TryAdd(w.Id, w.Tests(language));
        var round = new CodebaseRoundNotes(
            format: format, phases: runs, explain: Explain.Where(q => ids.Contains(q.Phase)).ToList(), dossier: notes,
            bugs: bugs.Where(b => ids.Contains(b.Phase)).ToList(), explainKeys: heldBack.Explain.Where(k => ids.Contains(k.Phase)).ToList(),
            reference: reference, chapter: chapter, wrongTests: wrongTests)
        {
            Start = Start.TryGetValue(language, out var project) ? BuildProjectText.Text(project) : "",
        };
        return Dossier with
        {
            Statement = Statement,
            NeverReveal = bugs.SelectMany(b => b.NeverReveal).Concat(notes.NeverReveal ?? []).Distinct().Order(StringComparer.Ordinal).ToList(),
            Hints = [],
            InterviewerNotes = "",
            TimePlan = round.TimePlan,
            CodebaseRound = round,
        };
    }

    private static readonly Regex capitals = new("[A-Z]{2,}", RegexOptions.CultureInvariant);

    /// The capital letter runs of two or more (cell names like AZ) in the string inputs of a bug's tests, less what the brief says:
    /// what only a test holds. The simulator's leak check reads the same list.
    public HashSet<string> InputWords(CodebaseHeldBack.Bug of)
    {
        var brief = (Statement + " " + string.Join(" ", Phases.Select(p => p.Title + " " + p.Brief))).ToUpperInvariant();
        var words = new HashSet<string>();
        foreach (var test in Dossier.Tests.Where(t => of.Tests.Contains(t.Id)))
        {
            var text = new JSONValue.Array(test.Args).CompactText;
            foreach (Match m in capitals.Matches(text))
                if (!brief.Contains(m.Value, StringComparison.Ordinal)) words.Add(m.Value);
        }
        return words;
    }
}
