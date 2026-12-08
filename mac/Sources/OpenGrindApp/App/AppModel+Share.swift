import Foundation
import OpenGrindCore
import OpenGrindSession

/// Share your interview from outside its page: the ways in that fill in what's known, the matcher behind step 2's box, the notices
/// after a post, and practising what a post asked.
extension AppModel {
    /// The sign-in sheet's reason when Share asks for it: the sheet then says why in the share's own words.
    static let shareSignInReason = "to share your interview"

    /// Share, with the company and, when known, the role, level and date filled in: from the goal company's page or the goal's notice.
    /// A draft already started for another company stays as it is.
    func shareInterview(company: String, family: String? = nil, band: String? = nil, date: Date? = nil) {
        shareDone = nil
        var draft = progress.draft ?? ShareDraft()
        if draft.isEmpty {
            draft = ShareDraft()
            draft.shownName = account?.githubName ?? ""
        }
        if draft.company.isEmpty || draft.company == company {
            draft.company = company
            let ladder = repo?.ladder(company: company) ?? []
            if draft.family == nil, draft.band == nil, let family, let entry = ladder.first(where: { $0.family.id == family }) {
                draft.family = family
                draft.role = entry.family.name
                if let band, let rung = entry.rungs.first(where: { $0.band == band }) {
                    draft.band = band
                    draft.level = rung.label
                }
            }
            if let date, date <= Date() { draft.date = date }
        }
        progress.draft = draft
        show(.share)
    }

    /// The matcher for step 2's box: the fake a test or tour put in, else the API, asked with this account's session. Nil signed out.
    var matcherCall: ((CommunityClient.MatchRequest) async throws -> CommunityClient.MatchResult)? {
        guard let session = account?.session else { return nil }
        let matcher: any QuestionMatching = questionMatcher ?? community
        return { request in try await matcher.match(request, session: session) }
    }

    /// Opens a post's catalog questions one after another, as a round's are: "Practise these" and "Practise what you were asked".
    func practise(_ post: Experience) {
        var ids: [String] = []
        for id in post.questionIDs where !ids.contains(id) && entry(id) != nil { ids.append(id) }
        guard let first = ids.first else { return }
        openQuestion(first, deck: ids, deckTitle: "\(companyName(post.company)) interview")
    }

    // MARK: - Notices

    private static let goalAskedKey = "share.goalAsked"
    private static let helpfulToldKey = "share.helpfulTold"

    /// Adds notices not already showing.
    func noteShare(_ notices: [ShareNotice]) {
        // The newest on top of the stack.
        for notice in notices where !shareNotices.contains(where: { $0.id == notice.id }) { shareNotices.insert(notice, at: 0) }
    }

    /// The notices that wait on time or on the feed: the goal's interview two days past, and helpful counts. Each is said once, ever.
    func checkShareNotices(now: Date = Date()) {
        guard !options.isTour, !LaunchOptions.isTestProcess else { return }
        let defaults = UserDefaults.standard
        var asked = Set(defaults.stringArray(forKey: Self.goalAskedKey) ?? [])
        if let notice = ShareNoticeRules.goalAsk(progress.goal, now: now, asked: asked, posts: progress.myPosts), let goal = progress.goal, let key = ShareNoticeRules.goalKey(goal) {
            asked.insert(key)
            defaults.set(Array(asked), forKey: Self.goalAskedKey)
            noteShare([notice])
        }
        var told = Set((defaults.array(forKey: Self.helpfulToldKey) as? [Int]) ?? [])
        let helpful = ShareNoticeRules.helpful(mine: progress.myPosts, count: { [repo] in repo?.post(id: $0)?.helpful }, told: told)
        if !helpful.isEmpty {
            told.formUnion(helpful.compactMap(\.post))
            defaults.set(Array(told), forKey: Self.helpfulToldKey)
            noteShare(helpful)
        }
    }

    func closeShareNotice(_ notice: ShareNotice) {
        shareNotices.removeAll { $0.id == notice.id }
    }

    func shareFromGoalNotice(_ notice: ShareNotice) {
        closeShareNotice(notice)
        let goal = progress.goal?.company == notice.company ? progress.goal : nil
        var date: Date?
        if case .goal(let day) = notice.kind { date = day }
        shareInterview(company: notice.company, family: goal?.family, band: goal?.band, date: date)
    }

    /// A refused post back in Share to change and send again; a draft already started is kept, and the post opens instead.
    func editRefusedPost(_ notice: ShareNotice) {
        closeShareNotice(notice)
        guard let id = notice.post, let post = progress.myPosts.first(where: { $0.experience.id == id }) else { return }
        if progress.draft?.isEmpty == false {
            go(.feed)
            open(.experience(id))
        } else {
            reopenAsDraft(post.experience)
        }
    }
}
