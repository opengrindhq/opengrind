import Foundation
import OpenGrindCore

/// The spec.json every harness reads. Expected values are deliberately absent: the
/// candidate's process never sees them, and comparison happens here in Swift.
struct HarnessSpec: Encodable {
    var signature: Signature
    /// The function or class name to look up, spelled the way this language calls it.
    var entry: String
    /// Design problems: operation name in the tests → method name in this language.
    var methodNames: [String: String]
    /// The file holding the candidate's code, for mapping stack frames to lines.
    var sourceFile: String
    /// Positional arguments per test (design tests: `[ops, opArgs]`).
    var tests: [[JSONValue]]
    /// Captured output per test, in characters (bytes for Java and C++).
    var outputLimit: Int
    /// The project's relative paths, entry first, for naming the file of a stack frame.
    /// Nil, and so absent from spec.json, for a run of one file: then a spec is what it always was.
    var files: [String]?
    /// The Java worker stack in MB, for a Codebase phase that sets one. Nil, and absent, for the harness's own.
    var stackMb: Int?

    init(
        signature: Signature, language: CodeLanguage, sourceFile: String, tests: [TestCase], outputLimit: Int, files: [String]? = nil,
        stackMb: Int? = nil
    ) {
        self.signature = signature
        self.sourceFile = sourceFile
        self.outputLimit = outputLimit
        self.files = files
        self.stackMb = stackMb
        switch signature {
        case .function(let f):
            entry = Naming.member(f.name, in: language)
            methodNames = [:]
        case .design(let d):
            entry = d.className
            methodNames = Dictionary(d.methods.map { ($0.name, Naming.member($0.name, in: language)) }, uniquingKeysWith: { a, _ in a })
        }
        self.tests = tests.map { Self.normalizedArguments($0.args, for: signature) }
    }

    /// Design tests may name operations in snake_case (as the signature does) or camelCase
    /// (as judges usually do). Harnesses receive the signature's spelling only.
    static func normalizedArguments(_ args: [JSONValue], for signature: Signature) -> [JSONValue] {
        guard case .design(let d) = signature, args.count == 2, case .array(let ops) = args[0] else { return args }
        let names = Set(d.methods.map(\.name))
        let byCamelCase = Dictionary(d.methods.map { (Naming.camelCase($0.name), $0.name) }, uniquingKeysWith: { a, _ in a })
        let normalized = ops.enumerated().map { index, op -> JSONValue in
            guard index > 0, case .string(let name) = op, !names.contains(name), let canonical = byCamelCase[name] else { return op }
            return .string(canonical)
        }
        return [.array(normalized), args[1]]
    }
}

/// One line of results.jsonl.
struct HarnessRecord: Decodable {
    enum Event: String, Decodable { case start, `case`, fatal, done }

    var event: Event
    var index: Int?
    /// Case records: true if the call returned, false if it raised.
    var ok: Bool?
    var actual: JSONValue?
    var ms: Double?
    var stdout: String?
    var truncated: Bool?
    var error: String?
    /// "exception", "memory" or "internal" for failed cases; "compile", "load" or
    /// "internal" for fatal records.
    var kind: String?
    var message: String?
}

/// Reads results.jsonl as the harness appends to it, one complete line at a time.
final class ResultsLog {
    private let handle: FileHandle
    private var pending = Data()

    init(path: String) throws {
        FileManager.default.createFile(atPath: path, contents: nil)
        handle = try FileHandle(forReadingFrom: URL(fileURLWithPath: path))
    }

    deinit { try? handle.close() }

    /// Records completed since the last call. A partial last line waits for the next call.
    func poll() -> [HarnessRecord] {
        guard let data = try? handle.readToEnd(), !data.isEmpty else { return [] }
        pending.append(data)
        var records: [HarnessRecord] = []
        let decoder = JSONDecoder()
        while let newline = pending.firstIndex(of: UInt8(ascii: "\n")) {
            let line = pending[pending.startIndex..<newline]
            pending.removeSubrange(pending.startIndex...newline)
            if let record = Self.record(from: Data(line), decoder: decoder) { records.append(record) }
        }
        return records
    }

    /// A line that doesn't decode must not vanish: a missing `case` record became "no result",
    /// which made a plain wrong answer read as "The runner failed".
    static func record(from line: Data, decoder: JSONDecoder) -> HarnessRecord? {
        if let record = try? JSONValue.decode(HarnessRecord.self, from: line, using: decoder) { return record }
        // The candidate's text can reach the file as something JSONDecoder rejects: C++ copies
        // bytes as they are (a stray byte, or output cut mid-character at the capture limit),
        // and JavaScript and Java can hold unpaired UTF-16 surrogates. Both become U+FFFD, which
        // is what Java's byte-based capture already shows.
        let repaired = Data(replacingLoneSurrogateEscapes(in: String(decoding: line, as: UTF8.self)).utf8)
        let failure: Error
        do {
            return try JSONValue.decode(HarnessRecord.self, from: repaired, using: decoder)
        } catch {
            failure = error
        }
        // Still unreadable: the returned value is beyond what JSONDecoder takes (arrays nested more
        // than 512 deep, numbers past Double's range). That test fails with the reason; the others
        // keep their results.
        guard let index = caseIndex(in: repaired, decoder: decoder) else { return nil }
        var record = HarnessRecord(event: .case)
        record.index = index
        record.ok = false
        record.kind = "exception"
        record.error = "The runner couldn't read the returned value (\(reason(failure)))"
        return record
    }

    /// Every harness writes `event` and `index` first, so the index survives a body the
    /// parser gives up on (nesting is checked before any key is decoded).
    private static func caseIndex(in line: Data, decoder: JSONDecoder) -> Int? {
        struct Header: Decodable { var event: HarnessRecord.Event; var index: Int? }
        if let header = try? decoder.decode(Header.self, from: line) {
            return header.event == .case ? header.index : nil
        }
        let text = String(decoding: line.prefix(64), as: UTF8.self)
        guard let match = text.firstMatch(of: /^\{"event":"case","index":(\d+)[,}]/) else { return nil }
        return Int(match.1)
    }

    private static func reason(_ error: Error) -> String {
        guard case DecodingError.dataCorrupted(let context) = error else { return "\(error)" }
        let underlying = (context.underlyingError as NSError?)?.userInfo[NSDebugDescriptionErrorKey] as? String
        return (underlying ?? context.debugDescription).trimmingCharacters(in: CharacterSet(charactersIn: ". "))
    }

    /// JSON text with every `\uD800`–`\uDFFF` escape that isn't half of a pair replaced by
    /// `�`. A JSON string can't hold a raw surrogate (it isn't UTF-8), so escapes are the
    /// only form one can take.
    static func replacingLoneSurrogateEscapes(in text: String) -> String {
        let bytes = Array(text.utf8)
        guard bytes.contains(UInt8(ascii: "\\")) else { return text }
        func unit(at i: Int) -> UInt16? {
            guard i + 5 < bytes.count, bytes[i] == UInt8(ascii: "\\"), bytes[i + 1] == UInt8(ascii: "u") else { return nil }
            return UInt16(String(decoding: bytes[(i + 2)..<(i + 6)], as: UTF8.self), radix: 16)
        }
        var out: [UInt8] = []
        out.reserveCapacity(bytes.count)
        var i = 0
        while i < bytes.count {
            guard bytes[i] == UInt8(ascii: "\\"), i + 1 < bytes.count else {
                out.append(bytes[i])
                i += 1
                continue
            }
            guard let code = unit(at: i) else {
                // Any other escape, `\\` included: copy both bytes so the next one isn't misread.
                out += bytes[i...(i + 1)]
                i += 2
                continue
            }
            switch code {
            case 0xD800...0xDBFF:
                if let low = unit(at: i + 6), (0xDC00...0xDFFF).contains(low) {
                    out += bytes[i..<(i + 12)]
                    i += 12
                    continue
                }
                out += Array(#"�"#.utf8)
            case 0xDC00...0xDFFF:
                out += Array(#"�"#.utf8)
            default:
                out += bytes[i..<(i + 6)]
            }
            i += 6
        }
        return String(decoding: out, as: UTF8.self)
    }
}
