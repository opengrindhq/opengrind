import Foundation
import OpenGrindCore

/// The reference design a Design or Build interview's report shows beside your board, found in the question's published page: the
/// board's main figure (`board.figures[]`, id `diagram` for a system or ML design, `classes` for Build) names its caption (its
/// title when it has none), and the chapter draws a figure captioned "Figure N. <caption>". That figure's drawing is the reference. When the page has no such figure,
/// or no caption matches the title exactly, there is no reference: never a guess.
///
///     ReferenceFigure.svg(page: data, format: .systemDesign)  // "<svg class=\"sd\" …>…</svg>" or nil
enum ReferenceFigure {
    /// The board figure that is the whole design, by the session's format; nil for a format with no design.
    static func boardFigureID(for format: SessionFormat) -> String? {
        switch format {
        case .systemDesign: "diagram"
        case .build: "classes"
        default: nil
        }
    }

    /// The reference drawing for a session in `format`, from its question's page; nil when there is none.
    static func svg(page: Data, format: SessionFormat) -> String? {
        guard let id = boardFigureID(for: format), let object = try? JSONSerialization.jsonObject(with: page) as? [String: Any],
              let title = boardFigureTitle(id: id, page: object),
              let figure = figure(titled: title, in: chapterHTML(page: object)) else { return nil }
        return svg(inFigure: figure)
    }

    /// What the chapter captions board figure `id` with, as the chapter writer does: its caption, else its title; nil when the
    /// page's board has no such figure or it has neither.
    static func boardFigureTitle(id: String, page: [String: Any]) -> String? {
        let figures = (page["board"] as? [String: Any])?["figures"] as? [[String: Any]] ?? []
        guard let figure = figures.first(where: { $0["id"] as? String == id }) else { return nil }
        for key in ["caption", "title"] {
            let text = (figure[key] as? String)?.trimmingCharacters(in: .whitespacesAndNewlines) ?? ""
            if !text.isEmpty { return text }
        }
        return nil
    }

    /// The chapter's HTML in reading order: a design chapter's `steps`, or every part of each of a Build chapter's formats.
    static func chapterHTML(page: [String: Any]) -> [String] {
        guard let chapter = page["chapter"] as? [String: Any] else { return [] }
        if let steps = chapter["steps"] as? [[String: Any]] { return steps.compactMap { $0["html"] as? String } }
        return chapter.keys.sorted().flatMap { key in
            ((chapter[key] as? [String: Any])?["parts"] as? [[String: Any]] ?? []).compactMap { $0["html"] as? String }
        }
    }

    /// The first `<figure>…</figure>` whose caption, past its "Figure N." label, reads `title` exactly; nil when none does.
    static func figure(titled title: String, in html: [String]) -> String? {
        for text in html {
            var from = text.startIndex
            while let open = text.range(of: "<figcaption", range: from..<text.endIndex),
                  let close = text.range(of: "</figcaption>", range: open.upperBound..<text.endIndex) {
                from = close.upperBound
                guard let tagEnd = text.range(of: ">", range: open.upperBound..<close.lowerBound),
                      caption(String(text[tagEnd.upperBound..<close.lowerBound])) == title,
                      let start = figureStart(in: text, before: open.lowerBound),
                      let end = text.range(of: "</figure>", range: close.upperBound..<text.endIndex) else { continue }
                return String(text[start..<end.upperBound])
            }
        }
        return nil
    }

    /// The drawing in a figure: from its first `<svg` to its last `</svg>`.
    static func svg(inFigure figure: String) -> String? {
        guard let start = figure.range(of: "<svg"), let end = figure.range(of: "</svg>", options: .backwards),
              start.lowerBound < end.lowerBound else { return nil }
        return String(figure[start.lowerBound..<end.upperBound])
    }

    /// A caption's words: its tags dropped, its entities read, the "Figure N." label and the spaces around it gone.
    static func caption(_ html: String) -> String {
        var text = html.replacingOccurrences(of: "<[^>]*>", with: "", options: .regularExpression)
        text = unescape(text).trimmingCharacters(in: .whitespacesAndNewlines)
        if let label = text.range(of: #"^Figure\s+\d+\.\s*"#, options: .regularExpression) { text.removeSubrange(label) }
        return text.trimmingCharacters(in: .whitespacesAndNewlines)
    }

    /// The HTML entities a published caption uses: the five named ones and numeric ones.
    static func unescape(_ text: String) -> String {
        guard text.contains("&") else { return text }
        var out = ""
        var rest = text[...]
        while let amp = rest.firstIndex(of: "&") {
            out += rest[..<amp]
            guard let semi = rest[amp...].firstIndex(of: ";"), rest.distance(from: amp, to: semi) <= 10 else {
                out += "&"
                rest = rest[rest.index(after: amp)...]
                continue
            }
            let name = String(rest[rest.index(after: amp)..<semi])
            if let char = entity(name) {
                out.append(char)
            } else {
                out += rest[amp...semi]
            }
            rest = rest[rest.index(after: semi)...]
        }
        return out + rest
    }

    private static func entity(_ name: String) -> Character? {
        switch name {
        case "amp": return "&"
        case "lt": return "<"
        case "gt": return ">"
        case "quot": return "\""
        case "apos": return "'"
        default:
            let number: UInt32?
            if name.hasPrefix("#x") || name.hasPrefix("#X") { number = UInt32(name.dropFirst(2), radix: 16) }
            else if name.hasPrefix("#") { number = UInt32(name.dropFirst()) }
            else { number = nil }
            return number.flatMap(Unicode.Scalar.init).map(Character.init)
        }
    }

    /// Where the figure holding a caption opens: the last `<figure` (a tag of its own, not `<figcaption`) before it.
    private static func figureStart(in text: String, before index: String.Index) -> String.Index? {
        var search = text.startIndex..<index
        while let found = text.range(of: "<figure", options: .backwards, range: search) {
            let next = found.upperBound < text.endIndex ? text[found.upperBound] : " "
            if next == ">" || next == " " || next == "\n" || next == "\t" { return found.lowerBound }
            search = text.startIndex..<found.lowerBound
        }
        return nil
    }
}
