import AppKit
import OpenGrindCore
import OpenGrindSession
import SwiftUI

// A Learn session's page: no signal and no score anywhere, it is a study note. At the top the
// pattern, the key insight and one line on how it went, and up to three next steps; then the lesson as a timeline and its steps
// as small boards; then how it works and the wrong turns, each longer text folded under what it explains.

/// The top of the summary: the pattern in large type where an interview's verdict goes, the key insight beside it with the
/// headline's first sentence under it, and the first three next steps as numbered cards, as the Codebase review shows its
/// "next time" points.
struct LearnSummaryTop: View {
    let summary: LearnSummary
    let actions: ReportActions
    @State private var width: CGFloat = 0

    var body: some View {
        VStack(alignment: .leading, spacing: 18) {
            let stacked = width < 820
            let layout = stacked ? AnyLayout(VStackLayout(alignment: .leading, spacing: 14)) : AnyLayout(HStackLayout(alignment: .top, spacing: 40))
            layout {
                VStack(alignment: .leading, spacing: 0) {
                    SectionLabel("The pattern")
                    Text(summary.pattern.name.isEmpty ? "Learned" : summary.pattern.name)
                        .display(34, .bold)
                        .foregroundStyle(Palette.label)
                        .fixedSize(horizontal: false, vertical: true)
                        .padding(.top, 6)
                    if !summary.pattern.explanation.isEmpty {
                        FoldedText(text: summary.pattern.explanation, lines: 2, size: 12.5)
                            .padding(.top, 8)
                    }
                }
                .frame(maxWidth: stacked ? Metrics.readingWidth : 340, alignment: .leading)
                if !summary.keyInsight.isEmpty || !summary.headline.isEmpty {
                    VStack(alignment: .leading, spacing: 12) {
                        // The one thing to remember, above the fold beside the pattern it belongs to.
                        if !summary.keyInsight.isEmpty { KeyInsightCard(text: summary.keyInsight) }
                        if !summary.headline.isEmpty {
                            VStack(alignment: .leading, spacing: 6) {
                                let first = CodebaseAttemptReview.firstSentence(summary.headline)
                                Text(first)
                                    .font(.ui(15, .medium))
                                    .lineSpacing(3)
                                    .foregroundStyle(Palette.label)
                                    .textSelection(.enabled)
                                    .fixedSize(horizontal: false, vertical: true)
                                let rest = summary.headline.trimmingCharacters(in: .whitespacesAndNewlines).dropFirst(first.count)
                                    .trimmingCharacters(in: .whitespacesAndNewlines)
                                if !rest.isEmpty { FoldedText(text: rest, lines: 1, size: 13) }
                            }
                        }
                    }
                    .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                }
            }
            if summary.nextSteps.isEmpty {
                Text("Practice it again in a day or two, then try it as an interview.")
                    .font(.ui(13))
                    .foregroundStyle(Palette.label2)
            } else {
                let shown = Array(summary.nextSteps.prefix(3))
                let columns = width >= 640 ? AnyLayout(EqualColumns(count: shown.count, spacing: 12)) : AnyLayout(VStackLayout(alignment: .leading, spacing: 10))
                columns {
                    ForEach(Array(shown.enumerated()), id: \.offset) { index, step in
                        NextTimeCard(number: index + 1, text: step.text, eyebrow: NextStepWords.eyebrow(step)) {
                            NextStepButton(step: step, actions: actions)
                        }
                    }
                }
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
    }
}

/// A step's button, the same ones as the action bar: practise and interview steps have one.
private struct NextStepButton: View {
    let step: LearnSummary.NextStep
    let actions: ReportActions

    var body: some View {
        if step.kind == .practise, let practise = actions.practiseAgain {
            SessionKindButton(kind: .practice, action: practise).padding(.top, 2)
        } else if step.kind == .interview, let interview = actions.interviewOnThis {
            SessionKindButton(kind: .interview, action: interview).padding(.top, 2)
        }
    }
}

/// The lesson's stages as small boards, each as it stood when its stage ended, with the numbers of the wrong turns made in it.
/// A click opens the step larger.
struct LearnStepBoards: View {
    let steps: [LearnStep]
    /// Each step's picture, decoded once, by the step's id.
    let images: [String: NSImage]
    let mistakes: [LearnSummary.Mistake]
    /// The step opened larger.
    @State private var open: LearnStep?

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            SectionLabel("The board, step by step")
            // As many columns as fit, stretched to the page's edge so the row ends where the page does.
            LazyVGrid(columns: [GridItem(.adaptive(minimum: 170), spacing: 12, alignment: .top)], alignment: .leading, spacing: 12) {
                ForEach(steps) { step in
                    Button { open = step } label: { StepThumbnail(step: step, image: images[step.id]) }
                        .buttonStyle(.plain)
                        .disabled(!step.hasPicture)
                        .help(step.hasPicture ? "Show the board as \(step.title) ended" : "Nothing on the board yet")
                        .accessibilityLabel(StepThumbnail.spoken(step))
                        .accessibilityHint(step.hasPicture ? "Opens this board larger" : "")
                }
            }
        }
        .sheet(item: $open) { step in
            StepBoardSheet(step: step, mistakes: mistakes)
        }
        // The report-look tour opens the first step with a wrong turn, to photograph the sheet, and closes it again.
        .onReceive(NotificationCenter.default.publisher(for: Self.tourOpen)) { note in
            open = (note.object as? Bool) == true ? steps.first { $0.hasPicture && !$0.pins.isEmpty } ?? steps.first(where: \.hasPicture) : nil
        }
    }

    static let tourOpen = Notification.Name("OpenGrind.learnStepBoards.tourOpen")
}

extension LearnStep {
    var hasPicture: Bool { if case .picture = board { true } else { false } }
}

/// A step's board on white, as every board picture is shown, its stage and time under it.
private struct StepThumbnail: View {
    let step: LearnStep
    let image: NSImage?
    @State private var hovered = false

    static func spoken(_ step: LearnStep) -> String {
        var words = "\(step.title), \(Format.clock(step.start)) to \(Format.clock(step.end))"
        switch step.board {
        case .none: words += ", nothing drawn yet"
        case .cleared: words += ", the board was cleared"
        case .picture(_, let unchanged): if unchanged { words += ", the board didn't change" }
        }
        if !step.pins.isEmpty { words += ", wrong turn \(step.pins.map { "\($0.number)" }.joined(separator: " and "))" }
        return words
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            ZStack(alignment: .topTrailing) {
                picture
                    .frame(maxWidth: .infinity)
                    .frame(height: 112)
                if !step.pins.isEmpty {
                    HStack(spacing: 3) {
                        ForEach(step.pins) { pin in
                            Text("\(pin.number)")
                                .font(.system(size: 10.5, weight: .bold, design: .rounded))
                                .foregroundStyle(Palette.onAccent)
                                .frame(width: 18, height: 18)
                                .background(Palette.accent, in: Circle())
                        }
                    }
                    .padding(6)
                }
            }
            .clipShape(RoundedRectangle(cornerRadius: 8, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous)
                .strokeBorder(hovered && step.hasPicture ? Palette.line2 : Palette.line, lineWidth: 1))
            VStack(alignment: .leading, spacing: 2) {
                Text(step.title).font(.ui(12.5, .semibold)).foregroundStyle(Palette.label)
                Text(caption).font(.ui(11.5)).foregroundStyle(Palette.label3).lineLimit(1)
            }
        }
        .contentShape(Rectangle())
        .onHover { hovered = $0 }
    }

    /// "3:10–9:40", with what the picture is when it isn't the step's own.
    private var caption: String {
        let time = "\(Format.clock(step.start))–\(Format.clock(step.end))"
        switch step.board {
        case .picture(_, true): return "\(time) · unchanged"
        default: return time
        }
    }

    @ViewBuilder private var picture: some View {
        switch step.board {
        case .picture:
            if let image {
                Image(nsImage: image)
                    .resizable()
                    .interpolation(.high)
                    .aspectRatio(contentMode: .fit)
                    .padding(8)
                    .frame(maxWidth: .infinity, maxHeight: .infinity)
                    .background(Color.white)
            } else {
                empty("No picture")
            }
        case .cleared: empty("Cleared")
        case .none: empty("Nothing drawn yet")
        }
    }

    private func empty(_ words: String) -> some View {
        Text(words)
            .font(.ui(11.5))
            .foregroundStyle(Palette.label3)
            .frame(maxWidth: .infinity, maxHeight: .infinity)
            .background(Palette.sunken)
    }
}

/// One step larger: its board as it ended and the wrong turns made in it.
private struct StepBoardSheet: View {
    let step: LearnStep
    let mistakes: [LearnSummary.Mistake]
    @Environment(\.dismiss) private var dismiss

    var body: some View {
        VStack(alignment: .leading, spacing: 16) {
            // A step's title can be a whole question: it wraps in what is left beside the time and Done, so Done is always on screen.
            HStack(alignment: .firstTextBaseline, spacing: 10) {
                Text(step.title).font(.ui(17, .semibold)).foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                    .frame(maxWidth: .infinity, alignment: .leading)
                Text("\(Format.clock(step.start))–\(Format.clock(step.end))").font(.mono(12)).foregroundStyle(Palette.label3)
                    .fixedSize()
                Button("Done") { dismiss() }
                    .buttonStyle(.opengrind(.primary))
                    .keyboardShortcut(.defaultAction)
                    .fixedSize()
            }
            if case .picture(let png, let unchanged) = step.board {
                if unchanged {
                    Text("Nothing was drawn in this step; the board is as the step before left it.")
                        .font(.ui(12.5)).foregroundStyle(Palette.label2)
                }
                BoardPicture(png: png, label: "The board as \(step.title) ended")
            }
            ForEach(step.pins) { pin in
                let mistake = Int(pin.id.dropFirst("mistake-".count)).flatMap { mistakes.indices.contains($0) ? mistakes[$0] : nil }
                HStack(alignment: .firstTextBaseline, spacing: 10) {
                    PinNumber(number: pin.number)
                    VStack(alignment: .leading, spacing: 3) {
                        Text(mistake?.mistake ?? pin.text).font(.ui(13.5, .semibold)).foregroundStyle(Palette.label)
                        if let lesson = mistake?.lesson, !lesson.isEmpty {
                            Text(lesson).font(.ui(13)).lineSpacing(3).foregroundStyle(Palette.label2)
                        }
                    }
                    .textSelection(.enabled)
                    .fixedSize(horizontal: false, vertical: true)
                }
            }
        }
        .padding(24)
        .frame(minWidth: 560, maxWidth: 880, alignment: .leading)
        .background(Palette.panel)
        .onExitCommand { dismiss() }
    }
}

/// A moment's number as the timeline's pins draw it.
private struct PinNumber: View {
    let number: Int
    var picked = false
    var body: some View {
        Text("\(number)")
            .font(.system(size: 10.5, weight: .bold, design: .rounded))
            .foregroundStyle(picked ? Palette.onAccent : Palette.accentText)
            .frame(width: 18, height: 18)
            .background(picked ? Palette.accent : Palette.accentTint, in: Circle())
            .accessibilityLabel("Wrong turn \(number)")
    }
}

/// Text cut to a few lines, with More to read the rest in place. Text that fits is shown whole, with no button.
struct FoldedText: View {
    /// The text's first five words, "…" after them when there are more.
    static func opening(_ text: String) -> String {
        let words = text.split(whereSeparator: \.isWhitespace)
        return words.prefix(5).joined(separator: " ") + (words.count > 5 ? "…" : "")
    }

    let text: String
    var lines = 2
    var size: CGFloat = 13.5
    @State private var open = false
    @State private var cut = false

    var body: some View {
        VStack(alignment: .leading, spacing: 4) {
            Text(text)
                .font(.ui(size))
                .lineSpacing(size >= 14 ? 6 : 4)
                .foregroundStyle(Palette.label2)
                .textSelection(.enabled)
                .lineLimit(open ? nil : lines)
                .fixedSize(horizontal: false, vertical: true)
                // Whether the text is cut: its height at the limit against its whole height.
                .background {
                    GeometryReader { shown in
                        Text(text).font(.ui(size)).lineSpacing(size >= 14 ? 6 : 4)
                            .fixedSize(horizontal: false, vertical: true)
                            .frame(width: shown.size.width, alignment: .leading)
                            .hidden()
                            .onGeometryChange(for: Bool.self) { $0.size.height > shown.size.height + 1 } action: { if !open { cut = $0 } }
                    }
                }
            if cut || open {
                Button(open ? "Less" : "More") {
                    withAnimation(.easeInOut(duration: 0.2)) { open.toggle() }
                }
                .buttonStyle(.plain)
                .font(.ui(12, .medium))
                .foregroundStyle(Palette.accentText)
                // Several on a page: a screen reader hears which text each opens.
                .accessibilityLabel("\(open ? "Less" : "More") of “\(Self.opening(text))”")
            }
        }
    }
}

/// Below the pictures (the key insight is at the top, in `LearnSummaryTop`): how it works, the wrong turns with their numbers on the timeline, and the solution behind a disclosure; in the
/// margin what it connects to and any next steps past the first three.
struct LearnSummaryBlocks: View {
    let summary: LearnSummary
    let actions: ReportActions
    /// The timeline's pins, so a wrong turn carries its number.
    let pins: [SessionTimeline.Pin]
    /// Opens the transcript at a minute.
    let jump: (Double) -> Void
    @State private var showSolution = false
    @State private var width: CGFloat = 0

    /// The right column starts at this and takes what running text leaves.
    private static let sideMinimum: CGFloat = 292
    private static let gap: CGFloat = 48
    private var mainWidth: CGFloat { min(Metrics.readingWidth, max(0, width - Self.gap - Self.sideMinimum)) }
    private var hasSide: Bool { !summary.connections.isEmpty || summary.nextSteps.count > 3 }

    var body: some View {
        HStack(alignment: .top, spacing: Self.gap) {
            VStack(alignment: .leading, spacing: 34) {
                if !summary.howItWorks.isEmpty {
                    VStack(alignment: .leading, spacing: 10) {
                        SectionLabel("How it works")
                        FoldedText(text: summary.howItWorks, lines: 2, size: 14)
                    }
                }
                if let covered = summary.covered, !covered.isEmpty { CoveredList(covered: covered) }
                if let questions = summary.questions, !questions.isEmpty { QuestionList(questions: questions, jump: jump) }
                MistakeList(mistakes: summary.mistakes, pins: pins, jump: jump)
                if let code = summary.solutionCode {
                    solution(code)
                }
            }
            .frame(width: hasSide ? mainWidth : min(Metrics.readingWidth, width), alignment: .leading)
            if hasSide {
                PageMasonry(minimum: Self.sideMinimum, spacing: 34) {
                    if summary.nextSteps.count > 3 {
                        MoreNextSteps(steps: Array(summary.nextSteps.dropFirst(3)), actions: actions)
                    }
                    if !summary.connections.isEmpty {
                        VStack(alignment: .leading, spacing: 12) {
                            SectionLabel("Connects to")
                            ForEach(summary.connections, id: \.self) { connection in
                                HStack(alignment: .firstTextBaseline, spacing: 10) {
                                    Image(systemName: "point.3.connected.trianglepath.dotted")
                                        .font(.ui(11))
                                        .foregroundStyle(Palette.label3)
                                    Text(connection)
                                        .font(.ui(13))
                                        .lineSpacing(4)
                                        .foregroundStyle(Palette.label)
                                        .textSelection(.enabled)
                                        .fixedSize(horizontal: false, vertical: true)
                                }
                            }
                        }
                    }
                }
                .frame(maxWidth: .infinity, alignment: .leading)
            }
        }
        .padding(.top, 34)
        .frame(maxWidth: .infinity, alignment: .leading)
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
    }

    private func solution(_ code: String) -> some View {
        VStack(alignment: .leading, spacing: 12) {
            Button {
                withAnimation(.easeInOut(duration: 0.25)) { showSolution.toggle() }
            } label: {
                HStack(spacing: 8) {
                    Image(systemName: "chevron.right")
                        .font(.ui(10, .semibold))
                        .rotationEffect(.degrees(showSolution ? 90 : 0))
                    Text("The solution, to revise from")
                        .font(.ui(14, .semibold))
                }
                .foregroundStyle(Palette.label)
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            if showSolution {
                CodeBlock(code: code)
                    .transition(.opacity)
            }
        }
    }
}

/// The one realisation, on a raised card with the accent's rule down its side: the thing on
/// the page to remember.
private struct KeyInsightCard: View {
    let text: String

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 12, style: .continuous)
        HStack(alignment: .top, spacing: 16) {
            Capsule()
                .fill(LinearGradient(colors: [Palette.accent, Palette.accent2], startPoint: .top, endPoint: .bottom))
                .frame(width: 3)
            VStack(alignment: .leading, spacing: 8) {
                SectionLabel("Key insight", color: Palette.accentText)
                Text(text)
                    .font(.ui(17, .medium))
                    .lineSpacing(7)
                    .tracking(-0.2)
                    .foregroundStyle(Palette.label)
                    .textSelection(.enabled)
                    .fixedSize(horizontal: false, vertical: true)
            }
        }
        .padding(18)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: shape)
        .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
    }
}

/// What a walkthrough covered: its steps, numbered, each in a sentence with its answer.
private struct CoveredList: View {
    let covered: [String]

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            SectionLabel("What the lesson covered")
            ForEach(Array(covered.enumerated()), id: \.offset) { index, line in
                HStack(alignment: .firstTextBaseline, spacing: 10) {
                    Text("\(index + 1)")
                        .font(.mono(11.5, .semibold))
                        .foregroundStyle(Palette.label3)
                        .frame(width: 18, alignment: .trailing)
                    Text(line)
                        .font(.ui(13.5))
                        .lineSpacing(4)
                        .foregroundStyle(Palette.label)
                        .textSelection(.enabled)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
        }
    }
}

/// A walkthrough's questions from the learner, in order, each with its answer folded under it; its time opens the transcript
/// there, as a wrong turn's does.
private struct QuestionList: View {
    let questions: [LearnSummary.Question]
    let jump: (Double) -> Void

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            SectionLabel("Your questions")
                .padding(.bottom, 8)
            ForEach(Array(questions.enumerated()), id: \.offset) { index, question in
                VStack(alignment: .leading, spacing: 5) {
                    HStack(alignment: .firstTextBaseline, spacing: 8) {
                        Text(question.question)
                            .font(.ui(14, .semibold))
                            .foregroundStyle(Palette.label)
                            .textSelection(.enabled)
                            .fixedSize(horizontal: false, vertical: true)
                        Spacer(minLength: 8)
                        if let minute = question.minute {
                            Button {
                                jump(minute)
                            } label: {
                                Text(Format.clock(minute * 60))
                                    .font(.mono(11.5, .semibold))
                                    .foregroundStyle(Palette.accentText)
                                    .padding(.horizontal, 6)
                                    .frame(height: 20)
                                    .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
                            }
                            .buttonStyle(.plain)
                            .help("Show this moment in the transcript")
                        }
                    }
                    if !question.answer.isEmpty {
                        FoldedText(text: question.answer, lines: 2, size: 13.5)
                    }
                }
                .padding(.vertical, 12)
                if index < questions.count - 1 { Hairline() }
            }
        }
    }
}

/// The misconceptions and bugs, in order, each with its number on the timeline and what to remember folded under it; its time
/// opens the transcript there, as the report's quotes do.
private struct MistakeList: View {
    let mistakes: [LearnSummary.Mistake]
    let pins: [SessionTimeline.Pin]
    let jump: (Double) -> Void

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            SectionLabel("Along the way")
                .padding(.bottom, 8)
            if mistakes.isEmpty {
                Text("No wrong turns worth noting.")
                    .font(.ui(13))
                    .foregroundStyle(Palette.label3)
            }
            ForEach(Array(mistakes.enumerated()), id: \.offset) { index, mistake in
                HStack(alignment: .firstTextBaseline, spacing: 10) {
                    Group {
                        if let pin = pins.first(where: { $0.id == LearnStep.pinID(index) }) {
                            PinNumber(number: pin.number)
                        } else {
                            Color.clear.frame(width: 18, height: 1)
                        }
                    }
                    .frame(width: 18)
                    VStack(alignment: .leading, spacing: 5) {
                        HStack(alignment: .firstTextBaseline, spacing: 8) {
                            Text(mistake.mistake)
                                .font(.ui(14, .semibold))
                                .foregroundStyle(Palette.label)
                                .textSelection(.enabled)
                                .fixedSize(horizontal: false, vertical: true)
                            Spacer(minLength: 8)
                            if let minute = mistake.minute {
                                Button {
                                    jump(minute)
                                } label: {
                                    Text(Format.clock(minute * 60))
                                        .font(.mono(11.5, .semibold))
                                        .foregroundStyle(Palette.accentText)
                                        .padding(.horizontal, 6)
                                        .frame(height: 20)
                                        .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
                                }
                                .buttonStyle(.plain)
                                .help("Show this moment in the transcript")
                            }
                        }
                        if !mistake.lesson.isEmpty {
                            FoldedText(text: mistake.lesson, lines: 2, size: 13.5)
                        }
                    }
                }
                .padding(.vertical, 12)
                if index < mistakes.count - 1 { Hairline() }
            }
        }
    }
}

/// Next steps past the three at the top, in the margin.
private struct MoreNextSteps: View {
    let steps: [LearnSummary.NextStep]
    let actions: ReportActions

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            SectionLabel("Also next")
                .padding(.bottom, 10)
            ForEach(Array(steps.enumerated()), id: \.offset) { index, step in
                VStack(alignment: .leading, spacing: 6) {
                    HStack(spacing: 7) {
                        Image(systemName: NextStepWords.symbol(step.kind))
                            .font(.ui(11))
                            .foregroundStyle(Palette.label2)
                        Text(NextStepWords.eyebrow(step))
                            .font(.ui(12.5, .semibold))
                            .foregroundStyle(Palette.label)
                    }
                    Text(step.text)
                        .font(.ui(13))
                        .lineSpacing(4)
                        .foregroundStyle(Palette.label2)
                        .textSelection(.enabled)
                        .fixedSize(horizontal: false, vertical: true)
                    NextStepButton(step: step, actions: actions)
                }
                .padding(.vertical, 12)
                if index < steps.count - 1 { Hairline() }
            }
        }
    }
}

/// How a next step is named: "Practice it · tomorrow".
enum NextStepWords {
    static func eyebrow(_ step: LearnSummary.NextStep) -> String {
        [title(step.kind), step.inDays.map(when)].compactMap { $0 }.joined(separator: " · ")
    }

    static func symbol(_ kind: LearnSummary.NextStep.Kind) -> String {
        switch kind {
        case .practise: SessionKindTiles.symbol(.practice)
        case .interview: SessionKindTiles.symbol(.interview)
        case .variant: "arrow.triangle.branch"
        case .related: "square.on.square"
        }
    }

    static func title(_ kind: LearnSummary.NextStep.Kind) -> String {
        switch kind {
        case .practise: "Practice it"
        case .interview: "Interview on it"
        case .variant: "A variant"
        case .related: "A related problem"
        }
    }

    /// "today", "tomorrow", "in 3 days".
    static func when(_ days: Int) -> String {
        switch days {
        case ..<1: "today"
        case 1: "tomorrow"
        default: "in \(days) days"
        }
    }
}

/// No summary yet: the end screen's Write-or-Skip question when Ask is waiting on it, else why, and Write summary
/// when the inputs exist. The report's block, reworded.
struct MissingSummary: View {
    let document: ReportDocument
    let actions: ReportActions

    var body: some View {
        if let card = actions.failureCard, document.canWriteReport {
            card
        } else if let card = actions.choiceCard, document.canWriteReport {
            card
        } else {
            VStack(alignment: .leading, spacing: 10) {
                SectionLabel("Summary")
                Text("No summary yet")
                    .font(.ui(26, .bold))
                    .foregroundStyle(Palette.label)
                Text(reason)
                    .font(.ui(14))
                    .foregroundStyle(Palette.label2)
                    .textSelection(.enabled)
                    .frame(maxWidth: 620, alignment: .leading)
                if let write = actions.writeReport, document.canWriteReport {
                    HStack(spacing: 10) {
                        Button {
                            Task { await write() }
                        } label: {
                            Text(actions.isWritingReport ? "Writing…" : actions.estimate?.buttonTitle("Write summary") ?? "Write summary")
                        }
                        .buttonStyle(.opengrind(.primary, .large))
                        .disabled(actions.isWritingReport)
                        if actions.isWritingReport { ProgressView().controlSize(.small) }
                    }
                    .padding(.top, 6)
                    if let estimate = actions.estimate {
                        ReportEstimateLine(estimate: estimate)
                    }
                }
                if let problem = actions.writeProblem {
                    Text(problem)
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.negative)
                        .textSelection(.enabled)
                }
            }
        }
    }

    private var reason: String {
        if let reason = actions.missingReason { return reason }
        if let error = document.outcome?.reportError {
            return error.replacingOccurrences(of: "report", with: "summary").replacingOccurrences(of: "Report", with: "Summary")
        }
        if document.outcome == nil {
            return document.canWriteReport
                ? "The app quit before the summary was written. Everything it needs was saved."
                : "The session was interrupted before it was saved, so there's nothing to write a summary from."
        }
        return "The summary was skipped when the session ended. Everything it needs was saved."
    }
}
