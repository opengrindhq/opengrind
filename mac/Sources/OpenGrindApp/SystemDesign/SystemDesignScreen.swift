import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// System design practice: the question on the left and the whiteboard on the right. The
/// solution is closed until the person opens it, and then reads across the whole room, with Back to the board. There is no score,
/// no timer, no editor and no model; the room is the Board and something to read.
struct SystemDesignScreen: View {
    @Bindable var model: SystemDesignPractice
    let app: AppModel
    @Environment(\.colorScheme) private var colorScheme
    @AppStorage("systemDesign.questionWidth") private var questionWidth = 500.0
    @State private var liveWidth: CGFloat?
    @State private var dragStart: CGFloat?
    @Environment(\.reducesMotion) private var reduceMotion

    private static let leftMin: CGFloat = 380
    private static let boardMin: CGFloat = 420

    var body: some View {
        VStack(spacing: 0) {
            topBar.titleBarRow()
                .background { if model.showsFinish { SolveGlow(animates: !reduceMotion && !model.finishDrawn) } }
            GeometryReader { proxy in
                columns(in: proxy.size.width)
            }
            .padding([.horizontal, .bottom], Metrics.gutter)
        }
        .disabled(model.solutionOpen)
        .accessibilityHidden(model.solutionOpen)
        // Out of sight too: the board's web view would otherwise show through the reader.
        .opacity(model.solutionOpen ? 0 : 1)
        .overlay {
            if model.solutionOpen, let question = model.question, let kind = question.solutionKind {
                FullSolutionWindow(app: app, solution: PageSolution(
                    title: question.title, category: "System design", kind: kind,
                    place: model.solutionPlace, back: "Back to your board")) { model.solutionOpen = false }
                    .transition(.opacity)
            }
        }
        .animation(.easeOut(duration: 0.15), value: model.solutionOpen)
        .overlay {
            if let figure = model.expanded {
                ExpandedFigureView(figure: figure) { model.expanded = nil }
                    .ignoresSafeArea()
            }
        }
        .background(Palette.base)
        .ignoresSafeArea()
        // The row needs one real toolbar item to keep its height; Back is in the top row, as in every room.
        .windowChrome { RoomChromeSpace() }
        .navigationTitle(model.listing.title)
        // Ask Sam's start sheet.
        .sheet(item: Binding(get: { app.helpStart }, set: { if $0 == nil { Task { await app.closeHelpStart() } } })) { sheet in
            HelpStartSheet(model: sheet, app: app)
        }
        .onChange(of: colorScheme) { _, scheme in model.board.apply(appIsDark: scheme == .dark) }
        // The pen is under the first key as the room opens.
        .task { await model.board.focusWhenReady() }
        .background { if boardShown && model.expanded == nil { boardZoomKeys } }
    }

    /// ⌘+ (or ⌘=), ⌘− and ⌘0 zoom the board, the keys the solution's figure uses, whichever part of the room has the keyboard. With the
    /// board holding the keyboard the page answers them itself and these do nothing (`zoomKey`).
    private var boardZoomKeys: some View {
        ZStack {
            Button("Zoom in") { model.board.zoomKey(.zoomIn) }.keyboardShortcut("=", modifiers: .command)
            Button("Zoom in") { model.board.zoomKey(.zoomIn) }.keyboardShortcut("+", modifiers: .command)
            Button("Zoom in") { model.board.zoomKey(.zoomIn) }.keyboardShortcut("=", modifiers: [.command, .shift])
            Button("Zoom out") { model.board.zoomKey(.zoomOut) }.keyboardShortcut("-", modifiers: .command)
            Button("Actual size") { model.board.zoomKey(.reset) }.keyboardShortcut("0", modifiers: .command)
        }
        .opacity(0)
        .allowsHitTesting(false)
        .accessibilityHidden(true)
    }

    /// The board is hidden while the solution is read over the room; it stays loaded, so the drawing and its undo history are there
    /// when Back brings it.
    private var boardShown: Bool { !model.solutionOpen }

    private func columns(in total: CGFloat) -> some View {
        let room = max(Self.leftMin, total - Metrics.gutter - Self.boardMin)
        let stored = liveWidth ?? CGFloat(questionWidth)
        let width = min(max(stored, Self.leftMin), room)
        return HStack(spacing: 0) {
            SystemDesignLeftPanel(model: model, app: app)
                .frame(width: width)
                .panel()
            handle(width: width, room: room)
            // A web view would draw over the modal, and over the finished card: the card shows the drawing as a faded picture instead.
            BoardWebView(controller: model.board, isHidden: !boardShown || model.expanded != nil || model.showsFinish, corners: .all)
                .overlay(alignment: .topTrailing) {
                    if let problem = model.board.loadProblem ?? model.saveProblem, boardShown {
                        Label(problem, systemImage: "exclamationmark.triangle.fill")
                            .font(.ui(12))
                            .foregroundStyle(Palette.negative)
                            .padding(12)
                    }
                }
                .frame(maxWidth: .infinity, maxHeight: .infinity)
                .overlay { if model.showsFinish, boardShown { finishLayer } }
                .frame(width: boardShown ? nil : 0)
                .panel()
                .opacity(boardShown ? 1 : 0)
        }
    }

    /// Finish practice's card over the faded drawing. A click around it puts it away and the board comes back; Finished brings it again.
    @ViewBuilder private var finishLayer: some View {
        if let card = app.designCard(for: model) {
            let animates = !reduceMotion && !model.finishDrawn
            ZStack(alignment: .top) {
                Palette.panel
                if let picture = model.finishPicture, let image = NSImage(data: picture.png) {
                    Image(nsImage: image).resizable().scaledToFit().padding(40).opacity(0.3)
                        .frame(maxWidth: .infinity, maxHeight: .infinity)
                }
                Color.clear.contentShape(Rectangle())
                    .onTapGesture { model.showsFinish = false }
                    .accessibilityHidden(true)
                // The checkpoints can make the card taller than the room: then it scrolls inside its own frame.
                ViewThatFits(in: .vertical) {
                    finishCard(card, animates: animates)
                    ScrollView { finishCard(card, animates: animates).padding(.bottom, 24) }
                }
            }
        }
    }

    /// The finished card itself: the headline, the card, and a story question's checkpoints.
    private func finishCard(_ card: SolveCard, animates: Bool) -> some View {
        VStack(alignment: .leading, spacing: 14) {
            SolveHeadline(word: card.headline, quiet: nil, animates: animates)
            SolveCardView(card: card, animates: animates, isOpening: false,
                          goNext: { app.designGoNext() }, compare: { model.compare() }, quiet: { app.designCardQuiet() })
            if !model.checkpoints.isEmpty {
                DesignCheckpointsView(
                    checkpoints: model.checkpoints, checks: $model.checks, stepTitle: { model.stepTitle($0) },
                    read: { model.read(step: $0) },
                    askSam: app.offersHelp(on: model) ? { app.askToCheck(model) } : nil)
                    .momentCard(animates: animates)
            }
        }
        .padding(.horizontal, 20)
        .padding(.vertical, 18)
        .frame(maxWidth: 600, alignment: .leading)
        .fixedSize(horizontal: false, vertical: true)
        .background(Palette.panel, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
        .shadow(color: .black.opacity(0.12), radius: 20, y: 8)
        .padding(.horizontal, 32)
        .padding(.top, 110)
        .onAppear { model.finishDrawn = true }
    }

    private func handle(width: CGFloat, room: CGFloat) -> some View {
        ColumnHandle(
            help: "Drag to resize · double-click to reset",
            changed: { translation in
                let start = dragStart ?? width
                dragStart = start
                liveWidth = min(max(start + translation, Self.leftMin), room)
            },
            ended: {
                if let liveWidth { questionWidth = Double(liveWidth) }
                liveWidth = nil
                dragStart = nil
            },
            reset: { questionWidth = 500 })
    }

    /// Back, then the room's own controls on the right, Finish practice last. Nothing here is graded or saved to History, and the
    /// drawing is kept as it is drawn: Finish shows what this visit did, and then it is a quiet Finished.
    private var topBar: some View {
        RoomTopRow(trailingReserve: 12) {
            RoomBackLink(app: app)
        } centre: {
            HStack(spacing: 7) {
                Image(systemName: SessionKindTiles.symbol(.practice)).font(.ui(11.5, .medium))
                Text(SessionKindTiles.title(.practice)).font(.ui(12, .semibold))
                Text("nothing is graded").font(.ui(12)).foregroundStyle(Palette.label3)
            }
            .foregroundStyle(Palette.label2)
            .padding(.horizontal, 12)
            .frame(height: 30)
            .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 9, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            .accessibilityElement(children: .combine)
            .fixedSize()
            // Words only: a double-click on it goes to the title bar behind.
            .allowsHitTesting(false)
        } trailing: {
            ThemeSwitchButton(app: app)
            QuestionFlagButton(app: app, subject: QuestionFlagSubject(listing: model.listing))
            if model.listing.hasRooms {
                // The board is this screen's work, so neither way out of it is the filled button.
                SessionKindButton(kind: .learn, size: .small) {
                    app.startSystemDesignSession(model.listing.id, kind: .learn)
                }
                .help("Learn it with a mentor, at the board")
                SessionKindButton(kind: .interview, size: .small) {
                    app.startSystemDesignSession(model.listing.id, kind: .interview)
                }
                .help("A mock interview on it")
            }
            finishButton
        }
    }

    @ViewBuilder private var finishButton: some View {
        if model.finished == nil {
            Button { Task { await app.finishSystemDesign() } } label: {
                HStack(spacing: 7) {
                    Image(systemName: "flag.checkered").font(.ui(11.5))
                    Text("Finish practice")
                    KeyHint("⌘.", style: .onAccent)
                }
                .fixedSize()
            }
            .buttonStyle(.opengrind(.primary, .medium))
            .disabled(model.question == nil)
            .help("See what this practice did. Your drawing is kept (⌘.)")
        } else {
            Button {
                if model.showsFinish { model.showsFinish = false } else { Task { await app.finishSystemDesign() } }
            } label: {
                HStack(spacing: 6) {
                    Image(systemName: "checkmark").font(.ui(11, .semibold))
                    Text("Finished")
                }
                .foregroundStyle(Palette.positive)
                .fixedSize()
            }
            .buttonStyle(.opengrind(.secondary, .medium))
            .help(model.showsFinish ? "Put the card away" : "Show what this practice did")
        }
    }
}

/// The left panel: the question (`SystemDesignChapter`), and under it Show solution, which reads it across the room.
private struct SystemDesignLeftPanel: View {
    @Bindable var model: SystemDesignPractice
    let app: AppModel
    @Environment(\.colorScheme) private var colorScheme

    var body: some View {
        VStack(spacing: 0) {
            switch model.content {
            case .loading:
                LoadingSkeleton(shape: .page, inset: false).padding(.horizontal, 22).padding(.top, 20)
            case .failed(let message):
                EmptyNote(systemImage: "exclamationmark.triangle", title: "This question didn't open", message: message) { EmptyView() }
            case .ready(let question):
                content(question)
            }
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
    }

    @ViewBuilder private func content(_ question: SystemDesignQuestion) -> some View {
        questionPage(question)
        if question.chapter != nil || offersHelp {
            // Once seen, help is still there and is told it was; Show solution opens it again where it was left.
            ChapterShowSolutionFooter(line: model.solutionOpenedAt == nil ? "Draw it first, then compare." : "",
                                      help: offersHelp ? { app.askForHelp(model) } : nil,
                                      show: question.chapter == nil ? nil : { model.solutionOpen = true })
        }
    }

    /// Ask Sam is under the question, only where Learn is offered (a written solution and a dossier), and nothing offers it by
    /// itself.
    private var offersHelp: Bool { app.offersHelp(on: model) }

    /// The same pieces as a DSA question's header: the difficulty pill, then tags, then the title.
    private func questionPage(_ question: SystemDesignQuestion) -> some View {
        VStack(spacing: 0) {
            VStack(alignment: .leading, spacing: 12) {
                let track = Tag(app.systemDesign.shownTrackName(question.track))
                let category = Tag(app.systemDesign.categoryName(of: model.listing))
                ViewThatFits(in: .horizontal) {
                    HStack(spacing: 8) { DifficultyPill(difficulty: question.difficulty); track; category }
                    VStack(alignment: .leading, spacing: 6) {
                        HStack(spacing: 8) { DifficultyPill(difficulty: question.difficulty); track }
                        category
                    }
                }
                Text(question.title)
                    .display(30, .bold)
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
            }
            // On the statement's left edge and measure (its page is `bare`), so the header doesn't sit centred over left-set text.
            .padding(.horizontal, Metrics.pageMargin)
            .padding(.top, 26)
            .frame(maxWidth: Metrics.readingWidth + 2 * Metrics.pageMargin, alignment: .leading)
            .frame(maxWidth: .infinity, alignment: .leading)
            page(model.cached("question") { SystemDesignChapter.questionPage(question) })
        }
    }

    private func page(_ html: String) -> some View {
        SystemDesignPageView(html: html, dark: colorScheme == .dark) { model.expanded = $0 }
            .frame(maxWidth: .infinity, maxHeight: .infinity)
    }
}
