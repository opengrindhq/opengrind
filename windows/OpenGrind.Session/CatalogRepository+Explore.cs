// The Ids, Explore and Topics sections of CatalogRepository.swift, as a partial of their own so a lane adding to
// CatalogRepository.cs doesn't clash with it. Ported in part. Missing: canonicalID, formerIDs, recentlyAskedCount, workKinds, questionTraits,
// trackSource, levelBandNames, topicGroupName, company(id:) and companyNames, evidence on one question, pages and dossiers.
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

public sealed partial class CatalogRepository
{
    // Ids

    internal static string SqlText(string column, IReadOnlyList<string> ids) => $"{column} IN ({string.Join(",", ids.Select(_ => "?"))})";

    public long? Rid(string id)
    {
        try { return Reader().Database.Scalar("SELECT rid FROM question WHERE id = ?", SQLValue.T(id)) is SQLValue.Int rid ? rid.Value : null; } catch { return null; }
    }

    // Explore

    public sealed record ExploreQuery
    {
        public string Search { get; set; } = "";
        public HashSet<Difficulty> Difficulties { get; set; } = [];
        public string? Category { get; set; }
        public string? Domain { get; set; }
        /// A topic group (a track id) or a topic.
        public string? Track { get; set; }
        public string? Company { get; set; }
        public EvidenceWindow? AskedWithin { get; set; }
        public EvidenceWindow CountWindow { get; set; } = EvidenceWindow.Months6;
        public StatusType Status { get; set; } = new StatusType.Any();
        public HashSet<SessionKind> Modes { get; set; } = [];
        public HashSet<string>? RestrictTo { get; set; }
        /// Only Codebase questions that offer a With AI format.
        public bool WithAI { get; set; }
        public SortType Sort { get; set; } = SortType.LastAsked;
        /// The sort's first key the other way round: oldest first, fewest first, hardest first, Z to A.
        public bool Reversed { get; set; }
        /// Every category, stories and cards included: the share form's search, where any question may have been asked.
        public bool EveryCategory { get; set; }
        public int? Limit { get; set; }

        public ExploreQuery Copy() => this with { Difficulties = [.. Difficulties], Modes = [.. Modes], RestrictTo = RestrictTo is null ? null : [.. RestrictTo] };

        /// The last four are for Behavioural and Fundamentals, which are answered with a story or a card mark, not solved.
        public abstract record StatusType
        {
            public sealed record Any : StatusType;
            public sealed record NotStarted : StatusType;
            public sealed record Attempted : StatusType;
            public sealed record Solved : StatusType;
            public sealed record NotSolved : StatusType;
            public sealed record StoryWritten : StatusType;
            public sealed record NoStory : StatusType;
            public sealed record Marked(CardMark Mark) : StatusType;
            public sealed record Unmarked : StatusType;
        }

        /// `relevance` puts the best search match first; with no search it is `timesAsked`.
        public enum SortType { LastAsked, TimesAsked, Difficulty, Title, Relevance }
    }

    /// One Explore row: everything the list shows, in one read.
    public sealed record ExploreRow(
        string Id, string Title, Difficulty Difficulty, string Category, string Topic, string Answer, QuestionStatus Status, string Companies,
        string? LastOn, HashSet<SessionKind> Modes, string CatalogStatus, long Rid = 0, int Level = 0, string TopicName = "", bool HasStory = false,
        CardMark? CardMark = null, string TrackName = "", int Asked12 = 0, int Companies12 = 0, string Months = "")
    {
        public string Domain => CatalogRepository.Domain(Category, Answer);
    }

    /// The window's column in `q_stats`, or in `qc` when a company is chosen (which has no 90-day count).
    internal static string CountColumn(EvidenceWindow window, bool company) => window switch
    {
        EvidenceWindow.Days30 or EvidenceWindow.Days90 => company ? "n_6mo" : "n_90d",
        EvidenceWindow.Months6 => "n_6mo",
        EvidenceWindow.Months12 => "n_12mo",
        _ => "n_all",
    };

    /// The same words, asked of the names only (title and known names): whole words, or the starts of words. FTS has no mid-word match.
    internal static string? FtsNameQuery(string text, bool wholeWords)
    {
        var tokens = SearchWords(text);
        if (tokens.Count == 0) return null;
        return "{title known_as} : (" + string.Join(" ", tokens.Select(t => "\"" + t + "\"" + (wholeWords ? "" : "*"))) + ")";
    }

    /// What one Explore query joins, filters and sorts by, shared by the three reads below.
    internal sealed class ExploreSQL
    {
        public List<string> Joins = [];
        public List<string> Wheres = [];
        public List<SQLValue> Args = [];
        public string StatusColumn = "0";
        public string Times = "";
        public string Last = "";
        public string Order = "";
        /// True when the query can match nothing (an empty `restrictTo`).
        public bool IsEmpty;
        public string WhereClause => Wheres.Count == 0 ? "" : "WHERE " + string.Join(" AND ", Wheres);
    }

    internal ExploreSQL ExploreSql(ExploreQuery query, bool hasUser)
    {
        var sql = new ExploreSQL { Joins = ["LEFT JOIN q_stats s ON s.rid = q.rid"] };
        if (hasUser)
        {
            sql.Joins.Add("LEFT JOIN u.question_status us ON us.question_id = q.id");
            sql.StatusColumn = "COALESCE(us.status, 0)";
        }
        sql.Times = $"COALESCE(s.{CountColumn(query.CountWindow, company: false)}, 0)";
        sql.Last = "s.last_on";
        var tiebreak = "COALESCE(s.score, 0) DESC";
        var fts = FtsQuery(query.Search);
        if (fts is not null && query.Sort == ExploreQuery.SortType.Relevance)
        {
            // Joined, not filtered with IN, so the order can use the match's rank: title and known names count most.
            sql.Joins.Add("JOIN (SELECT rowid AS rid, bm25(question_fts, 10.0, 8.0, 1.0, 2.0) AS rank FROM question_fts WHERE question_fts MATCH ?) f ON f.rid = q.rid");
            sql.Args.Add(SQLValue.T(fts));
            // How well the name matches, for the order. These are joins so that their arguments stay with the joins: `ExploreModes` reads
            // the joins and not the order, and an argument in the order would shift every placeholder after it. LIMIT -1 keeps each subquery a
            // table of its own: flattened, SQLite runs the match again for every row, and one typed letter takes over a second.
            if (FtsNameQuery(query.Search, wholeWords: true) is { } whole && FtsNameQuery(query.Search, wholeWords: false) is { } start)
            {
                sql.Joins.Add("LEFT JOIN question x ON x.rid = q.rid AND x.title = ? COLLATE NOCASE");
                sql.Args.Add(SQLValue.T(query.Search.Trim()));
                sql.Joins.Add("LEFT JOIN (SELECT rowid AS rid FROM question_fts WHERE question_fts MATCH ? LIMIT -1) w ON w.rid = q.rid");
                sql.Args.Add(SQLValue.T(whole));
                sql.Joins.Add("LEFT JOIN (SELECT rowid AS rid FROM question_fts WHERE question_fts MATCH ? LIMIT -1) p ON p.rid = q.rid");
                sql.Args.Add(SQLValue.T(start));
            }
        }
        if (query.Company is { } company)
        {
            sql.Joins.Add("JOIN qc ON qc.rid = q.rid AND qc.cid = (SELECT cid FROM company WHERE id = ?)");
            sql.Args.Add(SQLValue.T(company));
            sql.Times = $"COALESCE(qc.{CountColumn(query.CountWindow, company: true)}, 0)";
            sql.Last = "qc.last_on";
            tiebreak = "qc.score DESC";
            if (query.AskedWithin is { } within) sql.Wheres.Add($"qc.{CountColumn(within, company: true)} > 0");
        }
        else if (query.AskedWithin is { } within)
        {
            sql.Wheres.Add($"COALESCE(s.{CountColumn(within, company: false)}, 0) > 0");
        }
        if (query.Difficulties.Count > 0)
        {
            var levels = query.Difficulties.SelectMany(d => d == Difficulty.Easy ? new[] { 1 } : d == Difficulty.Medium ? [2] : new[] { 3, 4 }).Order();
            sql.Wheres.Add($"q.difficulty IN ({string.Join(",", levels)})");
        }
        if (query.Category is { } category) { sql.Wheres.Add("q.category_id = ?"); sql.Args.Add(SQLValue.T(category)); }
        // Stories and cards have rooms of their own: no coding list or search offers one, unless it is asked for by name.
        if (!query.EveryCategory && query.Domain != "behavioural" && query.Domain != "fundamentals" && query.Category != "behavioural" && query.Category != "fundamentals")
        {
            sql.Wheres.Add("q.answer NOT IN ('story', 'card') AND q.category_id NOT IN ('behavioural', 'fundamentals')");
        }
        if (query.Domain is { } domain)
        {
            sql.Wheres.Add(domain switch
            {
                "behavioural" => "q.category_id = 'behavioural'",
                "fundamentals" => "q.category_id = 'fundamentals'",
                "sql" => "(q.answer = 'query' OR q.category_id = 'sql')",
                "system-design" => "(q.answer = 'design' OR q.category_id = 'system-design') AND q.answer NOT IN ('query', 'build')",
                "build" => "q.answer = 'build'",
                _ => "q.answer NOT IN ('query', 'design', 'build') AND q.category_id NOT IN ('sql', 'system-design')",
            });
        }
        if (query.Track is { } track)
        {
            // Compared by prefix, not LIKE: an underscore or percent sign in an id is not a wildcard.
            var prefix = track + "/";
            sql.Wheres.Add("(q.track_id = ? OR q.topic_id = ? OR substr(q.topic_id, 1, ?) = ? OR q.rid IN (SELECT rid FROM question_topic WHERE topic_id = ? OR substr(topic_id, 1, ?) = ?))");
            sql.Args.AddRange([SQLValue.T(track), SQLValue.T(track), SQLValue.I(prefix.Length), SQLValue.T(prefix), SQLValue.T(track), SQLValue.I(prefix.Length), SQLValue.T(prefix)]);
        }
        if (fts is not null && query.Sort != ExploreQuery.SortType.Relevance)
        {
            sql.Wheres.Add("q.rid IN (SELECT rowid FROM question_fts WHERE question_fts MATCH ?)");
            sql.Args.Add(SQLValue.T(fts));
        }
        foreach (var mode in query.Modes)
        {
            switch (mode)
            {
                case SessionKind.Learn: sql.Wheres.Add("q.modes & 2 <> 0"); break;
                case SessionKind.Interview: sql.Wheres.Add("q.modes & 4 <> 0"); break;
            }
        }
        switch (query.Status)
        {
            case ExploreQuery.StatusType.Any: break;
            case ExploreQuery.StatusType.NotStarted: sql.Wheres.Add($"{sql.StatusColumn} = 0"); break;
            case ExploreQuery.StatusType.Attempted: sql.Wheres.Add($"{sql.StatusColumn} = 1"); break;
            case ExploreQuery.StatusType.Solved: sql.Wheres.Add($"{sql.StatusColumn} >= 2"); break;
            case ExploreQuery.StatusType.NotSolved: sql.Wheres.Add($"{sql.StatusColumn} < 2"); break;
            case ExploreQuery.StatusType.StoryWritten: sql.Wheres.Add($"{StoryColumn(hasUser)} = 1"); break;
            case ExploreQuery.StatusType.NoStory: sql.Wheres.Add($"{StoryColumn(hasUser)} = 0"); break;
            case ExploreQuery.StatusType.Marked marked:
                sql.Wheres.Add($"{MarkColumn(hasUser)} = ?");
                sql.Args.Add(SQLValue.T(marked.Mark.RawValue));
                break;
            case ExploreQuery.StatusType.Unmarked: sql.Wheres.Add($"{MarkColumn(hasUser)} IS NULL"); break;
        }
        if (query.WithAI)
        {
            sql.Wheres.Add("q.answer = 'fix' AND COALESCE(q.formats, 0) & ? <> 0");
            sql.Args.Add(SQLValue.I(Enum.GetValues<CodebaseFormat>().Where(f => f.WithAI).Aggregate(0, (bits, f) => bits | f.Bit)));
        }
        if (query.RestrictTo is { } only)
        {
            if (only.Count == 0) sql.IsEmpty = true;
            sql.Wheres.Add($"q.id IN ({string.Join(",", only.Select(_ => "?"))})");
            sql.Args.AddRange(only.Order(StringComparer.Ordinal).Select(SQLValue.T));
        }
        var down = query.Reversed ? "ASC" : "DESC";
        var up = query.Reversed ? "DESC" : "ASC";
        switch (query.Sort)
        {
            case ExploreQuery.SortType.LastAsked: sql.Order = $"{sql.Last} IS NULL, {sql.Last} {down}, q.title COLLATE NOCASE"; break;
            case ExploreQuery.SortType.TimesAsked: sql.Order = $"{sql.Times} {down}, {tiebreak}, q.title COLLATE NOCASE"; break;
            case ExploreQuery.SortType.Difficulty: sql.Order = $"q.difficulty {up}, {sql.Times} DESC, q.title COLLATE NOCASE"; break;
            case ExploreQuery.SortType.Title: sql.Order = $"q.title COLLATE NOCASE {up}"; break;
            case ExploreQuery.SortType.Relevance:
                // bm25 alone favours short rows, so a word in a short summary beat the question named by it. The name comes first: exactly as typed,
                // then whole words, then word starts, the most asked of each first. bm25 only separates what is left.
                sql.Order = fts is null
                    ? $"{sql.Times} DESC, {tiebreak}, q.title COLLATE NOCASE"
                    : $"x.rid IS NULL, w.rid IS NULL, p.rid IS NULL, {sql.Times} DESC, {tiebreak}, f.rank, q.title COLLATE NOCASE";
                break;
        }
        return sql;
    }

    /// 1 when one of your stories answers the question, else 0 (always 0 without user.db).
    internal static string StoryColumn(bool hasUser) =>
        hasUser ? "EXISTS (SELECT 1 FROM u.story_use su WHERE su.question_id = q.id)" : "0";

    /// A card's latest mark, NULL when it has none (always NULL without user.db).
    internal static string MarkColumn(bool hasUser) =>
        hasUser ? "(SELECT cm.mark FROM u.card_mark cm WHERE cm.question_id = q.id)" : "NULL";

    /// The columns of a row, with the status, the last month, and whether a story answers it and the card's mark filled in.
    internal static string ExploreColumns(string status, string last, bool hasUser) =>
        $"q.id, q.title, q.category_id, q.difficulty, q.answer, q.modes, q.status, {status}, COALESCE(s.top_companies, ''), {last}, q.topic_id, q.rid, "
        + $"COALESCE((SELECT tp.name FROM topic tp WHERE tp.id = q.topic_id), ''), {StoryColumn(hasUser)}, {MarkColumn(hasUser)}, q.track_id, "
        + "COALESCE((SELECT tr.name FROM track tr WHERE tr.id = q.track_id), ''), COALESCE(s.n_12mo, 0), "
        + "(SELECT COUNT(*) FROM qc qn WHERE qn.rid = q.rid AND qn.n_12mo > 0), COALESCE(s.months, '')";

    internal static ExploreRow ExploreRowOf(SQLRow row)
    {
        var rank = Math.Max(0, Math.Min(3, row.Int(7)));
        return new ExploreRow(
            row.Text(0), row.Text(1), DifficultyOf(row.Int(3)), row.Text(2), row.Text(10), row.Text(4), Statuses[rank], row.Text(8), row.OptionalText(9), ModesOf(row.Int(5)),
            row.Text(6), Rid: row.Int64(11), Level: row.Int(3), TopicName: row.Text(12), HasStory: row.Int(13) != 0,
            CardMark: row.OptionalText(14) is { } mark ? CardMarkExtensions.FromRawValue(mark) : null, TrackName: ShownTrackName(row.Text(15), row.Text(16)),
            Asked12: row.Int(17), Companies12: row.Int(18), Months: row.Text(19));
    }

    /// Every row that matches, built at once. Fine for a list of a few hundred; Explore itself reads `ExploreIDs` and then `ExploreRows`
    /// for the rows near the screen, so memory stays flat however long the list.
    public List<ExploreRow> Explore(ExploreQuery query)
    {
        ReaderState state;
        try { state = Read(); } catch { return []; }
        var sql = ExploreSql(query, state.HasUser);
        if (sql.IsEmpty) return [];
        var text = $"""
            SELECT {ExploreColumns(sql.StatusColumn, sql.Last, state.HasUser)}
            FROM question q {string.Join(" ", sql.Joins)} {sql.WhereClause}
            ORDER BY {sql.Order}, q.rid{(query.Limit is { } n ? $" LIMIT {n}" : "")}
            """;
        var rows = new List<ExploreRow>();
        try { state.Database.ForEachRow(text, sql.Args, row => rows.Add(ExploreRowOf(row))); } catch { return []; }
        return rows;
    }

    /// Every matching question's `rid`, in Explore's order. No row is built: 10,000 ids are 80 KB.
    public List<long> ExploreIDs(ExploreQuery query)
    {
        ReaderState state;
        try { state = Read(); } catch { return []; }
        var sql = ExploreSql(query, state.HasUser);
        if (sql.IsEmpty) return [];
        var text = $"SELECT q.rid FROM question q {string.Join(" ", sql.Joins)} {sql.WhereClause} ORDER BY {sql.Order}, q.rid{(query.Limit is { } n ? $" LIMIT {n}" : "")}";
        var ids = new List<long>(1_024);
        try { state.Database.ForEachRow(text, sql.Args, row => ids.Add(row.Int64(0))); } catch { }
        return ids;
    }

    /// How many questions match `query`: what `ExploreIDs` would list, without reading the ids.
    public int ExploreCount(ExploreQuery query)
    {
        ReaderState state;
        try { state = Read(); } catch { return 0; }
        var sql = ExploreSql(query, state.HasUser);
        if (sql.IsEmpty) return 0;
        try { return state.Database.ScalarInt($"SELECT COUNT(*) FROM question q {string.Join(" ", sql.Joins)} {sql.WhereClause}", sql.Args); } catch { return 0; }
    }

    /// The rooms that some playable question matching `query` has, practice among them while any does. Random asks it, so it
    /// never offers a room that no listed question has.
    public HashSet<SessionKind> ExploreModes(ExploreQuery query)
    {
        ReaderState state;
        try { state = Read(); } catch { return []; }
        var sql = ExploreSql(query, state.HasUser);
        if (sql.IsEmpty) return [];
        var text = $"SELECT DISTINCT q.modes, q.status FROM question q {string.Join(" ", sql.Joins)} {sql.WhereClause}";
        var found = new HashSet<SessionKind>();
        try
        {
            state.Database.ForEachRow(text, sql.Args, row =>
            {
                if (row.Text(1) != "reported") found.UnionWith(ModesOf(row.Int(0)));
            });
        }
        catch { }
        return found;
    }

    /// The rows for these `rid`s, in the order given, with the counts and status `query` asks for (its window, its company). Ids
    /// the catalog no longer has are left out. Explore asks for about 100 at a time, the ones near the screen.
    public List<ExploreRow> ExploreRows(IReadOnlyList<long> rids, ExploreQuery query)
    {
        if (rids.Count == 0) return [];
        ReaderState state;
        try { state = Read(); } catch { return []; }
        var hasUser = state.HasUser;
        var joins = new List<string> { "LEFT JOIN q_stats s ON s.rid = q.rid" };
        var args = new List<SQLValue>();
        string statusColumn = "0", last = "s.last_on";
        if (hasUser)
        {
            joins.Add("LEFT JOIN u.question_status us ON us.question_id = q.id");
            statusColumn = "COALESCE(us.status, 0)";
        }
        if (query.Company is { } company)
        {
            joins.Add("LEFT JOIN qc ON qc.rid = q.rid AND qc.cid = (SELECT cid FROM company WHERE id = ?)");
            args.Add(SQLValue.T(company));
            last = "qc.last_on";
        }
        args.Add(SQLValue.T("[" + string.Join(",", rids) + "]"));
        var text = $"""
            SELECT {ExploreColumns(statusColumn, last, hasUser)}
            FROM question q {string.Join(" ", joins)} WHERE q.rid IN (SELECT value FROM json_each(?))
            """;
        var byRid = new Dictionary<long, ExploreRow>(rids.Count);
        try
        {
            state.Database.ForEachRow(text, args, row =>
            {
                var made = ExploreRowOf(row);
                byRid[made.Rid] = made;
            });
        }
        catch { }
        return [.. rids.Select(r => byRid.GetValueOrDefault(r)).OfType<ExploreRow>()];
    }

    /// The ids of these `rid`s, in the order given; ones the catalog no longer has are left out. A card's panel steps through Explore's
    /// list with them.
    public List<string> QuestionIDs(IReadOnlyList<long> rids)
    {
        if (rids.Count == 0 || Db() is not { } db) return [];
        var byRid = new Dictionary<long, string>(rids.Count);
        var json = "[" + string.Join(",", rids) + "]";
        try { db.ForEachRow("SELECT rid, id FROM question WHERE rid IN (SELECT value FROM json_each(?))", [SQLValue.T(json)], row => byRid[row.Int64(0)] = row.Text(1)); } catch { }
        return [.. rids.Select(r => byRid.GetValueOrDefault(r)).OfType<string>()];
    }

    /// The reader's database and whether user.db is joined into it.
    internal readonly record struct ReaderState(SQLiteDatabase Database, bool HasUser);

    private ReaderState Read()
    {
        var reader = Reader();
        return new ReaderState(reader.Database, reader.HasUser);
    }

    // Topics and companies

    public sealed record Track(string Id, string Name, string CategoryID, int Count);

    public List<Track> Tracks()
    {
        if (Db() is not { } db) return [];
        try
        {
            return [.. db.Query("SELECT id, name, category_id, n FROM track ORDER BY sort, name")
                .Select(r => new Track(r[0].TextValue ?? "", ShownTrackName(r[0].TextValue ?? "", r[1].TextValue ?? ""), r[2].TextValue ?? "", r[3].IntValue ?? 0))];
        }
        catch { return []; }
    }

    public string? TopicName(string topic)
    {
        try { return Reader().Database.ScalarText("SELECT name FROM topic WHERE id = ?", SQLValue.T(topic)); } catch { return null; }
    }
}
