import OpenGrindSession

/// The one line under a question's start strip: what to do next, said only when there is something to say.
/// Pure, so each rule is tested without a window. `rows` are the kinds of this question's own History rows, newest first
/// (a help session has no row of its own).
enum StartNudge {
    struct Line: Equatable {
        let kind: SessionKind
        /// What is so, then what to do: "Solved on your own." and "Next: try it as an interview."
        let lead: String
        let next: String

        var text: String { lead + " " + next }
    }

    /// A coding, SQL or Build question: first match wins.
    static func next(status: QuestionStatus, rows: [SessionKind], supports: (SessionKind) -> Bool) -> Line? {
        if status == .solved, !rows.contains(.interview), supports(.interview) {
            return Line(kind: .interview, lead: "Solved on your own.", next: "Next: try it as an interview.")
        }
        if rows.first == .learn, status != .solved, supports(.practice) {
            return Line(kind: .practice, lead: "You learned this.", next: "Next: practice it on your own.")
        }
        if status == .solvedWithHelp, supports(.practice) {
            return Line(kind: .practice, lead: "Solved with help.", next: "Next: solve it on your own.")
        }
        if status == .attempted, !rows.contains(.learn), supports(.learn) {
            return Line(kind: .learn, lead: "Tried, not solved yet.", next: "Next: learn it with a mentor.")
        }
        return nil
    }

    /// A system design question has no marks: a lesson done and no interview yet.
    static func nextOnDesign(rows: [SessionKind], supports: (SessionKind) -> Bool) -> Line? {
        guard rows.contains(.learn), !rows.contains(.interview), supports(.interview) else { return nil }
        return Line(kind: .interview, lead: "You learned this.", next: "Next: try it as an interview.")
    }
}
