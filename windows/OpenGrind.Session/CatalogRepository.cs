// Ported in part: the reader, ids, one question's entry, the question count, categories, topics and level bands, companies, the
// evidence on one question (facts and sightings), pages and the tests file. Missing: recentlyAskedCount, Explore's query and rows,
// questionIDs, workKinds, questionTraits, trackSource, tracks, companyNames, topCompanies, allTestsFiles,
// heldFile, codebaseQuestion and the rest of CatalogRepository.swift.
using System.Text;
using System.Text.Json.Nodes;
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Dossier;

namespace OpenGrind.Session;

/// Every screen's reads of catalog.db, with user.db joined where a mark or status is wanted. A query returns rows, not a
/// copy of the catalog: nothing is held in memory but the connection. If user.db can't be attached the same rows come back without status, and if catalog.db is replaced the next query opens the new file.
public sealed partial class CatalogRepository(CatalogFile file, string? userDatabase)
{
    public CatalogFile File { get; } = file;
    public string? UserDatabase { get; } = userDatabase;
    private readonly Lock gate = new();
    private CatalogReader? current;

    /// The reader for the file as it is now.
    internal CatalogReader Reader()
    {
        lock (gate)
        {
            if (current is not null && current.Generation == File.Generation) return current;
            // The old reader is not closed: a query may still be running on it. It closes when the last holder lets go.
            var opened = File.OpenReader(UserDatabase);
            current = opened;
            return opened;
        }
    }

    /// The database, or null when catalog.db can't be opened: every read then answers as an empty catalog.
    private SQLiteDatabase? Db()
    {
        try { return Reader().Database; } catch { return null; }
    }

    public void Close()
    {
        lock (gate) { current?.Close(); current = null; }
    }

    /// Whether user.db is joined into the rows right now.
    public bool HasUser
    {
        get { try { return Reader().HasUser; } catch { return false; } }
    }

    // Ids

    /// An id as it is today: a former id of a merged question answers with the question that stayed.
    public string CanonicalID(string id)
    {
        if (Db() is not { } db) return id;
        try
        {
            if (db.TableExists("question_former") && db.ScalarText("SELECT qid FROM question_former WHERE old_id = ?", SQLValue.T(id)) is { } kept) return kept;
        }
        catch { }
        return id;
    }

    /// Former id -> kept id, for re-pointing progress.
    public Dictionary<string, string> FormerIDs()
    {
        var map = new Dictionary<string, string>();
        if (Db() is not { } db || !db.TableExists("question_former")) return map;
        try { db.ForEachRow("SELECT old_id, qid FROM question_former", row => map[row.Text(0)] = row.Text(1)); } catch { }
        return map;
    }

    // Questions

    /// `difficulty(_:)` in Swift; the name clashes with the type.
    internal static Difficulty DifficultyOf(int level) => level <= 1 ? Difficulty.Easy : level == 2 ? Difficulty.Medium : Difficulty.Hard;

    /// The family of room a question belongs in. A design answer is a discussion (a board and a conversation): no code judge.
    public static string Domain(string category, string answer)
    {
        if (answer == "query" || category == "sql") return "sql";
        if (answer == "design" || category == "system-design") return "system-design";
        if (answer == "story" || category == "behavioural") return "behavioural";
        if (answer == "card" || category == "fundamentals") return "fundamentals";
        if (answer == "build") return "build";
        if (answer == "fix" || category == "debug-review") return "codebase";
        return "dsa";
    }

    internal static CatalogEntry Entry(SQLRow row, List<string> topics)
    {
        string answer = row.Text(7), category = row.Text(2);
        return new CatalogEntry(
            row.Text(0), row.Text(1), DifficultyOf(row.Int(3)), topics, summary: row.Text(4),
            knownAs: [.. row.Text(5).Split('\n', StringSplitOptions.RemoveEmptyEntries)], status: row.Text(6), related: [],
            modes: ModesOf(row.Int(8)), domain: Domain(category, answer), category: category, answer: answer,
            // The same column holds a Codebase question's formats, in bits of their own.
            formats: answer == "fix" ? [] : BuildFormat.Formats(row.OptionalInt(11)),
            codebaseFormats: answer == "fix" ? CodebaseFormat.Formats(row.OptionalInt(11)) : []);
    }

    /// The eight possible mode sets, made once: a row picks one.
    internal static readonly List<HashSet<SessionKind>> ModeSets = Enumerable.Range(0, 8).Select(bits =>
    {
        var kinds = new HashSet<SessionKind> { SessionKind.Practice };
        if ((bits & 2) != 0) kinds.Add(SessionKind.Learn);
        if ((bits & 4) != 0) kinds.Add(SessionKind.Interview);
        return kinds;
    }).ToList();
    internal static readonly List<QuestionStatus> Statuses = [QuestionStatus.None, QuestionStatus.Attempted, QuestionStatus.SolvedWithHelp, QuestionStatus.Solved];

    /// A copy, so a caller that changes its entry's set doesn't change every row's.
    internal static HashSet<SessionKind> ModesOf(int bits) => [.. ModeSets[bits & 7]];

    internal const string EntryColumns = "q.id, q.title, q.category_id, q.difficulty, q.summary, q.known_as, q.status, q.answer, q.modes, q.topic_id, q.rid, q.formats";

    /// One question's listing fields, or null if the catalog doesn't have it.
    public CatalogEntry? Entry(string id)
    {
        if (Db() is not { } db) return null;
        CatalogEntry? found = null;
        try
        {
            db.ForEachRow($"SELECT {EntryColumns} FROM question q WHERE q.id = ?", [SQLValue.T(id)], row =>
            {
                var topics = new List<string> { row.Text(9) };
                try
                {
                    topics.AddRange(db.Query("SELECT topic_id FROM question_topic WHERE rid = ? ORDER BY topic_id", new SQLValue.Int(row.Int64(10)))
                        .Select(r => r[0].TextValue).OfType<string>());
                }
                catch { }
                found = Entry(row, topics);
            });
        }
        catch { }
        return found;
    }

    public List<CatalogEntry> Entries(List<string> ids) => ids.Select(Entry).OfType<CatalogEntry>().ToList();

    public int QuestionCount
    {
        get { try { return Db()?.ScalarInt("SELECT count(*) FROM question") ?? 0; } catch { return 0; } }
    }

    /// Every question's tests file: its hash and its size on the wire, for "Run every question offline".
    public List<(string Hash, int Bytes)> AllTestsFiles()
    {
        var all = new List<(string, int)>();
        if (Db() is not { } db) return all;
        try { db.ForEachRow("SELECT tests_hash, tests_bytes FROM question WHERE tests_hash IS NOT NULL", row => all.Add((row.Text(0), (int)row.Int64(1)))); } catch { }
        return all;
    }

    // Topics and companies
    /// Every question's kind of work, read in one go, for counts over a long list.
    public Dictionary<string, WorkKind> WorkKinds()
    {
        var kinds = new Dictionary<string, WorkKind>();
        if (Db() is not { } db) return kinds;
        try { db.ForEachRow("SELECT id, category_id, answer FROM question", row => kinds[row.Text(0)] = WorkKindWords.Of(row.Text(1), row.Text(2))); } catch { }
        return kinds;
    }

    /// What a long list asks of every row as it draws.
    public sealed record QuestionTraitsType(Difficulty Difficulty, bool CanBeInterview, bool OpensLessons = false);

    /// Every question's traits, read in one go. A list of thousands asks for each row on every drawing, so it must not read them one by one.
    public Dictionary<string, QuestionTraitsType> QuestionTraits()
    {
        var traits = new Dictionary<string, QuestionTraitsType>();
        if (Db() is not { } db) return traits;
        try
        {
            db.ForEachRow("SELECT id, difficulty, status, modes FROM question", row =>
            {
                var entry = new CatalogEntry(row.Text(0), "", DifficultyOf(row.Int(1)), []) { Status = row.Text(2), Modes = ModesOf(row.Int(3)) };
                traits[entry.Id] = new QuestionTraitsType(entry.Difficulty, entry.Supports(SessionKind.Interview), entry.Supports(SessionKind.Learn) && entry.Supports(SessionKind.Interview));
            });
        }
        catch { }
        return traits;
    }

    /// A whole track as a source for a list of your own: its questions under their topics, easiest first.
    public ListMaking.Source? TrackSource(string track)
    {
        if (Db() is not { } db) return null;
        try
        {
            if (db.ScalarText("SELECT name FROM track WHERE id = ?", SQLValue.T(track)) is not { } catalogName) return null;
            var name = ShownTrackName(track, catalogName);
            var groups = new List<CatalogLists.Group>();
            const string sql = """
                SELECT q.id, COALESCE(p.name, '') FROM question q LEFT JOIN topic p ON p.id = q.topic_id
                WHERE q.track_id = ? ORDER BY COALESCE(p.name, ''), q.difficulty, q.title COLLATE NOCASE
                """;
            db.ForEachRow(sql, [SQLValue.T(track)], row =>
            {
                var topic = row.Text(1);
                var item = new CatalogLists.Item(row.Text(0));
                if (groups.Count > 0 && groups[^1].Name == topic) groups[^1].Items!.Add(item);
                else groups.Add(new CatalogLists.Group(topic, [item]));
            });
            if (groups.Count == 0) return null;
            // One unnamed topic is no section at all.
            if (groups.Count == 1 && groups[0].Name.Length == 0) return new ListMaking.Source(name, groups[0].Items ?? []);
            return new ListMaking.Source(name, groups: [.. groups.Select(g => g.Name.Length == 0 ? new CatalogLists.Group(name, g.Items) : g)]);
        }
        catch { return null; }
    }

    /// The names Explore shows for a question, as the catalog already has them joined. One indexed read, cheap enough for a row of a long list.
    public List<string> TopCompanies(string id)
    {
        if (Db() is not { } db) return [];
        try
        {
            var text = db.ScalarText("SELECT s.top_companies FROM q_stats s JOIN question q ON q.rid = s.rid WHERE q.id = ?", SQLValue.T(id));
            return string.IsNullOrEmpty(text) ? [] : [.. text.Split(", ")];
        }
        catch { return []; }
    }

    // Categories

    /// A category of the one library, with its real row count: zero while it has none.
    public sealed record Category(string Id, string Name, string Answer, int Count);

    public List<Category> Categories()
    {
        if (Db() is not { } db) return [];
        try
        {
            var found = db.Query("SELECT id, name, answer, n FROM category ORDER BY sort, name")
                .Select(r => new Category(r[0].TextValue ?? "", HomeFile.Shared.NameOfCategory(r[0].TextValue ?? "", r[1].TextValue ?? ""), r[2].TextValue ?? "",
                    (int)(r[3].IntValue ?? 0))).ToList();
            // One the file doesn't name goes last, in the catalog's order (OrderBy is stable).
            return [.. found.OrderBy(c => HomeFile.Shared.Names.FindIndex(n => n.Category == c.Id) is var i && i < 0 ? int.MaxValue : i)];
        }
        catch { return []; }
    }

    /// Every question's category, read in one go, for Home's count of what you have done in each.
    public Dictionary<string, string> QuestionCategories()
    {
        var categories = new Dictionary<string, string>();
        if (Db() is not { } db) return categories;
        try { db.ForEachRow("SELECT id, category_id FROM question", row => categories[row.Text(0)] = row.Text(1)); } catch { }
        return categories;
    }

    /// The taxonomy's name for each level band: `mid` is "Mid level".
    public Dictionary<string, string> LevelBandNames()
    {
        var names = new Dictionary<string, string>();
        if (Db() is not { } db || !db.TableExists("level_band")) return names;
        try { db.ForEachRow("SELECT id, name FROM level_band", row => names[row.Text(0)] = row.Text(1)); } catch { }
        return names;
    }

    public string? TopicGroupName(string topic)
    {
        if (Db() is not { } db) return null;
        try
        {
            if (db.ScalarText("SELECT track_id FROM topic WHERE id = ?", SQLValue.T(topic)) is not { } track
                || db.ScalarText("SELECT name FROM track WHERE id = ?", SQLValue.T(track)) is not { } name)
                return null;
            return ShownTrackName(track, name);
        }
        catch { return null; }
    }

    public sealed record CompanyRow(string Id, string Name, int Tier, int Reports, int Questions, int Times, string? LastOn);

    /// Companies by tier and reports, narrowed by a search over names and aliases (prefix, as you type). `mostQuestionsFirst` is for a list
    /// that shows each row's question count, so a smaller number never sits above a bigger one.
    public List<CompanyRow> Companies(string search = "", int? limit = null, bool mostQuestionsFirst = false)
    {
        if (Db() is not { } db) return [];
        var args = new List<SQLValue>();
        var filter = "";
        if (FtsQuery(search) is { } fts)
        {
            filter = "WHERE c.cid IN (SELECT rowid FROM company_fts WHERE company_fts MATCH ?)";
            args.Add(SQLValue.T(fts));
        }
        var order = mostQuestionsFirst ? "COALESCE(s.questions, 0) DESC" : "COALESCE(s.tier, 9)";
        var sql = $"""
            SELECT c.id, c.name, COALESCE(s.tier, 9), COALESCE(s.reports, 0), COALESCE(s.questions, 0), COALESCE(s.times, 0), s.last_on
            FROM company c LEFT JOIN c_stats s ON s.cid = c.cid {filter}
            ORDER BY {order}, COALESCE(s.reports, 0) DESC, c.name COLLATE NOCASE{(limit is { } n ? $" LIMIT {n}" : "")}
            """;
        var rows = new List<CompanyRow>();
        try
        {
            db.ForEachRow(sql, args, row => rows.Add(new CompanyRow(row.Text(0), row.Text(1), row.Int(2), row.Int(3), row.Int(4), row.Int(5), row.OptionalText(6))));
        }
        catch { }
        return rows;
    }

    public CompanyRow? Company(string id)
    {
        if (Db() is not { } db) return null;
        CompanyRow? found = null;
        const string sql = "SELECT c.id, c.name, COALESCE(s.tier, 9), COALESCE(s.reports, 0), COALESCE(s.questions, 0), COALESCE(s.times, 0), s.last_on FROM company c LEFT JOIN c_stats s ON s.cid = c.cid WHERE c.id = ?";
        try
        {
            db.ForEachRow(sql, [SQLValue.T(id)], row => found = new CompanyRow(row.Text(0), row.Text(1), row.Int(2), row.Int(3), row.Int(4), row.Int(5), row.OptionalText(6)));
        }
        catch { }
        return found;
    }

    public string? CompanyName(string id)
    {
        try { return Db()?.ScalarText("SELECT name FROM company WHERE id = ?", SQLValue.T(id)); } catch { return null; }
    }

    internal static string? FtsQuery(string text)
    {
        var tokens = SearchWords(text);
        return tokens.Count == 0 ? null : string.Join(" ", tokens.Select(t => $"\"{t}\"*"));
    }

    // Evidence on one question

    /// What the reports say about one question: counts, the months chart, and who asked it. No sentence from a report is here.
    public sealed record QuestionFacts
    {
        public int Total { get; set; }
        public int Last90d { get; set; }
        public int Last6mo { get; set; }
        public int Last12mo { get; set; }
        /// Companies with reports. How many companies tag it is never read: no screen shows a count of tags.
        public int CompanyCount { get; set; }
        public string? LastOn { get; set; }
        /// `YYYY-MM` and how many reports, oldest first.
        public List<(string Month, int N)> Months { get; set; } = [];
        public List<CompanyFact> Companies { get; set; } = [];
        public bool IsEmpty => Total == 0 && Companies.Count == 0;

        public bool Equals(QuestionFacts? other) =>
            other is not null && Total == other.Total && Last6mo == other.Last6mo && Companies.SequenceEqual(other.Companies) && Months.SequenceEqual(other.Months);

        public override int GetHashCode() => HashCode.Combine(Total, Last6mo, Companies.Count, Months.Count);
    }

    public sealed record CompanyFact(string Id, string Name, int Total, int Last6mo, int Last12mo, string? LastOn, bool Tagged, string? TagBand)
    {
        public string Id { get; set; } = Id;
        public string Name { get; set; } = Name;
        public int Total { get; set; } = Total;
        public int Last6mo { get; set; } = Last6mo;
        public int Last12mo { get; set; } = Last12mo;
        public string? LastOn { get; set; } = LastOn;
        /// A company known to ask it. It adds nothing to any count above.
        public bool Tagged { get; set; } = Tagged;
        public string? TagBand { get; set; } = TagBand;
        /// Reports in each month, from the question's sightings; empty when none are kept by month.
        public Dictionary<string, int> Months { get; set; } = [];

        public bool Equals(CompanyFact? other) =>
            other is not null && Id == other.Id && Name == other.Name && Total == other.Total && Last6mo == other.Last6mo && Last12mo == other.Last12mo
            && LastOn == other.LastOn && Tagged == other.Tagged && TagBand == other.TagBand
            && Months.Count == other.Months.Count && Months.All(m => other.Months.TryGetValue(m.Key, out var n) && n == m.Value);

        public override int GetHashCode() => HashCode.Combine(Id, Total);
    }

    public QuestionFacts? Facts(string id)
    {
        if (Db() is not { } db || Rid(id) is not { } rid) return null;
        var facts = new QuestionFacts();
        try
        {
            db.ForEachRow("SELECT n_all, n_90d, n_6mo, n_12mo, companies, last_on, months FROM q_stats WHERE rid = ?", [new SQLValue.Int(rid)], row =>
            {
                facts.Total = row.Int(0); facts.Last90d = row.Int(1); facts.Last6mo = row.Int(2); facts.Last12mo = row.Int(3);
                facts.CompanyCount = row.Int(4); facts.LastOn = row.OptionalText(5);
                facts.Months = row.Text(6).Split(',', StringSplitOptions.RemoveEmptyEntries).Select(part =>
                {
                    var pair = part.Split(':', StringSplitOptions.RemoveEmptyEntries);
                    return pair.Length == 2 ? (pair[0], int.TryParse(pair[1], out var n) ? n : 0) : ((string, int)?)null;
                }).OfType<(string, int)>().ToList();
            });
        }
        catch { }
        const string sql = "SELECT c.id, c.name, qc.n_all, qc.n_6mo, qc.n_12mo, qc.last_on, qc.tag, qc.tag_band FROM qc JOIN company c ON c.cid = qc.cid WHERE qc.rid = ? ORDER BY qc.score DESC, c.name";
        try
        {
            db.ForEachRow(sql, [new SQLValue.Int(rid)], row => facts.Companies.Add(new CompanyFact(
                row.Text(0), row.Text(1), row.Int(2), row.Int(3), row.Int(4), row.OptionalText(5), row.Int(6) == 1, row.OptionalText(7))));
        }
        catch { }
        // Each company's months, counted from the sightings: the split the month marks on the Asked at tab are drawn from.
        var byCompany = new Dictionary<string, Dictionary<string, int>>();
        const string monthly = "SELECT c.id, substr(s.on_date, 1, 7), count(*) FROM sighting s JOIN company c ON c.cid = s.cid WHERE s.rid = ? GROUP BY s.cid, substr(s.on_date, 1, 7)";
        try
        {
            db.ForEachRow(monthly, [new SQLValue.Int(rid)], row =>
            {
                if (!byCompany.TryGetValue(row.Text(0), out var months)) byCompany[row.Text(0)] = months = [];
                months[row.Text(1)] = row.Int(2);
            });
        }
        catch { }
        foreach (var company in facts.Companies) company.Months = byCompany.GetValueOrDefault(company.Id) ?? [];
        return facts;
    }

    /// One report of a question: a month, or for a post a day.
    public sealed record SightingRow(
        string Company, string CompanyName, string On, string? Stage = null, string? Family = null, string? Band = null, int? PostID = null,
        string? Variant = null, string? Location = null, bool PostKept = false)
    {
        public string Company { get; set; } = Company;
        public string CompanyName { get; set; } = CompanyName;
        public string On { get; set; } = On;
        public string? Stage { get; set; } = Stage;
        public string? Family { get; set; } = Family;
        public string? Band { get; set; } = Band;
        /// The post it came from, if it came from one.
        public int? PostID { get; set; } = PostID;
        public string? Variant { get; set; } = Variant;
        public string? Location { get; set; } = Location;
        /// The post is in the catalog to be read: the feed keeps only the newest, and an older post's sightings stay.
        public bool PostKept { get; set; } = PostKept;
    }

    public List<SightingRow> Sightings(string id, int limit = 200)
    {
        if (Db() is not { } db || Rid(id) is not { } rid) return [];
        var rows = new List<SightingRow>();
        var kept = db.TableExists("post") ? "EXISTS (SELECT 1 FROM post p WHERE p.post_id = s.post_id)" : "0";
        var sql = $"SELECT c.id, c.name, s.on_date, s.stage, s.family, s.band, s.post_id, s.variant, s.location, {kept} FROM sighting s JOIN company c ON c.cid = s.cid WHERE s.rid = ? ORDER BY s.on_date DESC LIMIT ?";
        try
        {
            db.ForEachRow(sql, [new SQLValue.Int(rid), SQLValue.I(limit)], row => rows.Add(new SightingRow(
                row.Text(0), row.Text(1), row.Text(2), row.OptionalText(3), row.OptionalText(4), row.OptionalText(5),
                row.OptionalInt(6), row.OptionalText(7), row.OptionalText(8), row.Int(9) != 0)));
        }
        catch { }
        return rows;
    }

    /// A company's questions, most asked first, with how often.
    public List<(string Id, int Times, string? LastOn, bool Tagged)> Questions(string of, int limit = 500)
    {
        if (Db() is not { } db) return [];
        var rows = new List<(string Id, int Times, string? LastOn, bool Tagged)>();
        const string sql = "SELECT q.id, qc.n_all, qc.last_on, qc.tag FROM qc JOIN question q ON q.rid = qc.rid WHERE qc.cid = (SELECT cid FROM company WHERE id = ?) ORDER BY qc.score DESC, q.title LIMIT ?";
        try
        {
            db.ForEachRow(sql, [SQLValue.T(of), SQLValue.I(limit)], row => rows.Add((row.Text(0), row.Int(1), row.OptionalText(2), row.Int(3) == 1)));
        }
        catch { }
        return rows;
    }

    // Pages and dossiers

    /// The question's page as published, without hidden tests.
    public byte[]? Page(string id)
    {
        if (Db() is not { } db || Rid(id) is not { } rid) return null;
        try { return db.Scalar("SELECT page FROM question_page WHERE rid = ?", new SQLValue.Int(rid)).BlobValue; } catch { return null; }
    }

    /// The hash of the question's hidden tests in `core`, and their size on the wire; null for a question with none.
    public (string Hash, int Bytes)? TestsFile(string id)
    {
        if (Db() is not { } db) return null;
        (string, int)? found = null;
        try { db.ForEachRow("SELECT tests_hash, tests_bytes FROM question WHERE id = ? AND tests_hash IS NOT NULL", [SQLValue.T(id)], row => found = (row.Text(0), row.Int(1))); } catch { }
        return found;
    }

    /// The hash of what a Codebase question holds back (its planted bugs, explain keys and reference) and its size on the wire; null for a
    /// question with none.
    public (string Hash, int Bytes)? HeldFile(string id)
    {
        if (Db() is not { } db) return null;
        (string, int)? found = null;
        try { db.ForEachRow("SELECT held_hash, held_bytes FROM question WHERE id = ? AND held_hash IS NOT NULL", [SQLValue.T(id)], row => found = (row.Text(0), row.Int(1))); } catch { }
        return found;
    }

    /// The page with its hidden tests put back where the question file had them, ready for `CatalogQuestion`.
    public static byte[] Joined(byte[] page, byte[]? hiddenTests)
    {
        if (JsonNode.Parse(page) is not JsonObject root) return page;
        // A page with tests carries the examples only; with no hidden tests on this machine yet the question reads (and Run works on its
        // examples), and Submit says it needs one download.
        if (root["tests"] is not JsonObject tests) return page;
        tests["hidden"] = hiddenTests is null ? new JsonArray() : JsonNode.Parse(hiddenTests);
        return Encoding.UTF8.GetBytes(root.ToJsonString());
    }
}
