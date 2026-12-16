import Foundation
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// The Solution tile's one way to the reader: at once, once the question is read, or once a Codebase chapter is loaded.
@MainActor
@Suite("Opening a question's solution")
struct SolutionOpenerTests {
    private struct Offline: LocalizedError { var errorDescription: String? { "You're offline." } }

    /// Holds a load until the test lets it go.
    private final class Gate: Sendable {
        private let open = Mutex(false)
        func release() { open.withLock { $0 = true } }
        func wait() async throws { try await eventually("the test let the load go") { open.withLock { $0 } } }
    }

    private func app(_ temp: TemporaryDirectory) -> AppModel { RoomFixtures.app(root: temp.url, questionsOnDisk: false) }

    private func solution(_ place: SolutionPlace) -> PageSolution {
        PageSolution(title: "Two Sum", category: "DSA", kind: .approaches(ApproachSolution(approaches: [], editorial: nil, wrongIdeas: []), question: nil, hints: []),
                     place: place)
    }

    @Test func aSolutionThatIsThereOpensAtOnce() {
        let temp = TemporaryDirectory(), app = app(temp)
        let opener = SolutionOpener(place: SolutionPlace())
        opener.open(.ready(solution(opener.place)), in: app)
        #expect(app.fullSolution?.title == "Two Sum" && !opener.isOpening)
        #expect(app.fullSolution?.place === opener.place, "it opens at the page's own place")
    }

    @Test func askedForBeforeTheQuestionIsReadItOpensOnceItIs() {
        let temp = TemporaryDirectory(), app = app(temp)
        let opener = SolutionOpener(place: SolutionPlace())
        opener.proceed(.ready(solution(opener.place)), in: app)
        #expect(app.fullSolution == nil, "nothing opens that nobody asked for")
        opener.open(.reading, in: app)
        #expect(opener.isOpening && app.fullSolution == nil)
        opener.proceed(.ready(solution(opener.place)), in: app)
        #expect(app.fullSolution != nil && !opener.isOpening)
    }

    @Test func aQuestionWithNoneOpensNothing() {
        let temp = TemporaryDirectory(), app = app(temp)
        let opener = SolutionOpener(place: SolutionPlace())
        opener.open(.none, in: app)
        #expect(app.fullSolution == nil && !opener.isOpening && opener.failure == nil)
    }

    @Test func aHeldBackSolutionIsLoadedOnceWhenItIsAskedFor() async throws {
        let temp = TemporaryDirectory(), app = app(temp)
        let opener = SolutionOpener(place: SolutionPlace())
        let gate = Gate(), loads = Mutex(0)
        let chapter = solution(opener.place)
        let source = SolutionOpener.Source.heldBack {
            loads.withLock { $0 += 1 }
            try await gate.wait()
            return chapter
        }
        opener.open(source, in: app)
        opener.open(source, in: app)
        opener.proceed(source, in: app)
        #expect(opener.isOpening && app.fullSolution == nil, "the tile turns a spinner meanwhile")
        gate.release()
        try await eventually("the chapter opens") { app.fullSolution != nil }
        #expect(!opener.isOpening && loads.withLock { $0 } == 1, "a second press while it loads asks for nothing more")
    }

    @Test func oneThatCannotBeLoadedSaysWhyAndCanBeAskedForAgain() async throws {
        let temp = TemporaryDirectory(), app = app(temp)
        let opener = SolutionOpener(place: SolutionPlace())
        opener.open(.heldBack { throw Offline() }, in: app)
        try await eventually("the load failed") { opener.failure != nil }
        #expect(opener.failure == "You're offline." && !opener.isOpening && app.fullSolution == nil)
        opener.open(.ready(solution(opener.place)), in: app)
        #expect(opener.failure == nil && app.fullSolution != nil)
    }

    @Test func aFailureGoesOnceTheQuestionIsRead() {
        let temp = TemporaryDirectory(), app = app(temp)
        let opener = SolutionOpener(place: SolutionPlace())
        opener.open(.failed("It couldn't be read."), in: app)
        #expect(opener.failure == "It couldn't be read." && !opener.isOpening)
        // Nothing is asked for any more: the question being there is enough.
        opener.cancel()
        opener.proceed(.ready(solution(opener.place)), in: app)
        #expect(opener.failure == nil && app.fullSolution == nil)
    }

    @Test func aSolutionAskedForOnAQuestionThatFailedOpensOnceItIsReadAgain() {
        let temp = TemporaryDirectory(), app = app(temp)
        let opener = SolutionOpener(place: SolutionPlace())
        opener.open(.reading, in: app)
        opener.proceed(.failed("You're offline."), in: app)
        #expect(opener.failure == "You're offline." && !opener.isOpening)
        opener.proceed(.reading, in: app)
        #expect(opener.failure == nil && opener.isOpening, "Try again turns the tile's spinner")
        opener.proceed(.ready(solution(opener.place)), in: app)
        #expect(app.fullSolution != nil && !opener.isOpening)
    }

    @Test func aQuestionThatDidNotLoadStillHasItsSolutionToAskFor() {
        let temp = TemporaryDirectory(), app = app(temp)
        let entry = CatalogEntry(id: "pair", title: "Pair", difficulty: .easy, topics: [], status: "verified", modes: [.practice], domain: "dsa")
        let page = QuestionPageData()
        page.isLoading = false
        page.failure = .notDownloaded
        guard case .failed(let message) = QuestionSolutions.source(app: app, entry: entry, page: page, place: SolutionPlace()) else {
            Issue.record("a question that didn't load isn't one with no solution")
            return
        }
        #expect(message == "Connect to the internet to open it.")
    }

    @Test func nothingOpensBehindTheSearchBoxOrASheet() {
        let temp = TemporaryDirectory(), app = app(temp)
        let opener = SolutionOpener(place: SolutionPlace())
        let ready = SolutionOpener.Source.ready(solution(opener.place))
        app.searchBox = SearchBoxModel(app: app)
        opener.open(ready, in: app)
        #expect(app.fullSolution == nil && !opener.isOpening)
        app.closeSearch()
        app.isSignInPresented = true
        opener.open(ready, in: app)
        #expect(app.fullSolution == nil && !opener.isOpening)
        app.isSignInPresented = false
        opener.open(ready, in: app)
        #expect(app.fullSolution != nil)
    }

    @Test func leavingThePageDropsWhatWasAskedFor() async throws {
        let temp = TemporaryDirectory(), app = app(temp)
        let opener = SolutionOpener(place: SolutionPlace())
        let gate = Gate(), finished = Mutex(false)
        let chapter = solution(opener.place)
        opener.open(.heldBack {
            defer { finished.withLock { $0 = true } }
            try? await gate.wait()
            return chapter
        }, in: app)
        opener.cancel()
        gate.release()
        try await eventually("the load came back") { finished.withLock { $0 } }
        #expect(app.fullSolution == nil && !opener.isOpening, "nothing opens over another page")
    }

    @Test func thePlaceSaysWhereToContinue() {
        let temp = TemporaryDirectory(), app = app(temp)
        let steps = [
            ChapterStep(number: 0, title: "The question", help: ""), ChapterStep(number: 1, title: "Hints", help: ""),
            ChapterStep(number: 2, title: "Lookup", help: "", badge: "4"), ChapterStep(number: 3, title: "Numbers", help: "", badge: ""),
        ]
        func resumes(at step: Int?, all: Bool = false) -> String? {
            let place = SolutionPlace()
            place.step = step
            place.showsAll = all
            place.keep(in: app, steps: steps)
            return place.resumesAt
        }
        #expect(resumes(at: nil) == nil && resumes(at: 0) == nil, "its first step is the start")
        #expect(resumes(at: 1) == "1")
        #expect(resumes(at: 2) == "4", "a story's own step number, as its list shows it")
        #expect(resumes(at: 3) == "", "a section that is no step has no number")
        #expect(resumes(at: 2, all: true) == nil, "the whole solution on one page has no step")
        #expect(resumes(at: 9) == nil, "a step another format had")
    }

    @Test func aStepReadInOneFormatIsNotOfferedInAnother() {
        let temp = TemporaryDirectory(), app = app(temp)
        let entry = CatalogEntry(id: "shelf", title: "Shelf", difficulty: .easy, topics: [], status: "verified", modes: [.practice],
                                 domain: "lld", formats: [.machineCoding, .implementation])
        app.buildFormatChoice["shelf"] = .machineCoding
        let place = SolutionPlace(app: app)
        place.step = 2
        place.keep(in: app, steps: (0...2).map { ChapterStep(number: $0, title: "", help: "") }, format: app.solutionFormat(of: entry))
        #expect(place.resumes(in: app.solutionFormat(of: entry)) == "2")

        // Practice was started in another format: the page offers nothing, and the solution opens at its first step.
        app.buildFormatChoice["shelf"] = .implementation
        let again = SolutionPlace(app: app)
        #expect(again.resumes(in: app.solutionFormat(of: entry)) == nil)
        #expect(again.resumes(in: "machine-coding") == "2", "back in the format it was read in, it is offered again")
        again.startAgain(in: "machine-coding")
        #expect(again.step == 2)
        again.startAgain(in: app.solutionFormat(of: entry))
        #expect(again.step == nil)
    }

    @Test func whichQuestionsOfferOneBeforeTheyAreRead() {
        let temp = TemporaryDirectory(), app = app(temp)
        func entry(_ id: String, modes: Set<SessionKind> = [.practice], domain: String = "dsa", status: String = "verified") -> CatalogEntry {
            CatalogEntry(id: id, title: id, difficulty: .easy, topics: [], status: status, modes: modes, domain: domain)
        }
        let withChapter = entry("app-with", modes: [.practice, .interview], domain: "codebase"), without = entry("app-without", domain: "codebase")
        #expect(entry("pair").listsSolution && withChapter.listsSolution && !without.listsSolution)
        #expect(!entry("pair", status: "reported").listsSolution, "not written up yet")

        // ⌘R is the Solution tile's on those pages, and Random interview's everywhere else.
        app.listedForTests = ["pair": entry("pair"), "app-without": without]
        app.go(.explore)
        #expect(!app.pageReadsSolution)
        app.open(.question("pair"))
        #expect(app.pageReadsSolution)
        app.go(.explore)
        app.open(.question("app-without"))
        #expect(!app.pageReadsSolution)
    }
}
