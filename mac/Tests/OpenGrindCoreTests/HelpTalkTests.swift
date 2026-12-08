import Foundation
import Testing
@testable import OpenGrindCore

/// Help on a card and on a story: talk only, on prompts of their own, and only as help.
@Suite struct HelpTalkTests {
    static let card = ProblemDossier.talk(
        id: "card-x", title: "Stack versus queue", difficulty: .easy, statement: "How do a stack and a queue differ?",
        notes: .card(answer: "A stack takes the newest first; a queue the oldest.", points: ["Last in, first out", "First in, first out"]))
    static let story = ProblemDossier.talk(
        id: "story-x", title: "A hard call", difficulty: .medium, statement: "Tell me about a hard call you made.",
        notes: .story(followUps: [.init(ask: "What did you weigh?", listenFor: "Real trade-offs.")],
                      rubric: [.init(skill: "Ownership", strong: "Says what they decided.", weak: "Blames others.")]))

    static func config(_ dossier: ProblemDossier, seed: HelpSeed, purpose: SessionPurpose = .help) -> InterviewConfig {
        var config = InterviewConfig(dossier: dossier, mode: .text, purpose: purpose)
        config.help = seed
        return config
    }

    @Test func aCardsPromptsTeachFromWhatTheyKnowAndKeepTheAnswerHidden() throws {
        let config = Self.config(Self.card, seed: HelpSeed(code: "", talk: .init(lastMark: "Partly", timesMarked: 2)))
        #expect(Self.card.format == .card && Self.card.isTalk)
        let teacher = try TalkerPrompt(config: config).systemPrompt
        #expect(teacher.contains("# Helping with a card") && teacher.contains("then ask what they already know about it"))
        #expect(teacher.contains("never read it out") && teacher.contains("The card's answer is still hidden."))
        #expect(teacher.contains("marked this card 2 times, last as \"Partly\"."))
        #expect(teacher.contains("A stack takes the newest first") && teacher.contains("- Last in, first out"))
        #expect(!teacher.contains("editor") && !teacher.contains("[BOARD") && !teacher.contains("[TO_CODING]"))
        #expect(PromptLibrary.placeholders(in: teacher).isEmpty)
        let mentor = try ThinkerSession(config: config).systemPrompt
        #expect(mentor.contains("# A card") && mentor.contains("a later help session on this question"))
        #expect(PromptLibrary.placeholders(in: mentor).isEmpty)
    }

    /// The story's prompts forbid writing their story or inventing any of it (we do not write sample stories).
    @Test func aStorysPromptsForbidWritingTheirStory() throws {
        let text = TalkNotes.storyText(title: "", situation: "Our release slipped.", action: "", result: "")
        let config = Self.config(Self.story, seed: HelpSeed(code: text, talk: .init(storyAttached: false)))
        let teacher = try TalkerPrompt(config: config).systemPrompt
        #expect(teacher.contains("Never invent any part of it"))
        #expect(teacher.contains("Never write it for them, not a sentence and not a draft to copy, even when they ask."))
        #expect(teacher.contains("a nearby one of their own, never one of yours."))
        #expect(teacher.contains("What did you weigh? Listen for: Real trade-offs.") && teacher.contains("- Ownership. Strong:"))
        #expect(teacher.contains("No saved story is on this question yet"))
        let mentor = try ThinkerSession(config: config).systemPrompt
        #expect(mentor.contains("Neither of you ever invents any part of their story or writes it for them"))
        #expect(mentor.contains("Ready lines ask; they never supply."))
    }

    @Test func cardsAndStoriesHaveHelpOnly() {
        for dossier in [Self.card, Self.story] {
            for purpose in [SessionPurpose.learn, .interview] {
                #expect(throws: TalkIsHelpOnly.self) { try TalkerPrompt(config: Self.config(dossier, seed: HelpSeed(code: ""), purpose: purpose)) }
                #expect(throws: TalkIsHelpOnly.self) { try ThinkerSession(config: Self.config(dossier, seed: HelpSeed(code: ""), purpose: purpose)) }
            }
        }
    }

    @Test func aStoryIsFedAsItsLabelledFields() {
        #expect(TalkNotes.storyText(title: " ", situation: "", action: " ", result: "") == "")
        #expect(TalkNotes.storyText(title: "Slip", situation: "A", action: "", result: "C")
            == "Name: Slip\n\nWhat was happening:\nA\n\nWhat you did:\n(empty)\n\nWhat came of it:\nC")
    }

    @Test func theLiveStateShowsTheStoryAndNoCode() {
        var state = TalkerTurnState(elapsed: 60, totalDuration: 600, phase: .coding, phaseElapsed: 10, phaseBudget: 0, language: .python,
                                    code: "What was happening:\nA")
        state.format = .story
        state.untimed = true
        let story = state.render()
        #expect(story.contains("Their story as it stands, field by field:\nWhat was happening:\nA") && story.contains("Stage: help"))
        state.format = .card
        state.code = ""
        let card = state.render()
        #expect(card.contains("a card is answered aloud") && !card.contains("Code: the editor is empty."))
    }

    @Test func theCardsRevealIsItsSolution() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, purpose: .help, dossier: Self.card, help: HelpSeed(code: ""))
        await h.engine.start()
        #expect(await h.engine.solutionLine == "The card's answer: hidden. Don't read it out; Reveal shows it.")
        await h.engine.solutionShown()
        #expect(await h.engine.solutionLine?.hasPrefix("The card's answer: they have revealed it.") == true)
    }

    /// A card or a story has no work to wait for: when they are done with the teacher, closing is accepted at any stage, where a
    /// lesson's bare `[END]` is refused until follow-ups or a stop phrase. A lesson's own rules are unchanged.
    @Test func aTalkSessionClosesWhenTheyAreDone() {
        let guards = PhaseGuards(settings: PhaseGuardSettings())
        func facts(_ phase: Phase, talkOnly: Bool) -> PhaseFacts {
            PhaseFacts(phase: phase, elapsed: 300, total: 2700, phaseStartedAt: 200, plan: TimePlan.standard45.scaled(to: 45),
                       timeLimits: TimeLimitSettings().scaled(toMinutes: 45), untimed: true, talkOnly: talkOnly)
        }
        for phase in [Phase.clarify, .approach, .coding] {
            #expect(guards.verdict(for: .end, facts(phase, talkOnly: true)) == .accept)
            #expect(guards.verdict(for: .toWrapUp, facts(phase, talkOnly: true)) == .accept)
            #expect(guards.verdict(for: .end, facts(phase, talkOnly: false)) != .accept, "a lesson still holds its [END] back")
        }
        #expect(guards.verdict(for: .toWrapUp, facts(.wrapUp, talkOnly: true)) == .ignore)
        #expect(guards.verdict(for: .end, facts(.intro, talkOnly: true)) == .refuse(PhaseGuards.stillOpening))
    }

    /// Every kind of help shows the teacher one exact reply for letting them go, and the engine ends the session after its
    /// sentence is said (the old wording had them move to wrap-up first, and simulated teachers left out the [END]).
    @Test(arguments: ["coding", "build", "hld", "card", "story"])
    func theWrapUpFormInEveryHelpPromptEndsTheSessionAfterItsSentence(kind: String) async throws {
        let dossier: ProblemDossier
        let help: HelpSeed
        var starter = ""
        switch kind {
        case "coding": dossier = Fixtures.dossier; help = HelpTests.seed(); starter = Fixtures.pythonStarter
        case "build": dossier = HelpBuildTests.dossier(); help = HelpBuildTests.seed(.init(format: .implementation, stage: "empty"))
        case "hld": dossier = Fixtures.designDossier; help = HelpDesignTests.seed(drawn: true)
        case "card": dossier = Self.card; help = HelpSeed(code: "")
        default: dossier = Self.story; help = HelpSeed(code: "")
        }
        var config = InterviewConfig(dossier: dossier, mode: .text, purpose: .help)
        config.help = help
        let teacher = try TalkerPrompt(config: config).systemPrompt
        // The reply as the prompt shows it: the quoted example that starts with the tag.
        let start = try #require(teacher.range(of: "\"[END] "))
        let reply = String(teacher[teacher.index(after: start.lowerBound)...].prefix { $0 != "\"" })
        #expect(reply == "[END] Sounds good, it's yours again.")
        let said = String(reply.dropFirst("[END] ".count))

        let h = try Harness(mode: .text, starterCode: starter, talkerFallback: { _ in .text("[WAIT]") }, purpose: .help, dossier: dossier, help: help)
        await h.engine.start()
        try await eventually("the first request") { !h.talkerRequests.isEmpty }
        h.talker.enqueue(reply)
        await h.engine.candidateTyped("I'll take it from here.")
        try await eventually("the session ends") { await h.engine.ended }
        #expect(await h.snapshot().endReason == .completed)
        #expect(await interviewerLines(h).last == said, "the sentence is said, and the tag is not")
    }

    @Test func theTeacherIsToldHowToClose() throws {
        for dossier in [Self.card, Self.story] {
            let teacher = try TalkerPrompt(config: Self.config(dossier, seed: HelpSeed(code: ""))).systemPrompt
            #expect(teacher.contains("[END]: the session ends after this line") && teacher.contains("Your whole reply is the tag [END]"))
        }
    }

    @Test func helpClosesAtAnyStageWhenAskedToLeave() {
        let guards = PhaseGuards(settings: PhaseGuardSettings())
        func facts(_ phase: Phase, helping: Bool, designing: Bool) -> PhaseFacts {
            PhaseFacts(phase: phase, elapsed: 300, total: 2700, phaseStartedAt: 200, plan: TimePlan.standard45.scaled(to: 45),
                       timeLimits: TimeLimitSettings().scaled(toMinutes: 45), untimed: true, helping: helping, designing: designing)
        }
        for designing in [false, true] {
            for phase in [Phase.clarify, .approach, .coding, .testing] {
                #expect(guards.verdict(for: .end, facts(phase, helping: true, designing: designing)) == .accept)
                #expect(guards.verdict(for: .end, facts(phase, helping: false, designing: designing)) != .accept, "a lesson holds [END] back")
            }
            #expect(guards.verdict(for: .end, facts(.intro, helping: true, designing: designing)) == .refuse(PhaseGuards.stillOpening))
        }
    }
}
