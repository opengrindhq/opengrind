import AppKit
import Foundation
import OpenGrindCore
import SwiftUI
import WebKit

/// Owns the whiteboard's `WKWebView` for one session and speaks the page's contract
/// (docs/mac/modules/board.md): loads the bundled Excalidraw page, injects the starting state,
/// turns posted messages into events, and calls `window.opengrind` with real arguments.
///
/// One board per session, living as long as the session, not as long as a SwiftUI view: the
/// panel shows, hides and moves it (tabs, stacked, side by side) without ever reloading it, so
/// the drawing, undo history and zoom survive every switch.
@MainActor
final class BoardController {
    /// What the room acts on.
    enum Event: Equatable {
        case snapshot(BoardSnapshot, scene: String)
        case activity
    }

    let webView: WKWebView
    private(set) var isReady = false
    private(set) var loadProblem: String?
    var onEvent: ((Event) -> Void)?
    /// The scene as the page last reported it (`change`), `.excalidraw` JSON.
    private(set) var latestScene: String?
    /// Things drawn, as of the last `change` or picture.
    private(set) var elementCount = 0
    /// The last picture the page sent.
    private(set) var lastSnapshot: BoardSnapshot?
    /// Whether the candidate has drawn anything this session (a loaded scene doesn't count).
    private(set) var hasDrawn = false

    /// Calls made before the page said `ready`, run in order once it does.
    private var pending: [() -> Void] = []
    private let proxy: MessageProxy
    /// Sends the page the colour theme when it changes.
    private var themeObserver: ColorThemeObserver?

    init(configuration: BoardConfiguration) {
        let contentController = WKUserContentController()
        contentController.addUserScript(WKUserScript(
            source: configuration.userScriptSource, injectionTime: .atDocumentStart, forMainFrameOnly: true))
        ScrollBars.addWebThumbs(to: contentController)
        let proxy = MessageProxy()
        // The content controller retains its handler; the proxy holds the controller weakly.
        contentController.add(proxy, name: "opengrind")
        self.proxy = proxy

        let webConfiguration = WKWebViewConfiguration()
        webConfiguration.userContentController = contentController
        webView = WKWebView(frame: .zero, configuration: webConfiguration)
        // Excalidraw has its own zoom; a pinch must reach it, not magnify the page.
        webView.allowsMagnification = false
        webView.setAccessibilityLabel("Whiteboard")
        webView.setAccessibilityIdentifier(Self.accessibilityIdentifier)
        webView.appearance = NSAppearance(named: configuration.appIsDark ? .darkAqua : .aqua)
        #if DEBUG
        webView.isInspectable = true
        #endif
        // As the editor's: the snapshot tour's window may be covered, and WebKit renders no
        // frames for an occluded page (docs/mac/modules/app.md § Observed). `--snapshots` only.
        if AppModel.current?.options.snapshotDirectory != nil,
           webView.responds(to: NSSelectorFromString("_setWindowOcclusionDetectionEnabled:")) {
            webView.setValue(false, forKey: "windowOcclusionDetectionEnabled")
        }
        if let scene = configuration.scene {
            latestScene = scene
        }
        proxy.controller = self
        themeObserver = ColorThemeObserver { [weak self] theme in self?.setAccent(theme) }
        // A configuration made before a change of theme opens the page in the old one; the observer only sees later changes.
        if configuration.colorTheme != ColorTheme.current { setAccent(.current) }

        if let page = Self.pageURL {
            webView.loadFileURL(page, allowingReadAccessTo: page.deletingLastPathComponent())
        } else {
            loadProblem = "The whiteboard's files are missing from the app bundle."
            Log.error("Board bundle missing: Board/index.html not found", Log.editor)
        }
    }

    /// Names the board's web view for the snapshot tour (`WindowSnapshot`).
    static let accessibilityIdentifier = "opengrind.board"

    /// `Board/index.html` inside the app's resource bundle (`.copy("Resources/Board")` keeps the
    /// folder, so the script, stylesheet and fonts sit where the page's relative paths expect).
    static var pageURL: URL? {
        Bundle.module.url(forResource: "index", withExtension: "html", subdirectory: "Board")
    }

    // MARK: - Messages from the page

    fileprivate func receive(_ body: Any) {
        guard let message = BoardMessage(body: body) else {
            Log.error("Board: unrecognised message \(String(describing: body).prefix(200))", Log.editor)
            return
        }
        handle(message)
    }

    /// A parsed message. Internal so tests can stand in for the page.
    func handle(_ message: BoardMessage) {
        switch message {
        case .ready:
            isReady = true
            Log.notice("Board ready", Log.editor)
            let calls = pending
            pending = []
            calls.forEach { $0() }
        case .change(let scene, let count):
            latestScene = scene
            elementCount = count
            hasDrawn = true
        case .snapshot(let snapshot):
            lastSnapshot = snapshot
            elementCount = snapshot.elementCount
            hasDrawn = true
            // The page flushes its `change` just before a picture, so the scene matches it.
            onEvent?(.snapshot(snapshot, scene: latestScene ?? ""))
        case .activity:
            hasDrawn = true
            onEvent?(.activity)
        case .error(let message, let source, let line):
            Log.error("Board page error: \(message) (\(source ?? "?"):\(line.map(String.init) ?? "?"))", Log.editor)
        case .board:
            // The engine's answer posted for a host that can't await; this one awaits `board.call`, so it is already handled.
            break
        }
    }

    // MARK: - Calls into the page

    /// The scene right now (never debounced); the last reported one if the page can't answer.
    func currentScene() async -> String? {
        guard isReady else { return latestScene }
        do {
            if let scene = try await webView.callAsyncJavaScript("return window.opengrind.getScene()", contentWorld: .page) as? String {
                latestScene = scene
                return scene
            }
        } catch {
            Log.error("Board getScene failed: \(error.localizedDescription)", Log.editor)
        }
        return latestScene
    }

    /// A picture of the board right now, whatever the timing (practice's Finish, which may come
    /// less than 2 s after the last stroke). Nil if the page can't answer.
    func currentSnapshot() async -> BoardSnapshot? {
        guard isReady else { return lastSnapshot }
        do {
            let object = try await webView.callAsyncJavaScript(
                "const s = await window.opengrind.snapshotNow(); return {type: 'snapshot', ...s};", contentWorld: .page)
            if case .snapshot(let snapshot)? = object.flatMap(BoardMessage.init(body:)) { return snapshot }
        } catch {
            Log.error("Board snapshot failed: \(error.localizedDescription)", Log.editor)
        }
        return lastSnapshot
    }

    // MARK: - The new board

    /// The last call into `window.opengrind.board.call`: each call waits for the one before, so a cue never reaches the page
    /// before the open it depends on, and reports come back in the order the cues went.
    private var engineChain: Task<Void, Never>?
    private var engineCalls = 0

    /// One call to the page's board engine, after every call before it, once the page is ready. Nil when the page can't
    /// answer (logged); a response with ok false is returned as it came.
    func engineCall(_ op: BoardRequest.Op) async -> BoardResponse? {
        engineCalls += 1
        let request = BoardRequest(id: "c\(engineCalls)", op: op)
        let previous = engineChain
        let task = Task<BoardResponse?, Never> { @MainActor [weak self] in
            await previous?.value
            guard let self else { return nil }
            await self.whenReady()
            return await self.send(request)
        }
        engineChain = Task { _ = await task.value }
        return await task.value
    }

    /// Opens a board session on a question's board data, in a lesson's or an interview's room.
    func openEngine(room: BoardRoom, board: BoardData) async -> BoardResponse? {
        await engineCall(BoardRequest.openOp(room: room, board: board))
    }

    private func send(_ request: BoardRequest) async -> BoardResponse? {
        do {
            let value = try JSONSerialization.jsonObject(with: JSONEncoder().encode(request))
            let result = try await webView.callAsyncJavaScript(
                "return await window.opengrind.board.call(request)", arguments: ["request": value], contentWorld: .page)
            guard let result else { throw CocoaError(.coderValueNotFound) }
            let data = try JSONSerialization.data(withJSONObject: result)
            let response = try JSONDecoder().decode(BoardResponse.self, from: data)
            if let error = response.error { Log.error("Board engine refused \(request.id): \(error.code.rawValue): \(error.hint)", Log.editor) }
            return response
        } catch {
            Log.error("Board engine call \(request.id) failed: \(error.localizedDescription)", Log.editor)
            return nil
        }
    }

    /// Returns once the page has said `ready`.
    private func whenReady() async {
        guard !isReady else { return }
        await withCheckedContinuation { (continuation: CheckedContinuation<Void, Never>) in
            pending.append { continuation.resume() }
        }
    }

    /// Replaces the drawing (clears undo history). Sends no picture: the loaded scene is the baseline.
    func load(scene: String) {
        latestScene = scene
        call("window.opengrind.load(value)", ["value": scene])
    }

    /// Takes a drawing made elsewhere as this board's own work (help's room handing a practice's board back):
    /// loaded, and counted as drawn, so it is saved with the attempt.
    func adopt(scene: String) {
        load(scene: scene)
        hasDrawn = true
    }

    /// Light or dark with the app, live; the canvas is the panel's colour in each.
    func apply(appIsDark: Bool) {
        webView.appearance = NSAppearance(named: appIsDark ? .darkAqua : .aqua)
        call("window.opengrind.setTheme(value)", ["value": appIsDark ? "dark" : "light"])
    }

    /// The colour theme's accent, live (`mac/board/src/accent.js`): the board's chrome, the pen-tip dot, the ink of new drawings,
    /// and the interviewer's drawings already on the board that are in the previous theme's ink. Both appearances go.
    func setAccent(_ theme: ColorTheme) {
        call("window.opengrind.setAccent(value)", ["value": theme.boardAccent])
    }

    /// Room for what floats over the board's bottom edge (the interview's dock), in points.
    func setBottomInset(_ inset: Double) {
        call("window.opengrind.setBottomInset(value)", ["value": inset])
    }

    func focus() {
        webView.window?.makeFirstResponder(webView)
        call("window.opengrind.focus()", [:])
    }

    /// Gives the board the keyboard as a page opens: once the page is ready and the view is in a window and showing, so
    /// the pen is under the first key. A board not on screen (hidden, or in no window yet after a second) is left alone.
    func focusWhenReady() async {
        await whenReady()
        var waited = 0
        while webView.window == nil, waited < Self.joinWait.count {
            try? await Task.sleep(for: Self.joinWait.step)
            waited += 1
        }
        guard webView.window != nil, !webView.isHiddenOrHasHiddenAncestor else { return }
        focus()
    }

    /// How long `focusWhenReady` waits for the view to join a window: 40 looks, 25 ms apart.
    private static let joinWait = (count: 40, step: Duration.milliseconds(25))

    /// Zooms the board a step, as the keys do in the page itself (they are Excalidraw's own: ⌘+, ⌘− and ⌘0). The app's menu and
    /// the room's hidden buttons are what catch the keys when the board hasn't the keyboard, so this sends the page the same key.
    func zoom(_ zoom: BoardZoom) {
        call(zoom.script(commandKey: true), [:])
    }

    /// The room's own key for it. With the board holding the keyboard the page answers the key itself, so a key that reached the room's
    /// shortcut as well (the web view and the window's shortcuts both see ⌘ keys) must not zoom a second time.
    func zoomKey(_ zoom: BoardZoom) {
        if let responder = webView.window?.firstResponder as? NSView, responder === webView || responder.isDescendant(of: webView) { return }
        self.zoom(zoom)
    }

    /// The page's theme and background ("dark, rgb(19, 20, 25)") and its element count, for the
    /// snapshot tour's log.
    func pageState() async -> String {
        guard isReady else { return "not ready" }
        let script = "return (document.documentElement.dataset.theme || '?') + ', ' + getComputedStyle(document.body).backgroundColor + ', ' + window.opengrind.getElementCount() + ' elements'"
        return (try? await webView.callAsyncJavaScript(script, contentWorld: .page) as? String) ?? "unknown"
    }

    private func call(_ body: String, _ arguments: [String: Any]) {
        guard isReady else {
            pending.append { [weak self] in self?.call(body, arguments) }
            return
        }
        webView.callAsyncJavaScript(body, arguments: arguments, in: nil, in: .page) { result in
            if case .failure(let error) = result {
                Log.error("Board call \(body) failed: \(error.localizedDescription)", Log.editor)
            }
        }
    }

    /// Unhooks the message handler; call when the session's room is closed.
    func tearDown() {
        engineChain?.cancel()
        themeObserver?.stop()
        webView.configuration.userContentController.removeScriptMessageHandler(forName: "opengrind")
        onEvent = nil
    }

    /// Forwards script messages to a weakly held controller.
    private final class MessageProxy: NSObject, WKScriptMessageHandler {
        weak var controller: BoardController?

        func userContentController(_ userContentController: WKUserContentController, didReceive message: WKScriptMessage) {
            let body = message.body
            MainActor.assumeIsolated { controller?.receive(body) }
        }
    }
}

/// A step of the board's zoom, one of the three keys the page answers with Command (Control on Windows).
enum BoardZoom: String, CaseIterable, Sendable {
    case zoomIn, zoomOut, reset

    /// The page's own shortcut for it: the key and its physical code, which is what Excalidraw reads.
    var key: (key: String, code: String) {
        switch self {
        case .zoomIn: ("=", "Equal")
        case .zoomOut: ("-", "Minus")
        case .reset: ("0", "Digit0")
        }
    }

    /// Where the key goes: Excalidraw hears keys inside its own container, so the element with the focus there, else the container.
    private static let target = "((document.activeElement && document.activeElement !== document.body) ? document.activeElement : document.querySelector('.excalidraw'))"

    /// The script that sends the page this key, held with Command (`commandKey`) or with Control.
    func script(commandKey: Bool) -> String {
        let (key, code) = self.key
        let held = commandKey ? "metaKey: true" : "ctrlKey: true"
        return "\(Self.target).dispatchEvent(new KeyboardEvent('keydown', {key: '\(key)', code: '\(code)', \(held), bubbles: true, cancelable: true}))"
    }
}

/// Hosts the board's web view in SwiftUI. Hidden rather than removed when its pane isn't shown:
/// the view stays in the window, so nothing is ever reloaded, and a hidden page draws nothing.
struct BoardWebView: NSViewRepresentable {
    let controller: BoardController
    var isHidden = false
    var corners: PanelCorners = []

    func makeNSView(context: Context) -> WKWebView { controller.webView }
    func updateNSView(_ nsView: WKWebView, context: Context) {
        if nsView.isHidden != isHidden { nsView.isHidden = isHidden }
        nsView.round(corners)
    }
}
