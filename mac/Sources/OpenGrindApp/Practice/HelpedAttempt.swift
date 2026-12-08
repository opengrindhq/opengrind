import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession

/// The one seam help joins through: the place a person asks for help, whether it makes an attempt (a coding or
/// Build practice room) or not (a system design page, a card, a story). It says what the session runs on, what the teacher starts
/// from, what the help room takes over while help is on, and takes it all back when help leaves.
///
/// The app does the rest the same way for every place: Ask Sam calls `AppModel.askForHelp`, the sheet is `HelpStartSheet` over
/// a `SetupModel` made for help, Start puts Learn's room over the place (`AppModel.enterHelp`), and Turn off help, Back or the
/// failure card's Back puts it back (`AppModel.turnOffHelp`).
@MainActor protocol HelpedAttempt: AnyObject {
    /// The question, by its catalog id.
    var helpQuestionID: String { get }
    var helpIsRandom: Bool { get }
    /// The dossier the help session runs on, already in the round help teaches (a Build question's format); nil when this
    /// question has nothing for a teacher to work from, so no Ask Sam.
    var helpDossier: ProblemDossier? { get }
    var helpLanguage: CodeLanguage { get }
    /// A system design page's question, which the setup reads for its level and its catalog entry; nil in every other place.
    var helpDesign: SystemDesignListing? { get }
    /// The help sessions this attempt has kept so far, which the next one continues before History has them.
    var helpSessions: [String] { get }
    /// Help may start here now: nothing finished, and help not on already.
    var acceptsHelp: Bool { get }
    /// The work as it stands, for the teacher to join from, with what History has of the question (`earlier`, `past`).
    func helpSeed(earlier: [HelpSeed.EarlierHelp], past: [HelpSeed.PastAttempt]) async -> HelpSeed
    /// What the help room takes over while help is on, read as Start is pressed. A part left nil is the room's own.
    var helpHandover: HelpHandover { get }
    /// Help joined: from now until `helpEnded`, what is done here (a hint opened, the solution shown) is told through `link`.
    func helpJoined(_ link: HelpLink)
    /// The teacher gave hint `level`: the place's own hints move on to it. Not told back.
    func hintGiven(level: Int)
    /// A run made in the help room, which counts as the attempt's own.
    func helpRun(code: String, result: RunResult)
    /// Help has left: the work comes back as the room leaves it.
    func helpEnded(_ back: HelpHandback) async
    /// The help session just ended was saved as `id` (nil if it wasn't): an attempt lists it, and counts as with help.
    func helpSessionSaved(_ id: String?)
}

extension HelpedAttempt {
    var helpDesign: SystemDesignListing? { nil }
    /// A card or a story keeps none itself: its help sessions are found in History by question.
    var helpSessions: [String] { [] }
}

/// What a help room takes over from the place it joined, and gives back (`HelpHandback`). The editor goes across whole, so undo
/// and the cursor come along; the board goes as its drawing, which the help room's own board opens with and the models see.
struct HelpHandover {
    /// The editor page, with every file open.
    var editor: EditorController?
    /// Every language's draft.
    var drafts: EditorDrafts?
    /// The code on screen as last reported, the bundle of a Build project.
    var code: String?
    /// A Build project: its files, tabs and the file on screen.
    var buildFiles: BuildFiles?
    /// The problem panel as the place shows it: its hints, its solution, a Build room's stages.
    var statement: (any StatementSource)?
    /// The drawing, and the last picture of it.
    var boardScene: String?
    var boardPicture: BoardSnapshot?
    /// The pane the place had on screen.
    var pane: PanelPane?
    /// The place's own clock, seconds into the attempt: a language switch in the help room is stamped on it.
    var clock: (() -> TimeInterval)?
    /// A card or a story: what the help room shows in place of the editor.
    var talk: TalkPlace?
}

/// What a help room gives back as it leaves.
struct HelpHandback {
    var drafts: EditorDrafts?
    var code: String?
    var buildFiles: BuildFiles?
    /// The drawing, when anything was drawn in the help room (the teacher's drawings included).
    var boardScene: String?
}

/// What the place tells a help session while it is on: the hints the person opens and the solution shown. Set by the app when
/// help joins and cleared when it leaves, so the place on its own has nothing that reaches a model.
struct HelpLink {
    var hintShown: (Int) -> Void
    var solutionShown: () -> Void
}
