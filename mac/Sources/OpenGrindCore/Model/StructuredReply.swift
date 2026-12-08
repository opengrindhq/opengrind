import Foundation

/// One thing lenient decoding changed to make a model's structured reply fit its type.
///
/// Claude with structured output never produces these; a local model without constrained
/// decoding does (evidence dimension `"edgeCases"`, hire signal
/// `"strong"`). The notebook, the report and the simulated candidate's move each keep the
/// list in `decodingRepairs`, so it reaches the session log and the saved files with the
/// value it describes.
public struct DecodingRepair: Codable, Sendable, Hashable, CustomStringConvertible {
    public enum Kind: String, Codable, Sendable, Hashable {
        /// A near miss read as the closest valid value (`"Strong Hire"` → `strongHire`).
        case mapped
        /// Missing or unreadable, replaced by the value that makes the engine do nothing.
        case defaulted
        /// A list item that couldn't be read at all, left out.
        case dropped
    }

    public var kind: Kind
    /// Where in the reply, e.g. `dimensions[1].signal`.
    public var path: String
    /// What was there and what was done, e.g. `"strong" read as strongHire`.
    public var detail: String

    public init(kind: Kind, path: String, detail: String) {
        self.kind = kind; self.path = path; self.detail = detail
    }

    public var description: String { "\(path): \(detail)" }
}

extension Array where Element == DecodingRepair {
    /// One line for a log: "3 repairs (1 dropped): dimensions[1].signal: …; …".
    public var summary: String {
        let dropped = filter { $0.kind == .dropped }.count
        let head = "\(count) repair\(count == 1 ? "" : "s")" + (dropped > 0 ? " (\(dropped) dropped)" : "")
        return head + ": " + map(\.description).joined(separator: "; ")
    }
}

/// Finding and decoding the JSON object in a model's reply.
public enum StructuredReply {
    /// The first complete, parseable JSON object in `text`, as text.
    ///
    /// Models without constrained decoding wrap JSON in prose or code fences, and small ones
    /// put raw newlines and tabs inside strings (code in a `"code"` field), which JSON forbids.
    /// Objects are found by brace matching that respects strings and escapes; one that only
    /// parses once control characters inside its strings are escaped is returned escaped.
    public static func firstJSONObject(in text: String) -> String? {
        var searchFrom = text.startIndex
        while let start = text[searchFrom...].firstIndex(of: "{") {
            if let end = matchingBrace(in: text, from: start) {
                let candidate = String(text[start...end])
                if (try? JSONValue.parse(candidate))?.objectValue != nil { return candidate }
                let escaped = escapingControlCharactersInStrings(candidate)
                if escaped != candidate, (try? JSONValue.parse(escaped))?.objectValue != nil { return escaped }
            }
            searchFrom = text.index(after: start)
        }
        return nil
    }

    /// Decodes `T` from the first JSON object in `text`. Errors are `StructuredReplyError`s
    /// whose reason names the field, so a saved report error reads as something a person can
    /// act on rather than a `DecodingError` dump.
    public static func decode<T: Decodable>(_ type: T.Type, from text: String) throws -> T {
        let name = String(describing: T.self)
        guard let object = firstJSONObject(in: text) else {
            throw StructuredReplyError.undecodable(type: name, reason: noObjectReason)
        }
        do {
            return try JSONDecoder().decode(T.self, from: Data(object.utf8))
        } catch let mismatch as SchemaMismatch {
            throw StructuredReplyError.undecodable(type: name, reason: mismatch.description)
        } catch let error as DecodingError {
            throw StructuredReplyError.undecodable(type: name, reason: describe(error))
        } catch {
            throw StructuredReplyError.undecodable(type: name, reason: String(describing: error))
        }
    }

    /// Decodes `T` from a completion, after reading its stop reason.
    ///
    /// A refusal is not decoded at all: the API says to discard a refusal's partial output.
    /// A reply cut off at the token limit that doesn't decode is reported as cut off, which is
    /// the cause; decoding the truncated text would instead blame whatever field it happens to
    /// lack (or a complete nested object found inside it). One that does decode is kept: a model
    /// without constrained decoding can close its JSON and run on until the limit.
    public static func decode<T: Decodable>(_ type: T.Type, from completion: ChatCompletion) throws -> T {
        let name = String(describing: T.self)
        if completion.stopReason == .refusal { throw StructuredReplyError.refused(type: name) }
        do {
            return try decode(T.self, from: completion.text)
        } catch let error as StructuredReplyError {
            guard completion.stopReason == .maxTokens else { throw error }
            throw StructuredReplyError.cutOff(type: name, outputTokens: completion.usage.outputTokens)
        }
    }

    static let noObjectReason = "no JSON object in the reply"

    /// A `DecodingError` as "path: what went wrong".
    static func describe(_ error: DecodingError) -> String {
        switch error {
        case .typeMismatch(_, let context), .valueNotFound(_, let context), .keyNotFound(_, let context),
             .dataCorrupted(let context):
            let path = LenientReader.path(context.codingPath)
            return path.isEmpty ? context.debugDescription : "\(path): \(context.debugDescription)"
        @unknown default:
            return String(describing: error)
        }
    }

    private static func matchingBrace(in text: String, from start: String.Index) -> String.Index? {
        var depth = 0
        var inString = false
        var escaped = false
        var i = start
        while i < text.endIndex {
            let c = text[i]
            if inString {
                if escaped { escaped = false } else if c == "\\" { escaped = true } else if c == "\"" { inString = false }
            } else if c == "\"" {
                inString = true
            } else if c == "{" {
                depth += 1
            } else if c == "}" {
                depth -= 1
                if depth == 0 { return i }
            }
            i = text.index(after: i)
        }
        return nil
    }

    static func escapingControlCharactersInStrings(_ json: String) -> String {
        var out = ""
        out.reserveCapacity(json.count)
        var inString = false
        var escaped = false
        for c in json {
            if inString {
                if escaped {
                    escaped = false
                    out.append(c)
                    continue
                }
                switch c {
                case "\\": escaped = true; out.append(c)
                case "\"": inString = false; out.append(c)
                case "\n": out += "\\n"
                case "\r": out += "\\r"
                case "\t": out += "\\t"
                default: out.append(c)
                }
            } else {
                if c == "\"" { inString = true }
                out.append(c)
            }
        }
        return out
    }
}

/// A model reply that should have been JSON of a known shape but wasn't.
public enum StructuredReplyError: Error, Equatable, CustomStringConvertible {
    case undecodable(type: String, reason: String)
    /// The reply stopped at its output-token limit before its JSON was complete.
    /// `outputTokens` is what the provider reported (0 when it reported nothing).
    case cutOff(type: String, outputTokens: Int)
    /// The model declined (`stop_reason: refusal`); whatever streamed before is discarded unread.
    case refused(type: String)

    public var description: String {
        switch self {
        case .undecodable(let type, let reason): "The model's \(type) could not be decoded: \(reason)"
        case .cutOff(let type, let outputTokens): "The model's \(type) was cut off at the token limit (\(outputTokens) output tokens)"
        case .refused(let type): "The model refused to write the \(type)"
        }
    }
}

/// A reply that can't be read even leniently: the whole value is unusable. Its description
/// ("summary: missing") becomes `StructuredReplyError`'s reason.
struct SchemaMismatch: Error, CustomStringConvertible {
    var path: String
    var problem: String
    var description: String { path.isEmpty ? problem : "\(path): \(problem)" }
}

extension StructuredReplyError: LocalizedError {
    public var errorDescription: String? {
        switch self {
        case .undecodable(let type, let reason):
            let who = Self.role(of: type)
            return reason == StructuredReply.noObjectReason
                ? "The \(who) model's answer had no JSON object in it."
                : "The \(who) model's answer didn't match the schema: \(reason)"
        case .cutOff(let type, let outputTokens):
            // Thinking counts toward the limit, so a lower effort leaves more of it for the answer.
            let when = outputTokens > 0 ? "after \(outputTokens) output tokens" : "at its output limit"
            return "The \(Self.role(of: type)) model's answer was cut off \(when), before it was complete. "
                + "A lower effort for that model in Settings leaves more room for the answer."
        case .refused(let type):
            return "The \(Self.role(of: type)) model declined to answer (a refusal), so nothing it wrote was used. "
                + "Trying again may work."
        }
    }

    /// The model role that writes `type`, as a person would name it.
    static func role(of type: String) -> String {
        switch type {
        case String(describing: Notebook.self): "thinker"
        case String(describing: Report.self): "report"
        case String(describing: SimulatedCandidateReply.self): "simulated candidate"
        default: type
        }
    }
}

// MARK: - Reading leniently

/// Collects the repairs made while reading one reply. A class so nested readers share it.
final class RepairLog {
    private(set) var repairs: [DecodingRepair] = []
    func add(_ kind: DecodingRepair.Kind, _ path: String, _ detail: String) {
        repairs.append(DecodingRepair(kind: kind, path: path, detail: detail))
    }
}

/// Reads one JSON object from a model's reply field by field, repairing what can be repaired
/// and recording each repair.
///
/// The rules, which every type read this way follows:
/// - A field that is missing or of the wrong type takes a default, chosen so that the engine
///   does nothing it wouldn't have done without the field (no cut-in, no phase move, no
///   hint). Optional fields that are missing are simply nil (our own saved files omit nils).
/// - A list is read item by item; an item that can't be read is dropped, not the list.
/// - An enum value is matched exactly, then ignoring case and punctuation, then through the
///   type's synonyms (`LenientEnum`). Values that match nothing are not guessed at.
/// - Numbers may arrive as numeric strings; booleans as "true"/"yes"/1.
/// - Only a value missing the field the type can't do without throws (`SchemaMismatch`).
struct LenientReader {
    let fields: [String: JSONValue]
    let path: String
    let log: RepairLog

    /// A reader for the top level, which must be an object.
    init(root value: JSONValue, log: RepairLog) throws {
        guard let fields = value.objectValue else { throw SchemaMismatch(path: "", problem: "the reply isn't a JSON object") }
        self.init(fields: fields, path: "", log: log)
    }

    private init(fields: [String: JSONValue], path: String, log: RepairLog) {
        self.fields = fields; self.path = path; self.log = log
    }

    func at(_ key: String) -> String { path.isEmpty ? key : "\(path).\(key)" }

    /// Whether `key` is present with a non-null value.
    func has(_ key: String) -> Bool {
        if let value = fields[key], value != .null { return true }
        return false
    }

    // MARK: Strings

    /// A string the value can't do without.
    func requiredString(_ key: String) throws -> String {
        guard let value = fields[key] else { throw SchemaMismatch(path: at(key), problem: "missing") }
        guard let text = value.stringValue else { throw SchemaMismatch(path: at(key), problem: "not text (\(Self.brief(value)))") }
        return text
    }

    func string(_ key: String, default fallback: String = "") -> String {
        guard let value = fields[key] else {
            log.add(.defaulted, at(key), "missing")
            return fallback
        }
        guard let text = value.stringValue else {
            log.add(.defaulted, at(key), "not text (\(Self.brief(value)))")
            return fallback
        }
        return text
    }

    func optionalString(_ key: String) -> String? {
        guard let value = fields[key], value != .null else { return nil }
        guard let text = value.stringValue else {
            log.add(.defaulted, at(key), "not text (\(Self.brief(value))), read as null")
            return nil
        }
        return text
    }

    /// A list of strings; anything else in it is dropped.
    func strings(_ key: String) -> [String] {
        list(key) { item, path in
            guard let text = item.stringValue else { throw SchemaMismatch(path: path, problem: "not text (\(Self.brief(item)))") }
            return text
        }
    }

    // MARK: Numbers and booleans

    func double(_ key: String) -> Double? {
        guard let value = fields[key], value != .null else { return nil }
        if let number = value.doubleValue { return number }
        if let text = value.stringValue, let number = Double(text.trimmingCharacters(in: .whitespaces)) {
            log.add(.mapped, at(key), "\"\(text)\" read as \(number)")
            return number
        }
        log.add(.defaulted, at(key), "not a number (\(Self.brief(value)))")
        return nil
    }

    func double(_ key: String, default fallback: Double) -> Double {
        if !has(key) {
            log.add(.defaulted, at(key), "missing, read as \(fallback)")
            return fallback
        }
        return double(key) ?? fallback
    }

    /// A confidence from 0 to 1. A value over 1 and up to 100 is read as a percentage (`85` →
    /// 0.85): clamping it to 1 would turn a model's "85%" into certainty, and the engine
    /// interrupts the candidate on confidence. Anything else out of range counts as 0.
    func confidence(_ key: String) -> Double {
        guard has(key) else {
            log.add(.defaulted, at(key), "missing, read as 0")
            return 0
        }
        guard let value = double(key) else { return 0 }
        if (0...1).contains(value) { return value }
        if value > 1, value <= 100 {
            log.add(.mapped, at(key), "\(value) read as a percentage, \(value / 100)")
            return value / 100
        }
        log.add(.defaulted, at(key), "\(value) is out of range, read as 0")
        return 0
    }

    func int(_ key: String) -> Int? {
        guard let value = fields[key], value != .null else { return nil }
        if let number = value.intValue { return Int(number) }
        if let text = value.stringValue, let number = Int(text.trimmingCharacters(in: .whitespaces)) {
            log.add(.mapped, at(key), "\"\(text)\" read as \(number)")
            return number
        }
        log.add(.defaulted, at(key), "not a whole number (\(Self.brief(value)))")
        return nil
    }

    func int(_ key: String, default fallback: Int) -> Int {
        if !has(key) {
            log.add(.defaulted, at(key), "missing, read as \(fallback)")
            return fallback
        }
        return int(key) ?? fallback
    }

    func bool(_ key: String, default fallback: Bool) -> Bool {
        guard let value = fields[key], value != .null else {
            log.add(.defaulted, at(key), "missing, read as \(fallback)")
            return fallback
        }
        if let flag = value.boolValue { return flag }
        if let number = value.intValue, number == 0 || number == 1 {
            log.add(.mapped, at(key), "\(number) read as \(number == 1)")
            return number == 1
        }
        if let text = value.stringValue {
            switch text.trimmingCharacters(in: .whitespaces).lowercased() {
            case "true", "yes":
                log.add(.mapped, at(key), "\"\(text)\" read as true")
                return true
            case "false", "no":
                log.add(.mapped, at(key), "\"\(text)\" read as false")
                return false
            default: break
            }
        }
        log.add(.defaulted, at(key), "not true or false (\(Self.brief(value))), read as \(fallback)")
        return fallback
    }

    // MARK: Enums

    func requiredEnumeration<E: LenientEnum>(_ key: String, _ type: E.Type = E.self) throws -> E {
        try requiredEnumerationMatch(key).value
    }

    /// The case and whether the model wrote its raw value exactly, for a caller that has to
    /// choose between an exact entry and a mapped one.
    func requiredEnumerationMatch<E: LenientEnum>(_ key: String, _ type: E.Type = E.self) throws -> (value: E, exact: Bool) {
        guard let value = fields[key], value != .null else { throw SchemaMismatch(path: at(key), problem: "missing") }
        guard let text = value.stringValue else { throw SchemaMismatch(path: at(key), problem: "not text (\(Self.brief(value)))") }
        guard let match = E.lenientMatch(text) else {
            throw SchemaMismatch(path: at(key), problem: "\"\(text)\" isn't one of \(E.allCases.map(\.rawValue).joined(separator: ", "))")
        }
        if !match.exact { log.add(.mapped, at(key), "\"\(text)\" read as \(match.value.rawValue)") }
        return match
    }

    func enumeration<E: LenientEnum>(_ key: String, default fallback: E) -> E {
        guard has(key) else {
            log.add(.defaulted, at(key), "missing, read as \(fallback.rawValue)")
            return fallback
        }
        do {
            return try requiredEnumeration(key)
        } catch let mismatch as SchemaMismatch {
            log.add(.defaulted, mismatch.path, "\(mismatch.problem); read as \(fallback.rawValue)")
            return fallback
        } catch {
            return fallback
        }
    }

    /// A nullable enum: null or missing is nil; an unreadable value is nil too, recorded.
    /// `allowed` narrows the valid cases (a schema enum that is a subset of the Swift type).
    func optionalEnumeration<E: LenientEnum>(_ key: String, allowed: [E]? = nil) -> E? {
        guard has(key) else { return nil }
        do {
            let value: E = try requiredEnumeration(key)
            if let allowed, !allowed.contains(value) {
                log.add(.defaulted, at(key), "\(value.rawValue) isn't allowed here, read as null")
                return nil
            }
            return value
        } catch let mismatch as SchemaMismatch {
            log.add(.defaulted, mismatch.path, "\(mismatch.problem); read as null")
            return nil
        } catch {
            return nil
        }
    }

    // MARK: Objects and lists

    /// A nested object read with `read`; missing, not an object, or unreadable → `fallback`.
    func object<T>(_ key: String, default fallback: @autoclosure () -> T, _ read: (LenientReader) throws -> T) -> T {
        guard let value = fields[key], value != .null else {
            log.add(.defaulted, at(key), "missing, left empty")
            return fallback()
        }
        guard let nested = value.objectValue else {
            log.add(.defaulted, at(key), "not an object (\(Self.brief(value))), left empty")
            return fallback()
        }
        do {
            return try read(LenientReader(fields: nested, path: at(key), log: log))
        } catch let mismatch as SchemaMismatch {
            log.add(.defaulted, at(key), "unreadable (\(mismatch.description)), left empty")
            return fallback()
        } catch {
            log.add(.defaulted, at(key), "unreadable, left empty")
            return fallback()
        }
    }

    /// A list of objects, each read with `read`; items that fail are dropped and recorded.
    func objects<T>(_ key: String, _ read: (LenientReader) throws -> T) -> [T] {
        list(key) { item, path in
            guard let nested = item.objectValue else { throw SchemaMismatch(path: path, problem: "not an object (\(Self.brief(item)))") }
            return try read(LenientReader(fields: nested, path: path, log: log))
        }
    }

    private func list<T>(_ key: String, _ read: (JSONValue, String) throws -> T) -> [T] {
        guard let value = fields[key], value != .null else {
            log.add(.defaulted, at(key), "missing, read as an empty list")
            return []
        }
        guard let items = value.arrayValue else {
            log.add(.defaulted, at(key), "not a list (\(Self.brief(value))), read as empty")
            return []
        }
        var result: [T] = []
        for (index, item) in items.enumerated() {
            let path = "\(at(key))[\(index)]"
            do {
                result.append(try read(item, path))
            } catch let mismatch as SchemaMismatch {
                log.add(.dropped, path, mismatch.path == path ? mismatch.problem : mismatch.description)
            } catch {
                log.add(.dropped, path, String(describing: error))
            }
        }
        return result
    }

    // MARK: Helpers

    /// A short description of a value for a repair note.
    static func brief(_ value: JSONValue) -> String {
        switch value {
        case .null: "null"
        case .bool(let b): "\(b)"
        case .int(let i): "\(i)"
        case .double(let d): "\(d)"
        case .string(let s): "\"\(s.count > 40 ? String(s.prefix(40)) + "…" : s)\""
        case .array(let a): "a list of \(a.count)"
        case .object: "an object"
        }
    }

    /// A coding path as "a.b[2].c".
    static func path(_ keys: [any CodingKey]) -> String {
        var out = ""
        for key in keys {
            if let index = key.intValue {
                out += "[\(index)]"
            } else {
                out += out.isEmpty ? key.stringValue : ".\(key.stringValue)"
            }
        }
        return out
    }
}

/// Saved repairs travel with the value; this reads them back (our own writes, so strictly).
extension LenientReader {
    func savedRepairs() -> [DecodingRepair] {
        guard let value = fields[decodingRepairsKey], let data = try? JSONEncoder().encode(value) else { return [] }
        return (try? JSONDecoder().decode([DecodingRepair].self, from: data)) ?? []
    }
}

/// The key under which `decodingRepairs` is saved. Not in any schema: models never write it.
let decodingRepairsKey = "decodingRepairs"

// MARK: - Near-miss enum values

/// An enum a model writes as a string, with the near misses it may be read from.
protocol LenientEnum: RawRepresentable, CaseIterable, Hashable where RawValue == String, AllCases == [Self] {
    /// Other words models use for a case, keyed by their normalised form (`lenientKey`).
    static var synonyms: [String: Self] { get }
}

extension LenientEnum {
    static var synonyms: [String: Self] { [:] }

    /// The case `text` names: exactly, then ignoring case, spaces and punctuation, then by
    /// synonym. `exact` is false when it took more than the raw value.
    static func lenientMatch(_ text: String) -> (value: Self, exact: Bool)? {
        if let exact = Self(rawValue: text) { return (exact, true) }
        let key = lenientKey(text)
        if let match = allCases.first(where: { lenientKey($0.rawValue) == key }) { return (match, false) }
        if let synonym = synonyms[key] { return (synonym, false) }
        return nil
    }
}

/// Lowercase letters and digits only: "Strong Hire", "strong_hire" and "STRONG-HIRE" all
/// become "stronghire".
func lenientKey(_ text: String) -> String {
    String(text.lowercased().unicodeScalars.filter { CharacterSet.alphanumerics.contains($0) }.map(Character.init))
}
