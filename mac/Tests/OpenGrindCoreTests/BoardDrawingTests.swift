import Foundation
import Testing
@testable import OpenGrindCore

// MARK: - The policy

@Suite struct BoardDrawingPolicyTests {
    @Test func strictnessGivesThePolicy() {
        #expect(BoardDrawingPolicy(strictness: .supportive) == .inputsWhenHelpful)
        #expect(BoardDrawingPolicy(strictness: .standard) == .inputsWhenAsked)
        #expect(BoardDrawingPolicy(strictness: .demanding) == .off)
        var config = InterviewConfig(dossier: Fixtures.dossier, strictness: .demanding)
        #expect(config.drawingPolicy == .off)
        config.boardDrawing = .teaching
        #expect(config.drawingPolicy == .teaching)
    }

    @Test func askingForADrawing() {
        for text in ["Could you draw it?", "Can you sketch the tree", "put it on the whiteboard please",
                     "show me on the board", "Can you write it down?", "a diagram would help"] {
            #expect(BoardDrawingPolicy.asksForADrawing(text), "\(text)")
        }
        for text in ["I'd keep a dashboard of counts", "Let me think about it", "The keyboard is fine", "What's the onboarding", "so the sketch is a tiny summary per minute", "But the board says one sketch each, and I don't know what a sketch is", "I'll put that on the board under reports"] {
            #expect(!BoardDrawingPolicy.asksForADrawing(text), "\(text)")
        }
    }
}

// MARK: - Tags in a reply

@Suite struct BoardTagParserTests {
    func parse(_ text: String, pieceSize: Int) -> [TalkerReplyParser.Output] {
        var p = TalkerReplyParser()
        var out: [TalkerReplyParser.Output] = []
        var i = text.startIndex
        while i < text.endIndex {
            let j = text.index(i, offsetBy: pieceSize, limitedBy: text.endIndex) ?? text.endIndex
            out += p.feed(String(text[i..<j]))
            i = j
        }
        return out + p.finish()
    }

    /// The same outputs however the stream is cut.
    func parse(_ text: String) -> [TalkerReplyParser.Output] {
        let all = [1, 2, 3, 7, 50, 1000].map { parse(text, pieceSize: $0) }
        for other in all.dropFirst() { #expect(other == all[0], "pieces change the result for \(text)") }
        return all[0]
    }

    @Test func aTagBetweenSentencesGoesWithTheNextOne() {
        #expect(parse("Okay. [BOARD array 3 1 2] Let's dry run it on this.") ==
                [.sentence("Okay."), .board("BOARD array 3 1 2"), .sentence("Let's dry run it on this.")])
    }

    @Test func aTagInsideASentenceGoesWithIt() {
        #expect(parse("Okay. Try it on [BOARD array 3 1] this array.") ==
                [.sentence("Okay."), .board("BOARD array 3 1", at: 3), .sentence("Try it on this array.")])
        #expect(parse("Try it on this array [BOARD array 3 1].") == [.board("BOARD array 3 1", at: 5), .sentence("Try it on this array.")])
        #expect(parse("Try it on this one: [BOARD array 3 1]") == [.board("BOARD array 3 1", at: 5), .sentence("Try it on this one:")])
    }

    /// A sentence cut at a clause break for length takes only the tags within its own words.
    @Test func aLongSentenceCutForLengthKeepsEachTagWithItsPiece() {
        let first = (1...10).map { "word\($0)" }.joined(separator: " ")
        let second = (11...40).map { "word\($0)" }.joined(separator: " ")
        let out = parse("\(first), \(second.replacingOccurrences(of: "word30", with: "[BOARD point 1] word30")) end.")
        let boards = out.compactMap { if case .board(_, let at) = $0 { at } else { nil } }
        let sentences = out.compactMap { if case .sentence(let s) = $0 { s } else { nil } }
        #expect(sentences.count == 2, "\(sentences)")
        #expect(boards == [19], "word 30 is the 20th of the second piece: 19 words before it")
        #expect(out.firstIndex { if case .board = $0 { true } else { false } } == 1, "it goes out before the second piece")
    }

    @Test func aTagAfterTheLastSentenceComesLast() {
        #expect(parse("Let's dry run it. [BOARD array 3 1]") == [.sentence("Let's dry run it."), .board("BOARD array 3 1")])
    }

    @Test func boardTagsDoNotTakeTheControlTagsPlace() {
        #expect(parse("[BOARD array 3 1] [TO_TESTING] Walk me through this.") ==
                [.tag(.toTesting), .board("BOARD array 3 1"), .sentence("Walk me through this.")])
        #expect(parse("[TO_TESTING] [BOARD array 3 1] [BOARD pointer 0 i] Walk me through this.") ==
                [.tag(.toTesting), .board("BOARD array 3 1"), .board("BOARD pointer 0 i"), .sentence("Walk me through this.")])
    }

    @Test func nestedBracketsAndLowerCase() {
        #expect(parse("[board array [9, 4, 6]] What comes first?") == [.board("board array [9, 4, 6]"), .sentence("What comes first?")])
        #expect(parse("Check nums[BOARD pointer 1 i] here.") == [.board("BOARD pointer 1 i", at: 2), .sentence("Check nums here.")])
        #expect(parse("Check nums[board] here.") == [.sentence("Check nums[board] here.")], "lower case after a word is indexing")
        #expect(parse("Try [boards, 2] then.") == [.sentence("Try [boards, 2] then.")])
    }

    @Test func aTagCutOffByTheTokenLimitIsNeverSpoken() {
        #expect(parse("Let's try this. [BOARD array 3 1 4 1") == [.sentence("Let's try this."), .strayTag("[BOARD array 3 1 4 1")])
        #expect(parse("Let's try [BOA") == [.sentence("Let's try"), .strayTag("[BOA")])
    }

    @Test func aLongTagFitsInOneTag() {
        let rows = (0..<8).map { r in "r\(r): " + (0..<10).map { "\($0 * r)" }.joined(separator: " ") }.joined(separator: "; ")
        let out = parse("[BOARD grid \"dp\" \(rows)] Here's the table.")
        #expect(out == [.board("BOARD grid \"dp\" \(rows)"), .sentence("Here's the table.")])
    }

    /// A teacher's `[CODE …]` rides with its sentence as a board tag does, so its lines are marked as the voice reaches them.
    @Test func aCodeTagIsReadAsABoardTagIs() {
        #expect(parse("Now the loop. [CODE solution.py:4-9] It walks the list once.") ==
                [.sentence("Now the loop."), .board("CODE solution.py:4-9"), .sentence("It walks the list once.")])
        #expect(parse("The check on [CODE 6] line six stops it.") == [.board("CODE 6", at: 3), .sentence("The check on line six stops it.")])
        #expect(parse("[STEP 4] [code: Board.java:12-18] Start in the board.") ==
                [.step(4), .board("code: Board.java:12-18"), .sentence("Start in the board.")])
        #expect(parse("Look at the [CODEX] here.") == [.sentence("Look at the"), .strayTag("[CODEX]"), .sentence("here.")],
                "another capitalised word is no code tag")
    }
}

// MARK: - A code tag

@Suite struct CodeLinesTests {
    private func read(_ inner: String) -> [String?]? {
        CodeLines(tag: inner).map { [$0.path, $0.first.map(String.init), $0.last.map(String.init)] }
    }

    @Test func readsTheFileAndTheLines() {
        #expect(read("CODE Board.java:12-18") == ["Board.java", "12", "18"])
        #expect(CodeLines(tag: "CODE Board.java:12-18")?.text == "[CODE Board.java:12-18]")
        #expect(read("CODE 4-9") == [nil, "4", "9"], "a single file needs no path")
        #expect(read("code: 7") == [nil, "7", "7"])
        #expect(read("CODE src/game/board.py:3 – 7") == ["src/game/board.py", "3", "7"])
        #expect(read("CODE Board.java lines 12 to 18") == ["Board.java", "12", "18"])
        #expect(read("CODE 18-12") == [nil, "12", "18"])
        #expect(read("CODE Board.java") == ["Board.java", nil, nil], "a file alone")
        #expect(read("CODE v2.py") == ["v2.py", nil, nil], "a digit in a name is no line")
        #expect(read("CODE") == nil && read("CODE 0") == nil && read("CODEX 4") == nil && read("BOARD note \"x\"") == nil)
    }

    @Test func findsTheFileItNames() {
        let paths = ["Board.java", "game/Player.java", "Main.java", "a/Main.java"]
        func file(_ path: String?) -> String? { CodeLines(text: "", path: path, first: 1, last: 1).file(among: paths) }
        #expect(file("Board.java") == "Board.java")
        #expect(file("board.java") == "Board.java", "in another case")
        #expect(file("Player.java") == "game/Player.java", "by its name")
        #expect(file("Main.java") == "Main.java")
        #expect(file("x/main.java") == nil, "two files have that name")
        #expect(file("Nope.java") == nil && file(nil) == nil)
    }
}

// MARK: - When a tag lands, and what the talker remembers

@Suite struct BoardTimingTests {
    /// "The request goes to [BOARD point …] the cache first.": four words before it, so it lands
    /// as the fourth is heard and the fifth begins.
    @Test func aTagLandsOnTheWordAfterIt() {
        #expect(!InterviewEngine.reached(4, written: 7, spoken: 7, before: 0, heard: 3, first: true))
        #expect(InterviewEngine.reached(4, written: 7, spoken: 7, before: 0, heard: 4, first: true))
        // "O(n)" is said "O of n": the place is scaled to the words as spoken.
        #expect(!InterviewEngine.reached(2, written: 4, spoken: 8, before: 10, heard: 13, first: false))
        #expect(InterviewEngine.reached(2, written: 4, spoken: 8, before: 10, heard: 14, first: false))
        // A tag opening a sentence lands as it starts.
        #expect(!InterviewEngine.reached(0, written: 4, spoken: 4, before: 3, heard: 3, first: false))
        #expect(InterviewEngine.reached(0, written: 4, spoken: 4, before: 3, heard: 4, first: false))
    }

    @Test func theTalkerRemembersEachTagWhereItSat() {
        let chunks = [Chunk(display: "Look at this.", spoken: "Look at this."), Chunk(display: "The cache sits in front.", spoken: "The cache sits in front.")]
        let drawn = [DrawnTag(tag: "[BOARD x]", chunk: 0, at: 0), DrawnTag(tag: "[BOARD point c]", chunk: 1, at: 1)]
        #expect(InterviewEngine.lineWithTags(chunks, drawn: drawn, heardWords: 8) == "[BOARD x] Look at this. The [BOARD point c] cache sits in front.")
        #expect(InterviewEngine.lineWithTags(chunks, drawn: drawn, heardWords: 4) == "[BOARD x] Look at this. The [BOARD point c]")
        #expect(InterviewEngine.lineWithTags(chunks, drawn: [DrawnTag(tag: "[BOARD y]", chunk: 1, at: 9)], heardWords: 8)
            == "Look at this. The cache sits in front. [BOARD y]")
    }

    @Test func theLearnersMarksLineSaysWhetherTheyHaveDrawn() {
        #expect(InterviewEngine.learnerMarksLine(0) == "Their own marks on the board: none, so everything on it is yours.")
        #expect(InterviewEngine.learnerMarksLine(3) == "Their own marks on the board: some (the picture shows them in indigo; yours are in the plain pen, apart from your highlights and pointers).")
        #expect(InterviewEngine.learnerMarksLine(0, forThinker: true)
            == "The learner's own marks on the board: none, so everything on it is the mentor's.")
        #expect(InterviewEngine.learnerMarksLine(3, forThinker: true)
            == "The learner's own marks on the board: some (the picture shows them in indigo; the mentor's are in the plain pen, apart from its highlights and pointers).")
        #expect(InterviewEngine.learnerMarksLine(nil) == nil, "a page that doesn't count says nothing, rather than none")
    }
}

// MARK: - The board's pictures

@Suite(.serialized) struct BoardPictureEngineTests {
    /// The interviewer's own drawing in a picture isn't the candidate working: the talker sees it,
    /// but no nudge is held off and the notes don't go stale.
    @Test func aPictureOfOnlyTheInterviewersDrawingIsNotWork() async throws {
        let h = try Harness(mode: .text, talkerSeesImages: true)
        try await h.startThroughIntro()
        var picture = boardPicture(7)
        picture.byCandidate = false
        let revision = await h.engine.workRevision
        await h.engine.boardChanged(picture)
        #expect(await h.engine.lastDrewAt == nil)
        #expect(await h.engine.workRevision == revision)
        #expect(await h.engine.board == picture, "the models still see it")
        await h.engine.boardChanged(boardPicture(8))
        #expect(await h.engine.lastDrewAt != nil)
        #expect(await h.engine.workRevision == revision + 1)
    }
}
