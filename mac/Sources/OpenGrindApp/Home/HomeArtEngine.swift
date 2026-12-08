import AppKit
import CoreGraphics
import Foundation

// The drawings' engine, without a window: it reads the design's SVG and keyframes, gives every element its style from the design's class rules, and
// says what any property is at any moment. The layers (`HomeArtView`) are built from this, and the tests check it against the design.

/// A colour the drawings use, from the design's own tokens. They aren't `Palette`'s: the design's dark accent is lighter than the app's.
/// The accent tokens are Indigo's as drawn; `color(dark:theme:)` moves them to the colour theme's accent.
enum HomeArtToken: String, CaseIterable, Sendable {
    case ink1, ink2, ink3, ink4, acc, kw, panel

    /// sRGB red, green, blue and alpha, light then dark.
    var rgba: (light: [CGFloat], dark: [CGFloat]) {
        switch self {
        case .ink1: ([20, 24, 52, 0.07], [255, 255, 255, 0.08])
        case .ink2: ([20, 24, 52, 0.15], [255, 255, 255, 0.15])
        case .ink3: ([20, 24, 52, 0.28], [255, 255, 255, 0.30])
        case .ink4: ([20, 24, 52, 0.46], [255, 255, 255, 0.50])
        case .acc: ([0x51, 0x46, 0xF5, 1], [0x74, 0x68, 0xFF, 1])
        case .kw: ([81, 70, 245, 0.55], [116, 104, 255, 0.68])
        case .panel: ([0xFF, 0xFF, 0xFF, 1], [0x13, 0x14, 0x19, 1])
        }
    }

    func color(dark: Bool, theme: ColorTheme = .current) -> CGColor {
        let c = dark ? rgba.dark : rgba.light
        switch self {
        case .acc, .kw:
            let drawn = NSColor(srgbRed: c[0] / 255, green: c[1] / 255, blue: c[2] / 255, alpha: c[3])
            // Drawn round Indigo's accent (#5146F5 light, #5B4FFF dark).
            let moved = ThemeShift.color(drawn, pickedFor: NSColor(hex: dark ? 0x5B4FFF : 0x5146F5), movedTo: theme.tones(dark: dark).accent.nsColor)
            return moved.cgColor
        default:
            return CGColor(srgbRed: c[0] / 255, green: c[1] / 255, blue: c[2] / 255, alpha: c[3])
        }
    }
}

/// How a property moves between two keyframes.
enum HomeArtTiming: Equatable, Sendable {
    /// CSS's ease-in-out, cubic-bezier(.42, 0, .58, 1): exactly Core Animation's ease in, ease out.
    case easeInOut
    case linear
    /// steps(1, end): holds each keyframe's value until the next.
    case hold
}

/// What the design's class rules give an element. Every field is optional so rules merge in the order the design writes them, a later one winning.
struct HomeArtStyle: Equatable, Sendable {
    enum Paint: Equatable, Sendable { case none, token(HomeArtToken) }
    var fill: Paint?
    var stroke: Paint?
    var strokeWidth: CGFloat?
    var roundCap: Bool?
    var roundJoin: Bool?
    var opacity: Double?
    /// The dash's length, out of the path's length of 100. The gap after it is longer than the path, so one dash shows at most.
    var dash: Double?
    var dashOffset: Double?
    var translate: CGPoint?
    var animation: String?
    var timing: HomeArtTiming?
    /// transform-box: fill-box with its origin at the centre, so a scale is about the element's own middle.
    var fillBox: Bool?

    func merged(with later: HomeArtStyle) -> HomeArtStyle {
        HomeArtStyle(fill: later.fill ?? fill, stroke: later.stroke ?? stroke, strokeWidth: later.strokeWidth ?? strokeWidth, roundCap: later.roundCap ?? roundCap,
                     roundJoin: later.roundJoin ?? roundJoin, opacity: later.opacity ?? opacity, dash: later.dash ?? dash, dashOffset: later.dashOffset ?? dashOffset,
                     translate: later.translate ?? translate, animation: later.animation ?? animation, timing: later.timing ?? timing, fillBox: later.fillBox ?? fillBox)
    }

    /// What the element shows when nothing moves: its CSS base values, which the design set as each drawing's finished frame.
    var baseOpacity: Double { opacity ?? 1 }
}

/// The design's class rules, hand-copied in its order. A rule that only names a colour, a width or a base value is one line here.
enum HomeArtRules {
    typealias Rule = (name: String, style: HomeArtStyle)

    private static func fill(_ token: HomeArtToken, opacity: Double? = nil) -> HomeArtStyle { HomeArtStyle(fill: .token(token), opacity: opacity) }
    private static func line(_ token: HomeArtToken, _ width: CGFloat, cap: Bool, join: Bool, fill: HomeArtStyle.Paint = .none) -> HomeArtStyle {
        HomeArtStyle(fill: fill, stroke: .token(token), strokeWidth: width, roundCap: cap ? true : nil, roundJoin: join ? true : nil)
    }
    private static func moves(_ name: String, opacity: Double? = nil, translate: CGPoint? = nil) -> HomeArtStyle {
        HomeArtStyle(opacity: opacity, translate: translate, animation: name)
    }

    static let all: [Rule] = {
        var rules: [Rule] = [
            ("f1", fill(.ink1)), ("f2", fill(.ink2)), ("f3", fill(.ink3)), ("f4", fill(.ink4)),
            ("s2", line(.ink2, 1, cap: true, join: false)),
            ("s3", line(.ink3, 1.5, cap: true, join: true)),
            ("o3", line(.ink3, 1.5, cap: false, join: true, fill: .token(.panel))),
            ("o3f", line(.ink3, 1.25, cap: false, join: true, fill: .token(.ink1))),
            ("ac", fill(.acc)), ("acp", fill(.acc, opacity: 0.86)),
            ("acs", line(.acc, 2, cap: true, join: true)),
            ("kw", fill(.kw)),
            ("ge", line(.ink2, 1.5, cap: true, join: false)),
            ("pt", fill(.ink3)), ("ha", fill(.acc, opacity: 0.14)), ("dt", fill(.acc)),
        ]
        var comet = line(.acc, 3, cap: true, join: true)
        comet.dash = 9; comet.dashOffset = 9; comet.animation = "comet"; comet.timing = .linear
        var trail = line(.acc, 1.75, cap: true, join: true)
        trail.opacity = 0.55; trail.animation = "trail"
        rules += [("comet", comet), ("trail", trail), ("tw", moves("tw"))]
        rules += [("tok", moves("tok", opacity: 1)), ("car", moves("car", opacity: 0)), ("carL", moves("carL", opacity: 1))]
        var wire = line(.acc, 2, cap: true, join: false)
        wire.dash = 18; wire.dashOffset = 18; wire.timing = .linear
        var wC = moves("sdC")
        wC.dashOffset = -40
        rules += [("wire", wire), ("wC", wC), ("wA1", moves("sdA1")), ("wB1", moves("sdB1")), ("wA2", moves("sdA2")), ("wB2", moves("sdB2"))]
        rules += [("glowA", moves("glA", opacity: 1)), ("glowB", moves("glB", opacity: 0)), ("glowD", moves("glD", opacity: 0))]
        rules += (0...5).map { ("r\($0)", moves("sq\($0)", opacity: 0.3)) }
        rules += [("mv1", moves("mv1", translate: CGPoint(x: 0, y: 84))), ("mv3", moves("mv3", translate: CGPoint(x: 0, y: 70))),
                  ("mv4", moves("mv4", translate: CGPoint(x: 0, y: 70)))]
        var ptr = moves("ptr", opacity: 0)
        ptr.timing = .hold
        rules += [("ptr", ptr), ("spL", moves("spL", opacity: 1)), ("spR", moves("spR", opacity: 0)),
                  ("voice", moves("voice", translate: CGPoint(x: -16, y: 0)))]
        var vb = moves("vb")
        vb.fillBox = true
        rules.append(("vb", vb))
        rules += (0...3).map { ("L\($0)", moves("fl\($0)", opacity: 0.35)) }
        rules.append(("L4", moves("fl4", opacity: 1)))
        rules += [("ft", fill(.acc, opacity: 0.28)), ("fl", fill(.acc, opacity: 0.62)), ("fr", fill(.acc, opacity: 0.44))]
        // Codebase's drawing: each part comes in once and stays until the loop ends, so the still frame shows them all.
        rules += ["sel", "bub", "spk", "fix", "tick"].map { ($0, moves($0, opacity: 1)) }
        rules.append(("tk", line(.panel, 2.5, cap: true, join: true)))
        return rules
    }()

    /// An element's style: every rule naming one of its classes, in the design's order.
    static func style(classes: [String]) -> HomeArtStyle {
        all.reduce(HomeArtStyle()) { style, rule in classes.contains(rule.name) ? style.merged(with: rule.style) : style }
    }
}

// MARK: - Elements

/// One element of a drawing, in the drawing's own space.
struct HomeArtNode: Sendable {
    enum Shape: Sendable {
        case group
        case path(String)
        case rect(CGRect, rx: CGFloat, ry: CGFloat)
        case ellipse(center: CGPoint, rx: CGFloat, ry: CGFloat)
    }

    var shape: Shape
    var classes: [String]
    /// animation-delay, in seconds. A negative one starts the motion part of the way through.
    var delay: Double
    var children: [HomeArtNode] = []
    var style: HomeArtStyle { HomeArtRules.style(classes: classes) }

    /// The element's outline in the drawing's space. Nil for a group.
    var path: CGPath? {
        switch shape {
        case .group: return nil
        case .path(let d): return HomeArtPath.parse(d)
        case .rect(let rect, let rx, let ry):
            // As SVG does: a radius is at most half a side.
            return CGPath(roundedRect: rect, cornerWidth: min(rx, rect.width / 2), cornerHeight: min(ry, rect.height / 2), transform: nil)
        case .ellipse(let center, let rx, let ry):
            return CGPath(ellipseIn: CGRect(x: center.x - rx, y: center.y - ry, width: 2 * rx, height: 2 * ry), transform: nil)
        }
    }

    /// Every element under this one, this one first.
    var all: [HomeArtNode] { [self] + children.flatMap(\.all) }
}

/// A drawing: its space and its elements in drawing order.
struct HomeArtScene: Sendable {
    var viewBox: CGSize
    var nodes: [HomeArtNode]

    var all: [HomeArtNode] { nodes.flatMap(\.all) }

    /// Each drawing, read once per launch.
    @MainActor static let cache: [HomeArtKind: HomeArtScene] = Dictionary(uniqueKeysWithValues: HomeArtKind.allCases.map { ($0, parse(HomeArtScenes.svg($0))) })

    @MainActor static func of(_ kind: HomeArtKind) -> HomeArtScene { cache[kind] ?? HomeArtScene(viewBox: kind.viewBox, nodes: []) }

    /// Reads the design's SVG. It is well formed (every element is closed), so the system's XML reader takes it as it is.
    static func parse(_ svg: String) -> HomeArtScene {
        let reader = Reader()
        let parser = XMLParser(data: Data(svg.utf8))
        parser.delegate = reader
        parser.parse()
        return HomeArtScene(viewBox: reader.viewBox, nodes: reader.root)
    }

    private final class Reader: NSObject, XMLParserDelegate {
        var viewBox = CGSize(width: 320, height: 150)
        var root: [HomeArtNode] = []
        private var stack: [HomeArtNode] = []

        func parser(_ parser: XMLParser, didStartElement name: String, namespaceURI: String?, qualifiedName: String?, attributes: [String: String] = [:]) {
            let number = { (key: String) in CGFloat(Double(attributes[key] ?? "") ?? 0) }
            let shape: HomeArtNode.Shape
            switch name {
            case "svg":
                let parts = (attributes["viewBox"] ?? "").split(separator: " ").compactMap { Double($0) }
                if parts.count == 4 { viewBox = CGSize(width: parts[2], height: parts[3]) }
                return
            case "g": shape = .group
            case "path": shape = .path(attributes["d"] ?? "")
            case "rect":
                let rx = attributes["rx"].flatMap(Double.init).map { CGFloat($0) }
                let ry = attributes["ry"].flatMap(Double.init).map { CGFloat($0) }
                shape = .rect(CGRect(x: number("x"), y: number("y"), width: number("width"), height: number("height")), rx: rx ?? ry ?? 0, ry: ry ?? rx ?? 0)
            case "circle": shape = .ellipse(center: CGPoint(x: number("cx"), y: number("cy")), rx: number("r"), ry: number("r"))
            case "ellipse": shape = .ellipse(center: CGPoint(x: number("cx"), y: number("cy")), rx: number("rx"), ry: number("ry"))
            default: return
            }
            let classes = (attributes["class"] ?? "").split(separator: " ").map(String.init)
            stack.append(HomeArtNode(shape: shape, classes: classes, delay: Self.delay(attributes["style"])))
        }

        func parser(_ parser: XMLParser, didEndElement name: String, namespaceURI: String?, qualifiedName: String?) {
            guard ["g", "path", "rect", "circle", "ellipse"].contains(name), let node = stack.popLast() else { return }
            if stack.isEmpty { root.append(node) } else { stack[stack.count - 1].children.append(node) }
        }

        /// "animation-delay:.48s", the only style the design writes on an element.
        static func delay(_ style: String?) -> Double {
            guard let style, let range = style.range(of: "animation-delay:") else { return 0 }
            return Double(style[range.upperBound...].trimmingCharacters(in: CharacterSet(charactersIn: "s; "))) ?? 0
        }
    }
}

// MARK: - Paths

/// SVG path data: M L H V C A Z, absolute and relative.
enum HomeArtPath {
    static func parse(_ d: String) -> CGPath {
        let path = CGMutablePath()
        var scanner = Tokens(d)
        var current = CGPoint.zero, start = CGPoint.zero
        var command: Character = "M"
        while let next = scanner.next() {
            if case .command(let c) = next { command = c; if c == "Z" || c == "z" { path.closeSubpath(); current = start; continue } } else { scanner.pushBack(next) }
            let relative = command.isLowercase
            let base = relative ? current : .zero
            func number() -> CGFloat { scanner.number() ?? 0 }
            func point() -> CGPoint { let x = number(), y = number(); return CGPoint(x: base.x + x, y: base.y + y) }
            switch command.uppercased().first {
            case "M":
                current = point(); start = current
                path.move(to: current)
                command = relative ? "l" : "L"     // what follows a move's first pair is a line
            case "L": current = point(); path.addLine(to: current)
            case "H": current = CGPoint(x: (relative ? current.x : 0) + number(), y: current.y); path.addLine(to: current)
            case "V": current = CGPoint(x: current.x, y: (relative ? current.y : 0) + number()); path.addLine(to: current)
            case "C":
                let c1 = point(), c2 = point(), end = point()
                path.addCurve(to: end, control1: c1, control2: c2)
                current = end
            case "A":
                let rx = number(), ry = number(), rotation = number(), large = number() != 0, sweep = number() != 0
                let end = point()
                arc(path, from: current, to: end, rx: rx, ry: ry, rotation: rotation * .pi / 180, large: large, sweep: sweep)
                current = end
            default: return path
            }
        }
        return path
    }

    /// An SVG arc, from its end points to its centre (SVG 1.1, F.6.5), then as Bézier quarters.
    static func arc(_ path: CGMutablePath, from p0: CGPoint, to p1: CGPoint, rx: CGFloat, ry: CGFloat, rotation phi: CGFloat, large: Bool, sweep: Bool) {
        var rx = abs(rx), ry = abs(ry)
        guard rx > 0, ry > 0, p0 != p1 else { path.addLine(to: p1); return }
        let cosPhi = cos(phi), sinPhi = sin(phi)
        let dx = (p0.x - p1.x) / 2, dy = (p0.y - p1.y) / 2
        let x1 = cosPhi * dx + sinPhi * dy, y1 = -sinPhi * dx + cosPhi * dy
        let lambda = (x1 * x1) / (rx * rx) + (y1 * y1) / (ry * ry)
        if lambda > 1 { rx *= sqrt(lambda); ry *= sqrt(lambda) }
        let num = rx * rx * ry * ry - rx * rx * y1 * y1 - ry * ry * x1 * x1
        let den = rx * rx * y1 * y1 + ry * ry * x1 * x1
        var factor = sqrt(max(0, num / den))
        if large == sweep { factor = -factor }
        let cx1 = factor * rx * y1 / ry, cy1 = -factor * ry * x1 / rx
        let center = CGPoint(x: cosPhi * cx1 - sinPhi * cy1 + (p0.x + p1.x) / 2, y: sinPhi * cx1 + cosPhi * cy1 + (p0.y + p1.y) / 2)
        func angle(_ ux: CGFloat, _ uy: CGFloat, _ vx: CGFloat, _ vy: CGFloat) -> CGFloat { atan2(ux * vy - uy * vx, ux * vx + uy * vy) }
        let theta1 = angle(1, 0, (x1 - cx1) / rx, (y1 - cy1) / ry)
        var delta = angle((x1 - cx1) / rx, (y1 - cy1) / ry, (-x1 - cx1) / rx, (-y1 - cy1) / ry)
        if !sweep, delta > 0 { delta -= 2 * .pi } else if sweep, delta < 0 { delta += 2 * .pi }
        let pieces = max(1, Int((abs(delta) / (.pi / 2)).rounded(.up) - 1e-9))
        let step = delta / CGFloat(pieces)
        let k = 4.0 / 3.0 * tan(step / 4)
        func on(_ t: CGFloat) -> CGPoint {
            let x = rx * cos(t), y = ry * sin(t)
            return CGPoint(x: center.x + cosPhi * x - sinPhi * y, y: center.y + sinPhi * x + cosPhi * y)
        }
        func tangent(_ t: CGFloat) -> CGPoint {
            let x = -rx * sin(t), y = ry * cos(t)
            return CGPoint(x: cosPhi * x - sinPhi * y, y: sinPhi * x + cosPhi * y)
        }
        var t = theta1
        for index in 0..<pieces {
            let a = on(t), b = index == pieces - 1 ? p1 : on(t + step)
            let ta = tangent(t), tb = tangent(t + step)
            path.addCurve(to: b, control1: CGPoint(x: a.x + k * ta.x, y: a.y + k * ta.y), control2: CGPoint(x: b.x - k * tb.x, y: b.y - k * tb.y))
            t += step
        }
    }

    private struct Tokens {
        enum Token { case command(Character), number(CGFloat) }
        private let chars: [Character]
        private var index = 0
        private var held: Token?

        init(_ text: String) { chars = Array(text) }

        mutating func pushBack(_ token: Token) { held = token }

        mutating func number() -> CGFloat? {
            guard let token = next() else { return nil }
            if case .number(let value) = token { return value }
            held = token
            return nil
        }

        mutating func next() -> Token? {
            if let token = held { held = nil; return token }
            while index < chars.count, chars[index] == " " || chars[index] == "," || chars[index].isNewline { index += 1 }
            guard index < chars.count else { return nil }
            let c = chars[index]
            if c.isLetter, c != "e", c != "E" { index += 1; return .command(c) }
            var text = ""
            var seenDot = false
            if c == "-" || c == "+" { text.append(c); index += 1 }
            while index < chars.count {
                let d = chars[index]
                if d.isNumber { text.append(d) } else if d == ".", !seenDot { seenDot = true; text.append(d) } else if d == "e" || d == "E" {
                    text.append(d); index += 1
                    if index < chars.count, chars[index] == "-" || chars[index] == "+" { text.append(chars[index]) } else { continue }
                } else { break }
                index += 1
            }
            return .number(CGFloat(Double(text) ?? 0))
        }
    }
}

// MARK: - Motion

/// What a motion moves. A transform is read as its three parts, which is exact here: each motion changes one of them.
enum HomeArtProperty: String, CaseIterable, Sendable {
    case opacity, translateX, translateY, scaleY, dashOffset
}

/// One motion: for each property it names, its keyframes in order. A property's keyframes are only those that name it, as in CSS.
struct HomeArtMotion: Equatable, Sendable {
    typealias Key = (time: Double, value: Double)
    var name: String
    var tracks: [HomeArtProperty: [Key]]

    static func == (a: HomeArtMotion, b: HomeArtMotion) -> Bool {
        a.name == b.name && a.tracks.keys == b.tracks.keys && a.tracks.allSatisfy { key, keys in
            let other = b.tracks[key] ?? []
            return keys.count == other.count && zip(keys, other).allSatisfy { $0.time == $1.time && $0.value == $1.value }
        }
    }

    /// Every motion, read once per launch.
    @MainActor static let all: [String: HomeArtMotion] = parse(HomeArtScenes.keyframes)

    static let duration: Double = 8

    /// The keyframes the design writes: selectors of percentages, and opacity, transform (none, translateX, translateY, scaleY) and
    /// stroke-dashoffset.
    static func parse(_ css: String) -> [String: HomeArtMotion] {
        var motions: [String: HomeArtMotion] = [:]
        var rest = Substring(css)
        while let at = rest.range(of: "@keyframes ") {
            rest = rest[at.upperBound...]
            guard let open = rest.firstIndex(of: "{") else { break }
            let name = rest[..<open].trimmingCharacters(in: .whitespaces)
            rest = rest[rest.index(after: open)...]
            var tracks: [HomeArtProperty: [Key]] = [:]
            while let first = rest.first(where: { !$0.isWhitespace }), first != "}" {
                guard let blockOpen = rest.firstIndex(of: "{"), let blockClose = rest.firstIndex(of: "}") else { break }
                let times = rest[..<blockOpen].split(separator: ",").compactMap { Double($0.trimmingCharacters(in: .whitespaces).dropLast()) }.map { $0 / 100 }
                let declarations = rest[rest.index(after: blockOpen)..<blockClose]
                for declaration in declarations.split(separator: ";") {
                    let parts = declaration.split(separator: ":", maxSplits: 1).map { $0.trimmingCharacters(in: .whitespaces) }
                    guard parts.count == 2 else { continue }
                    for (property, value) in values(property: parts[0], value: parts[1]) {
                        for time in times { tracks[property, default: []].append((time, value)) }
                    }
                }
                rest = rest[rest.index(after: blockClose)...]
            }
            if let close = rest.firstIndex(of: "}") { rest = rest[rest.index(after: close)...] }
            for key in tracks.keys { tracks[key]?.sort { $0.time < $1.time } }
            motions[name] = HomeArtMotion(name: name, tracks: tracks)
        }
        return motions
    }

    private static func values(property: String, value: String) -> [(HomeArtProperty, Double)] {
        switch property {
        case "opacity": return Double(value).map { [(.opacity, $0)] } ?? []
        case "stroke-dashoffset": return Double(value).map { [(.dashOffset, $0)] } ?? []
        case "transform":
            var x = 0.0, y = 0.0, sy = 1.0
            func argument(_ prefix: String) -> Double? {
                guard value.hasPrefix(prefix + "(") else { return nil }
                return Double(value.dropFirst(prefix.count + 1).replacingOccurrences(of: "px", with: "").replacingOccurrences(of: ")", with: ""))
            }
            if let v = argument("translateX") { x = v } else if let v = argument("translateY") { y = v } else if let v = argument("scaleY") { sy = v }
            return [(.translateX, x), (.translateY, y), (.scaleY, sy)]
        default: return []
        }
    }

    /// A property's keyframes with its base value at 0% and 100% where the design leaves them out, as CSS does.
    func keys(_ property: HomeArtProperty, base: Double) -> [Key] {
        guard var keys = tracks[property], !keys.isEmpty else { return [] }
        if keys[0].time > 0 { keys.insert((0, base), at: 0) }
        if keys[keys.count - 1].time < 1 { keys.append((1, base)) }
        return keys
    }

    /// The value at `time` seconds after the drawings started, for an element with `delay`: before a positive delay the first keyframe holds
    /// (fill-mode both), and a negative one starts the motion part of the way through.
    static func value(_ keys: [Key], timing: HomeArtTiming, at time: Double, delay: Double) -> Double {
        guard let first = keys.first else { return 0 }
        let local = time - delay
        guard local >= 0 else { return first.value }
        let phase = local.truncatingRemainder(dividingBy: duration) / duration
        guard let upper = keys.firstIndex(where: { $0.time > phase }) else { return keys[keys.count - 1].value }
        guard upper > 0 else { return first.value }
        let a = keys[upper - 1], b = keys[upper]
        let progress = (phase - a.time) / (b.time - a.time)
        return a.value + (b.value - a.value) * eased(progress, timing)
    }

    static func eased(_ progress: Double, _ timing: HomeArtTiming) -> Double {
        switch timing {
        case .linear: progress
        case .hold: 0
        case .easeInOut: cubicBezier(progress, x1: 0.42, y1: 0, x2: 0.58, y2: 1)
        }
    }

    /// CSS's cubic-bezier: the curve's y where its x is `x`.
    static func cubicBezier(_ x: Double, x1: Double, y1: Double, x2: Double, y2: Double) -> Double {
        func coordinate(_ t: Double, _ p1: Double, _ p2: Double) -> Double { 3 * (1 - t) * (1 - t) * t * p1 + 3 * (1 - t) * t * t * p2 + t * t * t }
        var low = 0.0, high = 1.0, t = x
        for _ in 0..<40 {
            let value = coordinate(t, x1, x2)
            if abs(value - x) < 1e-7 { break }
            if value < x { low = t } else { high = t }
            t = (low + high) / 2
        }
        return coordinate(t, y1, y2)
    }

    // MARK: Dashes as trim

    /// A dash of `length` on a path of 100, moved by `offset`, draws [−offset, length − offset] of the path: as stroke trim, clamped to the path.
    static func trim(offset: Double, length: Double) -> (start: Double, end: Double) {
        let start = min(1, max(0, -offset / 100)), end = min(1, max(0, (length - offset) / 100))
        return (start, max(start, end))
    }

    /// A dash's keyframes with a key added wherever its offset crosses a point where the clamp bends (length, 0, length − 100, −100), so stroke
    /// trim moving straight between keys is exactly the dash moving. Only for straight (linear) motion, which every dash in the design has.
    static func trimKeys(_ keys: [Key], length: Double) -> [Key] {
        guard keys.count > 1 else { return keys }
        let bends = [length, 0, length - 100, -100]
        var out: [Key] = [keys[0]]
        for (a, b) in zip(keys, keys.dropFirst()) {
            if a.value != b.value {
                let crossings = bends.compactMap { bend -> Double? in
                    let f = (bend - a.value) / (b.value - a.value)
                    return f > 0 && f < 1 ? f : nil
                }.sorted()
                for f in crossings { out.append((a.time + (b.time - a.time) * f, a.value + (b.value - a.value) * f)) }
            }
            out.append(b)
        }
        return out
    }
}

/// What an element shows at a moment, from its style and its motion. The one rule the layers, the tests and the comparison pictures all use.
struct HomeArtFrame: Equatable, Sendable {
    var opacity: Double
    var translate: CGPoint
    var scaleY: Double
    var trim: (start: Double, end: Double)?

    static func == (a: HomeArtFrame, b: HomeArtFrame) -> Bool {
        a.opacity == b.opacity && a.translate == b.translate && a.scaleY == b.scaleY && a.trim?.start == b.trim?.start && a.trim?.end == b.trim?.end
    }

    /// The finished frame: every base value.
    static func still(_ style: HomeArtStyle) -> HomeArtFrame {
        HomeArtFrame(opacity: style.baseOpacity, translate: style.translate ?? .zero, scaleY: 1,
                     trim: style.dash.map { trim(offset: style.dashOffset ?? 0, length: $0) })
    }

    /// The frame at `time` seconds after the drawings started.
    @MainActor static func at(_ time: Double, node: HomeArtNode) -> HomeArtFrame {
        let style = node.style
        var frame = still(style)
        guard let name = style.animation, let motion = HomeArtMotion.all[name] else { return frame }
        let timing = style.timing ?? .easeInOut
        func value(_ property: HomeArtProperty, base: Double) -> Double? {
            let keys = motion.keys(property, base: base)
            return keys.isEmpty ? nil : HomeArtMotion.value(keys, timing: timing, at: time, delay: node.delay)
        }
        if let v = value(.opacity, base: frame.opacity) { frame.opacity = v }
        if let v = value(.translateX, base: frame.translate.x) { frame.translate.x = v }
        if let v = value(.translateY, base: frame.translate.y) { frame.translate.y = v }
        if let v = value(.scaleY, base: 1) { frame.scaleY = v }
        if let length = style.dash, let v = value(.dashOffset, base: style.dashOffset ?? 0) { frame.trim = trim(offset: v, length: length) }
        return frame
    }

    private static func trim(offset: Double, length: Double) -> (start: Double, end: Double) { HomeArtMotion.trim(offset: offset, length: length) }
}
