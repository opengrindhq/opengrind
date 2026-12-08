@preconcurrency import AVFoundation
import Foundation
import OpenGrindAudio

/// Plays back a recording or an upload's chosen 10 s in Add a voice. Output only.
@MainActor
protocol ClipPlaying: AnyObject {
    func play(_ samples: [Float], sampleRate: Double) throws
    func stop()
}

/// Through the speakers: the clip as a temporary WAV under `AVAudioPlayer`, which needs no
/// audio engine and never touches the input.
@MainActor
final class SpeakerClipPlayer: ClipPlaying {
    private var player: AVAudioPlayer?
    private var file: URL?

    func play(_ samples: [Float], sampleRate: Double) throws {
        stop()
        let url = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-clip-\(UUID().uuidString).wav")
        try AudioFileReader.write(samples, sampleRate: sampleRate, to: url)
        let player = try AVAudioPlayer(contentsOf: url)
        player.play()
        self.player = player
        file = url
    }

    func stop() {
        player?.stop()
        player = nil
        if let file { try? FileManager.default.removeItem(at: file) }
        file = nil
    }
}

/// The demo's: plays nothing.
@MainActor
final class SilentClipPlayer: ClipPlaying {
    func play(_ samples: [Float], sampleRate: Double) throws {}
    func stop() {}
}
