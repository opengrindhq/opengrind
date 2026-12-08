import Foundation

/// Which Markdown files of a room's project the editor shows as formatted reading text rather than their source. Kept per room:
/// every Markdown file the project opens with starts as reading text (an app task's README is its API contract, read first), a
/// file made in the room starts as source, and a file's choice holds until the candidate switches it or a line in it is asked for.
public struct MarkdownPreviews: Equatable, Sendable {
    /// The files shown as reading text.
    public private(set) var shown: Set<String>

    /// The project as it opens: its Markdown files read as text.
    public init(paths: some Sequence<String>) {
        shown = Set(paths.filter(Self.isMarkdown))
    }

    public init() { shown = [] }

    /// A file the editor can show as reading text: `.md` or `.markdown`, in any case.
    public static func isMarkdown(_ path: String) -> Bool {
        let name = path.split(separator: "/").last.map(String.init) ?? path
        guard let dot = name.lastIndex(of: "."), dot != name.startIndex else { return false }
        let ext = name[name.index(after: dot)...].lowercased()
        return ext == "md" || ext == "markdown"
    }

    public func isShown(_ path: String) -> Bool { shown.contains(path) }

    /// The tab row's switch: reading text and source in turn. A file that isn't Markdown stays source. Returns whether it reads as
    /// text now.
    @discardableResult
    public mutating func toggle(_ path: String) -> Bool {
        guard Self.isMarkdown(path) else { return false }
        if shown.remove(path) == nil { shown.insert(path) }
        return shown.contains(path)
    }

    /// A line in the file is about to be shown or selected (an error, a Search view hit, a citation, Find), which only its source
    /// can do. Returns whether it was reading text.
    @discardableResult
    public mutating func showSource(_ path: String) -> Bool {
        shown.remove(path) != nil
    }

    /// The choice follows a renamed file while it is still Markdown.
    public mutating func renamed(from: String, to: String) {
        guard shown.remove(from) != nil, Self.isMarkdown(to) else { return }
        shown.insert(to)
    }

    public mutating func removed(_ path: String) {
        shown.remove(path)
    }
}
