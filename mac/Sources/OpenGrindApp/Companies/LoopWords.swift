import Foundation

/// How a company's page says how often things come up, in plain words.
enum LoopWords {
    enum Band: Equatable {
        case most, aboutHalf, sometimes, rarely

        /// A kind of round in a legend: "most loops", "sometimes".
        var loops: String {
            switch self {
            case .most: "most loops"
            case .aboutHalf: "about half"
            case .sometimes: "sometimes"
            case .rarely: "rarely"
            }
        }

        /// After a kind's name in a sentence: "behavioural in some".
        var inLoops: String {
            switch self {
            case .most: "in most loops"
            case .aboutHalf: "in about half"
            case .sometimes: "sometimes"
            case .rarely: "rarely"
            }
        }
    }

    /// The band for a share of loops, 0...1.
    static func band(_ share: Double) -> Band {
        switch share {
        case 0.6...: .most
        case 0.4...: .aboutHalf
        case 0.1...: .sometimes
        default: .rarely
        }
    }

    /// How many rounds of a kind an average loop has, when that is a number to say: "one", "one or two". Nil under three quarters
    /// of one, where the band says it better.
    static func count(_ perLoop: Double) -> String? {
        guard perLoop >= 0.75 else { return nil }
        let whole = Int(perLoop.rounded(.down))
        let fraction = perLoop - Double(whole)
        if fraction < 0.25 { return word(whole) }
        if fraction >= 0.75 { return word(whole + 1) }
        return "\(word(whole)) or \(word(whole + 1))"
    }

    private static func word(_ number: Int) -> String {
        let words = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
        return number < words.count ? words[number] : "\(number)"
    }

    /// A kind that comes up more than once a loop is counted; the rest are said by band.
    static func isCounted(_ perLoop: Double) -> Bool { perLoop >= 1.25 }

    /// What a legend says after a kind's name: "one or two", "most loops". `inside` is the kind's figure with its questions
    /// asked inside other rounds counted (see `inside(kinds:)`); a kind that isn't a round of its own many times is said by band.
    static func legend(_ perLoop: Double, inside: Double? = nil) -> String {
        if isCounted(perLoop), let words = count(perLoop) { return words }
        if let inside { return band(max(inside, perLoop)).loops }
        return band(perLoop).loops
    }

    /// A kind's questions asked inside rounds of other kinds ("also" on a round, as the catalog builds it).
    struct Inside: Equatable {
        var name: String
        /// A floor, per loop: the kind's own rounds, plus one in five of every round that carries it. The catalog lists a kind
        /// as "also" in a round only when it is in at least a fifth of that kind's rounds (`ALSO_SHARE` in
        /// `jobs/publish/loops.py`), and does not keep the exact share, so this never says more than the reports back up.
        var perLoop: Double
        /// The kinds of round it is asked inside, the most frequent first.
        var hosts: [String]
    }

    /// The share of a host kind's rounds a listed "also" kind is known to be in.
    static let insideShare = 0.2

    /// Which kinds are asked inside other rounds, and how often: one entry per such kind, in order of first host. "Other" says
    /// nothing to prepare for and is left out.
    static func inside(kinds: [(name: String, perLoop: Double, also: [String])]) -> [Inside] {
        var order: [String] = []
        var floors: [String: Double] = [:]
        var hosts: [String: [String]] = [:]
        for kind in kinds {
            for name in kind.also where name != kind.name && name != "Other" {
                if floors[name] == nil {
                    order.append(name)
                    floors[name] = kinds.filter { $0.name == name }.reduce(0) { $0 + $1.perLoop }
                }
                floors[name, default: 0] += insideShare * kind.perLoop
                if !(hosts[name] ?? []).contains(kind.name) { hosts[name, default: []].append(kind.name) }
            }
        }
        return order.map { Inside(name: $0, perLoop: floors[$0] ?? 0, hosts: hosts[$0] ?? []) }
    }

    /// Under a round's name: "Also asks behavioural questions". Nil when the round carries nothing else.
    static func alsoAsks(_ names: [String]) -> String? {
        let named = names.filter { $0 != "Other" }
        guard !named.isEmpty else { return nil }
        return "Also asks " + list(named.map(plain)) + " questions"
    }

    /// A kind's name as a plain word before "questions": "behavioural", "system design"; a name in capitals stays ("SQL").
    private static func plain(_ name: String) -> String {
        name.dropFirst().first?.isUppercase == true ? name : name.lowercased()
    }

    /// "Usually one or two DSA rounds, then System Design and Build": the kinds that come up about every loop, or more.
    /// Nil when none do.
    static func headline(kinds: [(name: String, perLoop: Double)]) -> String? {
        func rounds(_ kind: (name: String, perLoop: Double)) -> String? {
            count(kind.perLoop).map { "\($0) \(lowered(kind.name)) \($0 == "one" ? "round" : "rounds")" }
        }
        let many = kinds.filter { isCounted($0.perLoop) }.compactMap(rounds)
        let once = kinds.filter { !isCounted($0.perLoop) && count($0.perLoop) != nil }
        if many.isEmpty { return once.isEmpty ? nil : "Usually " + list(once.compactMap(rounds)) }
        return "Usually " + list(many) + (once.isEmpty ? "" : ", then " + list(once.map { lowered($0.name) }))
    }

    /// "Usually 4 rounds in all. Build comes up in most loops, Behavioural sometimes.": the rest of the loop, which the
    /// headline leaves out. Kinds that come up rarely are in the legend only.
    /// A kind asked inside other rounds is said once, as questions ("Behavioural questions come up in most loops, inside the
    /// DSA and System Design rounds"), not also as a round of its own.
    static func detail(rounds: Double?, kinds: [(name: String, perLoop: Double)], inside: [Inside] = []) -> String? {
        var sentences: [String] = []
        let insideNames = Set(inside.map(\.name))
        if let rounds { sentences.append("Usually \(roundsText(rounds)) \(roundsText(rounds) == "1" ? "round" : "rounds") in all.") }
        let rest = kinds.filter { count($0.perLoop) == nil && band($0.perLoop) != .rarely && !insideNames.contains($0.name) }
        if let first = rest.first {
            let others = rest.dropFirst().map { "\(lowered($0.name)) \(band($0.perLoop).inLoops)" }
            sentences.append(([cap(first.name) + " comes up " + band(first.perLoop).inLoops] + others).joined(separator: ", ") + ".")
        }
        for item in inside where band(item.perLoop) != .rarely {
            let hosts = list(item.hosts.map(lowered)) + (item.hosts.count == 1 ? " round" : " rounds")
            sentences.append("\(cap(item.name)) questions come up \(band(item.perLoop).inLoops), inside the \(hosts).")
        }
        return sentences.isEmpty ? nil : sentences.joined(separator: " ")
    }

    /// "4", or "4½": the median of whole loops can fall between two.
    static func roundsText(_ value: Double) -> String {
        let halves = (value * 2).rounded()
        let whole = Int(halves / 2)
        return halves.truncatingRemainder(dividingBy: 2) == 0 ? "\(whole)" : "\(whole)½"
    }

    /// "a, b and c".
    static func list(_ parts: [String]) -> String {
        guard parts.count > 1 else { return parts.first ?? "" }
        return parts.dropLast().joined(separator: ", ") + " and " + parts[parts.count - 1]
    }

    /// A kind's name inside a sentence: "Machine learning" is "machine learning"; a category's name keeps its case.
    static func lowered(_ name: String) -> String {
        guard !["DSA", "Build", "System Design", "SQL", "Behavioural", "Fundamentals"].contains(name) else { return name }
        let second = name.dropFirst().first
        return second.map { $0.isLowercase } ?? true ? name.prefix(1).lowercased() + name.dropFirst() : name
    }

    private static func cap(_ name: String) -> String { name.prefix(1).uppercased() + name.dropFirst() }
}
