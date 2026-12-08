import AppKit
import OpenGrindSession
import SwiftUI

/// Push-to-talk's key: watches the chosen modifier key while the room is open and the app is
/// in front. A local monitor sees modifier changes in every window of the app (the editor's web
/// view included) without the Input Monitoring permission a global monitor would need; the
/// event is passed on untouched, so a held ⌥ still does what ⌥ does.
///
/// Switching away from the app while holding releases it: the key's own release would go to the
/// other app and never arrive here.
@MainActor
final class TalkKeyMonitor {
    private var monitor: Any?
    private var resign: NSObjectProtocol?
    private var held = false
    private let key: TalkKey
    private let isIgnored: () -> Bool
    private let onChange: (Bool) -> Void

    /// - Parameter isIgnored: This monitor sees every window of the app, a sheet's too. While this
    ///   says so the key is up as far as the room can tell, whatever it does.
    init(key: TalkKey, isIgnored: @escaping () -> Bool = { false }, onChange: @escaping (Bool) -> Void) {
        self.key = key
        self.isIgnored = isIgnored
        self.onChange = onChange
        monitor = NSEvent.addLocalMonitorForEvents(matching: .flagsChanged) { [weak self] event in
            self?.handle(event)
            return event
        }
        resign = NotificationCenter.default.addObserver(
            forName: NSApplication.didResignActiveNotification, object: nil, queue: .main
        ) { [weak self] _ in
            MainActor.assumeIsolated { self?.set(false) }
        }
    }

    func stop() {
        set(false)
        if let monitor { NSEvent.removeMonitor(monitor) }
        if let resign { NotificationCenter.default.removeObserver(resign) }
        monitor = nil
        resign = nil
    }

    func handle(_ event: NSEvent) {
        guard event.keyCode == key.keyCode else { return }
        set(!isIgnored() && event.modifierFlags.contains(Self.flag(for: key)))
    }

    private func set(_ down: Bool) {
        guard down != held else { return }
        held = down
        onChange(down)
    }

    /// The flag that is set while the key is down. The left and right keys share a flag, so
    /// the key code says which one changed; holding the left one too keeps the flag set, which
    /// at worst holds the turn until both are up.
    static func flag(for key: TalkKey) -> NSEvent.ModifierFlags {
        switch key {
        case .rightOption: .option
        case .rightCommand: .command
        case .function: .function
        }
    }
}

extension View {
    /// Push-to-talk's key for this room, while it is on screen.
    func talkKey(_ model: InterviewModel) -> some View {
        modifier(TalkKeyModifier(model: model))
    }
}

private struct TalkKeyModifier: ViewModifier {
    let model: InterviewModel
    @State private var monitor: TalkKeyMonitor?

    func body(content: Content) -> some View {
        content
            .onAppear { install() }
            .onDisappear {
                monitor?.stop()
                monitor = nil
            }
    }

    private func install() {
        guard monitor == nil, !model.isDemo, let key = model.state.talkKey else { return }
        monitor = TalkKeyMonitor(key: key, isIgnored: { [model] in model.isRoomCovered }) { [model] held in model.setTalkHeld(held) }
    }
}
