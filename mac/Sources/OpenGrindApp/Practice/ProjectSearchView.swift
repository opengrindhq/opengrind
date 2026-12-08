import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// A project room's Search view and Go to file: what was typed, the toggles, what was found, and whether the palette is up. It lives
/// as long as the room, so switching the tree's column to Files and back keeps the search.
@Observable @MainActor
final class ProjectFinder {
    /// What the tree's column shows: the files, Search, or the files changed since the room started.
    enum Column: Equatable { case files, search, changes }

    var column = Column.files
    /// The tree's column shows Search, not the files.
    var showsSearch: Bool {
        get { column == .search }
        set { column = newValue ? .search : .files }
    }
    /// The file whose changes are on screen over the editor, opened from the Changes list or the tree.
    var diffPath: String?
    /// The file whose Revert waits for the person's yes.
    var revertAsked: String?
    /// Why the last Revert couldn't be done, for the room to say.
    var revertProblem: String?
    var query = ""
    var options = ProjectSearch.Options()
    private(set) var results = ProjectSearch.Results()
    /// Files folded in the results.
    var folded: Set<String> = []
    /// The result last opened, "path:line", marked in the list.
    var opened: String?
    /// Goes up to put the keyboard in the search field (⇧⌘F).
    var focusRequest = 0
    /// The name whose uses the column lists in place of a search (Find usages); nil while it searches.
    private(set) var usagesOf: String?
    /// Go to file (⌘P).
    var quickOpenShown = false
    var quickQuery = ""
    var quickSelection = 0

    /// The Search view's column: wider than the tree, for the lines.
    static let searchWidth: CGFloat = 272

    /// The newest search asked for; an older one that ends later is dropped.
    @ObservationIgnored private var searchID = 0

    /// Searches `files` off the main actor, so a pattern that backtracks for its whole budget never stops the window; only the newest
    /// search's results are kept.
    func search(_ files: [String: String]) async {
        // Find usages' list stays until it is closed: an edit somewhere doesn't swap it for the search.
        guard usagesOf == nil else { return }
        searchID += 1
        let id = searchID, query = query, options = options
        let found = await Task.detached(priority: .userInitiated) { ProjectSearch.run(query, options: options, files: files) }.value
        if id == searchID { results = found }
    }

    /// Find usages: the column lists the uses of `name`, grouped by file as a search's hits are.
    func showUsages(of name: String, _ found: ProjectSearch.Results) {
        searchID += 1
        usagesOf = name
        results = found
        folded = []
        opened = nil
    }

    /// Back to the search, as it was typed.
    func closeUsages() {
        guard usagesOf != nil else { return }
        usagesOf = nil
        results = ProjectSearch.Results()
    }

    /// Go to file's list: with nothing typed, the open files first, then the rest by path.
    func quickList(_ files: BuildFiles) -> [String] {
        let all = files.project.files.keys.sorted()
        let open = files.openFiles.filter { files.project.files[$0] != nil }
        return QuickOpen.rank(quickQuery, paths: open + all.filter { !open.contains($0) })
    }
}

/// The column's switch: Files, Search or Changes, as an editor's side bar has them.
struct ProjectColumnSwitch: View {
    let finder: ProjectFinder

    var body: some View {
        HStack(spacing: 2) {
            IconButton(systemImage: "doc.on.doc", label: "Files", help: "Files", isOn: finder.column == .files, size: 24, iconSize: 11.5) {
                finder.column = .files
            }
            IconButton(systemImage: "magnifyingglass", label: "Search", help: "Search in files (⇧⌘F)", isOn: finder.column == .search, size: 24, iconSize: 11.5) {
                finder.showsSearch = true
                finder.focusRequest += 1
            }
            IconButton(systemImage: "plusminus", label: "Changes", help: "Your changes since the start", isOn: finder.column == .changes, size: 24, iconSize: 11.5) {
                finder.column = .changes
            }
        }
    }
}

/// Search across the project's files: the query with its three toggles, a line of counts, and the hits grouped by file. A click opens
/// the file at the line with the hit selected.
struct ProjectSearchPanel: View {
    let model: PracticeModel
    let files: BuildFiles
    @Bindable var finder: ProjectFinder
    @FocusState private var focused: Bool

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 6) {
                ProjectColumnSwitch(finder: finder)
                SectionLabel("Search")
                Spacer(minLength: 0)
            }
            .padding(.leading, 6)
            .padding(.trailing, 4)
            .frame(height: 34)
            Hairline()
            Group {
                if let name = finder.usagesOf { usagesHeader(name) } else { field }
            }
                .padding(.horizontal, 8)
                .padding(.top, 8)
            summary
                .padding(.horizontal, 12)
                .padding(.top, 7)
                .padding(.bottom, 5)
            ScrollView {
                VStack(alignment: .leading, spacing: 1) {
                    ForEach(finder.results.files) { file in
                        fileRow(file)
                        if !finder.folded.contains(file.path) {
                            ForEach(file.matches, id: \.line) { match in matchRow(file.path, match) }
                        }
                    }
                }
                .padding(.horizontal, 5)
                .padding(.bottom, 8)
            }
        }
        .background(Palette.panel)
        // Typing, a toggle, or an edit in the files searches again, a moment after the last change.
        .task(id: SearchKey(query: finder.query, options: finder.options, files: files.project.files, usagesOf: finder.usagesOf)) {
            try? await Task.sleep(for: .milliseconds(120))
            guard !Task.isCancelled else { return }
            await model.searchProject()
        }
        .task(id: finder.focusRequest) {
            // A field arriving with its column can't hold the focus at once.
            for _ in 0..<6 where !focused {
                focused = true
                try? await Task.sleep(for: .milliseconds(50))
            }
        }
    }

    private struct SearchKey: Equatable {
        var query: String
        var options: ProjectSearch.Options
        var files: [String: String]
        var usagesOf: String?
    }

    /// Find usages' title in the field's place: the name, and a way back to the search.
    private func usagesHeader(_ name: String) -> some View {
        HStack(spacing: 6) {
            (Text("Usages of ").font(.ui(12.5)).foregroundColor(Palette.label2) + Text(name).font(.mono(12.5, .semibold)).foregroundColor(Palette.label))
                .lineLimit(1)
                .truncationMode(.middle)
            Spacer(minLength: 4)
            IconButton(systemImage: "xmark", label: "Back to search", help: "Back to the search", size: 22, iconSize: 10) {
                finder.closeUsages()
                finder.focusRequest += 1
            }
        }
        .padding(.leading, 6)
        .frame(height: 30)
        .accessibilityElement(children: .contain)
    }

    private var field: some View {
        FieldChrome(height: 30) {
            HStack(spacing: 4) {
                PromptedField("Search", text: $finder.query, prompt: "Search", well: false)
                    .font(.ui(12.5))
                    .focused($focused)
                    .onSubmit { Task { await model.searchProject() } }
                    .onKeyPress(.escape) {
                        guard !finder.query.isEmpty else { return .ignored }
                        finder.query = ""
                        return .handled
                    }
                toggle("Aa", "Match case", isOn: $finder.options.matchCase)
                toggle("ab", "Match whole word", isOn: $finder.options.wholeWord, underline: true)
                toggle(".*", "Use regular expression", isOn: $finder.options.regex)
            }
        }
        .padding(.trailing, -5)
    }

    private func toggle(_ glyph: String, _ label: String, isOn: Binding<Bool>, underline: Bool = false) -> some View {
        Button { isOn.wrappedValue.toggle() } label: {
            Text(glyph)
                .font(.mono(11, .semibold))
                .underline(underline)
                .foregroundStyle(isOn.wrappedValue ? Palette.accentText : Palette.label3)
                .frame(width: 22, height: 20)
                .background(isOn.wrappedValue ? Palette.accentTint : .clear, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 5, style: .continuous).strokeBorder(Palette.accentStroke, lineWidth: 1).opacity(isOn.wrappedValue ? 1 : 0))
                .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .help(label)
        .accessibilityLabel(label)
        .accessibilityAddTraits(isOn.wrappedValue ? .isSelected : [])
    }

    @ViewBuilder private var summary: some View {
        let results = finder.results
        if finder.usagesOf != nil {
            VStack(alignment: .leading, spacing: 3) {
                Text(results.usageSummary)
                    .font(.ui(11.5, .medium))
                    .foregroundStyle(Palette.label2)
                if let note = results.cappedNote {
                    Text(note)
                        .font(.ui(11))
                        .foregroundStyle(Palette.label3)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
        } else if finder.query.isEmpty {
            Text("Every file in the project, your edits and the tests included.")
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
                .fixedSize(horizontal: false, vertical: true)
        } else {
            VStack(alignment: .leading, spacing: 3) {
                Text(results.summary)
                    .font(.ui(11.5, .medium))
                    .foregroundStyle(results.problem == nil ? Palette.label2 : Palette.negative)
                if let note = results.cappedNote {
                    Text(note)
                        .font(.ui(11))
                        .foregroundStyle(Palette.label3)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
        }
    }

    private func fileRow(_ file: ProjectSearch.FileMatches) -> some View {
        let folded = finder.folded.contains(file.path)
        return HStack(spacing: 5) {
            Image(systemName: folded ? "chevron.right" : "chevron.down")
                .font(.ui(8.5, .semibold))
                .foregroundStyle(Palette.glyph3)
                .frame(width: 12)
            // The folder only where a few of its letters fit beside the name.
            ViewThatFits(in: .horizontal) {
                HStack(spacing: 5) {
                    fileName(file)
                    Text(file.folder)
                        .font(.ui(11))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(1)
                        .truncationMode(.head)
                        .frame(minWidth: 44, alignment: .leading)
                }
                fileName(file)
            }
            Spacer(minLength: 4)
            Text("\(file.count)")
                .font(.mono(10.5, .medium))
                .foregroundStyle(Palette.label2)
                .padding(.horizontal, 5)
                .frame(minWidth: 18, minHeight: 16)
                .background(Palette.fillStrong, in: Capsule())
        }
        .padding(.leading, 5)
        .padding(.trailing, 4)
        .frame(height: 24)
        .contentShape(Rectangle())
        .onTapGesture {
            if folded { finder.folded.remove(file.path) } else { finder.folded.insert(file.path) }
        }
        .help(file.path)
        .accessibilityElement(children: .combine)
        .accessibilityLabel("\(file.path), \(file.count) \(file.count == 1 ? "result" : "results")")
        .accessibilityAddTraits(.isButton)
    }

    private func fileName(_ file: ProjectSearch.FileMatches) -> some View {
        Text(file.name)
            .font(.mono(12, .medium))
            .foregroundStyle(Palette.label)
            .lineLimit(1)
            .truncationMode(.middle)
    }

    private func matchRow(_ path: String, _ match: ProjectSearch.Match) -> some View {
        MatchRow(match: match, selected: finder.opened == "\(path):\(match.line)") {
            finder.opened = "\(path):\(match.line)"
            model.openMatch(path, match)
        }
        .help("\(path), line \(match.line)")
    }

    private struct MatchRow: View {
        let match: ProjectSearch.Match
        let selected: Bool
        let open: () -> Void
        @State private var hovering = false

        var body: some View {
            HStack(alignment: .firstTextBaseline, spacing: 6) {
                Text("\(match.line)")
                    .font(.mono(10.5))
                    .foregroundStyle(Palette.label3)
                    .frame(minWidth: 26, alignment: .trailing)
                Text(Self.emphasised(match))
                    .font(.mono(11.5))
                    .foregroundStyle(Palette.label2)
                    .lineLimit(1)
                    .truncationMode(.tail)
                Spacer(minLength: 0)
            }
            .padding(.leading, 6)
            .padding(.trailing, 4)
            .frame(height: 22)
            .background(RowBackground(selected: selected, hovering: hovering, radius: 5))
            .contentShape(Rectangle())
            .onTapGesture(perform: open)
            .onHover { hovering = $0 }
            .accessibilityElement(children: .combine)
            .accessibilityLabel("Line \(match.line): \(match.preview)")
            .accessibilityAddTraits(.isButton)
        }

        /// The line with each hit in the strongest text colour on the accent's tint.
        static func emphasised(_ match: ProjectSearch.Match) -> AttributedString {
            let units = Array(match.preview.utf16)
            var out = AttributedString()
            var at = 0
            func piece(_ from: Int, _ to: Int) -> AttributedString {
                AttributedString(String(decoding: units[from..<to], as: UTF16.self))
            }
            for span in match.spans {
                let from = max(at, min(span.start, units.count)), to = min(span.start + span.length, units.count)
                if from > at { out += piece(at, from) }
                guard to > from else { continue }
                var hit = piece(from, to)
                hit.foregroundColor = Palette.label
                hit.backgroundColor = Palette.accentTint
                out += hit
                at = to
            }
            if at < units.count { out += piece(at, units.count) }
            return out
        }
    }
}

/// Go to file: a small palette over the code. Typing ranks the project's paths; ↑ ↓ choose, Return opens, Escape closes.
struct QuickOpenPalette: View {
    let model: PracticeModel
    let files: BuildFiles
    @Bindable var finder: ProjectFinder
    @FocusState private var focused: Bool

    var body: some View {
        let list = finder.quickList(files)
        let selection = min(finder.quickSelection, max(list.count - 1, 0))
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        VStack(alignment: .leading, spacing: 6) {
            FieldChrome(height: 30) {
                HStack(spacing: 7) {
                    Image(systemName: "magnifyingglass")
                        .font(.ui(11.5, .medium))
                        .foregroundStyle(Palette.label3)
                    PromptedField("Go to file", text: $finder.quickQuery, prompt: "Go to file: type part of its name", well: false)
                        .font(.ui(13))
                        .focused($focused)
                        .onSubmit { open(list, selection) }
                        .onKeyPress(.downArrow) { finder.quickSelection = min(selection + 1, max(list.count - 1, 0)); return .handled }
                        .onKeyPress(.upArrow) { finder.quickSelection = max(selection - 1, 0); return .handled }
                        .onKeyPress(.escape) { model.closeQuickOpen(); return .handled }
                        .onChange(of: finder.quickQuery) { _, _ in finder.quickSelection = 0 }
                    KeyHint("esc")
                }
            }
            if list.isEmpty {
                Text("No file's name has those letters in that order.")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
                    .padding(.horizontal, 10)
                    .padding(.vertical, 8)
            } else {
                ScrollViewReader { proxy in
                    ScrollView {
                        VStack(alignment: .leading, spacing: 1) {
                            ForEach(Array(list.enumerated()), id: \.element) { index, path in
                                row(path, highlighted: index == selection) { open(list, index) }
                                    .id(path)
                            }
                        }
                    }
                    .frame(maxHeight: min(CGFloat(list.count) * 31, 31 * 10))
                    .onChange(of: selection) { _, now in if list.indices.contains(now) { proxy.scrollTo(list[now]) } }
                }
            }
        }
        .padding(8)
        .frame(width: 520)
        .background {
            shape.fill(Palette.menu)
                .shadow(color: Palette.dropShadow, radius: 14, y: 6)
                .shadow(color: Palette.dropShadow.opacity(0.6), radius: 1, y: 0.5)
        }
        .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
        .onAppear { focused = true }
        .task {
            for _ in 0..<6 where !focused {
                focused = true
                try? await Task.sleep(for: .milliseconds(50))
            }
        }
        .accessibilityElement(children: .contain)
        .accessibilityLabel("Go to file")
    }

    private func open(_ list: [String], _ index: Int) {
        guard list.indices.contains(index) else { return }
        model.closeQuickOpen()
        model.showFile(list[index])
    }

    private func row(_ path: String, highlighted: Bool, action: @escaping () -> Void) -> some View {
        let name = path.split(separator: "/").last.map(String.init) ?? path
        let folder = path.split(separator: "/").dropLast().joined(separator: "/")
        return QuickRow(highlighted: highlighted, action: action) {
            Image(systemName: "doc")
                .font(.ui(10.5))
                .foregroundStyle(Palette.glyph3)
                .frame(width: 12)
            Text(name)
                .font(.mono(12, .medium))
                .foregroundStyle(Palette.label)
                .lineLimit(1)
                .layoutPriority(1)
            Text(folder)
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
                .lineLimit(1)
                .truncationMode(.head)
            Spacer(minLength: 0)
            if files.openFiles.contains(path), finder.quickQuery.isEmpty {
                Text("open")
                    .font(.ui(10.5))
                    .foregroundStyle(Palette.label3)
            }
        }
        .help(path)
    }

    private struct QuickRow<Content: View>: View {
        var highlighted: Bool
        let action: () -> Void
        @ViewBuilder var content: Content
        @State private var hovering = false

        var body: some View {
            Button(action: action) {
                HStack(spacing: 8) { content }
                    .padding(.horizontal, 10)
                    .frame(height: 30)
                    .background(highlighted ? Palette.accentTint : hovering ? Palette.fill : .clear,
                                in: RoundedRectangle(cornerRadius: 7, style: .continuous))
                    .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .onHover { hovering = $0 }
        }
    }
}
