import Testing
@testable import OpenGrindCore

@Suite struct OutputFilterTests {
    let filter = OutputFilter(dossier: Fixtures.dossier)
    let approach = OutputFilter.Context(phase: .approach)

    func clean(_ s: String, _ context: OutputFilter.Context? = nil) -> String? {
        if case .keep(let t) = filter.clean(s, context: context ?? approach) { return t }
        return nil
    }

    // MARK: Formatting

    @Test func stripsMarkdownAndBullets() {
        #expect(clean("**Okay**, what's the _complexity_?") == "Okay, what's the complexity?")
        #expect(clean("- Check the empty case.") == "Check the empty case.")
        #expect(clean("2) Then run it.") == "Then run it.")
        #expect(clean("## Next step") == "Next step")
        #expect(clean("Look at `seen` on line 4.") == "Look at seen on line 4.")
        #expect(clean("See [the docs](https://example.com) later.") == "See the docs later.")
    }

    @Test func stripsMarkupButNotComparisons() {
        #expect(clean("That is the hot key.</br>") == "That is the hot key.")
        #expect(clean("One shard<br/>holds it, <b>not</b> two.") == "One shard holds it, not two.")
        #expect(clean("Is a < b when b > a?") == "Is a < b when b > a?")
    }

    @Test func keepsCodeLikeTextIntact() {
        #expect(clean("What is nums[left] when left is 0?") == "What is nums[left] when left is 0?")
        #expect(clean("What does max_profit hold?") == "What does max_profit hold?")
        #expect(clean("Is it n * m in the worst case?") == "Is it n * m in the worst case?")
    }

    @Test func dropsStageDirectionsAndEmoji() {
        #expect(clean("[laughs] Fair enough.") == "Fair enough.")
        #expect(clean("[Sam, still on the interview] Thanks.") == "Thanks.")
        #expect(clean("[Here, the read-only checks are done for now; no further tool work.] Okay.") == "Okay.", "a bracketed aside")
        #expect(clean("[Hysteresis fits, but where does it leave the posts?] Say it goes big.") == "Say it goes big.")
        #expect(clean("Return [apple, banana, cherry, date] sorted.") == "Return [apple, banana, cherry, date] sorted.",
                "a list in brackets stays")
        #expect(clean("Nice try 😀") == "Nice try")
    }

    @Test func dropsEmptySentences() {
        #expect(filter.clean("  ** ", context: approach) == .drop(.empty))
        #expect(filter.clean("...", context: approach) == .drop(.empty))
    }

    // MARK: Praise

    @Test(arguments: ["Great question!", "Excellent.", "Awesome!", "That's a great question.", "Perfect.", "Nice job!"])
    func dropsBarePraise(line: String) {
        #expect(filter.clean(line, context: approach) == .drop(.praise))
    }

    @Test func removesLeadingPraiseAndKeepsTheRest() {
        #expect(clean("Great question, the list is never empty.") == "The list is never empty.")
        #expect(clean("Excellent, and what's the space cost?") == "And what's the space cost?")
        #expect(clean("That's an excellent point, but what about duplicates?") == "But what about duplicates?")
    }

    @Test func absolutelyBecomesYes() {
        #expect(clean("Absolutely!") == "Yes.")
        #expect(clean("Absolutely, it can be negative.") == "Yes, it can be negative.")
    }

    @Test func dropsEmbeddedPraise() {
        #expect(filter.clean("You've done an excellent job so far.", context: approach) == .drop(.praise))
        #expect(filter.clean("I love how you handled that.", context: approach) == .drop(.praise))
    }

    @Test func plainAcknowledgementsSurvive() {
        for line in ["Okay.", "Right.", "Mm-hm.", "Got it.", "Great, go ahead and code it.", "Good. What next?",
                     "Is it a perfect binary tree?", "Are you absolutely sure about the bound?"] {
            #expect(clean(line) == line)
        }
    }

    // MARK: Character and internals

    @Test(arguments: ["As an AI, I can't say.", "I'm an AI interviewer.", "I'm just a language model.",
                      "My notebook says you're close.", "The dossier lists two approaches.",
                      "That's next on the playbook.", "You're on level two of the hint ladder."])
    func dropsCharacterBreaksAndInternalTerms(line: String) {
        let verdict = filter.clean(line, context: approach)
        #expect(verdict == .drop(.aiIdentity) || verdict == .drop(.internalTerm))
    }

    // MARK: Talking about the candidate instead of to them

    /// The raw reply of the first recorded interview (Claude Haiku talker), all of which was spoken.
    static let plannedReply = "The candidate stopped partway through the 1, 5, 3, 6 example, so the next thing to do is help them finish the trade-by-trade sum, not judge it. Ask what total they get from those two trades and whether one trade can earn that much.\n\nAsk: Okay. What total do you get from those two trades, and can a single trade earn that much on 1, 5, 3, 6?"
    static let plannedLine = "Okay. What total do you get from those two trades, and can a single trade earn that much on 1, 5, 3, 6?"

    @Test func planningBeforeASpeechLabelIsNotSaid() {
        let testing = OutputFilter.Context(phase: .testing)
        #expect(filter.filter(Self.plannedReply, context: testing) == Self.plannedLine)
        // Streamed sentence by sentence, the narration and the instruction are dropped the same way.
        var segmenter = SentenceSegmenter()
        var s = filter.session(context: testing)
        for sentence in segmenter.feed(Self.plannedReply) + segmenter.finish() { _ = s.process(sentence) }
        #expect(s.kept.joined(separator: " ") == Self.plannedLine)
        #expect(s.dropped == [.narration, .narration])
    }

    @Test func onlyTheTextAfterTheLastLabelIsSaid() {
        #expect(clean("Interviewer: What's the time complexity?") == "What's the time complexity?")
        #expect(clean("Answer: yes, it can be negative.") == "Yes, it can be negative.")
        #expect(clean("Beat to say: the live day slides.") == "The live day slides.", "a story lesson's own note label")
        #expect(filter.filter("Say: Take your time.\nAsk: What would you check first?", context: approach) == "What would you check first?")
    }

    @Test(arguments: ["The candidate seems stuck on the trace.", "Let the candidate's loop finish.", "Help them finish the sum.",
                      "Ask them to trace the second example.", "Ask what total they get from those two trades.",
                      "So the next thing to do is a hint about the order.", "Remind her that the list can be empty.",
                      "They misread one thing: watching twice counts as two views."])
    func dropsNarrationAndInstructions(line: String) {
        #expect(filter.clean(line, context: approach) == .drop(.narration))
    }

    /// The interviewer says "you" to the candidate; "they" and imperatives are fine with it, and
    /// "them" is often values.
    @Test func linesToTheCandidateStay() {
        for line in ["Ask yourself what happens when the array is empty.", "Tell me what they add up to.",
                     "Many candidates forget the empty case.", "Push them onto the heap first.", "Let's see what they sum to.",
                     "What's the next thing you'd do?", "Help me understand why that works.", "Can you ask what they mean by k?",
                     "They want yesterday's top 100, midnight to midnight."] {
            #expect(clean(line) == line, "\(line)")
        }
    }

    @Test func aSentenceAboutTheHiddenNotesIsDropped() {
        #expect(filter.clean("The notes don't set a minimum watch time.", context: approach) == .drop(.internalTerm))
        #expect(clean("I'll put that in the notes column.") != nil)
    }

    @Test func aReplyToTheirTurnDropsTheyOpeningAboutThem() {
        var replying = approach
        replying.lastCandidateTurn = "We're almost out of time, so I'll stop there."
        #expect(filter.clean("They're stopping, and they want the viral part to write down.", context: replying) == .drop(.narration))
        #expect(clean("They want yesterday's top 100, midnight to midnight.") != nil, "a lesson's own stretch tells a story's people")
        #expect(clean("They want you to keep a running count.", replying) != nil, "said to them")
    }

    @Test func narrationAloneFallsBack() {
        var s = filter.session(context: approach)
        _ = s.process("The candidate is still thinking.")
        #expect(s.finish() == "What would you try next?")
    }

    @Test("A lesson's reply filtered to nothing falls back to a teacher's line, never the interview's")
    func aLessonFallsBackToATeachersLine() {
        var context = approach
        context.phase = .clarify
        context.teaching = true
        var s = filter.session(context: context)
        _ = s.process("The candidate is still thinking.")
        let line = s.finish()
        #expect(line.map(OutputFilter.lessonFallbackLines.contains) == true)
        #expect(line != "Any other questions before you start?")
    }

    // MARK: Leaks

    @Test func neverRevealPhrasesUnlockAtTheirHintLevel() {
        let line = "Could you keep the values in a hash set?"
        #expect(OutputFilter(dossier: Fixtures.dossier).lockedPhrases.first { $0.phrase == "hash set" }?.unlockLevel == 2)
        #expect(filter.clean(line, context: OutputFilter.Context(phase: .approach, hintLevelReached: 1)) == .drop(.leak))
        #expect(clean(line, OutputFilter.Context(phase: .approach, hintLevelReached: 2)) == line)
    }

    @Test func phraseInNoHintStaysLockedUntilTheCandidateSaysIt() {
        let line = "Look up the partner value."
        #expect(filter.clean(line, context: OutputFilter.Context(phase: .coding, hintLevelReached: 3)) == .drop(.leak))
        let said = OutputFilter.Context(phase: .coding, hintLevelReached: 0, candidateText: "maybe I find the partner-value directly")
        #expect(clean(line, said) == line)
    }

    @Test func leakMatchingIgnoresHyphensCaseAndPlurals() {
        #expect(filter.clean("Two Hash-Sets would work.", context: approach) == .drop(.leak))
        #expect(filter.leaks("Use hash sets.", context: approach))
        #expect(!filter.leaks("Use a rehash setting.", context: approach))
    }

    @Test func wrapUpLiftsTheLock() {
        #expect(clean("The trick was a hash set.", OutputFilter.Context(phase: .wrapUp)) == "The trick was a hash set.")
    }

    // MARK: Leaks: how a phrase is read (LeakWords)

    /// A filter over the given phrases, each unlocked by no hint.
    func locking(_ phrases: [String]) -> OutputFilter { OutputFilter(neverReveal: phrases, hints: []) }

    /// The voice says `MinPriorityQueue` as "min priority queue"; the check used to read it as one word.
    @Test func identifiersAreReadAsTheVoiceSaysThem() {
        let f = locking(["priority queue", "min-heap"])
        #expect(f.leaks("JavaScript has MinPriorityQueue preloaded.", context: approach))
        #expect(f.leaks("You could use a MinHeap there.", context: approach))
        #expect(f.leaks("In C++ that's a priority_queue.", context: approach))
        // The candidate's identifiers count as their words.
        let typed = OutputFilter.Context(phase: .coding, candidateText: "PriorityQueue<Integer> minHeap = new PriorityQueue<>();")
        #expect(!f.leaks("So the priority queue holds k values, a min-heap.", context: typed))
    }

    /// Coin Change locked "dynamic programming" and "shortest path" while "DP", "memoize" and
    /// "BFS" got through (review finding coin-change-dp-memo-bfs-unlocked).
    @Test func abbreviationsAndSpellingsMeetTheirPhrase() {
        let f = locking(["dynamic programming", "breadth first", "memoize", "prefix max"])
        for line in ["This looks like a DP problem.", "What about BFS over the amounts?",
                     "Have you thought about a breadth-first search?", "Could you memoise the remainders?",
                     "What about memoization?", "Try memoizing it.", "Keep a memo of each amount.",
                     "Could you precompute the prefix maxima?", "Build a prefix maximum array."] {
            #expect(f.leaks(line, context: approach), "\(line)")
        }
        // The candidate's short form unlocks the long one, and their `dp` array counts.
        #expect(!f.leaks("Dynamic programming works.", context: OutputFilter.Context(phase: .approach, candidateText: "I'd use DP")))
        #expect(!f.leaks("What does dp of i hold?", context: OutputFilter.Context(phase: .coding, candidateText: "dp = [0] * (amount + 1)")))
    }

    /// The loop-order insight in its usual spoken forms (review finding cc2-loop-order-not-blocked).
    @Test func inflectionsAndDeterminersDontHideAPhrase() {
        let f = locking(["pointer at each end", "order of the loops", "swap the loops", "one coin at a time"])
        for line in ["Put pointers at each end.", "Does the order of your loops matter?", "What about the order of loops?",
                     "What happens if you're swapping the loops?", "Have you tried swapping your loops?",
                     "Settle 1 coin at a time."] {
            #expect(f.leaks(line, context: approach), "\(line)")
        }
    }

    /// Ordinary words stay sayable: matching is on whole words, so a phrase never matches the
    /// start of a longer word, and folding never joins two everyday words.
    @Test func ordinaryWordsStillPass() {
        let f = locking(["top k", "min-heap", "dynamic programming", "hash set", "memoize", "order of the loops"])
        for line in ["Is the top key unique?", "What's the minimum here?", "Use a rehash setting.", "What does memory cost?",
                     "Is it dynamic?", "The program never stops.", "Which heap would you use?", "Is the order of the values fixed?",
                     "Walk me through your loop.", "What's the top of the stack?", "Okay, what's the time complexity?"] {
            #expect(!f.leaks(line, context: approach), "\(line)")
        }
    }

    @Test func foldingMeetsAtOneBase() {
        #expect(LeakWords.of("memoize memoise memoised memoizing memoization memoisation memos") == Array(repeating: "memoiz", count: 7))
        #expect(LeakWords.of("swap swaps swapped swapping") == Array(repeating: "swap", count: 4))
        #expect(LeakWords.of("move moves moved moving") == Array(repeating: "mov", count: 4))
        #expect(LeakWords.of("query queries") == ["query", "query"])
        #expect(LeakWords.of("Kadane's maxes") == ["kadan", "maximum"])
        #expect(LeakWords.of("string thing need class plus axis") == ["string", "thing", "need", "class", "plus", "axis"])
        #expect(LeakWords.of("k-th largest") == ["k", "th", "largest"])
    }

    // MARK: Leaks: the candidate's code

    /// The untouched starter isn't something the candidate said (agent note 2a): a ListNode
    /// starter's "Definition for singly-linked list." unlocked "linked list".
    @Test func starterLinesAreNotTheCandidatesWords() {
        let starter = "# Definition for singly-linked list.\n# class ListNode:\n#     def __init__(self, val=0, next=None):\n\ndef reverse_list(head):\n    pass\n"
        let code = starter.replacingOccurrences(of: "    pass\n", with: "    # walk the linked list once\n    prev = None\n")
        let own = OutputFilter.ownCode(code, starter: starter)
        #expect(own == "# walk the linked list once\nprev = None")
        // With an empty starter every line is theirs: no line is read as a comment in any language.
        #expect(OutputFilter.ownCode(code, starter: "").split(separator: "\n").count == 6)
        let f = locking(["linked list"])
        #expect(!f.leaks("A linked list?", context: OutputFilter.Context(phase: .coding, candidateText: starter)))
        #expect(f.leaks("A linked list?", context: OutputFilter.Context(phase: .coding, candidateText: OutputFilter.ownCode(starter, starter: starter))))
        #expect(!f.leaks("A linked list?", context: OutputFilter.Context(phase: .coding, candidateText: OutputFilter.ownCode(starter, starter: ""))))
    }

    // MARK: Session: caps and fallback

    @Test func capsSentencesAndWords() {
        var s = filter.session(context: approach)
        #expect(s.process("One.") == "One.")
        #expect(s.process("Two.") == "Two.")
        #expect(s.process("Three.") == "Three.")
        #expect(s.process("Four.") == nil)
        #expect(s.dropped == [.lengthCap])
    }

    @Test func aStepOpeningIsAStretchOfItsOwnUnderTheLongCaps() {
        var s = filter.session(context: approach)
        for line in ["One.", "Two.", "Three."] { #expect(s.process(line) == line) }
        #expect(s.process("Four.") == nil)
        s.startStretch(longCaps: true)
        for line in ["Five.", "Six.", "Seven.", "Eight."] { #expect(s.process(line) == line, "the new step's frame and board") }
        #expect(s.dropped == [.lengthCap])
    }

    @Test func wordCapDropsTheSentenceThatWouldExceedIt() {
        var s = filter.session(context: approach)
        let forty = Array(repeating: "word", count: 40).joined(separator: " ") + "."
        #expect(s.process(forty) != nil)
        #expect(s.process(forty) == nil)
        #expect(s.process("Short.") == nil)
    }

    @Test func aSocraticReplyIsCutAtFourSentencesAndKeepsItsClosingQuestion() {
        var settings = OutputFilter.Settings(maxSentences: 4, maxWords: 60)
        settings.keepsClosingQuestion = true
        var s = OutputFilter(dossier: Fixtures.dossier, settings: settings).session(context: approach)
        for sentence in ["One.", "Two.", "Three.", "Four."] { #expect(s.process(sentence) == sentence) }
        #expect(s.process("Five.") == nil, "an explanation past the cut")
        #expect(s.process("Say a node dies.") == nil, "held for the question")
        #expect(s.process("So which one fits here?") == "Say a node dies. So which one fits here?",
                "its question is still asked, with the sentence just before it that sets it up")
        #expect(s.process("Six?") == nil, "and nothing after it")
        var words = OutputFilter(dossier: Fixtures.dossier, settings: settings).session(context: approach)
        let forty = Array(repeating: "word", count: 40).joined(separator: " ") + "."
        #expect(words.process(forty) != nil && words.process(forty) == nil)
        #expect(words.process("What would you keep?") != nil, "past the word cut too")
        var long = OutputFilter(dossier: Fixtures.dossier, settings: settings).session(context: approach)
        for sentence in ["One.", "Two.", "Three.", "Four."] { _ = long.process(sentence) }
        #expect(long.process(Array(repeating: "word", count: 26).joined(separator: " ") + "?") == nil, "a long question is no closing one")
        var plain = filter.session(context: approach)
        for sentence in ["One.", "Two.", "Three."] { _ = plain.process(sentence) }
        #expect(plain.process("Which?") == nil, "off, a question past the cap goes like any sentence")
    }

    @Test func firstSentenceSurvivesTheWordCap() {
        var s = filter.session(context: approach)
        let long = Array(repeating: "word", count: 80).joined(separator: " ") + "."
        #expect(s.process(long) != nil)
    }

    @Test func introAllowsALongerTurn() {
        var s = filter.session(context: OutputFilter.Context(phase: .intro))
        for i in 1...6 { #expect(s.process("Sentence \(i).") != nil) }
    }

    @Test func anOpeningWithCapsOfItsOwnKeepsThem() {
        var settings = EngineSettings()
        settings.adaptForLearning()
        settings.adaptForSteps()
        var s = OutputFilter(dossier: Fixtures.dossier, settings: settings.outputFilter).session(context: OutputFilter.Context(phase: .intro))
        s.startStretch(longCaps: true)
        for i in 1...10 { #expect(s.process("Sentence \(i).") != nil, "the whole question, past the long form's five") }
        #expect(s.process("Eleven.") == nil)
        var later = OutputFilter(dossier: Fixtures.dossier, settings: settings.outputFilter).session(context: approach)
        later.startStretch(longCaps: true)
        for i in 1...5 { _ = later.process("Sentence \(i).") }
        #expect(later.process("Six.") == nil, "a step's opening keeps the long form")
    }

    @Test func fallbackWhenEverythingWasFilteredOut() {
        var s = filter.session(context: approach)
        _ = s.process("Great question!")
        _ = s.process("Use a hash set.")
        #expect(s.finish() == "What would you try next?")
        #expect(s.kept == ["What would you try next?"])
    }

    @Test func noFallbackForAnEmptyReply() {
        var s = filter.session(context: approach)
        #expect(s.finish() == nil)
    }

    @Test func wholeReplyFilter() {
        let reply = "Great question! The list is never empty. As an AI I know the answer. What would you check first?"
        #expect(filter.filter(reply, context: approach) == "The list is never empty. What would you check first?")
    }

    // MARK: A Codebase voice keeps its hands off

    /// A small model told the candidate what to run, what to open and what to take next, said its own doubt aloud, and once said the
    /// candidate's answer back as its own line, in the simulated Codebase interviews of 19 Nov. The prompt forbids all of it.
    func codebase(turn: String = "") -> (OutputFilter, OutputFilter.Context) {
        var settings = OutputFilter.Settings()
        settings.holdsHands = true
        var context = OutputFilter.Context(phase: .coding)
        context.lastCandidateTurn = turn
        return (OutputFilter(dossier: Fixtures.dossier, settings: settings), context)
    }

    @Test func aCodebaseVoiceDropsWhatTellsThemWhatToDo() {
        let (f, c) = codebase()
        for told in [
            "Run the examples now and tell me what you expect to see.", "Open sheet.py and point me to the lines.",
            "Okay. Run it and tell me what you expect.", "Go ahead and run it.",
            "Build a single diamond and tell me what it says.", "I'm not sure how that reply fits, so I'll stay out of this part.",
            "Ask a probe you haven't asked yet, then we'll close.",
        ] {
            #expect(f.clean(told, context: c) == .drop(.directing), "\(told)")
        }
    }

    @Test func aCodebaseVoiceDropsAnAnnouncementOfItsNextQuestion() {
        let (f, c) = codebase()
        for told in ["Probe time.", "Okay, probe time.", "Next question.", "One more question.", "Quick question.", "Time for a question.",
                     "Let me ask you something.", "Here's my next question.", "Follow-up time!"] {
            #expect(f.clean(told, context: c) == .drop(.directing), "\(told)")
        }
        for kept in ["Probe time: what grows with n?", "Next question: what happens with a cycle?", "What is the question the cache answers?",
                     "One more thing: does it ever return early?", "Let me ask you about the cache: what does it hold?",
                     "Which question does that test answer?", "Quick check on the cache: what is stored?"] {
            #expect(f.clean(kept, context: c) == .keep(kept), "\(kept)")
        }
    }

    @Test func aCodebaseVoiceKeepsWhatAsks() {
        let (f, c) = codebase()
        for kept in [
            "Running that on the empty list, what would you see?", "Runtime on a big trace: what grows?",
            "Opening that file, what did you notice?", "Run me through what you changed.", "Run through it once for me.",
            "Open-ended question: why?", "Take this case: two spans start together. Which wins?", "Start by telling me what you expect.",
            "Take the next part and have a read.", "The next part is up on your screen. Take a read of it.",
            "Before you run it, walk me through what this does.", "Walk me through what the new set does.", "Have a read of it.",
            "What do you expect the examples to show?", "Talk me through where you are.", "Which lines tell you that?",
        ] {
            #expect(f.clean(kept, context: c) == .keep(kept), "\(kept)")
        }
    }

    @Test func aCodebaseVoiceKeepsTheQuestionAndLosesTheNotesLabel() {
        let (f, c) = codebase()
        #expect(f.clean("Ask about the parser: what happens to a formula with a few thousand open brackets?", context: c)
            == .keep("What happens to a formula with a few thousand open brackets?"))
        #expect(f.clean("Ask me anything you like about the brief.", context: c) == .keep("Ask me anything you like about the brief."))
        #expect(f.clean("Ask about sheet.py: what happens at the edge of a range?", context: c) == .keep("What happens at the edge of a range?"))
        #expect(f.clean("tally.py holds the count. What does it start at?", context: c) == .keep("tally.py holds the count. What does it start at?"),
                "a file name keeps its lower case")
    }

    @Test func aCodebaseVoiceKeepsItsIntro() {
        let (f, _) = codebase()
        let intro = OutputFilter.Context(phase: .intro)
        #expect(f.clean("Take the first part on your screen and have a read.", context: intro) != .drop(.directing))
    }

    @Test func aCodebaseVoiceDropsTheCandidatesTurnSaidBack() {
        let turn = "No, a second call costs the same as the first. Slowest loops over every trace and nothing is cached or kept between calls."
        let (f, c) = codebase(turn: turn)
        #expect(f.clean("The second call costs the same as the first, since nothing is cached between calls.", context: c) == .drop(.directing))
        #expect(f.clean("Which line makes it cost the same as the first?", context: c) != .drop(.directing), "a question is never an echo")
        #expect(f.clean("What would you keep between calls?", context: c) != .drop(.directing))
        let (g, d) = codebase(turn: "Honestly, I haven't tested that. The assistant said the parser recurses once per bracket.")
        #expect(g.clean("Honestly, I haven't tried it.", context: d) == .drop(.directing))
        #expect(g.clean("Okay. The parser is the next part.", context: d) != .drop(.directing), "short and new is kept")
    }

    /// A simulated help session (19 Nov): the teacher said a learner's answer back, in the learner's own voice ("I'd walk the readers
    /// from A1 with a stack..."). Help's teacher may still say "run it", so it has the echo rule alone.
    @Test func aCodebaseHelpTeacherDropsTheLearnersTurnSaidBackButMayTellThemToRun() {
        var settings = OutputFilter.Settings()
        settings.dropsEchoes = true
        var context = OutputFilter.Context(phase: .coding)
        context.lastCandidateTurn = "Answering your question: I'd walk the readers from A1 with a stack and a set of cells already seen. "
            + "B1 and C1 go in first. When I reach D1 through B1, I add it and mark it seen, so C1 leading to D1 again is stopped."
        let f = OutputFilter(dossier: Fixtures.dossier, settings: settings)
        #expect(f.clean("I'd walk the readers from A1 with a stack and a set of cells already seen. B1 and C1 go in first.", context: context)
            == .drop(.directing))
        #expect(f.clean("Run it and tell me which of the four moved.", context: context) != .drop(.directing))
        #expect(f.clean("What does the set do when C1 leads to D1 again?", context: context) != .drop(.directing))
    }

    @Test func otherRoomsKeepTheirImperatives() {
        #expect(clean("Run it and tell me what you see.") == "Run it and tell me what you see.")
    }

    @Test func onlyACodebaseInterviewHoldsItsHands() {
        let codebase = CodebaseInterviewTests.dossier
        #expect(InterviewEngine.holdsHands(InterviewConfig(dossier: codebase, durationMinutes: 60, mode: .text, strictness: .standard)))
        #expect(!InterviewEngine.holdsHands(InterviewConfig(dossier: Fixtures.dossier, durationMinutes: 45, mode: .text, strictness: .standard)),
                "another interview's interviewer may say run it")
        var learn = InterviewConfig(dossier: codebase, durationMinutes: 60, mode: .text, strictness: .standard)
        learn.purpose = .learn
        #expect(!InterviewEngine.holdsHands(learn))
        learn.purpose = .help
        #expect(!InterviewEngine.holdsHands(learn), "Codebase help is not a Codebase interview")
    }
}
