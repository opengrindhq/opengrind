import SwiftUI

/// What the Asked at chart draws from the numbers, kept apart from the views so it can be tested.
enum AskedAtMonths {
    /// How far into the shade scale a month's count falls, 0...1, against the busiest month of any company on the page.
    /// A logarithm, so a single report still shows and a busy month does not flatten the rest.
    static func shade(count: Int, peak: Int) -> Double {
        guard count > 0 else { return 0 }
        guard peak > 1 else { return 1 }
        return min(1, log(1 + Double(min(count, peak))) / log(1 + Double(peak)))
    }

    /// A bar's height: the busiest month fills `tallest`; any month with a report is at least `floor` high.
    static func barHeight(count: Int, peak: Int, tallest: CGFloat, floor: CGFloat = 2) -> CGFloat {
        guard count > 0, peak > 0 else { return 0 }
        return max(floor, tallest * CGFloat(count) / CGFloat(peak))
    }

    /// The width of the month marks for `count` months in a row that has `available` to give: twelve months or fewer keep the
    /// board's 24 pt cells; a longer run shares a wider strip, so All stays one strip however far back it goes.
    static func gridWidth(months count: Int, available: CGFloat) -> CGFloat {
        if count <= 12 { return CGFloat(count) * 24 + CGFloat(max(0, count - 1)) * 4 }
        // At least room for 2 pt marks with a 1 pt gap, so ten years of months still fit their column.
        return max(min(max(332, available * 0.3), 520), CGFloat(count) * 3 - 1)
    }

    /// The strip's width for `count` months of `cell` points with `gap` between.
    static func stripWidth(months count: Int, cell: CGFloat, gap: CGFloat) -> CGFloat {
        CGFloat(count) * cell + CGFloat(max(0, count - 1)) * gap
    }

    /// The gap between marks, and each mark's width, for `count` months in `width`.
    static func cells(months count: Int, width: CGFloat) -> (cell: CGFloat, gap: CGFloat) {
        guard count > 0 else { return (24, 4) }
        let gap: CGFloat = count <= 12 ? 4 : (count <= 30 ? 3 : 1)
        let cell = (width - CGFloat(count - 1) * gap) / CGFloat(count)
        // Under 2 pt the mark keeps its exact width rather than rounding up, so the strip never runs past `width` into the
        // columns beside it.
        if cell < 2 { return (max(0.5, cell), gap) }
        return (min(24, cell.rounded(.down)), gap)
    }
}

extension MonthName {
    /// What sits under a month on the chart's axis: its name when the calendar names it at this `stride`, and its year at the first
    /// month and at every January. The first month's year is left out when a January follows too closely for both to be read.
    struct AxisMark: Equatable {
        var name: String
        var year: String?
    }

    static func axis(months: [String], cell: CGFloat, gap: CGFloat) -> [AxisMark] {
        let stride = labelStride(months: months.count, width: CGFloat(months.count) * (cell + gap), room: axisRoom)
        let pitch = max(1, cell + gap)
        let firstJanuary = months.firstIndex { $0.hasSuffix("-01") }
        return months.enumerated().map { index, month in
            let parts = month.split(separator: "-").compactMap { Int($0) }
            let number = parts.count >= 2 ? parts[1] : 1
            let name = (number - 1) % stride == 0 ? short(month) : ""
            var year: String?
            if number == 1 {
                year = parts.first.map(String.init)
            } else if index == 0, firstJanuary.map({ CGFloat($0) * pitch >= 26 }) ?? true {
                year = parts.first.map(String.init)
            }
            return AxisMark(name: name, year: year)
        }
    }

    /// The room a name needs on this axis: "May" in 10 pt mono and a little air.
    static let axisRoom: CGFloat = 22
}

/// The "All companies" row's months as bars: the busiest month's count above it, the current month dashed because it is still
/// being counted.
struct AskedAtBars: View {
    let months: [String]
    let counts: [String: Int]
    let cell: CGFloat
    let gap: CGFloat
    static let tallest: CGFloat = 52
    static let height: CGFloat = 70

    var body: some View {
        let peak = max(1, months.map { counts[$0] ?? 0 }.max() ?? 1)
        let current = months.last
        HStack(alignment: .bottom, spacing: gap) {
            ForEach(months, id: \.self) { month in
                bar(count: counts[month] ?? 0, peak: peak, isCurrent: month == current)
                    .frame(width: cell)
            }
        }
        .frame(height: Self.height, alignment: .bottom)
        .monthHelp(months: months, counts: counts, cell: cell, gap: gap)
        .overlay(alignment: .bottomLeading) { Rectangle().fill(Palette.line2).frame(height: 1) }
        .accessibilityElement(children: .ignore)
        .accessibilityLabel("Times asked by month")
        .accessibilityValue(months.map { "\(MonthName.title($0)): \(counts[$0] ?? 0)" }.joined(separator: ", "))
    }

    @ViewBuilder private func bar(count: Int, peak: Int, isCurrent: Bool) -> some View {
        let radius: CGFloat = cell >= 10 ? 4 : 1.5
        let shape = UnevenRoundedRectangle(topLeadingRadius: radius, bottomLeadingRadius: 0, bottomTrailingRadius: 0, topTrailingRadius: radius, style: .continuous)
        let height = AskedAtMonths.barHeight(count: count, peak: peak, tallest: Self.tallest)
        if isCurrent {
            // Still counting: an outline, as tall as what is in so far.
            shape.strokeBorder(Palette.label3, style: StrokeStyle(lineWidth: 1, dash: [3, 2]))
                .frame(height: max(5, height))
        } else if count > 0 {
            shape.fill(Palette.accent)
                .frame(height: height)
                .overlay(alignment: .top) {
                    // Only the tallest bar is numbered; the rest are read against it.
                    if count == peak {
                        Text("\(count)")
                            .font(.mono(11))
                            .foregroundStyle(Palette.label2)
                            .fixedSize()
                            .offset(y: -15)
                    }
                }
        } else {
            Color.clear.frame(height: 0)
        }
    }
}

/// A company's months as marks, darker for fewer and lighter for more, the count in each when it fits. The current month is
/// dashed: it is still being counted. A company with no split by month says so.
struct AskedAtMarks: View {
    let months: [String]
    /// Nil when there is no split by month for this company.
    let split: [String: Int]?
    let peak: Int
    let cell: CGFloat
    let gap: CGFloat

    var body: some View {
        // The drawing reads the accent outside this body; reading the theme here makes it follow a change.
        let _ = ColorTheme.current
        if let split {
            // One drawing for the whole strip. A view per month made 30,000 views on a much-asked question's page (270 companies
            // back to 2017), and building them held the main thread for over 20 s.
            Canvas { context, _ in
                for (index, month) in months.enumerated() {
                    let rect = CGRect(x: CGFloat(index) * (cell + gap), y: 0, width: cell, height: Self.height)
                    draw(count: split[month] ?? 0, isCurrent: month == months.last, in: rect, context: &context)
                }
            }
            .frame(width: AskedAtMonths.stripWidth(months: months.count, cell: cell, gap: gap), height: Self.height)
            .monthHelp(months: months, counts: split, cell: cell, gap: gap)
            .accessibilityElement(children: .ignore)
            .accessibilityLabel("Times asked by month")
            .accessibilityValue(months.filter { (split[$0] ?? 0) > 0 }.map { "\(MonthName.title($0)): \(split[$0] ?? 0)" }.joined(separator: ", "))
        } else {
            HStack(spacing: 0) {
                Text("Not by month")
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
                    .lineLimit(1)
                    .fixedSize()
                    .frame(height: 24)
            }
            .help("This company's times are not split by month")
            .accessibilityLabel("No split by month")
        }
    }

    static let height: CGFloat = 24

    /// One month's mark: shaded by its count, the count in it when it fits, dashed while the month is still being counted.
    private func draw(count: Int, isCurrent: Bool, in rect: CGRect, context: inout GraphicsContext) {
        let shape = RoundedRectangle(cornerRadius: cell >= 10 ? 4 : 1.5, style: .continuous)
        let level = AskedAtMonths.shade(count: count, peak: peak)
        if count > 0 {
            context.fill(shape.path(in: rect), with: .color(Palette.accent.opacity(0.2 + 0.8 * level)))
            if cell >= 17 {
                let number = Text("\(count)")
                    .font(.mono(11, level > 0.6 ? .medium : .regular))
                    .foregroundStyle(level > 0.6 ? Palette.onAccent : Palette.label)
                context.draw(number, at: CGPoint(x: rect.midX, y: rect.midY))
            }
        } else if !isCurrent {
            context.fill(shape.path(in: rect), with: .color(Palette.raised2))
        }
        if isCurrent {
            // As `strokeBorder` draws it: the line inside the mark's edge.
            context.stroke(shape.path(in: rect.insetBy(dx: 0.5, dy: 0.5)), with: .color(Palette.label3),
                           style: StrokeStyle(lineWidth: 1, dash: [3, 2]))
        }
    }
}

/// The month names, then the years, under the marks and bars they line up with.
struct AskedAtAxis: View {
    let months: [String]
    let cell: CGFloat
    let gap: CGFloat

    var body: some View {
        let marks = MonthName.axis(months: months, cell: cell, gap: gap)
        VStack(alignment: .leading, spacing: 0) {
            row(marks.map(\.name), color: Palette.label3, alignment: .center)
            row(marks.map { $0.year ?? "" }, color: Palette.label2, alignment: .leading)
        }
        .accessibilityHidden(true)
    }

    private func row(_ texts: [String], color: Color, alignment: Alignment) -> some View {
        HStack(spacing: gap) {
            ForEach(Array(texts.enumerated()), id: \.offset) { _, text in
                // Drawn over a cell of its own width, so a name never widens its column.
                Color.clear
                    .frame(width: cell, height: 14)
                    .overlay(alignment: alignment) {
                        Text(text).font(.mono(10)).foregroundStyle(color).lineLimit(1).fixedSize()
                    }
            }
        }
    }
}

/// One tooltip for a whole strip of months: the month under the pointer gets it, and only while the pointer is over the strip.
/// A tooltip on every month made about 30,000 of them on a much-asked question's page, and once an assistive app has woken
/// SwiftUI's accessibility tree, every focus change walks each one: a Back took 13 s of the main thread.
private struct MonthHelp: ViewModifier {
    let months: [String]
    let counts: [String: Int]
    let cell: CGFloat
    let gap: CGFloat
    @State private var hovered: Int?

    func body(content: Content) -> some View {
        content
            .overlay(alignment: .topLeading) {
                if let index = hovered, months.indices.contains(index) {
                    let month = months[index]
                    Color.clear
                        .frame(width: cell)
                        .frame(maxHeight: .infinity)
                        .contentShape(Rectangle())
                        .offset(x: CGFloat(index) * (cell + gap))
                        .help(MonthName.help(month, count: counts[month] ?? 0, current: month == months.last))
                        .id(month)
                }
            }
            .onContinuousHover { phase in
                switch phase {
                case .active(let point):
                    let pitch = max(1, cell + gap)
                    let index = Int((point.x / pitch).rounded(.down))
                    // The gap after a mark belongs to no month, as it had no tooltip before.
                    let onMark = point.x - CGFloat(index) * pitch <= cell
                    let next = onMark && months.indices.contains(index) ? index : nil
                    if next != hovered { hovered = next }
                case .ended:
                    hovered = nil
                }
            }
    }
}

extension View {
    func monthHelp(months: [String], counts: [String: Int], cell: CGFloat, gap: CGFloat) -> some View {
        modifier(MonthHelp(months: months, counts: counts, cell: cell, gap: gap))
    }
}

extension MonthName {
    /// The words for a month's mark on hover: "Oct 2026: 3 times", and "so far" for a month that is not over.
    static func help(_ month: String, count: Int, current: Bool) -> String {
        let times = count == 0 ? "not asked" : (count == 1 ? "1 time" : "\(count) times")
        return "\(title(month)): \(times)" + (current ? ", still counting" : "")
    }
}
