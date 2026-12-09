import AppKit
import Foundation
import Sparkle

/// The updater: Sparkle, fed from the address the signed pointer names (`apps.mac.update`), so the
/// feed can move without a release. It checks once a day, downloads in the background and swaps the app when it quits, so
/// nothing interrupts a session; the banner's Update and the menu's Check for Updates ask at once.
///
/// It never starts in a development build, in a build with no public update key, or while the pointer names no address: an
/// app with no address offers no update.
@MainActor
final class SparkleUpdater: NSObject, UpdaterHook, SPUUpdaterDelegate {
    /// The update address the pointer this Mac holds names, read from files only (no database).
    private let feed: @Sendable () -> String?
    private let info: [String: Any]?
    private var controller: SPUStandardUpdaterController?

    init(info: [String: Any]? = Bundle.main.infoDictionary, feed: @escaping @Sendable () -> String?) {
        self.info = info
        self.feed = feed
    }

    /// Why the updater stays off, or nil when it may start.
    nonisolated static func refusal(info: [String: Any]?, feed: String?) -> String? {
        if AppModel.isDevelopmentBuild(info: info) { return "a development build" }
        guard let key = info?["SUPublicEDKey"] as? String, !key.isEmpty else { return "no SUPublicEDKey in Info.plist" }
        guard let feed, let url = URL(string: feed), url.scheme == "https", url.host() != nil else { return "the pointer names no update address" }
        return nil
    }

    func start() {
        if let why = Self.refusal(info: info, feed: feed()) {
            Log.notice("updater: off (\(why))")
            return
        }
        let made = SPUStandardUpdaterController(startingUpdater: false, updaterDelegate: self, userDriverDelegate: nil)
        do {
            try made.updater.start()
            controller = made
        } catch {
            Log.error("updater: Sparkle didn't start: \(error.localizedDescription)")
        }
    }

    var canUpdate: Bool { controller != nil }

    func checkNow() { controller?.checkForUpdates(nil) }

    /// The version a background check was last asked for, so a pointer read again doesn't ask again.
    private var askedFor: String?

    /// Updates reach people as soon as they are out, not at Sparkle's next daily check: a pointer that names a newer version
    /// asks Sparkle at once, in the background, and it downloads and installs at quit as usual. A pointer that first
    /// brings the update address starts the updater without waiting for the next launch.
    func pointerChanged(newer: String?) {
        if controller == nil { start() }
        guard let newer, newer != askedFor, let updater = controller?.updater, updater.canCheckForUpdates else { return }
        askedFor = newer
        Log.notice("updater: \(newer) is out, checking now")
        updater.checkForUpdatesInBackground()
    }

    // MARK: SPUUpdaterDelegate

    nonisolated func feedURLString(for updater: SPUUpdater) -> String? { feed() }
}
