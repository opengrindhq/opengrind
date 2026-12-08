import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// A Build round's files, as tabs over the editor: every file of the project, the entry first, a click to show
/// one, and a field to add a file. The tabs are the Build practice room's (`BuildFileTab`), so they look, scroll and menu the same: a
/// file's menu renames or deletes it, and the entry file, which the tests load, stays as it is. A walkthrough's reference
/// project, read only, can be read tab by tab but not changed; in another language than theirs, the row says so.
struct BuildRoundFileTabs: View {
    let model: InterviewModel
    let files: BuildFiles
    @State private var adding = false
    @State private var name = ""
    /// The file being renamed, and the name typed for it.
    @State private var renaming: String?
    @State private var renamed = ""
    @State private var refused: String?

    private var paths: [String] { [files.entry] + files.project.files.keys.filter { $0 != files.entry }.sorted() }
    /// A file can be renamed or deleted unless it is the entry or the project is a walkthrough's read-only reference.
    private func canChange(_ path: String) -> Bool { path != files.entry && model.solutionShown == nil }

    var body: some View {
        HStack(spacing: 0) {
            ScrollView(.horizontal) {
                HStack(spacing: 0) {
                    ForEach(paths, id: \.self) { path in
                        if renaming == path {
                            PromptedField("name", text: $renamed, prompt: "name", well: false)
                                .font(.mono(11.5))
                                .frame(width: 140)
                                .onSubmit {
                                    refused = model.renameBuildFile(path, to: renamed)
                                    if refused == nil { renaming = nil }
                                }
                                .onExitCommand { renaming = nil }
                                .padding(.horizontal, 8)
                        } else {
                            BuildFileTab(path: path, selected: path == files.activeFile, canClose: false,
                                         select: { model.showBuildFile(path) }, close: {},
                                         rename: canChange(path) ? { refused = nil; renamed = BuildFileTab.name(of: path); renaming = path } : nil,
                                         delete: canChange(path) ? { refused = model.deleteBuildFile(path) } : nil)
                                .help(path == files.entry ? "\(path): the tests load this file" : path)
                        }
                    }
                }
            }
            .scrollIndicators(.never)
            Spacer(minLength: 8)
            if let note = model.codeStepNote {
                Text(note)
                    .font(.ui(11))
                    .foregroundStyle(Palette.label3)
                    .lineLimit(1)
                    .padding(.trailing, 8)
            }
            if let refused {
                Text(refused)
                    .font(.ui(11))
                    .foregroundStyle(Palette.negative)
                    .lineLimit(1)
                    .padding(.trailing, 8)
            }
            if adding {
                PromptedField("name", text: $name, prompt: "name", well: false)
                    .font(.mono(11.5))
                    .frame(width: 140)
                    .onSubmit {
                        refused = model.createBuildFile(name: name)
                        if refused == nil {
                            adding = false
                            name = ""
                        }
                    }
                    .onExitCommand {
                        adding = false
                        name = ""
                    }
                    .padding(.trailing, 8)
            } else if model.solutionShown == nil {
                IconButton(systemImage: "plus", label: "New file", help: "Add a file to the project", size: 26, iconSize: 12) {
                    refused = nil
                    adding = true
                }
                .padding(.horizontal, 4)
                .disabled(!model.isLive)
            }
        }
    }
}
