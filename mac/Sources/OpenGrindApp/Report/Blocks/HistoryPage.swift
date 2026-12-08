import Foundation
import OpenGrindSession

/// A page in History's stack that isn't one session's: `historyPath` holds its token where a report holds its session id.
/// "progress" is Your progress; "run-<uuid>" is an online assessment's page, the id its parts share (`AssessmentRunMark.id`).
enum HistoryPage: Hashable {
    case progress
    case run(UUID)

    /// "Your progress" in History's list.
    static let showsProgress = true
    /// An online assessment's row title opens the run's page.
    static let opensRunPage = true

    static let progressToken = "progress"
    static let runPrefix = "run-"

    init?(token: String) {
        if token == Self.progressToken {
            self = .progress
        } else if token.hasPrefix(Self.runPrefix), let id = UUID(uuidString: String(token.dropFirst(Self.runPrefix.count))) {
            self = .run(id)
        } else {
            return nil
        }
    }

    /// What `historyPath` holds for it; a run's is `AssessmentRunRows.Row`'s id.
    var token: String {
        switch self {
        case .progress: Self.progressToken
        case .run(let id): Self.runPrefix + id.uuidString
        }
    }

    /// What Back calls it.
    var title: String {
        switch self {
        case .progress: "Your progress"
        case .run: "Online assessment"
        }
    }

    /// Whether it can still be shown: Your progress always, a run while one of its parts is in History.
    func exists(in history: [SessionHistoryEntry]) -> Bool {
        switch self {
        case .progress: true
        case .run(let id): history.contains { $0.record.run?.id == id }
        }
    }

    /// Whether a token in `historyPath` still names something: a session in History, or a page that `exists`.
    static func keeps(_ token: String, in history: [SessionHistoryEntry]) -> Bool {
        history.contains { $0.id == token } || HistoryPage(token: token)?.exists(in: history) == true
    }
}
