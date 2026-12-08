import Foundation

/// A `[BOARD …]` tag after the cue reader (`formats/board.schema.json` cueTag): its text as written, for history,
/// and the cues it kept, in written order. A tag with no cue left is none.
public struct CueTag: Codable, Sendable, Hashable {
    /// "[" + inner + "]", as the reply held it.
    public var text: String
    public var cues: [Cue]

    public init(text: String, cues: [Cue]) {
        self.text = text; self.cues = cues
    }
}

/// One cue: its verb, its text trimmed, and its args. Addresses stay raw strings; only the page reads them.
public struct Cue: Codable, Sendable, Hashable {
    public var verb: String
    public var text: String
    /// By verb, as `formats/board.schema.json` cue says. An empty object for a verb this client only reads.
    public var args: [String: JSONValue]

    public init(verb: String, text: String, args: [String: JSONValue] = [:]) {
        self.verb = verb; self.text = text; self.args = args
    }
}

/// One value of a put: a number keeps its source text, a quoted text loses its quotes and has its \x escapes filled, a bare word
/// is as written.
public struct CueValue: Codable, Sendable, Hashable {
    public enum Kind: String, Codable, Sendable, Hashable {
        case number = "n", text = "s", word = "w"
    }

    public var k: Kind
    public var t: String

    public init(k: Kind, t: String) {
        self.k = k; self.t = t
    }

    public var json: JSONValue { .object(["k": .string(k.rawValue), "t": .string(t)]) }
}

/// A cue the reader dropped, or the whole tag (an empty `cue`). Logged; in a lesson the model is told on its next turn.
public struct Drop: Codable, Sendable, Hashable {
    /// `formats/cues.json` tag.checks.order.
    public enum Code: String, Codable, Sendable, Hashable, CaseIterable {
        case badFormat = "bad-format"
        case newerFormat = "newer-format"
        case noRight = "no-right"
        /// A put the page would refuse for its body, as far as how the question's inputs are drawn tells (tag.checks bad-body).
        case badBody = "bad-body"
        case typedNumber = "typed-number"
        case tooLong = "too-long"
        /// A note whose words are all in its sentence (tag.checks echo): the reader's own code, never a figure's refusal.
        case echo = "echo"
        /// Not a check of the reader: the host drops a cue on a figure that is not on the board (reading.shown).
        case notShown = "not-shown"
        /// Not a check of the reader: the host drops a point the laser just made (reading.again).
        case again = "again"
        case tooMany = "too-many"
        /// Not a check of the reader: the host holds a try until its recording reaches the page, and drops it when the recording
        /// is refused or late (reading.notRun).
        case notRun = "not-run"
    }

    public var cue: String
    public var code: Code
    public var hint: String

    public init(cue: String, code: Code, hint: String) {
        self.cue = cue; self.code = code; self.hint = hint
    }

    /// Whether the cue was read to its addresses and dropped after: the codes that judge a well-formed cue the room may make by its
    /// words, its count or the board's state. A cue that was no cue, a verb this board lacks and one the room does not hold was
    /// never aimed at anything. A mark such a cue reaches is touched all the same (`formats/figure.json` marks.ageing).
    public var aimedAfterReading: Bool {
        switch code {
        case .typedNumber, .tooLong, .echo, .notShown, .again, .tooMany, .notRun: true
        case .badFormat, .newerFormat, .noRight, .badBody: false
        }
    }
}

/// How many cues, points and plain steps a reply has kept so far. The counts run across every tag of one reply.
public struct CueCounts: Codable, Sendable, Hashable {
    public var cues: Int
    public var points: Int
    /// Steps with no number, back or end kept so far (`formats/cues.json` tag.checks too-many): one step a reply. Left out of
    /// the JSON when 0, as `formats/board.schema.json` counts says.
    public var steps: Int

    public init(cues: Int = 0, points: Int = 0, steps: Int = 0) {
        self.cues = cues; self.points = points; self.steps = steps
    }

    enum CodingKeys: String, CodingKey { case cues, points, steps }

    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        cues = try c.decode(Int.self, forKey: .cues)
        points = try c.decode(Int.self, forKey: .points)
        steps = try c.decodeIfPresent(Int.self, forKey: .steps) ?? 0
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        try c.encode(cues, forKey: .cues)
        try c.encode(points, forKey: .points)
        if steps > 0 { try c.encode(steps, forKey: .steps) }
    }
}

/// What the reader knows when it reads a tag (`formats/board.schema.json` now).
public struct CueNow: Codable, Sendable, Hashable {
    public var room: BoardRoom
    public var has: BoardHas
    /// The client's verbs: `ClientInfo.verbs`.
    public var can: [String]
    /// The verbs the session's policy holds now.
    public var held: [String]
    /// Texts whose values a cue's words may hold, in any form `formats/cues.json` reading.forms reads: what the learner said and
    /// what the question states. The sentence below is given too.
    public var said: [String]
    /// The sentence the tag sits in, for the echo check; nil, the check is not made.
    public var sentence: String?
    public var counts: CueCounts
    /// How each input of the question is drawn (`formats/board.schema.json` now.inputs), for the check of a put's body
    /// (tag.checks bad-body); nil, that check is not made. `CueRights.inputs(facts:)` makes it from the facts.
    public var inputs: [String: String]?
    /// The learner's last turn (`formats/board.schema.json` now.turn): each number of a try's values must be in it
    /// (`formats/cues.json` reading.values). Nil, a try with values is dropped with typed-number.
    public var turn: String?

    public init(room: BoardRoom, has: BoardHas, can: [String], held: [String] = [], said: [String] = [], sentence: String? = nil,
                counts: CueCounts = CueCounts(), inputs: [String: String]? = nil, turn: String? = nil) {
        self.room = room; self.has = has; self.can = can; self.held = held; self.said = said; self.sentence = sentence; self.counts = counts
        self.inputs = inputs; self.turn = turn
    }
}

/// The reader's answer for one tag. `counts` is the reply's counts after it.
public struct CueRead: Codable, Sendable, Hashable {
    public var tag: CueTag?
    public var drops: [Drop]
    public var counts: CueCounts

    public init(tag: CueTag?, drops: [Drop], counts: CueCounts) {
        self.tag = tag; self.drops = drops; self.counts = counts
    }
}
