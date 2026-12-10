using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Security;

namespace OpenGrind.Data.Tests;

/// An Ed25519 key pair, as CryptoKit's `Curve25519.Signing.PrivateKey` is in the Mac's tests.
public sealed class SigningKey
{
    private readonly Ed25519PrivateKeyParameters key;

    public SigningKey()
    {
        var generator = new Ed25519KeyPairGenerator();
        generator.Init(new Ed25519KeyGenerationParameters(new SecureRandom()));
        key = (Ed25519PrivateKeyParameters)generator.GenerateKeyPair().Private;
    }

    public byte[] PublicKey => key.GeneratePublicKey().GetEncoded();

    public byte[] Signature(byte[] message)
    {
        var signer = new Ed25519Signer();
        signer.Init(true, key);
        signer.BlockUpdate(message, 0, message.Length);
        return signer.GenerateSignature();
    }
}

/// Builds shards, pointers and a stub server in memory, so the sync client is tested with no network and no Publisher.
public sealed class World : IDisposable
{
    public Scratch Scratch { get; } = new();
    public Clock Clock { get; } = new();
    public CatalogSchema Schema { get; }
    public ShardRules Rules { get; }
    public SigningKey PrimaryKey { get; } = new();
    public SigningKey RescueKey { get; } = new();
    public SigningKey OtherKey { get; } = new();
    public ServerConfig Server { get; set; }
    public StubFetcher Fetcher { get; } = new();
    public string BundleFolder => Scratch.File("bundle");

    public World()
    {
        Schema = CatalogSchema.Bundled();
        Rules = ShardRules.Bundled();
        Server = new ServerConfig(
            "files.example.invalid", "https://backup.example.invalid/files",
            new Dictionary<string, string> { ["pub-1"] = Convert.ToBase64String(PrimaryKey.PublicKey), ["rescue-1"] = Convert.ToBase64String(RescueKey.PublicKey) },
            "rescue-1");
    }

    public void Dispose() => Scratch.Dispose();

    public CatalogConfig Config(bool bundled = true) =>
        new(Scratch.File("app"), Server, Schema, Rules, bundled ? new BundledShards(BundleFolder) : null, Clock.Now);

    // Shards

    /// A shard file with the tables its rule names (from catalog.sql) and the rows `fill` puts in them, compressed.
    public byte[] Shard(string name, int? userVersion = null, string extra = "", Action<SQLiteDatabase>? fill = null)
    {
        var path = Scratch.File($"make-{Guid.NewGuid().ToString().ToUpperInvariant()}.db");
        var full = SQLiteDatabase.InMemory();
        full.ExecuteScript(Schema.CreateSQL);
        var db = new SQLiteDatabase(path, create: true);
        var tables = Rules.RuleFor(name)!.Tables;
        foreach (var table in tables)
        {
            if (full.ScalarText("SELECT sql FROM sqlite_master WHERE type = 'table' AND name = ?", new SQLValue.Text(table)) is { } sql)
                db.Execute(sql);
        }
        full.Close();
        if (extra.Length > 0) db.ExecuteScript(extra);
        fill?.Invoke(db);
        db.SetUserVersion(userVersion ?? Schema.Version);
        db.Close();
        return Xz.Compress(File.ReadAllBytes(path));
    }

    public static readonly List<(int Cid, string Id, string Name)> DefaultCompanies = [(11, "acme", "Acme Corp"), (12, "globex", "Globex")];

    public byte[] Core(List<(int Rid, string Id, string Title)> questions, List<(int Cid, string Id, string Name)>? companies = null) =>
        Shard("core", fill: db =>
        {
            db.Execute("INSERT INTO category VALUES ('dsa', 'DSA', 'code', 1, ?)", SQLValue.I(questions.Count));
            db.Execute("INSERT INTO track VALUES ('arrays', 'dsa', 'Arrays', 1, ?)", SQLValue.I(questions.Count));
            db.Execute("INSERT INTO topic VALUES ('arrays/two-pointers', 'arrays', 'Two pointers')");
            foreach (var q in questions)
            {
                db.Execute("INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes) VALUES (?, ?, 'dsa', 'arrays', 'arrays/two-pointers', ?, ?, '', 2, 'code', 'verified', 7)",
                    SQLValue.I(q.Rid), SQLValue.T(q.Id), SQLValue.T(q.Title), SQLValue.T($"Summary of {q.Title}"));
            }
            foreach (var c in companies ?? DefaultCompanies)
                db.Execute("INSERT INTO company (cid, id, name) VALUES (?, ?, ?)", SQLValue.I(c.Cid), SQLValue.T(c.Id), SQLValue.T(c.Name));
        });

    public byte[] Content(int bucket, Dictionary<int, string> pages) =>
        Shard(ShardRules.ContentName(bucket), fill: db =>
        {
            foreach (var (rid, text) in pages.OrderBy(p => p.Key))
            {
                if (rid % 64 != bucket) throw new InvalidOperationException($"rid {rid} isn't in bucket {bucket}");
                db.Execute("INSERT INTO question_page VALUES (?, ?)", SQLValue.I(rid), new SQLValue.Blob(Encoding.UTF8.GetBytes($"{{\"id\":\"{text}\"}}")));
            }
        });

    public byte[] EvidenceFull(List<(int Rid, int N)> rows) =>
        Shard("evidence", fill: db =>
        {
            foreach (var r in rows) db.Execute("INSERT INTO q_stats (rid, n_all, n_6mo, companies) VALUES (?, ?, ?, 1)", SQLValue.I(r.Rid), SQLValue.I(r.N), SQLValue.I(r.N));
            db.Execute("INSERT INTO c_stats (cid, tier, reports) VALUES (11, 1, ?)", SQLValue.I(rows.Sum(r => r.N)));
        });

    public byte[] EvidenceDelta(List<(int Rid, int N)> changed, int companyReports) =>
        Shard("evidence-delta", extra: "CREATE TABLE _changed (rid INTEGER PRIMARY KEY);", fill: db =>
        {
            foreach (var r in changed)
            {
                db.Execute("INSERT INTO _changed VALUES (?)", SQLValue.I(r.Rid));
                db.Execute("INSERT INTO q_stats (rid, n_all, n_6mo, companies) VALUES (?, ?, ?, 1)", SQLValue.I(r.Rid), SQLValue.I(r.N), SQLValue.I(r.N));
            }
            db.Execute("INSERT INTO c_stats (cid, tier, reports) VALUES (11, 1, ?)", SQLValue.I(companyReports));
        });

    // Pointers

    /// A release. A Swift struct: `Copy()` where the Swift copies one and changes the copy.
    public sealed record Release(int Seq, Dictionary<string, byte[]> Shards)
    {
        public int Seq { get; set; } = Seq;
        public Dictionary<string, byte[]> Shards { get; set; } = Shards;
        public SigningKey? Key { get; set; }
        public string KeyID { get; set; } = "pub-1";
        public int? Schema { get; set; }
        public string? Expires { get; set; }
        public string? Base { get; set; }
        /// `apps.<platform>.update`: the updater's feed.
        public string? Update { get; set; }
        /// Optional override for `apps` entries in the pointer payload.
        public Dictionary<string, object?>? Apps { get; set; }

        public Release Copy() => this with { Shards = new Dictionary<string, byte[]>(Shards) };
    }

    /// The signed envelope for a release, and the shard files by hash. The apps carry `mac`, `windows`, and `linux` alike, as the real
    /// pointer does (formats/latest.schema.json), so each app finds its own.
    public (byte[] Envelope, Dictionary<string, byte[]> Files) Pointer(Release release)
    {
        var shardEntries = new Dictionary<string, object?>();
        var files = new Dictionary<string, byte[]>();
        foreach (var (name, data) in release.Shards)
        {
            var hash = OpenGrind.Data.Pointer.FileHash(data);
            files[hash] = data;
            var entry = new Dictionary<string, object?> { ["h"] = hash, ["bytes"] = Math.Max(data.Length, 1) };
            if (name == "evidence-delta" && (release.Base ?? (release.Shards.TryGetValue("evidence", out var full) ? OpenGrind.Data.Pointer.FileHash(full) : null)) is { } @base)
                entry["base"] = @base;
            shardEntries[name] = entry;
        }
        Dictionary<string, object?> App()
        {
            var app = new Dictionary<string, object?> { ["min"] = "1.0.0", ["latest"] = "1.0.0" };
            if (release.Update is { } update) app["update"] = update;
            return app;
        }
        var payload = new Dictionary<string, object?>
        {
            ["schema"] = release.Schema ?? Schema.Version, ["seq"] = release.Seq, ["data"] = UserTime.String(Clock.Date),
            ["expires"] = release.Expires ?? UserTime.String(Clock.Date.AddSeconds(14 * 86_400)),
            ["apps"] = release.Apps ?? new Dictionary<string, object?> { ["mac"] = App(), ["windows"] = App(), ["linux"] = App() },
            ["apiBase"] = "https://api.example.invalid", ["shardBase"] = "https://files.example.invalid", ["shards"] = shardEntries,
        };
        var payloadString = Json.Sorted(payload);
        var key = release.Key ?? PrimaryKey;
        var signature = key.Signature(Encoding.UTF8.GetBytes("opengrind-latest-v1\n" + payloadString));
        var envelope = Json.Sorted(new Dictionary<string, object?> { ["payload"] = payloadString, ["key"] = release.KeyID, ["sig"] = Convert.ToBase64String(signature) });
        return (Encoding.UTF8.GetBytes(envelope), files);
    }

    /// Serves a release from the stub: the pointer at the primary address, each shard at /s/<hash>.
    public byte[] Publish(Release release, string? etag = null)
    {
        var (envelope, files) = Pointer(release);
        Fetcher.Set($"https://files.example.invalid/v{Schema.Version}/latest.json", new FetchResult(200, envelope, etag ?? $"\"seq-{release.Seq}\""));
        foreach (var (hash, data) in files) Fetcher.Set($"https://files.example.invalid/s/{hash}", new FetchResult(200, data));
        return envelope;
    }

    /// Puts a release in the app's bundle folder.
    public void Bundle(Release release)
    {
        var (envelope, files) = Pointer(release);
        Directory.CreateDirectory(BundleFolder);
        File.WriteAllBytes(Path.Combine(BundleFolder, "latest.json"), envelope);
        foreach (var (hash, data) in files) File.WriteAllBytes(Path.Combine(BundleFolder, hash), data);
    }

    public (SyncClient Client, CatalogFile File) Client(bool bundled = true)
    {
        var file = new CatalogFile(Config(bundled));
        return (new SyncClient(file, Fetcher, "1.0.0"), file);
    }
}

/// JSON with sorted keys, as `JSONSerialization` with `.sortedKeys` writes it.
public static class Json
{
    public static string Sorted(object? value)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
            Write(writer, value);
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private static void Write(Utf8JsonWriter writer, object? value)
    {
        switch (value)
        {
            case null: writer.WriteNullValue(); break;
            case string s: writer.WriteStringValue(s); break;
            case int i: writer.WriteNumberValue(i); break;
            case long l: writer.WriteNumberValue(l); break;
            case bool b: writer.WriteBooleanValue(b); break;
            case JsonElement e: e.WriteTo(writer); break;
            case Dictionary<string, object?> map:
                writer.WriteStartObject();
                foreach (var (k, v) in map.OrderBy(p => p.Key, StringComparer.Ordinal))
                {
                    writer.WritePropertyName(k);
                    Write(writer, v);
                }
                writer.WriteEndObject();
                break;
            default: throw new ArgumentException($"can't write {value.GetType()}");
        }
    }

    /// A JSON object as a dictionary one level deep, its values kept as elements, to change and write again.
    public static Dictionary<string, object?> Object(byte[] data)
    {
        using var document = JsonDocument.Parse(data);
        return document.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => (object?)p.Value.Clone());
    }
}

public sealed class StubFetcher : IFetching
{
    private readonly Lock gate = new();
    private readonly Dictionary<string, FetchResult> answers = [];
    private readonly List<(string Url, string? Etag)> requests = [];
    private bool offline;

    public bool Offline
    {
        get { lock (gate) return offline; }
        set { lock (gate) offline = value; }
    }

    public List<(string Url, string? Etag)> Requests { get { lock (gate) return [.. requests]; } }

    public void Set(string url, FetchResult result) { lock (gate) answers[url] = result; }
    public void Remove(string url) { lock (gate) answers.Remove(url); }
    public List<string> Urls { get { lock (gate) return requests.Select(r => r.Url).ToList(); } }
    public void Clear() { lock (gate) requests.Clear(); }

    public Task<FetchResult> Get(Uri url, string? ifNoneMatch)
    {
        FetchResult? answer;
        bool down;
        lock (gate)
        {
            requests.Add((url.AbsoluteUri, ifNoneMatch));
            answer = answers.GetValueOrDefault(url.AbsoluteUri);
            down = offline;
        }
        if (down) return Task.FromException<FetchResult>(new HttpRequestException("not connected to the internet"));
        if (answer is null) return Task.FromResult(new FetchResult(404, []));
        if (answer.Etag is { } etag && etag == ifNoneMatch && url.Segments[^1] == "latest.json") return Task.FromResult(new FetchResult(304, [], etag));
        return Task.FromResult(answer);
    }
}
