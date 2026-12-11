import OpenGrindDossier
import SwiftUI

/// One step of a solution read a step at a time: a system design chapter's phase, or a part of a Build chapter.
struct ChapterStep: Identifiable, Equatable {
    var number: Int
    var title: String
    /// What the number says under the pointer.
    var help: String
    /// What the full window's list says under the title: "3 hints", "O(n) time · best", "0–5 min".
    var detail: String?
    var id: Int { number }
}

/// The question (or brief) and the solution as two tabs over a practice room's reading panel, with the way to close the
/// solution. A system design room and a Build room show their solution the same way.
struct ChapterTabs: View {
    /// What the first tab is called: "Question", or "Brief" in a Build room.
    let first: String
    let readsSolution: Bool
    let select: (_ solution: Bool) -> Void
    let hide: () -> Void

    var body: some View {
        HStack(spacing: 18) {
            tab(first, on: !readsSolution) { select(false) }
            tab("Solution", on: readsSolution) { select(true) }
            Spacer()
            Button("Hide solution", action: hide)
                .buttonStyle(.opengrind(.ghost, .small))
        }
        .padding(.horizontal, 20)
        .frame(height: 40)
    }

    private func tab(_ title: String, on: Bool, action: @escaping () -> Void) -> some View {
        Button(action: action) {
            Text(title)
                .font(.ui(12.5, on ? .semibold : .medium))
                .foregroundStyle(on ? Palette.label : Palette.label3)
                .padding(.vertical, 4)
                .overlay(alignment: .bottom) { Rectangle().fill(on ? Palette.accent : .clear).frame(height: 2).offset(y: 6) }
        }
        .buttonStyle(.plain)
        .accessibilityAddTraits(on ? .isSelected : [])
    }
}

/// A solution read a step at a time, as every solution in the app is read: the step bar, one step's page or all of
/// them, and the step before and after at the foot. A room and a question's page differ only in what sits around it.
struct SolutionReader<Controls: View, Accessory: View>: View {
    let steps: [ChapterStep]
    @Binding var step: Int
    @Binding var showsAll: Bool
    /// From the panel's edge to the step bar's first number: a room's panel or a page's margin.
    var inset: CGFloat
    /// ← and → move between steps, where nothing else on screen wants them.
    var arrowKeys: Bool
    /// The page for one step, or for all of them (nil).
    let page: (_ step: Int?) -> String
    let expand: (ExpandedFigure) -> Void
    let controls: Controls
    let accessory: Accessory
    @Environment(\.colorScheme) private var colorScheme

    init(steps: [ChapterStep], step: Binding<Int>, showsAll: Binding<Bool>, inset: CGFloat = 20, arrowKeys: Bool = false,
         page: @escaping (_ step: Int?) -> String, expand: @escaping (ExpandedFigure) -> Void,
         @ViewBuilder controls: () -> Controls, @ViewBuilder accessory: () -> Accessory) {
        self.steps = steps
        _step = step
        _showsAll = showsAll
        self.inset = inset
        self.arrowKeys = arrowKeys
        self.page = page
        self.expand = expand
        self.controls = controls()
        self.accessory = accessory()
    }

    var body: some View {
        // A step that a switch of format or language took away reads as the first.
        let shown = steps.contains { $0.number == step } ? step : (steps.first?.number ?? 1)
        let current = Binding(get: { shown }, set: { step = $0 })
        VStack(spacing: 0) {
            ChapterStepBar(steps: steps, step: current, showsAll: $showsAll, inset: inset) { controls } accessory: { accessory }
            Hairline()
            SystemDesignPageView(html: page(showsAll ? nil : shown), dark: colorScheme == .dark, onExpand: expand)
                .frame(maxWidth: .infinity, maxHeight: .infinity)
            if !showsAll { ChapterStepFooter(steps: steps, step: current, inset: inset, arrowKeys: arrowKeys) }
        }
    }
}

extension SolutionReader where Controls == EmptyView, Accessory == EmptyView {
    init(steps: [ChapterStep], step: Binding<Int>, showsAll: Binding<Bool>, inset: CGFloat = 20,
         page: @escaping (_ step: Int?) -> String, expand: @escaping (ExpandedFigure) -> Void) {
        self.init(steps: steps, step: step, showsAll: showsAll, inset: inset, page: page, expand: expand) { EmptyView() } accessory: { EmptyView() }
    }
}

extension SystemDesignChapterHTML {
    /// The five phases, as the step bar names them.
    var readerSteps: [ChapterStep] {
        steps.map { ChapterStep(number: $0.step, title: $0.title, help: "\($0.title) · \($0.minutes)", detail: $0.minutes) }
    }
}

/// The steps as numbers, what the current one is called, and the switch between one and all. `controls` sit before Show all
/// (a code language's switch); `accessory` after it, at the end of the row (the switch to and from the whole window).
struct ChapterStepBar<Controls: View, Accessory: View>: View {
    let steps: [ChapterStep]
    @Binding var step: Int
    @Binding var showsAll: Bool
    var inset: CGFloat = 20
    @ViewBuilder var controls: Controls
    @ViewBuilder var accessory: Accessory

    var body: some View {
        HStack(spacing: 6) {
            ForEach(steps) { item in
                let on = !showsAll && step == item.number
                Button {
                    showsAll = false
                    step = item.number
                } label: {
                    Text("\(item.number)")
                        .font(.mono(12, .semibold))
                        .foregroundStyle(on ? Palette.onAccent : Palette.label2)
                        .frame(width: 28, height: 26)
                        .background(on ? Palette.accent : Palette.raised, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
                        .overlay(RoundedRectangle(cornerRadius: 7, style: .continuous).strokeBorder(on ? .clear : Palette.line, lineWidth: 1))
                        .contentShape(Rectangle())
                }
                .buttonStyle(.plain)
                .help(item.help)
                .accessibilityLabel("Step \(item.number), \(item.title)")
                .accessibilityAddTraits(on ? .isSelected : [])
            }
            if !showsAll, let current = steps.first(where: { $0.number == step }) {
                Text(current.title)
                    .font(.ui(12.5, .semibold))
                    .foregroundStyle(Palette.label)
                    .lineLimit(1)
                    .padding(.leading, 8)
            }
            Spacer(minLength: 8)
            HStack(spacing: 10) { controls }
                .fixedSize()
            Button(showsAll ? "One at a time" : "Show all") { showsAll.toggle() }
                .buttonStyle(.opengrind(.ghost, .small))
                .fixedSize()
            accessory
        }
        .padding(.horizontal, inset)
        .frame(height: 46)
    }
}

/// The step before and the step after, at the foot of the page.
struct ChapterStepFooter: View {
    let steps: [ChapterStep]
    @Binding var step: Int
    var inset: CGFloat = 20
    var arrowKeys = false

    var body: some View {
        let previous = steps.first { $0.number == step - 1 }
        let next = steps.first { $0.number == step + 1 }
        VStack(spacing: 0) {
            Hairline()
            HStack {
                if let previous {
                    Button { step = previous.number } label: {
                        HStack(spacing: 5) { Image(systemName: "chevron.left").font(.ui(10, .bold)); Text(previous.title).lineLimit(1) }
                    }
                    .buttonStyle(.opengrind(.ghost, .small))
                    .keyboardShortcut(arrowKeys ? KeyboardShortcut(.leftArrow, modifiers: []) : nil)
                    .help(arrowKeys ? "\(previous.title) (←)" : previous.title)
                }
                Spacer()
                if let next {
                    Button { step = next.number } label: {
                        HStack(spacing: 5) { Text(next.title).lineLimit(1); Image(systemName: "chevron.right").font(.ui(10, .bold)) }
                    }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .keyboardShortcut(arrowKeys ? KeyboardShortcut(.rightArrow, modifiers: []) : nil)
                    .help(arrowKeys ? "\(next.title) (→)" : next.title)
                }
            }
            .padding(.horizontal, inset)
            .frame(height: 46)
        }
    }
}

/// The foot of the question: "Draw it first, then compare." with Show solution, and Ask Sam where the question
/// has a teacher to call in. Either may be left out; with neither there is no foot.
struct ChapterShowSolutionFooter: View {
    let line: String
    var disabled = false
    var help: (() -> Void)?
    var show: (() -> Void)?

    var body: some View {
        VStack(spacing: 0) {
            Hairline()
            HStack(spacing: 12) {
                Text(line).font(.ui(12.5)).foregroundStyle(Palette.label2)
                Spacer()
                if let help {
                    AskTeacherButton(action: help)
                }
                if let show {
                    Button("Show solution", action: show)
                        .buttonStyle(.opengrind(.secondary, .medium))
                        .disabled(disabled)
                }
            }
            .padding(.horizontal, 20)
            .frame(height: 54)
        }
    }
}
