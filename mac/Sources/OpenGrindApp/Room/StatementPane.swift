import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// What the statement panel reads: the interview room, or a practice attempt.
@MainActor protocol StatementSource: AnyObject, Observable {
    var statementProblem: ProblemPresentation { get }
    /// The interviewer has presented the problem (always, in practice).
    var isStatementRevealed: Bool { get }
    /// Who presents it, for the waiting line.
    var presenterName: String { get }
    /// The question as Flag sees it now. Nil hides Flag.
    var flagSubject: QuestionFlagSubject? { get }
    /// The question's one-sentence Overview, shown under the title. Nil shows none.
    var overview: String? { get }
}

extension InterviewModel: StatementSource {
    /// A Build round's spec follows the stage open now.
    var statementProblem: ProblemPresentation {
        guard let round = setup.problem.buildRound else { return state.problem }
        var problem = state.problem
        let stage = snapshot.buildStage ?? setup.problem.build?.stages.first?.id
        problem.statement = BuildSpec.markdown(problem: setup.problem, format: round.format, stage: stage, language: setup.language)
        problem.examples = BuildSpec.examples(problem: setup.problem, format: round.format, stage: stage)
        return problem
    }
    var isStatementRevealed: Bool { snapshot.problemRevealed }
    var presenterName: String { setup.interviewerName }
    var flagSubject: QuestionFlagSubject? {
        flagOffer?.inRoom(isIdentityHidden: state.problem.isIdentityHidden, lastFailedTest: snapshot.latestRun?.firstFailedTest, openedAt: openedAt)
    }
}


/// The problem statement, examples and constraints in the left panel, shown once the
/// interviewer has presented the problem (`EngineSnapshot.problemRevealed`). Topics and company
/// tags are never shown here: they give the approach away.
struct StatementPane: View {
    let model: any StatementSource
    @Environment(RoomLayoutState.self) private var layout: RoomLayoutState?
    @Environment(\.roomFlagging) private var flagging
    /// At the reading size the head lines up with the page's wider margin, and its words grow with it.
    @Environment(\.statementSize) private var statementSize

    var body: some View {
        if let practice = model as? PracticeModel, let codebase = practice.codebase {
            CodebaseTaskPane(model: practice, codebase: codebase)
        } else if let practice = model as? PracticeModel, let build = practice.build {
            BuildStatementPane(model: practice, build: build)
        } else {
            statement
        }
    }

    private var statement: some View {
        let problem = model.statementProblem
        return Group {
            if model.isStatementRevealed {
                VStack(alignment: .leading, spacing: 0) {
                    HStack(spacing: 8) {
                        if problem.isIdentityHidden {
                            Text("Random interview").font(.ui(statementSize == .reading ? 13 : 12, .medium))
                        }
                        DifficultyPill(difficulty: problem.difficulty)
                        if (model as? PracticeModel)?.showsSolved == true { SolvedPill() }
                        Spacer(minLength: 8)
                        if let flagging, let subject = model.flagSubject {
                            QuestionFlagRoomIcon(state: flagging.state(subject)) { flagging.open(subject) }
                        }
                        if let layout { ReadToggle(layout: layout) }
                    }
                    .foregroundStyle(Palette.label3)
                    .padding(.horizontal, statementSize == .reading ? 26 : 20)
                    .padding(.top, 14)
                    .padding(.bottom, 10)
                    let practice = model as? PracticeModel
                    // Practice's solution opens here, as a Build or system design room's does: two tabs, the panel wide.
                    if let practice, practice.solutionOpen {
                        ChapterTabs(first: "Question", readsSolution: practice.readsSolution,
                                    select: { practice.readsSolution = $0 }, hide: { practice.hideSolution() })
                        Hairline()
                    }
                    if let practice, practice.solutionOpen, practice.readsSolution {
                        PracticeSolutionPage(model: practice)
                    } else {
                        // Title, statement, examples, figures and constraints: one page that scrolls
                        // itself (StatementView).
                        StatementView(content: StatementContent(
                            title: problem.isIdentityHidden ? "Today's problem" : problem.title, overview: model.overview, markdown: problem.statement,
                            examples: problem.examples, figures: problem.figures, constraints: problem.constraints, sql: problem.sql), style: .pane)
                        // The hints and Show solution, under the question.
                        // An online assessment's part 1 has neither: the real round gives no help.
                        if let practice, practice.assessment == nil {
                            PracticeHelpFooter(model: practice, offersSolution: !practice.solutionOpen,
                                               line: "Solve it first, then compare.")
                        }
                    }
                }
                .transition(.opacity)
                // The solution reads at the reading width; hidden, the panel goes back.
                .onChange(of: (model as? PracticeModel)?.solutionOpen ?? false) { _, open in
                    if open { layout?.reading = true } else if layout?.reading == true { layout?.reading = false }
                }
            } else {
                VStack(spacing: 10) {
                    Image(systemName: "doc.text")
                        .font(.ui(20))
                        .foregroundStyle(Palette.label3)
                        .frame(width: 44, height: 44)
                        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
                        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                    Text("The problem appears here")
                        .font(.ui(14, .semibold))
                        .foregroundStyle(Palette.label)
                    Text("\(model.presenterName) will present it in a moment.")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label2)
                }
                .frame(maxWidth: .infinity, maxHeight: .infinity)
                .padding(24)
            }
        }
        .animation(.easeInOut(duration: 0.4), value: model.isStatementRevealed)
    }
}

/// "Read": widens the statement while reading it, then gives the editor its width back.
struct ReadToggle: View {
    @Bindable var layout: RoomLayoutState
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 6, style: .continuous)
        Button {
            withAnimation(.spring(duration: 0.4, bounce: 0.08)) { layout.reading.toggle() }
        } label: {
            HStack(spacing: 5) {
                Image(systemName: layout.reading ? "arrow.down.right.and.arrow.up.left" : "book")
                    .font(.ui(10.5, .semibold))
                Text(layout.reading ? "Done reading" : "Read")
                    .font(.ui(11.5, .semibold))
            }
            .foregroundStyle(layout.reading ? Palette.accentText : (hovering ? Palette.label : Palette.label2))
            .padding(.horizontal, 8)
            .frame(height: 22)
            .background(layout.reading ? Palette.accentTint : (hovering ? Palette.raised2 : Palette.raised), in: shape)
            .overlay(shape.strokeBorder(layout.reading ? Color.clear : Palette.line, lineWidth: 1))
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
        .help(layout.reading ? "Give the editor its width back" : "Widen the problem while you read it")
        .accessibilityLabel(layout.reading ? "Done reading" : "Read the problem wide")
    }
}
