import Foundation

/// The verbs a session may write (R16): the rights of the room and of what the question has, within the client's
/// verbs. An off policy gives none. Nothing else is held by turn: when an interviewer may show something is judged by the model
/// from the sheet's words, by meaning (note of 14 Nov), and code holds it to the room's verbs and content.
public enum CueRights {
    /// rights(room, has) ∩ the client's verbs, in the client's order; none under an off policy. try comes only with `records`:
    /// its run is recorded on the Mac, so a session that records nothing has no try (`formats/sheet.json` session.build.record).
    /// A help room whose solution was shown at the start is rendered as a lesson (`sheetRoom`); before that the rights of the help
    /// room (`formats/cues.json` rights) leave out what its host holds back.
    public static func verbs(room: BoardRoom, has: BoardHas, policy: BoardDrawingPolicy, client: ClientInfo = .current,
                             records: Bool = false) -> [String] {
        guard policy != .off else { return [] }
        let allowed = CueReader.rights(room: room, has: has)
        return client.verbs.filter { allowed.contains($0) && ($0 != "try" || records) }
    }

    /// Whether a help session began with the solution already shown (`HelpSeed.solutionShownAt`).
    public static func solutionShown(_ config: InterviewConfig) -> Bool {
        config.isHelp && config.help?.solutionShownAt != nil
    }

    /// The room a session's sheet is rendered for: a help room whose solution was shown at the start is a lesson, as the engine's
    /// board room is (`InterviewEngine.boardRoom`).
    public static func sheetRoom(_ config: InterviewConfig) -> BoardRoom {
        solutionShown(config) ? .lesson : room(purpose: config.purpose)
    }

    /// The walk flag (`formats/sheet.json` session.build.walk): a lesson whose teacher walks the learner through it, on the
    /// question kinds that have a walkthrough's prompt (`PromptName.walks`). Its sheet says a group goes up as the teacher explains.
    public static func walks(_ config: InterviewConfig) -> Bool { PromptName.walks(config) }

    /// The record flag (`formats/sheet.json` session.build.record): a lesson on a question of kind function with
    /// board data, when the host found a Python 3 and gave the engine a recorder (`InterviewConfig.recordsRuns`). Only then does
    /// the session have try, list run and step with no stored runs, and record the learner's runs.
    public static func records(_ config: InterviewConfig) -> Bool {
        guard config.recordsRuns == true, config.isLearning, config.usesCues, config.dossier.sql == nil, !config.dossier.isDesign,
              !config.dossier.isBuildRound, case .function = config.dossier.signature else { return false }
        return true
    }

    /// The verbs the policy holds, out of `verbs`: every one under an off policy, else none. A held cue is dropped with no-right,
    /// silently.
    public static func held(policy: BoardDrawingPolicy, verbs: [String]) -> [String] {
        policy == .off ? verbs : []
    }

    /// When the session sheet says the session may draw: an interview's sheet names the moments (`formats/sheet.json` asked), a
    /// lesson's says nothing.
    public static func when(room: BoardRoom) -> SheetWhen {
        room == .interview ? .asked : .always
    }

    /// The room a session's board is in: Learn's is a lesson, help's is help, everything else an interview. Nothing opens a
    /// debrief yet. A help session whose solution is shown is in a lesson (`InterviewEngine.boardRoom`).
    public static func room(purpose: SessionPurpose) -> BoardRoom {
        switch purpose {
        case .learn: .lesson
        case .help: .help
        case .interview: .interview
        }
    }

    /// What a question has, from its facts' `has` (`formats/board.schema.json` facts). Anything missing is false.
    public static func has(facts: JSONValue) -> BoardHas {
        func flag(_ key: String) -> Bool { facts["has"]?[key]?.boolValue ?? false }
        return BoardHas(tests: flag("tests"), estimates: flag("estimates"), figures: flag("figures"), stages: flag("stages"))
    }

    /// How each input of a question is drawn, for the reader's check of a put's body (`formats/board.schema.json` now.inputs):
    /// each parameter by its draw's form, none when its type is never drawn, and each table as grid.
    public static func inputs(facts: JSONValue) -> [String: String] {
        var out: [String: String] = [:]
        for p in facts["params"]?.arrayValue ?? [] {
            guard let name = p["name"]?.stringValue else { continue }
            out[name] = p["draw"]?["form"]?.stringValue ?? "none"
        }
        for table in facts["tables"]?.arrayValue ?? [] {
            if let name = table["name"]?.stringValue, out[name] == nil { out[name] = "grid" }
        }
        return out
    }

}
