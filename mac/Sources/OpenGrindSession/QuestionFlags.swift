import Foundation
import OpenGrindCore
import OpenGrindDossier

// Saying a question is wrong: what a flag is, where it waits, how a reply is read,
// and what a page should show. Everything here is plain data and sentences, so screens hold almost
// no logic and another client has one thing to copy.
//
// A flag is always stored first and sent after: nothing typed is lost to an error.

// MARK: - What a flag says

/// The reasons the sheet offers. The raw values are the API's `kind`.
public enum QuestionFlagKind: String, CaseIterable, Sendable, Hashable, Identifiable {
    case statement, test, solution, other

    public var id: String { rawValue }

    public var title: String {
        switch self {
        case .statement: "The statement is wrong or unclear"
        case .test: "A test looks wrong"
        case .solution: "The solution is wrong"
        case .other: "Something else"
        }
    }

    /// The statement and "something else" fit every question; the others need something to be wrong.
    public static func offered(hasTests: Bool, hasSolution: Bool) -> [QuestionFlagKind] {
        allCases.filter { kind in
            switch kind {
            case .statement, .other: true
            case .test: hasTests
            case .solution: hasSolution
            }
        }
    }
}

/// A question that can be flagged, as the sheet and the screens need it.
public struct QuestionFlagSubject: Sendable, Hashable, Identifiable {
    /// What the sheet calls a question whose identity is hidden.
    public static let hiddenTitle = "Today's problem"

    public var id: String
    public var title: String
    public var reasons: [QuestionFlagKind]
    public var isIdentityHidden = false
    /// The first test the last run failed, in a room.
    public var lastFailedTest: String?
    /// In a hidden room, only flags made since it opened count: an earlier one on the same
    /// question would hint which question this is.
    public var flagsSince: Date?

    public init(id: String, title: String, reasons: [QuestionFlagKind]) {
        self.id = id
        self.title = title
        self.reasons = reasons
    }

    /// Nil for a Reported question: it has nothing to correct.
    public init?(entry: CatalogEntry) {
        guard entry.isPlayable else { return nil }
        // DSA and SQL are the categories with tests, and each published one has a solution.
        let coded = entry.domain == "dsa" || entry.domain == "build" || entry.isSQL
        self.init(id: entry.id, title: entry.title, reasons: QuestionFlagKind.offered(hasTests: coded, hasSolution: coded))
    }

    /// A system design question isn't a catalog entry: its listing says what it has.
    public init(listing: SystemDesignListing) {
        self.init(id: listing.id, title: listing.title, reasons: QuestionFlagKind.offered(hasTests: false, hasSolution: listing.hasSolution))
    }

    /// The same question as a room sees it right now.
    public func inRoom(isIdentityHidden: Bool, lastFailedTest: String?, openedAt: Date) -> QuestionFlagSubject {
        var subject = self
        subject.isIdentityHidden = isIdentityHidden
        subject.lastFailedTest = lastFailedTest
        if isIdentityHidden {
            subject.title = Self.hiddenTitle
            subject.flagsSince = openedAt
        }
        return subject
    }
}

extension RunResult {
    /// The test a flag names when someone says a test looks wrong.
    public var firstFailedTest: String? { cases.first(where: \.ranAndFailed)?.testID }
}

/// One flag on this Mac. `kind` and `status` are plain strings, so a value this version doesn't
/// know reads as itself rather than failing the file.
public struct LocalQuestionFlag: Codable, Sendable, Hashable, Identifiable {
    public static let unsent = "unsent"
    public static let refused = "refused"
    public static let open = "open"
    public static let fixed = "fixed"
    public static let declined = "declined"

    /// A lower-case UUID, the same for every attempt, so a lost reply duplicates nothing.
    public var clientID: String
    public var questionID: String
    public var kind: String
    public var testID: String?
    /// Kept until the server has it, then deleted from this Mac.
    public var note: String?
    /// `unsent`, `refused`, or what the server last said. A status not known here counts as open.
    public var status: String
    /// The server's sentence, when it refused the flag.
    public var reason: String?
    public var at: Date
    /// When this Mac last learned something about it.
    public var updatedAt: Date

    public var id: String { clientID }

    public init(
        clientID: String = UUID().uuidString.lowercased(), questionID: String, kind: String, testID: String? = nil, note: String? = nil,
        status: String = LocalQuestionFlag.unsent, reason: String? = nil, at: Date = Date(), updatedAt: Date? = nil
    ) {
        self.clientID = clientID
        self.questionID = questionID
        self.kind = kind
        self.testID = testID
        self.note = note
        self.status = status
        self.reason = reason
        self.at = at
        self.updatedAt = updatedAt ?? at
    }

    public var isUnsent: Bool { status == Self.unsent }
    public var isRefused: Bool { status == Self.refused }
    /// The server has it. Any status but these two came from the server.
    public var isSent: Bool { !isUnsent && !isRefused }
    /// The server took this flag with its first words, and these came after. Nothing can carry
    /// them: its id or a new one would answer 200 and store nothing, and a 200 deletes the note.
    public var changedAfterItWent: Bool { isRefused && reason == QuestionFlagWords.changedTooLate }
    /// Fixed or declined: the flag is over, and the person can flag the question again.
    public var isClosed: Bool { status == Self.fixed || status == Self.declined }

    func saysTheSame(as other: LocalQuestionFlag) -> Bool {
        kind == other.kind && testID == other.testID && note == other.note
    }
}

// MARK: - flags.json

/// Reads and writes `flags.json`, one record at a time: a record that can't be read is skipped,
/// and a problem here can never reach `progress.json`.
public struct QuestionFlagStore: Sendable {
    public let file: URL

    public init(file: URL) { self.file = file }

    public func load() -> [LocalQuestionFlag] {
        guard let data = try? Data(contentsOf: file) else { return [] }
        let decoder = JSONDecoder()
        decoder.dateDecodingStrategy = .iso8601
        let records = (try? decoder.decode([OneRecord].self, from: data)) ?? []
        return records.compactMap(\.flag)
    }

    public func save(_ flags: [LocalQuestionFlag]) throws {
        let encoder = JSONEncoder()
        encoder.dateEncodingStrategy = .iso8601
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys]
        try FileManager.default.createDirectory(at: file.deletingLastPathComponent(), withIntermediateDirectories: true)
        try encoder.encode(flags).write(to: file, options: .atomic)
    }

    private struct OneRecord: Decodable {
        var flag: LocalQuestionFlag?
        init(from decoder: Decoder) { flag = try? LocalQuestionFlag(from: decoder) }
    }
}

// MARK: - Reading a reply

/// What a reply to a flag means for the record that was sent.
public enum FlagOutcome: Sendable, Equatable {
    /// The server has it: mark it open and delete the note.
    case sent
    /// Keep it and move on to the next record.
    case tryLater
    /// Keep it and stop for now, for this many seconds when the server said.
    case wait(Int?)
    /// Keep it, stop, sign out, and send it after sign-in.
    case signIn
    /// Keep it and stop: this version of the app has to be updated first.
    case updateRequired
    /// Keep it with the server's sentence until the person discards or changes it.
    case refused(String)

    /// A reply that says nothing about this flag in particular ends the whole flush.
    public var stopsFlush: Bool {
        switch self {
        case .wait, .signIn, .updateRequired: true
        case .sent, .tryLater, .refused: false
        }
    }

    /// The longest wait any answer can ask for. The Worker's own longest is about a day.
    public static let longestWait = 2 * 86_400

    /// Whole seconds, which is all the Worker sends, up to `longestWait`. Anything else (a date, a
    /// fraction, a negative, `inf`, `1e30`) says nothing, wherever it came from.
    static func waitSeconds(_ retryAfter: String?) -> Int? {
        guard let retryAfter, let seconds = Int(retryAfter.trimmingCharacters(in: .whitespaces)), seconds >= 0 else { return nil }
        return min(seconds, longestWait)
    }

    /// Only the Worker's own JSON is believed: a captive portal's page, a rollback's 404 and a
    /// proxy's 401 all leave the flag as it was. This route never answers 404 itself.
    public static func classify(status: Int, body: Data, retryAfter: String?) -> FlagOutcome {
        let sentence = CommunityClient.errorMessage(in: body)
        switch status {
        case 200:
            let reply = (try? JSONSerialization.jsonObject(with: body)) as? [String: Any]
            return reply?["ok"] as? Bool == true ? .sent : .tryLater
        case 429:
            return .wait(waitSeconds(retryAfter))
        case 426:
            return .updateRequired
        case 401:
            return sentence == nil ? .tryLater : .signIn
        case 404:
            return .tryLater
        case 400..<500:
            return sentence.map(FlagOutcome.refused) ?? .tryLater
        default:
            return .tryLater
        }
    }
}

// MARK: - The outbox

public enum QuestionFlagOutbox {
    /// Sends one flag and reads the reply. A network error or a timeout is just `tryLater`.
    public static func send(_ flag: LocalQuestionFlag, with client: CommunityClient, session: String) async -> FlagOutcome {
        do {
            let reply = try await client.sendFlag(CommunityClient.NewQuestionFlag(flag), session: session)
            return FlagOutcome.classify(status: reply.status, body: reply.body, retryAfter: reply.retryAfter)
        } catch {
            return .tryLater
        }
    }

    /// Tries each unsent flag once, oldest first, and returns the outcome that stopped it, if one
    /// did. `pending` is read before each send, so a flag discarded or changed during a flush is
    /// not sent as it was. While `canPost` is false nothing is sent, so a new account's flag waits
    /// instead of being refused.
    ///
    /// It runs on the caller's actor, so `pending` and `record` can touch the caller's state.
    /// `record` gets the flag as it went out, which isn't always the flag as it is now.
    @discardableResult
    public static func flush(
        canPost: Bool, isolation: isolated (any Actor)? = #isolation, pending: () -> [LocalQuestionFlag],
        send: (LocalQuestionFlag) async -> FlagOutcome, record: (LocalQuestionFlag, FlagOutcome) -> Void
    ) async -> FlagOutcome? {
        guard canPost else { return nil }
        var tried: Set<String> = []
        while let flag = pending().unsentOldestFirst.first(where: { !tried.contains($0.clientID) }) {
            tried.insert(flag.clientID)
            let outcome = await send(flag)
            record(flag, outcome)
            if outcome.stopsFlush { return outcome }
        }
        return nil
    }
}

// MARK: - The records

extension Array where Element == LocalQuestionFlag {
    /// A flag still unsent after this long is dropped quietly.
    public static var unsentLimit: TimeInterval { 90 * 86_400 }
    /// A sent flag the server no longer lists stays this long: the reply may predate the insert.
    public static var unlistedGrace: TimeInterval { 86_400 }
    /// How long a page says what came of a closed flag.
    public static var outcomeShownFor: TimeInterval { 14 * 86_400 }

    public var hasUnsent: Bool { contains(where: \.isUnsent) }

    public var unsentOldestFirst: [LocalQuestionFlag] {
        filter(\.isUnsent).sorted { $0.at < $1.at }
    }

    /// Stores what the sheet's Send has, as a new flag or over the one being changed. Returns its id.
    /// A flag the server has can't change: its id would add nothing there, so this is a new one.
    @discardableResult
    public mutating func save(
        question: String, kind: QuestionFlagKind, note: String, failedTest: String?, replacing: String? = nil, now: Date = Date()
    ) -> String {
        let text = QuestionFlagWords.trimmed(note)
        let note = text.isEmpty ? nil : text
        let test = kind == .test ? failedTest : nil
        if let replacing, let index = firstIndex(where: { $0.clientID == replacing && !$0.isSent }) {
            if self[index].changedAfterItWent { return replacing }
            self[index].kind = kind.rawValue
            self[index].testID = test
            self[index].note = note
            self[index].status = LocalQuestionFlag.unsent
            self[index].reason = nil
            self[index].updatedAt = now
            return replacing
        }
        let flag = LocalQuestionFlag(questionID: question, kind: kind.rawValue, testID: test, note: note, at: now)
        append(flag)
        return flag.clientID
    }

    /// What a reply to `sent`, the flag as it went out, changes. Every answer but a 200 leaves the
    /// note where it is, and so does a 200 for words that have changed since: the server keeps
    /// the first it was sent, so the newer ones never went. They stay until the person discards
    /// them, and the line says why.
    public mutating func apply(_ outcome: FlagOutcome, to sent: LocalQuestionFlag, now: Date = Date()) {
        guard let index = firstIndex(where: { $0.clientID == sent.clientID }) else { return }
        switch outcome {
        case .sent where !self[index].saysTheSame(as: sent):
            self[index].status = LocalQuestionFlag.refused
            self[index].reason = QuestionFlagWords.changedTooLate
            self[index].updatedAt = now
        case .sent:
            self[index].status = LocalQuestionFlag.open
            self[index].note = nil
            self[index].reason = nil
            self[index].updatedAt = now
        case .refused(let sentence):
            self[index].status = LocalQuestionFlag.refused
            self[index].reason = sentence
            self[index].updatedAt = now
        case .tryLater, .wait, .signIn, .updateRequired:
            break
        }
    }

    public mutating func dropExpired(now: Date = Date()) {
        removeAll { $0.isUnsent && now.timeIntervalSince($0.at) > Self.unsentLimit }
    }

    /// Takes in what `/me` lists. Nil means the server didn't say, which isn't the same as none.
    /// Unsent and refused records are never touched: a lost reply's flag sends again and the
    /// server answers 200 without adding a row.
    public mutating func merge(_ server: [CommunityClient.FlagState]?, now: Date = Date()) {
        guard let server else { return }
        let listed = Dictionary(server.map { ($0.clientID, $0) }, uniquingKeysWith: { first, _ in first })
        var known: Set<String> = []
        self = compactMap { flag in
            known.insert(flag.clientID)
            guard flag.isSent else { return flag }
            guard let state = listed[flag.clientID] else {
                return now.timeIntervalSince(flag.updatedAt) > Self.unlistedGrace ? nil : flag
            }
            var flag = flag
            flag.status = state.status
            if let changed = state.changedAt { flag.updatedAt = changed }
            return flag
        }
        for state in server where !known.contains(state.clientID) {
            // Sent from another Mac. `/me` doesn't say which reason it gave, and nothing shows it.
            append(LocalQuestionFlag(
                clientID: state.clientID, questionID: state.questionID, kind: QuestionFlagKind.other.rawValue, status: state.status,
                at: state.changedAt ?? now))
            known.insert(state.clientID)
        }
    }

    /// The flag on a question that still waits for the person: the sheet reopens with it.
    public func waiting(on question: String, since: Date? = nil) -> LocalQuestionFlag? {
        records(on: question, since: since).filter { !$0.isSent }.max { $0.at < $1.at }
    }

    /// What a page or a room should show for a question.
    public func state(of question: String, account: CommunityClient.Account?, now: Date = Date(), since: Date? = nil) -> QuestionFlagState {
        if let waiting = waiting(on: question, since: since) {
            return waiting.isRefused
                ? .refused(waiting.reason ?? QuestionFlagWords.refusedFallback, clientID: waiting.clientID)
                : .unsent(QuestionFlagState.Waiting(account: account, now: now))
        }
        let records = records(on: question, since: since)
        if records.contains(where: { !$0.isClosed }) { return .open }
        guard let last = records.max(by: { $0.updatedAt < $1.updatedAt }),
              now.timeIntervalSince(last.updatedAt) <= Self.outcomeShownFor else { return .none }
        return last.status == LocalQuestionFlag.fixed ? .fixed : .declined
    }

    private func records(on question: String, since: Date?) -> [LocalQuestionFlag] {
        filter { $0.questionID == question && $0.at >= (since ?? .distantPast) }
    }
}

// MARK: - What a page shows

/// The state a page shows for a question. The difference never depends on hovering.
public enum QuestionFlagState: Sendable, Hashable {
    case none
    case unsent(Waiting)
    case refused(String, clientID: String)
    case open
    case fixed
    case declined

    /// Why a flag hasn't gone yet.
    public enum Waiting: Sendable, Hashable {
        case signedOut
        case unreachable
        case accountTooNew(until: Date)
        /// The server said this account can't post, with no date to wait for.
        case cantPost(String?)

        public init(account: CommunityClient.Account?, now: Date = Date()) {
            guard let account else { self = .signedOut; return }
            guard !account.canPost else { self = .unreachable; return }
            if let until = account.flagsCanSendFrom, until > now {
                self = .accountTooNew(until: until)
            } else {
                self = .cantPost(account.waitReason)
            }
        }
    }

    public var buttonTitle: String {
        switch self {
        case .none, .fixed, .declined: "Flag"
        case .unsent, .refused: "Not sent"
        case .open: "Flagged"
        }
    }

    /// Saved here, not on the server yet: pressing it reopens the sheet.
    public var isNotSent: Bool {
        switch self {
        case .unsent, .refused: true
        default: false
        }
    }

    /// The line under a page's summary.
    public var line: String? {
        switch self {
        case .none, .open: nil
        case .unsent(.signedOut): "Saved on this Mac. Sign in to send it."
        case .unsent(.unreachable): "Saved on this Mac. It sends when OpenGrind can be reached."
        case .unsent(.accountTooNew(let until)): "Saved on this Mac. It can send from \(QuestionFlagWords.day(until))."
        case .unsent(.cantPost(let reason)): "Saved on this Mac. \(reason ?? "It sends when this account can post.")"
        case .refused(let sentence, _): sentence
        case .fixed: "This question was corrected after you flagged it. If what you saw is still there, flag it again."
        case .declined: "You flagged this. Nothing was changed."
        }
    }

    public static let openHelp = "Thanks, we got it. What comes of it shows here."
}

/// What the sheet can do with a flag right now. The server keeps the first it is sent and answers
/// 200 to anything more, so words changed once a flag has gone would be deleted here and never
/// reach it. So a flag is left out of the outbox while its sheet is open, and can't change while
/// a request carries it.
public enum QuestionFlagSheetStage: Sendable, Hashable {
    /// It can be changed and sent.
    case editing
    /// A request carries it now, so the reply decides what happens next.
    case sending
    /// The server has a flag from this person on this question, so Send would add nothing.
    case alreadyThere
    /// The server has this flag with its first words, and newer ones stay here until discarded.
    /// The flag's own line says so.
    case keptHere

    public var line: String? {
        switch self {
        case .editing, .keptHere: nil
        case .sending: "This is on its way, so it can't change for now."
        case .alreadyThere:
            "OpenGrind already has your flag on this question, as first sent, and it keeps one at a time. "
                + "What's in this box won't go, so copy it if you want to keep it."
        }
    }
}

/// The sheet's words and its one rule.
public enum QuestionFlagWords {
    /// In UTF-16 units, as the server counts.
    public static let noteLimit = 1000
    public static let counterFrom = 800
    static let refusedFallback = "OpenGrind didn't accept this flag."
    static let changedTooLate = "OpenGrind has this flag as first sent, and it keeps one at a time. What you changed stayed on this Mac."

    static func trimmed(_ note: String) -> String { note.trimmingCharacters(in: .whitespacesAndNewlines) }

    /// A flag with nothing to read can't be acted on, so a note is required unless the app knows
    /// which test failed.
    public static func canSend(kind: QuestionFlagKind, note: String, failedTest: String?) -> Bool {
        let text = trimmed(note)
        guard text.utf16.count <= noteLimit else { return false }
        return !text.isEmpty || (kind == .test && failedTest != nil)
    }

    public static func noteLabel(kind: QuestionFlagKind, failedTest: String?) -> String {
        kind == .test && failedTest != nil ? "Optional. We know which test failed." : "What's wrong? One line is enough."
    }

    /// "812 / 1,000", once the note is long enough to need it.
    public static func counter(note: String) -> String? {
        let count = trimmed(note).utf16.count
        guard count >= counterFrom else { return nil }
        return "\(count.formatted()) / \(noteLimit.formatted())"
    }

    public static func isOverLimit(note: String) -> Bool { trimmed(note).utf16.count > noteLimit }

    public static func smallPrint(kind: QuestionFlagKind, failedTest: String?, account: CommunityClient.Account?, now: Date = Date()) -> String {
        let sends = kind == .test && failedTest != nil
            ? "This sends the question, your choice, what you write and the test that failed."
            : "This sends the question, your choice and what you write."
        var parts = [sends, "An AI model reads your note first. Your code isn't sent. Please leave out personal details."]
        if account == nil {
            parts.append("Sending needs a sign-in with Google or GitHub. Reading and practicing never do.")
        } else if case .accountTooNew(let until) = QuestionFlagState.Waiting(account: account, now: now) {
            parts.append("Your account is new, so this waits until \(day(until)).")
        }
        return parts.joined(separator: " ")
    }

    /// A date the server works in: its rule counts from midnight UTC.
    static func day(_ date: Date) -> String {
        var style = Date.FormatStyle.dateTime.day().month(.wide).year()
        style.timeZone = TimeZone(identifier: "UTC") ?? .gmt
        return date.formatted(style)
    }
}

extension CommunityClient.Account {
    /// `since`, a date or a full time, plus the 30 days a new account waits.
    public var flagsCanSendFrom: Date? {
        let formatter = ISO8601DateFormatter()
        formatter.formatOptions = since.contains("T") ? [.withInternetDateTime] : [.withFullDate]
        return formatter.date(from: since)?.addingTimeInterval(30 * 86_400)
    }
}

extension CommunityClient.NewQuestionFlag {
    /// A note or a test is left out when there isn't one, and a test goes only with kind `test`.
    public init(_ flag: LocalQuestionFlag) {
        self.init(
            clientID: flag.clientID, questionID: flag.questionID, kind: flag.kind,
            testID: flag.kind == QuestionFlagKind.test.rawValue ? flag.testID : nil, note: flag.note)
    }
}

extension CommunityClient.FlagState {
    /// `updated_at`, UTC, as `YYYY-MM-DD HH:MM:SS`.
    public var changedAt: Date? {
        let formatter = DateFormatter()
        formatter.locale = Locale(identifier: "en_US_POSIX")
        formatter.timeZone = TimeZone(identifier: "UTC")
        formatter.dateFormat = "yyyy-MM-dd HH:mm:ss"
        return formatter.date(from: updatedAt)
    }
}
