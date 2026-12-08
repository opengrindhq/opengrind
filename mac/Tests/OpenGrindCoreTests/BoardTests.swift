import Foundation
import Testing
@testable import OpenGrindCore

/// A board picture with a real PNG header, so its size can be read back (`BoardSnapshot.pngSize`).
func boardPicture(_ seed: UInt8, width: Int = 600, height: Int = 450, elements: Int = 4) -> BoardSnapshot {
    func be(_ v: Int) -> [UInt8] { [24, 16, 8, 0].map { UInt8((v >> $0) & 0xFF) } }
    let header: [UInt8] = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A] + be(13) + Array("IHDR".utf8) + be(width) + be(height)
    return BoardSnapshot(png: Data(header + [8, 6, 0, 0, 0, seed]), width: width, height: height, elementCount: elements)
}

private let emptyBoard = BoardSnapshot(png: Data([1]), width: 1, height: 1, elementCount: 0)

private func images(_ r: ChatRequest) -> [Data] {
    r.messages.flatMap(\.content).compactMap { if case .image(let d, _) = $0 { d } else { nil } }
}

private func lastUserContent(_ r: ChatRequest) -> [ContentBlock] {
    r.messages.last(where: { $0.role == .user })?.content ?? []
}

/// The messages as history keeps them: breakpoints move from request to request, the bytes don't.
private func withoutBreakpoints(_ messages: [ChatMessage]) -> [ChatMessage] {
    messages.map { var m = $0; m.cacheBreakpoint = false; return m }
}

// MARK: - The talker

@Suite(.serialized) struct EngineBoardTests {
    @Test func aPictureStartsNoTurnAndIsLoggedWithoutItsBytes() async throws {
        let h = try Harness(mode: .text, talkerSeesImages: true)
        try await h.startThroughIntro()
        let picture = boardPicture(1)
        await h.engine.boardChanged(picture)
        try await h.advance(by: 30, step: 1)
        #expect(h.talker.requestCount == 1, "a drawing doesn't need an answer by itself")
        let logged = h.sink.events.compactMap { e -> String? in
            if case .boardChanged(600, 450, 4, let hash, _) = e.kind { hash } else { nil }
        }
        #expect(logged == [picture.hash] && picture.hash.count == 12)
        let line = try #require(h.sink.events.first { if case .boardChanged = $0.kind { true } else { false } })
        #expect(try line.jsonLine().count < 200, "never the bytes")
    }

    /// The log says who changed the board: the reports draw only the candidate's changes as theirs.
    @Test func aPictureIsLoggedWithWhoChangedTheBoard() async throws {
        let h = try Harness(mode: .text, talkerSeesImages: true)
        try await h.startThroughIntro()
        var theirs = boardPicture(1)
        theirs.byCandidate = false
        await h.engine.boardChanged(theirs)
        await h.engine.boardChanged(boardPicture(2))
        let lines = h.sink.events.filter { if case .boardChanged = $0.kind { true } else { false } }
        let who = lines.compactMap { e -> Bool? in if case .boardChanged(_, _, _, _, let by) = e.kind { by } else { nil } }
        #expect(who == [false, true])
        #expect(try lines.map { try $0.jsonLine() }.map { $0.contains(#""byCandidate":false"#) } == [true, false])
        #expect(try lines[1].jsonLine().contains(#""byCandidate":true"#))
    }

    /// The newest picture goes once, at the end of the next user turn; history keeps it and is
    /// only ever appended to.
    @Test func theNextRequestCarriesTheNewestPictureOnce() async throws {
        let h = try Harness(mode: .text, talkerSeesImages: true)
        try await h.startThroughIntro()
        try await h.advance(by: 5, step: 1)
        await h.engine.boardChanged(boardPicture(1))
        try await h.advance(by: 30, step: 1)
        let second = boardPicture(2)
        await h.engine.boardChanged(second)
        h.talker.enqueue("Mm-hm.")
        await h.engine.candidateTyped("Here's the tree.")
        try await eventually { await h.snapshot().transcript.last?.text == "Mm-hm." }

        let first = h.talkerRequests[1]
        #expect(lastUserContent(first) == [
            .text("Here's the tree."), .text("[the whiteboard as it is now, 0:35]"), .image(second.png, mediaType: "image/png"),
        ])
        #expect(images(first) == [second.png], "only the newest picture")

        h.talker.enqueue("Go on.")
        await h.engine.candidateTyped("So the root is seven.")
        try await eventually { await h.snapshot().transcript.last?.text == "Go on." }
        let next = h.talkerRequests[2]
        #expect(lastUserContent(next) == [.text("So the root is seven.")], "nothing new on the board")
        #expect(images(next) == [second.png])
        #expect(withoutBreakpoints(Array(next.messages.prefix(first.messages.count))) == withoutBreakpoints(first.messages))

        let third = boardPicture(3)
        await h.engine.boardChanged(third)
        await h.engine.candidateTyped("I added the leaves.")
        try await eventually { h.talker.requestCount == 4 }
        let last = h.talkerRequests[3]
        #expect(images(last) == [second.png, third.png])
        #expect(withoutBreakpoints(Array(last.messages.prefix(next.messages.count))) == withoutBreakpoints(next.messages))
    }

    @Test func aTextOnlyTalkerIsToldOnceAndSeesNoPicture() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("Mm-hm.") })
        try await h.startThroughIntro()
        await h.engine.boardChanged(boardPicture(1))
        await h.engine.candidateTyped("Look at this.")
        try await eventually { await h.snapshot().transcript.last?.text == "Mm-hm." }
        #expect(lastUserBlocks(h.talkerRequests[1]) == ["Look at this.", InterviewEngine.boardUnseenNote])

        await h.engine.boardChanged(boardPicture(2))
        await h.engine.candidateTyped("And now this.")
        try await eventually { h.talker.requestCount == 3 }
        #expect(lastUserBlocks(h.talkerRequests[2]) == ["And now this."])
        #expect(h.talkerRequests.allSatisfy { images($0).isEmpty })
    }

    @Test func clearingTheBoardIsSaidInWords() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("Mm-hm.") }, talkerSeesImages: true)
        try await h.startThroughIntro()
        // Empty before anything was drawn: nothing to say.
        await h.engine.boardChanged(emptyBoard)
        #expect(!h.sink.events.contains { if case .boardChanged = $0.kind { true } else { false } })
        await h.engine.boardChanged(boardPicture(1))
        await h.engine.candidateTyped("Here.")
        try await eventually { await h.snapshot().transcript.last?.text == "Mm-hm." }
        try await h.advance(by: 10, step: 1)
        await h.engine.boardChanged(emptyBoard)
        await h.engine.candidateTyped("Let me start over.")
        try await eventually { h.talker.requestCount == 3 }
        #expect(lastUserBlocks(h.talkerRequests[2]) == ["Let me start over.", "[the candidate cleared the whiteboard, 0:10]"])
        #expect(images(h.talkerRequests[2]).count == 1, "no picture of an empty board")
        #expect(await h.engine.reportInput().board == nil)
    }

    @Test func drawingHoldsOffTheNudgesInAnyPhase() async throws {
        let h = try Harness(talkerFallback: { _ in .text("What are you thinking?") })
        try await h.startThroughIntro()
        // Discussion nudges come after 75 s of silence; a stroke every 5 s for 120 s is work.
        for _ in 0..<24 {
            await h.engine.boardActivity()
            try await h.advance(by: 5, step: 1)
        }
        #expect(h.talker.requestCount == 1)
        try await h.advance(by: 71, step: 1)
        try await eventually { h.talker.requestCount == 2 }
        #expect(lastUserBlocks(h.talkerRequests[1]) == ["[silent for 75 s]"])
    }

    /// A reply being written in the reply box is talking: no nudge over it, and the quiet counts from the last edit.
    @Test func writingAReplyHoldsOffTheNudges() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("What are you thinking?") })
        try await h.startThroughIntro()
        for _ in 0..<24 {
            await h.engine.draftActivity()
            try await h.advance(by: 5, step: 1)
        }
        #expect(h.talker.requestCount == 1)
        try await h.advance(by: 71, step: 1)
        try await eventually { h.talker.requestCount == 2 }
        #expect(lastUserBlocks(h.talkerRequests[1]) == ["[silent for 75 s]"])
    }

    @Test func theLiveStateSaysWhileTheyAreDrawing() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("Mm-hm.") }, talkerSeesImages: true)
        try await h.startThroughIntro()
        await h.engine.boardActivity()
        try await h.advance(by: 2, step: 1)
        await h.engine.candidateTyped("One second, drawing it.")
        try await eventually { await h.snapshot().transcript.last?.text == "Mm-hm." }
        #expect(stateText(h.talkerRequests[1]).contains("Whiteboard: they're drawing right now (last stroke 0:02 ago)"))
        await h.engine.boardChanged(boardPicture(1))
        await h.engine.candidateTyped("There.")
        try await eventually { h.talker.requestCount == 3 }
        #expect(!stateText(h.talkerRequests[2]).contains("drawing right now"))
    }

    /// A talker switched in mid-interview that can't see pictures never receives one, and is
    /// told about the board once.
    @Test func aSwitchToATextOnlyTalkerTakesThePicturesOut() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("Mm-hm.") }, talkerSeesImages: true)
        try await h.startThroughIntro()
        await h.engine.boardChanged(boardPicture(1))
        await h.engine.candidateTyped("Here.")
        try await eventually { await h.snapshot().transcript.last?.text == "Mm-hm." }
        let blind = ScriptedChatModel(fallback: { _ in .text("Go on.") })
        await h.engine.replaceTalker(blind, modelID: "qwen3", effort: nil, thinking: .disabled, maxTokens: 250)
        await h.engine.candidateTyped("Can you see it?")
        try await eventually { blind.requestCount == 1 }
        let r = blind.requests[0]
        #expect(images(r).isEmpty)
        #expect(r.messages.contains { $0.content.contains(.text(InterviewEngine.pictureUnseen)) })
        #expect(lastUserBlocks(r) == ["Can you see it?", InterviewEngine.boardUnseenNote])
    }
}

// MARK: - The thinker

@Suite(.serialized) struct EngineBoardThinkerTests {
    private func logContent(_ r: ChatRequest) -> [ContentBlock] { r.messages.first?.content ?? [] }

    @Test func theThinkerGetsThePictureInItsLogAfterTheQuiet() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true, talkerSeesImages: true, thinkerSeesImages: true)
        try await h.startThroughIntro()
        try await h.advance(by: 30, step: 1)
        let before = h.thinker.requestCount
        let picture = boardPicture(1)
        await h.engine.boardChanged(picture)
        try await h.advance(by: 19, step: 1)
        #expect(h.thinker.requestCount == before, "a code change's quiet first")
        try await h.advance(by: 2, step: 1)
        try await eventually { h.thinker.requestCount == before + 1 }
        let run = h.thinker.requests[before]
        #expect(stateText(run).contains("Why you're running: boardChanged."))
        let log = logContent(run)
        #expect(log.last == .image(picture.png, mediaType: "image/png"))
        guard case .text(let block) = log[log.count - 2] else { Issue.record("no text before the picture"); return }
        #expect(block.hasSuffix("[0:30] Whiteboard: the picture after this block is the board as it is now; it replaces any earlier picture."))

        // The next run reads the same log from the cache, the picture in it once.
        await h.engine.candidateTyped("I think a heap works.")
        try await h.advance(by: 2, step: 1)
        try await eventually { h.thinker.requestCount == before + 2 }
        let next = h.thinker.requests[before + 1]
        #expect(Array(logContent(next).prefix(log.count)) == log)
        #expect(images(next) == [picture.png])
    }

    @Test func aTextOnlyThinkerIsToldOnce() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true)
        try await h.startThroughIntro()
        await h.engine.boardChanged(boardPicture(1))
        try await h.advance(by: 21, step: 1)
        try await eventually { h.thinker.requests.contains { stateText($0).contains("boardChanged") } }
        let told = h.thinker.requests.last!
        #expect(images(told).isEmpty)
        #expect(told.messages[0].text.contains("[0:00] The candidate drew on the whiteboard; you can't see it."))
        let count = h.thinker.requestCount
        await h.engine.boardChanged(boardPicture(2))
        try await h.advance(by: 21, step: 1)
        try await eventually { h.thinker.requestCount > count }
        #expect(h.thinker.requests.last!.messages[0].text.components(separatedBy: "you can't see it").count == 2)
    }
}

// MARK: - Pieces

@Suite struct BoardPiecesTests {
    @Test func aBoardChangeIsRunLikeAnEditAfterItsQuiet() {
        var c = ThinkerCadence(schedule: ThinkerSchedule())
        let due = c.boardChanged(at: 100)
        #expect(due == 120)
        #expect(c.check(at: 110, inFlight: false, phase: .approach, codeUnsent: false, boardUnsent: true) == .idle)
        #expect(c.check(at: 120, inFlight: false, phase: .approach, codeUnsent: false, boardUnsent: true) == .run([.boardChanged]))
        // Already seen (a run for another reason took it): nothing to do.
        _ = c.boardChanged(at: 200)
        #expect(c.check(at: 220, inFlight: false, phase: .approach, codeUnsent: false, boardUnsent: false) == .idle)
    }

    @Test func onlyTheNewestAttachmentWaitsUntilARequestCarryingItIsCommitted() {
        var c = TalkerConversation()
        c.add("[joins]")
        c.attach(.init(id: 1, content: [.text("[board 1]")]))
        c.attach(.init(id: 2, content: [.text("[board 2]")]))
        let cancelled = c.prepare(state: "S1", extra: "Hi.")
        #expect(cancelled.userContent == [.text("[joins]"), .text("Hi."), .text("[board 2]")])
        c.restore(cancelled)
        #expect(c.attachment?.id == 2, "an abandoned request leaves it waiting")
        let t = c.prepare(state: "S2", extra: "Hi.")
        c.attach(.init(id: 3, content: [.text("[board 3]")]))
        c.commit(t, interviewerSaid: "Hello.")
        #expect(c.attachment?.id == 3, "a newer one, arrived meanwhile, still waits")
        #expect(c.messages[0].content.last == .text("[board 2]"))
        c.commit(c.prepare(state: "S3"), interviewerSaid: "Go on.")
        #expect(c.attachment == nil)
        #expect(!c.hasImages)
    }

    @Test func pngSizeAndTokens() {
        let p = boardPicture(1, width: 900, height: 706)
        #expect(BoardSnapshot.pngSize(p.png)! == (900, 706))
        #expect(BoardSnapshot.pngSize(Data("not a png at all, really not".utf8)) == nil)
        // The test board: 900 × 706 is about 850 tokens.
        #expect(p.estimatedTokens == 848)
        #expect(BoardSnapshot.estimatedTokens(width: 1200, height: 1200) == 1920)
    }

    @Test func picturesAreReplacedForAModelThatCantSeeThem() {
        let r = ChatRequest(model: "m", system: [], messages: [
            ChatMessage(role: .user, content: [.text("a"), .image(Data([1]), mediaType: "image/png")]),
        ], maxTokens: 10, purpose: .talker)
        #expect(r.hasImages)
        let blind = r.replacingImages(with: "[picture]")
        #expect(!blind.hasImages && blind.messages[0].content == [.text("a"), .text("[picture]")])
    }
}

// MARK: - The report

@Suite struct BoardReportTests {
    let generator = ReportGenerator(template: "Write the report.")

    func input(board: BoardPicture?) -> ReportInput {
        ReportInput(config: InterviewConfig(dossier: Fixtures.dossier), transcript: [], codeTimeline: [], testRuns: [],
                    evidence: [], finalNotebook: nil, phaseTimeline: [], hintLevelGiven: 0, endReason: .userEnded,
                    elapsed: 600, board: board)
    }

    @Test func theReportSeesTheFinalBoardAfterItsText() throws {
        let picture = boardPicture(1)
        let r = try generator.request(for: input(board: BoardPicture(picture, at: 750)))
        let content = r.messages[0].content
        #expect(content.count == 2 && content[1] == .image(picture.png, mediaType: "image/png"))
        #expect(r.messages[0].text.contains("## Whiteboard\nThe candidate's whiteboard as they left it (last changed at 12:30) is the picture after this text."))

        let blind = try generator.request(for: input(board: BoardPicture(picture, at: 750)), images: false)
        #expect(!blind.hasImages && blind.messages[0].text.contains("drew on a whiteboard (last changed at 12:30); you can't see it."))

        let none = try generator.request(for: input(board: nil))
        #expect(!none.hasImages && !none.messages[0].text.contains("Whiteboard"))
    }

    /// `report-input.json` keeps the facts; the picture is `board.png`.
    @Test func theSavedReportInputLeavesThePictureOut() throws {
        let saved = try JSONEncoder().encode(input(board: BoardPicture(boardPicture(1), at: 750)))
        let text = String(decoding: saved, as: UTF8.self)
        #expect(text.contains("\"elementCount\":4") && !text.contains("png"))
        let read = try JSONDecoder().decode(ReportInput.self, from: saved)
        #expect(read.board?.width == 600 && read.board?.png.isEmpty == true)
        // Files from before the board read as having none.
        let older = try JSONDecoder().decode(ReportInput.self, from: try JSONEncoder().encode(input(board: nil)))
        #expect(older.board == nil)
    }
}
