import AppKit
import OpenGrindCore
import SwiftUI

/// "What you changed": the work of a session that spans files, as the files it changed with their lines added
/// and removed as a bar, each opening to its diff against the start when clicked. Lines that came from the assistant's pastes carry With AI's violet.
/// The files left as they were are counted, not listed.
struct WhatYouChanged: View {
    let changes: ProjectChanges
    var language: String = ""
    /// Says how the assistant's lines are marked; only a With AI round has any.
    var withAI = false
    /// Every file starts closed: the bars give the shape of the work, and a click opens its diff.
    @State private var open: Set<String> = []

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            HStack(alignment: .firstTextBaseline, spacing: 12) {
                SectionLabel("What you changed").fixedSize()
                Text(summary).font(.ui(12.5)).foregroundStyle(Palette.label2)
            }
            if changes.files.isEmpty {
                Text("Every file is as it was at the start.").font(.ui(13)).foregroundStyle(Palette.label2)
            } else {
                VStack(spacing: 0) {
                    ForEach(Array(changes.files.enumerated()), id: \.element.id) { index, file in
                        if index > 0 { Hairline() }
                        FileRow(file: file, isOpen: open.contains(file.path), language: language) {
                            withAnimation(.spring(duration: 0.3, bounce: 0.05)) {
                                if open.contains(file.path) { open.remove(file.path) } else { open.insert(file.path) }
                            }
                        }
                    }
                }
                .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                if withAI, changes.fromAssistant > 0 {
                    HStack(spacing: 6) {
                        RoundedRectangle(cornerRadius: 2).fill(Palette.violetFill).frame(width: 12, height: 10)
                            .overlay(RoundedRectangle(cornerRadius: 2).strokeBorder(Palette.violet.opacity(0.6), lineWidth: 1))
                        Text("Lines that match the assistant's code you pasted").font(.ui(11.5)).foregroundStyle(Palette.label3)
                    }
                }
            }
        }
    }

    private var summary: String {
        var parts = ["\(changes.files.count) file\(changes.files.count == 1 ? "" : "s") changed", "+\(changes.added) −\(changes.removed)"]
        if withAI, changes.fromAssistant > 0 { parts.append("\(changes.fromAssistant) of the added lines match the assistant's code") }
        if changes.unchanged > 0 { parts.append("\(changes.unchanged) left as they were") }
        return parts.joined(separator: " · ")
    }
}

private struct FileRow: View {
    let file: ProjectChanges.File
    let isOpen: Bool
    let language: String
    let toggle: () -> Void
    @State private var hovering = false

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Button(action: toggle) {
                HStack(spacing: 10) {
                    Image(systemName: "chevron.right")
                        .font(.ui(9.5, .bold))
                        .foregroundStyle(Palette.label3)
                        .rotationEffect(.degrees(isOpen ? 90 : 0))
                    Text(file.path).font(.mono(12.5, .medium)).foregroundStyle(Palette.label).lineLimit(1).truncationMode(.middle)
                    if file.status != .changed {
                        Text(file.status == .added ? "new" : "deleted").font(.ui(11)).foregroundStyle(Palette.label3)
                    }
                    Spacer(minLength: 12)
                    if file.compared {
                        ChangeBar(file: file)
                        Text("\(Text("+\(file.added)").foregroundStyle(Palette.positive)) \(Text("−\(file.removed)").foregroundStyle(Palette.negative))")
                            .font(.mono(11.5, .semibold))
                            .frame(minWidth: 70, alignment: .trailing)
                    } else {
                        Text("too large to compare").font(.ui(11.5)).foregroundStyle(Palette.label3)
                    }
                }
                .padding(.horizontal, 14)
                .frame(height: 38)
                .background(hovering ? Palette.fill2 : .clear)
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .onHover { hovering = $0 }
            .accessibilityLabel(file.compared ? "\(file.path), \(file.added) added, \(file.removed) removed" : "\(file.path), too large to compare line by line")
            .accessibilityHint(isOpen ? "Hides the changes" : "Shows the changes")
            if isOpen {
                DiffView(file: file, language: language.isEmpty ? (file.path as NSString).pathExtension : language)
                    .padding(.horizontal, 10)
                    .padding(.bottom, 10)
                    .transition(.opacity)
            }
        }
    }
}

/// One bar split in proportion: violet for the assistant's share of the added lines, green for the rest added, red for
/// removed, as a diff's summary reads at a glance.
struct ChangeBar: View {
    let file: ProjectChanges.File
    static let width: CGFloat = 120

    /// The three parts' shares of the bar, adding up to 1 (0 each when nothing changed). A side that changed keeps at least a
    /// sliver: +1000 −1 still shows something was removed.
    static func shares(added: Int, removed: Int, fromAssistant: Int) -> (assistant: Double, added: Double, removed: Double) {
        guard added + removed > 0 else { return (0, 0, 0) }
        let least = 0.06
        var red = Double(removed) / Double(added + removed)
        if removed > 0, added > 0 { red = min(max(red, least), 1 - least) }
        let green = 1 - red
        let violet = added == 0 ? 0 : green * min(1, Double(fromAssistant) / Double(added))
        return (violet, green - violet, red)
    }

    var body: some View {
        let s = Self.shares(added: file.added, removed: file.removed, fromAssistant: file.fromAssistant)
        HStack(spacing: 0) {
            Rectangle().fill(Palette.violet).frame(width: Self.width * s.assistant)
            Rectangle().fill(Palette.positive).frame(width: Self.width * s.added)
            Rectangle().fill(Palette.negative).frame(width: Self.width * s.removed)
        }
        .frame(width: Self.width, height: 7, alignment: .leading)
        .background(Palette.fillStrong)
        .clipShape(RoundedRectangle(cornerRadius: 3.5, style: .continuous))
        .accessibilityHidden(true)
    }
}

/// A file's changed parts with a few lines around each, as in a diff: removed lines red, added green or the assistant's violet,
/// with the old and new line numbers in the margin and how many unchanged lines lie between. The parts and their colours are
/// worked out once, off the main thread, and the rows drawn as they scroll in; a long diff shows its first rows and a button.
private struct DiffView: View {
    let file: ProjectChanges.File
    let language: String
    @State private var items: [DiffItem]?
    @State private var showAll = false

    /// Rows drawn before "Show all".
    static let rowsShown = 400

    var body: some View {
        Group {
            if !file.compared {
                Text("This file is too large to compare line by line: \(file.removed) lines at the start, \(file.added) at the end.")
                    .font(.ui(12.5)).foregroundStyle(Palette.label2)
                    .padding(12)
                    .frame(maxWidth: .infinity, alignment: .leading)
            } else if let items {
                LazyVStack(alignment: .leading, spacing: 0) {
                    ForEach(showAll ? items : Array(items.prefix(Self.rowsShown))) { item in
                        switch item.kind {
                        case .gap(let count): gap(count)
                        case .line(let line, let text): row(line, text)
                        }
                    }
                    if !showAll, items.count > Self.rowsShown {
                        Button("Show all \(items.count) lines") { showAll = true }
                            .buttonStyle(.opengrind(.ghost, .small))
                            .padding(.leading, 84)
                            .padding(.vertical, 6)
                    }
                }
                .padding(.vertical, 6)
            } else {
                LoadingSkeleton(shape: .text, inset: false).frame(height: 70, alignment: .top).padding(12)
            }
        }
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .textSelection(.enabled)
        .task(id: file.path) {
            guard file.compared, items == nil else { return }
            let (file, language) = (file, language)
            items = await Task.detached { DiffItem.items(file, language: language) }.value
        }
    }

    private func gap(_ count: Int) -> some View {
        Text("\(count) unchanged line\(count == 1 ? "" : "s")")
            .font(.ui(11))
            .foregroundStyle(Palette.label3)
            .padding(.leading, 84)
            .frame(maxWidth: .infinity, minHeight: 22, alignment: .leading)
            .background(Palette.fill2)
    }

    private func row(_ line: LineDiff.Line, _ text: AttributedString) -> some View {
        let fill: Color = switch line.kind {
        case .same: .clear
        case .removed: Palette.negativeFill
        case .added: line.fromAssistant ? Palette.violetFill : Palette.positiveFill
        }
        let mark: String = switch line.kind { case .same: " "; case .removed: "−"; case .added: "+" }
        let markColour: Color = line.kind == .removed ? Palette.negative : line.fromAssistant ? Palette.violet : Palette.positive
        return HStack(alignment: .firstTextBaseline, spacing: 0) {
            Text(line.old.map(String.init) ?? "").frame(width: 34, alignment: .trailing)
            Text(line.new.map(String.init) ?? "").frame(width: 34, alignment: .trailing)
            Text(mark).foregroundStyle(markColour).frame(width: 16)
            Text(text)
                .fixedSize(horizontal: false, vertical: true)
                .frame(maxWidth: .infinity, alignment: .leading)
        }
        .font(.mono(12))
        .foregroundStyle(Palette.label3)
        .padding(.vertical, 1.5)
        .padding(.trailing, 10)
        .background(fill)
        .help(line.fromAssistant ? "Matches a line of the assistant's code you pasted" : "")
        .accessibilityLabel("\(line.kind == .removed ? "Removed" : line.kind == .added ? "Added" : "Line") \(line.new ?? line.old ?? 0): \(line.text)")
    }
}

/// One row of a drawn diff: a band of left-out lines, or a line with its colours.
struct DiffItem: Identifiable, Sendable {
    enum Kind: Sendable { case gap(Int), line(LineDiff.Line, AttributedString) }
    var id: Int
    var kind: Kind

    /// A file's hunks as rows. Each hunk is coloured as one text, so a comment or a docstring over several lines reads as one.
    static func items(_ file: ProjectChanges.File, language: String) -> [DiffItem] {
        var out: [DiffItem] = []
        func add(_ kind: Kind) { out.append(DiffItem(id: out.count, kind: kind)) }
        for hunk in file.hunks() {
            if hunk.skippedBefore > 0 { add(.gap(hunk.skippedBefore)) }
            let coloured = CodeColours.lines(hunk.lines.map(\.text), language: language)
            for (line, text) in zip(hunk.lines, coloured) { add(.line(line, text)) }
            if hunk.skippedAfter > 0 { add(.gap(hunk.skippedAfter)) }
        }
        return out
    }
}

extension CodeColours {
    /// Lines coloured as one text and given back one by one, so a comment or string over several lines is coloured throughout.
    static func lines(_ lines: [String], language: String) -> [AttributedString] {
        let whole = attributed(lines.joined(separator: "\n"), language: language)
        var out: [AttributedString] = []
        var start = whole.startIndex
        for index in whole.characters.indices where whole.characters[index] == "\n" {
            out.append(AttributedString(whole[start..<index]))
            start = whole.characters.index(after: index)
        }
        out.append(AttributedString(whole[start..<whole.endIndex]))
        // Never fewer than the lines given (a language that drops a character would be a bug, not a reason to lose rows).
        return out.count == lines.count ? out.map { $0.characters.isEmpty ? AttributedString(" ") : $0 } : lines.map { AttributedString($0.isEmpty ? " " : $0) }
    }

    /// Code in the editor's colours as text for SwiftUI: the same marks `html(_:language:)` gives a page, as colours.
    static func attributed(_ code: String, language: String) -> AttributedString {
        guard knows(language) else { return AttributedString(code) }
        let html = html(code, language: language)
        var out = AttributedString()
        var current: Color?
        var bold = false
        var index = html.startIndex
        var run = ""
        func flush() {
            guard !run.isEmpty else { return }
            var piece = AttributedString(run)
            if let current { piece.foregroundColor = current }
            if bold { piece.inlinePresentationIntent = .stronglyEmphasized }
            out += piece
            run = ""
        }
        while index < html.endIndex {
            let rest = html[index...]
            if rest.hasPrefix("<span class=\"tok-"), let close = rest.firstIndex(of: ">") {
                flush()
                let kind = rest[rest.index(rest.startIndex, offsetBy: 17)..<rest.index(before: close)]
                current = Palette.code(String(kind))
                bold = kind == "k"
                index = html.index(after: close)
            } else if rest.hasPrefix("</span>") {
                flush()
                current = nil
                bold = false
                index = html.index(index, offsetBy: 7)
            } else if rest.hasPrefix("&"), let semi = rest.firstIndex(of: ";"), rest.distance(from: rest.startIndex, to: semi) <= 6 {
                switch rest[rest.startIndex...semi] {
                case "&amp;": run += "&"
                case "&lt;": run += "<"
                case "&gt;": run += ">"
                case "&quot;": run += "\""
                case "&#39;": run += "'"
                default: run += String(rest[rest.startIndex...semi])
                }
                index = html.index(after: semi)
            } else {
                run.append(html[index])
                index = html.index(after: index)
            }
        }
        flush()
        return out
    }
}

extension Palette {
    /// The editor's token colours (`CodeColours.css`), light and dark.
    static func code(_ kind: String) -> Color? {
        switch kind {
        case "k": Color(light: 0x6A3FD8, dark: 0xB3A8FF)
        case "s", "n": Color(light: 0xA6470F, dark: 0xF0A868)
        case "c": Color(light: 0x6E7384, dark: 0x7F8396)
        case "t": Color(light: 0x9C3584, dark: 0xF08BD0)
        case "f": Color(light: 0x0B7FA8, dark: 0x5CC8F2)
        case "p": Color(light: 0x7A5200, dark: 0xF2B65A)
        default: nil
        }
    }
}
