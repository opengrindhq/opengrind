import OpenGrindCore
import SwiftUI

/// Whether a list's Next can open the next room at once, with the same settings. Only what truly needs a choice
/// goes through the start sheet: a toolchain that isn't there for the last language used, or one not known yet.
enum PracticeStart: Equatable {
    case room(CodeLanguage)
    case sheet

    static func decide(isSQL: Bool, preferred: CodeLanguage, installed: [CodeLanguage]?) -> PracticeStart {
        if isSQL { return .room(.sql) }
        guard let installed, installed.contains(preferred) else { return .sheet }
        return .room(preferred)
    }
}

/// The step on from a finished question of a list or a round: the solve card's Next and its way back (`SolveCard`).
struct PracticeStep: Equatable {
    struct Next: Equatable {
        var id: String
        var title: String
    }

    var listName: String
    var position: Int
    var total: Int
    var finished: String
    /// Nil once everything else in the list is done.
    var next: Next?
    var backLabel: String
}
