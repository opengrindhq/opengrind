import Foundation
import Testing
@testable import OpenGrindCore

/// The phase guards as a pure value. A 45-minute
/// interview on the standard plan: intro 2, clarify 4, approach 9, coding 18, testing 6,
/// follow-ups 4, wrap-up 2 minutes.
@Suite struct PhaseGuardsTests {
    let guards = PhaseGuards(settings: PhaseGuardSettings())

    /// By default the run, if any, is of the code in the editor, and a phase from testing on has
    /// had one candidate turn in testing.
    func facts(
        _ phase: Phase, at minute: Double, phaseStartedAt start: Double? = nil, minutes total: Double = 45,
        words: Int = 0, lines: Int = 0, run: RunResult? = nil, runIsOfCurrentCode: Bool = true, saidDone: Bool = false,
        testingTurns: Int? = nil, askedToStop: Bool = false
    ) -> PhaseFacts {
        PhaseFacts(
            phase: phase, elapsed: minute * 60, total: total * 60, phaseStartedAt: (start ?? minute) * 60,
            plan: TimePlan.standard45.scaled(to: total), timeLimits: TimeLimitSettings().scaled(toMinutes: total),
            approachWords: words, codeLinesWritten: lines, lastRun: run,
            lastRunIsOfCurrentCode: run != nil && runIsOfCurrentCode, saidDone: saidDone,
            testingTurns: testingTurns ?? (phase >= .testing ? 1 : 0), askedToStop: askedToStop)
    }

    func refused(_ v: PhaseVerdict) -> Bool { if case .refuse = v { true } else { false } }

    // MARK: [TO_CODING]

    @Test func codingNeedsAnApproachOrCode() {
        #expect(refused(guards.verdict(for: .toCoding, facts(.clarify, at: 3, words: 9))))
        #expect(guards.verdict(for: .toCoding, facts(.clarify, at: 3, words: 15)) == .accept)
        #expect(guards.verdict(for: .toCoding, facts(.approach, at: 7, lines: 2)) == .accept, "they're already coding")
        #expect(refused(guards.verdict(for: .toCoding, facts(.approach, at: 7, lines: 1))))
        // The engine's own directives ask for the move: approach over budget, or the time warning.
        #expect(guards.verdict(for: .toCoding, facts(.approach, at: 16, phaseStartedAt: 6)) == .accept)
        #expect(refused(guards.verdict(for: .toCoding, facts(.approach, at: 14, phaseStartedAt: 6))))
        #expect(guards.verdict(for: .toCoding, facts(.approach, at: 35)) == .accept, "10 minutes left")
    }

    @Test func approachWordsAreStatementsNotQuestionsOrAcknowledgements() {
        #expect(PhaseGuards.statementWords("Can the list be empty? Can k be zero?") == 0)
        #expect(PhaseGuards.statementWords("Okay, got it, thanks.") == 0)
        #expect(PhaseGuards.statementWords("Okay. I'd keep a set of seen values.") == 7)
        #expect(PhaseGuards.statementWords("so i would sort it first") == 6, "a partial without punctuation counts")
        #expect(PhaseGuards.statementWords("Could I sort it? Then scan from both ends.") == 9, "a proposal, then a statement")
    }

    /// The review's case: a greeting and "let me read it" came to 16 words, and `[TO_CODING]`
    /// was accepted at 0:00 on them.
    @Test func smallTalkIsNotAnApproach() {
        #expect(PhaseGuards.statementWords(
            "Thanks, nice to meet you too. Okay, let me read through the problem statement carefully first.") == 0)
        let withNames = PhaseGuards(settings: PhaseGuardSettings(), names: ["Sam", "Alex Kim"])
        #expect(withNames.statementWords("Hi Sam, I'm Alex, good to meet you. Give me a second to read it.") == 0)
        #expect(PhaseGuards.statementWords("Hi Sam.") == 2, "names are small talk only when the engine supplies them")
        #expect(PhaseGuards.statementWords("Sounds good, I'm ready to get started. Let me think about it for a minute.") == 0)
        #expect(PhaseGuards.statementWords("Okay, let me think. I'd start from the left.") == 5, "the approach still counts")
        // Saying there is an idea, or no more questions, isn't one either.
        #expect(PhaseGuards.statementWords("No, I don't have any more questions. I think I have an idea.") == 0)
        #expect(PhaseGuards.statementWords("Alright, I think I have a plan.") == 0)
    }

    /// The review's other case: an approach asked as a question counted nothing, so a good
    /// talker's "[TO_CODING] Yes, that works" was refused with a reason the transcript contradicted.
    @Test func aProposalAskedAsAQuestionCounts() {
        let proposal = "Could I keep a set of the values I've seen and, for each new value, check whether x minus k "
            + "or x plus k is already in it? That would be linear, right?"
        #expect(PhaseGuards.statementWords(proposal) >= PhaseGuardSettings().minApproachWords)
        #expect(PhaseGuards.statementWords("That would be linear, right?") == 4, "the statement in a tag question")
        #expect(PhaseGuards.statementWords("What if I sort it and use two pointers?") == 9)
        // Clarifying questions in the same form, and asking to start, are not an approach.
        #expect(PhaseGuards.statementWords("Can I assume the input fits in memory?") == 0)
        #expect(PhaseGuards.statementWords("Can we have duplicates in the list?") == 0)
        #expect(PhaseGuards.statementWords("Should I return false for an empty list?") == 0)
        #expect(PhaseGuards.statementWords("Can I start coding?") == 0)
        #expect(PhaseGuards.statementWords("Can I modify the input array?") == 0)
        #expect(PhaseGuards.statementWords("Could I use a hash set here?") == 7, "a proposal")
        #expect(PhaseGuards.statementWords("Is that right?") == 0, "a question, not a tag")
    }

    @Test func aRefusedCodingMoveIsWordedSoItCantContradictTheTranscript() {
        #expect(guards.verdict(for: .toCoding, facts(.clarify, at: 3)) == .refuse("the approach hasn't been talked through yet"))
        #expect(guards.note(facts(.clarify, at: 3)) == "Not yet: [TO_CODING]. The approach hasn't been talked through "
                + "yet: ask how they'd solve it, or probe the idea they have. It's accepted once they've described it "
                + "or started writing code.")
    }

    // MARK: [TO_TESTING]

    @Test func testingNeedsCode() {
        #expect(refused(guards.verdict(for: .toTesting, facts(.coding, at: 20, phaseStartedAt: 15))))
        #expect(guards.verdict(for: .toTesting, facts(.coding, at: 20, phaseStartedAt: 15, lines: 1)) == .accept)
        #expect(guards.verdict(for: .toTesting, facts(.coding, at: 34, phaseStartedAt: 15)) == .accept, "coding over budget")
    }

    // MARK: [TO_FOLLOWUPS]

    @Test func followUpsWaitForWorkingCodeOrTheClock() {
        let failing = Fixtures.passingRun   // 1 of 2
        // Follow-ups open by the clock at 45 − (4 + 2) − ½ (18 + 6) = 27 minutes.
        #expect(guards.followUpsOpenAt(facts(.testing, at: 0)) == 27 * 60)
        let early = guards.verdict(for: .toFollowUps, facts(.testing, at: 15, lines: 6, run: failing))
        #expect(early == .refuse("30:00 are left and their last run passed 1 of 2 tests"))
        #expect(guards.verdict(for: .toFollowUps, facts(.testing, at: 27, lines: 6, run: failing)) == .accept)
        #expect(guards.verdict(for: .toFollowUps, facts(.testing, at: 15, lines: 6, run: Fixtures.allPassRun)) == .accept)
        #expect(guards.verdict(for: .toFollowUps, facts(.coding, at: 12, lines: 6, run: Fixtures.allPassRun)) == .accept,
                "every test passing skips testing")
        #expect(refused(guards.verdict(for: .toFollowUps, facts(.testing, at: 15, lines: 6))))
    }

    /// The task's exception: they said they're done and testing has been visited. "Done" stands
    /// in for a run, so it can't overrule a run of the same code that failed.
    @Test func doneOpensFollowUpsOnceTestingHasHadATurn() {
        let failing = Fixtures.passingRun   // 1 of 2
        #expect(guards.verdict(for: .toFollowUps, facts(.testing, at: 15, lines: 6, saidDone: true)) == .accept,
                "traced by hand, never run")
        #expect(guards.verdict(for: .toFollowUps, facts(.testing, at: 15, lines: 6, run: failing, runIsOfCurrentCode: false,
                                                         saidDone: true)) == .accept, "fixed since the failing run")
        let broken = RunResult(status: .unavailable, language: .python, cases: [], message: "no runner", wallTimeMs: 1)
        #expect(guards.verdict(for: .toFollowUps, facts(.testing, at: 15, lines: 6, run: broken, saidDone: true)) == .accept,
                "a runner failure says nothing about the code")
        #expect(refused(guards.verdict(for: .toFollowUps, facts(.testing, at: 15, lines: 6, run: failing, saidDone: true))),
                "their current code fails a test")
        #expect(refused(guards.verdict(for: .toFollowUps, facts(.coding, at: 15, lines: 6, saidDone: true))),
                "said in coding: it starts testing, it doesn't skip it")
        #expect(refused(guards.verdict(for: .toFollowUps, facts(.testing, at: 15, lines: 6, saidDone: true, testingTurns: 0))),
                "testing hasn't had a turn yet")
        #expect(guards.note(facts(.testing, at: 15, lines: 6, run: failing, saidDone: true))?
            .contains("once they say they're done (unless a run of their current code fails)") == true)
    }

    @Test func aRunWithNoCasesProvesNothing() {
        let empty = RunResult(status: .passed, language: .python, cases: [], wallTimeMs: 1)
        #expect(!empty.passedEveryTest)
        #expect(Fixtures.allPassRun.passedEveryTest && !Fixtures.passingRun.passedEveryTest)
    }

    // MARK: [TO_WRAPUP] and [END]

    @Test func anEarlyFinisherGetsFollowUpsUntilTwoThirdsOfTheInterview() {
        // Follow-ups from minute 12: closing opens at max(12 + 4, ⅔ × 45 = 30) = 30.
        #expect(guards.closeOpensAt(facts(.followUps, at: 12)) == 30 * 60)
        #expect(refused(guards.verdict(for: .toWrapUp, facts(.followUps, at: 20, phaseStartedAt: 12))))
        #expect(refused(guards.verdict(for: .end, facts(.followUps, at: 20, phaseStartedAt: 12))))
        #expect(guards.verdict(for: .toWrapUp, facts(.followUps, at: 30, phaseStartedAt: 12)) == .accept)
        #expect(guards.verdict(for: .end, facts(.followUps, at: 30, phaseStartedAt: 12)) == .accept)
        // A late start still gets the follow-up budget, but never past the planned window.
        #expect(guards.closeOpensAt(facts(.followUps, at: 34)) == 38 * 60)
        #expect(guards.closeOpensAt(facts(.followUps, at: 37)) == 39 * 60)
    }

    @Test func closingIsAllowedOnTheScheduleOrWhenTheyAskToStop() {
        #expect(guards.verdict(for: .toWrapUp, facts(.testing, at: 39, lines: 6)) == .accept, "6 minutes left")
        #expect(refused(guards.verdict(for: .toWrapUp, facts(.testing, at: 38, lines: 6))))
        #expect(guards.verdict(for: .toWrapUp, facts(.testing, at: 20, lines: 6, askedToStop: true)) == .accept)
        #expect(guards.verdict(for: .end, facts(.coding, at: 20, askedToStop: true)) == .accept)
        #expect(guards.verdict(for: .toWrapUp, facts(.clarify, at: 5, askedToStop: true)) == .accept,
                "asking to stop overrides 'coding can't be skipped'")
        #expect(refused(guards.verdict(for: .end, facts(.testing, at: 39, lines: 6))), "[END] waits for follow-ups")
        #expect(guards.verdict(for: .end, facts(.wrapUp, at: 20)) == .accept)
        #expect(guards.verdict(for: .end, facts(.coding, at: 43.5)) == .accept, "inside the wrap-up budget")
    }

    @Test func theRulesScaleWithTheInterview() {
        // 30 minutes: coding 12, testing 4, follow-ups 2:40, wrap-up 1:20.
        let f = facts(.testing, at: 0, minutes: 30)
        #expect(abs(guards.followUpsOpenAt(f) - (30 - 4 - 8) * 60) < 1e-6)
        #expect(abs(guards.closeOpensAt(facts(.followUps, at: 8, minutes: 30)) - 20 * 60) < 1e-6)
    }

    // MARK: Structure

    @Test func movesThatAreNotMovesAreIgnored() {
        #expect(guards.verdict(for: .toCoding, facts(.testing, at: 30)) == .ignore, "backwards")
        #expect(guards.verdict(for: .toTesting, facts(.testing, at: 30)) == .ignore, "already there")
        #expect(guards.verdict(for: .wait, facts(.intro, at: 0)) == .ignore)
        #expect(guards.verdict(for: .wait, facts(.coding, at: 20)) == .ignore)
    }

    /// The 18 Nov trial: the greeting opened with [TO_CODING], then "No. Intro phase: stay in intro.", and the
    /// correction was spoken. A move or [END] during the intro is refused, so the reply is dropped and asked again.
    @Test func aMoveOpeningTheGreetingIsRefused() {
        #expect(guards.verdict(for: .toCoding, facts(.intro, at: 0, words: 50)) == .refuse(PhaseGuards.stillOpening))
        #expect(guards.verdict(for: .end, facts(.intro, at: 0)) == .refuse(PhaseGuards.stillOpening))
    }

    /// The simulation of 30 Oct: the candidate wrote and ran a passing solution at 3:11 while
    /// still talking it through, and "[TO_TESTING]" was refused four times with "they haven't
    /// written the code yet".
    @Test func codeWrittenDuringTheApproachCanBeTestedWithoutACodingPhase() {
        let passing = Fixtures.allPassRun
        #expect(guards.verdict(for: .toTesting, facts(.approach, at: 4, lines: 6, run: passing)) == .accept)
        #expect(guards.verdict(for: .toFollowUps, facts(.approach, at: 4, lines: 6, run: passing)) == .accept)
        #expect(refused(guards.verdict(for: .toTesting, facts(.approach, at: 4, lines: 1))))
    }

    @Test func turnedOffOnlyTheStructuralRulesRemain() {
        var settings = PhaseGuardSettings()
        settings.enabled = false
        let off = PhaseGuards(settings: settings)
        #expect(off.verdict(for: .toCoding, facts(.clarify, at: 1)) == .accept)
        #expect(off.verdict(for: .toFollowUps, facts(.coding, at: 3)) == .accept)
        #expect(refused(off.verdict(for: .toFollowUps, facts(.clarify, at: 3))), "coding still can't be skipped")
        #expect(refused(off.verdict(for: .toTesting, facts(.approach, at: 3, lines: 1))))
        #expect(off.verdict(for: .toTesting, facts(.approach, at: 3, lines: 6)) == .accept,
                "code written while talking it through is coding done early")
        #expect(refused(off.verdict(for: .end, facts(.clarify, at: 3, askedToStop: true))))
        #expect(off.verdict(for: .end, facts(.followUps, at: 5)) == .accept)
        #expect(off.effectiveBudget(facts(.followUps, at: 12)) == 4 * 60)
        #expect(off.note(facts(.followUps, at: 12)) == nil)
    }

    // MARK: Budgets and notes

    @Test func budgetsStretchWhileTheMoveOnWouldBeRefused() {
        // Follow-ups from minute 12 run to minute 30, not 16: no "over budget" before closing is allowed.
        #expect(guards.effectiveBudget(facts(.followUps, at: 13, phaseStartedAt: 12)) == 18 * 60)
        // Testing from minute 10 with a failing run: until follow-ups open at 27.
        let failing = facts(.testing, at: 11, phaseStartedAt: 10, lines: 6, run: Fixtures.passingRun)
        #expect(guards.effectiveBudget(failing) == 17 * 60)
        // Once every test passes, testing is back to its own 6 minutes.
        let passing = facts(.testing, at: 11, phaseStartedAt: 10, lines: 6, run: Fixtures.allPassRun)
        #expect(guards.effectiveBudget(passing) == 6 * 60)
        #expect(guards.effectiveBudget(facts(.coding, at: 11, phaseStartedAt: 10)) == 18 * 60)
    }

    @Test func notesSayWhichMoveIsntAvailableYet() {
        #expect(guards.note(facts(.approach, at: 7))?.hasPrefix("Not yet: [TO_CODING].") == true)
        #expect(guards.note(facts(.approach, at: 7, words: 20)) == nil)
        #expect(guards.note(facts(.coding, at: 12)) == "Not yet: [TO_TESTING]. There's no code in the editor yet.")
        let testing = guards.note(facts(.testing, at: 15, lines: 6, run: Fixtures.passingRun))
        #expect(testing?.contains("Their last run passed 1 of 2 tests") == true)
        #expect(testing?.contains("from 27:00") == true)
        #expect(guards.note(facts(.followUps, at: 13, phaseStartedAt: 12))?.contains("Accepted from 30:00") == true)
        #expect(guards.note(facts(.wrapUp, at: 43)) == nil)
    }

    // MARK: The candidate's words

    @Test func doneAndStopPhrasesAreSpecific() {
        #expect(guards.saysDone("Okay, I think I'm done."))
        #expect(guards.saysDone("I think that works now"))
        #expect(guards.saysDone("I'm done, I think it works."))
        #expect(guards.saysDone("Okay, I'm done coding, does that look okay to you?"), "the question is the last clause")
        #expect(!guards.saysDone("I'm not sure this is right"))
        #expect(guards.asksToStop("Sorry, can we stop for today? I have to leave."))
        #expect(guards.asksToStop("I’d like to stop the interview, please"))
        #expect(guards.asksToStop("I'm sorry, something came up and I have to leave. Can we end the interview?"))
        #expect(guards.asksToStop("Can we end the interview here, if that's okay?"))
        #expect(guards.asksToStop("I have to leave now if that's alright with you."))
        #expect(guards.asksToStop("Okay, can we wrap up the interview?"))
        #expect(guards.asksToStop("Sorry, I have to go right now."))
        #expect(guards.saysDone("Okay, I'm done here."))
        #expect(!guards.asksToStop("Okay, let's wrap up."), "it can close a trace as easily as the interview")
        #expect(!guards.asksToStop("I need to go over the array twice"))
        #expect(!guards.asksToStop("the loop should stop when they meet"))
    }

    /// The review's cases: substring matching took ordinary algorithm talk for a request to
    /// stop, which lets a weak talker's `[END]` through in coding at minute 0.
    @Test(arguments: [
        "I want to stop when the two pointers cross.",
        "I've got to go through every coin once.",
        "Then I have to drop the leftmost element from the window.",
        "I'd like to stop the loop early when the sum goes over.",
        "Once we find a pair, can we stop here?",
        "Can we stop here? The rest of the trace is the same.",
        "When the window is empty I have to leave the loop.",
        "At that point I have to go back to the left pointer.",
        // "Right" and "here" aren't trailing fillers: these move a pointer and point at the code.
        "Now I have to go right.",
        "So I have to go here.",
    ])
    func algorithmTalkIsNotAStopRequest(text: String) {
        #expect(!guards.asksToStop(text))
    }

    /// The review's case: "that should work" inside a trace set a sticky "done".
    @Test(arguments: [
        "For the first example that should work, but the hidden case fails, let me look.",
        "I think it works, but let me check the empty case.",
        "I'm done. Actually, wait, k can be zero.",
        "It works if k is positive.",
        "I'm not sure that should work.",
        "I think it works?",
        "That works.",
        "Once the set has it, it works.",
    ])
    func doneMustBeSaidAsAClaim(text: String) {
        #expect(!guards.saysDone(text))
    }
}
