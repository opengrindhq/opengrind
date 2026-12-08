import Foundation
import OpenGrindCore

/// How fast the interviewer speaks (Settings → Voice → Interview speaking speed). The pitch never changes. Lessons don't use it:
/// they have their own control in the room (`LessonSpeed`).
public enum SpeakingSpeed: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case slower, normal, faster

    public var id: String { rawValue }

    public var displayName: String {
        switch self {
        case .slower: "Slower"
        case .normal: "Normal"
        case .faster: "Faster"
        }
    }

    /// The pace as a multiple of the voice engine's own.
    public var rate: Double {
        switch self {
        case .slower: 0.85
        case .normal: 1
        case .faster: 1.15
        }
    }
}

/// A lesson's speed, as a video player's: 1× is the tuned lesson pace, and the learner slides it in the room while the lesson
/// runs, heard within a fraction of a second. Everything that paces a lesson scales with it: the voice (`SpeakingPace.lesson`)
/// and the teacher's beats between stretches (`SilenceSettings.lessonSpeed`).
public enum LessonSpeed {
    public static let slowest = 0.75
    public static let fastest = 2.0
    /// The slider's smallest move.
    public static let step = 0.05
    /// What the keys move it by, landing on whole quarters.
    public static let stride = 0.25

    /// `speed` within the range, on the slider's steps: a hand-edited settings file can hold anything.
    public static func nearest(_ speed: Double) -> Double {
        guard speed.isFinite else { return 1 }
        // Whole hundredths, so 1.15 is 1.15 and not 1.1500000000000001.
        let snapped = ((speed / step).rounded() * step * 100).rounded() / 100
        return min(fastest, max(slowest, snapped))
    }

    /// The next whole quarter faster, or the fastest.
    public static func faster(than speed: Double) -> Double {
        nearest((nearest(speed) / stride + 1e-9).rounded(.down) * stride + stride)
    }

    /// The next whole quarter slower, or the slowest.
    public static func slower(than speed: Double) -> Double {
        nearest((nearest(speed) / stride - 1e-9).rounded(.up) * stride - stride)
    }

    /// "1×", "1.25×", "0.75×".
    public static func label(_ speed: Double) -> String {
        var text = String(format: "%.2f", speed)
        while text.hasSuffix("0") { text.removeLast() }
        if text.hasSuffix(".") { text.removeLast() }
        return text + "×"
    }
}

/// How a session's voice is paced: the speaking speed, and the pause between sentences.
public struct SpeakingPace: Sendable, Hashable {
    /// A multiple of the voice engine's own pace.
    public var rate: Double
    /// Extra silence between the sentences of one line, in seconds.
    public var sentencePause: TimeInterval

    public init(rate: Double = 1, sentencePause: TimeInterval = 0) {
        self.rate = rate
        self.sentencePause = sentencePause
    }

    /// A lesson at `speed` (`LessonSpeed`): at 1× the voice at `lessonRate` of its own pace with `lessonSentencePause` between
    /// sentences; faster or slower, the rate scales with the speed and the pause against it.
    public static func lesson(speed: Double) -> SpeakingPace {
        SpeakingPace(rate: lessonRate * speed, sentencePause: lessonSentencePause / speed)
    }

    /// An interview at the chosen speed, with no added pause, as an interviewer would speak.
    public static func interview(speed: SpeakingSpeed) -> SpeakingPace {
        SpeakingPace(rate: speed.rate)
    }

    /// The pace a session of `purpose` starts at: Learn at the lesson speed last chosen in a room, anything else at the
    /// interview speaking speed.
    public static func of(_ settings: OpenGrindSettings, purpose: SessionPurpose) -> SpeakingPace {
        purpose == .learn ? lesson(speed: LessonSpeed.nearest(settings.lessonSpeed)) : interview(speed: settings.speakingSpeed)
    }

    /// A lesson's pace at 1×: the voice's own. PocketTTS speaks lesson lines at about 197 words a minute; with the pauses they
    /// come to about 185 (docs/mac/modules/audio.md § Speaking speed).
    public static let lessonRate = 1.0
    public static let lessonSentencePause: TimeInterval = 0.32
}
