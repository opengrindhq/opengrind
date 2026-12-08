import Foundation
import Testing
@testable import OpenGrindCore

extension ClientInfo {
    /// The client's verbs as a session that records nothing gets them: `CueRights` gives try only with the record flag.
    static var unrecordedVerbs: [String] { current.verbs.filter { $0 != "try" } }
}

/// The cue reader and the rights beside it (R1, R2, R16), past what the conformance set checks: the args each
/// verb gets, and what each drawing policy holds.
@Suite struct CueReaderTests {
    static let formats = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent()
        .deletingLastPathComponent().deletingLastPathComponent().appendingPathComponent("formats")

    static func object(_ name: String) throws -> [String: Any] {
        try #require(try JSONSerialization.jsonObject(with: Data(contentsOf: formats.appendingPathComponent(name))) as? [String: Any])
    }

    static let everything = BoardHas(tests: true, estimates: true, figures: true, stages: true)

    static func lesson(said: [String] = []) -> CueNow {
        CueNow(room: .lesson, has: everything, can: ClientInfo.current.verbs, said: said)
    }

    /// A card whose words are all in its sentence is dropped with echo and a hint the model can act on (tag.checks echo); one that
    /// adds a word is kept, and with no sentence nothing is checked. A line of a lesson's notes column may restate its sentence.
    @Test func aNoteThatOnlyEchoesItsSentenceIsDropped() {
        var now = Self.lesson()
        now.room = .debrief
        now.sentence = "So we hash the link, then we store it."
        let echo = CueReader.read(#"BOARD note "Hash, then STORE!""#, now: now)
        #expect(echo.tag == nil)
        #expect(echo.drops.map(\.code) == [.echo])
        #expect(echo.drops.first?.hint.contains("what the sentence doesn't") == true)
        #expect(CueReader.read(#"BOARD note "hash then store in one table""#, now: now).tag?.cues.count == 1)
        #expect(CueReader.read(#"BOARD note "hash then store""#, now: Self.lesson()).tag?.cues.count == 1)
        // R2 of round three: an interviewer's note may restate the scenario its sentence gives.
        var interview = now
        interview.room = .interview
        #expect(CueReader.read(#"BOARD note "Hash, then STORE!""#, now: interview).tag?.cues.count == 1)
        var lesson = now
        lesson.room = .lesson
        #expect(CueReader.read(#"BOARD note "Hash, then STORE!""#, now: lesson).tag?.cues.count == 1)
        #expect(CueReader.read(#"BOARD note "Hash, then STORE!" named card"#, now: lesson).drops.map(\.code) == [.echo])
    }

    /// R7 and R5 of round three: a figure written with _ or in mixed case is read as its id; a placeholder in capitals is not, and
    /// the hint says it is one.
    @Test func aFigureInAnotherSpellingIsReadAsItsIdAndAPlaceholderIsNamed() {
        let read = CueReader.read("BOARD show yard_workers; point Yard_Workers:2", now: Self.lesson())
        #expect(read.tag?.cues.map(\.text) == ["show yard-workers", "point yard-workers:2"])
        #expect(read.tag?.cues.first?.args["figure"]?.stringValue == "yard-workers")
        let placeholder = CueReader.read("BOARD show F", now: Self.lesson())
        #expect(placeholder.tag == nil)
        #expect(placeholder.drops.first?.hint.contains("F is a placeholder") == true)
    }

    /// C2 of round four: a note longer than the words token is too-long, with the limit and the length sent, in a lesson and an
    /// interview; before, it was bad-format with only its first 60 characters echoed. Every other bad-format says what failed.
    @Test func aNoteTooLongSaysTheLimitAndTheLengthAndEveryBadFormatSaysWhatFailed() {
        let long = String(repeating: "w", count: 83)
        for room in [BoardRoom.lesson, .interview] {
            let now = CueNow(room: room, has: Self.everything, can: ClientInfo.current.verbs, said: [])
            let read = CueReader.read("BOARD note \"\(long)\"", now: now)
            #expect(read.tag == nil)
            #expect(read.drops.map(\.code) == [.tooLong], "\(room)")
            #expect(read.drops.first?.hint == "words in double quotes are at most 60 characters as written, and these have 83")
        }
        #expect(CueReader.read("BOARD point \"\(long)\"", now: Self.lesson()).drops.map(\.code) == [.tooLong])
        let noVerb = CueReader.read("BOARD array a 3", now: Self.lesson())
        #expect(noVerb.drops.first?.hint == "array is no verb: a cue starts with one of the verbs the session sheet lists")
        let noForm = CueReader.read("BOARD pointer f:4", now: Self.lesson())
        #expect(noForm.drops.map(\.code) == [.badFormat])
        #expect(noForm.drops.first?.hint == "pointer stops before its form is whole: next it takes WORDS (a few words in double quotes); "
            + "a pointer is written like pointer f:4 \"here\"")
        // A bare word holds signs and digits, and stays a word (reading.values).
        let wide = CueReader.read("BOARD put s = 1+4 x1 n-1 3.5K / -3 2.5", now: Self.lesson())
        #expect(wide.drops.isEmpty)
        #expect(CueReader.value("1+4").k == .word && CueReader.value("-x").k == .word && CueReader.value("-3").k == .number)
    }

    /// Every good tag of formats/cues.json that this client keeps gets args with exactly the keys formats/board.schema.json allows
    /// its verb, and every key it requires; the values of a put are typed values.
    @Test func everyKeptCueHasTheArgsTheSchemaGivesItsVerb() throws {
        let cues = try Self.object("cues.json")
        let schema = try Self.object("board.schema.json")
        let defs = try #require(schema["$defs"] as? [String: Any])
        let cue = try #require(defs["cue"] as? [String: Any])
        // verb → (allowed keys, required keys, no keys at all)
        var shapes: [String: (allowed: Set<String>, required: Set<String>, none: Bool)] = [:]
        for rule in cue["allOf"] as? [[String: Any]] ?? [] {
            let verbRule = ((rule["if"] as? [String: Any])?["properties"] as? [String: Any])?["verb"] as? [String: Any]
            let verbs = (verbRule?["const"] as? String).map { [$0] } ?? verbRule?["enum"] as? [String] ?? []
            let args = (((rule["then"] as? [String: Any])?["properties"] as? [String: Any])?["args"] as? [String: Any]) ?? [:]
            let shape = (Set((args["properties"] as? [String: Any] ?? [:]).keys), Set(args["required"] as? [String] ?? []), args["maxProperties"] as? Int == 0)
            for verb in verbs { shapes[verb] = shape }
        }
        let good = try #require(cues["good"] as? [String])
        var kept = 0
        for tag in good {
            let read = CueReader.read(String(tag.dropFirst().dropLast()), now: Self.lesson(said: CueReader.typedNumbers(tag)))
            for c in read.tag?.cues ?? [] {
                kept += 1
                let shape = try #require(shapes[c.verb], "\(c.verb) has a rule in the schema")
                let keys = Set(c.args.keys)
                #expect(keys.isSubset(of: shape.allowed) && shape.required.isSubset(of: keys), "\(c.text): \(keys.sorted())")
                if shape.none { #expect(keys.isEmpty) }
                if case .array(let sets)? = c.args["sets"] {
                    for set in sets {
                        for row in set["rows"]?.arrayValue ?? [] {
                            for value in row.arrayValue ?? [] {
                                #expect(["n", "s", "w"].contains(value["k"]?.stringValue ?? ""), "\(c.text)")
                                #expect(value["t"]?.stringValue != nil)
                            }
                        }
                    }
                }
            }
        }
        #expect(kept > 0)
    }

    /// Args by place: the grammar's own words separate them, quotes go and escapes are filled, addresses stay as written.
    @Test func argsAreReadByPlace() throws {
        func args(_ inner: String) throws -> [String: JSONValue] {
            let read = CueReader.read(inner, now: Self.lesson(said: CueReader.typedNumbers(inner)))
            #expect(read.drops.isEmpty, "\(inner): \(read.drops)")
            return try #require(read.tag?.cues.first?.args)
        }
        #expect(try args("BOARD show f:g") == ["figure": "f", "upto": "g"])
        #expect(try args("BOARD add f:#3") == ["figure": "f", "part": "#3"])
        #expect(try args("BOARD add f:3") == ["figure": "f", "part": "3"])
        #expect(try args("BOARD add f:g") == ["figure": "f", "group": "g"])
        #expect(try args("BOARD see in.a as row named b") == ["scope": "in", "name": "a", "view": "row", "named": "b"])
        #expect(try args("BOARD see a") == ["scope": .null, "name": "a"])
        #expect(try args("BOARD see out") == ["scope": "out"])
        #expect(try args(#"BOARD put a = 1 -2 "x, y", b = w / null as grid"#) == [
            "sets": [
                ["name": "a", "rows": [[["k": "n", "t": "1"], ["k": "n", "t": "-2"], ["k": "s", "t": "x, y"]]]],
                ["name": "b", "rows": [[["k": "w", "t": "w"]], [["k": "w", "t": "null"]]]],
            ],
            "view": "grid",
        ])
        #expect(try args(#"BOARD pointer f:"a b" "here \x5bx\x5d" named p"#) == ["where": #"f:"a b""#, "words": "here [x]", "named": "p"])
        #expect(try args("BOARD highlight a b as good named h") == ["where": ["a", "b"], "tone": "good", "named": "h"])
        #expect(try args("BOARD cross a b") == ["where": ["a", "b"]])
        #expect(try args(#"BOARD arrow a to g:b "w""#) == ["from": "a", "to": "g:b", "words": "w"])
        #expect(try args("BOARD bracket a to b named k") == ["from": "a", "to": "b", "named": "k"])
        #expect(try args("BOARD unmark f:k") == ["figure": "f", "mark": "k"])
        #expect(try args("BOARD clear") == [:])
        #expect(try args(#"BOARD note "w" named n"#) == ["words": "w", "named": "n"])
        // A note's lines are joined by a line break; put takes part by part and named after its view (formats/cues.json).
        #expect(try args(#"BOARD note "one" "two" named n"#) == ["words": "one\ntwo", "named": "n"])
        #expect(try args("BOARD put a = 1 2 as array part by part named f") == [
            "sets": [["name": "a", "rows": [[["k": "n", "t": "1"], ["k": "n", "t": "2"]]]]], "view": "array", "parts": true, "named": "f",
        ])
        #expect(try args("BOARD put a = 1, b = 2 named f") == [
            "sets": [["name": "a", "rows": [[["k": "n", "t": "1"]]]], ["name": "b", "rows": [[["k": "n", "t": "2"]]]]], "named": "f",
        ])
        #expect(try args(#"BOARD picture p "w" q named r"#) == ["items": [["name": "p", "words": "w"], ["name": "q"]], "named": "r"])
    }

    @Test func aNoteOfEmptyLinesIsBadFormat() {
        let got = CueReader.read(#"BOARD note "\x0a" "\x0a"; note "a" "\x0a""#, now: Self.lesson())
        #expect(got.drops.map(\.code) == [.badFormat])
        #expect(got.tag?.cues.count == 1)
    }

    @Test func countsRunAcrossTheTagsOfAReply() {
        var now = Self.lesson()
        let most = 8
        for i in 0..<most {
            let read = CueReader.read("BOARD clear", now: now)
            #expect(read.drops.isEmpty, "cue \(i)")
            now.counts = read.counts
        }
        let read = CueReader.read("BOARD clear; point a", now: now)
        #expect(read.drops.map(\.code) == [.tooMany])
        #expect(read.tag?.cues.map(\.verb) == ["point"], "a point counts toward points only")
        #expect(read.counts == CueCounts(cues: most, points: 1))
    }

    /// The host's own check (the interview's leak check) drops a cue before it is counted, so it takes no place from a later one.
    @Test func aWithheldCueCountsTowardNothing() {
        var now = Self.lesson()
        let most = 8
        now.counts = CueCounts(cues: most - 1)
        let inner = #"BOARD note "w"; clear"#
        #expect(CueReader.read(inner, now: now).drops.map(\.code) == [.tooMany], "unwithheld, the second cue is one too many")
        let read = CueReader.read(inner, now: now) { $0.hasPrefix("note") ? "withheld" : nil }
        #expect(read.drops.map(\.code) == [.noRight] && read.drops.first?.hint == "withheld")
        #expect(read.tag?.cues.map(\.verb) == ["clear"])
        #expect(read.counts == CueCounts(cues: most))
    }

    @Test func aWholeTagDropIsOneDropWithNoCue() {
        let read = CueReader.read("BOARD show f;", now: Self.lesson())
        #expect(read.tag == nil)
        #expect(read.drops.count == 1 && read.drops[0].cue.isEmpty && read.drops[0].code == .badFormat)
        #expect(read.counts == CueCounts())
    }

    // MARK: - Rights and the policy (R16)

    /// Only an off policy holds a verb: whether a turn asks for a drawing is the model's to judge by meaning, not a phrase
    /// list's (note of 14 Nov). An interview's sheet names the moments; a lesson's says nothing.
    @Test func onlyAnOffPolicyHoldsAndAnInterviewsSheetNamesTheMoments() {
        let verbs = ClientInfo.current.verbs
        #expect(CueRights.held(policy: .off, verbs: verbs) == verbs)
        for policy in BoardDrawingPolicy.allCases where policy != .off {
            #expect(CueRights.held(policy: policy, verbs: verbs).isEmpty, "\(policy)")
        }
        #expect(CueRights.when(room: .interview) == .asked)
        #expect(CueRights.when(room: .lesson) == .always && CueRights.when(room: .debrief) == .always)
        #expect(CueRights.verbs(room: .lesson, has: Self.everything, policy: .off).isEmpty)
        let allowed = verbs.filter(CueReader.rights(room: .lesson, has: Self.everything).contains)
        let lesson = CueRights.verbs(room: .lesson, has: Self.everything, policy: .teaching)
        #expect(lesson == allowed.filter { $0 != "try" }, "in the client's order, and try only with the record flag")
        #expect(CueRights.verbs(room: .lesson, has: Self.everything, policy: .teaching, records: true) == allowed)
    }

    @Test func hasComesFromTheFacts() {
        let facts: JSONValue = ["has": ["tests": true, "estimates": false, "figures": true]]
        #expect(CueRights.has(facts: facts) == BoardHas(tests: true, estimates: false, figures: true, stages: false))
        #expect(CueRights.has(facts: .object([:])) == BoardHas())
        #expect(CueRights.room(purpose: .learn) == .lesson && CueRights.room(purpose: .interview) == .interview)
    }
}
