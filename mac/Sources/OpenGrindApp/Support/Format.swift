import Foundation
import OpenGrindCore
import OpenGrindSession

/// Text formatting shared by the screens. Pure functions, so the rules are unit-tested.
enum Format {
    /// `m:ss` for an interview clock, `h:mm:ss` past an hour. Negative values are clamped to
    /// zero: the clock never shows "-0:03" when time runs out.
    static func clock(_ seconds: TimeInterval) -> String {
        let total = max(0, Int(seconds.rounded(.down)))
        let hours = total / 3600, minutes = (total % 3600) / 60, secs = total % 60
        return hours > 0
            ? String(format: "%d:%02d:%02d", hours, minutes, secs)
            : String(format: "%d:%02d", minutes, secs)
    }

    /// "12 min", "1 h 5 min", "40 s": a duration in words for reports and History.
    static func duration(_ seconds: TimeInterval) -> String {
        let total = max(0, Int(seconds.rounded()))
        if total < 60 { return "\(total) s" }
        let minutes = total / 60
        if minutes < 60 { return "\(minutes) min" }
        let rest = minutes % 60
        return rest == 0 ? "\(minutes / 60) h" : "\(minutes / 60) h \(rest) min"
    }

    /// Milliseconds for latency figures: "640 ms", "1.24 s".
    static func latency(_ seconds: TimeInterval) -> String {
        seconds < 1 ? "\(Int((seconds * 1000).rounded())) ms" : String(format: "%.2f s", seconds)
    }

    /// Dollars with enough precision for small amounts: "$0.042", "$1.37".
    static func cost(_ usd: Double) -> String {
        usd < 0.1 ? String(format: "$%.3f", usd) : String(format: "$%.2f", usd)
    }

    /// "1 topic", "3 topics", "1,204 questions": a count and its noun, singular for exactly one. `plural` is for nouns that
    /// don't just take an s ("1 company", "2 companies").
    static func count(_ n: Int, _ singular: String, _ plural: String? = nil) -> String {
        "\(n.formatted()) \(n == 1 ? singular : plural ?? singular + "s")"
    }

    /// "1,234" token counts.
    static func tokens(_ count: Int) -> String {
        count.formatted(.number.grouping(.automatic))
    }

    static func difficulty(_ difficulty: Difficulty) -> String {
        switch difficulty {
        case .easy: "Easy"
        case .medium: "Medium"
        case .hard: "Hard"
        }
    }

    static func strictness(_ strictness: Strictness) -> String {
        switch strictness {
        case .supportive: "Supportive"
        case .standard: "Standard"
        case .demanding: "Demanding"
        }
    }

    static func mode(_ mode: IOMode) -> String {
        switch mode {
        case .voice: "Voice"
        case .textInVoiceOut: "Text in, voice out"
        case .text: "Text"
        case .voiceInTextOut: "Voice in, text out"
        }
    }

    /// The mode tile's second line: "Talk both ways", "You type, Sam speaks".
    static func modeDetail(_ mode: IOMode, interviewer: String = "the interviewer") -> String {
        switch mode {
        case .voice: "Talk both ways"
        case .textInVoiceOut: "You type, \(interviewer) speaks"
        case .text: "Type both ways"
        case .voiceInTextOut: "You talk, \(interviewer) writes"
        }
    }

    static func modeSymbol(_ mode: IOMode) -> String {
        switch mode {
        case .voice: "waveform"
        case .textInVoiceOut: "speaker.wave.2"
        case .text: "keyboard"
        case .voiceInTextOut: "text.bubble"
        }
    }

    /// The setup's note under the interviewer control.
    static func strictnessDetail(_ strictness: Strictness) -> String {
        switch strictness {
        case .supportive: "Warm, offers a hint when you stall."
        case .standard: "Neutral and fair. Nudges once if you stall, then waits."
        case .demanding: "Brisk, pushes on edge cases and complexity."
        }
    }

    static func teaching(_ style: TeachingStyle) -> String {
        switch style {
        case .walkthrough: "Walkthrough"
        case .socratic: "Socratic"
        }
    }

    /// The setup's note under the teaching control, from the learner's side.
    static func teachingDetail(_ style: TeachingStyle, teacher: String = "Sam") -> String {
        switch style {
        case .walkthrough: "\(teacher) explains the solution step by step; stop \(teacher) any time to ask."
        case .socratic: "\(teacher) asks and you work each step out."
        }
    }

    static func effort(_ effort: Effort) -> String {
        switch effort {
        case .low: "Low"
        case .medium: "Medium"
        case .high: "High"
        case .xhigh: "Extra high"
        case .max: "Max"
        }
    }

    static func endReason(_ reason: EndReason?) -> String {
        switch reason {
        case .completed: "The interviewer closed the interview"
        case .timeUp: "Time ran out"
        case .userEnded: "Ended early"
        case .error: "Stopped by an error"
        case nil: "Interrupted"
        }
    }

    static func rubricDimension(_ dimension: RubricDimension) -> String {
        switch dimension {
        case .problemSolving: "Problem solving"
        case .coding: "Coding"
        case .communication: "Communication"
        case .testing: "Testing"
        case .complexity: "Complexity analysis"
        case .requirements: "Requirements"
        case .estimation: "Estimation and API"
        case .architecture: "High-level design"
        case .deepDive: "Deep dives"
        case .tradeoffs: "Trade-offs"
        case .modelling: "Modelling"
        case .extensibility: "Extensibility"
        case .correctness: "Correctness"
        case .codeQuality: "Code quality"
        case .framing: "Problem framing"
        case .dataAndFeatures: "Data and features"
        case .modelChoice: "Model choice"
        case .evaluation: "Evaluation"
        case .servingAndMonitoring: "Serving and monitoring"
        }
    }

    static func route(_ route: OutputRoute) -> String {
        switch route {
        case .speakers: "Speakers"
        case .headphones: "Headphones"
        case .unknown: "Unknown output"
        }
    }

    /// "29 Oct 2026, 18:30".
    static func dateTime(_ date: Date) -> String {
        date.formatted(.dateTime.day().month(.abbreviated).year().hour().minute())
    }

    /// "9.6 s", "1:24": an audio clip's length.
    static func clipLength(_ seconds: Double) -> String {
        seconds < 60 ? String(format: "%.1f s", seconds) : clock(seconds)
    }

    /// "Tuesday 27 October 2026 at 9:40 PM": the report's eyebrow.
    static func longDateTime(_ date: Date) -> String {
        "\(date.formatted(.dateTime.weekday(.wide))) \(date.formatted(.dateTime.day())) "
            + "\(date.formatted(.dateTime.month(.wide))) \(date.formatted(.dateTime.year())) at \(date.formatted(date: .omitted, time: .shortened))"
    }

    /// "38 of 45 min": time used against the time booked, in whole minutes (at least 1).
    static func minutesUsed(_ elapsed: TimeInterval, of planned: Double) -> String {
        "\(max(1, Int((elapsed / 60).rounded()))) of \(Int(planned)) min"
    }

    /// A constraint as maths: "1 <= `prices.length` <= 10^5" → "1 ≤ prices.length ≤ 10⁵".
    static func constraint(_ text: String) -> String {
        let superscripts: [Character: Character] = [
            "0": "⁰", "1": "¹", "2": "²", "3": "³", "4": "⁴", "5": "⁵", "6": "⁶", "7": "⁷", "8": "⁸", "9": "⁹", "-": "⁻",
        ]
        var out = text.replacingOccurrences(of: "`", with: "")
            .replacingOccurrences(of: "<=", with: "≤")
            .replacingOccurrences(of: ">=", with: "≥")
            .replacingOccurrences(of: "!=", with: "≠")
        out = out.replacing(#/\^(-?\d+)/#) { match in
            String(match.1.compactMap { superscripts[$0] })
        }
        return out
    }

    /// A kept practice in a line: "With AI · step 2 of 3 · 14 min in · kept 2 hours ago".
    static func keptLine(format: CodebaseFormat, resume: CodebaseResume, now: Date = Date()) -> String {
        [format.title, "step \(min(resume.step, resume.steps)) of \(resume.steps)", "\(duration(resume.seconds)) in",
         "kept \(keptAgo(resume.updatedAt, now: now))"].joined(separator: " · ")
    }

    /// "just now", "5 minutes ago", "2 hours ago", "yesterday", "3 days ago".
    static func keptAgo(_ date: Date, now: Date) -> String {
        let seconds = max(0, now.timeIntervalSince(date))
        let minutes = Int(seconds / 60), hours = Int(seconds / 3600), days = Int(seconds / 86_400)
        if minutes < 1 { return "just now" }
        if hours < 1 { return minutes == 1 ? "a minute ago" : "\(minutes) minutes ago" }
        if days < 1 { return hours == 1 ? "an hour ago" : "\(hours) hours ago" }
        return days == 1 ? "yesterday" : "\(days) days ago"
    }
}
