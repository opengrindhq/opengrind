import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// An online assessment's own page: both parts together, opened from its row's title in History ("run-<uuid>" in `historyPath`). The
/// tests passed across both parts as a count (no score: nothing real to base one on), a card per part with its tests at Submit and the
/// time it used, the run as one timeline, and what didn't pass. Each part's own page opens from its card.
struct AssessmentRunPage: View {
    let app: AppModel
    let runID: UUID
    @State private var data: AssessmentRunData?
    @State private var width: CGFloat = 0

    private var parts: [SessionHistoryEntry] {
        app.history.filter { $0.record.run?.id == runID }.sorted { ($0.record.run?.part ?? 0) < ($1.record.run?.part ?? 0) }
    }

    var body: some View {
        VStack(spacing: 0) {
            PageActions(backTitle: app.backTitle, back: { app.back() }) {
                Button { app.startAssessmentRun() } label: {
                    Label("Take another assessment", systemImage: PageKind.assessment.symbol)
                }
                .buttonStyle(.primary)
                .disabled(!app.canStartAssessmentRun())
                .help("A new run: a coding question, then an app task")
            }
            .zIndex(1)
            Hairline()
                .pageMargins()
                .zIndex(1)
            ScrollView {
                VStack(alignment: .leading, spacing: 0) {
                    ReportHeader(kind: .assessment, date: data?.date ?? parts.first?.date, title: AssessmentRunData.title,
                                 difficulty: data?.difficulty, facts: data?.facts ?? [])
                    if let data {
                        page(data)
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
        .task(id: [app.historyRead ? "read" : "unread"] + parts.map(\.id)) { await load() }
    }

    private func load() async {
        // Until History is read the run has no parts, and the page would say they never started.
        guard app.historyRead, !parts.isEmpty else { data = nil; return }
        let part1 = parts.first { $0.record.run?.part == 1 }
        let part2 = parts.first { $0.record.run?.part == 2 }
        data = await Task.detached {
            let directory = part2.map { SessionDirectory(url: $0.directory) }
            return AssessmentRunData.make(part1: part1, part2: part2, attempt: directory?.readCodebase(),
                                          reviewed: directory?.readCodebaseReport() != nil)
        }.value
    }

    private func page(_ data: AssessmentRunData) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            ViewThatFits(in: .horizontal) {
                HStack(alignment: .firstTextBaseline, spacing: 14) { headline(data); sentence(data) }
                VStack(alignment: .leading, spacing: 6) { headline(data); sentence(data) }
            }
            .padding(.top, 20)
            let layout = width < 720 ? AnyLayout(VStackLayout(alignment: .leading, spacing: 14)) : AnyLayout(EqualColumns(count: 2, spacing: 14))
            layout {
                ForEach(data.parts, id: \.number) { part in
                    PartCard(part: part) { if let id = part.id { app.openReport(id) } }
                }
            }
            .padding(.top, 16)
            VStack(alignment: .leading, spacing: 10) {
                SectionLabel("How the run went")
                RunTimeline(data: data)
            }
            .padding(.top, 26)
            VStack(alignment: .leading, spacing: 12) {
                SectionLabel("What didn't pass")
                ForEach(data.parts, id: \.number) { part in
                    VStack(alignment: .leading, spacing: 4) {
                        Text("Part \(part.number) · \(part.kind)")
                            .font(.ui(13, .semibold))
                            .foregroundStyle(Palette.label)
                        if part.missed.isEmpty {
                            Label("Every test passed.", systemImage: "checkmark.circle.fill")
                                .font(.ui(13))
                                .foregroundStyle(Palette.positive)
                        }
                        ForEach(part.missed, id: \.self) { line in
                            Text(line)
                                .font(.ui(13))
                                .foregroundStyle(Palette.label2)
                                .fixedSize(horizontal: false, vertical: true)
                        }
                    }
                }
            }
            .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
            .padding(.top, 26)
        }
    }

    private func headline(_ data: AssessmentRunData) -> some View {
        Text(data.headline)
            .display(34, .bold)
            .foregroundStyle(Palette.label)
            .lineLimit(1)
            .fixedSize()
    }

    private func sentence(_ data: AssessmentRunData) -> some View {
        Text(data.line)
            .font(.ui(16))
            .foregroundStyle(Palette.label2)
            .fixedSize(horizontal: false, vertical: true)
    }
}

/// One part: its tests at Submit and the time it used, each with a bar, then what it ran in.
private struct PartCard: View {
    let part: AssessmentRunData.Part
    let open: () -> Void

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(alignment: .firstTextBaseline) {
                SectionLabel("Part \(part.number) · \(part.kind)")
                Spacer(minLength: 8)
                if part.started {
                    Button(action: open) {
                        HStack(spacing: 4) {
                            Text("Open")
                            Image(systemName: "chevron.right").font(.ui(10, .semibold))
                        }
                    }
                    .buttonStyle(.secondary)
                    .help("This part's own page")
                }
            }
            Text(part.title)
                .font(.ui(16, .bold))
                .foregroundStyle(part.started ? Palette.label : Palette.label3)
                .lineLimit(2)
                .padding(.top, 4)
            HStack(alignment: .top, spacing: 16) {
                figure("Tests at Submit", value: part.tests.map { "\($0.passed)/\($0.total)" } ?? "None", unit: nil,
                       tone: part.tests.map { $0.passed == $0.total && $0.total > 0 ? Palette.positive : Palette.warning },
                       fraction: part.tests.map { $0.total > 0 ? Double($0.passed) / Double($0.total) : 0 },
                       bar: Palette.positive, track: part.tests == nil ? Palette.line : Palette.negativeFill)
                figure("Time used", value: part.minutesUsed.map(String.init) ?? "—", unit: "of \(part.minutesAllowed) min", tone: nil,
                       fraction: part.minutesUsed.map { min(1, Double($0) / Double(max(part.minutesAllowed, 1))) },
                       bar: Palette.accent, track: Palette.line)
            }
            .padding(.top, 10)
            Text(part.detail)
                .font(.ui(12))
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.top, 10)
        }
        .padding(.horizontal, 16)
        .padding(.vertical, 14)
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        .background(Palette.card, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }

    private func figure(_ label: String, value: String, unit: String?, tone: Color?, fraction: Double?, bar: Color, track: Color) -> some View {
        VStack(alignment: .leading, spacing: 4) {
            Text(label).font(.ui(11)).foregroundStyle(Palette.label2)
            HStack(alignment: .firstTextBaseline, spacing: 5) {
                Text(value).display(24, .heavy).foregroundStyle(tone ?? Palette.label)
                if let unit { Text(unit).font(.ui(13)).foregroundStyle(Palette.label2) }
            }
            GeometryReader { proxy in
                ZStack(alignment: .leading) {
                    Capsule().fill(track)
                    Capsule().fill(bar).frame(width: proxy.size.width * (fraction ?? 0))
                }
            }
            .frame(height: 6)
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .accessibilityElement(children: .ignore)
        .accessibilityLabel(label)
        .accessibilityValue(value + (unit.map { " \($0)" } ?? ""))
    }
}

/// The run end to end: the parts as bands, one after the other, each as long as its minutes; under them every run as a dot and each
/// part's Submit as a chip with its tests.
private struct RunTimeline: View {
    let data: AssessmentRunData

    private static let labelWidth: CGFloat = 70
    private static let step = 15

    var body: some View {
        let total = Double(max(data.allowedMinutes, 1))
        VStack(alignment: .leading, spacing: 8) {
            lane("") { width in
                ForEach(Array(stride(from: 0, through: data.allowedMinutes, by: Self.step)), id: \.self) { minute in
                    Text("\(minute)")
                        .font(.mono(10))
                        .foregroundStyle(Palette.label3)
                        .fixedSize()
                        .position(x: width * Double(minute) / total, y: 7)
                }
            }
            .frame(height: 14)
            lane("Parts") { width in
                ForEach(Array(zip(data.parts, data.offsets)), id: \.0.number) { part, offset in
                    let x = width * offset / total, w = width * Double(part.minutesAllowed) / total
                    RoundedRectangle(cornerRadius: 6, style: .continuous)
                        .fill(part.started ? Palette.accentTint : Palette.fill)
                        .overlay(alignment: .leading) {
                            Text("Part \(part.number) · \(part.kind.lowercased())")
                                .font(.ui(11.5, .medium))
                                .foregroundStyle(part.started ? Palette.accentText : Palette.label3)
                                .lineLimit(1)
                                .padding(.horizontal, 8)
                        }
                        .frame(width: max(w - 2, 0), height: 26)
                        .position(x: x + w / 2, y: 13)
                }
            }
            .frame(height: 26)
            lane("Runs") { width in
                ForEach(Array(zip(data.parts, data.offsets)), id: \.0.number) { part, offset in
                    ForEach(Array(part.marks.enumerated()), id: \.offset) { _, mark in
                        let minute = offset + min(mark.minute, Double(part.minutesAllowed))
                        let x = width * minute / total
                        let passed = mark.total > 0 && mark.passed == mark.total
                        if mark.submit {
                            let words = "\(mark.passed)/\(mark.total)"
                            // Its width at 10.5 pt mono, and its padding: the chip is held inside the lane.
                            let half = (CGFloat(words.count) * 6.4 + 10) / 2
                            Text(words)
                                .font(.mono(10.5, .medium))
                                .foregroundStyle(passed ? Palette.positive : Palette.warning)
                                .padding(.horizontal, 5)
                                .frame(height: 18)
                                .background(passed ? Palette.positiveFill : Palette.warningFill, in: Capsule())
                                .fixedSize()
                                .position(x: min(max(x, half), max(half, width - half)), y: 11)
                                .help("Submit: \(mark.passed) of \(mark.total) tests")
                        } else {
                            Circle()
                                .fill(passed ? Palette.positive : Palette.label3)
                                .frame(width: 7, height: 7)
                                .position(x: x, y: 11)
                                .help("Run: \(mark.passed) of \(mark.total) tests")
                        }
                    }
                }
            }
            .frame(height: 22)
        }
        .padding(14)
        .background(Palette.card, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .accessibilityElement(children: .ignore)
        .accessibilityLabel("The run's timeline")
        .accessibilityValue(data.parts.map { "Part \($0.number), \($0.marks.count) runs" }.joined(separator: ", "))
    }

    /// A row with its name on the left and its marks laid over the rest, minute 0 at the left edge.
    private func lane<Content: View>(_ name: String, @ViewBuilder content: @escaping (CGFloat) -> Content) -> some View {
        HStack(spacing: 10) {
            Text(name)
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
                .frame(width: Self.labelWidth, alignment: .leading)
            GeometryReader { proxy in
                ZStack(alignment: .topLeading) {
                    content(proxy.size.width)
                }
                .frame(width: proxy.size.width, height: proxy.size.height, alignment: .topLeading)
            }
            .padding(.horizontal, 8)
        }
    }
}
