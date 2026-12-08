import AppKit
import OpenGrindCore
import OpenGrindSession
import SwiftUI
import UniformTypeIdentifiers

/// What the report's toolbar does besides showing the report.
struct ReportActions {
    /// The back capsule's label ("History", "Library") and what it does.
    var backTitle: String
    var back: () -> Void
    /// "Practice again"; nil hides it. On a Learn or system design page it is "Practice", straight into
    /// practice on the problem.
    var practiseAgain: (() -> Void)?
    /// Learn's "Interview": the problem's setup with Interview chosen; nil hides it.
    var interviewOnThis: (() -> Void)? = nil
    /// Shown when the report is missing and can be written now.
    var writeReport: (() async -> Void)?
    var isWritingReport = false
    var writeProblem: String?
    /// Shown instead of "No report yet" when the report model failed (`ReportFailureCard`).
    var failureCard: AnyView?
    /// Shown instead of "No report yet" while the end screen asks whether to write it
    /// (`ReportChoiceCard`).
    var choiceCard: AnyView?
    /// What writing the report would cost, for the Write report button and the line under it.
    var estimate: ReportCostEstimate?
    /// Why there is no report, when the caller knows better than the saved outcome.
    var missingReason: String?
    /// The reports in this format before this one, oldest first, for each skill row's line; nil leaves the lines out.
    var skillHistory: (() async -> [SkillTrendPoint])? = nil
    /// The last report on the same question before this one: dashed on the radar and the verdict scale, and each row's change; nil
    /// leaves them out.
    var earlierScores: (() async -> EarlierScores?)? = nil
    /// The question's reference design as a figure page's SVG, for "Yours | Reference" over a design's board; nil, or a nil
    /// answer, shows no reference.
    var referenceFigure: (() async -> String?)? = nil
}

/// The report: a document page, not a settings form. A scored report opens with the verdict, its first sentence and the five-step
/// scale, then the skills as a radar beside where to focus, all in the first screen; a design's board (or the reference) across the
/// page under them; then how the time went, the skills as rows with their change and line, and the strengths; then (below the fold) the
/// final code, the last run and the solution. The transcript opens in a sheet, also from any quote's time.
struct ReportView: View {
    let document: ReportDocument
    let actions: ReportActions

    @State private var transcriptTarget: TranscriptTarget?
    @State private var exportProblem: String?
    @State private var contentWidth: CGFloat = 0
    /// The moment picked on the timeline.
    @State private var pin: String?
    /// The session's picture, built when the page opens and again when its report arrives, not on every redraw.
    @State private var timeline: SessionTimeline?
    /// A lesson's steps as boards, with each step's picture decoded; empty when the lesson kept no pictures or has no stages.
    @State private var learnSteps: (steps: [LearnStep], images: [String: NSImage]) = ([], [:])
    /// The skill picked out on the radar and its row, by hovering either.
    @State private var skillFocus: String?
    @State private var earlier: EarlierScores?
    @State private var history: [SkillTrendPoint] = []
    @State private var reference: String?
    /// The session whose earlier scores, lines and reference have been looked up.
    @State private var lookedUp: String?
    @State private var expanded: ExpandedFigure?

    /// From this wide the skills' rows have the strengths beside them.
    static let besideAt: CGFloat = 1000

    /// Whether the page shows a design's board or reference under the top: a Design or Build interview with either.
    static func showsDesignSection(_ document: ReportDocument, reference: String?) -> Bool {
        !document.isLearn && document.report != nil && ReferenceFigure.boardFigureID(for: document.format) != nil
            && DesignBoardSides.of(board: document.boardImage != nil, reference: reference != nil) != nil
    }

    /// Whether the top waits for the reference before it is laid out: a design with no board of yours could otherwise lay the page
    /// out without its design section, then push everything under it down when the reference arrives.
    static func holdsTop(_ document: ReportDocument, canLookUp: Bool, lookedUp: String?) -> Bool {
        canLookUp && !document.isLearn && document.report != nil && document.boardImage == nil
            && ReferenceFigure.boardFigureID(for: document.format) != nil && lookedUp != document.sessionID
    }

    var body: some View {
        VStack(spacing: 0) {
            // Above the page: on macOS 26 a scroll view near the toolbar reaches up under it
            // and would take the bar's clicks.
            actionBar
                .zIndex(1)
            Hairline()
                .pageMargins()
                .zIndex(1)
            page
        }
        .background(alignment: .top) {
            // The verdict's soft light, as on setup. Behind the bar too, so it ends only at the panel's own edge.
            RadialGradient(colors: [Palette.accentTint.opacity(1.2), .clear], center: .center, startRadius: 0, endRadius: 340)
                .frame(width: 700, height: 700)
                .offset(x: 300, y: -360)
                .allowsHitTesting(false)
        }
        .clipped()
        .overlay {
            if let expanded {
                ExpandedFigureView(figure: expanded) { self.expanded = nil }
            }
        }
        .sheet(item: $transcriptTarget) { target in
            TranscriptSheet(document: document, highlighted: target.id)
        }
        .alert("Export failed", isPresented: Binding(get: { exportProblem != nil }, set: { if !$0 { exportProblem = nil } })) {
            Button("OK") {}
        } message: {
            Text(exportProblem ?? "")
        }
    }

    private var page: some View {
        ScrollView {
            VStack(alignment: .leading, spacing: 0) {
                header
                // A lesson's pattern, its key insight and what to do next, before the picture.
                if document.isLearn, let summary = document.summary {
                    LearnSummaryTop(summary: summary, actions: actions)
                        .padding(.top, 22)
                } else if !document.isLearn, let report = document.report {
                    if Self.holdsTop(document, canLookUp: actions.referenceFigure != nil, lookedUp: lookedUp) {
                        // A moment's blank, the top's height, while the reference is looked up.
                        Color.clear.frame(height: 420)
                            .padding(.top, 22)
                    } else {
                        // A scored report's verdict, radar and where to focus in the first screen.
                        ScoredTop(report: report, format: document.format, round: document.designRound, focused: $skillFocus,
                                  earlier: earlier, width: contentWidth, jump: jump)
                            .padding(.top, 22)
                        // A design's board, or the reference, across the page under them.
                        if Self.showsDesignSection(document, reference: reference) {
                            DesignBoardPair(board: document.boardImage, reference: reference, build: document.format == .build) { expanded = $0 }
                                // A new report starts on its own board, never the toggle the last one was left on.
                                .id(document.sessionID)
                                .padding(.top, 28)
                        }
                    }
                }
                // The session as a picture first, across the page: the phases, who talked, the code and the runs,
                // and the report's moments as numbers on it.
                if let timeline {
                    SessionTimelineView(
                        timeline: timeline, selected: $pin,
                        pinAction: document.transcript.isEmpty ? nil : ("Show in transcript", { jump($0.at / 60) }),
                        title: document.isLearn ? "How the lesson went" : "How the session went")
                        .padding(.top, 28)
                }
                if !learnSteps.steps.isEmpty {
                    LearnStepBoards(steps: learnSteps.steps, images: learnSteps.images, mistakes: document.summary?.mistakes ?? [])
                        .padding(.top, 24)
                }
                Hairline().padding(.top, 20)
                if document.isLearn {
                    if let summary = document.summary {
                        LearnSummaryBlocks(summary: summary, actions: actions, pins: timeline?.pins ?? []) { minute in
                            transcriptTarget = TranscriptTarget(id: ReportDocument.entryID(nearMinute: minute, in: document.transcript))
                        }
                    } else {
                        MissingSummary(document: document, actions: actions)
                            .padding(.vertical, 34)
                    }
                } else if let report = document.report {
                    SkillsBand(report: report, rows: skillRows(report), width: contentWidth,
                               shownAbove: ScoredTop.shownFocus(report),
                               focused: $skillFocus, jump: jump)
                        .padding(.top, 30)
                } else {
                    MissingReport(document: document, actions: actions)
                        .padding(.vertical, 34)
                }
                Hairline().padding(.top, 32)
                // The last board is shown here unless the steps above or the top already show it.
                BelowTheFold(document: document, showsBoard: learnSteps.steps.isEmpty && !Self.showsDesignSection(document, reference: reference))
                    .padding(.top, 24)
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { contentWidth = $0 }
            .pageMargins()
            .padding(.top, 28)
            .padding(.bottom, 56)
        }
        .scrollEdgeEffectStyle(.soft, for: .top)
        .task(id: document.sessionID) {
            // Never the last page's outline, lines or reference under this one, even for a moment.
            earlier = nil
            history = []
            reference = nil
            guard !document.isLearn else { return }
            let figure = await actions.referenceFigure?() ?? nil
            let found = await actions.earlierScores?() ?? nil
            let points = await actions.skillHistory?() ?? []
            guard !Task.isCancelled else { return }
            earlier = found
            history = points
            reference = figure
            lookedUp = document.sessionID
        }
        .task(id: "\(document.sessionID) \(document.report != nil) \(document.summary != nil)") {
            let built = document.isLearn ? SessionTimeline.learn(document) : SessionTimeline.interview(document)
            timeline = built
            // A lesson's steps and their pictures, decoded once here rather than on every redraw (a pin picked redraws the page).
            let steps = document.isLearn ? LearnStep.steps(document, pins: built.pins) : []
            learnSteps = (steps, Dictionary(uniqueKeysWithValues: steps.compactMap { step -> (String, NSImage)? in
                guard case .picture(let png, _) = step.board, let image = NSImage(data: png) else { return nil }
                return (step.id, image)
            }))
        }
    }

    private func skillRows(_ report: Report) -> [SkillScoreRow] {
        SkillScoreRow.rows(report, format: document.format, round: document.designRound, date: document.startedAt, earlier: earlier,
                           history: history)
    }

    /// Opens the transcript at a moment.
    private func jump(_ minute: Double) {
        transcriptTarget = TranscriptTarget(id: ReportDocument.entryID(nearMinute: minute, in: document.transcript))
    }

    // MARK: Header

    private var header: some View {
        ReportHeader(kind: document.isLearn ? .learn : .interview, date: document.startedAt, title: document.problem.title,
                     lead: document.isRandom ? "Random interview. The problem was" : nil, difficulty: document.problem.difficulty,
                     facts: facts)
    }

    private var facts: [String] {
        var parts = document.isDesign ? [] : [document.languageLabel]
        if let outcome = document.outcome {
            parts.append(document.isLearn ? Format.duration(outcome.elapsed)
                         : Format.minutesUsed(outcome.elapsed, of: document.durationMinutes))
        } else {
            parts.append("interrupted")
        }
        parts.append(Format.mode(document.mode))
        parts.append(document.isLearn ? "with \(document.interviewerName)" : "\(Format.strictness(document.strictness)) interviewer")
        return parts
    }

    // MARK: Action bar

    /// Back on the left; the transcript (when anything was said), exporting, then the page's own buttons, the last its primary.
    /// In the page rather than the window's toolbar, so it sits on the report's own panel.
    private var actionBar: some View {
        PageActions(
            backTitle: actions.backTitle, back: actions.back,
            transcript: document.transcript.isEmpty ? nil : { transcriptTarget = TranscriptTarget(id: nil) },
            export: PageExport(markdown: { export() }, folder: document.directory)
        ) {
            if let interview = actions.interviewOnThis {
                SessionKindButton(kind: .interview, size: .regular, action: interview)
                    .help("Set up a mock interview on this problem")
            }
            if let practiseAgain = actions.practiseAgain {
                if document.isLearn || document.isDesign {
                    // Both go straight to practice: a lesson's "Practice", and a design's board.
                    SessionKindButton(kind: .practice, size: .regular, isPrimary: true, action: practiseAgain)
                        .help(document.isLearn ? "Solve it again now in Practice, on your own" : "Draw it on the board, nothing graded")
                } else {
                    // The start sheet with this interview's choices filled in: it repeats the interview.
                    SessionKindButton(kind: .interview, title: "Interview again", symbol: "arrow.clockwise", size: .regular, isPrimary: true, action: practiseAgain)
                        .help("Start this interview again, with the same choices")
                }
            }
        }
    }

    // MARK: Export

    private func export() {
        let panel = NSSavePanel()
        panel.allowedContentTypes = [UTType(filenameExtension: "md") ?? .plainText]
        panel.nameFieldStringValue = ReportMarkdown.suggestedFileName(document)
        panel.canCreateDirectories = true
        guard panel.runModal() == .OK, let url = panel.url else { return }
        do {
            try Data(ReportMarkdown.render(document).utf8).write(to: url, options: .atomic)
        } catch {
            exportProblem = error.localizedDescription
        }
    }
}

/// Which transcript line the sheet opens at (nil: the start).
private struct TranscriptTarget: Identifiable {
    let id: UUID?
}

// MARK: - Sections

/// A scored report's first screen: "Verdict", the verdict and the headline's first sentence on one line, the five-step scale under
/// them (the last report on this question dashed), then the skills as a small radar (`SkillRadar` small, its frame fitted round the
/// chart) with the note on its dashed shape right under it, beside the places to focus, which take the rest of the width.
struct ScoredTop: View {
    let report: Report
    let format: SessionFormat
    var round = DesignRound.hld
    @Binding var focused: String?
    var earlier: EarlierScores?
    let width: CGFloat
    let jump: (Double) -> Void

    /// How many places to focus the top shows beside the radar; the rest are with the strengths below.
    static let focusShown = 3

    /// The insights the top shows beside the radar: where to focus (up to `limit`), or the strengths when there is nothing to focus on.
    static func shownFocus(_ report: Report, limit: Int = focusShown) -> (focus: Int, strengths: Bool) {
        report.focusAreas.isEmpty ? (0, true) : (min(report.focusAreas.count, limit), false)
    }

    /// From this much wider than the radar, where to focus stands beside it.
    static let focusBesideRadar: CGFloat = 340

    private var rows: [Report.DimensionAssessment] { report.dimensionsInRubricOrder(for: format, round: round) }
    private var skills: [SkillScore] { rows.map { SkillScore(dimension: $0.dimension, score: $0.score) } }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            SectionLabel("Verdict")
            ViewThatFits(in: .horizontal) {
                HStack(alignment: .firstTextBaseline, spacing: 18) { verdict; sentence }
                VStack(alignment: .leading, spacing: 6) { verdict; sentence }
            }
            .padding(.top, 2)
            ViewThatFits(in: .horizontal) {
                VerdictScale(current: report.overall, earlier: earlier?.overall)
                VerdictScale(current: report.overall, earlier: earlier?.overall, width: 300)
            }
            .padding(.top, 6)
            lower.padding(.top, 18)
        }
    }

    /// The radar beside where to focus, or over it on a narrow page.
    @ViewBuilder private var lower: some View {
        let stacked = width < SkillRadar.frameSize(skills).width + Self.focusBesideRadar
        let layout = stacked ? AnyLayout(VStackLayout(alignment: .leading, spacing: 16)) : AnyLayout(HStackLayout(alignment: .top, spacing: 36))
        layout {
            radar
            focusList(limit: Self.focusShown)
        }
    }

    @ViewBuilder private var radar: some View {
        if rows.count >= 3 {
            VStack(alignment: .leading, spacing: 10) {
                SkillRadar(skills: skills, focused: $focused, earlier: earlier?.scores)
                    .padding(.top, 6)
                if let earlier, SkillRadar.earlierScores(skills, earlier.scores) != nil {
                    EarlierNote(date: earlier.date, what: "interview on this question")
                }
            }
            .fixedSize()
        }
    }

    @ViewBuilder private func focusList(limit: Int) -> some View {
        let shown = Self.shownFocus(report, limit: limit)
        // Nothing to focus on and no strengths either (a short session): the radar stands alone.
        if !(shown.strengths && report.strengths.isEmpty) {
            InsightList(title: shown.strengths ? "Strengths" : "Where to focus", systemImage: shown.strengths ? "checkmark.seal.fill" : "scope",
                        tint: shown.strengths ? Palette.positive : Palette.accentText,
                        items: shown.strengths ? report.strengths : Array(report.focusAreas.prefix(shown.focus)),
                        numbered: !shown.strengths, jump: jump)
                .frame(maxWidth: .infinity, alignment: .leading)
        }
    }

    private var verdict: some View {
        Text(report.overall.displayName)
            .display(34, .bold)
            .foregroundStyle(Palette.label)
            .lineLimit(1)
            .fixedSize()
    }

    private var sentence: some View {
        Text(CodebaseAttemptReview.firstSentence(report.headline))
            .font(.ui(16))
            .foregroundStyle(Palette.label)
            .textSelection(.enabled)
            .fixedSize(horizontal: false, vertical: true)
            .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
            .help(report.headline)
    }
}

/// The line under a radar with an earlier attempt's outline: what the dashed shape is.
struct EarlierNote: View {
    let date: Date
    let what: String
    var body: some View {
        HStack(spacing: 6) {
            Path { p in p.move(to: CGPoint(x: 0, y: 1)); p.addLine(to: CGPoint(x: 16, y: 1)) }
                .stroke(Palette.label3, style: StrokeStyle(lineWidth: 1.5, dash: [4, 3]))
                .frame(width: 16, height: 2)
            Text("Your last \(what), \(Ago.day(date).lowercased())")
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
        }
        .accessibilityElement(children: .combine)
    }
}

/// The rest of the headline, the skills as rows (`SkillScoreRows`: score, change since last time on this question, the line over
/// the last reports in this format, and the quotes under each chevron), and beside them from `ReportView.besideAt` wide (else
/// under them) the strengths and any place to focus the top didn't show.
private struct SkillsBand: View {
    let report: Report
    let rows: [SkillScoreRow]
    let width: CGFloat
    let shownAbove: (focus: Int, strengths: Bool)
    @Binding var focused: String?
    let jump: (Double) -> Void

    var body: some View {
        let beside = width >= ReportView.besideAt
        let layout = beside ? AnyLayout(HStackLayout(alignment: .top, spacing: 40)) : AnyLayout(VStackLayout(alignment: .leading, spacing: 40))
        layout {
            VStack(alignment: .leading, spacing: 0) {
                if let rest = CodebaseAttemptReview.afterFirstSentence(report.headline) {
                    FoldedText(text: rest, lines: 2, size: 13.5)
                        .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                        .padding(.bottom, 18)
                }
                SkillScoreRows(rows: rows, maxScore: 5, focused: $focused, jump: jump)
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            InsightColumns(report: report, shownAbove: shownAbove, stacked: beside, jump: jump)
                .frame(width: beside ? min(400, (width - 40) * 0.38) : nil, alignment: .leading)
        }
    }
}

/// A moment in the session; pressing it opens the transcript there.
private struct TimeChip: View {
    let minute: Double
    let jump: (Double) -> Void

    var body: some View {
        Button { jump(minute) } label: {
            HStack(spacing: 4) {
                Image(systemName: "play.fill").font(.ui(7))
                Text(Format.clock(minute * 60)).font(.mono(11, .semibold))
            }
            .foregroundStyle(Palette.accentText)
            .padding(.horizontal, 5)
            .frame(height: 18)
            .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
        }
        .buttonStyle(.plain)
        .help("Show this moment in the transcript")
    }
}

/// What the top didn't show: the strengths, and any place to focus past those the top showed (numbered on from them), as two
/// columns of cards, or one over the other beside the skills.
private struct InsightColumns: View {
    let report: Report
    /// What the top already shows (`ScoredTop.shownFocus`).
    let shownAbove: (focus: Int, strengths: Bool)
    /// One over the other: beside the skills there isn't the width for two columns of cards.
    var stacked = false
    let jump: (Double) -> Void

    var body: some View {
        let strengths = shownAbove.strengths ? [] : report.strengths
        let focus = Array(report.focusAreas.dropFirst(shownAbove.focus))
        if !strengths.isEmpty || !focus.isEmpty {
            let layout = stacked ? AnyLayout(VStackLayout(alignment: .leading, spacing: 28)) : AnyLayout(HStackLayout(alignment: .top, spacing: 20))
            layout {
                if !strengths.isEmpty {
                    InsightList(title: "Strengths", systemImage: "checkmark.seal.fill", tint: Palette.positive, items: strengths, numbered: false, jump: jump)
                }
                if !focus.isEmpty {
                    InsightList(title: "Where to focus", systemImage: "scope", tint: Palette.accentText, items: focus, numbered: true,
                                firstNumber: shownAbove.focus + 1, jump: jump)
                }
            }
        }
    }
}

/// A titled column of insight cards.
private struct InsightList: View {
    let title: String
    let systemImage: String
    let tint: Color
    let items: [Report.Insight]
    let numbered: Bool
    var firstNumber = 1
    let jump: (Double) -> Void

    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            HStack(spacing: 6) {
                Image(systemName: systemImage).font(.ui(10.5, .semibold)).foregroundStyle(tint)
                SectionLabel(title)
            }
            ForEach(Array(items.enumerated()), id: \.offset) { index, item in
                InsightCard(item: item, number: numbered ? firstNumber + index : nil, jump: jump)
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
    }
}

private struct InsightCard: View {
    let item: Report.Insight
    /// The rank of a focus area: the first would change the result most.
    let number: Int?
    let jump: (Double) -> Void

    var body: some View {
        HStack(alignment: .top, spacing: 11) {
            if let number {
                Text("\(number)")
                    .font(.system(size: 12, weight: .bold, design: .rounded))
                    .foregroundStyle(Palette.accentText)
                    .frame(width: 22, height: 22)
                    .background(Palette.accentTint, in: Circle())
            }
            VStack(alignment: .leading, spacing: 4) {
                Text(item.title)
                    .font(.ui(13.5, .semibold))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                if !item.detail.isEmpty {
                    Text(item.detail)
                        .font(.ui(13))
                        .lineSpacing(3)
                        .foregroundStyle(Palette.label2)
                        .textSelection(.enabled)
                        .fixedSize(horizontal: false, vertical: true)
                }
                if let next = item.nextTime, !next.isEmpty {
                    HStack(alignment: .firstTextBaseline, spacing: 6) {
                        Image(systemName: "arrow.turn.down.right").font(.ui(10, .semibold)).foregroundStyle(Palette.accentText)
                        Text(next)
                            .font(.ui(13, .medium))
                            .foregroundStyle(Palette.label)
                            .textSelection(.enabled)
                            .fixedSize(horizontal: false, vertical: true)
                    }
                    .padding(.top, 2)
                }
                if item.dimension != nil || item.minute != nil {
                    HStack(spacing: 8) {
                        if let dimension = item.dimension {
                            Text(Format.rubricDimension(dimension)).font(.ui(11.5)).foregroundStyle(Palette.label3)
                        }
                        if let minute = item.minute { TimeChip(minute: minute, jump: jump) }
                    }
                    .padding(.top, 2)
                }
            }
            Spacer(minLength: 0)
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 12)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

/// No report: why, and Write Report when the inputs exist.
private struct MissingReport: View {
    let document: ReportDocument
    let actions: ReportActions

    var body: some View {
        if let card = actions.failureCard, document.canWriteReport {
            card
        } else if let card = actions.choiceCard, document.canWriteReport {
            card
        } else {
            reasonAndButton
        }
    }

    private var reasonAndButton: some View {
        VStack(alignment: .leading, spacing: 10) {
            SectionLabel("Overall signal")
            Text("No report yet")
                .font(.ui(26, .bold))
                .foregroundStyle(Palette.label)
            Text(reason)
                .font(.ui(14))
                .foregroundStyle(Palette.label2)
                .textSelection(.enabled)
                .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
            if let writeReport = actions.writeReport, document.canWriteReport {
                HStack(spacing: 10) {
                    Button {
                        Task { await writeReport() }
                    } label: {
                        Text(actions.isWritingReport ? "Writing…" : actions.estimate?.buttonTitle("Write report") ?? "Write report")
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

    private var reason: String {
        if let reason = actions.missingReason { return reason }
        if let error = document.outcome?.reportError { return error }
        if document.outcome == nil {
            return document.canWriteReport
                ? "The app quit before the report was written. Everything it needs was saved."
                : "The interview was interrupted before it was saved, so there's nothing to write a report from."
        }
        return "The report was skipped when the interview ended. Everything it needs was saved."
    }
}

// MARK: - Below the fold

/// Final code (what changed, for a Build round), the last run, the final whiteboard, the optimal solution.
private struct BelowTheFold: View {
    let document: ReportDocument
    /// False when a lesson's steps above already show its last board.
    var showsBoard = true
    @State private var showSolution = false

    @ViewBuilder private var lastRunLine: some View {
        if let run = document.lastRun {
            let summary = RunSummary(run)
            HStack(spacing: 8) {
                Image(systemName: summary.tone == .success ? "checkmark.circle.fill" : "xmark.circle.fill")
                    .foregroundStyle(summary.tone == .success ? Palette.positive : Palette.negative)
                Text(summary.headline).font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                if let hidden = summary.hiddenCount {
                    Text(hidden).font(.ui(12.5)).foregroundStyle(Palette.label2)
                }
            }
        } else if let tally = document.outcome?.lastRun {
            Text("\(tally.passed) of \(Format.count(tally.total, "test")) passed").font(.ui(13)).foregroundStyle(Palette.label2)
        } else {
            Text("The code was never run.").font(.ui(13)).foregroundStyle(Palette.label2)
        }
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 36) {
            if let changes = document.changes {
                // A Build round's work spans files: what changed against the start, not one long text.
                VStack(alignment: .leading, spacing: 12) {
                    lastRunLine
                    WhatYouChanged(changes: changes, language: document.language.rawValue)
                }
            } else if !document.isDesign, document.finalCode != nil || document.lastRun != nil {
                VStack(alignment: .leading, spacing: 12) {
                    SectionLabel(document.startLanguage == nil ? "Final code" : "Final code · \(document.language.displayName)")
                    lastRunLine
                    if let code = document.finalCode { CodeBlock(code: code, language: document.language.rawValue) }
                    if let note = document.draftsNote {
                        Text(note).font(.ui(12.5)).foregroundStyle(Palette.label3)
                    }
                }
            }
            if let board = document.boardImage, showsBoard {
                VStack(alignment: .leading, spacing: 12) {
                    SectionLabel("Whiteboard")
                    BoardPicture(png: board)
                }
            }
            if let solution = document.report?.optimalSolution {
                VStack(alignment: .leading, spacing: 12) {
                    Button {
                        withAnimation(.easeInOut(duration: 0.25)) { showSolution.toggle() }
                    } label: {
                        HStack(spacing: 8) {
                            Image(systemName: "chevron.right")
                                .font(.ui(10, .semibold))
                                .rotationEffect(.degrees(showSolution ? 90 : 0))
                            Text("\(document.isDesign ? "Reference design" : "Optimal solution"): \(solution.name)")
                                .font(.ui(14, .semibold))
                        }
                        .foregroundStyle(Palette.label)
                        .contentShape(Rectangle())
                    }
                    .buttonStyle(.plain)
                    if showSolution {
                        OptimalSolutionView(solution: solution, language: document.language.rawValue)
                            .transition(.opacity)
                    }
                }
            }
        }
    }
}

struct OptimalSolutionView: View {
    let solution: Report.OptimalSolution
    var language = ""

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            VStack(alignment: .leading, spacing: 10) {
                Text(solution.idea).font(.ui(14)).foregroundStyle(Palette.label)
                if !solution.timeComplexity.isEmpty {
                    Text("Time \(solution.timeComplexity) · Space \(solution.spaceComplexity)")
                        .font(.mono(12.5))
                        .foregroundStyle(Palette.label2)
                }
                if !solution.explanation.isEmpty {
                    Text(solution.explanation).font(.ui(13.5)).lineSpacing(5).foregroundStyle(Palette.label)
                }
                if !solution.comparedToCandidate.isEmpty {
                    Text("Compared with yours: \(solution.comparedToCandidate)").font(.ui(13)).foregroundStyle(Palette.label2)
                }
            }
            .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
            if !solution.code.isEmpty { CodeBlock(code: solution.code, language: language) }
        }
        .textSelection(.enabled)
    }
}

/// The whiteboard's last picture, as the models saw it: dark strokes on white in either
/// appearance (docs/mac/modules/board.md § The picture), on a card with the panel's rim. Never wider
/// than the picture itself, so a small sketch isn't blown up.
struct BoardPicture: View {
    let png: Data
    /// What a screen reader says it is.
    var label = "The whiteboard at the end"
    /// The tallest the card is, its margin included; a taller picture is scaled down to fit.
    var maxHeight: CGFloat = 484
    /// The card takes the width it is given, the picture centred on it, as tall as the picture at that width (never more than
    /// `maxHeight`): a design's board across the page.
    var fills = false

    var body: some View {
        if let image = NSImage(data: png) {
            let size = image.size
            Image(nsImage: image)
                .resizable()
                .interpolation(.high)
                .aspectRatio(contentMode: .fit)
                // The picture is taken at up to twice its size on the board; shown at board size.
                .frame(maxWidth: min(size.width / 2, 820), maxHeight: maxHeight - 24, alignment: .leading)
                .frame(maxWidth: fills ? .infinity : nil)
                .padding(12)
                .background(Color.white, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
                .accessibilityLabel(label)
        }
    }
}

/// Code on a quiet block, monospaced and selectable, in the editor's colours when its language is known. A long line wraps: a
/// sideways scroll hid its end behind a scroller that only shows while scrolling.
struct CodeBlock: View {
    let code: String
    /// A language name or file extension (`CodeColours`); empty leaves the code plain.
    var language = ""

    var body: some View {
        Text(CodeColours.attributed(code.trimmingCharacters(in: .newlines), language: language))
            .font(.mono(13))
            .lineSpacing(5)
            .foregroundStyle(Palette.label)
            .textSelection(.enabled)
            .fixedSize(horizontal: false, vertical: true)
            .padding(18)
            .frame(maxWidth: .infinity, alignment: .leading)
            .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

/// The whole conversation, opened at a line which is washed in accent for a moment.
private struct TranscriptSheet: View {
    let document: ReportDocument
    let highlighted: UUID?
    @State private var washed: UUID?
    @Environment(\.dismiss) private var dismiss

    var body: some View {
        VStack(spacing: 0) {
            SheetHeader(title: "Transcript", subtitle: document.problem.title) {
                Button("Done") { dismiss() }
                    .buttonStyle(.primary)
                    .keyboardShortcut(.defaultAction)
            }
            Hairline()
            ScrollViewReader { proxy in
                ScrollView {
                    LazyVStack(alignment: .leading, spacing: 2) {
                        ForEach(document.transcript) { entry in
                            TranscriptLine(entry: entry, interviewerName: document.interviewerName, highlighted: entry.id == washed)
                                .id(entry.id)
                        }
                    }
                    .padding(.horizontal, 24)
                    .padding(.vertical, 16)
                }
                .onAppear {
                    guard let highlighted else { return }
                    washed = highlighted
                    DispatchQueue.main.async { proxy.scrollTo(highlighted, anchor: .center) }
                    DispatchQueue.main.asyncAfter(deadline: .now() + 1.5) {
                        withAnimation(.easeOut(duration: 0.6)) { washed = nil }
                    }
                }
            }
        }
        .background(Palette.panel)
        .frame(width: 620, height: 680)
    }
}
