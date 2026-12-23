// Ported in part: how a name holds what was typed, the closest names first, the search box's reads (QuickSearch). Missing: the Companies
// page's and the Share form's own searches, and the rest of CatalogRepository+Search.swift.
using System.Globalization;
using System.Text;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

public sealed partial class CatalogRepository
{
    /// What the search box (Ctrl+K) reads on every keystroke: a few of each kind, best first. It goes through the same full-text indexes
    /// as Explore and the company filter.
    public sealed record QuickSearch
    {
        public sealed record Question(ExploreRow Row, List<string> KnownAs);

        public sealed record ListHit(string Id, string Name, int Questions);

        public List<CompanyRow> Companies { get; set; } = [];
        public List<ListHit> Lists { get; set; } = [];
        public List<Question> Questions { get; set; } = [];
    }

    /// How a name holds what was typed, best first. Questions get this order from their index; list names have no index, so it is worked out here.
    public enum NameMatch { Exact, WholeWords, WordStarts }

    /// Null when a typed word isn't in the name, or is only inside a longer word: "two" is not in "Networks".
    public static NameMatch? NameMatchOf(string name, List<string> typed)
    {
        static List<string> Folded(string text) => [.. SearchWords(text).Select(Fold)];
        var inName = Folded(name);
        var words = typed.SelectMany(Folded).ToList();
        if (words.Count == 0 || !words.All(word => inName.Any(n => n.StartsWith(word, StringComparison.Ordinal)))) return null;
        if (words.SequenceEqual(inName)) return NameMatch.Exact;
        return words.All(inName.Contains) ? NameMatch.WholeWords : NameMatch.WordStarts;
    }

    /// Case and accents folded, as Swift's `folding(options: [.caseInsensitive, .diacriticInsensitive])`.
    internal static string Fold(string text)
    {
        var decomposed = text.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var kept = new StringBuilder(decomposed.Length);
        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) kept.Append(Latin1Base.GetValueOrDefault(c, c));
        }
        return kept.ToString().Normalize(NormalizationForm.FormC);
    }

    /// With invariant globalization (every project here sets it) `Normalize` leaves non-ASCII text alone on macOS and Linux, so an accent in
    /// Latin-1 would stay. These letters are given their base here; any other accent still relies on `Normalize`, which works on Windows.
    private static readonly Dictionary<char, char> Latin1Base = "àáâãäåçèéêëìíîïñòóôõöùúûüýÿ"
        .Zip("aaaaaaceeeeiiiinooooouuuuyy").ToDictionary(pair => pair.First, pair => pair.Second);

    /// The words of what was typed, as every name search splits them.
    public static List<string> SearchWords(string text)
    {
        var words = new List<string>();
        var word = new StringBuilder();
        foreach (var rune in text.EnumerateRunes())
        {
            if (Rune.IsLetterOrDigit(rune)) { word.Append(rune.ToString()); continue; }
            if (word.Length > 0) { words.Add(word.ToString()); word.Clear(); }
        }
        if (word.Length > 0) words.Add(word.ToString());
        return words;
    }

    /// `items` by how closely their names hold the words, in their given order within each kind of match. The one rule for names no index
    /// orders. Whatever the words aren't in goes, or comes last with `keepingOthers` (a company found by another name it has).
    public static List<T> ClosestNamesFirst<T>(List<T> items, List<string> words, Func<T, string> name, bool keepingOthers = false) =>
        [.. items.Select((item, place) => (item, place, match: NameMatchOf(name(item), words)))
            .Where(x => x.match is not null || keepingOthers)
            .OrderBy(x => x.match is { } m ? (int)m : int.MaxValue).ThenBy(x => x.place)
            .Select(x => x.item)];

    /// Companies for a box that names them: the closest name first, then the biggest. Read whole and cut after: the cut must not lose the
    /// company whose name was typed to bigger ones that only start with it.
    public List<CompanyRow> ClosestCompanies(string search, int limit) =>
        [.. ClosestNamesFirst(Companies(search: search, mostQuestionsFirst: true), SearchWords(search), c => c.Name, keepingOthers: true).Take(limit)];

    public QuickSearch Quick(string text, int companies, int lists, int questions)
    {
        if (FtsQuery(text) is null) return new QuickSearch();
        var found = new QuickSearch
        {
            Companies = ClosestCompanies(text, companies),
            Lists = QuickLists(text, lists),
        };
        var query = new ExploreQuery { Search = text, Sort = ExploreQuery.SortType.Relevance, EveryCategory = true, Limit = questions };
        var rows = Explore(query);
        // "AI" finds the Codebase questions that offer a With AI format, before what the words match.
        if (AsksForAI(text))
        {
            var withAI = new ExploreQuery { RestrictTo = WithAIQuestions(), EveryCategory = true, Sort = ExploreQuery.SortType.Relevance };
            var hits = withAI.RestrictTo is { Count: > 0 } ? Explore(withAI) : [];
            var ids = hits.Select(r => r.Id).ToHashSet();
            rows = [.. hits.Concat(rows.Where(r => !ids.Contains(r.Id))).Take(questions)];
        }
        var names = KnownNames(rows.Select(r => r.Rid).ToList());
        found.Questions = [.. rows.Select(r => new QuickSearch.Question(r, names.GetValueOrDefault(r.Rid) ?? []))];
        return found;
    }

    /// Lists named by the words, as questions are: the exact name, then whole words, then the starts of words; within each, paths, the
    /// biggest first. A match inside a word is no match. A list the app names itself is found by the catalog's name too, after the
    /// others. A company has no list of its own.
    private List<QuickSearch.ListHit> QuickLists(string text, int limit)
    {
        var words = SearchWords(text);
        if (words.Count == 0 || Db() is not { } db || !db.TableExists("list")) return [];
        const string sql = """
            SELECT id, name, n FROM list WHERE n > 0 AND kind NOT IN ('company', 'loop-plan')
            ORDER BY CASE kind WHEN 'path' THEN 0 WHEN 'category' THEN 1 ELSE 2 END, n DESC, name COLLATE NOCASE
            """;
        var found = new List<QuickSearch.ListHit>();
        try
        {
            db.ForEachRow(sql, row =>
            {
                var name = HomeFile.Shared.NameOfList(row.Text(0), row.Text(1));
                if (NameMatchOf(name, words) is null && NameMatchOf(row.Text(1), words) is null) return;
                found.Add(new QuickSearch.ListHit(row.Text(0), name, row.Int(2)));
            });
        }
        catch { }
        return [.. ClosestNamesFirst(found, words, l => l.Name, keepingOthers: true).Take(limit)];
    }

    /// Whether what was typed asks for the AI-assisted rounds: the word "AI" on its own or in "with AI", "AI rounds" and so on.
    public static bool AsksForAI(string text) => SearchWords(text).Any(w => string.Equals(w, "ai", StringComparison.OrdinalIgnoreCase));

    /// The Codebase questions with a With AI format: every format bit but On your own's.
    internal HashSet<string> WithAIQuestions()
    {
        var ids = new HashSet<string>();
        if (Db() is not { } db) return ids;
        var bits = Enum.GetValues<CodebaseFormat>().Where(f => f.WithAI).Aggregate(0, (all, f) => all | f.Bit);
        try { db.ForEachRow("SELECT id FROM question WHERE answer = 'fix' AND (formats & ?) <> 0", [SQLValue.I(bits)], row => ids.Add(row.Text(0))); } catch { }
        return ids;
    }

    private Dictionary<long, List<string>> KnownNames(List<long> rids)
    {
        var names = new Dictionary<long, List<string>>();
        if (rids.Count == 0 || Db() is not { } db) return names;
        var marks = string.Join(",", rids.Select(_ => "?"));
        try
        {
            db.ForEachRow($"SELECT rid, known_as FROM question WHERE rid IN ({marks}) AND known_as <> ''", [.. rids.Select(r => (SQLValue)new SQLValue.Int(r))],
                row => names[row.Int64(0)] = [.. row.Text(1).Split('\n', StringSplitOptions.RemoveEmptyEntries)]);
        }
        catch { }
        return names;
    }
}
