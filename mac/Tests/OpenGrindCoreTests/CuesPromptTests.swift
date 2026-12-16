import CryptoKit
import Foundation
import Testing
@testable import OpenGrindCore

/// The prompts of a session with board data: the board part of its room with the session sheet filled in, and
/// their sizes. Its own snapshots; PromptSnapshotTests pins every prompt of a question with no board data.
///
/// Record: `OPENGRIND_RECORD_CUES_SNAPSHOT=1 swift test --filter CuesPromptTests` rewrites the fixture
/// (`shared/fixtures/prompts/cues-snapshot.json`). The talker and thinker rows
/// take their verbs from `CueRights`, so they move when its mapping does; the cuesPart rows are given this build's verbs.
/// - 15 Nov: every key re-recorded when put's line in both rooms' parts showed two inputs as a put each; `cuesPart.lesson.runs` also took the new walking rules. The learn thinker's runs line joins only
///   with runs, so no thinker key moved for it.
/// - 18 Nov: the `*.build*.help` keys recorded, and both `thinker.build*.learn` keys re-recorded for the
///   Build lesson thinker's evidence line (PromptSnapshotTests has the note).
/// - 18 Nov: the `*.hld.help` and `*.ml.help` keys recorded. No other key moved.
/// - 20 Nov: every key re-recorded when the board's grammar moved from the parts into the session sheet, made from the formats,
///   with names of the teacher's own, every view, more worked lines and every run within a budget; a help room's sheet lists
///   no try and only the wrong ideas' runs, and the lessons' words on figures follow the question's menu. Re-recorded again the
///   same day when board-needs (P1) merged: its syntax in the grammar, each input's own views, and what a view reads; and
///   again when each teach part came to depend on the room's rights and a help room took only example groups and no try.
/// - 20 Nov, from simulated sessions: the keys re-recorded when both rooms' parts took judgment lines on the board's own limits, a
///   learner who can't see a figure that is up, a label matching its part, and an interviewer's names and notes; and again when
///   the board fixes' teach words (one value a one-item row in lists in line, cards that pile up) merged with them.
/// - 20 Nov, board-fr3: every key re-recorded when the sheet's LINES said the lines have spaces between and a draw's REQUEST
///   went from 200 to 360 characters.
/// - 20 Nov, from the built app: every key re-recorded when both rooms' line on a learner who can't see something said what to
///   do when it isn't on the board (say plainly that it didn't come).
/// - 2 Dec: the walkthrough's keys recorded: `cuesPart.lesson.walk` (its own part, `cues-lesson-walk.md`, and the sheet's walk
///   words) and `talker.hld.walk`, `talker.ml.walk`. No other key moved: a lesson's sheet and part are unchanged.
/// - 2 Dec: `talker.hld.walk` and `talker.ml.walk` re-recorded when the walkthrough teacher's stretches were made short and its
///   return after a question explicit. No other key moved.
/// - 3 Dec: `talker.build.walk` recorded: the Build walkthrough's teacher on a board with a menu (`build-learn-walk-figures-menu-*.md`).
///   No other key moved.
/// - 3 Dec: the four `talker.*.walk` keys re-recorded when the walkthrough teachers' answers to doubts, restatements and first
///   sentences were tightened. No other key moved.
/// - 3 Dec: the four `talker.*.walk` keys re-recorded when the walkthrough teachers' checks, step endings and hand-over to Your
///   turn were tightened. No other key moved.
/// - 3 Dec: the four `talker.*.walk` keys re-recorded when the walkthrough teachers' board part took colour meaning, row titles,
///   clearing and worked counterexamples. No other key moved.
/// - 3 Dec: `talker.coding.walk` and `talker.build.walk` re-recorded when the outlines opened on the idea on a small example and the
///   big picture. No other key moved.
/// - 3 Dec: every Learn teacher's and second mentor's key re-recorded (walkthrough, Socratic and help, and `cuesPart.lesson.walk`)
///   when the teachers were written for someone meeting the topic for the first time: every word explained, small stretches,
///   one story, the big picture first, and each point written as an unnamed note. No interviewer key moved.
/// - 3 Dec, from judged sims: every Learn teacher's key and `cuesPart.lesson.walk` re-recorded when the teachers put a
///   word's meaning before its name, answer the question asked first, keep a short big picture and two numbers a stretch.
/// - 3 Dec, judged round 2: the Learn teachers' keys re-recorded when they took plain words in a special sense as new, one
///   sum a stretch in a chain, each big-picture group's boxes said in a clause, no repeated note, and no second show of a lit part.
/// - 4 Dec: the Socratic `talker.*.learn` and `talker.*.help` keys re-recorded when the Learn teachers were told to judge what was
///   actually said and never ask a missed question again. No other key moved.
/// - 5 Dec: `talker.build.walk` re-recorded when the Build walkthrough took the lesson's shape on the class map, a class opened
///   in place and a twist's change shown on the map. No other key moved.
/// - 7 Dec: the `talker.hld.*` and `talker.ml.*` learn and walk keys re-recorded when design lessons explained the question
///   first, and the five Build teacher keys with them (their words on parts changed on 6 Dec without a record).
/// - 8 Dec: `talker.coding.walk` and `talker.coding.learn` re-recorded when a wrong idea's step took its recorded case and
///   run, and the teachers say those numbers as given. No other key moved.
/// - 8 Dec, evening: the DSA lesson's steps say how much to show and each approach's cost, a step's recorded run is spelled
///   out step by step, the teachers correct only against a run or given values, say costs in notation, and a Socratic lesson
///   asks for each cost; `talker.coding.*` and `talker.sql.*` (learn, help, walk) re-recorded. No other key moved.
/// - 8 Dec, night: the DSA lesson's recap carries each approach's cost, the best way's moves worked by hand are passed in one
///   line by "Watch it run", and the idea is said in full once and called by its short name after; `talker.coding.learn` and
///   `talker.coding.walk` re-recorded. No other key moved.
@Suite struct CuesPromptTests {
    /// The digests recorded, in `shared/fixtures/prompts/cues-snapshot.json`, which the Windows app's twin of this test reads too.
    static let fixture = URL(fileURLWithPath: #filePath).deletingLastPathComponent()
        .appending(path: "../../../shared/fixtures/prompts/cues-snapshot.json").standardized
    static let expected: [String: String] =
        (try? JSONDecoder().decode([String: String].self, from: Data(contentsOf: fixture))) ?? [:]

    static let prompts = URL(fileURLWithPath: #filePath).deletingLastPathComponent()
        .appending(path: "../../Sources/OpenGrindCore/Resources/Prompts").standardized
    static let sheets = URL(fileURLWithPath: #filePath).deletingLastPathComponent()
        .appending(path: "../../../jobs/verify/conformance/sheets").standardized

    /// Facts made up for the snapshots, in neutral words: no question's names or values, so the snapshots move only when the
    /// prompts or the sheet's rules do.
    static let facts = SheetFacts(json: [
        "kind": "function",
        "params": [[
            "name": "a", "type": "list<int>", "passed": true, "drawn": "drawn as a row", "draw": ["form": "row"], "figure": "a",
            "values": "1 2", "one": "0", "pair": ["0", "1"],
        ]],
        "class": nil, "tables": [], "example": nil,
        "tests": ["t-a", "t-b"], "solutions": ["s-a"], "wrong": [["w-a", "t-b"]],
        "assumptions": [], "formulas": [], "stages": [],
        "figures": [["id": "f-a", "parts": ["p-a", "p-b"], "groups": ["g-a"]]],
        "pictures": [], "views": ["run": ["row"], "norun": ["row"]],
        "see": "a", "put": ["a", "1 2"], "data": ["a", "a", "0", ["0", "1"]],
        "has": ["tests": true, "estimates": false, "figures": true, "stages": false],
    ])

    static let board = BoardData(facts: facts.json)

    /// The same facts with two runs listed (facts.runs), so the lesson's part holds how to walk one.
    static let factsWithRuns: SheetFacts = {
        guard case .object(var json) = facts.json else { fatalError("the snapshot facts are an object") }
        json["runs"] = [
            ["solution": "s-a", "test": "t-a", "steps": 4, "by": "loop", "shows": ["a", "variables"]],
            ["solution": "w-a", "test": "t-b", "steps": 3, "by": "call", "fn": "f", "shows": ["a", "calls"], "wrong": true],
        ]
        return SheetFacts(json: .object(json))
    }()

    enum Kind: String, CaseIterable {
        case coding, sql, hld, ml, buildStaged, buildClassic
        var dossier: ProblemDossier {
            switch self {
            case .coding: Fixtures.dossier
            case .sql: Fixtures.sqlDossier
            case .hld: Fixtures.designDossier
            case .ml: Fixtures.mlDossier
            case .buildStaged: Fixtures.buildDossier(format: .implementation)
            case .buildClassic: Fixtures.buildDossier(format: .classic)
            }
        }
    }

    static func config(_ kind: Kind, _ purpose: SessionPurpose, _ drawing: BoardDrawingPolicy?, _ strictness: Strictness, board: BoardData?) -> InterviewConfig {
        InterviewConfig(
            dossier: kind.dossier, language: kind == .sql ? .sql : .python, interviewerName: "Sam", candidateName: "Ada",
            mode: .voice, strictness: strictness, boardDrawing: drawing, purpose: purpose, board: board)
    }

    // MARK: - Snapshots

    static func texts() -> [(key: String, variants: [(name: String, text: String)])] {
        var out: [(key: String, variants: [(name: String, text: String)])] = []
        func attempt(_ make: () throws -> String) -> String {
            do { return try make() } catch { return "ERROR: \(error)" }
        }
        for room in [BoardRoom.lesson, .interview] {
            for (name, verbs, when) in [("always", ClientInfo.unrecordedVerbs, SheetWhen.always), ("asked", ClientInfo.unrecordedVerbs, .asked), ("off", [], .always)] {
                let sheet = SessionSheet(facts: facts, room: room, verbs: verbs, when: when)
                out.append(("cuesPart.\(room.rawValue).\(name)", [("text", attempt { try TalkerPrompt.cuesPart(sheet) })]))
            }
        }
        let walked = SessionSheet(facts: factsWithRuns, room: .lesson, verbs: ClientInfo.unrecordedVerbs, when: .always)
        out.append(("cuesPart.lesson.runs", [("text", attempt { try TalkerPrompt.cuesPart(walked) })]))
        let walking = SessionSheet(facts: facts, room: .lesson, verbs: ClientInfo.unrecordedVerbs, when: .always, walks: true)
        out.append(("cuesPart.lesson.walk", [("text", attempt { try TalkerPrompt.cuesPart(walking) })]))
        for kind in [Kind.hld, .ml, .coding] {
            var config = config(kind, .learn, nil, .standard, board: board)
            config.teachingStyle = .walkthrough
            out.append(("talker.\(kind.rawValue).walk", [("default", attempt { try TalkerPrompt(config: config).systemPrompt })]))
        }
        var build = config(.buildStaged, .learn, nil, .standard, board: board)
        build.dossier = Fixtures.buildWalkDossier
        build.teachingStyle = .walkthrough
        out.append(("talker.build.walk", [("default", attempt { try TalkerPrompt(config: build).systemPrompt })]))
        for kind in Kind.allCases {
            for purpose in SessionPurpose.allCases {
                var talker: [(name: String, text: String)] = []
                var thinker: [(name: String, text: String)] = []
                for drawing in [nil] + BoardDrawingPolicy.allCases.map(Optional.some) {
                    for strictness in Strictness.allCases {
                        let config = config(kind, purpose, drawing, strictness, board: board)
                        let name = "\(drawing?.rawValue ?? "default").\(strictness.rawValue)"
                        talker.append((name, attempt { try TalkerPrompt(config: config).systemPrompt }))
                        thinker.append((name, attempt { try ThinkerSession(config: config).systemPrompt }))
                    }
                }
                out.append(("talker.\(kind.rawValue).\(purpose.rawValue)", talker))
                out.append(("thinker.\(kind.rawValue).\(purpose.rawValue)", thinker))
            }
        }
        return out
    }

    static func digest(_ variants: [(name: String, text: String)]) -> String {
        var hasher = SHA256()
        var length = 0
        for v in variants {
            hasher.update(data: Data("\u{1}\(v.name)\u{2}".utf8))
            hasher.update(data: Data(v.text.utf8))
            length += v.text.utf8.count
        }
        let hex = hasher.finalize().map { String(format: "%02x", $0) }.joined()
        return "\(hex.prefix(24)) \(length)"
    }

    @Test func snapshots() throws {
        let texts = Self.texts()
        if ProcessInfo.processInfo.environment["OPENGRIND_RECORD_CUES_SNAPSHOT"] == "1" {
            let table = Dictionary(uniqueKeysWithValues: texts.map { ($0.key, Self.digest($0.variants)) })
            let encoder = JSONEncoder()
            encoder.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
            try (encoder.encode(table) + Data("\n".utf8)).write(to: Self.fixture)
            print("CUES SNAPSHOT recorded in \(Self.fixture.path)")
            return
        }
        #expect(Set(texts.map(\.key)) == Set(Self.expected.keys), "the keys changed: record again")
        for (key, variants) in texts {
            for v in variants { #expect(!v.text.hasPrefix("ERROR:"), "\(key) \(v.name): \(v.text)") }
            #expect(Self.digest(variants) == Self.expected[key], "\(key) changed")
        }
    }

    // MARK: - What the session gets

    @Test func cuesOnUsesTheRoomsPartAndTheSheet() throws {
        for kind in Kind.allCases {
            for purpose in SessionPurpose.allCases {
                for drawing in [nil] + BoardDrawingPolicy.allCases.map(Optional.some) {
                    let config = Self.config(kind, purpose, drawing, .standard, board: Self.board)
                    let note = try TalkerPrompt.boardNote(config)
                    let room = CueRights.room(purpose: purpose)
                    #expect(note == (try TalkerPrompt.cuesNote(facts: Self.facts, room: room, policy: config.drawingPolicy)))
                    #expect(note.contains(try PromptLibrary.part(room != .interview ? "cues-lesson" : "cues-interview", values: ["SHEET": "", "RUNS": ""])))
                    let voice = try TalkerPrompt(config: config).systemPrompt
                    #expect(voice.contains(note), "\(kind) \(purpose) \(drawing?.rawValue ?? "default"): the voice lacks the board part")
                    // A lesson's watcher writes ready lines with tags, so it reads the same part and sheet as the voice.
                    let watcherTemplate = try PromptLibrary.template(.watcher(config))
                    if watcherTemplate.contains("{{BOARD_DRAWING}}") {
                        #expect(try ThinkerSession(config: config).systemPrompt.contains(note))
                    }
                    // Round four: the interview thinker chooses what goes up and writes the tag into the line it prepares, so it
                    // reads the voice's board part and sheet after its own rule for that, before the problem.
                    if room == .interview {
                        let thinker = try ThinkerSession(config: config).systemPrompt
                        let choice = try ThinkerSession.boardChoice(config)
                        #expect(choice.contains(note) && thinker.contains(choice), "\(kind) \(drawing?.rawValue ?? "default")")
                        #expect(thinker.range(of: "# The board")!.lowerBound < thinker.range(of: "# The problem")!.lowerBound)
                        // The interviewer's board part comes after its examples, just before the problem.
                        #expect(voice.range(of: note)!.lowerBound > voice.range(of: "# Examples")!.lowerBound)
                    }
                }
            }
        }
    }

    /// The learn thinker's playbook walks with runs only when the sheet lists them. Without runs its prompt is the
    /// template with the slot left empty, byte for byte what it was before the slot existed.
    /// A walkthrough's sheet is the lesson's, verbs and all, but for its words on when a group goes up and on names of its own;
    /// it reaches the prompt only for a design walkthrough, and help never walks.
    @Test func aWalkthroughsSheetChangesOnlyItsWords() throws {
        var menu = Self.facts.json
        if case .object(var o) = menu {
            o["figures"] = [["id": "f-a", "parts": ["p-a", "p-b"], "groups": ["g-a", "g-b"], "roles": [["g-a", "setup", nil], ["g-b", "answer", nil]]]]
            menu = .object(o)
        }
        let facts = SheetFacts(json: menu)
        let lesson = SessionSheet(facts: facts, room: .lesson, verbs: ClientInfo.unrecordedVerbs)
        let walk = SessionSheet(facts: facts, room: .lesson, verbs: ClientInfo.unrecordedVerbs, walks: true)
        #expect(walk.listedVerbs == lesson.listedVerbs)
        let a = lesson.text.split(separator: "\n"), b = walk.text.split(separator: "\n")
        #expect(a.count == b.count)
        let changed = zip(a, b).filter { $0 != $1 }
        #expect(changed.count == 2, "the roles line and the own-names line")
        #expect(changed.contains { $0.1.contains("as you pose the question") })
        #expect(changed.contains { $0.1.contains("as you explain them") })

        var config = Self.config(.hld, .learn, nil, .standard, board: Self.board)
        #expect(!CueRights.walks(config))
        config.teachingStyle = .walkthrough
        #expect(CueRights.walks(config))
        #expect(try TalkerPrompt.boardNote(config).hasPrefix(try PromptLibrary.template(named: "cues-lesson-walk").prefix(40)))
        config.purpose = .help
        #expect(!CueRights.walks(config))
        var coding = Self.config(.coding, .learn, nil, .standard, board: Self.board)
        coding.teachingStyle = .walkthrough
        #expect(CueRights.walks(coding), "a DSA walkthrough has its own prompt")
        #expect(try TalkerPrompt.boardNote(coding).hasPrefix(try PromptLibrary.template(named: "cues-lesson-walk").prefix(40)))
        var build = Self.config(.buildStaged, .learn, nil, .standard, board: Self.board)
        build.teachingStyle = .walkthrough
        #expect(!CueRights.walks(build), "a Build walkthrough has no prompt yet, so it is taught as Socratic")
    }

    @Test func theThinkerWalksWithRunsOnlyWhenTheSheetListsThem() throws {
        let line = try PromptLibrary.part("board-runs-thinker")
        for kind in Kind.allCases {
            for purpose in SessionPurpose.allCases {
                for (board, runs) in [(Self.board, false), (BoardData(facts: Self.factsWithRuns.json), true)] {
                    let config = Self.config(kind, purpose, .teaching, .standard, board: board)
                    let thinker = try ThinkerSession(config: config).systemPrompt
                    let lists = TalkerPrompt.listsRuns(config)
                    #expect(runs || !lists, "\(kind) \(purpose)")
                    if kind == .coding && purpose == .learn { #expect(lists == runs) }
                    let slot = try PromptLibrary.template(.watcher(config)).contains("{{PLAYBOOK_RUNS}}")
                    #expect(thinker.contains(line) == (lists && purpose != .interview && slot), "\(kind) \(purpose) runs \(runs)")
                    guard !runs, purpose == .learn else { continue }
                    let template = try PromptLibrary.template(.watcher(config)).replacingOccurrences(of: "{{PLAYBOOK_RUNS}}", with: "")
                    #expect(thinker == (try ThinkerSession(config: config, template: template).systemPrompt), "\(kind): the prompt without runs moved")
                }
            }
        }
    }

    /// A question with no board data: the voice is told it draws nothing (`board-off.md`), and the interview thinker gets no board part.
    @Test func noBoardDataDrawsNothing() throws {
        let off = try PromptLibrary.part("board-off")
        for kind in Kind.allCases {
            for purpose in SessionPurpose.allCases {
                for drawing in [nil] + BoardDrawingPolicy.allCases.map(Optional.some) {
                    let config = Self.config(kind, purpose, drawing, .standard, board: nil)
                    #expect(try TalkerPrompt.boardNote(config) == off)
                    #expect(try TalkerPrompt(config: config).systemPrompt.contains(off), "\(kind) \(purpose)")
                    #expect(try ThinkerSession.boardChoice(config) == "")
                }
            }
        }
    }

    /// The sheet and the cue reader take a drawing policy through one mapping, `CueRights` (R16): the sheet lists exactly the
    /// verbs the reader allows for the room, the question and the policy, and says "asked" exactly when the policy holds verbs on
    /// a turn that asks for no drawing.
    /// A help room's sheet is fixed for the session, so what opens when the solution is shown is one line made by code: the
    /// solutions' runs the lesson lists and the help room did not, try, every group of a figure, and a worked number with its
    /// working; nothing for a session with none of them.
    @Test func whatTheBoardOpensOnceTheSolutionIsShown() {
        let facts = SheetFacts(json: [
            "has": ["tests": true, "estimates": false, "figures": true, "stages": false],
            "figures": [["id": "f", "parts": ["a"], "groups": ["g"]]],
            "runs": [["solution": "one-pass", "test": "t", "steps": 3, "by": "loop", "shows": ["a"]],
                     ["solution": "greedy", "test": "trap", "steps": 2, "by": "loop", "shows": ["a"], "wrong": true]],
        ])
        let line = SessionSheet.openedLine(facts: facts, newly: ["try"], lessonVerbs: ["show", "add", "run", "step", "try"]) ?? ""
        #expect(line.contains("one-pass") && !line.contains("greedy") && line.contains("try") && line.contains("group"))
        #expect(SessionSheet.openedLine(facts: SheetFacts(json: ["has": ["tests": false]]), newly: [], lessonVerbs: ["clear"]) == nil)
        // A help room reads no worked number until then (cues.json rights.takes worked), so a note's working opens with it.
        #expect(SessionSheet.openedLine(facts: SheetFacts(json: ["has": ["tests": false]]), newly: [], lessonVerbs: ["note"])?.contains("working") == true)
    }

    @Test func theSheetListsWhatTheReaderAllows() throws {
        let files = try FileManager.default.contentsOfDirectory(at: Self.sheets, includingPropertiesForKeys: nil)
            .filter { $0.pathExtension == "json" }
        #expect(!files.isEmpty)
        for url in files {
            let facts = SheetFacts(json: try #require(try JSONValue.parse(Data(contentsOf: url))["facts"]))
            for room in BoardRoom.allCases {
                for policy in BoardDrawingPolicy.allCases {
                    let sheet = TalkerPrompt.cuesSheet(facts: facts, room: room, policy: policy)
                    // R9 of round three: an interview on a question with nothing to put lists no put (sheet.json build.verbs).
                    let json = facts.json
                    let puttable = room != .interview || (json["params"]?.arrayValue ?? []).contains { $0["passed"]?.boolValue == true }
                        || !(json["tables"]?.arrayValue ?? []).isEmpty
                    // build.verbs: run and step are left out when the facts list no run; a help room lists only the
                    // wrong ideas' runs (build.runs).
                    let walkable = (json["runs"]?.arrayValue ?? []).contains { room != .help || $0["wrong"]?.boolValue == true }
                    // build.verbs: a room that takes no answers (formats/cues.json rights.takes: an interview, help) shows only example
                    // groups, so with no figure that starts with one, no show or add.
                    let showable = room == .lesson || room == .debrief || (json["figures"]?.arrayValue ?? []).contains {
                        $0["roles"]?.arrayValue?.first?.arrayValue?.dropFirst().first?.stringValue == "example"
                    }
                    let allowed = CueRights.verbs(room: room, has: facts.has, policy: policy)
                        .filter { ($0 != "put" || puttable) && (walkable || ($0 != "run" && $0 != "step")) && (showable || ($0 != "show" && $0 != "add")) }
                    #expect(Set(sheet.listedVerbs) == Set(allowed), "\(url.lastPathComponent) \(room.rawValue) \(policy.rawValue)")
                    #expect(sheet.when == CueRights.when(room: room), "\(url.lastPathComponent) \(room.rawValue) \(policy.rawValue)")
                    #expect(try TalkerPrompt.cuesNote(facts: facts, room: room, policy: policy) == (try TalkerPrompt.cuesPart(sheet)))
                }
            }
        }
    }

    /// `opengrind dev sheet` renders through `SessionSheet.lines`: every conformance question's facts on one line each, in
    /// every room, give the reference's texts in input order.
    @Test func devSheetLinesRenderEveryConformanceQuestion() throws {
        let files = try FileManager.default.contentsOfDirectory(at: Self.sheets, includingPropertiesForKeys: nil)
            .filter { $0.pathExtension == "json" }.sorted { $0.lastPathComponent < $1.lastPathComponent }
        #expect(!files.isEmpty)
        var input = "\n"
        var want: [SessionSheet.Line] = []
        for url in files {
            let file = try JSONValue.parse(Data(contentsOf: url))
            let id = url.deletingPathExtension().lastPathComponent
            let verbs = try #require(file["sets"]?["client"]?.arrayValue).compactMap(\.stringValue)
            let cases = try #require(file["cases"]?.arrayValue)
            input += String(decoding: try JSONEncoder().encode(JSONValue.object(["id": .string(id), "facts": try #require(file["facts"])])), as: UTF8.self) + "\n\n"
            for room in BoardRoom.allCases {
                let index = try #require(cases.firstIndex { $0["room"]?.stringValue == room.rawValue && $0["set"]?.stringValue == "client" && $0["when"]?.stringValue == "always" })
                var c = cases[index]
                while c["text"] == nil { c = cases[Int(try #require(c["as"]?.intValue))] }
                want.append(.init(id: id, room: room.rawValue, verbs: verbs, when: "always", text: try #require(c["text"]?.stringValue)))
            }
        }
        let have = try SessionSheet.lines(input, rooms: BoardRoom.allCases, verbs: ClientInfo.current.verbs, when: .always)
        #expect(have.count == want.count)
        for (h, w) in zip(have, want) { #expect(h == w, "\(w.id) \(w.room)") }
        #expect(throws: SessionSheet.LineError.self) { try SessionSheet.lines("\n{\"id\": \"x\"}", rooms: [.lesson], verbs: [], when: .always) }
        #expect(throws: SessionSheet.LineError.self) { try SessionSheet.lines("not json", rooms: [.lesson], verbs: [], when: .always) }
    }

    // MARK: - Sizes

    /// What the board part costs every turn of a session (plan S2): each part alone, and with the sheet of every conformance
    /// question, given this build's verbs, at the when the app gives that room (`CueRights.when`): an interview's sheet always
    /// names the moments and a lesson's never does, so a lesson with the asked line is no session's cost.
    @Test func sizesStayInTheirBudgets() throws {
        let budgets: [(room: BoardRoom, part: String, alone: Int, withSheet: Int)] = [
            // Round four: the interview part grew from 1,296 to 1,876 characters with its worked replies of form, one for each moment
            // the sheet names; nothing else in it could go (checked 14 Nov). Its sheets, with it, are at most about 4,060.
            // The lesson's sheet limit went from 7,800 to 7,900 when a figure with no part ids began to list every strip's cells
            // and up to nine words (at most 40 characters of them), the largest sheet then 7,848.
            // 15 Nov: put's line shows two inputs as a put each (put P = VALS; P = VALS, the verb carried over) and lists in line apart,
            // 61 characters more in the lesson's part (3,995 to 4,056; the largest with a sheet 7,909) and 32 in the interview's
            // (1,876 to 1,908), so the limits went from 4,000 to 4,060, 7,900 to 7,910 and 1,900 to 1,910.
            // 16 Nov: the lesson's part says the roles' order in a line (81 characters: 4,056 to 4,137, the largest with a
            // sheet 7,990) and the interview's that a menu figure goes up only to its example groups (54: 1,908 to 1,962), so the
            // limits went from 4,060 to 4,140, 7,910 to 8,000 and 1,910 to 1,970. The sheet's own roles line comes only with roles.
            // Later on 16 Nov the interview's part says show then add put up a figure's example groups (2,013 characters), and
            // every interview sheet quotes the longer room text of formats/cues.json; the largest with a sheet is 4,468, so its
            // limits went to 2,020 and 4,480.
            // Later still on 16 Nov the Build class diagrams got a reveal group per stage, each with its role and label on the sheet;
            // the largest lesson sheet (a Build question's) took the part to 8,874, so the limit went from 8,000 to 8,900. The same
            // question's figures now open on example groups, which an interview's sheet lists: 5,077, so its limit went to 5,100.
            // 18 Nov: the part itself did not grow (4,137). The conformance sheets were written again from the catalog (57 had been
            // saved with empty facts), and the largest lesson sheet without runs, a system design question's estimates and figures,
            // is 9,494; the limit went from 8,900 to 9,500. Those facts are the real question's, not prompt text to trim.
            // 20 Nov: the grammar moved from the parts into the sheet, made from the formats (the verbs' forms and teach words, values,
            // addresses, the number, echo, ageing and replacing rules, names of the teacher's own and their views, a worked line
            // for each other way to draw the input and one of own names). The lesson's part went from 4,137 to 1,968 characters and
            // the interview's from 2,013 to 1,586; the largest lesson part with a sheet from 9,494 to 10,931, the interview's from
            // 5,077 to 6,434. The limits went to 2,000, 10,940, 1,600 and 6,440. With P1's syntax in the grammar (named, part by
            // part, notes of four lines), each input's own views and what a view reads, the largest went to 11,628 and 6,521
            // (limits 11,640 and 6,530). Teach texts written only where the room's rights hold them took the lesson's to 11,719
            // and the interview's down to 6,283; a quoted-words fix took them to 11,726 and 6,290 (limits 11,730 and 6,530 kept).
            // Later on 20 Nov the values rule says what a bare word may hold and the numbers rule says how a worked number goes up
            // with its working (reading.worked): the largest lesson part with a sheet is 12,172 (limit 12,180); interview 6,526.
            // 20 Nov, P5b: CHOOSING says when to ask the drawer and to say it is sketching, 290 characters: the lesson's part alone
            // is 2,258 (limit 2,260), with a sheet 12,781 (limit 12,790).
            // 20 Nov, simulated sessions: lines on the board's own limits (check the sheet), on a learner who can't see a figure that
            // is up, on a label matching its part, and in an interview on names and notes that give nothing away: 327 characters in
            // the lesson's part (2,585, limit 2,590; with a sheet 13,108, limit 13,110) and 303 in the interview's (1,903, limit
            // 1,910; with a sheet 6,843, limit 6,850).
            // 20 Nov, board fixes: put's and note's teach words say one value is a one-item row in lists in line and that cards
            // pile up, 61 characters: with a sheet 12,842 (limit 12,850). Both merged: with a sheet 13,169 (limit 13,180).
            // 20 Nov, board-fr3: LINES says the lines have spaces between, 16 characters: with a sheet 13,185 (limit 13,190); an
            // interview's 6,863 (limit 6,870).
            // 20 Nov, from the built app: what to say of something asked about that isn't on the board, 43 characters in the
            // lesson's part (2,633, limit 2,640; with a sheet 13,233, limit 13,240) and 41 in the interview's (1,951, limit 1,960;
            // with a sheet 6,911, limit 6,920).
            // 22 Nov: two conformance sheets now carry the estimates their design questions were written with (up to 32
            // assumptions and 32 formulas): with a sheet 13,779 and 13,982 (limit 14,000). The lesson's part is unchanged.
            // 3 Dec: a lesson's notes column and map (formats/figure.json engine.column, engine.map): the note's teach words, the
            // column rule and, on a system design question, the map rule, 474 characters: 14,456 (limit 14,460).
            // 3 Dec, board2: the sheet's own-names line says a lesson draws anything with a view, and the numbers rule says what counts as
            // given in a lesson, and the lesson's part says anything a teacher sketches goes up with a view (188 characters, 2,821
            // alone, limit 2,830): 15,082 (limit 15,090).
            // 3 Dec: the numbers rule says to write a big number short (67 characters): 15,126 (limit 15,140).
            // 5 Dec: a point's soft mark in point's teach words and "the first #1" for messages (24 characters): 15,157 (limit
            // 15,160); the interview's largest sheet 7,153 (limit 7,160).
            // 17 Dec: the conformance sheets were written again from the catalog, where design questions are told as stories now, so
            // three sheets list more figures, assumptions and formulas: with a sheet 19,422 (limit 19,430). The lesson's part is
            // unchanged (2,820 alone), and so is the interview's limit.
            (.lesson, "cues-lesson", 2830, 19430), (.interview, "cues-interview", 1960, 7160),
        ]
        // How to walk a run (board-runs.md) joins a lesson's part only when its sheet lists runs, so a question
        // without runs pays nothing. Its sheet then has the runs line where the solutions and wrong-ideas lines stood. With four
        // runs of long names added to every conformance question's facts, the largest lesson part is 9,293 characters; the
        // largest without runs stays 7,848, as before runs existed.
        // 15 Nov: the walking rules say when to run (once the learner has the idea, never before), the wrong idea's run, and that
        // a run's name is never said: board-runs.md grew from 570 to 872 characters, and with put's longer line the largest lesson
        // part with runs is 9,656, so the limits went from 600 to 880 and 9,350 to 9,660.
        // 16 Nov: the roles line of the lesson's part, 81 characters, took the largest with runs to 9,737 (limit 9,660 to 9,740).
        // Later on 16 Nov the Build sheets with a group per stage took the largest with runs to 10,621 (limit 9,740 to 10,640).
        // 20 Nov: the forms of run and step left board-runs.md for the sheet's grammar (872 to 652 characters), and the sheet lists
        // every run within its budget; the largest with runs is 12,429 (limit 10,640 to 12,440), and 13,137 with P1's syntax and
        // each input's own views (limit 13,140); 13,354 with the room's teach parts (limit 13,360); 13,800 with the bare-word and
        // worked-number rules (limit 13,810).
        // 20 Nov, simulated sessions: the lesson's judgment lines, 327 more: 14,736 (limit 14,740).
        // 20 Nov, board fixes: the same 61 characters, 14,470 with runs (limit 14,480). Both merged: 14,797 (limit 14,800).
        // 20 Nov, board-fr3: LINES's 16 characters, 14,813 (limit 14,820).
        // 20 Nov, from the built app: the same 43 characters, 14,861 (limit 14,870).
        // 3 Dec: the notes column and the map, 15,094 with runs (limit 15,100).
        // 3 Dec, board2: drawing anything and the numbers rule, 15,720 with runs (limit 15,730).
        // 3 Dec: big numbers written short (27B, not all its digits), 15,764 with runs (limit 15,780).
        // 17 Dec: the story questions' sheets, 19,623 with runs (limit 19,630).
        let runsAlone = 880, withRuns = 19630
        #expect(try PromptLibrary.template(named: "board-runs").unicodeScalars.count <= runsAlone)
        // A lesson that records the learner's runs adds the rules for theirs (board-runs-yours.md), and its sheet
        // lists try, and run and step with no stored runs. Measured 15 Nov with try among the client's verbs, after simulated
        // lessons showed the rule read as a limit (it now says to show their run rather than trace it in words): the part is 624
        // characters and the largest lesson part that records is 10,334 (with the four long runs).
        // 16 Nov: with the roles line the largest that records is 10,415 (limit 10,340 to 10,420).
        // Later on 16 Nov the same Build sheets took the largest that records to 11,299 (limit 10,420 to 11,320).
        // 20 Nov: with the grammar in the sheet the largest that records is 13,167 (limit 11,320 to 13,180), and 13,875 with P1's
        // syntax and each input's own views (limit 13,880); 14,130 with the room's teach parts (limit 14,140); 14,576 with the
        // bare-word and worked-number rules (limit 14,580).
        // 20 Nov, P5a: draw among the client's verbs, with its teach line, form and worked line, adds about 310 to a lesson's part:
        // 12,491 with a sheet (limit 12,500), 14,119 with runs (limit 14,130), 14,895 recording (limit 14,900).
        // 20 Nov, P5b: the drawer's CHOOSING line, 290 more: 14,409 with runs (limit 14,410), 15,185 recording (limit 15,190).
        // 20 Nov, simulated sessions: the lesson's judgment lines, 327 more: 15,512 recording (limit 15,520).
        // 20 Nov, board fixes: 15,246 recording (limit 15,250). Both merged: 15,573 recording (limit 15,580).
        // 20 Nov, board-fr3: 15,589 recording (limit 15,590).
        // 20 Nov, from the built app: 15,637 recording (limit 15,640).
        // 3 Dec: the notes column and the map, 15,870 recording (limit 15,880). Drawing anything: 16,496 (limit 16,500).
        // 3 Dec: big numbers written short, 16,540 recording (limit 16,560).
        // 5 Dec: the LLD lessons' content pass (every class's job, the lesson on the map): 15,898 with runs (limit 15,900), 16,674
        // recording (limit 16,680); the interview's largest sheet 7,135 (limit 7,140).
        // 5 Dec: a point's soft mark: 15,929 with runs (limit 15,930), 16,705 recording (limit 16,710).
        // 17 Dec: the story questions' sheets, 20,399 recording (limit 20,400).
        let yoursAlone = 630, recording = 20400
        #expect(try PromptLibrary.template(named: "board-runs-yours").unicodeScalars.count <= yoursAlone)
        let long: [JSONValue] = (0..<4).map { i in
            ["solution": "one-pass-lowest-price", "test": "example-2", "steps": 12, "by": "call", "fn": "walk-the-grid",
             "shows": ["temperatures", "answer", "stack", "variables"], "wrong": .bool(i == 3)]
        }
        let files = try FileManager.default.contentsOfDirectory(at: Self.sheets, includingPropertiesForKeys: nil)
            .filter { $0.pathExtension == "json" }.sorted { $0.lastPathComponent < $1.lastPathComponent }
        #expect(!files.isEmpty)
        for budget in budgets {
            let alone = try PromptLibrary.template(named: budget.part).unicodeScalars.count
            #expect(alone <= budget.alone, "\(budget.part) is \(alone) characters")
            var most = 0, mostWalked = 0, mostRecording = 0
            for url in files {
                let json = try #require(try JSONValue.parse(Data(contentsOf: url))["facts"])
                guard case .object(var plain) = json else { continue }
                plain["runs"] = nil
                var walked = plain
                walked["runs"] = .array(long)
                for (facts, hasRuns) in [(JSONValue.object(plain), false), (.object(walked), true)] {
                    let sheet = SessionSheet(facts: SheetFacts(json: facts), room: budget.room, verbs: ClientInfo.unrecordedVerbs,
                                             when: CueRights.when(room: budget.room))
                    let part = try TalkerPrompt.cuesPart(sheet)
                    let size = part.unicodeScalars.count
                    let limit = hasRuns && budget.room == .lesson ? withRuns : budget.withSheet
                    #expect(size <= limit, "\(budget.part) with the sheet of \(url.lastPathComponent)\(hasRuns ? " and runs" : "") is \(size) characters")
                    // The walking rules come with runs and only with them; an interview never has them.
                    #expect(part.contains("RUNS.") == (hasRuns && sheet.listedVerbs.contains("run")), "\(budget.part) \(url.lastPathComponent)")
                    #expect(budget.room == .lesson || !part.contains("RUNS."))
                    if hasRuns { mostWalked = max(mostWalked, size) } else { most = max(most, size) }
                    guard budget.room == .lesson else { continue }
                    let records = SessionSheet(facts: SheetFacts(json: facts), room: budget.room, verbs: ClientInfo.current.verbs,
                                               when: CueRights.when(room: budget.room), records: true)
                    let recordingSize = try TalkerPrompt.cuesPart(records).unicodeScalars.count
                    #expect(recordingSize <= recording, "\(url.lastPathComponent) recording\(hasRuns ? " with runs" : "") is \(recordingSize)")
                    mostRecording = max(mostRecording, recordingSize)
                }
            }
            print("\(budget.part): \(alone) characters alone, at most \(most) with a sheet, \(mostWalked) with runs, \(mostRecording) recording")
        }
    }

    // MARK: - Templates

    /// Every tag a template or a board part writes is a cue or the literal form: no template teaches another grammar.
    @Test func everyTagInAPromptIsACueOrItsForm() throws {
        let names = try FileManager.default.contentsOfDirectory(at: Self.prompts, includingPropertiesForKeys: nil)
            .filter { $0.pathExtension == "md" }.map { $0.deletingPathExtension().lastPathComponent }
        let grammar = try CueGrammar()
        for name in names where !["cues-lesson", "cues-lesson-walk", "cues-interview"].contains(name) {
            for tag in grammar.tags(in: try PromptLibrary.template(named: name)) {
                #expect(grammar.isValid(tag) || grammar.isForm(tag), "\(name): \(tag) is neither a cue nor its form")
            }
        }
        for (part, slots) in [("cues-lesson", ["RUNS", "SHEET"]), ("cues-lesson-walk", ["RUNS", "SHEET"]), ("cues-interview", ["SHEET"])] {
            let text = try PromptLibrary.template(named: part)
            #expect(PromptLibrary.placeholders(in: text) == slots)
            #expect(text.trimmingCharacters(in: .whitespacesAndNewlines).hasSuffix("{{SHEET}}"))
            for tag in grammar.tags(in: text) { #expect(grammar.isForm(tag), "\(part): \(tag)") }
        }
    }
}

/// The cue grammar as formats/cues.json states it (tag.wrapper, tag.split and each verb's pattern with its tokens filled in), for
/// telling a tag that is no cue from a cue. The reader itself is CueReader's; this is the grammar alone.
private struct CueGrammar {
    let wrapper: NSRegularExpression
    let patterns: [String: NSRegularExpression]

    init() throws {
        let cues = try JSONSerialization.jsonObject(with: BoardFormats.data("cues")) as? [String: Any] ?? [:]
        let figure = try JSONSerialization.jsonObject(with: BoardFormats.data("figure")) as? [String: Any] ?? [:]
        var tokens = ((figure["address"] as? [String: Any])?["tokens"] as? [String: String]) ?? [:]
        tokens.merge((cues["tokens"] as? [String: Any] ?? [:]).compactMapValues { $0 as? String }) { $1 }
        if let num = (figure["sketch"] as? [String: Any])?["num"] as? String { tokens["num"] = num }
        func expand(_ pattern: String) -> String {
            var out = pattern
            for _ in 0..<8 {
                var next = ""
                var rest = out[...]
                while let open = rest.firstIndex(of: "<"), let close = rest[open...].firstIndex(of: ">") {
                    let name = String(rest[rest.index(after: open)..<close])
                    next += rest[..<open]
                    if !name.isEmpty, name.allSatisfy({ $0.isLowercase && $0.isASCII }), let token = tokens[name] {
                        next += token
                    } else {
                        next += rest[open...close]
                    }
                    rest = rest[rest.index(after: close)...]
                }
                next += rest
                if next == out { break }
                out = next
            }
            return out
        }
        let tag = cues["tag"] as? [String: Any] ?? [:]
        wrapper = try NSRegularExpression(pattern: "^" + (tag["wrapper"] as? String ?? "") + "$")
        var patterns: [String: NSRegularExpression] = [:]
        for (verb, value) in cues["verbs"] as? [String: Any] ?? [:] {
            guard let pattern = (value as? [String: Any])?["pattern"] as? String else { continue }
            patterns[verb] = try NSRegularExpression(pattern: "^(?:" + expand(pattern) + ")$")
        }
        self.patterns = patterns
    }

    /// Each [BOARD …] written in a text, the literal "[BOARD …]" that names the form aside.
    func tags(in text: String) -> [String] {
        let all = try? NSRegularExpression(pattern: #"\[BOARD[^\]\n]*\]"#)
        let ns = text as NSString
        return (all?.matches(in: text, range: NSRange(location: 0, length: ns.length)) ?? [])
            .map { ns.substring(with: $0.range) }.filter { $0 != "[BOARD …]" }
    }

    static func whole(_ re: NSRegularExpression, _ s: String) -> Bool {
        re.firstMatch(in: s, range: NSRange(location: 0, length: (s as NSString).length)) != nil
    }

    /// The tag's cues: split at ; outside double quotes and trimmed, or nil when the tag itself is no tag.
    func cues(_ tag: String) -> [String]? {
        guard Self.whole(wrapper, tag) else { return nil }
        let inner = tag.dropFirst("[BOARD ".count).dropLast()
        var out: [String] = [], current = "", quoted = false
        for c in inner {
            if c == "\"" { quoted.toggle() }
            if c == ";", !quoted { out.append(current); current = ""; continue }
            current.append(c)
        }
        out.append(current)
        let trimmed = out.map { $0.trimmingCharacters(in: .whitespaces) }
        return quoted || trimmed.contains(where: \.isEmpty) ? nil : trimmed
    }

    /// Whether every cue of the tag matches its verb's pattern whole.
    func isValid(_ tag: String) -> Bool {
        guard let cues = cues(tag) else { return false }
        return cues.allSatisfy { cue in
            guard let verb = cue.split(separator: " ").first.map(String.init), let pattern = patterns[verb] else { return false }
            return Self.whole(pattern, cue)
        }
    }

    /// Whether the tag shows a cue's form only: each cue a verb of the format followed by meta-names in capitals, the format's
    /// own small words (to, as, named, all) and punctuation, with no name or value of anyone's.
    func isForm(_ tag: String) -> Bool {
        guard let cues = cues(tag) else { return tag == "[BOARD CUE]" || tag == "[BOARD CUE; CUE]" }
        return cues.allSatisfy { cue in
            let words = cue.split(separator: " ").map(String.init)
            guard let verb = words.first, patterns[verb] != nil else { return cue.allSatisfy { $0.isUppercase || $0 == " " } }
            return words.dropFirst().allSatisfy { word in
                ["to", "as", "named", "all", "=", "|", "...", "[", "]"].contains(word)
                    || word.unicodeScalars.allSatisfy { CharacterSet.uppercaseLetters.contains($0) || ":#.,[]|".unicodeScalars.contains($0) }
            }
        }
    }
}
