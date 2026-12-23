import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// A question's solution, read a step at a time across the whole window: opened from its page's Solution tile, or from a practice room.
struct PageSolution {
    enum Kind {
        /// A DSA or SQL solution, with the question as its page shows it (its first step) and its hints.
        case approaches(ApproachSolution, question: StatementContent?, hints: [String])
        case systemDesign(SystemDesignChapterHTML, question: SystemDesignQuestion)
        /// A design question written as a story: its sections, each read beside the growing map.
        case story(SystemDesignStory, question: SystemDesignQuestion)
        case build(entry: CatalogEntry, question: CatalogQuestion, chapter: BuildChapter)
        /// A Codebase question's chapter and reference, from what it holds back.
        case codebase(entry: CatalogEntry, heldBack: CodebaseHeldBack)
        /// A Build room's chapter, or its story where the question is written as one: the room's format, in the room's code
        /// language.
        case buildRoom(BuildRoom, language: CodeLanguage, story: SystemDesignStory?)
    }

    /// The question's title: Back names it, and the list of steps is headed by it.
    let title: String
    /// What it is the solution of: "Coding", "SQL", "System design", "Low-level design", "AI-assisted rounds".
    let category: String
    let kind: Kind
    /// The place in it, which the page keeps.
    let place: SolutionPlace
    /// What Back says, where it isn't the question's page ("Back to your code").
    var back: String?
    /// Starts Practice on the question, as the page's Practice tile does. Nil where there is no Practice to start.
    var practice: (() -> Void)?
}

/// Where a solution is being read: a step, or all of them. A question's page keeps it in its memo, so Back and Forward and the
/// Solution tile find it as it was; the memo is watched by no view, hence this. A practice room's lives as long as the room.
@MainActor @Observable
final class SolutionPlace {
    static let stepKey = "solutionStep"
    static let allKey = "solutionAll"
    static let resumesKey = "solutionResumes"
    static let formatKey = "solutionFormat"

    /// The step read last; nil for the first.
    var step: Int?
    var showsAll: Bool
    /// What the Solution tile offers to continue at: the mark of the step read last, once it is past the first; "" for a page that has no
    /// number. Nil at the start, or with every step shown. The reader says it, since only it knows every kind's steps.
    private(set) var resumesAt: String?
    /// The format picked when it was read (`AppModel.solutionFormat`): the step is a step of that format's chapter. Nil for a solution
    /// with one.
    private(set) var format: String?
    /// A section to open at, by its id (a story's step or deep dive), set before the reader opens; the reader turns it into its step
    /// and clears it. Nil: the step kept.
    var section: String?
    /// Kept in the page's memo.
    @ObservationIgnored private let kept: Bool

    /// The place the page last kept.
    init(app: AppModel) {
        step = app.memo(Self.stepKey).flatMap(Int.init)
        showsAll = app.memo(Self.allKey) == "1"
        resumesAt = app.memo(Self.resumesKey)
        format = app.memo(Self.formatKey)
        kept = true
    }

    /// The start, kept nowhere.
    init() {
        step = nil
        showsAll = false
        kept = false
    }

    func keep(in app: AppModel, steps: [ChapterStep], format: String? = nil) {
        resumesAt = resume(in: steps)
        self.format = format
        guard kept else { return }
        app.setMemo(Self.resumesKey, resumesAt)
        app.setMemo(Self.formatKey, format)
        app.setMemo(Self.stepKey, step.map(String.init))
        app.setMemo(Self.allKey, showsAll ? "1" : nil)
    }

    private func resume(in steps: [ChapterStep]) -> String? {
        guard !showsAll, let step, let first = steps.first, step != first.number else { return nil }
        return steps.first { $0.number == step }?.mark
    }

    /// What the tile offers to continue at in this format: nothing where the solution was read in another, whose steps aren't these.
    func resumes(in format: String?) -> String? { format == self.format ? resumesAt : nil }

    /// Opening in another format than it was read in: the step kept is none of this one's, so it opens at its first.
    func startAgain(in format: String?) {
        if let read = self.format, read != format { step = nil }
    }

    /// The step on screen: the one kept, or the first when the kept one isn't there (a switch of format or language took it away).
    func shown(in steps: [ChapterStep]) -> Int? {
        if let step, steps.contains(where: { $0.number == step }) { return step }
        return steps.first?.number
    }
}

/// What the reader shows of a solution: its steps, each step's page, and what its top row says.
struct SolutionBook {
    var steps: [ChapterStep]
    /// The page for one step, or for all of them (nil).
    var page: (_ step: Int?) -> String
    /// The question's step, which Show all leaves out.
    var question: Int?
    /// The format it is read in (a Build or Codebase chapter).
    var format: String?
    /// The code languages the top row switches between: none where the page has its own buttons (DSA and SQL).
    var languages: [String] = []
    var language = "python"
    /// "No C++ version; shown in Python".
    var lacks: String?
    /// Where each step but the question's starts on the page of them all, in order, so the reader can follow its scroll.
    var sections: [PageSection] = []
    /// A step's page by the id of its section, where a place can name one (a story's).
    var pageOfSection: [String: Int] = [:]
    /// The page asks a question before each step's answer, which Think first holds back (a story's).
    var thinksFirst = false
}

extension AppModel {
    /// The format a question's solution opens in now, as far as it is the page's choice: nil for a question with one solution for all.
    func solutionFormat(of entry: CatalogEntry) -> String? {
        if entry.isBuild { return buildFormat(forQuestion: entry.id, offered: entry.formats)?.rawValue }
        if entry.isCodebase { return codebaseFormat(forQuestion: entry.id, offered: entry.codebaseFormats)?.rawValue }
        return nil
    }
}

extension ApproachSteps.Step {
    var chapterStep: ChapterStep { ChapterStep(number: number, title: title, help: title, detail: detail) }
}

extension PageSolution {
    /// The format picked on the question's page, which its place is kept with; nil in a room, whose format stays.
    @MainActor func format(app: AppModel) -> String? {
        switch kind {
        case .build(let entry, _, _), .codebase(let entry, _): app.solutionFormat(of: entry)
        case .approaches, .systemDesign, .story, .buildRoom: nil
        }
    }

    /// The steps and pages, in the reader's code language. `pageLanguage` is a DSA or SQL page's, from its first look: switched in
    /// the page, the page isn't written again. Nil where there is no solution to read.
    @MainActor func book(app: AppModel, language: String, pageLanguage: String, pages: SolutionPageCache, thinking: Bool = false) -> SolutionBook? {
        switch kind {
        case .story(let story, let question):
            let still = app.reducesAnimations
            return SolutionBook(steps: SystemDesignStoryPage.steps(story), page: { step in
                pages.page("story/\(thinking)/\(still)/\(step.map(String.init) ?? "all")") {
                    SystemDesignStoryPage.page(story, title: question.title, statement: question.statement, at: step, thinking: thinking, still: still)
                }
            }, question: 0, sections: SystemDesignStoryPage.followed(story), pageOfSection: SystemDesignStoryPage.pageNumbers(story), thinksFirst: true)
        case .approaches(let solution, let question, let hints):
            let steps = ApproachSteps.steps(solution, hints: hints.count, hasQuestion: question != nil)
            return SolutionBook(steps: steps.map(\.chapterStep), page: { step in
                pages.page("\(pageLanguage)/\(step.map(String.init) ?? "all")") {
                    ApproachPage.page(solution, steps: steps, step: step, question: question, hints: hints, language: pageLanguage)
                }
            }, question: question == nil ? nil : 0,
               sections: steps.filter { $0.kind != .question }.indices.map { PageSection(selector: "section.step", index: $0) })
        case .systemDesign(let chapter, let question):
            let steps = [ChapterStep(number: 0, title: "The question", help: "The question")] + chapter.readerSteps
            return SolutionBook(steps: steps, page: { step in
                pages.page(step.map(String.init) ?? "all") {
                    step == 0 ? SystemDesignChapter.questionStep(question) : SystemDesignChapter.solutionPage(chapter, step: step, wide: true)
                }
            }, question: 0, sections: chapter.steps.indices.map { PageSection(selector: "article > section", index: $0) })
        case .build(let entry, let question, let chapter):
            let picked = app.buildFormat(forQuestion: entry.id, offered: entry.formats)
            guard let shown = chapter.format(preferring: picked) else { return nil }
            let approach = question.solutions?.approaches.first
            let book = Self.solution(parts: chapter.parts(for: shown), reference: approach?.files ?? [:], code: approach?.code ?? [:], language: language)
            if let story = question.buildStory, !story.sections.isEmpty {
                return Self.book(story, title: entry.title, statement: question.statement ?? "", format: shown, solution: book, reader: language,
                                 languages: Self.languages(approach?.files ?? [:]), pages: pages, thinking: thinking, still: app.reducesAnimations)
            }
            return SolutionBook(steps: book.steps.map { ChapterStep(number: $0.number, title: $0.title, help: $0.title) },
                                page: { step in pages.page("\(shown.rawValue)/\(book.language)/\(step ?? 0)") { book.page(step: step) } },
                                format: shown.title, languages: Self.languages(approach?.files ?? [:]), language: book.language,
                                lacks: BuildSolution.lacksNote(reader: language, shown: book.language), sections: book.sections)
        case .codebase(let entry, let heldBack):
            let picked = app.codebaseFormat(forQuestion: entry.id, offered: entry.codebaseFormats)
            let shown = ([picked].compactMap { $0 } + entry.codebaseFormats).first { !(heldBack.chapter?.formats[$0.rawValue]?.parts ?? []).isEmpty }
            guard let shown, let unfilled = heldBack.chapter?.formats[shown.rawValue]?.parts else { return nil }
            // The chapter names files and methods: it is read with the names of the language it is shown in.
            let shownLanguage = Self.solution(parts: unfilled, reference: heldBack.reference.files, code: heldBack.reference.code, language: language).language
            let parts = heldBack.rendered(in: CodeLanguage(rawValue: shownLanguage) ?? .python).chapter?.formats[shown.rawValue]?.parts ?? unfilled
            let book = Self.solution(parts: parts, reference: heldBack.reference.files, code: heldBack.reference.code, language: language)
            return SolutionBook(steps: book.steps.map { ChapterStep(number: $0.number, title: $0.title, help: $0.title) },
                                page: { step in pages.page("\(shown.rawValue)/\(book.language)/\(step ?? 0)") { book.page(step: step) } },
                                format: shown.title, languages: Self.languages(heldBack.reference.files), language: book.language,
                                sections: book.sections)
        case .buildRoom(let build, let reader, let story):
            guard build.hasSolution else { return nil }
            let book = build.solution(language: reader)
            if let story, !story.sections.isEmpty {
                return Self.book(story, title: build.problem.title, statement: build.problem.statement, format: build.format, solution: book,
                                 reader: reader.rawValue, languages: [], pages: pages, thinking: thinking, still: app.reducesAnimations)
            }
            return SolutionBook(steps: book.steps.map { ChapterStep(number: $0.number, title: $0.title, help: $0.title) },
                                page: { step in build.solutionPage(language: reader, step: step) },
                                format: build.format.title, language: book.language,
                                lacks: BuildSolution.lacksNote(reader: reader.rawValue, shown: book.language), sections: book.sections)
        }
    }

    /// A Build question's story as one of its formats shows it, read as a design question's is, with the code in `solution`'s
    /// language and its reference project the last page.
    @MainActor static func book(_ whole: SystemDesignStory, title: String, statement: String, format: BuildFormat, solution: BuildSolution,
                                reader: String, languages: [String], pages: SolutionPageCache, thinking: Bool, still: Bool) -> SolutionBook {
        let story = whole.shown(in: format.rawValue)
        let code = SystemDesignStoryPage.Code(language: solution.language, reference: solution.reference ?? [:], entry: solution.entry)
        return SolutionBook(steps: SystemDesignStoryPage.steps(story, code: code), page: { step in
            pages.page("story/\(format.rawValue)/\(code.language)/\(thinking)/\(still)/\(step.map(String.init) ?? "all")") {
                SystemDesignStoryPage.page(story, title: title, statement: statement, at: step, thinking: thinking, still: still, code: code)
            }
        }, question: 0, format: format.title, languages: languages, language: code.language,
           lacks: BuildSolution.lacksNote(reader: reader, shown: code.language), sections: SystemDesignStoryPage.followed(story, code: code),
           pageOfSection: SystemDesignStoryPage.pageNumbers(story), thinksFirst: true)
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

/// A solution across the whole window, a step at a time: the steps listed on the left, one step's page (or all of them) on the right,
/// the step before and after at its foot. The sidebar, the page's Back row, its title and its tabs step aside, as a room's do; a
/// practice room's code and clock wait underneath. Back or Esc brings back what was under it, with the place kept.
struct FullSolutionWindow: View {
    let app: AppModel
    let solution: PageSolution
    let close: () -> Void
    @State private var expanded: ExpandedFigure?
    /// The same choice every solution keeps; a language the reference lacks reads as Python.
    @AppStorage("question.solutionLanguage") private var language = "python"
    @State private var pageLanguage: String?
    @State private var pages = SolutionPageCache()
    /// With every step shown, where the page has been scrolled to, and the step last pressed in the list to go to.
    @State private var scroll = PageScroll(fraction: 0, section: 0)
    @State private var jump: SectionJump?
    /// Each step's question first, its answer on a tap (a story's pages).
    @AppStorage("question.thinkFirst") private var thinkFirst = false
    @Environment(\.colorScheme) private var colorScheme

    var body: some View {
        let book = solution.book(app: app, language: language, pageLanguage: pageLanguage ?? language, pages: pages, thinking: thinkFirst)
        VStack(spacing: 0) {
            RoomTopRow {
                HStack(spacing: 8) {
                    backButton
                    KeyHint("Esc")
                }
            } centre: {
                EmptyView()
            } trailing: {
                if let book { controls(book) }
            }
            .titleBarRow()
            // Above the reader: on macOS 26 the list's scroll view reaches up under the toolbar for its edge effect and, drawn
            // over the row, took Back's clicks.
            .zIndex(1)
            Group {
                if let book, !book.steps.isEmpty {
                    reader(book)
                } else {
                    NoSolutionYet()
                }
            }
            .panel()
            .padding([.horizontal, .bottom], Metrics.gutter)
        }
        // Esc is the figure's while it is open.
        .disabled(expanded != nil)
        .background(Palette.base)
        .overlay {
            if let expanded {
                ExpandedFigureView(figure: expanded) { self.expanded = nil }
            }
        }
        .ignoresSafeArea()
        .onAppear {
            if pageLanguage == nil { pageLanguage = language }
            // A section asked for by its id opens at its page.
            if let section = solution.place.section {
                solution.place.section = nil
                if let page = book?.pageOfSection[section] {
                    solution.place.showsAll = false
                    solution.place.step = page
                }
            }
        }
        // Also as it opens: a place set before it did (a section, a tour's step) is kept too.
        .onChange(of: solution.place.step, initial: true) { solution.place.keep(in: app, steps: book?.steps ?? [], format: solution.format(app: app)) }
        .onChange(of: solution.place.showsAll) {
            solution.place.keep(in: app, steps: book?.steps ?? [], format: solution.format(app: app))
            scroll = PageScroll(fraction: 0, section: 0)
            jump = nil
        }
    }

    @ViewBuilder private var backButton: some View {
        if let back = solution.back {
            Button(action: close) {
                HStack(spacing: 5) {
                    Image(systemName: "chevron.left").font(.ui(11, .bold))
                    Text(back).lineLimit(1)
                }
            }
            .buttonStyle(.opengrind(.ghost, flush: .leading))
            .help("\(back) (Esc)")
            .keyboardShortcut(.cancelAction)
        } else {
            BackLink(title: solution.title, shortcut: "Esc", compresses: true, action: close)
                .keyboardShortcut(.cancelAction)
        }
    }

    /// The theme switch, the step's own controls, the switch between one and all, and Practice.
    @ViewBuilder private func controls(_ book: SolutionBook) -> some View {
        ThemeSwitchButton(app: app)
        if let format = book.format {
            Text(format).font(.ui(12.5, .medium)).foregroundStyle(Palette.label2).lineLimit(1).fixedSize()
        }
        if book.languages.count > 1 {
            ChoiceTrack(options: book.languages, selection: Binding(get: { book.language }, set: { language = $0 }),
                        title: { CodeLanguage(rawValue: $0)?.displayName ?? $0 }, compact: true)
                .fixedSize()
        }
        if let note = book.lacks {
            Text(note).font(.ui(12)).foregroundStyle(Palette.label3).lineLimit(1)
        }
        ChoiceTrack(options: [false, true], selection: Binding(get: { solution.place.showsAll }, set: { solution.place.showsAll = $0 }),
                    title: { $0 ? "Show all" : "One at a time" }, compact: true)
            .fixedSize()
        if book.thinksFirst {
            ThinkFirstToggle(isOn: $thinkFirst)
        }
        if let practice = solution.practice {
            Button(action: practice) {
                HStack(spacing: 7) {
                    Text("Practice")
                    KeyHint("⌘↩", style: .onAccent)
                }
            }
            .buttonStyle(.opengrind(.primary, .small))
            .keyboardShortcut(.return, modifiers: .command)
            .help("Practice this question (⌘↩)")
            .fixedSize()
        }
    }

    private func reader(_ book: SolutionBook) -> some View {
        let place = solution.place
        let showsAll = place.showsAll
        let shown = place.shown(in: book.steps) ?? 0
        let listed = showsAll ? book.steps.filter { $0.number != book.question } : book.steps
        let index = book.steps.firstIndex { $0.number == shown } ?? 0
        // With every step shown, the list and the bar follow the page's scroll, and a step in the list scrolls the page to it.
        let following = showsAll && book.sections.count == listed.count
        let read = following ? listed[min(max(scroll.section, 0), listed.count - 1)].number : nil
        return HStack(spacing: 0) {
            SolutionRail(category: solution.category, title: solution.title, steps: listed, question: book.question,
                         current: showsAll ? read : shown, heading: showsAll ? "On this page" : nil) { number in
                if following, let at = listed.firstIndex(where: { $0.number == number }) {
                    jump = SectionJump(section: at)
                } else {
                    place.showsAll = false
                    place.step = number
                }
            }
            .frame(width: 264)
            Hairline(vertical: true)
            VStack(spacing: 0) {
                GeometryReader { proxy in
                    ZStack(alignment: .leading) {
                        Palette.raised2
                        Palette.accent.frame(width: proxy.size.width * (showsAll ? (following ? CGFloat(scroll.fraction) : 1)
                                                                        : CGFloat(index + 1) / CGFloat(book.steps.count)))
                    }
                }
                .frame(height: 2)
                .animation(.easeOut(duration: 0.2), value: index)
                SystemDesignPageView(html: book.page(showsAll ? nil : shown), dark: colorScheme == .dark,
                                     onExpand: { expanded = $0 }, onLanguage: { language = $0 },
                                     sections: following ? book.sections : [], onScroll: { scroll = $0 }, jump: jump,
                                     takesFocus: expanded == nil)
                    .frame(maxWidth: .infinity, maxHeight: .infinity)
                if !showsAll {
                    SolutionFoot(previous: index > 0 ? book.steps[index - 1] : nil,
                                 next: index + 1 < book.steps.count ? book.steps[index + 1] : nil) { place.step = $0 }
                }
            }
        }
    }
}

/// Think first, in the reader's top row: on, each step of a story shows its question and keeps its answer, and what it adds to the
/// map, until Show the answer.
struct ThinkFirstToggle: View {
    @Binding var isOn: Bool

    var body: some View {
        Button { isOn.toggle() } label: {
            HStack(spacing: 6) {
                Image(systemName: isOn ? "lightbulb.fill" : "lightbulb").font(.ui(11.5, .medium))
                Text("Think first")
            }
            .foregroundStyle(isOn ? Palette.accentText : Palette.label2)
        }
        .buttonStyle(.opengrind(isOn ? .secondary : .ghost, .small))
        .fixedSize()
        .help("Each step asks its question first; its answer opens on a tap")
        .accessibilityAddTraits(isOn ? .isSelected : [])
    }
}

/// The steps down the left of the whole window: what it is the solution of, the question's title, and a row per step, the one read
/// now lit and those before it ticked. A click goes to that step.
struct SolutionRail: View {
    let category: String
    let title: String
    let steps: [ChapterStep]
    /// The question's step, which shows a Q for its number.
    let question: Int?
    /// The step read now; with all of them shown, the one scrolled to.
    let current: Int?
    /// Over the rows when they aren't steps to go through ("On this page").
    var heading: String?
    let go: (Int) -> Void

    var body: some View {
        let currentIndex = current.flatMap { number in steps.firstIndex { $0.number == number } }
        ScrollView {
            VStack(alignment: .leading, spacing: 0) {
                SectionLabel("Solution · \(category)")
                Text(title)
                    .font(.ui(15, .semibold))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                    .padding(.top, 6)
                if let heading {
                    SectionLabel(heading).padding(.top, 18)
                }
                VStack(spacing: 2) {
                    ForEach(Array(steps.enumerated()), id: \.element.id) { index, step in
                        let state: SolutionRailRow.Mark = step.number == current ? .current
                            : (currentIndex.map { index < $0 } ?? false) ? .done : .ahead
                        if let heading = step.heading {
                            SectionLabel(heading).frame(maxWidth: .infinity, alignment: .leading).padding(.top, 14).padding(.bottom, 4).padding(.leading, 8)
                        }
                        SolutionRailRow(step: step, badge: step.number == question ? "Q" : step.mark, mark: state) { go(step.number) }
                    }
                }
                .padding(.top, heading == nil ? 16 : 8)
            }
            .padding(.horizontal, 14)
            .padding(.vertical, 18)
            .frame(maxWidth: .infinity, alignment: .leading)
        }
        .background(Palette.sunken)
    }
}

struct SolutionRailRow: View {
    enum Mark { case done, current, ahead }

    let step: ChapterStep
    let badge: String
    let mark: Mark
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 7, style: .continuous)
        Button(action: action) {
            HStack(alignment: .top, spacing: 10) {
                badgeView
                VStack(alignment: .leading, spacing: 2) {
                    Text(step.title)
                        .font(.ui(13, mark == .current ? .semibold : .regular))
                        .foregroundStyle(mark == .ahead ? Palette.label2 : Palette.label)
                        .fixedSize(horizontal: false, vertical: true)
                    if let detail = step.detail {
                        Text(detail).font(.mono(11.5)).foregroundStyle(Palette.label3).lineLimit(1)
                    }
                }
                .padding(.top, 1)
                Spacer(minLength: 0)
            }
            .padding(.horizontal, 8)
            .padding(.vertical, 7)
            .background(mark == .current ? Palette.accentTint : (hovering ? Palette.fill : .clear), in: shape)
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityLabel(step.detail.map { "\(step.title), \($0)" } ?? step.title)
        .accessibilityAddTraits(mark == .current ? .isSelected : [])
    }

    @ViewBuilder private var badgeView: some View {
        let shape = RoundedRectangle(cornerRadius: 6, style: .continuous)
        switch mark {
        case .current:
            Text(badge.isEmpty ? "•" : badge).font(.mono(11, .semibold)).foregroundStyle(Palette.onAccent)
                .frame(width: 20, height: 20).background(Palette.accent, in: shape)
        case .done:
            Image(systemName: "checkmark").font(.ui(9.5, .bold)).foregroundStyle(Palette.positive)
                .frame(width: 20, height: 20).background(Palette.positiveFill, in: shape)
        case .ahead where badge.isEmpty:
            // A section that isn't a step: a dot where a step has its number.
            Circle().fill(Palette.line2).frame(width: 6, height: 6).frame(width: 20, height: 20)
        case .ahead:
            Text(badge).font(.mono(11, .medium)).foregroundStyle(Palette.label2)
                .frame(width: 20, height: 20).background(Palette.panel, in: shape)
                .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
        }
    }
}

/// The foot of a step's page: the step before, how the arrow keys move, the step after. ← and → move too.
struct SolutionFoot: View {
    let previous: ChapterStep?
    let next: ChapterStep?
    let go: (Int) -> Void

    var body: some View {
        VStack(spacing: 0) {
            Hairline()
            ZStack {
                HStack(spacing: 6) {
                    KeyHint("←")
                    KeyHint("→")
                    Text("move between steps").font(.ui(12)).foregroundStyle(Palette.label3)
                }
                HStack {
                    if let previous {
                        Button { go(previous.number) } label: {
                            HStack(spacing: 5) { Image(systemName: "chevron.left").font(.ui(10, .bold)); Text(previous.title).lineLimit(1) }
                        }
                        .buttonStyle(.opengrind(.ghost, .small))
                        .keyboardShortcut(KeyboardShortcut(.leftArrow, modifiers: []))
                        .help("\(previous.title) (←)")
                        .frame(maxWidth: 260, alignment: .leading)
                    }
                    Spacer(minLength: 200)
                    if let next {
                        Button { go(next.number) } label: {
                            HStack(spacing: 5) { Text(next.title).lineLimit(1); Image(systemName: "chevron.right").font(.ui(10, .bold)) }
                                .foregroundStyle(Palette.accentText)
                        }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .keyboardShortcut(KeyboardShortcut(.rightArrow, modifiers: []))
                        .help("\(next.title) (→)")
                        .frame(maxWidth: 260, alignment: .trailing)
                    }
                }
            }
            .padding(.horizontal, 20)
            .frame(height: 50)
        }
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
