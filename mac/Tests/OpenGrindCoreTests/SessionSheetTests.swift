import Foundation
import Testing
@testable import OpenGrindCore

/// The app's session sheet against the reference's: every file under jobs/verify/conformance/sheets, whatever
/// files are there, renders byte for byte. sheet.py writes them from the dev draw; a case with `as` expects the text of the
/// case at that index.
@Suite struct SessionSheetTests {
    static let folder = URL(fileURLWithPath: #filePath).deletingLastPathComponent()
        .appending(path: "../../../jobs/verify/conformance/sheets").standardized

    static func files() throws -> [URL] {
        try FileManager.default.contentsOfDirectory(at: folder, includingPropertiesForKeys: nil)
            .filter { $0.pathExtension == "json" }.sorted { $0.lastPathComponent < $1.lastPathComponent }
    }

    @Test func everyConformanceSheetRendersByteForByte() throws {
        let files = try Self.files()
        #expect(!files.isEmpty, "no sheets under \(Self.folder.path)")
        var compared = 0
        for url in files {
            let file = try JSONValue.parse(Data(contentsOf: url))
            let facts = SheetFacts(json: try #require(file["facts"]))
            let sets = try #require(file["sets"]?.objectValue)
            let cases = try #require(file["cases"]?.arrayValue)
            var texts: [String] = []
            for (index, c) in cases.enumerated() {
                let room = try #require(c["room"]?.stringValue.flatMap(BoardRoom.init(rawValue:)))
                let set = try #require(c["set"]?.stringValue)
                let verbs = try #require(sets[set]?.arrayValue).compactMap(\.stringValue)
                let when = try #require(c["when"]?.stringValue.flatMap(SheetWhen.init(rawValue:)))
                let want: String
                if let text = c["text"]?.stringValue {
                    want = text
                } else {
                    let at = try #require(c["as"]?.intValue)
                    want = texts[Int(at)]
                }
                texts.append(want)
                // record: the caller records the learner's runs (formats/sheet.json session.build.record).
                let have = SessionSheet(facts: facts, room: room, verbs: verbs, when: when, records: c["record"]?.boolValue ?? false).text
                if have != want {
                    let a = want.split(separator: "\n", omittingEmptySubsequences: false)
                    let b = have.split(separator: "\n", omittingEmptySubsequences: false)
                    let line = zip(a, b).enumerated().first { $0.element.0 != $0.element.1 }?.offset ?? min(a.count, b.count)
                    Issue.record("""
                        \(url.lastPathComponent) case \(index) (\(room.rawValue), \(set), \(when.rawValue)) differs at line \(line + 1):
                        want: \(line < a.count ? String(a[line]) : "<end>")
                        have: \(line < b.count ? String(b[line]) : "<end>")
                        """)
                }
                compared += 1
            }
        }
        #expect(compared > 0)
    }

    /// Every worked line a sheet shows is read whole and allowed: drawn by rule for each question of the dev draw (a spread of
    /// the catalog), in every room, with every verb this client performs and with each verb alone, every line goes through the
    /// cue reader as a tag of its own and keeps its one cue with no drop.
    @Test func everyWorkedLineIsReadWholeAndAllowed() throws {
        let client = ClientInfo.current.verbs
        var read = 0
        for url in try Self.files() {
            let json = try #require(try JSONValue.parse(Data(contentsOf: url))["facts"])
            let facts = SheetFacts(json: json)
            let has = CueRights.has(facts: json)
            for room in BoardRoom.allCases {
                for verbs in [client] + client.map({ [$0] }) {
                    for (verb, line) in SessionSheet(facts: facts, room: room, verbs: verbs).workedLines.sorted(by: { $0.key < $1.key }) {
                        let got = CueReader.read("BOARD " + line, now: CueNow(room: room, has: has, can: client))
                        #expect(got.drops.isEmpty, "\(url.lastPathComponent) \(room.rawValue) \(verb): \(line) dropped: \(got.drops.map(\.hint))")
                        #expect(got.tag?.cues.count == 1, "\(url.lastPathComponent) \(room.rawValue) \(verb): \(line) kept no cue")
                        read += 1
                    }
                }
            }
        }
        #expect(read > 0)
    }

    @Test func factsKeepTheirJSON() throws {
        let file = try #require(try Self.files().first)
        let json = try #require(try JSONValue.parse(Data(contentsOf: file))["facts"])
        let facts = try JSONDecoder().decode(SheetFacts.self, from: JSONEncoder().encode(SheetFacts(json: json)))
        #expect(facts.json == json)
    }

    /// C2 and C4 of the wave-1 findings: the sheet gives each mark's word limit, and each menu figure on a line of its own with
    /// what it shows, its parts' ids beside the words on screen, and the parts a later group adds. Old facts, with none of these,
    /// still render.
    @Test func theMenuGivesWhatEachFigureShowsAndTheLimitsGiveEachMarksWords() throws {
        let url = try #require(try Self.files().first)
        var json = try #require(try JSONValue.parse(Data(contentsOf: url))["facts"])
        guard case .object(var facts) = json else { Issue.record("facts are an object"); return }
        let figure: JSONValue = .object([
            "id": .string("f"), "parts": .array([.string("a"), .string("b-c")]), "groups": .array([.string("one"), .string("two")]),
            "caption": .string("What it shows"), "labels": .array([.array([.string("a"), .string("Words on screen")])]),
            "adds": .array([.array([.string("two"), .array([.string("b-c")])])]),
        ])
        let old: JSONValue = .object(["id": .string("g"), "parts": .array([]), "groups": .array([])])
        facts["figures"] = .array([figure, old])
        json = .object(facts)
        let text = SessionSheet(facts: SheetFacts(json: json), room: .lesson, verbs: ClientInfo.current.verbs).text
        #expect(text.contains("- f: What it shows (parts a \"Words on screen\", b-c; groups one, two adds b-c)\n"), "\(text)")
        // R8 of round three: a figure with no part ids says how it is reached, here by all alone; and a note likewise.
        #expect(text.contains("\n- g (no part ids: all)\n"), "\(text)")
        #expect(text.contains("\n- A note is reached by all, or by its words in double quotes.\n"), "\(text)")
        #expect(text.contains(" The WORDS of pointer are at most 16 characters."), "\(text)")
    }

    /// R9 of round three: an interview lists only verbs that can work. On a class question no parameter is passed and no table
    /// is there, so put names nothing and is not listed; and clear's worked line names no stored figure, which an interview
    /// never shows.
    @Test func anInterviewListsOnlyVerbsThatCanWork() throws {
        var classFacts: JSONValue?, menuFacts: JSONValue?
        for url in try Self.files() {
            let facts = try #require(try JSONValue.parse(Data(contentsOf: url))["facts"])
            let passed = (facts["params"]?.arrayValue ?? []).contains { $0["passed"]?.boolValue == true }
            if classFacts == nil, facts["class"] != nil, facts["class"] != .null, !passed, (facts["tables"]?.arrayValue ?? []).isEmpty,
               facts["has"]?["tests"]?.boolValue == true { classFacts = facts }
            if menuFacts == nil, !(facts["figures"]?.arrayValue ?? []).isEmpty, facts["has"]?["tests"]?.boolValue != true { menuFacts = facts }
        }
        let verbs = ClientInfo.current.verbs
        let onClass = SessionSheet(facts: SheetFacts(json: try #require(classFacts)), room: .interview, verbs: verbs)
        #expect(!onClass.listedVerbs.contains("put") && onClass.listedVerbs.contains("see"), "\(onClass.listedVerbs)")
        #expect(SessionSheet(facts: SheetFacts(json: try #require(classFacts)), room: .lesson, verbs: verbs).listedVerbs.contains("put"))
        let onMenu = SessionSheet(facts: SheetFacts(json: try #require(menuFacts)), room: .interview, verbs: verbs)
        // An interview may show a figure's example groups, and clear then names the first such figure.
        #expect(onMenu.workedLines["clear"] == "clear" || onMenu.listedVerbs.contains("show"), "\(onMenu.workedLines)")
    }

    @Test func noVerbMeansNoWorkedLine() throws {
        for url in try Self.files() {
            let facts = SheetFacts(json: try #require(try JSONValue.parse(Data(contentsOf: url))["facts"]))
            for room in BoardRoom.allCases {
                let sheet = SessionSheet(facts: facts, room: room, verbs: [])
                #expect(sheet.listedVerbs.isEmpty)
                #expect(!sheet.text.contains("[BOARD"))
            }
        }
    }

    /// A number in a sheet is written as figure.json placeholders.shown says (R10): every case of the conformance set's numbers.
    @Test func numbersAreWrittenAsTheReferenceWritesThem() throws {
        let url = Self.folder.deletingLastPathComponent().appending(path: "numbers.json")
        let cases = try #require(try JSONValue.parse(Data(contentsOf: url))["cases"]?.arrayValue)
        #expect(!cases.isEmpty)
        for c in cases {
            let text = try #require(c["value"]?.stringValue)
            let value: Double = switch text {
            case "Infinity": .infinity
            case "-Infinity": -.infinity
            case "NaN": .nan
            default: try #require(Double(text))
            }
            #expect(sessionSheetNumberText(value) == c["out"]?.stringValue, "\(text)")
        }
    }
}
