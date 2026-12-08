import Foundation
import OpenGrindCore
import OpenGrindSession

/// The shared tour's stops for Share your interview: each step with a sample draft, the done screen, the goal company's prompt and
/// the notices. The account is the tours' sample one, held in memory; the matcher is a stand-in that picks the shortlist's first
/// questions, so nothing is sent.
@MainActor
extension SharedTour {
    /// The company a share stop is about: one with a ladder, so step 1 shows its levels.
    static let shareCompany = "google"

    /// A draft as someone would leave it, with the catalog's own questions; never anyone's real post.
    static func shareDraft(_ app: AppModel, questions: Bool) -> ShareDraft {
        var draft = ShareDraft()
        draft.company = shareCompany
        let ladder = app.repo?.ladder(company: shareCompany) ?? []
        if let entry = ladder.first {
            draft.family = entry.family.id
            draft.role = entry.family.name
            let rung = entry.rungs.first { $0.band == "mid" } ?? entry.rungs.first
            draft.band = rung?.band
            draft.level = rung?.label ?? ""
        }
        draft.parts = ["phone", "loop"]
        draft.outcome = "waiting"
        draft.shownName = SampleAccount.account.githubName ?? ""
        guard questions else { return draft }
        draft.rounds = []
        for id in ["lru-cache", "merge-intervals", "hld-url-shortener"] where app.entry(id) != nil {
            ShareFlow.add(.init(id: id), category: app.entry(id)?.category, to: &draft)
        }
        // Merge Intervals was in the first round too.
        let rows = ShareFlow.rows(draft)
        if rows.count >= 2 { ShareFlow.move(rows[1].id, onto: rows[0].id, in: &draft) }
        ShareFlow.add(.init(title: "Count islands on a grid that wraps around", description: ""), category: "dsa", to: &draft)
        if app.entry("story-disagreeing-with-your-manager") != nil {
            ShareFlow.add(.init(id: "story-disagreeing-with-your-manager"), category: "behavioural", to: &draft)
        }
        draft.notes = "They cared more about talking through trade-offs than finishing the code."
        return draft
    }

    /// `share-step:<interview|asked|list|review>` and `share-done`: Share signed in with the sample account, on that step.
    static func openShare(_ screen: String, _ app: AppModel) async -> Bool {
        app.account = SampleAccount.account
        app.planIsSample = true
        app.questionMatcher = ShareTourMatcher()
        app.shareDone = nil
        var draft = shareDraft(app, questions: screen != "asked")
        switch screen {
        case "interview": draft.step = ShareStep.interview.rawValue
        case "asked":
            draft.step = ShareStep.asked.rawValue
            ShareSearchRequest.shared.text = "the cache one, evict the least recently used, get and put in O(1)"
        case "list":
            draft.step = ShareStep.asked.rawValue
            ShareSearchRequest.shared.text = ""
        case "review": draft.step = ShareStep.review.rawValue
        case "done": app.shareDone = ShareFlow.experience(from: draft, id: -1)
        default: return false
        }
        app.progress.draft = draft
        app.go(.share)
        // The pause before the matcher, and its answer.
        try? await Task.sleep(for: .milliseconds(screen == "asked" ? 2000 : 600))
        return true
    }

    /// `share-prompt`: the goal company's page with its card, and the goal's notice two days after the interview.
    static func openSharePrompt(_ app: AppModel) async -> Bool {
        let ladder = app.repo?.ladder(company: shareCompany) ?? []
        let date = Calendar.current.date(byAdding: .day, value: -3, to: Date()) ?? Date()
        let list = app.progress.goal?.list ?? "dsa-essential-150"
        app.progress.goal = LocalProgress.Goal(title: "Interview prep", date: date, company: shareCompany, family: ladder.first?.family.id,
                                               band: ladder.first?.rungs.first { $0.band == "mid" }?.band, list: list)
        app.go(.companies)
        app.openCompany(shareCompany)
        app.shareNotices = []
        if let notice = ShareNoticeRules.goalAsk(app.progress.goal, now: Date(), asked: [], posts: []) { app.noteShare([notice]) }
        try? await Task.sleep(for: .milliseconds(400))
        return true
    }

    /// `share-notices`: the feed with a post's two notices, live and one change asked.
    static func openShareNotices(_ app: AppModel) async -> Bool {
        app.go(.feed)
        app.shareNotices = []
        app.noteShare([
            ShareNotice(kind: .live, company: shareCompany, post: -101),
            ShareNotice(kind: .refused(reason: "Take out the interviewer's name, then share it again."), company: shareCompany, post: -102),
        ])
        try? await Task.sleep(for: .milliseconds(400))
        return true
    }

    /// After a share stop: the stand-ins gone, so the next stop is as a new person sees it.
    static func leaveShare(_ app: AppModel) {
        ShareSearchRequest.shared.text = nil
        app.questionMatcher = nil
        app.shareNotices = []
        app.shareDone = nil
    }
}

/// The matcher a share stop uses in place of the API: the shortlist's best two, as the local search ranked them.
struct ShareTourMatcher: QuestionMatching {
    func match(_ request: CommunityClient.MatchRequest, session: String) async throws -> CommunityClient.MatchResult {
        CommunityClient.MatchResult(picks: request.shortlist.prefix(2).enumerated().map { .init(id: $0.element.id, confidence: $0.offset == 0 ? "high" : "low") })
    }
}
