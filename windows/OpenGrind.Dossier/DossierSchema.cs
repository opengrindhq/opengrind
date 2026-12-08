using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// JSON Schemas for Claude structured outputs (`output_config.format`).
///
/// Claude's grammar compiler accepts a subset of JSON Schema: every object needs
/// `additionalProperties: false`; there are no numeric or string length constraints and
/// no recursion; at most 24 optional properties and 16 union-typed (`anyOf`) properties
/// per request. So every property is listed in `required`, optional fields are
/// `anyOf [T, null]`, and arbitrary JSON test values are unrolled to a fixed depth
/// instead of a recursive definition. The schemas decode into `ProblemDossier` and
/// `DossierDraft` through their normal `Codable` conformances; the tests walk both
/// schemas to enforce the rules. See docs/mac/modules/dossier.md § Schema.
public static class DossierSchema
{
    private static readonly Lazy<JSONValue> dossier = new(() => Root(DossierObject));
    private static readonly Lazy<JSONValue> draft = new(() => Root(
        Object([
            ("dossier", DossierObject),
            ("largeTests", Array(LargeTestObject)),
            ("wrongApproachChecks", Array(WrongApproachCheckObject)),
        ])));

    /// Schema of a single `ProblemDossier`.
    public static JSONValue Dossier => dossier.Value;

    /// Schema of the generator's output, a `DossierDraft`.
    public static JSONValue Draft => draft.Value;

    /// Every type string the generator may use for a parameter. The type grammar is
    /// recursive (`list<T>`), which the schema can't express, so the useful finite part of
    /// it is enumerated: an enum also guarantees the string parses.
    public static readonly List<string> ParameterTypes = MakeParameterTypes();

    private static List<string> MakeParameterTypes()
    {
        string[] scalars = ["int", "long", "double", "bool", "string", "char"];
        string[] nodes = ["ListNode", "TreeNode"];
        string[] both = [.. scalars, .. nodes];
        return [.. both, .. both.Select(n => $"list<{n}>"), .. scalars.Select(n => $"list<list<{n}>>")];
    }

    /// Parameter types plus `void`.
    public static readonly List<string> ReturnTypes = [.. ParameterTypes, "void"];

    /// Depth of nested arrays a test value may have (`[[["a"]]]` is depth 3). Enough for
    /// `list<list<T>>` arguments and for design op lists whose methods take lists.
    public const int JsonValueDepth = 3;

    // MARK: - Definitions

    private static JSONValue Root(JSONValue body)
    {
        if (body is not JSONValue.Object { Value: var fields }) return body;
        var copy = new Dictionary<string, JSONValue>(fields) { ["$defs"] = Definitions };
        return copy;
    }

    private static JSONValue Definitions
    {
        get
        {
            var defs = new Dictionary<string, JSONValue>
            {
                ["parameterType"] = Obj(("type", "string"), ("enum", Strings(ParameterTypes))),
                ["returnType"] = Obj(("type", "string"), ("enum", Strings(ReturnTypes))),
                ["param"] = Object([("name", String), ("type", Ref("parameterType"))]),
                ["jsonValue0"] = Obj(("anyOf", JsonScalars)),
            };
            for (var depth = 1; depth <= JsonValueDepth; depth++)
            {
                defs[$"jsonValue{depth}"] = Obj(("anyOf", new List<JSONValue>(JsonScalars.Value)
                {
                    Obj(("type", "array"), ("items", Ref($"jsonValue{depth - 1}"))),
                }));
            }
            return defs;
        }
    }

    private static readonly JSONValue.Array JsonScalars = new(
    [
        Obj(("type", "null")), Obj(("type", "boolean")), Obj(("type", "integer")), Obj(("type", "number")), Obj(("type", "string")),
    ]);

    private static JSONValue TestValue => Ref($"jsonValue{JsonValueDepth}");

    // MARK: - Dossier

    private static JSONValue DossierObject => Object([
        ("id", Described(String, "Kebab-case slug of the title.")),
        ("schemaVersion", Obj(("type", "integer"), ("const", 1))),
        ("title", String),
        ("difficulty", Enumeration(RawEnum.AllCases<Difficulty>().Select(d => RawEnum.Of(d)))),
        ("topics", Array(String)),
        ("statement", Described(String, "Candidate-facing Markdown. No hints, no examples, no constraints.")),
        ("examples", Array(ExampleObject)),
        ("constraints", Array(String)),
        ("figures", Nullable(Described(Array(FigureObject), "0–2 SVG diagrams of the input and what is asked; never the technique or the answer."))),
        ("signature", SignatureSchema),
        ("compare", CompareSchema),
        ("clarifications", Array(ClarificationObject)),
        ("solutionLadder", Array(SolutionStepObject)),
        ("wrongApproaches", Array(WrongApproachObject)),
        ("hints", Array(HintObject)),
        ("tests", Array(TestObject)),
        ("followUps", Array(Object([("question", String), ("goodAnswer", String)]))),
        ("timePlan", TimePlanObject),
        ("rubric", Array(Object([
            ("dimension", Enumeration(RubricDimension.Dimensions(SessionFormat.Coding).Select(d => RawEnum.Of(d)))),
            ("strong", String),
            ("weak", String),
        ]))),
        ("neverReveal", Array(String)),
        ("vocabulary", Array(String)),
        ("interviewerNotes", String),
        ("provenance", String),
        ("teaching", Described(Nullable(TeachingObject), "For Learn's teacher; generated dossiers always fill it.")),
    ]);

    /// `TeachingNotes` (Learn).
    private static JSONValue TeachingObject => Object([
        ("intuition", Described(String, "Brute force, why it is slow, the realisation that removes the waste.")),
        ("prerequisites", Array(String)),
    ]);

    private static JSONValue ExampleObject => Object([("input", String), ("output", String), ("explanation", Nullable(String))]);

    private static JSONValue FigureObject => Object([
        ("id", Described(String, "kebab-case")),
        ("svg", Described(String, "One <svg> with a viewBox, themed by class names only.")),
        ("caption", String),
        ("alt", String),
    ]);

    /// `Signature` encodes as `{kind, function}` or `{kind, design}`: a union of two
    /// closed objects, so the absent branch never appears (the decoder ignores it anyway).
    private static JSONValue SignatureSchema
    {
        get
        {
            var method = Object([("name", String), ("params", Array(Ref("param"))), ("returns", Ref("returnType"))]);
            var function = Object([
                ("name", Described(String, "snake_case")),
                ("params", Array(Ref("param"))),
                ("returns", Ref("returnType")),
                ("inPlaceArgument", Nullable(Obj(("type", "integer")))),
            ]);
            var design = Object([
                ("className", Described(String, "PascalCase")),
                ("constructor", Array(Ref("param"))),
                ("methods", Array(method)),
            ]);
            return Obj(("anyOf", new List<JSONValue>
            {
                Object([("kind", Constant("function")), ("function", function)]),
                Object([("kind", Constant("design")), ("design", design)]),
            }));
        }
    }

    /// `CompareMode` encodes as `{mode}`, `{mode, tolerance}` or `{mode, pythonChecker}`.
    private static JSONValue CompareSchema => Obj(("anyOf", new List<JSONValue>
    {
        Object([("mode", Enumeration(["exact", "unorderedList", "unorderedNested"]))]),
        Object([("mode", Constant("float")), ("tolerance", Obj(("type", "number")))]),
        Object([("mode", Constant("custom")), ("pythonChecker", Described(String, "Python defining check(args, expected, actual) -> bool."))]),
    }));

    private static JSONValue ClarificationObject => Object([("question", String), ("answer", String), ("volunteer", Boolean)]);

    private static JSONValue SolutionStepObject => Object([
        ("id", String),
        ("name", String),
        ("idea", String),
        ("timeComplexity", String),
        ("spaceComplexity", String),
        ("optimal", Boolean),
        ("keyInsight", String),
        ("referencePython", Nullable(String)),
        ("commonBugs", Array(String)),
    ]);

    private static JSONValue WrongApproachObject =>
        Object([("id", String), ("idea", String), ("whyWrong", String), ("counterexample", String), ("probe", String)]);

    private static JSONValue HintObject => Object([("level", Obj(("type", "integer"))), ("text", String), ("when", String)]);

    private static JSONValue TestObject => Object([
        ("id", String),
        ("args", Described(Array(TestValue), "Positional arguments in JSON form; for design problems [ops, opArgs].")),
        ("expected", TestValue),
        ("category", Enumeration(["basic", "edge", "large"])),
        ("visible", Boolean),
        ("note", Nullable(String)),
    ]);

    private static JSONValue TimePlanObject
    {
        get
        {
            JSONValue number = Obj(("type", "number"));
            return Object(new[] { "intro", "clarify", "approach", "coding", "testing", "followUps", "wrapUp" }.Select(k => (k, number)));
        }
    }

    private static JSONValue LargeTestObject => Object([
        ("id", String),
        ("note", String),
        ("generatorPython", Described(String, "Python defining generate() -> positional args in JSON form, seeded.")),
    ]);

    private static JSONValue WrongApproachCheckObject => Object([("wrongApproachId", String), ("counterexampleTestId", String), ("naivePython", String)]);

    // MARK: - Builders

    private static JSONValue String => Obj(("type", "string"));
    private static JSONValue Boolean => Obj(("type", "boolean"));

    private static JSONValue Obj(params (string Key, JSONValue Value)[] fields)
    {
        var dictionary = new Dictionary<string, JSONValue>();
        foreach (var (key, value) in fields) dictionary[key] = value;
        return dictionary;
    }

    private static JSONValue Strings(IEnumerable<string> values) => values.Select(v => (JSONValue)v).ToList();

    /// A closed object whose properties are all required. `JSONValue.Object` is a
    /// dictionary, so the property order given here does not survive serialisation.
    private static JSONValue Object(IEnumerable<(string, JSONValue)> properties)
    {
        var list = properties.ToList();
        var byName = new Dictionary<string, JSONValue>();
        foreach (var (name, schema) in list) byName[name] = schema;
        return Obj(
            ("type", "object"),
            ("properties", byName),
            ("required", Strings(list.Select(p => p.Item1))),
            ("additionalProperties", false));
    }

    private static JSONValue Array(JSONValue items) => Obj(("type", "array"), ("items", items));
    private static JSONValue Nullable(JSONValue schema) => Obj(("anyOf", new List<JSONValue> { schema, Obj(("type", "null")) }));
    private static JSONValue Enumeration(IEnumerable<string> values) => Obj(("type", "string"), ("enum", Strings(values)));
    private static JSONValue Constant(string value) => Obj(("type", "string"), ("const", value));
    private static JSONValue Ref(string name) => Obj(("$ref", $"#/$defs/{name}"));

    private static JSONValue Described(JSONValue schema, string text)
    {
        if (schema is not JSONValue.Object { Value: var fields }) return schema;
        var copy = new Dictionary<string, JSONValue>(fields) { ["description"] = text };
        return copy;
    }
}
