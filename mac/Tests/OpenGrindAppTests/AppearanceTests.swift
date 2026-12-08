import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Settings → Appearance switches the whole app: `NSApp.appearance`, which every window
/// follows, and the editor's page, told the resolved theme. The snapshot tour checks the
/// pictures; these pin the rules.
@Suite("Appearance", .serialized)
@MainActor
struct AppearanceTests {
    private func options(root: URL, appearance: String? = nil) -> LaunchOptions {
        var arguments = ["/x/OpenGrind", "--demo", "--data-root=\(root.path)"]
        if let appearance { arguments.append("--appearance=\(appearance)") }
        var options = LaunchOptions.parse(arguments)
        options.demoStartsInterview = false
        return options
    }

    @Test func theLaunchFlagWinsUntilTheSettingIsChangedAndIsNeverSaved() {
        let temp = TemporaryDirectory()
        defer { NSApplication.shared.appearance = nil }

        let app = TestApp.make(options: options(root: temp.url, appearance: "dark"))
        #expect(app.appearance == .dark)
        #expect(app.settings.appearance == .system, "the flag is for one launch")
        #expect(NSApplication.shared.appearance?.name == .darkAqua)

        app.appearance = .light
        #expect(app.appearanceOverride == nil)
        #expect(app.settings.appearance == .light)
        #expect(NSApplication.shared.appearance?.name == .aqua, "switched at once, no relaunch")

        let next = TestApp.make(options: options(root: temp.url))
        #expect(next.appearance == .light, "the setting was saved")

        next.appearance = .system
        #expect(NSApplication.shared.appearance == nil, "matching the system hands the choice back to macOS")
    }

    @Test func choosingTheFlagsOwnValueStillDropsTheFlag() {
        let temp = TemporaryDirectory()
        defer { NSApplication.shared.appearance = nil }
        let app = TestApp.make(options: options(root: temp.url, appearance: "dark"))
        app.appearance = .system
        #expect(app.appearanceOverride == nil)
        #expect(app.appearance == .system)
        #expect(NSApplication.shared.appearance == nil)
    }

    @Test func theEditorStartsInTheThemeTheAppResolvesTo() throws {
        func theme(_ settings: EditorSettings, dark: Bool) throws -> String? {
            let source = EditorConfiguration(code: "", language: .python, settings: settings, appIsDark: dark).userScriptSource
            let json = String(source.dropFirst("window.opengrindConfig = ".count).dropLast())
            let object = try #require(try JSONSerialization.jsonObject(with: Data(json.utf8)) as? [String: Any])
            return object["theme"] as? String
        }
        var settings = EditorSettings()
        #expect(try theme(settings, dark: true) == "dark")
        #expect(try theme(settings, dark: false) == "light")
        settings.theme = .light
        #expect(try theme(settings, dark: true) == "light", "a pinned theme ignores the app")
    }
}
