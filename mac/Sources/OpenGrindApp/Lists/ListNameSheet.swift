import OpenGrindSession
import SwiftUI

/// The small sheet that only asks for a name: a new list with one question in it, a duplicate, or a new name for a list of yours.
struct ListNameSheet: View {
    enum Purpose: Hashable {
        case newList(adding: String)
        case duplicate(String)
        case rename(String)
    }

    @Bindable var app: AppModel
    let purpose: Purpose
    @State private var name: String
    @FocusState private var fieldHasFocus: Bool

    init(app: AppModel, purpose: Purpose) {
        self.app = app
        self.purpose = purpose
        _name = State(initialValue: Self.startingName(app: app, purpose: purpose))
    }

    private static func startingName(app: AppModel, purpose: Purpose) -> String {
        switch purpose {
        case .newList: ""
        case .duplicate(let id): app.list(id).map { app.uniqueListName(ListMaking.suggestedName(for: [app.shortName(of: $0)])) } ?? ""
        case .rename(let id): app.list(id)?.name ?? ""
        }
    }

    private var title: String {
        switch purpose {
        case .newList: "New list"
        case .duplicate: "Duplicate a list"
        case .rename: "Rename list"
        }
    }

    private var line: String? {
        switch purpose {
        case .newList(let question): "\(app.entry(question)?.title ?? "This question") goes in it first."
        case .duplicate(let id): ListMaking.copyNote(of: app.list(id).map(app.shortName(of:)) ?? "the original")
        case .rename: nil
        }
    }

    private var confirmTitle: String {
        switch purpose {
        case .newList: "Create"
        case .duplicate: "Duplicate"
        case .rename: "Rename"
        }
    }

    private var trimmed: String { name.trimmingCharacters(in: .whitespacesAndNewlines) }

    private var isTaken: Bool {
        if case .rename(let id) = purpose { return app.isListNameTaken(trimmed, except: id) }
        return app.isListNameTaken(trimmed)
    }

    private var canConfirm: Bool {
        if case .rename(let id) = purpose { return app.canUseListName(trimmed, except: id) }
        return app.canUseListName(trimmed)
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(title).font(.ui(18, .bold)).tracking(-0.3).foregroundStyle(Palette.label)
            if let line {
                Text(line).font(.ui(13)).foregroundStyle(Palette.label2).padding(.top, 3).fixedSize(horizontal: false, vertical: true)
            }
            PromptedField("Name your list", text: $name, prompt: "Name your list")
                .accessibilityLabel("Name")
                .focused($fieldHasFocus)
                .padding(.top, 14)
            Text(ListNameWords.taken).font(.ui(12)).foregroundStyle(Palette.label2)
                .opacity(isTaken ? 1 : 0)
                .padding(.top, 6)
            HStack(spacing: 10) {
                Spacer()
                Button("Cancel") { app.listSheet = nil }
                    .buttonStyle(.opengrind(.secondary, .regular))
                    .keyboardShortcut(.cancelAction)
                Button(confirmTitle, action: confirm)
                    .buttonStyle(.opengrind(.primary, .regular))
                    .keyboardShortcut(.defaultAction)
                    .disabled(!canConfirm)
            }
            .padding(.top, 10)
        }
        .padding(.top, 22).padding(.horizontal, 24).padding(.bottom, 20)
        .frame(width: 420)
        .background(Palette.raised)
        .onAppear { fieldHasFocus = true }
    }

    private func confirm() {
        guard canConfirm else { return }
        switch purpose {
        case .newList(let question):
            app.addToMyList(app.createList(named: trimmed), question: question)
            app.listSheet = nil
        case .duplicate(let source):
            guard let id = app.duplicateList(source, named: trimmed) else { return }
            app.listSheet = nil
            app.open(.list(id))
        case .rename(let id):
            app.renameMyList(id, to: trimmed)
            app.listSheet = nil
        }
    }
}
