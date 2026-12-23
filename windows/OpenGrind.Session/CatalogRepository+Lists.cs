// Ported in part: the lists, company rules, the lists holding a question, one list with its items, System Design's listings and index,
// and the page readers. Missing: companyMembers, companyList(for:) and the feed's posts (posts, postCount, post(id:)), which need
// RoundWords and PostBody.
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Dossier;

namespace OpenGrind.Session;

public sealed partial class CatalogRepository
{
    // Lists

    internal static CatalogLists.Kind ListKind(string kind) => kind switch
    {
        "company" => CatalogLists.Kind.Company,
        "loop-plan" => CatalogLists.Kind.Plan,
        "category" => CatalogLists.Kind.Classic,
        _ => CatalogLists.Kind.Path,
    };

    /// The lists in the `lists` shard, without their items.
    public List<CatalogLists.List> Lists()
    {
        if (Db() is not { } db || !db.TableExists("list")) return [];
        var lists = new List<CatalogLists.List>();
        try
        {
            db.ForEachRow("SELECT id, name, kind, description, category_id FROM list ORDER BY kind, name COLLATE NOCASE", row =>
            {
                var (name, about) = ShownList(row.Text(0), row.Text(1), row.Text(3));
                lists.Add(new CatalogLists.List(row.Text(0), name, ListKind(row.Text(2)), about, Category: row.OptionalText(4)));
            });
        }
        catch { }
        return lists;
    }

    /// A catalog list's name and what its page says, in the app's words (`HomeFile.Lists`).
    internal static (string Name, string About) ShownList(string id, string name, string description) =>
        (HomeFile.Shared.NameOfList(id, name), HomeFile.Shared.Lists.GetValueOrDefault(id)?.About ?? description);

    /// The company a company list was built for, and how many questions it holds.
    internal CatalogLists.Rule? CompanyRule(string listID)
    {
        if (Db() is not { } db || !db.TableExists("list")) return null;
        try
        {
            var rows = db.Query("SELECT c.id, l.n FROM list l JOIN company c ON c.cid = l.cid WHERE l.id = ? AND l.kind = 'company'", SQLValue.T(listID));
            if (rows.Count == 0 || rows[0][0].TextValue is not { } company) return null;
            return new CatalogLists.Rule(company, EvidenceWindow.Months12.Id, rows[0][1].IntValue ?? 0, null);
        }
        catch { return null; }
    }

    /// `lists(containing:)` in Swift: the lists (not yours) that hold a question, with the group it sits in.
    public List<(string ListID, string? Group)> Lists(string containing)
    {
        if (Db() is not { } db || !db.TableExists("list_item")) return [];
        var found = new List<(string ListID, string? Group)>();
        const string sql = "SELECT l.id, g.name FROM list_item i JOIN list l ON l.lid = i.lid JOIN question q ON q.rid = i.rid LEFT JOIN list_group g ON g.gid = i.gid WHERE q.id = ? ORDER BY l.name";
        try { db.ForEachRow(sql, [SQLValue.T(containing)], row => found.Add((row.Text(0), row.OptionalText(1)))); } catch { }
        return found;
    }

    /// A list with its groups and items (question ids, with their tier).
    public CatalogLists.List? List(string id)
    {
        if (Db() is not { } db || !db.TableExists("list")) return null;
        try
        {
            var heads = db.Query("SELECT lid, id, name, kind, description, category_id FROM list WHERE id = ?", SQLValue.T(id));
            if (heads.Count == 0 || heads[0][0] is not SQLValue.Int { Value: var lid }) return null;
            var head = heads[0];
            // Ids are 64-bit hashes: read and passed as long.
            static long? Long(SQLRow row, int i) => row.Value(i) is SQLValue.Int v ? v.Value : null;
            var groups = new Dictionary<long, (string Name, long? Parent, int Pos)>();
            db.ForEachRow("SELECT gid, parent, pos, name FROM list_group WHERE lid = ?", [new SQLValue.Int(lid)], row =>
                groups[row.Int64(0)] = (row.Text(3), Long(row, 1), row.Int(2)));
            var itemsByGroup = new Dictionary<long, List<CatalogLists.Item>>();
            var topItems = new List<CatalogLists.Item>();
            db.ForEachRow("SELECT q.id, i.gid, i.tier FROM list_item i JOIN question q ON q.rid = i.rid WHERE i.lid = ? ORDER BY i.pos", [new SQLValue.Int(lid)], row =>
            {
                var item = new CatalogLists.Item(row.Text(0), row.Int(2) == 2 ? CatalogLists.Tier.Stretch : null);
                if (Long(row, 1) is { } gid)
                {
                    if (!itemsByGroup.TryGetValue(gid, out var items)) itemsByGroup[gid] = items = [];
                    items.Add(item);
                }
                else topItems.Add(item);
            });
            List<CatalogLists.Group> Build(long? parent) =>
                [.. groups.Where(g => g.Value.Parent == parent).OrderBy(g => g.Value.Pos).Select(g =>
                {
                    var children = Build(g.Key);
                    return new CatalogLists.Group(g.Value.Name, itemsByGroup.GetValueOrDefault(g.Key), children.Count == 0 ? null : children);
                })];
            var top = Build(null);
            var (name, about) = ShownList(id, head[2].TextValue ?? id, head[4].TextValue ?? "");
            return new CatalogLists.List(
                head[1].TextValue ?? id, name, ListKind(head[3].TextValue ?? ""), about,
                top.Count == 0 ? null : top, topItems.Count == 0 ? null : topItems, CompanyRule(id), head[5].TextValue);
        }
        catch { return null; }
    }

    // System design

    /// The design questions as the System Design list shows them: one row each, grouped by track and topic.
    public List<SystemDesignListing> SystemDesignListings()
    {
        if (Db() is not { } db) return [];
        var rows = new List<SystemDesignListing>();
        const string sql = """
            SELECT q.id, q.title, q.known_as, q.track_id, q.topic_id, q.difficulty, q.modes,
              COALESCE(json_type(p.page, '$.solution'), 'null') <> 'null'
            FROM question q LEFT JOIN question_page p ON p.rid = q.rid WHERE q.answer = 'design' OR q.category_id = 'system-design'
            ORDER BY q.difficulty, q.title COLLATE NOCASE
            """;
        SystemDesignDifficulty[] levels = [SystemDesignDifficulty.Easy, SystemDesignDifficulty.Medium, SystemDesignDifficulty.Hard, SystemDesignDifficulty.Expert];
        try
        {
            db.ForEachRow(sql, row =>
            {
                var level = levels[Math.Max(0, Math.Min(3, row.Int(5) - 1))];
                var bits = row.Int(6);
                rows.Add(new SystemDesignListing(
                    row.Text(0), row.Text(1), [.. row.Text(2).Split('\n', StringSplitOptions.RemoveEmptyEntries)], row.Text(3), row.Text(4),
                    level, row.Int(7) == 1, [.. (bits & 2) != 0 ? ["learn"] : Array.Empty<string>(), .. (bits & 4) != 0 ? ["interview"] : Array.Empty<string>()]));
            });
        }
        catch { }
        return rows;
    }
}

public sealed partial class CatalogRepository
{
    /// `systemDesignIndex()` in Swift; the name clashes with the type. System Design's tracks (with their topics as categories) and its
    /// listing, as the screens expect them.
    public SystemDesignIndex ReadSystemDesignIndex()
    {
        var listings = SystemDesignListings();
        if (Db() is not { } db) return new SystemDesignIndex([], listings);
        var tracks = new Dictionary<string, SystemDesignIndex.Track>();
        foreach (var track in listings.Select(l => l.Track).Distinct())
        {
            string name;
            try { name = db.ScalarText("SELECT name FROM track WHERE id = ?", SQLValue.T(track)) ?? track; } catch { name = track; }
            var categories = new Dictionary<string, string>();
            try { db.ForEachRow("SELECT id, name FROM topic WHERE track_id = ?", [SQLValue.T(track)], row => categories[row.Text(0)] = row.Text(1)); } catch { }
            tracks[track] = new SystemDesignIndex.Track(name, categories);
        }
        return new SystemDesignIndex(tracks, listings);
    }

    /// `systemDesignQuestion(id:)` in Swift: a design question's page, decoded.
    public SystemDesignQuestion SystemDesignQuestionFor(string id)
    {
        if (Page(id) is not { } page) throw new ProblemLibraryError.NotFound(id);
        try { return SystemDesignQuestion.Decode(page); }
        catch (Exception e) when (e is System.Text.Json.JsonException or NotSupportedException or InvalidOperationException)
        {
            throw new ProblemLibraryError.Unreadable(id, e.Message);
        }
    }

    /// `catalogQuestion(id:hiddenTests:)` in Swift: a coding or SQL question as published, with its hidden tests put back when they are
    /// given.
    public CatalogQuestion CatalogQuestionFor(string id, byte[]? hiddenTests)
    {
        if (Page(id) is not { } page) throw new ProblemLibraryError.NotFound(id);
        try { return CatalogQuestion.Decode(Joined(page, hiddenTests)); }
        catch (Exception e) when (e is System.Text.Json.JsonException or NotSupportedException or InvalidOperationException)
        {
            throw new ProblemLibraryError.Unreadable(id, e.Message);
        }
    }

    /// A Codebase question from its page, with its hidden tests when they are given.
    public CodebaseQuestion CodebaseQuestionFor(string id, byte[]? hiddenTests)
    {
        if (Page(id) is not { } page) throw new ProblemLibraryError.NotFound(id);
        try { return CodebasePage.Question(page, hiddenTests); }
        catch (Exception e)
        {
            throw new ProblemLibraryError.Unreadable(id, e.Message);
        }
    }

    // Feed

    /// The newest community posts (the feed shard keeps 300), as the screens show them.
    public List<Experience> Posts(int limit = 300)
    {
        if (Db() is not { } db || !db.TableExists("post")) return [];
        var posts = new List<Experience>();
        try { db.ForEachRow($"{PostSelect} ORDER BY p.posted_at DESC, p.post_id DESC LIMIT ?", [SQLValue.I(limit)], row => posts.Add(Post(row))); } catch { }
        foreach (var post in posts) post.Rounds = RoundsOf(post.Id, db);
        return posts;
    }

    /// A company's posts, newest first. The feed holds only the newest few hundred of all companies; a company's page reads its own.
    public List<Experience> Posts(string company, int limit)
    {
        if (Db() is not { } db || !db.TableExists("post")) return [];
        var posts = new List<Experience>();
        try
        {
            db.ForEachRow($"{PostSelect} WHERE c.id = ? ORDER BY p.posted_at DESC, p.post_id DESC LIMIT ?", [SQLValue.T(company), SQLValue.I(limit)], row => posts.Add(Post(row)));
        }
        catch { }
        foreach (var post in posts) post.Rounds = RoundsOf(post.Id, db);
        return posts;
    }

    public int PostCount(string company)
    {
        if (Db() is not { } db || !db.TableExists("post")) return 0;
        try { return db.ScalarInt("SELECT count(*) FROM post WHERE cid = (SELECT cid FROM company WHERE id = ?)", SQLValue.T(company)); } catch { return 0; }
    }

    /// One post, read on its own: a sighting may point at any post the catalog keeps, not only those the feed lists.
    public Experience? PostById(int id)
    {
        if (Db() is not { } db || !db.TableExists("post")) return null;
        Experience? found = null;
        try { db.ForEachRow($"{PostSelect} WHERE p.post_id = ?", [SQLValue.I(id)], row => found = Post(row)); } catch { }
        if (found is not null) found.Rounds = RoundsOf(id, db);
        return found;
    }

    private const string PostSelect =
        "SELECT p.post_id, COALESCE(c.id, ''), p.role, p.level, p.location, p.on_date, p.outcome, p.notes, p.name, p.helpful, p.posted_at FROM post p LEFT JOIN company c ON c.cid = p.cid";

    private static Experience Post(SQLRow row)
    {
        var on = row.OptionalText(5) ?? "";
        return new Experience(
            row.Int(0), row.Text(1), EvidenceDate.Parse(on) ?? DateTimeOffset.FromUnixTimeSeconds(0), on.Length > 7 ? "day" : "month",
            EvidenceDate.Parse(row.Text(10)) ?? DateTimeOffset.UtcNow, [], row.OptionalText(2), row.OptionalText(3), row.OptionalText(4), row.OptionalText(6),
            row.OptionalText(7), row.OptionalText(8), row.Int(9));
    }

    private static List<Experience.Round> RoundsOf(int post, SQLiteDatabase db)
    {
        var rounds = new List<Experience.Round>();
        try
        {
            db.ForEachRow("SELECT pos, stage, kind, minutes, notes FROM post_round WHERE post_id = ? ORDER BY pos", [SQLValue.I(post)], row =>
            {
                var stage = row.OptionalText(1);
                var kind = row.OptionalText(2) ?? "";
                rounds.Add(new Experience.Round(
                    row.Int(0) + 1, PostBody.LegacyKind(stage ?? "", kind), row.OptionalInt(3), row.OptionalText(4), null,
                    stage is { Length: > 0 } ? stage : null, RoundWords.CategoryForKind(kind)));
            });
            const string sql = "SELECT pq.pos, q.id, pq.title, pq.variant FROM post_question pq LEFT JOIN question q ON q.rid = pq.rid WHERE pq.post_id = ? ORDER BY pq.pos, pq.seq";
            db.ForEachRow(sql, [SQLValue.I(post)], row =>
            {
                var reference = new Experience.QuestionRef(row.OptionalText(1), row.OptionalText(2), null, row.OptionalText(3));
                if (rounds.FirstOrDefault(r => r.Position == row.Int(0) + 1) is { } at) at.Questions.Add(reference);
            });
        }
        catch { }
        return rounds;
    }
}
