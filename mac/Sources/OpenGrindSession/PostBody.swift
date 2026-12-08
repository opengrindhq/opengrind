import CryptoKit
import Foundation
import OpenGrindData

/// A round's words: the stage and category the share form picks, the taxonomy's round kind the API takes, and the older word
/// that older posts carry and the older screens show (`older_words` in catalog/round-words.yaml; `RoundWordsTests` keeps the
/// two equal).
public enum RoundWords {
    /// The taxonomy's stages, in order.
    public static let stages: [(id: String, name: String)] = [
        ("oa", "Online assessment"), ("phone", "Phone screen"), ("take-home", "Take-home project"), ("loop", "The loop"), ("team-match", "Team match"),
    ]

    /// The seven categories as the catalog names them (`categories` in catalog/taxonomy.yaml; `RoundWordsTests` keeps the two equal).
    public static let categories: [(id: String, name: String)] = [
        ("dsa", "DSA"), ("build", "Build"), ("system-design", "System Design"), ("sql", "SQL"), ("behavioural", "Behavioural"),
        ("fundamentals", "Fundamentals"), ("debug-review", "Codebase"),
    ]

    public static func name(ofCategory id: String?) -> String? {
        categories.first { $0.id == id }?.name
    }

    /// What a round is, as its card says it: "The loop · SQL", "Online assessment · DSA", or only the stage when it was about none
    /// of the seven.
    public static func title(of round: Experience.Round) -> String {
        [title(ofStage: round.roundStage), name(ofCategory: round.roundCategory)].compactMap { $0 }.joined(separator: " · ")
    }

    /// What a post of one round was: the stage, or in the loop the category. "Interview" when it says neither.
    public static func shape(of round: Experience.Round) -> String {
        round.roundStage == "loop" ? name(ofCategory: round.roundCategory) ?? "Interview" : title(ofStage: round.roundStage)
    }

    /// A stored stage, or one of the older round words, as the screens say it; a word nobody defined, capitalised.
    public static func title(ofStage raw: String) -> String {
        if let stage = stages.first(where: { $0.id == raw }) { return stage.name }
        return RoundKind(rawValue: raw)?.title ?? capitalised(raw)
    }

    /// A stored level as the screens say it: the taxonomy's name for a band (`names`), or what someone typed.
    public static func title(ofLevel raw: String, names: [String: String]) -> String {
        names[raw] ?? capitalised(raw)
    }

    private static func capitalised(_ word: String) -> String {
        word.prefix(1).uppercased() + word.dropFirst()
    }

    /// The round kind of a round of a category: what the API takes. A round about none of the seven is `other`.
    public static func kind(forCategory category: String?) -> String {
        switch category {
        case "dsa": "dsa"
        case "build": "lld"
        case "system-design": "system-design"
        case "sql": "sql"
        case "behavioural": "behavioural"
        case "fundamentals": "fundamentals"
        default: "other"
        }
    }

    /// The category a round kind belongs to; nil for your own work and anything else.
    public static func category(forKind kind: String) -> String? {
        switch kind {
        case "dsa": "dsa"
        case "lld", "machine-coding", "implementation": "build"
        case "system-design": "system-design"
        case "sql": "sql"
        case "ml", "fundamentals": "fundamentals"
        case "behavioural": "behavioural"
        default: nil
        }
    }

    /// `older_words`: the older word that older posts carry and the older screens show, for a stage and a round kind.
    public static func importWord(stage: String, kind: String) -> String {
        if stage == "oa" { return "online-assessment" }
        if stage == "phone" { return "phone" }
        switch kind {
        case "dsa": return "coding"
        case "system-design": return "system-design"
        case "behavioural": return "behavioral"
        default: return "other"
        }
    }

    /// The stage and round kind one of the older form's six words stands for.
    public static func legacy(_ word: String) -> (stage: String, kind: String) {
        switch word {
        case "online-assessment": ("oa", "dsa")
        case "phone": ("phone", "dsa")
        case "coding": ("loop", "dsa")
        case "system-design": ("loop", "system-design")
        case "behavioral": ("loop", "behavioural")
        default: ("loop", "other")
        }
    }
}

/// A post as user.db and the outbox keep it: the API's Post (`formats/api.yaml`). The app's own `Experience` is rebuilt from
/// it for screens that still show one.
enum PostBody {
    /// The stage and round kind the older share form's six kinds stand for.
    static func stageAndKind(_ legacy: String) -> (stage: String, kind: String) { RoundWords.legacy(legacy) }

    /// A stage slug for whatever a tap holds: a stage already, or one of the older share form's round kinds.
    static func stage(for value: String) -> String {
        ["oa", "phone", "take-home", "loop", "team-match"].contains(value) ? value : stageAndKind(value).stage
    }

    static func legacyKind(stage: String, kind: String) -> String { RoundWords.importWord(stage: stage, kind: kind) }

    static func slug(_ text: String) -> String {
        let folded = text.folding(options: [.diacriticInsensitive, .caseInsensitive], locale: nil).lowercased()
        var out = ""
        for ch in folded {
            if ch.isLetter || ch.isNumber, ch.isASCII { out.append(ch) } else if !out.hasSuffix("-") { out.append("-") }
        }
        return out.trimmingCharacters(in: CharacterSet(charactersIn: "-"))
    }

    /// The same two ids for the same input, so a post saved again is the same post: a UUID built from a hash.
    static func stableUUID(_ text: String) -> String {
        let bytes = Array(SHA256.hash(data: Data(text.utf8)).prefix(16))
        var b = bytes
        b[6] = (b[6] & 0x0F) | 0x40
        b[8] = (b[8] & 0x3F) | 0x80
        let hex = b.map { String(format: "%02x", $0) }.joined()
        return "\(hex.prefix(8))-\(hex.dropFirst(8).prefix(4))-\(hex.dropFirst(12).prefix(4))-\(hex.dropFirst(16).prefix(4))-\(hex.dropFirst(20))"
    }

    /// `local` adds what only this Mac keeps (when the post was made), so the body that is sent stays exactly the API's `Post`.
    static func body(from experience: Experience, clientID: String, local: Bool = false) -> String? {
        var post: [String: Any] = [
            "client_id": clientID,
            "company_id": slug(experience.company),
            "interviewed_on": interviewedOn(experience),
            "rounds": experience.rounds.sorted { $0.position < $1.position }.map { round -> [String: Any] in
                // A round the form picked carries its stage and category; an older one only its word.
                let (stage, kind) = round.stage.map { ($0, RoundWords.kind(forCategory: round.category)) } ?? stageAndKind(round.kind)
                var out: [String: Any] = ["stage": stage, "kind": kind]
                if let minutes = round.minutes { out["minutes"] = minutes }
                if let notes = round.notes, !notes.isEmpty { out["notes"] = notes }
                let questions = round.questions.compactMap { ref -> [String: Any]? in
                    var q: [String: Any] = [:]
                    if let id = ref.id {
                        q["question_id"] = id
                    } else if let title = ref.title {
                        var request: [String: Any] = ["client_key": stableUUID("\(clientID)|\(title)"), "title": title]
                        if let description = ref.description, !description.isEmpty { request["description"] = description }
                        q["request"] = request
                    } else {
                        return nil
                    }
                    if let variant = ref.variant { q["variant"] = variant }
                    return q
                }
                if !questions.isEmpty { out["questions"] = questions }
                return out
            },
        ]
        // Picked from the ladder: the family and band themselves. Typed: the words, which the review maps later.
        if let family = experience.family, let band = experience.band {
            post["family"] = family
            post["band"] = band
        } else {
            if let role = experience.role, !role.isEmpty { post["role_text"] = role }
            if let level = experience.level, !level.isEmpty { post["level_text"] = level }
        }
        if let location = experience.location, !location.isEmpty { post["location"] = location }
        if let outcome = experience.outcome { post["outcome"] = outcome }
        if let notes = experience.notes, !notes.isEmpty { post["notes"] = notes }
        if let name = experience.name, !name.isEmpty { post["shown_name"] = name }
        if local {
            post["posted_at"] = UserTime.string(experience.postedAt)
            post["company_name"] = experience.company  // the name as typed; `company_id` is its slug
        }
        guard let data = try? JSONSerialization.data(withJSONObject: post, options: [.sortedKeys]) else { return nil }
        return String(decoding: data, as: UTF8.self)
    }

    static func interviewedOn(_ experience: Experience) -> String {
        let text = EvidenceDate.month(experience.date)
        guard experience.precision == "day" else { return text }
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        let day = calendar.component(.day, from: experience.date)
        return text + String(format: "-%02d", day)
    }

    /// The post as the screens show it. A queued post has no server id yet: it gets a negative number from its client id.
    static func experience(fromBody body: String, serverID: Int?, clientID: String) -> Experience? {
        guard let data = body.data(using: .utf8), let json = (try? JSONSerialization.jsonObject(with: data)) as? [String: Any] else { return nil }
        let on = (json["interviewed_on"] as? String) ?? ""
        let precision = on.count > 7 ? "day" : "month"
        guard let date = EvidenceDate.parse(on) else { return nil }
        let rounds = ((json["rounds"] as? [[String: Any]]) ?? []).enumerated().map { index, round -> Experience.Round in
            let questions = ((round["questions"] as? [[String: Any]]) ?? []).map { q -> Experience.QuestionRef in
                let request = q["request"] as? [String: Any]
                return .init(id: q["question_id"] as? String, title: request?["title"] as? String, description: request?["description"] as? String, variant: q["variant"] as? String)
            }
            let stage = round["stage"] as? String ?? "", kind = round["kind"] as? String ?? ""
            return .init(
                position: index + 1, kind: legacyKind(stage: stage, kind: kind),
                minutes: round["minutes"] as? Int, notes: round["notes"] as? String, questions: questions,
                stage: stage.isEmpty ? nil : stage, category: RoundWords.category(forKind: kind))
        }
        let id = serverID ?? -Int(truncatingIfNeeded: abs(stableHash(clientID) % 1_000_000_000) + 1)
        return Experience(
            id: id, company: (json["company_name"] as? String) ?? (json["company_id"] as? String) ?? "", role: json["role_text"] as? String, level: json["level_text"] as? String,
            location: json["location"] as? String, date: date, precision: precision, outcome: json["outcome"] as? String,
            notes: json["notes"] as? String, name: json["shown_name"] as? String, helpful: 0,
            postedAt: (json["posted_at"] as? String).flatMap { UserTime.date($0) } ?? date, rounds: rounds)
    }

    static func stableHash(_ text: String) -> Int {
        var hash: UInt64 = 1469598103934665603
        for byte in text.utf8 { hash = (hash ^ UInt64(byte)) &* 1099511628211 }
        return Int(hash >> 2)
    }
}
