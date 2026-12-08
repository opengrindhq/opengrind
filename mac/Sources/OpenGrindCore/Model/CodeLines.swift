import Foundation

/// The lines a teacher points at in a walkthrough's code step: a `[CODE path:12-18]` tag in the reply. It travels with the
/// sentence it sits in, as a board tag does (`BoardDrawing.code`), and the room shows the file and marks the lines as the voice
/// reaches it. A single file has no path (`[CODE 12-18]`); one line is `[CODE path:12]`; a path alone shows the file.
public struct CodeLines: Sendable, Hashable {
    /// The tag as the reply held it, brackets included.
    public var text: String
    /// The file, as the teacher wrote it; nil for the one file of a function or a query.
    public var path: String?
    /// The first and last line, from 1; nil when the tag names a file only.
    public var first: Int?
    public var last: Int?

    /// The word that opens the tag, in any case.
    public static let tagWord = "CODE"

    public init(text: String, path: String?, first: Int?, last: Int?) {
        self.text = text; self.path = path; self.first = first; self.last = last
    }

    /// Whether a bracket group's contents are a code tag: "CODE", in any case, then a space, a colon or nothing.
    public static func isTag(_ inner: String) -> Bool {
        let trimmed = inner.drop { $0 == " " || $0 == "\t" }
        guard trimmed.count >= tagWord.count, trimmed.prefix(tagWord.count).uppercased() == tagWord else { return false }
        guard let next = trimmed.dropFirst(tagWord.count).first else { return true }
        return next == " " || next == ":" || next == "\t" || next == "\n"
    }

    /// Reads a tag's contents ("CODE Board.java:12-18", "code: 4", "CODE lines 4 to 9", "CODE Board.java"). Nil when it isn't a
    /// code tag or names neither a file nor a line.
    public init?(tag inner: String) {
        guard Self.isTag(inner) else { return nil }
        let body = String(inner.drop { $0 == " " || $0 == "\t" }.dropFirst(Self.tagWord.count))
        let rest = body.trimmingCharacters(in: CharacterSet(charactersIn: ": \t\n"))
        var path = rest
        var lines: (Int, Int)?
        if let match = Self.linesPattern.firstMatch(in: rest, range: NSRange(rest.startIndex..., in: rest)),
           let head = Range(match.range(at: 1), in: rest), let at = Range(match.range(at: 2), in: rest), let one = Int(rest[at]) {
            let other = Range(match.range(at: 3), in: rest).flatMap { Int(rest[$0]) } ?? one
            path = String(rest[head])
            lines = (min(one, other), max(one, other))
        }
        guard (lines?.0 ?? 1) >= 1, !path.isEmpty || lines != nil else { return nil }
        self.init(text: "[" + inner + "]", path: path.isEmpty ? nil : path, first: lines?.0, last: lines?.1)
    }

    /// Lines at the end of a tag: "12-18", "12 – 18", "lines 12 to 18", "12", after the path and a colon, a comma or a space. A
    /// number glued to a name ("v2", "1.5") is the name's.
    private static let linesPattern = try! NSRegularExpression(
        pattern: #"^(.*?)[\s:,]*(?:lines?\s*)?(?<![\w.])([0-9]{1,5})(?:\s*(?:-|–|—|to)\s*([0-9]{1,5}))?$"#,
        options: [.caseInsensitive])

    /// The file of `paths` the tag names: the same path, else the same in another case, else the one file with that name. Nil
    /// for a name no file has, or that several have.
    public func file(among paths: [String]) -> String? {
        guard let path else { return nil }
        if paths.contains(path) { return path }
        let lower = path.lowercased()
        if let same = paths.first(where: { $0.lowercased() == lower }) { return same }
        let name = Self.fileName(lower)
        let named = paths.filter { Self.fileName($0.lowercased()) == name }
        return named.count == 1 ? named[0] : nil
    }

    private static func fileName(_ path: String) -> String {
        path.split(separator: "/").last.map(String.init) ?? path
    }
}
