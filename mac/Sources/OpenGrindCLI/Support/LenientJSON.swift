import Foundation
import OpenGrindCore

/// Second-chance decoding for JSON written by a small model without constrained decoding.
///
/// Two failures seen with Qwen3-4B playing the candidate: required properties left out
/// (`{"say": "…"}` with no `runTests`, which `SimulatedCandidateReply` requires), and code
/// strings with raw newlines and tabs, which JSON forbids. This escapes control characters
/// inside strings, takes the outermost object, and decodes again with missing properties
/// defaulted (`LenientMove`). It doesn't guess at anything else.
enum LenientJSON {
    /// A candidate move with every property optional.
    struct LenientMove: Decodable {
        var say: String?
        var code: String?
        var runTests: Bool?
        var interruptAfterSeconds: Double?

        var reply: SimulatedCandidateReply {
            SimulatedCandidateReply(
                say: say ?? "", code: code, runTests: runTests ?? false, interruptAfterSeconds: interruptAfterSeconds.map { max(0, $0) })
        }
    }

    static func candidateMove(from text: String) -> SimulatedCandidateReply? {
        decode(LenientMove.self, from: text)?.reply
    }

    static func decode<T: Decodable>(_ type: T.Type, from text: String) -> T? {
        guard let start = text.firstIndex(of: "{"), let end = text.lastIndex(of: "}"), start < end else { return nil }
        let repaired = escapingControlCharactersInStrings(String(text[start...end]))
        return try? JSONDecoder().decode(T.self, from: Data(repaired.utf8))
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
