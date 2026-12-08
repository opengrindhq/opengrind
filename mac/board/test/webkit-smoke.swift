// End-to-end check of the built whiteboard in real WebKit, loaded the way the app loads it:
// a WKWebView, loadFileURL(allowingReadAccessTo:), and a script message handler named
// "opengrind". Drives every window.opengrind function, draws with synthetic pointer events, and
// asserts the messages that come back, the picture and that nothing reached the network.
//
//   test/webkit-smoke.sh [snapshot-dir]
//
// With OPENGRIND_BOARD_SHOTS set to a directory, it also writes the board engine's ink of every
// laid fixture at each reveal step, for looking at.
//
// With OPENGRIND_SMOKE=engine it runs only the board engine's checks: the
// board.call protocol, and the engine's host and ink on every laid fixture of test/engine/fixtures/laid.
//
// Drawing goes through PointerEvents dispatched on Excalidraw's canvas, the events its own
// tests use. They exercise its handlers, not AppKit's mouse handling or key routing in front
// of the web view, which only the app can test.

import AppKit
import WebKit

let arguments = CommandLine.arguments
guard arguments.count >= 3 else {
    FileHandle.standardError.write("usage: webkit-smoke <board-resource-dir> <scene.excalidraw> [snapshot-dir]\n".data(using: .utf8)!)
    exit(2)
}
let boardDir = URL(fileURLWithPath: arguments[1], isDirectory: true)
let sampleScene = try! String(contentsOf: URL(fileURLWithPath: arguments[2]), encoding: .utf8)
let snapshotDir = arguments.count >= 4 ? URL(fileURLWithPath: arguments[3], isDirectory: true) : nil
let shotsDir = ProcessInfo.processInfo.environment["OPENGRIND_BOARD_SHOTS"].flatMap { $0.isEmpty ? nil : URL(fileURLWithPath: $0, isDirectory: true) }

final class MessageLog: NSObject, WKScriptMessageHandler {
    var messages: [[String: Any]] = []

    func userContentController(_ controller: WKUserContentController, didReceive message: WKScriptMessage) {
        messages.append(message.body as? [String: Any] ?? ["type": "<non-object>", "body": message.body])
    }

    func ofType(_ type: String) -> [[String: Any]] {
        messages.filter { $0["type"] as? String == type }
    }

    func count(_ type: String) -> Int { ofType(type).count }
}

struct Failure: Error, CustomStringConvertible {
    let description: String
}

var failures: [String] = []
var passed = 0

func check(_ condition: Bool, _ what: String) {
    if condition {
        passed += 1
        print("  ok  \(what)")
    } else {
        failures.append(what)
        print("  FAIL \(what)")
    }
}

/// Runs the main run loop until `done` returns true or the timeout passes.
@discardableResult
func spin(timeout: TimeInterval = 5, until done: () -> Bool) -> Bool {
    let deadline = Date().addingTimeInterval(timeout)
    while !done() && Date() < deadline {
        RunLoop.main.run(mode: .default, before: Date().addingTimeInterval(0.01))
    }
    return done()
}

func pause(_ seconds: TimeInterval) {
    let deadline = Date().addingTimeInterval(seconds)
    spin(timeout: seconds + 1) { Date() >= deadline }
}

let log = MessageLog()
let configuration = WKWebViewConfiguration()
configuration.userContentController.add(log, name: "opengrind")
// Records every Content-Security-Policy violation: the page's CSP allows nothing remote, so
// any attempt to reach the network (a font from a CDN, say) shows up here.
configuration.userContentController.addUserScript(WKUserScript(source: """
    window.__violations = [];
    document.addEventListener('securitypolicyviolation', (e) => window.__violations.push(e.violatedDirective + ' ' + e.blockedURI));
    """, injectionTime: .atDocumentStart, forMainFrameOnly: true))
let webView = WKWebView(frame: NSRect(x: 0, y: 0, width: 900, height: 640), configuration: configuration)

// WebKit stops rendering frames for a page it considers hidden, and Excalidraw draws in
// animation frames. As in the editor's test: a borderless window far off-screen, ordered in,
// with occlusion detection off through WebKit's private setter.
let window = NSWindow(contentRect: webView.frame, styleMask: [.borderless], backing: .buffered, defer: false)
window.contentView = webView
window.setFrameOrigin(NSPoint(x: -20_000, y: -20_000))
if webView.responds(to: NSSelectorFromString("_setWindowOcclusionDetectionEnabled:")) {
    webView.setValue(false, forKey: "windowOcclusionDetectionEnabled")
}
window.orderFrontRegardless()

/// Calls `body` as an async JavaScript function with `args` bound as parameters, the way the
/// app calls the board. Throws the JavaScript exception, if any.
@discardableResult
func js(_ body: String, _ args: [String: Any] = [:], timeout: TimeInterval = 5) throws -> Any? {
    var outcome: Result<Any, Error>?
    webView.callAsyncJavaScript(body, arguments: args, in: nil, in: .page) { outcome = $0 }
    guard spin(timeout: timeout, until: { outcome != nil }) else { throw Failure(description: "timed out: \(body)") }
    switch outcome! {
    case .success(let value): return value is NSNull ? nil : value
    case .failure(let error): throw error
    }
}

func jsString(_ body: String, _ args: [String: Any] = [:]) -> String? { (try? js(body, args)) as? String }
func jsInt(_ body: String, _ args: [String: Any] = [:]) -> Int? { ((try? js(body, args)) as? NSNumber)?.intValue }
func jsDouble(_ body: String, _ args: [String: Any] = [:]) -> Double? { ((try? js(body, args)) as? NSNumber)?.doubleValue }
func jsBool(_ body: String, _ args: [String: Any] = [:]) -> Bool? { ((try? js(body, args)) as? NSNumber)?.boolValue }

func throwsJS(_ body: String, _ args: [String: Any] = [:]) -> String? {
    do {
        try js(body, args)
        return nil
    } catch {
        return (error as NSError).userInfo["WKJavaScriptExceptionMessage"] as? String ?? "\(error)"
    }
}

func snapshot(_ name: String) {
    guard snapshotDir != nil else { return }
    var image: NSImage?
    var done = false
    webView.takeSnapshot(with: nil) { result, _ in image = result; done = true }
    spin { done }
    guard let image, let tiff = image.tiffRepresentation, let bitmap = NSBitmapImageRep(data: tiff),
          let png = bitmap.representation(using: .png, properties: [:]) else {
        print("  (snapshot \(name) unavailable)")
        return
    }
    save(png, as: name)
}

func save(_ png: Data, as name: String) {
    guard let dir = snapshotDir else { return }
    try? FileManager.default.createDirectory(at: dir, withIntermediateDirectories: true)
    let url = dir.appendingPathComponent("\(name).png")
    try? png.write(to: url)
    print("  snapshot \(url.path)")
}

/// Picks a tool from Excalidraw's tool bar, as a click on it does.
func tool(_ name: String) throws {
    try js("document.querySelector(`[data-testid=toolbar-${name}]`).click()", ["name": name])
}

/// A drag on the canvas from `from` to `to` in `steps` moves, with pauses as a hand makes.
func drag(from: CGPoint, to: CGPoint, steps: Int = 8) throws {
    try js("""
        const canvas = document.querySelector('canvas.excalidraw__canvas.interactive');
        const fire = (type, x, y, buttons) => {
            const event = new PointerEvent(type, {bubbles: true, cancelable: true, clientX: x, clientY: y, pointerId: 1,
                pointerType: 'mouse', isPrimary: true, button: 0, buttons});
            // On the canvas, bubbling to the window: Excalidraw's move handler ignores events
            // whose target isn't an element.
            canvas.dispatchEvent(event);
        };
        fire('pointerdown', x0, y0, 1);
        for (let i = 1; i <= steps; i++) {
            fire('pointermove', x0 + (x1 - x0) * i / steps, y0 + (y1 - y0) * i / steps + Math.sin(i) * 4, 1);
            await new Promise(r => setTimeout(r, 16));
        }
        fire('pointerup', x1, y1, 0);
        """, ["x0": from.x, "y0": from.y, "x1": to.x, "y1": to.y, "steps": steps])
}

/// A keydown on the focused canvas; whether something handled it (`preventDefault`).
func press(_ key: String, code: String, meta: Bool = false, shift: Bool = false, ctrl: Bool = false) -> Bool? {
    jsBool("""
        const event = new KeyboardEvent('keydown', {key, code, metaKey: meta, shiftKey: shift, ctrlKey: ctrl, bubbles: true, cancelable: true});
        (document.activeElement || document.body).dispatchEvent(event);
        return event.defaultPrevented;
        """, ["key": key, "code": code, "meta": meta, "shift": shift, "ctrl": ctrl])
}

func lastSnapshot() -> [String: Any]? { log.ofType("snapshot").last }

/// The PNG of a `snapshot` message, decoded.
func picture(_ message: [String: Any]?) -> NSBitmapImageRep? {
    guard let base64 = message?["png"] as? String, let data = Data(base64Encoded: base64) else { return nil }
    return NSBitmapImageRep(data: data)
}

// MARK: - Load

print("load")
let index = boardDir.appendingPathComponent("index.html")
let loadStarted = Date()
webView.loadFileURL(index, allowingReadAccessTo: boardDir)
check(spin(timeout: 15) { log.count("ready") > 0 }, "posts ready after loading from file://")
let loadMs = Date().timeIntervalSince(loadStarted) * 1000
print(String(format: "  (ready after %.0f ms)", loadMs))

let apiKeys = (jsString("return Object.keys(window.opengrind).sort().join(',')") ?? "").split(separator: ",").map(String.init)
/// Whether this bundle has the board engine's entry point, window.opengrind.board.
let hasEngine = apiKeys.contains("board")
check(apiKeys.filter { $0 != "board" }.joined(separator: ",")
    == "focus,getElementCount,getScene,load,setAccent,setBottomInset,setTheme,snapshotNow",
    "window.opengrind exposes the documented API\(hasEngine ? ", and board" : "")")
check(jsBool("return Object.isFrozen(window.opengrind)") == true, "window.opengrind is frozen")
check(jsBool("return await new Promise(r => { requestAnimationFrame(() => r(true)); setTimeout(() => r(false), 1000); })") == true,
      "the page renders frames")
check(jsBool("return !!document.querySelector('.excalidraw')") == true, "Excalidraw is on the page")
check(jsBool("return !document.querySelector('.excalidraw--mobile')") == true, "in its desktop layout")
check(jsInt("return window.opengrind.getElementCount()") == 0, "the board starts empty")
check(jsString("return getComputedStyle(document.querySelector('.opengrind-board__hint')).opacity") == "1", "an empty board shows its hint")

/// Prints the result and ends the run.
func finish() -> Never {
    print("")
    if failures.isEmpty {
        print("All \(passed) checks passed.")
        exit(0)
    }
    print("\(failures.count) of \(passed + failures.count) checks failed:")
    failures.forEach { print("  - \($0)") }
    exit(1)
}

// MARK: - The board engine

let testDir = URL(fileURLWithPath: arguments[2]).deletingLastPathComponent().deletingLastPathComponent()
let laidDir = testDir.appendingPathComponent("engine/fixtures/laid")

func engineState() -> [String: Any] { (try? js("return window.opengrindTest.state()")) as? [String: Any] ?? [:] }
func engineSettled(timeout: TimeInterval = 4) -> Bool {
    spin(timeout: timeout) { (engineState()["animating"] as? Bool) == false && (engineState()["overlayBusy"] as? Bool) == false }
}
func enginePicture(_ name: String) {
    guard let dir = shotsDir, let png = jsString("return (await window.opengrind.snapshotNow()).png"), let data = Data(base64Encoded: png) else { return }
    try? FileManager.default.createDirectory(at: dir, withIntermediateDirectories: true)
    try? data.write(to: dir.appendingPathComponent("\(name).png"))
}

/// One call to window.opengrind.board.call, and how long it took.
func boardCall(_ request: [String: Any]) -> (response: [String: Any], ms: Double) {
    let started = Date()
    let response = (try? js("return await window.opengrind.board.call(r)", ["r": request], timeout: 10)) as? [String: Any] ?? [:]
    return (response, Date().timeIntervalSince(started) * 1000)
}

func protocolChecks() {
    print("board.call")
    let notOpen = boardCall(["v": 1, "id": "r0", "op": "report"]).response
    check((notOpen["error"] as? [String: Any])?["code"] as? String == "not-open" && notOpen["id"] as? String == "r0", "report before open is not-open")
    check(((boardCall(["v": 2, "id": "n", "op": "report"]).response["error"] as? [String: Any])?["code"] as? String) == "newer-format",
          "a newer protocol is newer-format")
    check(((boardCall(["v": 1, "id": "b", "op": "dance"]).response["error"] as? [String: Any])?["code"] as? String) == "bad-request",
          "an unknown op is bad-request")
    let facts: [String: Any] = [
        "kind": NSNull(), "params": [], "class": NSNull(), "tables": [], "example": NSNull(), "tests": [], "solutions": [], "wrong": [],
        "assumptions": [], "formulas": [], "stages": [], "figures": [], "pictures": [], "views": ["run": [], "norun": []],
        "see": NSNull(), "put": NSNull(), "data": NSNull(), "has": ["tests": false, "estimates": false, "figures": false, "stages": false],
    ]
    let opened = boardCall(["v": 1, "id": "o", "op": "open", "room": "lesson", "facts": facts, "figures": [], "values": [:]])
    check(opened.response["ok"] as? Bool == true && opened.response["engine"] is [String: Any] && opened.response["report"] is [String: Any],
          "open answers with the engine's info and a report")
    check(jsBool("""
        return [...document.fonts].filter(f => ['Nunito', 'Cascadia'].includes(f.family.replace(/"/g, ''))).every(f => f.status === 'loaded')
            && document.fonts.check('20px Nunito') && document.fonts.check('20px Cascadia');
        """) == true, "after open the hand and mono faces are loaded")
    let tag: [String: Any] = ["text": "[BOARD clear]", "cues": [["verb": "clear", "text": "clear", "args": [:]]]]
    let cue = boardCall(["v": 1, "id": "c", "op": "cue", "seq": 1, "tag": tag])
    check(cue.response["ok"] as? Bool == true && (cue.response["results"] as? [Any])?.count == 1 && cue.response["seq"] as? Int == 1,
          "a cue answers one result per cue, and its seq")
    let posts = log.count("board")
    let posted = boardCall(["v": 1, "id": "p", "op": "report", "post": true])
    check(spin(timeout: 2) { log.count("board") > posts } && log.ofType("board").last?["id"] as? String == "p"
          && posted.response["ok"] as? Bool == true, "post: true also posts the response as a board message")
    check(boardCall(["v": 1, "id": "x", "op": "close"]).response["ok"] as? Bool == true, "close")
    print(String(format: "  (open %.0f ms, a cue %.0f ms, with this build's engine)", opened.ms, cue.ms))
}

/// The host and ink on every laid fixture: shown step by step, marked, pointed at and taken away.
func inkChecks() {
    print("the engine's ink")
    try! js("window.opengrind.load(blank)", ["blank": #"{"type":"excalidraw","elements":[]}"#])
    let files = ((try? FileManager.default.contentsOfDirectory(atPath: laidDir.path)) ?? []).filter { $0.hasSuffix(".json") }.sorted()
    check(!files.isEmpty, "laid fixtures to ink")
    let activityBefore = log.count("activity")
    var writes: [Double] = []
    var bad: [String] = []
    var wide: [String] = []
    for file in files {
        let laid = try! String(contentsOf: laidDir.appendingPathComponent(file), encoding: .utf8)
        let name = String(file.dropLast(5))
        let steps = (try! js("return JSON.parse(l).reveal.length", ["l": laid]) as? NSNumber)?.intValue ?? 0
        for step in 0..<steps {
            let started = Date()
            try! js("""
                const l = JSON.parse(laid);
                window.opengrindTest.host.write(l.id, l, [], l.reveal.slice(0, k + 1).flat());
                """, ["laid": laid, "k": step])
            writes.append(Date().timeIntervalSince(started) * 1000)
            _ = engineSettled()
            if shotsDir != nil { enginePicture("engine-\(name)-\(step + 1)") }
        }
        // Every element where its Laid item says, within 2 px; every text no wider than its Laid width.
        let problems = (try? js("""
            const l = JSON.parse(laid);
            const [ox, oy] = window.opengrindTest.host.originOf(l.id);
            const counts = new Map();
            const idents = l.items.map((it) => {
                const stem = `${it.part}|${it.role}|${it.t}`;
                const n = counts.get(stem) ?? 0;
                counts.set(stem, n + 1);
                return `${stem}|${n}`;
            });
            const els = window.opengrindTest.engineElements().filter((e) => e.figure === l.id);
            const out = [];
            const off = (a, b) => Math.abs(a - b) > 2;
            for (const e of els) {
                const base = e.ident.lastIndexOf('.') > e.ident.lastIndexOf('|') ? e.ident.slice(0, e.ident.lastIndexOf('.')) : e.ident;
                const it = l.items[idents.indexOf(base)];
                if (!it) { out.push(`${e.ident}: no item`); continue; }
                if (it.t === 'pic') {
                    // A picture's strokes: their points inside the picture's box.
                    const pts = e.points ? e.points.map(([px, py]) => [e.x + px, e.y + py]) : [[e.x, e.y], [e.x + e.width, e.y + e.height]];
                    if (pts.some(([px, py]) => px < ox + it.x - 2 || py < oy + it.y - 2 || px > ox + it.x + it.w + 2 || py > oy + it.y + it.h + 2)) out.push(`${e.ident}: outside its picture box`);
                    continue;
                }
                if (it.t === 'line') {
                    const xs = it.pts.map((p) => p[0]); const ys = it.pts.map((p) => p[1]);
                    const want = [ox + it.pts[0][0], oy + it.pts[0][1], Math.max(...xs) - Math.min(...xs), Math.max(...ys) - Math.min(...ys)];
                    if ([e.x, e.y, e.width, e.height].some((v, i) => off(v, want[i]))) out.push(`${e.ident}: ${[e.x, e.y, e.width, e.height]} vs ${want}`);
                    continue;
                }
                if (it.shape === 'double' && e.ident !== base) continue;
                const want = [ox + it.x, oy + it.y, it.w, it.h];
                if ([e.x, e.y, e.width, e.height].some((v, i) => off(v, want[i]))) out.push(`${e.ident}: ${[e.x, e.y, e.width, e.height]} vs ${want}`);
            }
            if (els.length < l.items.length) out.push(`${els.length} elements for ${l.items.length} items`);
            return out;
            """, ["laid": laid])) as? [String] ?? ["unreadable"]
        bad += problems.map { "\(name) \($0)" }
        let tooWide = (try? js("""
            const l = JSON.parse(laid);
            const ctx = document.createElement('canvas').getContext('2d');
            const out = [];
            for (const e of window.opengrindTest.engineElements().filter((x) => x.figure === l.id && x.type === 'text')) {
                ctx.font = `${e.fontSize}px ${e.fontFamily === 3 ? 'Cascadia' : 'Nunito'}`;
                const w = ctx.measureText(e.text).width;
                if (w > e.width + 0.5) out.push(`${JSON.stringify(e.text)} ${w.toFixed(1)} > ${e.width}`);
            }
            return out;
            """, ["laid": laid])) as? [String] ?? ["unreadable"]
        wide += tooWide.map { "\(name) \($0)" }
        // One figure at a time on the board, so each picture shows one.
        _ = try? js("window.opengrindTest.host.remove(JSON.parse(laid).id)", ["laid": laid])
    }
    check(bad.isEmpty, "every element within 2 px of its Laid place and size (\(bad.prefix(6)))")
    check(wide.isEmpty, "every text, measured in its loaded font, fits its Laid width (\(wide.prefix(6)))")

    // A text the metrics table has no advance for is sized one em a character, so it still fits.
    let unknown = (try? js("""
        const text = 'ab\\u4e2d\\u6587';
        const m = window.opengrindTest.measure.text(text, { font: 'hand', size: 20 });
        const laid = { id: 'odd', width: m.w + 20, height: m.h + 20, inner: [10, 10, m.w, m.h], parts: {}, reveal: [[0]],
            items: [{ t: 'text', x: 10, y: 10, w: m.w, h: m.h, text, size: 20, align: 'start', color: 'ink', font: 'hand', part: 'p', role: 'words' }] };
        window.opengrindTest.host.write('odd', laid, [], [0]);
        const e = window.opengrindTest.engineElements().find((x) => x.figure === 'odd');
        const ctx = document.createElement('canvas').getContext('2d');
        ctx.font = '20px Nunito';
        return [ctx.measureText(text).width, e.width];
        """)) as? [Double] ?? []
    check(unknown.count == 2 && unknown[0] <= unknown[1] + 0.5, "a text with characters outside the metrics table fits too (\(unknown))")

    // Rewriting what is there changes nothing; marks come and go; the laser points at a part.
    let last = try! String(contentsOf: laidDir.appendingPathComponent(files.last!), encoding: .utf8)
    let same = (try? js("""
        const l = JSON.parse(laid);
        window.opengrindTest.host.write(l.id, l, [], l.reveal.flat());
        const before = window.opengrindTest.engineElements().filter((e) => e.figure === l.id).map((e) => e.id).sort().join();
        const result = window.opengrindTest.host.write(l.id, l, [], l.reveal.flat());
        const after = window.opengrindTest.engineElements().filter((e) => e.figure === l.id).map((e) => e.id).sort().join();
        return before === after && result.added === 0;
        """, ["laid": last])) as? Bool
    check(same == true, "writing a figure again adds nothing and keeps every element id")
    let marked = (try? js("""
        const l = JSON.parse(laid);
        const [key, part] = Object.entries(l.parts).find(([, p]) => p.box[2] > 0);
        const [x, y, w, h] = part.box;
        const marks = [
            { t: 'box', x: x - 3, y: y - 3, w: w + 6, h: h + 6, shape: 'round', stroke: 'accent', part: 'mark:m-look', role: 'mark' },
            { t: 'text', x: l.inner[0], y: Math.max(0, l.inner[1] - 30), w: 60, h: 21, text: 'look', size: 15, align: 'start', color: 'accent', font: 'hand', part: 'mark:m-look', role: 'mark' },
        ];
        window.opengrindTest.host.write(l.id, l, marks, l.reveal.flat());
        const withMarks = window.opengrindTest.engineElements().filter((e) => e.part === 'mark:m-look').length;
        const at = window.opengrindTest.host.place(l.id, l.width, l.height);
        window.opengrindTest.host.laser([[at.x + x + w / 2, at.y + y + h / 2]]);
        window.opengrindTest.host.write(l.id, l, [], l.reveal.flat());
        const without = window.opengrindTest.engineElements().filter((e) => e.part === 'mark:m-look').length;
        return [withMarks, without];
        """, ["laid": last])) as? [Int]
    check(marked == [2, 0], "marks are inked with the figure and go when it is written without them (\(marked ?? []))")
    check(spin(timeout: 3) { (try? js("return window.opengrindTest.host.lastLaser() !== null")) as? Bool == true }, "the laser points at a part")
    if shotsDir != nil {
        pause(0.5)
        var image: NSImage?
        var done = false
        webView.takeSnapshot(with: nil) { result, _ in image = result; done = true }
        spin { done }
        if let image, let tiff = image.tiffRepresentation, let png = NSBitmapImageRep(data: tiff)?.representation(using: .png, properties: [:]) {
            try? png.write(to: shotsDir!.appendingPathComponent("engine-laser.png"))
        }
    }
    _ = engineSettled()

    // Not the learner's: no activity, out of undo, and pictured as the interviewer's.
    check(log.count("activity") == activityBefore, "the engine's writes send no activity")
    let inked = jsInt("return window.opengrindTest.engineElements().length") ?? 0
    _ = try? js("window.opengrind.focus()")
    _ = press("z", code: "KeyZ", meta: true)
    pause(0.3)
    check(inked > 0 && jsInt("return window.opengrindTest.engineElements().length") == inked, "undo doesn't take the engine's ink away")
    let shot = (try? js("return await window.opengrind.snapshotNow()")) as? [String: Any]
    check((shot?["candidateElements"] as? NSNumber)?.intValue == 0, "the picture counts none of it as the learner's")

    // Taken away: only the engine's ink goes.
    let gone = (try? js("""
        for (const id of new Set(window.opengrindTest.engineElements().map((e) => e.figure))) window.opengrindTest.host.remove(id);
        return [window.opengrindTest.engineElements().length, window.opengrindTest.host.alive(JSON.parse(laid).id)];
        """, ["laid": last])) as? [Any]
    check((gone?.first as? NSNumber)?.intValue == 0 && (gone?.last as? NSNumber)?.boolValue == false, "remove takes each figure's ink away")
    let sorted = writes.sorted()
    print(String(format: "  (%d writes: median %.1f ms, slowest %.1f ms)", writes.count, sorted.isEmpty ? 0 : sorted[sorted.count / 2], sorted.last ?? 0))
}

/// The whole engine through board.call: figures opened, each shown whole, marked, pointed at and cleared, from the
/// resolved fixtures' figures, or from built pages' boards (OPENGRIND_BOARD_PAGES, a folder of q/<id>.json, or a list of
/// files separated by :). Prints the open and per-cue timings, and writes each figure's ink through OPENGRIND_BOARD_SHOTS.
func callChecks() {
    print("the engine through board.call")
    let facts: [String: Any] = [
        "kind": NSNull(), "params": [], "class": NSNull(), "tables": [], "example": NSNull(), "tests": [], "solutions": [], "wrong": [],
        "assumptions": [], "formulas": [], "stages": [], "figures": [], "pictures": [], "views": ["run": [], "norun": []],
        "see": NSNull(), "put": NSNull(), "data": NSNull(), "has": ["tests": false, "estimates": false, "figures": true, "stages": false],
    ]
    let resolvedDir = testDir.appendingPathComponent("engine/fixtures/resolved")
    let fixtureFigures = ((try? FileManager.default.contentsOfDirectory(atPath: resolvedDir.path)) ?? []).filter { $0.hasSuffix(".json") }.sorted()
        .compactMap { (try? JSONSerialization.jsonObject(with: Data(contentsOf: resolvedDir.appendingPathComponent($0)))) as? [String: Any] }
        .compactMap { $0["figure"] as? [String: Any] }
    var sets: [(name: String, room: String, facts: [String: Any], figures: [[String: Any]], values: Any)] = [("fixtures", "lesson", facts, fixtureFigures, ["estimates": [:]])]
    if let pages = ProcessInfo.processInfo.environment["OPENGRIND_BOARD_PAGES"], !pages.isEmpty {
        var files: [URL] = []
        var isDir: ObjCBool = false
        if FileManager.default.fileExists(atPath: pages, isDirectory: &isDir), isDir.boolValue {
            files = ((try? FileManager.default.contentsOfDirectory(atPath: pages)) ?? []).filter { $0.hasSuffix(".json") }.sorted().map { URL(fileURLWithPath: pages).appendingPathComponent($0) }
        } else {
            files = pages.split(separator: ":").map { URL(fileURLWithPath: String($0)) }
        }
        for file in files {
            guard let page = (try? JSONSerialization.jsonObject(with: Data(contentsOf: file))) as? [String: Any], let board = page["board"] as? [String: Any],
                  let figures = board["figures"] as? [[String: Any]], !figures.isEmpty else { continue }
            sets.append((file.deletingPathExtension().lastPathComponent, "lesson", board["facts"] as? [String: Any] ?? facts, figures, board["values"] ?? ["estimates": [:]]))
        }
    }
    var opens: [(String, Int, Double)] = []
    var cues: [Double] = []
    var shown = 0, refused: [String: Int] = [:], strays = 0
    var views: [[String: Any]] = []
    for set in sets {
        try! js("window.opengrind.load(blank)", ["blank": #"{"type":"excalidraw","elements":[]}"#])
        let opened = boardCall(["v": 1, "id": "o-\(set.name)", "op": "open", "room": set.room, "facts": set.facts, "figures": set.figures, "values": set.values])
        guard opened.response["ok"] as? Bool == true else { check(false, "open \(set.name)"); continue }
        opens.append((set.name, set.figures.count, opened.ms))
        var seq = 0
        for figure in set.figures {
            guard let id = figure["id"] as? String else { continue }
            let call = { (text: String, verb: String, args: [String: Any]) -> (ok: Bool, code: String?) in
                seq += 1
                let tag: [String: Any] = ["text": "[BOARD \(text)]", "cues": [["verb": verb, "text": text, "args": args]]]
                let r = boardCall(["v": 1, "id": "c\(seq)", "op": "cue", "seq": seq, "tag": tag])
                cues.append(r.ms)
                let result = (r.response["results"] as? [[String: Any]])?.first
                return (result?["ok"] as? Bool == true, result?["code"] as? String)
            }
            // Each figure is shown from zoom 1, so its view is its own and not the one the figure before left.
            _ = try? js("window.opengrindTest.resetView()")
            let show = call("show \(id):all", "show", ["figure": id, "upto": "all"])
            guard show.ok else { refused[show.code ?? "?", default: 0] += 1; continue }
            shown += 1
            _ = engineSettled()
            // The view a shown figure is left in: its zoom, and how tall its smallest words stand on screen.
            _ = spin(timeout: 0.45) { false }
            let view = engineState()["view"] as? [String: Any] ?? [:]
            let zoom = (view["zoom"] as? NSNumber)?.doubleValue ?? 1
            let ink = (try? js("return window.opengrindTest.engineElements().filter((e) => e.figure === f && !e.isDeleted)", ["f": id]) as? [[String: Any]]) ?? []
            let smallest = ink.compactMap { ($0["fontSize"] as? NSNumber)?.doubleValue }.min() ?? 0
            let xs = ink.flatMap { el -> [Double] in let x = (el["x"] as? NSNumber)?.doubleValue ?? 0; return [x, x + ((el["width"] as? NSNumber)?.doubleValue ?? 0)] }
            let ys = ink.flatMap { el -> [Double] in let y = (el["y"] as? NSNumber)?.doubleValue ?? 0; return [y, y + ((el["height"] as? NSNumber)?.doubleValue ?? 0)] }
            views.append(["page": set.name, "figure": id, "zoom": zoom, "smallest": smallest, "onScreen": smallest * zoom,
                          "width": (xs.max() ?? 0) - (xs.min() ?? 0), "height": (ys.max() ?? 0) - (ys.min() ?? 0),
                          "top": ((ys.min() ?? 0) + ((view["scrollY"] as? NSNumber)?.doubleValue ?? 0)) * zoom])
            enginePicture("call-\(set.name)-\(id)")
            // What the learner sees after the show: the view itself, not the picture of the drawing.
            if let dir = shotsDir {
                var image: NSImage?
                var done = false
                webView.takeSnapshot(with: nil) { result, _ in image = result; done = true }
                _ = spin { done }
                if let image, let tiff = image.tiffRepresentation, let png = NSBitmapImageRep(data: tiff)?.representation(using: .png, properties: [:]) {
                    try? png.write(to: dir.appendingPathComponent("view-\(set.name)-\(id).png"))
                }
            }
            _ = call("point \(id):all", "point", ["where": ["\(id):all"]])
            _ = call("clear \(id)", "clear", ["figure": id])
            _ = engineSettled()
            strays += (try? js("return window.opengrindTest.engineElements().filter((e) => e.figure === f).length", ["f": id]) as? NSNumber)?.intValue ?? 0
        }
        _ = boardCall(["v": 1, "id": "x", "op": "close"])
    }
    check(shown > 0, "figures shown whole through board.call (\(shown) shown, refused \(refused.sorted { $0.key < $1.key }.map { "\($0.key) \($0.value)" }.joined(separator: ", ")))")
    check(strays == 0, "clear takes every figure's ink away (\(strays) left)")
    let screens = views.compactMap { $0["onScreen"] as? Double }.sorted()
    if !screens.isEmpty {
        print(String(format: "  (smallest words on screen after a show: least %.1f px, median %.1f px; under 10 px in %d of %d figures)",
                     screens.first!, screens[screens.count / 2], screens.filter { $0 < 10 }.count, screens.count))
    }
    // OPENGRIND_BOARD_VIEWS names a file for each shown figure's view, one JSON object a line.
    if let out = ProcessInfo.processInfo.environment["OPENGRIND_BOARD_VIEWS"], !out.isEmpty {
        let lines = views.map { String(decoding: try! JSONSerialization.data(withJSONObject: $0, options: [.sortedKeys]), as: UTF8.self) }
        try? lines.joined(separator: "\n").write(toFile: out, atomically: true, encoding: .utf8)
    }
    let sorted = cues.sorted()
    let largest = opens.max { $0.1 < $1.1 }
    print(String(format: "  (open: %@; a cue: median %.1f ms, slowest %.1f ms over %d)",
                 opens.map { String(format: "%@ %d figures %.0f ms", $0.0, $0.1, $0.2) }.joined(separator: ", "),
                 sorted.isEmpty ? 0 : sorted[sorted.count / 2], sorted.last ?? 0, sorted.count))
    if let largest { print(String(format: "  (largest set: %@, %d figures, open %.0f ms)", largest.0, largest.1, largest.2)) }
}

/// Runs on the board, with OPENGRIND_BOARD_RUNS naming a JSON file of `[{"name", "run", "facts"}]`, and the
/// runs of the built pages OPENGRIND_BOARD_PAGES names: each run is put up and stepped to its end through board.call.
/// Prints the time of the run cue and of each step; a run the page refuses is counted with its code.
func runChecks() {
    var sets: [(name: String, run: [String: Any], facts: [String: Any])] = []
    if let path = ProcessInfo.processInfo.environment["OPENGRIND_BOARD_RUNS"], !path.isEmpty,
       let list = (try? JSONSerialization.jsonObject(with: Data(contentsOf: URL(fileURLWithPath: path)))) as? [[String: Any]] {
        for item in list { if let run = item["run"] as? [String: Any], let facts = item["facts"] as? [String: Any] { sets.append((item["name"] as? String ?? "run", run, facts)) } }
    }
    if let pages = ProcessInfo.processInfo.environment["OPENGRIND_BOARD_PAGES"], !pages.isEmpty, FileManager.default.fileExists(atPath: pages) {
        let files = ((try? FileManager.default.contentsOfDirectory(atPath: pages)) ?? []).filter { $0.hasSuffix(".json") }.sorted()
        for file in files {
            guard let page = (try? JSONSerialization.jsonObject(with: Data(contentsOf: URL(fileURLWithPath: pages).appendingPathComponent(file)))) as? [String: Any],
                  let board = page["board"] as? [String: Any], let facts = board["facts"] as? [String: Any] else { continue }
            for run in board["runs"] as? [[String: Any]] ?? [] { sets.append(("\(file):\(run["solution"] ?? "")", run, facts)) }
        }
    }
    guard !sets.isEmpty else { return }
    print("runs through board.call")
    var runMs: [Double] = [], stepMs: [Double] = [], played = 0, refused: [String: Int] = [:]
    for set in sets {
        try! js("window.opengrind.load(blank)", ["blank": #"{"type":"excalidraw","elements":[]}"#])
        let opened = boardCall(["v": 1, "id": "o-\(set.name)", "op": "open", "room": "lesson", "facts": set.facts, "figures": [], "values": ["estimates": [:]], "runs": [set.run]])
        guard opened.response["ok"] as? Bool == true else { check(false, "open with the run \(set.name)"); continue }
        var seq = 0
        let call = { (text: String, verb: String) -> (result: [String: Any], ms: Double) in
            seq += 1
            let r = boardCall(["v": 1, "id": "c\(seq)", "op": "cue", "seq": seq, "tag": ["text": "[BOARD \(text)]", "cues": [["verb": verb, "text": text, "args": [:]]]]])
            return ((r.response["results"] as? [[String: Any]])?.first ?? [:], r.ms)
        }
        let ran = call("run \(set.run["solution"] ?? "") on \(set.run["test"] ?? "")", "run")
        guard ran.result["ok"] as? Bool == true else { refused[ran.result["code"] as? String ?? "?", default: 0] += 1; continue }
        runMs.append(ran.ms)
        played += 1
        _ = engineSettled()
        while true {
            let step = call("step", "step")
            guard step.result["ok"] as? Bool == true else { break }
            stepMs.append(step.ms)
            _ = engineSettled()
        }
        _ = boardCall(["v": 1, "id": "x", "op": "close"])
    }
    check(played > 0, "runs put up and stepped (\(played) played, refused \(refused.map { "\($0.key) \($0.value)" }.joined(separator: ", ")))")
    let med = { (v: [Double]) -> Double in v.isEmpty ? 0 : v.sorted()[v.count / 2] }
    print(String(format: "  (run: median %.1f ms, slowest %.1f ms over %d; step: median %.1f ms, slowest %.1f ms over %d)",
                 med(runMs), runMs.max() ?? 0, runMs.count, med(stepMs), stepMs.max() ?? 0, stepMs.count))
}

if ProcessInfo.processInfo.environment["OPENGRIND_SMOKE"] == "engine" {
    if hasEngine {
        protocolChecks()
        inkChecks()
        callChecks()
        runChecks()
    } else {
        print("  (no board engine in this bundle: its checks are skipped)")
    }
    finish()
}

print("trimmed")
for (selector, what) in [
    (".default-sidebar-trigger", "the library button"),
    (".App-toolbar__extra-tools-trigger", "the extra tools menu"),
    (".help-icon", "the help button"),
] {
    check(jsBool("const e = document.querySelector(s); return !e || e.offsetParent === null", ["s": selector]) == true, "no \(what)")
}
check(jsBool("return !document.querySelector('[data-testid=toolbar-image]')") == true, "no image tool")
for name in ["selection", "rectangle", "ellipse", "arrow", "line", "freedraw", "text", "eraser"] {
    check(jsBool("const e = document.querySelector(`[data-testid=toolbar-${n}]`); return !!e && e.offsetParent !== null", ["n": name]) == true,
          "the \(name) tool")
}
check(jsBool("return !!document.querySelector('.undo-redo-buttons') && !!document.querySelector('.zoom-actions')") == true,
      "undo, redo and zoom")
check(jsString("return getComputedStyle(document.querySelector('.App-toolbar .Island') || document.querySelector('.Island')).fontFamily")?
    .contains("apple-system") == true, "the tool bar uses the system font")

// MARK: - Drawing

print("drawing")
try js("window.opengrind.focus()")
try tool("rectangle")
let drawStarted = Date()
try drag(from: CGPoint(x: 320, y: 240), to: CGPoint(x: 520, y: 360))
check(spin(timeout: 2) { log.count("activity") == 1 }, "the first stroke sends activity at once")
check(jsInt("return window.opengrind.getElementCount()") == 1, "a rectangle is drawn")
check(spin(timeout: 1) { jsString("return getComputedStyle(document.querySelector('.opengrind-board__hint')).opacity") == "0" }, "the hint goes")
check(spin(timeout: 2) { log.count("change") >= 1 }, "a debounced change follows")
let change = log.ofType("change").last
check((change?["scene"] as? String)?.contains("\"type\": \"excalidraw\"") == true, "the change carries the scene JSON")
check((change?["elementCount"] as? NSNumber)?.intValue == 1, "and its element count")
check(log.count("snapshot") == 0, "no picture while the board has been still under 2 s")
check(spin(timeout: 5) { log.count("snapshot") == 1 }, "a picture once the board has been still")
print(String(format: "  (snapshot %.1f s after the stroke began)", Date().timeIntervalSince(drawStarted)))
let first = lastSnapshot()
let firstPicture = picture(first)
check(firstPicture != nil, "the picture is a PNG")
if let firstPicture, let first {
    check(firstPicture.pixelsWide == (first["width"] as? NSNumber)?.intValue && firstPicture.pixelsHigh == (first["height"] as? NSNumber)?.intValue,
          "width and height are the PNG's (\(firstPicture.pixelsWide) × \(firstPicture.pixelsHigh))")
    check(max(firstPicture.pixelsWide, firstPicture.pixelsHigh) <= 1200, "the long edge is at most 1200")
    // A 200 × 120 rectangle plus 24 px padding each side, at twice its size.
    check(abs(firstPicture.pixelsWide - 2 * (200 + 48)) <= 8, "cropped to the drawing plus a margin, at 2× (\(firstPicture.pixelsWide) wide)")
    let corner = firstPicture.colorAt(x: 2, y: 2)?.usingColorSpace(.sRGB)
    check(corner.map { $0.redComponent > 0.98 && $0.greenComponent > 0.98 && $0.blueComponent > 0.98 } == true, "on a white background")
    check((first["elementCount"] as? NSNumber)?.intValue == 1, "the picture counts one element")
    check((first["candidateElements"] as? NSNumber)?.intValue == 1, "and says that one is the candidate's")
    save(Data(base64Encoded: first["png"] as! String)!, as: "board-picture-rectangle")
}
let changeIndex = log.messages.lastIndex { $0["type"] as? String == "change" } ?? Int.max
let snapshotIndex = log.messages.lastIndex { $0["type"] as? String == "snapshot" } ?? -1
check(changeIndex < snapshotIndex, "the scene's change arrives before its picture")
pause(2.5)
check(log.count("snapshot") == 1, "no second picture of an unchanged board")

print("pointer held")
try tool("freedraw")
let activityAfterFirst = log.count("activity")
let snapshotsBefore = log.count("snapshot")
try js("""
    const canvas = document.querySelector('canvas.excalidraw__canvas.interactive');
    canvas.dispatchEvent(new PointerEvent('pointerdown', {bubbles: true, clientX: 200, clientY: 450, pointerId: 1, pointerType: 'mouse', isPrimary: true, button: 0, buttons: 1}));
    for (let i = 1; i <= 6; i++) canvas.dispatchEvent(new PointerEvent('pointermove', {bubbles: true, clientX: 200 + i * 20, clientY: 450 + (i % 2) * 15, pointerId: 1, pointerType: 'mouse', isPrimary: true, buttons: 1}));
    """)
pause(3)
check(log.count("snapshot") == snapshotsBefore, "no picture mid-stroke, however long the pause")
try js("document.querySelector('canvas.excalidraw__canvas.interactive').dispatchEvent(new PointerEvent('pointerup', {bubbles: true, clientX: 320, clientY: 450, pointerId: 1, pointerType: 'mouse', isPrimary: true, button: 0, buttons: 0}))")
check(spin(timeout: 4) { log.count("snapshot") == snapshotsBefore + 1 }, "a picture 2 s after the stroke ends")

print("activity")
// The first stroke's activity was more than 5 s before the freehand one, which sent its own.
check(log.count("activity") == activityAfterFirst + 1, "the freehand stroke, 5 s later, sent activity")
try tool("ellipse")
try drag(from: CGPoint(x: 600, y: 200), to: CGPoint(x: 700, y: 280))
pause(0.3)
check(log.count("activity") == activityAfterFirst + 1, "a stroke within 5 s of the last activity sends none")
pause(5)
try tool("line")
try drag(from: CGPoint(x: 600, y: 320), to: CGPoint(x: 760, y: 330))
check(spin(timeout: 1) { log.count("activity") == activityAfterFirst + 2 }, "after 5 s a stroke sends activity again")

print("cleared")
pause(2.5)
try js("window.opengrind.focus()")
_ = press("a", code: "KeyA", meta: true)
_ = press("Delete", code: "Delete")
check(spin(timeout: 2) { jsInt("return window.opengrind.getElementCount()") == 0 }, "select all and delete empties the board")
check(spin(timeout: 4) { (lastSnapshot()?["elementCount"] as? NSNumber)?.intValue == 0 }, "an emptied board sends one picture with no elements")
let empty = lastSnapshot()
check(picture(empty) != nil, "a cleared board's picture is a valid PNG")
check(spin(timeout: 1) { jsString("return getComputedStyle(document.querySelector('.opengrind-board__hint')).opacity") == "1" }, "the hint is back")

// MARK: - API

print("load")
let messagesBeforeLoad = log.messages.count
check(jsInt("return window.opengrind.load(scene)", ["scene": sampleScene]) == 24, "load returns the element count")
check(jsInt("return window.opengrind.getElementCount()") == 24, "the scene is on the board")
// Text drawn before its font has loaded is painted in a fallback serif until something redraws.
check(jsBool("return ['Excalifont', 'Nunito', 'Comic Shanns'].every(f => document.fonts.check(`20px \"${f}\"`))") == true,
      "the drawing fonts were loaded at start, before any text")
pause(2.6)
check(!log.messages.dropFirst(messagesBeforeLoad).contains { ["change", "activity", "snapshot"].contains($0["type"] as? String) },
      "load sends no change, activity or picture")
check(throwsJS("window.opengrind.load('{')")?.contains("not JSON") == true, "load rejects text that isn't JSON")
check(throwsJS("window.opengrind.load('{\"elements\": 3}')")?.contains("elements must be an array") == true, "load rejects a scene without elements")
check(jsInt("return window.opengrind.getElementCount()") == 24, "a rejected load leaves the board as it was")
let scene = jsString("return window.opengrind.getScene()")
check(scene.flatMap { try? JSONSerialization.jsonObject(with: Data($0.utf8)) as? [String: Any] }.map { $0["type"] as? String == "excalidraw" && ($0["elements"] as? [Any])?.count == 24 } == true,
      "getScene returns the .excalidraw JSON")
let undoHandled = press("z", code: "KeyZ", meta: true)
pause(0.3)
check(undoHandled == true && jsInt("return window.opengrind.getElementCount()") == 24, "load clears undo history (⌘Z can't step back to the old board)")

print("picture of text")
let shotStarted = Date()
let shot = try js("return await window.opengrind.snapshotNow()") as? [String: Any]
print(String(format: "  (picture of 24 elements, %@ × %@, %.0f KB, in %.0f ms)", "\(shot?["width"] ?? "?")", "\(shot?["height"] ?? "?")",
             Double((shot?["png"] as? String)?.count ?? 0) * 0.75 / 1024, Date().timeIntervalSince(shotStarted) * 1000))
let textPicture = picture(shot)
check(textPicture != nil && (shot?["elementCount"] as? NSNumber)?.intValue == 24, "snapshotNow pictures the loaded scene")
if let shot, let data = (shot["png"] as? String).flatMap({ Data(base64Encoded: $0) }) { save(data, as: "board-picture-sample") }

print("theme")
try js("window.opengrind.setTheme('dark')")
check(jsString("return document.documentElement.dataset.theme") == "dark", "data-theme follows")
check(jsBool("return !!document.querySelector('.excalidraw.theme--dark')") == true, "Excalidraw is dark")
check(spin { jsString("return getComputedStyle(document.body).backgroundColor") == "rgb(19, 20, 25)" }, "the page is the dark panel colour")
pause(0.4)
snapshot("board-dark")
let darkShot = try js("return await window.opengrind.snapshotNow()") as? [String: Any]
let darkCorner = picture(darkShot)?.colorAt(x: 2, y: 2)?.usingColorSpace(.sRGB)
check(darkCorner.map { $0.redComponent > 0.98 } == true, "the picture stays light in dark mode")
try js("window.opengrind.setTheme('light')")
check(spin { jsString("return getComputedStyle(document.body).backgroundColor") == "rgb(255, 255, 255)" }, "light again")
pause(0.4)
snapshot("board-light")
check(throwsJS("window.opengrind.setTheme('sepia')")?.contains("unknown theme") == true, "setTheme rejects an unknown theme")

print("accent")
let defaultAccent: [String: Any] = [
    "light": ["accent": "#5146F5", "text": "#4B3FE6", "tint": "rgba(81, 70, 245, 0.09)", "ring": "rgba(81, 70, 245, 0.35)", "stroke": "#5146F5"],
    "dark": ["accent": "#5B4FFF", "text": "#A098FF", "tint": "rgba(118, 106, 255, 0.14)", "ring": "rgba(118, 106, 255, 0.45)", "stroke": "#8F86FF"],
]
let greenAccent: [String: Any] = [
    "light": ["accent": "#0A7A40", "text": "#08733A", "tint": "rgba(10, 122, 64, 0.09)", "ring": "rgba(10, 122, 64, 0.35)", "stroke": "#0A7A40"],
    "dark": ["accent": "#0B8A4A", "text": "#5ED69A", "tint": "rgba(30, 170, 100, 0.15)", "ring": "rgba(40, 180, 110, 0.45)", "stroke": "#3CC47A"],
]
let accentVariable = "return getComputedStyle(document.querySelector('.excalidraw')).getPropertyValue('--opengrind-accent').trim().toLowerCase()"
check(jsString(accentVariable) == "#5146f5", "the board starts in the default accent (\(jsString(accentVariable) ?? "-"))")
// Two of the interviewer's elements in their ink, one of the learner's in the same colour.
let accentScene = """
    {"type":"excalidraw","version":2,"elements":[
      {"id":"i1","type":"rectangle","x":0,"y":0,"width":100,"height":50,"strokeColor":"#5146f5","backgroundColor":"#dedbfd","customData":{"opengrind":"interviewer"}},
      {"id":"i2","type":"rectangle","x":0,"y":100,"width":100,"height":50,"strokeColor":"#e03131","backgroundColor":"transparent","customData":{"opengrind":"interviewer"}},
      {"id":"c1","type":"rectangle","x":0,"y":200,"width":100,"height":50,"strokeColor":"#5146f5","backgroundColor":"transparent"}
    ],"appState":{},"files":{}}
    """
_ = try js("window.opengrind.load(scene)", ["scene": accentScene])
let activityBeforeAccent = log.count("activity")
try js("window.opengrind.setAccent(value)", ["value": greenAccent])
check(jsString(accentVariable) == "#0a7a40", "setAccent changes the chrome's accent (\(jsString(accentVariable) ?? "-"))")
let recoloured = (try js("""
    const byId = Object.fromEntries(JSON.parse(window.opengrind.getScene()).elements.map((e) => [e.id, e]));
    return [byId.i1.strokeColor, byId.i1.backgroundColor, byId.i2.strokeColor, byId.c1.strokeColor];
    """) as? [String]) ?? []
check(recoloured == ["#5146f5", "#dedbfd", "#e03131", "#5146f5"],
      "the interviewer's ink stays indigo in any accent; its red and the learner's drawing stay too (\(recoloured))")
check(log.count("activity") == activityBeforeAccent, "a colour change is no activity")
try js("window.opengrind.setTheme('dark')")
check(spin { jsString("return getComputedStyle(document.querySelector('.excalidraw')).getPropertyValue('--opengrind-accent').trim().toLowerCase()") == "#0b8a4a" },
      "and the dark board has the dark accent, with no word about the appearance")
try js("window.opengrind.setTheme('light')")
check(throwsJS("window.opengrind.setAccent({light: {}, dark: {}})")?.contains("accent") == true, "setAccent rejects an accent with no colours")
try js("window.opengrind.setAccent(value)", ["value": defaultAccent])
check(jsString(accentVariable) == "#5146f5", "the default accent comes back")
_ = try js("window.opengrind.load(scene)", ["scene": "{\"type\":\"excalidraw\",\"version\":2,\"elements\":[],\"appState\":{},\"files\":{}}"])

print("bottom inset")
let zoomBottom = { jsDouble("return document.querySelector('.zoom-actions').getBoundingClientRect().bottom") ?? 0 }
let before = zoomBottom()
check(jsInt("return window.opengrind.setBottomInset(80)") == 80, "setBottomInset returns the inset")
pause(0.2)
check(abs((before - zoomBottom()) - 80) < 2, "the zoom buttons move up by it (\(before) → \(zoomBottom()))")
snapshot("board-inset-light")
try js("window.opengrind.setBottomInset(0)")
check(throwsJS("window.opengrind.setBottomInset('big')") != nil, "setBottomInset rejects a non-number")

print("keys")
try js("window.opengrind.focus()")
for (name, key, code, meta, shift, ctrl) in [
    ("⌘1", "1", "Digit1", true, false, false), ("⌘2", "2", "Digit2", true, false, false),
    ("⌃Tab", "Tab", "Tab", false, false, true), ("⌃⇧Tab", "Tab", "Tab", false, true, true),
    ("⌘⇧]", "}", "BracketRight", true, true, false), ("⌘⇧[", "{", "BracketLeft", true, true, false),
    ("⌘\\", "\\", "Backslash", true, false, false),
] {
    check(press(key, code: code, meta: meta, shift: shift, ctrl: ctrl) == false, "\(name) is left for the app's menu")
}
check(press("z", code: "KeyZ", meta: true) == true, "⌘Z is still Excalidraw's")

print("offline")
let violations = (try? js("return window.__violations")) as? [String] ?? ["unreadable"]
check(violations.isEmpty, "no request was blocked by the page's CSP (\(violations))")
// WebKit keeps no resource timing for file:// loads, so the fonts are checked as loaded faces:
// with the CSP above, a face could only have loaded from the page's own folder.
let faces = (try? js("return [...document.fonts].filter(f => f.status === 'loaded').map(f => f.family)")) as? [String] ?? []
check(faces.contains { $0.contains("Excalifont") }, "the drawing font loaded from the bundle (\(Set(faces).sorted()))")
check(log.ofType("error").isEmpty, "no page errors reported (\(log.ofType("error")))")

// MARK: - Sizes

print("sizes")
func layout(width: CGFloat, height: CGFloat) -> String {
    window.setContentSize(NSSize(width: width, height: height))
    webView.frame = NSRect(x: 0, y: 0, width: width, height: height)
    pause(0.4)
    return jsString("""
        const bar = document.querySelector('.App-toolbar');
        const r = bar.getBoundingClientRect();
        const menu = document.querySelector('.main-menu-trigger, .dropdown-menu-button').getBoundingClientRect();
        const fits = r.left >= menu.right && r.right <= innerWidth - 8;
        return `${fits ? 'fits' : 'CUT'}: tool bar ${Math.round(r.left)}–${Math.round(r.right)} (${Math.round(r.width)} wide), menu ends ${Math.round(menu.right)}`;
        """) ?? "?"
}
var narrowest = 0.0
for width in stride(from: 900.0, through: 380.0, by: -20.0) {
    let line = layout(width: width, height: 640)
    if line.hasPrefix("fits") { narrowest = width }
    if [900.0, 740.0, 640.0, 620.0, 480.0, 440.0, 400.0, 380.0].contains(width) { print("  \(Int(width)) × 640: \(line)") }
}
print("  (narrowest width whose tool bar fits: \(Int(narrowest)))")
check(narrowest <= 440, "the tool bar fits down to 440 px")
print("  744 × 360: \(layout(width: 744, height: 360))")
_ = layout(width: 480, height: 640)
try tool("rectangle")
pause(0.3)
snapshot("board-480-rectangle-tool")
_ = layout(width: 900, height: 360)
snapshot("board-900x360-rectangle-tool")
_ = layout(width: 900, height: 640)

// MARK: - Starting state

print("opengrindConfig")
let controller = webView.configuration.userContentController
func reload(withConfig config: String) -> Bool {
    controller.removeAllUserScripts()
    controller.addUserScript(WKUserScript(source: "window.opengrindConfig = \(config);", injectionTime: .atDocumentStart, forMainFrameOnly: true))
    let readyCount = log.count("ready")
    webView.reload()
    return spin(timeout: 15) { log.count("ready") > readyCount }
}
let sceneLiteral = String(decoding: try JSONSerialization.data(withJSONObject: [sampleScene], options: [.fragmentsAllowed]), as: UTF8.self)
let reloadStarted = Date()
check(reload(withConfig: "{theme: 'dark', scene: \(sceneLiteral)[0], bottomInset: 80, hint: {title: 'Board', detail: 'Draw here.'}}"),
      "reloading posts ready again")
print(String(format: "  (ready after %.0f ms with a scene)", Date().timeIntervalSince(reloadStarted) * 1000))
check(jsInt("return window.opengrind.getElementCount()") == 24, "starts with the configured scene")
check(jsString("return document.documentElement.dataset.theme") == "dark", "with the configured theme")
check(jsString("return document.querySelector('.opengrind-board__hint-title').textContent") == "Board", "with the configured hint")
let messagesAfterReload = log.messages.count
pause(2.5)
check(!log.messages.dropFirst(messagesAfterReload).contains { $0["type"] as? String == "snapshot" }, "a starting scene sends no picture")
snapshot("board-config-dark")

let errorsBefore = log.count("error")
check(reload(withConfig: "{theme: 'sepia', scene: '{', bottomInset: 'x', hint: 3}"), "a bad config still loads")
let configErrors = log.ofType("error").dropFirst(errorsBefore).compactMap { $0["message"] as? String }
check(configErrors.count == 4 && configErrors.allSatisfy { $0.hasPrefix("opengrindConfig.") },
      "each bad setting is reported (\(configErrors))")
check(jsInt("return window.opengrind.getElementCount()") == 0, "and the board starts empty")

print("")
if failures.isEmpty {
    print("All \(passed) checks passed.")
    exit(0)
} else {
    print("\(failures.count) of \(passed + failures.count) checks failed:")
    failures.forEach { print("  - \($0)") }
    exit(1)
}
