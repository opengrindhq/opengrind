import AppKit
import QuartzCore
import SwiftUI

/// One start for every drawing on a Home, so they move in step as the design's do. Home makes a new one each time it appears, and the drawings
/// start from their beginning the first time they run.
@MainActor
final class HomeArtClock {
    private(set) var start: CFTimeInterval?

    func startIfNeeded(now: CFTimeInterval = CACurrentMediaTime()) -> CFTimeInterval {
        if let start { return start }
        start = now
        return now
    }

    /// The drawings move only on a window you can see, in the app you are using, on a page that is showing, and with Reduce Motion off.
    /// Anything else stops them completely.
    static func runs(visible: Bool, active: Bool, hidden: Bool, reduceMotion: Bool) -> Bool { visible && active && !hidden && !reduceMotion }
}

/// A Home card's drawing. The frames are Core Animation's, run by the system with no work in the app per frame.
struct HomeArt: NSViewRepresentable {
    let kind: HomeArtKind
    let clock: HomeArtClock
    @Environment(\.accessibilityReduceMotion) private var reduceMotion

    func makeNSView(context: Context) -> HomeArtLayerView { HomeArtLayerView(kind: kind, clock: clock) }

    func updateNSView(_ view: HomeArtLayerView, context: Context) {
        view.reduceMotion = reduceMotion
    }
}

/// The drawing's layers: one for each element of the design's SVG, a group's children under it so a group's opacity composites as SVG's does.
/// Each layer's own values are the drawing's finished frame, which is what shows with Reduce Motion on, before the first frame runs and in a
/// window's snapshot (`cacheDisplay` draws these layers' own values). The motion is added on top, and paused, not taken away, whenever it must stop.
final class HomeArtLayerView: NSView {
    let kind: HomeArtKind
    private let clock: HomeArtClock
    private let container = CALayer()
    /// Every shape with its style, to colour again when the appearance or the colour theme changes.
    private var shapes: [(layer: CAShapeLayer, style: HomeArtStyle)] = []
    /// Every layer with its element, to give motion to.
    private var elements: [(layer: CALayer, node: HomeArtNode)] = []
    private var builtSize: CGSize = .zero
    /// The clock's start in the container's own time, kept so a rebuild picks the motion up where it was.
    private var localStart: CFTimeInterval?
    private var observers: [NSObjectProtocol] = []
    private var occlusionObserver: NSObjectProtocol?

    var reduceMotion = false {
        didSet { if reduceMotion != oldValue { updateRunning() } }
    }

    /// Whether the motion is on and moving. Off before it first runs, while stopped and with Reduce Motion.
    var isAnimating: Bool { localStart != nil && container.speed != 0 && !reduceMotion }

    /// Whether the motion has been added to the layers at all.
    var hasMotion: Bool { elements.contains { !($0.layer.animationKeys() ?? []).isEmpty } }

    init(kind: HomeArtKind, clock: HomeArtClock) {
        self.kind = kind
        self.clock = clock
        super.init(frame: .zero)
        wantsLayer = true
        container.isGeometryFlipped = true      // the design's space: y runs down
        container.masksToBounds = false
        layer?.addSublayer(container)
        let center = NotificationCenter.default
        for name in [NSApplication.didBecomeActiveNotification, NSApplication.didResignActiveNotification] {
            observers.append(center.addObserver(forName: name, object: nil, queue: .main) { [weak self] _ in
                MainActor.assumeIsolated { self?.updateRunning() }
            })
        }
        observers.append(center.addObserver(forName: .colorThemeDidChange, object: nil, queue: .main) { [weak self] _ in
            MainActor.assumeIsolated { self?.paint() }
        })
    }

    @available(*, unavailable)
    required init?(coder: NSCoder) { fatalError() }

    deinit {
        for observer in observers { NotificationCenter.default.removeObserver(observer) }
        if let occlusionObserver { NotificationCenter.default.removeObserver(occlusionObserver) }
    }

    override var isOpaque: Bool { false }
    override func hitTest(_ point: NSPoint) -> NSView? { nil }

    override func layout() {
        super.layout()
        if bounds.size != builtSize { build() }
    }

    override func viewDidMoveToWindow() {
        super.viewDidMoveToWindow()
        if let occlusionObserver { NotificationCenter.default.removeObserver(occlusionObserver) }
        occlusionObserver = window.map { window in
            NotificationCenter.default.addObserver(forName: NSWindow.didChangeOcclusionStateNotification, object: window, queue: .main) { [weak self] _ in
                MainActor.assumeIsolated { self?.updateRunning() }
            }
        }
        updateScale()
        updateRunning()
    }

    override func viewDidHide() {
        super.viewDidHide()
        updateRunning()
    }

    override func viewDidUnhide() {
        super.viewDidUnhide()
        updateRunning()
    }

    override func viewDidChangeBackingProperties() {
        super.viewDidChangeBackingProperties()
        updateScale()
    }

    override func viewDidChangeEffectiveAppearance() {
        super.viewDidChangeEffectiveAppearance()
        paint()
    }

    // MARK: Building

    private var scale: CGFloat {
        let box = kind.viewBox
        return bounds.width > 0 ? bounds.width / box.width : 1
    }

    /// The layers at this size. The scale goes into the paths themselves, not onto a parent layer, so every line is drawn sharp at its own width.
    private func build() {
        CATransaction.begin()
        CATransaction.setDisableActions(true)
        defer { CATransaction.commit() }
        builtSize = bounds.size
        container.frame = bounds
        container.sublayers?.forEach { $0.removeFromSuperlayer() }
        shapes = []
        elements = []
        let s = scale
        for node in HomeArtScene.of(kind).nodes { container.addSublayer(layer(for: node, scale: s, in: bounds)) }
        updateScale()
        paint()
        if localStart != nil, !reduceMotion { addMotion() }
    }

    private func layer(for node: HomeArtNode, scale s: CGFloat, in frame: CGRect) -> CALayer {
        let style = node.style
        let still = HomeArtFrame.still(style)
        let made: CALayer
        if let path = node.path {
            let shape = CAShapeLayer()
            var transform = CGAffineTransform(scaleX: s, y: s)
            if style.fillBox == true {
                // Its own box, with the origin at its middle: a scale is about the element's centre.
                let box = path.boundingBoxOfPath.applying(transform)
                shape.bounds = CGRect(origin: .zero, size: box.size)
                shape.position = CGPoint(x: box.midX, y: box.midY)
                transform = transform.concatenating(CGAffineTransform(translationX: -box.minX, y: -box.minY))
            } else {
                shape.frame = frame
            }
            shape.path = path.copy(using: &transform)
            shape.lineWidth = (style.strokeWidth ?? 1) * s
            shape.lineCap = style.roundCap == true ? .round : .butt
            shape.lineJoin = style.roundJoin == true ? .round : .miter
            if let trim = still.trim {
                shape.strokeStart = trim.start
                shape.strokeEnd = trim.end
            }
            shapes.append((shape, style))
            made = shape
        } else {
            made = CALayer()
            made.frame = frame
            made.allowsGroupOpacity = true
        }
        made.opacity = Float(still.opacity)
        made.transform = CATransform3DMakeTranslation(still.translate.x * s, still.translate.y * s, 0)
        made.actions = ["opacity": NSNull(), "transform": NSNull(), "strokeStart": NSNull(), "strokeEnd": NSNull(), "path": NSNull()]
        // In drawing order, a group before what it holds.
        elements.append((made, node))
        for child in node.children { made.addSublayer(layer(for: child, scale: s, in: made.bounds)) }
        return made
    }

    private func updateScale() {
        let backing = window?.backingScaleFactor ?? NSScreen.main?.backingScaleFactor ?? 2
        container.contentsScale = backing
        for (layer, _) in elements { layer.contentsScale = backing }
    }

    /// The design's colours for this appearance. Colour never moves.
    private func paint() {
        CATransaction.begin()
        CATransaction.setDisableActions(true)
        defer { CATransaction.commit() }
        let dark = effectiveAppearance.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua
        for (shape, style) in shapes {
            if case .token(let token)? = style.fill { shape.fillColor = token.color(dark: dark) } else { shape.fillColor = style.fill == HomeArtStyle.Paint.none ? nil : CGColor.black }
            if case .token(let token)? = style.stroke { shape.strokeColor = token.color(dark: dark) } else { shape.strokeColor = nil }
        }
    }

    // MARK: Motion

    /// The motion for every element that has one, from the shared start. Its timing is the design's keyframes, one to one.
    private func addMotion() {
        guard let localStart else { return }
        let s = scale
        for (layer, node) in elements {
            for animation in HomeArtMotionBuilder.animations(for: node, scale: s) {
                animation.beginTime = localStart + node.delay
                layer.add(animation, forKey: animation.keyPath)
            }
        }
    }

    private func removeMotion() {
        for (layer, _) in elements { layer.removeAllAnimations() }
    }

    func updateRunning() {
        let visible = window?.occlusionState.contains(.visible) ?? false
        let runs = HomeArtClock.runs(visible: visible, active: NSApplication.shared.isActive, hidden: isHiddenOrHasHiddenAncestor, reduceMotion: reduceMotion)
        if reduceMotion {
            // One still frame: the layers' own values.
            removeMotion()
            localStart = nil
            resume()
            return
        }
        if runs {
            if localStart == nil {
                resume()
                localStart = container.convertTime(clock.startIfNeeded(), from: nil)
                addMotion()
            } else {
                resume()
            }
        } else {
            pause()
        }
    }

    /// Stops every motion where it is. Nothing is computed while stopped.
    private func pause() {
        guard container.speed != 0 else { return }
        let now = container.convertTime(CACurrentMediaTime(), from: nil)
        container.speed = 0
        container.timeOffset = now
    }

    private func resume() {
        guard container.speed == 0 else { return }
        let paused = container.timeOffset
        container.speed = 1
        container.timeOffset = 0
        container.beginTime = 0
        container.beginTime = container.convertTime(CACurrentMediaTime(), from: nil) - paused
    }

    /// The drawing's own layers, to render them away from any window: for measuring what drawing their frames costs.
    var drawingLayer: CALayer { container }

    /// Runs the motion whatever the window, as it runs on a Home you can see: for measuring what running costs. The next change of window, app
    /// or Reduce Motion decides again.
    func runAsIfSeen() {
        if bounds.size != builtSize { build() }
        resume()
        if localStart == nil {
            localStart = container.convertTime(clock.startIfNeeded(), from: nil)
            addMotion()
        }
    }

    /// Stops the motion at `time` seconds after the drawings' start, whatever the window: for tests and comparison pictures, which read the
    /// frame Core Animation itself would show then.
    func seek(to time: Double) {
        if bounds.size != builtSize { build() }
        if localStart == nil {
            localStart = container.convertTime(CACurrentMediaTime(), from: nil)
            addMotion()
        }
        container.speed = 0
        container.beginTime = 0
        container.timeOffset = (localStart ?? 0) + time
    }

    /// The opacity Core Animation shows now for each element, in drawing order: for tests.
    func shownOpacities() -> [Double] {
        elements.map { Double(($0.layer.presentation() ?? $0.layer).opacity) }
    }
}

/// Core Animation's keyframes for an element, from the design's: the same key times, one timing per segment, and a dash's offset as stroke trim.
enum HomeArtMotionBuilder {
    /// The drawings never ask for more than 60 frames a second. They run for as long as Home is in front, and their motion is slow (one loop
    /// is 8 seconds), so a display's 120 would only double the redrawing of every moving stroke. Under load the system may go down to 30.
    static let frameRate = CAFrameRateRange(minimum: 30, maximum: 60, preferred: 60)

    @MainActor static func animations(for node: HomeArtNode, scale s: CGFloat) -> [CAKeyframeAnimation] {
        let style = node.style
        guard let name = style.animation, let motion = HomeArtMotion.all[name] else { return [] }
        let timing = style.timing ?? .easeInOut
        let still = HomeArtFrame.still(style)
        var made: [CAKeyframeAnimation] = []
        func add(_ keyPath: String, _ keys: [HomeArtMotion.Key], timing: HomeArtTiming, _ transform: (Double) -> Double = { $0 }) {
            guard keys.count > 1 else { return }
            let animation = CAKeyframeAnimation(keyPath: keyPath)
            animation.keyTimes = keys.map { NSNumber(value: $0.time) }
            switch timing {
            case .hold:
                // Discrete takes one more time than values: each value holds until the next time.
                animation.calculationMode = .discrete
                animation.values = keys.dropLast().map { transform($0.value) }
            case .linear:
                animation.values = keys.map { transform($0.value) }
                animation.timingFunctions = Array(repeating: CAMediaTimingFunction(name: .linear), count: keys.count - 1)
            case .easeInOut:
                animation.values = keys.map { transform($0.value) }
                animation.timingFunctions = Array(repeating: CAMediaTimingFunction(name: .easeInEaseOut), count: keys.count - 1)
            }
            animation.duration = HomeArtMotion.duration
            animation.repeatCount = .infinity
            animation.fillMode = .backwards
            animation.isRemovedOnCompletion = false
            animation.preferredFrameRateRange = frameRate
            made.append(animation)
        }
        add("opacity", motion.keys(.opacity, base: still.opacity), timing: timing)
        let xs = motion.keys(.translateX, base: still.translate.x), ys = motion.keys(.translateY, base: still.translate.y), sys = motion.keys(.scaleY, base: 1)
        if xs.contains(where: { $0.value != 0 }) || still.translate.x != 0 { add("transform.translation.x", xs, timing: timing) { $0 * s } }
        if ys.contains(where: { $0.value != 0 }) || still.translate.y != 0 { add("transform.translation.y", ys, timing: timing) { $0 * s } }
        if sys.contains(where: { $0.value != 1 }) { add("transform.scale.y", sys, timing: timing) }
        if let length = style.dash {
            let keys = HomeArtMotion.trimKeys(motion.keys(.dashOffset, base: style.dashOffset ?? 0), length: length)
            let trims = keys.map { (time: $0.time, trim: HomeArtMotion.trim(offset: $0.value, length: length)) }
            add("strokeStart", trims.map { ($0.time, $0.trim.start) }, timing: timing)
            add("strokeEnd", trims.map { ($0.time, $0.trim.end) }, timing: timing)
        }
        return made
    }
}
