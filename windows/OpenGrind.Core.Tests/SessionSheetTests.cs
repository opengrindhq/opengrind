using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// The app's session sheet against the reference's: every file under jobs/verify/conformance/sheets, whatever
/// files are there, renders byte for byte. sheet.py writes them from the dev draw; a case with `as` expects the text of the
/// case at that index.
public class SessionSheetTests
{
    private static string Folder([CallerFilePath] string file = "") =>
        Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(file)))!, "jobs", "verify", "conformance", "sheets");

    private static readonly string FolderPath = Folder();

    private static List<string> Files() =>
        Directory.GetFiles(FolderPath).Where(f => f.EndsWith(".json", StringComparison.Ordinal)).OrderBy(Path.GetFileName, StringComparer.Ordinal).ToList();

    private static JSONValue Read(string path) => JSONValue.Parse(File.ReadAllBytes(path));

    [Fact]
    public void EveryConformanceSheetRendersByteForByte()
    {
        var files = Files();
        Assert.True(files.Count > 0, $"no sheets under {FolderPath}");
        var compared = 0;
        var failures = new List<string>();
        foreach (var path in files)
        {
            var file = Read(path);
            var name = Path.GetFileName(path);
            var facts = new SheetFacts(file["facts"]!);
            var sets = file["sets"]!.ObjectValue!;
            var cases = file["cases"]!.ArrayValue!;
            var texts = new List<string>();
            for (var index = 0; index < cases.Count; index++)
            {
                var c = cases[index];
                var room = RawEnum.Parse<BoardRoom>(c["room"]?.StringValue)!.Value;
                var set = c["set"]!.StringValue!;
                var verbs = sets[set].ArrayValue!.Select(v => v.StringValue!).ToList();
                var when = RawEnum.Parse<SheetWhen>(c["when"]?.StringValue)!.Value;
                var want = c["text"]?.StringValue ?? texts[(int)c["as"]!.IntValue!.Value];
                texts.Add(want);
                // record: the caller records the learner's runs (formats/sheet.json session.build.record).
                var have = new SessionSheet(facts, room, verbs, when, records: c["record"]?.BoolValue ?? false).Text;
                if (have != want)
                {
                    var a = want.Split('\n');
                    var b = have.Split('\n');
                    var line = a.Zip(b).Select((pair, i) => (pair, i)).FirstOrDefault(x => x.pair.First != x.pair.Second, (default, -1)).Item2;
                    if (line < 0) line = Math.Min(a.Length, b.Length);
                    failures.Add($"{name} case {index} ({RawEnum.Of(room)}, {set}, {RawEnum.Of(when)}) differs at line {line + 1}:\n"
                        + $"want: {(line < a.Length ? a[line] : "<end>")}\nhave: {(line < b.Length ? b[line] : "<end>")}");
                }
                compared += 1;
            }
        }
        Assert.Empty(failures);
        Assert.True(compared > 0);
    }

    /// Every worked line a sheet shows is read whole and allowed: drawn by rule for each question of the dev draw (a spread of
    /// the catalog), in every room, with every verb this client performs and with each verb alone, every line goes through the
    /// cue reader as a tag of its own and keeps its one cue with no drop.
    [Fact]
    public void EveryWorkedLineIsReadWholeAndAllowed()
    {
        var client = ClientInfo.Current.Verbs;
        var read = 0;
        var failures = new List<string>();
        foreach (var path in Files())
        {
            var name = Path.GetFileName(path);
            var json = Read(path)["facts"]!;
            var facts = new SheetFacts(json);
            var has = CueRights.Has(json);
            foreach (var room in Enum.GetValues<BoardRoom>())
            {
                foreach (var verbs in new[] { client }.Concat(client.Select(v => new List<string> { v })))
                {
                    foreach (var (verb, line) in new SessionSheet(facts, room, verbs).WorkedLines.OrderBy(p => p.Key, StringComparer.Ordinal))
                    {
                        var got = CueReader.Read("BOARD " + line, new CueNow(room, has, client));
                        if (got.Drops.Count != 0) failures.Add($"{name} {RawEnum.Of(room)} {verb}: {line} dropped: {string.Join(", ", got.Drops.Select(d => d.Hint))}");
                        if (got.Tag?.Cues.Count != 1) failures.Add($"{name} {RawEnum.Of(room)} {verb}: {line} kept no cue");
                        read += 1;
                    }
                }
            }
        }
        Assert.Empty(failures);
        Assert.True(read > 0);
    }

    [Fact]
    public void FactsKeepTheirJSON()
    {
        var file = Files().First();
        var json = Read(file)["facts"]!;
        var facts = JsonSerializer.Deserialize(JsonSerializer.SerializeToUtf8Bytes(new SheetFacts(json), CoreJson.Default.SheetFacts), CoreJson.Default.SheetFacts)!;
        Assert.Equal(json, facts.Json);
    }

    /// C2 and C4 of the wave-1 findings: the sheet gives each mark's word limit, and each menu figure on a line of its own with
    /// what it shows, its parts' ids beside the words on screen, and the parts a later group adds. Old facts, with none of these,
    /// still render.
    [Fact]
    public void TheMenuGivesWhatEachFigureShowsAndTheLimitsGiveEachMarksWords()
    {
        var json = Read(Files().First())["facts"]!;
        var facts = new Dictionary<string, JSONValue>(((JSONValue.Object)json).Value);
        var figure = JSONValue.Parse("""
            {"id": "f", "parts": ["a", "b-c"], "groups": ["one", "two"], "caption": "What it shows",
             "labels": [["a", "Words on screen"]], "adds": [["two", ["b-c"]]]}
            """);
        var old = JSONValue.Parse("""{"id": "g", "parts": [], "groups": []}""");
        facts["figures"] = new JSONValue.Array([figure, old]);
        var text = new SessionSheet(new SheetFacts(new JSONValue.Object(facts)), BoardRoom.Lesson, ClientInfo.Current.Verbs).Text;
        Assert.True(text.Contains("- f: What it shows (parts a \"Words on screen\", b-c; groups one, two adds b-c)\n", StringComparison.Ordinal), text);
        // R8 of round three: a figure with no part ids says how it is reached, here by all alone; and a note likewise.
        Assert.True(text.Contains("\n- g (no part ids: all)\n", StringComparison.Ordinal), text);
        Assert.True(text.Contains("\n- A note is reached by all, or by its words in double quotes.\n", StringComparison.Ordinal), text);
        Assert.True(text.Contains(" The WORDS of pointer are at most 16 characters.", StringComparison.Ordinal), text);
    }

    /// R9 of round three: an interview lists only verbs that can work. On a class question no parameter is passed and no table
    /// is there, so put names nothing and is not listed; and clear's worked line names no stored figure, which an interview
    /// never shows.
    [Fact]
    public void AnInterviewListsOnlyVerbsThatCanWork()
    {
        JSONValue? classFacts = null, menuFacts = null;
        foreach (var path in Files())
        {
            var facts = Read(path)["facts"]!;
            var passed = (facts["params"]?.ArrayValue ?? []).Any(p => p["passed"]?.BoolValue == true);
            if (classFacts is null && facts["class"] is { } klass && klass is not JSONValue.Null && !passed && (facts["tables"]?.ArrayValue ?? []).Count == 0
                && facts["has"]?["tests"]?.BoolValue == true) classFacts = facts;
            if (menuFacts is null && (facts["figures"]?.ArrayValue ?? []).Count > 0 && facts["has"]?["tests"]?.BoolValue != true) menuFacts = facts;
        }
        var verbs = ClientInfo.Current.Verbs;
        var onClass = new SessionSheet(new SheetFacts(classFacts!), BoardRoom.Interview, verbs);
        Assert.True(!onClass.ListedVerbs.Contains("put") && onClass.ListedVerbs.Contains("see"), string.Join(",", onClass.ListedVerbs));
        Assert.Contains("put", new SessionSheet(new SheetFacts(classFacts!), BoardRoom.Lesson, verbs).ListedVerbs);
        var onMenu = new SessionSheet(new SheetFacts(menuFacts!), BoardRoom.Interview, verbs);
        // An interview may show a figure's example groups, and clear then names the first such figure.
        Assert.True(onMenu.WorkedLines.GetValueOrDefault("clear") == "clear" || onMenu.ListedVerbs.Contains("show"), string.Join(",", onMenu.WorkedLines));
    }

    [Fact]
    public void NoVerbMeansNoWorkedLine()
    {
        foreach (var path in Files())
        {
            var facts = new SheetFacts(Read(path)["facts"]!);
            foreach (var room in Enum.GetValues<BoardRoom>())
            {
                var sheet = new SessionSheet(facts, room, []);
                Assert.Empty(sheet.ListedVerbs);
                Assert.DoesNotContain("[BOARD", sheet.Text, StringComparison.Ordinal);
            }
        }
    }

    /// A number in a sheet is written as figure.json placeholders.shown says (R10): every case of the conformance set's numbers.
    [Fact]
    public void NumbersAreWrittenAsTheReferenceWritesThem()
    {
        var cases = Read(Path.Combine(Path.GetDirectoryName(FolderPath)!, "numbers.json"))["cases"]!.ArrayValue!;
        Assert.NotEmpty(cases);
        var failures = new List<string>();
        foreach (var c in cases)
        {
            var text = c["value"]!.StringValue!;
            var value = text switch
            {
                "Infinity" => double.PositiveInfinity,
                "-Infinity" => double.NegativeInfinity,
                "NaN" => double.NaN,
                _ => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture),
            };
            if (SessionSheet.SessionSheetNumberText(value) != c["out"]?.StringValue) failures.Add(text);
        }
        Assert.Empty(failures);
    }
}
