import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// A DSA or SQL question's Solutions tab: the card that lists the solution's steps, the approaches' names held back until it is
/// first opened, and opens it across the whole window.
struct QuestionSolutionsTab: View {
    let app: AppModel
    let entry: CatalogEntry
    let page: QuestionPageData
    let place: SolutionPlace
    let retry: () -> Void
    @Binding var revealed: Bool

    var body: some View {
        content
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
            .onChange(of: QuestionTabRequest.shared.revealsSolutions, initial: true) { _, reveals in
                if reveals { revealed = true }
            }
    }

    @ViewBuilder private var content: some View {
        let solution = ApproachSolution(question: page.question, dossier: page.dossier)
        if page.isLoading {
            LoadingSkeleton(shape: .text, inset: false).padding(.horizontal, 26).padding(.top, 22)
        } else if let failure = page.failure {
            QuestionUnavailableNote(failure: failure, retry: retry).padded()
        } else if !entry.formats.isEmpty {
            // A Build question's solution is its chapter, which has its own tab; one without a chapter has none yet.
            NoSolutionYet().padded()
        } else if solution.isEmpty {
            EmptyNote(systemImage: "lightbulb", title: "No solutions yet",
                      message: entry.isPlayable
                        ? "None are published for this question yet."
                        : "This question isn't written up yet, so it has no solutions.")
                .padded()
        } else {
            let hints = Self.hints(page)
            let steps = ApproachSteps.steps(solution, hints: hints.count, hasQuestion: page.statement != nil)
            let hidesNames = !revealed && solution.approaches.count > 1
            SolutionCard(category: entry.isSQL ? "SQL" : "DSA",
                         steps: steps.map { hidesNames ? ChapterStep(number: $0.number, title: $0.cardTitle, help: $0.cardTitle, detail: $0.detail) : $0.chapterStep },
                         place: place, hintsStep: steps.first { $0.kind == .hints }?.number,
                         fine: hidesNames ? "Approach names stay hidden until you open them." : nil) {
                revealed = true
                app.fullSolution = PageSolution(
                    title: entry.title, category: entry.isSQL ? "SQL" : "DSA",
                    kind: .approaches(solution, question: page.statement.map { var question = $0; question.title = entry.title; return question }, hints: hints),
                    place: place, practice: Self.practice(app, entry))
            }
        }
    }

    /// The question's hints, gentlest first.
    static func hints(_ page: QuestionPageData) -> [String] {
        (page.question?.hints ?? page.dossier?.hints ?? []).map(\.text)
    }

    /// Practice on the question, as the page's Practice tile starts it; nil where the tile can't.
    static func practice(_ app: AppModel, _ entry: CatalogEntry) -> (() -> Void)? {
        guard entry.isPlayable else { return nil }
        return {
            guard app.canStartSomethingNew, app.practiceOpening == nil else { return }
            app.fullSolution = nil
            app.startSession(on: entry.id, kind: .practice)
        }
    }
}

private extension View {
    /// Where a note sits when the tab has no page to show.
    func padded() -> some View {
        padding(.horizontal, 26).padding(.top, 42).frame(maxWidth: .infinity, alignment: .top)
    }
}

// MARK: - Attempts

/// Your sessions on this question, newest first; each opens its report or attempt in History.
struct QuestionAttemptsTab: View {
    @Bindable var app: AppModel
    let entry: CatalogEntry

    private var rows: [SessionHistoryEntry] { QuestionAttempts.rows(app.history, question: entry.id) }

    var body: some View {
        if rows.isEmpty {
            EmptyNote(systemImage: "clock.arrow.circlepath", title: "No attempts yet",
                      message: "Your Learn, Practice and Interview sessions on this question will be listed here.") {
                if entry.isPlayable {
                    SessionKindButton(kind: .practice) { app.startSession(on: entry.id, kind: .practice) }
                        .disabled(!app.canStartSomethingNew)
                }
            }
            .padding(.top, 20)
        } else {
            QuestionAttemptsList(app: app, rows: rows)
        }
    }
}

/// What a question's page reads from History: its own rows (a help session has none), and what each row says under its date. Pure, so it
/// is tested without a window.
enum QuestionAttempts {
    /// This question's own History rows, newest first: what its Attempts tab lists and counts, its status says and its start strip's nudge reads.
    static func rows(_ history: [SessionHistoryEntry], question id: String) -> [SessionHistoryEntry] {
        history.filter { $0.problem.id == id && $0.hasOwnRow }
    }

    /// "12 of 30 min · 1 hint · Python 3": the time used, the help taken and the language.
    static func details(_ entry: SessionHistoryEntry) -> String {
        var parts: [String] = []
        if let practice = entry.practice {
            parts.append(Format.minutesUsed(practice.timeTaken, of: practice.targetMinutes))
            if !practice.hintsRevealed.isEmpty {
                parts.append("\(practice.hintsRevealed.count) hint\(practice.hintsRevealed.count == 1 ? "" : "s")")
            }
            if practice.solutionShown { parts.append("solution shown") }
        } else if let elapsed = entry.duration {
            parts.append(entry.record.kind == .learn ? Format.duration(elapsed) : Format.minutesUsed(elapsed, of: entry.record.durationMinutes))
        }
        parts.append(entry.languageLabel)
        return parts.joined(separator: " · ")
    }
}

/// A question's sessions, newest first; each opens its report.
struct QuestionAttemptsList: View {
    let app: AppModel
    let rows: [SessionHistoryEntry]

    var body: some View {
        VStack(spacing: 0) {
            ForEach(rows) { row in
                if row.id != rows.first?.id { Hairline().padding(.horizontal, 14) }
                AttemptRow(entry: row) { app.openReport(row.id) }
            }
        }
        .padding(4)
        .background(Palette.card, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

private struct AttemptRow: View {
    let entry: SessionHistoryEntry
    let open: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: open) {
            HStack(spacing: 16) {
                KindTag(kind: entry.kind)
                    .frame(width: 96, alignment: .leading)
                VStack(alignment: .leading, spacing: 3) {
                    Text(Ago.day(entry.date))
                        .font(.ui(13, .medium))
                        .foregroundStyle(Palette.label)
                        .help(Format.dateTime(entry.date))
                    Text(QuestionAttempts.details(entry))
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(1)
                }
                Spacer(minLength: 12)
                outcome
                    .frame(width: 150, alignment: .leading)
                Image(systemName: "chevron.right")
                    .font(.ui(11, .semibold))
                    .foregroundStyle(Palette.label3)
            }
            .padding(.horizontal, 14)
            .padding(.vertical, 12)
            .background { RowBackground(selected: false, hovering: hovering, radius: 10) }
            .contentShape(RoundedRectangle(cornerRadius: 10, style: .continuous))
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
    }

    @ViewBuilder private var outcome: some View {
        if entry.kept != nil {
            // Unfinished: pressing the row resumes it.
            Label("Unfinished, resume", systemImage: "play.fill")
                .font(.ui(12.5, .medium))
                .foregroundStyle(Palette.accent)
        } else if entry.isPractice {
            HStack(spacing: 6) {
                if let final = entry.practice?.finalTally {
                    Image(systemName: final.passedEveryTest ? "checkmark.circle.fill" : "xmark.circle.fill")
                        .foregroundStyle(final.passedEveryTest ? Palette.positive : Palette.negative)
                    Text("\(final.passed)/\(final.total) passed").foregroundStyle(Palette.label)
                } else if let run = entry.practice?.examplesOnlyTally {
                    Image(systemName: "circle.dashed").foregroundStyle(Palette.label3)
                    Text("Examples \(run.examplesPassed)/\(run.examplesTotal)").foregroundStyle(Palette.label2)
                } else {
                    Text("Not run").foregroundStyle(Palette.label3)
                }
            }
            .font(.ui(12.5, .medium))
        } else if entry.record.kind == .learn, let pattern = entry.outcome?.pattern {
            Text(pattern).font(.ui(12.5, .medium)).foregroundStyle(Palette.label).lineLimit(1)
        } else if let overall = entry.overall {
            SignalLabel(signal: overall, font: .ui(12.5, .medium))
        } else {
            Text(entry.isComplete ? "No report" : "Interrupted").font(.ui(12.5)).foregroundStyle(Palette.label3)
        }
    }
}
