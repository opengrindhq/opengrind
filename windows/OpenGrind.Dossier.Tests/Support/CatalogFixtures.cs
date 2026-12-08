using System.Runtime.CompilerServices;
using System.Text;

namespace OpenGrind.Dossier.Tests;

/// The whole catalog as the server serves it, questions included: `mac/scripts/bundle-catalog.sh` builds it into `mac/build/catalog`
/// (and copies only the small files into the app). The Mac's tests and these read the same files.
public static class BuiltCatalog
{
    private static string Here([CallerFilePath] string path = "") => path;
    public static readonly string Root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here())!, "..", "..", ".."));
    public static readonly string Directory = Path.Combine(Root, "mac", "build", "catalog");

    /// The small files the Mac app bundles, which `bundle-catalog.sh` copies there: no questions.
    public static readonly string Bundled = Path.Combine(Root, "mac", "Sources", "OpenGrindDossier", "Resources", "Catalog");

    /// Whether `mac/scripts/bundle-catalog.sh` has been run. Tests that read the built catalog skip, with that reason, when it hasn't.
    public static bool Exists => TestInputs.Need(File.Exists(Path.Combine(Directory, "index.json")), "the built catalog", "mac/scripts/bundle-catalog.sh");

    /// Skips the test when the built catalog isn't there, as the Mac's `.enabled(if: BuiltCatalog.exists)` does.
    public static void Need() => TestInputs.Require(File.Exists(Path.Combine(Directory, "index.json")), "the built catalog", "mac/scripts/bundle-catalog.sh");

    /// The built catalog.
    public static ProblemLibrary Library() => new([Directory]);

    /// `transform` of every question of the built catalog, in the listing's order. Questions are read a few at a time, one per core,
    /// and each is dropped once `transform` has run: holding every dossier at once took several GB for the whole run.
    /// `hiddenTests: false` reads each without its hidden tests, nearly all of its bytes, for a check that doesn't look at them.
    /// `ids` reads only those questions, in that order.
    public static List<T> EachDossier<T>(bool hiddenTests, Func<OpenGrind.Core.ProblemDossier, T> transform, List<string>? ids = null)
    {
        var library = Library();
        ids ??= library.List().Problems.Select(p => p.Id).ToList();
        var results = new T[ids.Count];
        Parallel.For(0, ids.Count, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, i =>
        {
            // One question per core across every test running at once, as Swift's task pool keeps it on the Mac: tests run side
            // by side, and a few questions are tens of MB decoded.
            Reading.Wait();
            try { results[i] = transform(library.Load(ids[i], hiddenTests)); }
            finally { Reading.Release(); }
        });
        return [.. results];
    }

    private static readonly SemaphoreSlim Reading = new(Environment.ProcessorCount);

    /// `library.catalogQuestion(id:)` of the built catalog.
    public static CatalogQuestion CatalogQuestion(string id)
    {
        Need();
        return Library().CatalogQuestion(id);
    }

    /// `library.load(id:)` of the built catalog.
    public static OpenGrind.Core.ProblemDossier Load(string id)
    {
        Need();
        return Library().Load(id);
    }
}

/// Tiny catalog directories in the built format (`index.json`, `q/<id>.json`, schema 2), the
/// shape `jobs/build` writes.
public static class CatalogFixtures
{
    /// A playable function question: `add_up(a: int, b: int) -> int`.
    public static string QuestionJSON(string id, string title, string difficulty = "easy", string topic = "math/arithmetic") => $$$"""
        {
          "schema": 2, "id": "{{{id}}}", "title": "{{{title}}}", "summary": "Add two numbers.", "domain": "dsa",
          "difficulty": "{{{difficulty}}}", "topics": {"primary": "{{{topic}}}", "also": []},
          "signature": {"kind": "function", "name": "add_up", "params": [{"name": "a", "type": "int"}, {"name": "b", "type": "int"}], "returns": "int"},
          "compare": {"mode": "exact"},
          "hints": [], "neverReveal": [],
          "provenance": {"by": "human", "author": "tests", "at": "2026-10-01", "reviewer": null},
          "status": "verified",
          "statement": "Return `a + b`.\n\n## Constraints\n\n- `-100 <= a, b <= 100`\n",
          "figures": [],
          "learn": "## Pattern\n\nArithmetic.\n",
          "solutions": {"approaches": [{"id": "direct", "name": "Direct", "idea": "Add them.", "time": "O(1)", "space": "O(1)", "optimal": true,
            "keyInsight": "Nothing to it.", "code": {"python": "def add_up(a, b):\n    return a + b\n"}}]},
          "editorial": "Add them.",
          "tests": {
            "examples": [{"id": "example-1", "args": {"b": 3, "a": 2}, "expected": 5, "explain": "2 + 3 = 5."}],
            "hidden": [{"id": "negative", "args": {"a": -4, "b": 1}, "expected": -3, "covers": ["negative"]}]
          }
        }
        """;

    public sealed record QuestionType(string Id, string Title, string Difficulty = "easy", string Topic = "math/arithmetic", string Status = "verified",
                                  string? File = null);

    /// A question whose file is its `QuestionJSON`.
    public static QuestionType Question(string id, string title, string difficulty = "easy") =>
        new(id, title, difficulty, File: QuestionJSON(id, title, difficulty));

    /// Writes `index.json` and the question files into `directory`.
    public static void Write(List<QuestionType> questions, string directory)
    {
        Directory.CreateDirectory(Path.Combine(directory, "q"));
        var listings = questions.Select(q => $$$"""
            {"id": "{{{q.Id}}}", "title": "{{{q.Title}}}", "summary": "Add two numbers.", "knownAs": null, "domain": "dsa",
             "difficulty": "{{{q.Difficulty}}}", "topics": {"primary": "{{{q.Topic}}}", "also": []}, "status": "{{{q.Status}}}", "related": null}
            """);
        File.WriteAllBytes(Path.Combine(directory, "index.json"), Encoding.UTF8.GetBytes("{\"questions\": [" + string.Join(",\n", listings) + "]}"));
        foreach (var q in questions)
        {
            if (q.File is { } file) File.WriteAllBytes(Path.Combine(directory, "q", $"{q.Id}.json"), Encoding.UTF8.GetBytes(file));
        }
    }
}
