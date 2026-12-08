import Foundation

/// An assistant reply as the room shows it, with the format's rights applied in code: in Assessment a code
/// block over its limit is cut, whatever the model wrote. Works on a reply still streaming too, so a cut block is never shown
/// whole, even for a moment.
public struct CodebaseReply: Sendable, Hashable {
    /// The text the person sees, cut where the rights say.
    public var text: String
    /// Its code blocks, in order, as shown (what Copy copies and a paste is matched against).
    public var codeBlocks: [String]
    /// Blocks that were cut, by index.
    public var cutBlocks: [Int]

    /// `raw` with every code block longer than `codeBlockLines` cut to that many lines and a note after it.
    public init(raw: String, codeBlockLines: Int?) {
        var out: [Substring] = []
        var blocks: [String] = []
        var cut: [Int] = []
        var inBlock = false
        var blockLines: [Substring] = []
        var fence: Substring = ""
        /// The fence's mark, ``` or ~~~: a block closes only on its own.
        var mark = "```"
        func closeBlock(closed: Bool) {
            let index = blocks.count
            var kept = blockLines
            var wasCut = false
            if let limit = codeBlockLines, kept.count > limit {
                kept = Array(kept.prefix(limit))
                wasCut = true
            }
            out.append(contentsOf: kept)
            if closed || wasCut { out.append(fence) }
            if wasCut {
                cut.append(index)
                out.append(Substring(Self.cutNote(limit: codeBlockLines ?? 0)))
            }
            blocks.append(kept.joined(separator: "\n"))
        }
        let lines = Self.normalized(raw).split(separator: "\n", omittingEmptySubsequences: false)
        var skippingCut = false
        for line in lines {
            let trimmed = line.drop { $0 == " " }
            if inBlock {
                if trimmed.hasPrefix(mark) {
                    if !skippingCut { closeBlock(closed: true) }
                    inBlock = false
                    skippingCut = false
                    blockLines = []
                } else if !skippingCut {
                    blockLines.append(line)
                    if let limit = codeBlockLines, blockLines.count > limit {
                        // Cut now, so the rest of the block never reaches the screen while it streams.
                        closeBlock(closed: false)
                        skippingCut = true
                    }
                }
            } else if let opening = ["```", "~~~"].first(where: { trimmed.hasPrefix($0) }) {
                inBlock = true
                mark = opening
                fence = line.prefix { $0 == " " } + opening
                out.append(line)
                blockLines = []
            } else {
                out.append(line)
            }
        }
        // A block still open (the reply is streaming, or the model never closed it).
        if inBlock, !skippingCut {
            out.append(contentsOf: blockLines)
            blocks.append(blockLines.joined(separator: "\n"))
        }
        text = out.joined(separator: "\n")
        codeBlocks = blocks
        cutBlocks = cut
    }

    /// The line after a cut block. The person reads it; the model never does.
    public static func cutNote(limit: Int) -> String {
        "(Cut to \(limit) lines: in an assessment the assistant gives explanations, hints and syntax only.)"
    }

    /// Lines in the reply, and lines inside its code blocks.
    public var lineCount: Int { text.isEmpty ? 0 : text.split(separator: "\n", omittingEmptySubsequences: false).count }
    public var codeLineCount: Int { codeBlocks.reduce(0) { $0 + Self.lines(of: $1).count } }

    /// Line breaks as `\n` only: a model or a paste may send `\r\n` or `\r`.
    public static func normalized(_ text: String) -> String {
        text.replacingOccurrences(of: "\r\n", with: "\n").replacingOccurrences(of: "\r", with: "\n")
    }

    static func lines(of text: String) -> [Substring] {
        text.isEmpty ? [] : text.split(separator: "\n", omittingEmptySubsequences: false)
    }
}

/// Whether pasted text is the assistant's: it matches one of its code blocks, whole or a run of its lines, ignoring
/// indentation, trailing spaces and blank lines.
public enum CodebasePasteMatch {
    /// Pastes shorter than this many non-blank lines only count when they are a whole block.
    public static let minimumRunLines = 2
    /// A paste must hold this much code, or a line with a letter or digit in it: two lines of `}` match anything.
    public static let minimumCharacters = 40

    public static func matches(_ pasted: String, block: String) -> Bool {
        let paste = normalized(pasted), code = normalized(block)
        guard !paste.isEmpty, !code.isEmpty, hasContent(paste) else { return false }
        if paste == code { return true }
        guard paste.count >= minimumRunLines, paste.count <= code.count else { return false }
        for start in 0...(code.count - paste.count) where Array(code[start..<(start + paste.count)]) == paste { return true }
        return false
    }

    /// At least `minimumCharacters` characters that aren't spaces, or a line with a letter or a digit in it.
    static func hasContent(_ lines: [String]) -> Bool {
        lines.joined().filter { !$0.isWhitespace }.count >= minimumCharacters
            || lines.contains { $0.contains { $0.isLetter || $0.isNumber } }
    }

    static func normalized(_ text: String) -> [String] {
        CodebaseReply.normalized(text).split(separator: "\n", omittingEmptySubsequences: false)
            .map { $0.trimmingCharacters(in: .whitespaces) }
            .filter { !$0.isEmpty }
    }
}
