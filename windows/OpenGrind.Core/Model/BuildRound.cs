using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// A Build question's `dossier.yaml`, as the build publishes it: what Interview and Learn need beyond the blueprint
/// and the chapter. `ReferenceDesign` is the chapter as plain text for each format; only the second interviewer and the report read it.
public sealed record BuildDossier
{
    public sealed record Entity
    {
        /// A class of the reference.
        [JsonRequired, JsonPropertyName("class")] public string ClassName { get; set; }
        [JsonRequired] public string Responsibility { get; set; }
        /// A good design may fold it into another class.
        public bool? Optional { get; set; }

        public Entity(string className, string responsibility, bool? optional = null)
        {
            ClassName = className; Responsibility = responsibility; Optional = optional;
        }
    }

    public sealed record Approach
    {
        [JsonRequired] public string Id { get; set; }
        [JsonRequired] public string Name { get; set; }
        [JsonRequired] public string Idea { get; set; }
        [JsonRequired] public string KeyInsight { get; set; }
        public bool? Strong { get; set; }
        public List<string>? CommonMistakes { get; set; }

        public Approach(string id, string name, string idea, string keyInsight, bool? strong = null, List<string>? commonMistakes = null)
        {
            Id = id; Name = name; Idea = idea; KeyInsight = keyInsight; Strong = strong; CommonMistakes = commonMistakes;
        }
    }

    [JsonRequired] public List<Clarification> Clarifications { get; set; }
    [JsonRequired] public List<Entity> Entities { get; set; }
    [JsonRequired] public List<Approach> Approaches { get; set; }
    [JsonRequired] public List<WrongApproach> WrongApproaches { get; set; }
    [JsonRequired] public List<Hint> Hints { get; set; }
    [JsonRequired] public List<BuildQuestion> DeepDives { get; set; }
    [JsonRequired] public List<BuildQuestion> FollowUps { get; set; }
    [JsonRequired] public List<RubricItem> Rubric { get; set; }
    [JsonRequired] public List<string> NeverReveal { get; set; }
    [JsonRequired] public string InterviewerNotes { get; set; }
    public TeachingNotes? Teaching { get; set; }
    /// Words for held-back phrases.
    public List<SafeWord>? SafeWords { get; set; }
    /// Format word -> the chapter of that format as plain text.
    public Dictionary<string, string>? ReferenceDesign { get; set; }

    public BuildDossier(
        List<Clarification> clarifications, List<Entity> entities, List<Approach> approaches, List<WrongApproach> wrongApproaches,
        List<Hint> hints, List<BuildQuestion> deepDives, List<BuildQuestion> followUps, List<RubricItem> rubric, List<string> neverReveal,
        string interviewerNotes, TeachingNotes? teaching = null, Dictionary<string, string>? referenceDesign = null)
    {
        Clarifications = clarifications; Entities = entities; Approaches = approaches; WrongApproaches = wrongApproaches;
        Hints = hints; DeepDives = deepDives; FollowUps = followUps; Rubric = rubric; NeverReveal = neverReveal;
        InterviewerNotes = interviewerNotes; Teaching = teaching; ReferenceDesign = referenceDesign;
    }
}

/// A question to push on, tied to the blueprint: a stage (ask once that stage's code exists) or a twist (ask it as that twist).
public sealed record BuildQuestion
{
    [JsonRequired] public string Question { get; set; }
    [JsonRequired] public string GoodAnswer { get; set; }
    public string? Stage { get; set; }
    public string? Twist { get; set; }
    /// The figures that go up with it, by id or id:group, as their groups' roles allow.
    public List<string>? Figures { get; set; }
    /// A deep dive's second push.
    public string? Push { get; set; }

    public BuildQuestion(string question, string goodAnswer, string? stage = null, string? twist = null, List<string>? figures = null, string? push = null)
    {
        Question = question; GoodAnswer = goodAnswer; Stage = stage; Twist = twist; Figures = figures; Push = push;
    }
}

/// What a Build Interview or Learn session has that Practice doesn't: the round's format, the classes to find,
/// where to push, and the chapter for the second interviewer and the report. Null on every other dossier.
public sealed record BuildRoundNotes
{
    /// How the round runs: classic (talk and sketch; tests don't count) or implementation (stage by stage, tests judge).
    [JsonRequired] public BuildFormat Format { get; set; }
    [JsonRequired] public List<BuildDossier.Entity> Entities { get; set; }
    [JsonRequired] public List<BuildQuestion> DeepDives { get; set; }
    [JsonRequired] public List<BuildQuestion> FollowUps { get; set; }
    /// The chapter of this format as plain text. The voices never see it: a design in their context gets read out.
    [JsonRequired] public string ReferenceDesign { get; set; }

    public BuildRoundNotes(BuildFormat format, List<BuildDossier.Entity>? entities = null, List<BuildQuestion>? deepDives = null,
                           List<BuildQuestion>? followUps = null, string referenceDesign = "")
    {
        Format = format; Entities = entities ?? []; DeepDives = deepDives ?? []; FollowUps = followUps ?? [];
        ReferenceDesign = referenceDesign;
    }

    /// Whether stages open one at a time, each with its own tests.
    [JsonIgnore] public bool Staged => Format != BuildFormat.Classic;

    /// The minutes of a 60-minute round (`BuildFormat.Minutes`).
    public static TimePlan TimePlan(BuildFormat format) => format switch
    {
        BuildFormat.Classic => new TimePlan(intro: 2, clarify: 7, approach: 15, coding: 16, testing: 6, followUps: 12, wrapUp: 2),
        _ => new TimePlan(intro: 2, clarify: 5, approach: 6, coding: 31, testing: 4, followUps: 10, wrapUp: 2),
    };

    /// The formats an interviewer can run. Machine coding is a round alone with the spec, so it stays in Practice.
    public static readonly List<BuildFormat> InterviewFormats = [BuildFormat.Implementation, BuildFormat.Classic];
}

public static class BuildRoundExtensions
{
    extension(ProblemDossier dossier)
    {
        /// A Build dossier ready for Interview or Learn in `format` (Swift's `buildRound(format:)`); null for a question with no
        /// `dossier.yaml`. The blueprint's requirements stay on `Build` and reach the prompts stage by stage.
        public ProblemDossier? ForBuildRound(BuildFormat format)
        {
            if (dossier.Build is not { } build || build.Dossier is not { } notes) return null;
            var chosen = BuildRoundNotes.InterviewFormats.Contains(format) ? format : BuildFormat.Implementation;
            return dossier with
            {
                Clarifications = notes.Clarifications,
                SolutionLadder = notes.Approaches.Select(a => new SolutionStep(
                    id: a.Id, name: a.Name, idea: a.Idea, timeComplexity: "", spaceComplexity: "", optimal: a.Strong == true,
                    keyInsight: a.KeyInsight, commonBugs: a.CommonMistakes ?? [])).ToList(),
                WrongApproaches = notes.WrongApproaches,
                Hints = notes.Hints,
                FollowUps = notes.FollowUps.Select(f => new FollowUp(question: f.Question, goodAnswer: f.GoodAnswer, figures: f.Figures, push: f.Push)).ToList(),
                Rubric = notes.Rubric,
                NeverReveal = notes.NeverReveal,
                InterviewerNotes = notes.InterviewerNotes,
                Teaching = notes.Teaching,
                SafeWords = notes.SafeWords,
                TimePlan = BuildRoundNotes.TimePlan(chosen),
                Vocabulary = dossier.Vocabulary.Concat(notes.Entities.Select(e => e.ClassName)).Distinct().Order(StringComparer.Ordinal).ToList(),
                BuildRound = new BuildRoundNotes(
                    format: chosen, entities: notes.Entities, deepDives: notes.DeepDives, followUps: notes.FollowUps,
                    referenceDesign: notes.ReferenceDesign?.GetValueOrDefault(RawEnum.Of(chosen))
                        ?? notes.ReferenceDesign?.Values.Order(StringComparer.Ordinal).FirstOrDefault() ?? ""),
            };
        }

        /// Whether this is a Build Interview or Learn session's dossier.
        public bool IsBuildRound => dossier.BuildRound is not null;
    }
}

/// A Build project as one text, for everything that reads code as a string. Each file starts with a line `=== path ===`; the
/// entry file comes first, then the rest by path.
public static class BuildProjectText
{
    public static string Text(BuildProject project)
    {
        var order = new[] { project.Entry }.Concat(project.Files.Keys.Where(k => k != project.Entry).Order(StringComparer.Ordinal));
        var sb = new StringBuilder();
        foreach (var path in order)
        {
            if (!project.Files.TryGetValue(path, out var body)) continue;
            sb.Append(Header(path)).Append('\n').Append(body.EndsWith('\n') || body.Length == 0 ? body : body + "\n");
        }
        return sb.ToString();
    }

    internal static string Header(string path) => $"=== {path} ===";

    private static string TrimSpaces(string s) => s.Trim(' ', '\t');

    /// The path a line names, if it is a header.
    internal static string? PathInHeader(string line)
    {
        var t = TrimSpaces(line);
        if (!t.StartsWith("=== ", StringComparison.Ordinal) || !t.EndsWith(" ===", StringComparison.Ordinal) || Characters.Count(t) <= 8) return null;
        var path = TrimSpaces(t[4..^4]);
        return path.Length == 0 || path.Contains(' ') ? null : path;
    }

    private static readonly Regex TrailingNewlines = new("\n+$", RegexOptions.CultureInvariant);

    /// The files a text holds. Text before the first header belongs to the entry file.
    public static Dictionary<string, string> Files(string text, string entry)
    {
        var files = new Dictionary<string, string>();
        var current = entry;
        var lines = new List<string>();
        void Flush()
        {
            var body = string.Join("\n", lines);
            if (!(current == entry && files.ContainsKey(entry) && body.Trim().Length == 0))
                files[current] = files.GetValueOrDefault(current, "") + (body.Length == 0 ? "" : body + "\n");
            lines.Clear();
        }
        foreach (var line in text.Split('\n'))
        {
            if (PathInHeader(line) is { } path)
            {
                Flush();
                current = path;
                files.TryAdd(current, "");
            }
            else
            {
                lines.Add(line);
            }
        }
        Flush();
        files.TryAdd(entry, "");
        return files.ToDictionary(pair => pair.Key, pair => TrailingNewlines.Replace(pair.Value, "\n"));
    }

    public static BuildProject Project(string text, CodeLanguage language, Signature signature)
    {
        var entry = BuildProject.EntryFile(language, signature);
        return new BuildProject(language, Files(text, entry), entry);
    }

    /// Whether a text holds more than one file's worth of headers.
    public static bool IsProject(string text) => text.Split('\n').Any(line => line.Length > 0 && PathInHeader(line) is not null);

    /// The text with each file's lines numbered from 1, the way an editor shows that file.
    public static string Numbered(string text, int maxLines, int maxChars) =>
        string.Join("\n", NumberedLines(text, maxLines, maxChars).Select(l => l.Rendered));

    /// The same listing line by line, each code line with its file and number.
    public static List<ListingLine> NumberedLines(string text, int maxLines, int maxChars)
    {
        var output = new List<ListingLine>();
        var n = 0;
        var used = 0;
        var shown = 0;
        string? file = null;
        foreach (var line in text.Split('\n'))
        {
            ListingLine listed;
            if (PathInHeader(line) is { } header)
            {
                n = 0;
                file = header;
                listed = new ListingLine(marker: line);
            }
            else
            {
                n += 1;
                listed = new ListingLine(number: n, path: file, text: line, rendered: $"{n,3}| " + line);
            }
            var length = Characters.Count(listed.Rendered);
            if (shown >= maxLines || used + length > maxChars)
            {
                output.Add(new ListingLine(marker: "… (the rest is cut here)"));
                break;
            }
            output.Add(listed);
            used += length + 1;
            shown += 1;
        }
        return output;
    }
}
