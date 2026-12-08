import Foundation
import OpenGrindCore

/// Reading and writing dossier files.
///
/// Files are meant to be read and edited by people and agents, and diffed in git, so the
/// output is deterministic and laid out for reading: keys in the order the model declares
/// them (`id`, `title`, … rather than alphabetical), objects indented, and arrays that hold
/// no objects kept on one line, so a test reads `"args": [[2, 7, 11, 15], 9]`.
/// `JSONEncoder` alone can't do this: without `.sortedKeys` its key order changes from run
/// to run, and with `.prettyPrinted` every number of a large test gets its own line.
public enum DossierJSON {
    public static func encode(_ dossier: ProblemDossier) throws -> Data { Data(try format(dossier).utf8) }

    public static func encode(_ draft: DossierDraft) throws -> Data { Data(try format(draft).utf8) }

    /// Decodes a dossier file. `JSONValue.decode` reads the tests' arguments and answers
    /// from one `JSONSerialization` pass: the bundled Kth Largest dossier (417 KB) loads in
    /// 8 ms instead of 145 (docs/mac/modules/dossier.md § Loading speed).
    public static func decodeDossier(_ data: Data) throws -> ProblemDossier {
        try JSONValue.decode(ProblemDossier.self, from: data)
    }

    /// Decodes a draft file, the same way as a dossier.
    public static func decodeDraft(_ data: Data) throws -> DossierDraft {
        try JSONValue.decode(DossierDraft.self, from: data)
    }

    /// Compact, key-sorted JSON on one line, for prompts.
    static func compact<T: Encodable>(_ value: T) throws -> String {
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
        return String(decoding: try encoder.encode(value), as: UTF8.self)
    }

    static func format<T: Encodable>(_ value: T) throws -> String {
        var parser = Parser(bytes: Array(try compact(value).utf8))
        let node = try parser.parseValue()
        var output = ""
        write(node, indent: "", into: &output)
        return output + "\n"
    }

    /// Declaration order of every key in the dossier model, flattened. A key shared by two
    /// types sits where it reads well in both: `followUps` (the dossier and the time plan),
    /// and `title` (the dossier and its `source`), which is why `source`'s `site`, `number`
    /// and `slug` are listed before `title`; the dossier has no keys of those names, so its
    /// own order is unaffected. A key missing from the list sorts after every listed one,
    /// alphabetically, which is how `source` once came out as title, number, site, slug.
    static let keyOrder: [String: Int] = {
        let keys = [
            "id", "schemaVersion", "site", "number", "slug", "title", "url",
            "difficulty", "topics", "statement", "examples", "constraints", "figures",
            "signature", "compare", "clarifications", "solutionLadder", "wrongApproaches", "hints", "tests",
            "intro", "clarify", "approach", "coding", "testing", "followUps", "wrapUp", "timePlan",
            "rubric", "neverReveal", "vocabulary", "interviewerNotes", "provenance", "source", "companies", "editorial",
            "company", "recency", "frequency",
            "input", "output", "explanation", "svg", "caption", "alt",
            "kind", "function", "design", "className", "constructor", "methods", "name", "params", "type", "returns",
            "inPlaceArgument", "mode", "tolerance", "pythonChecker",
            "question", "answer", "volunteer", "goodAnswer",
            "idea", "timeComplexity", "spaceComplexity", "optimal", "keyInsight", "referencePython", "commonBugs", "referenceCode",
            "whyWrong", "counterexample", "probe", "level", "text", "when",
            "args", "expected", "category", "visible", "note", "dimension", "strong", "weak",
            "dossier", "largeTests", "wrongApproachChecks", "generatorPython",
            "wrongApproachId", "counterexampleTestId", "naivePython",
        ]
        return Dictionary(keys.enumerated().map { ($1, $0) }, uniquingKeysWith: { first, _ in first })
    }()

    // MARK: - Layout

    /// A parsed JSON value that keeps scalars and keys as their original text, so the
    /// formatter never re-encodes a string or a number.
    private indirect enum Node {
        case scalar(String)
        case array([Node])
        case object([(key: String, value: Node)])

        var containsObject: Bool {
            switch self {
            case .scalar: false
            case .object: true
            case .array(let items): items.contains(where: \.containsObject)
            }
        }
    }

    private static func write(_ node: Node, indent: String, into output: inout String) {
        switch node {
        case .scalar(let text):
            output += text
        case .array(let items) where items.isEmpty:
            output += "[]"
        case .array(let items) where !node.containsObject:
            output += "["
            for (index, item) in items.enumerated() {
                if index > 0 { output += ", " }
                write(item, indent: indent, into: &output)
            }
            output += "]"
        case .array(let items):
            output += "[\n"
            for (index, item) in items.enumerated() {
                output += indent + "  "
                write(item, indent: indent + "  ", into: &output)
                output += index < items.count - 1 ? ",\n" : "\n"
            }
            output += indent + "]"
        case .object(let fields) where fields.isEmpty:
            output += "{}"
        case .object(let fields):
            let ordered = fields.enumerated().sorted { a, b in
                let ra = keyOrder[unquoted(a.element.key)] ?? Int.max
                let rb = keyOrder[unquoted(b.element.key)] ?? Int.max
                return ra != rb ? ra < rb : a.offset < b.offset
            }.map(\.element)
            output += "{\n"
            for (index, field) in ordered.enumerated() {
                output += indent + "  " + field.key + ": "
                write(field.value, indent: indent + "  ", into: &output)
                output += index < ordered.count - 1 ? ",\n" : "\n"
            }
            output += indent + "}"
        }
    }

    private static func unquoted(_ key: String) -> String { String(key.dropFirst().dropLast()) }

    // MARK: - Parsing

    struct FormatError: Error, CustomStringConvertible {
        var offset: Int
        var description: String { "Malformed JSON at byte \(offset)" }
    }

    /// Parses the compact output of `JSONEncoder`, keeping token text verbatim.
    private struct Parser {
        let bytes: [UInt8]
        var index = 0

        mutating func parseValue() throws -> Node {
            guard index < bytes.count else { throw FormatError(offset: index) }
            switch bytes[index] {
            case UInt8(ascii: "{"): return try parseObject()
            case UInt8(ascii: "["): return try parseArray()
            case UInt8(ascii: "\""): return .scalar(try parseString())
            default: return .scalar(parseBareToken())
            }
        }

        private mutating func parseObject() throws -> Node {
            index += 1
            var fields: [(key: String, value: Node)] = []
            if try peek() == UInt8(ascii: "}") { index += 1; return .object(fields) }
            while true {
                let key = try parseString()
                try expect(":")
                fields.append((key, try parseValue()))
                if try peek() == UInt8(ascii: ",") { index += 1; continue }
                try expect("}")
                return .object(fields)
            }
        }

        private mutating func parseArray() throws -> Node {
            index += 1
            var items: [Node] = []
            if try peek() == UInt8(ascii: "]") { index += 1; return .array(items) }
            while true {
                items.append(try parseValue())
                if try peek() == UInt8(ascii: ",") { index += 1; continue }
                try expect("]")
                return .array(items)
            }
        }

        private mutating func parseString() throws -> String {
            guard index < bytes.count, bytes[index] == UInt8(ascii: "\"") else { throw FormatError(offset: index) }
            let start = index
            index += 1
            while index < bytes.count {
                switch bytes[index] {
                case UInt8(ascii: "\\"): index += 2
                case UInt8(ascii: "\""):
                    index += 1
                    return String(decoding: bytes[start..<index], as: UTF8.self)
                default: index += 1
                }
            }
            throw FormatError(offset: start)
        }

        private mutating func parseBareToken() -> String {
            let start = index
            while index < bytes.count, !",]}".utf8.contains(bytes[index]) { index += 1 }
            return String(decoding: bytes[start..<index], as: UTF8.self)
        }

        private func peek() throws -> UInt8 {
            guard index < bytes.count else { throw FormatError(offset: index) }
            return bytes[index]
        }

        private mutating func expect(_ character: Unicode.Scalar) throws {
            guard try peek() == UInt8(ascii: character) else { throw FormatError(offset: index) }
            index += 1
        }
    }
}
