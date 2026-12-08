import AppKit
import Foundation
import Testing
import WebKit
@testable import OpenGrindApp

/// Overlay scrollers and fading web thumbs unless the person chose "Always" (docs/mac/ui.md
/// § Scroll bars). The system setting can't be changed from a test, so the decision is read
/// from a value, and the override is checked on a defaults object of the test's own.
@MainActor
@Suite(.serialized) struct ScrollBarsTests {
    @Test func readsTheSystemSetting() {
        #expect(ScrollBars.Setting(nil) == .automatic, "absent until changed, and absent is Automatic")
        #expect(ScrollBars.Setting("Automatic") == .automatic)
        #expect(ScrollBars.Setting("WhenScrolling") == .whenScrolling)
        #expect(ScrollBars.Setting("Always") == .always)
        #expect(ScrollBars.Setting("always") == .automatic, "AppKit's values are case-sensitive")
        #expect(ScrollBars.Setting("") == .automatic)
    }

    @Test func overridesOnlyAutomatic() {
        #expect(ScrollBars.Setting.automatic.overridesNativeScrollers)
        #expect(!ScrollBars.Setting.always.overridesNativeScrollers, "an explicit Always is kept")
        #expect(!ScrollBars.Setting.whenScrolling.overridesNativeScrollers, "already overlay")
    }

    @Test func webThumbsStayOnlyForAlways() {
        #expect(ScrollBars.Setting.always.keepsWebThumbsVisible)
        #expect(!ScrollBars.Setting.automatic.keepsWebThumbsVisible)
        #expect(!ScrollBars.Setting.whenScrolling.keepsWebThumbsVisible)
        #expect(ScrollBars.webOptions(.always) == "window.opengrindScrollbars = { always: true };")
        #expect(ScrollBars.webOptions(.automatic) == "window.opengrindScrollbars = { always: false };")
    }

    /// The override goes in the argument domain, which AppKit reads `AppleShowScrollBars`
    /// through, keeping whatever else is there; with "Always" it isn't touched.
    @Test func launchOverrideRespectsAlways() throws {
        let suite = "ScrollBarsTests-\(UUID().uuidString)"
        let defaults = try #require(UserDefaults(suiteName: suite))
        let saved = defaults.volatileDomain(forName: UserDefaults.argumentDomain)
        defer {
            defaults.setVolatileDomain(saved, forName: UserDefaults.argumentDomain)
            defaults.removePersistentDomain(forName: suite)
        }

        defaults.set("Always", forKey: ScrollBars.defaultsKey)
        ScrollBars.applyAtLaunch(defaults)
        #expect(ScrollBars.setting == .always)
        #expect(defaults.string(forKey: ScrollBars.defaultsKey) == "Always")

        defaults.removeObject(forKey: ScrollBars.defaultsKey)
        var arguments = saved
        arguments["SomeLaunchArgument"] = "kept"
        defaults.setVolatileDomain(arguments, forName: UserDefaults.argumentDomain)
        ScrollBars.applyAtLaunch(defaults)
        #expect(ScrollBars.setting == .automatic)
        #expect(defaults.string(forKey: ScrollBars.defaultsKey) == "WhenScrolling")
        #expect(defaults.string(forKey: "SomeLaunchArgument") == "kept")
        #expect(ScrollBars.setting == .automatic, "left as the app starts")
    }

    @Test func webScriptIsBundled() throws {
        let url = try #require(Bundle.module.url(forResource: "scrollbars", withExtension: "js", subdirectory: "Editor"))
        let source = try String(contentsOf: url, encoding: .utf8)
        #expect(source.contains("opengrindScrollbars"), "reads the options ScrollBars injects")
        let controller = WKUserContentController()
        ScrollBars.addWebThumbs(to: controller)
        #expect(controller.userScripts.count == 2)
        #expect(controller.userScripts.allSatisfy { $0.injectionTime == .atDocumentStart })
    }
}
