import Foundation
import OpenGrindCore

/// Checks JSON against the subset of JSON Schema that `DossierSchema` uses (`type`,
/// `properties`, `required`, `additionalProperties`, `items`, `enum`, `const`, `anyOf`,
/// local `$ref`).
///
/// Two jobs: turning a failed decode of model output into errors that name the offending
/// path, and repairing enum casing. Claude's structured outputs don't guarantee the case of
/// `enum`/`const` strings, so `canonicalized(_:)` maps them back to the schema's spelling
/// before decoding. It is not a general validator.
struct SchemaValidator: Sendable {
    let root: JSONValue
    /// `Codable` omits nil optionals, so a missing property whose schema accepts null is
    /// treated as null. Claude always writes them; hand-written dossiers usually don't.
    var missingNullableIsNull = true

    struct Violation: Hashable, Sendable, CustomStringConvertible {
        var path: String
        var message: String
        var description: String { "\(path.isEmpty ? "(root)" : path): \(message)" }
    }

    init(root: JSONValue) { self.root = root }

    func validate(_ value: JSONValue) -> [Violation] { validate(value, against: root, at: "") }

    func canonicalized(_ value: JSONValue) -> JSONValue { canonicalize(value, against: root) }

    // MARK: - Validation

    private func validate(_ value: JSONValue, against schema: JSONValue, at path: String) -> [Violation] {
        let schema = resolve(schema)
        if let branches = schema["anyOf"]?.arrayValue {
            var best: [Violation]?
            for branch in branches {
                let violations = validate(value, against: branch, at: path)
                if violations.isEmpty { return [] }
                if violations.count < best?.count ?? .max { best = violations }
            }
            return best ?? [Violation(path: path, message: "no alternatives")]
        }
        if let constant = schema["const"], !Self.equal(constant, value) {
            return [Violation(path: path, message: "expected \(constant.compactText), got \(Self.preview(value))")]
        }
        if let options = schema["enum"]?.arrayValue, !options.contains(where: { Self.equal($0, value) }) {
            return [Violation(path: path, message: "expected one of \(JSONValue.array(options).compactText), got \(Self.preview(value))")]
        }
        if let type = schema["type"] {
            let allowed = type.arrayValue?.compactMap(\.stringValue) ?? [type.stringValue ?? ""]
            if !allowed.contains(where: { Self.matches(value, type: $0) }) {
                return [Violation(path: path, message: "expected \(allowed.joined(separator: " or ")), got \(Self.typeName(value))")]
            }
        }
        switch value {
        case .object(let fields):
            return validateObject(fields, against: schema, at: path)
        case .array(let items):
            guard let itemSchema = schema["items"] else { return [] }
            return items.enumerated().flatMap { validate($1, against: itemSchema, at: "\(path)[\($0)]") }
        default:
            return []
        }
    }

    private func validateObject(_ fields: [String: JSONValue], against schema: JSONValue, at path: String) -> [Violation] {
        let properties = schema["properties"]?.objectValue ?? [:]
        var violations: [Violation] = []
        for name in schema["required"]?.arrayValue?.compactMap(\.stringValue) ?? [] where fields[name] == nil {
            if missingNullableIsNull, let property = properties[name], acceptsNull(property) { continue }
            violations.append(Violation(path: join(path, name), message: "missing required property"))
        }
        if schema["additionalProperties"]?.boolValue == false {
            for name in fields.keys.sorted() where properties[name] == nil {
                violations.append(Violation(path: join(path, name), message: "unexpected property"))
            }
        }
        for name in fields.keys.sorted() {
            if let property = properties[name], let field = fields[name] {
                violations += validate(field, against: property, at: join(path, name))
            }
        }
        return violations
    }

    private func acceptsNull(_ schema: JSONValue) -> Bool { validate(.null, against: schema, at: "").isEmpty }

    // MARK: - Canonicalisation

    private func canonicalize(_ value: JSONValue, against schema: JSONValue) -> JSONValue {
        let schema = resolve(schema)
        if let branches = schema["anyOf"]?.arrayValue {
            for branch in branches {
                let candidate = canonicalize(value, against: branch)
                if validate(candidate, against: branch, at: "").isEmpty { return candidate }
            }
            return value
        }
        if case .string(let text) = value {
            let options = (schema["enum"]?.arrayValue ?? []) + [schema["const"]].compactMap { $0 }
            if !options.contains(.string(text)),
               let match = options.compactMap(\.stringValue).first(where: { $0.caseInsensitiveCompare(text) == .orderedSame })
            {
                return .string(match)
            }
            return value
        }
        switch value {
        case .object(let fields):
            let properties = schema["properties"]?.objectValue ?? [:]
            return .object(fields.reduce(into: [:]) { result, field in
                result[field.key] = properties[field.key].map { canonicalize(field.value, against: $0) } ?? field.value
            })
        case .array(let items):
            guard let itemSchema = schema["items"] else { return value }
            return .array(items.map { canonicalize($0, against: itemSchema) })
        default:
            return value
        }
    }

    // MARK: - Helpers

    /// Follows a local `#/$defs/name` reference. Unknown references resolve to an empty
    /// schema, which accepts anything; the schema tests catch dangling references.
    func resolve(_ schema: JSONValue) -> JSONValue {
        var current = schema
        while let reference = current["$ref"]?.stringValue {
            let name = reference.replacingOccurrences(of: "#/$defs/", with: "")
            current = root["$defs"]?[name] ?? .object([:])
        }
        return current
    }

    private func join(_ path: String, _ name: String) -> String { path.isEmpty ? name : "\(path).\(name)" }

    /// JSON equality where `1` and `1.0` are the same number.
    static func equal(_ a: JSONValue, _ b: JSONValue) -> Bool {
        if let x = a.doubleValue, let y = b.doubleValue, !isBool(a), !isBool(b) { return x == y }
        return a == b
    }

    private static func isBool(_ value: JSONValue) -> Bool { value.boolValue != nil }

    static func matches(_ value: JSONValue, type: String) -> Bool {
        switch (type, value) {
        case ("null", .null), ("boolean", .bool), ("string", .string), ("array", .array), ("object", .object): true
        case ("number", .int), ("number", .double), ("integer", .int): true
        case ("integer", .double(let d)): d.rounded() == d
        default: false
        }
    }

    static func typeName(_ value: JSONValue) -> String {
        switch value {
        case .null: "null"
        case .bool: "boolean"
        case .int: "integer"
        case .double: "number"
        case .string: "string"
        case .array: "array"
        case .object: "object"
        }
    }

    private static func preview(_ value: JSONValue) -> String {
        let text = value.compactText
        return text.count > 60 ? String(text.prefix(57)) + "..." : text
    }
}
