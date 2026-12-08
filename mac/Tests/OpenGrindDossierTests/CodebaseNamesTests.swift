import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

// Every file and method a Codebase question's text names is a name that exists in the project of the language the room runs in
// (note of 27 Nov 2026). The small cases fill a made-up question's markers; the big ones read all of the real
// questions from the built catalog (`scripts/bundle-catalog.sh`) and look at every text a person, the assistant, the interviewer
// and the review read.

/// What the scan below counts as a name: a file with an extension, or a word written like code.
enum NameScan {
    private static let file = try! NSRegularExpression(pattern: #"(?<![\w./-])((?:[A-Za-z0-9_-]+/)*[A-Za-z0-9_-]+\.(?:py|java|hpp|cpp|js|ts|h))\b"#)
    private static let word = try! NSRegularExpression(pattern: #"[A-Za-z_][A-Za-z0-9_]*"#)
    /// A member written after a class (`SpanTree.link`) or called on something (`.get(`) is a name however plain it looks.
    private static let member = try! NSRegularExpression(pattern: #"\b[A-Z][A-Za-z0-9_]*\.([A-Za-z_][A-Za-z0-9_]*)\b"#)
    private static let call = try! NSRegularExpression(pattern: #"(?<![\w)\]])\.([A-Za-z_][A-Za-z0-9_]*)\("#)
    private static let camelInside = try! NSRegularExpression(pattern: #"[a-z0-9][A-Z]"#)
    /// Words that look like names and aren't the project's.
    private static let plain: Set<String> = ["JavaScript", "TypeScript", "OpenGrind", "GitHub"]

    private static func matches(_ rx: NSRegularExpression, in text: String, group: Int = 0) -> [String] {
        rx.matches(in: text, range: NSRange(text.startIndex..., in: text)).compactMap { Range($0.range(at: group), in: text).map { String(text[$0]) } }
    }

    static func looksLikeAName(_ word: String) -> Bool {
        let inner = word.trimmingCharacters(in: CharacterSet(charactersIn: "_"))
        if inner.contains("_") { return true }
        if camelInside.firstMatch(in: inner, range: NSRange(inner.startIndex..., in: inner)) != nil { return true }
        guard let first = inner.first, first.isUppercase else { return false }
        return inner.contains { $0.isLowercase } && inner.dropFirst().contains { $0.isUppercase }
    }

    /// What `text` names that `files` (path -> source) doesn't have: a file that isn't one of its files, and a name written like
    /// code that none of its files uses.
    static func unknown(in text: String, files: [String: String]) -> [String] {
        let bases = Set(files.keys.map { ($0 as NSString).lastPathComponent })
        let words = Set(files.values.flatMap { matches(word, in: $0) })
        var out: Set<String> = []
        for name in matches(file, in: text, group: 1) {
            if name.contains("/") ? files[name] == nil : !bases.contains(name) { out.insert(name) }
        }
        let rest = file.stringByReplacingMatches(in: text, range: NSRange(text.startIndex..., in: text), withTemplate: " ")
        for w in matches(word, in: rest) where looksLikeAName(w) && !words.contains(w) && !plain.contains(w) { out.insert(w) }
        for m in matches(member, in: rest, group: 1) + matches(call, in: rest, group: 1) where !words.contains(m) { out.insert(m) }
        return out.sorted()
    }

    /// A chapter's prose: its code blocks (each in its own language, shown for that language only) and its tags left out.
    static func prose(ofHTML html: String) -> String {
        var text = html.replacingOccurrences(of: #"(?s)<pre\b.*?</pre>"#, with: " ", options: .regularExpression)
        text = text.replacingOccurrences(of: "<[^>]+>", with: " ", options: .regularExpression)
        for (entity, char) in [("&lt;", "<"), ("&gt;", ">"), ("&amp;", "&")] { text = text.replacingOccurrences(of: entity, with: char) }
        return text
    }

    /// Every string of a JSON value but the words held back, which are matched as written in every spelling a name has.
    static func strings(_ value: JSONValue) -> [String] {
        switch value {
        case .string(let s): [s]
        case .array(let a): a.flatMap(strings)
        case .object(let o): o.filter { $0.key != "neverReveal" }.values.flatMap(strings)
        default: []
        }
    }
}

enum CodebaseNameCatalog {
    /// The ids of the Codebase questions the build wrote, without app tasks: an app's files have one name in every text, so it has no names.
    static var ids: [String] {
        struct Listing: Decodable { struct Item: Decodable { var id: String; var app: String? }; var questions: [Item] }
        guard let data = try? Data(contentsOf: BuiltCatalog.directory.appending(path: "codebase.json")),
              let listing = try? JSONDecoder().decode(Listing.self, from: data) else { return [] }
        return listing.questions.filter { $0.app == nil }.map(\.id).sorted()
    }

    /// Every text of the question that someone reads, as (where, text), filled in for `language`.
    static func texts(_ question: CodebaseQuestion, _ held: CodebaseHeldBack, language: CodeLanguage) -> [(String, String)] {
        let q = question.rendered(in: language)
        let h = held.rendered(in: language)
        var out: [(String, String)] = [("statement", q.statement)]
        for phase in q.phases { out += [("phase \(phase.id) title", phase.title), ("phase \(phase.id) brief", phase.brief)] }
        for e in q.explain { out.append(("explain \(e.id)", e.question)) }
        for e in q.dossier.examples { if let note = e.explanation { out.append(("example", note)) } }
        for t in q.dossier.tests { if let note = t.note { out.append(("test \(t.id)", note)) } }
        for bug in h.bugs { out += [("bug \(bug.id) what", bug.what)] + (bug.reported.map { [("bug \(bug.id) reported", $0)] } ?? []) }
        for k in h.explain { out.append(("key \(k.id)", k.key)) }
        for w in h.wrong ?? [] { out.append(("wrong \(w.id)", w.idea)) }
        for (format, chapter) in (h.chapter?.formats ?? [:]).sorted(by: { $0.key < $1.key }) {
            for part in chapter.parts { out += [("chapter \(format) \(part.part) title", part.title), ("chapter \(format) \(part.part)", NameScan.prose(ofHTML: part.html))] }
        }
        if let dossier = h.dossier { out += NameScan.strings(dossier).map { ("dossier", $0) } }
        return out
    }

    /// The language's project: the starting files and the reference's, since a text may name what a strong run adds.
    static func project(_ question: CodebaseQuestion, _ held: CodebaseHeldBack, language: CodeLanguage) -> [String: String] {
        var files = question.start[language]?.files ?? [:]
        // A file the reference changes still has the words it started with: a text may name either.
        for (path, text) in held.reference.files[language.rawValue] ?? [:] { files[path] = (files[path].map { $0 + "\n" } ?? "") + text }
        return files
    }
}

@Suite("Codebase: names in every language")
struct CodebaseNamesTests {
    static let names = CodebaseNames(
        folder: "zones",
        files: ["service": .init(paths: ["java": "DeliveryZones.java"]), "zone": .init(paths: ["java": "Zone.java"])],
        ids: ["size": ["java": "area"]],
        calls: ["zone_at": ["x", "y"], "add_zone": ["zone", "corners"]])

    @Test func markersAreFilledInForEachLanguage() {
        let text = "Open {{path:service}} or {{file:zone}}, then call `{{sig:add_zone}}` and `{{id:zone_at}}`."
        #expect(Self.names.fill(text, in: .python) == "Open zones/service.py or zone.py, then call `add_zone(zone, corners)` and `zone_at`.")
        #expect(Self.names.fill(text, in: .java) == "Open DeliveryZones.java or Zone.java, then call `addZone(zone, corners)` and `zoneAt`.")
        #expect(Self.names.fill(text, in: .cpp) == "Open zones/service.hpp or zone.hpp, then call `addZone(zone, corners)` and `zoneAt`.")
        #expect(Self.names.fill(text, in: .javascript) == "Open zones/service.js or zone.js, then call `addZone(zone, corners)` and `zoneAt`.")
    }

    @Test func aNameThatIsNotThePlainCamelCaseIsWrittenOutOnce() {
        #expect(Self.names.fill("{{id:size}}", in: .java) == "area")
        #expect(Self.names.fill("{{id:size}}", in: .python) == "size")
        #expect(Self.names.fill("{{id:unit_cost}}", in: .javascript) == "unitCost")
    }

    @Test func aMarkerTheNamesDontCoverStaysAsWrittenForTheChecksToCatch() {
        let text = "{{file:geometry}} and {{sig:orders_in}}"
        #expect(Self.names.fill(text, in: .java) == text, "Java files are named one by one")
        #expect(CodebaseNames.hasMarker(Self.names.fill(text, in: .java)))
        #expect(Self.names.fill("{{fig:order}}", in: .java) == "{{fig:order}}", "a chapter's figure marker is not a name")
    }

    @Test func fillingTwiceChangesNothing() {
        let once = Self.names.fill("{{id:zone_at}} in {{path:service}}", in: .java)
        #expect(Self.names.fill(once, in: .python) == once)
    }

    /// The table jobs/verify/test_codebase.py fills with its own fill: the two must read every case the same way.
    @Test func theSwiftFillAgreesWithThePythonFillOnTheSharedTable() throws {
        struct Table: Decodable {
            struct Case: Decodable { var text: String; var python: String; var java: String; var cpp: String; var javascript: String }
            var names: CodebaseNames
            var cases: [Case]
        }
        let file = CodebasePilots.repository.appending(path: "jobs/verify/fixtures/codebase-names.json")
        let table = try JSONDecoder().decode(Table.self, from: Data(contentsOf: file))
        #expect(table.cases.count >= 6)
        for c in table.cases {
            #expect(table.names.fill(c.text, in: .python) == c.python, "\(c.text) in Python")
            #expect(table.names.fill(c.text, in: .java) == c.java, "\(c.text) in Java")
            #expect(table.names.fill(c.text, in: .cpp) == c.cpp, "\(c.text) in C++")
            #expect(table.names.fill(c.text, in: .javascript) == c.javascript, "\(c.text) in JavaScript")
        }
    }

    @Test func aMemberAfterAClassOrACallIsANameEvenWhenPlain() {
        let java = ["SpanTree.java": "final class SpanTree { void link() {} }"]
        #expect(NameScan.unknown(in: "`SpanTree.link` and `SpanTree.walk` and `.add(`", files: java) == ["add", "walk"])
        #expect(NameScan.unknown(in: "No dots here, and e.g. a sentence.Then more", files: java) == [])
    }

    @Test func theScanFindsAFileOrAMethodTheProjectLacks() {
        let java = ["DeliveryZones.java": "class DeliveryZones { void addZone() {} }"]
        #expect(NameScan.unknown(in: "`addZone(zone, corners)` in `DeliveryZones.java`", files: java) == [])
        #expect(NameScan.unknown(in: "`add_zone(zone, corners)` in `zones/service.py`", files: java) == ["add_zone", "zones/service.py"])
        #expect(NameScan.unknown(in: "plain words and JavaScript are fine", files: java) == [])
    }

    // MARK: - All of the questions

    @Test(.enabled(if: BuiltCatalog.exists)) func theBuiltCatalogHasAllTenQuestions() {
        #expect(CodebaseNameCatalog.ids.count == 10, "stale catalog? rebuild it with mac/scripts/bundle-catalog.sh")
    }

    @Test(.enabled(if: BuiltCatalog.exists), arguments: CodebaseNameCatalog.ids)
    func everyNameAPersonReadsExistsInThatLanguage(id: String) throws {
        let library = BuiltCatalog.library()
        let question = try library.codebaseQuestion(id: id)
        let held = try #require(try library.codebaseHeldBack(id: id))
        #expect(question.names != nil && held.names == question.names, "the page and the held-back part carry the same names")
        #expect(!question.languages.isEmpty)
        var problems: [String] = []
        for language in question.languages {
            let files = CodebaseNameCatalog.project(question, held, language: language)
            for (where_, text) in CodebaseNameCatalog.texts(question, held, language: language) {
                if CodebaseNames.hasMarker(text) { problems.append("\(language.rawValue): \(where_) has a marker no name fills") }
                for name in NameScan.unknown(in: text, files: files) { problems.append("\(language.rawValue): \(where_) names \(name), which the project lacks") }
            }
        }
        #expect(problems.isEmpty, "\(id): \(problems.prefix(8).joined(separator: "; "))")
        // What the card shows is not filled in per language, so it names nothing.
        #expect(NameScan.unknown(in: question.summary, files: [:]) == [])
    }

    /// The same question in two languages reads differently exactly where it names the project.
    @Test(.enabled(if: BuiltCatalog.exists)) func theStatementOfDeliveryZonesNamesEachLanguagesOwnFiles() throws {
        let q = try BuiltCatalog.library().codebaseQuestion(id: "delivery-zones")
        #expect(q.statement.contains("{{"), "the page keeps the markers")
        let java = q.rendered(in: .java), cpp = q.rendered(in: .cpp), python = q.rendered(in: .python), js = q.rendered(in: .javascript)
        #expect(java.statement.contains("`DeliveryZones.java`") && java.statement.contains("`zoneAt(x, y)`") && !java.statement.contains("zone_at"))
        #expect(cpp.statement.contains("`zones/service.hpp`") && cpp.statement.contains("`placeOrder(order, x, y)`"))
        #expect(js.statement.contains("`zones/service.js`") && js.statement.contains("`ordersIn(zone)`"))
        #expect(python.statement.contains("`zones/service.py`") && python.statement.contains("`zone_at(x, y)`"))
        #expect(java.phases.last?.brief.contains("zoneAt") == true && java.phases.first?.brief.contains("ZoneRegistry.java") == true)
        #expect(java.explain.allSatisfy { !$0.question.contains("zone_at") })
    }

    // MARK: - What the room, the assistant, the interviewer and the review get

    @Test(.enabled(if: BuiltCatalog.exists)) @MainActor func theAssistantAndTheRoomReadTheNamesOfTheRoomsLanguage() async throws {
        let q = try BuiltCatalog.library().codebaseQuestion(id: "delivery-zones")
        let model = CodebaseFakeModel("Start with the registry.")
        let session = try CodebaseSession(question: q, format: .codeReading, language: .java, runner: CodebaseFakeRunner(),
                                          assistant: CodebasePages.assistant(model))
        #expect(session.question.statement.contains("zoneAt(x, y)") && !CodebaseNames.hasMarker(session.question.statement))
        _ = try await session.ask("Where does a point get its zone?")
        let system = try #require(model.requests.first).system.map(\.text).joined(separator: "\n")
        #expect(system.contains("zoneAt(x, y)") && system.contains("DeliveryZones.java"))
        #expect(!system.contains("zone_at") && !system.contains("zones/service.py") && !CodebaseNames.hasMarker(system))
        // Starting over in another language starts from the question as given, not from the Java text.
        let cpp = try session.fresh(in: .cpp)
        #expect(cpp.question.statement.contains("zones/service.hpp") && !cpp.question.statement.contains("DeliveryZones.java"))
        let python = try cpp.fresh(in: .python)
        #expect(python.question.statement.contains("zone_at(x, y)"))
    }

    @Test(.enabled(if: BuiltCatalog.exists)) @MainActor func theInterviewerAndTheReviewReadTheNamesOfTheRoomsLanguage() throws {
        let library = BuiltCatalog.library()
        let q = try library.codebaseQuestion(id: "delivery-zones")
        let held = try #require(try library.codebaseHeldBack(id: "delivery-zones"))
        let dossier = try #require(q.interviewDossier(format: .codeReading, heldBack: held, language: .java))
        let round = try #require(dossier.codebaseRound)
        #expect(dossier.statement.contains("zoneAt(x, y)"))
        #expect(round.dossier.orientation.contains("ZoneRegistry.java") && !round.dossier.orientation.contains(".py"))
        #expect(round.explain.allSatisfy { !$0.question.contains("zone_at") && !CodebaseNames.hasMarker($0.question) })
        #expect(round.explainKeys.allSatisfy { !$0.key.contains("twice_area") && !CodebaseNames.hasMarker($0.key) })
        #expect(!CodebaseNames.hasMarker(round.chapter) && !round.chapter.contains("zone.py"))
        #expect(round.dossier.probes.values.flatMap { $0 }.allSatisfy { !CodebaseNames.hasMarker($0.ask + $0.listen) })

        let session = try CodebaseSession(question: q, format: .codeReading, language: .javascript, runner: CodebaseFakeRunner(),
                                          assistant: CodebasePages.assistant(CodebaseFakeModel("ok")))
        let attempt = session.attempt()
        let input = CodebaseReportInput(kind: .review, question: q, format: .codeReading, heldBack: held, attempt: attempt)
        #expect(input.statement.contains("zones/service.js") && input.statement.contains("placeOrder"))
        #expect(input.explain.allSatisfy { !$0.question.contains("zone_at") })
        #expect(input.heldBack.explain.allSatisfy { !$0.key.contains("on_border") && !CodebaseNames.hasMarker($0.key) })
        #expect(input.heldBack.interviewDossier?.orientation.contains("registry.js") == true)
    }
}
