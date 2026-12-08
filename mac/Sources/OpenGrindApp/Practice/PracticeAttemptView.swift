import AppKit
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// A practice attempt in the History list: the title with a Practice tag, the facts, and where
/// an interview row has its signal, how the tests went.
struct PracticeHistoryRow: View {
    let entry: SessionHistoryEntry
    var isGone = false
    let open: () -> Void
    let delete: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: open) {
            HStack(alignment: .center, spacing: 16) {
                VStack(alignment: .leading, spacing: 4) {
                    HStack(spacing: 8) {
                        Text(entry.problem.title)
                            .font(.ui(14, .semibold))
                            .foregroundStyle(Palette.label)
                            .lineLimit(1)
                            .help(entry.problem.title)
                        // A Codebase Interview is kept as an attempt, but was an interview.
                        KindTag(kind: entry.kind)
                        if isGone { Text("No longer in Explore").font(.ui(11, .medium)).foregroundStyle(Palette.label3) }
                        if entry.record.isRandom {
                            Image(systemName: "dice")
                                .font(.ui(12))
                                .foregroundStyle(Palette.label2)
                                .help("Random problem")
                        }
                    }
                    Text(details)
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(1)
                        .help(Format.dateTime(entry.date))
                }
                Spacer(minLength: 12)
                if entry.kept != nil {
                    // Unfinished: the row's press resumes it, and the label says so where a finished one shows its tests.
                    Label("Resume", systemImage: "play.fill")
                        .font(.ui(12.5, .medium))
                        .foregroundStyle(Palette.accent)
                        .frame(width: 120, alignment: .leading)
                        .help("Resume practice where you left it")
                } else {
                    PracticeTestsLabel(practice: entry.practice)
                        .frame(width: 120, alignment: .leading)
                }
                RowDeleteButton.Slot()
                Image(systemName: "chevron.right")
                    .font(.ui(11, .semibold))
                    .foregroundStyle(Palette.label3)
                    .frame(width: 10)
            }
            .padding(.horizontal, 14)
            .padding(.vertical, 12)
            .background { RowBackground(selected: false, hovering: hovering, radius: 10) }
            .contentShape(RoundedRectangle(cornerRadius: 10, style: .continuous))
        }
        .buttonStyle(.plain)
        .accessibilityAction(named: "Delete", delete)
        .overlay(alignment: .trailing) { RowDeleteButton(hovering: hovering, action: delete) }
        .onHover { hovering = $0 }
    }

    private var details: String {
        var parts: [String] = []
        parts.append(Ago.day(entry.date))
        if let kept = entry.kept {
            parts.append("Unfinished, step \(min(kept.step, kept.steps)) of \(kept.steps)")
            parts.append("\(Format.duration(kept.seconds)) in")
        }
        if let practice = entry.practice {
            parts.append(Format.minutesUsed(practice.timeTaken, of: practice.targetMinutes))
            if !practice.hintsRevealed.isEmpty {
                parts.append("\(practice.hintsRevealed.count) hint\(practice.hintsRevealed.count == 1 ? "" : "s")")
            }
            if practice.solutionShown { parts.append("solution shown") }
            if practice.hadHelp { parts.append("with help") }
        }
        if let format = entry.record.buildFormat { parts.append(format.title) }
        if let format = entry.record.codebaseFormat { parts.append(format.withAI ? "\(format.title), With AI" : format.title) }
        parts.append(entry.languageLabel)
        return parts.joined(separator: " · ")
    }
}

/// "PRACTICE": the tag that tells an attempt from an interview, quiet and neutral (the accent
/// means "act, live, now", and green/amber/red are judgements).
struct PracticeTag: View {
    var body: some View { KindTag(kind: .practice) }
}

/// "LEARN" or "PRACTICE" beside a title in History and on its page: the kind's symbol and name,
/// quiet and neutral. An interview has none: its hire signal already says what it was.
struct KindTag: View {
    let kind: SessionKind

    var body: some View {
        HStack(spacing: 4) {
            Image(systemName: SessionKindTiles.symbol(kind)).font(.ui(9, .semibold))
            Text(SessionKindTiles.title(kind).uppercased()).font(.ui(9.5, .semibold)).tracking(0.6)
        }
        .foregroundStyle(Palette.label2)
        .padding(.horizontal, 6)
        .frame(height: 18)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 5, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
        .accessibilityLabel(SessionKindTiles.title(kind))
    }
}

/// "✓ 24/24 passed", "✗ 20/24 passed", "Examples 2/2", "Not run".
private struct PracticeTestsLabel: View {
    let practice: PracticeOutcome?

    var body: some View {
        HStack(spacing: 6) {
            if let final = practice?.finalTally {
                Image(systemName: final.passedEveryTest ? "checkmark.circle.fill" : "xmark.circle.fill")
                    .foregroundStyle(final.passedEveryTest ? Palette.positive : Palette.negative)
                Text("\(final.passed)/\(final.total) passed")
                    .foregroundStyle(Palette.label)
            } else if let run = practice?.examplesOnlyTally {
                Image(systemName: "circle.dashed").foregroundStyle(Palette.label3)
                Text("Examples \(run.examplesPassed)/\(run.examplesTotal)")
                    .foregroundStyle(Palette.label2)
            } else {
                Text("Not run").foregroundStyle(Palette.label3)
            }
        }
        .font(.ui(12.5, .medium))
        .help(practice?.finalTally == nil ? "The hidden tests never ran" : "The last run, hidden tests included")
    }
}

/// A practice attempt opened from History: Solved or Not solved with four figures, what to do next, the attempt as a timeline, and
/// what changed (the final code, for one file). No report and no "Write report": nobody watched it, and there is nothing to send to a
/// model. A Codebase attempt's page has its review or its Interview's report (`CodebaseAttemptReview`).
struct PracticeAttemptView: View {
    let app: AppModel
    let sessionID: String
    @State private var entry: SessionHistoryEntry?
    @State private var loadProblem: String?
    @State private var boardImage: Data?
    @State private var pageWidth: CGFloat = 0
    /// The help sessions joined during the attempt, read from their folders.
    @State private var helpSessions: [SavedSession] = []
    /// A Codebase attempt's `codebase.json`, for the judge's verdict per phase.
    @State private var codebase: CodebaseAttempt?
    /// A Codebase attempt's phases in order, from its question when it could be read.
    @State private var codebasePhases: [(id: String, title: String)] = []
    /// The files changed against the start, for a project of several files; nil for one file, or when the start isn't known.
    @State private var changes: ProjectChanges?
    /// Whether the files have been compared yet: until then the page says nothing about them, rather than flash "only the entry
    /// file" for an attempt that has its start.
    @State private var changesLoaded = false
    @State private var pin: String?
    /// A With AI attempt's review has been written (codebase-report.json is in its folder).
    @State private var reviewed = false
    /// How many hints the question has, once its dossier is read.
    @State private var hintsTotal: Int?

    /// The header's facts: the format, the language, and how the attempt was done, when that is something it had rather than
    /// something it lacked. Every fact is true of the attempt: a With AI attempt says whether its review is written yet.
    static func facts(_ record: SessionRecord, practice: PracticeOutcome, language: String, reviewed: Bool) -> [String] {
        var parts = record.buildFormat.map { [$0.title] } ?? []
        if let format = record.codebaseFormat { parts.append(format.withAI ? "\(format.title), With AI" : format.title) }
        parts.append(language)
        if record.run != nil { parts.append("in an online assessment") }
        if practice.codebaseInterview == true {
            parts.append("with an interviewer")
        } else if record.codebaseFormat?.withAI == true {
            parts.append(reviewed ? "reviewed" : "not reviewed yet")
        } else if practice.hadHelp {
            parts.append("with help")
        }
        return parts
    }

    var body: some View {
        VStack(spacing: 0) {
            actionBar
                .zIndex(1)
            Hairline()
                .zIndex(1)
            if let entry, let practice = entry.practice {
                page(entry, practice)
            } else if let loadProblem {
                EmptyDetail(title: "Couldn't open this attempt", systemImage: "exclamationmark.triangle", message: loadProblem)
            } else {
                LoadingSkeleton(shape: .page)
            }
        }
        .task { await load() }
    }

    /// Back; Export, which only shows the attempt's folder (a practice has no write-up to save); and Practice again.
    private var actionBar: some View {
        PageActions(backTitle: app.backTitle, back: { app.back() }, export: PageExport(folder: entry?.directory)) {
            if let entry, app.entry(entry.problem.id) != nil {
                // A Codebase Interview is kept as an attempt and repeats as an interview.
                let interview = entry.kind == .interview
                SessionKindButton(kind: interview ? .interview : .practice, title: interview ? "Interview again" : "Practice again",
                                  symbol: "arrow.clockwise", isPrimary: true) {
                    app.practiseAgain(problemID: entry.problem.id, sessionID: entry.id)
                }
                .help("Start this again, with the same choices")
            }
        }
    }

    private func page(_ entry: SessionHistoryEntry, _ practice: PracticeOutcome) -> some View {
        ScrollViewReader { proxy in
        ScrollView {
            VStack(alignment: .leading, spacing: 0) {
                let interview = entry.kind == .interview
                ReportHeader(
                    kind: interview ? .interview : .practice, date: entry.date, title: entry.problem.title, difficulty: entry.problem.difficulty,
                    facts: Self.facts(entry.record, practice: practice, language: entry.languageLabel, reviewed: reviewed)
                        + [Format.minutesUsed(practice.timeTaken, of: practice.targetMinutes)])

                if !interview {
                    // Solved or not, with its tests, then the four figures; a Codebase project has its solve card's facts instead.
                    PracticeOutcomeTop(practice: practice, tiles: codebase == nil ? PracticeTiles.tiles(practice, past: past(entry, practice), hintsTotal: hintsTotal) : [],
                                       project: codebase.flatMap { projectFacts(entry, practice, $0) },
                                       tasks: codebase == nil ? nil : codebasePhases.count, wide: pageWidth >= 1000)
                        .padding(.top, 20)
                    PracticeNextStrip(steps: nextSteps(entry), wide: pageWidth >= 760)
                        .padding(.top, 22)
                }

                if let codebase {
                    CodebaseAttemptReview(
                        app: app, sessionID: sessionID, directory: SessionDirectory(url: entry.directory), attempt: codebase,
                        interview: practice.codebaseInterview == true, phases: codebasePhases, onReport: { reviewed = $0 },
                        scrollTo: { id in withAnimation(.easeInOut(duration: 0.3)) { proxy.scrollTo(id, anchor: .top) } })
                } else {
                    // The attempt as a picture: its runs, hints and help along its time.
                    SessionTimelineView(timeline: SessionTimeline.practice(practice, startedAt: entry.record.startedAt, help: helpSessions), selected: $pin,
                                        title: "How the attempt went")
                        .padding(.top, 26)
                }

                if let interview = practice.continuedFrom {
                    HStack(spacing: 8) {
                        Image(systemName: "arrow.triangle.branch").foregroundStyle(Palette.label3)
                        Text("Began as an interview; continued without the interviewer.")
                            .foregroundStyle(Palette.label2)
                        if app.history.contains(where: { $0.id == interview }) {
                            Button("Open the interview") { app.openReport(interview) }
                                .buttonStyle(.ghost)
                        }
                    }
                    .font(.ui(12.5))
                    .padding(.top, 18)
                }

                work(entry, practice, boardImage: boardImage)
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { pageWidth = $0 }
            .pageMargins()
            .padding(.top, 28)
            .padding(.bottom, 56)
        }
        .scrollEdgeEffectStyle(.soft, for: .top)
        }
    }

    /// The question's solves before this attempt: what its time is compared with.
    private func past(_ entry: SessionHistoryEntry, _ practice: PracticeOutcome) -> [PastSolve] {
        PracticeTiles.pastSolves(app.history, question: entry.problem.id, attempt: entry.id, endedAt: practice.endedAt,
                                 mark: app.progress.marks[entry.problem.id])
    }

    /// A solved Codebase practice's facts, as its solve card had them: the tasks, the time and the runs, help, the first time through.
    private func projectFacts(_ entry: SessionHistoryEntry, _ practice: PracticeOutcome, _ attempt: CodebaseAttempt) -> SolveFacts? {
        guard QuestionStatus.of(practice: practice).isSolved else { return nil }
        let tasks = codebasePhases.isEmpty ? (practice.phasesPassed?.count ?? 0) : codebasePhases.count
        return SolveMoment.projectFacts(
            tasks: tasks, seconds: SolveMoment.solveSeconds(practice) ?? practice.timeTaken, runs: practice.runs,
            helped: attempt.format.withAI ? nil : practice.hadHelp, past: past(entry, practice))
    }

    /// What to do next: only what the app does today. Practice again; an interview on it, where the question has one; and the
    /// solutions, for a question with code to compare (a Codebase project's solve card offers none).
    private func nextSteps(_ entry: SessionHistoryEntry) -> [PracticeNextStrip.Step] {
        guard let catalog = app.entry(entry.problem.id), entry.record.run == nil else { return [] }
        let id = entry.problem.id
        var steps = [PracticeNextStrip.Step(title: "Practice again", detail: "From the start, with the same choices.", symbol: "arrow.clockwise") {
            app.practiseAgain(problemID: id, sessionID: entry.id)
        }]
        if catalog.supports(.interview) {
            steps.append(.init(title: "Interview on it", detail: "Say it out loud, with an interviewer.", symbol: SessionKindTiles.symbol(.interview)) {
                app.interviewOn(problemID: id)
            })
        }
        if entry.record.codebaseFormat == nil {
            steps.append(.init(title: "Compare with the solution", detail: "Open the question on its solutions.", symbol: "book") {
                app.openQuestion(id)
                app.setMemo("tab", QuestionTabRequest.Tab.solutions.rawValue)
            })
        }
        return steps
    }

    /// From this width the hints and help sit beside the final code: the code is short lines, and half the page holds it.
    static let notesBesideWidth: CGFloat = 880

    /// The hints asked for and the help sessions joined, one under the other; nothing when there were none.
    @ViewBuilder private func notes(_ practice: PracticeOutcome) -> some View {
        if !practice.hintsRevealed.isEmpty || !helpSessions.isEmpty {
            VStack(alignment: .leading, spacing: 26) {
                if !practice.hintsRevealed.isEmpty {
                    VStack(alignment: .leading, spacing: 10) {
                        SectionLabel("Hints you asked for")
                        ForEach(Array(practice.hintsRevealed.enumerated()), id: \.offset) { index, hint in
                            HStack(alignment: .firstTextBaseline, spacing: 12) {
                                Text(Format.clock(hint.at))
                                    .font(.mono(11.5))
                                    .foregroundStyle(Palette.label3)
                                    .frame(width: 48, alignment: .leading)
                                Text(markdown: hint.text)
                                    .font(.ui(13.5))
                                    .lineSpacing(3)
                                    .foregroundStyle(Palette.label)
                                    .fixedSize(horizontal: false, vertical: true)
                            }
                            .accessibilityElement(children: .combine)
                            .accessibilityLabel("Hint \(index + 1) at \(Format.clock(hint.at)): \(hint.text)")
                        }
                    }
                }
                if !helpSessions.isEmpty {
                    PracticeHelpSessions(sessions: helpSessions, interviewerName: app.settings.interview.interviewerName)
                }
            }
            .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
            .padding(.top, 28)
        }
    }

    /// What changed, for a project of several files; else the whiteboard and the final code, side by side once there is room for
    /// both. The hints and help go beside the code when it is on its own and there is room, under the rest otherwise.
    @ViewBuilder private func work(_ entry: SessionHistoryEntry, _ practice: PracticeOutcome, boardImage: Data?) -> some View {
        let twoColumns = pageWidth >= Metrics.twoColumnWidth
        let code = VStack(alignment: .leading, spacing: 12) {
            SectionLabel("Final code")
            CodeBlock(code: practice.finalCode, language: entry.language.rawValue)
            if changesLoaded, entry.record.buildFormat != nil || entry.record.codebaseFormat != nil {
                Text("This attempt was saved before its starting files were kept, so only the entry file is shown.")
                    .font(.ui(12.5)).foregroundStyle(Palette.label3)
            }
        }
        .padding(.top, 28)
        if !changesLoaded, entry.record.buildFormat != nil || entry.record.codebaseFormat != nil {
            // A project's files are still being compared.
            notes(practice)
        } else if let changes {
            WhatYouChanged(changes: changes, language: entry.language.rawValue, withAI: entry.record.codebaseFormat?.withAI == true)
                .padding(.top, 28)
            if let boardImage {
                VStack(alignment: .leading, spacing: 12) {
                    SectionLabel("Whiteboard")
                    BoardPicture(png: boardImage)
                }
                .padding(.top, 28)
            }
            notes(practice)
        } else if let boardImage {
            let board = VStack(alignment: .leading, spacing: 12) {
                SectionLabel("Whiteboard")
                BoardPicture(png: boardImage)
            }
            .padding(.top, 28)
            OneOrTwoColumns(isTwoColumns: twoColumns, gap: 32) {
                board
                code.inSecondColumn()
            }
            notes(practice)
        } else {
            OneOrTwoColumns(isTwoColumns: pageWidth >= Self.notesBesideWidth, gap: 32) {
                code
                notes(practice).inSecondColumn()
            }
        }
    }

    /// A project's files against its start. A Codebase attempt saved before the start was kept takes it from its question; the
    /// assistant's pastes are matched in each file.
    private func changes(_ saved: SavedSession) async -> ProjectChanges? {
        guard saved.entry.record.buildFormat != nil || saved.entry.record.codebaseFormat != nil else { return nil }
        let directory = saved.directory
        let attempt = codebase
        var questionStart: [String: String]?
        if let attempt {
            let question = try? await app.loadCodebaseQuestion(id: attempt.question)
            if let question {
                codebasePhases = question.phases(for: attempt.format).map { ($0.id, $0.title) }
                questionStart = question.start[attempt.language]?.files
            }
        }
        // Compared off the main thread: a long file's diff is real work.
        return await Task.detached {
            ProjectChanges.attempt(start: directory.readStartFiles(), project: directory.readProjectFiles(), codebase: attempt, questionStart: questionStart)
        }.value
    }

    private func load() async {
        let store = app.store
        let id = sessionID
        do {
            let saved = try await Task.detached { try store.load(id: id) }.value
            if saved.entry.practice == nil {
                loadProblem = "The attempt's practice.json is missing or unreadable."
            }
            entry = saved.entry
            boardImage = try? await Task.detached { try Data(contentsOf: saved.directory.boardImageURL) }.value
            if saved.entry.record.codebaseFormat != nil {
                codebase = await Task.detached { saved.directory.readCodebase() }.value
            }
            changes = await self.changes(saved)
            changesLoaded = true
            if saved.entry.record.codebaseFormat == nil, app.entry(saved.entry.problem.id) != nil {
                hintsTotal = (try? await app.loadDossier(id: saved.entry.problem.id, fetch: false))?.hints.count
            }
            let ids = saved.entry.practice?.helpSessions ?? []
            helpSessions = await Task.detached { ids.compactMap { try? store.load(id: $0) } }.value
        } catch {
            loadProblem = error.localizedDescription
        }
    }
}

/// "Help": each help session of the attempt, when it was and what was said, oldest first. A help session has no
/// History row of its own; this is where it is read. Each conversation is folded under its one line, which says how long it was;
/// the timeline above already shows when.
private struct PracticeHelpSessions: View {
    let sessions: [SavedSession]
    let interviewerName: String
    @State private var open: Set<Int> = []

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            SectionLabel("Help")
            ForEach(Array(sessions.enumerated()), id: \.offset) { index, session in
                VStack(alignment: .leading, spacing: 8) {
                    Button {
                        withAnimation(.easeOut(duration: 0.18)) { if open.contains(index) { open.remove(index) } else { open.insert(index) } }
                    } label: {
                        HStack(spacing: 8) {
                            Image(systemName: "chevron.right").font(.ui(9.5, .bold)).foregroundStyle(Palette.label3)
                                .rotationEffect(.degrees(open.contains(index) ? 90 : 0))
                            Text(Self.heading(index, of: sessions.count, session)).font(.ui(12.5, .medium)).foregroundStyle(Palette.label2)
                        }
                        .contentShape(Rectangle())
                    }
                    .buttonStyle(.plain)
                    .accessibilityHint(open.contains(index) ? "Hides the conversation" : "Shows the conversation")
                    if open.contains(index) {
                        VStack(alignment: .leading, spacing: 2) {
                            ForEach(session.transcript) { line in
                                TranscriptLine(entry: line, interviewerName: session.entry.record.interviewerName.isEmpty
                                               ? interviewerName : session.entry.record.interviewerName)
                            }
                        }
                        .padding(12)
                        .frame(maxWidth: .infinity, alignment: .leading)
                        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
                        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                        .transition(.opacity)
                    }
                }
            }
        }
    }

    /// A help session's line: which, when, how long, by voice or text, and how many lines were said.
    static func heading(_ index: Int, of count: Int, _ session: SavedSession) -> String {
        var parts = (count > 1 ? ["Help \(index + 1)"] : []) + [Format.dateTime(session.entry.date)]
        if let elapsed = session.entry.duration { parts.append(Format.duration(elapsed)) }
        parts.append(Format.mode(session.entry.record.mode))
        let lines = session.transcript.count
        if lines > 0 { parts.append("\(lines) line\(lines == 1 ? "" : "s")") }
        return parts.joined(separator: " · ")
    }
}

/// A Codebase attempt's verdict at Finish, or an assessment's Submit: a line per phase with its examples, hidden
/// tests and large tests as counts. No test is named: a hidden test's id names the edge it checks.
struct CodebaseVerdictSection: View {
    let attempt: CodebaseAttempt

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            SectionLabel(attempt.format.submits ? "At Submit" : "At Finish")
            ForEach(Self.lines(attempt), id: \.self) { line in
                Text(line).font(.ui(13)).foregroundStyle(Palette.label)
            }
        }
    }

    /// What the section says, line by line: also what a test reads to check that no hidden test is named.
    static func lines(_ attempt: CodebaseAttempt) -> [String] {
        guard let judged = attempt.format.submits ? attempt.submission : attempt.verdict else {
            return [attempt.format.submits ? "Not submitted, so nothing was judged." : "Not judged: the hidden tests weren't on this Mac, or no phase had tests."]
        }
        guard judged.status.ranTests else { return ["The project didn't run, so every test counts as failed."] }
        let outcomes = judged.outcomes ?? []
        return outcomes.map { o -> String in
            var parts: [String] = []
            if o.examples.total > 0 { parts.append("examples \(o.examples.passed) of \(o.examples.total)") }
            if o.hidden.total > 0 { parts.append("hidden tests \(o.hidden.passed) of \(o.hidden.total)") }
            if o.large.total > 0 { parts.append("large tests \(o.large.passed) of \(o.large.total)") }
            return "\(o.title): \(o.passed ? "passed" : "not passed") · " + parts.joined(separator: " · ")
        }
    }
}

/// The final tests in words, for the line under Solved or Not solved.
enum PracticeFacts {
    /// Examples and hidden tests apart; a question with no hidden tests doesn't show "hidden 0/0".
    static func testsDetail(_ practice: PracticeOutcome) -> String {
        if let final = practice.finalTally {
            return "examples \(final.examplesPassed)/\(final.examplesTotal)"
                + (final.hiddenTotal > 0 ? " · hidden \(final.hiddenPassed)/\(final.hiddenTotal)" : "")
        }
        if practice.examplesOnlyTally != nil { return "examples only · hidden tests never ran" }
        return "never run"
    }
}

/// Solved or Not solved, the tests under it, then the four figures beside it (under it on a narrow page). A solved Codebase project
/// shows its solve card's facts in place of the figures.
private struct PracticeOutcomeTop: View {
    let practice: PracticeOutcome
    let tiles: [PracticeTile]
    let project: SolveFacts?
    /// A Codebase project's number of tasks, for "2 of 3 tasks passed" under the headline.
    let tasks: Int?
    let wide: Bool

    var body: some View {
        let layout = wide ? AnyLayout(HStackLayout(alignment: .bottom, spacing: 28)) : AnyLayout(VStackLayout(alignment: .leading, spacing: 18))
        layout {
            VStack(alignment: .leading, spacing: 4) {
                let solved = PracticeTiles.solved(practice)
                Text(PracticeTiles.headline(practice))
                    .display(34, .bold)
                    .foregroundStyle(solved ? Palette.positive : Palette.label)
                    .lineLimit(1)
                    .fixedSize()
                Text(PracticeTiles.testsLine(practice, tasks: tasks))
                    .font(.ui(13))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
                if let project {
                    Text(project.title).font(.ui(13, .medium)).foregroundStyle(Palette.label).padding(.top, 6)
                    ChipFlow(spacing: 6) {
                        ForEach(project.facts, id: \.text) { fact in
                            HStack(spacing: 5) {
                                Image(systemName: SolveCardView.symbol(fact.mark)).font(.ui(10, .bold))
                                Text(fact.text).font(.ui(12))
                            }
                            .foregroundStyle(fact.stands ? Palette.positive : Palette.label2)
                        }
                    }
                }
            }
            // Its own width first; the figures share the rest of the row.
            .layoutPriority(1)
            if !tiles.isEmpty {
                EqualColumns(count: tiles.count, spacing: 10) {
                    ForEach(tiles, id: \.label) { PracticeTileView(tile: $0) }
                }
                .frame(maxWidth: .infinity)
            }
        }
    }
}

/// One figure: its label, the number or word, and the line under it.
private struct PracticeTileView: View {
    let tile: PracticeTile

    var body: some View {
        VStack(alignment: .leading, spacing: 4) {
            Text(tile.label).font(.ui(11.5)).foregroundStyle(Palette.label3).lineLimit(1)
            Text(tile.value)
                .font(tile.isWords ? .ui(16, .semibold) : .mono(22, .medium))
                .tracking(tile.isWords ? 0 : -0.5)
                .foregroundStyle(Palette.label)
                .lineLimit(1)
                .minimumScaleFactor(0.8)
                .frame(minHeight: 28, alignment: .bottomLeading)
            Text(tile.detail.isEmpty ? " " : tile.detail)
                .font(.ui(11.5, tile.tone == .plain ? .regular : .semibold))
                .foregroundStyle(tile.tone == .good ? Palette.positive : tile.tone == .bad ? Palette.negative : Palette.label2)
                .lineLimit(1)
                .help(tile.detail)
        }
        .padding(.horizontal, 12)
        .padding(.vertical, 10)
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .accessibilityElement(children: .combine)
    }
}

/// "Next": the steps the app offers after a practice, as numbered cards in a row (under one another on a narrow page).
struct PracticeNextStrip: View {
    struct Step {
        var title: String
        var detail: String
        var symbol: String
        var action: () -> Void
    }

    let steps: [Step]
    let wide: Bool

    var body: some View {
        if !steps.isEmpty {
            VStack(alignment: .leading, spacing: 10) {
                SectionLabel("Next")
                let layout = wide ? AnyLayout(EqualColumns(count: steps.count, spacing: 12)) : AnyLayout(VStackLayout(alignment: .leading, spacing: 10))
                layout {
                    ForEach(Array(steps.enumerated()), id: \.offset) { index, step in
                        PracticeNextCard(number: index + 1, step: step)
                    }
                }
            }
        }
    }
}

private struct PracticeNextCard: View {
    let number: Int
    let step: PracticeNextStrip.Step
    @State private var hovering = false

    var body: some View {
        Button(action: step.action) {
            HStack(alignment: .top, spacing: 11) {
                Text("\(number)")
                    .font(.system(size: 12, weight: .bold, design: .rounded))
                    .foregroundStyle(Palette.accentText)
                    .frame(width: 22, height: 22)
                    .background(Palette.accentTint, in: Circle())
                VStack(alignment: .leading, spacing: 3) {
                    Text(step.title).font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                    Text(step.detail).font(.ui(12)).foregroundStyle(Palette.label2).fixedSize(horizontal: false, vertical: true)
                }
                Spacer(minLength: 0)
                Image(systemName: step.symbol).font(.ui(12)).foregroundStyle(hovering ? Palette.accentText : Palette.label3)
            }
            .padding(.horizontal, 14)
            .padding(.vertical, 11)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
            .background(hovering ? Palette.accentTint.opacity(0.5) : Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            .contentShape(RoundedRectangle(cornerRadius: 10, style: .continuous))
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
    }
}
