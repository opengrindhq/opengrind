import AppKit
import Foundation
import Metal
import QuartzCore
import SwiftUI
import Testing
@testable import OpenGrindApp

/// Home's drawings against the design's own SVG and keyframes.
@MainActor
@Suite("Home's drawings")
struct HomeArtTests {
    private func scene(_ kind: HomeArtKind) -> HomeArtScene { HomeArtScene.of(kind) }
    private func count(_ kind: HomeArtKind, _ classes: String...) -> Int {
        scene(kind).all.filter { node in classes.allSatisfy(node.classes.contains) }.count
    }

    @Test func pathsReadEveryCommandTheDesignUses() {
        let arrow = HomeArtPath.parse("M5 13L13 5M7 5h6v6").boundingBoxOfPath
        #expect(arrow == CGRect(x: 5, y: 5, width: 8, height: 8), "relative h and v")
        let cylinder = HomeArtPath.parse("M268 56V94A18 6 0 0 0 304 94V56").boundingBoxOfPath
        #expect(abs(cylinder.minX - 268) < 0.01 && abs(cylinder.maxX - 304) < 0.01)
        #expect(abs(cylinder.minY - 56) < 0.01 && abs(cylinder.maxY - 100) < 0.05, "the arc is the ellipse's lower half")
        let curve = HomeArtPath.parse("M134 75C156 75 156 44 180 44").boundingBox
        #expect(curve.minY >= 44 - 0.01 && curve.maxY <= 75 + 0.01)
    }

    @Test func eachDrawingReadsWhole() {
        #expect(scene(.dsa).viewBox == CGSize(width: 240, height: 170) && scene(.build).viewBox == CGSize(width: 320, height: 150))
        #expect(count(.dsa, "pt") == 13)
        #expect(count(.dsa, "tw") == 7 && count(.dsa, "dt", "tw") == 5, "the path's seven points light: its two ends with a halo, five between")
        #expect(count(.build, "tok") == 20 && count(.build, "car") == 7 && count(.build, "carL") == 1)
        #expect(count(.systemDesign, "wire") == 5 && count(.systemDesign, "o3") == 6)
        #expect(count(.sql, "mv1") + count(.sql, "mv3") + count(.sql, "mv4") == 3 && count(.sql, "ptr") == 1)
        #expect(count(.behavioural, "vb") == 9 && count(.behavioural, "voice") == 1)
        #expect((0...4).allSatisfy { count(.fundamentals, "L\($0)") == 1 })
        #expect(["sel", "bub", "spk", "fix", "tick"].allSatisfy { count(.debugReview, $0) == 1 }, "a file, the reply, its sparkle, the fixed line, the tick")
        #expect(count(.debugReview, "tk") == 1 && scene(.debugReview).viewBox == CGSize(width: 320, height: 150))
        for kind in HomeArtKind.allCases { #expect(scene(kind).all.allSatisfy { !$0.classes.isEmpty || $0.children.count > 0 }, "\(kind)") }
    }

    @Test func everyMotionAClassNamesIsInTheKeyframes() {
        let named = Set(HomeArtRules.all.compactMap(\.style.animation))
        #expect(named.count == 38)
        #expect(named.isSubset(of: Set(HomeArtMotion.all.keys)), "\(named.subtracting(HomeArtMotion.all.keys))")
        for kind in HomeArtKind.allCases {
            for node in scene(kind).all where node.style.animation != nil { #expect(HomeArtMotion.all[node.style.animation!] != nil) }
        }
    }

    private func node(_ kind: HomeArtKind, _ classes: String..., delay: Double? = nil) throws -> HomeArtNode {
        try #require(scene(kind).all.first { n in classes.allSatisfy(n.classes.contains) && (delay == nil || n.delay == delay) })
    }

    @Test func theEvaluatorFollowsCSS() throws {
        let first = try node(.dsa, "tw", delay: 0.48)
        #expect(HomeArtFrame.at(0.3, node: first).opacity == 0, "before its delay, the first keyframe holds")
        #expect(HomeArtFrame.at(0.8, node: first).opacity == 1)

        let pointer = try node(.sql, "ptr")
        #expect(HomeArtFrame.at(0.4, node: pointer).opacity == 0, "steps: held until the next keyframe")
        #expect(HomeArtFrame.at(0.6, node: pointer).opacity == 1)
        #expect(HomeArtFrame.at(0.96, node: pointer).translate.y == 14, "and jumps, never slides")

        let token = try node(.build, "tok", delay: 0.3)
        let at = HomeArtFrame.at(0.3 + 0.16, node: token)
        let eased = HomeArtMotion.eased(2.0 / 3, .easeInOut)
        #expect(abs(at.opacity - eased) < 1e-6 && abs(at.translate.x - (-6 + 6 * eased)) < 1e-6)

        let bar = try node(.behavioural, "vb", delay: -0.52)
        #expect(abs(HomeArtFrame.at(0, node: bar).scaleY - (0.18 + 0.82 * HomeArtMotion.eased(0.625, .easeInOut))) < 1e-6, "a negative delay starts part way")

        #expect(abs(HomeArtMotion.eased(0.5, .easeInOut) - 0.5) < 1e-6)
        #expect(HomeArtMotion.eased(0.2, .easeInOut) < 0.2, "slow out of a keyframe")
    }

    @Test func aDashIsStrokeTrimWithKeysWhereTheClampBends() throws {
        let comet = try node(.dsa, "comet")
        let motion = try #require(HomeArtMotion.all["comet"])
        let keys = HomeArtMotion.trimKeys(motion.keys(.dashOffset, base: 9), length: 9)
        #expect(keys.count == 9, "0 and −91 crossed on the way out and on the jump back")
        let rest = HomeArtMotion.trim(offset: 9, length: 9), request = HomeArtMotion.trim(offset: -40, length: 18), gone = HomeArtMotion.trim(offset: -100, length: 9)
        #expect(rest.start == 0 && rest.end == 0, "at rest nothing is drawn, as the design's browser draws nothing")
        #expect(request.start == 0.4 && request.end == 0.58)
        #expect(gone.start == 1 && gone.end == 1)
        let middle = HomeArtFrame.at(0.48 + 0.3 * 8 * 0.5, node: comet).trim
        #expect(middle != nil && middle!.end - middle!.start > 0.08, "a dash of 9 along a path of 100")
        let wire = try #require(HomeArtFrame.still(try node(.systemDesign, "wC").style).trim)
        #expect(wire.start == 0.4 && wire.end == 0.58, "the still has a request on the first wire")
    }

    @Test func theStillIsTheDesignsFinishedFrame() throws {
        let still = { (kind: HomeArtKind, name: String) throws -> HomeArtFrame in HomeArtFrame.still(try node(kind, name).style) }
        #expect(try still(.dsa, "trail").opacity == 0.55)
        #expect(scene(.dsa).all.filter { $0.classes.contains("tw") }.allSatisfy { HomeArtFrame.still($0.style).opacity == 1 }, "every dot lit")
        let caret = try still(.build, "car"), last = try still(.build, "carL")
        #expect(last.opacity == 1 && caret.opacity == 0)
        #expect(try still(.sql, "mv1").translate.y == 84)
        #expect(try still(.behavioural, "voice").translate.x == -16)
        let top = try still(.fundamentals, "L4"), bottom = try still(.fundamentals, "L0")
        #expect(top.opacity == 1 && bottom.opacity == 0.35)
        #expect(try ["sel", "bub", "spk", "fix", "tick"].allSatisfy { try still(.debugReview, $0).opacity == 1 }, "Codebase's still shows every part")
    }

    @Test("Codebase's drawing tells its story in order: the file, the reply, the fix, then the tick, and all of it fades before the loop")
    func codebaseInOrder() throws {
        let appears = try ["sel", "bub", "fix", "tick"].map { name -> Double in
            let n = try node(.debugReview, name)
            return try #require(stride(from: 0.0, through: 8, by: 0.05).first { HomeArtFrame.at($0, node: n).opacity > 0.5 })
        }
        #expect(appears == appears.sorted() && Set(appears).count == 4, "\(appears)")
        #expect(try ["sel", "bub", "spk", "fix", "tick"].allSatisfy { HomeArtFrame.at(7.6, node: try node(.debugReview, $0)).opacity == 0 })
    }

    @Test func itRunsOnlyWhenItCanBeSeen() {
        #expect(HomeArtClock.runs(visible: true, active: true, hidden: false, reduceMotion: false))
        #expect(!HomeArtClock.runs(visible: false, active: true, hidden: false, reduceMotion: false), "a covered window")
        #expect(!HomeArtClock.runs(visible: true, active: false, hidden: false, reduceMotion: false), "another app in front")
        #expect(!HomeArtClock.runs(visible: true, active: true, hidden: true, reduceMotion: false))
        #expect(!HomeArtClock.runs(visible: true, active: true, hidden: false, reduceMotion: true))
        let clock = HomeArtClock()
        #expect(clock.startIfNeeded(now: 10) == 10 && clock.startIfNeeded(now: 20) == 10, "one start for the six")
    }

    private func hosted(_ kind: HomeArtKind, width: CGFloat = 320) -> (HomeArtLayerView, NSWindow) {
        let view = HomeArtLayerView(kind: kind, clock: HomeArtClock())
        view.frame = NSRect(x: 0, y: 0, width: width, height: width * kind.viewBox.height / kind.viewBox.width)
        let window = NSWindow(contentRect: view.frame, styleMask: [.titled], backing: .buffered, defer: false)
        window.contentView = view
        view.layoutSubtreeIfNeeded()
        return (view, window)
    }

    @Test("In the background nothing moves: the drawing waits, still, with no motion on it")
    func stillInTheBackground() {
        // The test runner is never the app in front.
        #expect(!NSApplication.shared.isActive)
        let (view, window) = hosted(.dsa)
        _ = window
        view.updateRunning()
        #expect(!view.isAnimating && !view.hasMotion)
    }

    @Test("With Reduce Motion the drawing is one still frame")
    func reduceMotionIsStill() {
        for kind in HomeArtKind.allCases {
            let (view, window) = hosted(kind)
            _ = window
            view.seek(to: 1)
            #expect(view.hasMotion)
            view.reduceMotion = true
            #expect(!view.hasMotion && !view.isAnimating, "\(kind)")
            let stills = scene(kind).all.map { HomeArtFrame.still($0.style).opacity }
            #expect(view.shownOpacities().map { ($0 * 1000).rounded() } == stills.map { ($0 * 1000).rounded() }, "\(kind)")
        }
    }

    @Test("Core Animation shows what the design's keyframes say at every moment sampled")
    func layersAgreeWithTheEvaluator() async throws {
        for kind in HomeArtKind.allCases {
            for time in [0.46, 1.0, 2.4, 3.61, 5.6, 7.9] {
                let (view, window) = hosted(kind)
                _ = window
                view.seek(to: time)
                CATransaction.flush()
                let expected = scene(kind).all.map { HomeArtFrame.at(time, node: $0).opacity }
                // Core Animation applies the seek on a later turn of the run loop, which a busy Mac takes longer to reach: waited for
                // until the layers show it.
                try await eventually("\(kind) at \(time): the layers show the seek") {
                    let shown = view.shownOpacities()
                    return shown.count == expected.count && (zip(shown, expected).map { abs($0 - $1) }.max() ?? 0) < 0.02
                }
                let shown = view.shownOpacities()
                #expect(shown.count == expected.count)
                let worst = zip(shown, expected).map { abs($0 - $1) }.max() ?? 0
                #expect(worst < 0.02, "\(kind) at \(time): \(worst)")
            }
        }
    }

    @Test("No drawing asks for more than 60 frames a second, so a 120 Hz display doesn't redraw Home twice as often")
    func frameRateIsCapped() {
        for kind in HomeArtKind.allCases {
            let animations = scene(kind).all.flatMap { HomeArtMotionBuilder.animations(for: $0, scale: 1) }
            #expect(!animations.isEmpty, "\(kind)")
            #expect(animations.allSatisfy { $0.preferredFrameRateRange.maximum == 60 && $0.preferredFrameRateRange.preferred == 60 }, "\(kind)")
        }
    }

    @Test("Six drawings are made in a moment")
    func cheapToMake() {
        let start = Date()
        for kind in HomeArtKind.allCases { _ = hosted(kind) }
        withinBudget(Date().timeIntervalSince(start) < 0.25, "\(Date().timeIntervalSince(start))")
    }
}

/// What the six drawings cost while they run on a Home in front (issue 402). The test runner is never the app in front, so the
/// drawings are made to run as they do on a Home you can see. Two costs: the app's own while they run, and drawing their frames, which Core
/// Animation does outside the app. The second is measured with Core Animation's own renderer on this thread, every frame redrawn whole at 60 a
/// second, which is more than the system draws. CPU time is this thread's, so tests running beside these don't count.
@MainActor
@Suite("What Home's drawings cost while they run", .serialized)
struct HomeArtCostTests {
    /// The six at their largest, as Home's tiles draw them.
    private func sixAtTheirLargest() -> (views: [HomeArtLayerView], parent: NSView) {
        let clock = HomeArtClock()
        let parent = NSView(frame: .zero)
        parent.wantsLayer = true
        var y: CGFloat = 0, widest: CGFloat = 0
        let views = HomeArtKind.allCases.map { kind in
            // Home's tiles draw them at most this wide: the tall first tile's, and the others'.
            let width: CGFloat = kind == .dsa ? 560 : 340
            let view = HomeArtLayerView(kind: kind, clock: clock)
            view.frame = NSRect(x: 0, y: y, width: width, height: (width * kind.viewBox.height / kind.viewBox.width).rounded(.up))
            y += view.frame.height
            widest = max(widest, width)
            parent.addSubview(view)
            return view
        }
        parent.frame = NSRect(x: 0, y: 0, width: widest, height: y)
        parent.layoutSubtreeIfNeeded()
        return (views, parent)
    }

    /// CPU time this thread has used, in seconds.
    private func threadCPU() -> Double { Double(clock_gettime_nsec_np(CLOCK_THREAD_CPUTIME_ID)) / 1_000_000_000 }

    /// Every layer of a drawing and the motion on each, by identity.
    private func made(_ view: HomeArtLayerView) -> [ObjectIdentifier] {
        func walk(_ layer: CALayer) -> [ObjectIdentifier] {
            [ObjectIdentifier(layer)] + (layer.animationKeys() ?? []).compactMap { layer.animation(forKey: $0).map(ObjectIdentifier.init) }
                + (layer.sublayers ?? []).flatMap(walk)
        }
        return walk(view.drawingLayer)
    }

    @Test("While the six run, the app makes and adds nothing: the motion is Core Animation's")
    func theAppIsIdleWhileTheyRun() throws {
        let (views, parent) = sixAtTheirLargest()
        let window = NSWindow(contentRect: parent.frame, styleMask: [.titled], backing: .buffered, defer: false)
        window.contentView = parent
        for view in views { view.runAsIfSeen() }
        #expect(views.allSatisfy { $0.isAnimating && $0.hasMotion })
        CATransaction.flush()
        RunLoop.main.run(until: Date().addingTimeInterval(0.2))
        let before = views.map(made)
        let start = threadCPU(), began = Date()
        RunLoop.main.run(until: Date().addingTimeInterval(2))  // waits: two seconds of real drawing are what is measured (OPENGRIND_MEASURE_ART)
        let share = (threadCPU() - start) / Date().timeIntervalSince(began)
        #expect(views.allSatisfy { $0.isAnimating }, "still running")
        #expect(views.map(made) == before, "no layer and no motion made again")
        // Other tests' work on the main thread lands in this window too, so the number is only checked when these tests run alone.
        print("Home's drawings: the main thread used \(String(format: "%.2f", share * 100))% of a core while the six ran")
        if ProcessInfo.processInfo.environment["OPENGRIND_MEASURE_ART"] == "1" { #expect(share < 0.03, "\(share * 100)% of a core") }
        _ = window
    }

    @Test("Drawing the six's frames at 60 a second, whole, costs a small share of a core")
    func drawingTheirFramesIsCheap() throws {
        let (views, parent) = sixAtTheirLargest()
        for view in views { view.runAsIfSeen() }
        CATransaction.flush()
        // The six one under another at the display's 2x, under a layer that scales them as a window on a Retina display does.
        let layer = CALayer()
        layer.frame = CGRect(x: 0, y: 0, width: parent.bounds.width * 2, height: parent.bounds.height * 2)
        layer.sublayerTransform = CATransform3DMakeScale(2, 2, 1)
        for view in views {
            let drawing = view.drawingLayer
            drawing.removeFromSuperlayer()
            drawing.frame = view.frame
            layer.addSublayer(drawing)
        }
        let device = try #require(MTLCreateSystemDefaultDevice())
        let queue = try #require(device.makeCommandQueue())
        let width = Int(layer.frame.width), height = Int(layer.frame.height)
        let descriptor = MTLTextureDescriptor.texture2DDescriptor(pixelFormat: .bgra8Unorm, width: width, height: height, mipmapped: false)
        descriptor.usage = [.renderTarget, .shaderRead]
        descriptor.storageMode = .shared
        let texture = try #require(device.makeTexture(descriptor: descriptor))
        let renderer = CARenderer(mtlTexture: texture, options: [kCARendererMetalCommandQueue as String: queue])
        renderer.layer = layer
        renderer.bounds = layer.frame
        CATransaction.flush()
        let first = CACurrentMediaTime()
        // Every frame drawn whole, at the times a 60 Hz display asks for them.
        func draw(_ frame: Int) {
            renderer.beginFrame(atTime: first + Double(frame) / 60, timeStamp: nil)
            renderer.addUpdate(renderer.bounds)
            renderer.render()
            renderer.endFrame()
        }
        /// Waits for the GPU to finish what was asked of it.
        func finish() {
            let done = queue.makeCommandBuffer()
            done?.commit()
            done?.waitUntilCompleted()
        }
        /// What the frame drawn last shows: its pixels with any ink, and a sum that changes when they do.
        func shown() -> (inked: Int, sum: Int) {
            finish()
            var bytes = [UInt8](repeating: 0, count: width * height * 4)
            texture.getBytes(&bytes, bytesPerRow: width * 4, from: MTLRegionMake2D(0, 0, width, height), mipmapLevel: 0)
            var inked = 0, sum = 0
            for index in stride(from: 0, to: bytes.count, by: 4) where bytes[index + 3] > 0 {
                inked += 1
                sum &+= Int(bytes[index]) &* (index % 9973) &+ Int(bytes[index + 3])
            }
            return (inked, sum)
        }
        draw(0)
        let atStart = shown()
        draw(90)
        let later = shown()
        #expect(atStart.inked > 1_000 && later.inked > 1_000, "the six are drawn")
        #expect(atStart.sum != later.sum, "and move from frame to frame")

        let frames = 480
        let start = threadCPU(), began = Date()
        for frame in 100..<(100 + frames) { draw(frame) }
        finish()
        let perFrame = (threadCPU() - start) / Double(frames)
        let wall = Date().timeIntervalSince(began) / Double(frames)
        let share = perFrame * 60
        print("Home's drawings: \(String(format: "%.3f", perFrame * 1000)) ms of CPU a frame (\(String(format: "%.3f", wall * 1000)) ms taken), \(String(format: "%.2f", share * 100))% of a core at 60 a second")
        // Measured 10 Nov 2026 on an M5 Pro: about 0.15 ms a frame, under 1% of a core.
        withinBudget(share < 0.06, "\(share * 100)% of a core")
    }
}

/// How Home fills a window.
@Suite("Home's layout")
struct HomeLayoutTests {
    @Test func theTilesTakeWhatThePageLeavesBetweenAFloorAndACeiling() {
        #expect(HomeLayout.tilesHeight(page: 900, above: 100, below: 200) == (900 - Metrics.pageTop - Metrics.pageMargin - 100 - 200 - 14).rounded(.down))
        #expect(HomeLayout.tilesHeight(page: 500, above: 100, below: 200) == HomeLayout.tilesFloor, "a short window scrolls")
        #expect(HomeLayout.tilesHeight(page: 3000, above: 100, below: 200) == HomeLayout.tilesCeiling, "a tall one doesn't blow the drawings up")
        #expect(HomeArtKind(rawValue: "debug-review") == .debugReview, "Codebase has its drawing, so its short list gets a tile")
    }
}

/// Home on the real catalog, at the window's sizes.
@MainActor
@Suite("Home on screen", .serialized, .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
struct HomeScreenTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    private func scrolls(_ hosted: Hosted) throws -> CGFloat {
        let scroll = try #require(hosted.mainScroll)
        return (scroll.documentView?.frame.height ?? 0) - scroll.contentView.bounds.height
    }

    @Test("At the smallest window Home doesn't scroll")
    func fitsTheSmallestWindow() async throws {
        let (app, temp) = try await app()
        _ = temp
        let page = Hosted(HomeScreen(app: app).background(Palette.panel), width: 864, height: 716)
        try await page.settleAfterAsyncWork()  // quiet: the page doesn't scroll by itself
        #expect(try scrolls(page) <= 0.5)
    }
}
