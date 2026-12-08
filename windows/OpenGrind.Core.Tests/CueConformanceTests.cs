using System.Runtime.CompilerServices;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// The C# runner of the conformance set: jobs/verify/conformance is written only by the reference reading, and
/// the cue reader must give its answers. The cases are read from the directory, whatever is there, in place (the Mac's runner
/// reads the same files); set OPENGRIND_CONFORMANCE to run another copy of the set.
public class CueConformanceTests
{
    private static string Root([CallerFilePath] string file = "")
    {
        if (Environment.GetEnvironmentVariable("OPENGRIND_CONFORMANCE") is { Length: > 0 } dir) return dir;
        return Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(file)))!, "jobs", "verify", "conformance");
    }

    private static readonly string Path0 = Root();

    internal static JSONValue Json(string path) => JSONValue.Parse(File.ReadAllBytes(Path.Combine(Path0, path)));

    internal static List<JSONValue> Cases(string path) => Json(path)["cases"]!.ArrayValue!;

    /// Every case file of a folder, by name.
    internal static List<string> Files(string folder) =>
        Directory.GetFiles(Path.Combine(Path0, folder)).Select(Path.GetFileName).OfType<string>().Where(f => f.EndsWith(".json", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal).Select(f => $"{folder}/{f}").ToList();

    /// A case's `now` in the reader's own type.
    private static CueNow Now(JSONValue? value) =>
        JsonSerializer.Deserialize(value!.CompactText, CoreJson.Default.CueNow)!;

    [Fact]
    public void EveryCueCaseReadsAsTheReference()
    {
        // Every cue file the index lists: cues/, runs/cues.json (run and step) and live/cues.json (try read against the learner's
        // last turn). Each case's now names the client verbs it reads with.
        var listed = Json("index.json")["files"]!.ArrayValue!.Select(v => v.StringValue!).ToList();
        var files = listed.Where(f => f.StartsWith("cues/", StringComparison.Ordinal) || f.EndsWith("/cues.json", StringComparison.Ordinal)).ToList();
        Assert.True(files.Contains("runs/cues.json") && files.Contains("live/cues.json"));
        Assert.NotEmpty(files);
        var count = 0;
        var failures = new List<string>();
        foreach (var file in files)
        {
            foreach (var c in Cases(file))
            {
                if (c["needs"]?.ArrayValue is { Count: > 0 }) continue;
                var id = c["id"]?.StringValue ?? "?";
                var inner = c["inner"]!.StringValue!;
                var @out = c["out"]!;
                var read = CueReader.Read(inner, Now(c["now"]));
                count += 1;
                // The tag: null, or its text and each kept cue's verb, text and (when the case has them) args, in order.
                if (@out["tag"] is { } tag && tag is not JSONValue.Null)
                {
                    if (read.Tag?.Text != tag["text"]?.StringValue) failures.Add($"{id} {file}: tag text");
                    var cues = tag["cues"]?.ArrayValue ?? [];
                    if (!(read.Tag?.Cues.Select(cue => cue.Verb).SequenceEqual(cues.Select(cue => cue["verb"]?.StringValue ?? "")) ?? false))
                        failures.Add($"{id} {file}: verbs");
                    if (!(read.Tag?.Cues.Select(cue => cue.Text).SequenceEqual(cues.Select(cue => cue["text"]?.StringValue ?? "")) ?? false))
                        failures.Add($"{id} {file}: texts");
                    for (var i = 0; i < cues.Count; i++)
                    {
                        if (cues[i]["args"] is not { } args || read.Tag?.Cues.ElementAtOrDefault(i)?.Args is not { } mine) continue;
                        if (!new JSONValue.Object(mine).Equals(args)) failures.Add($"{id} {file}: args of cue {i}");
                    }
                }
                else if (read.Tag is not null)
                {
                    failures.Add($"{id} {file}: {inner} should keep nothing, kept {string.Join(", ", read.Tag.Cues.Select(cue => cue.Text))}");
                }
                var drops = @out["drops"]?.ArrayValue ?? [];
                if (!read.Drops.Select(d => d.Cue).SequenceEqual(drops.Select(d => d["cue"]?.StringValue ?? "")))
                    failures.Add($"{id} {file}: dropped cues of {inner}");
                if (!read.Drops.Select(d => RawEnum.Of(d.Code)).SequenceEqual(drops.Select(d => d["code"]?.StringValue ?? "")))
                    failures.Add($"{id} {file}: drop codes of {inner}");
                if (!read.Drops.All(d => d.Hint.Length > 0)) failures.Add($"{id}: every drop has a hint");
                // cues/hints.json gives each drop's hint, compared exactly: the place a cue stops fitting and a worked number's hint.
                for (var i = 0; i < drops.Count; i++)
                {
                    if (drops[i]["hint"]?.StringValue is not { } hint) continue;
                    if (read.Drops.ElementAtOrDefault(i)?.Hint != hint) failures.Add($"{id} {file}: hint of drop {i}");
                }
                if (@out["counts"] is { } counts)
                {
                    var expected = new CueCounts((int)(counts["cues"]?.IntValue ?? -1), (int)(counts["points"]?.IntValue ?? -1), (int)(counts["steps"]?.IntValue ?? 0));
                    if (read.Counts != expected) failures.Add($"{id} {file}: counts");
                }
            }
        }
        Assert.Empty(failures);
        Assert.True(count > 0);
    }

    /// Rights for every room and has: the client's verbs in client.json's order, as `CueRights.verbs` gives them, and the grammar's
    /// verbs as a set.
    [Fact]
    public void RightsAreTheReferences()
    {
        var failures = new List<string>();
        foreach (var c in Cases("rights.json"))
        {
            var id = c["id"]?.StringValue ?? "?";
            var room = RawEnum.Parse<BoardRoom>(c["room"]?.StringValue ?? "")!.Value;
            var has = JsonSerializer.Deserialize(c["has"]!.CompactText, CoreJson.Default.BoardHas)!;
            if (!CueReader.Rights(room, has).SetEquals((c["verbs"]?.ArrayValue ?? []).Select(v => v.StringValue!))) failures.Add($"{id}: rights");
            // The reference has no record flag: its client verbs are a recording session's, and one that records nothing lacks try.
            var client = (c["client"]?.ArrayValue ?? []).Select(v => v.StringValue!).ToList();
            if (!CueRights.Verbs(room, has, BoardDrawingPolicy.Teaching, records: true).SequenceEqual(client)) failures.Add($"{id}: client verbs");
            if (!CueRights.Verbs(room, has, BoardDrawingPolicy.Teaching).SequenceEqual(client.Where(v => v != "try"))) failures.Add($"{id}: unrecorded verbs");
            if (CueRights.Verbs(room, has, BoardDrawingPolicy.Off).Count != 0) failures.Add($"{id}: off");
        }
        Assert.Empty(failures);
    }

    [Fact]
    public void TypedNumbersAreTheReferences()
    {
        var failures = new List<string>();
        foreach (var c in Cases("typed.json"))
        {
            var expected = (c["out"]?.ArrayValue ?? []).Select(v => v.StringValue!);
            if (!CueReader.TypedNumbers(c["text"]?.StringValue ?? "").SequenceEqual(expected)) failures.Add(c["id"]?.StringValue ?? "?");
        }
        Assert.Empty(failures);
    }

    /// `formats/cues.json` reading.forms, round three's R1: cues/values.json holds notes with values in many written forms, read
    /// as every cue case is; this only makes sure the file is there and has both outcomes.
    [Fact]
    public void ValuesAreRead()
    {
        var cases = Cases("cues/values.json");
        var kept = cases.Where(c => c["out"]?["tag"]?.ObjectValue is not null).ToList();
        Assert.True(kept.Count > 0 && kept.Count < cases.Count);
    }

    /// Every worked line of every conformance sheet, rendered with the client's verbs, is a tag the reader keeps whole in that
    /// sheet's room on that question: the sheet never teaches a line the reader drops. Each line is read on its own, with the
    /// numbers it holds taken as said, since a worked line's values come from the statement's example.
    [Fact]
    public void EveryWorkedLineOfASheetIsKept()
    {
        var client = ClientInfo.Current.Verbs;
        var lines = 0;
        var failures = new List<string>();
        foreach (var file in Files("sheets"))
        {
            var sheet = Json(file);
            var facts = sheet["facts"]!;
            var has = CueRights.Has(facts);
            var sets = sheet["sets"]?.ObjectValue ?? [];
            // A case with `as` holds the text of the case at that index: with draw among the client's verbs, a question with no
            // tests gives the client's set the same sheet as every verb's.
            var texts = new List<string>();
            foreach (var c in sheet["cases"]?.ArrayValue ?? [])
            {
                var own = c["text"]?.StringValue ?? (c["as"]?.IntValue is { } at && at < texts.Count ? texts[(int)at] : null);
                texts.Add(own ?? "");
                if (c["set"]?.StringValue is not { } set || !(sets.GetValueOrDefault(set)?.ArrayValue?.Select(v => v.StringValue).SequenceEqual(client) ?? false)
                    || own is not { } text || RawEnum.Parse<BoardRoom>(c["room"]?.StringValue) is not { } room) continue;
                foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (!line.StartsWith("[BOARD ", StringComparison.Ordinal) || !line.EndsWith(']')) continue;
                    var inner = line[1..^1];
                    var now = new CueNow(room, has, client, said: CueReader.TypedNumbers(inner));
                    var read = CueReader.Read(inner, now);
                    lines += 1;
                    if (read.Drops.Count != 0)
                        failures.Add($"{file} {room}: {line} dropped {string.Join(", ", read.Drops.Select(d => $"{RawEnum.Of(d.Code)} {d.Cue}"))}");
                }
            }
        }
        Assert.Empty(failures);
        Assert.True(lines > 0);
    }
}
