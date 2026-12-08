import AppKit
import QuartzCore

// explore-proof <catalog.db> <user.db> [swiftui|appkit]
// Opens Explore on a real catalog in a real window and prints one RESULT line. run.sh turns those into a table.

enum Step { case filter(Filter), sort(SortKey, Bool) }

protocol Host: AnyObject {
    var name: String { get }
    var window: NSWindow { get }
    var model: ExploreModel { get }
    var scrollView: NSScrollView? { get }
    func open()
    func apply(_ step: Step)
    func ready(after generation: Int) -> Bool
}

func makeWindow(_ content: NSView) -> NSWindow {
    let w = NSWindow(contentRect: NSRect(x: 80, y: 80, width: 1100, height: 700),
                     styleMask: [.titled, .resizable], backing: .buffered, defer: false)
    w.contentView = content
    return w
}

func now() -> Double { CACurrentMediaTime() }
func ms(_ since: Double) -> Double { (now() - since) * 1000 }

@discardableResult
func spin(_ timeout: Double = 3, until cond: () -> Bool) -> Bool {
    let end = now() + timeout
    while !cond() {
        if now() > end { return false }
        RunLoop.main.run(mode: .default, before: Date(timeIntervalSinceNow: 0.0005))
    }
    return true
}
func settle(_ s: Double) { let end = now() + s; while now() < end { RunLoop.main.run(mode: .default, before: Date(timeIntervalSinceNow: 0.005)) } }

func footprintMB() -> Double {
    var info = task_vm_info_data_t()
    var count = mach_msg_type_number_t(MemoryLayout<task_vm_info_data_t>.size / MemoryLayout<integer_t>.size)
    _ = withUnsafeMutablePointer(to: &info) {
        $0.withMemoryRebound(to: integer_t.self, capacity: Int(count)) { task_info(mach_task_self_, task_flavor_t(TASK_VM_INFO), $0, &count) }
    }
    return Double(info.phys_footprint) / 1_048_576
}

/// Time from making a change until the first row of the new result is drawn.
func timed(_ host: Host, _ change: () -> Void) -> Double? {
    let gen = host.model.generation
    let t0 = now()
    change()
    guard spin(until: { host.ready(after: gen) }) else { return nil }
    let tReady = ms(t0)
    host.window.contentView?.layoutSubtreeIfNeeded()
    host.window.displayIfNeeded()
    if ProcessInfo.processInfo.environment["EXPLORE_DEBUG"] != nil { FileHandle.standardError.write(Data("ready \(tReady) total \(ms(t0))\n".utf8)) }
    return ms(t0)
}

/// Drives the scroll position from the display link and records the gap between frames.
final class ScrollDriver: NSObject {
    let sv: NSScrollView, from: CGFloat, to: CGFloat, duration: Double
    var t0 = 0.0, last = 0.0, done = false
    var gaps: [Double] = []
    var interval = 0.0
    init(_ sv: NSScrollView, from: CGFloat, to: CGFloat, duration: Double) { self.sv = sv; self.from = from; self.to = to; self.duration = duration }
    @objc func tick(_ link: CADisplayLink) {
        interval = link.targetTimestamp - link.timestamp
        if t0 == 0 { t0 = link.timestamp } else { gaps.append((link.timestamp - last) * 1000) }
        last = link.timestamp
        let f = min(1, (link.timestamp - t0) / duration)
        let y = from + (to - from) * CGFloat(f)
        sv.contentView.scroll(to: NSPoint(x: 0, y: y)); sv.reflectScrolledClipView(sv.contentView)
        if f >= 1 { done = true; link.invalidate() }
    }
}
func scroll(_ host: Host, from: CGFloat, to: CGFloat, duration: Double) -> ScrollDriver {
    let d = ScrollDriver(host.scrollView!, from: from, to: to, duration: duration)
    let link = host.window.contentView!.displayLink(target: d, selector: #selector(ScrollDriver.tick(_:)))
    link.add(to: .main, forMode: .common)
    spin(duration + 5) { d.done }
    return d
}
func pct(_ a: [Double], _ p: Double) -> Double { a.isEmpty ? 0 : a.sorted()[min(a.count - 1, Int(Double(a.count) * p))] }

// ---- run
let args = CommandLine.arguments
guard args.count >= 3 else { print("usage: explore-proof <catalog.db> <user.db> [swiftui|appkit]"); exit(2) }
let ui = args.count > 3 ? args[3] : "swiftui"

NSApplication.shared.setActivationPolicy(.regular)
NSApp.finishLaunching()

let t0 = now()
guard let catalog = Catalog(catalog: args[1], user: args[2]) else { print("cannot open \(args[1])"); exit(1) }
let model = ExploreModel(catalog: catalog)
let host: Host = ui == "appkit" ? AppKitHost(model: model) : SwiftUIHost(model: model)
host.window.makeKeyAndOrderFront(nil)
NSApp.activate(ignoringOtherApps: true)
settle(0.5)   // the empty screen is up; "open" starts now

// 1. Open Explore: open the database, join progress, query, draw the first rows.
let tOpen = now()
let gen0 = model.generation
host.open()
spin { host.ready(after: gen0) }
host.window.contentView?.layoutSubtreeIfNeeded(); host.window.displayIfNeeded()
let openMS = ms(tOpen)
let rowCount = model.rows.count
settle(0.5)

// 2. Filter and sort changes. Each one changes the first row, so each has to redraw.
let steps: [Step] = [.sort(.difficulty, false), .sort(.lastAsked, false), .sort(.times, false), .sort(.title, true),
                     .filter(.medium), .sort(.times, false), .filter(.unsolved), .sort(.title, false),
                     .filter(.systemDesign), .filter(.all), .sort(.lastAsked, true), .sort(.title, true)]
var changes: [Double] = []
var timeouts = 0
for s in steps {
    if let t = timed(host, { host.apply(s) }) { changes.append(t) } else { timeouts += 1; FileHandle.standardError.write(Data("no redraw for \(s)\n".utf8)) }
    settle(0.2)
}
timed(host) { host.apply(.filter(.all)) }; timed(host) { host.apply(.sort(.title, true)) }
settle(0.5)

// 3. Scroll top to bottom, 4 s, and keep the frame gaps.
let sv = host.scrollView!
let maxY = max(0, sv.documentView!.frame.height - sv.contentView.bounds.height)
let pass = scroll(host, from: 0, to: maxY, duration: 4)
let interval = pass.interval * 1000
let stutter = pass.gaps.filter { $0 > 25 }.count   // later than 1.5 frames at 60 Hz
settle(0.3)

// 4. Memory: six round trips; after the second it should stop growing.
var mem: [Double] = [footprintMB()]
for _ in 1...6 {
    _ = scroll(host, from: maxY, to: 0, duration: 1.5); _ = scroll(host, from: 0, to: maxY, duration: 1.5)
    settle(0.3); mem.append(footprintMB())
}
let growth = mem.last! - mem[2]

let med = changes.isEmpty ? -1 : pct(changes, 0.5), worst = changes.max() ?? -1
func f(_ v: Double) -> String { String(format: "%.1f", v) }
let qs = model.queryMS.sorted()
print("RESULT|\(f(qs[qs.count / 2]))|\(host.name)|\(rowCount)|\(f(openMS))|\(f(med))|\(f(worst))|\(timeouts)|\(pass.gaps.count)|\(f(interval))|\(f(pct(pass.gaps, 0.5)))|\(f(pct(pass.gaps, 0.99)))|\(f(pass.gaps.max() ?? 0))|\(stutter)|\(mem.map { String(Int($0)) }.joined(separator: ","))|\(f(growth))|\(f(ms(t0) / 1000))")
exit(0)
