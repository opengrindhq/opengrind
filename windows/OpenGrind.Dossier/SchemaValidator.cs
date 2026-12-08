using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// Checks JSON against the subset of JSON Schema that `DossierSchema` uses (`type`,
/// `properties`, `required`, `additionalProperties`, `items`, `enum`, `const`, `anyOf`,
/// local `$ref`).
///
/// Two jobs: turning a failed decode of model output into errors that name the offending
/// path, and repairing enum casing. Claude's structured outputs don't guarantee the case of
/// `enum`/`const` strings, so `Canonicalized(_)` maps them back to the schema's spelling
/// before decoding. It is not a general validator.
internal sealed record SchemaValidator
{
    public JSONValue Root { get; }
    /// `Codable` omits nil optionals, so a missing property whose schema accepts null is
    /// treated as null. Claude always writes them; hand-written dossiers usually don't.
    public bool MissingNullableIsNull { get; set; } = true;

    public sealed record Violation(string Path, string Message)
    {
        public string Description => $"{(Path.Length == 0 ? "(root)" : Path)}: {Message}";
        public override string ToString() => Description;
    }

    public SchemaValidator(JSONValue root) { Root = root; }

    public List<Violation> Validate(JSONValue value) => Validate(value, Root, "");

    public JSONValue Canonicalized(JSONValue value) => Canonicalize(value, Root);

    // MARK: - Validation

    private List<Violation> Validate(JSONValue value, JSONValue schema, string path)
    {
        schema = Resolve(schema);
        if (schema["anyOf"]?.ArrayValue is { } branches)
        {
            List<Violation>? best = null;
            foreach (var branch in branches)
            {
                var violations = Validate(value, branch, path);
                if (violations.Count == 0) return [];
                if (violations.Count < (best?.Count ?? int.MaxValue)) best = violations;
            }
            return best ?? [new Violation(path, "no alternatives")];
        }
        if (schema["const"] is { } constant && !Equal(constant, value))
            return [new Violation(path, $"expected {constant.CompactText}, got {Preview(value)}")];
        if (schema["enum"]?.ArrayValue is { } options && !options.Any(o => Equal(o, value)))
            return [new Violation(path, $"expected one of {new JSONValue.Array(options).CompactText}, got {Preview(value)}")];
        if (schema["type"] is { } type)
        {
            var allowed = type.ArrayValue?.Select(t => t.StringValue).Where(t => t is not null).Select(t => t!).ToList() ?? [type.StringValue ?? ""];
            if (!allowed.Any(a => Matches(value, a)))
                return [new Violation(path, $"expected {string.Join(" or ", allowed)}, got {TypeName(value)}")];
        }
        switch (value)
        {
            case JSONValue.Object { Value: var fields }:
                return ValidateObject(fields, schema, path);
            case JSONValue.Array { Value: var items }:
                if (schema["items"] is not { } itemSchema) return [];
                return items.SelectMany((item, index) => Validate(item, itemSchema, $"{path}[{index}]")).ToList();
            default:
                return [];
        }
    }

    private List<Violation> ValidateObject(Dictionary<string, JSONValue> fields, JSONValue schema, string path)
    {
        var properties = schema["properties"]?.ObjectValue ?? [];
        var violations = new List<Violation>();
        foreach (var name in schema["required"]?.ArrayValue?.Select(r => r.StringValue).Where(r => r is not null).Select(r => r!) ?? [])
        {
            if (fields.ContainsKey(name)) continue;
            if (MissingNullableIsNull && properties.TryGetValue(name, out var property) && AcceptsNull(property)) continue;
            violations.Add(new Violation(Join(path, name), "missing required property"));
        }
        if (schema["additionalProperties"]?.BoolValue == false)
        {
            foreach (var name in fields.Keys.Order(StringComparer.Ordinal).Where(n => !properties.ContainsKey(n)))
                violations.Add(new Violation(Join(path, name), "unexpected property"));
        }
        foreach (var name in fields.Keys.Order(StringComparer.Ordinal))
        {
            if (properties.TryGetValue(name, out var property) && fields.TryGetValue(name, out var field))
                violations.AddRange(Validate(field, property, Join(path, name)));
        }
        return violations;
    }

    private bool AcceptsNull(JSONValue schema) => Validate(JSONValue.NullValue, schema, "").Count == 0;

    // MARK: - Canonicalisation

    private JSONValue Canonicalize(JSONValue value, JSONValue schema)
    {
        schema = Resolve(schema);
        if (schema["anyOf"]?.ArrayValue is { } branches)
        {
            foreach (var branch in branches)
            {
                var candidate = Canonicalize(value, branch);
                if (Validate(candidate, branch, "").Count == 0) return candidate;
            }
            return value;
        }
        if (value is JSONValue.String { Value: var text })
        {
            var options = (schema["enum"]?.ArrayValue ?? []).Concat(schema["const"] is { } constant ? [constant] : []).ToList();
            if (!options.Contains(new JSONValue.String(text))
                && options.Select(o => o.StringValue).Where(o => o is not null).Select(o => o!)
                    .FirstOrDefault(o => string.Equals(o, text, StringComparison.OrdinalIgnoreCase)) is { } match)
            {
                return match;
            }
            return value;
        }
        switch (value)
        {
            case JSONValue.Object { Value: var fields }:
            {
                var properties = schema["properties"]?.ObjectValue ?? [];
                var result = new Dictionary<string, JSONValue>();
                foreach (var (key, field) in fields)
                    result[key] = properties.TryGetValue(key, out var property) ? Canonicalize(field, property) : field;
                return result;
            }
            case JSONValue.Array { Value: var items }:
                if (schema["items"] is not { } itemSchema) return value;
                return items.Select(i => Canonicalize(i, itemSchema)).ToList();
            default:
                return value;
        }
    }

    // MARK: - Helpers

    /// Follows a local `#/$defs/name` reference. Unknown references resolve to an empty
    /// schema, which accepts anything; the schema tests catch dangling references.
    public JSONValue Resolve(JSONValue schema)
    {
        var current = schema;
        while (current["$ref"]?.StringValue is { } reference)
        {
            var name = reference.Replace("#/$defs/", "", StringComparison.Ordinal);
            current = Root["$defs"]?[name] ?? new Dictionary<string, JSONValue>();
        }
        return current;
    }

    private static string Join(string path, string name) => path.Length == 0 ? name : $"{path}.{name}";

    /// JSON equality where `1` and `1.0` are the same number.
    public static bool Equal(JSONValue a, JSONValue b)
    {
        if (a.DoubleValue is { } x && b.DoubleValue is { } y && !IsBool(a) && !IsBool(b)) return x == y;
        return a == b;
    }

    private static bool IsBool(JSONValue value) => value.BoolValue is not null;

    public static bool Matches(JSONValue value, string type) => (type, value) switch
    {
        ("null", JSONValue.Null) or ("boolean", JSONValue.Bool) or ("string", JSONValue.String) or ("array", JSONValue.Array) or ("object", JSONValue.Object) => true,
        ("number", JSONValue.Int) or ("number", JSONValue.Double) or ("integer", JSONValue.Int) => true,
        ("integer", JSONValue.Double d) => Math.Round(d.Value, MidpointRounding.AwayFromZero) == d.Value,
        _ => false,
    };

    public static string TypeName(JSONValue value) => value switch
    {
        JSONValue.Null => "null",
        JSONValue.Bool => "boolean",
        JSONValue.Int => "integer",
        JSONValue.Double => "number",
        JSONValue.String => "string",
        JSONValue.Array => "array",
        JSONValue.Object => "object",
        _ => throw new InvalidOperationException(),
    };

    private static string Preview(JSONValue value)
    {
        var text = value.CompactText;
        return Characters.Count(text) > 60 ? Characters.Prefix(text, 57) + "..." : text;
    }
}
