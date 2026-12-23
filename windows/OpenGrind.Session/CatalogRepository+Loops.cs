using System.Text.Json;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// What to expect at a company: its ladder, the Loop page for a role and level, and the lists made for it. Every
/// figure here is a count or a share of real reports; a contributed page carries none, and the rank score is never read.
public sealed partial class CatalogRepository
{
    /// One rung of a company's ladder: the role family and band it stands for, and what the company calls it.
    public sealed record Rung(string Family, string Band, string Label)
    {
        public string Id => Family + "/" + Band;
    }

    public sealed record Family(string Id, string Name);

    /// The role families a company has rungs or pages for, and each family's rungs from junior to senior.
    public List<(Family Family, List<Rung> Rungs)> Ladder(string company)
    {
        if (Db() is not { } db || !db.TableExists("ladder")) return [];
        var rows = new List<(Family, Rung)>();
        const string sql = """
            SELECT d.family, COALESCE(f.name, d.family), d.band, d.label FROM ladder d
            LEFT JOIN role_family f ON f.id = d.family LEFT JOIN level_band b ON b.id = d.band
            WHERE d.cid = (SELECT cid FROM company WHERE id = ?) ORDER BY COALESCE(f.sort, 99), COALESCE(b.sort, 99)
            """;
        try
        {
            db.ForEachRow(sql, [SQLValue.T(company)], row => rows.Add((new Family(row.Text(0), row.Text(1)), new Rung(row.Text(0), row.Text(2), row.Text(3)))));
        }
        catch { }
        // A family with Loop pages but no ladder rows still gets a place, its levels named by the taxonomy.
        const string paged = """
            SELECT DISTINCT l.family, COALESCE(f.name, l.family), l.band, COALESCE(b.name, l.band) FROM loop l
            LEFT JOIN role_family f ON f.id = l.family LEFT JOIN level_band b ON b.id = l.band
            WHERE l.cid = (SELECT cid FROM company WHERE id = ?) AND l.family IS NOT NULL ORDER BY COALESCE(f.sort, 99), COALESCE(b.sort, 99)
            """;
        var laddered = rows.Select(r => r.Item1.Id).ToHashSet();
        var extra = new List<(Family, Rung?)>();
        try
        {
            db.ForEachRow(paged, [SQLValue.T(company)], row =>
            {
                if (laddered.Contains(row.Text(0))) return;
                var family = new Family(row.Text(0), row.Text(1));
                extra.Add((family, row.OptionalText(2) is { } band ? new Rung(family.Id, band, row.Text(3)) : null));
            });
        }
        catch { }
        var order = new List<Family>();
        var rungs = new Dictionary<string, List<Rung>>();
        foreach (var (family, rung) in rows.Select(r => (r.Item1, (Rung?)r.Item2)).Concat(extra))
        {
            if (!rungs.ContainsKey(family.Id)) { order.Add(family); rungs[family.Id] = []; }
            if (rung is not null && !rungs[family.Id].Contains(rung)) rungs[family.Id].Add(rung);
        }
        return [.. order.Select(f => (f, rungs[f.Id]))];
    }

    /// A Loop page as the screen shows it.
    public sealed record LoopPage
    {
        public enum BasisType { Reports, Contributed }
        public enum ScopeType { Level, Family, Company }

        public string? Family { get; set; }
        public string? Band { get; set; }
        public BasisType Basis { get; set; }
        public string Label { get; set; } = "";
        /// Reports behind the figures, all time and recent; null on a contributed page.
        public int? Reports { get; set; }
        public int? RecentReports { get; set; }
        /// True below the solid tier (fewer than 20 reports).
        public bool IsEarly { get; set; }
        /// "Usually N rounds", when at least 5 whole loops say so.
        public double? Rounds { get; set; }
        /// What the figures come from: this level, the family's every level, or the whole company.
        public ScopeType Scope { get; set; }
        public string ChangedOn { get; set; } = "";
        public List<Stage> Stages { get; set; } = [];
        public List<Theme> Themes { get; set; } = [];
        /// The figures come from more than the level asked for: another key's page (the family's, the company's), or the level's own row widened
        /// because it had too few whole loops (its `Scope`).
        public bool IsWider { get; set; }

        public sealed record Stage(string Id, string Name, List<Round> Rounds);

        public sealed record Round
        {
            public string Kind { get; init; } = "";
            public string KindName { get; init; } = "";
            public string? Category { get; init; }
            public double? PerLoop { get; init; }
            public List<string> Also { get; init; } = [];
            /// Rounds people named: bar raiser, hiring manager. A count only on a counted page.
            public List<(string Name, int? N)> Named { get; init; } = [];
            public List<Question> Questions { get; init; } = [];
            public string Id => Kind;
        }

        public sealed record Question(string Id, string Title, int Level, string Category);

        public sealed record Theme(string Id, string Name, int N);
    }

    /// A round's kind in the category names the app uses. The catalog names the kinds itself.
    internal static string RoundKindName(string id, string catalogName) => id switch
    {
        "dsa" or "system-design" or "fundamentals" => HomeFile.Shared.NameOfCategory(id),
        "lld" => HomeFile.Shared.NameOfCategory("build"),
        _ => catalogName,
    };

    /// A track in the category name the app uses: Low-level design's only track is the whole category, written another way in the taxonomy.
    public static string ShownTrackName(string id, string catalogName) => id == "lld" ? HomeFile.Shared.NameOfCategory("build") : catalogName;

    /// The page for a role and level: the level's own, else the family's, else the company's. Computed beats contributed at the
    /// same key; nothing is borrowed from another company.
    public LoopPage? LoopPageFor(string company, string? family, string? band)
    {
        if (Db() is not { } db || !db.TableExists("loop")) return null;
        // Ids are 64-bit hashes: read and passed as long.
        var candidates = new List<(long Id, string? Family, string? Band, string Basis)>();
        try
        {
            db.ForEachRow("SELECT loop_id, family, band, basis FROM loop WHERE cid = (SELECT cid FROM company WHERE id = ?)", [SQLValue.T(company)],
                row => candidates.Add((row.Int64(0), row.OptionalText(1), row.OptionalText(2), row.Text(3))));
        }
        catch { }
        var keys = new (string? Family, string? Band)[] { (family, band), (family, null), (null, null) }.Where(key => key.Family is not null || key.Band is null).ToList();
        for (var index = 0; index < keys.Count; index++)
        {
            var key = keys[index];
            if (index > 0 && key == keys[index - 1]) continue;
            var here = candidates.Where(c => c.Family == key.Family && c.Band == key.Band).ToList();
            var pick = here.Cast<(long Id, string? Family, string? Band, string Basis)?>().FirstOrDefault(c => c!.Value.Basis == "reports") ?? here.Cast<(long Id, string? Family, string? Band, string Basis)?>().FirstOrDefault();
            if (pick is { } found && LoopPageById(found.Id, db) is { } page)
            {
                var otherKey = key.Family != family || key.Band != band;
                // A level's own row may carry its family's or company's figures (too few whole loops at the level).
                var widenedScope = (band is not null && page.Scope != LoopPage.ScopeType.Level) || (family is not null && band is null && page.Scope == LoopPage.ScopeType.Company);
                page.IsWider = otherKey || widenedScope;
                return page;
            }
        }
        return null;
    }

    internal LoopPage? LoopPageById(long id, SQLiteDatabase db)
    {
        LoopPage? page = null;
        try
        {
            db.ForEachRow("SELECT family, band, basis, label, n_reports, n_recent, confidence, rounds, scope, changed_on FROM loop WHERE loop_id = ?", [new SQLValue.Int(id)], row =>
                page = new LoopPage
                {
                    Family = row.OptionalText(0), Band = row.OptionalText(1),
                    Basis = row.Text(2) == "reports" ? LoopPage.BasisType.Reports : LoopPage.BasisType.Contributed,
                    Label = row.Text(3), Reports = row.OptionalInt(4), RecentReports = row.OptionalInt(5), IsEarly = row.OptionalInt(6) == 1,
                    Rounds = row.Value(7).RealValue,
                    Scope = row.Text(8) switch { "family" => LoopPage.ScopeType.Family, "company" => LoopPage.ScopeType.Company, _ => LoopPage.ScopeType.Level },
                    ChangedOn = row.Text(9),
                });
        }
        catch { }
        if (page is null) return null;
        var questions = new Dictionary<string, List<LoopPage.Question>>();
        const string questionSQL = """
            SELECT lq.stage, lq.kind, q.id, q.title, q.difficulty, q.category_id FROM loop_question lq JOIN question q ON q.rid = lq.rid
            WHERE lq.loop_id = ? ORDER BY COALESCE(lq.n, 0) DESC, q.title COLLATE NOCASE
            """;
        try
        {
            db.ForEachRow(questionSQL, [new SQLValue.Int(id)], row =>
            {
                var key = row.Text(0) + "/" + row.Text(1);
                if (!questions.TryGetValue(key, out var list)) questions[key] = list = [];
                list.Add(new LoopPage.Question(row.Text(2), row.Text(3), row.Int(4), row.Text(5)));
            });
        }
        catch { }
        var kindNames = new Dictionary<string, (string Name, string? Category)>();
        try { db.ForEachRow("SELECT id, name, category_id FROM round_kind", row => kindNames[row.Text(0)] = (RoundKindName(row.Text(0), row.Text(1)), row.OptionalText(2))); } catch { }
        var namedRounds = new Dictionary<string, string>();
        try { db.ForEachRow("SELECT id, name FROM named_round", row => namedRounds[row.Text(0)] = row.Text(1)); } catch { }
        var rounds = new Dictionary<string, List<LoopPage.Round>>();
        try
        {
            db.ForEachRow("SELECT stage, kind, per_loop, also, named FROM loop_round WHERE loop_id = ? ORDER BY stage, pos", [new SQLValue.Int(id)], row =>
            {
                string stage = row.Text(0), kind = row.Text(1);
                var also = StringArray(row.Text(3));
                var named = new List<(string Name, int? N)>();
                try
                {
                    using var document = JsonDocument.Parse(row.Text(4));
                    if (document.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in document.RootElement.EnumerateArray())
                        {
                            if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("id", out var idElement) || idElement.ValueKind != JsonValueKind.String) continue;
                            var named_id = idElement.GetString() ?? "";
                            int? n = item.TryGetProperty("n", out var nElement) && nElement.ValueKind == JsonValueKind.Number && nElement.TryGetInt32(out var value) ? value : null;
                            named.Add((namedRounds.GetValueOrDefault(named_id, named_id), n));
                        }
                    }
                }
                catch (JsonException) { }
                if (!rounds.TryGetValue(stage, out var list)) rounds[stage] = list = [];
                list.Add(new LoopPage.Round
                {
                    Kind = kind, KindName = kindNames.TryGetValue(kind, out var known) ? known.Name : kind, Category = kindNames.TryGetValue(kind, out var k2) ? k2.Category : null,
                    PerLoop = row.Value(2).RealValue, Also = [.. also.Select(a => kindNames.TryGetValue(a, out var name) ? name.Name : a)], Named = named,
                    Questions = questions.GetValueOrDefault(stage + "/" + kind) ?? [],
                });
            });
        }
        catch { }
        try
        {
            db.ForEachRow("SELECT s.stage, COALESCE(t.name, s.stage) FROM loop_stage s LEFT JOIN stage t ON t.id = s.stage WHERE s.loop_id = ? ORDER BY s.pos", [new SQLValue.Int(id)], row =>
                page.Stages.Add(new LoopPage.Stage(row.Text(0), row.Text(1), rounds.GetValueOrDefault(row.Text(0)) ?? [])));
        }
        catch { }
        try
        {
            db.ForEachRow("SELECT t.theme_id, COALESCE(h.name, t.theme_id), t.n FROM loop_theme t LEFT JOIN theme h ON h.id = t.theme_id WHERE t.loop_id = ? ORDER BY t.n DESC", [new SQLValue.Int(id)], row =>
                page.Themes.Add(new LoopPage.Theme(row.Text(0), row.Text(1), row.Int(2))));
        }
        catch { }
        return page;
    }

    private static List<string> StringArray(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Array) return [];
            return [.. document.RootElement.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString() ?? "")];
        }
        catch (JsonException) { return []; }
    }

    /// One question linked to a company, by its reports, a tag, or both.
    public sealed record CompanyQuestion
    {
        public string Id { get; init; } = "";
        public string Title { get; init; } = "";
        public int Level { get; init; }
        public string Category { get; init; } = "";
        public int Reports { get; init; }
        /// Reports at the level asked for, when the list is the level's.
        public int? LevelReports { get; init; }
        public string? LastOn { get; init; }
        public bool Tagged { get; init; }
        public string? TagWindow { get; init; }
        public string? TagBand { get; init; }
        public QuestionStatus Status { get; init; }
        /// How it is answered (`question.answer`), which with the category says whose page it opens on.
        public string Answer { get; init; } = "";
        /// The family of room it belongs in, as `CatalogEntry.Domain`.
        public string Domain => CatalogRepository.Domain(Category, Answer);
    }

    /// A company's questions in one category, the likeliest to come up first (the rank sorts and is never shown). With a family and band that
    /// reports name, the level's own questions (`qc_level`), the likeliest there first; otherwise every one the company is linked to. `AtLevel`
    /// says which. One read down an index, so a company linked to thousands reads only what shows.
    public (List<CompanyQuestion> Rows, bool AtLevel) CompanyQuestions(string company, string category, string? family = null, string? band = null, int? limit = 25)
    {
        CatalogReader reader;
        try { reader = Reader(); } catch { return ([], false); }
        var db = reader.Database;
        long cid;
        try { if (db.Scalar("SELECT cid FROM company WHERE id = ?", SQLValue.T(company)) is SQLValue.Int found) cid = found.Value; else return ([], false); }
        catch { return ([], false); }
        var status = reader.HasUser ? "COALESCE(us.status, 0)" : "0";
        var join = reader.HasUser ? "LEFT JOIN u.question_status us ON us.question_id = q.id" : "";
        var cap = limit is { } n ? $" LIMIT {n}" : "";
        var atLevel = false;
        try
        {
            if (family is not null && band is not null && db.TableExists("qc_level")
                && db.ScalarInt("SELECT count(*) FROM qc_level WHERE cid = ? AND family = ? AND band = ?", new SQLValue.Int(cid), SQLValue.T(family), SQLValue.T(band)) > 0) atLevel = true;
        }
        catch { }
        var sql = atLevel
            ? $"""
              SELECT q.id, q.title, q.difficulty, q.category_id, COALESCE(qc.n_all, 0), qc.last_on, COALESCE(qc.tag, 0), qc.tag_window, qc.tag_band, {status}, l.n, q.answer
              FROM qc_level l JOIN question q ON q.rid = l.rid LEFT JOIN qc ON qc.cid = l.cid AND qc.rid = l.rid {join}
              WHERE l.cid = ? AND l.family = ? AND l.band = ? AND q.category_id = ? ORDER BY l.score DESC, q.title{cap}
              """
            : $"""
              SELECT q.id, q.title, q.difficulty, q.category_id, qc.n_all, qc.last_on, qc.tag, qc.tag_window, qc.tag_band, {status}, NULL, q.answer
              FROM qc JOIN question q ON q.rid = qc.rid {join}
              WHERE qc.cid = ? AND q.category_id = ? ORDER BY qc.score DESC, q.title{cap}
              """;
        SQLValue[] args = atLevel ? [new SQLValue.Int(cid), SQLValue.T(family ?? ""), SQLValue.T(band ?? ""), SQLValue.T(category)] : [new SQLValue.Int(cid), SQLValue.T(category)];
        var rows = new List<CompanyQuestion>();
        try
        {
            db.ForEachRow(sql, args, row => rows.Add(new CompanyQuestion
            {
                Id = row.Text(0), Title = row.Text(1), Level = row.Int(2), Category = row.Text(3), Reports = row.Int(4), LevelReports = row.OptionalInt(10),
                LastOn = row.OptionalText(5), Tagged = row.Int(6) == 1, TagWindow = row.OptionalText(7), TagBand = row.OptionalText(8),
                Status = Statuses[Math.Max(0, Math.Min(3, row.Int(9)))], Answer = row.Text(11),
            }));
        }
        catch { }
        return (rows, atLevel);
    }

    /// How many questions a company is linked to in each category, for "Show all": the level's own when reports name it, as `CompanyQuestions`
    /// lists them, else every one linked by reports or tags.
    public Dictionary<string, int> CompanyQuestionCounts(string company, string? family = null, string? band = null)
    {
        var counts = new Dictionary<string, int>();
        if (Db() is not { } db) return counts;
        try
        {
            if (family is not null && band is not null && db.TableExists("qc_level"))
            {
                const string levelSQL = """
                    SELECT q.category_id, count(*) FROM qc_level l JOIN question q ON q.rid = l.rid
                    WHERE l.cid = (SELECT cid FROM company WHERE id = ?) AND l.family = ? AND l.band = ? GROUP BY q.category_id
                    """;
                db.ForEachRow(levelSQL, [SQLValue.T(company), SQLValue.T(family), SQLValue.T(band)], row => counts[row.Text(0)] = row.Int(1));
                if (counts.Count > 0) return counts;
            }
            const string sql = "SELECT q.category_id, count(*) FROM qc JOIN question q ON q.rid = qc.rid WHERE qc.cid = (SELECT cid FROM company WHERE id = ?) GROUP BY q.category_id";
            db.ForEachRow(sql, [SQLValue.T(company)], row => counts[row.Text(0)] = row.Int(1));
        }
        catch { }
        return counts;
    }
}
