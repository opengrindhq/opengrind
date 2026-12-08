import Foundation
import Observation
import OpenGrindAudio
import OpenGrindCore

/// The current audio output (speakers or headphones) for the setup screen's audio check,
/// kept up to date while the screen is open. Reading the route opens nothing.
@MainActor @Observable
final class OutputRouteWatcher {
    private(set) var route: OutputRoute = OutputRouteMonitor.currentRoute()
    @ObservationIgnored private var monitor: OutputRouteMonitor?

    func start() {
        guard monitor == nil else { return }
        route = OutputRouteMonitor.currentRoute()
        monitor = OutputRouteMonitor { [weak self] route in
            Task { @MainActor in self?.route = route }
        }
    }

    func stop() {
        monitor = nil
    }

    /// The advice in a few words, for the setup's one-line audio row.
    static func shortAdvice(for route: OutputRoute) -> String {
        switch route {
        case .headphones: "You can interrupt quickly."
        case .speakers, .unknown: "Use headphones for the best experience."
        }
    }

    /// The note under the route, about barge-in and echo on speakers.
    static func advice(for route: OutputRoute) -> String {
        switch route {
        case .headphones:
            "Headphones: the microphone hears only you, and you can interrupt the interviewer quickly."
        case .speakers:
            "Speakers work, but the microphone can hear the interviewer, and an echo can be taken for you. "
                + "Use headphones for the best experience."
        case .unknown:
            "Couldn't tell where audio is going. Use headphones for the best experience."
        }
    }

    /// The room's hint while the voice plays on speakers.
    static let roomHint = "On speakers the mic can hear the interviewer. Headphones work best."
}
