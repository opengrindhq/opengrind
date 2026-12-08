import Foundation
import Observation
import OpenGrindAudio
import OpenGrindSession

/// The welcome sheet's own state: which page shows, and the microphone level check. The key is
/// the shared `APIKeyController`, the microphone permission is the app's (`app.microphone`), and
/// the voice download is the app's (`app.speechDownloads`), so it goes on after the sheet closes
/// and shows again when it opens.
@MainActor @Observable
final class OnboardingModel {
    enum Page { case checks, toolchains }

    var page = Page.checks
    let meter = MicrophoneLevelMeter()

    func stop() {
        meter.stop()
    }
}
