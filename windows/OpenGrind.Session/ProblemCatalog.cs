// Ported in part: `CatalogEntry`, `ProblemFilter` and ProblemCatalog's starter code. Missing: the rest of ProblemCatalog (it is built
// on ProblemLibrary's folders; the Windows app reads entries from catalog.db through CatalogRepository), CatalogText and
// SeededRandomNumberGenerator.
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Runner;

namespace OpenGrind.Session;

/// What a list is narrowed to. Empty or null fields don't filter.
public sealed record ProblemFilter(HashSet<Difficulty>? Difficulties = null, string Search = "", bool? Practiced = null)
{
    /// Any of these difficulties; empty means all.
    public HashSet<Difficulty> Difficulties { get; init; } = Difficulties ?? [];

    /// Everything.
    public static readonly ProblemFilter All = new();
}

/// One question as the app lists it, from the catalog's index.
public sealed record CatalogEntry
{
    public string Id { get; set; }
    public string Title { get; set; }
    public Difficulty Difficulty { get; set; }
    /// Catalog topic ids (`group/subtopic`), primary first. Hidden by default in the app and never shown in the interview room: a topic
    /// like "dynamic programming" gives the approach away (docs/mac/modules/dossier.md § Limitations).
    public List<string> Topics { get; set; }
    /// One sentence on what is asked.
    public string Summary { get; set; }
    /// Other names, for search.
    public List<string> KnownAs { get; set; }
    /// `reported`, `draft`, `verified`, `reviewed`.
    public string Status { get; set; }
    public List<CatalogQuestion.RelatedType> Related { get; set; }
    /// The rooms this question has. A core question ships no teaching content, so it is practice only; the question page offers just
    /// these, and random picks skip a question for a room it lacks.
    public HashSet<SessionKind> Modes { get; set; }
    /// `dsa`, `sql` or `system-design`: the family of room it opens. A SQL question is answered in SQL, with no language to choose.
    public string Domain { get; set; }
    /// The catalog's category (`dsa`, `build`, `sql`, ...), and how the question is answered (`code`, `query`, `design`, ...).
    public string Category { get; set; }
    public string Answer { get; set; }
    /// The Build formats this question offers, in the order they are offered; empty for every other question.
    public List<BuildFormat> Formats { get; set; }
    /// The Codebase formats this question offers; empty for every other question.
    public List<CodebaseFormat> CodebaseFormats { get; set; }

    public CatalogEntry(
        string id, string title, Difficulty difficulty, List<string> topics, string summary = "", List<string>? knownAs = null,
        string status = "verified", List<CatalogQuestion.RelatedType>? related = null,
        HashSet<SessionKind>? modes = null, string domain = "dsa",
        string category = "dsa", string answer = "code", List<BuildFormat>? formats = null, List<CodebaseFormat>? codebaseFormats = null)
    {
        Id = id; Title = title; Difficulty = difficulty; Topics = topics; Summary = summary;
        KnownAs = knownAs ?? []; Status = status; Related = related ?? [];
        Modes = modes ?? [.. SessionKind.AllCases]; Domain = domain;
        Category = category; Answer = answer; Formats = formats ?? []; CodebaseFormats = codebaseFormats ?? [];
    }

    /// A design question is a discussion: no code, no judge. Only a question answered in code, SQL or a blueprint has tests to run.
    public bool HasCodeJudge => Answer is "code" or "query" or "build" or "fix";

    /// A low-level design question converted to a blueprint.
    public bool IsBuild => Formats.Count > 0;

    public bool IsSQL => Domain == "sql";

    /// A Codebase question: a small project someone else wrote, worked on in phases.
    public bool IsCodebase => Domain == "codebase";

    /// Whether any format it offers has the assistant in the room.
    public bool OffersAI => CodebaseFormats.Any(f => f.WithAI);

    /// The summary shown as the question's Overview, above its description: on the question page and in its rooms. Only a question
    /// answered in code or SQL, and a Codebase task, has one. A behavioural or fundamentals summary is written for whoever asks the
    /// question, and a design question has none yet.
    public string? Overview => Summary.Length > 0 && Domain is "dsa" or "sql" or "codebase" ? Summary : null;

    /// A Reported question has no content yet: it can be read about, not practised.
    public bool IsPlayable => Status != "reported";

    /// Whether the question has this room. Practice always, unless it isn't playable at all.
    public bool Supports(SessionKind kind) => IsPlayable && Modes.Contains(kind);

    /// `modes(from:)` in Swift: the index's `modes` strings as kinds; no list (an older index) is every room, and practice is never
    /// missing.
    public static HashSet<SessionKind> ModesFrom(List<string>? names)
    {
        if (names is null) return [.. SessionKind.AllCases];
        var kinds = names.Select(RawEnum.Parse<SessionKind>).OfType<SessionKind>().ToHashSet();
        kinds.Add(SessionKind.Practice);
        return kinds;
    }

    /// The topic group of the primary topic ("two-pointers"), for grouping and company pages.
    public string? PrimaryGroup => Topics.Count > 0 ? Topics[0].Split('/', StringSplitOptions.RemoveEmptyEntries) is { Length: > 0 } parts ? parts[0] : Topics[0] : null;
}

/// The problems the app ships. Ported in part: the starter code the rooms open with.
public sealed class ProblemCatalog
{
    /// A system design question, a card and a story have nothing to run and no code to start from; a Build round's editor is a project.
    public static string StarterCode(ProblemDossier dossier, CodeLanguage language)
    {
        if (dossier.CodebaseRound is { } round) return round.Start;
        return dossier.IsDesign || dossier.IsTalk ? "" : dossier.IsBuildRound ? BuildRoundStarter(dossier, language)
            : LocalCodeRunner.StarterCode(dossier, language);
    }

    /// What a Build Interview or Learn session's editor opens with, as one project text: the entry file with the methods of the
    /// stages open (`stage` and the ones before it; the first stage when null) in a staged round, or a place to sketch in classic,
    /// where the methods come when they want to run.
    public static string BuildRoundStarter(ProblemDossier dossier, CodeLanguage language, string? stage = null)
    {
        var entry = BuildProject.EntryFile(language, dossier.Signature);
        string code;
        if (dossier.BuildRound?.Staged == false)
        {
            var comment = language == CodeLanguage.Python ? "#" : "//";
            code = $"{comment} Sketch your classes here. The tests call the class below when you run.\n\n"
                + LocalCodeRunner.StarterCode(dossier.ForBuildStage(null), language);
        }
        else
        {
            code = LocalCodeRunner.StarterCode(dossier.ForBuildStage(stage ?? dossier.Build?.Stages.FirstOrDefault()?.Id), language);
        }
        return BuildProjectText.Text(new BuildProject(language, new Dictionary<string, string> { [entry] = code }, entry));
    }

    /// The named methods with empty bodies: what a newly opened Build stage adds to the class.
    public static string MethodStubs(ProblemDossier dossier, List<string> methods, CodeLanguage language) =>
        LocalCodeRunner.MethodStubs(dossier, methods, language);
}
