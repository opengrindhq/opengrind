import Foundation

/// Decides when the candidate has finished a turn.
///
/// End of turn is a combination of the turn score at the pause (Smart Turn: intonation,
/// filled pauses), how long the silence has lasted, what the text ends with, and the phase.
/// A pure value type: the engine feeds it observations and asks questions, so every
/// threshold is unit-tested without audio.
public struct TurnPolicy: Sendable, Hashable {
    /// Score at or above which the turn is very likely over.
    public var highScore: Double
    public var highScoreSilence: TimeInterval
    /// Score at or above which the turn is probably over.
    public var midScore: Double
    public var midScoreSilence: TimeInterval
    /// Silence needed when the score is low (or unknown) in discussion phases.
    public var lowScoreSilence: TimeInterval
    /// Silence needed when the score is low in phases where speech is mostly thinking aloud.
    public var lowScoreSilenceThinkingAloud: TimeInterval
    /// Phases where the candidate mostly thinks aloud: coding, and tracing during testing.
    public var thinkingAloudPhases: Set<Phase>
    /// Extra silence when the text ends with a continuation word or a dangling clause.
    public var continuationPenalty: TimeInterval
    /// Silence needed when the text stops mid-thought ("then we", "so", "because", "I'd keep…"):
    /// someone who stops there is working out the rest, and a reply at once takes the thought
    /// away from them.
    public var midThoughtSilence: TimeInterval
    /// Score at the pause from which the talker request starts before end of turn.
    public var speculativeScore: Double
    /// Words that, at the end of a turn, mean the candidate isn't done.
    public var continuationWords: Set<String>
    /// Multi-word endings with the same meaning.
    public var continuationPhrases: [String]
    /// The continuation words after which a sentence can't be over: these wait
    /// `midThoughtSilence`. The others ("is", "of", "that", "would") also end finished
    /// sentences ("I know what it is."), so they only add `continuationPenalty`.
    public var midThoughtWords: Set<String>
    /// Phrases asking for time to think; the engine pauses its silence timers.
    public var thinkingTimePhrases: [String]
    /// A full stop isn't a hand-off: at a high score, text ending a statement ("." or "!")
    /// still waits `midScoreSilence`, and only a question (or unpunctuated text) ends after
    /// `highScoreSilence`. Smart Turn scores sentence ends high whether or not more is coming
    /// (median 0.97 on synthesised speech), and replaying a simulated session's 69 pauses, this
    /// cut premature ends of turn from 29 to 5 (`TurnPolicyReplayTests`, on tools/turn-replay/).
    /// The talker request still starts at the pause, so the reply is rarely ready sooner than
    /// this anyway (docs/mac/modules/core.md § Turn-taking).
    public var statementsWaitForMidScoreSilence: Bool

    public init(
        highScore: Double = 0.85, highScoreSilence: TimeInterval = 0.2,
        midScore: Double = 0.5, midScoreSilence: TimeInterval = 0.7,
        lowScoreSilence: TimeInterval = 1.6, lowScoreSilenceThinkingAloud: TimeInterval = 2.5,
        thinkingAloudPhases: Set<Phase> = [.coding, .testing],
        continuationPenalty: TimeInterval = 0.8, midThoughtSilence: TimeInterval = 12,
        speculativeScore: Double = 0.6,
        continuationWords: Set<String> = TurnPolicy.defaultContinuationWords,
        continuationPhrases: [String] = TurnPolicy.defaultContinuationPhrases,
        midThoughtWords: Set<String> = TurnPolicy.defaultMidThoughtWords,
        thinkingTimePhrases: [String] = TurnPolicy.defaultThinkingTimePhrases,
        statementsWaitForMidScoreSilence: Bool = true
    ) {
        self.highScore = highScore; self.highScoreSilence = highScoreSilence
        self.midScore = midScore; self.midScoreSilence = midScoreSilence
        self.lowScoreSilence = lowScoreSilence; self.lowScoreSilenceThinkingAloud = lowScoreSilenceThinkingAloud
        self.thinkingAloudPhases = thinkingAloudPhases; self.continuationPenalty = continuationPenalty
        self.midThoughtSilence = midThoughtSilence; self.midThoughtWords = midThoughtWords
        self.speculativeScore = speculativeScore; self.continuationWords = continuationWords
        self.continuationPhrases = continuationPhrases; self.thinkingTimePhrases = thinkingTimePhrases
        self.statementsWaitForMidScoreSilence = statementsWaitForMidScoreSilence
    }

    /// Conjunctions and fillers from the spec, plus articles, prepositions and copulas that
    /// leave a clause dangling ("so we take the").
    public static let defaultContinuationWords: Set<String> = [
        "and", "so", "but", "um", "uh", "erm", "er", "hmm", "like", "because", "cause", "or", "then", "if",
        "the", "a", "an", "to", "of", "with", "for", "in", "on", "at", "from", "into", "by", "is", "are", "was",
        "that", "which", "where", "when", "while", "since", "until", "also", "plus", "minus", "times",
        "basically", "actually", "maybe", "would", "will", "can", "could", "should", "my", "our", "this", "these",
        "we", "i", "i'd", "i'll", "i'm", "we'd", "we'll", "we're", "let's",
    ]
    /// Conjunctions that open a clause, fillers, articles and a subject with no verb yet
    /// ("Then we", a practice interview). Recognition writes "I'd" with either apostrophe.
    public static let defaultMidThoughtWords: Set<String> = [
        "and", "so", "but", "or", "because", "cause", "then", "if", "while", "whereas",
        "um", "uh", "erm", "er", "hmm", "the", "a", "an", "basically",
        "we", "i", "i'd", "i'll", "i'm", "we'd", "we'll", "we're", "let's",
    ]
    public static let defaultContinuationPhrases = [
        "let me think", "let me see", "you know", "kind of", "sort of", "i guess", "i mean", "and then", "so then",
    ]
    /// The last words of a turn an ask for time to think must fall in.
    static let thinkingAskTailWords = 12

    public static let defaultThinkingTimePhrases = [
        "let me think", "give me a minute", "give me a second", "give me a moment", "give me a sec",
        "one second", "one sec", "just a second", "just a sec", "hold on", "bear with me", "let me take a moment",
        "need a minute", "need a moment", "need a second", "take a minute", "take a moment", "take a second",
        "time to think",
    ]

    /// How much silence after the pause ends the turn.
    public func requiredSilence(score: Double?, text: String, phase: Phase) -> TimeInterval {
        var silence: TimeInterval
        if let score, score >= highScore {
            silence = statementsWaitForMidScoreSilence && endsStatement(text)
                ? max(highScoreSilence, midScoreSilence) : highScoreSilence
        } else if let score, score >= midScore {
            silence = midScoreSilence
        } else {
            silence = thinkingAloudPhases.contains(phase) ? lowScoreSilenceThinkingAloud : lowScoreSilence
        }
        if endsWithContinuation(text) { silence += continuationPenalty }
        // Before the opening there is nothing to work out: a lone "Hmm." held the floor 12 s and the opening came that late.
        if endsMidThought(text) && phase != .intro { silence = max(silence, midThoughtSilence) }
        return silence
    }

    public func isEndOfTurn(silence: TimeInterval, score: Double?, text: String, phase: Phase) -> Bool {
        silence >= requiredSilence(score: score, text: text, phase: phase)
    }

    /// Whether to send the talker request at the pause, before end of turn is declared.
    public func shouldStartSpeculatively(score: Double?, text: String, phase: Phase) -> Bool {
        guard let score, score >= speculativeScore else { return false }
        return !text.trimmed.isEmpty && !endsWithContinuation(text)
    }

    /// True if the text ends mid-thought: a continuation word or phrase, a trailing comma,
    /// dash or ellipsis. A question mark always ends the thought.
    public func endsWithContinuation(_ text: String) -> Bool {
        let t = text.trimmed
        guard let last = t.last else { return false }
        if last == "?" { return false }
        if last == "," || last == "-" || last == "—" || last == "–" || t.hasSuffix("...") || last == "…" { return true }
        let words = t.lowercased().replacingOccurrences(of: "’", with: "'").spokenWords
        guard let lastWord = words.last else { return false }
        if continuationWords.contains(lastWord) { return true }
        let tail = words.suffix(4).joined(separator: " ")
        return continuationPhrases.contains { tail.hasSuffix($0) }
    }

    /// True if the text stops where no sentence ends: a mid-thought word, a trailing comma,
    /// dash or ellipsis. Narrower than `endsWithContinuation`; a question mark still ends it.
    public func endsMidThought(_ text: String) -> Bool {
        let t = text.trimmed
        guard let last = t.last, last != "?" else { return false }
        if last == "," || last == "-" || last == "—" || last == "–" || t.hasSuffix("...") || last == "…" { return true }
        guard let lastWord = t.lowercased().replacingOccurrences(of: "’", with: "'").spokenWords.last else { return false }
        return midThoughtWords.contains(lastWord)
    }

    /// True if the text ends a statement: a full stop or an exclamation mark (not an ellipsis,
    /// which is a continuation).
    public func endsStatement(_ text: String) -> Bool {
        let t = text.trimmed
        guard let last = t.last, last == "." || last == "!" else { return false }
        return !t.hasSuffix("...")
    }

    /// True if the candidate asked for time to think ("let me think", "give me a minute") at the end of their turn. A "let me
    /// think" followed by a whole answer asked for nothing, and "Sure, take your time." answered it (13 Dec).
    public func asksForThinkingTime(_ text: String) -> Bool {
        let key = text.lowercased().spokenWords.suffix(Self.thinkingAskTailWords).joined(separator: " ")
        return thinkingTimePhrases.contains { OutputFilter.containsPhrase(key, $0) }
    }
}
