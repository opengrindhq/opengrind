using System.Text.Json;

namespace OpenGrind.Data;

/// How each shard is applied (`formats/shards.json`).
public sealed record ShardRules(Dictionary<string, ShardRules.Rule> Rules)
{
    public enum Mode { Replace, ReplaceBucket, EvidencePair, Delta }

    public sealed record Rule(Mode Mode, List<string> Tables);

    public const int Buckets = 64;
    public Dictionary<string, Rule> Rules { get; set; } = Rules;

    public static ShardRules Bundled() => Parse(System.Text.Encoding.UTF8.GetBytes(DataResources.Format("shards.json")));

    private static Mode? ParseMode(string? raw) => raw switch
    {
        "replace" => Mode.Replace,
        "replaceBucket" => Mode.ReplaceBucket,
        "evidencePair" => Mode.EvidencePair,
        "delta" => Mode.Delta,
        _ => null,
    };

    internal static ShardRules Parse(byte[] data)
    {
        JsonElement shards;
        try
        {
            using var document = JsonDocument.Parse(data);
            if (document.RootElement.ValueKind != JsonValueKind.Object || !document.RootElement.TryGetProperty("shards", out var found)
                || found.ValueKind != JsonValueKind.Object || found.EnumerateObject().Any(p => p.Value.ValueKind != JsonValueKind.Object))
                throw new DataError.SchemaUnreadable("shards.json");
            shards = found.Clone();
        }
        catch (JsonException) { throw new DataError.SchemaUnreadable("shards.json"); }
        var rules = new Dictionary<string, Rule>();
        foreach (var entry in shards.EnumerateObject())
        {
            var mode = entry.Value.TryGetProperty("mode", out var m) && m.ValueKind == JsonValueKind.String ? ParseMode(m.GetString()) : null;
            if (mode is null || !entry.Value.TryGetProperty("tables", out var t) || t.ValueKind != JsonValueKind.Array) continue;
            if (t.EnumerateArray().Any(x => x.ValueKind != JsonValueKind.String)) continue;
            rules[entry.Name] = new Rule(mode.Value, t.EnumerateArray().Select(x => x.GetString()!).ToList());
        }
        return new ShardRules(rules);
    }

    /// `content-37` is bucket 37 of `content-NN`.
    public static int? Bucket(string name)
    {
        if (!name.StartsWith("content-", StringComparison.Ordinal)) return null;
        var rest = name[8..];
        // Swift's Int(_:) takes an optional sign and digits only.
        if (rest.Length == 0 || !int.TryParse(rest, System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out var n)) return null;
        return n is >= 0 and < Buckets ? n : null;
    }

    public static string ContentName(int bucket) => $"content-{bucket:00}";

    /// The rule for a shard name, or null for a name this build doesn't know (it ignores those).
    public Rule? RuleFor(string name)
    {
        if (Bucket(name) is not null) return Rules.GetValueOrDefault("content-NN");
        return Rules.GetValueOrDefault(name);
    }
}

/// catalog.db's schema: `formats/catalog.sql`.
public sealed record CatalogSchema(int Version, string CreateSQL)
{
    public static CatalogSchema Bundled()
    {
        var sql = DataResources.Format("catalog.sql");
        var version = UserSchema.VersionLine(sql) ?? throw new DataError.SchemaUnreadable("catalog.sql has no user_version");
        return new CatalogSchema(version, sql);
    }

    public const int ApplicationID = 1330070348;
}

/// One shard, decompressed to a SQLite file and checked against the pointer.
public sealed record ShardFile(string Name, string Hash, string File);

public abstract class ApplyError(string message) : Exception(message)
{
    public sealed class SchemaMismatch(string shard, int fileVersion, int appVersion)
        : ApplyError($"Shard {shard} is for data format {fileVersion}, and this app reads {appVersion}.")
    {
        public string Shard { get; } = shard;
        public int FileVersion { get; } = fileVersion;
        public int AppVersion { get; } = appVersion;
    }

    public sealed class MissingPart(string what) : ApplyError($"A shard is missing {what}.")
    {
        public string What { get; } = what;
    }
}

/// Puts shards into catalog.db, all in one transaction, so a reader sees the old data or the new and never a mix.
public sealed record ShardApplier(ShardRules Rules, int SchemaVersion, Func<DateTimeOffset>? Now = null)
{
    public Func<DateTimeOffset> Clock => Now ?? (() => DateTimeOffset.UtcNow);

    /// `shards` holds each shard to apply. For evidence, give the full shard and the delta together (or the full shard alone to
    /// clear the delta), whenever either changed. `scratch` is a folder for the merged content shards.
    public void Apply(List<ShardFile> shards, SQLiteDatabase db, string scratch)
    {
        foreach (var shard in shards)
        {
            var probe = new SQLiteDatabase(shard.File, readOnly: true);
            var version = probe.UserVersion;
            probe.Close();
            if (version != SchemaVersion) throw new ApplyError.SchemaMismatch(shard.Name, version, SchemaVersion);
        }
        var content = shards.Where(s => ShardRules.Bucket(s.Name) is not null).ToList();
        // Core first, and the evidence delta after the full evidence it applies to.
        static int Order(string name) => name == "core" ? 0 : name == "evidence" ? 8 : name == "evidence-delta" ? 9 : 5;
        var others = shards.Where(s => ShardRules.Bucket(s.Name) is null && Rules.RuleFor(s.Name) is not null)
            .OrderBy(s => Order(s.Name)).ThenBy(s => s.Name, StringComparer.Ordinal).ToList();
        var attached = new List<(string Alias, ShardFile Shard)>();
        string? mergedFile = null;
        try
        {
            for (var index = 0; index < others.Count; index++)
            {
                var alias = $"sh{index}";
                db.Execute($"ATTACH DATABASE ? AS {alias}", new SQLValue.Text(others[index].File));
                attached.Add((alias, others[index]));
            }
            if (content.Count > 0)
            {
                // Up to 64 content shards can't all be attached (SQLite allows 10), so they are merged into one file first.
                var merged = System.IO.Path.Combine(scratch, $"content-{Guid.NewGuid().ToString().ToUpperInvariant()}.db");
                Directory.CreateDirectory(scratch);
                MergeContent(content, merged);
                mergedFile = merged;
                db.Execute("ATTACH DATABASE ? AS content", new SQLValue.Text(merged));
                attached.Add(("content", new ShardFile("content", "", merged)));
            }
            db.Transaction(() =>
            {
                foreach (var (alias, shard) in attached)
                {
                    if (alias == "content") continue;
                    if (Rules.RuleFor(shard.Name) is not { } rule) continue;
                    switch (rule.Mode)
                    {
                        case ShardRules.Mode.Replace or ShardRules.Mode.EvidencePair: ReplaceAll(rule.Tables, alias, db); break;
                        case ShardRules.Mode.Delta: ApplyDelta(rule.Tables, alias, db); break;
                        case ShardRules.Mode.ReplaceBucket: break;
                    }
                }
                if (attached.Any(a => a.Alias == "content") && Rules.Rules.TryGetValue("content-NN", out var contentRule))
                {
                    db.Execute($"DELETE FROM main.question_page WHERE rid % {ShardRules.Buckets} IN (SELECT n FROM content.bucket)");
                    Copy(contentRule.Tables, "content", db);
                }
                // A new core changes what search finds.
                if (others.Any(s => s.Name == "core"))
                {
                    if (db.TableExists("question_fts")) db.Execute("INSERT INTO question_fts(question_fts) VALUES ('rebuild')");
                    if (db.TableExists("company_fts")) db.Execute("INSERT INTO company_fts(company_fts) VALUES ('rebuild')");
                }
                // The check runs before COMMIT: a file that fails it is rolled back and the last good data stays.
                if (db.QuickCheck() is { } problem) throw new ApplyError.MissingPart($"a sound catalog.db ({problem})");
                var stamp = UserTime.String(Clock());
                foreach (var shard in shards)
                {
                    if (Rules.RuleFor(shard.Name) is null) continue;
                    db.Execute("INSERT OR REPLACE INTO shard_state VALUES (?, ?, ?)", new SQLValue.Text(shard.Name), new SQLValue.Text(shard.Hash), new SQLValue.Text(stamp));
                }
                // The full evidence shard alone means there is no delta any more.
                if (shards.Any(s => s.Name == "evidence") && !shards.Any(s => s.Name == "evidence-delta"))
                    db.Execute("DELETE FROM shard_state WHERE name = 'evidence-delta'");
            });
        }
        finally
        {
            foreach (var (alias, _) in attached)
            {
                try { db.Execute($"DETACH DATABASE {alias}"); } catch { }
            }
            if (mergedFile is not null)
            {
                try { System.IO.File.Delete(mergedFile); } catch { }
            }
        }
    }

    // Pieces

    private static void MergeContent(List<ShardFile> shards, string file)
    {
        var merged = new SQLiteDatabase(file, create: true);
        try
        {
            merged.ExecuteScript("CREATE TABLE question_page (rid INTEGER PRIMARY KEY, page BLOB NOT NULL); CREATE TABLE bucket (n INTEGER PRIMARY KEY);");
            foreach (var shard in shards)
            {
                if (ShardRules.Bucket(shard.Name) is not { } bucket) continue;
                merged.Execute("ATTACH DATABASE ? AS one", new SQLValue.Text(shard.File));
                try
                {
                    merged.Execute("INSERT INTO question_page SELECT rid, page FROM one.question_page");
                    merged.Execute("INSERT OR IGNORE INTO bucket VALUES (?)", SQLValue.I(bucket));
                }
                catch
                {
                    try { merged.Execute("DETACH DATABASE one"); } catch { }
                    throw;
                }
                merged.Execute("DETACH DATABASE one");
            }
        }
        finally { merged.Close(); }
    }

    /// The columns a table has in both the app's catalog.db and the shard: a column the app doesn't know is skipped, and one the
    /// shard lacks takes its default. A table either lacks is left alone.
    private static List<string>? CommonColumns(string table, string alias, SQLiteDatabase db)
    {
        if (!db.TableExists(table) || !db.TableExists(table, alias)) return null;
        var mine = db.Columns(table).Where(c => !c.Hidden).Select(c => c.Name).ToList();
        var theirs = db.Columns(table, alias).Where(c => !c.Hidden).Select(c => c.Name).ToHashSet();
        var both = mine.Where(theirs.Contains).ToList();
        return both.Count == 0 ? null : both;
    }

    private static void Copy(List<string> tables, string alias, SQLiteDatabase db)
    {
        foreach (var table in tables)
        {
            if (CommonColumns(table, alias, db) is not { } columns) continue;
            var list = string.Join(", ", columns.Select(c => $"\"{c}\""));
            db.Execute($"INSERT INTO main.\"{table}\" ({list}) SELECT {list} FROM {alias}.\"{table}\"");
        }
    }

    private static void ReplaceAll(List<string> tables, string alias, SQLiteDatabase db)
    {
        foreach (var table in tables)
        {
            if (CommonColumns(table, alias, db) is not null) db.Execute($"DELETE FROM main.\"{table}\"");
        }
        Copy(tables, alias, db);
    }

    /// For each rid in the delta's `_changed(rid)`: that question's rows go and the delta's come. `c_stats` is replaced whole.
    private static void ApplyDelta(List<string> tables, string alias, SQLiteDatabase db)
    {
        if (!db.TableExists("_changed", alias)) throw new ApplyError.MissingPart("_changed");
        foreach (var table in tables)
        {
            if (CommonColumns(table, alias, db) is not { } columns) continue;
            if (columns.Contains("rid"))
                db.Execute($"DELETE FROM main.\"{table}\" WHERE rid IN (SELECT rid FROM {alias}._changed)");
            else
                db.Execute($"DELETE FROM main.\"{table}\"");
            var list = string.Join(", ", columns.Select(c => $"\"{c}\""));
            db.Execute($"INSERT INTO main.\"{table}\" ({list}) SELECT {list} FROM {alias}.\"{table}\"");
        }
    }
}
