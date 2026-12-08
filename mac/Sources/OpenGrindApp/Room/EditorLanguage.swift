import OpenGrindCore
import OpenGrindRunner
import OpenGrindSession
import SwiftUI

/// The editor's language and a draft per language, for one interview or practice attempt.
///
/// Switching never translates and never loses code: the language being left keeps exactly what
/// was on screen, and the one being opened shows its own earlier draft, or its starter code the
/// first time. Plain logic, tested without an editor.
struct EditorDrafts: Equatable {
    /// The language the session started in.
    let startLanguage: CodeLanguage
    /// The language on screen now.
    private(set) var language: CodeLanguage
    /// Each language's starter code (the signature with an empty body).
    let starters: [CodeLanguage: String]
    /// The code of languages not on screen, as they were left.
    private(set) var stored: [CodeLanguage: String] = [:]
    /// Where the caret was in each language not on screen, as it was left.
    private(set) var carets: [CodeLanguage: EditorCaret] = [:]
    /// A switch waiting for the candidate to confirm it.
    private(set) var pending: CodeLanguage?
    /// Every switch so far, in order.
    private(set) var switches: [LanguageSwitch] = []

    init(language: CodeLanguage, starters: [CodeLanguage: String]) {
        startLanguage = language
        self.language = language
        self.starters = starters
    }

    /// The starter code of every language for `problem`, indented by `indentSize` spaces a step (Settings › Editor).
    static func starters(for problem: ProblemDossier, indentSize: Int = 4) -> [CodeLanguage: String] {
        // A SQL question is answered in SQL only; every other question in a programming language.
        let languages = problem.sql != nil ? [CodeLanguage.sql] : CodeLanguage.programming
        // A project (Build, a Build round, a Codebase round) keeps its files as written: its starts mark changes against them.
        let indent = problem.isBuild || problem.isBuildRound || problem.codebaseRound != nil ? 4 : indentSize
        return Dictionary(uniqueKeysWithValues: languages.map {
            ($0, LocalCodeRunner.reindented(ProblemCatalog.starterCode(for: problem, language: $0), indentSize: indent))
        })
    }

    func starter(for language: CodeLanguage) -> String { starters[language] ?? "" }

    /// The languages this question can be answered in, in the usual order.
    var available: [CodeLanguage] { CodeLanguage.allCases.filter { starters[$0] != nil } }

    /// What switching to `language` would open: its earlier draft, else its starter.
    func code(for language: CodeLanguage) -> String { stored[language] ?? starter(for: language) }

    /// `code` is no longer the current language's starter (whitespace at either end, and at the end of a line, aside).
    func isEdited(_ code: String) -> Bool {
        Self.comparable(code) != Self.comparable(starter(for: language))
    }

    /// Another language holds code of the candidate's own, kept from an earlier visit.
    func hasDraft(_ language: CodeLanguage) -> Bool {
        guard language != self.language, let code = stored[language] else { return false }
        return Self.comparable(code) != Self.comparable(starter(for: language))
    }

    /// A text as two are compared for "edited": a starter's indented empty line is the same as the empty line an editor or a
    /// person may leave of it, so only spaces at a line's end and at either end of the text are let go.
    static func comparable(_ code: String) -> String {
        code.split(separator: "\n", omittingEmptySubsequences: false)
            .map { line in line.prefix(line.count - line.reversed().prefix { " \t\r".contains($0) }.count) }
            .joined(separator: "\n")
            .trimmingCharacters(in: .whitespacesAndNewlines)
    }

    /// Where the caret goes when `code` opens in `language`: where the code goes in its starter, where it was left in a draft
    /// met again, else the end of code of their own.
    func caret(for language: CodeLanguage, code: String) -> EditorCaret {
        if Self.comparable(code) == Self.comparable(starter(for: language)) { return .start }
        return carets[language] ?? .end
    }

    /// Where a project's file opens: where its code goes when it is its starter's own text (a file the starter has none of is the
    /// person's), else the end, as for code of their own. Placing it is no edit.
    static func projectCaret(code: String, starter: String?) -> EditorCaret {
        guard let starter, comparable(code) == comparable(starter) else { return .end }
        return .start
    }

    enum Decision: Equatable {
        /// The language is already the current one.
        case unchanged
        /// The code on screen is the candidate's own: ask first.
        case confirm(CodeLanguage)
        /// Nothing to lose sight of (the starter is on screen): switch at once.
        case switchNow(CodeLanguage)
    }

    /// The candidate picked `target` with `codeOnScreen` in the editor.
    mutating func request(_ target: CodeLanguage, codeOnScreen: String) -> Decision {
        guard target != language else {
            pending = nil
            return .unchanged
        }
        if isEdited(codeOnScreen) {
            pending = target
            return .confirm(target)
        }
        pending = nil
        return .switchNow(target)
    }

    mutating func cancel() { pending = nil }

    /// A Codebase room with work in it: another language is a new attempt, so it waits for the candidate to say yes.
    mutating func askToStartOver(in target: CodeLanguage) {
        pending = target == language ? nil : target
    }

    /// Switches to `target`, keeping `leaving` (the code on screen) as the current language's
    /// draft, with the caret where it was (`caret`), and returns the code the editor shows now.
    mutating func switchTo(_ target: CodeLanguage, leaving: String, caret: EditorCaret? = nil, at time: TimeInterval) -> String {
        pending = nil
        guard target != language else { return leaving }
        stored[language] = leaving
        carets[language] = caret
        switches.append(LanguageSwitch(at: time, from: language, to: target))
        language = target
        return stored.removeValue(forKey: target) ?? starter(for: target)
    }

    /// A walkthrough's solution on screen moves to `target`: the language changes, and nothing on screen is kept as a draft,
    /// since it is the teacher's code.
    mutating func showSolution(in target: CodeLanguage, at time: TimeInterval) {
        pending = nil
        guard target != language else { return }
        switches.append(LanguageSwitch(at: time, from: language, to: target))
        language = target
    }

    /// The drafts of languages other than the current one that hold the candidate's own code,
    /// in `CodeLanguage` order: what is kept in the session folder beside the final code.
    var otherDrafts: [CodeDraft] {
        CodeLanguage.allCases.filter(hasDraft).map { CodeDraft(language: $0, code: stored[$0] ?? "") }
    }
}

/// A room whose editor can change language: the interview's and practice's.
@MainActor
protocol LanguageSwitching: AnyObject, Observable {
    var drafts: EditorDrafts { get }
    /// False while a run is going, a switch is being made, or the session is over.
    var canSwitchLanguage: Bool { get }
    /// The file the code's tab names, when it isn't the language's usual one.
    var codeTabFile: String? { get }
    /// The languages the picker lists: the question's own. A Codebase room lists only the languages its project comes in.
    var offeredLanguages: [CodeLanguage] { get }
    /// Choosing another language ends this attempt and opens a new one (a Codebase room after work): the picker marks the other
    /// languages "Starts over" and the bar asks in those words.
    var languageStartsOver: Bool { get }
    /// What the picker and the bar call a language: its name, or an app task's framework (Spring Boot for Java).
    func languageTitle(_ language: CodeLanguage) -> String
    /// The candidate picked a language in the tab row.
    func requestLanguage(_ language: CodeLanguage)
    func confirmLanguageSwitch()
    func cancelLanguageSwitch()
    /// The menu ends with Reset to starter code: a room whose code is one file (a DSA or SQL question), while it can be typed in.
    var offersResetToStarter: Bool { get }
    /// Puts the language's starter back as one edit, so ⌘Z brings their code back. No question asked: nothing is lost.
    func resetToStarter()
}

extension LanguageSwitching {
    var codeTabFile: String? { nil }
    var offeredLanguages: [CodeLanguage] { drafts.available }
    var languageStartsOver: Bool { false }
    func languageTitle(_ language: CodeLanguage) -> String { language.displayName }
    var offersResetToStarter: Bool { false }
    func resetToStarter() {}
}

/// A row of the language menu: a language, or Reset to starter code under them.
enum LanguageMenuChoice: Hashable {
    case language(CodeLanguage)
    case resetToStarter
}

/// The editor's tab, "solution.py · Python 3", as the language picker: the file chip, the
/// language and a small chevron. Quiet until hovered, like the rest of the tab row; the list
/// opens under it (`Dropdown`), each language with its file and whether it holds a draft.
struct LanguagePicker<Model: LanguageSwitching>: View {
    let model: Model

    var body: some View {
        let language = model.drafts.language
        Dropdown(
            title: "Language", items: items, selection: LanguageMenuChoice.language(language), listWidth: 236, filterable: false,
            identifier: "Language", chrome: false, onChoose: { choice in
                switch choice {
                case .language(let language): model.requestLanguage(language)
                case .resetToStarter: model.resetToStarter()
                }
            }
        ) {
            LanguageTabFace(language: language, title: model.languageTitle(language), file: model.codeTabFile, enabled: model.canSwitchLanguage)
        }
        .disabled(!model.canSwitchLanguage)
        .help(model.canSwitchLanguage ? "Change the language" : "The language can't change while code is running")
    }

    private var items: [DropdownItem<LanguageMenuChoice>] {
        let installed = AppModel.current?.toolchains.map { Set($0.runnable) }
        let languages = model.offeredLanguages.map { language in
            let missing = language != .sql && (installed.map { !$0.contains(language) } ?? false)
            return DropdownItem(
                id: LanguageMenuChoice.language(language), title: model.languageTitle(language),
                detail: missing ? "can't run here" : model.codeTabFile == nil ? RoomTitle.fileName(language) : nil, detailMono: !missing,
                detailTone: missing ? .warning : nil,
                badges: model.languageStartsOver && language != model.drafts.language ? [DropdownBadge(text: "Starts over")]
                    : model.drafts.hasDraft(language) ? [DropdownBadge(text: "Draft")] : [])
        }
        guard model.offersResetToStarter else { return languages }
        // Under a rule (a group with no name): a command, not another language.
        return languages + [DropdownItem(id: .resetToStarter, kind: .action, title: "Reset to starter code", systemImage: "arrow.counterclockwise", group: "")]
    }
}

/// The face of the picker: the room's file chip, then the language and a chevron.
private struct LanguageTabFace: View {
    let language: CodeLanguage
    let title: String
    var file: String?
    let enabled: Bool
    @State private var hovering = false

    var body: some View {
        HStack(spacing: 10) {
            RoomTitle(language: language, file: file)
            HStack(spacing: 5) {
                Text(title)
                    .font(.ui(12))
                    .foregroundStyle(hovering ? Palette.label2 : Palette.label3)
                Image(systemName: "chevron.down")
                    .font(.ui(8.5, .semibold))
                    .foregroundStyle(hovering ? Palette.label2 : Palette.glyph3)
            }
            .padding(.trailing, 8)
        }
        .padding(2)
        .background(hovering ? Palette.fill : .clear, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
        .contentShape(Rectangle())
        .onHover { hovering = $0 && enabled }
        .animation(.easeOut(duration: 0.12), value: hovering)
        .accessibilityElement(children: .combine)
    }
}

/// "Switch to Java? Your Python 3 code stays here as a draft." A quiet strip under the tab row
/// rather than an alert or a popover: nothing is lost either way, so it only has to make sure
/// the switch was meant. It is SwiftUI in the panel, not over the web view, so the tour sees it.
struct LanguageSwitchBar<Model: LanguageSwitching>: View {
    let model: Model

    var body: some View {
        if let target = model.drafts.pending {
            let current = model.drafts.language
            VStack(spacing: 0) {
                HStack(spacing: 10) {
                    Image(systemName: "arrow.left.arrow.right")
                        .font(.ui(11, .semibold))
                        .foregroundStyle(Palette.accentText)
                    (Text(model.languageStartsOver ? "Start over in " : "Switch to ") + Text(model.languageTitle(target)).fontWeight(.semibold) + Text("?"))
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label)
                        .fixedSize()
                    Text(note(from: current, to: target))
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(1)
                        .truncationMode(.tail)
                    Spacer(minLength: 8)
                    Button("Stay in \(model.languageTitle(current))") { model.cancelLanguageSwitch() }
                        .buttonStyle(.opengrind(.ghost, .small))
                        .fixedSize()
                    Button(model.languageStartsOver ? "Start over" : "Switch") { model.confirmLanguageSwitch() }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .fixedSize()
                        .disabled(!model.canSwitchLanguage)
                }
                .padding(.leading, 14)
                .padding(.trailing, 8)
                .frame(height: 38)
                .background(Palette.accentTint.opacity(0.55))
                Hairline()
            }
            .transition(.move(edge: .top).combined(with: .opacity))
            .accessibilityElement(children: .contain)
            .accessibilityLabel(Text(verbatim: (model.languageStartsOver ? "Start over in " : "Switch to ") + model.languageTitle(target) + "?"))
        }
    }

    private func note(from current: CodeLanguage, to target: CodeLanguage) -> String {
        if model.languageStartsOver { return "This practice is kept unfinished, to resume." }
        return "Your \(model.languageTitle(current)) code stays here as a draft."
    }
}

extension SessionHistoryEntry {
    /// "Python 3", or "Python 3 → Java" for a session whose editor was switched: practice
    /// records every switch, an interview's outcome only the final language.
    var languageLabel: String {
        if let switches = practice?.languageSwitches, !switches.isEmpty {
            return switches.path(startingWith: record.language).map(\.displayName).joined(separator: " → ")
        }
        guard language != record.language else { return record.language.displayName }
        return "\(record.language.displayName) → \(language.displayName)"
    }
}

extension ReportDocument {
    /// "Java", or "Python 3 → Java" when the editor was switched.
    var languageLabel: String {
        startLanguage.map { "\($0.displayName) → \(language.displayName)" } ?? language.displayName
    }

    /// "Also drafted in Python 3; the draft is in the session folder." Nil without other drafts.
    var draftsNote: String? {
        guard !otherDrafts.isEmpty else { return nil }
        let names = otherDrafts.map(\.language.displayName).joined(separator: ", ")
        return "Also drafted in \(names); kept in the session folder, under drafts."
    }
}
