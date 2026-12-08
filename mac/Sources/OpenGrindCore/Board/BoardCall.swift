import Foundation

/// A call to the page's `window.opengrind.board.call` (`formats/board.schema.json` request). One entry point, beside
/// today's API: if nobody calls `open`, the page behaves as before.
public struct BoardRequest: Encodable, Sendable, Hashable {
    public enum Op: Sendable, Hashable {
        /// `runs` are the question's stored runs: sent in a lesson or a debrief, left out of an interview's open.
        case open(room: BoardRoom, facts: JSONValue, figures: [JSONValue], values: JSONValue, runs: [JSONValue] = [])
        /// `heading` is the title of the lesson step (or the stage) the tag is spoken in: a note with no named writes its lines under
        /// it in the notes column (`formats/figure.json` engine.column). Nil outside a lesson.
        case cue(seq: Int, tag: CueTag, heading: String? = nil)
        case report
        /// The teacher's reply numbered this was heard: sent once its line has played to its end, or was cut off, so the page fades
        /// what the line's last point left (`formats/cues.json` verbs.point), ages its marks and answers with its report. `aimed`
        /// holds the addresses of its cues dropped after their addresses were read, so a mark they reach is kept
        /// (`formats/figure.json` marks.ageing); left out when none.
        case reply(Int, aimed: [String] = [])
        case close
        /// A run the app recorded in the session (`formats/board.schema.json` run): the page holds it beside the stored ones and
        /// answers with `held`. A run with no walk is given one by the page.
        case trace(run: JSONValue)
        /// Lets go of every run of the learner's code the page holds and takes one on the board off; the page answers with its report.
        case forget
        /// What a try cue will run, as the reader kept it: the page answers with `args`.
        case args(cue: String)
        /// What `tag` would do after `tags`, the tags sent and not drawn yet, on a copy of the board (`formats/figure.json`
        /// engine.trial): the page answers `tried` and `through`, and draws nothing. `seqs` gives each of `tags` the seq it was
        /// sent as, or 0 when not sent yet, so the page never applies one twice. `figures` are the drawer's figures that have come
        /// and are not up yet: the page puts them up on the copy first.
        case trial(tags: [CueTag], seqs: [Int], tag: CueTag, figures: [DrawerFigure] = [])
        /// The drawer's reply to a draw cue (`formats/figure.json` engine.drawer): put up, or with `trial` only tried. The page
        /// answers `drawn` and, put up, its report.
        case figure(DrawerFigure)
    }

    public static let version = 1

    /// Any text the host chooses; the response carries it back.
    public var id: String
    public var op: Op
    /// Asks the page to post the response through the existing poster too, for a host that can't await a promise.
    public var post: Bool

    public init(id: String, op: Op, post: Bool = false) {
        self.id = id; self.op = op; self.post = post
    }

    /// The heading a lesson's note with no named goes under in the notes column (`formats/figure.json` engine.column): the title
    /// of the step being heard in a walkthrough, else the stage the room shows (a Socratic lesson has no steps); nil when neither.
    public static func noteHeading(lesson: LessonProgress?, stage: String?) -> String? {
        if let lesson, let i = lesson.current, lesson.titles.indices.contains(i) { return lesson.titles[i] }
        return stage
    }

    /// Opens a session on a question's board data.
    public static func open(id: String, room: BoardRoom, board: BoardData, post: Bool = false) -> BoardRequest {
        BoardRequest(id: id, op: openOp(room: room, board: board), post: post)
    }

    /// The `open` of a session in a room on a question's board data. An interview has no right to `run` or `step`, so it is sent
    /// no runs; a lesson and a debrief are sent the page's stored ones. Help opens the page as a lesson (`BoardRoom.pageRoom`).
    public static func openOp(room: BoardRoom, board: BoardData) -> Op {
        let room = room.pageRoom
        return .open(room: room, facts: board.facts, figures: board.figures, values: board.values, runs: room == .interview ? [] : board.runs)
    }

    enum CodingKeys: String, CodingKey {
        case v, id, op, post, room, facts, figures, values, runs, seq, tag, reply, aimed, run, forget, cue, tags, seqs
        case named, figure, said, trial, heading
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        try c.encode(Self.version, forKey: .v)
        try c.encode(id, forKey: .id)
        if post { try c.encode(true, forKey: .post) }
        switch op {
        case .open(let room, let facts, let figures, let values, let runs):
            try c.encode("open", forKey: .op)
            try c.encode(room, forKey: .room)
            try c.encode(facts, forKey: .facts)
            try c.encode(figures, forKey: .figures)
            try c.encode(values, forKey: .values)
            if !runs.isEmpty { try c.encode(runs, forKey: .runs) }
        case .cue(let seq, let tag, let heading):
            try c.encode("cue", forKey: .op)
            try c.encode(seq, forKey: .seq)
            try c.encode(tag, forKey: .tag)
            if let heading { try c.encode(heading, forKey: .heading) }
        case .report:
            try c.encode("report", forKey: .op)
        case .reply(let n, let aimed):
            try c.encode("reply", forKey: .op)
            try c.encode(n, forKey: .reply)
            if !aimed.isEmpty { try c.encode(aimed, forKey: .aimed) }
        case .close:
            try c.encode("close", forKey: .op)
        case .trace(let run):
            try c.encode("trace", forKey: .op)
            try c.encode(run, forKey: .run)
        case .forget:
            try c.encode("trace", forKey: .op)
            try c.encode("yours", forKey: .forget)
        case .args(let cue):
            try c.encode("args", forKey: .op)
            try c.encode(cue, forKey: .cue)
        case .trial(let tags, let seqs, let tag, let figures):
            try c.encode("trial", forKey: .op)
            try c.encode(tags, forKey: .tags)
            if seqs.contains(where: { $0 > 0 }) { try c.encode(seqs, forKey: .seqs) }
            try c.encode(tag, forKey: .tag)
            if !figures.isEmpty { try c.encode(figures, forKey: .figures) }
        case .figure(let drawn):
            try c.encode("figure", forKey: .op)
            try c.encode(drawn.cue, forKey: .cue)
            if let named = drawn.named { try c.encode(named, forKey: .named) }
            try c.encode(drawn.figure, forKey: .figure)
            if !drawn.said.isEmpty { try c.encode(drawn.said, forKey: .said) }
            if drawn.trial { try c.encode(true, forKey: .trial) }
        }
    }

    /// A run the app recorded, as the trace call brings it (`formats/board.schema.json` run): `args` by parameter name, as the
    /// question's tests store them, and no walk, which the page chooses (`formats/figure.json` steps.choose).
    public static func recordedRun(solution: String, test: String, args: [String: JSONValue], expected: JSONValue, trace: JSONValue) -> JSONValue {
        .object(["solution": .string(solution), "test": .string(test), "args": .object(args), "expected": expected, "trace": trace])
    }
}

/// The drawer's reply to a draw cue as the host brings it (`formats/board.schema.json` drawerFigure): the cue's text as the reader
/// kept it, its named, the reply as it came (never trusted: the page checks it), the learner's numbers the app named, and whether
/// it is only tried.
public struct DrawerFigure: Encodable, Sendable, Hashable {
    public var cue: String
    public var named: String?
    public var figure: JSONValue
    public var said: [String: Double]
    public var trial: Bool

    public init(cue: String, named: String? = nil, figure: JSONValue, said: [String: Double] = [:], trial: Bool = false) {
        self.cue = cue; self.named = named; self.figure = figure; self.said = said; self.trial = trial
    }

    enum CodingKeys: String, CodingKey { case cue, named, figure, said, trial }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        try c.encode(cue, forKey: .cue)
        if let named { try c.encode(named, forKey: .named) }
        try c.encode(figure, forKey: .figure)
        if !said.isEmpty { try c.encode(said, forKey: .said) }
        if trial { try c.encode(true, forKey: .trial) }
    }
}

/// One call to the board page's engine and its answer, nil when the page did not answer: how the session makes the trace and args
/// calls. The room passes its own chain of calls, so a call reaches the page in order with the cues.
public typealias BoardPageCall = @Sendable (BoardRequest.Op) async -> BoardResponse?

/// The page's answer (`formats/board.schema.json` response). On ok false, `error` says why.
public struct BoardResponse: Decodable, Sendable, Hashable {
    public var v: Int
    public var id: String
    public var ok: Bool
    /// After open: `formats/client.json` as the page has it.
    public var engine: ClientInfo?
    public var seq: Int?
    public var results: [BoardResult]?
    public var report: BoardReport?
    public var error: BoardCallError?
    /// The answer to `args`.
    public var args: BoardArgs?
    /// The answer to a trace call with a run.
    public var held: BoardHeld?
    /// The answer to reply: each mark or note that aged off (`formats/figure.json` engine.effects).
    public var effects: [BoardEffect]?
    /// The answer to trial: each tag's results, the tags first and the new tag last (`formats/figure.json` engine.trial).
    public var tried: [[BoardResult]]?
    /// With tried: the last seq the page had applied when it tried.
    public var through: Int?
    /// The answer to figure: the draw cue's result for the drawer's figure (`formats/board.schema.json` response drawn).
    public var drawn: BoardResult?
}

/// One thing a cue did to the board, typed (`formats/board.schema.json` effect, `formats/figure.json` engine.effects).
public struct BoardEffect: Codable, Sendable, Hashable {
    public var kind: String
    public var figure: String
    public var id: String?
    public var reason: String?
    public var parts: Int?
    public var step: Int?
    /// On replaced: the cue that would have kept both figures.
    public var fix: BoardFix?
    /// On fallback: what a mark with no room was drawn as instead, pointer, line or point (`formats/figure.json` marks.fallback).
    public var became: String?

    public init(kind: String, figure: String, id: String? = nil, reason: String? = nil, parts: Int? = nil, step: Int? = nil, fix: BoardFix? = nil,
                became: String? = nil) {
        self.kind = kind; self.figure = figure; self.id = id; self.reason = reason; self.parts = parts; self.step = step; self.fix = fix
        self.became = became
    }
}

/// A cue that works where another was refused, or would have kept what it replaced (`formats/board.schema.json` fix): its text
/// as a tag holds it, cues joined by ";". `sure` only when exactly one reading fits and it keeps all the cue asked for.
public struct BoardFix: Codable, Sendable, Hashable {
    public var cue: String
    public var sure: Bool

    public init(cue: String, sure: Bool) { self.cue = cue; self.sure = sure }
}

/// What a try cue will run (`formats/board.schema.json` response args): the solution and test, whether the page already holds that
/// run, and for given values every argument by parameter name; or the cue's refusal, as a cue's result gives it.
public enum BoardArgs: Decodable, Sendable, Hashable {
    case will(cue: String, solution: String, test: String, held: Bool, args: [String: JSONValue]?)
    case refused(BoardResult)

    enum CodingKeys: String, CodingKey { case cue, ok, solution, test, held, args }

    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        if try c.decode(Bool.self, forKey: .ok) {
            self = .will(cue: try c.decode(String.self, forKey: .cue), solution: try c.decode(String.self, forKey: .solution),
                         test: try c.decode(String.self, forKey: .test), held: try c.decode(Bool.self, forKey: .held),
                         args: try c.decodeIfPresent(JSONValue.self, forKey: .args)?.objectValue)
        } else {
            self = .refused(try BoardResult(from: decoder))
        }
    }
}

/// The run the page holds after a trace call (`formats/board.schema.json` response held): as facts.runs lists one, with its walk;
/// or the refusal that kept it from holding the run.
public enum BoardHeld: Decodable, Sendable, Hashable {
    case holds(Held)
    case refused(code: String, at: String, hint: String)

    public struct Held: Decodable, Sendable, Hashable {
        public var solution: String
        public var test: String
        public var walk: Walk
        public var steps: Int
        public var shows: [String]

        public init(solution: String, test: String, walk: Walk, steps: Int, shows: [String]) {
            self.solution = solution; self.test = test; self.walk = walk; self.steps = steps; self.shows = shows
        }
    }

    /// How the run is stepped (`formats/figure.json` steps.choose).
    public struct Walk: Decodable, Sendable, Hashable {
        public var steps: String
        public var loop: Int?
        public var fn: String?

        public init(steps: String, loop: Int? = nil, fn: String? = nil) {
            self.steps = steps; self.loop = loop; self.fn = fn
        }
    }

    enum CodingKeys: String, CodingKey { case ok, code, at, hint }

    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        if try c.decodeIfPresent(Bool.self, forKey: .ok) == false {
            self = .refused(code: try c.decode(String.self, forKey: .code), at: try c.decode(String.self, forKey: .at),
                            hint: try c.decode(String.self, forKey: .hint))
        } else {
            self = .holds(try Held(from: decoder))
        }
    }
}

public struct BoardCallError: Codable, Sendable, Hashable {
    public enum Code: String, Codable, Sendable, Hashable {
        case badRequest = "bad-request"
        case notOpen = "not-open"
        case newerFormat = "newer-format"
    }

    public var code: Code
    public var hint: String
}

/// What became of one cue. `code` is one of `formats/figure.json`'s refusal codes.
public struct BoardResult: Codable, Sendable, Hashable {
    public var cue: String
    public var ok: Bool
    public var did: String?
    public var code: String?
    public var at: String?
    public var have: Double?
    public var limit: Double?
    public var hint: String?
    /// What a done cue did, typed; nil from a page older than effects.
    public var effects: [BoardEffect]?
    /// For a refused cue, a cue that works there, when a rule finds one.
    public var fix: BoardFix?

    public init(cue: String, ok: Bool, did: String? = nil, code: String? = nil, at: String? = nil, have: Double? = nil, limit: Double? = nil,
                hint: String? = nil, effects: [BoardEffect]? = nil, fix: BoardFix? = nil) {
        self.cue = cue; self.ok = ok; self.did = did; self.code = code; self.at = at; self.have = have; self.limit = limit; self.hint = hint
        self.effects = effects; self.fix = fix
    }

    /// The reason the room hands to `drawingFailed`: "<code>: <hint>".
    public var failure: String? { ok ? nil : "\(code ?? "refused"): \(hint ?? "")" }
}
