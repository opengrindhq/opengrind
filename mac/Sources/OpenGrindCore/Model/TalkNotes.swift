import Foundation

/// What help knows of a question answered in words alone: a Fundamentals card, with its model answer, or
/// a Behavioural story question, with its follow-ups and what a strong answer shows. Help is the only session on one: there is no
/// lesson or interview for these, and nothing to run or draw.
public struct TalkNotes: Codable, Sendable, Hashable {
    public enum Kind: String, Codable, Sendable, Hashable { case card, story }

    public var kind: Kind
    /// A card's model answer, which the person sees only once they reveal it. Empty for a story question.
    public var answer: String
    public var points: [String]
    /// A story question's follow-ups. Empty for a card.
    public var followUps: [FollowUp]
    /// What a strong story shows. Empty for a card.
    public var rubric: [RubricRow]

    public struct FollowUp: Codable, Sendable, Hashable {
        public var ask: String
        public var listenFor: String
        public init(ask: String, listenFor: String) { self.ask = ask; self.listenFor = listenFor }
    }

    public struct RubricRow: Codable, Sendable, Hashable {
        public var skill: String
        public var strong: String
        public var weak: String
        public init(skill: String, strong: String, weak: String) { self.skill = skill; self.strong = strong; self.weak = weak }
    }

    public static func card(answer: String, points: [String]) -> TalkNotes {
        TalkNotes(kind: .card, answer: answer, points: points, followUps: [], rubric: [])
    }

    public static func story(followUps: [FollowUp], rubric: [RubricRow]) -> TalkNotes {
        TalkNotes(kind: .story, answer: "", points: [], followUps: followUps, rubric: rubric)
    }

    /// A story as its fields hold it, labelled as the page labels them: what help's engine is fed as the work, in place of code.
    /// Empty when nothing is written.
    public static func storyText(title: String, situation: String, action: String, result: String) -> String {
        let parts = [("What was happening", situation), ("What you did", action), ("What came of it", result)]
        guard !([title] + parts.map(\.1)).allSatisfy(\.trimmed.isEmpty) else { return "" }
        let name = title.trimmed.isEmpty ? [] : ["Name: \(title.trimmed)"]
        return (name + parts.map { "\($0.0):\n\($0.1.trimmed.isEmpty ? "(empty)" : $0.1.trimmed)" }).joined(separator: "\n\n")
    }
}

/// A card or story question set up for anything but help: there is no lesson or interview on one.
public struct TalkIsHelpOnly: Error, Equatable, LocalizedError, CustomStringConvertible {
    public init() {}
    public var description: String { "Cards and story questions have help only: no lesson or interview." }
    public var errorDescription: String? { description }
}

extension ProblemDossier {
    /// A card or story question as help's engine takes it: the question and its notes, nothing to run.
    public static func talk(id: String, title: String, difficulty: Difficulty, topics: [String] = [], statement: String,
                            notes: TalkNotes) -> ProblemDossier {
        var out = ProblemDossier(
            id: id, title: title, difficulty: difficulty, topics: topics, statement: statement, examples: [], constraints: [],
            // The engine and the session store want a signature; nothing ever calls it.
            signature: .function(FunctionSignature(name: "talk", params: [], returns: .void)),
            clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [], tests: [], followUps: [],
            timePlan: TimePlan(intro: 1, clarify: 1, approach: 10, coding: 10, testing: 1, followUps: 1, wrapUp: 1), rubric: [],
            neverReveal: [], vocabulary: [], interviewerNotes: "", provenance: "catalog")
        out.talk = notes
        return out
    }
}
