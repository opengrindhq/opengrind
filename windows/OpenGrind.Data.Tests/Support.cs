using System.Runtime.CompilerServices;

namespace OpenGrind.Data.Tests;

/// A folder that goes away with the test.
public sealed class Scratch : IDisposable
{
    public string Url { get; }

    public Scratch()
    {
        Url = Path.Combine(Path.GetTempPath(), $"opengrind-data-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        Directory.CreateDirectory(Url);
    }

    ~Scratch() { Remove(); }

    public void Dispose()
    {
        Remove();
        GC.SuppressFinalize(this);
    }

    private void Remove()
    {
        try { Directory.Delete(Url, recursive: true); } catch { }
    }

    public string File(string name) => Path.Combine(Url, name);
}

/// A clock a test moves by hand.
public sealed class Clock(string iso = "2026-11-08T10:00:00Z")
{
    private readonly Lock gate = new();
    private DateTimeOffset date = UserTime.Date(iso)!.Value;

    public DateTimeOffset Date
    {
        get { lock (gate) return date; }
        set { lock (gate) date = value; }
    }

    public void Advance(int days = 0, int hours = 0) => Date = Date.AddSeconds(days * 86_400 + hours * 3_600);

    public Func<DateTimeOffset> Now => () => Date;
}

public static class Fixtures
{
    private static string Here([CallerFilePath] string path = "") => path;

    /// `shared/fixtures/data`: the one copy, read by the Mac's tests too.
    public static readonly string Folder = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here())!, "..", "..", "shared", "fixtures", "data"));

    /// Every `user-vN.sql`: a database as version N of the app left it, with sample rows in each table.
    public static List<(int Version, string Url)> UserVersions()
    {
        string[] names;
        try { names = Directory.GetFileSystemEntries(Folder).Select(p => Path.GetFileName(p)).ToArray(); } catch { names = []; }
        return names
            .Select(name => name.StartsWith("user-v", StringComparison.Ordinal) && name.EndsWith(".sql", StringComparison.Ordinal)
                && int.TryParse(name[6..^4], out var version) ? (version, Path.Combine(Folder, name)) : ((int, string)?)null)
            .OfType<(int Version, string Url)>()
            .OrderBy(v => v.Version)
            .ToList();
    }

    public static void MakeUserDB(string url, string script)
    {
        var db = new SQLiteDatabase(url, create: true);
        db.ExecuteScript(File.ReadAllText(script));
        db.Close();
    }

    /// Every row of every table, as text, keyed by table: what "progress reads back the same" compares.
    public static Dictionary<string, List<string>> Dump(SQLiteDatabase db, SQLiteDatabase? reference = null)
    {
        var result = new Dictionary<string, List<string>>();
        foreach (var table in (reference ?? db).TableNames())
        {
            var names = (reference ?? db).Columns(table).Where(c => !c.Hidden).Select(c => c.Name).ToList();
            var order = string.Join(", ", names.Select(n => $"\"{n}\""));
            result[table] = db.Query($"SELECT {order} FROM \"{table}\" ORDER BY {order}").Select(row => string.Join("|", row.Select(Describe))).ToList();
        }
        return result;
    }

    /// A value as text, the way Swift's `"\(value)"` tells values apart.
    public static string Describe(SQLValue value) => value switch
    {
        SQLValue.Int i => $"int({i.Value})",
        SQLValue.Real r => $"real({r.Value.ToString("R", System.Globalization.CultureInfo.InvariantCulture)})",
        SQLValue.Text t => $"text({t.Value})",
        SQLValue.Blob b => $"blob({Convert.ToHexString(b.Value)})",
        _ => "null",
    };
}

/// What `XCTUnwrap` does: fails the test on null, else gives the value.
public static class Expect
{
    public static T Unwrap<T>(T? value) where T : class
    {
        Assert.NotNull(value);
        return value;
    }
}
