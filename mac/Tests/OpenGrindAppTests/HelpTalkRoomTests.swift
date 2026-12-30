import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Help on a card and on a story: the page joins through the same seam, makes no attempt, and gets the
/// page back as help left it.
@MainActor
@Suite("Help on a card or a story")
struct HelpTalkRoomTests {
    static let card = Card(
        id: "card-tcp-versus-udp", title: "TCP versus UDP", statement: "How do TCP and UDP differ?",
        answer: "TCP is a reliable ordered stream; UDP sends datagrams with no such promise.",
        points: ["TCP retransmits and orders", "UDP has no connection"], theme: "networking", difficulty: .easy)
    static let question = StoryQuestion(
        id: "story-a-hard-call", title: "A hard call", statement: "Tell me about a hard call you made.", themes: ["judgement"],
        followUps: [.init(ask: "What did you weigh?", listenFor: "Real trade-offs.")],
        rubric: [.init(skill: "Ownership", strong: "Says what they decided.", weak: "Blames others.")], difficulty: .medium)

    /// A scripted teacher that only listens, and a thinker that writes a bare notebook: every request is kept.
    static func models() -> (ChatModels, talker: ScriptedChatModel, thinker: ScriptedChatModel) {
        let talker = ScriptedChatModel(script: .handler { _, _ in .init("Okay.") }, providerName: "test-talker")
        let thinker = ScriptedChatModel(script: .handler { _, _ in .init("{\"summary\": \"listening\"}") }, providerName: "test-thinker")
        let report = ScriptedChatModel(script: .handler { _, _ in .init("{}") }, providerName: "test-report")
        return (ChatModels(talker: talker, thinker: thinker, report: report), talker, thinker)
    }

    /// The help room the sheet's Start would make, over a card or a story.
    static func helpRoom(over attempt: any HelpedAttempt, app: AppModel, store: SessionStore, models: ChatModels) async throws -> InterviewModel {
        let dossier = try #require(attempt.helpDossier)
        var setup = InterviewSetup(problem: dossier, language: .python, mode: .text, kind: .help)
        setup.help = await attempt.helpSeed(earlier: [], past: [])
        // The thinker waits 20 s after an edit by default; a short wait keeps "the edit reaches the thinker" from depending on
        // whether the thinker's first run (a second after the start) came before or after the test's edit.
        var engine = EngineSettings()
        engine.thinkerSchedule.codeChangeDebounce = 0.3
        let session = InterviewSession(setup: setup, settings: OpenGrindSettings(),
                                       services: SessionServices(models: .provided(models), runner: RecordingRunner(), store: store,
                                                                 baseEngineSettings: engine))
        await session.prepare()
        try await session.start()
        let room = InterviewModel(session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true,
                                  store: store, joining: (attempt, attempt.helpHandover))
        room.codeReadTimeout = hangLimit
        app.enterHelp(room, over: attempt)
        return room
    }

    /// The card's answer stays hidden in the help room until its own Reveal, which the teacher hears of; the mark stays theirs.
    @Test(.timeLimit(.minutes(10)))
    func aCardsAnswerStaysHiddenUntilRevealAndItsMarkIsUntouched() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url.appending(path: "sessions"))
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let marked = Date(timeIntervalSince1970: 1_000_000)
        #expect(app.rooms.mark(.partly, card: Self.card.id, at: marked))
        let before = app.rooms.marks[Self.card.id]

        let help = CardHelp(card: Self.card, revealed: false, app: app)
        let seed = await help.helpSeed(earlier: [], past: [])
        #expect(!seed.solutionShown && seed.code.isEmpty)
        #expect(seed.talk == HelpSeed.TalkAttempt(lastMark: "Partly", timesMarked: 1, markedAt: marked))
        let (models, talker, _) = Self.models()
        let room = try await Self.helpRoom(over: help, app: app, store: store, models: models)
        guard case .card(let shown)? = room.talk else { Issue.record("the room shows no card"); return }
        #expect(shown === help && !help.isRevealed, "hidden in the help room")
        try await eventually("the teacher's first request") { !talker.requests.isEmpty }
        let prompt = try #require(talker.requests.first?.system.first?.text)
        #expect(prompt.contains("The card's answer is still hidden.") && prompt.contains("last as \"Partly\""))
        #expect(prompt.contains("### The model answer (hidden from them until they reveal it)"))

        help.reveal()
        #expect(help.isRevealed && app.cardRevealedInHelp == Self.card.id, "the panel opens it revealed when help leaves")
        await app.turnOffHelp()
        #expect(app.interview == nil && app.attemptUnderHelp == nil)
        #expect(app.rooms.marks[Self.card.id] == before, "help never marks the card")
        #expect(help.acceptsHelp)
        // Kept for next time, as kind help, with no row of its own.
        let saved = store.history()
        #expect(saved.count == 1 && saved.first?.isHelp == true && saved.first?.hasOwnRow == false)
    }

    /// A card not revealed in help comes back hidden.
    @Test func aCardNotRevealedComesBackHidden() async {
        let app = RoomFixtures.app(root: TemporaryDirectory().url, questionsOnDisk: false)
        let help = CardHelp(card: Self.card, revealed: false, app: app)
        await help.helpEnded(HelpHandback())
        #expect(app.cardRevealedInHelp == nil)
        let panel = CardPanelModel()
        #expect(!panel.isRevealed)
    }

    /// The story's own fields are written in the help room; each change reaches the engine as code does in a coding room, and the
    /// page keeps it as its draft.
    @Test(.timeLimit(.minutes(10)))
    func storyFieldEditsReachTheEngine() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url.appending(path: "sessions"))
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let help = StoryHelp(question: Self.question, rooms: app.rooms, app: app)
        help.situation = "Our release slipped a week."
        let seed = await help.helpSeed(earlier: [], past: [])
        #expect(seed.code.contains("What was happening:\nOur release slipped a week.") && seed.talk?.storyAttached == false)

        let (models, talker, thinker) = Self.models()
        let room = try await Self.helpRoom(over: help, app: app, store: store, models: models)
        guard case .story? = room.talk else { Issue.record("the room shows no story"); return }
        help.action = "I cut the import feature."
        #expect(app.rooms.drafts[Self.question.id]?.action == "I cut the import feature.", "the page keeps it as its draft")
        // The second mentor reads the change, as it reads a code change.
        let edited = "What you did:\nI cut the import feature."
        try await eventually { thinker.requests.contains { $0.messages.contains { $0.text.contains(edited) } } }
        // And the teacher's next turn has it in its live state.
        await room.session.send("Is that enough?")
        try await eventually { talker.requests.last?.messages.last?.text.contains(edited) == true }
        await app.turnOffHelp()
        #expect(help.fed == nil, "nothing is fed once help is off")
    }

    /// The page's bare keys stay off behind the start sheet, and Start on a sheet whose card has gone refuses instead of opening a
    /// session of its own.
    @Test func theStartSheetHoldsThePageAndRefusesWithoutItsCard() async {
        let app = RoomFixtures.app(root: TemporaryDirectory().url, questionsOnDisk: false)
        let entry = CatalogEntry(id: Self.card.id, title: Self.card.title, difficulty: .easy, topics: [])
        var help: CardHelp? = CardHelp(card: Self.card, revealed: false, app: app)
        #expect(!app.isSheetUp)
        let sheet = SetupModel(app: app, entry: entry, isRandom: false, help: help)
        app.helpStart = sheet
        #expect(app.isSheetUp, "Space, Return and Escape are not the card page's while the sheet is up")
        help = nil
        #expect(sheet.helpFor == nil && sheet.isHelp, "the card is gone, and the sheet still knows it was for help")
        await sheet.start()
        guard case .failed = sheet.stage else { Issue.record("Start went on without its card"); return }
        #expect(app.interview == nil)
        await app.closeHelpStart()
        #expect(!app.isSheetUp)
    }

    /// A card revealed in help comes back revealed once the panel opens it; opening nothing, or a card that isn't there, keeps it.
    @Test func aCardRevealedInHelpIsKeptUntilItsPanelOpensIt() {
        let app = RoomFixtures.app(root: TemporaryDirectory().url, questionsOnDisk: false)
        app.cardRevealedInHelp = Self.card.id
        #expect(!app.takeCardRevealedInHelp(opening: nil, exists: false) && app.cardRevealedInHelp == Self.card.id)
        #expect(!app.takeCardRevealedInHelp(opening: Self.card.id, exists: false) && app.cardRevealedInHelp == Self.card.id)
        #expect(app.takeCardRevealedInHelp(opening: Self.card.id, exists: true))
        #expect(app.cardRevealedInHelp == nil && !app.takeCardRevealedInHelp(opening: Self.card.id, exists: true), "used once")
    }
}
