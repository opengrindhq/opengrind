import CryptoKit
import Foundation
import OpenGrindCore

/// Decides whether a returned value matches the expected one. `custom` is handled by
/// `CustomChecker`, which needs a subprocess.
enum Comparator {
    /// Relative tolerance for doubles in `exact` mode. Harnesses print doubles in their
    /// shortest round-trip form, but `0.1 + 0.2` in the candidate's code and `0.3` in the
    /// dossier should still agree.
    static let exactRelativeTolerance = 1e-9

    static func matches(expected: JSONValue, actual: JSONValue, mode: CompareMode) -> Bool {
        if let print = Fingerprint(expected) { return print.matches(actual, mode: mode) }
        return switch mode {
        case .exact: equal(expected, actual, absoluteTolerance: nil)
        case .float(let tolerance): equal(expected, actual, absoluteTolerance: tolerance)
        case .unorderedList: unordered(expected, actual, nested: false)
        case .unorderedNested: unordered(expected, actual, nested: true)
        case .custom: false
        }
    }

    /// Structural equality where integers and doubles compare by value (`2` equals `2.0`).
    static func equal(_ a: JSONValue, _ b: JSONValue, absoluteTolerance: Double?) -> Bool {
        switch (a, b) {
        case (.int(let x), .int(let y)) where absoluteTolerance == nil:
            return x == y
        case (.int, .int), (.int, .double), (.double, .int), (.double, .double):
            guard let x = a.doubleValue, let y = b.doubleValue else { return false }
            if let tolerance = absoluteTolerance { return abs(x - y) <= tolerance }
            return x == y || abs(x - y) <= exactRelativeTolerance * max(1, abs(x), abs(y))
        case (.array(let xs), .array(let ys)):
            return xs.count == ys.count && zip(xs, ys).allSatisfy { equal($0, $1, absoluteTolerance: absoluteTolerance) }
        case (.object(let xs), .object(let ys)):
            return xs.count == ys.count && xs.allSatisfy { key, x in ys[key].map { equal(x, $0, absoluteTolerance: absoluteTolerance) } ?? false }
        default:
            return a == b
        }
    }

    /// Top-level order ignored; with `nested`, the order inside each element list too.
    /// Both sides are sorted by a canonical key and then compared pairwise, which is
    /// O(n log n) rather than the O(n²) of matching elements one by one.
    static func unordered(_ expected: JSONValue, _ actual: JSONValue, nested: Bool) -> Bool {
        guard case .array(let xs) = expected, case .array(let ys) = actual, xs.count == ys.count else {
            return equal(expected, actual, absoluteTolerance: nil)
        }
        func prepare(_ items: [JSONValue]) -> [JSONValue] {
            let inner = nested ? items.map { item -> JSONValue in
                if case .array(let elements) = item { return .array(sortedCanonically(elements)) }
                return item
            } : items
            return sortedCanonically(inner)
        }
        return zip(prepare(xs), prepare(ys)).allSatisfy { equal($0, $1, absoluteTolerance: nil) }
    }

    private static func sortedCanonically(_ items: [JSONValue]) -> [JSONValue] {
        items.map { (key: canonicalKey($0), value: $0) }.sorted { $0.key < $1.key }.map(\.value)
    }

    /// A text form in which equal values look equal: integral doubles print as integers,
    /// other doubles with 12 significant digits.
    static func canonicalKey(_ value: JSONValue) -> String {
        switch value {
        case .null: return "null"
        case .bool(let b): return b ? "true" : "false"
        case .int(let i): return String(i)
        case .double(let d):
            if d.rounded() == d, abs(d) < 9.007199254740992e15 { return String(Int64(d)) }
            return String(format: "%.12g", d)
        case .string(let s): return JSONValue.string(s).compactText
        case .array(let items): return "[" + items.map(canonicalKey).joined(separator: ",") + "]"
        case .object(let fields):
            return "{" + fields.keys.sorted().map { "\($0):\(canonicalKey(fields[$0]!))" }.joined(separator: ",") + "}"
        }
    }
}

/// A large test's expected answer stored as `{"sha256", "bytes"}` instead of the value, so a question
/// stays small. The returned value is written as compact JSON with sorted keys and integral doubles as
/// integers and other doubles to 12 significant digits (lists sorted first in the unordered modes),
/// then hashed. jobs/verify/runner.py writes the same text. Float mode is never stored this way.
struct Fingerprint: Equatable {
    var sha256: String
    var bytes: Int

    init?(_ value: JSONValue) {
        guard case .object(let fields) = value, fields.count == 2, case .string(let hash)? = fields["sha256"],
              case .int(let size)? = fields["bytes"] else { return nil }
        sha256 = hash
        bytes = Int(size)
    }

    init?(of value: JSONValue, mode: CompareMode) {
        let arranged: JSONValue
        switch mode {
        case .exact: arranged = value
        case .unorderedList: arranged = Self.arranged(value, nested: false)
        case .unorderedNested: arranged = Self.arranged(value, nested: true)
        case .float, .custom: return nil
        }
        guard let text = Self.canonical(arranged) else { return nil }
        let data = Data(text.utf8)
        sha256 = SHA256.hash(data: data).map { String(format: "%02x", $0) }.joined()
        bytes = data.count
    }

    func matches(_ actual: JSONValue, mode: CompareMode) -> Bool {
        Fingerprint(of: actual, mode: mode) == self
    }

    private static func arranged(_ value: JSONValue, nested: Bool) -> JSONValue {
        guard case .array(let items) = value else { return value }
        let inner = nested ? items.map { item -> JSONValue in
            if case .array(let elements) = item { return .array(sorted(elements)) }
            return item
        } : items
        return .array(sorted(inner))
    }

    /// Sorted by canonical text, byte by byte (Python sorts the same text by code point: the same order).
    private static func sorted(_ items: [JSONValue]) -> [JSONValue] {
        items.map { (key: Array((canonical($0) ?? "").utf8), value: $0) }
            .sorted { $0.key.lexicographicallyPrecedes($1.key) }.map(\.value)
    }

    /// What jobs/verify/runner.py's `canonical` writes: compact JSON with sorted keys, a whole double
    /// as an integer and any other with 12 significant digits. Nil only for a non-finite double.
    static func canonical(_ value: JSONValue) -> String? {
        switch value {
        case .null: return "null"
        case .bool(let b): return b ? "true" : "false"
        case .int(let i): return String(i)
        case .double(let d):
            guard d.isFinite else { return nil }
            if d.rounded() == d, abs(d) < 9.007199254740992e15 { return String(Int64(d)) }
            return String(format: "%.12g", d)
        case .string(let s): return quoted(s)
        case .array(let items):
            var parts: [String] = []
            for item in items {
                guard let text = canonical(item) else { return nil }
                parts.append(text)
            }
            return "[" + parts.joined(separator: ",") + "]"
        case .object(let fields):
            var parts: [String] = []
            for key in fields.keys.sorted(by: { Array($0.utf8).lexicographicallyPrecedes(Array($1.utf8)) }) {
                guard let text = canonical(fields[key]!) else { return nil }
                parts.append(quoted(key) + ":" + text)
            }
            return "{" + parts.joined(separator: ",") + "}"
        }
    }

    private static func quoted(_ s: String) -> String {
        var out = "\""
        for scalar in s.unicodeScalars {
            switch scalar {
            case "\"": out += "\\\""
            case "\\": out += "\\\\"
            case "\n": out += "\\n"
            case "\r": out += "\\r"
            case "\t": out += "\\t"
            case "\u{08}": out += "\\b"
            case "\u{0C}": out += "\\f"
            default:
                if scalar.value < 0x20 {
                    out += String(format: "\\u%04x", scalar.value)
                } else {
                    out.unicodeScalars.append(scalar)
                }
            }
        }
        return out + "\""
    }
}
