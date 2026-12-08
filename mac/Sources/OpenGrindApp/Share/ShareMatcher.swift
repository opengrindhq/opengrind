import Foundation
import OpenGrindCore
import OpenGrindSession

/// Step 2's one box: what was typed, and which catalog questions it may mean. The name comes first, from the catalog on this Mac,
/// on every keystroke. The API's matcher is asked only on ⏎ or a pause in typing, for three words or more, when the name search
/// has no clear answer. Any failure, a 429 included, leaves the name search's results and "Add it as a new question": sharing never
/// waits on the matcher. After a 429 or 503 it isn't asked again until Retry-After, or with none for the rest of the session.
@MainActor @Observable
final class ShareMatcher {
    /// When the matcher may be asked again, shared by every Share page of this session.
    @MainActor final class Backoff {
        static let shared = Backoff()
        var until: Date?
        func isWaiting(_ now: Date) -> Bool { until.map { now < $0 } ?? false }
        func note(_ busy: CommunityClient.MatchBusy, now: Date) {
            until = busy.retryAfter.map { now.addingTimeInterval($0) } ?? .distantFuture
        }
    }

    typealias Candidate = CatalogRepository.MatchCandidate

    /// Where the suggestions came from.
    enum Source: Equatable { case none, name, matcher }

    /// The catalog's best questions for the words, every word needed (the name search).
    @ObservationIgnored var search: (String) -> [Candidate]
    /// The matcher's shortlist: the best 30, any one word enough.
    @ObservationIgnored var shortlist: (String) -> [Candidate]
    /// The API's matcher; nil while it can't be asked (signed out).
    @ObservationIgnored var ask: ((CommunityClient.MatchRequest) async throws -> CommunityClient.MatchResult)?
    /// How long typing must stop before the matcher is asked.
    @ObservationIgnored var pause: Duration

    private(set) var text = ""
    /// The best first, then up to two others.
    private(set) var suggestions: [Candidate] = []
    private(set) var source: Source = .none
    /// The matcher's low-confidence picks when it had no other: plain rows under "None of these?", never the headline.
    private(set) var unsure: [Candidate] = []
    /// The matcher is being asked about the text on screen.
    private(set) var isAsking = false
    /// The matcher answered, or failed, for the text on screen: what's shown is all there is.
    private(set) var settled = false
    /// How many times the matcher was asked: for the tests.
    @ObservationIgnored private(set) var asks = 0

    @ObservationIgnored private var waiting: Task<Void, Never>?
    /// What the matcher said for a text already, so the same words don't ask twice.
    @ObservationIgnored private var answered: [String: Answer] = [:]
    @ObservationIgnored var backoff: Backoff
    @ObservationIgnored var now: () -> Date = Date.init

    private struct Answer { var sure: [Candidate]; var unsure: [Candidate] }

    static let minimumWords = 3
    static let shown = 3

    init(search: @escaping (String) -> [Candidate], shortlist: @escaping (String) -> [Candidate],
         ask: ((CommunityClient.MatchRequest) async throws -> CommunityClient.MatchResult)?, pause: Duration = .milliseconds(900),
         backoff: Backoff = .shared) {
        self.backoff = backoff
        self.search = search
        self.shortlist = shortlist
        self.ask = ask
        self.pause = pause
    }

    /// A key typed: the name search's answer at once, and the matcher after a pause if it may be needed.
    func type(_ new: String) {
        guard new != text else { return }
        text = new
        waiting?.cancel()
        isAsking = false
        settled = false
        unsure = []
        let words = Self.words(new)
        guard !words.isEmpty else {
            suggestions = []
            source = .none
            return
        }
        let hits = Self.nameHits(search(new), words: words)
        suggestions = Array(hits.prefix(Self.shown))
        source = hits.isEmpty ? .none : .name
        if let known = answered[Self.key(new)] {
            show(known)
            return
        }
        guard Self.shouldAsk(text: new, nameIsClear: Self.isClear(hits.first, words: words), canAsk: canAsk) else { return }
        let pause = pause
        waiting = Task { [weak self] in
            try? await Task.sleep(for: pause)
            guard !Task.isCancelled else { return }
            await self?.askNow()
        }
    }

    /// ⏎: ask now rather than after the pause. Returns false when there was nothing to ask, so ⏎ can do its other work.
    @discardableResult
    func submit() async -> Bool {
        waiting?.cancel()
        let words = Self.words(text)
        guard !settled, answered[Self.key(text)] == nil,
              Self.shouldAsk(text: text, nameIsClear: Self.isClear(Self.nameHits(search(text), words: words).first, words: words), canAsk: canAsk)
        else { return false }
        await askNow()
        return true
    }

    func clear() { type("") }

    /// Signed in, and not told to wait.
    private var canAsk: Bool { ask != nil && !backoff.isWaiting(now()) }

    private func askNow() async {
        guard let ask, !isAsking else { return }
        let asked = text
        let list = shortlist(asked)
        guard !list.isEmpty else {
            settled = true
            return
        }
        isAsking = true
        asks += 1
        let request = CommunityClient.MatchRequest(text: asked, shortlist: list.map { .init(id: $0.id, title: $0.title, summary: $0.summary) })
        var result: CommunityClient.MatchResult?
        do { result = try await ask(request) } catch let busy as CommunityClient.MatchBusy { backoff.note(busy, now: now()) } catch {}
        // Typing went on meanwhile: that answer is about other words.
        guard asked == text else { return }
        isAsking = false
        settled = true
        guard let result else { return }
        let answer = Self.sort(result.picks, shortlist: list)
        answered[Self.key(asked)] = answer
        show(answer)
    }

    /// High and medium picks are shown; low ones only when there are no others, and then never as the headline.
    private static func sort(_ picks: [CommunityClient.MatchResult.Pick], shortlist: [Candidate]) -> Answer {
        let byID = Dictionary(shortlist.map { ($0.id, $0) }, uniquingKeysWith: { first, _ in first })
        let sure = picks.filter { $0.confidence != "low" }.compactMap { byID[$0.id] }
        let low = picks.filter { $0.confidence == "low" }.compactMap { byID[$0.id] }
        return Answer(sure: sure, unsure: sure.isEmpty ? low : [])
    }

    /// The matcher's sure picks take the place of the name search's, which stay when it picked none.
    private func show(_ answer: Answer) {
        settled = true
        if answer.sure.isEmpty {
            unsure = Array(answer.unsure.filter { pick in !suggestions.contains { $0.id == pick.id } }.prefix(Self.shown))
            return
        }
        suggestions = Array(answer.sure.prefix(Self.shown))
        source = .matcher
    }

    // MARK: The rules

    static func words(_ text: String) -> [String] { CatalogRepository.searchWords(text) }

    private static func key(_ text: String) -> String { words(text).map { $0.lowercased() }.joined(separator: " ") }

    /// The matcher is asked only for three words or more, when the name search has no clear answer and there's an account to ask with.
    static func shouldAsk(text: String, nameIsClear: Bool, canAsk: Bool) -> Bool {
        canAsk && !nameIsClear && words(text).count >= minimumWords
    }

    /// How closely a question's names hold the words: its title, or the best of the names people know it by. Nil when none does.
    static func nameMatch(_ candidate: Candidate, words: [String]) -> CatalogRepository.NameMatch? {
        ([candidate.title] + candidate.knownAs).compactMap { CatalogRepository.nameMatch($0, words: words) }.min()
    }

    /// The questions whose name holds the words: shown at once as "Is it this one?", the closest first.
    static func nameHits(_ candidates: [Candidate], words: [String]) -> [Candidate] {
        candidates.enumerated()
            .compactMap { item in nameMatch(item.element, words: words).map { (item.element, $0, item.offset) } }
            .sorted { ($0.1, $0.2) < ($1.1, $1.2) }
            .map(\.0)
    }

    /// A name that is the words, or holds every one of them whole: no need to ask the matcher.
    static func isClear(_ best: Candidate?, words: [String]) -> Bool {
        guard let best, let match = nameMatch(best, words: words) else { return false }
        return match == .exact || match == .wholeWords
    }
}
