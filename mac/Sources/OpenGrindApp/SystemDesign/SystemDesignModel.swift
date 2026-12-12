import AppKit
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// System Design's listing as the build publishes it: what its question page and practice room read.
@MainActor @Observable
final class SystemDesignModel {
    private(set) var index: SystemDesignIndex?
    var total: Int { index?.questions.count ?? 0 }

    func load(from repo: CatalogRepository?) async {
        index = await Task.detached { repo?.systemDesignIndex() }.value
    }

    func listing(_ id: String) -> SystemDesignListing? { index?.questions.first { $0.id == id } }
    /// The catalog's name for a track, which an interviewer's prompt reads.
    func trackName(_ id: String) -> String { index?.trackName(id) ?? id }
    /// A track as the screens say it.
    func shownTrackName(_ id: String) -> String { CatalogRepository.shownTrackName(id: id, catalogName: trackName(id)) }
    func categoryName(of q: SystemDesignListing) -> String { index?.categoryName(track: q.track, category: q.category) ?? q.category }
}

/// One open question in System Design practice: the statement, the board and, once the person
/// opens it, the solution. Nothing is graded, nothing is timed and no model is called. The drawing is kept on this Mac between visits.
@MainActor @Observable
final class SystemDesignPractice {
    enum Content {
        case loading
        case ready(SystemDesignQuestion)
        case failed(String)
    }

    /// What the left panel shows.
    let listing: SystemDesignListing
    /// The catalog's name for the question's track, which the help session's notes carry (`interviewDossier`).
    let trackName: String?
    private(set) var content = Content.loading
    let board: BoardController
    /// The solution is being read, over the room; until it is first opened nothing of it is on screen.
    var solutionOpen = false {
        // When the page first showed it: help, asked for later, is told it was seen.
        didSet { if solutionOpen, solutionOpenedAt == nil { solutionOpenedAt = openSeconds } }
    }
    /// Seconds into this visit when the solution was first opened; nil while it hasn't been.
    @ObservationIgnored private(set) var solutionOpenedAt: TimeInterval?
    /// Where the solution is being read, kept while the room is open.
    let solutionPlace = SolutionPlace()
    /// The diagram opened to fill the window.
    var expanded: ExpandedFigure?
    /// Finish practice: this visit's time on the board and whether the solution was opened by then. Reading it afterwards, from the
    /// card's Compare, doesn't change what was kept. Nothing of it is stored: the page makes no attempt.
    private(set) var finished: DesignFinish?
    /// The finished card is over the board; Compare and a click on the faded board put it away, and Finished brings it back.
    var showsFinish = false
    /// The card is on screen: up, and not under a diagram opened to fill the window. The room shows the board column while it is up.
    var finishCardUp: Bool { showsFinish && expanded == nil }
    /// The card has drawn its moment once.
    @ObservationIgnored var finishDrawn = false
    /// A picture of the drawing as Finish found it, shown faded under the card while the board itself steps aside.
    private(set) var finishPicture: BoardSnapshot?

    private let drawingFile: URL
    /// Why the drawing could not be kept the last time it was tried, for the board's warning; nil while saving works (and
    /// again as soon as a save does).
    private(set) var saveProblem: String?
    /// Help when stuck: a help room is on screen over this page, which waits under it. The page makes no
    /// attempt, so what comes back is the drawing, and the sessions kept are only for the teacher to read next time.
    var isHelpOn = false
    @ObservationIgnored private(set) var helpSessions: [String] = []
    /// A picture of the board taken as help was asked for, which the models see from the start.
    @ObservationIgnored private var handoverPicture: BoardSnapshot?
    /// When this visit began, and the time: the clock `HelpSeed`'s seconds are on. Tests replace the time.
    let openedAt: Date
    @ObservationIgnored var now: () -> Date = { Date() }
    private var openSeconds: TimeInterval { now().timeIntervalSince(openedAt) }
    /// The pages already written, so dragging a column doesn't write them again.
    @ObservationIgnored private var pages: [String: String] = [:]

    init(listing: SystemDesignListing, root: URL, trackName: String? = nil, appIsDark: Bool? = nil) {
        self.listing = listing
        self.trackName = trackName
        openedAt = Date()
        drawingFile = root.appending(path: "system-design/\(listing.id).excalidraw", directoryHint: .notDirectory)
        let dark = appIsDark ?? (NSApplication.shared.effectiveAppearance.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua)
        let scene = try? String(contentsOf: drawingFile, encoding: .utf8)
        board = BoardController(configuration: BoardConfiguration(scene: scene, appIsDark: dark, hint: .systemDesign))
        board.onEvent = { [weak self] event in
            // The board has been still for two seconds: keep what is drawn.
            if case .snapshot(_, let scene) = event, !scene.isEmpty { Task { await self?.keepDrawing(scene) } }
        }
    }

    var question: SystemDesignQuestion? {
        if case .ready(let question) = content { return question }
        return nil
    }

    func cached(_ key: String, _ make: () -> String) -> String {
        if let page = pages[key] { return page }
        let page = make()
        pages[key] = page
        return page
    }

    /// The solution, if this question has one. Questions without one show nothing about it.
    var chapter: SystemDesignChapterHTML? { question?.chapter }

    /// A story question's checkpoints, shown under the finished card; none for any other question.
    var checkpoints: [SystemDesignStory.Practice.Checkpoint] { question?.story?.practice?.checkpoints ?? [] }
    /// What this visit ticked and the hints it opened. Kept while the room is open, never saved.
    var checks = DesignChecks()
    /// Ask Sam was asked from the checkpoints: the help that starts next checks the board against them.
    @ObservationIgnored var checkRequested = false

    /// The title a step is read under, for a checkpoint's Read link: the story's step, without its number.
    func stepTitle(_ id: String) -> String? {
        guard let step = question?.story?.steps.first(where: { $0.id == id }) else { return nil }
        return SystemDesignStory.plainTitle(step.title)
    }

    /// A checkpoint's Read: the solution opens at the step that teaches it, and the card steps aside.
    func read(step id: String) {
        showsFinish = false
        guard chapter != nil || question?.story != nil else { return }
        solutionPlace.section = id
        solutionOpen = true
    }

    func load(repo: CatalogRepository?) async {
        do {
            let id = listing.id
            guard let repo else { throw ProblemLibraryError.notFound(id: id) }
            show(try await Task.detached { try repo.systemDesignQuestion(id: id) }.value)
        } catch {
            content = .failed(error.localizedDescription)
        }
    }

    /// The question as loaded; a test hands it over without the catalog.
    func show(_ question: SystemDesignQuestion) { content = .ready(question) }

    /// Finish practice, and Finished bringing the card back: the time on the board and the picture are taken again each time, so drawing
    /// on after the card was put away shows. Whether the solution was opened stays as the first Finish found it: reading it from the
    /// card's Compare doesn't count. The drawing is kept now too.
    func finish() async {
        finished = DesignFinish(seconds: openSeconds, solutionOpened: finished?.solutionOpened ?? (solutionOpenedAt != nil))
        showsFinish = true
        if board.hasDrawn, let scene = await board.currentScene(), !scene.isEmpty {
            finishPicture = await board.currentSnapshot()
            await keepDrawing(scene)
        }
    }

    /// Compare with the solution, from the card: the solution opens over the room and the card steps aside.
    func compare() {
        showsFinish = false
        guard chapter != nil else { return }
        solutionOpen = true
    }

    /// Saves the drawing and lets the board go. The file is written before this returns, so
    /// opening the question again straight away finds it.
    func close() async {
        if board.hasDrawn, let scene = await board.currentScene(), !scene.isEmpty { await keepDrawing(scene) }
        board.tearDown()
    }

    /// Keeps the drawing now, as it is, and says so on the board when it can't be kept: the person would otherwise find the
    /// drawing gone at the next visit.
    func keepDrawing(_ scene: String) async {
        let file = drawingFile
        // The person's own work: at the priority of what they are doing. At utility, on a Mac busy at the default priority, the
        // save could wait for minutes (28 Nov, a loaded test run).
        saveProblem = await Task.detached(priority: .userInitiated) { DrawingFile.save(scene, to: file) }.value
    }
}

extension AppModel {
    /// Opens a question in System Design practice, over the library.
    func openSystemDesign(_ id: String) {
        guard canStartSomethingNew, let listing = systemDesign.listing(id) else { return }
        let practice = SystemDesignPractice(listing: listing, root: paths.root, trackName: systemDesign.trackName(listing.track))
        systemDesignPractice = practice
        Task {
            await pagesReady()
            await practice.load(repo: repo)
        }
    }

    /// The start sheet for Learn or Interview on a question that has them, over the page it was asked from; the
    /// question's page goes under the room at Start. Its board starts empty: the practice drawing is kept, but an interview's board
    /// is that interview's work.
    func startSystemDesignSession(_ id: String, kind: SessionKind) {
        guard let listing = systemDesign.listing(id), listing.hasRooms else { return }
        Task {
            await closeSystemDesign()
            guard canStartSomethingNew else { return }
            selectedProblemID = nil
            replaceSetup(with: SetupModel(app: self, entry: listing.catalogEntry, isRandom: false, designLevel: listing.difficulty, kind: kind))
        }
    }

    /// Finish practice in a system design room: the card of what this visit did. Nothing is saved to History; the drawing is kept.
    func finishSystemDesign() async {
        guard let practice = systemDesignPractice, !holdsRoomActions else { return }
        await practice.finish()
    }

    /// The finished card: the time on the board, the solution opened or not, the list's count and its next question when the page was
    /// opened from a list, and the topic. Only what this visit kept; this page has no hints and makes no attempt.
    func designCard(for practice: SystemDesignPractice) -> SolveCard? {
        guard let finished = practice.finished else { return nil }
        let id = practice.listing.id
        var progress: SolveListProgress?
        if case .list(let listID)? = path.dropLast().last, let view = list(listID) {
            progress = SolveMoment.listProgress(name: shortName(of: view), tally: tally(of: view))
        }
        let step = designStep(for: id)
        return SolveCard(
            headline: "Practice finished", facts: SolveMoment.designFacts(finished), progress: progress,
            topic: SolveMoment.topicLine((entry(id)?.topics ?? []).map(topicName)),
            next: step?.next.map { "Next in \(step?.listName ?? ""): \($0.title)" },
            compares: practice.chapter != nil, quiet: step?.backLabel ?? "Finish", quietGoesBack: step != nil,
            quietHelp: step != nil ? "Leave the board. Your drawing is kept." : "Leave the board. Your drawing is kept, and nothing is graded.",
            compareHelp: "Open the solution beside your board")
    }

    /// The step on from a design question opened from a list or a round; nil for one opened on its own.
    private func designStep(for id: String) -> PracticeStep? {
        let deck = deck(for: id)
        guard deck.ids.count > 1, deck.title != nil else { return nil }
        return practiceStep(after: id, in: deck, finished: systemDesignPractice?.listing.title ?? id)
    }

    /// The card's Next: the room closes and the next question opens, as its own board when it is one.
    func designGoNext() {
        guard let practice = systemDesignPractice, let next = designStep(for: practice.listing.id)?.next else { return }
        Task {
            await closeSystemDesign()
            stepDeck(to: next.id)
            if systemDesign.listing(next.id) != nil, path.last == .systemDesignQuestion(next.id) { openSystemDesign(next.id) }
        }
    }

    /// The checkpoints' Ask Sam: the card steps aside and help starts as Ask Sam starts it, told to check the board against them.
    func askToCheck(_ practice: SystemDesignPractice) {
        guard offersHelp(on: practice), !practice.checkpoints.isEmpty else { return }
        practice.checkRequested = true
        practice.showsFinish = false
        askForHelp(practice)
    }

    /// The card's quiet button: back to the list, or out of the room to where it was opened from.
    func designCardQuiet() {
        guard let practice = systemDesignPractice else { return }
        if designStep(for: practice.listing.id) != nil {
            Task {
                await closeSystemDesign()
                back()
            }
        } else {
            backFromRoom()
        }
    }

    func closeSystemDesign() async {
        guard let practice = systemDesignPractice else { return }
        await practice.close()
        if systemDesignPractice === practice { systemDesignPractice = nil }
    }
}

extension SystemDesignListing {
    /// The question as a setup's catalog entry: Learn, Interview and help open on it, for the catalog database may not list it.
    var catalogEntry: CatalogEntry {
        CatalogEntry(id: id, title: title, difficulty: difficulty.commonLevel, topics: [], modes: [.learn, .interview])
    }
}

// MARK: - Help

/// Ask Sam on a system design page, where Learn is offered (`hasRooms`: a written solution and a dossier). The page makes no
/// attempt: help takes the drawing across and gives it back, and the session it keeps is for the teacher to read next time.
extension SystemDesignPractice: HelpedAttempt {
    var helpQuestionID: String { listing.id }
    var helpIsRandom: Bool { false }
    /// Nothing is written or run on this page: the language is Learn's default, and unused.
    var helpLanguage: CodeLanguage { .python }
    var helpDesign: SystemDesignListing? { listing }

    /// Learn's own dossier for the question, read from the question as loaded; nil on a question with no room, so no button.
    var helpDossier: ProblemDossier? {
        listing.hasRooms ? question?.interviewDossier(trackName: trackName) : nil
    }

    var acceptsHelp: Bool { !isHelpOn && helpDossier != nil }

    /// Whether anything is drawn: the page's own count of what it was told, or the scene it was opened on or last gave.
    var hasDrawing: Bool { board.elementCount > 0 || Self.drawnElements(in: board.latestScene) > 0 }

    /// The drawing as help starts from it: whether there is one, and how long the page has been open. The solution counts as
    /// shown when this visit opened it. A fresh picture of the board is taken now, for the models to see.
    func helpSeed(earlier: [HelpSeed.EarlierHelp], past: [HelpSeed.PastAttempt]) async -> HelpSeed {
        _ = await board.currentScene()
        let drawn = hasDrawing
        handoverPicture = drawn ? await board.currentSnapshot() : nil
        var seed = HelpSeed(code: "", solutionShownAt: solutionOpenedAt, openSeconds: openSeconds, earlier: earlier, past: past, drawn: drawn)
        if checkRequested, !checkpoints.isEmpty { seed.checkpoints = DesignChecks.helpLines(checkpoints) }
        checkRequested = false
        return seed
    }

    /// The drawing and its picture: the room's board opens on them, and a page with nothing drawn hands across nothing.
    var helpHandover: HelpHandover {
        HelpHandover(boardScene: hasDrawing ? board.latestScene : nil, boardPicture: hasDrawing ? handoverPicture ?? board.lastSnapshot : nil)
    }

    func helpJoined(_ link: HelpLink) { isHelpOn = true }

    /// This page has no hints and no runs, and the solution can't be opened from the help room: nothing to tell it.
    func hintGiven(level: Int) {}
    func helpRun(code: String, result: RunResult) {}

    /// The room has gone: the page is as it was, with whatever was drawn in the room, kept as it is drawn here.
    func helpEnded(_ back: HelpHandback) async {
        isHelpOn = false
        if let scene = back.boardScene, !scene.isEmpty {
            board.adopt(scene: scene)
            await keepDrawing(scene)
        }
    }

    func helpSessionSaved(_ id: String?) {
        if let id, !helpSessions.contains(id) { helpSessions.append(id) }
    }

    /// How many things a scene holds that were not deleted; 0 for a scene that can't be read.
    nonisolated static func drawnElements(in scene: String?) -> Int {
        guard let data = scene?.data(using: .utf8),
              let object = try? JSONSerialization.jsonObject(with: data) as? [String: Any],
              let elements = object["elements"] as? [[String: Any]] else { return 0 }
        return elements.filter { $0["isDeleted"] as? Bool != true }.count
    }
}
