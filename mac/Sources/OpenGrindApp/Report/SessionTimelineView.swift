import OpenGrindCore
import SwiftUI

/// Where each row of a session's timeline sits, as plain geometry so it is tested without a window: a minute scale, the phases
/// as bands, the numbered pins, then one lane per kind of thing that happened.
struct TimelineGeometry: Equatable {
    enum Row: Equatable { case axis, bands, pins, lane(Int) }

    static let labelWidth: CGFloat = 96
    static let axisHeight: CGFloat = 14
    static let bandHeight: CGFloat = 24
    static let pinHeight: CGFloat = 22
    static let laneHeight: CGFloat = 16
    static let chipLaneHeight: CGFloat = 20
    static let gap: CGFloat = 7
    static let pinSize: CGFloat = 18
    /// How thick a talk or help strip is.
    static let spanHeight: CGFloat = 6
    /// The other side's talk: a pale grey, a step lighter than the lane titles in dark mode so it doesn't vanish.
    static let theirTalk = Color(light: 0xC2C3CA, dark: 0x60636F)

    var width: CGFloat
    var seconds: Double
    var hasBands: Bool
    var hasPins: Bool
    var lanes: [SessionTimeline.Style]

    /// The drawing's width, right of the lane titles.
    var plot: CGFloat { max(0, width - Self.labelWidth) }

    func x(_ t: Double) -> CGFloat { Self.labelWidth + plot * CGFloat(min(max(t / max(seconds, 1), 0), 1)) }

    /// The rows top to bottom with their tops and heights.
    var rows: [(row: Row, y: CGFloat, height: CGFloat)] {
        var out: [(Row, CGFloat, CGFloat)] = []
        var y: CGFloat = 0
        func add(_ row: Row, _ h: CGFloat) { out.append((row, y, h)); y += h + Self.gap }
        add(.axis, Self.axisHeight)
        if hasBands { add(.bands, Self.bandHeight) }
        if hasPins { add(.pins, Self.pinHeight) }
        for (i, style) in lanes.enumerated() { add(.lane(i), style == .chips ? Self.chipLaneHeight : Self.laneHeight) }
        return out
    }

    var height: CGFloat { rows.last.map { $0.y + $0.height } ?? 0 }

    func row(at y: CGFloat) -> Row? {
        rows.first { y >= $0.y - Self.gap / 2 && y < $0.y + $0.height + Self.gap / 2 }?.row
    }

    func frame(_ row: Row) -> (y: CGFloat, height: CGFloat)? {
        rows.first { $0.row == row }.map { ($0.y, $0.height) }
    }

    /// The scale's step in minutes: the smallest of the usual steps that keeps it to about eight marks.
    /// The scale's step in seconds for a session under two minutes, else nil (it counts minutes): a lesson cut short had only
    /// its 0 on the scale.
    static func secondsStep(_ seconds: Double) -> Double? {
        guard seconds < 120 else { return nil }
        return [5, 10, 15, 30].first { seconds / $0 <= 8 } ?? 30
    }

    static func step(minutes: Double) -> Double {
        [1, 2, 5, 10, 15, 20, 30, 60].first { minutes / $0 <= 8 } ?? 120
    }

    /// Where each pin goes: on its time, and pushed right of the one before when they would overlap, so every number can be read
    /// and clicked. Never past the end: the last ones are pulled back and the rest pushed left of them.
    func pinXs(_ pins: [SessionTimeline.Pin]) -> [CGFloat] {
        let size = Self.pinSize + 2
        var xs = pins.map { x($0.at) }
        for i in xs.indices.dropFirst() where xs[i] < xs[i - 1] + size { xs[i] = xs[i - 1] + size }
        let right = Self.labelWidth + plot - Self.pinSize / 2
        if let last = xs.indices.last, xs[last] > right {
            xs[last] = right
            for i in xs.indices.dropLast().reversed() where xs[i] > xs[i + 1] - size { xs[i] = xs[i + 1] - size }
        }
        return xs.map { max($0, Self.labelWidth + Self.pinSize / 2) }
    }

    /// The room right of each pin for its label: up to the next pin, or to the end of the plot. Too little room (under
    /// `minLabel`) is none: a number alone reads better than two letters and a point.
    func labelWidths(_ xs: [CGFloat]) -> [CGFloat] {
        let right = Self.labelWidth + plot
        return xs.indices.map { i in
            let from = xs[i] + Self.pinSize / 2 + Self.labelGap
            let to = i + 1 < xs.count ? xs[i + 1] - Self.pinSize / 2 - Self.labelGap * 2 : right
            let room = to - from
            return room >= Self.minLabel ? room : 0
        }
    }

    static let labelGap: CGFloat = 4
    static let minLabel: CGFloat = 36

    /// A moment's words cut to a label beside its number: the first clause, at most five words, with "…" when words were
    /// dropped, and never ending on a small word ("and the…"). A colon ends the clause only after more than two words: "Sample:"
    /// or "Testing:" alone says nothing. The whole text is in the line under the picture.
    static func momentLabel(_ text: String) -> String {
        var clause = text.trimmingCharacters(in: .whitespacesAndNewlines)
        for separator in [". ", "; ", ": ", " — ", " – ", " - ", ", ", " ("] {
            guard let range = clause.range(of: separator), range.lowerBound > clause.startIndex else { continue }
            let before = String(clause[..<range.lowerBound])
            if separator == ": ", before.split(whereSeparator: \.isWhitespace).count <= 2 { continue }
            clause = before
        }
        clause = clause.trimmingCharacters(in: CharacterSet(charactersIn: ".;:, "))
        let words = clause.split(whereSeparator: \.isWhitespace).map(String.init)
        guard words.count > 5 else { return words.joined(separator: " ") }
        var kept = Array(words.prefix(5))
        while kept.count > 1, let last = kept.last, smallWords.contains(last.lowercased()) { kept.removeLast() }
        return kept.joined(separator: " ") + "…"
    }

    /// Words a cut label must not end on.
    static let smallWords: Set<String> = ["a", "an", "the", "and", "or", "of", "to", "in", "on", "for", "with", "at", "by", "from", "into", "but"]

    /// The mark nearest a point in a lane, within `reach` points of it. On a tie the later mark wins: it is drawn on top (your
    /// talk over theirs).
    func mark(in marks: [SessionTimeline.Mark], atX px: CGFloat, reach: CGFloat = 7) -> SessionTimeline.Mark? {
        marks.map { m -> (SessionTimeline.Mark, CGFloat) in
            let a = x(m.start), b = x(m.end)
            return (m, px < a ? a - px : px > b ? px - b : 0)
        }
        .filter { $0.1 <= reach }.reversed().min { $0.1 < $1.1 }?.0
    }
}

/// A session as one picture across its time: phases, lanes and the report's numbered moments, drawn from a
/// `SessionTimeline`. Pointing at a mark says what it was in the line under the picture; clicking a number picks that moment,
/// whose words show there too, and `onPin` lets the page open the text it belongs to.
struct SessionTimelineView: View {
    let timeline: SessionTimeline
    @Binding var selected: String?
    /// What a picked pin opens besides its line: the transcript there, or its score's moment.
    var pinAction: (title: String, run: (SessionTimeline.Pin) -> Void)?
    var onPin: (SessionTimeline.Pin) -> Void = { _ in }
    var title = "How the session went"

    @State private var width: CGFloat = 0
    @State private var hovered: String?
    /// Whether the picture has keyboard focus: then the picked number wears the ring, not the whole picture.
    @FocusState private var focused: Bool

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            HStack(alignment: .firstTextBaseline, spacing: 14) {
                SectionLabel(title).fixedSize()
                Text(timeline.summary)
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
                    .lineLimit(2)
                    .fixedSize(horizontal: false, vertical: true)
            }
            chart
            caption
        }
        // The first moment is picked to begin with, so its words are under the picture; also when the report arrives later.
        .onAppear { if selected == nil { selected = timeline.pins.first?.id } }
        .onChange(of: timeline.pins.first?.id) { if selected == nil { selected = timeline.pins.first?.id } }
        // A screen reader hears the picked moment's words, which are otherwise only on screen.
        .onChange(of: selected) {
            guard let pin = timeline.pins.first(where: { $0.id == selected }) else { return }
            AccessibilityNotification.Announcement(Self.spoken(pin)).post()
        }
    }

    /// A lane's title. The talk strip's is its key: "You" in the accent, the other side's name in their grey.
    private static func laneTitle(_ lane: SessionTimeline.Lane) -> Text {
        guard lane.id == "talk", lane.title.hasPrefix("You · ") else { return Text(lane.title) }
        return Text("\(Text("You").foregroundStyle(Palette.accentText)) · \(Text(String(lane.title.dropFirst(6))).foregroundStyle(Palette.label3))")
    }

    /// A moment as a screen reader says it: "Moment 2, 9:00, Approach: Moved to one pass".
    static func spoken(_ pin: SessionTimeline.Pin) -> String {
        "Moment \(pin.number), \(Format.clock(pin.at))\(pin.topic.map { ", \($0)" } ?? ""): \(pin.text)"
    }

    private var geometry: TimelineGeometry {
        TimelineGeometry(width: width, seconds: timeline.seconds, hasBands: !timeline.bands.isEmpty, hasPins: !timeline.pins.isEmpty,
                         lanes: timeline.lanes.map(\.style))
    }

    private var chart: some View {
        let g = geometry
        return ZStack(alignment: .topLeading) {
            TimelineCanvas(timeline: timeline, geometry: g, selected: selected)
            ForEach(Array(timeline.lanes.enumerated()), id: \.element.id) { index, lane in
                if let frame = g.frame(.lane(index)) {
                    Self.laneTitle(lane)
                        .font(.ui(11.5, .medium))
                        .foregroundStyle(Palette.label2)
                        .lineLimit(1)
                        .minimumScaleFactor(0.85)
                        .frame(width: TimelineGeometry.labelWidth - 8, height: frame.height, alignment: .leading)
                        .offset(y: frame.y)
                }
            }
            if let bands = g.frame(.bands) {
                Text(timeline.bandsTitle).font(.ui(11.5, .medium)).foregroundStyle(Palette.label2)
                    .frame(width: TimelineGeometry.labelWidth - 8, height: bands.height, alignment: .leading).offset(y: bands.y)
            }
            if let pins = g.frame(.pins) {
                Text("Moments").font(.ui(11.5, .medium)).foregroundStyle(Palette.label2)
                    .frame(width: TimelineGeometry.labelWidth - 8, height: pins.height, alignment: .leading).offset(y: pins.y)
                let xs = g.pinXs(timeline.pins)
                let room = g.labelWidths(xs)
                ForEach(Array(timeline.pins.enumerated()), id: \.element.id) { index, pin in
                    let pick = {
                        withAnimation(.easeOut(duration: 0.15)) { selected = pin.id }
                        onPin(pin)
                    }
                    MomentPin(pin: pin, on: pin.id == selected, ringed: focused && pin.id == selected, action: pick)
                        .position(x: xs[index], y: pins.y + pins.height / 2)
                    // A short label beside the number, where there is room before the next one.
                    if room[index] > 0 {
                        Text(TimelineGeometry.momentLabel(pin.text))
                            .font(.ui(11.5, pin.id == selected ? .semibold : .regular))
                            .foregroundStyle(pin.id == selected ? Palette.label : Palette.label2)
                            .lineLimit(1)
                            .truncationMode(.tail)
                            .frame(width: room[index], height: pins.height, alignment: .leading)
                            .contentShape(Rectangle())
                            .onTapGesture(perform: pick)
                            .accessibilityHidden(true)
                            .position(x: xs[index] + TimelineGeometry.pinSize / 2 + TimelineGeometry.labelGap + room[index] / 2,
                                      y: pins.y + pins.height / 2)
                    }
                }
            }
        }
        .frame(maxWidth: .infinity, alignment: .topLeading)
        .frame(height: g.height)
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
        .contentShape(Rectangle())
        // The moments from the keyboard: Tab to the picture, then the arrow keys. The system's ring would box the whole
        // picture on any click; the picked number shows the focus instead.
        .focusable(!timeline.pins.isEmpty)
        .focused($focused)
        .focusEffectDisabled()
        .onKeyPress(.leftArrow) { step(-1); return .handled }
        .onKeyPress(.rightArrow) { step(1); return .handled }
        .onContinuousHover { phase in
            switch phase {
            case .active(let p): hovered = readout(at: p, g)
            case .ended: hovered = nil
            }
        }
        .accessibilityElement(children: .contain)
        .accessibilityLabel("\(title): \(timeline.summary)")
    }

    /// What the pointer is over, in a few words.
    private func readout(at p: CGPoint, _ g: TimelineGeometry) -> String? {
        guard p.x >= TimelineGeometry.labelWidth, let row = g.row(at: p.y) else { return nil }
        switch row {
        case .axis, .pins: return nil
        case .bands:
            let t = Double((p.x - TimelineGeometry.labelWidth) / max(g.plot, 1)) * timeline.seconds
            return timeline.bands.first { t >= $0.start && t < $0.end }?.help
        case .lane(let index):
            let lane = timeline.lanes[index]
            return g.mark(in: lane.marks, atX: p.x, reach: lane.style == .chips ? 14 : 7)?.help
        }
    }

    /// The line under the picture: what the pointer is over, else the picked moment and its words.
    @ViewBuilder private var caption: some View {
        let pin = timeline.pins.first { $0.id == selected }
        HStack(alignment: .firstTextBaseline, spacing: 10) {
            if let hovered {
                Text(hovered).font(.ui(12.5)).foregroundStyle(Palette.label2)
            } else if let pin {
                MomentBadge(number: pin.number, on: true)
                VStack(alignment: .leading, spacing: 3) {
                    Text("\(Text(Format.clock(pin.at)).font(.mono(11.5)).foregroundStyle(Palette.label3))\(Text(pin.topic.map { "  \($0)" } ?? "").font(.ui(12, .semibold)).foregroundStyle(Palette.label2))")
                    Text(pin.text)
                        .font(.ui(13))
                        .foregroundStyle(Palette.label)
                        .textSelection(.enabled)
                        .fixedSize(horizontal: false, vertical: true)
                }
                .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                Spacer(minLength: 8)
                if let pinAction {
                    Button(pinAction.title) { pinAction.run(pin) }
                        .buttonStyle(.opengrind(.ghost, .small))
                }
                if timeline.pins.count > 1 {
                    IconButton(systemImage: "chevron.left", label: "The moment before", size: 24, iconSize: 10) { step(-1) }
                    IconButton(systemImage: "chevron.right", label: "The next moment", size: 24, iconSize: 10) { step(1) }
                }
            } else {
                Text("Point at a mark to see what it was.").font(.ui(12.5)).foregroundStyle(Palette.label3)
            }
        }
        .padding(.leading, TimelineGeometry.labelWidth)
        .frame(minHeight: 40, alignment: .topLeading)
    }

    private func step(_ by: Int) {
        let pins = timeline.pins
        guard let i = pins.firstIndex(where: { $0.id == selected }) else { selected = pins.first?.id; return }
        let next = pins[(i + by + pins.count) % pins.count]
        withAnimation(.easeOut(duration: 0.15)) { selected = next.id }
        onPin(next)
    }
}

/// A moment's number in a small circle: filled with the accent when picked, and ringed in the accent while the picture has
/// keyboard focus, as the app draws focus on its fields.
private struct MomentBadge: View {
    let number: Int
    let on: Bool
    var ringed = false
    var body: some View {
        Text("\(number)")
            .font(.system(size: 10.5, weight: .bold, design: .rounded))
            .foregroundStyle(on ? Palette.onAccent : Palette.accentText)
            .frame(width: TimelineGeometry.pinSize, height: TimelineGeometry.pinSize)
            .background(on ? Palette.accent : Palette.accentTint, in: Circle())
            .overlay(Circle().strokeBorder(on ? Color.clear : Palette.accentRing, lineWidth: 1))
            .background(Circle().stroke(Palette.accentRing, lineWidth: 3).blur(radius: 1.5).padding(-2.5).opacity(ringed ? 1 : 0))
            .overlay(Circle().stroke(Palette.accent, lineWidth: 1.5).padding(-2.5).opacity(ringed ? 1 : 0))
    }
}

private struct MomentPin: View {
    let pin: SessionTimeline.Pin
    let on: Bool
    let ringed: Bool
    let action: () -> Void
    var body: some View {
        Button(action: action) { MomentBadge(number: pin.number, on: on, ringed: ringed) }
            .buttonStyle(.plain)
            // The picture holds the keyboard focus and steps through the numbers: the numbers stay out of the key loop.
            .focusable(false)
            .help("\(Format.clock(pin.at)) · \(pin.topic.map { "\($0): " } ?? "")\(pin.text)")
            .accessibilityLabel(SessionTimelineView.spoken(pin))
            .accessibilityAddTraits(on ? .isSelected : [])
    }
}

/// The drawing: the scale's lines, the phase bands, and every lane's marks.
private struct TimelineCanvas: View {
    let timeline: SessionTimeline
    let geometry: TimelineGeometry
    let selected: String?

    var body: some View {
        // The accent is read outside this body; reading the theme here makes the drawing follow a change.
        let _ = ColorTheme.current
        Canvas { context, size in
            let g = geometry
            guard g.plot > 0 else { return }
            drawScale(&context, g, height: size.height)
            drawBands(&context, g)
            for (index, lane) in timeline.lanes.enumerated() {
                guard let frame = g.frame(.lane(index)) else { continue }
                drawLane(&context, lane, g, y: frame.y, height: frame.height)
            }
            if let pin = timeline.pins.first(where: { $0.id == selected }), let pins = g.frame(.pins) {
                // The picked moment's time, down through the lanes.
                let x = g.x(pin.at)
                let line = CGRect(x: x - 0.5, y: pins.y + pins.height, width: 1, height: max(0, size.height - pins.y - pins.height))
                context.fill(Path(line), with: .color(Palette.accent.opacity(0.45)))
            }
        }
        // What the pointer reads out, for a screen reader without one: the phases, then each lane's marks in order.
        .accessibilityElement(children: .ignore)
        .accessibilityChildren {
            if !timeline.bands.isEmpty {
                Text("Phases: " + timeline.bands.map(\.help).joined(separator: "; "))
            }
            ForEach(timeline.lanes) { lane in
                Text("\(lane.title): " + lane.marks.map(\.help).joined(separator: "; "))
            }
        }
    }

    private func drawScale(_ context: inout GraphicsContext, _ g: TimelineGeometry, height: CGFloat) {
        // Minutes, or seconds for a session under two minutes.
        let inSeconds = TimelineGeometry.secondsStep(timeline.seconds)
        let length = inSeconds == nil ? timeline.seconds / 60 : timeline.seconds
        let step = inSeconds ?? TimelineGeometry.step(minutes: length)
        let unit = inSeconds == nil ? "min" : "s"
        let last = floor(length / step + 0.001) * step
        var m = 0.0
        while m <= last + 0.001 {
            let x = g.x(inSeconds == nil ? m * 60 : m)
            context.fill(Path(CGRect(x: x - 0.5, y: TimelineGeometry.axisHeight, width: 1, height: height - TimelineGeometry.axisHeight)), with: .color(Palette.line))
            // The unit once, on the last mark.
            let label = m == 0 ? "0" : abs(m - last) < 0.001 ? "\(Int(m)) \(unit)" : "\(Int(m))"
            let text = context.resolve(Text(label).font(.mono(10)).foregroundColor(Palette.label3))
            let w = text.measure(in: CGSize(width: 80, height: 20)).width
            context.draw(text, at: CGPoint(x: min(max(x, TimelineGeometry.labelWidth + w / 2), g.width - w / 2), y: TimelineGeometry.axisHeight / 2))
            m += step
        }
    }

    private func drawBands(_ context: inout GraphicsContext, _ g: TimelineGeometry) {
        guard let frame = g.frame(.bands) else { return }
        let gap: CGFloat = 2
        for band in timeline.bands {
            let x0 = g.x(band.start) + gap / 2, x1 = g.x(band.end) - gap / 2
            guard x1 > x0 else { continue }
            let rect = CGRect(x: x0, y: frame.y, width: x1 - x0, height: frame.height)
            context.fill(Path(roundedRect: rect, cornerRadius: 6, style: .continuous), with: .color(Palette.fillStrong))
            var labelEnd = x1
            if let over = band.overFrom, over < band.end {
                let ox = max(g.x(over), x0)
                var clipped = context
                clipped.clip(to: Path(roundedRect: rect, cornerRadius: 6, style: .continuous))
                // Quiet amber: time past the plan is worth seeing, not an alarm.
                clipped.fill(Path(CGRect(x: ox, y: frame.y, width: x1 - ox, height: frame.height)), with: .color(Palette.warningFill))
                clipped.fill(Path(CGRect(x: ox, y: frame.y, width: 1.5, height: frame.height)), with: .color(Palette.warning.opacity(0.7)))
                let plus = "+\(max(1, Int(((band.end - over) / 60).rounded())))"
                let text = clipped.resolve(Text(plus).font(.ui(11, .semibold)).monospacedDigit().foregroundColor(Palette.warning))
                if text.measure(in: CGSize(width: 200, height: 20)).width + 6 <= x1 - ox {
                    clipped.draw(text, at: CGPoint(x: (ox + x1) / 2, y: rect.midY))
                }
                labelEnd = ox
            }
            // The phase's name, cut short ("Clar.", "C") when the band is narrow; nothing rather than part of a word.
            for candidate in [band.title, PhaseTimelineLayout.abbreviation(band.title), String(band.title.prefix(1))] {
                let text = context.resolve(Text(candidate).font(.ui(11.5, .semibold)).foregroundColor(Palette.label))
                if text.measure(in: CGSize(width: 400, height: 20)).width + 10 <= labelEnd - x0 {
                    context.draw(text, at: CGPoint(x: x0 + 6, y: rect.midY), anchor: .leading)
                    break
                }
            }
        }
        // Time booked and not used.
        if timeline.seconds - timeline.used >= 30 {
            let x0 = g.x(timeline.used) + gap, x1 = g.x(timeline.seconds)
            if x1 > x0 + 4 {
                let rect = CGRect(x: x0, y: frame.y, width: x1 - x0, height: frame.height)
                var hatch = context
                hatch.clip(to: Path(roundedRect: rect, cornerRadius: 6, style: .continuous))
                var path = Path()
                var x = x0 - frame.height
                while x < x1 { path.move(to: CGPoint(x: x, y: rect.maxY)); path.addLine(to: CGPoint(x: x + frame.height, y: rect.minY)); x += 6 }
                hatch.stroke(path, with: .color(Palette.fillStrong), lineWidth: 1)
            }
        }
    }

    private func color(_ tone: SessionTimeline.Tone) -> Color {
        switch tone {
        case .you: Palette.accent
        case .other: Palette.label3
        case .assistant: Palette.violet
        case .neutral: Palette.label3
        case .pass: Palette.positive
        case .fail: Palette.negative
        case .warning: Palette.warning
        }
    }

    private func drawLane(_ context: inout GraphicsContext, _ lane: SessionTimeline.Lane, _ g: TimelineGeometry, y: CGFloat, height: CGFloat) {
        let mid = y + height / 2
        // No line along the lane: the scale's hairlines are enough, and the marks stand alone.
        switch lane.style {
        case .spans:
            // A thin strip: the other side in a pale grey, you in the accent over it.
            for m in lane.marks {
                let x0 = g.x(m.start), w = max(2, g.x(m.end) - x0)
                let bar = CGRect(x: x0, y: mid - TimelineGeometry.spanHeight / 2, width: w, height: TimelineGeometry.spanHeight)
                let fill = m.tone == .other ? TimelineGeometry.theirTalk : color(m.tone)
                context.fill(Path(roundedRect: bar, cornerRadius: TimelineGeometry.spanHeight / 2), with: .color(fill))
            }
        case .ticks:
            for m in lane.marks {
                let x = min(g.x(m.start), g.width - 2)
                context.fill(Path(roundedRect: CGRect(x: x - 1, y: y + 3, width: 2, height: height - 6), cornerRadius: 1), with: .color(color(m.tone)))
            }
        case .dots:
            for m in lane.marks {
                let r = 2.5 + 3.5 * CGFloat(min(max(m.weight, 0), 1))
                let x = min(max(g.x(m.start), TimelineGeometry.labelWidth + r), g.width - r)
                let dot = CGRect(x: x - r, y: mid - r, width: 2 * r, height: 2 * r)
                context.fill(Path(ellipseIn: dot), with: .color(color(m.tone).opacity(0.85)))
                context.stroke(Path(ellipseIn: dot), with: .color(Palette.panel), lineWidth: 1)
            }
        case .chips:
            let runs = lane.marks.compactMap { m -> SessionLanes.Run? in
                guard let passed = m.passed, let total = m.total else { return nil }
                return SessionLanes.Run(at: m.start, passed: passed, total: total, clean: m.tone == .pass, label: m.label)
            }
            for chip in TestLabels.place(runs, scaleSeconds: timeline.seconds, width: g.plot) {
                let run = chip.shown
                let rect = CGRect(x: TimelineGeometry.labelWidth + chip.x, y: y + 1, width: TestLabels.width(run), height: height - 2)
                let shape = Path(roundedRect: rect, cornerRadius: 4, style: .continuous)
                context.fill(shape, with: .color(run.clean ? Palette.positiveFill : Palette.negativeFill))
                // How much passed, as a bar along the chip's foot: runs whose totals differ (examples, then every test) still
                // read as climbing or not.
                if let share = TestLabels.share(run), !run.clean {
                    var foot = context
                    foot.clip(to: shape)
                    let bar = CGRect(x: rect.minX, y: rect.maxY - 3, width: rect.width, height: 3)
                    foot.fill(Path(bar), with: .color(Palette.negative.opacity(0.25)))
                    foot.fill(Path(CGRect(x: bar.minX, y: bar.minY, width: bar.width * share, height: bar.height)), with: .color(Palette.positive))
                }
                let text = context.resolve(Text(TestLabels.text(run)).font(.mono(10, .semibold)).foregroundColor(run.clean ? Palette.positive : Palette.negative))
                context.draw(text, at: CGPoint(x: rect.midX, y: rect.midY - (run.clean ? 0 : 1)))
            }
        }
    }
}
