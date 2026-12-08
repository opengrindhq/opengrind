using System.Text;

namespace OpenGrind.Data;

/// user.db's schema: what a new file is made from, and the steps that bring an older file up to it.
/// The schema only grows, so every step is additive, and `SchemaGuard` refuses one that isn't.
public sealed record UserSchema(int Version, string CreateSQL, Dictionary<int, List<string>>? Steps = null)
{
    public const int ApplicationID = 1330074963;

    /// The schema number this build writes.
    public int Version { get; set; } = Version;
    /// `formats/user.sql` at this version: every table, with the PRAGMAs that name the file.
    public string CreateSQL { get; set; } = CreateSQL;
    /// `Steps[n]` brings a file at version n to n + 1. Version 1 is the first release; there is no step below it.
    public Dictionary<int, List<string>> Steps { get; set; } = Steps ?? [];

    /// The schema this build carries. Add a step to `ReleasedSteps` whenever `formats/user.sql` grows.
    public static UserSchema Bundled()
    {
        var sql = DataResources.Format("user.sql");
        var version = VersionLine(sql) ?? throw new DataError.SchemaUnreadable("user.sql has no user_version");
        return new UserSchema(version, sql, ReleasedSteps);
    }

    /// Steps from each version to the next.
    internal static readonly Dictionary<int, List<string>> ReleasedSteps = new()
    {
        [1] = ["ALTER TABLE attempt ADD COLUMN format TEXT"],
        [2] = ["CREATE TABLE custom_test (question_id TEXT PRIMARY KEY, tests TEXT NOT NULL CHECK (json_valid(tests)), at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z')) STRICT, WITHOUT ROWID"],
        [3] = ["CREATE TABLE story_draft (kind TEXT NOT NULL, target TEXT NOT NULL, title TEXT NOT NULL DEFAULT '', situation TEXT NOT NULL DEFAULT '', action TEXT NOT NULL DEFAULT '', result TEXT NOT NULL DEFAULT '', at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z'), PRIMARY KEY (kind, target)) STRICT, WITHOUT ROWID"],
    };

    internal static int? VersionLine(string sql)
    {
        foreach (var line in sql.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var trimmed = line.Trim(' ', '\t');
            if (trimmed.StartsWith("PRAGMA user_version", StringComparison.Ordinal))
            {
                var digits = new string(trimmed.SkipWhile(c => !char.IsDigit(c)).TakeWhile(char.IsDigit).ToArray());
                return int.TryParse(digits, out var n) ? n : null;
            }
        }
        return null;
    }

    /// A step list that reaches `Version` from `from`, or null if one is missing.
    internal List<(int From, List<string> Statements)>? Path(int from)
    {
        var result = new List<(int, List<string>)>();
        var current = from;
        while (current < Version)
        {
            if (!Steps.TryGetValue(current, out var statements)) return null;
            result.Add((current, statements));
            current += 1;
        }
        return result;
    }

    /// An empty database made from the full schema.
    internal SQLiteDatabase MakeEmpty()
    {
        var db = SQLiteDatabase.InMemory();
        db.ExecuteScript(CreateSQL);
        return db;
    }
}

/// Decides whether a schema change only adds: new tables, new indexes, and new columns that are empty by default.
/// Works on two databases, so it checks what a migration actually did, not what it meant to do.
public static class SchemaGuard
{
    /// Why `new` is not an additive change from `old`; empty when it is.
    public static List<string> AdditiveProblems(SQLiteDatabase old, SQLiteDatabase @new)
    {
        var problems = new List<string>();
        Dictionary<string, string> oldTables = Tables(old), newTables = Tables(@new);
        foreach (var (name, oldSQL) in oldTables.OrderBy(p => p.Key, StringComparer.Ordinal))
        {
            if (!newTables.TryGetValue(name, out var newSQL)) { problems.Add($"table {name} was removed or renamed"); continue; }
            problems.AddRange(TableProblems(name, oldSQL, newSQL));
        }
        // A step may add tables, columns and indexes. A trigger or a view is code that runs on a person's rows.
        HashSet<string> oldCode = CodeObjects(old), newCode = CodeObjects(@new);
        foreach (var name in newCode.Except(oldCode).Order(StringComparer.Ordinal))
            problems.Add($"{name} is a trigger or view; an upgrade may only add tables, columns and indexes");
        Dictionary<string, string> oldIndexes = Indexes(old), newIndexes = Indexes(@new);
        foreach (var (name, sql) in oldIndexes.OrderBy(p => p.Key, StringComparer.Ordinal))
        {
            if (!newIndexes.TryGetValue(name, out var now)) { problems.Add($"index {name} was removed or renamed"); continue; }
            if (Normalise(now) != Normalise(sql)) problems.Add($"index {name} was changed");
        }
        foreach (var (name, sql) in newIndexes)
        {
            if (oldIndexes.ContainsKey(name) || !sql.ToUpperInvariant().Contains("UNIQUE")) continue;
            var on = sql.IndexOf(" ON ", StringComparison.Ordinal);
            string? table = on < 0 ? null : new string(sql[(on + 4)..].TakeWhile(c => char.IsLetterOrDigit(c) || c == '_').ToArray());
            if (table is not null && oldTables.ContainsKey(table)) problems.Add($"new unique index {name} on existing table {table} can fail on existing rows");
        }
        return problems;
    }

    /// What `fresh` has that `migrated` lacks: a table, or a column with another type, null rule, default or key.
    /// A file brought up by steps must end up with the schema a new file gets.
    public static List<string> DifferencesFromFresh(SQLiteDatabase migrated, SQLiteDatabase fresh)
    {
        var problems = new List<string>();
        if (migrated.ApplicationID != fresh.ApplicationID) problems.Add($"application_id is {migrated.ApplicationID}, not {fresh.ApplicationID}");
        Dictionary<string, string> freshTables = Tables(fresh), migratedTables = Tables(migrated);
        foreach (var table in fresh.TableNames())
        {
            if (!migrated.TableExists(table)) { problems.Add($"table {table} is missing"); continue; }
            var want = fresh.Columns(table).ToHashSet();
            var have = migrated.Columns(table).ToHashSet();
            foreach (var column in want.Except(have)) problems.Add($"{table}.{column.Name} is missing or differs");
            // The rules on a table (CHECKs, keys, options) as the fresh schema writes them, in any order.
            if (freshTables.TryGetValue(table, out var freshSQL) && migratedTables.TryGetValue(table, out var migratedSQL))
            {
                var (wantParts, wantTail) = Split(freshSQL);
                var (haveParts, haveTail) = Split(migratedSQL);
                foreach (var part in wantParts.ToHashSet().Except(haveParts)) problems.Add($"table {table}: {part} is missing or differs");
                if (wantTail != haveTail) problems.Add($"table {table}: its options differ");
            }
        }
        Dictionary<string, string> freshIndexes = Indexes(fresh), migratedIndexes = Indexes(migrated);
        foreach (var (name, sql) in freshIndexes)
        {
            if (!migratedIndexes.TryGetValue(name, out var have) || Normalise(have) != Normalise(sql)) problems.Add($"index {name} is missing or differs");
        }
        return problems;
    }

    // Parsing CREATE TABLE

    internal static Dictionary<string, string> Tables(SQLiteDatabase db)
    {
        var result = new Dictionary<string, string>();
        db.ForEachRow("SELECT name, sql FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%'", row => result[row.Text(0)] = row.Text(1));
        return result;
    }

    internal static HashSet<string> CodeObjects(SQLiteDatabase db) =>
        db.Query("SELECT type || ' ' || name FROM sqlite_master WHERE type IN ('trigger', 'view')").Select(r => r[0].TextValue).OfType<string>().ToHashSet();

    internal static Dictionary<string, string> Indexes(SQLiteDatabase db)
    {
        var result = new Dictionary<string, string>();
        db.ForEachRow("SELECT name, sql FROM sqlite_master WHERE type = 'index' AND sql IS NOT NULL", row => result[row.Text(0)] = row.Text(1));
        return result;
    }

    internal static readonly string[] ConstraintWords = ["PRIMARY KEY", "UNIQUE", "CHECK", "FOREIGN KEY", "CONSTRAINT"];

    internal static List<string> TableProblems(string name, string old, string @new)
    {
        var (oldParts, oldTail) = Split(old);
        var (newParts, newTail) = Split(@new);
        var problems = new List<string>();
        if (oldTail != newTail) problems.Add($"table {name}: its options changed ({oldTail} -> {newTail})");
        if (newParts.Count < oldParts.Count || !newParts.Take(oldParts.Count).SequenceEqual(oldParts))
            problems.Add($"table {name}: an existing column or rule was changed, moved or removed");
        foreach (var part in newParts.Skip(oldParts.Count))
        {
            var upper = part.ToUpperInvariant();
            if (ConstraintWords.Any(w => upper.StartsWith(w, StringComparison.Ordinal)))
                problems.Add($"table {name}: a new rule on existing rows ({part})");
            else if (upper.Contains(" PRIMARY KEY") || upper.Contains(" UNIQUE"))
                problems.Add($"table {name}: a new column can't be a key or unique ({part})");
            else if (upper.Contains(" NOT NULL") && !upper.Contains(" DEFAULT "))
                problems.Add($"table {name}: a new column must be able to be empty or have a default ({part})");
        }
        return problems;
    }

    /// The column and rule definitions of a CREATE TABLE, whitespace squeezed and comments gone, and the text after the closing
    /// parenthesis (STRICT, WITHOUT ROWID).
    internal static (List<string> Parts, string Tail) Split(string sql)
    {
        var text = StripComments(sql);
        var open = text.IndexOf('(');
        if (open < 0) return ([], Normalise(text));
        var depth = 0;
        var parts = new List<string>();
        var current = new StringBuilder();
        char? quote = null;
        var end = text.Length;
        for (var index = open; index < text.Length; index++)
        {
            var ch = text[index];
            if (quote is { } q)
            {
                current.Append(ch);
                if (ch == q) quote = null;
            }
            else if (ch is '\'' or '"' or '`')
            {
                quote = ch;
                current.Append(ch);
            }
            else if (ch == '(')
            {
                depth += 1;
                if (depth > 1) current.Append(ch);
            }
            else if (ch == ')')
            {
                depth -= 1;
                if (depth == 0) { end = index + 1; break; }
                current.Append(ch);
            }
            else if (ch == ',' && depth == 1)
            {
                parts.Add(Normalise(current.ToString()));
                current.Clear();
            }
            else
            {
                current.Append(ch);
            }
        }
        if (Normalise(current.ToString()).Length > 0) parts.Add(Normalise(current.ToString()));
        return (parts, Normalise(text[end..]));
    }

    internal static string StripComments(string sql)
    {
        var output = new StringBuilder();
        char? quote = null;
        char? previous = null;
        for (var i = 0; i < sql.Length; i++)
        {
            var ch = sql[i];
            if (quote is { } q)
            {
                output.Append(ch);
                if (ch == q) quote = null;
            }
            else if (ch is '\'' or '"' or '`')
            {
                quote = ch;
                output.Append(ch);
            }
            else if (ch == '-' && previous == '-')
            {
                output.Length -= 1;
                while (i + 1 < sql.Length && sql[++i] != '\n') { }
                output.Append('\n');
                previous = null;
                continue;
            }
            else
            {
                output.Append(ch);
            }
            previous = ch;
        }
        return output.ToString();
    }

    internal static string Normalise(string text) =>
        string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
