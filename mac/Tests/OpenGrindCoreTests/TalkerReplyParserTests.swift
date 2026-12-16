import Testing
@testable import OpenGrindCore

@Suite struct TalkerReplyParserTests {
    func parse(_ deltas: [String]) -> [TalkerReplyParser.Output] {
        var p = TalkerReplyParser()
        return deltas.flatMap { p.feed($0) } + p.finish()
    }

    func parse(_ text: String, pieceSize: Int = 2) -> [TalkerReplyParser.Output] {
        var pieces: [String] = []
        var i = text.startIndex
        while i < text.endIndex {
            let j = text.index(i, offsetBy: pieceSize, limitedBy: text.endIndex) ?? text.endIndex
            pieces.append(String(text[i..<j]))
            i = j
        }
        return parse(pieces)
    }

    @Test func leadingTagThenSentences() {
        #expect(parse("[TO_CODING] Sounds good. Go ahead and code it.") ==
                [.tag(.toCoding), .sentence("Sounds good."), .sentence("Go ahead and code it.")])
    }

    @Test func waitAlone() {
        #expect(parse("[WAIT]") == [.tag(.wait)])
        #expect(parse(["  [WA", "IT]"]) == [.tag(.wait)])
    }

    @Test(arguments: ControlTag.allCases)
    func everyTagIsRecognisedSplitAcrossDeltas(tag: ControlTag) {
        #expect(parse(tag.literal + " Okay.", pieceSize: 1) == [.tag(tag), .sentence("Okay.")])
    }

    /// Only a tag at the very start is the reply's tag; a late one is a stray: reported for
    /// the log, never spoken, never acted on.
    @Test func lateTagIsAStrayAndNeverSpoken() {
        #expect(parse("Okay, go ahead. [TO_CODING]") == [.sentence("Okay, go ahead."), .strayTag("[TO_CODING]")])
        #expect(parse("[TO_CODING] [WAIT] Go ahead.") == [.tag(.toCoding), .strayTag("[WAIT]"), .sentence("Go ahead.")])
    }

    /// The 27-tag reply from the first local simulation, shortened.
    @Test func degenerateReplyKeepsItsSentencesAndLosesEveryTag() {
        let waits = Array(repeating: "[WAIT]", count: 25).joined(separator: " ")
        let reply = "Okay. What happens if no combination adds up? You return -1. [TO_CODING] Go ahead and write the code. "
            + waits + " [TO_CODING]"
        for pieceSize in [1, 3, 50] {
            let out = parse(reply, pieceSize: pieceSize)
            #expect(!out.contains { if case .tag = $0 { true } else { false } }, "nothing at the start, so nothing honoured")
            #expect(out.filter { if case .strayTag = $0 { true } else { false } }.count == 27)
            let spoken = out.compactMap { if case .sentence(let s) = $0 { s } else { nil } }
            #expect(spoken == ["Okay.", "What happens if no combination adds up?", "You return -1.", "Go ahead and write the code."])
        }
    }

    @Test(arguments: [
        ("[to coding] Okay.", ControlTag.toCoding), ("[TO-FOLLOW-UPS] Okay.", .toFollowUps), ("[Wait]", .wait),
        ("[ END ] Okay.", .end), ("[To_Wrap_Up] Okay.", .toWrapUp), ("[NEED THINKER]", .needThinker),
        ("[WAIT — they're still thinking]", .wait), ("[[WAIT]]", .wait),
    ])
    func misspelledLeadingTagsAreHonoured(reply: String, tag: ControlTag) {
        let out = parse(reply)
        #expect(out.first == .tag(tag))
        #expect(!out.contains { if case .sentence(let s) = $0 { s.contains("[") || s.contains("]") } else { false } })
    }

    @Test func tagsGluedToWordsAreStrays() {
        #expect(parse("Okay.[WAIT]") == [.sentence("Okay."), .strayTag("[WAIT]")])
        #expect(parse("Sounds good[END] Thanks.") == [.sentence("Sounds good"), .strayTag("[END]"), .sentence("Thanks.")])
    }

    /// 18 Nov: a talker wrote `[END]` after its goodbye seven times running. It is the one tag
    /// read from later in the reply, with its words kept.
    @Test func anEndAfterTheGoodbyeIsReadNotRemoved() {
        for pieceSize in [1, 3, 50] {
            #expect(parse("Thanks for taking the time today. Good luck. [END]", pieceSize: pieceSize)
                    == [.sentence("Thanks for taking the time today."), .sentence("Good luck."), .lateEnd("[END]")])
            #expect(parse("Thanks, you too. Good luck.\n\n[END]", pieceSize: pieceSize)
                    == [.sentence("Thanks, you too."), .sentence("Good luck."), .lateEnd("[END]")])
            #expect(parse("Thanks, Sam. It is O(k log k). [END] Good luck.", pieceSize: pieceSize)
                    == [.sentence("Thanks, Sam."), .sentence("It is O(k log k)."), .lateEnd("[END]"), .sentence("Good luck.")])
        }
        #expect(parse("Okay, bye [end] and thanks.") == [.sentence("Okay, bye"), .lateEnd("[end]"), .sentence("and thanks.")])
    }

    @Test func onlyAnEndIsReadFromLaterInTheReply() {
        #expect(parse("Okay. [TO_WRAPUP] Any questions?") == [.sentence("Okay."), .strayTag("[TO_WRAPUP]"), .sentence("Any questions?")])
        #expect(parse("Okay. [ENDING] Bye.") == [.sentence("Okay."), .strayTag("[ENDING]"), .sentence("Bye.")])
        #expect(parse("[WAIT] Okay. [END]") == [.tag(.wait), .sentence("Okay."), .lateEnd("[END]")])
    }

    @Test func aStrayMarkupTagIsNeverSpokenHoweverItIsSplit() {
        for pieceSize in [1, 2, 3, 5, 50] {
            #expect(parse("It finds nothing. An empty list.</you>", pieceSize: pieceSize)
                    == [.sentence("It finds nothing."), .sentence("An empty list."), .strayTag("</you>")])
            #expect(parse("How many stops?</think> Next one.", pieceSize: pieceSize)
                    == [.sentence("How many stops?"), .strayTag("</think>"), .sentence("Next one.")])
            #expect(parse("<think>[WAIT]", pieceSize: pieceSize) == [.strayTag("<think>"), .tag(.wait)], "the control tag still opens the reply")
            #expect(parse("The </think> car stops.", pieceSize: pieceSize) == [.strayTag("</think>"), .sentence("The car stops.")])
            #expect(parse("The car stops.</thi", pieceSize: pieceSize) == [.sentence("The car stops."), .strayTag("</thi")], "cut by the token limit")
            #expect(parse("The car stops.</teacher_note>", pieceSize: pieceSize) == [.sentence("The car stops."), .strayTag("</teacher_note>")])
        }
    }

    @Test func comparisonsGenericsAndCodeAreNoMarkup() {
        for text in ["Is a < b here?", "So a<b and c>d hold.", "Use a Map<K, V> here.", "A List<user> holds them.", "Close it with </div> there.",
                     "Type `</think>` or `<user>` there.", "Is i <n at the end?", "It is x <", "Wrap it in <button> first."] {
            for pieceSize in [1, 2, 50] { #expect(parse(text, pieceSize: pieceSize) == [.sentence(text)], "\(text)") }
        }
        #expect(parse("Look. [BOARD note \"a < b\"] Here.") == [.sentence("Look."), .board("BOARD note \"a < b\"", at: 0), .sentence("Here.")])
    }

    @Test func codeIndexingIsNeverATag() {
        #expect(parse("What is in nums[end] there?") == [.sentence("What is in nums[end] there?")])
        #expect(parse("Why dp[MAX_N] and not dp[n]?") == [.sentence("Why dp[MAX_N] and not dp[n]?")])
        #expect(parse("Try [4, 6] with 7.") == [.sentence("Try [4, 6] with 7.")])
    }

    @Test func labelsAndCapitalsInBracketsAreStrays() {
        #expect(parse("[NOTE: ask about k] What about k?") == [.strayTag("[NOTE: ask about k]"), .sentence("What about k?")])
        #expect(parse("Okay. [PHASE: CODING] Go ahead.") == [.sentence("Okay."), .strayTag("[PHASE: CODING]"), .sentence("Go ahead.")])
    }

    @Test func aTagCutOffByTheTokenLimitIsDropped() {
        #expect(parse("Go ahead. [TO_COD") == [.sentence("Go ahead."), .strayTag("[TO_COD")])
        #expect(parse("Try [1, 2") == [.sentence("Try [1, 2")])
    }

    @Test func stageDirectionsAreDropped() {
        #expect(parse("[laughs] Fair enough. What next?") == [.sentence("Fair enough."), .sentence("What next?")])
    }

    @Test func indexingAndListsAreNotTags() {
        #expect(parse("Look at nums[i] there.") == [.sentence("Look at nums[i] there.")])
        #expect(parse("Try [1, 2, 3] as input.") == [.sentence("Try [1, 2, 3] as input.")])
    }

    @Test func codeFencesAreDropped() {
        let reply = "Here's a thought.\n```python\nfor i in range(n):\n    pass\n```\nWhat would that do?"
        #expect(parse(reply, pieceSize: 3) == [.sentence("Here's a thought."), .sentence("What would that do?")])
    }

    @Test func inlineBackticksPassThroughForTheFilter() {
        #expect(parse("What does `seen` hold?") == [.sentence("What does `seen` hold?")])
    }

    @Test func unknownCapitalsBracketIsAStrayNotSpeech() {
        #expect(parse("[NOT_A_TAG] fine.") == [.strayTag("[NOT_A_TAG]"), .sentence("fine.")])
    }

    /// A model's note to itself can run to a sentence; it is never spoken, however it streams.
    @Test func longLabelsAndTagWordGroupsAreStrays() {
        let note = "[NOTE: the candidate hasn't described an approach yet, so don't move on]"
        for pieceSize in [1, 4, 100] {
            #expect(parse("Okay. " + note + " How would you start?", pieceSize: pieceSize)
                    == [.sentence("Okay."), .strayTag(note), .sentence("How would you start?")])
        }
        #expect(parse("Okay. [wait, they're still going] Go on.") ==
                [.sentence("Okay."), .strayTag("[wait, they're still going]"), .sentence("Go on.")])
        #expect(parse("[to coding now] Go ahead.") == [.strayTag("[to coding now]"), .sentence("Go ahead.")],
                "not an exact tag, so not honoured even at the start")
        #expect(parse("Go ahead. [NOTE: they have the right idea and the clock is fine") ==
                [.sentence("Go ahead."), .strayTag("[NOTE: they have the right idea and the clock is fine")],
                "cut off by the token limit")
    }

    @Test func ordinaryBracketsStillPassThrough() {
        #expect(parse("Compare [left, right] with [0, n).") == [.sentence("Compare [left, right] with [0, n).")])
        #expect(parse("What does dp[amount - coin] hold?") == [.sentence("What does dp[amount - coin] hold?")])
    }

    @Test func looseTagNamesMatchOnLettersOnly() {
        #expect(ControlTag(loose: "to_follow_ups") == .toFollowUps)
        #expect(ControlTag(loose: "Need-Thinker") == .needThinker)
        #expect(ControlTag(loose: "waits") == nil)
        #expect(ControlTag(loose: "pause") == nil)
    }

    // MARK: The step tag

    @Test func aStepTagOpeningTheReplyIsReadWithItsNumber() {
        #expect(parse("[STEP 4] Now the cache. It sits in front.", pieceSize: 1)
                == [.step(4), .sentence("Now the cache."), .sentence("It sits in front.")])
        #expect(parse("  [step: 12] Recap time.") == [.step(12), .sentence("Recap time.")])
        #expect(parse(["[ST", "EP 3", "] Go."]) == [.step(3), .sentence("Go.")])
    }

    @Test func boardTagsMayComeBeforeTheStepTag() {
        let out = parse("[BOARD show diagram] [STEP 2] Here is the picture.")
        #expect(out.contains(.step(2)) && out.contains(.sentence("Here is the picture.")))
        #expect(out.firstIndex(of: .step(2))! < out.firstIndex(of: .sentence("Here is the picture."))!)
    }

    @Test func aStepTagLateInTheFirstSentenceStillOpensItsStep() {
        #expect(parse("Okay. [STEP 2] Next part.") == [.sentence("Okay."), .step(2), .sentence("Next part.")])
        #expect(parse("Now one request through every box. [step 9] It starts at the edge.", pieceSize: 1)
                == [.sentence("Now one request through every box."), .step(9), .sentence("It starts at the edge.")])
        #expect(parse("Now the cache [STEP 3] in front.") == [.sentence("Now the cache"), .step(3), .sentence("in front.")])
    }

    @Test func aStepTagAfterAFinishedSentenceFurtherOnOpensItsStep() {
        #expect(parse("Okay. Right. [STEP 2] Next part.")
                == [.sentence("Okay."), .sentence("Right."), .step(2), .sentence("Next part.")])
        #expect(parse("Yes. It stays exact. Come back later. [STEP 6] [BOARD show merge] Two lists here.", pieceSize: 1)
                .filter { if case .board = $0 { false } else { true } }
                == [.sentence("Yes."), .sentence("It stays exact."), .sentence("Come back later."), .step(6), .sentence("Two lists here.")])
    }

    @Test func aStepTagInsideALaterSentenceOrASecondOneIsAStrayAndNeverSpoken() {
        let inside = parse("Okay. Right. Now [STEP 2] the next part.")
        #expect(inside.contains(.strayTag("[STEP 2]")) && !inside.contains(.step(2)))
        #expect(parse("[STEP 1] [STEP 2] Go.") == [.step(1), .strayTag("[STEP 2]"), .sentence("Go.")])
        #expect(parse("[STEP 1] Go. [STEP 2] On.") == [.step(1), .sentence("Go."), .strayTag("[STEP 2]"), .sentence("On.")])
    }

    @Test func aStepTagCanSitBesideAControlTag() {
        #expect(parse("[STEP 5] [WAIT]") == [.step(5), .tag(.wait)])
        #expect(parse("[STEP 5]") == [.step(5)])
    }

    @Test func aStepWithoutANumberIsNoStep() {
        #expect(TalkerReplyParser.stepNumber("STEP") == nil)
        #expect(TalkerReplyParser.stepNumber("STEP four") == nil)
        #expect(TalkerReplyParser.stepNumber("steps 2") == nil)
        #expect(TalkerReplyParser.stepNumber("Step #7") == 7)
    }
}
