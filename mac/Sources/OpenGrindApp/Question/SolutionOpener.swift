import OpenGrindSession
import SwiftUI

/// Opens a question's solution from its page, across the whole window at the place the page kept. The Solution tile, Compare with the
/// solution and the tours all come through here. It can be asked for while the page is still reading the question: it opens once that is read.
@MainActor @Observable
final class SolutionOpener {
    /// Where the page's solution stands.
    enum Source {
        /// The page is still reading the question.
        case reading
        /// There is none to read.
        case none
        case ready(PageSolution)
        /// Held back with the room's answers, so loaded only once it is asked for (Codebase).
        case heldBack(() async throws -> PageSolution)
        case failed(String)
    }

    /// In a page's memo, asks for the solution as the page opens. Read once.
    static let memoKey = "opensSolution"

    let place: SolutionPlace
    /// Asked for and not open yet.
    private(set) var isOpening = false
    /// Why it couldn't be opened the last time it was asked for.
    private(set) var failure: String?
    /// Asked for on a question that didn't open: it opens once the question is read again.
    @ObservationIgnored private var waitsForQuestion = false
    @ObservationIgnored private var loading: Task<Void, Never>?

    init(place: SolutionPlace) { self.place = place }

    func open(_ source: Source, in app: AppModel) {
        // Its shortcut reaches the page under the search box or a sheet: nothing opens behind them.
        guard !isOpening, !app.isPageCovered else { return }
        isOpening = true
        failure = nil
        proceed(source, in: app)
    }

    /// The page has read more of the question: a solution already asked for opens now, if it is there.
    func proceed(_ source: Source, in app: AppModel) {
        // It is there after all: what went wrong the last time is over.
        if case .ready = source, failure != nil { failure = nil }
        guard isOpening || waitsForQuestion, loading == nil else { return }
        waitsForQuestion = false
        switch source {
        case .reading:
            isOpening = true
            failure = nil
        case .none: isOpening = false
        case .failed(let message):
            isOpening = false
            failure = message
            waitsForQuestion = true
        case .ready(let solution):
            isOpening = false
            app.fullSolution = solution
        case .heldBack(let load):
            loading = Task {
                let result: Result<PageSolution, any Error>
                do { result = .success(try await load()) } catch { result = .failure(error) }
                // The page was left meanwhile: nothing opens over another one.
                guard !Task.isCancelled else { return }
                loading = nil
                isOpening = false
                switch result {
                case .success(let solution): app.fullSolution = solution
                case .failure(let error): failure = error.localizedDescription
                }
            }
        }
    }

    /// The page is going, or something came over it: what was asked for is dropped.
    func cancel() {
        loading?.cancel()
        loading = nil
        waitsForQuestion = false
        isOpening = false
    }
}

/// What asks a question's page for its solution from elsewhere: the memo Compare with the solution leaves, and a tour's request, whose
/// step or Show all is put in the place first.
struct SolutionRequests: ViewModifier {
    let app: AppModel
    let opener: SolutionOpener
    let open: () -> Void

    func body(content: Content) -> some View {
        content
            .onAppear {
                guard app.memo(SolutionOpener.memoKey) != nil else { return }
                app.setMemo(SolutionOpener.memoKey, nil)
                open()
            }
            .onChange(of: QuestionTabRequest.shared.opensSolution, initial: true) { _, opens in
                guard opens else { return }
                if let step = QuestionTabRequest.shared.solutionStep {
                    opener.place.step = step
                    opener.place.showsAll = false
                }
                if QuestionTabRequest.shared.scrollsAllTo != nil { opener.place.showsAll = true }
                open()
            }
            .onChange(of: app.isPageCovered) { _, covered in
                if covered { opener.cancel() }
            }
            .onDisappear { opener.cancel() }
    }
}

extension CatalogEntry {
    /// Whether its page offers a solution, as far as the lists say, before the question is read. A Codebase question's chapter is held
    /// back, and is written together with its dossier, which its modes do say.
    var listsSolution: Bool { isPlayable && (!isCodebase || supports(.interview)) }
}

extension AppModel {
    /// The page on screen has a Solution tile, whose ⌘R comes before Random interview's.
    var pageReadsSolution: Bool {
        switch path.last {
        case .question(let id)?: entry(id)?.listsSolution == true
        case .systemDesignQuestion(let id)?: systemDesign.listing(id)?.hasSolution == true
        default: false
        }
    }
}
