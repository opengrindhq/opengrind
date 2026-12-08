using System.Text;
using OpenGrind.Core;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Dossier.Tests;

// Dossier schema.
public class DossierSchemaTests
{
    public static TheoryData<string> SchemaNames => ["dossier", "draft"];

    private static JSONValue Schema(string name) => name == "dossier" ? DossierSchema.Dossier : DossierSchema.Draft;

    /// Keywords Claude structured outputs accept that the schema uses. Anything else
    /// (minLength, minimum, pattern, oneOf, …) is either rejected by the API or not needed.
    private static readonly HashSet<string> AllowedKeywords =
    [
        "type", "properties", "required", "additionalProperties", "items", "enum", "const", "anyOf", "$ref", "$defs", "description",
    ];

    private static JSONValue J(string json) => JSONValue.Parse(json);

    // MARK: - Structured-output rules

    /// follows the structured-output rules
    [Theory, MemberData(nameof(SchemaNames))]
    public void FollowsStructuredOutputRules(string name)
    {
        var schema = Schema(name);
        var problems = new List<string>();
        Walk(schema, name, problems);
        Assert.True(problems.Count == 0, string.Join("\n", problems));
        Assert.Equal<JSONValue?>("object", schema["type"]);
    }

    /// every $ref resolves and no definition refers back to itself
    [Theory, MemberData(nameof(SchemaNames))]
    public void ReferencesResolveWithoutRecursion(string name)
    {
        var schema = Schema(name);
        var defs = Assert.IsType<JSONValue.Object>(schema["$defs"]).Value;
        var refs = new List<string>();
        CollectRefs(schema, refs);
        foreach (var reference in refs)
        {
            Assert.True(reference.StartsWith("#/$defs/", StringComparison.Ordinal), $"{reference} is not local");
            Assert.True(defs.ContainsKey(reference[8..]), $"{reference} is dangling");
        }
        // Depth-first search for a cycle through definitions.
        bool Reaches(string start, string target, HashSet<string> seen)
        {
            var direct = new List<string>();
            CollectRefs(defs.GetValueOrDefault(start) ?? JSONValue.NullValue, direct);
            foreach (var next in direct.Select(r => r[8..]))
            {
                if (next == target) return true;
                if (seen.Add(next) && Reaches(next, target, seen)) return true;
            }
            return false;
        }
        foreach (var definition in defs.Keys)
            Assert.False(Reaches(definition, definition, []), $"definition {definition} is recursive");
    }

    /// The API allows 16 union-typed parameters and 24 optional ones per request. It isn't
    /// documented whether a `$ref` used twice counts twice, so both readings must fit.
    /// union and optional counts fit the API limits
    [Theory, MemberData(nameof(SchemaNames))]
    public void ComplexityLimits(string name)
    {
        var schema = Schema(name);
        var optional = 0;
        var unionsInDocument = 0;
        Visit(schema, node =>
        {
            if (node["anyOf"] is not null) unionsInDocument += 1;
            if (node["type"] == (JSONValue)"object")
                optional += (node["properties"]?.ObjectValue?.Count ?? 0) - (node["required"]?.ArrayValue?.Count ?? 0);
        });
        var unionsExpanded = ExpandedUnionCount(schema, schema);
        Assert.Equal(0, optional);
        Assert.True(unionsInDocument <= 16, $"{unionsInDocument} anyOf nodes in the document");
        Assert.True(unionsExpanded <= 16, $"{unionsExpanded} anyOf nodes with references expanded");
    }

    /// enumerated value types parse and print back unchanged
    [Fact]
    public void EnumeratedTypesParse()
    {
        foreach (var text in DossierSchema.ReturnTypes)
        {
            var type = ValueType.Parse(text);
            Assert.Equal(text, type.Description);
        }
        Assert.Contains("void", DossierSchema.ReturnTypes);
        Assert.DoesNotContain("void", DossierSchema.ParameterTypes);
        Assert.Contains("list<list<int>>", DossierSchema.ParameterTypes);
        Assert.Contains("list<TreeNode>", DossierSchema.ParameterTypes);
    }

    // MARK: - Schema ⇄ Codable

    /// a draft is schema-valid once canonicalised and decodes into a DossierDraft
    [Fact]
    public void GeneratedDraftDecodes()
    {
        var value = J(Fixtures.GeneratedTallyJSON);
        var strict = new SchemaValidator(DossierSchema.Draft) { MissingNullableIsNull = false };

        // Claude may return "Easy" for the enum value "easy"; that is the only violation.
        var raw = strict.Validate(value);
        Assert.Equal(["dossier.difficulty"], raw.Select(v => v.Path).ToList());
        Assert.Empty(strict.Validate(strict.Canonicalized(value)));

        var draft = DossierJSON.DecodeDraft(Encoding.UTF8.GetBytes(strict.Canonicalized(value).CompactText));
        var dossier = draft.Dossier;
        Assert.Equal(Difficulty.Easy, dossier.Difficulty);
        Assert.Equal(new CompareMode.Exact(), dossier.Compare);
        var design = Assert.IsType<Signature.Design>(dossier.Signature).Value;
        Assert.Equal("Tally", design.ClassName);
        Assert.Equal<ValueType>([new ValueType.Void(), new ValueType.Int()], design.Methods.Select(m => m.Returns).ToList());
        Assert.Null(dossier.Examples[0].Explanation);
        Assert.Equal("Nothing was added.", dossier.Examples[1].Explanation);
        Assert.Null(dossier.SolutionLadder[1].ReferencePython);
        Assert.Equal(J("[null, null, null, 2]"), dossier.Tests[0].Expected);
        Assert.Equal(TestCase.CategoryType.Edge, dossier.Tests[1].Category);
        Assert.Equal(TimePlan.Standard45, dossier.TimePlan);
        Assert.Equal(["many-adds"], draft.LargeTests.Select(t => t.Id).ToList());
        // Learn's teaching fields.
        Assert.Equal("Store every value, then count on demand.", dossier.Teaching?.Intuition);
        Assert.Equal(["hash maps"], dossier.Teaching?.Prerequisites);
    }

    public static TheoryData<string> DossierNames => ["closestPair", "tally"];

    /// encoded dossiers validate against the schema and decode back unchanged
    [Theory, MemberData(nameof(DossierNames))]
    public void EncodedDossiersRoundTrip(string name)
    {
        var dossier = name == "closestPair" ? Fixtures.ClosestPair : Fixtures.Tally;
        var data = Encoding.UTF8.GetBytes(DossierJSON.Compact(dossier));
        var violations = new SchemaValidator(DossierSchema.Dossier).Validate(J(Encoding.UTF8.GetString(data)));
        Assert.True(violations.Count == 0, string.Join("\n", violations));
        Same.As(dossier, DossierJSON.DecodeDossier(data));
    }

    /// a full draft validates against the draft schema
    [Fact]
    public void DraftValidates()
    {
        var value = J(DossierJSON.Compact(Fixtures.ClosestPairDraft));
        Assert.Empty(new SchemaValidator(DossierSchema.Draft).Validate(value));
    }

    public static TheoryData<string> CompareModeNames => ["exact", "unorderedList", "unorderedNested", "float", "custom"];

    private static CompareMode ModeNamed(string name) => name switch
    {
        "exact" => new CompareMode.Exact(),
        "unorderedList" => new CompareMode.UnorderedList(),
        "unorderedNested" => new CompareMode.UnorderedNested(),
        "float" => new CompareMode.Float(1e-6),
        _ => new CompareMode.Custom("def check(args, expected, actual):\n    return True"),
    };

    /// every compare mode and signature shape fits the schema
    [Theory, MemberData(nameof(CompareModeNames))]
    public void CompareModesValidate(string name)
    {
        var mode = ModeNamed(name);
        var dossier = Fixtures.ClosestPair with
        {
            Compare = mode,
            Signature = new Signature.Function(new FunctionSignature(
                "f", [new Param("a", new ValueType.List(new ValueType.List(new ValueType.Char())))], new ValueType.Void(), inPlaceArgument: 0)),
        };
        var data = Encoding.UTF8.GetBytes(DossierJSON.Compact(dossier));
        Assert.Empty(new SchemaValidator(DossierSchema.Dossier).Validate(J(Encoding.UTF8.GetString(data))));
        Assert.Equal(mode, DossierJSON.DecodeDossier(data).Compare);
    }

    /// test values may nest three arrays deep, not four
    [Fact]
    public void TestValueDepth()
    {
        JSONValue schema = new Dictionary<string, JSONValue> { ["$defs"] = DossierSchema.Draft["$defs"]!, ["$ref"] = "#/$defs/jsonValue3" };
        var validator = new SchemaValidator(schema);
        Assert.Empty(validator.Validate(J("""[[[1, "a", null, true, 2.5]]]""")));
        Assert.NotEmpty(validator.Validate(J("[[[[1]]]]")));
    }

    // MARK: - Validator behaviour

    /// violations name the path
    [Fact]
    public void ViolationsNamePath()
    {
        var root = new Dictionary<string, JSONValue>(Assert.IsType<JSONValue.Object>(J(Fixtures.GeneratedTallyJSON)).Value);
        var dossier = new Dictionary<string, JSONValue>(Assert.IsType<JSONValue.Object>(root["dossier"]).Value);
        var tests = new List<JSONValue>(Assert.IsType<JSONValue.Array>(dossier["tests"]).Value);
        var first = new Dictionary<string, JSONValue>(Assert.IsType<JSONValue.Object>(tests[0]).Value)
        {
            ["args"] = "oops",
            ["surprise"] = true,
        };
        tests[0] = first;
        dossier["tests"] = tests;
        root["dossier"] = dossier;

        var paths = new SchemaValidator(DossierSchema.Draft).Validate(root).Select(v => v.Path).ToList();
        Assert.Contains("dossier.tests[0].args", paths);
        Assert.Contains("dossier.tests[0].surprise", paths);
    }

    /// enum and const casing is repaired, other strings are left alone
    [Fact]
    public void CanonicalisesCasing()
    {
        var schema = J("""
            {"type": "object", "additionalProperties": false, "required": ["kind", "mode", "name"],
             "properties": {"kind": {"type": "string", "const": "function"}, "mode": {"type": "string", "enum": ["unorderedList", "exact"]},
                            "name": {"type": "string"}}}
            """);
        var fixedValue = new SchemaValidator(schema).Canonicalized(J("""{"kind": "Function", "mode": "UnorderedList", "name": "Keep Me"}"""));
        Assert.Equal(J("""{"kind": "function", "mode": "unorderedList", "name": "Keep Me"}"""), fixedValue);
    }

    // MARK: - Helpers

    private static void Walk(JSONValue node, string path, List<string> problems)
    {
        if (node.ObjectValue is not { } fields)
        {
            problems.Add($"{path}: a schema must be an object");
            return;
        }
        foreach (var key in fields.Keys.Where(k => !AllowedKeywords.Contains(k)))
            problems.Add($"{path}: keyword {key} is not allowed");
        if (fields.GetValueOrDefault("type") == (JSONValue)"object")
        {
            if (fields.GetValueOrDefault("additionalProperties") != (JSONValue)false) problems.Add($"{path}: additionalProperties must be false");
            var properties = fields.GetValueOrDefault("properties")?.ObjectValue?.Keys.ToHashSet() ?? [];
            var required = fields.GetValueOrDefault("required")?.ArrayValue?.Select(v => v.StringValue).OfType<string>().ToHashSet() ?? [];
            if (!properties.SetEquals(required))
                problems.Add($"{path}: required [{string.Join(", ", required.Order(StringComparer.Ordinal).Select(s => $"\"{s}\""))}] != properties [{string.Join(", ", properties.Order(StringComparer.Ordinal).Select(s => $"\"{s}\""))}]");
        }
        if (fields.GetValueOrDefault("enum")?.ArrayValue is { } values && values.Any(v => v.ArrayValue is not null || v.ObjectValue is not null))
            problems.Add($"{path}: enum values must be scalars");
        foreach (var (name, child) in fields.GetValueOrDefault("properties")?.ObjectValue ?? []) Walk(child, $"{path}.{name}", problems);
        foreach (var (name, child) in fields.GetValueOrDefault("$defs")?.ObjectValue ?? []) Walk(child, $"{path}.$defs.{name}", problems);
        if (fields.GetValueOrDefault("items") is { } items) Walk(items, $"{path}[]", problems);
        var branches = fields.GetValueOrDefault("anyOf")?.ArrayValue ?? [];
        for (var index = 0; index < branches.Count; index++) Walk(branches[index], $"{path}|{index}", problems);
    }

    private static void Visit(JSONValue node, Action<JSONValue> body)
    {
        if (node.ObjectValue is not { } fields) return;
        body(node);
        foreach (var child in fields.GetValueOrDefault("properties")?.ObjectValue?.Values.ToList() ?? []) Visit(child, body);
        foreach (var child in fields.GetValueOrDefault("$defs")?.ObjectValue?.Values.ToList() ?? []) Visit(child, body);
        if (fields.GetValueOrDefault("items") is { } items) Visit(items, body);
        foreach (var branch in fields.GetValueOrDefault("anyOf")?.ArrayValue ?? []) Visit(branch, body);
    }

    private static void CollectRefs(JSONValue node, List<string> refs)
    {
        switch (node)
        {
            case JSONValue.Object { Value: var fields }:
                if (fields.GetValueOrDefault("$ref")?.StringValue is { } reference) refs.Add(reference);
                foreach (var value in fields.Values) CollectRefs(value, refs);
                break;
            case JSONValue.Array { Value: var items }:
                foreach (var item in items) CollectRefs(item, refs);
                break;
        }
    }

    /// Union nodes reachable from the root, counting a definition again each time a
    /// reference to it is followed.
    private static int ExpandedUnionCount(JSONValue node, JSONValue root)
    {
        if (node.ObjectValue is not { } fields) return 0;
        if (fields.GetValueOrDefault("$ref")?.StringValue is { } reference && root["$defs"]?[reference[8..]] is { } target)
            return ExpandedUnionCount(target, root);
        var count = fields.ContainsKey("anyOf") ? 1 : 0;
        foreach (var child in fields.GetValueOrDefault("properties")?.ObjectValue?.Values.ToList() ?? []) count += ExpandedUnionCount(child, root);
        if (fields.GetValueOrDefault("items") is { } items) count += ExpandedUnionCount(items, root);
        foreach (var branch in fields.GetValueOrDefault("anyOf")?.ArrayValue ?? []) count += ExpandedUnionCount(branch, root);
        return count;
    }
}
