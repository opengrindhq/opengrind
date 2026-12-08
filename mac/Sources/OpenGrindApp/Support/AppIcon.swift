import AppKit

/// The app icon in the Dock and the app switcher follows the colour theme.
/// macOS has no supported way for an app to change its icon in Finder, Launchpad or Spotlight,
/// so those keep the bundle's icon.
///
/// The default theme is the bundle's own icon. Every other theme's picture is
/// `Resources/Themes/Icons/<id>.png`, rendered by `scripts/make-icon.sh`. While the app is closed
/// the Dock asks its plug-in (`mac/dock/`) instead, which reads the theme id saved here.
@MainActor
enum AppIcon {
    /// The app's defaults key the Dock plug-in reads: the theme whose icon to show. No key means
    /// the bundle's icon. The plug-in names the same key.
    nonisolated static let dockThemeKey = "dockIconTheme"
    /// Posted (distributed, with the app's bundle id as the object) after `dockThemeKey` changes,
    /// so a plug-in already loaded by the Dock redraws. The plug-in names the same notification.
    nonisolated static let changedNotification = Notification.Name("dev.opengrind.dockIconChanged")

    /// The theme id shown now (nil: the bundle's icon) and the one last saved for the plug-in.
    private static var shown: String??
    private static var remembered: String??

    /// Shows `theme`'s icon while the app runs, and saves `remember`'s (when there is one) for the
    /// Dock plug-in, which draws it while the app is closed.
    static func apply(_ theme: ColorTheme, remember: ColorTheme?) {
        let id = iconID(theme)
        if shown != .some(id) {
            shown = .some(id)
            NSApplication.shared.applicationIconImage = id.flatMap(image(for:))
        }
        guard let remember else { return }
        let saved = iconID(remember)
        guard remembered != .some(saved) else { return }
        remembered = .some(saved)
        let defaults = UserDefaults.standard
        guard defaults.string(forKey: dockThemeKey) != saved else { return }
        if let saved { defaults.set(saved, forKey: dockThemeKey) } else { defaults.removeObject(forKey: dockThemeKey) }
        defaults.synchronize()  // the Dock reads the value from another process at once
        DistributedNotificationCenter.default().postNotificationName(
            changedNotification, object: Bundle.main.bundleIdentifier, userInfo: nil, deliverImmediately: true)
    }

    /// The picture's id for `theme`, or nil for the bundle's own icon (the default theme's).
    private static func iconID(_ theme: ColorTheme) -> String? { theme.id == ColorTheme.default.id ? nil : theme.id }

    /// The bundled picture for a theme id, if there is one.
    nonisolated static func url(for id: String) -> URL? {
        Bundle.module.url(forResource: id, withExtension: "png", subdirectory: "Themes/Icons")
    }

    private static func image(for id: String) -> NSImage? {
        guard let url = url(for: id), let image = NSImage(contentsOf: url) else {
            Log.notice("App icon: no picture for theme \(id); the bundle's icon stays")
            return nil
        }
        return image
    }
}
