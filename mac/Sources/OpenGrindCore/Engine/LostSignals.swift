import Foundation

/// The lost switch of a Socratic lesson or help (`InterviewEngine+Lost.swift`): what counts as a sign that the learner is lost,
/// and the requests that hold for the rest of the session. The teacher's prompts already said to stop asking when the learner
/// doesn't follow, and real lessons kept asking: after "I don't know" and "I don't understand anything" one check was asked
/// about eight more times. So the engine tells it, from these.
///
/// The phrases are read anywhere in the turn, as whole words, lowercased, with "’" read as "'". They come from real lessons'
/// learners: "Wait, what? I didn't get you", "What do you mean by small class?", "which database", "what are we trying to
/// solve here", "I want you to teach me everything", "do the math".
/// - `lostPhrases`, or a whole short turn in `lostTurns`: they don't follow ("I don't know", "I'm not able to follow", "what
///   was the question", "What does that mean?"). Not "what does hashing mean", a doubt about one word.
/// - `teachPhrases`, or a whole turn in `teachTurns`: an explicit ask to stop asking and be taught ("just teach me", "stop
///   asking", "Tell me."). Not "can you tell me what a hash is" or "please explain the second part", which are questions.
/// - `mathPhrases`: do the sums yourself ("you do the math", "can you calculate").
public struct LostSettings: Sendable, Hashable {
    public var enabled = true
    /// Signs in one step (one stage when the lesson has no steps) that turn the switch on.
    public var signalsToSwitch = 2
    /// A silence this long after a teacher's reply that ended on a question is a sign.
    public var silence: TimeInterval = 60
    /// The second mentor's `stuck` flag at or above this is a sign.
    public var stuck = 0.8
    /// After this many heard replies in a row that ended on a question, the next is told to explain.
    public var questionsInARow = 2
    public var lostPhrases = [
        "i don't know", "i dont know", "i do not know", "no idea", "no clue", "i didn't get", "i didnt get", "i did not get",
        "didn't get you", "didn't get that", "i don't get", "i dont get", "i don't understand", "i dont understand",
        "i do not understand", "didn't understand", "did not understand", "don't understand anything", "not able to follow",
        "unable to follow", "can't follow", "cannot follow", "couldn't follow", "don't follow", "not following", "lost me",
        "i'm lost", "i am lost", "i'm confused", "i am confused", "this is confusing", "that's confusing", "what do you mean",
        "what did you mean", "what are we trying to", "what are we solving",
        "can you repeat", "could you repeat", "repeat the question", "what was the question", "what's the question",
        "what is the question", "what are you asking", "wait what",
    ]
    /// A whole turn of one of these (after "okay", "so" and the like), and short, says they don't follow: "what does that
    /// mean" after a sentence is lost; "what does hashing mean" asks about one word.
    public var lostTurns: Set<String> = ["what does that mean", "what does it mean", "what does this mean", "what"]
    public var teachPhrases = [
        "just teach me", "teach me everything", "want you to teach", "teach me instead", "just explain", "explain it instead",
        "explain instead", "just tell me", "tell me instead", "tell me the answer", "give me the answer", "stop asking",
        "stop quizzing", "no more questions",
    ]
    /// A whole turn of one of these (after "okay", "just", "please" and the like) asks to be taught too.
    public var teachTurns: Set<String> = ["teach me", "tell me", "tell me please", "please tell me"]
    public var mathPhrases = [
        "do the math", "do the maths", "you do the math", "you do the maths", "do the sum", "do the sums", "do the arithmetic",
        "do the calculation", "do the calculations", "can you calculate", "could you calculate", "you calculate",
        "calculate it for me", "calculate that for me", "work it out for me", "you work it out",
    ]

    public init() {}

    /// The turn says they don't follow.
    public func soundsLost(_ text: String) -> Bool {
        let key = Self.key(text)
        if lostPhrases.contains(where: { key.contains(" \($0) ") }) { return true }
        let words = key.split(separator: " ").map(String.init)
        return lostTurns.contains(words.drop(while: Self.fillers.contains).joined(separator: " "))
    }

    /// The turn asks to be taught rather than asked.
    public func asksToBeTaught(_ text: String) -> Bool {
        let key = Self.key(text)
        if teachPhrases.contains(where: { key.contains(" \($0) ") }) { return true }
        let words = key.split(separator: " ").map(String.init)
        let lead = words.drop(while: Self.fillers.contains)
        return teachTurns.contains(lead.joined(separator: " "))
    }

    /// The turn asks the teacher to do the sums.
    public func asksForTheMath(_ text: String) -> Bool {
        let key = Self.key(text)
        return mathPhrases.contains { key.contains(" \($0) ") }
    }

    /// The turn as spaced lowercased words, a space at each end.
    static func key(_ text: String) -> String {
        " " + text.lowercased().replacingOccurrences(of: "’", with: "'").spokenWords.joined(separator: " ") + " "
    }

    static let fillers: Set<String> = [
        "okay", "ok", "so", "um", "uh", "hmm", "well", "just", "please", "can", "could", "would", "you", "then", "no", "yeah",
        "alright", "sorry",
    ]
}
