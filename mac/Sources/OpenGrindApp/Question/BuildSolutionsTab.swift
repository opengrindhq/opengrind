import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// A Build question's Solutions tab, once it has a chapter: the chapter of the format picked in the page's
/// header, read a step at a time as the room reads it, so the page has one format switch, not two that do the
/// same job. It fills the tab as a system design solution does; the page scrolls itself.
struct BuildSolutionsTab: View {
    let app: AppModel
    let entry: CatalogEntry
    let question: CatalogQuestion
    let chapter: BuildChapter
    let place: SolutionPlace
    @Binding var revealed: Bool
    @Binding var expanded: ExpandedFigure?

    var body: some View {
        content
            .onChange(of: QuestionTabRequest.shared.revealsSolutions, initial: true) { _, reveals in
                if reveals { revealed = true }
            }
    }

    @ViewBuilder private var content: some View {
        if !revealed {
            EmptyNote(systemImage: "eye.slash", title: "The solution is hidden",
                      message: "It gives the design away. Practice first, then come back to compare.") {
                Button("Show solution") { withAnimation(.easeOut(duration: 0.2)) { revealed = true } }
                    .buttonStyle(.secondary)
            }
            .padding(.top, 42)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .top)
        } else {
            PageSolutionReader(app: app, solution: PageSolution(title: entry.title, kind: .build(entry: entry, question: question, chapter: chapter),
                                                                place: place),
                               fullWindow: false) { expanded = $0 }
        }
    }
}

/// A Codebase question's Solutions tab: the chapter of the format picked in the header, as Build's is read. The
/// chapter is held back with the room's answers, so it is loaded only once Show solution is pressed.
struct CodebaseSolutionsTab: View {
    let app: AppModel
    let entry: CatalogEntry
    let place: SolutionPlace
    @Binding var revealed: Bool
    @Binding var expanded: ExpandedFigure?
    @State private var heldBack: CodebaseHeldBack?
    @State private var failure: String?

    var body: some View {
        content
            .onChange(of: QuestionTabRequest.shared.revealsSolutions, initial: true) { _, reveals in
                if reveals { revealed = true }
            }
            .task(id: revealed) {
                guard revealed, heldBack == nil else { return }
                do { heldBack = try await app.codebaseHeldBackLoader(id: entry.id)() } catch { failure = error.localizedDescription }
            }
    }

    @ViewBuilder private var content: some View {
        if !revealed {
            EmptyNote(systemImage: "eye.slash", title: "The solution is hidden",
                      message: "It gives the bugs and the design away. Practice first, then come back to compare.") {
                Button("Show solution") { withAnimation(.easeOut(duration: 0.2)) { revealed = true } }
                    .buttonStyle(.secondary)
            }
            .padding(.top, 42)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .top)
        } else if let heldBack {
            PageSolutionReader(app: app, solution: PageSolution(title: entry.title, kind: .codebase(entry: entry, heldBack: heldBack), place: place),
                               fullWindow: false) { expanded = $0 }
        } else if let failure {
            EmptyNote(systemImage: "exclamationmark.triangle", title: "The solution couldn't be loaded", message: failure)
                .padding(.top, 42)
                .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .top)
        } else {
            LoadingSkeleton(shape: .text, inset: false).padding(.horizontal, 26).padding(.top, 22)
        }
    }
}
