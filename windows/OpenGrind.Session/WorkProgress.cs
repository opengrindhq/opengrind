// Ported in part: the kinds of work, the sections a company's questions fall in, the tally of a list or a goal and what you have done. Missing:
// `WorkFacts` read from History, which the Windows app has not got yet: it is read from your marks, stories and cards.
namespace OpenGrind.Session;

/// The six kinds of work a list or a goal is counted by, named as Explore names its categories. AI-assisted rounds count as Coding.
/// The cases are in the order every page shows categories.
public enum WorkKind { Coding, SystemDesign, LowLevelDesign, Sql, Behavioural, Fundamentals }

public static class WorkKindWords
{
    /// The stored word, which keeps the older names.
    public static string Id(this WorkKind kind) => kind switch
    {
        WorkKind.Coding => "coding",
        WorkKind.SystemDesign => "systemDesign",
        WorkKind.LowLevelDesign => "lowLevelDesign",
        WorkKind.Sql => "sql",
        WorkKind.Behavioural => "behavioural",
        _ => "fundamentals",
    };

    public static string Title(this WorkKind kind) => HomeFile.Shared.NameOfCategory(kind.Category());

    /// The category it is named after.
    internal static string Category(this WorkKind kind) => kind switch
    {
        WorkKind.Coding => "dsa",
        WorkKind.Sql => "sql",
        WorkKind.SystemDesign => "system-design",
        WorkKind.LowLevelDesign => "build",
        WorkKind.Behavioural => "behavioural",
        _ => "fundamentals",
    };

    public static readonly WorkKind[] All = [WorkKind.Coding, WorkKind.SystemDesign, WorkKind.LowLevelDesign, WorkKind.Sql, WorkKind.Behavioural, WorkKind.Fundamentals];

    /// `build` comes first: its questions are answered as a design, and `domain` would call them system design.
    public static WorkKind Of(string category, string answer)
    {
        if (category == "build") return WorkKind.LowLevelDesign;
        return CatalogRepository.Domain(category, answer) switch
        {
            "sql" => WorkKind.Sql,
            "system-design" => WorkKind.SystemDesign,
            "behavioural" => WorkKind.Behavioural,
            "fundamentals" => WorkKind.Fundamentals,
            _ => WorkKind.Coding,
        };
    }

    /// The kinds with questions, in the categories' order, each with the categories that make it up.
    public static List<WorkKindSection> Sections(List<CatalogRepository.Category> categories, Dictionary<string, int> counts)
    {
        var withQuestions = categories.Where(c => counts.GetValueOrDefault(c.Id) > 0).ToList();
        var sections = new List<WorkKindSection>();
        foreach (var kind in All)
        {
            var own = withQuestions.Where(c => Of(c.Id, c.Answer) == kind).ToList();
            if (own.Count > 0) sections.Add(new WorkKindSection(kind, [.. own.Select(c => c.Id)], own.Sum(c => counts.GetValueOrDefault(c.Id))));
        }
        return sections;
    }
}

/// A kind of work's share of a company's questions: the categories that are that kind, and how many questions they hold.
public sealed record WorkKindSection(WorkKind Kind, List<string> Categories, int Count)
{
    public string Id => Kind.Id();
    public string Name => Kind.Title();
}

/// What you have done. A question is done when it is solved, with help or not, when a story of yours answers it, or when you knew its card.
public sealed record WorkFacts
{
    public Dictionary<string, QuestionStatus> Statuses { get; } = [];
    public Dictionary<string, DateTimeOffset> Done { get; } = [];

    public WorkFacts() { }

    /// `stories` is when a story was put on each question; a question with a story and no time is `DateTimeOffset.MinValue`.
    public WorkFacts(Dictionary<string, LocalProgress.Mark> marks, Dictionary<string, DateTimeOffset> stories, Dictionary<string, CardMarkRecord> cards)
        : this([], marks, stories, cards) { }

    /// With History: a question's status is its sessions' and its mark's (`QuestionStatus.From`). When it was solved is the newest solving session
    /// or the mark that solved it. (The Mac's `LegacyImport.lastSolved` also reads imported marks, which Windows never had.)
    public WorkFacts(List<SessionHistoryEntry> history, Dictionary<string, LocalProgress.Mark> marks, Dictionary<string, DateTimeOffset> stories,
        Dictionary<string, CardMarkRecord> cards)
    {
        var sessions = history.GroupBy(e => e.Problem.Id).ToDictionary(g => g.Key, g => g.ToList());
        foreach (var id in sessions.Keys.Union(marks.Keys))
        {
            var entries = sessions.GetValueOrDefault(id) ?? [];
            var mark = marks.GetValueOrDefault(id);
            var status = QuestionStatus.From(entries, mark);
            Statuses[id] = status;
            if (!status.IsSolved) continue;
            var solvedAt = entries.Where(e => e.IsComplete && !e.IsHelp && QuestionStatus.Of(e).IsSolved).Select(e => e.Date).DefaultIfEmpty(DateTimeOffset.MinValue).Max();
            if (mark is { Status.IsSolved: true } && mark.At > solvedAt) solvedAt = mark.At;
            Note(id, solvedAt);
        }
        foreach (var (id, at) in stories) Note(id, at);
        foreach (var (id, card) in cards) if (card.Mark == CardMark.Knew) Note(id, card.At);
    }

    private void Note(string id, DateTimeOffset at) => Done[id] = Done.TryGetValue(id, out var was) && was > at ? was : at;

    public QuestionStatus Status(string id) => Statuses.GetValueOrDefault(id, QuestionStatus.None);
    public bool IsDone(string id) => Done.ContainsKey(id);
}

/// One kind's count in a list or a goal.
public sealed record KindTally(WorkKind Kind)
{
    public int Done { get; set; }
    public int Total { get; set; }
    public WorkKind Id => Kind;
}

/// How far along a list or a goal is. Every page that shows a count of done questions reads this, so two pages can't disagree.
public sealed class WorkTally
{
    /// The kinds this list has, in the order of `WorkKind`; a kind with no questions is left out.
    public List<KindTally> Kinds { get; set; } = [];
    public int Done => Kinds.Sum(k => k.Done);
    public int Total => Kinds.Sum(k => k.Total);
    public double Fraction => Total == 0 ? 0 : (double)Done / Total;

    public WorkTally() { }

    /// A question listed twice counts once. `kind` gives null for a question not in the catalog, which is left out.
    public static WorkTally Of(IEnumerable<string> ids, Func<string, WorkKind?> kind, WorkFacts facts)
    {
        var counts = new Dictionary<WorkKind, KindTally>();
        var seen = new HashSet<string>();
        foreach (var id in ids)
        {
            if (!seen.Add(id)) continue;
            if (kind(id) is not { } k) continue;
            if (!counts.TryGetValue(k, out var tally)) counts[k] = tally = new KindTally(k);
            tally.Total++;
            if (facts.IsDone(id)) tally.Done++;
        }
        return new WorkTally { Kinds = [.. WorkKindWords.All.Where(counts.ContainsKey).Select(k => counts[k])] };
    }

    public KindTally this[WorkKind kind] => Kinds.FirstOrDefault(k => k.Kind == kind) ?? new KindTally(kind);
}
