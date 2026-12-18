import AppKit
import SwiftUI
import WebKit

/// A diagram opened in a modal.
struct ExpandedFigure: Equatable, Identifiable {
    var svg: String
    var caption: String
    var id: String { svg }
}

/// Where a step starts on a page that shows them all: the `index`th element the CSS `selector` finds.
struct PageSection: Equatable, Codable {
    var selector: String
    var index: Int
}

/// Where the page of every step has been scrolled to: how far down it is, from 0 to 1, and the step read now, an index into its sections.
struct PageScroll: Equatable {
    var fraction: Double
    var section: Int
}

/// A press of a step to go to on the page of them all; a new one each press, so the same step can be gone to twice.
struct SectionJump: Equatable {
    var section: Int
    var id = UUID()
}

/// A chapter page in a web view. The page stays inert like a statement's: content
/// runs no script. Scripts of ours, in the app's own content world, give each diagram an Expand
/// button and tell the app which was pressed, and switch and copy a solution's code.
struct SystemDesignPageView: NSViewRepresentable {
    /// A step taken in an expanded figure: userInfo id (the drawing's data-expanded) and at.
    static let figureStepped = Notification.Name("OpenGrindFigureStepped")
    let html: String
    let dark: Bool
    /// Expand's page: its drawing zooms and pans in the page (zoom.js), which tells this what it shows.
    var zoom: FigureZoom?
    var onExpand: (ExpandedFigure) -> Void = { _ in }
    /// A code language picked in the page, which switches every block that has it.
    var onLanguage: (String) -> Void = { _ in }
    /// The colour theme: in the page as it loads, and put into the open page when it changes (`PageTheme`).
    var theme: ColorTheme = .current
    /// Where each step starts, on a page of them all; with any, the page says where it has been scrolled to (`onScroll`).
    var sections: [PageSection] = []
    var onScroll: (PageScroll) -> Void = { _ in }
    /// Scrolls to a step's section.
    var jump: SectionJump?
    /// Takes the keyboard as each page loads, so ↑ and ↓ scroll it without a click first (the solution reader's).
    var takesFocus = false

    /// Puts the keyboard in the page's own scroller: `#doc` scrolls, not the document, so a page whose body has the focus moves only
    /// once a click has picked the scroller. Left alone when something in the page already has it.
    static let focusScript = """
        (() => {
          const doc = document.getElementById('doc');
          if (!doc) { return; }
          if (!doc.hasAttribute('tabindex')) {
            doc.setAttribute('tabindex', '-1');
            doc.style.outline = 'none';
          }
          const now = document.activeElement;
          if (!now || now === document.body || now === document.documentElement) { doc.focus({ preventScroll: true }); }
        })();
        """

    /// Follows the scroll of a page of every step: how far down it is and which step's section is at the top, said only when either
    /// changes. `ogFollow` is given the sections once the page has loaded; `ogGo` scrolls to one.
    static let followScript = """
        (() => {
          let sections = [];
          let said = '';
          // The page scrolls in its main column where it has one, else as a whole.
          const scroller = () => {
            const doc = document.getElementById('doc');
            return doc && doc.scrollHeight > doc.clientHeight + 1 ? doc : (document.scrollingElement || document.documentElement);
          };
          const report = () => {
            if (sections.length === 0) { return; }
            const page = scroller();
            const room = page.scrollHeight - page.clientHeight;
            const fraction = room > 0 ? Math.min(1, Math.max(0, page.scrollTop / room)) : 1;
            const top = page.id === 'doc' ? page.getBoundingClientRect().top : 0;
            const line = top + Math.min(140, page.clientHeight / 3);
            let section = 0;
            sections.forEach((element, index) => { if (element && element.getBoundingClientRect().top <= line) { section = index; } });
            // At the foot the last step is the one read, even when it is too short to reach the top.
            if (room > 0 && page.scrollTop >= room - 2) { section = sections.length - 1; }
            const now = fraction.toFixed(3) + '/' + section;
            if (now === said) { return; }
            said = now;
            window.webkit.messageHandlers.pageScroll.postMessage({ fraction: fraction, section: section });
          };
          window.ogFollow = (wanted) => {
            sections = wanted.map((one) => document.querySelectorAll(one.selector)[one.index] || null);
            said = '';
            report();
          };
          window.ogScrollTo = (fraction) => {
            const page = scroller();
            page.scrollTop = (page.scrollHeight - page.clientHeight) * fraction;
          };
          window.ogGo = (index) => {
            const element = sections[index];
            if (element) { element.scrollIntoView({ block: 'start', behavior: 'smooth' }); }
          };
          // A scroll anywhere: the main column's doesn't bubble, so it is caught on its way down.
          document.addEventListener('scroll', report, { capture: true, passive: true });
          window.addEventListener('resize', report);
        })();
        """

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
          const caption = figure.querySelector('figcaption'), words = caption ? caption.textContent : '';
          const button = document.createElement('button');
          button.className = 'expand';
          button.textContent = 'Expand';
          // The drawing as it is now: a stepped picture at the step it shows (story.js keeps it on the drawing, data-at).
          const expand = () => {
            // An id Expand's page sends back with each step taken there, so this drawing follows (story.js, ogFigureStep).
            if (!svg.hasAttribute('data-expanded')) { svg.setAttribute('data-expanded', 'f' + Math.random().toString(36).slice(2, 10)); }
            window.webkit.messageHandlers.expandFigure.postMessage({ svg: svg.outerHTML, caption: words });
          };
          button.addEventListener('click', expand);
          // A click on the drawing opens it too; not one that ends a drag or a selection.
          svg.style.cursor = 'zoom-in';
          let at = null;
          svg.addEventListener('pointerdown', (e) => { at = e.button === 0 ? [e.clientX, e.clientY] : null; });
          svg.addEventListener('click', (e) => {
            const still = at && Math.hypot(e.clientX - at[0], e.clientY - at[1]) < 5;
            at = null;
            const selection = window.getSelection();
            if (!still || (selection && !selection.isCollapsed)) { return; }
            expand();
          });
          // Off the drawing: at the end of its caption, or on a line of its own under it.
          if (caption) { caption.appendChild(button); return; }
          const row = document.createElement('div');
          row.className = 'expand-row';
          row.appendChild(button);
          figure.appendChild(row);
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
        controller.addUserScript(WKUserScript(source: Self.followScript, injectionTime: .atDocumentEnd, forMainFrameOnly: true, in: .defaultClient))
        // A story's page: the map at its stage, Think first, staged pictures. It does nothing on any other page.
        controller.addUserScript(WKUserScript(source: SystemDesignStoryPage.script, injectionTime: .atDocumentEnd, forMainFrameOnly: true, in: .defaultClient))
        if zoom != nil {
            controller.addUserScript(WKUserScript(source: SystemDesignStoryPage.zoomScript, injectionTime: .atDocumentEnd, forMainFrameOnly: true, in: .defaultClient))
        }
        for name in ["expandFigure", "codeLanguage", "copyCode", "pageScroll", "figureStep", "figureZoom"] {
            controller.add(context.coordinator.proxy, contentWorld: .defaultClient, name: name)
        }
        configuration.userContentController = controller
        let web = WKWebView(frame: .zero, configuration: configuration)
        web.navigationDelegate = context.coordinator
        // A pinch reaches the page (zoom.js), which zooms the drawing alone; the page itself never magnifies.
        web.allowsMagnification = false
        context.coordinator.zoom = zoom
        zoom?.web = web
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
        context.coordinator.onScroll = onScroll
        context.coordinator.sections = sections
        context.coordinator.jumped = jump
        context.coordinator.takesFocus = takesFocus
        context.coordinator.followSteps(in: web)
        context.coordinator.load(html, theme: theme, into: web)
        web.appearance = NSAppearance(named: dark ? .darkAqua : .aqua)
        return web
    }

    func updateNSView(_ web: WKWebView, context: Context) {
        context.coordinator.onExpand = onExpand
        context.coordinator.onLanguage = onLanguage
        context.coordinator.onScroll = onScroll
        context.coordinator.zoom = zoom
        context.coordinator.takesFocus = takesFocus
        // Back from a figure, or anything else that left the window with no focus: the page takes it again.
        if takesFocus, let window = web.window, window.firstResponder == nil || window.firstResponder === window {
            context.coordinator.focus(web)
        }
        let appearance: NSAppearance.Name = dark ? .darkAqua : .aqua
        if web.appearance?.name != appearance { web.appearance = NSAppearance(named: appearance) }
        if context.coordinator.sections != sections {
            context.coordinator.sections = sections
            context.coordinator.follow(in: web)
        }
        context.coordinator.load(html, theme: theme, into: web)
        if let jump, jump != context.coordinator.jumped {
            context.coordinator.jumped = jump
            web.evaluateJavaScript("ogGo(\(jump.section))", in: nil, in: .defaultClient)
        }
    }

    static func dismantleNSView(_ web: WKWebView, coordinator: Coordinator) {
        coordinator.giveBackFocus()
        coordinator.stopFollowingSteps()
        web.configuration.userContentController.removeAllScriptMessageHandlers(from: .defaultClient)
        web.navigationDelegate = nil
    }

    @MainActor
    final class Coordinator: NSObject, WKNavigationDelegate {
        var onExpand: (ExpandedFigure) -> Void = { _ in }
        var onLanguage: (String) -> Void = { _ in }
        var onScroll: (PageScroll) -> Void = { _ in }
        var sections: [PageSection] = []
        var jumped: SectionJump?
        var takesFocus = false
        private var stepping: NSObjectProtocol?
        /// What had the keyboard before the page took it (a practice room's editor under the reader), given it back as the page goes.
        private weak var before: NSResponder?
        private weak var window: NSWindow?
        let proxy = Proxy()
        let follower = PageThemeFollower()
        var zoom: FigureZoom?
        private var loaded: String?

        override init() {
            super.init()
            proxy.owner = self
        }

        /// A step taken in an expanded figure reaches every page; only the page whose drawing it is moves it (story.js, ogFigureStep).
        func followSteps(in web: WKWebView) {
            stepping = NotificationCenter.default.addObserver(forName: SystemDesignPageView.figureStepped, object: nil, queue: .main) { [weak web] note in
                guard let id = note.userInfo?["id"] as? String, let at = note.userInfo?["at"] as? Int else { return }
                MainActor.assumeIsolated {
                    web?.evaluateJavaScript("ogFigureStep('\(id)', \(at))", in: nil, in: .defaultClient)
                }
            }
        }

        func stopFollowingSteps() {
            if let stepping { NotificationCenter.default.removeObserver(stepping) }
            stepping = nil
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
            follow(in: webView)
            if takesFocus { focus(webView) }
            zoom?.loaded()
        }

        func giveBackFocus() {
            guard let window, let before, let view = before as? NSView, view.window === window else { return }
            window.makeFirstResponder(view)
        }

        /// The keyboard to the page and, in it, to its scroller.
        func focus(_ web: WKWebView) {
            guard let window = web.window else { return }
            if window.firstResponder !== web {
                if self.window == nil, let now = window.firstResponder, now !== window {
                    before = now
                }
                self.window = window
                window.makeFirstResponder(web)
            }
            web.evaluateJavaScript(SystemDesignPageView.focusScript, in: nil, in: .defaultClient)
        }

        /// Gives the page its sections to follow; none, for a page of one step, and it says nothing.
        func follow(in web: WKWebView) {
            guard let data = try? JSONEncoder().encode(sections), let json = String(data: data, encoding: .utf8) else { return }
            web.evaluateJavaScript("ogFollow(\(json))", in: nil, in: .defaultClient)
            // A tour's page of every step, part way down.
            if !sections.isEmpty, let fraction = QuestionTabRequest.shared.scrollsAllTo {
                web.evaluateJavaScript("ogScrollTo(\(fraction))", in: nil, in: .defaultClient)
            }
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
            case "pageScroll":
                guard let body = message.body as? [String: Any], let fraction = (body["fraction"] as? NSNumber)?.doubleValue,
                      let section = (body["section"] as? NSNumber)?.intValue else { return }
                owner?.onScroll(PageScroll(fraction: fraction, section: section))
            case "figureStep":
                // Only an id expandScript made goes into the pages' script.
                guard let body = message.body as? [String: Any], let id = body["id"] as? String, let at = (body["at"] as? NSNumber)?.intValue,
                      id.range(of: #"^f[a-z0-9]{1,16}$"#, options: .regularExpression) != nil else { return }
                NotificationCenter.default.post(name: SystemDesignPageView.figureStepped, object: nil, userInfo: ["id": id, "at": at])
            case "figureZoom":
                guard let body = message.body as? [String: Any] else { return }
                owner?.zoom?.heard(body)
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

/// What Expand's drawing shows, as its page (zoom.js) tells it, and the way to zoom it from the modal's buttons, its keys and the View
/// menu. The page answers the keys itself while it has the keyboard; `key` then leaves them to it, so a key never zooms twice.
@MainActor @Observable
final class FigureZoom {
    /// The open modal's, for the View menu: one modal at a time is open.
    @MainActor @Observable
    final class Open {
        static let shared = Open()
        var zoom: FigureZoom?
    }

    enum Step: String { case zoomIn = "in", zoomOut = "out", actual, fit }

    private(set) var percent = 100
    private(set) var fitted = true
    private(set) var canZoomIn = true
    private(set) var canZoomOut = true
    /// The app's Reduce animations: steps jump instead of easing.
    var reduceMotion = false {
        didSet { if reduceMotion != oldValue { tellMotion() } }
    }
    @ObservationIgnored weak var web: WKWebView?

    func go(_ step: Step) {
        web?.evaluateJavaScript("window.ogFigureZoom && window.ogFigureZoom('\(step.rawValue)')", in: nil, in: .defaultClient)
    }

    /// A key the app caught: nothing while the page has the keyboard, which has answered it. A View menu item chosen with the mouse,
    /// or from the keyboard's menu navigation or VoiceOver (no ⌘ held), always zooms: the page saw no zoom key.
    func key(_ step: Step) {
        if let event = NSApp.currentEvent, event.type == .keyDown, event.modifierFlags.contains(.command),
           let web, let responder = web.window?.firstResponder as? NSView,
           responder === web || responder.isDescendant(of: web) { return }
        go(step)
    }

    func loaded() { tellMotion() }

    func heard(_ body: [String: Any]) {
        if let value = (body["percent"] as? NSNumber)?.intValue { percent = value }
        if let value = body["fitted"] as? Bool { fitted = value }
        if let value = body["canIn"] as? Bool { canZoomIn = value }
        if let value = body["canOut"] as? Bool { canZoomOut = value }
    }

    private func tellMotion() {
        web?.evaluateJavaScript("if (window.ogFigureZoom) { window.ogFigureZoom.reduceMotion = \(reduceMotion); }", in: nil, in: .defaultClient)
    }
}

/// The diagram in a modal over the dimmed app, fitted to it. − and + (or ⌘− and ⌘+, a pinch, ⌘ with the wheel) zoom it, the
/// percentage (⌘0) shows it at 100%, Fit (⇧1) fits it again: the whiteboard's keys. A drag or the wheel pans it, a double-click zooms
/// in there. Esc or a click outside closes it.
struct ExpandedFigureView: View {
    let figure: ExpandedFigure
    let close: () -> Void
    @Environment(\.colorScheme) private var colorScheme
    @Environment(\.reducesMotion) private var reduceMotion
    @State private var zoom = FigureZoom()

    var body: some View {
        ZStack {
            Color.black.opacity(0.45)
                .contentShape(Rectangle())
                .onTapGesture(perform: close)
            VStack(spacing: 0) {
                HStack(spacing: 6) {
                    Text(figure.caption).font(.ui(13, .semibold)).foregroundStyle(Palette.label).lineLimit(1)
                    Spacer(minLength: 16)
                    FigureZoomControls(zoom: zoom)
                    IconButton(systemImage: "xmark", label: "Close", help: "Close (Esc)", action: close)
                        .keyboardShortcut(.cancelAction)
                        .padding(.leading, 8)
                }
                .padding(.leading, 18)
                .padding(.trailing, 10)
                .frame(height: 46)
                Hairline()
                SystemDesignPageView(html: SystemDesignChapter.figurePage(figure.svg), dark: colorScheme == .dark, zoom: zoom, takesFocus: true)
                    .frame(maxWidth: .infinity, maxHeight: .infinity)
            }
            .panel()
            .padding(.horizontal, 56)
            .padding(.vertical, 44)
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
        .background { zoomKeys }
        .onAppear {
            zoom.reduceMotion = reduceMotion
            FigureZoom.Open.shared.zoom = zoom
        }
        .onChange(of: reduceMotion) { _, now in zoom.reduceMotion = now }
        .onDisappear { if FigureZoom.Open.shared.zoom === zoom { FigureZoom.Open.shared.zoom = nil } }
    }

    /// The keys the View menu doesn't carry: ⌘+ beside its ⌘=.
    private var zoomKeys: some View {
        ZStack {
            Button("Zoom in") { zoom.key(.zoomIn) }.keyboardShortcut("+", modifiers: .command)
            // ⌘+ typed as ⌘⇧=, which the shortcut above doesn't match.
            Button("Zoom in") { zoom.key(.zoomIn) }.keyboardShortcut("=", modifiers: [.command, .shift])
        }
        .opacity(0)
        .allowsHitTesting(false)
        .accessibilityHidden(true)
    }
}

/// − the percentage + as one group, as the whiteboard's zoom, and Fit after it.
struct FigureZoomControls: View {
    let zoom: FigureZoom

    var body: some View {
        HStack(spacing: 6) {
            HStack(spacing: 0) {
                IconButton(systemImage: "minus", label: "Zoom out", help: "Zoom out (⌘−)", size: 26, iconSize: 12) { zoom.go(.zoomOut) }
                    .disabled(!zoom.canZoomOut)
                    .opacity(zoom.canZoomOut ? 1 : 0.4)
                Button { zoom.go(.actual) } label: {
                    Text("\(zoom.percent)%")
                        .font(.ui(12, .medium))
                        .monospacedDigit()
                        .foregroundStyle(Palette.label2)
                        .frame(width: 46, height: 26)
                        .contentShape(Rectangle())
                }
                .buttonStyle(.plain)
                .help("Actual size, 100% (⌘0)")
                .accessibilityLabel("Zoom \(zoom.percent) percent. Actual size")
                IconButton(systemImage: "plus", label: "Zoom in", help: "Zoom in (⌘+)", size: 26, iconSize: 12) { zoom.go(.zoomIn) }
                    .disabled(!zoom.canZoomIn)
                    .opacity(zoom.canZoomIn ? 1 : 0.4)
            }
            .padding(.horizontal, 2)
            .background(RoundedRectangle(cornerRadius: 8).fill(Palette.fill))
            Button { zoom.go(.fit) } label: {
                Text("Fit")
                    .font(.ui(12, .medium))
                    .foregroundStyle(zoom.fitted ? Palette.label3 : Palette.label2)
                    .frame(height: 26)
                    .padding(.horizontal, 10)
                    .background(RoundedRectangle(cornerRadius: 8).fill(Palette.fill))
                    .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .disabled(zoom.fitted)
            .help("Zoom to fit (⇧1)")
        }
    }
}
