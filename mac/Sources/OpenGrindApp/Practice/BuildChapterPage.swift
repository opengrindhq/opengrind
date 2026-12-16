import Foundation
import OpenGrindCore

/// A Build question's solution as one page to read: a format's parts in order, in the system design
/// chapter's web view and stylesheet. The build wrote the HTML and drew the figures; this picks the format, names the
/// code language on the body (the stylesheet shows only that language's `pre.code`) and adds headings the build left out.
enum BuildChapterPage {
    /// The format's parts as a page. `reference`, when given, is the reference project in the shown language, set at the
    /// foot so a page with no side panel still has the whole code.
    /// `entry` is the reference's entry file, set first.
    static func page(_ parts: [BuildChapter.Part], language: String, reference: [String: String]? = nil, entry: String? = nil) -> String {
        var body = parts.map { "<section class=\"part\" data-part=\"\(escape($0.part))\">\(boxTables(html(of: $0)))</section>" }.joined()
        if let reference, !reference.isEmpty { body += referenceSection(reference, entry: entry) }
        body = keepNamesTogether(wrapCode(colourCode(body, language: BuildChapter.codeLanguage(for: language))))
        return SystemDesignChapter.page(body, attributes: "data-lang=\"\(escape(BuildChapter.codeLanguage(for: language)))\"", article: "build")
    }

    /// A part's HTML with its title as a heading, unless the build already began it with one.
    static func html(of part: BuildChapter.Part) -> String {
        let head = part.html.prefix(600)
        let titled = head.contains("<h2") || head.contains("<h3") || (part.part == "checks" && head.contains("<h4"))
        if titled { return part.html }
        let title = escape(part.title)
        if part.part == "checks" { return "<div class=\"checks\"><h4>\(title)</h4>\(part.html)</div>" }
        return "<h3>\(title)</h3>\(part.html)"
    }

    /// Each table in a box of its own, so a table wider than a narrow panel scrolls there rather than past the page's edge.
    /// A table with a header of three or more columns also names each cell's column, so a narrow panel can set its rows
    /// one under another, each cell under its column's name, instead of squeezing the columns.
    static func boxTables(_ html: String) -> String {
        replacing(#"<table\b.*?</table>"#, in: html) { table in
            let head = matches(#"<th\b[^>]*>(.*?)</th>"#, in: firstMatch(#"<thead\b.*?</thead>"#, in: table) ?? "").map(plainText)
            guard head.count >= 3, let start = table.range(of: "</thead>") else { return "<div class=\"tablewrap\">\(table)</div>" }
            let rows = replacing(#"<tr\b.*?</tr>"#, in: String(table[start.upperBound...])) { row in
                if row.contains("colspan") { return row }
                var column = 0
                return replacing(#"<td\b"#, in: row) { cell in
                    defer { column += 1 }
                    return column > 0 && column < head.count ? "\(cell) data-label=\"\(escape(head[column]))\"" : cell
                }
            }
            return "<div class=\"tablewrap stack\">\(table[..<start.upperBound])\(rows)</div>"
        }
    }

    /// The chapter's code blocks in the editor's colours. A block's own `data-lang` names its language, else `language` does.
    /// A block that already holds markup is left as it is.
    static func colourCode(_ html: String, language: String) -> String {
        replacing(#"(<pre class="code"([^>]*)><code>)(.*?)(</code></pre>)"#, in: html, groups: { g in
            guard !g[3].contains("<") else { return g[0] }
            let own = firstMatch(#"data-lang="([^"]*)""#, in: g[2]).map { $0.replacingOccurrences(of: #"data-lang=""#, with: "").dropLast() }
            return g[1] + CodeColours.html(unescape(g[3]), language: own.map(String.init) ?? language) + g[4]
        })
    }

    private static func unescape(_ text: String) -> String {
        text.replacingOccurrences(of: "&lt;", with: "<").replacingOccurrences(of: "&gt;", with: ">")
            .replacingOccurrences(of: "&quot;", with: "\"").replacingOccurrences(of: "&#39;", with: "'")
            .replacingOccurrences(of: "&#x27;", with: "'").replacingOccurrences(of: "&amp;", with: "&")
    }

    /// Code set one line to a span, so a line too long for the panel wraps with its continuation indented past the line's
    /// own indent, and nothing is hidden off the right edge. The indent can't wrap, so no row is only spaces, and a
    /// last piece of three letters or fewer stays with the word before it (`<= 0:`), so it never sits alone on a row.
    /// The spaces are real ones, so copied code is as written.
    static func wrapCode(_ html: String) -> String {
        replacing(#"(<pre class="(?:code|refcode)"[^>]*><code>)(.*?)(</code></pre>)"#, in: html, groups: { g in
            g[1] + wrapLines(g[2]) + g[3]
        })
    }

    /// One block's code (escaped, maybe coloured) as `wrapCode` sets it: a span a line. A solution page's code blocks use it too.
    static func wrapLines(_ code: String) -> String {
        code.components(separatedBy: "\n").map { line -> String in
            let lead = line.prefix { $0 == " " || $0 == "\t" }
            let indent = lead.reduce(0) { $0 + ($1 == "\t" ? 4 : 1) }
            if line.isEmpty { return "<span class=\"ln\" style=\"--i:0\"> </span>" }
            let text = keepTailTogether(String(line.dropFirst(lead.count)))
            return "<span class=\"ln\" style=\"--i:\(min(indent, 40))\">\(lead.isEmpty ? "" : "<span class=\"ind\">\(lead)</span>")\(text)</span>"
        }.joined()
    }

    /// A line of escaped code with the places it shouldn't wrap held together: the last two words when the last is three
    /// letters or fewer, and an operator with the word after it, so a wrapped line breaks before `- self.window`, never
    /// after its `-`. A long run with no space may break after its brackets.
    static func keepTailTogether(_ line: String) -> String {
        // Colour marks are tags with spaces in them; each stands as one invisible character while the line is worked on.
        var tags: [String] = []
        var text = line
        if line.contains("<"), let re = try? NSRegularExpression(pattern: #"<[^>]+>"#) {
            let source = line as NSString
            var plain = "", at = 0
            for m in re.matches(in: line, range: NSRange(location: 0, length: source.length)) {
                plain += source.substring(with: NSRange(location: at, length: m.range.location - at)) + "\u{E000}"
                tags.append(source.substring(with: m.range))
                at = m.range.location + m.range.length
            }
            text = plain + source.substring(from: at)
        }
        var out = keepTailTogetherPlain(text)
        if !tags.isEmpty {
            var next = tags.makeIterator()
            out = String(out.unicodeScalars.reduce(into: "") { $0 += $1 == "\u{E000}" ? (next.next() ?? "") : String($1) })
        }
        return out
    }

    private static func keepTailTogetherPlain(_ text: String) -> String {
        var head = text, tail = ""
        if let space = text.lastIndex(of: " "), text.index(after: space) < text.endIndex,
           shownLength(text[text.index(after: space)...]) <= 3, let before = text[..<space].lastIndex(of: " "),
           shownLength(text[text.index(after: before)...]) <= 16 {
            head = String(text[...before])
            tail = "<span class=\"tail\">\(text[text.index(after: before)...])</span>"
        }
        let glued = head.replacingOccurrences(of: #"(?<= )(\x{E000}*(?:&lt;=|&gt;=|&lt;|&gt;|==|!=|[-+*/%]=?|and|or|&amp;&amp;|\|\|)\x{E000}*) ([^ ]{1,14})(?= |$)"#,
                                              with: "<span class=\"tail\">$1 $2</span>", options: .regularExpression)
        // A run with no space too long for a narrow row may break after a "(", rather than mid-name.
        let breakable = replacing(#"[^ <>]{24,}"#, in: glued) {
            $0.replacingOccurrences(of: "(", with: "(<wbr>")
        }
        return breakable + tail
    }

    /// Characters a reader sees, counting an entity like `&lt;` as one.
    private static func shownLength(_ text: Substring) -> Int {
        text.replacingOccurrences(of: #"&[a-z]+;|&#x?[0-9a-f]+;"#, with: "_", options: .regularExpression)
            .replacingOccurrences(of: "\u{E000}", with: "").count
    }

    /// A short name with a number, like S-1 or M-2, kept on one line in running text. Code, figures and tags are left alone.
    static func keepNamesTogether(_ html: String) -> String {
        guard let tag = try? NSRegularExpression(pattern: #"<(/?)([a-zA-Z0-9]+)[^>]*>"#),
              let name = try? NSRegularExpression(pattern: #"(?<![\w-])[A-Za-z]{1,3}-\d+(?![\w-])"#) else { return html }
        let source = html as NSString
        var out = "", at = 0, inside = 0
        func text(_ range: NSRange) {
            let piece = source.substring(with: range)
            out += inside > 0 ? piece : name.stringByReplacingMatches(in: piece, range: NSRange(location: 0, length: (piece as NSString).length), withTemplate: "<span class=\"nb\">$0</span>")
        }
        for m in tag.matches(in: html, range: NSRange(location: 0, length: source.length)) {
            text(NSRange(location: at, length: m.range.location - at))
            let closing = source.substring(with: m.range(at: 1)) == "/"
            if ["pre", "code", "svg", "style", "script"].contains(source.substring(with: m.range(at: 2)).lowercased()) {
                inside = max(0, inside + (closing ? -1 : 1))
            }
            out += source.substring(with: m.range)
            at = m.range.location + m.range.length
        }
        text(NSRange(location: at, length: source.length - at))
        return out
    }

    private static func plainText(_ html: String) -> String {
        html.replacingOccurrences(of: #"<[^>]+>"#, with: "", options: .regularExpression)
            .replacingOccurrences(of: "&amp;", with: "&").replacingOccurrences(of: "&quot;", with: "\"")
            .replacingOccurrences(of: "&#x27;", with: "'").replacingOccurrences(of: "&#39;", with: "'")
    }

    private static func firstMatch(_ pattern: String, in text: String) -> String? {
        guard let re = try? NSRegularExpression(pattern: pattern, options: .dotMatchesLineSeparators),
              let m = re.firstMatch(in: text, range: NSRange(location: 0, length: (text as NSString).length)) else { return nil }
        return (text as NSString).substring(with: m.range)
    }

    /// The first group of each match.
    private static func matches(_ pattern: String, in text: String) -> [String] {
        guard let re = try? NSRegularExpression(pattern: pattern, options: .dotMatchesLineSeparators) else { return [] }
        return re.matches(in: text, range: NSRange(location: 0, length: (text as NSString).length)).map { (text as NSString).substring(with: $0.range(at: 1)) }
    }

    private static func replacing(_ pattern: String, in text: String, with change: (String) -> String) -> String {
        replacing(pattern, in: text, groups: { change($0[0]) })
    }

    /// Each match replaced by what `change` makes of its groups (0 is the whole match).
    private static func replacing(_ pattern: String, in text: String, groups change: ([String]) -> String) -> String {
        guard let re = try? NSRegularExpression(pattern: pattern, options: .dotMatchesLineSeparators) else { return text }
        let source = text as NSString
        var out = "", at = 0
        for m in re.matches(in: text, range: NSRange(location: 0, length: source.length)) {
            out += source.substring(with: NSRange(location: at, length: m.range.location - at))
            out += change((0..<m.numberOfRanges).map { m.range(at: $0).location == NSNotFound ? "" : source.substring(with: m.range(at: $0)) })
            at = m.range.location + m.range.length
        }
        return out + source.substring(from: at)
    }

    static func referenceSection(_ files: [String: String], entry: String? = nil) -> String {
        "<section class=\"part\" data-part=\"reference\"><h3>The reference code</h3>\(referenceFiles(files, entry: entry))</section>"
    }

    /// The files in a stable order: the entry file first, then the files at the top, then the rest, by path.
    static func referenceFiles(_ files: [String: String], entry: String? = nil) -> String {
        let paths = ordered(Array(files.keys), entry: entry)
        let blocks = paths.map { path in
            "<h4><code>\(escape(path))</code></h4><pre class=\"refcode\"><code>\(CodeColours.html((files[path] ?? "").trimmingCharacters(in: .newlines), language: (path as NSString).pathExtension))</code></pre>"
        }
        return "<p>The project the tests were run on, file by file.</p>\(blocks.joined())"
    }

    /// The entry file first, the one holding the class the tests call; then the files at the top, then the rest, by path.
    static func ordered(_ paths: [String], entry: String?) -> [String] {
        paths.sorted { a, b in
            if (a == entry) != (b == entry) { return a == entry }
            let aTop = !a.contains("/"), bTop = !b.contains("/")
            return aTop != bTop ? aTop : a < b
        }
    }

    static func escape(_ text: String) -> String {
        text.replacingOccurrences(of: "&", with: "&amp;").replacingOccurrences(of: "<", with: "&lt;")
            .replacingOccurrences(of: ">", with: "&gt;").replacingOccurrences(of: "\"", with: "&quot;")
    }

    /// The Build chapter's own classes: the class and state figures, the time plan, the
    /// twist strips, the checks at the head and the code in two languages. Part of `SystemDesignChapter.css`, so the
    /// expanded figure gets it too. Colours are the chapter's tokens only.
    static let css: String = """
        article.build > section + section { margin-top: 52px; padding-top: 36px; }
        article.build > section[data-part="checks"] + section { margin-top: 30px; padding-top: 0; border-top: none; }
        article.build > section > h3:first-child, article.build > section > h2:first-child { margin-top: 0; }
        @media (max-width: 640px) { article.build > section + section { margin-top: 40px; padding-top: 28px; }
            article.build > section[data-part="checks"] + section { margin-top: 24px; padding-top: 0; } }

        article.build figure, article.build figure.table { margin: 24px 0 28px; }
        article.build figure.sketch { margin-left: 50%; margin-right: 0; }
        article.build figcaption { padding: 0; }
        article.build .plate { padding: 16px; }
        @media (min-width: 560px) { article.build .plate > svg.sd { min-width: 0 !important; } }
        article.build p, article.build li { text-wrap: wrap; }
        .nb { white-space: nowrap; }

        article.build .tablewrap { overflow-x: auto; margin: 4px 0 22px; }
        article.build figure:not(.table) > .plate, article.build pre {
            background: linear-gradient(to right, var(--plate) 40%, transparent) left / 28px 100% no-repeat local,
                        linear-gradient(to left, var(--plate) 40%, transparent) right / 28px 100% no-repeat local,
                        linear-gradient(to right, var(--rule2), transparent) left / 12px 100% no-repeat scroll,
                        linear-gradient(to left, var(--rule2), transparent) right / 12px 100% no-repeat scroll, var(--plate); }
        article.build .tablewrap table { min-width: 340px; }
        article.build table.compare { table-layout: auto; }
        article.build td code { white-space: nowrap; overflow-wrap: normal; }
        article.build .compare td.picked { background: none; padding-left: 0; padding-right: 12px; font-weight: 600; color: var(--ink); }
        article.build .compare .picked + td { padding-left: 0; }
        @media (max-width: 640px) { article.build table { font-size: 13.5px; } article.build th, article.build td { padding-right: 10px; } }
        @media (max-width: 520px) {
            .stack table, .stack tbody, .stack tr, .stack td { display: block; width: auto; min-width: 0 !important; }
            .stack thead { display: none; }
            .stack tbody { border-top: 1.5px solid var(--rule2); }
            .stack tr { padding: 11px 0 9px; border-bottom: 1px solid var(--rule); }
            .stack tbody tr:last-child { border-bottom: 1.5px solid var(--rule2); }
            article.build .stack td, article.build .stack tbody tr:last-child td { border: none; padding: 0 0 6px; background: none; box-shadow: none; }
            article.build .stack td:first-child { font-weight: 600; color: var(--ink); padding-bottom: 6px; }
            .stack td[data-label]::before { content: attr(data-label); display: block; font-size: 11.5px; font-weight: 500; line-height: 1.4; color: var(--ink3); } }

        article.build pre, article.build .plate, article.build .tablewrap { scrollbar-width: thin; scrollbar-color: var(--rule2) transparent; }
        article.build pre::-webkit-scrollbar, article.build .plate::-webkit-scrollbar, article.build .tablewrap::-webkit-scrollbar { height: 7px; }
        article.build pre::-webkit-scrollbar-thumb, article.build .plate::-webkit-scrollbar-thumb, article.build .tablewrap::-webkit-scrollbar-thumb { background: var(--rule2); border-radius: 4px; }
        article.build pre::-webkit-scrollbar-track, article.build .plate::-webkit-scrollbar-track, article.build .tablewrap::-webkit-scrollbar-track { background: transparent; }
        article.build .plate:not(:hover)::-webkit-scrollbar-thumb { background: transparent; }

        .strips .strip { display: block; margin: 0; }
        article.build .strip-cells { flex-wrap: wrap; }
        article.build .cell { min-width: auto; padding: 9px 8px; }
        article.build .cell span { white-space: nowrap; overflow-wrap: normal; font-feature-settings: "tnum"; }
        article.build .cell.t-muted { opacity: 0.8; }
        article.build .cell.t-muted span { color: var(--ink2); }

        .checks { background: var(--plate); border: 1px solid var(--rule); border-radius: 10px; padding: 14px 18px 4px; margin: 0; }
        .checks h4 { font-size: 14px; margin: 0 0 6px; }
        .checks p, .checks li { font-size: 14.5px; line-height: 1.55; }
        .checks ul, .checks ol { margin-bottom: 10px; }
        .checks .lead { margin: 0 0 4px; padding: 0; border: none; color: var(--ink); }
        .checks .checks { background: none; border: none; border-radius: 0; padding: 0; margin: 0; }
        ul.checks, ol.checks { padding-left: 36px; }

        .strip { display: flex; flex-wrap: wrap; gap: 8px; margin: 10px 0 18px; }
        .cls { display: flex; flex-direction: column; gap: 1px; font: 600 13px/1.3 -apple-system, BlinkMacSystemFont, sans-serif; color: var(--ink);
               background: var(--node); border: 1px solid var(--rule2); border-radius: 6px; padding: 6px 10px; }
        .cls small, .cls span { font-weight: 400; font-size: 11.5px; color: var(--ink3); }
        .cls.changed { background: var(--accent-soft); border-color: var(--accent); }
        .cls.changed small, .cls.changed span { color: var(--accent); }
        .cls.new { border-style: dashed; border-color: var(--accent); }
        .cls.new small, .cls.new span { color: var(--accent); }

        body[data-lang] pre[data-lang] { display: none; }
        body[data-lang="java"] pre[data-lang="java"], body[data-lang="python"] pre[data-lang="python"] { display: block; }
        pre.refcode { font-size: 12.5px; }
        pre.code, pre.refcode { white-space: pre-wrap; overflow-x: visible; }
        pre .ln { display: block; padding-left: calc(var(--i) * 1ch + 4ch); text-indent: calc(var(--i) * -1ch - 4ch); overflow-wrap: anywhere; }
        pre .ln .ind, pre .ln .tail { white-space: pre; }
        @media (max-width: 520px) { pre.code, pre.refcode { font-size: 12px; padding: 11px 13px; } }

        svg.uml .box { fill: var(--node); stroke: var(--rule2); stroke-width: 1; }
        svg.uml .box.cls-added { stroke: var(--accent); stroke-width: 1.5; }
        .cls-head { fill: var(--fill); stroke: none; }
        svg.uml .name { fill: var(--ink); font-size: 12.5px; font-weight: 650; text-anchor: middle; }
        .cls-stereo { fill: var(--ink3); font-size: 10.5px; font-style: italic; text-anchor: middle; }
        .cls-member { fill: var(--ink2); font-size: 11.5px; font-family: ui-monospace, "SF Mono", Menlo, monospace; }
        .cls-member.t-accent { fill: var(--accent); }
        .cls-rule { stroke: var(--rule2); stroke-width: 1; }
        .rel { fill: none; stroke: var(--ink2); stroke-width: 1.2; }
        .rel.dash { stroke-dasharray: 5 4; }
        .rel-filled { fill: var(--ink2); stroke: var(--ink2); stroke-width: 1; stroke-linejoin: round; }
        .rel-hollow { fill: var(--node); stroke: var(--ink2); stroke-width: 1.2; stroke-linejoin: round; }
        .rel-open { fill: none; stroke: var(--ink2); stroke-width: 1.2; stroke-linejoin: round; stroke-linecap: round; }
        svg.uml .edge, svg.states .edge { font-size: 11.5px; }

        svg.states .box.state { fill: var(--node); stroke: var(--ink2); stroke-width: 1.2; }
        svg.states .name { font-size: 12.5px; font-weight: 650; }
        .dot { fill: var(--ink2); }

        .tp-bar { fill: var(--accent-soft); stroke: var(--accent); stroke-opacity: 0.4; stroke-width: 1; }
        .tp-bar.tp-rest { fill: var(--fill); stroke: var(--rule2); stroke-opacity: 1; }
        .tp-text { fill: var(--accent); font-size: 11.5px; font-weight: 600; text-anchor: middle; }
        .tp-rest + .tp-text { fill: var(--ink2); font-weight: 500; }
        .tp-tick { fill: var(--ink3); font-size: 11px; text-anchor: middle; font-feature-settings: "tnum"; }
        svg.sd.tp-tall { display: none; }
        @media (max-width: 600px) { svg.sd.tp-wide { display: none; } svg.sd.tp-tall { display: block; } }
        .tp-label { fill: var(--accent); font-size: 12px; font-weight: 600; text-anchor: start; }
        .tp-label.tp-quiet { fill: var(--ink2); font-weight: 500; }
        .tp-min { fill: var(--ink3); font-size: 11.5px; text-anchor: end; font-feature-settings: "tnum"; }
        .tp-grid { stroke: var(--rule); stroke-width: 1; }
        """
}
