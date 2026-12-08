import AppKit
import SwiftUI

/// What a page's Export menu offers: Markdown (when the page has a write-up worth saving) and its folder. Both nil: no Export.
struct PageExport {
    /// "Export as Markdown…"; nil leaves it out (Practice, Assessment and Progress have no Markdown).
    var markdown: (() -> Void)? = nil
    /// "Show in Finder" selects this folder; nil leaves it out.
    var folder: URL? = nil

    var isEmpty: Bool { markdown == nil && folder == nil }

    enum Choice: Hashable { case markdown, finder }

    var items: [DropdownItem<Choice>] {
        var items: [DropdownItem<Choice>] = []
        if markdown != nil { items.append(DropdownItem(id: .markdown, kind: .action, title: "Export as Markdown…", systemImage: "doc.text")) }
        if folder != nil { items.append(DropdownItem(id: .finder, kind: .action, title: "Show in Finder", systemImage: "folder")) }
        return items
    }
}

/// The bar over every report page: Back on the left; on the right Transcript (only when there is one), Export, then the page's
/// own buttons, the last of them its primary action.
///
///     PageActions(backTitle: app.backTitle, back: { app.back() }, transcript: { showTranscript() },
///                 export: PageExport(folder: entry.directory)) {
///         SessionKindButton(kind: .practice, title: "Practice again", size: .regular, isPrimary: true, action: again)
///     }
///
/// It sets its own height and margins; put a `Hairline().pageMargins()` under it, as `ReportView` does.
struct PageActions<Trailing: View>: View {
    let backTitle: String
    let back: () -> Void
    /// Opens the transcript; nil hides the button (nothing was said).
    var transcript: (() -> Void)? = nil
    var export = PageExport()
    @ViewBuilder var trailing: () -> Trailing

    init(backTitle: String, back: @escaping () -> Void, transcript: (() -> Void)? = nil, export: PageExport = PageExport(),
         @ViewBuilder trailing: @escaping () -> Trailing) {
        self.backTitle = backTitle
        self.back = back
        self.transcript = transcript
        self.export = export
        self.trailing = trailing
    }

    var body: some View {
        HStack(spacing: 8) {
            BackLink(title: backTitle, action: back)
            Spacer()
            if let transcript {
                Button(action: transcript) {
                    Label("Transcript", systemImage: "text.bubble")
                }
                .buttonStyle(.secondary)
                .help("The whole conversation")
            }
            if !export.isEmpty {
                Dropdown(
                    title: "Export", items: export.items, selection: nil, listWidth: 200, filterable: false, identifier: "Export page", chrome: false,
                    onChoose: chosen
                ) {
                    OpenGrindButtonFace(kind: .secondary) {
                        Label("Export", systemImage: "square.and.arrow.up")
                    }
                }
                .help(export.markdown == nil ? "Show the session's folder" : "Export this page, or show the session's folder")
            }
            trailing()
        }
        .pageMargins()
        .frame(height: 48)
    }

    private func chosen(_ choice: PageExport.Choice) {
        switch choice {
        // After the click that chose it: a save panel runs its own loop, which shouldn't start inside the list's button.
        case .markdown: if let markdown = export.markdown { Task { @MainActor in markdown() } }
        case .finder: if let folder = export.folder { NSWorkspace.shared.activateFileViewerSelecting([folder]) }
        }
    }
}

extension PageActions where Trailing == EmptyView {
    /// A page with no button of its own.
    init(backTitle: String, back: @escaping () -> Void, transcript: (() -> Void)? = nil, export: PageExport = PageExport()) {
        self.init(backTitle: backTitle, back: back, transcript: transcript, export: export) { EmptyView() }
    }
}
