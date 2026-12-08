import Foundation
import OpenGrindCore
import Synchronization

/// The new board in a simulation: what the app's room does with a session that has board data, without the
/// room. It opens the board on the question's data, sends each tag of cues to the page as its word is said (from the engine's
/// snapshots, as the room does), and hands the page's answers to the engine through `BoardPageAnswer`, the room's own path.
/// The page is the app's bundle in a headless browser (`BoardPage`); with none, the calls are only recorded, and the engine
/// never hears a report.
final class SimulatedBoard: @unchecked Sendable {
    let data: BoardData
    let room: BoardRoom
    /// The question, for the stage names its room's track shows.
    let problem: ProblemDossier
    let page: BoardPage?

    private struct State {
        /// The id of the last drawing taken from a snapshot, and of the last one through the page.
        var queued = 0
        var handled = 0
        var outcomes: [Int: CuePageOutcome] = [:]
        /// Every call the app would have made, with the page's answer as it came (nil with no page, or no answer).
        var calls: [(request: Data, response: String?)] = []
        var openFailure: String?
        var sent = 0
        /// The teacher's replies heard that were queued for the page.
        var replies = 0
        /// The tail of the page's chain of calls: a call waits for every call before it (the room's `engineCall` does the same).
        var chain: Task<Void, Never>?
        /// Calls the engine made on its own (a trace, forget or args call) that the page has not answered yet.
        var inFlight = 0
        /// The page's report after its last call that changed the board: what a person in the room sees on it now.
        var report: BoardReport?
    }

    /// What goes to the page in order: a drawing, or the teacher's reply heard (the page ages its marks).
    private enum Item: Sendable {
        /// `heading`: the lesson step or stage it was drawn in, for the notes column, as the room sends it.
        case drawing(InterviewerDrawing, heading: String?)
        case reply(Int, aimed: [String])
    }

    private let state = Mutex(State())
    private let queue: AsyncStream<Item>.Continuation
    private let queued: AsyncStream<Item>

    init(data: BoardData, room: BoardRoom, problem: ProblemDossier, page: BoardPage?) {
        self.data = data; self.room = room; self.problem = problem; self.page = page
        (queued, queue) = AsyncStream.makeStream(of: Item.self)
    }

    /// The drawings the page has been through, through this id.
    var handledThrough: Int { state.withLock { $0.handled } }
    var outcomes: [Int: CuePageOutcome] { state.withLock { $0.outcomes } }
    var openFailure: String? { state.withLock { $0.openFailure } }
    /// What is on the board now, by the page's own report: nil before the page has answered, or with no page.
    var report: BoardReport? { state.withLock { $0.report } }

    /// Opens the board, as the room does when it appears, hands the first report to the engine, then sends each drawing
    /// `take` queues, one after another, as the room's chain of calls does. Returns once the board is open.
    func start(feedback: some BoardFeedback) async -> Task<Void, Never> {
        let (response, _) = await send(BoardRequest.openOp(room: room, board: data))
        if page != nil {
            let failure = await BoardPageAnswer.opened(response, feedback: feedback)
            state.withLock { $0.openFailure = failure }
            if let failure { Terminal.warn("The board did not open (\(failure)); its cues will be refused.") }
        }
        let queued = queued
        return Task {
            for await item in queued {
                switch item {
                case .drawing(let drawing, let heading):
                    await self.perform(drawing, heading: heading, feedback: feedback)
                    self.state.withLock { $0.handled = max($0.handled, drawing.id) }
                case .reply(let n, let aimed):
                    let (response, _) = await self.send(.reply(n, aimed: aimed))
                    if self.page != nil { await BoardPageAnswer.replied(response, feedback: feedback) }
                }
            }
        }
    }

    /// Queues a snapshot's new drawings, as the room's `applyDrawings` takes them, then a new reply heard, as its `applyReplies`
    /// does; returns whether any drawing published so far hasn't been through the page yet, or a call of the engine's own is
    /// waiting for it. Safe to call from anywhere, any number of times.
    @discardableResult
    func take(_ snapshot: EngineSnapshot) -> Bool {
        let drawings = snapshot.boardDrawings
        // As the room's noteHeading: the step heard in a walkthrough, else the stage the room's track shows.
        let heading = room.pageRoom == .lesson ? BoardRequest.noteHeading(lesson: snapshot.lesson, stage: problem.learnStage(snapshot.phase)) : nil
        return state.withLock { s in
            for drawing in drawings where drawing.id > s.queued {
                s.queued = drawing.id
                queue.yield(.drawing(drawing, heading: heading))
            }
            if snapshot.teacherReplies > s.replies {
                let aimed = snapshot.aimed(after: s.replies)
                s.replies = snapshot.teacherReplies
                queue.yield(.reply(snapshot.teacherReplies, aimed: aimed))
            }
            return (drawings.last?.id ?? 0) > s.handled || s.inFlight > 0
        }
    }

    /// Ends the queue once every drawing taken has been through the page.
    func finish() { queue.finish() }

    /// A call the engine makes to the page itself (the trace, forget and args calls of live try): in order after
    /// every call before it, logged in `board-calls.jsonl` like the others. Nil when there is no page, or it did not answer.
    /// This is the session's `BoardPageCall`, as the room's `engineCall` is the app's.
    func engineCall(_ op: BoardRequest.Op) async -> BoardResponse? {
        state.withLock { $0.inFlight += 1 }
        defer { state.withLock { $0.inFlight -= 1 } }
        return await send(op).0
    }

    /// True while a call the engine made is waiting for the page, so virtual time stands still for it as for a drawing.
    var callsInFlight: Bool { state.withLock { $0.inFlight > 0 } }

    private func perform(_ drawing: InterviewerDrawing, heading: String?, feedback: some BoardFeedback) async {
        guard case .cues(let tag) = drawing.drawing else { return }
        let (response, _) = await send(.cue(seq: drawing.id, tag: tag, heading: heading))
        guard page != nil else { return }
        let applied = await BoardPageAnswer.applied(response, seq: drawing.id, tag: tag, feedback: feedback)
        let outcome: CuePageOutcome = switch applied {
        case .whole(let reason): .whole(reason)
        case .performed: .performed(response?.results ?? [], run: response?.report?.run?.text)
        }
        state.withLock { $0.outcomes[drawing.id] = outcome }
    }

    /// One call, after every call before it: the page answers one request at a time, and the drawings' queue and the engine's own
    /// calls reach it from different tasks. The call is numbered and logged when its turn comes, so the log is the page's order.
    private func send(_ op: BoardRequest.Op) async -> (BoardResponse?, String?) {
        let mine = state.withLock { s -> Task<(BoardResponse?, String?), Never> in
            let previous = s.chain
            let task = Task<(BoardResponse?, String?), Never> {
                await previous?.value
                return await self.sendNow(op)
            }
            s.chain = Task { _ = await task.value }
            return task
        }
        return await mine.value
    }

    private func sendNow(_ op: BoardRequest.Op) async -> (BoardResponse?, String?) {
        let id = state.withLock { s -> Int in s.sent += 1; return s.sent }
        let request = BoardRequest(id: "c\(id)", op: op)
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
        let body = (try? encoder.encode(request)) ?? Data("{}".utf8)
        var answer: (BoardResponse?, String?) = (nil, nil)
        if let page { answer = await page.call(body) }
        let shown = Self.changesBoard(op) ? answer.0?.report : nil
        state.withLock { s in
            s.calls.append((body, answer.1))
            if let shown { s.report = shown }
        }
        return answer
    }

    /// Whether a call's report is the board as it now stands: a trial and a figure only tried leave it as it was, and args and
    /// trace answer no report of it.
    static func changesBoard(_ op: BoardRequest.Op) -> Bool {
        switch op {
        case .open, .cue, .report, .reply, .forget: true
        case .figure(let figure): !figure.trial
        case .trial, .args, .trace, .close: false
        }
    }

    /// `board-calls.jsonl`: every call in order, `{"request": …, "response": … | null}`. The replay tool plays the requests.
    func writeCalls(to url: URL) throws {
        var out = Data()
        for call in state.withLock({ $0.calls }) {
            out.append(Data(#"{"request":"#.utf8))
            out.append(call.request)
            out.append(Data(#","response":"#.utf8))
            out.append(Data((call.response ?? "null").utf8))
            out.append(Data("}\n".utf8))
        }
        try out.write(to: url)
    }
}

/// The app's board page in a headless browser, run by `mac/board/test/tools/board-page.mjs --serve`: one request a line in, one
/// response a line out, in order. Calls come one at a time (`SimulatedBoard` sends the open, then its queue in order).
final class BoardPage: @unchecked Sendable {
    private let process = Process()
    private let input = Pipe()
    private let output = Pipe()
    private var lines: AsyncLineSequence<FileHandle.AsyncBytes>.AsyncIterator

    /// Starts the page. `script` is board-page.mjs; its stderr goes to `log` when given.
    init(script: URL, log: URL?) async throws {
        process.executableURL = URL(fileURLWithPath: "/usr/bin/env")
        process.arguments = ["node", script.path, "--serve"]
        process.standardInput = input
        process.standardOutput = output
        if let log {
            FileManager.default.createFile(atPath: log.path, contents: nil)
            process.standardError = try FileHandle(forWritingTo: log)
        } else {
            process.standardError = FileHandle.nullDevice
        }
        lines = output.fileHandleForReading.bytes.lines.makeAsyncIterator()
        try process.run()
        guard let first = try await lines.next(), first.contains("\"ready\"") else {
            process.terminate()
            throw SimulationError.boardPage("the board page didn't start (see \(log?.path ?? "its stderr")); it needs node 22 or later and Chrome")
        }
    }

    /// One call; the decoded response and its raw line, or nil when the page didn't answer.
    func call(_ request: Data) async -> (BoardResponse?, String?) {
        input.fileHandleForWriting.write(request)
        input.fileHandleForWriting.write(Data("\n".utf8))
        guard let line = try? await lines.next() else { return (nil, nil) }
        return (try? JSONDecoder().decode(BoardResponse.self, from: Data(line.utf8)), line)
    }

    private let closed = Mutex(false)

    /// Closes the page and waits for the browser to quit. Once is enough; later calls do nothing.
    func close() {
        guard !closed.withLock({ c in defer { c = true }; return c }) else { return }
        try? input.fileHandleForWriting.close()
        // The page has been seen to stay up after its input closed (17 Nov), which held the run's files back for good.
        let deadline = Date().addingTimeInterval(15)
        while process.isRunning && Date() < deadline { Thread.sleep(forTimeInterval: 0.2) }
        if process.isRunning { process.terminate() }
        process.waitUntilExit()
    }

    /// `mac/board/test/tools/board-page.mjs` in the source tree this tool was built from.
    static let defaultScript: URL = URL(fileURLWithPath: #filePath)
        .deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
        .appending(path: "board/test/tools/board-page.mjs")
}
