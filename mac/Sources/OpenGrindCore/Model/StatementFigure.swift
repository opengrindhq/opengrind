import Foundation

/// A diagram shown with the statement: the input and what the question asks, drawn as SVG.
/// Never the technique, the data structure or the answer.
///
/// The SVG is themed by the app, not by the figure: it names classes (`bar`, `water`, …) and
/// uses `currentColor`, and the statement's renderer colours them for the current appearance.
/// `FigureSanitizer` decides what may be in it; the renderer draws only what the sanitiser
/// writes back out.
public struct StatementFigure: Codable, Sendable, Hashable, Identifiable {
    /// A short slug, unique within the dossier.
    public var id: String
    /// One `<svg>` element with a `viewBox`.
    public var svg: String
    /// One line under the figure, shown to the candidate.
    public var caption: String
    /// What the figure shows, for VoiceOver and for the interviewer's prompt.
    public var alt: String
    /// Drawn by the catalog's build in the board's own engine and look (a coding question's figures.yaml), so it is shown as built,
    /// letters as outlines it defines once, rather than through the sanitiser, which keeps hand-written SVG to the figure classes.
    /// Set only where a catalog question becomes a dossier: never read from a dossier's JSON.
    public var drawn = false
    /// A drawn figure that steps: a run's figure at every step of the run, or a figure's reveal groups (svg `data-stages`).
    public var steps: Int?
    /// A run's figure opens at the run's start ("start"); a figure in stages at its last stage, as drawn.
    public var opens: String?

    public init(id: String, svg: String, caption: String, alt: String, drawn: Bool = false, steps: Int? = nil, opens: String? = nil) {
        self.id = id
        self.svg = svg
        self.caption = caption
        self.alt = alt
        self.drawn = drawn
        self.steps = steps
        self.opens = opens
    }

    private enum CodingKeys: String, CodingKey { case id, svg, caption, alt }

    /// Lenient: a figure written by hand without a caption or alt text still loads (the
    /// invariants then say what is missing).
    public init(from decoder: Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        id = try c.decodeIfPresent(String.self, forKey: .id) ?? ""
        svg = try c.decode(String.self, forKey: .svg)
        caption = try c.decodeIfPresent(String.self, forKey: .caption) ?? ""
        alt = try c.decodeIfPresent(String.self, forKey: .alt) ?? ""
    }
}

extension ProblemDossier {
    /// The statement's figures; none for dossiers written before figures existed.
    public var statementFigures: [StatementFigure] { figures ?? [] }
}

/// The allowlist a figure's SVG must pass, and the clean copy of it that is drawn.
///
/// The SVG is parsed as XML and written back out element by element: only allowed elements
/// and attributes survive, with values of the expected shape, so even a figure that fails the
/// check can't put a script, an event handler, an external reference or a style rule on the
/// page. The dossier invariants turn the problems into issues; the renderer draws `clean`.
public enum FigureSanitizer {
    /// Bigger than any hand-drawn figure needs (the bundled ones are 2–5 KB).
    public static let maxBytes = 24_000
    public static let maxElements = 600

    public static let allowedElements: Set<String> = [
        "svg", "g", "rect", "circle", "ellipse", "line", "polyline", "polygon", "path", "text", "tspan",
        "title", "desc", "defs", "marker",
    ]

    /// Classes the renderer themes for both appearances. Anything else would draw in the
    /// SVG default (black), invisible on the dark panel.
    public static let themedClasses: Set<String> = [
        "bar", "ground", "water", "accent", "accent2", "line", "dot", "muted", "grid", "axis", "surface",
        "token", "target", "label", "label2", "label3", "mono", "small", "strong", "faint",
    ]

    public struct Result: Sendable, Hashable {
        /// The SVG written back out with only what is allowed; nil when it couldn't be read
        /// at all (not XML, not one `<svg>` root).
        public var clean: String?
        /// What was removed or is wrong, in words for an issue list. Empty means the figure
        /// passed as written.
        public var problems: [String]
        /// Every piece of text a person can see or hear: `<text>`, `<tspan>`, `<title>`,
        /// `<desc>` and `aria-label`.
        public var text: [String]
        /// Themed-class problems: legal, but the figure won't look right in one appearance.
        public var styleProblems: [String]

        public init(clean: String?, problems: [String], text: [String], styleProblems: [String]) {
            self.clean = clean
            self.problems = problems
            self.text = text
            self.styleProblems = styleProblems
        }
    }

    public static func sanitize(_ svg: String) -> Result {
        var problems: [String] = []
        let bytes = svg.utf8.count
        if bytes > maxBytes { problems.append("is \(bytes / 1000) KB; figures are capped at \(maxBytes / 1000) KB") }
        let lowered = svg.lowercased()
        if lowered.contains("<!doctype") || lowered.contains("<!entity") {
            return Result(clean: nil, problems: problems + ["declares a DOCTYPE or entities"], text: [], styleProblems: [])
        }
        let reader = Reader(maxElements: maxElements)
        let parser = XMLParser(data: Data(svg.utf8))
        parser.shouldResolveExternalEntities = false
        parser.shouldProcessNamespaces = false
        parser.shouldReportNamespacePrefixes = false
        parser.delegate = reader
        let parsed = parser.parse()
        guard parsed, reader.error == nil, let root = reader.root else {
            let why = reader.error ?? parser.parserError.map { "isn't well-formed XML (\($0.localizedDescription))" } ?? "is empty"
            return Result(clean: nil, problems: problems + [why], text: [], styleProblems: [])
        }
        guard root.name == "svg" else {
            return Result(clean: nil, problems: problems + ["the root element is <\(root.name)>, not <svg>"], text: [], styleProblems: [])
        }
        var state = Writer()
        let clean = state.write(root, isRoot: true)
        problems += state.problems
        if root.attributes.first(where: { $0.0 == "viewBox" }) == nil {
            problems.append("the <svg> has no viewBox, so it can't scale to the column")
        }
        return Result(clean: clean, problems: unique(problems), text: state.text, styleProblems: unique(state.styleProblems))
    }

    // MARK: - Reading

    final class Node {
        let name: String
        let attributes: [(String, String)]
        var children: [Child] = []
        init(name: String, attributes: [(String, String)]) {
            self.name = name
            self.attributes = attributes
        }
    }

    enum Child {
        case element(Node)
        case text(String)
    }

    private final class Reader: NSObject, XMLParserDelegate {
        var root: Node?
        var stack: [Node] = []
        var error: String?
        var count = 0
        let maxElements: Int

        init(maxElements: Int) { self.maxElements = maxElements }

        func parser(_ parser: XMLParser, didStartElement name: String, namespaceURI: String?, qualifiedName: String?,
                    attributes: [String: String]) {
            count += 1
            if count > maxElements {
                error = "has more than \(maxElements) elements"
                parser.abortParsing()
                return
            }
            // `attributeDict` loses order; sorting keeps the output stable between runs.
            let node = Node(name: name, attributes: attributes.sorted { $0.key < $1.key }.map { ($0.key, $0.value) })
            if let parent = stack.last {
                parent.children.append(.element(node))
            } else if root == nil {
                root = node
            }
            stack.append(node)
        }

        func parser(_ parser: XMLParser, didEndElement name: String, namespaceURI: String?, qualifiedName: String?) {
            stack.removeLast()
        }

        func parser(_ parser: XMLParser, foundCharacters string: String) {
            stack.last?.children.append(.text(string))
        }

        func parser(_ parser: XMLParser, foundCDATA block: Data) {
            stack.last?.children.append(.text(String(decoding: block, as: UTF8.self)))
        }

        func parser(_ parser: XMLParser, foundProcessingInstructionWithTarget target: String, data: String?) {
            error = "contains a processing instruction (<?\(target) …?>)"
            parser.abortParsing()
        }

        func parser(_ parser: XMLParser, foundInternalEntityDeclarationWithName name: String, value: String?) {
            error = "declares an entity"
            parser.abortParsing()
        }

        func parser(_ parser: XMLParser, foundExternalEntityDeclarationWithName name: String, publicID: String?, systemID: String?) {
            error = "declares an external entity"
            parser.abortParsing()
        }
    }

    // MARK: - Writing

    private struct Writer {
        var problems: [String] = []
        var styleProblems: [String] = []
        var text: [String] = []

        mutating func write(_ node: Node, isRoot: Bool = false) -> String {
            guard FigureSanitizer.allowedElements.contains(node.name), isRoot || node.name != "svg" else {
                problems.append(problem(forElement: node.name))
                return ""
            }
            var out = "<" + node.name
            if isRoot { out += " xmlns=\"http://www.w3.org/2000/svg\"" }
            for (name, value) in node.attributes {
                if name == "xmlns" { continue }
                if let why = FigureSanitizer.attributeProblem(name: name, value: value, element: node.name) {
                    problems.append(why)
                    continue
                }
                if name == "class" {
                    for token in value.split(separator: " ") where !FigureSanitizer.themedClasses.contains(String(token)) {
                        styleProblems.append("class \"\(token)\" isn't one the app themes")
                    }
                }
                if name == "aria-label" { text.append(value) }
                out += " \(name)=\"\(FigureSanitizer.escape(value, attribute: true))\""
            }
            out += ">"
            let holdsText = ["text", "tspan", "title", "desc"].contains(node.name)
            for child in node.children {
                switch child {
                case .element(let element):
                    out += write(element)
                case .text(let string):
                    if holdsText {
                        let trimmed = string.trimmingCharacters(in: .whitespacesAndNewlines)
                        if !trimmed.isEmpty { text.append(trimmed) }
                        out += FigureSanitizer.escape(string, attribute: false)
                    } else if !string.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty {
                        problems.append("has text outside <text> in <\(node.name)>; removed")
                    }
                }
            }
            return out + "</\(node.name)>"
        }

        private func problem(forElement name: String) -> String {
            switch name.lowercased() {
            case "script": "contains <script>; removed"
            case "foreignobject": "contains <foreignObject>; removed"
            case "style": "contains a <style> element; removed (use the themed classes)"
            case "image", "use", "a", "iframe", "object", "embed": "contains <\(name)>, which can load or link to something else; removed"
            case "svg": "nests an <svg>; removed"
            default: "contains <\(name)>, which isn't on the allowlist; removed"
            }
        }
    }

    // MARK: - Attributes

    /// Why an attribute isn't allowed, or nil when it may stay.
    static func attributeProblem(name: String, value: String, element: String) -> String? {
        let lowered = name.lowercased()
        if lowered.hasPrefix("on") { return "has an event handler (\(name)); removed" }
        if lowered == "style" { return "has a style attribute; removed (use the themed classes)" }
        if lowered.contains("href") { return "has a link (\(name)); removed" }
        let v = value.trimmingCharacters(in: .whitespaces)
        let ok: Bool
        switch name {
        case "id":
            ok = v.wholeMatch(of: #/[A-Za-z][A-Za-z0-9_-]{0,40}/#) != nil
        case "class":
            ok = v.wholeMatch(of: #/[a-z][a-z0-9-]*( [a-z][a-z0-9-]*)*/#) != nil
        case "x", "y", "x1", "y1", "x2", "y2", "cx", "cy", "r", "rx", "ry", "width", "height", "dx", "dy",
             "stroke-width", "opacity", "fill-opacity", "stroke-opacity", "font-size", "letter-spacing",
             "markerWidth", "markerHeight", "refX", "refY", "pathLength":
            ok = isNumberList(v, max: name == "x" || name == "y" || name == "dx" || name == "dy" ? 64 : 1)
        case "viewBox":
            ok = isNumberList(v, max: 4) && v.split(whereSeparator: { $0 == " " || $0 == "," }).count == 4
        case "points", "stroke-dasharray":
            ok = isNumberList(v, max: 2_000)
        case "d":
            ok = v.wholeMatch(of: #/[MmLlHhVvCcSsQqTtAaZz0-9.,eE+\- \n]*/#) != nil
        case "transform":
            ok = v.wholeMatch(of: #/((translate|scale|rotate)\([-0-9., ]*\)\s*)*/#) != nil
        case "fill", "stroke":
            if v.hasPrefix("#") || v.lowercased().hasPrefix("rgb") || v.lowercased().hasPrefix("hsl") {
                return "sets a fixed colour (\(name)=\"\(v)\"), which won't follow the appearance; removed (use a themed class or currentColor)"
            }
            ok = ["none", "currentColor", "transparent"].contains(v)
        case "marker-start", "marker-mid", "marker-end":
            ok = v.wholeMatch(of: #/url\(#[A-Za-z][A-Za-z0-9_-]*\)/#) != nil || v == "none"
        case "text-anchor":
            ok = ["start", "middle", "end"].contains(v)
        case "dominant-baseline":
            ok = ["auto", "middle", "central", "hanging", "alphabetic", "text-top", "text-bottom"].contains(v)
        case "font-weight":
            ok = ["normal", "bold", "500", "600", "700"].contains(v)
        case "stroke-linecap":
            ok = ["butt", "round", "square"].contains(v)
        case "stroke-linejoin":
            ok = ["miter", "round", "bevel"].contains(v)
        case "orient":
            ok = ["auto", "auto-start-reverse"].contains(v) || isNumberList(v, max: 1)
        case "markerUnits":
            ok = ["strokeWidth", "userSpaceOnUse"].contains(v)
        case "preserveAspectRatio":
            ok = v.wholeMatch(of: #/(none|x(Min|Mid|Max)Y(Min|Mid|Max))( (meet|slice))?/#) != nil
        case "role":
            ok = v == "img" || v == "presentation"
        case "aria-label", "aria-hidden":
            ok = !v.contains("<")
        case "vector-effect":
            ok = v == "non-scaling-stroke"
        default:
            return "has an attribute that isn't on the allowlist (\(name)); removed"
        }
        return ok ? nil : "has an unexpected value for \(name) on <\(element)>; removed"
    }

    private static func isNumberList(_ text: String, max: Int) -> Bool {
        let parts = text.split(whereSeparator: { $0 == " " || $0 == "," || $0 == "\n" })
        guard !parts.isEmpty, parts.count <= max else { return false }
        return parts.allSatisfy { String($0).wholeMatch(of: #/[-+]?(\d+\.?\d*|\.\d+)([eE][-+]?\d+)?%?/#) != nil }
    }

    static func escape(_ text: String, attribute: Bool) -> String {
        var out = text.replacingOccurrences(of: "&", with: "&amp;")
            .replacingOccurrences(of: "<", with: "&lt;")
            .replacingOccurrences(of: ">", with: "&gt;")
        if attribute { out = out.replacingOccurrences(of: "\"", with: "&quot;") }
        return out
    }

    private static func unique(_ items: [String]) -> [String] {
        var seen: Set<String> = []
        return items.filter { seen.insert($0).inserted }
    }
}
