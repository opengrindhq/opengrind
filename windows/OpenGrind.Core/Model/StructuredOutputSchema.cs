namespace OpenGrind.Core;

/// Builds JSON Schemas that Claude structured outputs accept, and checks them.
///
/// The constrained decoder supports a subset of JSON Schema. The rules this builder enforces by construction (and `Violations`
/// checks for hand-written schemas):
/// - every object has `additionalProperties: false` and lists every property in `required`;
/// - an optional value is expressed as `anyOf: [<schema>, {"type": "null"}]`, never by leaving it out of `required`;
/// - no numeric or length bounds (`minimum`, `maximum`, `minLength`, `maxLength`, `minItems`, `maxItems`, ...): put ranges in the
///   description instead.
public static class Schema
{
    public static JSONValue String(string? description = null) => Typed("string", description);
    public static JSONValue Integer(string? description = null) => Typed("integer", description);
    public static JSONValue Number(string? description = null) => Typed("number", description);
    public static JSONValue Boolean(string? description = null) => Typed("boolean", description);

    public static JSONValue Enumeration(IEnumerable<string> values, string? description = null)
    {
        var o = new Dictionary<string, JSONValue>
        {
            ["type"] = "string",
            ["enum"] = new JSONValue.Array(values.Select(v => (JSONValue)v).ToList()),
        };
        if (description is not null) o["description"] = description;
        return new JSONValue.Object(o);
    }

    public static JSONValue Array(JSONValue items, string? description = null)
    {
        var o = new Dictionary<string, JSONValue> { ["type"] = "array", ["items"] = items };
        if (description is not null) o["description"] = description;
        return new JSONValue.Object(o);
    }

    /// An object whose properties are all required and which allows nothing else.
    public static JSONValue Object((string Key, JSONValue Value)[] properties, string? description = null)
    {
        var props = new Dictionary<string, JSONValue>();
        foreach (var (key, value) in properties) props[key] = value;
        var o = new Dictionary<string, JSONValue>
        {
            ["type"] = "object",
            ["properties"] = new JSONValue.Object(props),
            ["required"] = new JSONValue.Array(properties.Select(p => (JSONValue)p.Key).ToList()),
            ["additionalProperties"] = false,
        };
        if (description is not null) o["description"] = description;
        return new JSONValue.Object(o);
    }

    /// The value or null.
    public static JSONValue Nullable(JSONValue schema) =>
        new JSONValue.Object(new()
        {
            ["anyOf"] = new JSONValue.Array([schema, new JSONValue.Object(new() { ["type"] = "null" })]),
        });

    private static JSONValue Typed(string type, string? description)
    {
        var o = new Dictionary<string, JSONValue> { ["type"] = type };
        if (description is not null) o["description"] = description;
        return new JSONValue.Object(o);
    }

    /// Keywords the structured-output decoder rejects or ignores; they must not appear.
    public static readonly HashSet<string> ForbiddenKeywords =
    [
        "minimum", "maximum", "exclusiveMinimum", "exclusiveMaximum", "multipleOf",
        "minLength", "maxLength", "minItems", "maxItems", "uniqueItems", "minProperties", "maxProperties",
    ];

    /// Every rule violation in a schema, as human-readable paths. Empty means valid.
    public static List<string> Violations(JSONValue schema, string path = "$")
    {
        var found = new List<string>();
        if (schema is not JSONValue.Object { Value: var o }) return found;
        foreach (var key in o.Keys.Order(StringComparer.Ordinal).Where(ForbiddenKeywords.Contains))
            found.Add($"{path}: forbidden keyword '{key}'");
        var isObjectType = o.GetValueOrDefault("type")?.StringValue == "object" || o.ContainsKey("properties");
        if (isObjectType)
        {
            if (!(o.GetValueOrDefault("additionalProperties") is JSONValue.Bool { Value: false }))
                found.Add($"{path}: object without additionalProperties: false");
            var props = o.GetValueOrDefault("properties")?.ObjectValue ?? [];
            var required = (o.GetValueOrDefault("required")?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>().ToHashSet();
            foreach (var key in props.Keys.Order(StringComparer.Ordinal).Where(k => !required.Contains(k)))
                found.Add($"{path}.{key}: property not listed in required");
            foreach (var key in props.Keys.Order(StringComparer.Ordinal))
                found.AddRange(Violations(props[key], $"{path}.{key}"));
        }
        if (o.GetValueOrDefault("items") is { } items) found.AddRange(Violations(items, $"{path}[]"));
        foreach (var keyword in new[] { "anyOf", "oneOf", "allOf" })
        {
            var subs = o.GetValueOrDefault(keyword)?.ArrayValue ?? [];
            for (var i = 0; i < subs.Count; i++) found.AddRange(Violations(subs[i], $"{path}.{keyword}[{i}]"));
        }
        if (o.GetValueOrDefault("$defs")?.ObjectValue is { } defs)
        {
            foreach (var key in defs.Keys.Order(StringComparer.Ordinal)) found.AddRange(Violations(defs[key], $"{path}.$defs.{key}"));
        }
        return found;
    }
}
