import Foundation
import OpenGrindAudio
import OpenGrindCore

/// Settings → Voice → Hearing you: how hard the ears listen, and push-to-talk.
public struct HearingSettings: Codable, Sendable, Hashable {
    /// How much it takes for a sound to count as you speaking.
    public var room = RoomSensitivity.normal
    /// The microphone counts speech only while the talk key (or the room's hold button) is held.
    /// Voice mode only.
    public var holdToTalk = false
    public var talkKey = TalkKey.rightOption

    public init() {}

    public init(from decoder: any Decoder) throws {
        // Lenient like `TurnRecognizer`: a value a later build added must not fail the file.
        let c = try decoder.container(keyedBy: CodingKeys.self)
        room = (try? c.decode(RoomSensitivity.self, forKey: .room)) ?? .normal
        holdToTalk = (try? c.decode(Bool.self, forKey: .holdToTalk)) ?? false
        talkKey = (try? c.decode(TalkKey.self, forKey: .talkKey)) ?? .rightOption
    }
}

/// Quiet room · Normal · Noisy room. The table and the reasons for each number are in
/// docs/mac/modules/audio.md § Room sensitivity; the room measured at the start of each interview
/// moves the energy gate further (`RoomMeasurementConfiguration`).
public enum RoomSensitivity: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case quiet, normal, noisy

    public var id: String { rawValue }

    public var displayName: String {
        switch self {
        case .quiet: "Quiet room"
        case .normal: "Normal"
        case .noisy: "Noisy room"
        }
    }

    /// The one line Settings shows under the choice.
    public var explanation: String {
        switch self {
        case .quiet: "Hears a soft voice and the shortest answers. For a quiet room and a close microphone."
        case .normal: "Ignores typing, a chair or a breath, and still hears a plain “yes”."
        case .noisy: "For a fan, a café or other voices nearby: speak up, and a stray word or two won't count."
        }
    }

    /// The ears' thresholds for this room.
    public var inputConfiguration: SpeechInputConfiguration {
        var c = SpeechInputConfiguration()
        switch self {
        case .quiet:
            c.voiceActivity.marginDB = 8
            c.voiceActivity.vadOnlyThreshold = 0.8
        case .normal:
            break
        case .noisy:
            c.voiceActivity.marginDB = 14
            c.voiceActivity.speechThreshold = 0.6
            c.voiceActivity.vadOnlyThreshold = 0.92
            c.voiceActivity.onsetFrames = 4
            c.voiceActivity.evidenceFrames = 4
        }
        return c
    }

    /// The engine's noise filter for this room.
    public func apply(to filter: inout NoiseFilter) {
        filter = NoiseFilter()
        switch self {
        case .quiet:
            filter.minVoicedSeconds = 0.2
        case .normal:
            break
        case .noisy:
            // Steady noise drags Silero's mean down for real words too (a plain "Right." under
            // a fan averaged 0.53), so the voice counts for less here; the gate does the work.
            filter.strongVoice = 0.7
        }
    }
}

/// The key held to talk. All are modifier keys: held alone they type nothing into the editor
/// or the reply field, and the app sees them without the Input Monitoring permission a global
/// key would need (docs/mac/modules/app.md § Push-to-talk).
public enum TalkKey: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case rightOption, rightCommand, function

    public var id: String { rawValue }

    public var displayName: String {
        switch self {
        case .rightOption: "Right ⌥ Option"
        case .rightCommand: "Right ⌘ Command"
        case .function: "fn / 🌐"
        }
    }

    /// What the room's hint shows.
    public var symbol: String {
        switch self {
        case .rightOption: "right ⌥"
        case .rightCommand: "right ⌘"
        case .function: "fn"
        }
    }

    /// The hardware key code (`NSEvent.keyCode`).
    public var keyCode: UInt16 {
        switch self {
        case .rightOption: 61
        case .rightCommand: 54
        case .function: 63
        }
    }
}
