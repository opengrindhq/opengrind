import AppKit
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// The statement panel of a Build room, built from the blueprint for the format chosen. statement.md stays on the question's page.
struct BuildStatementPane: View {
    let model: PracticeModel
    let build: BuildRoom
    @Environment(RoomLayoutState.self) private var layout: RoomLayoutState?
    @Environment(\.roomFlagging) private var flagging
    @Environment(\.colorScheme) private var colorScheme

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 8) {
                // The same header as every room's statement panel.
                Text(build.format.title).font(.ui(12, .medium))
                DifficultyPill(difficulty: model.problem.difficulty)
                if model.showsSolved { SolvedPill() }
                Spacer(minLength: 8)
                if let flagging, let subject = model.flagSubject {
                    QuestionFlagRoomIcon(state: flagging.state(subject)) { flagging.open(subject) }
                }
                // While the solution is open the code steps aside, as a system design room's board does; this brings it back.
                if let layout, build.solutionOpen {
                    Button(layout.alone ? "Show code" : "Hide code") {
                        withAnimation(.spring(duration: 0.4, bounce: 0.08)) { layout.alone.toggle() }
                    }
                    .buttonStyle(.opengrind(.ghost, .small))
                    .help(layout.alone ? "Show the code beside the solution" : "Read the solution across the whole room")
                }
                if let layout, !layout.alone { ReadToggle(layout: layout) }
            }
            .foregroundStyle(Palette.label3)
            .padding(.horizontal, 20)
            .padding(.top, 14)
            .padding(.bottom, 10)
            // The solution as a system design room shows it: two tabs, the panel wide, the chapter a step at a time.
            if build.solutionOpen {
                ChapterTabs(first: "Brief", readsSolution: build.readsSolution,
                            select: { build.readsSolution = $0 }, hide: { model.hideSolution() })
                Hairline()
            }
            if build.solutionOpen && build.readsSolution {
                BuildSolutionPage(model: model, build: build)
            } else {
                brief
                // The hints and Show solution, under the brief. A classic round has no hints.
                PracticeHelpFooter(model: model, offersHints: build.format != .classic, offersSolution: !build.solutionOpen,
                                   line: build.format == .classic ? "Design it first, then compare." : "Write it first, then compare.")
            }
        }
        .animation(.easeInOut(duration: 0.25), value: build.progress.stage)
        // The solution fills the room, as it does in a system design room; Show code puts it at the reading width beside the code.
        // Hidden, the panel goes back.
        .onChange(of: build.solutionOpen, initial: true) { _, open in
            if open {
                layout?.reading = true
                layout?.alone = true
            } else {
                layout?.alone = false
                if layout?.reading == true { layout?.reading = false }
            }
        }
    }

    @ViewBuilder private var brief: some View {
        if build.format == .implementation {
            StageRail(build: build)
                .padding(.horizontal, 20)
                .padding(.bottom, 10)
        }
        if build.format == .classic {
            ClassicBrief(model: model, build: build)
        } else {
            StatementView(content: build.statement(language: model.language), style: .pane)
                .id(build.progress.stage)
                .transition(.opacity)
            foot
        }
    }

    /// Copy for a stage's new methods, and the way past a stage someone is stuck on.
    @ViewBuilder private var foot: some View {
        let stubs = build.newMethodStubs(language: model.language)
        if stubs != nil || build.progress.canSkip {
            Hairline()
            HStack(spacing: 8) {
                if let stubs {
                    CopyMethodsButton(text: stubs)
                }
                Spacer(minLength: 8)
                if build.progress.canSkip {
                    Button("Skip this stage") { model.skipStage() }
                        .buttonStyle(.opengrind(.ghost, .small))
                        .disabled(model.isFinished || model.isHelpOn)
                        .help(model.isHelpOn ? "Turn off help to skip a stage" : "Opens the next stage. This attempt then can't count as solved.")
                }
            }
            .padding(.horizontal, 14)
            .frame(height: 44)
        }
    }
}

/// Where an implementation round is: one mark per stage, the current one named. Stages ahead stay unnamed.
private struct StageRail: View {
    let build: BuildRoom

    var body: some View {
        let stages = build.blueprint.stages
        let current = build.progress.currentIndex ?? 0
        VStack(alignment: .leading, spacing: 6) {
            HStack(spacing: 4) {
                ForEach(Array(stages.enumerated()), id: \.offset) { index, stage in
                    Capsule()
                        .fill(color(index: index, stage: stage, current: current))
                        .frame(height: 3)
                }
            }
            if let stage = build.progress.currentStage {
                HStack(spacing: 5) {
                    Text("Stage \(current + 1) of \(stages.count)")
                        .font(.mono(11, .medium))
                        .foregroundStyle(Palette.label3)
                    Text(stage.title)
                        .font(.ui(12, .medium))
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                }
            }
        }
        .accessibilityElement(children: .combine)
    }

    private func color(index: Int, stage: BuildStage, current: Int) -> Color {
        if index == current { return Palette.accent }
        if index > current { return Palette.fill }
        return build.progress.skipped.contains(stage.id) ? Palette.glyph3 : Palette.positive
    }
}

private struct CopyMethodsButton: View {
    let text: String
    @State private var copied = false

    var body: some View {
        Button {
            NSPasteboard.general.clearContents()
            NSPasteboard.general.setString(text, forType: .string)
            copied = true
        } label: {
            Label(copied ? "Copied" : "Copy new methods", systemImage: copied ? "checkmark" : "doc.on.doc")
        }
        .buttonStyle(.opengrind(.secondary, .small))
        .onChange(of: text) { copied = false }
    }
}

/// Classic LLD: the vague opener and what asking draws out, one line at a time. Nothing is printed before it is asked for.
private struct ClassicBrief: View {
    let model: PracticeModel
    let build: BuildRoom

    var body: some View {
        let shown = Array(build.reveals.prefix(build.revealed))
        VStack(spacing: 0) {
            ScrollView {
                VStack(alignment: .leading, spacing: 14) {
                    // Set as the statement panel's title is, so the three formats open alike.
                    Text(build.blueprint.scenario.opener)
                        .display(19, .bold)
                        .foregroundStyle(Palette.label)
                        .fixedSize(horizontal: false, vertical: true)
                        .textSelection(.enabled)
                    ForEach(build.told) { requirement in
                        Text(requirement.text)
                            .font(.ui(13))
                            .lineSpacing(3)
                            .foregroundStyle(Palette.label2)
                            .fixedSize(horizontal: false, vertical: true)
                            .textSelection(.enabled)
                    }
                    ForEach(shown) { item in
                        RevealCard(item: item)
                            .transition(.opacity.combined(with: .offset(y: -8)))
                    }
                }
                .padding(.horizontal, 20)
                .padding(.top, 6)
                .padding(.bottom, 20)
                .frame(maxWidth: .infinity, alignment: .leading)
            }
            Hairline()
            HStack {
                let next = build.reveals.dropFirst(build.revealed).first
                if let next {
                    Button(next.answer == nil ? "Next twist" : "Next requirement") { model.revealNext() }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .disabled(model.isFinished || model.isHelpOn)
                        .help(model.isHelpOn ? "While help is on, ask what you'd ask an interviewer" : "")
                } else {
                    Text("That's everything an interviewer would add.")
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                }
                Spacer(minLength: 0)
            }
            .padding(.horizontal, 14)
            .frame(height: 44)
        }
        .animation(.easeInOut(duration: 0.22), value: build.revealed)
    }

    private struct RevealCard: View {
        let item: BuildRoom.Reveal

        var body: some View {
            VStack(alignment: .leading, spacing: 6) {
                Text(item.line)
                    .font(.ui(13, .medium))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                if let answer = item.answer {
                    Text(answer)
                        .font(.ui(13))
                        .lineSpacing(3)
                        .foregroundStyle(Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
                if !item.listenFor.isEmpty {
                    VStack(alignment: .leading, spacing: 3) {
                        SectionLabel("A strong answer touches")
                        ForEach(item.listenFor, id: \.self) { point in
                            Text(point)
                                .font(.ui(12))
                                .foregroundStyle(Palette.label3)
                                .fixedSize(horizontal: false, vertical: true)
                        }
                    }
                    .padding(.top, 2)
                }
            }
            .textSelection(.enabled)
            .padding(12)
            .frame(maxWidth: .infinity, alignment: .leading)
            .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        }
    }
}

/// The solution tab: the chapter a step at a time, or all of it with the reference code at its foot, the same page the question's
/// Solutions tab shows. A question without a chapter has no solution yet, and says only that.
private struct BuildSolutionPage: View {
    let model: PracticeModel
    @Bindable var build: BuildRoom

    var body: some View {
        if build.hasSolution {
            let steps = build.solutionSteps(language: model.language).map {
                ChapterStep(number: $0.number, title: $0.title, help: $0.title)
            }
            let note = BuildSolution.lacksNote(reader: model.language.rawValue, shown: build.solution(language: model.language).language)
            SolutionReader(steps: steps, step: $build.solutionStep, showsAll: $build.showsAllSteps,
                           page: { build.solutionPage(language: model.language, step: $0) }, expand: { build.expandedFigure = $0 }) {
                if let note {
                    Text(note).font(.ui(12)).foregroundStyle(Palette.label3).lineLimit(1)
                }
            } accessory: {
                EmptyView()
            }
        } else {
            NoSolutionYet()
        }
    }
}

/// What a Build question without a chapter shows where its solution would be.
struct NoSolutionYet: View {
    var body: some View {
        EmptyNote(systemImage: "doc.text", title: "No solution yet",
                  message: "This question's solution hasn't been written yet.") { EmptyView() }
            .padding(.top, 42)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .top)
    }
}
