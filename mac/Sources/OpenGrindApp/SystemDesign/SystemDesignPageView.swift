import AppKit
import SwiftUI
import WebKit

/// A diagram opened in a modal.
struct ExpandedFigure: Equatable, Identifiable {
    var svg: String
    var caption: String
    var id: String { svg }
}

/// A chapter page in a web view. The page stays inert like a statement's: content
/// runs no script. Scripts of ours, in the app's own content world, give each diagram an Expand
/// button and tell the app which was pressed, and switch and copy a solution's code.
struct SystemDesignPageView: NSViewRepresentable {
    let html: String
    let dark: Bool
    /// The modal's zoom: set here or by pinching, and kept in step both ways.
    var zoom: Binding<CGFloat>?
    var onExpand: (ExpandedFigure) -> Void = { _ in }
    /// A code language picked in the page, which switches every block that has it.
    var onLanguage: (String) -> Void = { _ in }
    /// The colour theme: in the page as it loads, and put into the open page when it changes (`PageTheme`).
    var theme: ColorTheme = .current

    static let codeScript = """
        document.querySelectorAll('.codeblock').forEach((block) => {
          block.querySelectorAll('.langs button').forEach((button) => {
            button.addEventListener('click', () => {
              const lang = button.dataset.lang;
              document.querySelectorAll('.codeblock').forEach((other) => {
                const lacks = other.querySelector('.lacks');
                if (!other.querySelector('pre.sol[data-lang="' + lang + '"]')) {
                  // Words as ApproachPage.lacksNote writes them.
                  const shown = other.querySelector('.langs button.on, .one');
                  if (lacks && shown) {
                    lacks.textContent = 'No ' + button.textContent + ' version; shown in ' + shown.textContent;
                    lacks.hidden = false;
                  }
                  return;
                }
                if (lacks) { lacks.hidden = true; }
                other.querySelectorAll('pre.sol, .langs button').forEach((el) => el.classList.toggle('on', el.dataset.lang === lang));
              });
              window.webkit.messageHandlers.codeLanguage.postMessage(lang);
            });
          });
          const copy = block.querySelector('.copy');
          if (!copy) { return; }
          copy.addEventListener('click', () => {
            const shown = block.querySelector('pre.sol.on');
            if (!shown) { return; }
            // A line is a span (wrapped code), so the text has its line breaks only as laid out.
            window.webkit.messageHandlers.copyCode.postMessage(shown.innerText);
            copy.textContent = 'Copied';
            setTimeout(() => { copy.textContent = 'Copy'; }, 1500);
          });
        });
        """

    static let expandScript = """
        document.querySelectorAll('figure').forEach((figure) => {
          const svg = figure.querySelector('svg.sd');
          if (!svg) { return; }
          const button = document.createElement('button');
          button.className = 'expand';
          button.textContent = 'Expand';
          button.addEventListener('click', () => {
            const caption = figure.querySelector('figcaption');
            window.webkit.messageHandlers.expandFigure.postMessage({ svg: svg.outerHTML, caption: caption ? caption.textContent : '' });
          });
          figure.appendChild(button);
        });
        """

    func makeCoordinator() -> Coordinator { Coordinator() }

    func makeNSView(context: Context) -> WKWebView {
        let configuration = WKWebViewConfiguration()
        configuration.websiteDataStore = .nonPersistent()
        configuration.defaultWebpagePreferences.allowsContentJavaScript = false
        let controller = WKUserContentController()
        ScrollBars.addWebThumbs(to: controller)
        controller.addUserScript(WKUserScript(source: Self.expandScript, injectionTime: .atDocumentEnd, forMainFrameOnly: true, in: .defaultClient))
        controller.addUserScript(WKUserScript(source: Self.codeScript, injectionTime: .atDocumentEnd, forMainFrameOnly: true, in: .defaultClient))
        for name in ["expandFigure", "codeLanguage", "copyCode"] {
            controller.add(context.coordinator.proxy, contentWorld: .defaultClient, name: name)
        }
        configuration.userContentController = controller
        let web = WKWebView(frame: .zero, configuration: configuration)
        web.navigationDelegate = context.coordinator
        web.allowsMagnification = zoom != nil
        if zoom != nil { context.coordinator.watch(web) }
        context.coordinator.zoom = zoom
        web.allowsLinkPreview = false
        web.underPageBackgroundColor = .clear
        web.setValue(false, forKey: "drawsBackground")
        web.setAccessibilityLabel("System Design page")
        if AppModel.current?.options.snapshotDirectory != nil,
           web.responds(to: NSSelectorFromString("_setWindowOcclusionDetectionEnabled:")) {
            web.setValue(false, forKey: "windowOcclusionDetectionEnabled")
        }
        context.coordinator.onExpand = onExpand
        context.coordinator.onLanguage = onLanguage
        context.coordinator.load(html, theme: theme, into: web)
        web.appearance = NSAppearance(named: dark ? .darkAqua : .aqua)
        return web
    }

    func updateNSView(_ web: WKWebView, context: Context) {
        context.coordinator.onExpand = onExpand
        context.coordinator.onLanguage = onLanguage
        context.coordinator.zoom = zoom
        if let wanted = zoom?.wrappedValue, abs(web.magnification - wanted) > 0.001 {
            web.setMagnification(wanted, centeredAt: CGPoint(x: web.bounds.midX, y: web.bounds.midY))
        }
        let appearance: NSAppearance.Name = dark ? .darkAqua : .aqua
        if web.appearance?.name != appearance { web.appearance = NSAppearance(named: appearance) }
        context.coordinator.load(html, theme: theme, into: web)
    }

    static func dismantleNSView(_ web: WKWebView, coordinator: Coordinator) {
        web.configuration.userContentController.removeAllScriptMessageHandlers(from: .defaultClient)
        web.navigationDelegate = nil
    }

    @MainActor
    final class Coordinator: NSObject, WKNavigationDelegate {
        var onExpand: (ExpandedFigure) -> Void = { _ in }
        var onLanguage: (String) -> Void = { _ in }
        let proxy = Proxy()
        let follower = PageThemeFollower()
        var zoom: Binding<CGFloat>?
        private var loaded: String?
        private var watching: NSKeyValueObservation?

        func watch(_ web: WKWebView) {
            watching = web.observe(\.magnification) { [weak self] web, _ in
                MainActor.assumeIsolated {
                    let now = web.magnification
                    if let zoom = self?.zoom, abs(zoom.wrappedValue - now) > 0.001 { zoom.wrappedValue = now }
                }
            }
        }

        override init() {
            super.init()
            proxy.owner = self
        }

        /// The page in `theme`. The same page (`html` holds no theme) in another theme is not reloaded: its slot is filled again.
        func load(_ html: String, theme: ColorTheme, into web: WKWebView) {
            guard html != loaded else {
                follower.follow(theme, in: web, css: SystemDesignChapter.themeCSS(for:))
                return
            }
            loaded = html
            follower.loaded(with: theme)
            web.loadHTMLString(PageTheme.fill(html, css: SystemDesignChapter.themeCSS(for: theme)), baseURL: nil)
        }

        func webView(_ webView: WKWebView, didFinish navigation: WKNavigation!) {
            follower.sync(in: webView, css: SystemDesignChapter.themeCSS(for:))
        }

        /// Only the page's own load: a link or a dropped file goes nowhere.
        func webView(_ webView: WKWebView, decidePolicyFor action: WKNavigationAction,
                     decisionHandler: @escaping @MainActor (WKNavigationActionPolicy) -> Void) {
            let own = action.navigationType == .other && (action.request.url == nil || action.request.url?.absoluteString == "about:blank")
            decisionHandler(own ? .allow : .cancel)
        }
    }

    /// The content controller retains its handler; this holds the coordinator weakly.
    final class Proxy: NSObject, WKScriptMessageHandler {
        weak var owner: Coordinator?
        func userContentController(_ controller: WKUserContentController, didReceive message: WKScriptMessage) {
            switch message.name {
            case "codeLanguage":
                if let language = message.body as? String { owner?.onLanguage(language) }
            case "copyCode":
                guard let code = message.body as? String else { return }
                NSPasteboard.general.clearContents()
                NSPasteboard.general.setString(code, forType: .string)
            default:
                guard let body = message.body as? [String: Any], let svg = body["svg"] as? String else { return }
                owner?.onExpand(ExpandedFigure(svg: svg, caption: body["caption"] as? String ?? ""))
            }
        }
    }
}

/// The diagram in a modal over the dimmed app: scaled to fit, with − and + (or pinch), and a press
/// on the percentage to fit it again. Esc or a click outside closes it.
struct ExpandedFigureView: View {
    let figure: ExpandedFigure
    let close: () -> Void
    @Environment(\.colorScheme) private var colorScheme
    @State private var zoom: CGFloat = 1

    private func change(by factor: CGFloat) { zoom = min(max(zoom * factor, 0.5), 5) }

    var body: some View {
        ZStack {
            Color.black.opacity(0.45)
                .contentShape(Rectangle())
                .onTapGesture(perform: close)
            VStack(spacing: 0) {
                HStack(spacing: 6) {
                    Text(figure.caption).font(.ui(13, .semibold)).foregroundStyle(Palette.label).lineLimit(1)
                    Spacer(minLength: 16)
                    IconButton(systemImage: "minus", label: "Zoom out", help: "Zoom out (⌘−)") { change(by: 1 / 1.25) }
                        .keyboardShortcut("-", modifiers: .command)
                    Button { zoom = 1 } label: {
                        Text("\(Int((zoom * 100).rounded()))%")
                            .font(.ui(12, .medium))
                            .monospacedDigit()
                            .foregroundStyle(Palette.label2)
                            .frame(width: 44)
                    }
                    .buttonStyle(.plain)
                    .keyboardShortcut("0", modifiers: .command)
                    .help("Fit (⌘0)")
                    IconButton(systemImage: "plus", label: "Zoom in", help: "Zoom in (⌘+)") { change(by: 1.25) }
                        .keyboardShortcut("=", modifiers: .command)
                    IconButton(systemImage: "xmark", label: "Close", help: "Close (Esc)", action: close)
                        .keyboardShortcut(.cancelAction)
                        .padding(.leading, 8)
                }
                .padding(.leading, 18)
                .padding(.trailing, 10)
                .frame(height: 46)
                Hairline()
                SystemDesignPageView(html: SystemDesignChapter.figurePage(figure.svg), dark: colorScheme == .dark, zoom: $zoom)
                    .frame(maxWidth: .infinity, maxHeight: .infinity)
            }
            .panel()
            .padding(.horizontal, 56)
            .padding(.vertical, 44)
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
    }
}
