import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// A Build question's Solutions tab, once it has a chapter: the card that lists the chapter's steps, in the format picked in the page's
/// header, and opens it across the whole window, read a step at a time as the room reads it.
struct BuildSolutionsTab: View {
    let app: AppModel
    let entry: CatalogEntry
    let question: CatalogQuestion
    let chapter: BuildChapter
    let place: SolutionPlace
    @Binding var revealed: Bool
    @AppStorage("question.solutionLanguage") private var language = "python"
    @State private var pages = SolutionPageCache()

    var body: some View {
        let solution = PageSolution(title: entry.title, category: "Build", kind: .build(entry: entry, question: question, chapter: chapter),
                                    place: place, practice: QuestionSolutionsTab.practice(app, entry))
        if let book = solution.book(app: app, language: language, pageLanguage: language, pages: pages) {
            SolutionCard(category: "Build", steps: book.thinksFirst ? SystemDesignStoryPage.cardSteps(book.steps) : book.steps, place: place) {
                revealed = true
                app.fullSolution = solution
            }
            .onChange(of: QuestionTabRequest.shared.revealsSolutions, initial: true) { _, reveals in
                if reveals { revealed = true }
            }
        } else {
            NoSolutionYet()
        }
    }
}

/// A Codebase question's Solutions tab: the card, as Build's is. The chapter is held back with the room's answers, so it is loaded
/// only once Read is pressed, and then opened.
struct CodebaseSolutionsTab: View {
    let app: AppModel
    let entry: CatalogEntry
    let place: SolutionPlace
    @Binding var revealed: Bool
    @State private var loading = false
    @State private var failure: String?

    var body: some View {
        VStack(spacing: 0) {
            SolutionCard(category: "Codebase", steps: [], place: place, isOpening: loading) { open() }
                .frame(maxHeight: failure == nil ? .infinity : nil)
            if let failure {
                EmptyNote(systemImage: "exclamationmark.triangle", title: "The solution couldn't be loaded", message: failure)
                    .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .top)
            }
        }
        .onChange(of: QuestionTabRequest.shared.revealsSolutions, initial: true) { _, reveals in
            if reveals { revealed = true }
        }
    }

    private func open() {
        guard !loading else { return }
        loading = true
        failure = nil
        Task {
            defer { loading = false }
            do {
                let heldBack = try await app.codebaseHeldBackLoader(id: entry.id)()
                revealed = true
                app.fullSolution = PageSolution(title: entry.title, category: "Codebase", kind: .codebase(entry: entry, heldBack: heldBack),
                                                place: place, practice: QuestionSolutionsTab.practice(app, entry))
            } catch {
                failure = error.localizedDescription
            }
        }
    }
}
