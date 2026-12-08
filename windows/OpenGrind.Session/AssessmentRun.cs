using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// `config.json`'s `run`: the online assessment an attempt was part of. Both parts carry the same `Id`; `Part` is 1 for the coding
/// question and 2 for the app task; `Minutes` is the time that part had.
public sealed record AssessmentRunMark
{
    [JsonRequired, JsonConverter(typeof(SwiftUUID))] public Guid Id { get; set; }
    [JsonRequired] public int Part { get; set; }
    [JsonRequired] public double Minutes { get; set; }

    public AssessmentRunMark(Guid id, int part, double minutes)
    {
        Id = id; Part = part; Minutes = minutes;
    }

    [JsonConstructor] internal AssessmentRunMark() { }
}

/// Which two questions an online assessment draws: a Medium coding question with Practice and tests in the chosen language, then a
/// Medium app task in the chosen framework. Each part leans as a random interview does (`RandomPick`), and skips what was done
/// lately: a question tried in the last 30 days, in any kind of session, and one used in an earlier online assessment. When that
/// leaves nothing, the 30-day rule goes first, then the earlier runs, so history never empties a pool; only the filters can.
public static class AssessmentRunPick
{
    /// Part 1's time, and part 2's.
    public const double CodingMinutes = 45.0;
    public const double AppMinutes = 60.0;
    /// How far back an attempt keeps a question out.
    public const int RecentDays = 30;
    /// The only difficulty drawn for now.
    public const OpenGrind.Core.Difficulty Difficulty = OpenGrind.Core.Difficulty.Medium;

    /// A question a part could draw.
    public sealed record Candidate(string Id, OpenGrind.Core.Difficulty Difficulty, QuestionStatus Status, bool Fits = true)
    {
        /// It has what the run needs: Practice and tests in the chosen language (part 1), the chosen framework (part 2).
        public bool Fits { get; set; } = Fits;
    }

    /// A question History has: when it was attempted, and whether in an online assessment.
    public sealed record Past(string Id, DateTimeOffset StartedAt, bool InRun);

    /// History's sessions as the rules read them.
    public static List<Past> PastOf(List<SessionHistoryEntry> history) =>
        history.Select(e => new Past(e.Problem.Id, e.Date, e.Record.Run is not null)).ToList();

    /// What a part draws from: Medium questions that fit (and are among `ids`, when a list gives them), less the recent and the
    /// earlier runs' questions, with the fallbacks above. Empty only when nothing fits.
    public static List<Candidate> Pool(List<Candidate> candidates, List<Past> past, DateTimeOffset now, HashSet<string>? ids = null)
    {
        var baseline = candidates.Where(c => c.Fits && c.Difficulty == Difficulty && (ids?.Contains(c.Id) ?? true)).ToList();
        var since = now.AddDays(-RecentDays);
        var recent = past.Where(p => p.StartedAt >= since).Select(p => p.Id).ToHashSet();
        var used = past.Where(p => p.InRun).Select(p => p.Id).ToHashSet();
        var fresh = baseline.Where(c => !recent.Contains(c.Id) && !used.Contains(c.Id)).ToList();
        if (fresh.Count > 0) return fresh;
        var notUsed = baseline.Where(c => !used.Contains(c.Id)).ToList();
        return notUsed.Count == 0 ? baseline : notUsed;
    }

    /// `generator` gives the roll, as `RandomPick.Choose` takes it.
    public static string? Choose(List<Candidate> candidates, List<Past> past, DateTimeOffset now, HashSet<string>? ids, Func<int, int> generator)
    {
        var pool = Pool(candidates, past, now, ids);
        return RandomPick.Choose(pool.Select(c => (c.Id, c.Status)).ToList(), SessionKind.Interview, null, generator);
    }

    public static string? Choose(List<Candidate> candidates, List<Past> past, DateTimeOffset now, HashSet<string>? ids = null) =>
        Choose(candidates, past, now, ids, total => Random.Shared.Next(total));

    // What the run draws from

    /// A coding question part 1 can be: a DSA question answered in code, with Practice.
    public static bool IsCoding(CatalogEntry entry) =>
        entry.Domain == "dsa" && entry.Category == "dsa" && entry.Answer == "code" && !entry.IsBuild && entry.Supports(SessionKind.Practice);

    /// An app task part 2 can be: a Codebase app task with the Assessment format.
    public static bool IsApp(CatalogEntry entry) =>
        entry.IsCodebase && entry.IsPlayable && entry.Topics.FirstOrDefault()?.StartsWith("apps/", StringComparison.Ordinal) == true
        && entry.CodebaseFormats.Contains(CodebaseFormat.Assessment);

    /// Every question a part can be, whatever Explore is filtered to: the catalog's Medium coding questions and app tasks, from every category.
    public static List<CatalogEntry> Entries(CatalogRepository repo)
    {
        var rows = repo.Explore(new CatalogRepository.ExploreQuery { Difficulties = [Difficulty] });
        return [.. rows.Where(r => r.Domain is "dsa" or "codebase").Select(r => repo.Entry(r.Id)).OfType<CatalogEntry>().Where(e => IsCoding(e) || IsApp(e))];
    }

    /// The two parts' picks from `entries`, by the rules above: a coding question, then an app task. `status` is a question's status.
    public static (CatalogEntry Part1, CatalogEntry Part2)? Pick(List<CatalogEntry> entries, List<Past> past, DateTimeOffset now, Func<string, QuestionStatus> status)
    {
        List<Candidate> Candidates(List<CatalogEntry> list) => [.. list.Select(e => new Candidate(e.Id, e.Difficulty, status(e.Id)))];
        var coding = entries.Where(IsCoding).ToList();
        var apps = entries.Where(IsApp).ToList();
        if (Choose(Candidates(coding), past, now) is not { } one || Choose(Candidates(apps), past, now) is not { } two
            || coding.FirstOrDefault(e => e.Id == one) is not { } part1 || apps.FirstOrDefault(e => e.Id == two) is not { } part2) return null;
        return (part1, part2);
    }
}

/// History's rows with an online assessment's two parts as one: each run's parts, part 1 first, where its first part would be; every
/// other session as it is.
public static class AssessmentRunRows
{
    public abstract record Row
    {
        /// A session on its own.
        public sealed record Session(SessionHistoryEntry Entry) : Row;
        /// A run: its id and its two parts, either missing when it was never reached (or was deleted).
        public sealed record Run(Guid RunId, SessionHistoryEntry? Part1, SessionHistoryEntry? Part2) : Row;

        public string Id => this switch
        {
            Session s => s.Entry.Id,
            Run r => "run-" + r.RunId.ToString().ToUpperInvariant(),
            _ => "",
        };

        /// The row's newest date, for its place in the list.
        public DateTimeOffset Date => this switch
        {
            Session s => s.Entry.Date,
            Run r => (r.Part1 ?? r.Part2)?.Date ?? DateTimeOffset.MinValue,
            _ => DateTimeOffset.MinValue,
        };
    }

    /// `entries` in their order, a run's parts gathered at the first of them.
    public static List<Row> Rows(List<SessionHistoryEntry> entries)
    {
        var parts = new Dictionary<Guid, (SessionHistoryEntry? One, SessionHistoryEntry? Two)>();
        foreach (var entry in entries)
        {
            if (entry.Record.Run is not { } run) continue;
            var pair = parts.GetValueOrDefault(run.Id);
            if (run.Part == 1) pair.One = entry; else pair.Two = entry;
            parts[run.Id] = pair;
        }
        var placed = new HashSet<Guid>();
        var rows = new List<Row>();
        foreach (var entry in entries)
        {
            if (entry.Record.Run is not { } run)
            {
                rows.Add(new Row.Session(entry));
                continue;
            }
            if (!placed.Add(run.Id) || !parts.TryGetValue(run.Id, out var pair)) continue;
            rows.Add(new Row.Run(run.Id, pair.One, pair.Two));
        }
        return rows;
    }

    /// One part's line: the question, its tests as its own page reads them, and the time used of the time it had. "Not started" for
    /// a part never reached.
    public static string Line(SessionHistoryEntry? entry)
    {
        if (entry is null) return "Not started";
        var parts = new List<string> { entry.Problem.Title };
        if (entry.Practice is { } practice)
        {
            parts.Add(practice.FinalTally is { } tally ? $"{tally.Passed}/{tally.Total} passed" : "Not run");
            var minutes = entry.Record.Run?.Minutes ?? practice.TargetMinutes;
            parts.Add($"{Math.Max(1, (int)Math.Round(practice.TimeTaken / 60, MidpointRounding.AwayFromZero))} of {(int)minutes} min");
        }
        return string.Join(" · ", parts);
    }
}

/// The room's offers in an online assessment's part 1: none of the help Practice has.
public static class AssessmentRunRoom
{
    public const bool OffersHints = false;
    public const bool OffersSolution = false;
    public const bool OffersAskSam = false;
}
