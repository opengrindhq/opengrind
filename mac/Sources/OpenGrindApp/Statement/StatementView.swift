import AppKit
import OpenGrindCore
import SwiftUI
import WebKit

/// The problem statement drawn by `StatementHTML` in a small web view: the room's statement
/// panel (the page scrolls itself), the setup's peek and the dossier sheet (sized to its
/// content inside their own scroll).
struct StatementView: View {
    let content: StatementContent
    var style: StatementHTML.Style = .inline
    /// Runs once the page has loaded (or failed to): a place keeps its loading state up until then.
    var onDrawn: (() -> Void)?
    /// The size the place sets: `reading` in a room with no editor, the dossier sheet and the question page (`statementSize`).
    @Environment(\.statementSize) private var size
    @Environment(\.colorScheme) private var colorScheme
    @State private var measuredHeight: CGFloat = 0
    /// The page last drawn. Another statement can make the same page (the same words, a line's end fewer), which isn't loaded again:
    /// that statement is drawn already.
    @State private var drawnPage: String?

    var body: some View {
        let page = StatementHTML.page(content, style: style, size: size)
        web(page, onDrawn: onDrawn.map { report in { drawnPage = page; report() } })
            .onChange(of: content) { if drawnPage == page { onDrawn?() } }
    }

    @ViewBuilder private func web(_ page: String, onDrawn: (() -> Void)?) -> some View {
        // Read here, so this view is redrawn when the colour theme changes; the web view puts it into the open page.
        let theme = ColorTheme.current
        switch style {
        case .pane:
            StatementWebView(html: page, dark: colorScheme == .dark, fitsContent: false, height: .constant(0), theme: theme, onDrawn: onDrawn)
        case .inline:
            StatementWebView(html: page, dark: colorScheme == .dark, fitsContent: true, height: $measuredHeight, theme: theme, onDrawn: onDrawn)
                .frame(height: measuredHeight > 0 ? measuredHeight : estimatedHeight)
        }
    }

    /// Until the page has measured itself: roughly a line per 70 characters and a figure's
    /// height, so the first frame is close and the card doesn't jump far.
    private var estimatedHeight: CGFloat {
        let lines = CGFloat(content.markdown.count) / 70 + CGFloat(content.examples.count * 5 + content.constraints.count)
        return lines * 22 + CGFloat(content.figures.count) * 230 + 20
    }
}

extension EnvironmentValues {
    /// How large the statements below read. Regular unless a place sets it: the coding rooms never do.
    @Entry var statementSize: StatementHTML.Size = .regular
}

/// `WKWebView` that, when its page fits its content, hands scroll-wheel events to the scroll
/// view around it instead of swallowing them.
final class StatementWKWebView: WKWebView {
    var passesScrollWheel = false

    override func scrollWheel(with event: NSEvent) {
        if passesScrollWheel, let next = nextResponder {
            next.scrollWheel(with: event)
        } else {
            super.scrollWheel(with: event)
        }
    }
}

struct StatementWebView: NSViewRepresentable {
    let html: String
    let dark: Bool
    let fitsContent: Bool
    @Binding var height: CGFloat
    /// The colour theme: in the page as it loads, and put into the open page when it changes (`PageTheme`).
    var theme: ColorTheme = .current
    /// Runs when the page has loaded, or failed to (`StatementView.onDrawn`).
    var onDrawn: (() -> Void)?

    /// One store for every statement page and nothing written to disk.
    @MainActor static let dataStore = WKWebsiteDataStore.nonPersistent()

    /// Measures the page and reports its height. Runs in the app's own content world, which
    /// the page's CSP and the web view's no-JavaScript setting don't reach; the page itself
    /// runs no script.
    static let measureScript = """
        (() => {
          const doc = document.getElementById('doc');
          if (!doc) { return; }
          const post = () => window.webkit.messageHandlers.statementHeight.postMessage(Math.ceil(doc.getBoundingClientRect().height));
          new ResizeObserver(post).observe(doc);
          post();
        })();
        """

    func makeCoordinator() -> Coordinator { Coordinator(height: $height, onDrawn: onDrawn) }

    func makeNSView(context: Context) -> StatementWKWebView {
        let configuration = WKWebViewConfiguration()
        configuration.websiteDataStore = Self.dataStore
        configuration.defaultWebpagePreferences.allowsContentJavaScript = false
        configuration.preferences.javaScriptCanOpenWindowsAutomatically = false
        configuration.preferences.isElementFullscreenEnabled = false
        let controller = WKUserContentController()
        ScrollBars.addWebThumbs(to: controller)
        if fitsContent {
            controller.addUserScript(WKUserScript(
                source: Self.measureScript, injectionTime: .atDocumentEnd, forMainFrameOnly: true, in: .defaultClient))
            controller.add(context.coordinator.proxy, contentWorld: .defaultClient, name: "statementHeight")
        }
        configuration.userContentController = controller

        let webView = StatementWKWebView(frame: .zero, configuration: configuration)
        webView.passesScrollWheel = fitsContent
        webView.navigationDelegate = context.coordinator
        webView.allowsMagnification = false
        webView.allowsBackForwardNavigationGestures = false
        webView.allowsLinkPreview = false
        // The panel or card behind shows through until (and wherever) the page draws nothing.
        webView.underPageBackgroundColor = .clear
        webView.setValue(false, forKey: "drawsBackground")
        webView.setAccessibilityLabel("Problem statement")
        // As the editor does for `--snapshots`: an occluded page in a background window stops
        // laying out, and the tour's pictures would catch it half drawn.
        if AppModel.current?.options.snapshotDirectory != nil,
           webView.responds(to: NSSelectorFromString("_setWindowOcclusionDetectionEnabled:")) {
            webView.setValue(false, forKey: "windowOcclusionDetectionEnabled")
        }
        context.coordinator.load(html, theme: theme, into: webView)
        webView.appearance = NSAppearance(named: dark ? .darkAqua : .aqua)
        return webView
    }

    func updateNSView(_ webView: StatementWKWebView, context: Context) {
        context.coordinator.height = $height
        context.coordinator.onDrawn = onDrawn
        // The page follows `prefers-color-scheme`, which WebKit reads from the view's
        // appearance: set it from SwiftUI's scheme so it switches in the same frame as the
        // panels around it, without reloading (or losing the scroll position).
        let appearance: NSAppearance.Name = dark ? .darkAqua : .aqua
        if webView.appearance?.name != appearance { webView.appearance = NSAppearance(named: appearance) }
        if context.coordinator.loadedHTML != html {
            context.coordinator.load(html, theme: theme, into: webView)
        } else {
            context.coordinator.follower.follow(theme, in: webView, css: StatementHTML.themeCSS(for:))
        }
    }

    static func dismantleNSView(_ webView: StatementWKWebView, coordinator: Coordinator) {
        webView.configuration.userContentController.removeAllScriptMessageHandlers()
        webView.navigationDelegate = nil
    }

    @MainActor
    final class Coordinator: NSObject, WKNavigationDelegate {
        var height: Binding<CGFloat>
        var onDrawn: (() -> Void)?
        private(set) var loadedHTML: String?
        let proxy = MessageProxy()
        let follower = PageThemeFollower()
        private var started: Date?

        init(height: Binding<CGFloat>, onDrawn: (() -> Void)?) {
            self.height = height
            self.onDrawn = onDrawn
            super.init()
            proxy.coordinator = self
        }

        /// The page, in `theme` (`PageTheme`). A page is the same page in another theme: only its slot is filled again.
        func load(_ html: String, theme: ColorTheme, into webView: WKWebView) {
            loadedHTML = html
            started = Date()
            follower.loaded(with: theme)
            webView.loadHTMLString(PageTheme.fill(html, css: StatementHTML.themeCSS(for: theme)), baseURL: nil)
        }

        func receive(_ body: Any) {
            guard let value = (body as? NSNumber)?.doubleValue, value.isFinite, value > 0 else { return }
            let new = CGFloat(value)
            if abs(height.wrappedValue - new) > 0.5 { height.wrappedValue = new }
        }

        /// Only the page's own load is allowed. A link opens in the browser when it is a web or
        /// mail link and does nothing otherwise; anything else (a file dropped on the view, a
        /// redirect) is refused.
        func webView(_ webView: WKWebView, decidePolicyFor action: WKNavigationAction,
                     decisionHandler: @escaping @MainActor (WKNavigationActionPolicy) -> Void) {
            let url = action.request.url
            if action.navigationType == .linkActivated {
                if let url, let scheme = url.scheme?.lowercased(), ["http", "https", "mailto"].contains(scheme) {
                    NSWorkspace.shared.open(url)
                }
                decisionHandler(.cancel)
                return
            }
            let ownPage = action.navigationType == .other && (url == nil || url?.absoluteString == "about:blank")
            decisionHandler(ownPage && action.targetFrame?.isMainFrame == true ? .allow : .cancel)
        }

        func webView(_ webView: WKWebView, didFinish navigation: WKNavigation!) {
            if let started {
                Log.notice("Statement page drawn in \(Int(Date().timeIntervalSince(started) * 1000)) ms")
                self.started = nil
            }
            follower.sync(in: webView, css: StatementHTML.themeCSS(for:))
            onDrawn?()
        }

        func webView(_ webView: WKWebView, didFail navigation: WKNavigation!, withError error: Error) { failed(error) }

        func webView(_ webView: WKWebView, didFailProvisionalNavigation navigation: WKNavigation!, withError error: Error) { failed(error) }

        /// A load that didn't finish. One replaced by the next page's load (cancelled) is no failure: that page reports in its turn.
        private func failed(_ error: Error) {
            if (error as NSError).code == NSURLErrorCancelled { return }
            Log.error("Statement page didn't load: \(error.localizedDescription)")
            onDrawn?()
        }

        func webViewWebContentProcessDidTerminate(_ webView: WKWebView) {
            guard let html = loadedHTML else { return }
            Log.error("Statement page's web process ended; reloading")
            load(html, theme: .current, into: webView)
        }
    }

    /// The content controller retains its handlers; the proxy holds the coordinator weakly so
    /// the web view and the coordinator don't keep each other alive.
    final class MessageProxy: NSObject, WKScriptMessageHandler {
        weak var coordinator: Coordinator?

        func userContentController(_ controller: WKUserContentController, didReceive message: WKScriptMessage) {
            let body = message.body
            MainActor.assumeIsolated { coordinator?.receive(body) }
        }
    }
}
