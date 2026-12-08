import Foundation
import OpenGrindCore
import OpenGrindDossier

/// The board cues the demo's scripted voices write, made at run time from the session's own board data: the
/// worked line of each verb on the session sheet the real voice would be given, so a cue names this question's inputs, figures
/// and example and is one the reader keeps in this room. The demo runs on any catalog question, so nothing here names one. A
/// question with no board data, or a verb its room has no worked line for, gets no cue, and the line is spoken as it is.
struct DemoCues: Sendable {
    /// The session sheet's worked line of each verb the room lists, without the tag around it.
    let lines: [String: String]
    /// The ids on the question's menu of prepared figures, in order (`facts.figures`).
    let figures: [String]

    /// No board data: every cue is empty.
    static let none = DemoCues(lines: [:], figures: [])

    init(lines: [String: String], figures: [String]) {
        self.lines = lines
        self.figures = figures
    }

    /// The cues of a session of `dossier` on `board`: the same sheet `TalkerPrompt.boardNote` renders for its room and policy.
    init(board: BoardData?, learn: Bool, dossier: ProblemDossier) {
        guard let board else {
            self = .none
            return
        }
        let config = InterviewConfig(dossier: dossier, purpose: learn ? .learn : .interview, board: board)
        let sheet = TalkerPrompt.cuesSheet(
            facts: SheetFacts(json: board.facts), room: CueRights.room(purpose: config.purpose), policy: config.drawingPolicy)
        self.init(
            lines: sheet.workedLines,
            figures: (board.facts["figures"]?.arrayValue ?? []).compactMap { $0["id"]?.stringValue })
    }

    /// The worked cue of the first of these verbs the sheet has one for; nil when it has none.
    func line(_ verbs: String...) -> String? {
        verbs.lazy.compactMap { lines[$0] }.first
    }

    /// `show` of a stored figure: the first is the figure the sheet's own worked lines (point, highlight, callout, arrow) name,
    /// so they land on a figure that is on the board; the next ones are the rest of the menu, in its order.
    func show(_ index: Int = 0) -> String? {
        guard let worked = lines["show"] else { return nil }
        if index == 0 { return worked }
        let first = worked.split(separator: " ").last.map(String.init)
        let others = figures.filter { $0 != first }
        return others.indices.contains(index - 1) ? "show \(others[index - 1])" : nil
    }

    /// A one-line note, in the words given: the sheet's worked note names no question, so these don't either.
    func note(_ words: String) -> String? {
        lines["note"] == nil ? nil : "note \"\(words)\""
    }

    /// One tag of the cues that exist, in order, with a space after it so it sits before the words it lands on; nothing when
    /// none exists.
    func tag(_ cues: String?...) -> String {
        let kept = cues.compactMap { $0 }
        return kept.isEmpty ? "" : "[BOARD \(kept.joined(separator: "; "))] "
    }

    /// Whether the room has any cue at all.
    var isEmpty: Bool { lines.isEmpty }
}
