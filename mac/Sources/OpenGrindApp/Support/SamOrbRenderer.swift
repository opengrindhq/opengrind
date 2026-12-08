import AppKit
import Metal
import OpenGrindAudio
import QuartzCore
import Synchronization

/// Draws the orb with Metal: into a `CAMetalLayer` for the live orb, or into a texture read back
/// as a `CGImage` for still marks, the snapshot tour and the dev clips. One per process.
final class SamOrbRenderer: @unchecked Sendable {
    /// Nil when there is no Metal device or the shader didn't compile; the orb then draws a
    /// plain gradient disc.
    static let shared: SamOrbRenderer? = {
        do {
            return try SamOrbRenderer()
        } catch {
            Log.error("The orb's shader couldn't be set up: \(error.localizedDescription)")
            return nil
        }
    }()

    let device: MTLDevice
    let queue: MTLCommandQueue
    private let pipeline: MTLRenderPipelineState
    /// How long compiling the shader took, seconds.
    let compileSeconds: Double
    static let pixelFormat = MTLPixelFormat.bgra8Unorm

    init() throws {
        guard let device = MTLCreateSystemDefaultDevice(), let queue = device.makeCommandQueue() else {
            throw RendererError.noDevice
        }
        self.device = device
        self.queue = queue
        let start = CFAbsoluteTimeGetCurrent()
        let options = MTLCompileOptions()
        options.mathMode = .fast
        let library = try device.makeLibrary(source: SamOrbShader.source, options: options)
        let descriptor = MTLRenderPipelineDescriptor()
        descriptor.vertexFunction = library.makeFunction(name: "orbVertex")
        descriptor.fragmentFunction = library.makeFunction(name: "orbFragment")
        let attachment = descriptor.colorAttachments[0]!
        attachment.pixelFormat = Self.pixelFormat
        // Premultiplied alpha over whatever is already there (a clear canvas, or a clip's panel).
        attachment.isBlendingEnabled = true
        attachment.sourceRGBBlendFactor = .one
        attachment.destinationRGBBlendFactor = .oneMinusSourceAlpha
        attachment.sourceAlphaBlendFactor = .one
        attachment.destinationAlphaBlendFactor = .oneMinusSourceAlpha
        pipeline = try device.makeRenderPipelineState(descriptor: descriptor)
        compileSeconds = CFAbsoluteTimeGetCurrent() - start
    }

    enum RendererError: Error, LocalizedError {
        case noDevice
        var errorDescription: String? { "No Metal device" }
    }

    func encode(_ uniforms: OrbUniforms, to texture: MTLTexture, clear: MTLClearColor = MTLClearColor(), in commandBuffer: MTLCommandBuffer) {
        let pass = MTLRenderPassDescriptor()
        pass.colorAttachments[0].texture = texture
        pass.colorAttachments[0].loadAction = .clear
        pass.colorAttachments[0].clearColor = clear
        pass.colorAttachments[0].storeAction = .store
        guard let encoder = commandBuffer.makeRenderCommandEncoder(descriptor: pass) else { return }
        var u = uniforms
        u.resolution = SIMD2(Float(texture.width), Float(texture.height))
        encoder.setRenderPipelineState(pipeline)
        encoder.setFragmentBytes(&u, length: MemoryLayout<OrbUniforms>.stride, index: 0)
        encoder.drawPrimitives(type: .triangle, vertexStart: 0, vertexCount: 3)
        encoder.endEncoding()
    }

    func makeTexture(width: Int, height: Int) -> MTLTexture? {
        let descriptor = MTLTextureDescriptor.texture2DDescriptor(pixelFormat: Self.pixelFormat, width: width, height: height, mipmapped: false)
        descriptor.usage = [.renderTarget, .shaderRead]
        descriptor.storageMode = .shared
        return device.makeTexture(descriptor: descriptor)
    }

    /// One frame as a premultiplied BGRA picture in sRGB. `background` (sRGB, opaque) fills
    /// the canvas first; nil leaves it clear.
    func image(_ uniforms: OrbUniforms, width: Int, height: Int, background: SIMD3<Double>? = nil) -> CGImage? {
        guard width > 0, height > 0, let texture = makeTexture(width: width, height: height),
            let commandBuffer = queue.makeCommandBuffer()
        else { return nil }
        let clear = background.map { MTLClearColor(red: $0.x, green: $0.y, blue: $0.z, alpha: 1) } ?? MTLClearColor()
        encode(uniforms, to: texture, clear: clear, in: commandBuffer)
        commandBuffer.commit()
        commandBuffer.waitUntilCompleted()
        return Self.cgImage(from: texture)
    }

    static func cgImage(from texture: MTLTexture) -> CGImage? {
        let width = texture.width, height = texture.height
        let bytesPerRow = width * 4
        var data = Data(count: bytesPerRow * height)
        data.withUnsafeMutableBytes { raw in
            texture.getBytes(raw.baseAddress!, bytesPerRow: bytesPerRow, from: MTLRegionMake2D(0, 0, width, height), mipmapLevel: 0)
        }
        guard let provider = CGDataProvider(data: data as CFData) else { return nil }
        let info = CGBitmapInfo(rawValue: CGBitmapInfo.byteOrder32Little.rawValue | CGImageAlphaInfo.premultipliedFirst.rawValue)
        return CGImage(
            width: width, height: height, bitsPerComponent: 8, bitsPerPixel: 32, bytesPerRow: bytesPerRow,
            space: CGColorSpace(name: CGColorSpace.sRGB)!, bitmapInfo: info, provider: provider, decode: nil,
            shouldInterpolate: true, intent: .defaultIntent)
    }
}

/// The thread every live orb draws on. Each orb's `CAMetalDisplayLink` runs on this thread's
/// run loop, so drawing never waits on the main thread (SwiftUI layout, the editor's web view)
/// and never adds to it.
enum SamOrbRenderThread {
    nonisolated(unsafe) private static var loop: CFRunLoop?
    private static let ready = DispatchSemaphore(value: 0)
    private static let started: Void = {
        let thread = Thread {
            loop = CFRunLoopGetCurrent()
            // A port keeps the run loop alive with nothing else scheduled on it.
            RunLoop.current.add(NSMachPort(), forMode: .default)
            ready.signal()
            while true { RunLoop.current.run(mode: .default, before: .distantFuture) }
        }
        thread.name = "OpenGrind.Orb"
        thread.qualityOfService = .userInteractive
        thread.start()
        ready.wait()
    }()

    static var runLoop: CFRunLoop {
        _ = started
        return loop!
    }

    /// Runs `block` on the orb thread.
    static func perform(_ block: @escaping @Sendable () -> Void) {
        let loop = runLoop
        CFRunLoopPerformBlock(loop, CFRunLoopMode.defaultMode.rawValue, block)
        CFRunLoopWakeUp(loop)
    }
}

/// One live orb's drawing: its display link, motion and inputs. Everything here but `update`,
/// `setVisible` and `stillImage` runs on `SamOrbRenderThread`.
final class SamOrbRenderLoop: NSObject, CAMetalDisplayLinkDelegate, @unchecked Sendable {
    private struct Shared {
        var inputs = OrbInputs()
        var voice: VoiceLevelMeter?
        var visible = false
        var paused = true
        var last: OrbUniforms?
        var lastDrawn: CFTimeInterval = 0
    }

    let renderer: SamOrbRenderer
    let layer: CAMetalLayer
    private let shared = Mutex(Shared())
    // Render thread only.
    private var stats = FrameStats()
    private var link: CAMetalDisplayLink?
    private var motion: OrbMotion?
    private var lastTimestamp: CFTimeInterval?
    private var fullRate: Bool?

    init(renderer: SamOrbRenderer, layer: CAMetalLayer) {
        self.renderer = renderer
        self.layer = layer
        super.init()
        SamOrbRenderThread.perform { [self] in
            let link = CAMetalDisplayLink(metalLayer: self.layer)
            link.delegate = self
            link.preferredFrameLatency = 1
            link.isPaused = true
            link.add(to: .current, forMode: .default)
            self.link = link
            self.applyPause()
        }
    }

    /// Stops drawing for good (the view went away).
    func invalidate() {
        SamOrbRenderThread.perform { [self] in
            link?.invalidate()
            link = nil
        }
    }

    /// New inputs from SwiftUI. Wakes a loop paused because it had settled.
    func update(_ inputs: OrbInputs, voice: VoiceLevelMeter?) {
        let changed = shared.withLock { s -> Bool in
            let changed = s.inputs != inputs || s.voice !== voice
            s.inputs = inputs
            s.voice = voice
            if changed { s.paused = false }
            return changed
        }
        if changed { SamOrbRenderThread.perform { [self] in applyPause() } }
    }

    /// On screen in a visible window, or not.
    func setVisible(_ visible: Bool) {
        shared.withLock { s in
            s.visible = visible
            if visible { s.paused = false }
        }
        SamOrbRenderThread.perform { [self] in applyPause() }
    }

    /// The frame on screen now, or the settled look for the current inputs if nothing has been
    /// drawn lately (a hidden window): what the snapshot tour draws in the orb's place.
    func stillUniforms() -> OrbUniforms {
        shared.withLock { s in
            if let last = s.last, CACurrentMediaTime() - s.lastDrawn < 0.5 { return last }
            return OrbMotion.still(s.inputs)
        }
    }

    private func applyPause() {
        let (visible, paused) = shared.withLock { ($0.visible, $0.paused) }
        let shouldPause = !visible || paused
        if shouldPause { lastTimestamp = nil }
        link?.isPaused = shouldPause
    }

    func metalDisplayLink(_ link: CAMetalDisplayLink, needsUpdate update: CAMetalDisplayLink.Update) {
        let cpuStart = FrameStats.threadCPU()
        var (inputs, voice) = shared.withLock { ($0.inputs, $0.voice) }
        if let mood = FrameStats.forcedMood { inputs.mood = mood }
        let now = update.targetPresentationTimestamp
        let dt = lastTimestamp.map { now - $0 } ?? 1.0 / 60
        lastTimestamp = now
        if motion == nil { motion = OrbMotion(mood: inputs.mood, seed: Double.random(in: 0..<10)) }
        let uniforms = motion!.step(dt: dt, inputs: inputs, voice: voice?.reading)

        if let commandBuffer = renderer.queue.makeCommandBuffer() {
            renderer.encode(uniforms, to: update.drawable.texture, in: commandBuffer)
            commandBuffer.present(update.drawable)
            if FrameStats.enabled {
                let gpu = stats.gpu
                commandBuffer.addCompletedHandler { buffer in gpu.add(buffer.gpuEndTime - buffer.gpuStartTime) }
            }
            commandBuffer.commit()
        }
        if FrameStats.enabled { stats.frame(at: now, cpu: FrameStats.threadCPU() - cpuStart, side: update.drawable.texture.width) }

        let settle = inputs.reduceMotion && motion!.isSettled(inputs)
        shared.withLock { s in
            s.last = uniforms
            s.lastDrawn = CACurrentMediaTime()
            if settle { s.paused = true }
        }
        // The display's rate (120 Hz on ProMotion) while anything is moving quickly; 30 Hz
        // for slow breathing, where more frames change nothing visible.
        let full = motion!.wantsFullRate && !inputs.reduceMotion
        if full != fullRate {
            fullRate = full
            link.preferredFrameRateRange = full
                ? CAFrameRateRange(minimum: 60, maximum: 120, preferred: 120)
                : CAFrameRateRange(minimum: 15, maximum: 30, preferred: 30)
        }
        if settle { applyPause() }
    }
}

/// The live orb's AppKit view: a layer-hosting view with a `CAMetalLayer`.
final class SamOrbLayerView: NSView {
    let loop: SamOrbRenderLoop
    private let metalLayer = CAMetalLayer()
    private var occlusionObserver: NSObjectProtocol?

    init(renderer: SamOrbRenderer) {
        metalLayer.device = renderer.device
        metalLayer.pixelFormat = SamOrbRenderer.pixelFormat
        metalLayer.isOpaque = false
        metalLayer.framebufferOnly = true
        metalLayer.colorspace = CGColorSpace(name: CGColorSpace.sRGB)
        metalLayer.needsDisplayOnBoundsChange = false
        loop = SamOrbRenderLoop(renderer: renderer, layer: metalLayer)
        super.init(frame: .zero)
        layer = metalLayer
        wantsLayer = true
    }

    @available(*, unavailable)
    required init?(coder: NSCoder) { fatalError() }

    deinit {
        if let occlusionObserver { NotificationCenter.default.removeObserver(occlusionObserver) }
        loop.invalidate()
    }

    override var isOpaque: Bool { false }
    override func hitTest(_ point: NSPoint) -> NSView? { nil }

    override func setFrameSize(_ newSize: NSSize) {
        super.setFrameSize(newSize)
        updateDrawableSize()
    }

    override func viewDidChangeBackingProperties() {
        super.viewDidChangeBackingProperties()
        updateDrawableSize()
    }

    private func updateDrawableSize() {
        let scale = window?.backingScaleFactor ?? NSScreen.main?.backingScaleFactor ?? 2
        metalLayer.contentsScale = scale
        let size = CGSize(width: max(1, (bounds.width * scale).rounded()), height: max(1, (bounds.height * scale).rounded()))
        if metalLayer.drawableSize != size { metalLayer.drawableSize = size }
    }

    override func viewDidMoveToWindow() {
        super.viewDidMoveToWindow()
        if let occlusionObserver { NotificationCenter.default.removeObserver(occlusionObserver) }
        occlusionObserver = nil
        updateDrawableSize()
        if let window {
            occlusionObserver = NotificationCenter.default.addObserver(
                forName: NSWindow.didChangeOcclusionStateNotification, object: window, queue: .main
            ) { [weak self] _ in
                MainActor.assumeIsolated { self?.updateVisibility() }
            }
        }
        updateVisibility()
    }

    override func viewDidHide() {
        super.viewDidHide()
        updateVisibility()
    }

    override func viewDidUnhide() {
        super.viewDidUnhide()
        updateVisibility()
    }

    private func updateVisibility() {
        // Measuring draws even in a covered window, so a run in the background can be timed.
        let visible = window.map { $0.occlusionState.contains(.visible) || FrameStats.enabled } ?? false
        loop.setVisible(visible && !isHiddenOrHasHiddenAncestor)
    }

    /// The orb as a picture at this view's size, for `WindowSnapshot`: `cacheDisplay` can't
    /// see a Metal layer's content.
    func snapshotImage() -> NSImage? {
        let scale = window?.backingScaleFactor ?? 2
        let width = Int((bounds.width * scale).rounded()), height = Int((bounds.height * scale).rounded())
        guard let cg = loop.renderer.image(loop.stillUniforms(), width: width, height: height) else { return nil }
        return NSImage(cgImage: cg, size: bounds.size)
    }
}

/// Dev measurement, off unless asked for: `OPENGRIND_ORB_STATS=1` logs each live orb's frame
/// rate, GPU time and render-thread CPU every 5 s; `OPENGRIND_ORB_MOOD=speaking` (or another mood)
/// holds every live orb in that state, so each state's cost can be measured in the real app.
struct FrameStats {
    static let enabled = ProcessInfo.processInfo.environment["OPENGRIND_ORB_STATS"] != nil
    static let forcedMood: SamOrb.Mood? = ProcessInfo.processInfo.environment["OPENGRIND_ORB_MOOD"].flatMap { name in
        OrbMotion.moods.first { "\($0)" == name }
    }

    final class GPUTimes: @unchecked Sendable {
        private let times = Mutex<[Double]>([])
        func add(_ seconds: Double) { times.withLock { $0.append(seconds) } }
        func drain() -> [Double] { times.withLock { t in defer { t = [] }; return t } }
    }

    let gpu = GPUTimes()
    private var windowStart: CFTimeInterval?
    private var frames = 0
    private var cpu: Double = 0

    mutating func frame(at time: CFTimeInterval, cpu frameCPU: Double, side: Int) {
        if windowStart == nil { windowStart = time }
        frames += 1
        cpu += frameCPU
        guard let start = windowStart, time - start >= 5 else { return }
        let seconds = time - start
        let gpuTimes = gpu.drain()
        let gpuMean = gpuTimes.isEmpty ? 0 : gpuTimes.reduce(0, +) / Double(gpuTimes.count)
        Log.notice(String(
            format: "orb stats: %d px, %.1f fps, GPU %.3f ms/frame (%.2f%% of the time), render thread CPU %.3f ms/frame (%.2f%% of a core)",
            side, Double(frames) / seconds, gpuMean * 1000, gpuMean * Double(frames) / seconds * 100,
            cpu / Double(frames) * 1000, cpu / seconds * 100))
        windowStart = time
        frames = 0
        cpu = 0
    }

    /// CPU time this thread has used, seconds.
    static func threadCPU() -> Double {
        var spec = timespec()
        clock_gettime(CLOCK_THREAD_CPUTIME_ID, &spec)
        return Double(spec.tv_sec) + Double(spec.tv_nsec) / 1e9
    }
}
