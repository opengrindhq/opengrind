import OpenGrindCore
import OpenGrindSession
import SwiftUI

extension PracticeDefaults {
    static let showFileTreeKey = "build.showFileTree"
    /// How wide the person dragged the file tree, one for a project's and one for an app task's (0: never dragged).
    static let fileTreeWidthKey = "build.fileTreeWidth"
    static let appFileTreeWidthKey = "build.appFileTreeWidth"
}

/// The code pane of a Build room: the file tree, the open files' tabs and the editor.
struct BuildCodePane: View {
    @Bindable var model: PracticeModel
    let files: BuildFiles
    /// A Codebase room: the tree also lists the tests view, which takes the editor's place while it is open.
    var codebase: CodebaseRoom? = nil
    var isHidden: Bool
    /// The panel corners the code pane meets. The editor sits under the file tabs, and beside the tree while it shows, so it can meet only the bottom ones.
    var corners: PanelCorners = []
    @AppStorage(PracticeDefaults.showFileTreeKey) private var showTree = true
    @AppStorage(PracticeDefaults.fileTreeWidthKey) private var storedTreeWidth = 0.0
    @AppStorage(PracticeDefaults.appFileTreeWidthKey) private var storedAppTreeWidth = 0.0
    /// The tree's width while its handle is held; stored when it is let go.
    @State private var liveTreeWidth: CGFloat?
    @State private var treeDragStart: CGFloat?
    @State private var width: CGFloat = 0
    /// The person showed the tree while the pane was too narrow for it; it stays until the pane is wide again.
    @State private var treeWhenNarrow = false

    /// A Codebase room's pane too narrow for the tree and the least code beside it (the Codebase room's designs, 21 Nov): the tree
    /// steps aside on its own, before the code drops below `RoomColumnLayout.codeBesideTreeMin`.
    private var isNarrow: Bool { codebase != nil && RoomColumnLayout.hidesFileTree(paneWidth: width, treeWidth: treeWidth) }
    private var isApp: Bool { codebase?.session.question.isApp == true }
    /// The column's width: the tree's (as dragged, else its own), or the Search view's, which is wider for its lines.
    private var treeWidth: CGFloat {
        if model.finder.column != .files { return ProjectFinder.searchWidth }
        return liveTreeWidth ?? RoomColumnLayout.fileTreeWidthWanted(
            stored: CGFloat(isApp ? storedAppTreeWidth : storedTreeWidth), isApp: isApp, paneWidth: width)
    }

    /// The tree's handle, on its right edge: a drag sets the width, which is kept for the next room of its kind, and a double-click
    /// goes back to the default.
    private var treeHandle: some View {
        ColumnHandle(help: "Drag to resize the files · double-click to reset", thin: true) { translation in
            let start = treeDragStart ?? treeWidth
            treeDragStart = start
            liveTreeWidth = RoomColumnLayout.clamp(start + translation, RoomColumnLayout.fileTreeMin, RoomColumnLayout.fileTreeDragLimit(paneWidth: width))
        } ended: {
            if let liveTreeWidth {
                if isApp { storedAppTreeWidth = Double(liveTreeWidth) } else { storedTreeWidth = Double(liveTreeWidth) }
            }
            liveTreeWidth = nil
            treeDragStart = nil
        } reset: {
            if isApp { storedAppTreeWidth = 0 } else { storedTreeWidth = 0 }
        }
    }
    private var treeShown: Bool { showTree && (!isNarrow || treeWhenNarrow) }
    private var selectionRowShown: Bool { codebase.map { CodebaseSelectionRow.shows(model, $0) } ?? false }
    /// The editor's rounded corners: the tree takes the left ones, the tabs the top ones, and the selection row the bottom ones.
    private var editorCorners: PanelCorners {
        let covered: PanelCorners = treeShown ? [.topLeading, .topTrailing, .bottomLeading] : [.topLeading, .topTrailing]
        let below: PanelCorners = selectionRowShown ? [.bottomLeading, .bottomTrailing] : []
        return corners.subtracting(covered).subtracting(below)
    }

    var body: some View {
        let treeToggle = Binding(get: { treeShown }, set: { shown in
            if isNarrow {
                treeWhenNarrow = shown
                if shown { showTree = true }
            } else {
                showTree = shown
            }
        })
        HStack(spacing: 0) {
            if treeShown {
                Group {
                    switch model.finder.column {
                    case .search: ProjectSearchPanel(model: model, files: files, finder: model.finder)
                    case .changes: ProjectChangesPanel(model: model, files: files, finder: model.finder)
                    case .files: BuildFileTree(model: model, files: files, codebase: codebase)
                    }
                }
                .frame(width: treeWidth)
                // The Search view and the Changes list are fixed in width: only the tree is dragged.
                .overlay(alignment: .trailing) { if model.finder.column == .files { treeHandle } }
                    .transition(.move(edge: .leading).combined(with: .opacity))
                Rectangle().fill(Palette.line).frame(width: 1)
            }
            VStack(spacing: 0) {
                BuildFileTabs(model: model, files: files, codebase: codebase, showTree: treeToggle)
                    .frame(height: 34)
                Hairline()
                EditorWebView(controller: model.editor, isHidden: isHidden || codebase?.showsTests == true,
                              corners: editorCorners)
                    .overlay(alignment: .topTrailing) {
                        if let problem = model.editor.loadProblem {
                            Label(problem, systemImage: "exclamationmark.triangle.fill")
                                .font(.ui(12))
                                .foregroundStyle(Palette.negative)
                                .padding(12)
                        }
                    }
                    // The tests view covers the editor, which stays loaded underneath with its undo and cursor.
                    .overlay {
                        if let codebase, codebase.showsTests {
                            CodebaseTestsView(codebase: codebase)
                        }
                    }
                // The selected lines' row: under the code, never over it.
                if let codebase { CodebaseSelectionRow(model: model, codebase: codebase) }
            }
            // Go to file, over the code under the tabs; a click beside it closes it.
            .overlay(alignment: .top) {
                if model.finder.quickOpenShown {
                    ZStack(alignment: .top) {
                        Color.black.opacity(0.001)
                            .onTapGesture { model.closeQuickOpen() }
                        QuickOpenPalette(model: model, files: files, finder: model.finder)
                            .padding(.top, 46)
                            .padding(.horizontal, 16)
                    }
                }
            }
        }
        // Search in files shows the column even where it had stepped aside.
        .onChange(of: model.finder.focusRequest) { _, _ in
            if isNarrow { treeWhenNarrow = true }
            showTree = true
        }
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { newWidth in
            width = newWidth
            if !RoomColumnLayout.hidesFileTree(paneWidth: newWidth, treeWidth: treeWidth) { treeWhenNarrow = false }
        }
        .animation(.spring(duration: 0.28, bounce: 0.06), value: treeShown)
        // Revert, from the tree, the Changes list or the diff, asks first.
        .alert(revertQuestion?.title ?? "", isPresented: Binding(get: { revertQuestion != nil }, set: { if !$0 { model.finder.revertAsked = nil } }),
               presenting: revertQuestion) { question in
            Button(question.action, role: .destructive) { model.revertFile(question.path) }
            Button("Cancel", role: .cancel) { model.finder.revertAsked = nil }
        } message: { question in
            Text(question.message)
        }
        // A Revert the project's rules refused says why.
        .alert("Revert couldn't be done", isPresented: Binding(get: { model.finder.revertProblem != nil }, set: { if !$0 { model.finder.revertProblem = nil } })) {
            Button("OK", role: .cancel) { model.finder.revertProblem = nil }
        } message: {
            Text(model.finder.revertProblem ?? "")
        }
    }

    private var revertQuestion: RevertQuestion? {
        guard let path = model.finder.revertAsked, let status = model.projectChanges?.status(of: path) else { return nil }
        return RevertQuestion(path: path, status: status)
    }
}

/// The open files, as tabs. A tab's name is the file's own; hovering says where it lives.
private struct BuildFileTabs: View {
    let model: PracticeModel
    let files: BuildFiles
    let codebase: CodebaseRoom?
    @Binding var showTree: Bool

    var body: some View {
        HStack(spacing: 0) {
            IconButton(systemImage: "sidebar.left", label: showTree ? "Hide the files" : "Show the files", help: showTree ? "Hide the files" : "Show the files",
                       size: 26, iconSize: 12) { showTree.toggle() }
                .padding(.horizontal, 4)
            ScrollView(.horizontal) {
                HStack(spacing: 0) {
                    // An app task's tests are files in the tree, so it has no Tests tab.
                    if let codebase, !codebase.session.question.isApp {
                        BuildFileTab(path: "Tests", selected: codebase.showsTests, canClose: codebase.showsTests,
                                     select: { model.showCodebaseTests(true) }, close: { model.showCodebaseTests(false) })
                    }
                    ForEach(files.openFiles, id: \.self) { path in
                        BuildFileTab(path: path, selected: path == files.activeFile && codebase?.showsTests != true, canClose: files.openFiles.count > 1,
                                     select: { model.showFile(path) }, close: { model.closeTab(path) })
                    }
                }
            }
            .scrollIndicators(.never)
            Spacer(minLength: 0)
            // A Markdown file reads as formatted text or shows its source, as the candidate chooses.
            if model.offersMarkdownPreview {
                let reading = model.showsMarkdownPreview
                IconButton(systemImage: reading ? "chevron.left.forwardslash.chevron.right" : "eye",
                           label: reading ? "Show the source" : "Show as formatted text",
                           help: reading ? "Show the source, to edit it" : "Show as formatted text", size: 26, iconSize: 12) {
                    model.toggleMarkdownPreview()
                }
            }
            // The editor's own find panel, which ⌘F opens too: nothing else on screen says it is there.
            IconButton(systemImage: "magnifyingglass", label: "Find in file", help: "Find in file (⌘F)", size: 26, iconSize: 12) { model.openFind() }
                .padding(.horizontal, 4)
        }
    }
}

/// One file's tab: its name, a close mark on hover, and a rule under it while it is the one shown. The Build practice room's open files
/// and an interview's files are tabs of this one kind, so a row of them scrolls, shows and menus the same way.
struct BuildFileTab: View {
    let path: String
    let selected: Bool
    let canClose: Bool
    let select: () -> Void
    let close: () -> Void
    /// The tab's menu: Rename and Delete, where the row allows them (the practice room's are in its file tree).
    var rename: (() -> Void)? = nil
    var delete: (() -> Void)? = nil
    @State private var hovering = false

    var body: some View {
        HStack(spacing: 6) {
            Text(Self.name(of: path))
                .font(.mono(12, selected ? .medium : .regular))
                .foregroundStyle(selected ? Palette.label : Palette.label3)
                .lineLimit(1)
            Button(action: close) {
                Image(systemName: "xmark")
                    .font(.ui(8.5, .semibold))
                    .foregroundStyle(Palette.label3)
                    .frame(width: 14, height: 14)
            }
            .buttonStyle(.plain)
            .opacity(canClose && hovering ? 1 : 0)
            .disabled(!canClose)
            .accessibilityLabel("Close \(path)")
        }
        .padding(.leading, 12)
        .padding(.trailing, 6)
        .frame(maxHeight: .infinity)
        .background(hovering && !selected ? Palette.fill : .clear)
        .overlay(alignment: .bottom) {
            if selected { Capsule().fill(Palette.accent).frame(height: 2).padding(.horizontal, 8) }
        }
        .contentShape(Rectangle())
        .onTapGesture(perform: select)
        .onHover { hovering = $0 }
        .contextMenu {
            if let rename { Button("Rename \(Self.name(of: path))…", action: rename) }
            if let delete { Button("Delete \(Self.name(of: path))", role: .destructive, action: delete) }
        }
        .help(path)
        .accessibilityElement(children: .contain)
        .accessibilityLabel(path)
        .accessibilityAddTraits(selected ? [.isButton, .isSelected] : .isButton)
    }

    /// A file's own name, which a tab shows; hovering says where it lives.
    static func name(of path: String) -> String { path.split(separator: "/").last.map(String.init) ?? path }
}

/// The project's files and folders. Names are typed in place, and a refused name says why in place.
private struct BuildFileTree: View {
    let model: PracticeModel
    let files: BuildFiles
    let codebase: CodebaseRoom?
    /// What is being named at the moment.
    @State private var naming: Naming?
    @State private var text = ""
    @State private var problem: String?
    @State private var collapsed: Set<String> = []
    /// An app task's folders start closed: those opened.
    @State private var opened: Set<String> = []
    @State private var confirmingDelete: String?
    @FocusState private var fieldFocused: Bool

    enum Naming: Equatable {
        case newFile(folder: String?)
        case newFolder(parent: String?)
        case rename(path: String)
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            // The label goes first when the row is short: a tree dragged narrow keeps all its icons.
            ViewThatFits(in: .horizontal) {
                header(showsLabel: true)
                header(showsLabel: false)
            }
            Hairline()
            let changes = model.projectChanges
            ScrollView {
                VStack(alignment: .leading, spacing: 1) {
                    if naming == .newFile(folder: nil) || naming == .newFolder(parent: nil) { field(depth: 0) }
                    ForEach(files.tree) { node in rows(node, depth: 0, changes: changes) }
                    if let changes, !changes.files.filter({ $0.status == .removed }).isEmpty { deletedRows(changes) }
                    // An app task's tests are files in the tree, marked read-only.
                    if let codebase, !closedByDefault { testsRow(codebase) }
                }
                .padding(.vertical, 6)
                .padding(.horizontal, 5)
            }
        }
        .background(Palette.panel)
    }

    private func header(showsLabel: Bool) -> some View {
        HStack(spacing: 2) {
            ProjectColumnSwitch(finder: model.finder)
            if showsLabel {
                SectionLabel("Files", singleLine: true)
                    .padding(.leading, 4)
            }
            Spacer(minLength: showsLabel ? 4 : 0)
            IconButton(systemImage: "doc.badge.plus", label: "New file", help: "New file", size: 24, iconSize: 12) { begin(.newFile(folder: nil)) }
            if files.allowsFolders {
                IconButton(systemImage: "folder.badge.plus", label: "New folder", help: "New folder", size: 24, iconSize: 12) { begin(.newFolder(parent: nil)) }
            }
        }
        .padding(.leading, 6)
        .padding(.trailing, showsLabel ? 4 : 2)
        .frame(height: 34)
    }

    private func rows(_ node: BuildTreeNode, depth: Int, changes: ProjectChanges?) -> AnyView {
        let node = compacted(node)
        return AnyView(VStack(alignment: .leading, spacing: 1) {
            if naming == .rename(path: node.path) {
                field(depth: depth)
            } else if confirmingDelete == node.path {
                deleteConfirmation(node, depth: depth)
            } else {
                row(node, depth: depth, changes: changes)
            }
            if node.isFolder, isExpanded(node) {
                if naming == .newFile(folder: node.path) || naming == .newFolder(parent: node.path) { field(depth: depth + 1) }
                ForEach(node.children) { child in rows(child, depth: depth + 1, changes: changes) }
            }
        })
    }

    private func row(_ node: BuildTreeNode, depth: Int, changes: ProjectChanges?) -> some View {
        TreeRow(
            node: node, depth: depth, selected: node.path == files.activeFile && codebase?.showsTests != true, isEntry: node.path == files.entry && !closedByDefault,
            isExpanded: isExpanded(node), isLocked: isLocked(node), isReadOnly: readOnly.contains(node.path), allowsFolders: files.allowsFolders,
            change: node.isFolder ? nil : changes?.status(of: node.path), holdsChanges: node.isFolder && changes?.touches(folder: node.path) == true,
            canRevert: !node.isFolder && model.canRevert(node.path),
            showChanges: { model.openDiff(node.path) },
            revert: { model.askRevert(node.path) },
            tap: {
                if node.isFolder {
                    toggle(node)
                } else {
                    model.showFile(node.path)
                }
            },
            rename: { text = Self.lastName(node.path); begin(.rename(path: node.path), keepText: true) },
            delete: { problem = nil; confirmingDelete = node.path },
            newFile: { begin(.newFile(folder: node.path)) },
            newFolder: { begin(.newFolder(parent: node.path)) })
    }

    /// The files deleted since the start, which the tree no longer has: struck through, a click shows what they held.
    private func deletedRows(_ changes: ProjectChanges) -> some View {
        VStack(alignment: .leading, spacing: 1) {
            SectionLabel("Deleted")
                .padding(.leading, 7)
                .padding(.top, 14)
                .padding(.bottom, 4)
            ForEach(changes.files.filter { $0.status == .removed }) { file in
                DeletedRow(path: file.path, selected: model.finder.diffPath == file.path, canRevert: model.canRevert(file.path),
                           open: { model.openDiff(file.path) }, revert: { model.askRevert(file.path) })
            }
        }
    }

    private struct DeletedRow: View {
        let path: String
        let selected: Bool
        let canRevert: Bool
        let open: () -> Void
        let revert: () -> Void
        @State private var hovering = false

        var body: some View {
            HStack(spacing: 5) {
                Image(systemName: "doc")
                    .font(.ui(10.5))
                    .foregroundStyle(Palette.glyph3)
                    .frame(width: 12)
                // Its own name; the tooltip has where it was.
                Text(path.split(separator: "/").last.map(String.init) ?? path)
                    .font(.mono(12))
                    .foregroundStyle(Palette.label3)
                    .strikethrough()
                    .lineLimit(1)
                    .truncationMode(.middle)
                Spacer(minLength: 0)
                Text("D")
                    .font(.mono(10.5, .semibold))
                    .foregroundStyle(Palette.negative)
            }
            .padding(.leading, 5)
            .padding(.trailing, 6)
            .frame(height: 24)
            .background(RowBackground(selected: selected, hovering: hovering, radius: 5))
            .contentShape(Rectangle())
            .onTapGesture(perform: open)
            .onHover { hovering = $0 }
            .help("\(path), deleted: click to see what it held")
            .contextMenu {
                Button("Show Changes", action: open)
                if canRevert { Button("Bring Back…", action: revert) }
            }
            .accessibilityElement(children: .combine)
            .accessibilityLabel("\(path), deleted")
            .accessibilityAddTraits(.isButton)
        }
    }

    /// The open phases' example tests, read-only, under the files.
    private func testsRow(_ codebase: CodebaseRoom) -> some View {
        let count = codebase.visibleExamples.count
        return VStack(alignment: .leading, spacing: 2) {
            SectionLabel("Tests")
                .padding(.leading, 7)
                .padding(.top, 14)
                .padding(.bottom, 4)
            HStack(spacing: 5) {
                Image(systemName: "checklist")
                    .font(.ui(10.5))
                    .foregroundStyle(Palette.glyph3)
                    .frame(width: 12)
                Text("Examples")
                    .font(.mono(12, codebase.showsTests ? .medium : .regular))
                    .foregroundStyle(codebase.showsTests ? Palette.label : Palette.label2)
                Spacer(minLength: 0)
                Text("\(count)")
                    .font(.mono(11))
                    .foregroundStyle(Palette.label3)
            }
            .padding(.leading, 5)
            .padding(.trailing, 6)
            .frame(height: 24)
            .background(RowBackground(selected: codebase.showsTests, hovering: false, radius: 5))
            .contentShape(Rectangle())
            .onTapGesture { model.showCodebaseTests(true) }
            .help("The open phases' example tests, read-only")
            .accessibilityElement(children: .combine)
            .accessibilityAddTraits(.isButton)
        }
    }

    /// The entry file, an app task's visible test files, and any folder they sit in, can't be renamed or deleted.
    private func isLocked(_ node: BuildTreeNode) -> Bool {
        ([files.entry] + readOnly).contains { $0 == node.path || $0.hasPrefix(node.path + "/") }
    }

    /// The files the candidate reads and never changes: an app task's visible test files.
    private var readOnly: [String] { codebase.map { Array($0.session.readOnly) } ?? [] }

    /// An app task's folders keep closed until opened, as an app's 50-odd files would fill the tree; a project's start open. The folders
    /// of the file on screen are open either way.
    private var closedByDefault: Bool { codebase?.session.question.isApp == true }

    /// An app task's folder that holds one folder and nothing else is one row with it (`java/com/example/clinic`), so a framework's
    /// deep packages don't push the names out of the tree. The row stands for the deepest folder.
    private func compacted(_ node: BuildTreeNode) -> BuildTreeNode {
        guard closedByDefault, node.isFolder else { return node }
        var shown = node
        while shown.children.count == 1, let only = shown.children.first, only.isFolder {
            shown = BuildTreeNode(path: only.path, name: shown.name + "/" + only.name, isFolder: true, children: only.children)
        }
        return shown
    }

    private static func lastName(_ path: String) -> String { path.split(separator: "/").last.map(String.init) ?? path }

    private func isExpanded(_ node: BuildTreeNode) -> Bool {
        if files.activeFile.hasPrefix(node.path + "/"), !collapsed.contains(node.path) { return true }
        return closedByDefault ? opened.contains(node.path) : !collapsed.contains(node.path)
    }

    private func toggle(_ node: BuildTreeNode) {
        if isExpanded(node) {
            opened.remove(node.path)
            collapsed.insert(node.path)
        } else {
            collapsed.remove(node.path)
            opened.insert(node.path)
        }
    }

    private func field(depth: Int) -> some View {
        VStack(alignment: .leading, spacing: 3) {
            PromptedField(placeholder, text: $text, prompt: placeholder, well: false)
                .font(.mono(12))
                .foregroundStyle(Palette.label)
                .focused($fieldFocused)
                .padding(.horizontal, 6)
                .frame(height: 24)
                .background(Palette.raised, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 5, style: .continuous).strokeBorder(problem == nil ? Palette.accent : Palette.negative, lineWidth: 1))
                .onSubmit(commit)
                .onExitCommand(perform: cancel)
                .onChange(of: fieldFocused) { _, focused in if !focused, problem == nil { cancel() } }
                .onAppear { fieldFocused = true }
            if let problem {
                Text(problem)
                    .font(.ui(11))
                    .foregroundStyle(Palette.negative)
                    .fixedSize(horizontal: false, vertical: true)
            }
        }
        .padding(.leading, CGFloat(depth) * 12)
        .padding(.vertical, 1)
    }

    private func deleteConfirmation(_ node: BuildTreeNode, depth: Int) -> some View {
        VStack(alignment: .leading, spacing: 6) {
            Text(deleteQuestion(node))
                .font(.ui(11.5))
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
            HStack(spacing: 6) {
                Button("Keep") { confirmingDelete = nil }
                    .buttonStyle(.opengrind(.secondary, .small))
                Button("Delete") {
                    problem = model.deleteItem(node.path)
                    confirmingDelete = nil
                }
                .buttonStyle(.opengrind(.danger, .small))
            }
        }
        .padding(8)
        .padding(.leading, CGFloat(depth) * 12)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
    }

    private func deleteQuestion(_ node: BuildTreeNode) -> String {
        guard node.isFolder else { return "Delete \(node.name)?" }
        let inside = files.project.files.keys.filter { $0.hasPrefix(node.path + "/") }.count
        return inside == 0 ? "Delete \(node.name)?" : "Delete \(node.name) and its \(Format.count(inside, "file"))?"
    }

    private var placeholder: String {
        switch naming {
        case .newFolder: "folder name"
        case .rename: "new name"
        default: files.language == .java ? "ClassName" : "file name"
        }
    }

    private func begin(_ what: Naming, keepText: Bool = false) {
        if !keepText { text = "" }
        problem = nil
        confirmingDelete = nil
        naming = what
        fieldFocused = true
        // A collapsed folder opens so the new row can be seen.
        switch what {
        case .newFile(let folder?), .newFolder(let folder?): collapsed.remove(folder); opened.insert(folder)
        default: break
        }
    }

    private func commit() {
        guard let naming else { return }
        let refused: String?
        switch naming {
        case .newFile(let folder): refused = model.createFile(name: text, in: folder)
        case .newFolder(let parent): refused = model.createFolder(name: text, in: parent)
        case .rename(let path): refused = model.renameItem(path, to: text)
        }
        if let refused {
            problem = refused
            fieldFocused = true
        } else {
            self.naming = nil
            problem = nil
        }
    }

    private func cancel() {
        naming = nil
        problem = nil
    }

    private struct TreeRow: View {
        let node: BuildTreeNode
        let depth: Int
        let selected: Bool
        let isEntry: Bool
        let isExpanded: Bool
        let isLocked: Bool
        /// One of an app task's visible test files: marked, and the editor takes no typing in it.
        let isReadOnly: Bool
        let allowsFolders: Bool
        /// How the file differs from its start: its name takes the colour and its row the letter.
        let change: ProjectChanges.File.Status?
        /// A folder holding a changed file: a dot at its end.
        let holdsChanges: Bool
        let canRevert: Bool
        let showChanges: () -> Void
        let revert: () -> Void
        let tap: () -> Void
        let rename: () -> Void
        let delete: () -> Void
        let newFile: () -> Void
        let newFolder: () -> Void
        @State private var hovering = false

        var body: some View {
            HStack(spacing: 5) {
                Image(systemName: node.isFolder ? (isExpanded ? "chevron.down" : "chevron.right") : "doc")
                    .font(.ui(node.isFolder ? 8.5 : 10.5, node.isFolder ? .semibold : .regular))
                    .foregroundStyle(Palette.glyph3)
                    .frame(width: 12)
                Text(node.name)
                    .font(.mono(12, selected ? .medium : .regular))
                    .foregroundStyle(change?.ink ?? (selected ? Palette.label : Palette.label2))
                    .lineLimit(1)
                    .truncationMode(.middle)
                Spacer(minLength: 0)
                if let change, !hovering {
                    Text(change.letter)
                        .font(.mono(10.5, .semibold))
                        .foregroundStyle(change.ink)
                        .accessibilityLabel(change.word)
                } else if holdsChanges {
                    Circle()
                        .fill(Palette.warning)
                        .frame(width: 5, height: 5)
                        .padding(.trailing, 2)
                        .accessibilityLabel("Holds changes")
                }
                if isReadOnly {
                    Image(systemName: "lock")
                        .font(.ui(9.5))
                        .foregroundStyle(Palette.glyph3)
                        .accessibilityLabel("Read-only")
                }
                if hovering, !isLocked {
                    rowButton("pencil", "Rename \(node.name)", action: rename)
                    rowButton("trash", "Delete \(node.name)", action: delete)
                }
            }
            .padding(.leading, 5 + CGFloat(depth) * 12)
            .padding(.trailing, 4)
            .frame(height: 24)
            .background(RowBackground(selected: selected, hovering: hovering, radius: 5))
            .contentShape(Rectangle())
            .onTapGesture(perform: tap)
            .onHover { hovering = $0 }
            .help(isReadOnly ? "\(node.path), read-only: the task's tests, which Run runs" : isEntry ? "The tests load this file" : node.path)
            .contextMenu {
                if node.isFolder {
                    Button("New File", action: newFile)
                    if allowsFolders { Button("New Folder", action: newFolder) }
                }
                if change != nil {
                    Button("Show Changes", action: showChanges)
                    if canRevert, change == .changed { Button("Revert File…", action: revert) }
                }
                if !isLocked {
                    Button("Rename", action: rename)
                    Button("Delete", role: .destructive, action: delete)
                }
            }
            .accessibilityElement(children: .contain)
            .accessibilityLabel(node.isFolder ? "Folder \(node.name)" : node.name)
            .accessibilityAddTraits(.isButton)
        }

        private func rowButton(_ systemImage: String, _ label: String, action: @escaping () -> Void) -> some View {
            Button(action: action) {
                Image(systemName: systemImage)
                    .font(.ui(10))
                    .foregroundStyle(Palette.label3)
                    .frame(width: 18, height: 18)
                    .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .help(label)
            .accessibilityLabel(label)
        }
    }
}
