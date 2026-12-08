import Foundation
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// The app's own notices about sharing, never the system's: the goal's interview has passed, a post went live, a post needs one
/// change, people found a post helpful. Each shows once, at the bottom right of the page, until it's closed or acted on.
struct ShareNotice: Identifiable, Equatable {
    enum Kind: Equatable {
        /// The goal's interview date was two days ago or more.
        case goal(date: Date)
        case live
        case refused(reason: String?)
        case helpful(count: Int)
    }

    var kind: Kind
    var company: String
    /// The post it's about; nil for the goal's.
    var post: Int?

    var id: String {
        switch kind {
        case .goal(let date): "goal:\(company):\(ShareNoticeRules.dayKey(date))"
        case .live: "live:\(post ?? 0)"
        case .refused: "refused:\(post ?? 0)"
        case .helpful: "helpful:\(post ?? 0)"
        }
    }

    /// The goal's ask about this company's interview.
    func isGoalAsk(for company: String) -> Bool {
        if case .goal = kind { return self.company == company }
        return false
    }

    /// Whether the notice has buttons under its words.
    var hasActions: Bool {
        switch kind {
        case .goal, .refused: true
        case .live, .helpful: false
        }
    }

    func title(_ companyName: String) -> String {
        switch kind {
        case .goal(let date): "Your \(companyName) interview was on \(ShareNoticeRules.dayWords(date)). How did it go?"
        case .live: "Your \(companyName) interview is live"
        case .refused: "One change before it goes live"
        case .helpful(let count): "\(count) people found your \(companyName) interview helpful"
        }
    }

    var message: String? {
        switch kind {
        case .goal: "Share what they asked. It takes 2 minutes and helps the next person."
        case .live: "Thanks for helping the next person."
        case .refused(let reason): reason ?? "It didn't pass the review."
        case .helpful: nil
        }
    }
}

enum ShareNoticeRules {
    /// A post's helpful count that earns its one notice.
    static let helpfulThreshold = 5
    /// The goal's notice waits this many days after the interview.
    static let daysAfterGoal = 2

    /// What `/v1/me` changed about your posts: one that went live, and one the review didn't publish, with its reason. A post the app
    /// already knew the state of says nothing again.
    static func fromStatusChanges(mine: [LocalProgress.MyPost], states: [CommunityClient.PostState]) -> [ShareNotice] {
        states.compactMap { state in
            guard let post = mine.first(where: { $0.experience.id == state.id }), post.status != state.status else { return nil }
            switch state.status {
            case "live": return ShareNotice(kind: .live, company: post.experience.company, post: state.id)
            // Only a post on its way in can be refused; a live post hidden later (by readers' flags) says nothing.
            case "hidden" where ["held", "unsent"].contains(post.status):
                return ShareNotice(kind: .refused(reason: state.reason), company: post.experience.company, post: state.id)
            default: return nil
            }
        }
    }

    /// Your live posts that people found helpful enough, once each: `told` holds the posts already said.
    static func helpful(mine: [LocalProgress.MyPost], count: (Int) -> Int?, told: Set<Int>) -> [ShareNotice] {
        mine.compactMap { post in
            let id = post.experience.id
            guard post.status == "live", !told.contains(id), let helpful = count(id), helpful >= helpfulThreshold else { return nil }
            return ShareNotice(kind: .helpful(count: helpful), company: post.experience.company, post: id)
        }
    }

    /// Past this many days the goal is stale: its notice never comes.
    static let goalStaleDays = 30

    /// The goal's one notice, two days after its date, if it has a company and hasn't asked before (`asked` holds `goalKey`s), isn't
    /// stale, and you haven't already shared an interview at that company on or after the date.
    static func goalAsk(_ goal: LocalProgress.Goal?, now: Date, asked: Set<String>, posts: [LocalProgress.MyPost],
                        calendar: Calendar = .current) -> ShareNotice? {
        guard let goal, let company = goal.company, !company.isEmpty, let date = goal.date, let key = goalKey(goal), !asked.contains(key)
        else { return nil }
        let day = calendar.startOfDay(for: date)
        guard let due = calendar.date(byAdding: .day, value: daysAfterGoal, to: day), now >= due,
              let stale = calendar.date(byAdding: .day, value: goalStaleDays, to: day), now <= stale,
              !posts.contains(where: { $0.experience.company == company && isOnOrAfter($0.experience, day, calendar: calendar) })
        else { return nil }
        return ShareNotice(kind: .goal(date: date), company: company, post: nil)
    }

    /// A post's interview date on or after a day; a post dated by month only counts from that month.
    static func isOnOrAfter(_ post: Experience, _ day: Date, calendar: Calendar) -> Bool {
        if post.precision == "day" { return calendar.startOfDay(for: post.date) >= day }
        let p = calendar.dateComponents([.year, .month], from: post.date), d = calendar.dateComponents([.year, .month], from: day)
        return (p.year ?? 0, p.month ?? 0) >= (d.year ?? 0, d.month ?? 0)
    }

    /// Names the goal by its company and date: a new goal, or a new date, asks again.
    static func goalKey(_ goal: LocalProgress.Goal) -> String? {
        guard let company = goal.company, let date = goal.date else { return nil }
        return "\(company)|\(dayKey(date))"
    }

    static func dayKey(_ date: Date) -> String {
        let c = Calendar.current.dateComponents([.year, .month, .day], from: date)
        return String(format: "%04d-%02d-%02d", c.year ?? 0, c.month ?? 0, c.day ?? 0)
    }

    /// "2 Dec".
    static func dayWords(_ date: Date) -> String {
        let c = Calendar.current.dateComponents([.month, .day], from: date)
        let month = DateFormatter().shortMonthSymbols[(c.month ?? 1) - 1]
        return "\(c.day ?? 1) \(month)"
    }
}

/// The notices, a toast stack at the bottom right of the page, the newest on top.
struct ShareNoticeStack: View {
    @Bindable var app: AppModel

    var body: some View {
        VStack(alignment: .trailing, spacing: 10) {
            ForEach(app.shareNotices) { notice in
                ShareNoticeCard(app: app, notice: notice)
                    .transition(.move(edge: .bottom).combined(with: .opacity))
            }
        }
        .frame(width: 360)
        // 20 pt inside the page's panel, which sits a gutter in from the window's edge.
        .padding(.trailing, Metrics.gutter + 20)
        .padding(.bottom, Metrics.gutter + 20)
        .animation(.spring(duration: 0.35, bounce: 0.1), value: app.shareNotices)
    }
}

private struct ShareNoticeCard: View {
    @Bindable var app: AppModel
    let notice: ShareNotice

    var body: some View {
        HStack(alignment: .top, spacing: 11) {
            Image(systemName: symbol)
                .font(.ui(15, .medium))
                .foregroundStyle(tint)
                .frame(width: 20)
                .padding(.top, 1)
            VStack(alignment: .leading, spacing: 4) {
                Text(notice.title(app.companyName(notice.company)))
                    .font(.ui(13, .semibold))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                if let message = notice.message {
                    Text(message)
                        .font(.ui(12))
                        .foregroundStyle(Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
                if notice.hasActions { actions.padding(.top, 6) }
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            IconButton(systemImage: "xmark", label: "Close", size: 22, iconSize: 10) { app.closeShareNotice(notice) }
                .padding(.top, -3)
                .padding(.trailing, -4)
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 12)
        .background(Palette.menu, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
        .shadow(color: Palette.dropShadow, radius: 16, y: 6)
    }

    private var symbol: String {
        switch notice.kind {
        case .goal: "calendar.badge.checkmark"
        case .live: "bell"
        case .refused: "pencil"
        case .helpful: "hand.thumbsup"
        }
    }

    private var tint: Color {
        switch notice.kind {
        case .refused: Palette.warning
        case .helpful: Palette.positive
        default: Palette.accentText
        }
    }

    @ViewBuilder private var actions: some View {
        switch notice.kind {
        case .goal:
            HStack(spacing: 8) {
                Button("Share it") { app.shareFromGoalNotice(notice) }
                    .buttonStyle(.opengrind(.primary, .small))
                Button("Not now") { app.closeShareNotice(notice) }
                    .buttonStyle(.opengrind(.ghost, .small))
            }
        case .refused:
            Button("Edit") { app.editRefusedPost(notice) }
                .buttonStyle(.opengrind(.secondary, .small))
        case .live, .helpful:
            EmptyView()
        }
    }
}
