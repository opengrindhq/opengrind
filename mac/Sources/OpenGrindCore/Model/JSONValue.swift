import Foundation

/// A JSON value that keeps integers and floating-point numbers apart, so test
/// arguments like `[1, 2, 3]` round-trip as integers for typed languages.
///
/// Decoding follows `JSONDecoder` on every path: `true` and `false` are `.bool`, never
/// numbers; a number whose exact value is a whole number that fits `Int64` is `.int`
/// (`3.0` and `1e2` included), any other number `.double`; a number too big for a
/// `Double` is an error.
public enum JSONValue: Sendable, Hashable, Codable {
    case null
    case bool(Bool)
    case int(Int64)
    case double(Double)
    case string(String)
    case array([JSONValue])
    case object([String: JSONValue])

    public init(from decoder: Decoder) throws {
        // `JSONValue.decode(_:from:)` parsed the whole document up front: take this value
        // from that parse instead of probing the container kind by kind.
        if let document = decoder.userInfo[ParsedDocument.key] as? ParsedDocument,
           let value = document.value(at: decoder.codingPath)
        {
            self = value
            return
        }
        // `JSONDecoder` never decodes a boolean as a number, a number as a string or a
        // scalar as a container (JSONValueTests compares this order with the original
        // nil, Bool, Int64, Double, … on every kind of value), so the order only changes
        // speed, as long as Int64 comes before Double. Each failed probe throws a
        // `DecodingError`, which costs microseconds, so the kinds common in test data go
        // first: 20,000 integers decode in 3 ms instead of 21 (debug build).
        let c = try decoder.singleValueContainer()
        if c.decodeNil() { self = .null; return }
        if let i = try? c.decode(Int64.self) { self = .int(i); return }
        if let s = try? c.decode(String.self) { self = .string(s); return }
        if let a = try? c.decode([JSONValue].self) { self = .array(a); return }
        if let b = try? c.decode(Bool.self) { self = .bool(b); return }
        if let d = try? c.decode(Double.self) { self = .double(d); return }
        if let o = try? c.decode([String: JSONValue].self) { self = .object(o); return }
        throw DecodingError.dataCorruptedError(in: c, debugDescription: "Unsupported JSON value")
    }

    public func encode(to encoder: Encoder) throws {
        var c = encoder.singleValueContainer()
        switch self {
        case .null: try c.encodeNil()
        case .bool(let b): try c.encode(b)
        case .int(let i): try c.encode(i)
        case .double(let d): try c.encode(d)
        case .string(let s): try c.encode(s)
        case .array(let a): try c.encode(a)
        case .object(let o): try c.encode(o)
        }
    }

    /// Parses JSON text. Numbers without a fraction or exponent become `.int`.
    public static func parse(_ text: String) throws -> JSONValue {
        try parse(Data(text.utf8))
    }

    /// Parses JSON data with one `JSONSerialization` pass and a conversion, several times
    /// faster than `JSONDecoder` on large arrays (docs/mac/modules/dossier.md § Loading speed).
    /// A document the conversion can't map with certainty goes through `JSONDecoder`
    /// instead, so the result, and the error for bad input, are exactly `JSONDecoder`'s.
    public static func parse(_ data: Data) throws -> JSONValue {
        if let root = try? JSONSerialization.jsonObject(with: data, options: [.fragmentsAllowed]),
           let value = ParsedDocument.convert(root, depth: 0)
        {
            return value
        }
        return try JSONDecoder().decode(JSONValue.self, from: data)
    }

    /// Decodes `type` with a default `JSONDecoder`, except that every `JSONValue` inside
    /// it is read from one `JSONSerialization` pass over the same data instead of probed
    /// for kind by kind. For a dossier whose tests hold large inputs that cuts loading
    /// from tens of milliseconds to a few. Everything else, every error included, is
    /// `JSONDecoder`'s.
    public static func decode<T: Decodable>(_ type: T.Type, from data: Data) throws -> T {
        try decode(type, from: data, using: JSONDecoder())
    }

    /// `decode(_:from:)` with the caller's decoder, which keeps its settings and has the
    /// parsed document added to its `userInfo` for the call.
    public static func decode<T: Decodable>(_ type: T.Type, from data: Data, using decoder: JSONDecoder) throws -> T {
        defer { decoder.userInfo[ParsedDocument.key] = nil }
        if let root = try? JSONSerialization.jsonObject(with: data, options: [.fragmentsAllowed]) {
            decoder.userInfo[ParsedDocument.key] = ParsedDocument(root: root)
        }
        return try decoder.decode(type, from: data)
    }

    /// Compact, key-sorted JSON text. Stable, so it is safe inside cached prompt prefixes.
    public var compactText: String {
        let enc = JSONEncoder()
        enc.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
        guard let data = try? enc.encode(self) else { return "null" }
        return String(decoding: data, as: UTF8.self)
    }

    public subscript(key: String) -> JSONValue? {
        if case .object(let o) = self { return o[key] }
        return nil
    }

    public var stringValue: String? { if case .string(let s) = self { return s }; return nil }
    public var arrayValue: [JSONValue]? { if case .array(let a) = self { return a }; return nil }
    public var objectValue: [String: JSONValue]? { if case .object(let o) = self { return o }; return nil }
    public var intValue: Int64? {
        switch self {
        case .int(let i): return i
        case .double(let d) where d.rounded() == d: return Int64(d)
        default: return nil
        }
    }
    public var doubleValue: Double? {
        switch self {
        case .int(let i): return Double(i)
        case .double(let d): return d
        default: return nil
        }
    }
    public var boolValue: Bool? { if case .bool(let b) = self { return b }; return nil }
}

/// A document parsed by `JSONSerialization`, handed to `JSONValue.init(from:)` through
/// the decoder's `userInfo` so each `JSONValue` can be read from it by coding path.
///
/// Reading Foundation objects back as Swift values has traps, and `convert` returns nil
/// (the caller then asks `JSONDecoder`) wherever the answer could differ from
/// `JSONDecoder`'s:
/// - a boolean is an `NSNumber` that `as? Int` reads as 1; it is told apart by its Core
///   Foundation type, never by value;
/// - a number with a fraction or an exponent arrives as a rounded `Double`, while
///   `JSONDecoder` reads `9007199254740993.0` as that exact `Int64`; the `Double` is only
///   trusted below 2^53, where it is exact;
/// - a number too long for a `Double` or `Int64` arrives as an `NSDecimalNumber`, and
///   `-1e400` as `-inf` where `JSONDecoder` rejects it;
/// - `JSONSerialization` accepts nesting deeper than `JSONDecoder`'s limit of 512.
final class ParsedDocument: @unchecked Sendable {
    // Unchecked: the Foundation containers are immutable and never mutated after parsing.
    static let key = CodingUserInfoKey(rawValue: "opengrind.JSONValue.parsedDocument")!
    /// `JSONDecoder` refuses documents nested over 512, so a deeper value takes its path and gets its error.
    static let maxDepth = 512

    private let root: AnyObject

    init(root: Any) { self.root = root as AnyObject }

    /// The value at `path`, or nil if the path leads nowhere in this document or the
    /// value can't be converted with certainty.
    func value(at path: [any CodingKey]) -> JSONValue? {
        var node = root
        for key in path {
            switch CFGetTypeID(node) {
            case Kind.array:
                let array = unsafeDowncast(node, to: NSArray.self)
                guard let index = key.intValue, index >= 0, index < array.count else { return nil }
                node = array.object(at: index) as AnyObject
            case Kind.dictionary:
                guard let child = unsafeDowncast(node, to: NSDictionary.self).object(forKey: key.stringValue) else { return nil }
                node = child as AnyObject
            default:
                return nil
            }
        }
        return Self.convert(node, depth: path.count)
    }

    static func convert(_ root: Any, depth: Int) -> JSONValue? { convert(root as AnyObject, depth: depth) }

    /// Dispatches on the Core Foundation type rather than with Swift casts (`as? String`,
    /// `as? NSArray`): a dynamic cast per element was most of the conversion's cost.
    ///
    /// Walks the document with a stack of its own instead of recursing: a result nested
    /// 300 levels deep is read on a task's 512 KB stack, which that many recursive
    /// frames, or `JSONDecoder`'s, don't fit in.
    private static func convert(_ root: AnyObject, depth: Int) -> JSONValue? {
        var open: [Container] = []
        var node = root
        var level = depth
        var finished: JSONValue?
        while true {
            if let value = finished {
                // Hand a finished value to the container it belongs to, then fetch that
                // container's next member or finish the container too.
                guard !open.isEmpty else { return value }
                finished = nil
                open[open.count - 1].values.append(value)
                switch open[open.count - 1].next() {
                case .member(let member): node = member
                case .end:
                    finished = open.removeLast().value
                    level -= 1
                    continue
                case .invalid: return nil
                }
            }
            switch CFGetTypeID(node) {
            case Kind.array, Kind.dictionary:
                guard level < maxDepth, var container = Container(node) else { return nil }
                switch container.next() {
                case .member(let member):
                    node = member
                    open.append(container)
                    level += 1
                case .end: finished = container.value
                case .invalid: return nil
                }
            case Kind.number, Kind.boolean:
                guard let value = convert(number: unsafeDowncast(node, to: NSNumber.self)) else { return nil }
                finished = value
            case Kind.string:
                finished = .string(unsafeDowncast(node, to: NSString.self) as String)
            case Kind.null:
                finished = .null
            default:
                return nil
            }
        }
    }

    /// An array or an object being converted: its members, and the values converted so far.
    private struct Container {
        enum Step { case member(AnyObject), end, invalid }

        private let array: CFArray?
        private let keys: [String]
        private let members: [AnyObject]
        private let count: Int
        private var index = 0
        var values: [JSONValue] = []

        /// Nil for a dictionary with a key that isn't a string.
        init?(_ node: AnyObject) {
            if CFGetTypeID(node) == Kind.array {
                let array = unsafeDowncast(node, to: CFArray.self)
                self.array = array
                keys = []
                members = []
                count = CFArrayGetCount(array)
            } else {
                let object = unsafeDowncast(node, to: NSDictionary.self)
                var keys: [String] = []
                var members: [AnyObject] = []
                keys.reserveCapacity(object.count)
                members.reserveCapacity(object.count)
                for (key, element) in object {
                    guard let key = key as? String else { return nil }
                    keys.append(key)
                    members.append(element as AnyObject)
                }
                array = nil
                self.keys = keys
                self.members = members
                count = keys.count
            }
            values.reserveCapacity(count)
        }

        mutating func next() -> Step {
            guard index < count else { return .end }
            defer { index += 1 }
            guard let array else { return .member(members[index]) }
            guard let element = CFArrayGetValueAtIndex(array, index) else { return .invalid }
            return .member(Unmanaged<AnyObject>.fromOpaque(element).takeUnretainedValue())
        }

        /// The array, or the object of the keys with the values converted for them.
        var value: JSONValue {
            if array != nil { return .array(values) }
            var fields: [String: JSONValue] = [:]
            fields.reserveCapacity(keys.count)
            for (key, value) in zip(keys, values) { fields[key] = value }
            return .object(fields)
        }
    }

    private enum Kind {
        static let number = CFNumberGetTypeID()
        static let boolean = CFBooleanGetTypeID()
        static let string = CFStringGetTypeID()
        static let array = CFArrayGetTypeID()
        static let dictionary = CFDictionaryGetTypeID()
        static let null = CFNullGetTypeID()
    }

    /// Doubles below this are exact integers or not integers at all.
    private static let exactDoubleLimit = 0x1p53

    private static func convert(number: NSNumber) -> JSONValue? {
        if CFGetTypeID(number) == Kind.boolean { return .bool(number.boolValue) }
        if number is NSDecimalNumber { return nil }
        if CFNumberIsFloatType(number) {
            // The text had a fraction or an exponent. Below 2^53 the Double is exact, so
            // it is a whole number exactly when JSONDecoder would read an Int64 ("3.0",
            // "1e2"); above, only the text can say.
            let value = number.doubleValue
            guard value.isFinite, abs(value) < exactDoubleLimit else { return nil }
            if let integer = Int64(exactly: value) { return .int(integer) }
            return .double(value)
        }
        switch number.objCType.pointee {
        case CChar(UInt8(ascii: "q")):
            return .int(number.int64Value)
        case CChar(UInt8(ascii: "Q")):
            // Between Int64.max and UInt64.max. Rounding the integer to a Double gives the
            // same Double as rounding its text, which is what JSONDecoder does.
            let value = number.uint64Value
            return value <= UInt64(Int64.max) ? .int(Int64(value)) : .double(Double(value))
        default:
            return nil
        }
    }
}

extension JSONValue: ExpressibleByStringLiteral, ExpressibleByIntegerLiteral, ExpressibleByBooleanLiteral,
    ExpressibleByArrayLiteral, ExpressibleByDictionaryLiteral, ExpressibleByFloatLiteral, ExpressibleByNilLiteral
{
    public init(stringLiteral value: String) { self = .string(value) }
    public init(integerLiteral value: Int64) { self = .int(value) }
    public init(booleanLiteral value: Bool) { self = .bool(value) }
    public init(arrayLiteral elements: JSONValue...) { self = .array(elements) }
    public init(dictionaryLiteral elements: (String, JSONValue)...) {
        self = .object(Dictionary(elements, uniquingKeysWith: { $1 }))
    }
    public init(floatLiteral value: Double) { self = .double(value) }
    public init(nilLiteral: ()) { self = .null }
}
