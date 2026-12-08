import Foundation
import OpenGrindCore

/// What a help session is told of the question's past, read from History: each earlier attempt in History's
/// words, and which earlier help sessions to continue from. Plain logic, so the room and the tests read it the same way.
public enum HelpHistory {
    /// The question's earlier attempts, newest first: how the person met it ("learned", "practised", "interviewed") and how it ended
    /// ("passed", "failed", "passed with help"). Help sessions are not attempts of their own: their practice's outcome says "with
    /// help". Unfinished sessions are left out.
    public static func past(_ history: [SessionHistoryEntry], question: String) -> [HelpSeed.PastAttempt] {
        history.filter { $0.problem.id == question && $0.isComplete && $0.hasOwnRow }
            .sorted { $0.date > $1.date }
            .map { entry in HelpSeed.PastAttempt(how: how(entry.kind), outcome: outcome(entry), date: entry.date) }
    }

    /// The finished help sessions on the question, oldest first: turning help on again continues their conversation.
    public static func earlierSessions(_ history: [SessionHistoryEntry], question: String) -> [SessionHistoryEntry] {
        history.filter { $0.problem.id == question && $0.isHelp && $0.isComplete }.sorted { $0.date < $1.date }
    }

    static func how(_ kind: SessionKind) -> String {
        switch kind {
        case .learn: "learned"
        case .practice: "practised"
        case .interview: "interviewed"
        case .help: "helped"
        }
    }

    static func outcome(_ entry: SessionHistoryEntry) -> String? {
        switch QuestionStatus.of(entry) {
        case .solved: "passed"
        case .solvedWithHelp: entry.record.kind == .learn ? nil : "passed with help"
        case .attempted: entry.record.kind == .learn ? nil : "failed"
        case .none: nil
        }
    }
}
