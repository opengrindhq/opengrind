import AppKit
import OpenGrindCore
import SwiftUI

/// ⌘K: a box at the top centre over the library, finding questions, companies, lists and your stories. Return opens the row,
/// ⌘Return starts Practice. A key monitor reads the moving keys, so they reach the box before the page's own shortcuts (a
/// question's ⌘Return is its Practice button).
struct SearchBox: View {
    let app: AppModel
    @Bindable var model: SearchBoxModel
    @FocusState private var fieldFocused: Bool
    @State private var monitor: Any?
    @State private var listHeight: CGFloat = 0

    var body: some View {
        GeometryReader { proxy in
            let top: CGFloat = proxy.size.height < 800 ? 64 : 104
            ZStack(alignment: .top) {
                Color(white: 0.03, opacity: 0.58)
                    .contentShape(Rectangle())
                    .onTapGesture { app.closeSearch() }
                    .accessibilityHidden(true)
                box(maxList: max(120, proxy.size.height - top - 54 - 38 - 40))
                    .frame(width: min(640, proxy.size.width - 48))
                    .padding(.top, top)
            }
        }
        .ignoresSafeArea()
        .onAppear(perform: start)
        .onDisappear(perform: stop)
    }

    private func box(maxList: CGFloat) -> some View {
        let shape = RoundedRectangle(cornerRadius: 14, style: .continuous)
        return VStack(spacing: 0) {
            field
            if !model.groups.isEmpty || model.isEmptyResult {
                Hairline()
                results.frame(height: min(listHeight, maxList))
            }
            if model.showsFooter { footer }
        }
        .background(Palette.menu, in: shape)
        .clipShape(shape)
        .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
        .shadow(color: .black.opacity(0.6), radius: 40, y: 28)
        .accessibilityAddTraits(.isModal)
        .accessibilityLabel("Search")
    }

    private var field: some View {
        HStack(spacing: 12) {
            Image(systemName: "magnifyingglass")
                .font(.ui(15, .medium))
                .foregroundStyle(Palette.label3)
                .accessibilityHidden(true)
            PromptedField("Search", text: $model.text, prompt: "Search", well: false)
                .font(.ui(18))
                .tracking(-0.18)
                .foregroundStyle(Palette.label)
                .focused($fieldFocused)
                .background(KeyboardTaker { model.fieldIsNowLive() })
                .accessibilityLabel("Search questions, companies, lists and your stories")
            KeyHint("esc")
        }
        .padding(.horizontal, 18)
        .frame(height: 54)
    }

    private var results: some View {
        ScrollViewReader { reader in
            // Lazy: See all can open thousands of rows.
            let selectedID = model.selected?.id
            ScrollView {
                LazyVStack(alignment: .leading, spacing: 0) {
                    if model.isEmptyResult {
                        Text("Nothing matches. Try other words.")
                            .font(.ui(13))
                            .foregroundStyle(Palette.label3)
                            .padding(.horizontal, 20)
                            .frame(height: 54)
                    }
                    ForEach(model.groups) { group in
                        SectionLabel(group.title)
                            .padding(.horizontal, 20)
                            .padding(.top, 12)
                            .padding(.bottom, 5)
                        ForEach(group.hits) { hit in
                            SearchRow(hit: hit, query: model.query, isSelected: hit.id == selectedID, pointerMoved: { model.pointerMoved(to: NSEvent.mouseLocation, over: hit.id) }) { app.open(hit) }
                                .id(hit.id)
                        }
                    }
                }
                .padding(.bottom, 8)
                .frame(maxWidth: .infinity, alignment: .leading)
                .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { listHeight = $0 }
            }
            .scrollIndicators(.automatic)
            .onChange(of: model.reveals) {
                if let id = model.selectedID { reader.scrollTo(id) }
            }
        }
    }

    private var footer: some View {
        HStack(spacing: 8) {
            if model.query.isEmpty {
                Text("Searches questions, companies, lists and your stories")
                    .lineLimit(1)
            }
            Spacer(minLength: 8)
            if model.canMove {
                KeyHint("↑")
                KeyHint("↓")
                Text("move").padding(.leading, 2)
            }
        }
        .font(.ui(12))
        .foregroundStyle(Palette.label3)
        .padding(.horizontal, 18)
        .frame(height: 38)
        .overlay(alignment: .top) { Hairline() }
    }

    // MARK: - Keys

    private func start() {
        guard monitor == nil else { return }
        monitor = NSEvent.addLocalMonitorForEvents(matching: .keyDown) { event in
            handle(event) ? nil : event
        }
    }

    private func stop() {
        if let monitor { NSEvent.removeMonitor(monitor) }
        monitor = nil
    }

    /// True when the box took the key. An input method composing text keeps Return and the arrows.
    private func handle(_ event: NSEvent) -> Bool {
        guard app.searchBox === model, event.window === app.libraryWindow || app.libraryWindow == nil else { return false }
        if let editor = event.window?.firstResponder as? NSTextView, editor.hasMarkedText() { return false }
        switch SearchKey.of(keyCode: event.keyCode, command: event.modifierFlags.contains(.command), characters: event.charactersIgnoringModifiers) {
        case .up: model.move(by: -1)
        case .down: model.move(by: 1)
        case .open:
            if let hit = model.selected { app.open(hit) }
        case .practice:
            if let hit = model.selected { app.practice(hit) }
        case .close: app.closeSearch()
        case .leave:
            app.closeSearch()
            return false
        case .none: return false
        }
        return true
    }
}

private struct SearchRow: View {
    let hit: SearchHit
    let query: String
    let isSelected: Bool
    /// The pointer moved over this row: it selects, as in a menu, so only one row is ever lit.
    let pointerMoved: () -> Void
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            HStack(spacing: 12) {
                Image(systemName: hit.kind.systemImage)
                    .font(.ui(13))
                    .foregroundStyle(isSelected ? Palette.accentText : Palette.label3)
                    .frame(width: 16)
                    .accessibilityHidden(true)
                HStack(spacing: 6) {
                    Text(marked(hit.title, weight: .medium, plain: Palette.label))
                        .font(.ui(13, .medium))
                        .lineLimit(1)
                        .help(hit.title)
                    if let known = hit.knownAs {
                        Text("known as \(Text(marked(known, weight: .regular, plain: Palette.label3)))")
                            .font(.ui(13))
                            .foregroundStyle(Palette.label3)
                            .lineLimit(1)
                            .padding(.leading, 2)
                    }
                }
                .layoutPriority(1)
                Spacer(minLength: 8)
                if isSelected {
                    keys
                } else {
                    if let detail = hit.detail {
                        Text(detail)
                            .font(.ui(12))
                            .foregroundStyle(Palette.label3)
                            .lineLimit(1)
                    }
                    if hit.kind == .question {
                        // A slot of one width, with or without a pill, so the category words hold a column.
                        Color.clear
                            .frame(width: Metrics.difficultyColumn, height: 20)
                            .overlay(alignment: .leading) {
                                if let difficulty = hit.difficulty { DifficultyPill(difficulty: difficulty) }
                            }
                    }
                }
            }
            .padding(.horizontal, 12)
            .frame(height: 38)
            .background(isSelected ? Palette.accentTint : .clear, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
            .contentShape(Rectangle())
            .padding(.horizontal, 8)
        }
        .buttonStyle(.plain)
        .onContinuousHover { phase in
            if case .active = phase { pointerMoved() }
        }
        .accessibilityLabel(accessibilityName)
    }

    private var keys: some View {
        HStack(spacing: 6) {
            Text(hit.kind == .more ? "Show" : "Open").font(.ui(12)).foregroundStyle(Palette.label3)
            KeyHint("↩")
            if hit.canPractice {
                Text("Practice").font(.ui(12)).foregroundStyle(Palette.label3).padding(.leading, 6)
                KeyHint("⌘↩")
            }
        }
        .fixedSize()
    }

    private var accessibilityName: String {
        if case .more(let group) = hit.target { return "See all \(group)" }
        return [hit.title, hit.knownAs.map { "known as \($0)" }, hit.detail].compactMap { $0 }.joined(separator: ", ")
    }

    private func marked(_ text: String, weight: Font.Weight, plain: Color) -> AttributedString {
        var out = AttributedString(text)
        out.foregroundColor = plain
        for range in SearchBoxModel.marks(in: text, query: query) {
            guard let lower = AttributedString.Index(range.lowerBound, within: out),
                  let upper = AttributedString.Index(range.upperBound, within: out) else { continue }
            out[lower..<upper].foregroundColor = Palette.accentText
            out[lower..<upper].font = .ui(13, .bold)
        }
        return out
    }
}

/// The sidebar's quiet way to the search box.
struct SidebarSearchRow: View {
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: action) {
            HStack(spacing: 10) {
                Image(systemName: "magnifyingglass")
                    .font(.ui(12.5, .medium))
                    .frame(width: 16)
                    .accessibilityHidden(true)
                Text("Search")
                    .font(.ui(13, .medium))
                Spacer(minLength: 6)
                KeyHint("⌘K")
            }
            .foregroundStyle(hovering ? Palette.label2 : Palette.label3)
            .padding(.leading, 10)
            .padding(.trailing, 8)
            .frame(height: 32)
            .background(hovering ? Palette.fill : Palette.fill2, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .help("Search everything (⌘K)")
        .accessibilityLabel("Search, Command K")
    }
}

/// Tells the app which window is the library's: the search box opens only while that one is key, which also rules out any sheet on it.
struct WindowReporter: NSViewRepresentable {
    let report: (NSWindow?) -> Void

    final class Probe: NSView {
        var report: ((NSWindow?) -> Void)?
        override func viewDidMoveToWindow() { report?(window) }
    }

    func makeNSView(context: Context) -> Probe {
        let probe = Probe()
        probe.report = report
        return probe
    }

    func updateNSView(_ view: Probe, context: Context) {}
}

/// Puts the keyboard in the field it sits behind, once that field is in the window. SwiftUI's focus can't take the keyboard from a
/// field that already has it, such as Explore's search behind ⌘K, so what was typed went to the page under the box. AppKit's first
/// responder can: this asks for the text field at its own centre, and tries again for a moment while the box settles.
private struct KeyboardTaker: NSViewRepresentable {
    /// The field has the keyboard.
    let isLive: () -> Void

    func makeNSView(context: Context) -> Probe {
        let probe = Probe()
        probe.isLive = isLive
        return probe
    }
    func updateNSView(_ view: Probe, context: Context) {}

    final class Probe: NSView {
        var isLive: (() -> Void)?
        private var tries = 0

        override func viewDidMoveToWindow() {
            super.viewDidMoveToWindow()
            tries = 0
            if window != nil { take() }
        }

        private func take() {
            guard let window, let content = window.contentView else { return }
            let centre = content.convert(NSPoint(x: bounds.midX, y: bounds.midY), from: self)
            func fields(in view: NSView) -> [NSTextField] { ((view as? NSTextField).map { [$0] } ?? []) + view.subviews.flatMap(fields) }
            let found = fields(in: content).first { $0.isEditable && content.convert($0.bounds, from: $0).insetBy(dx: 0, dy: -8).contains(centre) }
            if let field = found {
                if (window.firstResponder as? NSTextView)?.delegate as? NSTextField !== field { window.makeFirstResponder(field) }
                if let editor = window.firstResponder as? NSTextView, editor.delegate as? NSTextField === field {
                    // Taking the field selects what it holds; what was typed before this moment stays, and typing goes after it.
                    editor.setSelectedRange(NSRange(location: (editor.string as NSString).length, length: 0))
                    isLive?()
                    return
                }
            }
            tries += 1
            guard tries < 20 else { return }
            DispatchQueue.main.asyncAfter(deadline: .now() + 0.05) { [weak self] in self?.take() }
        }
    }
}
