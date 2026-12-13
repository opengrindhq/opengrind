import Foundation

/// Something the interviewer puts on the whiteboard: a `[BOARD …]` tag of cues in the talker's reply, as the cue reader kept
/// it. It travels with the sentence it sits in and the room hands it to the board page's engine. A teacher's `[CODE …]` tag
/// travels the same way, so it lands on its word too; the room points at the lines in the editor and the board never sees it.
public enum BoardDrawing: Sendable, Hashable {
    case cues(CueTag)
    /// Lines of the code on screen the teacher points at.
    case code(CodeLines)

    /// The word that opens the tag, in any case.
    public static let tagWord = "BOARD"

    /// Whether a bracket group's contents are a board tag: "BOARD", in any case, then a space, a
    /// colon or nothing.
    public static func isTag(_ inner: String) -> Bool {
        let trimmed = inner.drop { $0 == " " || $0 == "\t" }
        guard trimmed.count >= tagWord.count, trimmed.prefix(tagWord.count).uppercased() == tagWord else { return false }
        guard let next = trimmed.dropFirst(tagWord.count).first else { return true }
        return next == " " || next == ":" || next == "\t" || next == "\n"
    }

    /// The tag as the reply held it, for the talker's history and the session log.
    public var tag: String {
        switch self {
        case .cues(let tag): tag.text
        case .code(let lines): lines.text
        }
    }

    /// The cues the tag holds.
    public var cues: [Cue] {
        switch self {
        case .cues(let tag): tag.cues
        case .code: []
        }
    }

    /// The quoted stretches of a cue, with their quotes removed and their \x escapes filled: what it may put on the board in words.
    static func quotedWords(_ cue: String) -> [String] {
        var out: [String] = [], current = "", quoted = false
        for ch in cue {
            if ch == "\"" {
                if quoted { out.append(filledEscapes(current)); current = "" }
                quoted.toggle()
            } else if quoted {
                current.append(ch)
            }
        }
        return out
    }

    /// `\x` and two hex digits stand for one character (formats/cues.json reading.escapes).
    static func filledEscapes(_ text: String) -> String {
        guard text.contains("\\x") else { return text }
        var out = "", rest = Substring(text)
        while let at = rest.range(of: "\\x") {
            out += rest[..<at.lowerBound]
            let hex = rest[at.upperBound...].prefix(2)
            if hex.count == 2, let code = UInt32(hex, radix: 16), let scalar = Unicode.Scalar(code) {
                out.unicodeScalars.append(scalar)
                rest = rest[rest.index(at.upperBound, offsetBy: 2)...]
            } else {
                out += rest[at]
                rest = rest[at.upperBound...]
            }
        }
        return out + rest
    }
}

// MARK: - Policy

/// When the interviewer may put something on the board. The cue reader takes its verbs from it (`CueRights`):
/// an off policy gives none. Learn's teacher has a teaching policy.
public enum BoardDrawingPolicy: String, Codable, Sendable, Hashable, CaseIterable {
    /// Never: a demanding interviewer says the values instead.
    case off
    /// Inputs and test cases, whenever a picture helps (supportive).
    case inputsWhenHelpful
    /// Inputs and test cases, only when the candidate asks for a drawing or while testing (standard).
    case inputsWhenAsked
    /// Anything a teacher would draw, techniques included.
    case teaching
    /// Learn on a system design question.
    case designTeaching
    /// Learn on a SQL question.
    case sqlTeaching
    /// A SQL interview's input tables, whenever a picture helps (supportive).
    case sqlInputsWhenHelpful
    /// A SQL interview's input tables, only when asked or while testing (standard).
    case sqlInputsWhenAsked

    /// The policy an interview's strictness gives.
    public init(strictness: Strictness) {
        switch strictness {
        case .supportive: self = .inputsWhenHelpful
        case .standard: self = .inputsWhenAsked
        case .demanding: self = .off
        }
    }

    /// What an interview's strictness gives on a SQL question: the same, with the input tables a question is made of.
    public init(sqlStrictness strictness: Strictness) {
        switch strictness {
        case .supportive: self = .sqlInputsWhenHelpful
        case .standard: self = .sqlInputsWhenAsked
        case .demanding: self = .off
        }
    }

    /// A teacher, who draws freely and is told when a drawing doesn't reach the board.
    public var isTeaching: Bool { self == .teaching || self == .designTeaching || self == .sqlTeaching }

    /// Whether the candidate's words ask for something to be drawn or shown on the board. A verb aimed at the interviewer asks;
    /// a board word (board, diagram, picture) asks only beside a request ("can you", "please", "would help"). A question's own
    /// "sketch" and "the board says ..." asked nothing: taken as asks, they had 19 replies of a lesson draw, later steps' figures
    /// among them (13 Dec).
    public static func asksForADrawing(_ text: String) -> Bool {
        let lower = " " + text.lowercased().filter { $0.isLetter || $0 == " " || $0 == "'" } + " "
        let verbs = [" draw", " you sketch", " to sketch", " please sketch", " sketch it", " sketch that", " sketch this",
                     " sketch out", " visuali", " show me", " write it down", " write that down", " write them down",
                     " write it out", " write that out"]
        let nouns = [" whiteboard", " board ", " boards ", " diagram", " picture"]
        let requests = [" can you ", " could you ", " would you ", " will you ", " please ", " would help", " i'd like to see",
                        " let me see", " can i see", " could i see", " can we see"]
        return verbs.contains { lower.contains($0) }
            || nouns.contains { lower.contains($0) } && requests.contains { lower.contains($0) }
    }
}

/// A drawing the interviewer made, once its sentence started playing (or was shown).
public struct InterviewerDrawing: Sendable, Hashable, Identifiable {
    /// 1, 2, 3… in the order they were shown; the room applies each once.
    public var id: Int
    /// Interview seconds when it was shown.
    public var at: TimeInterval
    public var drawing: BoardDrawing

    public init(id: Int, at: TimeInterval, drawing: BoardDrawing) {
        self.id = id; self.at = at; self.drawing = drawing
    }
}
