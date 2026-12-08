using SQLitePCL;

namespace OpenGrind.Data;

/// One value in a SQLite cell.
public abstract record SQLValue
{
    public sealed record Null : SQLValue;
    public sealed record Int(long Value) : SQLValue;
    public sealed record Real(double Value) : SQLValue;
    public sealed record Text(string Value) : SQLValue;
    public sealed record Blob(byte[] Value) : SQLValue
    {
        public bool Equals(Blob? other) => other is not null && Value.AsSpan().SequenceEqual(other.Value);
        public override int GetHashCode() => Value.Length;
    }

    public static readonly SQLValue NullValue = new Null();

    /// Shorthands for binding values: `SQLValue.I(count)`, `SQLValue.T(name)`, `SQLValue.T(optionalName)`.
    public static SQLValue I(int value) => new Int(value);
    public static SQLValue I(int? value) => value is { } v ? new Int(v) : NullValue;
    public static SQLValue T(string? value) => value is not null ? new Text(value) : NullValue;
    public static SQLValue B(bool value) => new Int(value ? 1 : 0);

    public string? TextValue => this is Text t ? t.Value : null;
    public int? IntValue => this switch
    {
        Int i => (int)i.Value,
        Real r => (int)r.Value,
        _ => null,
    };
    public double? RealValue => this switch
    {
        Real r => r.Value,
        Int i => i.Value,
        _ => null,
    };
    public byte[]? BlobValue => this is Blob b ? b.Value : null;
    public bool IsNull => this is Null;
}

public sealed class SQLiteError(int code, string errorMessage, string sql) : Exception($"SQLite {code}: {errorMessage}")
{
    public int Code { get; } = code;
    /// SQLite's own message (Swift's `message`; `Message` is the whole description).
    public string ErrorMessage { get; } = errorMessage;
    public string Sql { get; } = sql;

    /// The file isn't a database, or is damaged beyond opening.
    public bool IsCorruption => Code == raw.SQLITE_CORRUPT || Code == raw.SQLITE_NOTADB;
    /// The disk is full.
    public bool IsFull => Code == raw.SQLITE_FULL;
}

/// A row while a query runs: values are read straight off the statement, so keep them, not the row.
public readonly struct SQLRow
{
    internal readonly sqlite3_stmt Statement;
    internal SQLRow(sqlite3_stmt statement) { Statement = statement; }

    public SQLValue Value(int index) => raw.sqlite3_column_type(Statement, index) switch
    {
        raw.SQLITE_INTEGER => new SQLValue.Int(raw.sqlite3_column_int64(Statement, index)),
        raw.SQLITE_FLOAT => new SQLValue.Real(raw.sqlite3_column_double(Statement, index)),
        raw.SQLITE_TEXT => new SQLValue.Text(raw.sqlite3_column_text(Statement, index).utf8_to_string() ?? ""),
        raw.SQLITE_BLOB => new SQLValue.Blob(raw.sqlite3_column_blob(Statement, index).ToArray()),
        _ => SQLValue.NullValue,
    };

    public int Int(int index) => (int)raw.sqlite3_column_int64(Statement, index);
    public long Int64(int index) => raw.sqlite3_column_int64(Statement, index);
    public double Double(int index) => raw.sqlite3_column_double(Statement, index);
    public string Text(int index) => raw.sqlite3_column_text(Statement, index).utf8_to_string() ?? "";
    public string? OptionalText(int index) => raw.sqlite3_column_type(Statement, index) == raw.SQLITE_NULL ? null : Text(index);
    public int? OptionalInt(int index) => raw.sqlite3_column_type(Statement, index) == raw.SQLITE_NULL ? null : Int(index);
    public byte[] Blob(int index) => Value(index).BlobValue ?? [];
    public int Count => raw.sqlite3_column_count(Statement);
}

/// A thin wrapper over SQLite (the build Microsoft.Data.Sqlite carries: STRICT tables, FTS5, JSON), through its C API as the Mac's
/// twin uses the system one. One connection; every call holds a recursive gate, so it can be shared between threads.
public sealed class SQLiteDatabase : IDisposable
{
    static SQLiteDatabase() { Batteries_V2.Init(); }

    private sqlite3? handle;
    public string Path { get; }
    public bool IsReadOnly { get; }
    private int savepoints;
    /// One thing at a time on this connection, whole transactions included: a write from another thread must never join a
    /// transaction that thread didn't start. Recursive, so a query's callback may query again.
    private readonly Lock gate = new();

    /// Opens (and with `create`, makes) the file. `readOnly` opens it so that nothing can write.
    public SQLiteDatabase(string path, bool readOnly = false, bool create = false, bool uri = false, bool queryOnly = false)
    {
        Path = path;
        IsReadOnly = readOnly || queryOnly;
        var flags = raw.SQLITE_OPEN_FULLMUTEX;
        if (uri) flags |= raw.SQLITE_OPEN_URI;
        if (readOnly)
        {
            flags |= raw.SQLITE_OPEN_READONLY;
        }
        else
        {
            flags |= raw.SQLITE_OPEN_READWRITE;
            if (create) flags |= raw.SQLITE_OPEN_CREATE;
        }
        var code = raw.sqlite3_open_v2(path, out var opened, flags, null);
        handle = opened;
        if (code != raw.SQLITE_OK)
        {
            var message = opened is not null && !opened.IsInvalid ? raw.sqlite3_errmsg(opened).utf8_to_string() ?? "could not open" : "could not open";
            if (opened is not null && !opened.IsInvalid) raw.sqlite3_close_v2(opened);
            handle = null;
            throw new SQLiteError(code, message, $"open {path}");
        }
        // A constructor that throws is never disposed, and Windows keeps a file locked while a handle is open: close it here, or the
        // file can't be moved aside or replaced.
        try
        {
            raw.sqlite3_busy_timeout(handle, 5_000);
            // Opened for writing so a WAL file can make its -shm, but unable to write: what a reader of catalog.db is.
            if (queryOnly) raw.sqlite3_exec(handle, "PRAGMA query_only = ON");
            // Opening a file that isn't a database succeeds until the first read; make it fail here.
            _ = Query("SELECT count(*) FROM sqlite_master");
        }
        catch
        {
            Close();
            throw;
        }
    }

    public static SQLiteDatabase InMemory() => new(":memory:", create: true);

    ~SQLiteDatabase() { if (handle is not null) raw.sqlite3_close_v2(handle); }

    public void Dispose() => Close();

    public void Close()
    {
        lock (gate)
        {
            if (handle is not null) raw.sqlite3_close_v2(handle);
            handle = null;
        }
        GC.SuppressFinalize(this);
    }

    public bool IsOpen => handle is not null;

    private SQLiteError Error(int code, string sql) =>
        new(code, handle is not null ? raw.sqlite3_errmsg(handle).utf8_to_string() ?? "" : "closed", sql);

    private sqlite3_stmt Prepare(string sql)
    {
        if (handle is null) throw new SQLiteError(raw.SQLITE_MISUSE, "database is closed", sql);
        var code = raw.sqlite3_prepare_v2(handle, sql, out var statement);
        if (code != raw.SQLITE_OK || statement is null || statement.IsInvalid)
        {
            var error = Error(code == raw.SQLITE_OK ? raw.SQLITE_MISUSE : code, sql);
            statement?.Dispose();
            throw error;
        }
        return statement;
    }

    private void Bind(sqlite3_stmt statement, IReadOnlyList<SQLValue> args, string sql)
    {
        for (var offset = 0; offset < args.Count; offset++)
        {
            var i = offset + 1;
            var code = args[offset] switch
            {
                SQLValue.Int v => raw.sqlite3_bind_int64(statement, i, v.Value),
                SQLValue.Real v => raw.sqlite3_bind_double(statement, i, v.Value),
                SQLValue.Text v => raw.sqlite3_bind_text(statement, i, v.Value),
                SQLValue.Blob v => raw.sqlite3_bind_blob(statement, i, v.Value),
                _ => raw.sqlite3_bind_null(statement, i),
            };
            if (code != raw.SQLITE_OK) throw Error(code, sql);
        }
    }

    /// Runs one statement that returns no rows (or ignores them).
    public void Execute(string sql, params IReadOnlyList<SQLValue> args)
    {
        lock (gate)
        {
            var statement = Prepare(sql);
            try
            {
                Bind(statement, args, sql);
                var code = raw.sqlite3_step(statement);
                while (code == raw.SQLITE_ROW) code = raw.sqlite3_step(statement);
                if (code != raw.SQLITE_DONE) throw Error(code, sql);
            }
            finally { statement.Dispose(); }
        }
    }

    /// Runs a script of statements separated by semicolons (no arguments).
    public void ExecuteScript(string script)
    {
        lock (gate)
        {
            if (handle is null) throw new SQLiteError(raw.SQLITE_MISUSE, "database is closed", script);
            var code = raw.sqlite3_exec(handle, script, null, null, out var message);
            if (code != raw.SQLITE_OK) throw new SQLiteError(code, message ?? "failed", script.Length > 200 ? script[..200] : script);
        }
    }

    /// Calls `body` for each row, in order.
    public void ForEachRow(string sql, IReadOnlyList<SQLValue> args, Action<SQLRow> body)
    {
        lock (gate)
        {
            var statement = Prepare(sql);
            try
            {
                Bind(statement, args, sql);
                while (true)
                {
                    var code = raw.sqlite3_step(statement);
                    if (code == raw.SQLITE_DONE) return;
                    if (code != raw.SQLITE_ROW) throw Error(code, sql);
                    body(new SQLRow(statement));
                }
            }
            finally { statement.Dispose(); }
        }
    }

    public void ForEachRow(string sql, Action<SQLRow> body) => ForEachRow(sql, [], body);

    /// Every row, as values.
    public List<List<SQLValue>> Query(string sql, params IReadOnlyList<SQLValue> args)
    {
        var rows = new List<List<SQLValue>>();
        ForEachRow(sql, args, row =>
        {
            var values = new List<SQLValue>(row.Count);
            for (var i = 0; i < row.Count; i++) values.Add(row.Value(i));
            rows.Add(values);
        });
        return rows;
    }

    public SQLValue Scalar(string sql, params IReadOnlyList<SQLValue> args)
    {
        SQLValue result = SQLValue.NullValue;
        ForEachRow(sql, args, row =>
        {
            if (result.IsNull && row.Count > 0) result = row.Value(0);
        });
        return result;
    }

    public int ScalarInt(string sql, params IReadOnlyList<SQLValue> args) => Scalar(sql, args).IntValue ?? 0;

    public string? ScalarText(string sql, params IReadOnlyList<SQLValue> args) => Scalar(sql, args).TextValue;

    /// Attaches another database file read-only under `alias` (needs `uri: true` at open). Fails alone: the main database is untouched.
    public void AttachReadOnly(string path, string alias)
    {
        var encoded = Uri.EscapeDataString(path).Replace("%2F", "/");
        Execute($"ATTACH DATABASE ? AS {alias}", new SQLValue.Text($"file:{encoded}?mode=ro"));
    }

    /// How many rows the last write changed.
    public int Changes => handle is not null ? raw.sqlite3_changes(handle) : 0;

    public int UserVersion
    {
        get { try { return ScalarInt("PRAGMA user_version"); } catch { return 0; } }
    }

    public void SetUserVersion(int version) => Execute($"PRAGMA user_version = {version}");

    public int ApplicationID
    {
        get { try { return ScalarInt("PRAGMA application_id"); } catch { return 0; } }
    }

    /// Everything inside happens or nothing does. A call inside another becomes a savepoint, so a failure there undoes only its
    /// own part.
    public T Transaction<T>(Func<T> body)
    {
        lock (gate)
        {
            if (savepoints > 0)
            {
                var name = $"sp{savepoints}";
                savepoints += 1;
                try
                {
                    Execute($"SAVEPOINT {name}");
                    try
                    {
                        var value = body();
                        Execute($"RELEASE {name}");
                        return value;
                    }
                    catch
                    {
                        try { Execute($"ROLLBACK TO {name}"); } catch { }
                        try { Execute($"RELEASE {name}"); } catch { }
                        throw;
                    }
                }
                finally { savepoints -= 1; }
            }
            Execute("BEGIN IMMEDIATE");
            savepoints = 1;
            try
            {
                var value = body();
                Execute("COMMIT");
                return value;
            }
            catch
            {
                try { Execute("ROLLBACK"); } catch { }
                throw;
            }
            finally { savepoints = 0; }
        }
    }

    public void Transaction(Action body) => Transaction(() => { body(); return 0; });

    /// Copies this database into `destination` with SQLite's backup call, so the copy is whole even while the file is in use. An
    /// existing file at `destination` is replaced; with `inPlace` it is written through instead, so the file stays where it is while
    /// other connections have it open (Windows can't replace a file that is open).
    public void Backup(string destination, bool inPlace = false)
    {
        lock (gate)
        {
            if (handle is null) throw new SQLiteError(raw.SQLITE_MISUSE, "database is closed", "backup");
            if (!inPlace) { try { File.Delete(destination); } catch { } }
            var code = raw.sqlite3_open_v2(destination, out var target, raw.SQLITE_OPEN_READWRITE | raw.SQLITE_OPEN_CREATE | raw.SQLITE_OPEN_FULLMUTEX, null);
            try
            {
                if (code != raw.SQLITE_OK || target is null || target.IsInvalid)
                    throw new SQLiteError(code, $"could not create {destination}", "backup");
                var copy = raw.sqlite3_backup_init(target, "main", handle, "main");
                if (copy is null || copy.IsInvalid)
                    throw new SQLiteError(raw.sqlite3_errcode(target), raw.sqlite3_errmsg(target).utf8_to_string() ?? "", "backup");
                code = raw.sqlite3_backup_step(copy, -1);
                var finish = raw.sqlite3_backup_finish(copy);
                if (code != raw.SQLITE_DONE || finish != raw.SQLITE_OK)
                {
                    raw.sqlite3_close_v2(target);
                    target = null;
                    if (!inPlace) { try { File.Delete(destination); } catch { } }
                    throw new SQLiteError(code == raw.SQLITE_DONE ? finish : code, "backup failed", "backup");
                }
            }
            finally { if (target is not null && !target.IsInvalid) raw.sqlite3_close_v2(target); }
        }
    }

    /// `PRAGMA quick_check`: null when the file is sound, else what it found.
    public string? QuickCheck()
    {
        List<List<SQLValue>> rows;
        try { rows = Query("PRAGMA quick_check(10)"); } catch { return "quick_check could not run"; }
        var lines = rows.Select(r => r.FirstOrDefault()?.TextValue).OfType<string>().ToList();
        return lines is ["ok"] ? null : string.Join("; ", lines);
    }

    /// What a quick check found: sound, damaged (the file is bad), or unable to run for a reason that says nothing about the file
    /// (busy, an I/O error), which must never be taken for damage.
    public abstract record Health
    {
        public sealed record Sound : Health;
        public sealed record Damaged(string Reason) : Health;
        public sealed record Unknown(string Reason) : Health;
    }

    public Health CheckHealth()
    {
        try
        {
            var rows = Query("PRAGMA quick_check(10)");
            var lines = rows.Select(r => r.FirstOrDefault()?.TextValue).OfType<string>().ToList();
            return lines is ["ok"] ? new Health.Sound() : new Health.Damaged(string.Join("; ", lines));
        }
        catch (SQLiteError error)
        {
            return error.IsCorruption ? new Health.Damaged(error.ErrorMessage) : new Health.Unknown(error.ErrorMessage);
        }
        catch (Exception error)
        {
            return new Health.Unknown(error.Message);
        }
    }

    public List<string> TableNames() =>
        Query("SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name").Select(r => r[0].TextValue).OfType<string>().ToList();

    public bool TableExists(string name, string schema = "main")
    {
        try { return ScalarInt($"SELECT count(*) FROM {schema}.sqlite_master WHERE type IN ('table','view') AND name = ?", new SQLValue.Text(name)) > 0; }
        catch { return false; }
    }

    /// A column as `PRAGMA table_xinfo` reports it.
    public sealed record Column(string Name, string Type, bool NotNull, string? DefaultValue, int PrimaryKeyPosition, bool Hidden);

    public List<Column> Columns(string table, string schema = "main") =>
        Query($"PRAGMA {schema}.table_xinfo(\"{table}\")").Select(row => new Column(
            row[1].TextValue ?? "", row[2].TextValue ?? "", row[3].IntValue == 1, row[4].TextValue,
            row[5].IntValue ?? 0, (row[6].IntValue ?? 0) != 0)).ToList();
}
