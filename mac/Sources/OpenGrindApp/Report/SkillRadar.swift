import AppKit
import OpenGrindCore
import SwiftUI

/// One skill as a radar draws it: an interview report's rubric dimension out of 5, or a Codebase review's out of 4.
struct SkillScore: Identifiable, Equatable {
    var id: String
    var name: String
    var score: Int

    init(id: String, name: String, score: Int) { self.id = id; self.name = name; self.score = score }

    init(dimension: RubricDimension, score: Int) {
        self.init(id: dimension.rawValue, name: Format.rubricDimension(dimension), score: score)
    }
}

/// Where everything on the radar goes, as plain geometry so it is tested without a window. The
/// first skill is straight up and the rest go clockwise.
struct RadarGeometry: Equatable {
    var center: CGPoint
    var radius: CGFloat
    var count: Int
    /// The top score, the outer ring: 5 for an interview's skills, 4 for a Codebase round's. Every scale fills the same circle,
    /// so a full mark reaches the same ring whichever it is.
    var maxScore = 5

    func angle(_ index: Int) -> Double {
        -Double.pi / 2 + 2 * Double.pi * Double(index) / Double(max(count, 1))
    }

    /// The point `value` (0 to the top score) out along a skill's axis.
    func point(_ index: Int, value: Double) -> CGPoint {
        let distance = radius * CGFloat(value / Double(maxScore))
        return CGPoint(x: center.x + distance * CGFloat(cos(angle(index))), y: center.y + distance * CGFloat(sin(angle(index))))
    }

    /// Where a skill's label is anchored, outside the outer ring.
    func labelPoint(_ index: Int, gap: CGFloat) -> CGPoint {
        CGPoint(x: center.x + (radius + gap) * CGFloat(cos(angle(index))), y: center.y + (radius + gap) * CGFloat(sin(angle(index))))
    }

    /// Where a label of this width starts: out from the chart on the side its axis points to, and never left of the chart's frame, which is the page's margin.
    func labelX(_ index: Int, gap: CGFloat, width: CGFloat) -> CGFloat {
        let anchor = labelPoint(index, gap: gap).x
        let side = cos(angle(index))
        let start = abs(side) < 0.25 ? anchor - width / 2 : (side > 0 ? anchor : anchor - width)
        return max(start, 0)
    }

    /// Where a label of this size goes, before any clamping: out from the chart on the side its axis points to, standing on its
    /// anchor above the chart and hanging from it below.
    func labelBox(_ index: Int, gap: CGFloat, size: CGSize) -> CGRect {
        let at = labelPoint(index, gap: gap)
        let side = cos(angle(index)), sine = sin(angle(index))
        let x = abs(side) < 0.25 ? at.x - size.width / 2 : (side > 0 ? at.x : at.x - size.width)
        let y = sine < -0.5 ? at.y - size.height : (sine > 0.5 ? at.y : at.y - size.height / 2)
        return CGRect(x: x, y: y, width: size.width, height: size.height)
    }

    /// A chart of `radius` with its labels (each one's size, in axis order) set `gap` out, moved so the chart and every label sit
    /// inside a frame from its top left, and that frame's size: nothing to spare round the edges.
    static func fitted(radius: CGFloat, labels: [CGSize], gap: CGFloat, maxScore: Int = 5) -> (geometry: RadarGeometry, size: CGSize) {
        let origin = RadarGeometry(center: .zero, radius: radius, count: labels.count, maxScore: maxScore)
        var box = CGRect.null
        for index in labels.indices {
            let p = origin.point(index, value: Double(maxScore))
            box = box.union(CGRect(x: p.x, y: p.y, width: 0, height: 0))
            box = box.union(origin.labelBox(index, gap: gap, size: labels[index]))
        }
        guard !box.isNull else { return (origin, .zero) }
        let geometry = RadarGeometry(center: CGPoint(x: -box.minX, y: -box.minY), radius: radius, count: labels.count, maxScore: maxScore)
        return (geometry, CGSize(width: ceil(box.width), height: ceil(box.height)))
    }

    /// The axis a point is over: near the chart, and closest by angle. Nil away from it.
    func axis(at location: CGPoint, reach: CGFloat) -> Int? {
        let dx = location.x - center.x, dy = location.y - center.y
        let distance = (dx * dx + dy * dy).squareRoot()
        guard count > 0, distance > 8, distance <= radius + reach else { return nil }
        let angle = atan2(Double(dy), Double(dx))
        func gap(_ i: Int) -> Double {
            let d = abs(angle - self.angle(i)).truncatingRemainder(dividingBy: 2 * .pi)
            return min(d, 2 * .pi - d)
        }
        return (0..<count).min { gap($0) < gap($1) }
    }
}

/// The report's centrepiece: a person's skills as one shape, so the strong and the weak sides show
/// at a glance. Hovering an axis, or the skill's row beside it, picks that skill out in both.
struct SkillRadar: View {
    let skills: [SkillScore]
    @Binding var focused: String?
    var maxScore = 5
    /// An earlier attempt's scores by skill id, drawn as a dashed outline under this one when it scored every skill.
    var earlier: [String: Int]? = nil
    @Environment(\.accessibilityReduceMotion) private var reduceMotion
    @State private var progress = 0.0

    /// The chart's radius, and how far out its labels stand: with five skills' names the whole chart is about 270 points across, a
    /// small picture beside the page's words, not its centrepiece.
    static let radius: CGFloat = 62
    static let labelGap: CGFloat = 8

    /// The chart's frame for these skills: the chart and its labels, nothing more, so a note under it and words beside it sit close.
    static func frameSize(_ skills: [SkillScore], maxScore: Int = 5) -> CGSize { fit(skills, maxScore: maxScore).size }

    private static func fit(_ skills: [SkillScore], maxScore: Int) -> (geometry: RadarGeometry, size: CGSize) {
        RadarGeometry.fitted(radius: radius, labels: skills.map { labelSize($0.name) }, gap: labelGap, maxScore: maxScore)
    }

    /// A label's size at its picked-out weight and scale, so picking it out never pushes it past the frame.
    static func labelSize(_ name: String) -> CGSize {
        let measured = (name as NSString).size(withAttributes: [.font: NSFont.systemFont(ofSize: 12.5, weight: .semibold)])
        return CGSize(width: ceil(measured.width * 1.04), height: ceil(measured.height))
    }


    /// The earlier attempt's score on each skill in order, or nil unless it scored every one: a shape with a missing corner
    /// would say a zero that wasn't given.
    static func earlierScores(_ skills: [SkillScore], _ earlier: [String: Int]?) -> [Int]? {
        guard let earlier, !skills.isEmpty else { return nil }
        let values = skills.compactMap { earlier[$0.id] }
        return values.count == skills.count ? values : nil
    }

    var body: some View {
        let fit = Self.fit(skills, maxScore: maxScore)
        let layout = fit.geometry, frameSize = fit.size
        return ZStack(alignment: .topLeading) {
            RadarCanvas(skills: skills, earlier: Self.earlierScores(skills, earlier), geometry: layout, focusedIndex: focusedIndex, progress: progress)
                .frame(width: frameSize.width, height: frameSize.height)
                .contentShape(Rectangle())
                .onContinuousHover { phase in
                    switch phase {
                    case .active(let location):
                        let index = layout.axis(at: location, reach: 44)
                        let dimension = index.map { skills[$0].id }
                        if dimension != focused { withAnimation(.easeOut(duration: 0.14)) { focused = dimension } }
                    case .ended:
                        withAnimation(.easeOut(duration: 0.14)) { focused = nil }
                    }
                }
            ForEach(Array(skills.enumerated()), id: \.element.id) { index, skill in
                label(skill, index: index, layout: layout)
            }
        }
        // From the top left: a long label on the right would otherwise widen the stack and move the whole chart past the page's margin.
        .frame(width: frameSize.width, height: frameSize.height, alignment: .topLeading)
        .accessibilityElement(children: .ignore)
        .accessibilityLabel("Skills out of \(maxScore)")
        .accessibilityValue(skills.map { "\($0.name) \($0.score)" }.joined(separator: ", ")
            + (Self.earlierScores(skills, earlier).map { "; last time " + zip(skills, $0).map { "\($0.name) \($1)" }.joined(separator: ", ") } ?? ""))
        .onAppear {
            guard progress == 0 else { return }
            if reduceMotion { progress = 1 } else {
                withAnimation(.timingCurve(0.2, 0.9, 0.25, 1, duration: 1.05).delay(0.1)) { progress = 1 }
            }
        }
    }

    private var focusedIndex: Int? { skills.firstIndex { $0.id == focused } }

    /// The skill's name, set out from the chart on the side its axis points to. Its score is on its row beside the chart.
    private func label(_ skill: SkillScore, index: Int, layout: RadarGeometry) -> some View {
        let gap = Self.labelGap
        let at = layout.labelPoint(index, gap: gap)
        let on = skill.id == focused
        let dimmed = focused != nil && !on
        return Text(skill.name)
            .font(.ui(12.5, on ? .semibold : .medium))
            .foregroundStyle(on ? Palette.label : Palette.label2)
            .lineLimit(1)
            .fixedSize()
            .opacity(dimmed ? 0.45 : 1)
            .scaleEffect(on ? 1.04 : 1)
            .alignmentGuide(.leading) { d in -layout.labelX(index, gap: gap, width: d.width) }
        .alignmentGuide(.top) { d in
            // Above the chart, the label stands on its anchor; below, it hangs from it.
            let sine = sin(layout.angle(index))
            return sine < -0.5 ? d.height - at.y : (sine > 0.5 ? -at.y : d.height / 2 - at.y)
        }
    }
}

/// The chart itself, redrawn on each frame of its entrance: every point travels out from the
/// middle along its axis, a little after the one before it, and settles.
private struct RadarCanvas: View, Animatable {
    let skills: [SkillScore]
    let earlier: [Int]?
    let geometry: RadarGeometry
    let focusedIndex: Int?
    var progress: Double
    @Environment(\.colorScheme) private var scheme

    var animatableData: Double {
        get { progress }
        set { progress = newValue }
    }

    /// How far out a point has come, 0 to 1 and a touch past it before settling.
    private func reach(_ index: Int) -> Double {
        let count = max(skills.count, 1)
        let start = 0.32 * Double(index) / Double(count)
        let t = min(max((progress - start) / (1 - start), 0), 1)
        // Ease out with a small overshoot.
        let s = 1.25
        let u = t - 1
        return u * u * ((s + 1) * u + s) + 1
    }

    var body: some View {
        // The drawing reads the accent outside this body; reading the theme here makes it follow a change.
        let _ = ColorTheme.current
        Canvas { context, _ in
            drawRings(&context)
            drawEarlier(&context)
            drawShape(&context)
            drawPoints(&context)
        }
    }

    private func polygon(value: Double) -> Path {
        var path = Path()
        for index in skills.indices {
            let p = geometry.point(index, value: value)
            if index == 0 { path.move(to: p) } else { path.addLine(to: p) }
        }
        path.closeSubpath()
        return path
    }

    private func drawRings(_ context: inout GraphicsContext) {
        // Bands, outermost first, so each step reads as a level to reach.
        for level in stride(from: geometry.maxScore, through: 1, by: -1) {
            let band = polygon(value: Double(level))
            context.fill(band, with: .color(level % 2 == 1 ? Palette.radarBand : Palette.panel))
        }
        for level in 1...geometry.maxScore {
            let outer = level == geometry.maxScore
            context.stroke(polygon(value: Double(level)), with: .color(outer ? Palette.line2 : Palette.line), lineWidth: 1)
        }
        for index in skills.indices {
            var spoke = Path()
            spoke.move(to: geometry.center)
            spoke.addLine(to: geometry.point(index, value: Double(geometry.maxScore)))
            let on = index == focusedIndex
            context.stroke(spoke, with: .color(on ? Palette.accentRing : Palette.line), lineWidth: on ? 1.5 : 1)
        }
        // No numbers on the rings: at this size they crowd the middle, and the skills' rows give each score.
    }

    /// The earlier attempt: a dashed outline, quiet, so this attempt's shape reads first and the change shows against it.
    private func drawEarlier(_ context: inout GraphicsContext) {
        guard let earlier else { return }
        var path = Path()
        for (index, score) in earlier.enumerated() {
            let p = geometry.point(index, value: Double(score))
            if index == 0 { path.move(to: p) } else { path.addLine(to: p) }
        }
        path.closeSubpath()
        context.stroke(path, with: .color(Palette.label3.opacity(0.8)), style: StrokeStyle(lineWidth: 1.5, lineJoin: .round, dash: [4, 3]))
    }

    private var valuePath: Path {
        var path = Path()
        for (index, skill) in skills.enumerated() {
            let p = geometry.point(index, value: Double(skill.score) * reach(index))
            if index == 0 { path.move(to: p) } else { path.addLine(to: p) }
        }
        path.closeSubpath()
        return path
    }

    private func drawShape(_ context: inout GraphicsContext) {
        let path = valuePath
        let box = path.boundingRect
        let start = CGPoint(x: box.minX, y: box.minY), end = CGPoint(x: box.maxX, y: box.maxY)
        let dark = scheme == .dark
        context.fill(path, with: .linearGradient(
            Gradient(colors: [Palette.accent.opacity(dark ? 0.42 : 0.26), Palette.accent2.opacity(dark ? 0.26 : 0.18)]),
            startPoint: start, endPoint: end))
        var glow = context
        glow.addFilter(.shadow(color: Palette.accent.opacity(dark ? 0.55 : 0.32), radius: 10, y: 2))
        glow.stroke(path, with: .linearGradient(
            Gradient(colors: [Palette.accent, Palette.accent2]), startPoint: start, endPoint: end),
            style: StrokeStyle(lineWidth: 2.5, lineCap: .round, lineJoin: .round))
    }

    private func drawPoints(_ context: inout GraphicsContext) {
        for (index, skill) in skills.enumerated() {
            let p = geometry.point(index, value: Double(skill.score) * reach(index))
            let on = index == focusedIndex
            if on {
                let halo = CGRect(x: p.x - 13, y: p.y - 13, width: 26, height: 26)
                context.fill(Path(ellipseIn: halo), with: .color(Palette.accentTint))
                context.stroke(Path(ellipseIn: halo), with: .color(Palette.accentRing), lineWidth: 1)
            }
            let r: CGFloat = on ? 6 : 4.5
            let dot = CGRect(x: p.x - r, y: p.y - r, width: 2 * r, height: 2 * r)
            context.fill(Path(ellipseIn: dot), with: .color(Palette.panel))
            context.stroke(Path(ellipseIn: dot), with: .color(on ? Palette.accent : Palette.accentStroke), lineWidth: 2.5)
        }
    }
}

extension Palette {
    /// The radar's alternating bands.
    static let radarBand = Color(light: NSColor(srgb: 20, 24, 52, 0.022), dark: NSColor(white: 1, alpha: 0.022))

    /// A score's colour: green when strong, red when weak, the neutral text colour between, as
    /// the signal bars do. Colour says something or stays out of the way. On 5: 4 and 5 are strong, 3 between; on 4: 4 is
    /// strong, 3 between; below is weak on either.
    static func skill(_ score: Int, of scale: Int = 5) -> Color {
        let share = Double(score) / Double(max(scale, 1))
        return share >= 0.8 ? positive : share >= 0.6 ? label2 : negative
    }
}
