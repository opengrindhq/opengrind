import AppKit
import Foundation
import OpenGrindSession

/// `--screens-tour --snapshots=<dir>`: every catalog screen, in light and then dark, saved as
/// PNGs by `WindowSnapshot`, then the app quits. For checking the screens unattended; pair it
/// with `--data-root=` (and `mac/tools/sample-evidence` for counts and posts to look at).
/// `--screens-tour=<name>` would be nicer, but launch values are reserved for paths here.
@MainActor
enum ScreensTour {
    static var started = false

    static func run(_ app: AppModel) async {
        try? await Task.sleep(for: .seconds(1.5))
        let directory = app.options.snapshotDirectory
        func snap(_ name: String) async {
            try? await Task.sleep(for: .milliseconds(900))
            guard let directory else { return }
            await WindowSnapshot.saveAll(name, into: directory)
            BandCheck.log(name, into: directory)
        }
        let first = app.allEntries(limit: 1).first?.id
        let experience = (app.feed.first { $0.newQuestionCount > 0 } ?? app.feed.first)?.id
        for appearance in [AppAppearance.light, .dark] {
            app.appearance = appearance
            let suffix = appearance == .light ? "light" : "dark"
            for section in [AppModel.Section.home, .explore, .lists, .companies, .feed, .share, .history] {
                app.go(section)
                await snap("\(section.rawValue)-\(suffix)")
            }
            // Companies with two pins in Pinned, then with a search. The pins and the page's choices are put back as they were.
            let keptPins = app.progress.pinnedCompanies
            let pins = Array(app.companies(in: .mostAsked).prefix(2).map(\.id))
            if let company = pins.first {
                app.progress.pinnedCompanies = pins
                // Each reached as a person does: the choice made, a company drawn, then Back.
                for (name, choose) in [("pinned", { (c: inout CompanyBrowse.Choices) in c.show = .pinned }),
                                       ("search", { (c: inout CompanyBrowse.Choices) in c.type("am") })] {
                    app.go(.home)
                    app.go(.companies)
                    app.chooseCompanies(choose)
                    app.open(.company(company))
                    try? await Task.sleep(for: .milliseconds(200))
                    app.back()
                    await snap("companies-\(name)-\(suffix)")
                }
            }
            app.progress.pinnedCompanies = keptPins
            if app.progress.goal?.list != nil {
                app.goToGoal()
                await snap("goal-\(suffix)")
            }
            if let first {
                app.go(.explore)
                app.open(.question(first))
                await snap("question-\(suffix)")
                for tab in QuestionTabRequest.allCases {
                    QuestionTabRequest.current = tab
                    await snap("question-\(tab.rawValue)-\(suffix)")
                }
                QuestionTabRequest.shared.revealsSolutions = true
                QuestionTabRequest.current = .solutions
                await snap("question-solutions-shown-\(suffix)")
                QuestionTabRequest.shared.revealsSolutions = false
                QuestionTabRequest.current = .askedAt
                QuestionTabRequest.shared.showsTapSheet = true
                await snap("question-tap-\(suffix)")
                QuestionTabRequest.shared.showsTapSheet = false
                QuestionTabRequest.current = nil
                app.startSession(on: first, kind: .practice)
                await snap("start-sheet-\(suffix)")
                app.closeStartSheet()
                // A sheet stays on the window while it goes.
                try? await Task.sleep(for: .milliseconds(600))
            }
            await flagStep(app, suffix: suffix, snap: snap)
            // The share page with a sample draft and a question search open, then your own
            // post held for its check. Both are put back as they were.
            let keptDraft = app.progress.draft
            app.progress.draft = sampleDraft(app)
            ShareSearchRequest.shared.text = "co"
            app.go(.share)
            await snap("share-filled-\(suffix)")
            ShareSearchRequest.shared.text = nil
            app.progress.draft = keptDraft
            if var mine = app.feed.first {
                mine.id = -1
                mine.postedAt = Date()
                app.progress.myPosts.append(.init(experience: mine, status: "held"))
                app.go(.feed)
                app.open(.experience(-1))
                await snap("experience-mine-\(suffix)")
                app.progress.myPosts.removeAll { $0.experience.id == -1 }
            }
            await lessonFilterStep(app, suffix: suffix, snap: snap)
            app.go(.lists)
            app.open(.list("dsa-essential-150"))
            await snap("list-\(suffix)")
            if let mine = app.progress.myLists.first {
                app.open(.list(mine.id))
                await snap("list-mine-\(suffix)")
            }
            app.go(.companies)
            app.open(.company("amazon"))
            await snap("company-\(suffix)")
            if let experience {
                app.go(.feed)
                app.open(.experience(experience))
                await snap("experience-\(suffix)")
            }
            app.showSettings(.account)
            await snap("settings-account-\(suffix)")
        }
        try? await Task.sleep(for: .seconds(1))
        NSApp.terminate(nil)
    }
}

extension ScreensTour {
    /// The flag sheet on a question, a system design question and its practice, a practice room
    /// and a live room, and what a page and a room show in each state. The states and a live room
    /// need `--demo`: its models are scripted, and it never sends. The sample flags and accounts
    /// are only for the picture, and are put back.
    static func flagStep(_ app: AppModel, suffix: String, snap: (String) async -> Void) async {
        guard let question = app.allEntries().first(where: { $0.isPlayable && $0.supports(.interview) })?.id else { return }
        let (keptFlags, keptAccount) = (app.questionFlags, app.account)
        func sheet(_ name: String) async {
            QuestionTabRequest.shared.showsFlagSheet = true
            await snap("\(name)-\(suffix)")
            QuestionTabRequest.shared.showsFlagSheet = false
            try? await Task.sleep(for: .milliseconds(400))
        }
        func sample(_ status: String, reason: String? = nil) -> [LocalQuestionFlag] {
            [LocalQuestionFlag(questionID: question, kind: "statement", note: "The second example looks off by one.", status: status, reason: reason)]
        }

        app.go(.explore)
        app.open(.question(question))
        await snap("flag-question-\(suffix)")
        await sheet("flag-question-sheet")
        // Only in the demo: it stores flags and never sends them, so a sample can't reach a server.
        if app.options.demo {
            let threeDaysOld = Date().addingTimeInterval(-3 * 86_400).formatted(.iso8601.year().month().day())
            let young = CommunityClient.Account(session: "", login: "sample", since: threeDaysOld, canPost: false)
            let settled = CommunityClient.Account(session: "", login: "sample", since: "2016-09-13", canPost: true)
            let states: [(String, CommunityClient.Account?, [LocalQuestionFlag])] = [
                ("unsent-signed-out", nil, sample(LocalQuestionFlag.unsent)),
                ("unsent-cant-reach", settled, sample(LocalQuestionFlag.unsent)),
                ("unsent-too-new", young, sample(LocalQuestionFlag.unsent)),
                ("refused", settled, sample(LocalQuestionFlag.refused, reason: "That flag can't be read. Change it and send it again.")),
                ("open", settled, sample(LocalQuestionFlag.open)),
                ("fixed", settled, sample(LocalQuestionFlag.fixed)),
                ("declined", settled, sample(LocalQuestionFlag.declined)),
            ]
            for (name, account, flags) in states {
                app.account = account
                app.questionFlags = flags
                await snap("flag-state-\(name)-\(suffix)")
            }
            app.account = young
            app.questionFlags = sample(LocalQuestionFlag.unsent)
            await sheet("flag-question-sheet-reopened")
            // Reopened as it goes, and then with it arriving behind the sheet.
            app.account = settled
            app.questionFlags = sample(LocalQuestionFlag.unsent)
            app.flagOnTheWire = app.questionFlags[0].clientID
            QuestionTabRequest.shared.showsFlagSheet = true
            await snap("flag-question-sheet-sending-\(suffix)")
            app.flagOnTheWire = nil
            app.questionFlags[0].status = LocalQuestionFlag.open
            await snap("flag-question-sheet-already-there-\(suffix)")
            QuestionTabRequest.shared.showsFlagSheet = false
            try? await Task.sleep(for: .milliseconds(400))
            app.account = keptAccount
            app.questionFlags = keptFlags
        }

        if let design = app.systemDesign.index?.questions.first(where: \.hasSolution)?.id {
            app.openQuestion(design)
            await snap("flag-design-\(suffix)")
            await sheet("flag-design-sheet")
            app.openSystemDesign(design)
            for _ in 0..<40 where app.systemDesignPractice?.question == nil { try? await Task.sleep(for: .milliseconds(150)) }
            await snap("flag-design-practice-\(suffix)")
            await sheet("flag-design-practice-sheet")
            await app.closeSystemDesign()
            app.go(.explore)
        }

        if let dossier = try? await app.loadDossier(id: question) {
            app.enterPractice(problem: dossier, language: .python, isRandom: false)
            await snap("flag-practice-\(suffix)")
            await sheet("flag-practice-sheet")
            app.leavePractice()
            try? await Task.sleep(for: .milliseconds(500))
        }

        guard app.options.demo else { return }
        for random in [false, true] {
            if random { app.startRandomInterview() } else { app.startSession(on: question, kind: .interview) }
            guard let setup = app.setup else { continue }
            setup.mode = .text
            Task { await setup.start() }
            for _ in 0..<200 where app.interview?.snapshot.problemRevealed != true {
                try? await Task.sleep(for: .milliseconds(100))
            }
            guard app.interview != nil else { continue }
            let name = random ? "flag-room-random" : "flag-room"
            await snap("\(name)-\(suffix)")
            await sheet("\(name)-sheet")
            if !random {
                app.questionFlags = sample(LocalQuestionFlag.unsent)
                await snap("\(name)-not-sent-\(suffix)")
                app.questionFlags = sample(LocalQuestionFlag.open)
                await snap("\(name)-flagged-\(suffix)")
                app.questionFlags = keptFlags
            }
            app.leaveRoomQuietly()
            try? await Task.sleep(for: .milliseconds(500))
        }
    }

    /// A filled-in share form to photograph; never saved as anyone's draft.
    static func sampleDraft(_ app: AppModel) -> ShareDraft {
        let ids = app.allEntries().filter(\.isPlayable).map(\.id)
        var draft = ShareDraft()
        draft.company = "amazon"
        draft.role = "Software engineer"
        draft.level = "SDE II"
        draft.location = "Bengaluru"
        draft.outcome = "offer"
        var first = ShareDraft.DraftRound()
        first.questions = ids.prefix(1).map { .init(id: $0) }
        first.notes = "Follow-up: what changes if the input arrives as a stream."
        var second = ShareDraft.DraftRound()
        second.minutes = 45
        second.questions = ids.dropFirst().prefix(1).map { .init(id: $0, variant: "with expiry") }
            + [.init(title: "Schedule Deliveries in Time Windows", description: "Deliveries have [start, end] windows and one truck; deliver as many on time as possible.")]
        var third = ShareDraft.DraftRound()
        third.kind = RoundKind.behavioral.rawValue
        third.notes = "Ownership and disagreement: two stories each."
        draft.rounds = [first, second, third]
        draft.notes = "Friendly panel. They wanted working code, not pseudocode."
        draft.step = ShareStep.asked.rawValue
        return draft
    }
}

/// Which tab the question page shows, set by the tour (the page reads it on appear and when it
/// changes). Nil leaves the page on the user's choice.
@MainActor @Observable
final class QuestionTabRequest {
    enum Tab: String, CaseIterable { case problem, askedAt, solutions, attempts }
    static let shared = QuestionTabRequest()
    var tab: Tab?
    /// The "I was asked this too" sheet is open.
    var showsTapSheet = false
    /// The flag sheet is open on whatever page or room is on screen.
    var showsFlagSheet = false
    /// The Solutions tab shows its solutions without the reveal.
    var revealsSolutions = false
    /// The solution shown opens across the whole window.
    var opensFullWindow = false
    /// The step a question page's solution shows.
    var solutionStep: Int?
    /// The reader shows every step, scrolled this far down its page (0 to 1).
    var scrollsAllTo: Double?

    static var allCases: [Tab] { Tab.allCases }
    static var current: Tab? {
        get { shared.tab }
        set { shared.tab = newValue }
    }
}

extension ScreensTour {
    /// The Learn & Interview filter: Explore's Includes menu off and on in High-Level Design, a System Design list
    /// that fills itself with its chip off and on, and a hand-picked list, which has no chip. Then every category is opened once,
    /// timed, into `category-switch.txt`. Everything is put back.
    static func lessonFilterStep(_ app: AppModel, suffix: String, snap: (String) async -> Void) async {
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "system-design")
        if let hld = explore.subjects.first(where: { $0.id == "hld" || $0.id.hasSuffix("/hld") || $0.name.hasPrefix("High-Level") })?.id {
            explore.chooseSubject(hld)
        }
        await snap("explore-hld-\(suffix)")
        explore.withLessonsOnly = true
        await snap("explore-hld-lessons-\(suffix)")
        explore.withLessonsOnly = false
        for (name, list) in [("self-filling", "system-design-hld-complete"), ("curated", "system-design-hld-essential")] {
            app.go(.lists)
            app.open(.list(list))
            await snap("list-\(name)-\(suffix)")
            guard name == "self-filling" else { continue }
            // The chip is the page's own choice: set on this page, then the page drawn again by going away and back.
            app.setMemo("lessonsOnly", "1")
            app.open(.list("system-design-hld-essential"))
            try? await Task.sleep(for: .milliseconds(300))
            app.back()
            await snap("list-\(name)-lessons-\(suffix)")
            app.setMemo("lessonsOnly", nil)
        }
        guard suffix == "light", let directory = app.options.snapshotDirectory else { return }
        app.go(.explore)
        var lines: [String] = []
        for _ in 0..<2 {
            for category in app.shownCategories {
                let start = ContinuousClock.now
                explore.show(category: category.id)
                let took = ContinuousClock.now - start
                lines.append("\(category.id)\t\(String(format: "%.1f", Double(took.components.seconds) * 1000 + Double(took.components.attoseconds) / 1e15)) ms\t\(explore.count) rows\tincludes \(explore.offersLessonFilter ? "shown" : "hidden")")
            }
        }
        try? (lines.joined(separator: "\n") + "\n").write(to: directory.appending(path: "category-switch.txt"), atomically: true, encoding: .utf8)
    }
}
