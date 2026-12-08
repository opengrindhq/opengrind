import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// A moment a score rests on, for a report whose evidence is the work log rather than quotes (Codebase): the number its pin has on
/// the timeline, a small caption (time and what happened) and the comment.
struct SkillMoment: Hashable {
    var number: Int?
    var caption: String
    var text: String
}

/// One skill's row: what `SkillScoreRows` draws, ready to show.
struct SkillScoreRow: Identifiable, Equatable {
    /// The skill's id: a rubric dimension's or a Codebase dimension's raw value, as the radar's `focused` uses.
    var id: String
    var name: String
    /// nil: not scored ("Not scored" in place of the bar).
    var score: Int?
    var summary: String
    var quotes: [Report.EvidenceQuote] = []
    var moments: [SkillMoment] = []
    /// The report's quotes were looked up and none backs this score: say so under the summary.
    var noQuote = false
    /// Since the last report on this same question (`EarlierScores`); nil when there is none.
    var change: Int? = nil
    /// This skill over the last reports in this format, oldest first, this one last; fewer than two draw no line.
    var trend: [Int] = []

    var opens: Bool { !quotes.isEmpty || !moments.isEmpty }
}

extension SkillScoreRow {
    /// An interview report's rows in rubric order: the change since `earlier`, and the line from `history` up to this report (started
    /// at `date`), with this report's score as its last point. Give it `AppModel.skillHistory(format:round:before: date)`: the reports
    /// before this one, so an old report's line isn't cut off by newer ones.
    static func rows(_ report: Report, format: SessionFormat, round: DesignRound = .hld, date: Date, earlier: EarlierScores?,
                     history: [SkillTrendPoint]) -> [SkillScoreRow] {
        let before = history.filter { $0.date < date.addingTimeInterval(-1) }.suffix(SkillTrendPoint.window - 1)
        return report.dimensionsInRubricOrder(for: format, round: round).map { row in
            let raw = row.dimension.rawValue
            return SkillScoreRow(
                id: raw, name: Format.rubricDimension(row.dimension), score: row.score, summary: row.summary, quotes: row.shownEvidence,
                noQuote: report.lacksQuote(row), change: earlier?.scores[raw].map { row.score - $0 },
                trend: before.compactMap { $0.scores[row.dimension] } + [row.score])
        }
    }
}

/// The skills as rows: name, a bar of segments (one per point of the scale), "s/N", the change since last time on this question,
/// the line over the last reports in this format, and a chevron that opens the summary and the quotes or moments behind the score.
/// Hovering a row picks the skill out on the radar, through `focused`.
///
///     SkillScoreRows(rows: SkillScoreRow.rows(report, format: f, date: d, earlier: earlier, history: points), maxScore: 5,
///                    focused: $skillFocus, jump: jump)
///
/// `maxScore` is 5, or 4 for a Codebase review. `jump` opens the transcript at a quote's minute.
struct SkillScoreRows: View {
    let rows: [SkillScoreRow]
    var maxScore = 5
    var title = "Your skills"
    @Binding var focused: String?
    var jump: (Double) -> Void = { _ in }
    /// Opens a row from outside, as a timeline pin's "Show under its score" does: a new request opens its row.
    var openRequest: OpenRequest? = nil
    @State private var open: String?

    struct OpenRequest: Equatable {
        var id: String
        /// Tells one request for the same row from the next.
        var serial: Int
    }

    /// A row's view id, to scroll the page to it.
    static func rowID(_ id: String) -> String { "skill-row-\(id)" }

    static let nameWidth: CGFloat = 150
    static let barWidth: CGFloat = 150
    static let scoreWidth: CGFloat = 40
    static let changeWidth: CGFloat = 46
    static let trendWidth: CGFloat = 90
    static let gap: CGFloat = 12

    /// How many segments a score fills, kept within the bar.
    static func filled(_ score: Int?, of maxScore: Int) -> Int { min(max(score ?? 0, 0), maxScore) }

    /// "▲ 1", "▼ 2", "—" for no change; nil when there was no earlier report.
    static func changeText(_ change: Int?) -> String? {
        guard let change else { return nil }
        return change > 0 ? "▲ \(change)" : change < 0 ? "▼ \(-change)" : "—"
    }

    static func spokenScore(_ score: Int, of maxScore: Int) -> String { "\(score) out of \(maxScore)" }

    /// The trend column's heading: "Last 4" for the longest line shown; nil when no row has a line.
    static func trendHeading(_ rows: [SkillScoreRow]) -> String? {
        let longest = rows.map(\.trend.count).max() ?? 0
        return longest >= 2 ? "Last \(longest)" : nil
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            SectionLabel(title)
            header.padding(.top, 8)
            ForEach(rows) { row in
                Hairline()
                SkillScoreLine(row: row, maxScore: maxScore, focused: focused == row.id, isOpen: open == row.id, jump: jump) {
                    withAnimation(.spring(duration: 0.32, bounce: 0.06)) { open = open == row.id ? nil : row.id }
                }
                .onHover { inside in
                    withAnimation(.easeOut(duration: 0.14)) { focused = inside ? row.id : (focused == row.id ? nil : focused) }
                }
                .id(Self.rowID(row.id))
            }
            Hairline()
        }
        .onChange(of: openRequest) { _, request in
            guard let request else { return }
            withAnimation(.spring(duration: 0.32, bounce: 0.06)) { open = request.id }
        }
    }

    private var header: some View {
        HStack(spacing: Self.gap) {
            Spacer().frame(minWidth: 0, maxWidth: .infinity)
            Color.clear.frame(width: Self.barWidth, height: 1)
            heading("Score").frame(width: Self.scoreWidth, alignment: .leading)
            heading(rows.contains { $0.change != nil } ? "Change" : "").frame(width: Self.changeWidth, alignment: .leading)
                .help("Since your last report on this question")
            heading(Self.trendHeading(rows) ?? "").frame(width: Self.trendWidth, alignment: .leading)
                .help("Your last reports in this format")
            Color.clear.frame(width: 10, height: 1)
        }
        .padding(.horizontal, 6)
        .padding(.bottom, 4)
    }

    private func heading(_ text: String) -> some View {
        Text(text).font(.ui(10.5)).foregroundStyle(Palette.label3).lineLimit(1)
    }
}

/// One row of `SkillScoreRows`.
private struct SkillScoreLine: View {
    let row: SkillScoreRow
    let maxScore: Int
    let focused: Bool
    let isOpen: Bool
    let jump: (Double) -> Void
    let toggle: () -> Void

    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            Button(action: toggle) {
                HStack(spacing: SkillScoreRows.gap) {
                    Text(row.name)
                        .font(.ui(13, .semibold))
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                        .frame(minWidth: 0, maxWidth: .infinity, alignment: .leading)
                        .help(row.name)
                    if let score = row.score {
                        ScoreSegments(score: score, maxScore: maxScore)
                            .frame(width: SkillScoreRows.barWidth)
                        Text("\(score)/\(maxScore)")
                            .font(.mono(12, .semibold))
                            .foregroundStyle(Palette.label)
                            .frame(width: SkillScoreRows.scoreWidth, alignment: .leading)
                            .accessibilityLabel(SkillScoreRows.spokenScore(score, of: maxScore))
                    } else {
                        Text("Not scored")
                            .font(.ui(11.5))
                            .foregroundStyle(Palette.label3)
                            .frame(width: SkillScoreRows.barWidth + SkillScoreRows.gap + SkillScoreRows.scoreWidth, alignment: .leading)
                    }
                    change.frame(width: SkillScoreRows.changeWidth, alignment: .leading)
                    Group {
                        if row.trend.count >= 2 {
                            Sparkline(values: row.trend, maxScore: maxScore, style: .row)
                                .frame(width: 88, height: 24)
                                .accessibilityLabel("Last \(row.trend.count) reports")
                                .accessibilityValue(row.trend.map(String.init).joined(separator: ", "))
                        } else {
                            Color.clear.frame(height: 24)
                        }
                    }
                    .frame(width: SkillScoreRows.trendWidth, alignment: .leading)
                    Image(systemName: "chevron.right")
                        .font(.ui(9.5, .bold))
                        .foregroundStyle(row.opens || !row.summary.isEmpty ? Palette.label3 : .clear)
                        .rotationEffect(.degrees(isOpen ? 90 : 0))
                        .frame(width: 10)
                }
                .padding(.vertical, 9)
                .padding(.horizontal, 6)
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .accessibilityHint(row.opens ? "Shows what this score rests on" : "Shows the summary")
            if isOpen {
                VStack(alignment: .leading, spacing: 10) {
                    if !row.summary.isEmpty {
                        Text(row.summary)
                            .font(.ui(12.5))
                            .lineSpacing(3)
                            .foregroundStyle(Palette.label2)
                            .textSelection(.enabled)
                            .fixedSize(horizontal: false, vertical: true)
                            .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                    }
                    if row.noQuote {
                        Text(Report.noQuoteLine)
                            .font(.ui(12))
                            .foregroundStyle(Palette.label3)
                            .fixedSize(horizontal: false, vertical: true)
                    }
                    ForEach(Array(row.quotes.enumerated()), id: \.offset) { _, quote in
                        SkillQuote(quote: quote, jump: jump)
                    }
                    ForEach(Array(row.moments.enumerated()), id: \.offset) { _, moment in
                        SkillMomentLine(moment: moment)
                    }
                }
                .padding(.horizontal, 6)
                .padding(.bottom, 12)
                .transition(.opacity)
            }
        }
        .background(focused ? Palette.accentTint.opacity(0.7) : .clear, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
    }

    @ViewBuilder private var change: some View {
        if let text = SkillScoreRows.changeText(row.change), let change = row.change {
            Text(text)
                .font(.ui(12, change == 0 ? .regular : .bold))
                .foregroundStyle(change > 0 ? Palette.positive : change < 0 ? Palette.negative : Palette.label3)
                .help("Since your last report on this question")
                .accessibilityLabel(change == 0 ? "No change since last time" : change > 0 ? "Up \(change) since last time" : "Down \(-change) since last time")
        } else {
            Color.clear.frame(height: 1)
        }
    }
}

/// A score as a bar of segments, one per point of the scale: filled in the score's colour, the rest the line colour.
struct ScoreSegments: View {
    let score: Int
    var maxScore = 5

    var body: some View {
        let filled = SkillScoreRows.filled(score, of: maxScore)
        HStack(spacing: 3) {
            ForEach(0..<max(maxScore, 1), id: \.self) { index in
                RoundedRectangle(cornerRadius: 2, style: .continuous)
                    .fill(index < filled ? Palette.skill(score, of: maxScore) : Palette.line)
                    .frame(height: 8)
            }
        }
        .accessibilityHidden(true)
    }
}

/// A quote behind a score, its time (which opens the transcript there) and why it matters.
private struct SkillQuote: View {
    let quote: Report.EvidenceQuote
    let jump: (Double) -> Void

    var body: some View {
        HStack(alignment: .firstTextBaseline, spacing: 8) {
            if let minute = quote.minute {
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
            VStack(alignment: .leading, spacing: 3) {
                Text(quote.isCode ? quote.quote : "“\(quote.quote)”")
                    .font(quote.isCode ? .system(size: 12, design: .monospaced) : .ui(13).italic())
                    .foregroundStyle(Palette.label)
                    .textSelection(.enabled)
                    .fixedSize(horizontal: false, vertical: true)
                if !quote.comment.isEmpty {
                    Text(quote.comment)
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
            .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
        }
    }
}

/// A work log moment behind a score, with its pin's number.
private struct SkillMomentLine: View {
    let moment: SkillMoment

    var body: some View {
        HStack(alignment: .firstTextBaseline, spacing: 10) {
            if let number = moment.number {
                Text("\(number)")
                    .font(.system(size: 10.5, weight: .bold, design: .rounded))
                    .foregroundStyle(Palette.accentText)
                    .frame(width: 18, height: 18)
                    .background(Palette.accentTint, in: Circle())
            }
            VStack(alignment: .leading, spacing: 2) {
                if !moment.caption.isEmpty {
                    Text(moment.caption).font(.ui(12)).foregroundStyle(Palette.label3)
                }
                Text(moment.text).font(.ui(13)).foregroundStyle(Palette.label).fixedSize(horizontal: false, vertical: true)
                    .textSelection(.enabled)
            }
            .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
        }
    }
}
