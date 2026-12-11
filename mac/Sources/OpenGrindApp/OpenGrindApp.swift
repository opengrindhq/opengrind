import AppKit
import SwiftUI

/// OpenGrind: a voice interviewer for timed coding interviews.
///
/// One window (`Window`, not `WindowGroup`: an interview is one call, and two windows
/// would mean two interviews fighting over the microphone).
@main
struct OpenGrindApp: App {
    @NSApplicationDelegateAdaptor(AppDelegate.self) private var appDelegate
    @State private var app: AppModel

    init() {
        let options = LaunchOptions.parse(CommandLine.arguments)
        // First, before anything is opened: a tour must never act on a person's data or stored choices.
        options.refuseUnsafeTour()
        Self.disableTextSubstitutions()
        ScrollBars.applyAtLaunch()
        _app = State(initialValue: AppModel(options: options))
    }

    var body: some Scene {
        Window("OpenGrind", id: "main") {
            RootView(app: app)
                .frame(minWidth: 1100, minHeight: 680)
                // In full screen the toolbar row goes with the menu bar and comes down only when the pointer reaches the top. Kept on, it
                // was drawn opaque over the page's own top row and hid Back and Finish.
                .windowToolbarFullScreenVisibility(.onHover)
        }
        .defaultSize(width: 1512, height: 945)
        .windowToolbarStyle(.unified)
        .commands { OpenGrindCommands(app: app) }
    }

    /// macOS can apply smart quotes, smart dashes and text replacement inside web content, and
    /// a curly quote in candidate code is a compile error. CodeMirror marks its content
    /// `spellcheck=false autocorrect=off`, which should keep WebKit's checker away, but that is
    /// unverified (docs/mac/modules/editor.md § Hosting notes); registering these defaults costs
    /// nothing and doesn't override a choice the user made in the app's Edit menu.
    private static func disableTextSubstitutions() {
        UserDefaults.standard.register(defaults: [
            "WebAutomaticQuoteSubstitutionEnabled": false,
            "WebAutomaticDashSubstitutionEnabled": false,
            "WebAutomaticTextReplacementEnabled": false,
            "WebAutomaticSpellingCorrectionEnabled": false,
        ])
    }
}

/// AppKit hooks SwiftUI doesn't offer: finishing an interview cleanly on quit, and checking for
/// new questions when the user comes back to the app.
final class AppDelegate: NSObject, NSApplicationDelegate {
    func applicationDidBecomeActive(_ notification: Notification) {
        AppModel.current?.becameActive()
    }

    func applicationDidFinishLaunching(_ notification: Notification) {
        Log.notice(ScrollBars.launchSummary)
        // The Appearance setting (or `--appearance=`) was applied when the app model was made.
        // AppKit takes any launch argument that doesn't start with "-" as a file to open, and
        // SwiftUI then skips opening the main window: `--data-root /tmp/x` launches with no
        // window at all. `LaunchOptions` therefore only reads `--name=value`; this says so in
        // the log if it happens anyway.
        // Snapshot tours draw at the design's window size, whatever size the window was left at,
        // so pictures compare one to one with the mockups.
        if AppModel.current?.options.snapshotDirectory != nil {
            DispatchQueue.main.asyncAfter(deadline: .now() + 0.3) {
                guard let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }) else { return }
                window.setFrame(NSRect(origin: window.frame.origin, size: NSSize(width: 1512, height: 945)), display: true)
            }
        }
        DispatchQueue.main.asyncAfter(deadline: .now() + 1.5) {
            if let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }) {
                Log.notice("Main window open, \(Int(window.frame.width))×\(Int(window.frame.height))")
            } else if NSApp.windows.allSatisfy({ !$0.isVisible }) {
                Log.error("No window opened. A launch argument without a leading '-' is taken by AppKit as a file to open; pass values as --name=value.")
            }
        }
    }

    /// `opengrind://q/two-sum` from a browser, another app or `open` (the URL type in Info.plist). At launch it waits for the catalog.
    func application(_ application: NSApplication, open urls: [URL]) {
        for url in urls { AppModel.current?.openLink(url.absoluteString) }
    }

    /// `https://opengrind.dev/q/two-sum`, handed over by the system once Associated Domains is on (`mac/scripts/build-app.sh`).
    func application(_ application: NSApplication, continue userActivity: NSUserActivity,
                     restorationHandler: @escaping ([any NSUserActivityRestoring]) -> Void) -> Bool {
        guard userActivity.activityType == NSUserActivityTypeBrowsingWeb, let url = userActivity.webpageURL else { return false }
        AppModel.current?.openLink(url.absoluteString)
        return true
    }

    func applicationWillTerminate(_ notification: Notification) {
        // A quit is not a crash, whatever the launch was doing.
        AppModel.current?.firstScreenShown()
        AppModel.current?.practice?.saveDraftNow()
        // A story typed and not yet saved waits in user.db for the next visit.
        AppModel.current?.rooms?.keepDraftsNow()
    }

    func applicationShouldTerminate(_ sender: NSApplication) -> NSApplication.TerminateReply {
        guard let app = AppModel.current, app.needsCleanupBeforeQuit else { return .terminateNow }
        // A live interview: save the transcript and the code on screen without a report (a
        // minute of Opus). A report already being written: give it a few seconds, then abandon
        // it. Either way History shows the session as finished, and the report can be written
        // later. Closing the window comes here too, after the window has gone. A Build draft
        // that couldn't be saved asks first, on the window opened again (or shown again when
        // it was minimised or hidden), and Cancel keeps the app open with the room and its
        // reason on screen.
        Task { @MainActor in
            sender.reply(toApplicationShouldTerminate: await app.shouldQuit())
        }
        return .terminateLater
    }

    func applicationShouldTerminateAfterLastWindowClosed(_ sender: NSApplication) -> Bool {
        // One window is the whole app; closing it mid-interview would otherwise leave the call
        // running with nothing on screen.
        true
    }
}
