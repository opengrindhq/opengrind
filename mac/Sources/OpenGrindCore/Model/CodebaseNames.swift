import Foundation

/// The names a Codebase question's texts use, in each language (dated note of 27 Nov 2026).
///
/// A question's texts are written once, with a marker wherever they name a file or a method: `{{file:key}}` (the file's name),
/// `{{path:key}}` (its path in the project), `{{id:snake_name}}` (a method, a parameter or a helper) and `{{sig:method}}` (the
/// method with its parameters, as `zone_at(x, y)`). The room fills them in for the language it runs in, so the person, the
/// assistant, the interviewer and the review all read names that exist in that project. A file with no name in a language, and
/// a method that isn't in the question, stay as written, which the catalog check and the tests catch.
///
/// `jobs/verify/codebase_names.py` is this file's twin for authors; the two must fill a text the same way.
public struct CodebaseNames: Codable, Sendable, Hashable {
    /// A file as each language names it: one name for Java (which keeps every file in one flat folder), or a path per language.
    public struct File: Codable, Sendable, Hashable {
        public var paths: [String: String]

        public init(paths: [String: String]) { self.paths = paths }
        public init(from decoder: any Decoder) throws {
            let c = try decoder.singleValueContainer()
            if let java = try? c.decode(String.self) { paths = ["java": java] } else { paths = try c.decode([String: String].self) }
        }
        public func encode(to encoder: any Encoder) throws {
            var c = encoder.singleValueContainer()
            try c.encode(paths)
        }
    }

    /// Where the Python, C++ and JavaScript projects keep their files: `<folder>/<key>.py`, `.hpp`, `.js`.
    public var folder: String?
    public var files: [String: File]
    /// Names that aren't the plain camelCase of the snake_case word: key -> language word -> name.
    public var ids: [String: [String: String]]
    /// Each method of the question's class -> the names of its parameters, in order.
    public var calls: [String: [String]]

    public init(folder: String? = nil, files: [String: File] = [:], ids: [String: [String: String]] = [:], calls: [String: [String]] = [:]) {
        self.folder = folder; self.files = files; self.ids = ids; self.calls = calls
    }

    private enum Keys: String, CodingKey { case folder, files, ids, calls }
    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: Keys.self)
        folder = try c.decodeIfPresent(String.self, forKey: .folder)
        files = try c.decodeIfPresent([String: File].self, forKey: .files) ?? [:]
        ids = try c.decodeIfPresent([String: [String: String]].self, forKey: .ids) ?? [:]
        calls = try c.decodeIfPresent([String: [String]].self, forKey: .calls) ?? [:]
    }

    private static let fileExtension: [CodeLanguage: String] = [.python: "py", .cpp: "hpp", .javascript: "js"]

    /// `snake_case` as the others write it: `zone_at` is `zoneAt`.
    static func camelCase(_ name: String) -> String {
        let parts = name.split(separator: "_", omittingEmptySubsequences: true)
        guard let first = parts.first else { return name }
        return String(first) + parts.dropFirst().map { $0.prefix(1).uppercased() + $0.dropFirst() }.joined()
    }

    /// A method, parameter or helper in `language`: Python as written, the others in camelCase, unless `ids` says otherwise.
    public func identifier(_ key: String, in language: CodeLanguage) -> String {
        ids[key]?[language.rawValue] ?? (language == .python ? key : Self.camelCase(key))
    }

    /// The path of file `key` in `language`: its own entry, else `<folder>/<key>.<extension>`; nil for a Java file without one.
    public func path(_ key: String, in language: CodeLanguage) -> String? {
        if let own = files[key]?.paths[language.rawValue] { return own }
        guard let ext = Self.fileExtension[language] else { return nil }
        return (folder.map { $0 + "/" } ?? "") + key + "." + ext
    }

    private static let marker = try! NSRegularExpression(pattern: #"\{\{(file|path|id|sig):([A-Za-z0-9_./-]+)\}\}"#)

    /// `text` with every marker filled in for `language`.
    public func fill(_ text: String, in language: CodeLanguage) -> String {
        guard text.contains("{{") else { return text }
        let source = text as NSString
        var out = ""
        var at = 0
        for match in Self.marker.matches(in: text, range: NSRange(location: 0, length: source.length)) {
            out += source.substring(with: NSRange(location: at, length: match.range.location - at))
            at = match.range.location + match.range.length
            let kind = source.substring(with: match.range(at: 1)), key = source.substring(with: match.range(at: 2))
            out += filled(kind: kind, key: key, in: language) ?? source.substring(with: match.range)
        }
        return out + source.substring(from: at)
    }

    private func filled(kind: String, key: String, in language: CodeLanguage) -> String? {
        switch kind {
        case "file": path(key, in: language).map { ($0 as NSString).lastPathComponent }
        case "path": path(key, in: language)
        case "id": identifier(key, in: language)
        default: calls[key].map { "\(identifier(key, in: language))(\($0.map { identifier($0, in: language) }.joined(separator: ", ")))" }
        }
    }

    /// Whether `text` still holds a marker: one the question's names don't cover.
    public static func hasMarker(_ text: String) -> Bool {
        marker.firstMatch(in: text, range: NSRange(text.startIndex..., in: text)) != nil
    }
}

extension JSONValue {
    /// The same value with every string filled in for `language`.
    func filled(by names: CodebaseNames, in language: CodeLanguage) -> JSONValue {
        switch self {
        case .string(let s): .string(names.fill(s, in: language))
        case .array(let a): .array(a.map { $0.filled(by: names, in: language) })
        case .object(let o): .object(o.mapValues { $0.filled(by: names, in: language) })
        default: self
        }
    }
}

extension CodebaseQuestion {
    /// The question with every name filled in for `language`: what the room, the assistant and the interviewer read. A question
    /// without names, or one already filled, comes back as it is.
    public func rendered(in language: CodeLanguage) -> CodebaseQuestion {
        guard let names else { return self }
        var out = self
        out.statement = names.fill(statement, in: language)
        out.phases = phases.map { phase in
            var p = phase
            p.title = names.fill(phase.title, in: language)
            p.brief = names.fill(phase.brief, in: language)
            return p
        }
        out.explain = explain.map { q in
            CodebaseExplainQuestion(id: q.id, phase: q.phase, question: names.fill(q.question, in: language))
        }
        out.dossier.statement = names.fill(dossier.statement, in: language)
        out.dossier.examples = dossier.examples.map { e in
            var e = e
            e.explanation = e.explanation.map { names.fill($0, in: language) }
            return e
        }
        out.dossier.tests = dossier.tests.map { t in
            var t = t
            t.note = t.note.map { names.fill($0, in: language) }
            return t
        }
        return out
    }
}

extension CodebaseHeldBack {
    /// The held-back part with every name filled in for `language`. It carries the question's names, as the build copies them
    /// here, so a reader of the chapter alone needs no question; `names` stands in for a file built without them.
    public func rendered(in language: CodeLanguage, names fallback: CodebaseNames? = nil) -> CodebaseHeldBack {
        guard let names = names ?? fallback else { return self }
        var out = self
        out.bugs = bugs.map { bug in
            var b = bug
            b.reported = bug.reported.map { names.fill($0, in: language) }
            b.what = names.fill(bug.what, in: language)
            return b
        }
        out.explain = explain.map { k in
            var k = k
            k.key = names.fill(k.key, in: language)
            return k
        }
        out.wrong = wrong?.map { w in
            var w = w
            w.idea = names.fill(w.idea, in: language)
            return w
        }
        out.chapter = chapter.map { chapter in
            BuildChapter(formats: chapter.formats.mapValues { format in
                BuildChapter.Format(parts: format.parts.map { part in
                    BuildChapter.Part(part: part.part, title: names.fill(part.title, in: language), html: names.fill(part.html, in: language))
                })
            })
        }
        out.dossier = dossier.map { $0.filled(by: names, in: language) }
        return out
    }
}
