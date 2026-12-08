using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using OpenGrind.Core;
using SQLitePCL;

namespace OpenGrind.Runner;

/// Judges the answer to a SQL question: one query, run on a fresh in-memory database for each test,
/// and the table it returns compared with the expected one.
///
/// It uses the SQLite library the app carries, which is the engine `jobs/verify/sql.py` runs, never the `sqlite3` tool,
/// which adds functions the library lacks. Nothing leaves the process, so there is no sandbox to set up: the query may
/// only read and compute (an authorizer denies everything else), it is stopped by a clock, and the rows it may return
/// are capped. The rules, and the way tables are compared, are the verifier's; `SQLiteJudgeTests` runs the catalog's
/// questions through both.
internal sealed record SQLiteJudge
{
    static SQLiteJudge() { Batteries_V2.Init(); }

    /// The most rows read from a result.
    internal const int MaxRows = 10_000;
    internal TimeSpan PerTestTimeout { get; set; } = TimeSpan.FromSeconds(2);
    /// Set from another thread to stop the run: the query in progress is interrupted and the run
    /// returns the runner's cancelled result. The runner sets it when the calling task is cancelled.
    internal StopType? Stop { get; set; } = null;

    /// A flag the clock's progress handler reads. (Swift's `Stop`; the property takes that name here.)
    internal sealed class StopType
    {
        private volatile bool flag;
        internal void Set() => flag = true;
        internal bool IsSet => flag;
    }

    internal RunResult Run(string code, SQLTask task, List<TestCase> tests)
    {
        var started = Stopwatch.GetTimestamp();
        // One result per test: after a timeout, or when no query ran, the rest are not run.
        RunResult Finish(RunResult.StatusType status, List<CaseResult>? cases = null, string? message = null, RunResult.Rejection? rejected = null) =>
            new RunResult(status, CodeLanguage.Sql, cases ?? [], Milliseconds(Stopwatch.GetElapsedTime(started)), message, rejected).Covering(tests);

        if (code.Trim().Length == 0)
        {
            return Finish(RunResult.StatusType.CompileError, message: "Write a query first.", rejected: RunResult.Rejection.Empty);
        }
        var cases = new List<CaseResult>();
        foreach (var test in tests)
        {
            if (Stop?.IsSet == true) return Finish(RunResult.StatusType.InternalError, message: "cancelled");
            if (test.Args.FirstOrDefault() is not JSONValue.String { Value: var dataset })
            {
                return Finish(RunResult.StatusType.InternalError, message: $"test {test.Id} has no dataset");
            }
            var begun = Stopwatch.GetTimestamp();
            var outcome = Query(code, task.Schema, dataset, PerTestTimeout, Stop);
            if (Stop?.IsSet == true) return Finish(RunResult.StatusType.InternalError, message: "cancelled");
            var ms = Milliseconds(Stopwatch.GetElapsedTime(begun));
            switch (outcome)
            {
                case Outcome.Syntax syntax:
                    // The same text everywhere; there is no use in running the other tests.
                    return Finish(RunResult.StatusType.CompileError, message: syntax.Message);
                case Outcome.Internal failure:
                    return Finish(RunResult.StatusType.InternalError, message: failure.Message);
                case Outcome.Failed failed:
                    cases.Add(new CaseResult(
                        test.Id, passed: false, visible: test.Visible, args: test.Args, expected: test.Expected,
                        actual: null, error: failed.Message, timeMs: ms,
                        outcome: failed.TimedOut ? CaseResult.OutcomeType.Timeout : CaseResult.OutcomeType.Error));
                    if (failed.TimedOut) return Finish(RunResult.StatusType.Timeout, cases, message: failed.Message);
                    break;
                case Outcome.Table table:
                {
                    var actual = Json(table.Columns, table.Rows);
                    var why = Difference(test.Expected, table.Columns, table.Rows, task);
                    cases.Add(new CaseResult(
                        test.Id, passed: why is null, visible: test.Visible, args: test.Args, expected: test.Expected,
                        actual: actual, error: why, timeMs: ms, outcome: why is null ? CaseResult.OutcomeType.Passed : CaseResult.OutcomeType.Wrong));
                    break;
                }
            }
        }
        var status = cases.All(c => c.Passed)
            ? RunResult.StatusType.Passed
            : (cases.Any(c => c.Error is not null && c.Actual is null) ? RunResult.StatusType.RuntimeError : RunResult.StatusType.Failed);
        return Finish(status, cases);
    }

    internal static double Milliseconds(TimeSpan d) => d.TotalMilliseconds;

    // MARK: - Running one query

    internal abstract record Outcome
    {
        private Outcome() { }

        /// The query does not parse, or is not one read-only statement.
        internal sealed record Syntax(string Message) : Outcome;
        /// It parsed and then failed: a run-time error, the clock, or too many rows.
        internal sealed record Failed(string Message, bool TimedOut) : Outcome;
        internal sealed record Table(List<string> Columns, List<List<JSONValue>> Rows) : Outcome;
        /// The question's own schema or dataset would not load: not the candidate's mistake.
        internal sealed record Internal(string Message) : Outcome;
    }

    /// What the clock watches.
    private sealed class Deadline
    {
        private readonly long at;
        private readonly StopType? stop;

        internal Deadline(TimeSpan after, StopType? stop)
        {
            at = Stopwatch.GetTimestamp() + (long)(after.TotalSeconds * Stopwatch.Frequency);
            this.stop = stop;
        }

        internal bool Passed => stop?.IsSet == true || Stopwatch.GetTimestamp() > at;
    }

    internal static Outcome Query(string sql, string schema, string dataset, TimeSpan timeout, StopType? stop = null)
    {
        var code = raw.sqlite3_open_v2(":memory:", out var db, raw.SQLITE_OPEN_READWRITE | raw.SQLITE_OPEN_CREATE | raw.SQLITE_OPEN_NOMUTEX, null);
        if (code != raw.SQLITE_OK || db is null || db.IsInvalid)
        {
            if (db is not null && !db.IsInvalid) raw.sqlite3_close_v2(db);
            return new Outcome.Internal("SQLite would not open a database");
        }
        try
        {
            raw.sqlite3_limit(db, raw.SQLITE_LIMIT_LENGTH, 4_000_000);

            // The question's own tables and rows come from the catalog, which the verifier has already run.
            if (raw.sqlite3_exec(db, schema + "\n" + dataset, null, null, out var error) != raw.SQLITE_OK)
            {
                return new Outcome.Internal($"this question's data would not load: {error ?? "unknown"}");
            }

            // The candidate's query may read and compute.
            raw.sqlite3_set_authorizer(db, (object _, int action, utf8z _, utf8z _, utf8z _, utf8z _) => action switch
            {
                raw.SQLITE_SELECT or raw.SQLITE_READ or raw.SQLITE_FUNCTION or raw.SQLITE_RECURSIVE => raw.SQLITE_OK,
                _ => raw.SQLITE_DENY,
            }, null);
            var deadline = new Deadline(timeout, stop);
            raw.sqlite3_progress_handler(db, 2000, context => ((Deadline)context).Passed ? 1 : 0, deadline);

            var status = raw.sqlite3_prepare_v2(db, sql, out var statement, out var tail);
            if (status == raw.SQLITE_AUTH) return new Outcome.Syntax("Only reading is allowed: write one SELECT, or WITH … SELECT.");
            if (status != raw.SQLITE_OK)
            {
                statement?.Dispose();
                return new Outcome.Syntax(Describe(db, sql));
            }
            if (statement is null || statement.IsInvalid) return new Outcome.Syntax("There is no query in the text.");
            try
            {
                // One statement: whatever follows the first may only be a semicolon, space or comment.
                if (tail is not null && raw.sqlite3_prepare_v2(db, tail, out var more, out _) == raw.SQLITE_OK && more is not null && !more.IsInvalid)
                {
                    more.Dispose();
                    return new Outcome.Syntax("Only one statement is allowed: a single SELECT, or WITH … SELECT.");
                }
                if (raw.sqlite3_column_count(statement) <= 0) return new Outcome.Syntax("The query has to return a table.");

                var count = raw.sqlite3_column_count(statement);
                var columns = new List<string>();
                for (var i = 0; i < count; i++) columns.Add(raw.sqlite3_column_name(statement, i).utf8_to_string() ?? "");
                var rows = new List<List<JSONValue>>();
                while (true)
                {
                    var step = raw.sqlite3_step(statement);
                    if (step == raw.SQLITE_DONE) break;
                    if (step != raw.SQLITE_ROW)
                    {
                        var timedOut = step == raw.SQLITE_INTERRUPT;
                        return new Outcome.Failed(
                            timedOut
                                ? $"The query ran for more than {(long)timeout.TotalSeconds} s and was stopped."
                                : raw.sqlite3_errmsg(db).utf8_to_string() ?? "",
                            timedOut);
                    }
                    if (rows.Count == MaxRows) return new Outcome.Failed($"The query returned more than {MaxRows} rows.", TimedOut: false);
                    var row = new List<JSONValue>(count);
                    for (var i = 0; i < raw.sqlite3_column_count(statement); i++) row.Add(Value(statement, i));
                    rows.Add(row);
                }
                return new Outcome.Table(columns, rows);
            }
            finally { statement.Dispose(); }
        }
        finally { raw.sqlite3_close_v2(db); }
    }

    /// SQLite's message, with where in the text it went wrong when it says.
    private static string Describe(sqlite3 db, string sql)
    {
        var message = raw.sqlite3_errmsg(db).utf8_to_string() ?? "";
        var offset = ErrorOffset(db);
        if (offset < 0) return message;
        var bytes = Encoding.UTF8.GetBytes(sql);
        var upTo = bytes.AsSpan(0, Math.Min(offset, bytes.Length));
        var line = upTo.Count((byte)'\n') + 1;
        var lastNewline = upTo.LastIndexOf((byte)'\n');
        var column = offset - (lastNewline >= 0 ? lastNewline + 1 : 0) + 1;
        return $"{message} (line {line}, column {column})";
    }

    /// `sqlite3_error_offset`, which SQLitePCLRaw has no wrapper for: found in the library it loaded. Null when that library lacks it.
    private static unsafe readonly delegate* unmanaged<nint, int> errorOffset = LoadErrorOffset();

    private static unsafe delegate* unmanaged<nint, int> LoadErrorOffset()
    {
        try
        {
            if (NativeLibrary.TryLoad("e_sqlite3", typeof(raw).Assembly, null, out var library)
                && NativeLibrary.TryGetExport(library, "sqlite3_error_offset", out var address))
            {
                return (delegate* unmanaged<nint, int>)address;
            }
        }
        catch (Exception)
        {
        }
        return null;
    }

    /// Where in the text the last error went wrong, or -1.
    private static unsafe int ErrorOffset(sqlite3 db)
    {
        if (errorOffset == null) return -1;
        return errorOffset(db.DangerousGetHandle());
    }

    private static JSONValue Value(sqlite3_stmt statement, int index)
    {
        switch (raw.sqlite3_column_type(statement, index))
        {
            case raw.SQLITE_INTEGER: return new JSONValue.Int(raw.sqlite3_column_int64(statement, index));
            case raw.SQLITE_FLOAT: return new JSONValue.Double(raw.sqlite3_column_double(statement, index));
            case raw.SQLITE_TEXT: return new JSONValue.String(raw.sqlite3_column_text(statement, index).utf8_to_string() ?? "");
            case raw.SQLITE_BLOB: return new JSONValue.String(Convert.ToHexStringLower(raw.sqlite3_column_blob(statement, index)));
            default: return JSONValue.NullValue;
        }
    }

    internal static JSONValue Json(List<string> columns, List<List<JSONValue>> rows) =>
        new JSONValue.Object(new Dictionary<string, JSONValue>
        {
            ["columns"] = new JSONValue.Array(columns.Select(c => (JSONValue)new JSONValue.String(c)).ToList()),
            ["rows"] = new JSONValue.Array(rows.Select(r => (JSONValue)new JSONValue.Array(r)).ToList()),
        });

    // MARK: - Comparing tables

    /// Null when the table is the expected one, else why not. Names: case aside, in order. Rows: a bag unless the
    /// statement fixes the order. Numbers: 2 equals 2.0, within the question's tolerance; text is exact; NULL is only NULL.
    internal static string? Difference(JSONValue expected, List<string> columns, List<List<JSONValue>> rows, SQLTask task)
    {
        if (expected is not JSONValue.Object table
            || !table.Value.TryGetValue("columns", out var namesValue) || namesValue is not JSONValue.Array names
            || !table.Value.TryGetValue("rows", out var wantedValue) || wantedValue is not JSONValue.Array wanted)
        {
            return "the expected table is missing";
        }
        // Not `OfType<JSONValue.String>().Select(s => s.Value)`: Native AOT's compiler can't tell the instantiation over (JSONValue.String, string) from the one over
        // (JSONValue, string, string) and stops.
        var expectedNames = names.Value.Where(value => value is JSONValue.String).Select(value => ((JSONValue.String)value).Value).ToList();
        if (!expectedNames.Select(n => n.ToLowerInvariant()).SequenceEqual(columns.Select(n => n.ToLowerInvariant())))
        {
            return $"Your columns are {string.Join(", ", columns)}; expected {string.Join(", ", expectedNames)}.";
        }
        var want = wanted.Value.Where(row => row is JSONValue.Array).Select(row => ((JSONValue.Array)row).Value).ToList();
        var got = rows.ToList();
        if (want.Count != got.Count) return $"Your query returned {got.Count} {(got.Count == 1 ? "row" : "rows")}; expected {want.Count}.";
        if (!task.Ordered)
        {
            want = Sorted(want);
            got = Sorted(got);
        }
        for (var index = 0; index < want.Count; index++)
        {
            var a = want[index];
            var b = got[index];
            if (a.Count != b.Count || !a.Zip(b).All(pair => Same(pair.First, pair.Second, task.Tolerance)))
            {
                return $"Row {index + 1} is {new JSONValue.Array(b).CompactText}; expected {new JSONValue.Array(a).CompactText}.";
            }
        }
        return null;
    }

    /// The rows in the order of their keys, compared cell by cell, text by its UTF-8 bytes.
    private static List<List<JSONValue>> Sorted(List<List<JSONValue>> rows) =>
        rows.Select(row => (Row: row, Keys: Keys(row))).OrderBy(pair => pair.Keys, KeysComparer.Instance).Select(pair => pair.Row).ToList();

    private sealed class KeysComparer : IComparer<byte[][]>
    {
        internal static readonly KeysComparer Instance = new();

        public int Compare(byte[][]? x, byte[][]? y)
        {
            for (var i = 0; i < Math.Min(x!.Length, y!.Length); i++)
            {
                var order = x[i].AsSpan().SequenceCompareTo(y[i].AsSpan());
                if (order != 0) return order;
            }
            return x.Length.CompareTo(y.Length);
        }
    }

    private static byte[][] Keys(List<JSONValue> row) => row.Select(value => Encoding.UTF8.GetBytes(Key(value))).ToArray();

    /// A text form in which equal values look equal, so that rows can be put in an order both tables share.
    private static string Key(JSONValue value)
    {
        switch (value)
        {
            case JSONValue.Null: return "n";
            case JSONValue.Int i: return "d" + i.Value.ToString(CultureInfo.InvariantCulture);
            case JSONValue.Double d:
                return "d" + (d.Value == Math.Floor(d.Value) && Math.Abs(d.Value) < 9_007_199_254_740_992
                    ? ((long)d.Value).ToString(CultureInfo.InvariantCulture)
                    : Fingerprint.FormatG12(d.Value));
            case JSONValue.String s: return "s" + s.Value;
            case JSONValue.Bool b: return b.Value ? "d1" : "d0";
            default: return "s" + value.CompactText;
        }
    }

    private static bool Same(JSONValue a, JSONValue b, double tolerance)
    {
        if (a is JSONValue.Null) return b is JSONValue.Null;
        if (b is JSONValue.Null) return false;
        if (a.DoubleValue is { } x && b.DoubleValue is { } y && IsNumber(a) && IsNumber(b))
        {
            return x == y || Math.Abs(x - y) <= tolerance * Math.Max(1, Math.Max(Math.Abs(x), Math.Abs(y)));
        }
        return a.Equals(b);
    }

    private static bool IsNumber(JSONValue value) => value is JSONValue.Int or JSONValue.Double;
}
