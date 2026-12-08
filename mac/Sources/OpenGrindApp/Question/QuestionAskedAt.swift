import OpenGrindSession
import SwiftUI

/// When and where the question was asked: the figures, then one table of every company's months, with all of them on top.
/// Counts come from the evidence summary; the months from the question's sightings; the rows from its own sightings file.
/// This tab is the one place the evidence numbers are shown.
struct QuestionAskedAtTab: View {
    @Bindable var app: AppModel
    let id: String
    /// Nil while loading.
    let sightings: [Sighting]?
    let addSighting: () -> Void
    static let windowKey = "question.evidenceWindow"
    @AppStorage(QuestionAskedAtTab.windowKey) private var storedWindow = EvidenceWindow.months12
    @State private var expanded: Set<String> = []
    @State private var showingAll: Set<String> = []
    @State private var showingAllCompanies = false
    /// How many companies show before "Show all".
    static let shortCompanies = 15
    @State private var width: CGFloat = 1000

    /// The windows every figure here has a count for. The company counts (`qc`) go back six months
    /// at the least, so there is no 3-month choice: it would show six months' companies under it.
    static let windows: [EvidenceWindow] = [.months6, .months12, .ever]

    /// The window shown: the one chosen, unless it was a window no longer offered.
    static func shownWindow(_ stored: EvidenceWindow) -> EvidenceWindow { windows.contains(stored) ? stored : .months12 }

    /// The number on this tab's button: what the tab itself shows at the window chosen, so the two always agree.
    static func tabCount(_ evidence: QuestionEvidence?, stored: EvidenceWindow) -> Int {
        evidence?.times(in: shownWindow(stored)) ?? 0
    }

    private var window: EvidenceWindow { Self.shownWindow(storedWindow) }

    private var evidence: QuestionEvidence? { app.questionEvidence(id) }

    var body: some View {
        if let evidence, evidence.total > 0 {
            VStack(alignment: .leading, spacing: 18) {
                stats(evidence)
                yourTaps
                VStack(alignment: .leading, spacing: 12) {
                    heading
                    table(evidence)
                }
                KnownAt(app: app, id: id)
            }
            // The company that asked it most opens with its times showing, so the rows read as
            // something that opens.
            .onAppear {
                if expanded.isEmpty, let top = evidence.companies(in: window).first?.id { expanded.insert(top) }
            }
        } else {
            let yours = app.progress.taps.contains { $0.question == id }
            VStack(alignment: .leading, spacing: 0) {
                yourTaps
                KnownAt(app: app, id: id)
                EmptyNote(systemImage: "building.2", title: yours ? "Only you so far" : "No reports yet",
                          message: yours ? "Add another if you were asked it again."
                                         : "Nobody has said a company asked them this yet. Be the first: if you were asked it in an interview, add it.") {
                    addButton
                }
                .padding(.top, 30)
            }
        }
    }

    static func title(_ window: EvidenceWindow) -> String {
        switch window {
        case .days30: "1 mo"
        case .days90: "3 mo"
        case .months6: "6 mo"
        case .months12: "12 mo"
        case .ever: "All"
        }
    }

    private var addButton: some View {
        Button(action: addSighting) {
            HStack(spacing: 5) {
                Image(systemName: "plus").font(.ui(11, .bold))
                Text("I was asked this too")
            }
        }
        .buttonStyle(TintButtonStyle())
        .help("Add a time a company asked you this")
    }

    /// The three figures and the button on one row, or the button under them when the column
    /// is too narrow for both: a figure never wraps and the button is never cut.
    private func stats(_ evidence: QuestionEvidence) -> some View {
        let figures = HStack(alignment: .bottom, spacing: 32) {
            Stat(label: window == .ever ? "Times · all time" : "Times · \(Self.title(window))", value: "\(evidence.times(in: window))")
            Stat(label: "Companies", value: "\(evidence.companies(in: window).count)")
            Stat(label: "Last asked", value: Ago.month(evidence.last))
        }
        .fixedSize()
        return ViewThatFits(in: .horizontal) {
            HStack(alignment: .bottom, spacing: 12) {
                figures
                Spacer(minLength: 12)
                addButton.fixedSize()
            }
            VStack(alignment: .leading, spacing: 14) {
                figures
                addButton.fixedSize()
            }
        }
    }

    /// "You added Google, last month": a month's date reads as every other time on this page does.
    static func addedLine(company: String, month: String, now: Date = Date()) -> String {
        "You added \(company), \(ExploreText.month(month, now: now)?.lowercased() ?? MonthName.title(month))"
    }

    /// What you added here.
    @ViewBuilder private var yourTaps: some View {
        let taps = app.progress.taps.filter { $0.question == id }
        if let last = taps.last {
            HStack(spacing: 7) {
                Image(systemName: "checkmark.circle.fill").foregroundStyle(Palette.positive)
                middotted(
                    [Self.addedLine(company: app.companyName(last.company), month: last.month)]
                        + (taps.count > 1 ? ["\(taps.count) in all"] : []))
            }
            .font(.ui(12))
        }
    }

    // MARK: The table

    private var stillCounting: some View {
        HStack(spacing: 5) {
            RoundedRectangle(cornerRadius: 3, style: .continuous)
                .strokeBorder(Palette.label3, style: StrokeStyle(lineWidth: 1, dash: [3, 2]))
                .frame(width: 12, height: 12)
            Text("Still counting").font(.ui(12)).foregroundStyle(Palette.label3)
        }
        .help("The current month is not over, so its count is not final")
    }

    private var windowChoice: some View {
        ChoiceTrack(options: Self.windows, selection: Binding(get: { window }, set: { storedWindow = $0 }), title: Self.title, compact: true)
            .fixedSize()
    }

    private var heading: some View {
        HStack(spacing: 14) {
            SectionLabel("By month and company").fixedSize()
            Spacer(minLength: 8)
            stillCounting.fixedSize()
            windowChoice
        }
    }

    /// The window's months, oldest first; for All, back to the first one asked (a year at least).
    private func chartMonths(_ evidence: QuestionEvidence) -> [String] {
        if let months = window.months { return EvidenceDate.recentMonths(months) }
        let first = evidence.months.keys.min() ?? EvidenceDate.month(Date())
        let all = EvidenceDate.recentMonths(120)
        let start = all.firstIndex { $0 >= first } ?? all.count - 12
        return Array(all[min(start, all.count - 12)...])
    }

    @ViewBuilder private func table(_ evidence: QuestionEvidence) -> some View {
        let rows = evidence.companies(in: window)
        if rows.isEmpty {
            Text("Not asked in the last \(window.title.lowercased()). Choose All to see every time it was.")
                .font(.ui(12.5))
                .foregroundStyle(Palette.label2)
                .padding(.top, 4)
        } else {
            let levels = app.repo?.levelBandNames() ?? [:]
            let months = chartMonths(evidence)
            let columns = AskedAtColumns(width: width, monthCount: months.count)
            let cells = AskedAtMonths.cells(months: months.count, width: columns.grid)
            let splits = Dictionary(uniqueKeysWithValues: rows.map { ($0.id, $0.count.monthSplit(in: window)) })
            let shown = Set(months)
            let peak = max(1, splits.values.compactMap { split in split?.filter { shown.contains($0.key) }.values.max() }.max() ?? 1)
            VStack(alignment: .leading, spacing: 0) {
                AllCompaniesRow(
                    columns: columns, months: months, counts: evidence.months, cell: cells.cell, gap: cells.gap,
                    companies: rows.count, last: evidence.last, times: evidence.times(in: window))
                    .padding(.top, 5)
                    .padding(.bottom, 8)
                Hairline()
                // The companies that asked it most; the rest on request. Shading still compares against every company's busiest month,
                // so showing the rest changes no mark.
                let shownRows = showingAllCompanies ? rows : Array(rows.prefix(ShortList.count(of: rows.count, short: Self.shortCompanies)))
                ForEach(shownRows, id: \.id) { row in
                    let company = row.id
                    let seen = companySightings(company)
                    CompanyEvidenceRow(
                        app: app, company: company, times: row.times, last: row.count.last, sightings: seen, levels: levels, columns: columns,
                        months: months, split: splits[company] ?? nil, peak: peak, cell: cells.cell, gap: cells.gap,
                        expanded: expanded.contains(company)
                    ) {
                        withAnimation(.easeOut(duration: 0.18)) {
                            if expanded.contains(company) { expanded.remove(company) } else { expanded.insert(company) }
                        }
                    }
                    if expanded.contains(company) {
                        sightingRows(company, seen, levels: levels, columns: columns)
                            .transition(.opacity)
                    }
                    if company != shownRows.last?.id { Hairline() }
                }
                if shownRows.count < rows.count {
                    Hairline()
                    Button("Show all \(rows.count) companies") {
                        withAnimation(.easeOut(duration: 0.18)) { showingAllCompanies = true }
                    }
                    .buttonStyle(.plain)
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.accentText)
                    .padding(.vertical, 10)
                    .padding(.leading, 4)
                }
            }
            .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
        }
    }

    private func companySightings(_ company: String) -> [Sighting]? {
        sightings.map { all in
            all.filter { $0.company == company && window.includes($0.date) }.sorted { $0.date > $1.date }
        }
    }

    @ViewBuilder private func sightingRows(_ company: String, _ seen: [Sighting]?, levels: [String: String], columns: AskedAtColumns) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            if let seen {
                let limit = showingAll.contains(company) ? seen.count : ShortList.count(of: seen.count, short: 4)
                if !seen.isEmpty, columns.holdsSightings { SightingHeader() }
                ForEach(Array(seen.prefix(limit).enumerated()), id: \.offset) { _, sighting in
                    SightingRow(app: app, sighting: sighting, levels: levels, inColumns: columns.holdsSightings)
                }
                if seen.count > limit {
                    Button("Show \(seen.count - limit) more") {
                        withAnimation(.easeOut(duration: 0.18)) { _ = showingAll.insert(company) }
                    }
                    .buttonStyle(.plain)
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.accentText)
                    .padding(.vertical, 6)
                }
                if seen.isEmpty {
                    Text("No details for these times yet.").font(.ui(12)).foregroundStyle(Palette.label3).padding(.vertical, 6)
                }
            } else {
                LoadingSkeleton(shape: .text, inset: false).frame(height: 40, alignment: .top).padding(.vertical, 6)
            }
        }
        .padding(.leading, columns.holdsSightings ? columns.whenX : 4 + AskedAtColumns.tile + AskedAtColumns.gap)
        .padding(.bottom, 10)
    }
}

/// The columns a company's row and its times share, so a time's date sits under "last asked" and its round under the rounds.
struct AskedAtColumns {
    static let tile: CGFloat = 28
    static let gap: CGFloat = 12
    static let when: CGFloat = 112
    static let count: CGFloat = 44
    static let round: CGFloat = 150
    static let level: CGFloat = 80
    /// The room the rounds and levels need beside the figures, before they take a line of their own.
    static let shape: CGFloat = 140

    let width: CGFloat
    let monthCount: Int

    var name: CGFloat { min(190, max(140, width * 0.17)) }
    private var inset: CGFloat { 4 + Self.tile + Self.gap }

    /// The width the months would have beside everything else.
    private var wideGrid: CGFloat { AskedAtMonths.gridWidth(months: monthCount, available: width) }

    /// Narrow, a company's marks take a line of their own under its name.
    var isCompact: Bool { width < inset + name + Self.gap + wideGrid + Self.gap + Self.when + Self.gap + Self.count + Self.gap + Self.shape }

    /// The width of the months' strip: its own column, or the row's width under the name.
    var grid: CGFloat { isCompact ? max(120, min(wideGrid, width - inset - 8)) : wideGrid }

    /// Where the When column starts, from the rows' edge.
    var whenX: CGFloat { inset + name + Self.gap + grid + Self.gap }

    /// Enough room for a time's four columns and the link to its post; narrower, a time reads as a line.
    var holdsSightings: Bool { !isCompact && width >= whenX + Self.when + Self.gap + Self.count + Self.gap + Self.round + Self.gap + Self.level + Self.gap + Self.shape }
}

/// The top row: every company together. Bars for the months, the newest report and the times, and under them the axis.
private struct AllCompaniesRow: View {
    let columns: AskedAtColumns
    let months: [String]
    let counts: [String: Int]
    let cell: CGFloat
    let gap: CGFloat
    let companies: Int
    let last: Date?
    let times: Int

    private var label: some View {
        Text("All \(companies) \(companies == 1 ? "company" : "companies")")
            .font(.ui(13, .semibold))
            .foregroundStyle(Palette.label)
            .lineLimit(1)
    }

    private var asked: some View {
        Text(Ago.month(last)).font(.ui(12)).foregroundStyle(Palette.label).lineLimit(1)
    }

    private var count: some View {
        Text("\(times)×").font(.mono(12, .medium)).foregroundStyle(Palette.label2).monospacedDigit()
    }

    var body: some View {
        let strip = VStack(alignment: .leading, spacing: 2) {
            AskedAtBars(months: months, counts: counts, cell: cell, gap: gap)
            AskedAtAxis(months: months, cell: cell, gap: gap)
        }
        .frame(width: AskedAtMonths.stripWidth(months: months.count, cell: cell, gap: gap), alignment: .leading)
        if columns.isCompact {
            VStack(alignment: .leading, spacing: 8) {
                HStack(spacing: AskedAtColumns.gap) {
                    label.padding(.leading, 4)
                    Spacer(minLength: 8)
                    asked.fixedSize()
                    count.fixedSize().frame(minWidth: 30, alignment: .trailing)
                }
                strip.padding(.leading, 4 + AskedAtColumns.tile + AskedAtColumns.gap)
            }
        } else {
            HStack(alignment: .top, spacing: AskedAtColumns.gap) {
                label
                    .frame(width: AskedAtColumns.tile + AskedAtColumns.gap + columns.name, alignment: .leading)
                    .padding(.leading, 4)
                    .padding(.top, AskedAtBars.height - 20)
                strip.frame(width: columns.grid, alignment: .leading)
                asked.frame(width: AskedAtColumns.when, alignment: .leading).padding(.top, AskedAtBars.height - 18)
                count.frame(width: AskedAtColumns.count, alignment: .leading).padding(.top, AskedAtBars.height - 18)
            }
        }
    }
}

/// A company that asked it: tile, name (opens the company), its months as marks, when last, how many times, and the
/// rounds and levels it was seen in. Clicking the row shows the times.
private struct CompanyEvidenceRow: View {
    let app: AppModel
    let company: String
    let times: Int
    let last: Date?
    let sightings: [Sighting]?
    let levels: [String: String]
    /// The columns every row shares, so they line up.
    let columns: AskedAtColumns
    let months: [String]
    /// Nil when this company's times are not split by month.
    let split: [String: Int]?
    let peak: Int
    let cell: CGFloat
    let gap: CGFloat
    let expanded: Bool
    let toggle: () -> Void
    @State private var hovering = false

    private var name: some View {
        HStack(spacing: 7) {
            CompanyNameButton(name: app.companyName(company)) { app.open(.company(company)) }
            Image(systemName: "chevron.right")
                .font(.ui(9.5, .bold))
                .foregroundStyle(Palette.label3)
                .rotationEffect(.degrees(expanded ? 90 : 0))
        }
    }

    private var asked: some View {
        Text(Ago.month(last))
            .font(.ui(12))
            .foregroundStyle(Palette.label)
            .lineLimit(1)
    }

    private var count: some View {
        Text("\(times)×")
            .font(.mono(12, .medium))
            .foregroundStyle(Palette.label2)
            .monospacedDigit()
    }

    private var marks: some View {
        AskedAtMarks(months: months, split: split, peak: peak, cell: cell, gap: gap)
    }

    var body: some View {
        Group {
            if columns.isCompact {
                // Narrow, the marks and the rounds and levels take a line of their own under the name.
                VStack(alignment: .leading, spacing: 7) {
                    HStack(spacing: AskedAtColumns.gap) {
                        CompanyTile(name: app.companyName(company), size: AskedAtColumns.tile)
                        name.layoutPriority(1)
                        Spacer(minLength: 8)
                        asked.fixedSize()
                        count.fixedSize().frame(minWidth: 30, alignment: .trailing)
                    }
                    marks.padding(.leading, AskedAtColumns.tile + AskedAtColumns.gap)
                    if !shape.isEmpty {
                        Text(shape)
                            .font(.ui(12))
                            .foregroundStyle(Palette.label2)
                            .lineLimit(2)
                            .fixedSize(horizontal: false, vertical: true)
                            .padding(.leading, AskedAtColumns.tile + AskedAtColumns.gap)
                    }
                }
            } else {
                HStack(spacing: AskedAtColumns.gap) {
                    CompanyTile(name: app.companyName(company), size: AskedAtColumns.tile)
                    name.frame(width: columns.name, alignment: .leading)
                    marks.frame(width: columns.grid, alignment: .leading)
                    asked.frame(width: AskedAtColumns.when, alignment: .leading)
                    count.frame(width: AskedAtColumns.count, alignment: .leading)
                    ViewThatFits(in: .horizontal) {
                        ForEach(AskedAtShape.tries(rounds: shapeParts.rounds, levels: shapeParts.levels), id: \.self) { line in
                            Text(line).lineLimit(1)
                        }
                    }
                    .font(.ui(12))
                    .foregroundStyle(Palette.label2)
                    .help(shape)
                    .frame(maxWidth: .infinity, alignment: .leading)
                }
            }
        }
        .padding(.vertical, 10)
        .padding(.horizontal, 4)
        .background(hovering ? Palette.fill2 : .clear)
        .contentShape(Rectangle())
        .onTapGesture(perform: toggle)
        .onHover { hovering = $0 }
        .accessibilityElement(children: .combine)
        .accessibilityAddTraits(.isButton)
        .accessibilityHint(expanded ? "Hides the times" : "Shows each time")
    }

    /// "The loop, phone screen  ·  Mid level, Senior": the stages by how often, then the levels.
    private var shape: String { AskedAtShape.tries(rounds: shapeParts.rounds, levels: shapeParts.levels)[0] }

    private var shapeParts: (rounds: [String], levels: [String]) {
        guard let sightings else { return ([], []) }
        func byCount(_ values: [String]) -> [String] {
            let counts = Dictionary(values.map { ($0, 1) }, uniquingKeysWith: +)
            return counts.keys.sorted { counts[$0]! != counts[$1]! ? counts[$0]! > counts[$1]! : $0 < $1 }
        }
        let rounds = byCount(sightings.compactMap(\.round)).enumerated().map { index, raw in
            let title = RoundWords.title(ofStage: raw)
            return index == 0 ? title : title.lowercased()
        }
        return (rounds, byCount(sightings.compactMap(\.level)).map { RoundWords.title(ofLevel: $0, names: levels) })
    }
}

/// The stages and levels a company asked a question at, on one line.
enum AskedAtShape {
    /// The line at each width, longest first. Whole names give way from the end of the longer list, each list keeping one, and last the levels go.
    static func tries(rounds: [String], levels: [String]) -> [String] {
        func part(_ names: [String], _ shown: Int) -> String {
            names.prefix(shown).joined(separator: ", ") + (names.count > shown ? " +\(names.count - shown)" : "")
        }
        func line(_ shownRounds: Int, _ shownLevels: Int) -> String {
            [part(rounds, shownRounds), part(levels, shownLevels)].filter { !$0.isEmpty }.joined(separator: "  ·  ")
        }
        var (shownRounds, shownLevels) = (rounds.count, levels.count)
        var tries = [line(shownRounds, shownLevels)]
        while shownRounds > 1 || shownLevels > 1 {
            if shownLevels > 1, shownLevels >= shownRounds || shownRounds <= 1 { shownLevels -= 1 } else { shownRounds -= 1 }
            tries.append(line(shownRounds, shownLevels))
        }
        if !rounds.isEmpty, !levels.isEmpty { tries.append(part(rounds, 1)) }
        return tries
    }
}

private struct CompanyNameButton: View {
    let name: String
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: action) {
            Text(name)
                .font(.ui(13, .semibold))
                .foregroundStyle(hovering ? Palette.accentText : Palette.label)
                .underline(hovering)
                .lineLimit(1)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .help("Open \(name)")
    }
}

/// What the times' columns are, above the first of them.
private struct SightingHeader: View {
    var body: some View {
        HStack(spacing: AskedAtColumns.gap) {
            SectionLabel("When").frame(width: AskedAtColumns.when, alignment: .leading)
            Color.clear.frame(width: AskedAtColumns.count, height: 0)
            SectionLabel("Round").frame(width: AskedAtColumns.round, alignment: .leading)
            SectionLabel("Level").frame(width: AskedAtColumns.level, alignment: .leading)
            SectionLabel("Place").frame(maxWidth: .infinity, alignment: .leading)
        }
        .padding(.vertical, 4)
    }
}

/// One time: the date at its precision, the round, level, place, a variant, and the post it
/// came from when it came from one.
private struct SightingRow: View {
    let app: AppModel
    let sighting: Sighting
    let levels: [String: String]
    let inColumns: Bool

    private var date: some View {
        Text(Ago.at(sighting.date, precision: sighting.precision))
            .font(.ui(11.5))
            .foregroundStyle(Palette.label)
            .help(Ago.dated(sighting.date, precision: sighting.precision))
    }

    private var level: String { sighting.level.map { RoundWords.title(ofLevel: $0, names: levels) } ?? "" }

    @ViewBuilder private var variant: some View {
        if let variant = sighting.variant, !variant.isEmpty {
            Text("\(Text("Variant").fontWeight(.semibold).foregroundStyle(Palette.warning))  \(variant)")
        }
    }

    @ViewBuilder private var post: some View {
        if let experience = sighting.experience {
            Button {
                app.open(.experience(experience))
            } label: {
                Text("Post ›")
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.accentText)
                    .fixedSize()
            }
            .buttonStyle(.plain)
            .help("Open the post this came from")
        }
    }

    var body: some View {
        Group {
            if !inColumns {
                VStack(alignment: .leading, spacing: 2) {
                    HStack(alignment: .firstTextBaseline, spacing: 10) {
                        date.fixedSize()
                        Text([round, level].filter { !$0.isEmpty }.joined(separator: " · "))
                        Spacer(minLength: 6)
                        post
                    }
                    if sighting.location != nil || sighting.variant?.isEmpty == false {
                        HStack(alignment: .firstTextBaseline, spacing: 10) {
                            if let location = sighting.location { Text(location).fixedSize() }
                            variant.fixedSize(horizontal: false, vertical: true)
                        }
                    }
                }
            } else {
                HStack(alignment: .firstTextBaseline, spacing: AskedAtColumns.gap) {
                    date.frame(width: AskedAtColumns.when, alignment: .leading)
                    Color.clear.frame(width: AskedAtColumns.count, height: 0)
                    VStack(alignment: .leading, spacing: 2) {
                        HStack(alignment: .firstTextBaseline, spacing: AskedAtColumns.gap) {
                            Text(round).frame(width: AskedAtColumns.round, alignment: .leading)
                            Text(level).frame(width: AskedAtColumns.level, alignment: .leading)
                            Text(sighting.location ?? "").frame(maxWidth: .infinity, alignment: .leading)
                            post
                        }
                        variant
                    }
                }
            }
        }
        .font(.ui(12))
        .foregroundStyle(Palette.label2)
        .lineLimit(1)
        .padding(.vertical, 6)
    }

    private var round: String {
        guard let raw = sighting.round else { return "" }
        let title = RoundWords.title(ofStage: raw)
        return sighting.roundPosition.map { "\(title) · round \($0)" } ?? title
    }
}

/// `2026-10` as "Oct" or "Oct 2026".
enum MonthName {
    /// The room a month's name needs on a chart, "May" or "2026" in 10 pt mono and a gap.
    static let labelRoom: CGFloat = 30

    /// Every how many months a chart names one, for `count` months across `width` points: every
    /// month when they fit, else every second, third, sixth or twelfth. Before the chart is
    /// measured, every third on a long chart.
    static func labelStride(months count: Int, width: CGFloat, room: CGFloat = labelRoom) -> Int {
        guard count > 0, width > 0 else { return count > 18 ? 3 : 1 }
        let perMonth = width / CGFloat(count)
        return [1, 2, 3, 6, 12].first { perMonth * CGFloat($0) >= room } ?? 12
    }

    static func short(_ month: String) -> String {
        let parts = month.split(separator: "-").compactMap { Int($0) }
        guard parts.count >= 2, (1...12).contains(parts[1]) else { return month }
        return DateFormatter().shortMonthSymbols[parts[1] - 1]
    }

    static func title(_ month: String) -> String {
        let year = month.split(separator: "-").first.map(String.init) ?? ""
        return "\(short(month)) \(year)"
    }
}

/// The companies known to ask this question, beside the reports and never added to them. A tag says how often the
/// company asks it, only when it is known: nothing is filled in.
struct KnownAt: View {
    let app: AppModel
    let id: String

    var body: some View {
        let tagged = (app.repo?.facts(for: id)?.companies ?? []).filter(\.tagged)
        if !tagged.isEmpty {
            VStack(alignment: .leading, spacing: 10) {
                SectionLabel("Known at")
                ChipFlow(spacing: 6) {
                    ForEach(tagged) { fact in
                        Button { app.open(.company(fact.id)) } label: {
                            HStack(spacing: 5) {
                                Image(systemName: "checkmark").font(.ui(9.5, .bold)).foregroundStyle(Palette.label3).accessibilityHidden(true)
                                Text(fact.name).foregroundStyle(Palette.label)
                                if let detail = Self.detail(band: fact.tagBand) {
                                    Text(detail).foregroundStyle(Palette.label3)
                                }
                            }
                            .font(.ui(12))
                            .padding(.horizontal, 9)
                            .frame(height: 26)
                            .background(Palette.raised2, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
                            .contentShape(Rectangle())
                        }
                        .buttonStyle(HoverLift())
                        .help("Open \(fact.name)")
                    }
                }
            }
        }
    }

    /// "often": what is known, in a word; nil when it isn't known.
    static func detail(band: String?) -> String? {
        switch band {
        case "high": "often"
        case "medium": "sometimes"
        case "low": "rarely"
        default: nil
        }
    }
}

/// Lays chips out in rows, wrapping at the width it is given.
struct ChipFlow: Layout {
    var spacing: CGFloat = 6

    func sizeThatFits(proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) -> CGSize {
        let width = proposal.width ?? .infinity
        var x: CGFloat = 0, y: CGFloat = 0, line: CGFloat = 0, widest: CGFloat = 0
        for view in subviews {
            let size = view.sizeThatFits(.unspecified)
            if x > 0, x + size.width > width { x = 0; y += line + spacing; line = 0 }
            x += size.width + spacing
            line = max(line, size.height)
            widest = max(widest, x - spacing)
        }
        return CGSize(width: min(widest, width), height: y + line)
    }

    func placeSubviews(in bounds: CGRect, proposal: ProposedViewSize, subviews: Subviews, cache: inout ()) {
        var x = bounds.minX, y = bounds.minY, line: CGFloat = 0
        for view in subviews {
            let size = view.sizeThatFits(.unspecified)
            if x > bounds.minX, x + size.width > bounds.maxX { x = bounds.minX; y += line + spacing; line = 0 }
            view.place(at: CGPoint(x: x, y: y), proposal: ProposedViewSize(size))
            x += size.width + spacing
            line = max(line, size.height)
        }
    }
}
