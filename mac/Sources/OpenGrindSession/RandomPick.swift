import Foundation

/// Which question a random Learn, Practice or Interview starts. Every candidate can come up, but
/// the pick leans towards what that kind of session is for: Learn towards questions you haven't
/// started, Practice towards ones you tried and didn't solve on your own, Interview towards ones
/// you haven't solved. The question you did last is skipped while there is another.
public enum RandomPick {
    public static func weight(of status: QuestionStatus, for kind: SessionKind) -> Int {
        switch (kind, status) {
        case (.learn, .none): 6
        case (.learn, .attempted): 3
        case (.learn, _): 1
        case (.practice, .attempted): 4
        case (.practice, .solvedWithHelp): 3
        case (.practice, .none): 2
        case (.practice, .solved): 1
        case (.interview, .solved): 1
        case (.interview, .solvedWithHelp): 2
        case (.interview, _): 3
        // Help is joined from a practice, never picked at random.
        case (.help, _): 0
        }
    }

    public static func choose<G: RandomNumberGenerator>(
        from candidates: [(id: String, status: QuestionStatus)], for kind: SessionKind, last: String?, using generator: inout G
    ) -> String? {
        var pool = candidates
        if pool.count > 1, let last { pool.removeAll { $0.id == last } }
        let weights = pool.map { weight(of: $0.status, for: kind) }
        let total = weights.reduce(0, +)
        guard total > 0 else { return nil }
        var roll = Int.random(in: 0..<total, using: &generator)
        for (candidate, weight) in zip(pool, weights) {
            if roll < weight { return candidate.id }
            roll -= weight
        }
        return nil
    }

    public static func choose(from candidates: [(id: String, status: QuestionStatus)], for kind: SessionKind, last: String?) -> String? {
        var generator = SystemRandomNumberGenerator()
        return choose(from: candidates, for: kind, last: last, using: &generator)
    }
}
