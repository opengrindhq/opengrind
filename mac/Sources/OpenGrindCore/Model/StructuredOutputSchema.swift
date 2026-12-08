import Foundation

/// Builds JSON Schemas that Claude structured outputs accept, and checks them.
///
/// The constrained decoder supports a subset of JSON Schema. The rules this builder
/// enforces by construction (and `violations(in:)` checks for hand-written schemas):
/// - every object has `additionalProperties: false` and lists every property in `required`;
/// - an optional value is expressed as `anyOf: [<schema>, {"type": "null"}]`, never by
///   leaving it out of `required`;
/// - no numeric or length bounds (`minimum`, `maximum`, `minLength`, `maxLength`,
///   `minItems`, `maxItems`, ...): put ranges in the description instead.
public enum Schema {
    public static func string(_ description: String? = nil) -> JSONValue { typed("string", description) }
    public static func integer(_ description: String? = nil) -> JSONValue { typed("integer", description) }
    public static func number(_ description: String? = nil) -> JSONValue { typed("number", description) }
    public static func boolean(_ description: String? = nil) -> JSONValue { typed("boolean", description) }

    public static func enumeration(_ values: [String], _ description: String? = nil) -> JSONValue {
        var o: [String: JSONValue] = ["type": "string", "enum": .array(values.map(JSONValue.string))]
        if let description { o["description"] = .string(description) }
        return .object(o)
    }

    public static func array(_ items: JSONValue, _ description: String? = nil) -> JSONValue {
        var o: [String: JSONValue] = ["type": "array", "items": items]
        if let description { o["description"] = .string(description) }
        return .object(o)
    }

    /// An object whose properties are all required and which allows nothing else.
    public static func object(_ properties: KeyValuePairs<String, JSONValue>, _ description: String? = nil) -> JSONValue {
        var props: [String: JSONValue] = [:]
        for (key, value) in properties { props[key] = value }
        var o: [String: JSONValue] = [
            "type": "object",
            "properties": .object(props),
            "required": .array(properties.map { .string($0.key) }),
            "additionalProperties": false,
        ]
        if let description { o["description"] = .string(description) }
        return .object(o)
    }

    /// The value or null.
    public static func nullable(_ schema: JSONValue) -> JSONValue {
        .object(["anyOf": .array([schema, ["type": "null"]])])
    }

    private static func typed(_ type: String, _ description: String?) -> JSONValue {
        var o: [String: JSONValue] = ["type": .string(type)]
        if let description { o["description"] = .string(description) }
        return .object(o)
    }

    /// Keywords the structured-output decoder rejects or ignores; they must not appear.
    public static let forbiddenKeywords: Set<String> = [
        "minimum", "maximum", "exclusiveMinimum", "exclusiveMaximum", "multipleOf",
        "minLength", "maxLength", "minItems", "maxItems", "uniqueItems", "minProperties", "maxProperties",
    ]

    /// Every rule violation in a schema, as human-readable paths. Empty means valid.
    public static func violations(in schema: JSONValue, path: String = "$") -> [String] {
        var found: [String] = []
        switch schema {
        case .object(let o):
            for key in o.keys.sorted() where forbiddenKeywords.contains(key) {
                found.append("\(path): forbidden keyword '\(key)'")
            }
            let isObjectType = o["type"]?.stringValue == "object" || o["properties"] != nil
            if isObjectType {
                if o["additionalProperties"] != .bool(false) {
                    found.append("\(path): object without additionalProperties: false")
                }
                let props = o["properties"]?.objectValue ?? [:]
                let required = Set((o["required"]?.arrayValue ?? []).compactMap(\.stringValue))
                for key in props.keys.sorted() where !required.contains(key) {
                    found.append("\(path).\(key): property not listed in required")
                }
                for key in props.keys.sorted() {
                    found += violations(in: props[key]!, path: "\(path).\(key)")
                }
            }
            if let items = o["items"] { found += violations(in: items, path: "\(path)[]") }
            for keyword in ["anyOf", "oneOf", "allOf"] {
                for (i, sub) in (o[keyword]?.arrayValue ?? []).enumerated() {
                    found += violations(in: sub, path: "\(path).\(keyword)[\(i)]")
                }
            }
            if let defs = o["$defs"]?.objectValue {
                for key in defs.keys.sorted() { found += violations(in: defs[key]!, path: "\(path).$defs.\(key)") }
            }
        default:
            break
        }
        return found
    }
}
