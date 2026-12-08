import Foundation
import OpenGrindCore
import OpenGrindSession

/// A message the editor page posts to `window.webkit.messageHandlers.opengrind`
/// (docs/mac/modules/editor.md § Messages to Swift). Parsing is separate from the web view so the
/// contract is unit-tested.
enum EditorMessage: Equatable {
    case ready
    /// The candidate edited; debounced by the page (300 ms, at least every 2 s while typing). `path` is the file, in a project.
    case change(code: String, version: Int, path: String? = nil)
    /// The candidate's first edit, then at most once per 5 s.
    case activity
    /// 1-based line and column, and the selection's first and last line while it spans text.
    case cursor(line: Int, column: Int, path: String? = nil, lines: EditorLines? = nil)
    /// Cmd+Enter in the editor, with the exact text to run.
    case run(code: String, version: Int, path: String? = nil)
    /// The candidate pasted `text`; the document now reads `code`. Sent in place of the `change` the paste would have made.
    case paste(text: String, code: String, version: Int, path: String? = nil)
    /// A file read as formatted text showed its source on the page's own account (⌘F pressed in the reading text).
    case sourceShown(path: String)
    /// Go to definition chose a declaration: where it is, its name's length, and where the jump left from.
    case definition(to: CodePlace, length: Int, from: CodePlace)
    /// Find usages: the name, and every use the page found.
    case usages(name: String, found: [ProjectSearch.Usage])
    /// Back (⌃-) or Forward (⌃⇧-) pressed in the editor.
    case history(back: Bool)
    /// Revert was pressed in a file's diff: the app asks first, then puts the file back as it started.
    case revertRequested(path: String)
    /// A file's diff closed, on the page's own account or the app's.
    case diffClosed(path: String)
    /// An uncaught page error. Diagnostic only.
    case error(message: String, source: String?, line: Int?)

    /// Nil for anything that isn't a well-formed message (a newer page's message type, a
    /// missing field): the bridge logs and ignores it rather than guessing.
    init?(body: Any) {
        guard let object = body as? [String: Any], let type = object["type"] as? String else { return nil }
        func int(_ key: String) -> Int? { (object[key] as? NSNumber)?.intValue }
        let path = object["path"] as? String
        switch type {
        case "ready":
            self = .ready
        case "change":
            guard let code = object["code"] as? String, let version = int("version") else { return nil }
            self = .change(code: code, version: version, path: path)
        case "activity":
            self = .activity
        case "cursor":
            guard let line = int("line"), let column = int("column") else { return nil }
            let lines = int("firstLine").flatMap { first in int("lastLine").map { EditorLines(first: first, last: $0) } }
            self = .cursor(line: line, column: column, path: path, lines: lines)
        case "run":
            guard let code = object["code"] as? String, let version = int("version") else { return nil }
            self = .run(code: code, version: version, path: path)
        case "paste":
            guard let text = object["text"] as? String, let code = object["code"] as? String, let version = int("version") else { return nil }
            self = .paste(text: text, code: code, version: version, path: path)
        case "source":
            guard let path else { return nil }
            self = .sourceShown(path: path)
        case "definition":
            func place(_ value: Any?) -> CodePlace? {
                guard let object = value as? [String: Any], let path = object["path"] as? String,
                      let line = (object["line"] as? NSNumber)?.intValue, let column = (object["column"] as? NSNumber)?.intValue else { return nil }
                return CodePlace(path: path, line: line, column: column, name: object["name"] as? String)
            }
            guard let to = place(object), let length = int("length"), let from = place(object["from"]) else { return nil }
            self = .definition(to: to, length: length, from: from)
        case "usages":
            guard let name = object["name"] as? String, let hits = object["hits"] as? [[String: Any]] else { return nil }
            self = .usages(name: name, found: hits.compactMap { hit in
                guard let path = hit["path"] as? String, let line = (hit["line"] as? NSNumber)?.intValue,
                      let column = (hit["column"] as? NSNumber)?.intValue, let length = (hit["length"] as? NSNumber)?.intValue,
                      let text = hit["text"] as? String else { return nil }
                return ProjectSearch.Usage(path: path, line: line, column: column, length: length, text: text)
            })
        case "back", "forward":
            self = .history(back: type == "back")
        case "revert":
            guard let path else { return nil }
            self = .revertRequested(path: path)
        case "diffClosed":
            guard let path else { return nil }
            self = .diffClosed(path: path)
        case "error":
            self = .error(message: object["message"] as? String ?? "unknown error", source: object["source"] as? String, line: int("line"))
        default:
            return nil
        }
    }
}

/// Where the caret goes when the editor is given code (the page's `caret.js`).
enum EditorCaret: Equatable {
    /// A fresh starter: in the first empty function body, at its indentation; Python's `pass`, selected; SQL's end.
    case start
    /// Code of the person's own, met again: its end.
    case end
    /// Where they left it, 1-based.
    case at(line: Int, column: Int)

    /// As the page takes it: `"start"`, `"end"` or `{line, column}`.
    var pageValue: Any {
        switch self {
        case .start: "start"
        case .end: "end"
        case .at(let line, let column): ["line": line, "column": column]
        }
    }
}

/// The first and last line of the editor's selection, 1-based, while it spans text (the page's `selectedLines`).
struct EditorLines: Equatable {
    var first: Int
    var last: Int
}

/// Drops editor messages that were in flight when Swift replaced the document.
///
/// `setCode` returns the document's new version and never posts a `change`; a `change` (or a
/// `run`) already on its way carries a lower version and describes the old document. Applying
/// it would put the previous text back in the engine's mirror (docs/mac/modules/editor.md § Versions).
struct EditorVersionGate: Equatable {
    /// The version the last `setCode` returned; 0 for the page's starting document.
    private(set) var floor = 0

    mutating func documentReplaced(version: Int) {
        floor = max(floor, version)
    }

    func accepts(version: Int) -> Bool {
        version >= floor
    }
}

/// What the editor starts with, injected as `window.opengrindConfig` before the page's script runs,
/// so the first frame already has the right code, theme and font (no flash of an empty editor).
struct EditorConfiguration: Equatable {
    /// A project's files and the one to show. The page then shows that instead of `code`.
    struct Project: Equatable {
        var files: [String: String]
        var active: String
        /// Each file's text when the room started, for the page's change marks and diff; nil marks nothing.
        var starts: [String: String]? = nil

        /// Sorted, so the same project always gives the same page.
        var pageValue: [String: Any] {
            var value: [String: Any] = ["files": Self.pageFiles(files), "active": active]
            if let starts { value["starts"] = Self.pageFiles(starts) }
            return value
        }

        /// Files as the page takes them: `{path, code}`, by path.
        static func pageFiles(_ files: [String: String]) -> [[String: String]] {
            files.keys.sorted().map { ["path": $0, "code": files[$0] ?? ""] }
        }
    }

    var code: String
    var language: CodeLanguage
    var settings: EditorSettings
    var readOnly = false
    /// Whether the app is dark as the room opens, for a theme that matches the app.
    var appIsDark = false
    var project: Project? = nil
    /// The app's colour theme as the page opens; `EditorController` sends the new one when it changes.
    var colorTheme: ColorTheme = .current
    /// Where the caret starts in `code`; nil, the top.
    var caret: EditorCaret? = nil

    /// The JavaScript that defines `window.opengrindConfig`. JSON is valid JavaScript, and
    /// `JSONSerialization` escapes the code safely (quotes, backslashes, backticks, newlines).
    var userScriptSource: String {
        var object: [String: Any] = [
            "code": code,
            "language": language.rawValue,
            "theme": settings.theme.resolved(appIsDark: appIsDark).rawValue,
            "accent": colorTheme.editorAccent,
            "fontSize": settings.clampedFontSize,
            "vimMode": settings.vimMode,
            "autocomplete": settings.autocomplete,
            "indentSize": settings.clampedIndentSize,
            "readOnly": readOnly,
        ]
        if let project { object["project"] = project.pageValue }
        if let caret { object["caret"] = caret.pageValue }
        let data = (try? JSONSerialization.data(withJSONObject: object, options: [.sortedKeys])) ?? Data("{}".utf8)
        return "window.opengrindConfig = \(String(decoding: data, as: UTF8.self));"
    }
}

extension ColorTheme {
    /// What the editor page takes as the accent (`mac/editor/src/theme.js` `checkAccent`): for each appearance the colour of
    /// the caret and marks, of small text, and of the wash the page's see-through colours borrow from. The page works the rest out.
    var editorAccent: [String: [String: String]] {
        func tones(_ t: Tones) -> [String: String] {
            ["stroke": t.accentStroke.css, "text": t.accentText.css, "tint": t.accentTint.css]
        }
        return ["light": tones(light), "dark": tones(dark)]
    }
}
