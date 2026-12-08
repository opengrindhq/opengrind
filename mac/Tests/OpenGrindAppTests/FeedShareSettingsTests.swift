import Foundation
import OpenGrindDossier
import OpenGrindSession
import Testing
@testable import OpenGrindApp

@Suite("What Settings and Share leave out")
struct QuietPagesTests {
    private func source(_ path: String) throws -> String {
        let sources = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../Sources/OpenGrindApp").standardized
        return try String(contentsOf: sources.appending(path: path), encoding: .utf8)
    }

    @Test("Models shows a price in and out; cached prices, surcharges and effort limits are in Advanced")
    func modelFinePrintIsInAdvanced() throws {
        let haiku = try #require(ModelCatalog.model("claude-haiku-5-5", provider: .anthropic))
        let front = ModelSpecs.front(haiku).joined(separator: " ")
        #expect(front.contains(" in · ") && front.contains(" out per 1M tokens"))
        for word in ["cached", "×", "Effort", "thinking"] { #expect(!front.contains(word), "\(word)") }

        let fine = ModelSpecs.fineprint(haiku)
        #expect(fine.contains("cached per 1M tokens.") && fine.contains("5× above 100K") && fine.contains("Effort"))

        let flash = try #require(ModelCatalog.model("gemini-3.8-flash", provider: .gemini))
        #expect(ModelSpecs.front(flash).last == "Free tier", "a free tier does help the choice")
    }

    @Test("A blank draft's first round, and a round from before stage and category were two words, read as the taxonomy's own stage and category")
    func blankDraftRoundIsInItsLists() throws {
        let round = ShareDraft().rounds[0]
        let categories = RoundWords.categories.map(\.id)
        #expect(categories.contains(round.roundCategory ?? ""), "the default category has a name on the round's tag")
        #expect(RoundWords.stages.contains { $0.id == round.roundStage })
        for kind in RoundKind.allCases {
            var older = ShareDraft.DraftRound()
            older.stage = nil
            older.category = nil
            older.kind = kind.rawValue
            #expect(older.roundCategory == nil || categories.contains(older.roundCategory ?? ""), "\(kind)")
            #expect(RoundWords.stages.contains { $0.id == older.roundStage }, "\(kind)")
        }
    }

    @Test("A post that wasn't published goes back in Share's form, to change and send again")
    @MainActor func hiddenPostReopens() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let asked = Experience.QuestionRef(id: "two-sum")
        let rounds = [
            Experience.Round(position: 2, kind: "system-design", minutes: 60, questions: [], stage: "loop", category: "system-design"),
            Experience.Round(position: 1, kind: "coding", minutes: 45, notes: "Went fine", questions: [asked], stage: "phone", category: "dsa"),
        ]
        var post = Experience(id: 7, company: "amazon", role: "SDE", level: "II", location: "Seattle", date: Date(timeIntervalSince1970: 1_800_000_000),
                              precision: "day", outcome: "offer", notes: "Be ready", postedAt: Date(), rounds: rounds)
        post.family = "swe"
        post.band = "mid"
        app.progress.myPosts.append(.init(experience: post, status: "hidden", reason: "It names a person."))

        app.reopenAsDraft(post)
        #expect(app.section == .share)
        let draft = app.progress.draft
        #expect(draft?.company == "amazon" && draft?.role == "SDE" && draft?.level == "II" && draft?.location == "Seattle")
        #expect(draft?.date == post.date && draft?.precision == "day" && draft?.outcome == "offer" && draft?.notes == "Be ready")
        #expect(draft?.family == "swe" && draft?.band == "mid")
        #expect(draft?.anonymous == true, "it went out anonymously, so it stays that way")
        #expect(draft?.rounds.map(\.roundStage) == ["phone", "loop"], "in the order they happened")
        #expect(draft?.rounds.first?.notes == "Went fine" && draft?.rounds.first?.questions == [asked] && draft?.rounds.first?.minutes == 45)

        post.name = "pat"
        #expect(ShareDraft(reopening: post, shownName: "me").shownName == "pat" && !ShareDraft(reopening: post, shownName: "me").anonymous)
    }

    @Test("Sign-in for sharing says what a post is before anyone signs in")
    func shareSignInWords() throws {
        #expect(ShareFlow.signInWords == "You can edit or delete your post later. It's anonymous unless you choose to show a name.")
        #expect(try source("Account/SignInSheet.swift").contains("ShareFlow.signInWords"))
    }

    @Test("A skill's score says what it is out of, to the eye and to VoiceOver")
    func skillScoreHasAScale() throws {
        #expect(SkillScoreRows.spokenScore(4, of: 5) == "4 out of 5")
        #expect(try source("Report/Blocks/SkillScoreRows.swift").contains(#"Text("\(score)/\(maxScore)")"#))
    }

    @Test("The account page has no server fields, and the sign-in sheet points to where they went")
    func serverFieldsAreInAdvanced() throws {
        let account = try source("Account/AccountPane.swift")
        for gone in ["serverURL", "githubClientID", "Running your own", "in the background", "Questions and evidence"] {
            #expect(!account.contains(gone), "\(gone)")
        }
        let advanced = try source("Settings/AdvancedPane.swift")
        #expect(advanced.contains("community.serverURL") && advanced.contains("community.githubClientID"))
        #expect(try source("Account/SignInSheet.swift").contains("Settings → Advanced"))
    }

    @Test("Advanced states a measurement once, and its server rows carry the button")
    func advancedSaysItOnce() throws {
        let advanced = try source("Settings/AdvancedPane.swift")
        #expect(!advanced.contains("Measured speed") && !advanced.contains("Only for a model server you run yourself"))
        #expect(!advanced.contains("multilineTextAlignment(.trailing)"), "addresses start at one left edge")
        #expect(!advanced.contains("APIKeyField"), "the optional key is one row")
    }

    @Test("Voice has no engine internals or thresholds in its captions")
    func voiceCaptionsArePlain() throws {
        let voice = try source("Settings/VoicePane.swift")
        for gone in ["not streaming", "highScoreSilence", "Live partials", "never reads its text"] {
            #expect(!voice.contains(gone), "\(gone)")
        }
    }

    @Test("A role on a server you run draws no recommendation line with nothing in it")
    func noEmptyRecommendation() throws {
        let models = try source("Settings/ModelsPane.swift")
        #expect(models.contains("if recommendation.hasModel, !recommendation.isChosen(by: choice) {"))
        #expect(!models.contains(#"return "On \(provider)""#))
    }
}

@Suite("The feed's narrowing, the count line, the Home cards")
struct FeedAndPagesTests {
    @Test("Developer settings have one place, the last pane, and every key belongs to a provider")
    func advancedIsLast() {
        #expect(SettingsPane.allCases.last == .advanced)
        #expect(SettingsPane.advanced.title == "Advanced")
        #expect(!SettingsPane.allCases.map(\.title).contains("Debug"))
        #expect(Set(APIKeyAccount.allCases.map(\.provider)).count == APIKeyAccount.allCases.count, "a key nothing uses has no place")
    }

    private func post(_ id: Int, _ company: String, _ rounds: [Experience.Round], level: String? = nil) -> Experience {
        Experience(id: id, company: company, level: level, date: Date(timeIntervalSince1970: 1_790_000_000), precision: "month", postedAt: Date(), rounds: rounds)
    }

    private var feed: [Experience] {
        [
            post(1, "amazon", [.init(position: 1, kind: "other", stage: "loop", category: "sql")]),
            post(2, "google", [.init(position: 1, kind: "online-assessment", stage: "oa", category: "dsa")], level: "L4"),
            // An older post knows only its word: a coding round in the loop.
            post(3, "amazon", [.init(position: 1, kind: "coding")]),
        ]
    }

    @Test func theSavedScopeKeepsOnlyWhatYouSaved() {
        let saved = FeedFilter(scope: .saved)
        #expect(saved.posts(feed, yours: ["amazon"], saved: [feed[1]]).map(\.id) == [2])
        #expect(saved.inScope(feed, yours: [], saved: []).isEmpty)
        let older = post(99, "amazon", [])
        #expect(saved.inScope(feed, yours: [], saved: [older]).map(\.id) == [99], "a saved post needn't be among the newest the feed lists")
        #expect(FeedFilter.Scope(rawValue: FeedFilter.Scope.saved.rawValue) == .saved, "the page's memo brings it back")
        #expect(FeedFilter.Scope.saved.title == "Saved")
    }

    @MainActor @Test func savedPostsAreReadOnTheirOwnWhenTheFeedDoesNotListThem() {
        func dated(_ id: Int, _ time: TimeInterval) -> Experience {
            Experience(id: id, company: "amazon", date: Date(timeIntervalSince1970: time), precision: "month", postedAt: Date(timeIntervalSince1970: time), rounds: [])
        }
        let inFeed = [dated(1, 5_000), dated(2, 4_000)]
        var asked: [Int] = []
        let found = AppModel.savedPosts([2, 7, 8], feed: inFeed) { id in
            asked.append(id)
            return id == 7 ? dated(7, 100) : nil
        }
        #expect(found.map(\.id) == [2, 7], "newest first; a post the catalog no longer has is left out")
        #expect(Set(asked) == [7, 8], "the feed's own aren't read again")
    }

    @Test func aRoundHasContentOnceAQuestionOrNotesAreIn() {
        var round = ShareDraft.DraftRound()
        #expect(!round.hasContent)
        round.notes = "  \n"
        #expect(!round.hasContent, "only spaces")
        round.notes = "Follow-ups on caching"
        #expect(round.hasContent)
        round.notes = ""
        round.questions = [.init(title: "Two Sum")]
        #expect(round.hasContent)
    }

    @Test func aKindOfRoundIsFoundByItsCategoryEvenFromAnOlderWord() {
        func ids(_ kind: FeedFilter.Kind) -> [Int] {
            FeedFilter(scope: .all, kind: kind).posts(feed, yours: []).map(\.id)
        }
        #expect(ids(.coding) == [1, 2, 3], "SQL and DSA are both coding; the older coding round counts too")
        #expect(ids(.systemDesign).isEmpty)
        #expect(FeedFilter.Kind(rawValue: FeedFilter.Kind.systemDesign.rawValue) == .systemDesign, "the page's memo brings it back")
    }

    @Test func theLevelsOfferedAreTheOnesInView() {
        let more = feed + [post(4, "meta", [], level: "E5"), post(5, "meta", [], level: "E5")]
        #expect(FeedFilter.levels(in: more) == ["E5", "L4"], "the most common first")
        #expect(FeedFilter(scope: .all, level: "L4").posts(more, yours: []).map(\.id) == [2])
    }

    @Test func aChoiceTheNarrowerScopeCannotOfferIsDropped() {
        var filter = FeedFilter(scope: .yours, level: "L4")
        let inScope = filter.inScope(feed, yours: ["amazon"])
        #expect(inScope.map(\.id) == [1, 3])
        filter.keepOnlyWhatIsIn(inScope)
        #expect(filter.level == nil, "no Amazon post is at L4")
    }

    @Test func aCountLineShowsOnlyWhileAFilterNarrowsTheList() {
        #expect(FilteredCount.line(shown: 12, total: 12, noun: "post") == nil, "the sidebar has the count")
        #expect(FilteredCount.line(shown: 0, total: 12, noun: "post") == nil, "the empty state says so")
        #expect(FilteredCount.line(shown: 0, total: 0, noun: "post") == nil, "no 0 posts over Nothing saved yet")
        #expect(FilteredCount.line(shown: 2, total: 1_204, noun: "post") == "2 of 1,204 posts")
        #expect(FilteredCount.line(shown: 1, total: 2, noun: "session") == "1 of 2 sessions")
    }

    @Test func aFeedRowNamesTheRankAloneAndTheRoundsStayOnTheirLine() {
        let sql = post(1, "amazon", [.init(position: 1, kind: "other", stage: "loop", category: "sql")], level: "L5")
        #expect(sql.rank == "L5")
        #expect(sql.roundCountText == "1 round")
        #expect(post(4, "amazon", []).rank == nil, "nothing to say")
    }

    @Test func thePostPageSaysWhichTimeIsTheInterview() {
        let month = post(1, "amazon", [.init(position: 1, kind: "coding")])
        #expect(month.metaParts.contains { $0.hasPrefix("Interviewed ") }, "the header also says when it was posted")
    }

    @Test func oneNewQuestionIsExplainedOnTheWord() {
        #expect(FeedRowContent.newHelp(1) == "1 question here isn't in Explore yet")
        #expect(FeedRowContent.newHelp(2) == "2 questions here aren't in Explore yet")
    }

    @Test func aTierShowsOnARowOnlyWhenTheListHasBoth() {
        let allCore = CatalogLists.List(id: "m", name: "M", kind: .company, description: "", items: [.init(id: "a", tier: .core), .init(id: "b")])
        #expect(!allCore.mixesTiers)
        let both = CatalogLists.List(id: "d", name: "D", kind: .path, description: "", items: [.init(id: "a"), .init(id: "b", tier: .stretch)])
        #expect(both.mixesTiers)
    }
}

/// A store that can refuse, for what a page does when a save fails.
private final class FlakyRoomsStore: StoryStoring, CardMarkStoring, @unchecked Sendable {
    struct Refused: Error {}
    let base = RoomsMemoryStore()
    var fails = false

    private func check() throws { if fails { throw Refused() } }
    func allStories() throws -> [Story] { try base.allStories() }
    func save(_ story: Story) throws { try check(); try base.save(story) }
    func delete(storyID: String) throws { try base.delete(storyID: storyID) }
    func attach(storyID: String, questionID: String, at: Date) throws { try check(); try base.attach(storyID: storyID, questionID: questionID, at: at) }
    func detach(storyID: String, questionID: String) throws { try check(); try base.detach(storyID: storyID, questionID: questionID) }
    func uses() throws -> [(storyID: String, questionID: String)] { try base.uses() }
    func allMarks() throws -> [String: CardMarkRecord] { try base.allMarks() }
    func setMark(_ mark: CardMark, questionID: String, at: Date) throws { try check(); try base.setMark(mark, questionID: questionID, at: at) }
}

@MainActor
@Suite("A story that can't be saved")
struct StorySaveTests {
    let directory: URL

    init() throws {
        directory = FileManager.default.temporaryDirectory.appending(path: "opengrind-story-\(UUID().uuidString)", directoryHint: .isDirectory)
        try FileManager.default.createDirectory(at: directory.appending(path: "catalog/q"), withIntermediateDirectories: true)
        let themes = "[\"conflict\"]"
        try """
        {"questions": [{"id": "story-a", "title": "story-a", "summary": "A story question.", "domain": "behavioural", "difficulty": "medium", "topics": {"primary": "past-work/conflict"}, "knownAs": null, "themes": \(themes)}]}
        """.write(to: directory.appending(path: "catalog/rooms.json"), atomically: true, encoding: .utf8)
        try """
        {"id": "story-a", "title": "story-a", "statement": "Tell me.", "themes": \(themes), "difficulty": "medium", "followUps": [], "rubric": []}
        """.write(to: directory.appending(path: "catalog/q/story-a.json"), atomically: true, encoding: .utf8)
    }

    private func model(_ store: FlakyRoomsStore) -> RoomsModel {
        let source = RoomsCatalog(library: ProblemLibrary(catalogDirectories: [directory.appending(path: "catalog")]))
        return RoomsModel(source: { source }, store: store)
    }

    @Test func aFailedSaveKeepsTheDraftAndTheNextSuccessClearsTheWarning() async throws {
        let store = FlakyRoomsStore()
        let model = model(store)
        await model.openStory("story-a")
        model.drafts["story-a"] = StoryDraft(title: "", situation: "We shipped late.", action: "", result: "")

        store.fails = true
        #expect(!model.saveNewStory(title: "", situation: "We shipped late.", action: "", result: ""), "the page clears the form only on true")
        #expect(model.drafts["story-a"]?.situation == "We shipped late.")
        #expect(model.problem != nil)

        store.fails = false
        #expect(model.saveNewStory(title: "", situation: "We shipped late.", action: "", result: ""))
        #expect(model.problem == nil, "a later success takes the warning away")
        #expect(model.drafts["story-a"] == nil)
    }

    @Test func anEditWaitsUntilItIsSavedAndAFailureSaysSo() async throws {
        let store = FlakyRoomsStore()
        let model = model(store)
        await model.openStory("story-a")
        model.saveNewStory(title: "Mine", situation: "One", action: "", result: "")
        var changed = try #require(model.attached.first)
        changed.situation = "Two"
        model.edits[changed.id] = changed

        store.fails = true
        #expect(!model.update(changed))
        #expect(model.edits[changed.id]?.situation == "Two", "still there to try again")
        #expect(model.attached.first?.situation == "One")

        store.fails = false
        #expect(model.update(changed))
        #expect(model.edits[changed.id] == nil && model.problem == nil)
        #expect(model.attached.first?.situation == "Two")
    }
}

extension StorySaveTests {
    @Test func aMarkThatCantBeSavedSaysSoAndKeepsTheOldOne() throws {
        let store = FlakyRoomsStore()
        let model = model(store)
        #expect(model.mark(.knew, card: "card-one"))
        store.fails = true
        #expect(!model.mark(.not, card: "card-one"))
        #expect(model.problem?.hasPrefix("Could not save that") == true, "not the sentence about reading saved data")
        #expect(model.marks["card-one"]?.mark == .knew)
    }

    @Test func aStoryPageForACatalogNotOpenedYetSaysTheQuestionIsMissing() async {
        let model = RoomsModel(source: { nil }, store: FlakyRoomsStore())
        await model.openStory("story-a")
        #expect(model.story == nil && model.missingStory == "story-a")
    }
}

@MainActor
@Suite("Leaving a room, and the sign-in sheet's window")
struct LeavingAndSignInTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    @Test("The saved session's page opens at once, and a session that isn't there falls back", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func afterARoom() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.lists)
        var fellBack = 0
        app.showAfterRoom(sessionID: "2026-no-such-session") { fellBack += 1 }
        #expect(app.section == .history && app.historyPath.last == "2026-no-such-session", "no wait for the disk: the old page never shows")
        #expect(fellBack == 0)
        try await eventually { fellBack == 1 }
        #expect(app.historyPath.isEmpty, "reading the list again drops it")

        fellBack = 0
        app.showAfterRoom(sessionID: nil) { fellBack += 1 }
        #expect(fellBack == 1, "nothing saved: straight to where the room came from")
    }
}
