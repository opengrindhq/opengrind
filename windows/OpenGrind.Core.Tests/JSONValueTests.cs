using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core.Tests;

/// `JSONValue` has two ways in, `Parse` and `Decode` (which reads every `JSONValue` inside a model as `Parse` does). Each must give exactly
/// what Swift's original probe-by-probe decoding gave, on every input, and fail where it failed. The Swift tests compare against
/// that decoding running beside them; these compare against its answers, recorded by running it
/// (`shared/fixtures/core/jsonvalue-reference.swift`): the corpus, the random numbers near the edges and the deep nesting.
public partial class JSONValueTests
{
    static string Fixture([CallerFilePath] string here = "") =>
        Path.Combine(Path.GetDirectoryName(here)!, "..", "..", "shared", "fixtures", "core", "jsonvalue-reference.json");

    /// The recorded answer for one text: null when Swift's decoder refused it.
    static JSONValue? Expected(JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Null: return null;
            case JsonValueKind.String: return JSONValue.NullValue;  // "n"
            case JsonValueKind.Array: return new JSONValue.Array(value.EnumerateArray().Select(v => Expected(v)!).ToList());
        }
        var (key, inner) = value.EnumerateObject().Select(p => (p.Name, p.Value)).Single();
        return key switch
        {
            "b" => new JSONValue.Bool(inner.GetBoolean()),
            "i" => new JSONValue.Int(long.Parse(inner.GetString()!)),
            "d" => new JSONValue.Double(BitConverter.UInt64BitsToDouble(Convert.ToUInt64(inner.GetString()!, 16))),
            "s" => new JSONValue.String(inner.GetString()!),
            "o" => new JSONValue.Object(inner.EnumerateObject().ToDictionary(p => p.Name, p => Expected(p.Value)!)),
            _ => throw new InvalidOperationException(key),
        };
    }

    /// Like `Equals`, but a double must match bit for bit, so `-0.0` and `0.0` differ.
    static bool Identical(JSONValue a, JSONValue b) => (a, b) switch
    {
        (JSONValue.Double x, JSONValue.Double y) => BitConverter.DoubleToInt64Bits(x.Value) == BitConverter.DoubleToInt64Bits(y.Value),
        (JSONValue.Array x, JSONValue.Array y) => x.Value.Count == y.Value.Count && x.Value.Zip(y.Value).All(p => Identical(p.First, p.Second)),
        (JSONValue.Object x, JSONValue.Object y) => x.Value.Count == y.Value.Count
            && x.Value.All(p => y.Value.TryGetValue(p.Key, out var v) && Identical(p.Value, v)),
        _ => a.Equals(b),
    };

    static JSONValue? Try(Func<JSONValue> read)
    {
        try { return read(); } catch (JsonException) { return null; }
    }

    /// Every way in, against the recording: one line per disagreement.
    static List<string> Disagreements(string text, JSONValue? reference)
    {
        var data = Encoding.UTF8.GetBytes(text);
        var paths = new (string, JSONValue?)[]
        {
            ("Parse(byte[])", Try(() => JSONValue.Parse(data))),
            ("Parse(string)", Try(() => JSONValue.Parse(text))),
            ("Decode", Try(() => JSONValue.Decode(CoreJson.Default.JSONValue, data))),
        };
        return paths.Where(p => !(reference is null && p.Item2 is null) && !(reference is not null && p.Item2 is not null && Identical(reference, p.Item2)))
            .Select(p => $"{p.Item1} on {text[..Math.Min(80, text.Length)]}: {p.Item2?.CompactText ?? "error"}, reference {reference?.CompactText ?? "error"}")
            .ToList();
    }

    static List<(string Text, JSONValue? Value)> Recorded()
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(Fixture()), new JsonDocumentOptions { MaxDepth = 1024 });
        return document.RootElement.GetProperty("cases").EnumerateArray()
            .Select(c => (c.GetProperty("text").GetString()!, Expected(c.GetProperty("value")))).ToList();
    }

    /// The corpus, the random numbers and the deep documents of the Swift suite, against what Swift's decoder gave on each.
    /// (Swift's `agreesWithReference`, `randomNumbers` and `deepNesting`.)
    [Fact]
    public void AgreesWithReference()
    {
        var cases = Recorded();
        Assert.True(cases.Count > 4_000);
        var problems = cases.SelectMany(c => Disagreements(c.Text, c.Value)).ToList();
        Assert.True(problems.Count == 0, string.Join("\n", problems.Take(40)));
    }

    /// The runner reads a test's result on a worker thread: nothing that reads a value may need a stack frame per level.
    [Fact]
    public void DeepNestingOnASmallStack()
    {
        var problems = new List<string>();
        var thread = new Thread(() =>
        {
            foreach (var depth in new[] { 300, 500, 512 })
            {
                var text = new string('[', depth) + "1" + new string(']', depth);
                var data = Encoding.UTF8.GetBytes(text);
                JSONValue expected = 1;
                for (var i = 0; i < depth; i++) expected = new JSONValue.Array([expected]);
                if (!Equals(Try(() => JSONValue.Parse(data)), expected)) problems.Add($"parse at depth {depth}");
                if (!Equals(Try(() => JSONValue.Decode(CoreJson.Default.JSONValue, data)), expected)) problems.Add($"decode at depth {depth}");
                var wrapped = Encoding.UTF8.GetBytes($"{{\"actual\": {text}}}");
                if (depth < 512 && !Equals(Try(() => JSONValue.Decode(CoreJson.Default.DictionaryStringJSONValue, wrapped)["actual"]), expected))
                    problems.Add($"decode inside an object at depth {depth}");
                if (depth == 512 && Try(() => JSONValue.Parse(Encoding.UTF8.GetBytes("[" + text + "]"))) is not null) problems.Add("513 levels accepted");
            }
        }, 512 << 10);
        thread.Start();
        thread.Join();
        Assert.Empty(problems);
    }

    /// The values inside a decoded model come from the right place: through objects and lists, optionals and nesting.
    public sealed record Model
    {
        public sealed record Case
        {
            [JsonRequired] public string Id { get; set; } = "";
            [JsonRequired] public List<JSONValue> Args { get; set; } = [];
            [JsonRequired] public JSONValue Expected { get; set; } = null!;
            [JsonConverter(typeof(JSONValue.OptionalCoding))] public JSONValue? Note { get; set; }
        }

        [JsonRequired] public List<Case> Cases { get; set; } = [];
        [JsonRequired] public Dictionary<string, JSONValue> Extra { get; set; } = [];
        [JsonRequired] public List<List<JSONValue>> Nested { get; set; } = [];
    }

    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, RespectNullableAnnotations = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, AllowTrailingCommas = true, MaxDepth = 1024)]
    [JsonSerializable(typeof(Model))]
    [JsonSerializable(typeof(List<int>))]
    internal partial class ValueJson : JsonSerializerContext;

    [Fact]
    public void ModelPaths()
    {
        // The scalars Swift reads.
        var recorded = Recorded().Take(51)
            .Where(c => c.Value is not null && c.Text.Length > 0 && c.Text[0] is not ('[' or '{' or ' ' or '﻿')).ToList();
        var cases = recorded.Select((c, i) =>
            $"{{\"id\": \"c{i}\", \"args\": [{c.Text}, [{c.Text}, {{\"x\": {c.Text}}}]], \"expected\": {c.Text}{(i % 2 == 0 ? $", \"note\": {c.Text}" : "")}}}");
        var text = $"{{\"cases\": [{string.Join(", ", cases)}], \"extra\": {{\"a\": [true, 1], \"b\": null}}, \"nested\": [[1, true], [], [\"s\", 2.5]]}}";
        var model = JSONValue.Decode(ValueJson.Default.Model, Encoding.UTF8.GetBytes(text));
        Assert.Equal(recorded.Count, model.Cases.Count);
        for (var i = 0; i < recorded.Count; i++)
        {
            var value = recorded[i].Value!;
            var c = model.Cases[i];
            Assert.Equal($"c{i}", c.Id);
            Assert.True(Identical(new JSONValue.Array(c.Args), new JSONValue.Array([value, new JSONValue.Array([value, new JSONValue.Object(new() { ["x"] = value })])])), c.Id);
            Assert.True(Identical(c.Expected, value), c.Id);
            // A JSON null under an optional is no value, as Swift's decodeIfPresent reads it.
            if (i % 2 == 0 && value is not JSONValue.Null) Assert.True(c.Note is not null && Identical(c.Note, value), c.Id);
            else Assert.Null(c.Note);
        }
        Assert.Equal(new JSONValue.Object(model.Extra), (JSONValue)new Dictionary<string, JSONValue> { ["a"] = new List<JSONValue> { true, 1 }, ["b"] = JSONValue.NullValue });
        Assert.Equal(new JSONValue.Array([1, true]) as JSONValue, new JSONValue.Array(model.Nested[0]));
    }

    [Fact]
    public void BooleansStayBooleans()
    {
        var data = Encoding.UTF8.GetBytes("[true, 1, false, 0, 1.0, [true], {\"t\": true, \"one\": 1}]");
        JSONValue expected = new List<JSONValue>
        {
            true, 1, false, 0, 1, new List<JSONValue> { true }, new Dictionary<string, JSONValue> { ["t"] = true, ["one"] = 1 },
        };
        Assert.Equal(expected, JSONValue.Parse(data));
        Assert.Equal(expected, JSONValue.Decode(CoreJson.Default.JSONValue, data));
        Assert.Equal(expected, JsonSerializer.Deserialize(data, CoreJson.Default.JSONValue));
    }

    [Fact]
    public void Errors()
    {
        Assert.ThrowsAny<JsonException>(() => JSONValue.Parse("[1, 2"));
        Assert.ThrowsAny<JsonException>(() => JSONValue.Decode(ValueJson.Default.ListInt32, Encoding.UTF8.GetBytes("[1, true]")));
        Assert.ThrowsAny<JsonException>(() => JSONValue.Decode(ValueJson.Default.Model, Encoding.UTF8.GetBytes("{\"cases\": 1}")));
    }

    /// Compact text is Swift's: sorted keys, slashes as they are, whole doubles without `.0`, exponents as Swift writes them.
    [Fact]
    public void CompactTextIsSwifts()
    {
        JSONValue value = new Dictionary<string, JSONValue>
        {
            ["s"] = "a\u0001\u001f\u007f\u2028/\b\fé😀\"\\", ["B"] = "x", ["a"] = "y", ["é"] = "z", ["Z"] = "w", ["_"] = "u",
        };
        Assert.Equal("{\"B\":\"x\",\"Z\":\"w\",\"_\":\"u\",\"a\":\"y\",\"s\":\"a\\u0001\\u001f\u007f\u2028/\\b\\fé😀\\\"\\\\\",\"é\":\"z\"}", value.CompactText);
        // Recorded from Swift's JSONEncoder on the same doubles.
        double[] doubles = [100.0, 1e-5, 1e21, 1e15, 1e16, 1e17, 0.1, 1.5e300, 5e-324, 123456789.123, -0.0, 0.0001, 12345678901234567.0, 2.5, 1e300];
        Assert.Equal("[100,1e-05,1e+21,1000000000000000,1e+16,1e+17,0.1,1.5e+300,5e-324,123456789.123,-0,0.0001,1.2345678901234568e+16,2.5,1e+300]",
            new JSONValue.Array(doubles.Select(d => (JSONValue)d).ToList()).CompactText);
    }
}
