import AppKit
import OpenGrindCore
import SwiftUI

/// The dossier, read-only, for anyone curious. Behind a button because it spoils the problem.
/// It opens with the statement as the candidate sees it, figures included.
///
/// Laid out by section, not shown as JSON: the hidden tests hold arrays of up to 20,000 values,
/// and the pretty-printed JSON (one value a line) made a text ~1.3 million points tall that
/// AppKit drew blank. Long test values are cut to a preview with their size; Copy all keeps the
/// whole file a click away.
struct DossierInspector: View {
    let dossier: ProblemDossier
    @Environment(\.dismiss) private var dismiss
    @State private var copied = false

    var body: some View {
        VStack(spacing: 0) {
            SheetHeader(title: dossier.title, subtitle: "The interviewer's notes: solutions, hints, tests. Spoilers.") {
                Button(copied ? "Copied" : "Copy all") { copyJSON() }
                    .buttonStyle(.secondary)
                Button("Done") { dismiss() }
                    .buttonStyle(.primary)
                    .keyboardShortcut(.defaultAction)
            }
            Hairline()
            ScrollView {
                LazyVStack(alignment: .leading, spacing: 28) {
                    statement
                    solutions
                    wrongApproaches
                    hints
                    clarifications
                    followUps
                    tests
                    timePlan
                    rubric
                    words
                    if !dossier.interviewerNotes.isBlank {
                        Group_(title: "Interviewer notes") { Prose(dossier.interviewerNotes) }
                    }
                }
                .padding(24)
                .frame(maxWidth: .infinity, alignment: .leading)
            }
            .background(Palette.sunken)
        }
        .background(Palette.panel)
        .frame(minWidth: 680, idealWidth: 780, minHeight: 520, idealHeight: 680)
    }

    // MARK: - Sections

    /// What the candidate sees, drawn as the room draws it (figures included).
    private var statement: some View {
        Group_(title: "Statement") {
            Card { StatementView(content: StatementContent(dossier)).environment(\.statementSize, .reading) }
        }
    }

    private var solutions: some View {
        Group_(title: "Solutions", count: dossier.solutionLadder.count) {
            ForEach(dossier.solutionLadder) { step in
                Card {
                    HStack(spacing: 8) {
                        Text(step.name).font(.ui(14, .semibold)).foregroundStyle(Palette.label)
                        if step.optimal { Badge(text: "Optimal", color: Palette.positive, fill: Palette.positiveFill) }
                        Spacer(minLength: 8)
                        Text("\(step.timeComplexity) time · \(step.spaceComplexity) space")
                            .font(.mono(11.5)).foregroundStyle(Palette.label2)
                    }
                    Prose(step.idea)
                    Labelled("Key insight", step.keyInsight)
                    if !step.commonBugs.isEmpty { Bullets(title: "Common bugs", items: step.commonBugs) }
                    if let code = step.referencePython, !code.isBlank { DossierCode(code) }
                }
            }
        }
    }

    private var wrongApproaches: some View {
        Group_(title: "Wrong approaches", count: dossier.wrongApproaches.count) {
            ForEach(dossier.wrongApproaches) { wrong in
                Card {
                    Text(wrong.idea).font(.ui(13.5, .semibold)).foregroundStyle(Palette.label)
                    Labelled("Why it fails", wrong.whyWrong)
                    Labelled("Counterexample", wrong.counterexample, mono: true)
                    Labelled("Probe", wrong.probe)
                }
            }
        }
    }

    private var hints: some View {
        Group_(title: "Hints", count: dossier.hints.count) {
            ForEach(Array(dossier.hints.enumerated()), id: \.offset) { _, hint in
                Card {
                    HStack(spacing: 8) {
                        Badge(text: "Level \(hint.level)", color: Palette.accentText, fill: Palette.accentTint)
                        if !hint.when.isBlank {
                            Text(hint.when).font(.ui(12)).foregroundStyle(Palette.label2)
                        }
                    }
                    Prose(hint.text)
                }
            }
        }
    }

    private var clarifications: some View {
        Group_(title: "Clarifications", count: dossier.clarifications.count) {
            ForEach(Array(dossier.clarifications.enumerated()), id: \.offset) { _, item in
                Card {
                    HStack(alignment: .firstTextBaseline, spacing: 8) {
                        Text(item.question).font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                        if item.volunteer { Badge(text: "Volunteered", color: Palette.label2, fill: Palette.fill) }
                    }
                    Prose(item.answer)
                }
            }
        }
    }

    private var followUps: some View {
        Group_(title: "Follow-ups", count: dossier.followUps.count) {
            ForEach(Array(dossier.followUps.enumerated()), id: \.offset) { _, item in
                Card {
                    Text(item.question).font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                    Prose(item.goodAnswer)
                }
            }
        }
    }

    private var tests: some View {
        let visible = dossier.tests.filter(\.visible).count
        let byCategory = [TestCase.Category.basic, .edge, .large].compactMap { category -> String? in
            let n = dossier.tests.filter { $0.category == category }.count
            return n == 0 ? nil : "\(n) \(category.rawValue)"
        }
        return Group_(title: "Tests", count: dossier.tests.count) {
            Text("\(visible) shown to you, \(dossier.tests.count - visible) hidden · \(byCategory.joined(separator: ", "))")
                .font(.ui(12)).foregroundStyle(Palette.label2)
            Card(spacing: 0) {
                ForEach(Array(dossier.tests.enumerated()), id: \.offset) { index, test in
                    if index > 0 { Hairline().padding(.vertical, 8) }
                    TestRow(test: test)
                }
            }
        }
    }

    private var timePlan: some View {
        let plan = dossier.timePlan
        let rows: [(String, Double)] = [
            ("Intro", plan.intro), ("Clarify", plan.clarify), ("Approach", plan.approach), ("Coding", plan.coding),
            ("Testing", plan.testing), ("Follow-ups", plan.followUps), ("Wrap-up", plan.wrapUp),
        ]
        return Group_(title: "Time plan, 45 minutes") {
            Card {
                ForEach(rows, id: \.0) { name, minutes in
                    HStack {
                        Text(name).font(.ui(12.5)).foregroundStyle(Palette.label)
                        Spacer()
                        Text(Self.minutes(minutes)).font(.mono(12)).foregroundStyle(Palette.label2)
                    }
                }
            }
        }
    }

    private var rubric: some View {
        Group_(title: "Rubric", count: dossier.rubric.count) {
            ForEach(Array(dossier.rubric.enumerated()), id: \.offset) { _, item in
                Card {
                    Text(Format.rubricDimension(item.dimension)).font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                    Labelled("Strong", item.strong)
                    Labelled("Weak", item.weak)
                }
            }
        }
    }

    @ViewBuilder private var words: some View {
        if !dossier.neverReveal.isEmpty {
            Group_(title: "Never said before its hint", count: dossier.neverReveal.count) { Tags(items: dossier.neverReveal) }
        }
        if !dossier.vocabulary.isEmpty {
            Group_(title: "Vocabulary", count: dossier.vocabulary.count) { Tags(items: dossier.vocabulary) }
        }
    }

    // MARK: - Helpers

    private func copyJSON() {
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
        guard let data = try? encoder.encode(dossier) else { return }
        NSPasteboard.general.clearContents()
        NSPasteboard.general.setString(String(decoding: data, as: UTF8.self), forType: .string)
        copied = true
    }

    static func minutes(_ value: Double) -> String {
        value == value.rounded() ? "\(Int(value)) min" : String(format: "%.1f min", value)
    }
}

// MARK: - Test values

/// A test's arguments and expected value as one line each, long arrays and strings cut to a
/// preview with their size.
struct TestRow: View {
    let test: TestCase

    var body: some View {
        VStack(alignment: .leading, spacing: 4) {
            HStack(spacing: 8) {
                Text(test.id).font(.mono(11.5, .medium)).foregroundStyle(Palette.label)
                Badge(text: test.visible ? "Example" : "Hidden", color: Palette.label2, fill: Palette.fill)
                Badge(text: test.category.rawValue.capitalized, color: Palette.label2, fill: Palette.fill)
                if let note = test.note, !note.isBlank {
                    Text(note).font(.ui(11.5)).foregroundStyle(Palette.label3).lineLimit(1)
                }
            }
            Text("in   " + test.args.map { TestValuePreview.text($0) }.joined(separator: ", "))
                .font(.mono(11.5)).foregroundStyle(Palette.label2).lineLimit(2).textSelection(.enabled)
            Text("out  " + TestValuePreview.text(test.expected))
                .font(.mono(11.5)).foregroundStyle(Palette.label2).lineLimit(2).textSelection(.enabled)
        }
    }
}

enum TestValuePreview {
    /// At most this many items of an array are written out.
    static let items = 8
    /// Strings longer than this are cut.
    static let characters = 60
    /// The whole preview is cut here: nested arrays of 8 items each (a quad tree, a nested list) would
    /// otherwise multiply to tens of thousands of characters.
    static let total = 400

    static func text(_ value: JSONValue) -> String {
        let whole = write(value)
        return whole.count > total ? String(whole.prefix(total)) + "…" : whole
    }

    private static func write(_ value: JSONValue) -> String {
        switch value {
        case .array(let values):
            guard values.count > items else { return "[" + values.map(write).joined(separator: ", ") + "]" }
            let head = values.prefix(items).map(write).joined(separator: ", ")
            return "[\(head), …] (\(values.count.formatted()) values)"
        case .string(let string):
            guard string.count > characters else { return value.compactText }
            return "\"\(string.prefix(characters))…\" (\(string.count.formatted()) characters)"
        case .object(let fields):
            let inner = fields.keys.sorted().prefix(items).map { "\($0): \(write(fields[$0]!))" }.joined(separator: ", ")
            return "{" + inner + (fields.count > items ? ", …" : "") + "}"
        default:
            return value.compactText
        }
    }
}

// MARK: - Building blocks

private extension String {
    var isBlank: Bool { trimmingCharacters(in: .whitespacesAndNewlines).isEmpty }
}

/// A titled group of cards. (Named with a trailing underscore to stay clear of SwiftUI's `Group`.)
private struct Group_<Content: View>: View {
    let title: String
    var count: Int?
    @ViewBuilder var content: Content

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            HStack(spacing: 6) {
                SectionLabel(title)
                if let count { Text("\(count)").font(.mono(10.5)).foregroundStyle(Palette.label3) }
            }
            content
        }
    }
}

private struct Card<Content: View>: View {
    var spacing: CGFloat = 8
    @ViewBuilder var content: Content

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        VStack(alignment: .leading, spacing: spacing) { content }
            .padding(14)
            .frame(maxWidth: .infinity, alignment: .leading)
            .background(Palette.card, in: shape)
            .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
    }
}

private struct Prose: View {
    let text: String
    init(_ text: String) { self.text = text }

    var body: some View {
        Text(text)
            .font(.ui(12.5))
            .foregroundStyle(Palette.label)
            .lineSpacing(2)
            .fixedSize(horizontal: false, vertical: true)
            .textSelection(.enabled)
    }
}

private struct Labelled: View {
    let label: String
    let text: String
    var mono = false

    init(_ label: String, _ text: String, mono: Bool = false) {
        self.label = label
        self.text = text
        self.mono = mono
    }

    var body: some View {
        if !text.isBlank {
            VStack(alignment: .leading, spacing: 2) {
                Text(label).font(.ui(11, .semibold)).foregroundStyle(Palette.label3)
                Text(text)
                    .font(mono ? .mono(12) : .ui(12.5))
                    .foregroundStyle(Palette.label)
                    .lineSpacing(2)
                    .fixedSize(horizontal: false, vertical: true)
                    .textSelection(.enabled)
            }
        }
    }
}

private struct Bullets: View {
    let title: String
    let items: [String]

    var body: some View {
        VStack(alignment: .leading, spacing: 3) {
            Text(title).font(.ui(11, .semibold)).foregroundStyle(Palette.label3)
            ForEach(Array(items.enumerated()), id: \.offset) { _, item in
                HStack(alignment: .firstTextBaseline, spacing: 6) {
                    Text("•").foregroundStyle(Palette.glyph3)
                    Text(item).font(.ui(12.5)).foregroundStyle(Palette.label).fixedSize(horizontal: false, vertical: true)
                }
            }
        }
    }
}

private struct DossierCode: View {
    let code: String
    init(_ code: String) { self.code = code }

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        Text(code.trimmingCharacters(in: .newlines))
            .font(.mono(11.5))
            .foregroundStyle(Palette.label)
            .lineSpacing(2)
            .textSelection(.enabled)
            .fixedSize(horizontal: false, vertical: true)
            .padding(12)
            .frame(maxWidth: .infinity, alignment: .leading)
            .background(Palette.sunken, in: shape)
            .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
    }
}

private struct Badge: View {
    let text: String
    let color: Color
    let fill: Color

    var body: some View {
        Text(text)
            .font(.ui(10.5, .semibold))
            .foregroundStyle(color)
            .padding(.horizontal, 6)
            .padding(.vertical, 2)
            .background(fill, in: RoundedRectangle(cornerRadius: 4, style: .continuous))
    }
}

private struct Tags: View {
    let items: [String]

    var body: some View {
        FlowLayout(spacing: 6) {
            ForEach(Array(items.enumerated()), id: \.offset) { _, item in
                Text(item)
                    .font(.ui(12))
                    .foregroundStyle(Palette.label)
                    .padding(.horizontal, 8)
                    .padding(.vertical, 3)
                    .background(Palette.card, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 6, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            }
        }
    }
}

/// Wraps its children onto as many rows as the width needs.
private struct FlowLayout: Layout {
    var spacing: CGFloat

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        let width = proposal.width ?? .infinity
        var x: CGFloat = 0, y: CGFloat = 0, rowHeight: CGFloat = 0, widest: CGFloat = 0
        for subview in subviews {
            let size = subview.sizeThatFits(.unspecified)
            if x > 0, x + size.width > width {
                y += rowHeight + spacing
                x = 0
                rowHeight = 0
            }
            x += size.width + spacing
            widest = max(widest, x - spacing)
            rowHeight = max(rowHeight, size.height)
        }
        return CGSize(width: proposal.width ?? widest, height: y + rowHeight)
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        var x = bounds.minX, y = bounds.minY, rowHeight: CGFloat = 0
        for subview in subviews {
            let size = subview.sizeThatFits(.unspecified)
            if x > bounds.minX, x + size.width > bounds.maxX {
                y += rowHeight + spacing
                x = bounds.minX
                rowHeight = 0
            }
            subview.place(at: CGPoint(x: x, y: y), proposal: ProposedViewSize(size))
            x += size.width + spacing
            rowHeight = max(rowHeight, size.height)
        }
    }
}
