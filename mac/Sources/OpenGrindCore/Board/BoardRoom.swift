import Foundation

/// Where a board session is: a lesson, a debrief, help or an interview (`formats/cues.json` rights.rooms). A debrief has a
/// lesson's rights and limits; nothing in the app opens one yet. Help has a lesson's rights and limits, with what
/// `formats/cues.json` reading.help holds back until the solution is shown; the page never reads it.
public enum BoardRoom: String, Codable, Sendable, Hashable, CaseIterable {
    case lesson, debrief, help, interview

    /// The key of `formats/cues.json` tag.most and tag.points: a debrief and help count as a lesson.
    public var limitsKey: String { self == .interview ? "interview" : "lesson" }

    /// The room the board page is opened in (`formats/board.schema.json` pageRoom): help is performed as a lesson.
    public var pageRoom: BoardRoom { self == .help ? .lesson : self }
}

/// What a question has, which decides the rights with the room (`formats/cues.json` rights.has).
public struct BoardHas: Codable, Sendable, Hashable {
    public var tests: Bool
    public var estimates: Bool
    public var figures: Bool
    public var stages: Bool

    public init(tests: Bool = false, estimates: Bool = false, figures: Bool = false, stages: Bool = false) {
        self.tests = tests; self.estimates = estimates; self.figures = figures; self.stages = stages
    }
}
