using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// The spec.json every harness reads. Expected values are deliberately absent: the candidate's process never sees them, and
/// comparison happens here.
internal sealed record HarnessSpec
{
    public Signature Signature { get; set; }
    /// The function or class name to look up, spelled the way this language calls it.
    public string Entry { get; set; }
    /// Design problems: operation name in the tests → method name in this language.
    public Dictionary<string, string> MethodNames { get; set; }
    /// The file holding the candidate's code, for mapping stack frames to lines.
    public string SourceFile { get; set; }
    /// Positional arguments per test (design tests: `[ops, opArgs]`).
    public List<List<JSONValue>> Tests { get; set; }
    /// Captured output per test, in characters (bytes for Java and C++).
    public int OutputLimit { get; set; }
    /// The project's relative paths, entry first, for naming the file of a stack frame.
    /// Null, and so absent from spec.json, for a run of one file: then a spec is what it always was.
    public List<string>? Files { get; set; }
    /// The Java worker stack in MB, for a Codebase phase that sets one. Null, and absent, for the harness's own.
    public int? StackMb { get; set; }

    public HarnessSpec(Signature signature, CodeLanguage language, string sourceFile, List<TestCase> tests, int outputLimit, List<string>? files = null,
        int? stackMb = null)
    {
        Signature = signature;
        SourceFile = sourceFile;
        OutputLimit = outputLimit;
        Files = files;
        StackMb = stackMb;
        switch (signature)
        {
            case Signature.Function f:
                Entry = Naming.Member(f.Value.Name, language);
                MethodNames = [];
                break;
            case Signature.Design d:
                Entry = d.Value.ClassName;
                MethodNames = [];
                foreach (var method in d.Value.Methods) MethodNames.TryAdd(method.Name, Naming.Member(method.Name, language));
                break;
            default:
                throw new ArgumentException("unknown signature");
        }
        Tests = tests.Select(t => NormalizedArguments(t.Args, signature)).ToList();
    }

    /// Design tests may name operations in snake_case (as the signature does) or camelCase (as judges usually do). Harnesses
    /// receive the signature's spelling only.
    public static List<JSONValue> NormalizedArguments(List<JSONValue> args, Signature signature)
    {
        if (signature is not Signature.Design d || args.Count != 2 || args[0] is not JSONValue.Array ops) return args;
        var names = d.Value.Methods.Select(m => m.Name).ToHashSet();
        var byCamelCase = new Dictionary<string, string>();
        foreach (var method in d.Value.Methods) byCamelCase.TryAdd(Naming.CamelCase(method.Name), method.Name);
        var normalized = ops.Value.Select((op, index) =>
        {
            if (index == 0 || op is not JSONValue.String name || names.Contains(name.Value) || !byCamelCase.TryGetValue(name.Value, out var canonical))
                return op;
            return (JSONValue)new JSONValue.String(canonical);
        }).ToList();
        return [new JSONValue.Array(normalized), args[1]];
    }
}

/// One line of results.jsonl.
internal sealed record HarnessRecord
{
    [JsonConverter(typeof(RawEnum<EventType>))]
    public enum EventType { Start, Case, Fatal, Done }

    [JsonRequired] public EventType Event { get; set; }
    public int? Index { get; set; }
    /// Case records: true if the call returned, false if it raised.
    public bool? Ok { get; set; }
    [JsonConverter(typeof(JSONValue.OptionalCoding))] public JSONValue? Actual { get; set; }
    public double? Ms { get; set; }
    public string? Stdout { get; set; }
    public bool? Truncated { get; set; }
    public string? Error { get; set; }
    /// "exception", "memory" or "internal" for failed cases; "compile", "load" or "internal" for fatal records.
    public string? Kind { get; set; }
    public string? Message { get; set; }

    public HarnessRecord(EventType @event) { Event = @event; }

    [JsonConstructor] internal HarnessRecord() { }
}

/// Reads results.jsonl as the harness appends to it, one complete line at a time.
internal sealed class ResultsLog : IDisposable
{
    private readonly FileStream handle;
    private readonly List<byte> pending = [];

    public ResultsLog(string path)
    {
        System.IO.File.WriteAllBytes(path, []);
        handle = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
    }

    public void Dispose() => handle.Dispose();

    /// Records completed since the last call. A partial last line waits for the next call.
    public List<HarnessRecord> Poll()
    {
        var buffer = new byte[64 << 10];
        int read;
        try
        {
            while ((read = handle.Read(buffer, 0, buffer.Length)) > 0) pending.AddRange(buffer.AsSpan(0, read));
        }
        catch (IOException)
        {
            return [];
        }
        var records = new List<HarnessRecord>();
        int newline;
        while ((newline = pending.IndexOf((byte)'\n')) >= 0)
        {
            var line = pending.GetRange(0, newline).ToArray();
            pending.RemoveRange(0, newline + 1);
            if (Record(line) is { } record) records.Add(record);
        }
        return records;
    }

    /// A line that doesn't decode must not vanish: a missing `case` record became "no result", which made a plain wrong answer read
    /// as "The runner failed".
    public static HarnessRecord? Record(byte[] line)
    {
        try { return JSONValue.Decode(RunnerJson.Reading.GetTypeInfo<HarnessRecord>(), line); } catch (Exception) { }
        // The candidate's text can reach the file as something the decoder rejects: C++ copies bytes as they are (a stray byte, or
        // output cut mid-character at the capture limit), and JavaScript and Java can hold unpaired UTF-16 surrogates. Both become
        // U+FFFD, which is what Java's byte-based capture already shows.
        var repaired = Encoding.UTF8.GetBytes(ReplacingLoneSurrogateEscapes(Encoding.UTF8.GetString(line)));
        Exception failure;
        try
        {
            return JSONValue.Decode(RunnerJson.Reading.GetTypeInfo<HarnessRecord>(), repaired);
        }
        catch (Exception error)
        {
            failure = error;
        }
        // Still unreadable: the returned value is beyond what the decoder takes (arrays nested more than 512 deep, numbers past
        // Double's range). That test fails with the reason; the others keep their results.
        if (CaseIndex(repaired) is not { } index) return null;
        return new HarnessRecord(HarnessRecord.EventType.Case)
        {
            Index = index,
            Ok = false,
            Kind = "exception",
            Error = $"The runner couldn't read the returned value ({Reason(failure)})",
        };
    }

    internal sealed record Header
    {
        [JsonRequired] public HarnessRecord.EventType Event { get; set; }
        public int? Index { get; set; }
    }

    /// Every harness writes `event` and `index` first, so the index survives a body the parser gives up on (nesting is checked
    /// before any key is decoded).
    private static int? CaseIndex(byte[] line)
    {
        try
        {
            var header = JSONValue.Decode(RunnerJson.Reading.GetTypeInfo<Header>(), line);
            return header.Event == HarnessRecord.EventType.Case ? header.Index : null;
        }
        catch (Exception) { }
        var text = Encoding.UTF8.GetString(line, 0, Math.Min(64, line.Length));
        var match = Regex.Match(text, @"^\{""event"":""case"",""index"":(\d+)[,}]");
        return match.Success && int.TryParse(match.Groups[1].Value, out var index) ? index : null;
    }

    private static string Reason(Exception error)
    {
        var message = error.Message;
        // System.Text.Json adds where it was ("Path: $.actual | LineNumber: 0 | …"); the reason is the part before.
        var cut = message.IndexOf(" Path: ", StringComparison.Ordinal);
        if (cut > 0) message = message[..cut];
        return message.Trim('.', ' ');
    }

    /// JSON text with every `\uD800`–`\uDFFF` escape that isn't half of a pair replaced by `�`. A JSON string can't hold a raw
    /// surrogate (it isn't UTF-8), so escapes are the only form one can take.
    public static string ReplacingLoneSurrogateEscapes(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        if (Array.IndexOf(bytes, (byte)'\\') < 0) return text;
        int? Unit(int i)
        {
            if (!(i + 5 < bytes.Length && bytes[i] == (byte)'\\' && bytes[i + 1] == (byte)'u')) return null;
            var hex = Encoding.ASCII.GetString(bytes, i + 2, 4);
            return int.TryParse(hex, System.Globalization.NumberStyles.AllowHexSpecifier, null, out var value) && hex.All(Uri.IsHexDigit) ? value : null;
        }
        var replacement = Encoding.UTF8.GetBytes("�");
        var output = new List<byte>(bytes.Length);
        var index = 0;
        while (index < bytes.Length)
        {
            if (bytes[index] != (byte)'\\' || index + 1 >= bytes.Length)
            {
                output.Add(bytes[index]);
                index += 1;
                continue;
            }
            if (Unit(index) is not { } code)
            {
                // Any other escape, `\\` included: copy both bytes so the next one isn't misread.
                output.Add(bytes[index]);
                output.Add(bytes[index + 1]);
                index += 2;
                continue;
            }
            if (code is >= 0xD800 and <= 0xDBFF)
            {
                if (Unit(index + 6) is { } low && low is >= 0xDC00 and <= 0xDFFF)
                {
                    output.AddRange(bytes.AsSpan(index, 12));
                    index += 12;
                    continue;
                }
                output.AddRange(replacement);
            }
            else if (code is >= 0xDC00 and <= 0xDFFF)
            {
                output.AddRange(replacement);
            }
            else
            {
                output.AddRange(bytes.AsSpan(index, 6));
            }
            index += 6;
        }
        return Encoding.UTF8.GetString(output.ToArray());
    }
}
