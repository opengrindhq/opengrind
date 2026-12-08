import AppKit
import Foundation
import OpenGrindSession

/// `--themes-tour --snapshots=<dir>`: every colour theme in light and in dark, switched live as
/// Settings switches it (`AppModel.colorTheme`), with Home, Explore, a question page and
/// Settings → Appearance saved for each by `WindowSnapshot` as `<theme>-<screen>-<light|dark>`,
/// then the app quits. Nothing is relaunched, so it also shows that a change reaches open screens.
/// Pair it with `--data-root=`, as the screens tour.
@MainActor
enum ThemesTour {
    static func run(_ app: AppModel) async {
        try? await Task.sleep(for: .seconds(1.5))
        let directory = app.options.snapshotDirectory
        func snap(_ name: String) async {
            try? await Task.sleep(for: .milliseconds(900))
            guard let directory else { return }
            await WindowSnapshot.saveAll(name, into: directory)
        }
        let kept = (theme: app.colorTheme, appearance: app.appearance)
        let question = app.allEntries(limit: 1).first?.id
        for theme in ColorTheme.all {
            app.colorTheme = theme
            for appearance in [AppAppearance.light, .dark] {
                app.appearance = appearance
                let suffix = appearance == .light ? "light" : "dark"
                app.go(.home)
                await snap("\(theme.id)-home-\(suffix)")
                app.go(.explore)
                await snap("\(theme.id)-explore-\(suffix)")
                if let question {
                    app.open(.question(question))
                    await snap("\(theme.id)-question-\(suffix)")
                }
                app.showSettings(.appearance)
                await snap("\(theme.id)-settings-appearance-\(suffix)")
            }
        }
        app.colorTheme = kept.theme
        app.appearance = kept.appearance
        try? await Task.sleep(for: .seconds(1))
        NSApp.terminate(nil)
    }
}
