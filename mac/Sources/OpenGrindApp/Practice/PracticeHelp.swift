import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// Under the problem, at the foot of the problem panel: the hints, none shown until asked for and then one at a time, and Show
/// solution. Practice has no panel of its own on the right: what it held is here, beside what it helps with.
struct PracticeHelpFooter: View {
    let model: PracticeModel
    /// A classic Build round has no hints.
    var offersHints = true
    /// Show solution, while the solution isn't open already.
    var offersSolution = true
    /// What the row says when there are no hints to count.
    let line: String
    /// Earlier hints opened again; the others are one line each, so the question keeps its room.
    @State private var opened: Set<Int> = []

    private var hasHints: Bool { offersHints && !model.hints.isEmpty }
    private var hasSolution: Bool { offersSolution && (model.build != nil || model.solution != nil) }

    var body: some View {
        if hasHints || hasSolution {
            VStack(spacing: 0) {
                Hairline()
                if hasHints, !model.hintsShown.isEmpty {
                    // The newest hint in full; earlier ones a line each, opened again with a click.
                    VStack(alignment: .leading, spacing: 6) {
                        let last = model.hintsShown.count - 1
                        ForEach(Array(model.hintsShown.enumerated()), id: \.offset) { index, hint in
                            if index == last || opened.contains(index) {
                                HintCard(number: index + 1, hint: hint)
                                    .onTapGesture { if index != last { opened.remove(index) } }
                            } else {
                                HintLine(number: index + 1, hint: hint) { opened.insert(index) }
                            }
                        }
                    }
                    .padding(.horizontal, 16)
                    .padding(.top, 12)
                }
                // The row as it fits: every button whole, the hint count the first to go.
                ViewThatFits(in: .horizontal) {
                    actions(showsCount: true)
                    actions(showsCount: false)
                }
                .padding(.horizontal, 20)
                .frame(height: 54)
            }
            .animation(.easeInOut(duration: 0.25), value: model.hintsShown.count)
        }
    }

    private func actions(showsCount: Bool) -> some View {
        HStack(spacing: 10) {
            if hasHints {
                if model.nextHint != nil {
                    Button {
                        model.revealNextHint()
                    } label: {
                        Label(model.hintsShown.isEmpty ? "Show a hint" : "Show hint \(model.hintsShown.count + 1)",
                              systemImage: "lightbulb")
                    }
                    .buttonStyle(.opengrind(.secondary, .medium))
                    .fixedSize()
                    .disabled(model.isFinished)
                }
                if showsCount || model.nextHint == nil {
                    Text(model.nextHint == nil ? "Every hint shown" : "\(model.hintsShown.count) of \(Format.count(model.hints.count, "hint"))")
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(1)
                        .fixedSize()
                }
            } else {
                Text(line)
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
                    .lineLimit(1)
            }
            Spacer(minLength: 8)
            // Help when stuck: only when asked for, never offered by a timer or a count.
            if let app = AppModel.current, app.offersHelp(on: model) {
                AskTeacherButton { app.askForHelp(model) }
            }
            if hasSolution {
                Button("Show solution") {
                    if model.solutionAsksFirst { model.asksBeforeSolution = true } else { model.openSolution() }
                }
                .buttonStyle(.opengrind(.secondary, .medium))
                .fixedSize()
                .disabled(model.isFinished && model.solutionStage != .shown)
                .help(model.solutionStage == .shown ? "Open the solution again"
                      : "Opens the solution across the window. The attempt is then saved as solution shown.")
                .popover(isPresented: Binding(get: { model.asksBeforeSolution }, set: { model.asksBeforeSolution = $0 }), arrowEdge: .top) {
                    SolutionAsk(model: model)
                }
            }
        }
    }
}

/// Show solution's question, the first time in an attempt: the solution opens on the question first, and the attempt is then saved
/// as solution shown. A hint left to show is offered instead.
struct SolutionAsk: View {
    let model: PracticeModel

    var body: some View {
        VStack(alignment: .leading, spacing: 6) {
            Text("Open the solution?")
                .font(.ui(14, .semibold))
                .foregroundStyle(Palette.label)
            Text("It opens on the question first. This attempt is then saved as solution shown. Your code stays as it is.")
                .font(.ui(12.5))
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
            HStack(spacing: 8) {
                Spacer(minLength: 0)
                if model.nextHint != nil {
                    Button("Show a hint instead") {
                        model.asksBeforeSolution = false
                        model.revealNextHint()
                    }
                    .buttonStyle(.opengrind(.secondary, .small))
                }
                Button("Open solution") { model.openSolution() }
                    .buttonStyle(.opengrind(.primary, .small))
                    .keyboardShortcut(.defaultAction)
            }
            .padding(.top, 8)
        }
        .padding(16)
        .frame(width: 320)
    }
}

/// A room's solution across the whole room window. A DSA or SQL one reads the question first, then the hints, the approaches, the
/// code and the mistakes, as a question's page reads it; a Build room's reads its story or its chapter. The room waits underneath as it was; Back
/// or Esc goes back to the code.
struct PracticeSolutionWindow: View {
    let model: PracticeModel
    let app: AppModel
    @State private var question: CatalogQuestion?
    @State private var loaded = false

    var body: some View {
        Group {
            if !loaded {
                Palette.base.ignoresSafeArea()
            } else if let build = model.build {
                // A Build room's story or chapter, in the room's format and code language.
                FullSolutionWindow(app: app, solution: PageSolution(
                    title: model.problem.title, category: HomeFile.shared.name(ofCategory: "build"), kind: .buildRoom(build, language: model.language, story: question?.buildStory),
                    place: build.solutionPlace, back: "Back to your code")) { model.hideSolution() }
            } else {
                let problem = model.statementProblem
                let title = problem.isIdentityHidden ? "Today's problem" : problem.title
                FullSolutionWindow(app: app, solution: PageSolution(
                    title: title, category: HomeFile.shared.name(ofCategory: model.problem.sql == nil ? "dsa" : "sql"),
                    kind: .approaches(ApproachSolution(question: question, dossier: model.problem),
                                      question: StatementContent(title: title, markdown: problem.statement, examples: problem.examples,
                                                                 figures: problem.figures, constraints: problem.constraints, sql: problem.sql),
                                      hints: model.hints.map(\.text)),
                    place: model.solutionPlace, back: "Back to your code")) { model.hideSolution() }
            }
        }
        .task(id: model.problem.id) {
            question = try? await app.loadCatalogQuestion(model.problem.id, fetch: false)
            loaded = true
        }
    }
}

/// A Build room begun again, in the code panel's top row since it is the code that goes. It asks first, in the system's dialog.
/// Back leaves with the draft kept; nothing here touches another format or language.
struct BuildStartOverButton: View {
    let model: PracticeModel
    @State private var confirming = false

    var body: some View {
        Button("Start over") { confirming = true }
            .buttonStyle(.opengrind(.ghost, .small))
            .disabled(model.isFinished)
            .help("Begin this format again in this language. Its draft goes.")
            .confirmationDialog("Start over?", isPresented: $confirming) {
                Button("Start over", role: .destructive) { Task { await model.startOverBuild() } }
                Button("Keep going", role: .cancel) {}
            } message: {
                Text("This format begins again in this language, and its draft goes.")
            }
    }
}

/// An earlier hint, folded to one line under the newest.
private struct HintLine: View {
    let number: Int
    let hint: PracticeHint
    let open: () -> Void

    var body: some View {
        Button(action: open) {
            HStack(spacing: 6) {
                Image(systemName: "lightbulb.fill").font(.ui(10)).foregroundStyle(Palette.accentText)
                SectionLabel("Hint \(number)", color: Palette.accentText)
                Text(markdown: hint.text)
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
                    .lineLimit(1)
                Spacer(minLength: 0)
                Image(systemName: "chevron.down").font(.ui(9.5, .semibold)).foregroundStyle(Palette.label3)
            }
            .padding(.horizontal, 12)
            .frame(height: 30)
            .frame(maxWidth: .infinity, alignment: .leading)
            .background(Palette.raised, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .help("Show hint \(number) again")
        .accessibilityLabel("Hint \(number): \(hint.text)")
    }
}

private struct HintCard: View {
    let number: Int
    let hint: PracticeHint

    var body: some View {
        VStack(alignment: .leading, spacing: 6) {
            HStack(spacing: 6) {
                Image(systemName: "lightbulb.fill").font(.ui(10)).foregroundStyle(Palette.accentText)
                SectionLabel("Hint \(number)", color: Palette.accentText)
                Spacer()
                Text(Format.clock(hint.at))
                    .font(.mono(10.5))
                    .foregroundStyle(Palette.label3)
                    .help("Shown \(Format.clock(hint.at)) into the attempt")
            }
            Text(markdown: hint.text)
                .font(.ui(13))
                .lineSpacing(3)
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
                .textSelection(.enabled)
        }
        .padding(12)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}
