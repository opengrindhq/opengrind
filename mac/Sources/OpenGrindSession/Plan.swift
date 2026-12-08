import Foundation
import OpenGrindCore
import OpenGrindLLM
import Synchronization

/// How a plan role's calls travel: which route of the plan's server and which client (`formats/plan.yaml`).
public enum PlanFormat: String, Codable, Sendable, Hashable, CaseIterable {
    case claude, chat, gemini

    /// The provider whose catalogue and reasoning table describe the model: what the plan's route forwards to.
    public var provider: ModelProvider {
        switch self {
        case .claude: .anthropic
        case .chat: .openrouter
        case .gemini: .gemini
        }
    }

    /// The route under the plan's base that this format's client uses as its own base.
    var path: String { "v1/ai/\(rawValue)" }
}

/// A role that runs through the plan: which format, and which role the plan answered it for. Kept in the role's `RoleModel`, so a
/// session's saved settings say what ran. The role is the plan's, not the slot's: Learn runs the teacher in the talker's slot and its
/// calls still say `teacher`.
public struct PlanRoute: Codable, Sendable, Hashable {
    public var format: PlanFormat
    public var role: ModelRole
    public init(format: PlanFormat, role: ModelRole) { self.format = format; self.role = role }

    /// The most output a call of `role` may ask the plan for (`formats/plan.yaml`, the role header); nil where the contract sets none.
    /// The server refuses a bigger one, so a talker that thinks gets this, not the larger budget it gets on a key of its own.
    public static func replyCap(_ role: ModelRole) -> Int? {
        role == .talker ? 4_000 : nil
    }
}

/// One role of `GET /v1/plan`: what the plan chose for it.
public struct PlanRoleModel: Codable, Sendable, Hashable {
    public var format: PlanFormat
    public var model: String
    /// The app's name for the effort; nil is the model's default.
    public var effort: String?

    public init(format: PlanFormat, model: String, effort: String?) {
        self.format = format; self.model = model; self.effort = effort
    }
}

public struct PlanRoles: Codable, Sendable, Hashable {
    public var talker: PlanRoleModel
    public var thinker: PlanRoleModel
    public var report: PlanRoleModel
    public var teacher: PlanRoleModel
    /// The Codebase assistant. Optional in the reply, so an older server's still parses; without it a With AI
    /// session can't start on the plan (`hasAssistant`).
    public var assistant: PlanRoleModel?

    public init(talker: PlanRoleModel, thinker: PlanRoleModel, report: PlanRoleModel, teacher: PlanRoleModel, assistant: PlanRoleModel? = nil) {
        self.talker = talker; self.thinker = thinker; self.report = report; self.teacher = teacher; self.assistant = assistant
    }

    /// The plan's choice for `role`. With no assistant in the reply, its slot holds the talker's choice so every other session
    /// still runs; a With AI session checks `hasAssistant` before it starts.
    public subscript(role: ModelRole) -> PlanRoleModel {
        switch role {
        case .talker: talker
        case .thinker: thinker
        case .report: report
        case .teacher: teacher
        case .assistant: assistant ?? talker
        }
    }

    /// Whether the plan's server named the assistant's model.
    public var hasAssistant: Bool { assistant != nil }
}

/// The plan's state as `GET /v1/plan` answers it. The app is never told an amount of money, tokens or allowance: only a whole
/// percentage and dates.
public struct PlanState: Codable, Sendable, Hashable {
    public enum Status: String, Codable, Sendable, Hashable {
        /// Never bought, or ended. (Not `none`: that reads as `Optional.none` wherever a status is optional.)
        case noPlan = "none"
        case active, ending
        case onHold = "on_hold"

        /// A status this build doesn't know reads as none: nothing is promised that the server didn't say.
        public init(from decoder: Decoder) throws {
            self = Status(rawValue: try decoder.singleValueContainer().decode(String.self)) ?? .noPlan
        }
    }

    /// What the packs bought on top of the month have left, all together (packs). Present only while some pack has
    /// use left.
    public struct Pack: Codable, Sendable, Hashable {
        /// Whole percent of all unexpired packs' use that is left.
        public var left: Int
        /// The latest expiry among the packs with use left; as the server wrote it.
        public var until: String

        public init(left: Int, until: String) { self.left = left; self.until = until }

        public var percentLeft: Int { min(max(left, 0), 100) }
        public var untilDate: Date? { PlanState.date(until) }
    }

    /// What one typical interview, lesson, report or summary uses, as a whole percent of the month's share (of one pack's, with no
    /// month). Each is absent when the server doesn't say, and nothing is shown for it then.
    public struct Estimates: Codable, Sendable, Hashable {
        public var interview: Int?
        public var lesson: Int?
        public var report: Int?
        public var summary: Int?
        /// A help session's; optional in `formats/plan.yaml`, so an older server's reply has none.
        public var help: Int?
        /// A With AI practice's and interview's; sent only once measured, so most replies have neither.
        public var assisted: Int?
        public var assistedInterview: Int?

        public init(
            interview: Int? = nil, lesson: Int? = nil, report: Int? = nil, summary: Int? = nil, help: Int? = nil, assisted: Int? = nil,
            assistedInterview: Int? = nil
        ) {
            self.interview = interview; self.lesson = lesson; self.report = report; self.summary = summary; self.help = help
            self.assisted = assisted; self.assistedInterview = assistedInterview
        }

        private enum CodingKeys: String, CodingKey { case interview, lesson, report, summary, help, assisted, assistedInterview }

        public init(from decoder: Decoder) throws {
            let container = try decoder.container(keyedBy: CodingKeys.self)
            // One field that isn't a whole number costs only itself.
            func read(_ key: CodingKeys) -> Int? {
                (try? container.decodeIfPresent(Int.self, forKey: key)).map { min(max($0, 0), 100) }
            }
            interview = read(.interview); lesson = read(.lesson); report = read(.report); summary = read(.summary); help = read(.help)
            assisted = read(.assisted); assistedInterview = read(.assistedInterview)
        }
    }

    public var status: Status
    /// Percent of this month's use, rounded down.
    public var used: Int?
    /// When use goes back to 0, or the plan ends if `ending`; as the server wrote it.
    public var resets: String?
    public var roles: PlanRoles?
    /// The answer named roles, and some role was in a form this build can't call (a format added after it): the plan is there,
    /// but this version can't run on it. Not kept in the cache: the next fetch says again.
    public var rolesUnreadable = false
    public var pack: Pack?
    public var estimates: Estimates?

    public init(
        status: Status, used: Int? = nil, resets: String? = nil, roles: PlanRoles? = nil, pack: Pack? = nil, estimates: Estimates? = nil
    ) {
        self.status = status; self.used = used; self.resets = resets; self.roles = roles; self.pack = pack; self.estimates = estimates
    }

    private enum CodingKeys: String, CodingKey { case status, used, resets, roles, pack, estimates }

    public init(from decoder: Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        status = try container.decode(Status.self, forKey: .status)
        used = try? container.decodeIfPresent(Int.self, forKey: .used)
        resets = try? container.decodeIfPresent(String.self, forKey: .resets)
        // Each role on its own: one this build can't call must not cost the answer the others, nor how much of the month is left.
        if let found = try? container.decodeIfPresent([String: TolerantRole].self, forKey: .roles) {
            let chosen = found.compactMapValues(\.role)
            if let talker = chosen["talker"], let thinker = chosen["thinker"], let report = chosen["report"], let teacher = chosen["teacher"] {
                roles = PlanRoles(talker: talker, thinker: thinker, report: report, teacher: teacher, assistant: chosen["assistant"])
            } else {
                roles = nil
                rolesUnreadable = true
            }
        } else {
            roles = nil
        }
        pack = try? container.decodeIfPresent(Pack.self, forKey: .pack)
        estimates = try? container.decodeIfPresent(Estimates.self, forKey: .estimates)
    }

    /// One role as it came: nil when this build can't read it.
    private struct TolerantRole: Decodable {
        var role: PlanRoleModel?
        init(from decoder: Decoder) throws { role = try? PlanRoleModel(from: decoder) }
    }

    public static let empty = PlanState(status: .noPlan)

    /// The monthly plan is running: active, or cancelled but still running.
    public var hasMonth: Bool { status == .active || status == .ending }

    /// Whether calls are allowed now: the month is running, or a pack has use left.
    public var allowsCalls: Bool { hasMonth || pack != nil }

    /// "N% used", clamped to 0...100.
    public var percentUsed: Int { min(max(used ?? 0, 0), 100) }

    /// "N% left" of the month, clamped; nil with no month.
    public var monthPercentLeft: Int? { hasMonth ? 100 - percentUsed : nil }

    public var resetsDate: Date? { resets.flatMap(Self.date) }

    /// The month still has use in it. A month last seen full whose reset day has passed counts as having some: the server knows, and
    /// asks again at a session's start.
    public func monthIsUsable(now: Date = Date()) -> Bool {
        guard hasMonth else { return false }
        return percentUsed < 100 || (resetsDate.map { $0 <= now } ?? false)
    }

    /// A pack has use left. A pack past its expiry has none.
    public func packIsUsable(now: Date = Date()) -> Bool {
        guard let pack, pack.percentLeft > 0 else { return false }
        return pack.untilDate.map { $0 > now } ?? true
    }

    /// Something could be run on, from what was last seen.
    public func hasUse(now: Date = Date()) -> Bool { monthIsUsable(now: now) || packIsUsable(now: now) }

    /// There was a month or a pack, and none of it has use left: calls answer 402 `used_up`. Not the same as having nothing: that is
    /// `no_plan`.
    public func isUsedUp(now: Date = Date()) -> Bool { (hasMonth || pack != nil) && !hasUse(now: now) }

    /// The reset (or end) date as the person reads it, in their own time zone: "Dec 17, 2026".
    public func resetsText(timeZone: TimeZone = .current, locale: Locale = .current) -> String? {
        resetsDate.map { PlanFailure.dayText($0, timeZone: timeZone, locale: locale) }
    }

    /// When the packs run out, as the person reads it.
    public func packUntilText(timeZone: TimeZone = .current, locale: Locale = .current) -> String? {
        pack?.untilDate.map { PlanFailure.dayText($0, timeZone: timeZone, locale: locale) }
    }

    static func date(_ text: String) -> Date? {
        let formatter = ISO8601DateFormatter()
        formatter.formatOptions = [.withInternetDateTime]
        return formatter.date(from: text)
    }
}

/// The signed-in session as the app holds it now. Clients built for a session read it on every request instead of keeping a copy, so
/// after a 401 and a fresh sign-in the same client's Retry sends the new token.
public final class PlanSession: Sendable {
    private struct Held { var token: String; var account: String? }
    private let held: Mutex<Held>

    /// - Parameter account: the OpenGrind account id the token is for; nil when it isn't known.
    public init(_ token: String, account: String? = nil) { held = Mutex(Held(token: token, account: account)) }

    public var current: String { held.withLock { $0.token } }
    /// The account the token is for now.
    public var account: String? { held.withLock { $0.account } }
    public func set(_ new: String, account: String? = nil) { held.withLock { $0 = Held(token: new, account: account) } }

    /// The token, only while it is still `account`'s: after a sign-out and a sign-in as someone else, a session that began as
    /// `account` sends nothing rather than the other account's token.
    public func current(for account: String?) -> String {
        held.withLock { held in account == nil || held.account == account ? held.token : "" }
    }
}

/// Everything a model call through the plan needs: where, and as whom.
public struct PlanAccess: Sendable {
    public var planBase: URL
    public var source: PlanSession
    /// The account this access began as (`PlanSession.account` when it was made); calls send no token for any other.
    public var account: String?
    public var clientVersion: String
    public var urlSession: URLSession

    public init(planBase: URL, session: PlanSession, clientVersion: String = CommunityClient.clientVersion, urlSession: URLSession = .shared) {
        self.planBase = planBase; self.source = session; self.clientVersion = clientVersion; self.urlSession = urlSession
        account = session.account
    }

    public init(planBase: URL, session: String, clientVersion: String = CommunityClient.clientVersion, urlSession: URLSession = .shared) {
        self.init(planBase: planBase, session: PlanSession(session), clientVersion: clientVersion, urlSession: urlSession)
    }

    /// The token right now, if it is still the account this access began as.
    public var session: String { source.current(for: account) }

    public var client: PlanClient { PlanClient(planBase: planBase, session: session, clientVersion: clientVersion, urlSession: urlSession) }

    /// The base address a format's client is given.
    public func base(for format: PlanFormat) -> URL { planBase.appending(path: format.path) }

    /// What the plan's server asks of every model call besides the session.
    public func headers(for role: ModelRole) -> [String: String] {
        ["OpenGrind-Client": clientVersion, "OpenGrind-Role": role.rawValue]
    }
}

/// Why a call to the plan's server failed, from its `{error: {code, message}}`.
public enum PlanFailure: Error, Sendable, Hashable, LocalizedError {
    /// A 401: the session expired, or the account no longer exists. Either way, sign in again.
    case unauthorized
    /// A 403 `forbidden`: the plan isn't available to this account. Never retried.
    case forbidden
    case noPlan
    case usedUp
    case dailyLimit
    case wrongModel
    /// A 409 `conflict`: a checkout while a plan is active.
    case conflict(String)
    case updateRequired
    /// A 429 `rate_limited`: another call of this account, a report, is running close to the limit.
    case rateLimited
    /// A 503 `unavailable`: the account couldn't be checked just now. Temporary.
    case unavailable
    case other(status: Int, message: String)
    case offline(String)

    /// Sorts an answer by its `error.code`; the status stands in for a body that isn't the server's.
    public static func read(status: Int, code: String?, message: String?) -> PlanFailure {
        switch (code ?? "", status) {
        case ("unauthorized", _), (_, 401): .unauthorized
        case ("forbidden", _), (_, 403): .forbidden
        case ("rate_limited", _): .rateLimited
        case ("unavailable", _), (_, 503): .unavailable
        case ("used_up", _): .usedUp
        case ("no_plan", _): .noPlan
        case ("daily_limit", _): .dailyLimit
        case ("wrong_model", _): .wrongModel
        case ("conflict", _): .conflict(message ?? "That isn't possible now.")
        case ("update_required", _), (_, 426): .updateRequired
        default: .other(status: status, message: message ?? "The plan's server answered \(status).")
        }
    }

    public static func read(status: Int, body: Data) -> PlanFailure {
        let error = ((try? JSONSerialization.jsonObject(with: body)) as? [String: Any])?["error"] as? [String: Any]
        return read(status: status, code: error?["code"] as? String, message: (error?["message"] as? String).flatMap { $0.isEmpty ? nil : $0 })
    }

    /// From a model failure's detail ("HTTP 402 used_up: …", `ModelFailure.detail`).
    public static func read(detail: String) -> PlanFailure {
        // Signed out mid-session: the client had no session to send in the key's place.
        if detail == "No API key." { return .unauthorized }
        if detail.hasPrefix("Connection: ") { return .offline(String(detail.dropFirst("Connection: ".count))) }
        guard detail.hasPrefix("HTTP ") else { return .other(status: 0, message: detail) }
        let head = detail.dropFirst(5)
        let parts = head.split(separator: ":", maxSplits: 1, omittingEmptySubsequences: false)
        let words = parts[0].split(separator: " ").map(String.init)
        let message = parts.count > 1 ? parts[1].trimmingCharacters(in: .whitespaces) : nil
        return read(status: Int(words.first ?? "") ?? 0, code: words.count > 1 ? words[1] : nil, message: message)
    }

    /// The failure as a model call's own error, so a failure met while recovering reads the same in a room as one from the call.
    public var chatError: ChatModelError {
        switch self {
        case .unauthorized: .http(status: 401, type: "unauthorized", message: sentences().reason)
        case .forbidden: .http(status: 403, type: "forbidden", message: sentences().reason)
        case .rateLimited: .http(status: 429, type: "rate_limited", message: sentences().reason)
        case .unavailable: .http(status: 503, type: "unavailable", message: sentences().reason)
        case .noPlan: .http(status: 402, type: "no_plan", message: sentences().reason)
        case .usedUp: .http(status: 402, type: "used_up", message: sentences().reason)
        case .dailyLimit: .http(status: 429, type: "daily_limit", message: sentences().reason)
        case .wrongModel: .http(status: 409, type: "wrong_model", message: sentences().reason)
        case .conflict(let message): .http(status: 409, type: "conflict", message: message)
        case .updateRequired: .http(status: 426, type: "update_required", message: sentences().reason)
        case .other(let status, let message): .http(status: status, type: nil, message: message)
        case .offline(let detail): .transport(detail)
        }
    }

    public var errorDescription: String? { line }

    /// The words for a person, in the same words as the plan's sheet and card (`PlanWords`). `resets` is the plan's reset date from
    /// the last fetch, and `packOnly` says the use was a pack's, with no month; `now` and the time zone read the daily limit's hour:
    /// it is back at 00:00 UTC, said in the person's own time. Never the network's own text: that is under Details.
    public func sentences(
        resets: Date? = nil, packOnly: Bool = false, now: Date = Date(), timeZone: TimeZone = .current, locale: Locale = .current
    ) -> (reason: String, advice: String?) {
        switch self {
        case .unauthorized:
            return ("Your sign-in has expired.", "Sign in again to go on with the plan.")
        case .forbidden:
            return ("Sorry, the plan isn't available for this account.", "Your own key still works for Learn and Interview.")
        case .rateLimited:
            return ("Your report is still being written on the plan.", "Try again in a moment.")
        case .unavailable:
            return ("Couldn't check your plan just now.", "Try again shortly.")
        case .noPlan:
            return ("\(PlanWords.noPlanTitle).", "Get the monthly plan or buy a pack, or use your own key.")
        case .usedUp:
            if packOnly { return ("\(PlanWords.packsUsedUpTitle).", "You can buy another pack, or use your own key.") }
            let when = resets.map { " It resets on \(Self.dayText($0, timeZone: timeZone, locale: locale))." } ?? ""
            return ("\(PlanWords.monthUsedUpTitle).\(when)", "You can buy a pack, or use your own key.")
        case .dailyLimit:
            return ("Today's limit on the plan is reached. It's back \(Self.backText(now: now, timeZone: timeZone, locale: locale)).",
                    "You can use your own key until then.")
        case .wrongModel:
            return ("The plan changed its models during the session.", "Retry, and it goes on with the plan's new model.")
        case .conflict(let message):
            return (message, nil)
        case .updateRequired:
            return ("This version of OpenGrind is too old for the plan.", "Update the app.")
        case .other(let status, let message):
            if status == 0 { return ("The call through the plan didn't finish.", "Retry in a moment.") }
            if status >= 500 { return ("The plan's server is having trouble right now.", "Retry in a moment.") }
            return (message, nil)
        case .offline:
            return ("Couldn't reach the plan's server.", "Check the connection, then try again.")
        }
    }

    /// When the daily limit lifts, with its day: "today at 7:00 PM", "tomorrow at 5:30 AM".
    static func backText(now: Date, timeZone: TimeZone, locale: Locale) -> String {
        let back = nextMidnightUTC(after: now)
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = timeZone
        let day = calendar.isDate(back, inSameDayAs: now) ? "today" : "tomorrow"
        return "\(day) at \(timeText(back, timeZone: timeZone, locale: locale))"
    }

    /// A failed call in a room or a report, headed by its cause: the title is what happened ("This month's plan is used up"), the
    /// reason what follows from it, and the advice what to do. The same words as the sheet, Setup's row and the card.
    public func headline(
        resets: Date? = nil, packOnly: Bool = false, now: Date = Date(), timeZone: TimeZone = .current, locale: Locale = .current
    ) -> (title: String, reason: String, advice: String, symbol: String?) {
        switch self {
        case .unauthorized:
            return (PlanWords.signInAgainTitle, "Sign in again and the session carries on where it stopped.", "", "person.badge.key")
        case .forbidden:
            return (PlanWords.refusedTitle, "Sorry: this account can't use the OpenGrind plan.",
                    "Your own key still works for Learn and Interview.", "hand.raised")
        case .rateLimited:
            return ("The report is still being written", "Your plan is busy with it for a moment.", "Try again in a moment.", "hourglass")
        case .unavailable:
            return (PlanWords.couldntCheckTitle, "The plan's server couldn't check your account just now.", "Try again shortly.", nil)
        case .noPlan:
            return (PlanWords.noPlanTitle, "Learn and Interview need the monthly plan or a pack.", "Get one, or use your own key.", "sparkles")
        case .usedUp:
            if packOnly { return (PlanWords.packsUsedUpTitle, "Nothing is left on them.", "You can buy another pack, or use your own key.", "gauge.with.dots.needle.100percent") }
            let when = resets.map { "It resets on \(Self.dayText($0, timeZone: timeZone, locale: locale))." } ?? "Nothing is left of this month."
            return (PlanWords.monthUsedUpTitle, when, "You can buy a pack, or use your own key.", "gauge.with.dots.needle.100percent")
        case .dailyLimit:
            return ("Today's limit is reached", "The plan is back \(Self.backText(now: now, timeZone: timeZone, locale: locale)).",
                    "You can use your own key until then.", "clock")
        case .updateRequired:
            return ("This version is too old for the plan", "The plan needs a newer OpenGrind.", "Update the app.", "arrow.down.circle")
        case .wrongModel:
            return ("The plan changed its models", "The plan chose a new model during the session.", "Retry, and it goes on with the new one.", nil)
        case .offline:
            return ("Couldn't reach the plan's server", "The network may be down.", "Check the connection, then try again.", nil)
        case .conflict(let message):
            return ("The plan said no", message, "", nil)
        case .other:
            let words = sentences()
            return ("The call through the plan failed", words.reason, words.advice ?? "Retry in a moment.", nil)
        }
    }

    /// The reason and the advice as one line.
    public var line: String {
        let words = sentences()
        return words.reason + (words.advice.map { " \($0)" } ?? "")
    }

    public static func dayText(_ date: Date, timeZone: TimeZone = .current, locale: Locale = .current) -> String {
        let formatter = DateFormatter()
        formatter.locale = locale
        formatter.timeZone = timeZone
        formatter.dateStyle = .medium
        formatter.timeStyle = .none
        return formatter.string(from: date)
    }

    public static func timeText(_ date: Date, timeZone: TimeZone = .current, locale: Locale = .current) -> String {
        let formatter = DateFormatter()
        formatter.locale = locale
        formatter.timeZone = timeZone
        formatter.dateStyle = .none
        formatter.timeStyle = .short
        return formatter.string(from: date)
    }

    /// The next 00:00 UTC after `date`, when the daily limit lifts.
    public static func nextMidnightUTC(after date: Date) -> Date {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        return calendar.nextDate(after: date, matching: DateComponents(hour: 0, minute: 0, second: 0), matchingPolicy: .nextTime) ?? date
    }
}

/// What a checkout page sells: the monthly plan, or a pack that is used after the month runs out.
public enum PlanCheckoutKind: String, Sendable, Hashable {
    case monthly, pack
}

/// The plan server's three routes the app calls itself (`formats/plan.yaml`): its state, a checkout page, the page to manage it.
public struct PlanClient: Sendable {
    public var planBase: URL
    public var session: String
    public var clientVersion: String
    public var urlSession: URLSession

    public init(planBase: URL, session: String, clientVersion: String = CommunityClient.clientVersion, urlSession: URLSession = .shared) {
        self.planBase = planBase; self.session = session; self.clientVersion = clientVersion; self.urlSession = urlSession
    }

    public func plan() async throws -> PlanState {
        let data = try await send("GET", "v1/plan")
        guard let state = try? JSONDecoder().decode(PlanState.self, from: data) else {
            throw PlanFailure.other(status: 200, message: "The plan's server sent an answer this version can't read.")
        }
        return state
    }

    /// The checkout page for the monthly plan or a pack, to open in the browser.
    public func checkout(_ kind: PlanCheckoutKind = .monthly) async throws -> URL {
        try await page("v1/plan/checkout", body: ["kind": kind.rawValue])
    }

    /// The page for cancelling, the card and receipts, to open in the browser.
    public func manage() async throws -> URL { try await page("v1/plan/manage") }

    private func page(_ path: String, body: [String: String]? = nil) async throws -> URL {
        let data = try await send("POST", path, body: body)
        let page = ((try? JSONSerialization.jsonObject(with: data)) as? [String: Any])?["page"] as? String
        // A page opens in the browser, so only a secure address is taken.
        guard let page, page.hasPrefix("https://"), let url = URL(string: page) else {
            throw PlanFailure.other(status: 200, message: "The plan's server didn't send a page to open.")
        }
        return url
    }

    private func send(_ method: String, _ path: String, body: [String: String]? = nil) async throws -> Data {
        var request = URLRequest(url: planBase.appending(path: path), timeoutInterval: 30)
        request.httpMethod = method
        if let body {
            request.httpBody = try? JSONSerialization.data(withJSONObject: body, options: [.sortedKeys])
            request.setValue("application/json", forHTTPHeaderField: "Content-Type")
        }
        request.setValue("application/json", forHTTPHeaderField: "Accept")
        request.setValue(clientVersion, forHTTPHeaderField: "OpenGrind-Client")
        request.setValue("Bearer \(session)", forHTTPHeaderField: "Authorization")
        let data: Data
        let response: URLResponse
        do {
            (data, response) = try await urlSession.data(for: request)
        } catch {
            throw PlanFailure.offline(error.localizedDescription)
        }
        let status = (response as? HTTPURLResponse)?.statusCode ?? 0
        guard (200..<300).contains(status) else { throw PlanFailure.read(status: status, body: data) }
        return data
    }
}

// MARK: - Cache

/// The plan as last seen, kept on this Mac so the start check can answer with no network and no prompt. Nothing here
/// is a secret: a status, a percentage and a date.
public struct PlanCache: Sendable {
    public let fileURL: URL

    public init(fileURL: URL) { self.fileURL = fileURL }

    public func load() -> PlanState? {
        (try? Data(contentsOf: fileURL)).flatMap { try? JSONDecoder().decode(PlanState.self, from: $0) }
    }

    public func save(_ state: PlanState) {
        guard let data = try? JSONEncoder().encode(state) else { return }
        try? FileManager.default.createDirectory(at: fileURL.deletingLastPathComponent(), withIntermediateDirectories: true)
        try? data.write(to: fileURL, options: .atomic)
    }

    public func delete() { try? FileManager.default.removeItem(at: fileURL) }
}

// MARK: - The start check

/// What the start check says about "Use my plan", from what was last seen and nothing else: no network, no Keychain.
public enum PlanStartCheck: Equatable, Sendable {
    /// Signed in, and the month or a pack has use left.
    case ready
    /// Nobody is signed in.
    case signIn
    /// No plan or pack was seen, or it ended: buying one fixes it.
    case buy
    /// A payment failed: the manage page fixes it.
    case fixPayment
    /// There was a month or a pack and none of it has use left.
    case usedUp
    /// Nothing is known yet and a check is running. Not ready, and nothing to buy.
    case checking
    /// Nothing is known: the check failed, or hasn't run. Not ready, and nothing to buy: a subscriber mustn't be sold a pack because
    /// the check didn't answer.
    case unknown
    /// The sign-in the plan was asked with has expired, or its account is gone: sign in again.
    case signInAgain
    /// The plan isn't available to this account (403 `forbidden`).
    case refused
    /// This version can't use the plan (426, or roles it can't read): update the app, or use your own key. Nothing to buy.
    case updateRequired

    /// - Parameters:
    ///   - checking: a check of the plan is in flight.
    ///   - failure: why the last check failed; nil when it answered.
    public static func evaluate(
        signedIn: Bool, plan: PlanState?, checking: Bool = false, failure: PlanFailure? = nil, now: Date = Date()
    ) -> PlanStartCheck {
        guard signedIn else { return .signIn }
        if failure == .unauthorized { return .signInAgain }
        if failure == .forbidden { return .refused }
        // This version can't call the plan's models: not ready, and nothing to buy. The row says why and offers the person's own key.
        if failure == .updateRequired { return .updateRequired }
        // Never seen: until the server says, there is no telling whether a plan was bought.
        guard let plan else { return checking ? .checking : .unknown }
        if plan.hasUse(now: now) { return .ready }
        if plan.isUsedUp(now: now) { return .usedUp }
        return plan.status == .onHold ? .fixPayment : .buy
    }
}

// MARK: - Roles

extension ModelSettings {
    /// These settings with every role set to what the plan chose, for one session only: the person's own choices stay in their
    /// settings file. A role the plan gave no effort runs at the app's default for that role.
    public func applying(_ roles: PlanRoles) -> ModelSettings {
        var result = self
        for role in ModelRole.allCases { result[role] = roleModel(for: role, from: roles[role]) }
        return result
    }

    /// One role as the plan chose it.
    public func roleModel(for role: ModelRole, from chosen: PlanRoleModel) -> RoleModel {
        let effort = chosen.effort.flatMap(Effort.init(rawValue:)) ?? ModelSettings()[role].effort
        return RoleModel(provider: chosen.format.provider, model: chosen.model, effort: effort, plan: PlanRoute(format: chosen.format, role: role))
    }
}

extension OpenGrindSettings {
    /// These settings as one plan session runs them.
    public func applying(_ roles: PlanRoles) -> OpenGrindSettings {
        var copy = self
        copy.models = models.applying(roles)
        return copy
    }

    /// Whether any role runs through the plan.
    public var runsOnPlan: Bool { ModelRole.allCases.contains { models[$0].plan != nil } }
}

// MARK: - A role's model through the plan

/// A role's client through the plan, which asks again for the plan's models once when the server says the model isn't the role's
/// (`wrong_model`, a plan that changed its table mid-session) and repeats the call with the new one. The model sent is always the
/// plan's current choice for the role, and once the choice has changed the request's own settings follow it: its effort, and for the
/// speaking role the thinking and the token budget that a model which can't turn thinking off needs (`adjusting`).
public final class PlanRoutedModel: ChatModel {
    public typealias Build = @Sendable (PlanRoleModel) throws -> any ChatModel
    /// The plan's current choice for the role. Throws the plan's own failure (a 401, no plan) so it reaches the room as itself.
    public typealias Refetch = @Sendable () async throws -> PlanRoleModel

    public let providerName: String
    public let role: ModelRole
    private struct Current { var client: any ChatModel; var model: String; var choice: PlanRoleModel? }
    private let current: Mutex<Current>
    private let build: Build
    private let refetch: Refetch

    public init(providerName: String, role: ModelRole, client: any ChatModel, model: String, build: @escaping Build, refetch: @escaping Refetch) {
        self.providerName = providerName
        self.role = role
        current = Mutex(Current(client: client, model: model, choice: nil))
        self.build = build
        self.refetch = refetch
    }

    public func acceptsImages(model: String) -> Bool {
        let now = current.withLock { $0 }
        return now.client.acceptsImages(model: now.model)
    }

    public func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        AsyncThrowingStream { continuation in
            let task = Task {
                var retried = false
                while true {
                    let now = current.withLock { $0 }
                    var call = request
                    if let choice = now.choice { call = Self.adjusting(request, role: role, to: choice) } else { call.model = now.model }
                    var delivered = false
                    do {
                        for try await event in now.client.stream(call) {
                            delivered = true
                            continuation.yield(event)
                        }
                        continuation.finish()
                        return
                    } catch let error as ChatModelError {
                        guard !delivered, !retried, Self.isWrongModel(error), !Task.isCancelled else {
                            continuation.finish(throwing: error)
                            return
                        }
                        retried = true
                        let chosen: PlanRoleModel
                        do {
                            chosen = try await refetch()
                        } catch let failure as PlanFailure {
                            // A 401, a month used up, no plan: say that, not the wrong-model answer that led here.
                            continuation.finish(throwing: failure.chatError)
                            return
                        } catch {
                            continuation.finish(throwing: error)
                            return
                        }
                        guard let client = try? build(chosen) else {
                            continuation.finish(throwing: error)
                            return
                        }
                        current.withLock { $0 = Current(client: client, model: chosen.model, choice: chosen) }
                    } catch {
                        continuation.finish(throwing: error)
                        return
                    }
                }
            }
            continuation.onTermination = { _ in task.cancel() }
        }
    }

    static func isWrongModel(_ error: ChatModelError) -> Bool {
        if case .http(409, let type, _) = error, type == "wrong_model" { return true }
        return false
    }

    /// `request` as the plan's new choice for `role` wants it. The engine fixed the request's effort, thinking and token budget at the
    /// session's start from the model the plan gave then; a model that can't turn thinking off needs the larger budget the start would
    /// have given it, and the new effort, or its first answer could be spent thinking and come back empty.
    public static func adjusting(_ request: ChatRequest, role: ModelRole, to chosen: PlanRoleModel) -> ChatRequest {
        let choice = ModelSettings().roleModel(for: role, from: chosen)
        var call = request
        call.model = choice.model
        switch role {
        case .talker, .teacher:
            var settings = OpenGrindSettings()
            settings.models.talker = choice
            let engine = settings.engineSettings()
            call.effort = engine.talkerEffort
            call.maxTokens = max(request.maxTokens, engine.talkerMaxTokens)
            if let cap = PlanRoute.replyCap(role) { call.maxTokens = min(call.maxTokens, cap) }
        case .thinker, .report, .assistant:
            call.effort = choice.effort
        }
        return call
    }
}
