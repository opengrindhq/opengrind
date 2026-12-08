using System.Runtime.CompilerServices;

namespace OpenGrind.Core.Tests;

/// The app's drawer prompt against the reference's: every file under jobs/verify/conformance/sheets/drawer
/// names a sheet file whose facts it renders, in each room the drawer serves, with its request and said, byte for byte.
public class DrawerPromptTests
{
    private static string Sheets([CallerFilePath] string file = "") =>
        Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(file)))!, "jobs", "verify", "conformance", "sheets");

    private static readonly string SheetsPath = Sheets();

    [Fact]
    public void EveryConformancePromptRendersByteForByte()
    {
        var folder = Path.Combine(SheetsPath, "drawer");
        var files = Directory.GetFiles(folder).Where(f => f.EndsWith(".json", StringComparison.Ordinal)).OrderBy(Path.GetFileName, StringComparer.Ordinal).ToList();
        Assert.True(files.Count > 0, $"no drawer prompts under {folder}");
        var compared = 0;
        var failures = new List<string>();
        foreach (var path in files)
        {
            var file = JSONValue.Parse(File.ReadAllBytes(path));
            var sheet = file["sheet"]!.StringValue!;
            var request = file["request"]!.StringValue!;
            var said = file["said"]!.StringValue!;
            var facts = new SheetFacts(JSONValue.Parse(File.ReadAllBytes(Path.Combine(SheetsPath, sheet)))["facts"]!);
            foreach (var c in file["cases"]!.ArrayValue!)
            {
                var room = RawEnum.Parse<BoardRoom>(c["room"]?.StringValue)!.Value;
                var want = c["text"]!.StringValue!;
                var have = DrawerPrompt.Text(facts, room, request, said);
                // Compared by scalars: a text compares by its code units here, as Swift's scalars do.
                if (!string.Equals(have, want, StringComparison.Ordinal))
                {
                    var a = want.Split('\n');
                    var b = have.Split('\n');
                    var line = a.Zip(b).Select((pair, i) => (pair, i)).FirstOrDefault(x => !string.Equals(x.pair.First, x.pair.Second, StringComparison.Ordinal), (default, -1)).Item2;
                    if (line < 0) line = Math.Min(a.Length, b.Length);
                    failures.Add($"{Path.GetFileName(path)} ({RawEnum.Of(room)}) differs at line {line + 1}:\n"
                        + $"want: {(line < a.Length ? a[line] : "<end>")}\nhave: {(line < b.Length ? b[line] : "<end>")}");
                }
                compared += 1;
            }
        }
        Assert.Empty(failures);
        Assert.True(compared > 0);
    }

    /// The minimal replies come from formats/drawer.json by room and channel; the first is always shown.
    [Fact]
    public void RepliesComeFromTheCheckedFormat()
    {
        var neither = new SheetFacts(JSONValue.Parse("""{"has": {"tests": false, "estimates": false}}"""));
        var replies = DrawerPrompt.AllowedInstances(BoardRoom.Lesson, neither);
        Assert.NotEmpty(replies);
        Assert.Equal(replies.First(), DrawerPrompt.MinimalInstance("row", BoardRoom.Lesson, "neither"));
        var text = DrawerPrompt.Text(neither, BoardRoom.Lesson, "a row", "none");
        Assert.Contains(replies[0] + "\n", text, StringComparison.Ordinal);
        Assert.DoesNotContain("{{SHAPE}}", text, StringComparison.Ordinal);
    }
}
