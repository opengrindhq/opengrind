import SwiftUI

/// A card's and a prompt's text as written: inline code, emphasis and links' words, with the line breaks kept.
enum InlineMarkdown {
    static func text(_ source: String) -> AttributedString {
        (try? AttributedString(markdown: source, options: .init(interpretedSyntax: .inlineOnlyPreservingWhitespace))) ?? AttributedString(source)
    }
}

/// Card and story text is paragraphs and flat lists, nothing more. This splits it into those. Pure, so it is tested without a window.
enum CardText {
    struct NumberedItem: Equatable {
        let number: String
        var text: String
    }

    enum Block: Equatable {
        case paragraph(String)
        case bullets([String])
        case numbered([NumberedItem])
    }

    /// A blank line ends a paragraph, not a list: items with blank lines between them are one list. A list can start right under a
    /// paragraph. A line with no marker right under an item belongs to that item.
    static func blocks(_ source: String) -> [Block] {
        var out: [Block] = []
        var paragraph: [String] = []
        var afterBlank = false

        func endParagraph() {
            if !paragraph.isEmpty { out.append(.paragraph(paragraph.joined(separator: "\n"))) }
            paragraph = []
        }

        for raw in source.split(omittingEmptySubsequences: false, whereSeparator: \.isNewline) {
            let line = raw.trimmingCharacters(in: .whitespaces)
            if line.isEmpty {
                endParagraph()
                afterBlank = true
                continue
            }
            if let text = bullet(line) {
                endParagraph()
                if case .bullets(var items)? = out.last {
                    items.append(text)
                    out[out.count - 1] = .bullets(items)
                } else {
                    out.append(.bullets([text]))
                }
            } else if let item = numbered(line) {
                endParagraph()
                if case .numbered(var items)? = out.last {
                    items.append(item)
                    out[out.count - 1] = .numbered(items)
                } else {
                    out.append(.numbered([item]))
                }
            } else if !afterBlank, paragraph.isEmpty, let joined = continuing(out.last, with: line) {
                out[out.count - 1] = joined
            } else {
                paragraph.append(line)
            }
            afterBlank = false
        }
        endParagraph()
        return out
    }

    private static func bullet(_ line: String) -> String? {
        guard line.hasPrefix("- ") || line.hasPrefix("* ") else { return nil }
        return String(line.dropFirst(2)).trimmingCharacters(in: .whitespaces)
    }

    /// "12. Text" or "12) Text". A sentence that starts with a year or a figure ("1.5 seconds…") has no space after the mark, or too many digits.
    private static func numbered(_ line: String) -> NumberedItem? {
        let digits = line.prefix { $0.isASCII && $0.isNumber }
        guard (1...3).contains(digits.count) else { return nil }
        let rest = line.dropFirst(digits.count)
        guard rest.hasPrefix(". ") || rest.hasPrefix(") ") else { return nil }
        return NumberedItem(number: String(digits), text: String(rest.dropFirst(2)).trimmingCharacters(in: .whitespaces))
    }

    private static func continuing(_ block: Block?, with line: String) -> Block? {
        switch block {
        case .bullets(var items)?:
            items[items.count - 1] += " " + line
            return .bullets(items)
        case .numbered(var items)?:
            items[items.count - 1].text += " " + line
            return .numbered(items)
        default:
            return nil
        }
    }
}

/// Card or story text with its paragraphs and real lists, wherever it is shown.
struct CardTextView: View {
    let source: String
    var font: Font = .ui(14.5)
    var color: Color = Palette.label
    var spacing: CGFloat = 10
    var lineSpacing: CGFloat = 4

    var body: some View {
        VStack(alignment: .leading, spacing: spacing) {
            ForEach(Array(CardText.blocks(source).enumerated()), id: \.offset) { _, block in
                switch block {
                case .paragraph(let text):
                    line(text)
                case .bullets(let items):
                    list(items.map { (nil, $0) })
                case .numbered(let items):
                    list(items.map { ($0.number, $0.text) })
                }
            }
        }
        .font(font)
        .foregroundStyle(color)
        .textSelection(.enabled)
    }

    private func line(_ text: String) -> some View {
        Text(InlineMarkdown.text(text))
            .lineSpacing(lineSpacing)
            .fixedSize(horizontal: false, vertical: true)
    }

    /// The text hangs clear of its bullet or number, and a wrapped line starts under the first.
    private func list(_ items: [(number: String?, text: String)]) -> some View {
        VStack(alignment: .leading, spacing: 6) {
            ForEach(Array(items.enumerated()), id: \.offset) { _, item in
                HStack(alignment: .firstTextBaseline, spacing: 8) {
                    if let number = item.number {
                        Text(number + ".")
                            .monospacedDigit()
                            .foregroundStyle(Palette.label3)
                            .frame(minWidth: 18, alignment: .trailing)
                    } else {
                        Circle().fill(Palette.label3).frame(width: 4, height: 4).offset(y: -2)
                    }
                    line(item.text)
                }
            }
        }
    }
}
