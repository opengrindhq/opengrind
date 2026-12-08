import Foundation
import Testing
@testable import OpenGrindCore

/// The Swift runner of the conformance set: jobs/verify/conformance is written only by the reference reading, and
/// the cue reader must give its answers. The cases are read from the directory, whatever is there; set OPENGRIND_CONFORMANCE to
/// run another copy of the set.
@Suite struct CueConformanceTests {
    static let root: URL = {
        if let dir = ProcessInfo.processInfo.environment["OPENGRIND_CONFORMANCE"], !dir.isEmpty { return URL(fileURLWithPath: dir) }
        return URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
            .deletingLastPathComponent().appendingPathComponent("jobs/verify/conformance")
    }()

    static func json(_ path: String) throws -> [String: Any] {
        let data = try Data(contentsOf: root.appendingPathComponent(path))
        return try #require(try JSONSerialization.jsonObject(with: data) as? [String: Any])
    }

    static func cases(_ path: String) throws -> [[String: Any]] {
        try #require(try json(path)["cases"] as? [[String: Any]])
    }

    /// Every case file of a folder, by name.
    static func files(in folder: String) throws -> [String] {
        try FileManager.default.contentsOfDirectory(atPath: root.appendingPathComponent(folder).path)
            .filter { $0.hasSuffix(".json") }.sorted().map { "\(folder)/\($0)" }
    }

    /// A case's `now` in the reader's own type.
    static func now(_ object: Any?) throws -> CueNow {
        let data = try JSONSerialization.data(withJSONObject: try #require(object))
        return try JSONDecoder().decode(CueNow.self, from: data)
    }

    static func value(_ object: Any) throws -> JSONValue {
        try JSONDecoder().decode(JSONValue.self, from: JSONSerialization.data(withJSONObject: object, options: [.fragmentsAllowed]))
    }

    @Test func everyCueCaseReadsAsTheReference() throws {
        // Every cue file the index lists: cues/, runs/cues.json (run and step) and live/cues.json (try read against the learner's
        // last turn). Each case's now names the client verbs it reads with.
        let listed = try #require(try Self.json("index.json")["files"] as? [String])
        let files = listed.filter { $0.hasPrefix("cues/") || $0.hasSuffix("/cues.json") }
        #expect(files.contains("runs/cues.json") && files.contains("live/cues.json"))
        #expect(!files.isEmpty)
        var count = 0
        for file in files {
            for c in try Self.cases(file) {
                if let needs = c["needs"] as? [String], !needs.isEmpty { continue }
                let id = c["id"] as? String ?? "?"
                let inner = try #require(c["inner"] as? String)
                let out = try #require(c["out"] as? [String: Any])
                let read = CueReader.read(inner, now: try Self.now(c["now"]))
                count += 1
                // The tag: null, or its text and each kept cue's verb, text and (when the case has them) args, in order.
                if let tag = out["tag"] as? [String: Any] {
                    #expect(read.tag?.text == tag["text"] as? String, "\(id) \(file): tag text")
                    let cues = tag["cues"] as? [[String: Any]] ?? []
                    #expect(read.tag?.cues.map(\.verb) == cues.map { $0["verb"] as? String ?? "" }, "\(id) \(file): verbs")
                    #expect(read.tag?.cues.map(\.text) == cues.map { $0["text"] as? String ?? "" }, "\(id) \(file): texts")
                    for (i, cue) in cues.enumerated() {
                        guard let args = cue["args"], let mine = read.tag?.cues[safe: i]?.args else { continue }
                        #expect(JSONValue.object(mine) == (try Self.value(args)), "\(id) \(file): args of cue \(i)")
                    }
                } else {
                    #expect(read.tag == nil, "\(id) \(file): \(inner) should keep nothing, kept \(read.tag?.cues.map(\.text) ?? [])")
                }
                let drops = out["drops"] as? [[String: Any]] ?? []
                #expect(read.drops.map(\.cue) == drops.map { $0["cue"] as? String ?? "" }, "\(id) \(file): dropped cues of \(inner)")
                #expect(read.drops.map(\.code.rawValue) == drops.map { $0["code"] as? String ?? "" }, "\(id) \(file): drop codes of \(inner)")
                #expect(read.drops.allSatisfy { !$0.hint.isEmpty }, "\(id): every drop has a hint")
                // cues/hints.json gives each drop's hint, compared exactly: the place a cue stops fitting and a worked number's hint.
                for (i, drop) in drops.enumerated() {
                    guard let hint = drop["hint"] as? String else { continue }
                    #expect(read.drops[safe: i]?.hint == hint, "\(id) \(file): hint of drop \(i)")
                }
                if let counts = out["counts"] as? [String: Any] {
                    #expect(read.counts == CueCounts(cues: counts["cues"] as? Int ?? -1, points: counts["points"] as? Int ?? -1, steps: counts["steps"] as? Int ?? 0), "\(id) \(file): counts")
                }
            }
        }
        #expect(count > 0)
    }

    /// Rights for every room and has: the client's verbs in client.json's order, as `CueRights.verbs` gives them, and the grammar's
    /// verbs as a set.
    @Test func rightsAreTheReferences() throws {
        for c in try Self.cases("rights.json") {
            let id = c["id"] as? String ?? "?"
            let room = try #require(BoardRoom(rawValue: c["room"] as? String ?? ""))
            let has = try JSONDecoder().decode(BoardHas.self, from: JSONSerialization.data(withJSONObject: try #require(c["has"])))
            #expect(CueReader.rights(room: room, has: has) == Set(c["verbs"] as? [String] ?? []), "\(id)")
            // The reference has no record flag: its client verbs are a recording session's, and one that records nothing lacks try.
            let client = c["client"] as? [String] ?? []
            #expect(CueRights.verbs(room: room, has: has, policy: .teaching, records: true) == client, "\(id)")
            #expect(CueRights.verbs(room: room, has: has, policy: .teaching) == client.filter { $0 != "try" }, "\(id)")
            #expect(CueRights.verbs(room: room, has: has, policy: .off).isEmpty, "\(id)")
        }
    }

    @Test func typedNumbersAreTheReferences() throws {
        for c in try Self.cases("typed.json") {
            #expect(CueReader.typedNumbers(c["text"] as? String ?? "") == c["out"] as? [String], "\(c["id"] ?? "?")")
        }
    }

    /// `formats/cues.json` reading.forms, round three's R1: cues/values.json holds notes with values in many written forms, read
    /// as every cue case is; this only makes sure the file is there and has both outcomes.
    @Test func valuesAreRead() throws {
        let cases = try Self.cases("cues/values.json")
        let kept = cases.filter { (($0["out"] as? [String: Any])?["tag"] as? [String: Any]) != nil }
        #expect(!kept.isEmpty && kept.count < cases.count)
    }

    /// Every worked line of every conformance sheet, rendered with the client's verbs, is a tag the reader keeps whole in that
    /// sheet's room on that question: the sheet never teaches a line the reader drops. Each line is read on its own, with the
    /// numbers it holds taken as said, since a worked line's values come from the statement's example.
    @Test func everyWorkedLineOfASheetIsKept() throws {
        let client = ClientInfo.current.verbs
        var lines = 0
        for file in try Self.files(in: "sheets") {
            let sheet = try Self.json(file)
            let facts = try Self.value(try #require(sheet["facts"]))
            let has = CueRights.has(facts: facts)
            let sets = sheet["sets"] as? [String: [String]] ?? [:]
            // A case with `as` holds the text of the case at that index: with draw among the client's verbs, a question with no
            // tests gives the client's set the same sheet as every verb's.
            var texts: [String] = []
            for c in sheet["cases"] as? [[String: Any]] ?? [] {
                let own = c["text"] as? String ?? (c["as"] as? Int).flatMap { $0 < texts.count ? texts[$0] : nil }
                texts.append(own ?? "")
                guard let set = c["set"] as? String, sets[set] == client, let text = own,
                      let room = BoardRoom(rawValue: c["room"] as? String ?? "") else { continue }
                for line in text.split(separator: "\n") where line.hasPrefix("[BOARD ") && line.hasSuffix("]") {
                    let inner = String(line.dropFirst().dropLast())
                    let now = CueNow(room: room, has: has, can: client, said: CueReader.typedNumbers(inner))
                    let read = CueReader.read(inner, now: now)
                    lines += 1
                    #expect(read.drops.isEmpty, "\(file) \(room): \(line) dropped \(read.drops.map { "\($0.code.rawValue) \($0.cue)" })")
                }
            }
        }
        #expect(lines > 0)
    }
}

extension Array {
    subscript(safe i: Int) -> Element? { indices.contains(i) ? self[i] : nil }
}
