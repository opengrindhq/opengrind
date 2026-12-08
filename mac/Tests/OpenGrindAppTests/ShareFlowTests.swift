import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

@Suite("Share your interview: steps, rounds, the matcher, notices and the feed's weeks")
struct ShareFlowTests {
    private func draft(company: String = "acme", parts: [String] = []) -> ShareDraft {
        var draft = ShareDraft()
        draft.company = company
        draft.parts = parts
        return draft
    }

    // MARK: Steps

    @Test func aDraftOpensAtTheStepItWasLeftOn() {
        var draft = draft()
        #expect(ShareStep.of(draft) == .interview, "a draft from before steps opens at step 1")
        draft.step = ShareStep.review.rawValue
        #expect(ShareStep.of(draft) == .review)
        draft.step = 9
        #expect(ShareStep.of(draft) == .interview, "a step this app doesn't have is step 1")
    }

    @Test func aPostHasThreeNewQuestionsAtMost() {
        var draft = draft()
        for n in 1...3 { ShareFlow.add(.init(title: "New one \(n)", description: ""), category: "dsa", to: &draft) }
        #expect(ShareFlow.problem(at: .asked, in: draft) == nil)
        ShareFlow.add(.init(title: "New one 4", description: ""), category: "dsa", to: &draft)
        #expect(ShareFlow.problem(at: .asked, in: draft)?.hasPrefix("A post can have 3 new questions at most.") == true)
        ShareFlow.add(.init(id: "two-sum"), category: "dsa", to: &draft)
        #expect(ShareFlow.newCount(draft) == 4, "a catalog question doesn't count")
    }

    // MARK: Stages from the parts

    @Test func theStagesFollowThePartsTicked() {
        #expect(ShareFlow.stages(rounds: 3, parts: []) == nil, "no part ticked leaves the rounds as they are")
        #expect(ShareFlow.stages(rounds: 1, parts: ["loop", "phone"]) == ["phone"])
        #expect(ShareFlow.stages(rounds: 3, parts: ["loop", "phone"]) == ["phone", "loop", "loop"], "in the order an interview goes")
        #expect(ShareFlow.stages(rounds: 4, parts: ["oa", "phone", "loop"]) == ["oa", "phone", "loop", "loop"])
        #expect(ShareFlow.stages(rounds: 2, parts: ["oa", "phone", "loop"]) == ["oa", "loop"], "the last round is the latest part")
    }

    @Test func aStagePickedOnItsTagStaysWhenThePartsChange() {
        var draft = draft(parts: ["phone", "loop"])
        ShareFlow.add(.init(id: "a"), category: "dsa", to: &draft)
        ShareFlow.add(.init(id: "b"), category: "system-design", to: &draft)
        #expect(draft.rounds.map(\.roundStage) == ["phone", "loop"])
        ShareFlow.setStage("oa", round: draft.rounds[1].id, in: &draft)
        draft.parts = ["loop"]
        ShareFlow.applyStages(&draft)
        #expect(draft.rounds.map(\.roundStage) == ["loop", "oa"])
        #expect(draft.rounds.map(\.roundCategory) == ["dsa", "system-design"], "a stage never changes the category")
    }

    // MARK: The list

    @Test func questionsGoInRoundsAndMoveBetweenThem() {
        var draft = draft()
        ShareFlow.add(.init(id: "a"), category: "dsa", to: &draft)
        #expect(draft.rounds.count == 1, "the blank round takes the first question")
        ShareFlow.add(.init(id: "b"), category: "dsa", to: &draft)
        ShareFlow.add(.init(id: "a"), category: "dsa", to: &draft)
        #expect(ShareFlow.rows(draft).map(\.question.id) == ["a", "b"], "a catalog question is in a post once")
        ShareFlow.add(.init(title: "Something new", description: ""), category: nil, to: &draft)
        #expect(draft.rounds.last?.roundCategory == "dsa", "a new question takes the last round's category")
        #expect(draft.rounds.dropFirst().allSatisfy { $0.minutes == nil }, "no length is asked")

        var rows = ShareFlow.rows(draft)
        ShareFlow.move(rows[1].id, onto: rows[0].id, in: &draft)
        #expect(draft.rounds.map { $0.questions.map { $0.id ?? $0.title ?? "" } } == [["a", "b"], ["Something new"]], "dropped on a row, it joins that round")
        rows = ShareFlow.rows(draft)
        ShareFlow.move(rows[0].id, onto: nil, in: &draft)
        #expect(draft.rounds.map { $0.questions.map { $0.id ?? $0.title ?? "" } } == [["b"], ["Something new"], ["a"]], "dropped at the end, a round of its own")
        rows = ShareFlow.rows(draft)
        ShareFlow.remove(rows[0].id, from: &draft)
        #expect(draft.rounds.count == 2, "an emptied round goes")
        #expect(ShareFlow.tally(draft) == "2 questions · 2 rounds")
    }

    // MARK: What's sent

    @Test func aPostSendsNoLengthAndOnlyWhatWasGiven() {
        var draft = draft(parts: ["loop"])
        draft.outcome = "unsaid"
        ShareFlow.add(.init(id: "a"), category: "dsa", to: &draft)
        draft.rounds[0].minutes = 45
        let post = ShareFlow.experience(from: draft, id: -1)
        #expect(post.rounds.map(\.minutes) == [nil])
        #expect(post.outcome == nil, "Rather not say sends nothing")
        #expect(post.location == nil && post.precision == "month", "the fold wasn't opened")
        draft.location = "Remote"
        draft.precision = "day"
        let detailed = ShareFlow.experience(from: draft, id: -1)
        #expect(detailed.location == "Remote" && detailed.precision == "day")
        #expect(post.name == nil, "anonymous by default")
    }

    // MARK: The matcher

    private static func candidate(_ id: String, _ title: String) -> CatalogRepository.MatchCandidate {
        .init(id: id, title: title, summary: "", category: "dsa", difficulty: .medium)
    }

    private enum Refused: Error { case tooMany }

    @MainActor @Test func theMatcherIsAskedOnlyWhenItMayHelp() {
        #expect(!ShareMatcher.shouldAsk(text: "lru cache", nameIsClear: false, canAsk: true), "two words")
        #expect(ShareMatcher.shouldAsk(text: "evict the least used", nameIsClear: false, canAsk: true))
        #expect(!ShareMatcher.shouldAsk(text: "evict the least used", nameIsClear: true, canAsk: true), "the name search knows")
        #expect(!ShareMatcher.shouldAsk(text: "evict the least used", nameIsClear: false, canAsk: false), "signed out")
        let lru = Self.candidate("lru-cache", "LRU Cache")
        #expect(ShareMatcher.isClear(lru, words: ["lru", "cache"]))
        #expect(!ShareMatcher.isClear(lru, words: ["lr"]), "only the start of a word")
        #expect(ShareMatcher.nameHits([Self.candidate("x", "Design a Cache Layer"), lru], words: ["lru", "cache"]).map(\.id) == ["lru-cache"])
    }

    @MainActor @Test func aFailedMatcherLeavesTheNameSearchsAnswer() async {
        let hit = Self.candidate("cache-design", "Design a Cache Layer")
        let matcher = ShareMatcher(search: { _ in [hit] }, shortlist: { _ in [hit, Self.candidate("lru-cache", "LRU Cache")] },
                                   ask: { _ in throw Refused.tooMany }, pause: .seconds(60), backoff: .init())
        matcher.type("the cache with least recently used")
        #expect(matcher.source == .none, "no name holds every word")
        #expect(await matcher.submit())
        #expect(matcher.asks == 1 && matcher.settled && !matcher.isAsking)
        #expect(matcher.suggestions.isEmpty && matcher.source == .none, "nothing more, and Add it as a new question stays")
    }

    @MainActor @Test func theMatchersPicksComeFromTheShortlist() async {
        let list = [Self.candidate("a", "Alpha"), Self.candidate("lru-cache", "LRU Cache")]
        var sent: CommunityClient.MatchRequest?
        let matcher = ShareMatcher(search: { _ in [] }, shortlist: { _ in list }, ask: { request in
            sent = request
            return .init(picks: [.init(id: "lru-cache", confidence: "high"), .init(id: "not-on-the-list", confidence: "low")])
        }, pause: .seconds(60), backoff: .init())
        matcher.type("evict the least recently used")
        await matcher.submit()
        #expect(sent?.shortlist.map(\.id) == ["a", "lru-cache"])
        #expect(matcher.suggestions.map(\.id) == ["lru-cache"] && matcher.source == .matcher)
        #expect(await matcher.submit() == false, "the same words aren't asked twice")
        #expect(matcher.asks == 1)
    }

    @MainActor @Test func aClearNameNeverAsks() async {
        let lru = Self.candidate("lru-cache", "Design an LRU Cache")
        let matcher = ShareMatcher(search: { _ in [lru] }, shortlist: { _ in [lru] }, ask: { _ in .init(picks: []) }, pause: .seconds(60), backoff: .init())
        matcher.type("lru cache design")
        #expect(matcher.suggestions.map(\.id) == ["lru-cache"] && matcher.source == .name, "shown at once")
        #expect(await matcher.submit() == false && matcher.asks == 0)
    }

    @Test func aMatchRequestIsCutToTheAPIsLimits() {
        let long = String(repeating: "a", count: 400)
        let shortlist = (0..<40).map { CommunityClient.MatchRequest.Candidate(id: "q\($0)", title: "Q", summary: long) }
        let request = CommunityClient.MatchRequest(text: long, shortlist: shortlist)
        #expect(request.text.count == 300 && request.shortlist.count == 30)
        #expect(request.shortlist.allSatisfy { ($0.summary ?? "").count <= 200 })
    }

    @Test func theCutsCountUTF16AsTheServerDoes() {
        let faces = String(repeating: "😀", count: 200)  // two UTF-16 units each
        let request = CommunityClient.MatchRequest(text: faces, shortlist: [.init(id: "q", title: "Q", summary: faces)])
        #expect(request.text.utf16.count == 300 && request.text.count == 150)
        #expect(request.shortlist[0].summary?.utf16.count == 200)
        #expect(CommunityClient.MatchRequest.prefixUTF16("a😀", 2) == "a", "a character is never split")
    }

    @Test func retryAfterIsReadInSecondsOrAsADate() {
        let now = Date(timeIntervalSince1970: 1_800_000_000)
        #expect(CommunityClient.MatchBusy.seconds("120", now: now) == 120)
        #expect(CommunityClient.MatchBusy.seconds(nil, now: now) == nil)
        let format = DateFormatter()
        format.locale = Locale(identifier: "en_US_POSIX")
        format.timeZone = TimeZone(identifier: "GMT")
        format.dateFormat = "EEE, dd MMM yyyy HH:mm:ss zzz"
        #expect(CommunityClient.MatchBusy.seconds(format.string(from: now.addingTimeInterval(60)), now: now) == 60)
    }

    @MainActor @Test func aBusyMatcherIsNotAskedAgainUntilItSaysSo() async {
        let list = [Self.candidate("lru-cache", "LRU Cache")]
        var status = 429
        var retry: TimeInterval? = 30
        let backoff = ShareMatcher.Backoff()
        var clock = Date(timeIntervalSince1970: 1_800_000_000)
        let matcher = ShareMatcher(search: { _ in [] }, shortlist: { _ in list }, ask: { _ in
            throw CommunityClient.MatchBusy(status: status, retryAfter: retry)
        }, pause: .seconds(60), backoff: backoff)
        matcher.now = { clock }
        matcher.type("evict the least recently used")
        #expect(await matcher.submit())
        matcher.type("the cache that forgets old keys")
        #expect(await matcher.submit() == false && matcher.asks == 1, "waits out Retry-After")
        clock = clock.addingTimeInterval(31)
        status = 503
        retry = nil
        #expect(await matcher.submit() && matcher.asks == 2)
        clock = clock.addingTimeInterval(86_400)
        matcher.type("a cache with get and put")
        #expect(await matcher.submit() == false, "no Retry-After: not for the rest of the session")
    }

    @MainActor @Test func aLowPickIsNeverTheHeadline() async {
        let list = [Self.candidate("a", "Alpha"), Self.candidate("b", "Beta"), Self.candidate("c", "Gamma")]
        var picks: [CommunityClient.MatchResult.Pick] = [.init(id: "a", confidence: "medium"), .init(id: "b", confidence: "low")]
        let matcher = ShareMatcher(search: { _ in [] }, shortlist: { _ in list }, ask: { _ in .init(picks: picks) }, pause: .seconds(60), backoff: .init())
        matcher.type("evict the least recently used")
        await matcher.submit()
        #expect(matcher.suggestions.map(\.id) == ["a"] && matcher.unsure.isEmpty, "a low pick beside a sure one is dropped")
        picks = [.init(id: "c", confidence: "low")]
        matcher.type("a cache that forgets old keys")
        await matcher.submit()
        #expect(matcher.suggestions.isEmpty && matcher.unsure.map(\.id) == ["c"], "only low: a plain row, no headline")
    }

    @Test func anOlderDraftKeepsTheStagesItsFormChose() {
        var draft = ShareDraft()
        draft.company = "acme"
        var phone = ShareDraft.DraftRound()
        phone.stage = "phone"
        draft.rounds = [phone, ShareDraft.DraftRound()]
        ShareFlow.migrate(&draft)
        #expect(draft.rounds.map(\.stageChosen) == [true, false] && draft.step == ShareStep.interview.rawValue)
        draft.parts = ["oa", "loop"]
        ShareFlow.applyStages(&draft)
        #expect(draft.rounds.map(\.roundStage) == ["phone", "loop"], "ticking parts leaves the old form's choice")
    }

    // MARK: Notices

    private func mine(_ id: Int, _ status: String) -> LocalProgress.MyPost {
        .init(experience: Experience(id: id, company: "acme", date: Date(), precision: "month", postedAt: Date(), rounds: []), status: status)
    }

    private func states(_ json: String) throws -> [CommunityClient.PostState] {
        try JSONDecoder().decode([CommunityClient.PostState].self, from: Data(json.utf8))
    }

    @Test func aNoticeComesOnlyWhenAStatusChanges() throws {
        let posts = [mine(1, "held"), mine(2, "held"), mine(3, "live")]
        let changed = try states(#"[{"id":1,"status":"live"},{"id":2,"status":"hidden","reason":"It names a person."},{"id":3,"status":"live"},{"id":9,"status":"live"}]"#)
        let notices = ShareNoticeRules.fromStatusChanges(mine: posts, states: changed)
        #expect(notices.map(\.kind) == [.live, .refused(reason: "It names a person.")])
        #expect(notices.map(\.post) == [1, 2])
    }

    @Test func helpfulIsSaidOnce() {
        let posts = [mine(1, "live"), mine(2, "live"), mine(3, "held")]
        let counts = [1: 7, 2: 2, 3: 9]
        let first = ShareNoticeRules.helpful(mine: posts, count: { counts[$0] }, told: [])
        #expect(first.map(\.post) == [1], "under the threshold, or not live, says nothing")
        #expect(ShareNoticeRules.helpful(mine: posts, count: { counts[$0] }, told: [1]).isEmpty)
    }

    @Test func theGoalAsksTwoDaysAfterItsDateAndNeverAgain() throws {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        let interview = try #require(calendar.date(from: DateComponents(year: 2026, month: 12, day: 2, hour: 15)))
        let goal = LocalProgress.Goal(title: "Prep", date: interview, company: "acme")
        let day = { (n: Int) in calendar.date(byAdding: .day, value: n, to: calendar.startOfDay(for: interview))! }
        #expect(ShareNoticeRules.goalAsk(goal, now: day(1), asked: [], posts: [], calendar: calendar) == nil)
        let notice = ShareNoticeRules.goalAsk(goal, now: day(2), asked: [], posts: [], calendar: calendar)
        #expect(notice?.company == "acme")
        let key = try #require(ShareNoticeRules.goalKey(goal))
        #expect(ShareNoticeRules.goalAsk(goal, now: day(30), asked: [key], posts: [], calendar: calendar) == nil, "once for that goal")
        #expect(ShareNoticeRules.goalAsk(LocalProgress.Goal(title: "Prep", date: interview, company: nil), now: day(3), asked: [], posts: [], calendar: calendar) == nil)
        #expect(ShareNoticeRules.goalAsk(goal, now: day(31), asked: [], posts: [], calendar: calendar) == nil, "a stale goal never asks")
    }

    @Test func theGoalDoesNotAskWhenThatInterviewIsShared() throws {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        let interview = try #require(calendar.date(from: DateComponents(year: 2026, month: 12, day: 2, hour: 15)))
        let goal = LocalProgress.Goal(title: "Prep", date: interview, company: "acme")
        let now = try #require(calendar.date(from: DateComponents(year: 2026, month: 12, day: 6)))
        func post(_ company: String, _ y: Int, _ m: Int, _ d: Int, _ precision: String) -> LocalProgress.MyPost {
            let date = calendar.date(from: DateComponents(year: y, month: m, day: d))!
            return .init(experience: Experience(id: 1, company: company, date: date, precision: precision, postedAt: now, rounds: []), status: "held")
        }
        func asks(_ posts: [LocalProgress.MyPost]) -> Bool { ShareNoticeRules.goalAsk(goal, now: now, asked: [], posts: posts, calendar: calendar) != nil }
        #expect(!asks([post("acme", 2026, 12, 2, "day")]), "shared on the day")
        #expect(!asks([post("acme", 2026, 12, 1, "month")]), "shared as December")
        #expect(asks([post("acme", 2026, 11, 20, "day")]), "an earlier interview there")
        #expect(asks([post("other", 2026, 12, 3, "day")]), "another company")
    }

    @Test func aLivePostHiddenLaterSaysNothing() throws {
        let posts = [mine(1, "live"), mine(2, "unsent")]
        let changed = try states(#"[{"id":1,"status":"hidden","reason":"Flagged"},{"id":2,"status":"hidden","reason":"Fix it"}]"#)
        #expect(ShareNoticeRules.fromStatusChanges(mine: posts, states: changed).map(\.post) == [2])
    }

    @Test func theGoalsNoticeStandsInForTheCompanysCard() {
        #expect(ShareNotice(kind: .goal(date: Date()), company: "acme", post: nil).isGoalAsk(for: "acme"))
        #expect(!ShareNotice(kind: .goal(date: Date()), company: "acme", post: nil).isGoalAsk(for: "other"))
        #expect(!ShareNotice(kind: .live, company: "acme", post: 1).isGoalAsk(for: "acme"))
    }

    @Test func aCardSaysTheRoleOnce() {
        var post = Experience(id: 1, company: "acme", role: "Software engineer", level: "Software Engineer III", date: Date(), precision: "month",
                              postedAt: Date(), rounds: [])
        #expect(FeedCard.headline(post, company: "Acme") == "Acme · Software Engineer III")
        post.level = "L4"
        #expect(FeedCard.headline(post, company: "Acme") == "Acme · Software engineer L4")
    }

    // MARK: The feed's weeks

    @Test func theFeedIsGroupedByWeekThenMonth() throws {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        calendar.firstWeekday = 2
        calendar.locale = Locale(identifier: "en_US")
        let now = try #require(calendar.date(from: DateComponents(year: 2026, month: 12, day: 10)))  // a Thursday
        func post(_ id: Int, _ y: Int, _ m: Int, _ d: Int) -> Experience {
            let at = calendar.date(from: DateComponents(year: y, month: m, day: d))!
            return Experience(id: id, company: "acme", date: at, precision: "month", postedAt: at, rounds: [])
        }
        let posts = [post(1, 2026, 12, 3), post(2, 2026, 12, 9), post(3, 2026, 11, 2), post(4, 2025, 12, 20), post(5, 2026, 12, 7), post(6, 2026, 11, 30)]
        let groups = FeedFilter.groups(posts, now: now, calendar: calendar)
        #expect(groups.map(\.title) == ["This week", "Last week", "November", "December 2025"])
        #expect(groups.map { $0.posts.map(\.id) } == [[2, 5], [1, 6], [3], [4]])
    }
}
