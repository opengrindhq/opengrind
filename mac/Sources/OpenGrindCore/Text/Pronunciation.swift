import Foundation

/// How the voice says the words voices get wrong: `formats/pronunciation.json`, read from the copy in this
/// module's resources. Acronyms in capitals ("id" → "ID"), respellings ("ID" → "eye dee", "NoSQL" → "no sequel"), numbers with
/// units ("10k" → "10 thousand", "300ms" → "300 milliseconds") and homographs by their neighbours ("a read
/// replica" → "a reed replica", "the row was read" stays). Only the text sent to TTS is rewritten.
public struct Pronunciation: @unchecked Sendable {   // NSRegularExpression is immutable once made
    struct File: Decodable {
        struct Unit: Decodable {
            var written: [String]
            var one: String
            var many: String
            var spaced: Bool
            /// Words it is never read before: "100s of rows" is hundreds.
            var notBefore: [String]?
            /// The most digits its number may have: "1990s" is a decade.
            var digits: Int?
        }
        struct Numbers: Decodable {
            var magnitudes: [String: String]
            var times: String
            var units: [Unit]
            var per: [String: String]
            var rates: [String: String]
        }
        struct Homograph: Decodable {
            var word: String
            var say: String
            var always: Bool?
            /// Said the table's way when nothing else decides.
            var otherwise: Bool?
            var atStart: Bool?
            var beforeHyphen: Bool?
            var skipBack: [String]?
            var leaveAfter: [String]?
            var leaveBefore: [String]?
            var sayAfter: [String]?
            var sayBefore: [String]?
        }
        struct Capitals: Decodable { var list: [String] }
        struct Words: Decodable { var say: [String: String] }
        struct Homographs: Decodable { var list: [Homograph] }
        var pronunciation: Int
        var capitals: Capitals
        var words: Words
        var numbers: Numbers
        var homographs: Homographs
    }

    let file: File
    private let homographs: [String: File.Homograph]
    private let capitalRx: NSRegularExpression
    private let wordRx: NSRegularExpression?
    private let rateRx: NSRegularExpression?
    private let ratesLowercased: [String: String]
    private let magnitudeRx: NSRegularExpression
    private let timesRx: NSRegularExpression
    private let unitRx: NSRegularExpression
    private let units: [String: File.Unit]
    private let perRx: NSRegularExpression
    private let homographRx: NSRegularExpression

    /// The copy bundled with the app. jobs/verify/formats.py keeps it equal to formats/pronunciation.json.
    public static let shared: Pronunciation = {
        guard let data = try? BoardFormats.data("pronunciation") else { fatalError("the bundled Formats/pronunciation.json is missing") }
        do {
            return try Pronunciation(data: data)
        } catch {
            fatalError("the bundled Formats/pronunciation.json can't be read: \(error)")
        }
    }()

    init(data: Data) throws {
        let file = try JSONDecoder().decode(File.self, from: data)
        self.file = file
        homographs = Dictionary(file.homographs.list.map { ($0.word, $0) }, uniquingKeysWith: { a, _ in a })
        // Longest first, so "HTTPS" is tried before "HTTP".
        func alternation(_ keys: some Sequence<String>) -> String {
            keys.sorted { $0.count != $1.count ? $0.count > $1.count : $0 < $1 }
                .map(NSRegularExpression.escapedPattern(for:)).joined(separator: "|")
        }
        capitalRx = Rx.make("(?<![A-Za-z0-9_'’])(\(alternation(file.capitals.list)))(s?)(?![A-Za-z0-9_'’])", .caseInsensitive)
        wordRx = file.words.say.isEmpty ? nil
            : Rx.make("(?<![A-Za-z0-9_])(\(alternation(file.words.say.keys)))(?![A-Za-z0-9_])")
        ratesLowercased = Dictionary(file.numbers.rates.map { ($0.key.lowercased(), $0.value) }, uniquingKeysWith: { a, _ in a })
        rateRx = file.numbers.rates.isEmpty ? nil
            : Rx.make("(?<![A-Za-z0-9_])(\(alternation(file.numbers.rates.keys)))(?![A-Za-z0-9_])", .caseInsensitive)
        let number = #"(?<![\w.])(\d+(?:\.\d+)?)"#
        magnitudeRx = Rx.make(number + "(\(alternation(file.numbers.magnitudes.keys)))(?![A-Za-z0-9_])")
        timesRx = Rx.make(number + #"[xX](?![A-Za-z0-9_])"#)
        var units: [String: File.Unit] = [:]
        for unit in file.numbers.units { for w in unit.written { units[w] = unit } }
        self.units = units
        unitRx = Rx.make(number + #"(\s?)("# + alternation(units.keys) + #")(?![A-Za-z0-9_])(?=(?:\s+([A-Za-z]+))?)"#)
        perRx = Rx.make(#"(?<=[A-Za-z]{2}|\d)\s?/\s?("# + alternation(file.numbers.per.keys) + #")(?![A-Za-z0-9_])"#)
        homographRx = Rx.make("(?<![A-Za-z'’])(\(alternation(file.homographs.list.map(\.word))))(?![A-Za-z'’])", .caseInsensitive)
    }

    // MARK: - Numbers

    /// "10k" → "10 thousand", "2x" → "2 times", "300ms" → "300 milliseconds",
    /// "2 TB/day" → "2 terabytes per day". Runs before the code rules, so "/" here is never "over".
    public func numbers(_ text: String) -> String {
        var s = text
        if let rateRx {
            s = Rx.replace(rateRx, in: s) { g in ratesLowercased[g[1].lowercased()] ?? g[0] }
        }
        s = Rx.replace(magnitudeRx, in: s) { g in "\(g[1]) \(file.numbers.magnitudes[g[2]] ?? g[2])" }
        s = Rx.replace(timesRx, in: s) { g in "\(g[1]) \(file.numbers.times)" }
        s = Rx.replace(unitRx, in: s, unitMatch)
        s = Rx.replace(perRx, in: s) { g in " per \(file.numbers.per[g[1]] ?? g[1])" }
        return s
    }

    private func unitMatch(_ g: [String]) -> String {
        guard let unit = units[g[3]] else { return g[0] }
        if !unit.spaced && !g[2].isEmpty { return g[0] }
        if let digits = unit.digits, (g[1].split(separator: ".").first?.count ?? 0) > digits { return g[0] }
        if (unit.notBefore ?? []).contains(g[4].lowercased()) { return g[0] }
        return "\(g[1]) \(g[1] == "1" ? unit.one : unit.many)"
    }

    // MARK: - Words

    /// The respellings alone. Runs before the code rules too, so a mixed-case name ("NoSQL", "OAuth") is
    /// respelled before identifier splitting takes it apart.
    public func respelled(_ text: String) -> String {
        guard let wordRx else { return text }
        return Rx.replace(wordRx, in: text) { g in file.words.say[g[1]] ?? g[0] }
    }

    /// Acronyms in capitals, then respellings, then homographs. Runs after the code rules, so a name split from
    /// "user_id" or "requestId" is said as "user ID" is.
    public func words(_ text: String) -> String {
        // "id", "Id", "ids" → "ID", "IDs": a voice says a lower-case acronym as a word.
        let s = Rx.replace(capitalRx, in: text) { g in g[1].uppercased() + g[2] }
        return homographsSaid(respelled(s))
    }

    // MARK: - Homographs

    private static let sentenceBreak: Set<Character> = [".", "!", "?", ";", ":", "\n", "—", "–", "(", ")", "\""]
    private static let word = Rx.make(#"[A-Za-z]+(?:['’][A-Za-z]+)*"#)

    private func homographsSaid(_ text: String) -> String {
        let ns = text as NSString
        let matches = homographRx.matches(in: text, range: NSRange(location: 0, length: ns.length))
        guard !matches.isEmpty else { return text }
        let result = NSMutableString(string: text)
        for match in matches.reversed() {
            let written = ns.substring(with: match.range)
            guard let h = homographs[written.lowercased()] else { continue }
            let before = ns.substring(to: match.range.location)
            let after = ns.substring(from: match.range.location + match.range.length)
            guard Self.decide(h, before: before, after: after) else { continue }
            let said = written.first?.isUppercase == true ? h.say.prefix(1).uppercased() + h.say.dropFirst() : h.say
            result.replaceCharacters(in: match.range, with: said)
        }
        return result as String
    }

    /// Whether a homograph is said the table's way here. When nothing decides, `otherwise` does.
    static func decide(_ h: File.Homograph, before: String, after: String) -> Bool {
        if h.always == true { return true }
        if h.beforeHyphen == true, after.first == "-" { return true }
        let previous = previousWords(before)
        let skip = Set(h.skipBack ?? [])
        let prev = previous.first { !skip.contains($0) }
        let next = nextWord(after)
        if let prev, (h.leaveAfter ?? []).contains(prev) { return false }
        if let next, (h.leaveBefore ?? []).contains(next) { return false }
        if let prev, (h.sayAfter ?? []).contains(prev) { return true }
        if let next, (h.sayBefore ?? []).contains(next) { return true }
        if prev == nil, h.atStart == true { return true }
        return h.otherwise == true
    }

    /// The words before, nearest first, back to the start of the sentence. Lowercased; a contraction is
    /// read as its verb ("it's" → "is", "we've" → "have", "they'd" → "had", "they're" → "are").
    static func previousWords(_ before: String) -> [String] {
        let start = before.lastIndex(where: { sentenceBreak.contains($0) }).map { before.index(after: $0) } ?? before.startIndex
        let clause = String(before[start...])
        let ns = clause as NSString
        return word.matches(in: clause, range: NSRange(location: 0, length: ns.length)).reversed().map {
            contractionVerb(ns.substring(with: $0.range).lowercased().replacingOccurrences(of: "’", with: "'"))
        }
    }

    private static func contractionVerb(_ w: String) -> String {
        if w.hasSuffix("n't") { return w }
        if w.hasSuffix("'s") { return "is" }
        if w.hasSuffix("'ve") { return "have" }
        if w.hasSuffix("'d") { return "had" }
        if w.hasSuffix("'re") { return "are" }
        if w.hasSuffix("'ll") { return "will" }
        return w
    }

    /// The next word, when only spaces stand between; nil at a punctuation mark or the end.
    static func nextWord(_ after: String) -> String? {
        let trimmed = after.drop(while: { $0 == " " || $0 == "\t" })
        guard let first = trimmed.first, first.isLetter else { return nil }
        return String(trimmed.prefix(while: { $0.isLetter })).lowercased()
    }
}
