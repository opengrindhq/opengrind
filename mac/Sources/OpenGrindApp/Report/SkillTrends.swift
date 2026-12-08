import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// One past report's scores.
struct SkillTrendPoint: Equatable, Sendable {
    var date: Date
    var scores: [RubricDimension: Int]
}

extension SkillTrendPoint {
    /// Fewer reports than this show no trend: two points are a coincidence.
    static let minimumReports = 3
    /// The most reports a trend looks back over.
    static let window = 12

    /// The ids of the last `window` interview reports in this format started before `before` (any time when nil), newest first: the
    /// window is taken after the date, so an old report's line reaches back from it, not from today.
    nonisolated static func reportIDs(format: SessionFormat, round: DesignRound, before: Date?, window: Int,
                                      in history: [SessionHistoryEntry]) -> [String] {
        history
            .filter { $0.overall != nil && !$0.isLearn && !$0.isPractice && $0.problem.sessionFormat == format && $0.problem.designRound == round
                && $0.date < (before ?? .distantFuture) }
            .sorted { $0.date > $1.date }
            .prefix(window).map(\.id)
    }

    /// Where a score sits up a sparkline, 0 (the bottom, a 1) to 1 (the top, `maxScore`), kept within it.
    static func height(_ value: Int, of maxScore: Int) -> CGFloat {
        guard maxScore > 1 else { return 0 }
        return min(max(CGFloat(value - 1) / CGFloat(maxScore - 1), 0), 1)
    }
}

extension AppModel {
    /// The scores of the last `window` reports in this format started before `before` (all of them when nil), oldest first. A report's
    /// own rows ask for those before it, so an old report still has its earlier points.
    func skillHistory(format: SessionFormat, round: DesignRound = .hld, before: Date? = nil,
                      window: Int = SkillTrendPoint.window) async -> [SkillTrendPoint] {
        await reloadHistory()
        let ids = SkillTrendPoint.reportIDs(format: format, round: round, before: before, window: window, in: history)
        let store = self.store
        return await Task.detached {
            ids.compactMap { id -> SkillTrendPoint? in
                guard let saved = try? store.load(id: id), let report = saved.report else { return nil }
                return SkillTrendPoint(
                    date: saved.entry.date,
                    scores: Dictionary(report.dimensions.map { ($0.dimension, $0.score) }, uniquingKeysWith: { first, _ in first }))
            }.sorted { $0.date < $1.date }
        }.value
    }
}

/// Each skill over the person's past reports, once there are enough of them to mean something.
struct SkillTrends: View {
    let load: (() async -> [SkillTrendPoint])?
    let format: SessionFormat
    var round = DesignRound.hld
    @State private var points: [SkillTrendPoint] = []

    private static let gap: CGFloat = 14

    /// The cards row by row: three at most and never one alone, so every row reaches the column's right edge.
    static func rows<Card>(_ cards: [Card]) -> [[Card]] {
        var rows: [[Card]] = []
        var rest = cards[...]
        while !rest.isEmpty {
            let size = rest.count == 4 || rest.count == 2 ? 2 : min(rest.count, 3)
            rows.append(Array(rest.prefix(size)))
            rest = rest.dropFirst(size)
        }
        return rows
    }

    /// The skills with enough reports to draw a line.
    private var cards: [(dimension: RubricDimension, values: [Int])] {
        RubricDimension.dimensions(for: format, round: round).compactMap { dimension in
            let values = points.compactMap { $0.scores[dimension] }
            return values.count >= 2 ? (dimension, values) : nil
        }
    }

    var body: some View {
        // In a stack, not a Group: a `.task` on nothing never runs, and this starts as nothing.
        VStack(alignment: .leading, spacing: 0) {
            if points.count >= SkillTrendPoint.minimumReports {
                VStack(alignment: .leading, spacing: 12) {
                    HStack(alignment: .firstTextBaseline, spacing: 12) {
                        SectionLabel("Over time")
                        Text("Your last \(points.count) reports")
                            .font(.ui(12.5))
                            .foregroundStyle(Palette.label2)
                    }
                    VStack(spacing: Self.gap) {
                        ForEach(Array(Self.rows(cards).enumerated()), id: \.offset) { _, row in
                            HStack(spacing: Self.gap) {
                                ForEach(row, id: \.dimension) { card in
                                    TrendCard(dimension: card.dimension, values: card.values)
                                        .frame(maxWidth: .infinity)
                                }
                            }
                        }
                    }
                }
                .padding(.top, 40)
            }
        }
        .task {
            guard let load else { return }
            points = await load()
        }
    }
}

/// One skill's line over past reports, in a card: its name, how far it moved from first to last, and the line.
struct TrendCard: View {
    /// The skill's name: a rubric dimension's, or (Your progress) a Codebase dimension's.
    let name: String
    let values: [Int]
    var maxScore = 5

    init(name: String, values: [Int], maxScore: Int = 5) {
        self.name = name
        self.values = values
        self.maxScore = maxScore
    }

    init(dimension: RubricDimension, values: [Int], maxScore: Int = 5) {
        self.init(name: Format.rubricDimension(dimension), values: values, maxScore: maxScore)
    }

    private var change: Int { (values.last ?? 0) - (values.first ?? 0) }

    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            HStack {
                Text(name).font(.ui(12.5, .semibold)).foregroundStyle(Palette.label).lineLimit(1)
                Spacer(minLength: 6)
                Text(change == 0 ? "steady" : change > 0 ? "up \(change)" : "down \(-change)")
                    .font(.ui(11.5, .medium))
                    .foregroundStyle(change == 0 ? Palette.label3 : change > 0 ? Palette.positive : Palette.negative)
            }
            Sparkline(values: values, maxScore: maxScore)
                .frame(height: 38)
        }
        .padding(12)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .accessibilityElement(children: .ignore)
        .accessibilityLabel(name)
        .accessibilityValue(values.map(String.init).joined(separator: ", "))
    }
}

/// Scores 1 to `maxScore` as a line, the last one marked. `.card` fills under the line (a `TrendCard`); `.row` is a thin line
/// with a filled last dot, small enough for a skill's row.
struct Sparkline: View {
    enum Style { case card, row }

    let values: [Int]
    var maxScore = 5
    var style = Style.card

    var body: some View {
        // The drawing reads the accent outside this body; reading the theme here makes it follow a change.
        let _ = ColorTheme.current
        Canvas { context, size in
            guard !values.isEmpty else { return }
            let inset: CGFloat = style == .row ? 3 : 5
            func point(_ index: Int) -> CGPoint {
                let x = inset + (size.width - 2 * inset) * CGFloat(index) / CGFloat(max(values.count - 1, 1))
                let y = size.height - inset - (size.height - 2 * inset) * SkillTrendPoint.height(values[index], of: maxScore)
                return CGPoint(x: x, y: y)
            }
            var line = Path()
            for index in values.indices {
                if index == 0 { line.move(to: point(index)) } else { line.addLine(to: point(index)) }
            }
            if style == .row {
                context.stroke(line, with: .color(Palette.accent), style: StrokeStyle(lineWidth: 1.6, lineCap: .round, lineJoin: .round))
                let last = point(values.count - 1)
                context.fill(Path(ellipseIn: CGRect(x: last.x - 2.6, y: last.y - 2.6, width: 5.2, height: 5.2)), with: .color(Palette.accent))
                return
            }
            var area = line
            area.addLine(to: CGPoint(x: point(values.count - 1).x, y: size.height))
            area.addLine(to: CGPoint(x: point(0).x, y: size.height))
            area.closeSubpath()
            context.fill(area, with: .linearGradient(
                Gradient(colors: [Palette.accent.opacity(0.22), Palette.accent.opacity(0)]),
                startPoint: CGPoint(x: 0, y: 0), endPoint: CGPoint(x: 0, y: size.height)))
            context.stroke(line, with: .linearGradient(
                Gradient(colors: [Palette.accent, Palette.accent2]), startPoint: .zero, endPoint: CGPoint(x: size.width, y: 0)),
                style: StrokeStyle(lineWidth: 2, lineCap: .round, lineJoin: .round))
            let last = point(values.count - 1)
            let dot = CGRect(x: last.x - 3.5, y: last.y - 3.5, width: 7, height: 7)
            context.fill(Path(ellipseIn: dot), with: .color(Palette.panel))
            context.stroke(Path(ellipseIn: dot), with: .color(Palette.accentStroke), lineWidth: 2)
        }
    }
}

/// The scores of the last attempt at the same question before this one, for the radar's dashed outline.
struct EarlierScores: Equatable, Sendable {
    var date: Date
    /// By skill id: a rubric dimension's or a Codebase dimension's raw value.
    var scores: [String: Int]
    /// That report's verdict, for the verdict scale's dashed step; nil for a Codebase report with none.
    var overall: Report.HireSignal? = nil
}

extension EarlierScores {
    /// The interview report before `sessionID` (started at `date`) on the same question, if there is one. It needs only the
    /// session's own id and date, not its row: a report shown as the interview ends isn't in History's list yet.
    nonisolated static func interview(before sessionID: String, date: Date, problemID: String, in history: [SessionHistoryEntry],
                                      store: SessionStore) -> EarlierScores? {
        let candidates = history
            .filter { $0.id != sessionID && $0.problem.id == problemID && $0.overall != nil && !$0.isLearn && !$0.isPractice && $0.date < date }
            .sorted { $0.date > $1.date }
        for entry in candidates {
            guard let report = (try? store.load(id: entry.id))?.report else { continue }
            return EarlierScores(date: entry.date, scores: Dictionary(
                report.dimensions.map { ($0.dimension.rawValue, $0.score) }, uniquingKeysWith: { first, _ in first }), overall: report.overall)
        }
        return nil
    }

    /// The Codebase report or review before `sessionID` on the same question, of the same kind (an Interview's report, or a
    /// With AI practice's review), the same format (With AI or not scores other skills) and the same scale (an old Interview's
    /// report is on 4), if there is one.
    nonisolated static func codebase(before sessionID: String, interview: Bool, in history: [SessionHistoryEntry]) -> EarlierScores? {
        guard let current = history.first(where: { $0.id == sessionID }) else { return nil }
        let scale = SessionDirectory(url: current.directory).readCodebaseReport()?.maxScore
        let candidates = history
            .filter { $0.id != sessionID && $0.problem.id == current.problem.id && $0.record.codebaseFormat != nil && $0.date < current.date
                && ($0.practice?.codebaseInterview == true) == interview && $0.record.codebaseFormat == current.record.codebaseFormat }
            .sorted { $0.date > $1.date }
        for entry in candidates {
            guard let report = SessionDirectory(url: entry.directory).readCodebaseReport(), scale == nil || report.maxScore == scale else { continue }
            let scores = report.dimensions.compactMap { d in d.score.map { (d.dimension.rawValue, $0) } }
            guard !scores.isEmpty else { continue }
            return EarlierScores(date: entry.date, scores: Dictionary(scores, uniquingKeysWith: { first, _ in first }), overall: report.overall)
        }
        return nil
    }

    /// The scores of the last `window` Codebase reports of one kind (Interview or review) and format, on one scale (`maxScore`),
    /// oldest first: a Codebase skill's line, as `AppModel.skillHistory` is an interview skill's.
    /// `before`: only reports started before it (any time when nil), as a report's own line wants those before it.
    nonisolated static func codebaseHistory(interview: Bool, format: CodebaseFormat, scale: Int, before: Date? = nil,
                                            window: Int = SkillTrendPoint.window, in history: [SessionHistoryEntry]) -> [EarlierScores] {
        var points: [EarlierScores] = []
        for entry in history.sorted(by: { $0.date > $1.date })
        where entry.record.codebaseFormat == format && (entry.practice?.codebaseInterview == true) == interview
            && before.map({ entry.date < $0 }) ?? true {
            guard points.count < window else { break }
            guard let report = SessionDirectory(url: entry.directory).readCodebaseReport(), report.maxScore == scale else { continue }
            let scores = report.dimensions.compactMap { d in d.score.map { (d.dimension.rawValue, $0) } }
            guard !scores.isEmpty else { continue }
            points.append(EarlierScores(date: entry.date, scores: Dictionary(scores, uniquingKeysWith: { first, _ in first }), overall: report.overall))
        }
        return points.reversed()
    }
}

extension AppModel {
    func earlierInterviewScores(before sessionID: String, date: Date, problemID: String) async -> EarlierScores? {
        let history = self.history, store = self.store
        return await Task.detached { EarlierScores.interview(before: sessionID, date: date, problemID: problemID, in: history, store: store) }.value
    }

    /// `EarlierScores.codebaseHistory` off the main thread.
    func codebaseSkillHistory(interview: Bool, format: CodebaseFormat, scale: Int, before: Date? = nil,
                              window: Int = SkillTrendPoint.window) async -> [EarlierScores] {
        let history = self.history
        return await Task.detached {
            EarlierScores.codebaseHistory(interview: interview, format: format, scale: scale, before: before, window: window, in: history)
        }.value
    }

    func earlierCodebaseScores(before sessionID: String, interview: Bool) async -> EarlierScores? {
        let history = self.history
        return await Task.detached { EarlierScores.codebase(before: sessionID, interview: interview, in: history) }.value
    }
}
