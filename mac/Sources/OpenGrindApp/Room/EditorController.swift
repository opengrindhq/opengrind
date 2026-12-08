import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession
import SwiftUI
import WebKit

/// Owns the editor's `WKWebView` for one interview and speaks the page's contract
/// (docs/mac/modules/editor.md): loads the bundled CodeMirror page, injects the starting state,
/// turns posted messages into events, and calls `window.opengrind` with real arguments.
///
/// The web view lives as long as the interview, not as long as a SwiftUI view: SwiftUI may
/// rebuild the representable at any time, and a rebuilt web view would lose the candidate's
/// undo history and cursor.
@MainActor
final class EditorController {
    /// What the room acts on.
    enum Event: Equatable {
        case change(String)
        case run(String)
        case cursor(line: Int, column: Int)
        /// The same, for one file of a project.
        case fileChange(path: String, code: String)
        case fileRun(path: String, code: String)
        /// The candidate pasted `pasted` into a file, which now reads `code` (a Codebase room's work log counts pastes).
        case filePaste(path: String, pasted: String, code: String)
        /// The selection in a project's file: its first and last line while it spans text, nil for a bare cursor.
        case fileSelection(path: String, lines: EditorLines?)
        /// A file read as formatted text shows its source now (⌘F in the reading text).
        case fileSource(path: String)
        /// Go to definition chose a declaration (F12, ⌘-click): where it is, its name's length, and where the jump left from.
        case fileDefinition(to: CodePlace, length: Int, from: CodePlace)
        /// Find usages (⇧F12): the name, and every use of it the page found.
        case fileUsages(name: String, found: [ProjectSearch.Usage])
        /// Back (⌃-) or Forward (⌃⇧-) pressed in the editor.
        case fileHistory(back: Bool)
        /// Revert was pressed in a file's diff.
        case fileRevert(path: String)
        /// A file's diff closed.
        case diffClosed(path: String)
    }

    let webView: WKWebView
    /// The context menu leads with Go to definition and Find usages (`setSymbols`).
    private(set) var offersSymbols = false
    private(set) var isReady = false
    private(set) var loadProblem: String?
    /// Where the caret is, as the page last said: kept with a language's draft when the language changes.
    private(set) var caret: EditorCaret?
    /// The room wants the keyboard in the editor as soon as the page is ready and on screen (`focusWhenReady`).
    private var wantsFocus = false
    var onEvent: ((Event) -> Void)?
    /// The view showing the web view now (`EditorWebView`): the newest one made, so a room going off screen can't hide it.
    weak var host: EditorHostView?

    private var gate = EditorVersionGate()
    /// Calls made before the page said `ready`, run in order once it does.
    private var pending: [() -> Void] = []
    private let proxy: MessageProxy
    /// Sends the page the colour theme when it changes.
    private var themeObserver: ColorThemeObserver?

    init(configuration: EditorConfiguration) {
        let contentController = WKUserContentController()
        contentController.addUserScript(WKUserScript(
            source: configuration.userScriptSource, injectionTime: .atDocumentStart, forMainFrameOnly: true))
        ScrollBars.addWebThumbs(to: contentController)
        let proxy = MessageProxy()
        // The content controller retains its handler; the proxy holds the controller weakly,
        // so the web view and this object don't keep each other alive.
        contentController.add(proxy, name: "opengrind")
        self.proxy = proxy

        let webConfiguration = WKWebViewConfiguration()
        webConfiguration.userContentController = contentController
        let codeView = CodeWebView(frame: .zero, configuration: webConfiguration)
        webView = codeView
        webView.allowsMagnification = false
        webView.setAccessibilityLabel("Code editor")
        let theme = configuration.settings.theme.resolved(appIsDark: configuration.appIsDark)
        webView.appearance = NSAppearance(named: theme == .dark ? .darkAqua : .aqua)
        #if DEBUG
        webView.isInspectable = true
        #endif
        // Snapshot tours run in a background window that other apps may cover. WebKit stops
        // animation frames for an occluded page, CodeMirror measures line heights in them, and
        // the gutter's numbers then bunch up at the top (docs/mac/modules/editor.md § Things
        // found). Only for `--snapshots`, through the same private setter the editor's WebKit
        // smoke test uses; a person's window is on screen and needs none of this.
        if AppModel.current?.options.snapshotDirectory != nil,
           webView.responds(to: NSSelectorFromString("_setWindowOcclusionDetectionEnabled:")) {
            webView.setValue(false, forKey: "windowOcclusionDetectionEnabled")
        }
        proxy.controller = self
        codeView.symbolItems = { [weak self] in
            guard let self, self.offersSymbols else { return [] }
            return [
                ActionMenuItem("Go to definition", key: String(Character(UnicodeScalar(NSF12FunctionKey)!)), modifiers: []) { [weak self] in self?.goToDefinition() },
                ActionMenuItem("Find usages", key: String(Character(UnicodeScalar(NSF12FunctionKey)!)), modifiers: .shift) { [weak self] in self?.findUsages() },
            ]
        }
        themeObserver = ColorThemeObserver { [weak self] theme in self?.setAccent(theme) }
        // A configuration made before a change of theme opens the page in the old one; the observer only sees later changes.
        if configuration.colorTheme != ColorTheme.current { setAccent(.current) }

        if let page = Self.pageURL {
            webView.loadFileURL(page, allowingReadAccessTo: page.deletingLastPathComponent())
        } else {
            loadProblem = "The editor's files are missing from the app bundle."
            Log.error("Editor bundle missing: Editor/index.html not found", Log.editor)
        }
    }

    /// `Editor/index.html` inside the app's resource bundle (`.copy("Resources/Editor")` keeps
    /// the folder, so `editor.js` sits next to the page as its relative script path expects).
    static var pageURL: URL? {
        Bundle.module.url(forResource: "index", withExtension: "html", subdirectory: "Editor")
    }

    // MARK: - Messages from the page

    fileprivate func receive(_ body: Any) {
        guard let message = EditorMessage(body: body) else {
            Log.error("Editor: unrecognised message \(String(describing: body).prefix(200))", Log.editor)
            return
        }
        switch message {
        case .ready:
            isReady = true
            Log.notice("Editor ready", Log.editor)
            let calls = pending
            pending = []
            calls.forEach { $0() }
            focusIfWanted()
        case .change(let code, let version, let path):
            guard gate.accepts(version: version) else { return }
            onEvent?(path.map { .fileChange(path: $0, code: code) } ?? .change(code))
        case .run(let code, let version, let path):
            guard gate.accepts(version: version) else { return }
            onEvent?(path.map { .fileRun(path: $0, code: code) } ?? .run(code))
        case .paste(let pasted, let code, let version, let path):
            guard gate.accepts(version: version), let path else { return }
            onEvent?(.filePaste(path: path, pasted: pasted, code: code))
        case .cursor(let line, let column, let path, let lines):
            caret = .at(line: line, column: column)
            onEvent?(.cursor(line: line, column: column))
            if let path { onEvent?(.fileSelection(path: path, lines: lines)) }
        case .sourceShown(let path):
            onEvent?(.fileSource(path: path))
        case .definition(let to, let length, let from):
            onEvent?(.fileDefinition(to: to, length: length, from: from))
        case .usages(let name, let found):
            onEvent?(.fileUsages(name: name, found: found))
        case .history(let back):
            onEvent?(.fileHistory(back: back))
        case .revertRequested(let path):
            onEvent?(.fileRevert(path: path))
        case .diffClosed(let path):
            onEvent?(.diffClosed(path: path))
        case .activity:
            // The engine learns about typing from `change`; activity is for policies that
            // want the leading edge, and none does yet.
            break
        case .error(let message, let source, let line):
            Log.error("Editor page error: \(message) (\(source ?? "?"):\(line.map(String.init) ?? "?"))", Log.editor)
        }
    }

    // MARK: - Calls into the page

    /// The editor's text right now (never debounced). Nil if the page isn't ready or failed.
    func currentCode() async -> String? {
        guard isReady else { return nil }
        do {
            return try await webView.callAsyncJavaScript("return window.opengrind.getCode()", contentWorld: .page) as? String
        } catch {
            Log.error("Editor getCode failed: \(error.localizedDescription)", Log.editor)
            return nil
        }
    }

    /// Replaces the document (clears undo history). Later messages from the old document are dropped. `caret` says where the
    /// caret goes (`EditorCaret`); nil, the top, as for the teacher's code.
    func setCode(_ code: String, caret: EditorCaret? = nil) async {
        guard isReady else {
            pending.append { [weak self] in Task { await self?.setCode(code, caret: caret) } }
            return
        }
        do {
            let version = try await webView.callAsyncJavaScript(
                "return window.opengrind.setCode(code, {caret})", arguments: ["code": code, "caret": caret?.pageValue ?? NSNull()],
                contentWorld: .page) as? NSNumber
            if let version { gate.documentReplaced(version: version.intValue) }
        } catch {
            Log.error("Editor setCode failed: \(error.localizedDescription)", Log.editor)
        }
    }

    /// Replaces the document as one edit the person made, for Reset to starter code: ⌘Z brings the old code back, and the page
    /// sends its `change` as for typing.
    func replaceCode(_ code: String, caret: EditorCaret? = nil) {
        call("window.opengrind.replaceCode(code, {caret})", ["code": code, "caret": caret?.pageValue ?? NSNull()])
    }

    // MARK: - A project of several files

    /// Replaces everything with a project: one document per file, each with its own undo history. `starts`, each file's text when
    /// the room started, turns on the change marks and the diff. `caret` says where the caret goes in the active file (`EditorCaret`);
    /// nil, the top, and no edit either way.
    func openProject(files: [String: String], active: String, starts: [String: String]? = nil, caret: EditorCaret? = nil) async {
        guard isReady else {
            pending.append { [weak self] in Task { await self?.openProject(files: files, active: active, starts: starts, caret: caret) } }
            return
        }
        let project = EditorConfiguration.Project(files: files, active: active, starts: starts)
        do {
            let version = try await webView.callAsyncJavaScript(
                "return window.opengrind.openProject(files, active, starts, {caret})",
                arguments: [
                    "files": project.pageValue["files"] ?? [], "active": active, "starts": project.pageValue["starts"] ?? NSNull(),
                    "caret": caret?.pageValue ?? NSNull(),
                ],
                contentWorld: .page) as? NSNumber
            if let version { gate.documentReplaced(version: version.intValue) }
        } catch {
            Log.error("Editor openProject failed: \(error.localizedDescription)", Log.editor)
        }
    }

    /// Every file as the page has it now. Nil if the page isn't ready or failed.
    func currentFiles() async -> [String: String]? {
        guard isReady else { return nil }
        do {
            return try await webView.callAsyncJavaScript("return window.opengrind.getFiles()", contentWorld: .page) as? [String: String]
        } catch {
            Log.error("Editor getFiles failed: \(error.localizedDescription)", Log.editor)
            return nil
        }
    }

    func showFile(_ path: String) { call("window.opengrind.showFile(path)", ["path": path]) }
    func addFile(path: String, code: String) { call("window.opengrind.addFile(path, code)", ["path": path, "code": code]) }
    func removeFile(_ path: String) { call("window.opengrind.removeFile(path)", ["path": path]) }
    func renameFile(from: String, to: String) { call("window.opengrind.renameFile(from, to)", ["from": from, "to": to]) }
    func setFileText(path: String, code: String) { call("window.opengrind.setFileText(path, code)", ["path": path, "code": code]) }
    /// A file at a line, marked as an error, with the caret there: nil is the single document.
    func revealLine(path: String?, line: Int) {
        call("window.opengrind.revealLine(path, line)", ["path": path.map { $0 as Any } ?? NSNull(), "line": line])
    }
    /// Opens a file with whole lines selected and in view, for a citation the candidate clicked.
    func selectLines(path: String, first: Int, last: Int) {
        call("window.opengrind.selectLines(path, first, last)", ["path": path, "first": first, "last": last])
    }
    /// Opens a file with one Search view hit selected and in view. `text` is the name that was there (Find usages, a jump): if edits
    /// moved it, the page selects its nearest occurrence instead.
    func selectMatch(path: String, line: Int, column: Int, length: Int, text: String? = nil) {
        call("window.opengrind.selectMatch(path, line, column, length, text)",
             ["path": path, "line": line, "column": column, "length": length, "text": text.map { $0 as Any } ?? NSNull()])
    }
    /// The editor's find panel, as ⌘F in the editor opens it.
    func openFind() { call("window.opengrind.openFind()", [:]) }
    /// Opens a file with the lines an assistant reply cited in view and tinted, for a citation the candidate clicked; no lines opens
    /// the file alone.
    func revealRange(path: String, first: Int?, last: Int?) {
        call("window.opengrind.revealRange(path, first, last)", ["path": path, "first": first.map { $0 as Any } ?? NSNull(), "last": last.map { $0 as Any } ?? NSNull()])
    }
    /// The teacher points at lines: the file (nil for a single document) comes forward with the lines in view and marked in the
    /// accent until the next lines or new code; no lines (`first` nil) takes the mark away. The cursor and the focus stay.
    func pointAt(path: String?, first: Int?, last: Int?) {
        call("window.opengrind.pointAt(path, first, last)", ["path": path.map { $0 as Any } ?? NSNull(), "first": first.map { $0 as Any } ?? NSNull(), "last": last.map { $0 as Any } ?? NSNull()])
    }
    /// Shows a project file as formatted reading text, the HTML rendered from it, in place of its source while it is on screen; nil
    /// shows its source again.
    func setPreview(path: String, html: String?) {
        call("window.opengrind.setPreview(path, html)", ["path": path, "html": html.map { $0 as Any } ?? NSNull()])
    }
    /// A file's changes against its start, read-only, over the editor. `start` nil for a file the person made; `deleted` for one
    /// they deleted, which the page no longer has.
    func showDiff(path: String, start: String?, deleted: Bool) {
        var arguments: [String: Any] = ["path": path, "start": start.map { $0 as Any } ?? NSNull()]
        if deleted {
            arguments["current"] = NSNull()
            call("window.opengrind.showDiff(path, start, current)", arguments)
        } else {
            call("window.opengrind.showDiff(path, start)", arguments)
        }
    }
    func closeDiff() { call("window.opengrind.closeDiff()", [:]) }
    func clearErrorHighlights() { call("window.opengrind.clearHighlights('error')", [:]) }

    /// Names as links in a room with a file tree: Go to definition, Find usages, the count lines over classes and methods, Back and
    /// Forward, and the two items at the top of the editor's context menu.
    func setSymbols(_ enabled: Bool) {
        offersSymbols = enabled
        call("window.opengrind.setSymbols(value)", ["value": enabled])
    }
    /// Go to definition at the cursor, as F12 in the editor does.
    func goToDefinition() { call("window.opengrind.goToDefinition()", [:]) }
    /// Find usages at the cursor, as ⇧F12 in the editor does.
    func findUsages() { call("window.opengrind.findUsages()", [:]) }

    /// Syntax, indentation and comment rules for another language (the document is unchanged;
    /// `setCode` follows with that language's draft).
    func setLanguage(_ language: CodeLanguage) {
        call("window.opengrind.setLanguage(value)", ["value": language.rawValue])
    }

    func setReadOnly(_ readOnly: Bool) {
        call("window.opengrind.setReadOnly(value)", ["value": readOnly])
    }

    /// Theme, font size, Vim mode and Autocomplete from Settings, applied live; called again whenever the app
    /// switches between light and dark, so a theme that matches the app follows it.
    func apply(_ settings: EditorSettings, appIsDark: Bool) {
        let theme = settings.theme.resolved(appIsDark: appIsDark)
        // The page's background before its script paints, and WebKit's own controls (the
        // scroller, the search field), follow the web view's appearance.
        webView.appearance = NSAppearance(named: theme == .dark ? .darkAqua : .aqua)
        call("window.opengrind.setTheme(value)", ["value": theme.rawValue])
        call("window.opengrind.setFontSize(value)", ["value": settings.clampedFontSize])
        call("window.opengrind.setVimMode(value)", ["value": settings.vimMode])
        call("window.opengrind.setAutocomplete(value)", ["value": settings.autocomplete])
        call("window.opengrind.setIndentSize(value)", ["value": settings.clampedIndentSize])
    }

    /// The colour theme's accent, live: the caret, current line, selection and marked lines. Both appearances go, so the page
    /// needs no word when the app switches between light and dark.
    func setAccent(_ theme: ColorTheme) {
        call("window.opengrind.setAccent(value)", ["value": theme.editorAccent])
    }

    /// The page's theme and the editor's background ("dark, rgb(19, 20, 25)"), for the
    /// snapshot tour's log.
    func pageTheme() async -> String {
        guard isReady else { return "not ready" }
        let script = "return (document.documentElement.dataset.theme || '?') + ', ' + getComputedStyle(document.querySelector('.cm-editor')).backgroundColor"
        return (try? await webView.callAsyncJavaScript(script, contentWorld: .page) as? String) ?? "unknown"
    }

    /// For a tour: puts the cursor at the end of the code and types `text` as a candidate does (only typing opens the Autocomplete list).
    func tourTypeAtEnd(_ text: String) async {
        let script = "const content = document.querySelector('.cm-content'); content.focus(); "
            + "content.dispatchEvent(new KeyboardEvent('keydown', {key: 'ArrowDown', code: 'ArrowDown', metaKey: true, bubbles: true, cancelable: true})); "
            + "document.execCommand('insertText', false, text); return true;"
        _ = try? await webView.callAsyncJavaScript(script, arguments: ["text": text], contentWorld: .page)
    }

    func focus() {
        webView.window?.makeFirstResponder(webView)
        call("window.opengrind.focus()", [:])
    }

    /// The code is the person's to type: the editor takes the keyboard once the page is ready and on screen, whichever comes
    /// last. A room calls it as it opens; nothing happens if it never shows.
    func focusWhenReady() {
        wantsFocus = true
        focusIfWanted()
    }

    /// The room no longer wants the keyboard in the editor (the board came forward, a typed reply took it).
    func cancelFocusWhenReady() { wantsFocus = false }

    /// Called when the page is ready and when the web view's box joins a window.
    fileprivate func focusIfWanted() {
        guard wantsFocus, isReady, webView.window != nil, !webView.isHiddenOrHasHiddenAncestor else { return }
        wantsFocus = false
        focus()
    }

    private func call(_ body: String, _ arguments: [String: Any]) {
        guard isReady else {
            pending.append { [weak self] in self?.call(body, arguments) }
            return
        }
        webView.callAsyncJavaScript(body, arguments: arguments, in: nil, in: .page) { result in
            if case .failure(let error) = result {
                Log.error("Editor call \(body) failed: \(error.localizedDescription)", Log.editor)
            }
        }
    }

    /// Unhooks the message handler; call when the interview is closed.
    func tearDown() {
        webView.configuration.userContentController.removeScriptMessageHandler(forName: "opengrind")
        themeObserver?.stop()
        onEvent = nil
    }

    /// Forwards script messages to a weakly held controller.
    private final class MessageProxy: NSObject, WKScriptMessageHandler {
        weak var controller: EditorController?

        func userContentController(_ userContentController: WKUserContentController, didReceive message: WKScriptMessage) {
            let body = message.body
            MainActor.assumeIsolated { controller?.receive(body) }
        }
    }
}

/// The editor's web view, whose context menu leads with the controller's own items (Go to definition and Find usages in a room with
/// a file tree). The page moves the cursor to a right-click outside the selection first, so the items act where the click was.
final class CodeWebView: WKWebView {
    var symbolItems: (() -> [NSMenuItem])?

    override func willOpenMenu(_ menu: NSMenu, with event: NSEvent) {
        super.willOpenMenu(menu, with: event)
        let items = symbolItems?() ?? []
        guard !items.isEmpty else { return }
        for (index, item) in items.enumerated() { menu.insertItem(item, at: index) }
        menu.insertItem(.separator(), at: items.count)
    }
}

/// A menu item that runs a closure.
final class ActionMenuItem: NSMenuItem {
    private let run: () -> Void

    init(_ title: String, key: String, modifiers: NSEvent.ModifierFlags, run: @escaping () -> Void) {
        self.run = run
        super.init(title: title, action: #selector(runAction), keyEquivalent: key)
        keyEquivalentModifierMask = modifiers
        target = self
    }

    required init(coder: NSCoder) { fatalError("not used") }

    @objc private func runAction() { run() }
}

/// Hosts the controller's web view in SwiftUI. Hidden rather than removed while the board's tab
/// is shown, so the page is never reloaded (docs/mac/modules/board.md).
///
/// One web view can be in two rooms' views at once: help takes the practice's editor across and gives it back, and
/// SwiftUI updates the room going away once more after it has made the room coming in. So each view holds the web view in a box of
/// its own, and only the box that has it now (`EditorController.host`, the newest) places, shows or hides it; an older box's
/// updates leave it alone.
struct EditorWebView: NSViewRepresentable {
    let controller: EditorController
    var isHidden = false
    var corners: PanelCorners = []

    func makeNSView(context: Context) -> EditorHostView {
        let host = EditorHostView()
        controller.host = host
        place(in: host)
        return host
    }

    func updateNSView(_ host: EditorHostView, context: Context) {
        if controller.host == nil { controller.host = host }
        guard controller.host === host else { return }
        place(in: host)
    }

    static func dismantleNSView(_ host: EditorHostView, coordinator: ()) {
        host.dismantled?()
    }

    private func place(in host: EditorHostView) {
        let web = controller.webView
        host.dismantled = { [weak controller, weak host] in
            if let controller, controller.host === host { controller.host = nil }
        }
        // After the update: taking the keyboard moves other views' focus, which SwiftUI mustn't see mid-update.
        host.joinedWindow = { [weak controller] in DispatchQueue.main.async { controller?.focusIfWanted() } }
        if web.superview !== host {
            web.removeFromSuperview()
            web.frame = host.bounds
            web.autoresizingMask = [.width, .height]
            host.addSubview(web)
        }
        if host.isHidden != isHidden { host.isHidden = isHidden }
        if web.isHidden != isHidden { web.isHidden = isHidden }
        web.round(corners)
        if !isHidden { DispatchQueue.main.async { [weak controller] in controller?.focusIfWanted() } }
    }
}

/// The box an `EditorWebView` keeps the editor's web view in, filled by it.
final class EditorHostView: NSView {
    var dismantled: (() -> Void)?
    /// The box is in a window now: a room waiting to give the editor the keyboard can.
    var joinedWindow: (() -> Void)?
    override var isFlipped: Bool { true }

    override func viewDidMoveToWindow() {
        super.viewDidMoveToWindow()
        if window != nil { joinedWindow?() }
    }
}
