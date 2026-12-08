import Foundation
import WebKit

/// How the colour theme reaches the pages the app builds as text and loads whole (the statement, the Learn, Build
/// and approach chapters). Such a page has an empty `<style id="og-theme">` in its head, `slot`; the theme's accent goes into it
/// when the page loads, and again, through the app's own content world (the page runs no script), when the theme changes under an
/// open page. The page's HTML does not hold the theme, so the web view can tell "a different page" from "the same page in another
/// theme" and only reloads for the first: a change of theme keeps the scroll position, a selection, a measured height.
enum PageTheme {
    static let slot = "<style id=\"og-theme\"></style>"

    /// `html` with `css` in the slot (a page with no slot comes back as it is).
    static func fill(_ html: String, css: String) -> String {
        guard let range = html.range(of: slot) else { return html }
        return html.replacingCharacters(in: range, with: "<style id=\"og-theme\">\(css)</style>")
    }

    /// The slot's content, replaced in a loaded page.
    @MainActor static func apply(css: String, to webView: WKWebView) {
        let body = "const style = document.getElementById('og-theme'); if (style) { style.textContent = css; }"
        webView.callAsyncJavaScript(body, arguments: ["css": css], in: nil, in: .defaultClient) { result in
            if case .failure(let error) = result { Log.error("Colour theme not applied to a page: \(error.localizedDescription)") }
        }
    }

    /// `color` laid `fraction` thick over `background` (a `#RRGGBB`), as an opaque `#RRGGBB`.
    static func mixed(_ color: CSSColor, over background: String, _ fraction: Double) -> String {
        guard let back = CSSColor(css: background) else { return color.hex }
        func channel(_ top: Double, _ bottom: Double) -> Int { Int(((top * fraction + bottom * (1 - fraction)) * 255).rounded()) }
        return String(format: "#%02X%02X%02X", channel(color.red, back.red), channel(color.green, back.green), channel(color.blue, back.blue))
    }

    /// `color` with another alpha, as CSS.
    static func rgba(_ color: CSSColor, _ alpha: Double) -> String {
        func channel(_ value: Double) -> Int { Int((value * 255).rounded()) }
        return "rgba(\(channel(color.red)), \(channel(color.green)), \(channel(color.blue)), \(alpha))"
    }
}

/// Keeps a web view's theme in step with the one the app wants, through loads and changes: a page that is still loading is
/// given its theme as it loads (`fill`) and checked again when it has loaded, so a change that came while it loaded isn't lost.
@MainActor
final class PageThemeFollower {
    private var applied: ColorTheme?
    private var wanted: ColorTheme?

    /// The page was loaded with `theme` in its slot.
    func loaded(with theme: ColorTheme) {
        applied = theme
        wanted = theme
    }

    /// The app wants `theme` on the page: put into the open page now, or when it has loaded.
    func follow(_ theme: ColorTheme, in webView: WKWebView, css: (ColorTheme) -> String) {
        wanted = theme
        sync(in: webView, css: css)
    }

    /// Puts the wanted theme into the page when it isn't there already and the page is up.
    func sync(in webView: WKWebView, css: (ColorTheme) -> String) {
        guard let wanted, applied != wanted, !webView.isLoading else { return }
        applied = wanted
        PageTheme.apply(css: css(wanted), to: webView)
    }
}
