import AppKit
import Foundation
import WebKit

/// Scroll bars that stay out of the way: overlay scrollers in every native scroll area, thin
/// fading thumbs in every web view, unless the person asked macOS to always show scroll bars
/// (docs/mac/ui.md § Scroll bars).
///
/// With "Show scroll bars: Automatically based on mouse or trackpad" (the default) macOS
/// draws permanent, wide legacy scroll bars whenever a mouse is connected. OpenGrind then
/// behaves as with a trackpad. "Always" is respected everywhere; "When scrolling" already
/// gives overlay scrollers.
enum ScrollBars {
    /// macOS's "Show scroll bars" setting, as `AppleShowScrollBars` stores it.
    enum Setting: Equatable {
        case automatic
        case whenScrolling
        case always

        /// The key is absent until the person changes the setting, and absent means Automatic.
        /// A value AppKit doesn't define is read as Automatic too, as AppKit does.
        init(_ stored: String?) {
            switch stored {
            case "Always": self = .always
            case "WhenScrolling": self = .whenScrolling
            default: self = .automatic
            }
        }

        /// Whether the app replaces this setting with "When scrolling" for itself. Only
        /// Automatic: "Always" is a choice to keep, and "When scrolling" is already overlay.
        var overridesNativeScrollers: Bool { self == .automatic }

        /// Whether the web views' thumbs stay visible instead of fading.
        var keepsWebThumbsVisible: Bool { self == .always }
    }

    static let defaultsKey = "AppleShowScrollBars"

    /// The setting as the app found it at launch, before any override.
    @MainActor private(set) static var setting = Setting.automatic

    /// Call once, before AppKit draws anything. AppKit's `NSScroller.preferredScrollerStyle`
    /// reads `AppleShowScrollBars` through the app's own defaults, whose argument domain comes
    /// before the global one, so "WhenScrolling" put there gives every `NSScrollView` (SwiftUI's
    /// `ScrollView`, `List`, `Form`, `TextEditor`, menus and sheets alike) the overlay style for
    /// this process only, with nothing written to disk. A change to the system setting while
    /// the app runs takes effect at the next launch.
    @MainActor static func applyAtLaunch(_ defaults: UserDefaults = .standard) {
        setting = Setting(defaults.string(forKey: defaultsKey))
        guard setting.overridesNativeScrollers else { return }
        var arguments = defaults.volatileDomain(forName: UserDefaults.argumentDomain)
        arguments[defaultsKey] = "WhenScrolling"
        defaults.setVolatileDomain(arguments, forName: UserDefaults.argumentDomain)
    }

    /// One line for the log at launch: the setting found and the style AppKit now gives.
    @MainActor static var launchSummary: String {
        let style = NSScroller.preferredScrollerStyle == .overlay ? "overlay" : "legacy"
        let override = setting.overridesNativeScrollers ? ", overridden to When scrolling" : ""
        return "Scroll bars: system setting \(setting)\(override); scrollers \(style)"
    }

    // MARK: - Web views

    /// Adds the fading thumbs (`Editor/scrollbars.js`, built from editor/src/scrollbars.js) to
    /// a web view's content controller. Every web view in the app takes them this way: the
    /// statement page, the editor, the board. They run in the app's own content world, which
    /// a page's no-script CSP and `allowsContentJavaScript = false` don't reach, and before the
    /// page draws, so the first frame already has thin bars.
    @MainActor static func addWebThumbs(to controller: WKUserContentController) {
        guard let script = webScript else { return }
        controller.addUserScript(WKUserScript(
            source: webOptions(setting), injectionTime: .atDocumentStart, forMainFrameOnly: true, in: .defaultClient))
        controller.addUserScript(WKUserScript(
            source: script, injectionTime: .atDocumentStart, forMainFrameOnly: true, in: .defaultClient))
    }

    /// The script that hands the setting to `scrollbars.js`.
    static func webOptions(_ setting: Setting) -> String {
        "window.opengrindScrollbars = { always: \(setting.keepsWebThumbsVisible) };"
    }

    @MainActor private static let webScript: String? = {
        guard let url = Bundle.module.url(forResource: "scrollbars", withExtension: "js", subdirectory: "Editor"),
              let source = try? String(contentsOf: url, encoding: .utf8) else {
            Log.error("Scroll bar script missing: Editor/scrollbars.js not found")
            return nil
        }
        return source
    }()
}
