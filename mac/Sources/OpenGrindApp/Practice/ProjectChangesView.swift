import OpenGrindCore
import OpenGrindSession
import SwiftUI

extension ProjectChanges.File.Status {
    /// The tree's and the list's one-letter mark: M for a changed file, A for a new one, D for a deleted one.
    var letter: String {
        switch self {
        case .changed: "M"
        case .added: "A"
        case .removed: "D"
        }
    }

    var word: String {
        switch self {
        case .changed: "changed"
        case .added: "new"
        case .removed: "deleted"
        }
    }

    var ink: Color {
        switch self {
        case .changed: Palette.warning
        case .added: Palette.positive
        case .removed: Palette.negative
        }
    }
}

/// What Revert asks before it acts, by what happened to the file.
struct RevertQuestion: Equatable {
    var path: String
    var title: String
    var message: String
    var action: String

    init(path: String, status: ProjectChanges.File.Status) {
        self.path = path
        let name = path.split(separator: "/").last.map(String.init) ?? path
        switch status {
        case .changed:
            title = "Revert \(name)?"
            message = "Your changes to it go, and it reads as it started. ⌘Z in the file brings them back."
            action = "Revert"
        case .added:
            title = "Delete \(name)?"
            message = "It wasn't there at the start, so it is deleted and your edits in it are lost. A renamed file counts as new under its new name. This can't be undone."
            action = "Delete"
        case .removed:
            title = "Bring back \(name)?"
            message = "It comes back as it started."
            action = "Bring Back"
        }
    }
}

/// The tree's column on Changes: every file changed, added or deleted since the room started, with the lines it adds and removes.
/// A click shows the file's diff over the editor; a row's menu reverts it.
struct ProjectChangesPanel: View {
    let model: PracticeModel
    let files: BuildFiles
    let finder: ProjectFinder

    var body: some View {
        let changes = model.projectChanges
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 6) {
                ProjectColumnSwitch(finder: finder)
                SectionLabel("Changes")
                Spacer(minLength: 0)
                if let changes, !changes.files.isEmpty {
                    Text("\(changes.files.count)")
                        .font(.mono(10.5, .medium))
                        .foregroundStyle(Palette.label2)
                        .padding(.horizontal, 5)
                        .frame(minWidth: 18, minHeight: 16)
                        .background(Palette.fillStrong, in: Capsule())
                        .padding(.trailing, 6)
                }
            }
            .padding(.leading, 6)
            .padding(.trailing, 4)
            .frame(height: 34)
            Hairline()
            if let changes, !changes.files.isEmpty {
                Text(summary(changes))
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
                    .padding(.horizontal, 12)
                    .padding(.top, 8)
                    .padding(.bottom, 5)
                ScrollView {
                    VStack(alignment: .leading, spacing: 1) {
                        ForEach(changes.files) { file in
                            ChangeRow(file: file, selected: finder.diffPath == file.path, canRevert: model.canRevert(file.path),
                                      open: { model.openDiff(file.path) }, revert: { model.askRevert(file.path) })
                        }
                    }
                    .padding(.horizontal, 5)
                    .padding(.bottom, 8)
                }
            } else {
                Text("Nothing changed yet. Files you edit, add or delete show here, each with what changed in it.")
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
                    .fixedSize(horizontal: false, vertical: true)
                    .padding(12)
                Spacer(minLength: 0)
            }
        }
        .background(Palette.panel)
    }

    private func summary(_ changes: ProjectChanges) -> String {
        let count = changes.files.count == 1 ? "1 file" : "\(changes.files.count) files"
        return "\(count) since the start: +\(changes.added) −\(changes.removed) lines"
    }

    private struct ChangeRow: View {
        let file: ProjectChanges.File
        let selected: Bool
        let canRevert: Bool
        let open: () -> Void
        let revert: () -> Void
        @State private var hovering = false

        private var name: String { file.path.split(separator: "/").last.map(String.init) ?? file.path }
        private var folder: String { file.path.split(separator: "/").dropLast().joined(separator: "/") }

        var body: some View {
            HStack(spacing: 6) {
                Text(file.status.letter)
                    .font(.mono(10.5, .semibold))
                    .foregroundStyle(file.status.ink)
                    .frame(width: 12)
                ViewThatFits(in: .horizontal) {
                    HStack(spacing: 5) {
                        nameText
                        Text(folder)
                            .font(.ui(11))
                            .foregroundStyle(Palette.label3)
                            .lineLimit(1)
                            .truncationMode(.head)
                            .frame(minWidth: 40, alignment: .leading)
                    }
                    nameText
                }
                Spacer(minLength: 4)
                if hovering, canRevert {
                    Button(action: revert) {
                        Image(systemName: file.status == .added ? "trash" : "arrow.uturn.backward")
                            .font(.ui(10))
                            .foregroundStyle(Palette.label3)
                            .frame(width: 18, height: 18)
                            .contentShape(Rectangle())
                    }
                    .buttonStyle(.plain)
                    .help(file.status == .added ? "Delete this new file" : "Revert to how it started")
                    .accessibilityLabel(file.status == .added ? "Delete \(name)" : "Revert \(name)")
                }
                counts
            }
            .padding(.leading, 5)
            .padding(.trailing, 6)
            .frame(height: 24)
            .background(RowBackground(selected: selected, hovering: hovering, radius: 5))
            .contentShape(Rectangle())
            .onTapGesture(perform: open)
            .onHover { hovering = $0 }
            .help("\(file.path), \(file.status.word)")
            .contextMenu {
                Button("Show Changes", action: open)
                if canRevert { Button(file.status == .added ? "Delete File…" : "Revert File…", action: revert) }
            }
            .accessibilityElement(children: .combine)
            .accessibilityLabel("\(file.path), \(file.status.word), \(file.added) added, \(file.removed) removed")
            .accessibilityAddTraits(selected ? [.isButton, .isSelected] : .isButton)
        }

        private var nameText: some View {
            Text(name)
                .font(.mono(12, selected ? .medium : .regular))
                .foregroundStyle(file.status == .removed ? Palette.label3 : Palette.label)
                .strikethrough(file.status == .removed)
                .lineLimit(1)
                .truncationMode(.middle)
        }

        private var counts: some View {
            HStack(spacing: 4) {
                if file.added > 0 { Text("+\(file.added)").foregroundStyle(Palette.positive) }
                if file.removed > 0 { Text("−\(file.removed)").foregroundStyle(Palette.negative) }
            }
            .font(.mono(10.5, .medium))
            .lineLimit(1)
            .fixedSize()
        }
    }
}
