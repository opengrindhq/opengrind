import Foundation

/// CommonMark (with GitHub's tables and strikethrough) to HTML, for the statement page.
///
/// Foundation parses it (`AttributedString(markdown:)` with full syntax, the same cmark-gfm
/// Apple ships), which leaves every run of text tagged with the blocks it sits in, innermost
/// first, each with an identity. Walking the runs and opening and closing blocks as those
/// chains change gives the tree back without a parser of our own. Everything is escaped; raw
/// HTML in the Markdown comes out as text, images as their alt text, and links only for
/// http, https and mailto (the page opens them in the browser).
enum MarkdownHTML {
    static func render(_ markdown: String) -> String {
        let options = AttributedString.MarkdownParsingOptions(
            allowsExtendedAttributes: false, interpretedSyntax: .full, failurePolicy: .returnPartiallyParsedIfPossible)
        guard let text = try? AttributedString(markdown: markdown, options: options) else {
            return "<p>" + escape(markdown) + "</p>"
        }
        var writer = Writer()
        for run in text.runs {
            let chain = Array((run.presentationIntent?.components ?? []).reversed())
            writer.move(to: chain)
            writer.inline(String(text[run.range].characters), intent: run.inlinePresentationIntent ?? [], link: run.link)
        }
        writer.move(to: [])
        return writer.out
    }

    private struct Writer {
        var out = ""
        /// Open blocks, outermost first.
        var open: [PresentationIntent.IntentType] = []
        /// Cells written in each open table row, to pad short rows to the table's width.
        var cells: [Int] = []

        mutating func move(to chain: [PresentationIntent.IntentType]) {
            var shared = 0
            while shared < open.count, shared < chain.count, open[shared].identity == chain[shared].identity { shared += 1 }
            while open.count > shared { close(open.removeLast()) }
            for index in shared..<chain.count {
                let next = index + 1 < chain.count ? chain[index + 1] : nil
                openBlock(chain[index], next: next)
                open.append(chain[index])
            }
        }

        private mutating func openBlock(_ block: PresentationIntent.IntentType, next: PresentationIntent.IntentType?) {
            switch block.kind {
            case .paragraph: out += "<p>"
            case .header(let level): out += "<h\(min(level + 1, 5))>"
            case .orderedList:
                if case .listItem(let ordinal) = next?.kind, ordinal != 1 { out += "<ol start=\"\(ordinal)\">" } else { out += "<ol>" }
            case .unorderedList: out += "<ul>"
            case .listItem: out += "<li>"
            case .codeBlock(let language):
                let name = language.map { $0.filter { $0.isLetter || $0.isNumber || $0 == "-" } } ?? ""
                out += name.isEmpty ? "<pre><code>" : "<pre><code class=\"language-\(name)\">"
            case .blockQuote: out += "<blockquote>"
            case .thematicBreak: out += "<hr>"
            case .table: out += "<div class=\"table\"><table>"
            case .tableHeaderRow:
                out += "<thead><tr>"
                cells.append(0)
            case .tableRow:
                out += "<tr>"
                cells.append(0)
            case .tableCell(let column):
                let header = open.last.map { if case .tableHeaderRow = $0.kind { true } else { false } } ?? false
                let tag = header ? "th" : "td"
                out += "<\(tag)\(alignment(column))>"
                if !cells.isEmpty { cells[cells.count - 1] += 1 }
            @unknown default: break
            }
        }

        private mutating func close(_ block: PresentationIntent.IntentType) {
            switch block.kind {
            case .paragraph: out += "</p>"
            case .header(let level): out += "</h\(min(level + 1, 5))>"
            case .orderedList: out += "</ol>"
            case .unorderedList: out += "</ul>"
            case .listItem: out += "</li>"
            case .codeBlock: out += "</code></pre>"
            case .blockQuote: out += "</blockquote>"
            case .thematicBreak: break
            case .table: out += "</table></div>"
            case .tableHeaderRow:
                padRow(header: true)
                out += "</tr></thead>"
            case .tableRow:
                padRow(header: false)
                out += "</tr>"
            case .tableCell:
                let header = open.last.map { if case .tableHeaderRow = $0.kind { true } else { false } } ?? false
                out += header ? "</th>" : "</td>"
            @unknown default: break
            }
        }

        /// An empty cell has no text, so no run, so the parser's walk never sees it.
        private mutating func padRow(header: Bool) {
            let written = cells.popLast() ?? 0
            let width = tableColumns?.count ?? written
            if written < width { out += String(repeating: header ? "<th></th>" : "<td></td>", count: width - written) }
        }

        private var tableColumns: [PresentationIntent.TableColumn]? {
            for block in open.reversed() { if case .table(let columns) = block.kind { return columns } }
            return nil
        }

        private func alignment(_ column: Int) -> String {
            guard let columns = tableColumns, columns.indices.contains(column) else { return "" }
            switch columns[column].alignment {
            case .center: return " class=\"center\""
            case .right: return " class=\"right\""
            default: return ""
            }
        }

        mutating func inline(_ text: String, intent: InlinePresentationIntent, link: URL?) {
            if open.last.map({ if case .codeBlock = $0.kind { true } else { false } }) == true {
                let code = text.hasSuffix("\n") ? String(text.dropLast()) : text
                if case .codeBlock(let language) = open.last?.kind, let language, CodeColours.knows(language) {
                    out += CodeColours.html(code, language: language)
                } else {
                    out += escape(code)
                }
                return
            }
            if intent.contains(.lineBreak) {
                out += "<br>"
                return
            }
            if intent.contains(.softBreak) {
                out += " "
                return
            }
            var opening = "", closing = ""
            func wrap(_ tag: String, _ attributes: String = "") {
                opening += "<\(tag)\(attributes)>"
                closing = "</\(tag)>" + closing
            }
            if let link, let scheme = link.scheme?.lowercased(), ["http", "https", "mailto"].contains(scheme) {
                wrap("a", " href=\"\(escape(link.absoluteString, attribute: true))\"")
            }
            if intent.contains(.stronglyEmphasized) { wrap("strong") }
            if intent.contains(.emphasized) { wrap("em") }
            if intent.contains(.strikethrough) { wrap("del") }
            if intent.contains(.code) { wrap("code") }
            out += opening + escape(text) + closing
        }
    }

    static func escape(_ text: String, attribute: Bool = false) -> String {
        var out = ""
        out.reserveCapacity(text.utf8.count)
        for character in text {
            switch character {
            case "&": out += "&amp;"
            case "<": out += "&lt;"
            case ">": out += "&gt;"
            case "\"" where attribute: out += "&quot;"
            default: out.append(character)
            }
        }
        return out
    }
}
