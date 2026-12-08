import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// A board picture with a real PNG header, so the estimate can read its size.
private func boardPicture(_ seed: UInt8, width: Int = 600, height: Int = 450, elements: Int = 4) -> BoardSnapshot {
    func be(_ v: Int) -> [UInt8] { [24, 16, 8, 0].map { UInt8((v >> $0) & 0xFF) } }
    let header: [UInt8] = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A] + be(13) + Array("IHDR".utf8) + be(width) + be(height)
    return BoardSnapshot(png: Data(header + [8, 6, 0, 0, 0, seed]), width: width, height: height, elementCount: elements)
}

private func images(_ r: ChatRequest) -> [Data] {
    r.messages.flatMap(\.content).compactMap { if case .image(let d, _) = $0 { d } else { nil } }
}

@Suite("Whiteboard in a session")
struct BoardSessionTests {
    /// Talker, thinker and report from one scripted model that can see pictures, or can't.
    static func session(root: URL, seesImages: Bool = true) -> (InterviewSession, ScriptedChatModel) {
        let usage = Usage(inputTokens: 1000, outputTokens: 100)
        let scripted = ScriptedChatModel(script: .byPurpose([
            .talker: [InterviewSessionTests.intro, InterviewSessionTests.answer].map { ScriptedChatModel.Response($0, usage: usage) },
            .thinker: [ScriptedChatModel.Response(Fixtures.notebookJSON(), usage: usage)],
            .report: [ScriptedChatModel.Response(Fixtures.reportJSON, usage: usage)],
        ]), exhaustion: .repeatLast, seesImages: seesImages)
        let models = ChatModels(talker: scripted, thinker: scripted, report: scripted)
        let setup = InterviewSetup(problem: Fixtures.dossier(), language: .python, durationMinutes: 45, mode: .text)
        return (InterviewSessionTests.session(setup: setup, models: models, root: root), scripted)
    }

    @Test func theBoardIsSavedShownToTheTalkerAndGivenToTheReport() async throws {
        let temp = TemporaryDirectory()
        let (session, scripted) = Self.session(root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let directory = try #require(await session.state.directory).path

        let picture = boardPicture(1)
        let scene = #"{"type":"excalidraw","elements":[{"id":"a"}]}"#
        await session.boardActivity()
        await session.boardChanged(picture, scene: scene)
        let folder = SessionDirectory(url: URL(fileURLWithPath: directory))
        #expect(try String(contentsOf: folder.boardSceneURL, encoding: .utf8) == scene)
        #expect(try Data(contentsOf: folder.boardImageURL) == picture.png)
        #expect(scripted.requests.filter { $0.purpose == .talker }.count == 1, "the picture starts no turn")

        await session.send("Here's my tree.")
        try await InterviewSessionTests.waitForTranscript(session, count: 2, speaker: .interviewer)
        let talker = try #require(scripted.requests.last { $0.purpose == .talker })
        #expect(images(talker) == [picture.png])

        let result = try await session.end()
        #expect(result.report == Fixtures.checked(in: result.directory))
        let report = try #require(scripted.requests.last { $0.purpose == .report })
        #expect(images(report) == [picture.png], "the report sees the final board")
        #expect(report.messages[0].text.contains("## Whiteboard"))

        // report-input.json has the facts; loading it reads the picture back from board.png.
        let json = try String(contentsOf: folder.reportInputURL, encoding: .utf8)
        #expect(json.contains("\"elementCount\" : 4") && !json.contains(picture.png.base64EncodedString()))
        let saved = try SessionStore(root: temp.url).load(id: folder.id)
        #expect(saved.reportInput?.board?.png == picture.png)
        let events = try saved.events()
        #expect(events.contains { if case .boardChanged(600, 450, 4, picture.hash, _) = $0.kind { true } else { false } })
    }

    @Test func aClearedBoardLeavesNoPicture() async throws {
        let temp = TemporaryDirectory()
        let (session, _) = Self.session(root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let folder = SessionDirectory(url: try #require(await session.state.directory))
        await session.boardChanged(boardPicture(1), scene: "{}")
        await session.boardChanged(BoardSnapshot(png: Data(), width: 0, height: 0, elementCount: 0), scene: #"{"elements":[]}"#)
        #expect(!FileManager.default.fileExists(atPath: folder.boardImageURL.path))
        #expect(try String(contentsOf: folder.boardSceneURL, encoding: .utf8) == #"{"elements":[]}"#)
        let result = try await session.end(generateReport: false)
        #expect(try SessionStore(root: temp.url).load(id: try #require(result.directory).id).reportInput?.board == nil)
    }

    /// History's Write Report sends the picture from board.png to a report model that sees,
    /// and only the words to one that doesn't.
    @Test func aReportWrittenLaterGetsThePictureOnlyIfItsModelSeesIt() async throws {
        let temp = TemporaryDirectory()
        let (session, _) = Self.session(root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let picture = boardPicture(2)
        await session.boardChanged(picture, scene: "{}")
        let id = try #require(try await session.end(generateReport: false).directory).id
        let store = SessionStore(root: temp.url)
        let generator = try OpenGrindSettings().reportGenerator()

        let seeing = ScriptedChatModel(script: .sequence([.init(Fixtures.reportJSON)]), seesImages: true)
        _ = try await store.writeReport(id: id, generator: generator, model: seeing)
        #expect(images(try #require(seeing.requests.first)) == [picture.png])

        let blind = ScriptedChatModel(script: .sequence([.init(Fixtures.reportJSON)]))
        _ = try await store.writeReport(id: id, generator: generator, model: blind)
        let request = try #require(blind.requests.first)
        #expect(images(request).isEmpty && request.messages[0].text.contains("you can't see it"))
    }

    @Test func theReportEstimateCountsThePicture() throws {
        var input = ReportEstimateTests.input()
        input.board = BoardPicture(boardPicture(1, width: 900, height: 706), at: 300)
        let generator = try OpenGrindSettings().reportGenerator()
        let request = try generator.request(for: input)
        // About width × height / 750: 900 × 706 is 848 tokens.
        #expect(ReportCostEstimator.promptTokens(of: request) - ReportCostEstimator.promptTokens(of: request.replacingImages(with: "")) == 848)

        var settings = OpenGrindSettings()
        let opus = try #require(ReportCostEstimator.estimate(for: input, settings: settings))
        #expect(opus.inputTokens == (try ReportCostEstimator.promptTokens(for: input, generator: generator, images: true)))
        settings.models.report = RoleModel(provider: .ollama, model: "qwen3:4b", effort: .high)
        let local = try #require(ReportCostEstimator.estimate(for: input, settings: settings))
        #expect(local.inputTokens == (try ReportCostEstimator.promptTokens(for: input, generator: settings.reportGenerator(), images: false)))
        #expect(local.inputTokens < opus.inputTokens - 800, "a model that can't see it isn't sent it")
    }

    @Test func theCatalogsCloudModelsSeePicturesAndTheRestDont() {
        for model in ModelCatalog.models {
            let sees = ModelCatalog.acceptsImages(provider: model.provider, model: model.model)
            #expect(sees == [.anthropic, .gemini, .openai].contains(model.provider), "\(model.id)")
        }
        #expect(!ModelCatalog.acceptsImages(provider: .anthropic, model: "claude-unknown"))
    }
}
