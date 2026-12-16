import OpenGrindSession

/// The tiles under a question's title: Practice, Solution, Learn and Interview, in that order, and what each says.
/// Pure, so what a question shows is tested without a window.
enum StartTile: CaseIterable, Hashable {
    case practice, solution, learn, interview

    /// What the words depend on.
    struct Facts {
        /// The interviewer's name, as Settings has it.
        var interviewer = "Sam"
        /// A system design question: its Practice is the board.
        var design = false
        /// A Codebase question with a format that has the assistant in the room.
        var offersAI = false
        /// The solution has the hints before its first approach (DSA and SQL).
        var hintsFirst = false
        /// The step the solution was left at, once past its first; "" for a page with no number (`SolutionPlace.resumesAt`).
        var resumesAt: String?
    }

    /// The ones a question has. One it lacks is left out, never greyed. Practice is always there.
    static func shown(kinds: [SessionKind], hasSolution: Bool) -> [StartTile] {
        allCases.filter { tile in
            guard let kind = tile.kind else { return hasSolution }
            return kind == .practice || kinds.contains(kind)
        }
    }

    /// The session it starts; nil for the solution, which starts none.
    var kind: SessionKind? {
        switch self {
        case .practice: .practice
        case .solution: nil
        case .learn: .learn
        case .interview: .interview
        }
    }

    var title: String { kind.map(SessionKindTiles.title) ?? "Solution" }

    var symbol: String { kind.map(SessionKindTiles.symbol) ?? "book" }

    /// Whether an AI is in it: always in Learn and Interview, in Practice only where the question offers the assistant.
    func hasAI(_ facts: Facts) -> Bool {
        switch self {
        case .learn, .interview: true
        case .practice: facts.offersAI
        case .solution: false
        }
    }

    /// Its one line.
    func detail(_ facts: Facts) -> String {
        switch self {
        case .practice: facts.offersAI ? "On your own, or with AI" : facts.design ? "Just you and the board" : "Just you and the tests"
        case .solution:
            switch facts.resumesAt {
            case nil: facts.hintsFirst ? "Step by step, hints first" : "Step by step"
            case ""?: "Continue where you stopped"
            case let step?: "Continue at step \(step)"
            }
        case .learn: "\(facts.interviewer) teaches, at your pace"
        case .interview: "\(facts.interviewer) asks, then reports"
        }
    }

    /// What its AI mark says under the pointer.
    func aiHelp(_ facts: Facts) -> String {
        switch self {
        case .learn: "An AI teacher (\(facts.interviewer)) runs this"
        case .interview: "An AI interviewer (\(facts.interviewer)) runs this"
        case .practice, .solution: "An AI assistant can be in the room, as in the AI-assisted rounds"
        }
    }

    /// Its name as it is read aloud: the mark is part of it.
    static func spoken(_ title: String, hasAI: Bool) -> String { hasAI ? "\(title), with AI" : title }
}
