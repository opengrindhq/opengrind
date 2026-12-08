import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// A question page's solution, wherever on the page it is read: in the Solutions tab or across the whole window.
struct PageSolution {
    enum Kind {
        case systemDesign(SystemDesignChapterHTML)
        case build(entry: CatalogEntry, question: CatalogQuestion, chapter: BuildChapter)
        /// A Codebase question's chapter and reference, from what it holds back.
        case codebase(entry: CatalogEntry, heldBack: CodebaseHeldBack)
    }

    /// The question's title: the whole window's Back names it.
    let title: String
    let kind: Kind
    /// The page's place in it, which the tab and the whole window share.
    let place: SolutionPlace
}

/// Where a question page's solution is being read: a step, or all of them. The tab and the whole window share it, so they show the
/// same place. The page keeps it in its memo, so Back and Forward find it as it was; the memo is watched by no view, hence this.
@MainActor @Observable
final class SolutionPlace {
    static let stepKey = "solutionStep"
    static let allKey = "solutionAll"

    var step: Int
    var showsAll: Bool

    /// The place the page last kept.
    init(app: AppModel) {
        step = app.memo(Self.stepKey).flatMap(Int.init) ?? 1
        showsAll = app.memo(Self.allKey) == "1"
    }

    func keep(in app: AppModel) {
        app.setMemo(Self.stepKey, step == 1 ? nil : String(step))
        app.setMemo(Self.allKey, showsAll ? "1" : nil)
    }
}

/// A question page's solution read a step at a time, as a practice room reads it, in the Solutions tab or across
/// the whole window, at the page's place in it.
struct PageSolutionReader: View {
    let app: AppModel
    let solution: PageSolution
    /// Across the whole window, over the library; otherwise in the Solutions tab.
    let fullWindow: Bool
    let expand: (ExpandedFigure) -> Void
    /// The same choice every solution keeps; a language the reference lacks reads as Python.
    @AppStorage("question.solutionLanguage") private var language = "python"
    @State private var pages = SolutionPageCache()

    var body: some View {
        content
            .onChange(of: solution.place.step) { solution.place.keep(in: app) }
            .onChange(of: solution.place.showsAll) { solution.place.keep(in: app) }
            // The tour picks a step and opens the whole window from the tab.
            .onChange(of: QuestionTabRequest.shared.solutionStep, initial: true) { _, step in
                if let step, !fullWindow { solution.place.step = step }
            }
            .onChange(of: QuestionTabRequest.shared.opensFullWindow, initial: true) { _, opens in
                if opens, !fullWindow { app.fullSolution = solution }
            }
    }

    @ViewBuilder private var content: some View {
        switch solution.kind {
        case .systemDesign(let chapter):
            SolutionReader(steps: chapter.readerSteps, step: step, showsAll: showsAll, inset: inset, arrowKeys: fullWindow,
                           page: { step in pages.page("\(step ?? 0)") { SystemDesignChapter.solutionPage(chapter, step: step) } },
                           expand: expand) {
                EmptyView()
            } accessory: {
                windowSwitch
            }
        case .build(let entry, let question, let chapter):
            let picked = app.buildFormat(forQuestion: entry.id, offered: entry.formats)
            if let shown = chapter.format(preferring: picked) {
                let approach = question.solutions?.approaches.first
                let book = Self.solution(parts: chapter.parts(for: shown), reference: approach?.files ?? [:], code: approach?.code ?? [:],
                                         language: language)
                let steps = book.steps.map { ChapterStep(number: $0.number, title: $0.title, help: $0.title) }
                let languages = Self.languages(approach?.files ?? [:])
                SolutionReader(steps: steps, step: step, showsAll: showsAll, inset: inset, arrowKeys: fullWindow,
                               page: { step in pages.page("\(shown.rawValue)/\(book.language)/\(step ?? 0)") { book.page(step: step) } },
                               expand: expand) {
                    // The page header's switch names the format; say it here when that switch is out of sight, or the chapter lacks
                    // the format it picked.
                    if fullWindow || entry.formats.count <= 1 || shown != picked {
                        Text(shown.title).font(.ui(12.5, .medium)).foregroundStyle(Palette.label2)
                    }
                    if languages.count > 1 {
                        ChoiceTrack(options: languages, selection: Binding(get: { book.language }, set: { language = $0 }),
                                    title: { CodeLanguage(rawValue: $0)?.displayName ?? $0 }, compact: true)
                    }
                    if let note = BuildSolution.lacksNote(reader: language, shown: book.language) {
                        Text(note).font(.ui(12)).foregroundStyle(Palette.label3).lineLimit(1)
                    }
                } accessory: {
                    windowSwitch
                }
            } else {
                NoSolutionYet()
            }
        case .codebase(let entry, let heldBack):
            let picked = app.codebaseFormat(forQuestion: entry.id, offered: entry.codebaseFormats)
            let shown = ([picked].compactMap { $0 } + entry.codebaseFormats).first { !(heldBack.chapter?.formats[$0.rawValue]?.parts ?? []).isEmpty }
            if let shown, let unfilled = heldBack.chapter?.formats[shown.rawValue]?.parts {
                // The chapter names files and methods: it is read with the names of the language it is shown in.
                let shownLanguage = Self.solution(parts: unfilled, reference: heldBack.reference.files, code: heldBack.reference.code, language: language).language
                let parts = heldBack.rendered(in: CodeLanguage(rawValue: shownLanguage) ?? .python).chapter?.formats[shown.rawValue]?.parts ?? unfilled
                let book = Self.solution(parts: parts, reference: heldBack.reference.files, code: heldBack.reference.code, language: language)
                let steps = book.steps.map { ChapterStep(number: $0.number, title: $0.title, help: $0.title) }
                let languages = Self.languages(heldBack.reference.files)
                SolutionReader(steps: steps, step: step, showsAll: showsAll, inset: inset, arrowKeys: fullWindow,
                               page: { step in pages.page("\(shown.rawValue)/\(book.language)/\(step ?? 0)") { book.page(step: step) } },
                               expand: expand) {
                    if fullWindow || entry.codebaseFormats.count <= 1 || shown != picked {
                        Text(shown.title).font(.ui(12.5, .medium)).foregroundStyle(Palette.label2)
                    }
                    if languages.count > 1 {
                        ChoiceTrack(options: languages, selection: Binding(get: { book.language }, set: { language = $0 }),
                                    title: { CodeLanguage(rawValue: $0)?.displayName ?? $0 }, compact: true)
                    }
                } accessory: {
                    windowSwitch
                }
            } else {
                NoSolutionYet()
            }
        }
    }

    /// Lines the step bar up with the tabs above it; across the window it sits in its panel as a room's does.
    private var inset: CGFloat { fullWindow ? 20 : Metrics.pageMargin }

    private var step: Binding<Int> {
        Binding(get: { solution.place.step }, set: { solution.place.step = $0 })
    }

    private var showsAll: Binding<Bool> {
        Binding(get: { solution.place.showsAll }, set: { solution.place.showsAll = $0 })
    }

    /// Out to the whole window, and back to the page. The same button in the same place, its arrows turned.
    private var windowSwitch: some View {
        IconButton(systemImage: fullWindow ? "arrow.down.right.and.arrow.up.left" : "arrow.up.left.and.arrow.down.right",
                   label: fullWindow ? "Back to the page" : "Read across the whole window",
                   help: fullWindow ? "Back to the page (Esc)" : nil) {
            app.fullSolution = fullWindow ? nil : solution
        }
        .keyboardShortcut(fullWindow ? KeyboardShortcut.cancelAction : nil)
    }

    /// A Build chapter in the reader's code language, with the reference project the question publishes: language word to path
    /// to source, and each language's entry source (the approach's `code`).
    static func solution(parts: [BuildChapter.Part], reference: [String: [String: String]], code: [String: String],
                         language: String) -> BuildSolution {
        let languages = languages(reference)
        let wanted = BuildChapter.codeLanguage(for: language)
        let shown = languages.contains(wanted) ? wanted : (languages.contains("python") ? "python" : languages[0])
        // The entry file is the one whose source is the approach's own code.
        let entry = code[shown].flatMap { source in reference[shown]?.first { $0.value == source }?.key }
        return BuildSolution(parts: parts, language: shown, reference: reference[shown], entry: entry)
    }

    /// The chapter's code languages the reference has; both when it says nothing.
    static func languages(_ reference: [String: [String: String]]) -> [String] {
        let have = BuildChapter.codeLanguages.filter { reference[$0] != nil }
        return have.isEmpty ? BuildChapter.codeLanguages : have
    }
}

/// A question's solution across the whole window. The sidebar, the page's Back row, its title and its tabs step
/// aside, as a practice room's board does for its solution. Back, Esc or the same button bring the page back, on the same step.
struct FullSolutionWindow: View {
    @Bindable var app: AppModel
    let solution: PageSolution
    @State private var expanded: ExpandedFigure?

    var body: some View {
        VStack(spacing: 0) {
            RoomTopRow {
                BackLink(title: solution.title, shortcut: "Esc", compresses: true) { app.fullSolution = nil }
            } centre: {
                EmptyView()
            } trailing: {
                EmptyView()
            }
            .titleBarRow()
            PageSolutionReader(app: app, solution: solution, fullWindow: true) { expanded = $0 }
                // Esc is the figure's while it is open.
                .disabled(expanded != nil)
                .panel()
                .padding([.horizontal, .bottom], Metrics.gutter)
        }
        .background(Palette.base)
        .overlay {
            if let expanded {
                ExpandedFigureView(figure: expanded) { self.expanded = nil }
            }
        }
        .ignoresSafeArea()
    }
}

/// Pages already written, so a switch back doesn't write one again.
@MainActor
final class SolutionPageCache {
    private var pages: [String: String] = [:]

    func page(_ key: String, _ make: () -> String) -> String {
        if let page = pages[key] { return page }
        let page = make()
        pages[key] = page
        return page
    }
}
