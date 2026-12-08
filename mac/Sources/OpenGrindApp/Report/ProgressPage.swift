import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Your progress: each kind of interview's skills and verdicts over time, opened from History's "Your progress" ("progress" in
/// `historyPath`). A tab per kind that has a report (`ProgressData`): the radar of the latest report over the one four weeks before
/// it, each skill's line, the weakest skill, the one that rose most, and the last verdicts, each opening its report.
struct ProgressPage: View {
    let app: AppModel
    @State private var tabs: [ProgressData]?
    @State private var track: ProgressTrack = .coding
    @State private var focused: String?
    @State private var width: CGFloat = 0

    var body: some View {
        VStack(spacing: 0) {
            PageActions(backTitle: app.backTitle, back: { app.back() })
                .zIndex(1)
            Hairline()
                .pageMargins()
                .zIndex(1)
            ScrollView {
                VStack(alignment: .leading, spacing: 0) {
                    let shown = tabs?.first { $0.track == track } ?? tabs?.first
                    ReportHeader(kind: .progress, title: "Your progress", facts: shown.map { [$0.summary] } ?? [])
                    if let tabs {
                        if let shown {
                            if tabs.count > 1 {
                                ChoiceTrack(options: tabs.map(\.track), selection: $track, title: \.title, compact: true)
                                    .fixedSize()
                                    .padding(.top, 14)
                            }
                            page(shown)
                        } else {
                            EmptyNote(systemImage: PageKind.progress.symbol, title: "No interview reports yet",
                                      message: "Your skills and verdicts over time show here once an interview has its report.")
                                .frame(maxWidth: .infinity)
                                .padding(.top, 60)
                        }
                    } else {
                        LoadingSkeleton(shape: .page)
                            .padding(.top, 24)
                    }
                }
                // The width inside the margins, as Windows measures it.
                .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
                .pageMargins()
                .padding(.top, 28)
                .padding(.bottom, 56)
            }
        }
        .task {
            if let kept = app.memo(Self.trackMemo).flatMap(ProgressTrack.init(rawValue:)) { track = kept }
            let loaded = await app.progressTabs()
            if !loaded.contains(where: { $0.track == track }), let first = loaded.first { track = first.track }
            tabs = loaded
        }
        .onChange(of: track) { app.setMemo(Self.trackMemo, track.rawValue) }
    }

    /// The tab on screen, kept with the page's place on the trail: Back from a verdict's report comes back to it.
    static let trackMemo = "progressTrack"

    private func page(_ data: ProgressData) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            let stacked = width < Self.radarRoom + 560
            let layout = stacked ? AnyLayout(VStackLayout(alignment: .leading, spacing: 24)) : AnyLayout(HStackLayout(alignment: .top, spacing: 32))
            layout {
                radar(data)
                lines(data, columns: Self.lineColumns(stacked ? width : width - Self.radarRoom - 32))
            }
            .padding(.top, 18)
            highlights(data)
                .padding(.top, 24)
        }
        .id(data.track)
    }

    @ViewBuilder private func radar(_ data: ProgressData) -> some View {
        let skills = data.radar.map { SkillScore(id: $0.skill.id, name: $0.skill.name, score: $0.score) }
        if skills.count >= 3 {
            VStack(alignment: .leading, spacing: 6) {
                SectionLabel(data.compared == nil ? "Now" : "Now and before")
                // What the dashed outline is, as the chart's key: right with it, not under the chart's empty corners.
                if let compared = data.compared, let latest = data.latest {
                    DashedNote(text: "Your report of \(ProgressData.day(compared.date)); the filled one is \(ProgressData.day(latest.date))'s")
                }
                SkillRadar(skills: skills, focused: $focused, maxScore: ProgressData.maxScore, earlier: data.compared?.scores)
                    .padding(.top, 6)
            }
        }
    }

    /// The width the radar takes beside the skill cards: its chart with five skills' names, and a little over.
    static let radarRoom: CGFloat = 300

    /// How many skill cards go across: three where each still holds a long skill's name and its change, two below that.
    static func lineColumns(_ width: CGFloat) -> Int { width >= 540 ? 3 : 2 }

    /// The skill cards in rows of `columns`, every card the same width, a short last row left open on the right.
    static func lineRows<Card>(_ cards: [Card], columns: Int) -> [[Card]] {
        stride(from: 0, to: cards.count, by: max(columns, 1)).map { Array(cards[$0..<min($0 + max(columns, 1), cards.count)]) }
    }

    @ViewBuilder private func lines(_ data: ProgressData, columns: Int) -> some View {
        let cards = data.lines
        VStack(alignment: .leading, spacing: 12) {
            HStack(alignment: .firstTextBaseline, spacing: 12) {
                SectionLabel("Each skill over time")
                Text(cards.isEmpty ? "One report so far" : "Your last \(min(data.reports.count, SkillTrendPoint.window)) reports")
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
            }
            if cards.isEmpty {
                Text("A line needs two reports. Each skill's shows here after your next interview of this kind.")
                    .font(.ui(13))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
            } else {
                VStack(spacing: 12) {
                    ForEach(Array(Self.lineRows(cards.map { $0 }, columns: columns).enumerated()), id: \.offset) { _, row in
                        EqualColumns(count: columns, spacing: 12) {
                            ForEach(row, id: \.skill) { card in
                                TrendCard(name: card.skill.name, values: card.values, maxScore: ProgressData.maxScore)
                                    .frame(maxWidth: .infinity, maxHeight: .infinity)
                                    .onHover { inside in
                                        withAnimation(.easeOut(duration: 0.14)) { focused = inside ? card.skill.id : (focused == card.skill.id ? nil : focused) }
                                    }
                            }
                        }
                    }
                }
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
    }

    private func highlights(_ data: ProgressData) -> some View {
        let count = 1 + (data.weakest == nil ? 0 : 1) + (data.mostImproved == nil ? 0 : 1)
        // Side by side, each an equal share, once the page is wide enough; one under the other below that.
        let layout = width < 760 ? AnyLayout(VStackLayout(alignment: .leading, spacing: 12)) : AnyLayout(EqualColumns(count: count, spacing: 14))
        return layout {
            if let weakest = data.weakest {
                HighlightCard(title: "Weakest skill", tint: Palette.warning, fill: Palette.warningFill) {
                    Text("\(weakest.skill.name) · \(weakest.score)/\(ProgressData.maxScore)")
                        .font(.ui(17, .bold))
                        .foregroundStyle(Palette.label)
                    Text(data.weakestNote ?? "Your lowest score in the latest report.")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                }
            }
            if let improved = data.mostImproved {
                HighlightCard(title: "Most improved", tint: Palette.positive) {
                    Text("\(improved.skill.name) · ▲ \(improved.change)")
                        .font(.ui(17, .bold))
                        .foregroundStyle(Palette.label)
                    Text("\(improved.from) → \(improved.to) since \(ProgressData.day(improved.since)).")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                }
            }
            HighlightCard(title: "Verdicts", tint: Palette.label2) {
                ChipFlow(spacing: 6) {
                    ForEach(data.verdicts, id: \.id) { report in
                        VerdictChip(report: report) { app.openReport(report.id) }
                    }
                }
                .padding(.vertical, 2)
                if let note = data.verdictNote {
                    Text(note).font(.ui(12.5)).foregroundStyle(Palette.label2)
                }
            }
        }
    }
}

/// A short dashed stroke and what the dashes are, under a radar.
private struct DashedNote: View {
    let text: String

    var body: some View {
        HStack(spacing: 6) {
            Path { p in p.move(to: CGPoint(x: 0, y: 1)); p.addLine(to: CGPoint(x: 16, y: 1)) }
                .stroke(Palette.label3, style: StrokeStyle(lineWidth: 1.5, dash: [4, 3]))
                .frame(width: 16, height: 2)
            Text(text)
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
        }
        .accessibilityElement(children: .combine)
    }
}

/// One of the three cards under the radar and the lines: a coloured label, then what it says.
private struct HighlightCard<Content: View>: View {
    let title: String
    let tint: Color
    var fill: Color? = nil
    @ViewBuilder var content: Content

    var body: some View {
        VStack(alignment: .leading, spacing: 6) {
            SectionLabel(title, color: tint)
            content
        }
        .padding(.horizontal, 16)
        .padding(.vertical, 12)
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        .background(fill ?? Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

/// One report's verdict as five small steps, the verdict's lit; it opens the report.
private struct VerdictChip: View {
    let report: ProgressReport
    let open: () -> Void
    @State private var hovering = false

    var body: some View {
        let step = report.overall.map(VerdictScale.step) ?? 0
        Button(action: open) {
            VStack(spacing: 2) {
                ForEach((0..<VerdictScale.names.count).reversed(), id: \.self) { index in
                    RoundedRectangle(cornerRadius: 1.5, style: .continuous)
                        .fill(index == step ? Palette.accent : index < step ? Palette.accent.opacity(0.28) : Palette.line)
                        .frame(height: 4)
                }
            }
            .padding(4)
            .frame(width: 26)
            .background(hovering ? Palette.fill : Color.clear, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .help("\(VerdictScale.names[step]), \(ProgressData.day(report.date)). Open the report")
        .accessibilityLabel("\(VerdictScale.names[step]), \(ProgressData.day(report.date))")
    }
}
