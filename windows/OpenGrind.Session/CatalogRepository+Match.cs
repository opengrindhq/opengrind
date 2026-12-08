using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// What Share's "What did they ask?" box reads from the catalog on this PC: the questions a few typed words may mean, over the names people
/// know them by and their summaries, in all seven categories.
public sealed partial class CatalogRepository
{
    public sealed record MatchCandidate(string Id, string Title, string Summary, List<string> KnownAs, string Category, Difficulty Difficulty)
    {
        public MatchCandidate(string id, string title, string summary, string category, Difficulty difficulty) : this(id, title, summary, [], category, difficulty) { }
    }

    /// The best `limit` questions for `text`, best first, over title, known names and summary. With `everyWordOptional` a question needs only
    /// one of the words, so a description that names none of them exactly still finds candidates: the matcher's shortlist.
    public List<MatchCandidate> MatchCandidates(string text, int limit, bool everyWordOptional = false)
    {
        if (MatchQuery(text, everyWordOptional) is not { } match || Db() is not { } db) return [];
        const string sql = """
            SELECT q.id, q.title, q.summary, q.known_as, q.category_id, q.difficulty
            FROM (SELECT rowid AS rid, bm25(question_fts, 10.0, 8.0, 1.0, 0.0) AS rank FROM question_fts WHERE question_fts MATCH ? ORDER BY rank LIMIT ?) f
            JOIN question q ON q.rid = f.rid ORDER BY f.rank
            """;
        var found = new List<MatchCandidate>();
        try
        {
            db.ForEachRow(sql, [SQLValue.T(match), SQLValue.I(limit)], row => found.Add(new MatchCandidate(
                row.Text(0), row.Text(1), row.Text(2),
                [.. row.Text(3).Split('\n').Where(n => n.Length > 0)],
                row.Text(4), DifficultyOf(row.Int(5)))));
        }
        catch { }
        return found;
    }

    /// Words that say nothing about which question it was: left out of the shortlist's search, where any one word is enough.
    internal static readonly HashSet<string> MatchStopWords =
    [
        "a", "an", "and", "the", "of", "to", "in", "on", "for", "with", "that", "this", "it", "its", "is", "was", "were", "be", "or", "if",
        "they", "them", "asked", "ask", "about", "one", "some", "which", "what", "how", "me", "my", "you", "your", "from", "by", "at", "as",
        "there", "then", "so", "we", "i", "had", "have", "like", "kind", "thing", "question", "problem",
    ];

    /// The full-text query over the three columns a person can mean: every word (as typed so far), or any one of the words that say something.
    /// Null when nothing is left to look for.
    internal static string? MatchQuery(string text, bool everyWordOptional)
    {
        var words = SearchWords(text).Select(w => w.ToLowerInvariant()).ToList();
        if (everyWordOptional) words = [.. words.Where(w => !MatchStopWords.Contains(w) && (w.Length > 1 || char.IsDigit(w[0])))];
        var seen = new HashSet<string>();
        words = [.. words.Where(seen.Add)];
        if (words.Count == 0) return null;
        var terms = string.Join(everyWordOptional ? " OR " : " ", words.Select(w => $"\"{w}\"*"));
        return $"{{title known_as summary}} : ({terms})";
    }
}
