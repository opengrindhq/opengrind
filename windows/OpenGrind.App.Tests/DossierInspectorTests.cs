using System.Globalization;
using System.Runtime.CompilerServices;
using OpenGrind.Core;
using OpenGrind.Dossier;

namespace OpenGrind.App.Tests;

/// The dossier sheet showed nothing: the pretty-printed JSON of a bundled dossier, whose large
/// hidden tests hold arrays of 20,000 values, made a text too tall for AppKit to draw.
public class DossierInspectorTests
{
    [Fact]
    public void LongArraysAndStringsArePreviewedWithTheirSize()
    {
        var big = new JSONValue.Array([.. Enumerable.Range(1, 20_000).Select(n => (JSONValue)n)]);
        Assert.Equal("[1, 2, 3, 4, 5, 6, 7, 8, …] (20,000 values)", TestValuePreview.Text(big));
        Assert.Equal("[1, 2]", TestValuePreview.Text(new JSONValue.Array([1, 2])));
        var long_ = new JSONValue.String(new string('a', 100));
        Assert.EndsWith("(100 characters)", TestValuePreview.Text(long_));
        Assert.Equal("\"abc\"", TestValuePreview.Text(new JSONValue.String("abc")));
    }

    [Fact]
    public void NestedValuesAreCutToOnePreviewLength()
    {
        // Eight items at each of four levels would be 4,096 leaves; the preview stays one short line.
        JSONValue value = 1;
        for (var level = 0; level < 4; level++) value = new JSONValue.Array([.. Enumerable.Repeat(value, 8)]);
        var text = TestValuePreview.Text(value);
        Assert.True(new StringInfo(text).LengthInTextElements <= TestValuePreview.Total + 1);
        Assert.EndsWith("…", text);
    }

    private static string Here([CallerFilePath] string path = "") => path;

    [Fact]
    public void EveryBundledDossiersTestsPreviewShortly()
    {
        var folder = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here())!, "..", "..", "mac", "build", "catalog"));
        Assert.SkipUnless(File.Exists(Path.Combine(folder, "index.json")), "the built catalog: run mac/scripts/bundle-catalog.sh");
        var library = new ProblemLibrary([folder]);
        var ids = library.List().Problems.Select(p => p.Id).ToList();
        Assert.True(ids.Count >= 6);
        // One question at a time per core, each dropped once checked: the whole catalog is several GB decoded.
        var found = new List<string>[ids.Count];
        Parallel.For(0, ids.Count, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, i =>
        {
            var dossier = library.Load(ids[i]);
            found[i] = [];
            foreach (var test in dossier.Tests)
            {
                var line = string.Join(", ", test.Args.Select(TestValuePreview.Text)) + TestValuePreview.Text(test.Expected);
                var count = new StringInfo(line).LengthInTextElements;
                if (count >= 2_000) found[i].Add($"{dossier.Id} {test.Id}: {count} characters");
            }
        });
        var long_ = found.SelectMany(f => f).ToList();
        Assert.True(long_.Count == 0, string.Join("\n", long_));
    }
}
