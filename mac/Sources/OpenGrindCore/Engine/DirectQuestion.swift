import Foundation

/// A candidate turn that asks the interviewer something and waits for the answer. When the
/// talker answers such a turn with `[WAIT]`, the engine asks it once more, directed to answer
///. In the first recorded interview the talker answered
/// "What do you think?" with `[WAIT]`, and the candidate sat in silence for 38 s until "Hello,
/// are you there?".
///
/// Only the turn's last sentence is read: a question followed by more words was answered by the
/// candidate or abandoned ("Should I use a map? No, a variable is enough."). Trailing hesitations
/// ("Um.") are skipped; "Yeah." and "Okay." are not, since they can be the candidate's own answer.
///
/// Candidates also ask themselves questions while thinking aloud, mostly in coding and testing
/// ("What do I need here?", "Is this i or i minus one?"). So:
/// - `phrases` count anywhere in the sentence, in any phase: they can only be said to someone else
///   ("what do you think", "are you there", "does that make sense", "is that right").
/// - `openers` count at the start of the sentence, after fillers, in any phase: permission or a
///   request ("can I…", "should I…", "could you…"). Speech recognition often drops the "?" from
///   these, so it isn't needed.
/// - `secondPersonVerbs` ("you think", "to you") count in a sentence that ends with "?".
/// - Outside coding and testing, any other sentence that ends with "?" counts too ("Can the prices
///   be negative?"), unless it is a question about the candidate's own next step ("What do I do
///   with the minimum?", "Where was I?", "What else?").
public struct DirectQuestionSettings: Sendable, Hashable {
    public var enabled = true
    public var phrases = [
        "what do you think", "what do you reckon", "what would you", "what do you mean", "what did you mean",
        "what did you say", "are you there", "are you still there", "you still there", "can you hear me",
        "could you hear me", "do you hear me", "does that make sense", "does this make sense", "does it make sense",
        "is that right", "is this right", "is that correct", "is this correct", "is that okay", "is this okay",
        "is that ok", "is this ok", "is that fine", "is this fine", "is that alright", "is that good", "is this good",
        "does that sound", "does this sound", "does that look", "does this look", "does that seem", "does this seem",
        "on the right track", "any feedback", "your feedback", "any thoughts", "your thoughts", "any hints",
        "give me a hint",
    ]
    public var openers = [
        "can i", "could i", "may i", "should i", "shall i", "am i allowed", "am i supposed", "is it okay if",
        "is it ok if", "is it fine if", "is it alright if", "would it be okay", "would it be ok", "would it be fine",
        "do i need to", "do i have to", "do we need to", "do we have to", "can we", "could we", "should we",
        "shall we", "are we allowed", "can you", "could you", "would you", "will you", "do you", "did you",
        "are you", "have you", "were you",
    ]
    public var secondPersonVerbs = [
        "to you", "you think", "you mean", "you want", "you need", "you like", "you prefer", "you expect", "you say",
        "you said",
    ]
    /// Phases where most questions are the candidate thinking aloud: only the forms above count.
    public var thinkingAloudPhases: Set<Phase> = [.coding, .testing]

    public init() {}

    /// The turn ends by asking the interviewer something.
    public func asksTheInterviewer(_ text: String, phase: Phase) -> Bool {
        guard enabled, let sentence = Self.lastSentence(text) else { return false }
        let words = sentence.words
        // "Hello?" after a long silence: are you there.
        if words.allSatisfy(Self.greetings.contains) { return true }
        let spaced = " " + words.joined(separator: " ") + " "
        if phrases.contains(where: { spaced.contains(" \($0) ") }) { return true }
        let lead = Array(words.drop(while: Self.leadingFillers.contains))
        let leadSpaced = lead.joined(separator: " ") + " "
        if openers.contains(where: { leadSpaced.hasPrefix($0 + " ") }) { return true }
        guard sentence.isQuestion else { return false }
        if secondPersonVerbs.contains(where: { spaced.contains(" \($0) ") }) { return true }
        if thinkingAloudPhases.contains(phase) { return false }
        return !Self.asksThemselves(lead)
    }

    struct Sentence {
        var words: [String]
        var isQuestion: Bool
    }

    /// The last sentence that isn't only hesitation, as lowercased words.
    static func lastSentence(_ text: String) -> Sentence? {
        var sentences: [Sentence] = []
        var current = ""
        let chars = Array(text.lowercased().replacingOccurrences(of: "’", with: "'"))
        for (i, ch) in chars.enumerated() {
            current.append(ch)
            let ends = ch == "?" || ch == "!" || ch == "." || ch == "…"
            if ends && (i + 1 == chars.count || chars[i + 1].isWhitespace) {
                sentences.append(Sentence(words: current.spokenWords, isQuestion: ch == "?"))
                current = ""
            }
        }
        if !current.trimmed.isEmpty { sentences.append(Sentence(words: current.spokenWords, isQuestion: false)) }
        return sentences.last { s in !s.words.isEmpty && !s.words.allSatisfy(hesitations.contains) }
    }

    /// "What do I do next?", "Where was I?", "What else?": the candidate's own next step. Not a
    /// question about what's expected of them ("What am I supposed to return?").
    static func asksThemselves(_ lead: [String]) -> Bool {
        guard let first = lead.first, whWords.contains(first), !lead.contains(where: requirementWords.contains)
        else { return false }
        let rest = lead.dropFirst().prefix(2).joined(separator: " ")
        return selfDirected.contains { rest == $0 || rest.hasPrefix($0 + " ") }
    }

    static let greetings: Set<String> = ["hello", "hi", "hey"]
    static let requirementWords: Set<String> = ["supposed", "allowed", "assume", "expected", "expect", "should"]
    static let hesitations: Set<String> = ["um", "uh", "hmm", "hm", "mm", "mmm", "mhm", "er", "erm", "ah", "oh", "so"]
    static let leadingFillers: Set<String> = hesitations.union([
        "okay", "ok", "and", "but", "yeah", "yes", "well", "alright", "right", "then", "also", "actually", "sorry",
        "hey", "hi", "hello", "like", "just", "wait", "now",
    ])
    static let whWords: Set<String> = ["what", "what's", "whats", "how", "where", "where's", "why", "when", "which", "who"]
    static let selfDirected = [
        "do i", "did i", "can i", "could i", "am i", "was i", "have i", "else", "next", "now", "is next",
    ]
}
