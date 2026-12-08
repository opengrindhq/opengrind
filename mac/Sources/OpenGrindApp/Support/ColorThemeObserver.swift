import Foundation
import Observation

/// Tells a web view's controller when the colour theme changes, so a page the app owns takes the new accent live.
/// The controllers (the editor's and the board's) own their web views for as long as a session, not as long as a SwiftUI view, so
/// they follow the theme themselves instead of being told by whichever screen shows them.
///
/// Observation says a value is about to change, once; this asks again after each change, and reads the theme on the main actor
/// after the change has landed.
@MainActor
final class ColorThemeObserver {
    private let apply: @MainActor (ColorTheme) -> Void
    private let state: ThemeState
    private var stopped = false
    private var last: ColorTheme

    /// `apply` is called with the new theme after each change, never with the one already on screen. `state` is the app's
    /// (`ThemeState.shared`) except in tests, which keep their own so other tests' apps can't change it under them.
    init(state: ThemeState = .shared, apply: @escaping @MainActor (ColorTheme) -> Void) {
        self.state = state
        self.apply = apply
        last = state.current
        watch()
    }

    func stop() { stopped = true }

    private func watch() {
        guard !stopped else { return }
        withObservationTracking {
            _ = state.current
        } onChange: { [weak self] in
            Task { @MainActor in self?.changed() }
        }
    }

    private func changed() {
        guard !stopped else { return }
        let now = state.current
        if now != last {
            last = now
            apply(now)
        }
        watch()
    }
}
