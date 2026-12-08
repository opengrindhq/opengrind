using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// A framework an Apps question runs in (`formats/stacks.json`): its language, the oldest runtime that runs it, the run's limits,
/// and the packages its tests need, each pinned by size and SHA-256.
public sealed record Stack
{
    public sealed record LimitsType
    {
        /// The compile step's wall-clock limit; 0 for a language with none.
        [JsonRequired] public int CompileMs { get; set; }
        /// The test run's wall-clock limit, every test together.
        [JsonRequired] public int RunMs { get; set; }
        /// The run's memory, runtime included.
        [JsonRequired] public int MemoryMB { get; set; }
    }

    public sealed record Package
    {
        [JsonRequired] public string Name { get; set; } = "";
        [JsonRequired] public string Version { get; set; } = "";
        [JsonRequired] public string File { get; set; } = "";
        [JsonRequired] public long Size { get; set; }
        [JsonRequired] public string Sha256 { get; set; } = "";
        /// The file on its public registry.
        [JsonRequired] public string Upstream { get; set; } = "";
        /// npm only: the folder it is unpacked into (`node_modules/<name>`, nested where two versions are needed).
        public string? Path { get; set; }
    }

    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public CodeLanguage Language { get; set; }
    [JsonRequired] public string Version { get; set; } = "";
    /// The oldest runtime that runs it: a major version, or major.minor for Python.
    [JsonRequired] public string Runtime { get; set; } = "";
    [JsonRequired] public LimitsType Limits { get; set; } = new();
    [JsonRequired] public List<Package> Packages { get; set; } = [];

    /// Every package's size together: what a first run downloads.
    public long TotalBytes => Packages.Sum(p => p.Size);

    /// The hash of the package list: names the folder it is unpacked into and is the ready marker's content, so a changed list is a
    /// new folder. The same as jobs/verify/apps_run.py's, which shares the layout.
    public string ListHash
    {
        get
        {
            var text = string.Concat(Packages.Select(p => $"{p.Sha256}  {p.Path ?? p.File}\n"));
            return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
        }
    }

    /// Whether a toolchain is new enough: its version ("Java 25.0.5.1", "Python 3.15.2", "Node 26.13.1") at or past `Runtime`.
    public bool Accepts(Toolchain toolchain)
    {
        if (toolchain.Language != Language) return false;
        var have = Numbers(toolchain.Version);
        // Java's old "1.8" names version 8.
        if (have.Count > 1 && have[0] == 1) have.RemoveAt(0);
        var want = Numbers(Runtime);
        if (have.Count == 0) return false;
        for (var i = 0; i < want.Count; i++)
        {
            var mine = i < have.Count ? have[i] : -1;
            if (mine != want[i]) return mine > want[i];
        }
        return true;
    }

    private static List<int> Numbers(string text) =>
        System.Text.RegularExpressions.Regex.Matches(text, @"\d+").Select(m => int.Parse(m.Value, System.Globalization.CultureInfo.InvariantCulture)).ToList();
}

/// The stacks the app knows, from `formats/stacks.json` (embedded).
public static class Stacks
{
    internal sealed record Manifest
    {
        [JsonRequired] public List<Stack> Stacks { get; set; } = [];
    }

    private static readonly Lazy<List<Stack>> all = new(() =>
    {
        try
        {
            using var stream = typeof(Stacks).Assembly.GetManifestResourceStream("Formats/stacks.json");
            if (stream is null) return [];
            using var reader = new StreamReader(stream);
            return Decode(reader.ReadToEnd());
        }
        catch (JsonException)
        {
            return [];
        }
    });

    public static List<Stack> All => all.Value;

    public static Stack? Named(string id) => All.FirstOrDefault(s => s.Id == id);

    internal static List<Stack> Decode(string json) =>
        JsonSerializer.Deserialize(json, RunnerJson.Reading.GetTypeInfo<Manifest>())?.Stacks ?? [];
}
