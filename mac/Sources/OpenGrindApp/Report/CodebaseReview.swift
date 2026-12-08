import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// A Codebase attempt's page body: the Interview's verdict on its five steps (a review, and an Interview report written before the
/// verdict was kept, its headline), the scores as a radar beside where to focus, the session as a timeline with the report's moments
/// numbered on it, the skills' rows, and what the tests, the planted bugs and the first minutes say. The Interview's report is written
/// as the page opens if it isn't yet; a With AI practice's review only when asked for.
struct CodebaseAttemptReview: View {
    let app: AppModel
    let sessionID: String
    let directory: SessionDirectory
    let attempt: CodebaseAttempt
    let interview: Bool
    /// The format's phases in order, as (id, title), from the question when it could be read.
    let phases: [(id: String, title: String)]
    /// Tells the page whether a report or review is written, for its header.
    var onReport: (Bool) -> Void = { _ in }
    /// Scrolls the page to a view's id (a dimension's row).
    let scrollTo: (String) -> Void
    @State private var report: CodebaseReport?
    /// Built once per report (a pass over the whole work log), not on every redraw: hovering the radar redraws the page.
    @State private var timeline: SessionTimeline?
    @State private var writing = false
    @State private var problem: String?
    @State private var pin: String?
    @State private var focused: String?
    @State private var width: CGFloat = 0
    /// The last report or review of the same kind on the same question, drawn dashed on the radar.
    @State private var earlier: EarlierScores?
    /// The reports of the same kind and format before this one, on its scale, oldest first: each skill's line.
    @State private var history: [EarlierScores] = []
    /// A pin's "Show under its score": the row to open.
    @State private var openRequest: SkillScoreRows.OpenRequest?

    private var withAI: Bool { attempt.format.withAI }
    /// On your own practice has nothing to review: the tests say it all.
    private var reviewed: Bool { interview || withAI }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            if let report { top(report).padding(.top, 22) }
            if let timeline {
                SessionTimelineView(timeline: timeline, selected: $pin, pinAction: report == nil ? nil : ("Show under its score", show), onPin: { _ in })
                    .padding(.top, 28)
            }
            Hairline().padding(.top, 20)
            if let report {
                // The rows, and the facts beside them once the page is wide enough, else under them.
                let wide = width >= 1300
                OneOrTwoColumns(isTwoColumns: wide, gap: 48) {
                    scores(report).padding(.top, 30)
                    facts(report, stacked: wide).padding(.top, wide ? 30 : 36).inSecondColumn()
                }
            } else {
                CodebaseOutcomeBars(attempt: attempt).padding(.top, 30)
                if reviewed { writeCard.padding(.top, 30) }
            }
        }
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
        .onChange(of: report) { buildTimeline(); onReport(report != nil) }
        .onChange(of: phases.map(\.id)) { buildTimeline() }
        .task {
            report = directory.readCodebaseReport()
            onReport(report != nil)
            buildTimeline()
            // An Interview's report is part of it: written as soon as its page opens, as an interview's is at its end.
            if report == nil, interview { write() }
        }
        // Again once the report is read or written: the earlier one must be on its scale.
        .task(id: "\(sessionID) \(report?.maxScore ?? 0)") {
            earlier = nil
            history = []
            guard reviewed else { return }
            let found = await app.earlierCodebaseScores(before: sessionID, interview: interview)
            if !Task.isCancelled { earlier = found }
            guard let report, let date = app.history.first(where: { $0.id == sessionID })?.date else { return }
            let points = await app.codebaseSkillHistory(interview: interview, format: attempt.format, scale: report.maxScore, before: date)
            if !Task.isCancelled { history = points }
        }
    }

    /// The phases with titles: the question's, else the report's, else the verdict's. Only the first two list every phase the
    /// format runs; the verdict's has only those with tests, so its first isn't known to be where the session began.
    private var knownPhases: (phases: [(id: String, title: String)], firstIsKnown: Bool) {
        if !phases.isEmpty { return (phases, true) }
        if let report { return (report.outcome.map { ($0.id, $0.title) }, true) }
        return ((attempt.verdict?.outcomes ?? attempt.lastRun?.outcomes ?? []).map { ($0.phase, $0.title) }, false)
    }

    private func buildTimeline() {
        let known = knownPhases
        timeline = SessionTimeline.codebase(
            log: attempt.log, seconds: attempt.seconds, phases: known.phases, report: report, withAI: withAI, interview: interview,
            firstIsKnown: known.firstIsKnown)
    }

    // MARK: The top: the verdict or one line, the radar, and three places to focus

    /// The scores the radar draws: the scored dimensions in the format's order.
    private func scored(_ report: CodebaseReport) -> [SkillScore] {
        report.ordered(withAI: withAI).compactMap { d in d.score.map { SkillScore(id: d.dimension.rawValue, name: d.dimension.title, score: $0) } }
    }

    /// The verdict (an Interview's: its word, the headline's first sentence, the five steps) or the headline's first sentence, then the
    /// small radar beside where to focus, all in the first screen, as an interview report's top. Without three scores there is no
    /// radar, and the cards sit in a row.
    private func top(_ report: CodebaseReport) -> some View {
        let skills = scored(report)
        let hasRadar = skills.count >= 3
        let stacked = width < SkillRadar.frameSize(skills, maxScore: report.maxScore).width + ScoredTop.focusBesideRadar
        let next = report.nextTime.prefix(3)
        return VStack(alignment: .leading, spacing: 0) {
            if let overall = report.overall {
                SectionLabel("Verdict")
                HStack(alignment: .firstTextBaseline, spacing: 18) {
                    Text(overall.displayName)
                        .display(34, .bold)
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                        .fixedSize()
                    Text(Self.firstSentence(report.headline))
                        .font(.ui(16))
                        .foregroundStyle(Palette.label)
                        .textSelection(.enabled)
                        .fixedSize(horizontal: false, vertical: true)
                        .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                        .help(report.headline)
                }
                .padding(.top, 2)
                VerdictScale(current: overall, earlier: earlier?.overall, width: min(430, max(300, width - 200)))
                    .padding(.top, 6)
            } else {
                SectionLabel(interview ? "The report" : "The review")
                Text(Self.firstSentence(report.headline))
                    .font(.ui(19, .semibold))
                    .foregroundStyle(Palette.label)
                    .fixedSize(horizontal: false, vertical: true)
                    .textSelection(.enabled)
                    .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                    .help(report.headline)
                    .padding(.top, 6)
            }
            let layout = !hasRadar || stacked ? AnyLayout(VStackLayout(alignment: .leading, spacing: 16)) : AnyLayout(HStackLayout(alignment: .top, spacing: 36))
            layout {
                if hasRadar {
                    VStack(alignment: .leading, spacing: 10) {
                        SkillRadar(skills: skills, focused: $focused, maxScore: report.maxScore, earlier: earlier?.scores)
                            .padding(.top, 6)
                        if let earlier, SkillRadar.earlierScores(skills, earlier.scores) != nil {
                            EarlierNote(date: earlier.date, what: interview ? "interview on this question" : "review on this question")
                        }
                    }
                    .fixedSize()
                }
                if !next.isEmpty {
                    // Beside the radar, one under the other; with no radar, in a row once the page is wide enough for three.
                    let row = !hasRadar && width >= 700
                    let cards = row ? AnyLayout(EqualColumns(count: next.count, spacing: 12)) : AnyLayout(VStackLayout(alignment: .leading, spacing: 10))
                    VStack(alignment: .leading, spacing: 8) {
                        if hasRadar {
                            HStack(spacing: 6) {
                                Image(systemName: "scope").font(.ui(10.5, .semibold)).foregroundStyle(Palette.accentText)
                                SectionLabel("Where to focus")
                            }
                        }
                        cards {
                            ForEach(Array(next.enumerated()), id: \.offset) { index, point in
                                // One under the other, each only as tall as its words (a card fills its row's height otherwise).
                                NextTimeCard(number: index + 1, text: point).fixedSize(horizontal: false, vertical: !row)
                            }
                        }
                    }
                    .frame(maxWidth: hasRadar ? .infinity : Metrics.readingWidth, alignment: .leading)
                }
            }
            .padding(.top, 18)
        }
    }

    /// Words whose full stop doesn't end a sentence ("e.g. hash maps").
    private static let abbreviations: Set<String> = ["e.g", "i.e", "vs", "etc", "approx", "cf", "a.m", "p.m", "mr", "mrs", "ms", "dr", "no"]

    /// The headline's first sentence: the rest of what it says is under the scores.
    /// A sentence ends at a full stop, a question mark or an exclamation mark (and any closing quote or bracket) followed by
    /// space and then a capital, a digit or an opening quote; a full stop after a known abbreviation doesn't end one.
    /// Text with no such end is one sentence.
    static func firstSentence(_ text: String) -> String {
        let trimmed = text.trimmingCharacters(in: .whitespacesAndNewlines)
        let pattern = #"[.?!]["”’')]*(?=\s+["“‘(\p{Lu}0-9])"#
        var from = trimmed.startIndex
        while let end = trimmed.range(of: pattern, options: .regularExpression, range: from..<trimmed.endIndex) {
            let before = trimmed[..<end.lowerBound]
            let word = before.split(whereSeparator: \.isWhitespace).last.map { $0.lowercased().trimmingCharacters(in: CharacterSet(charactersIn: "(\"“")) } ?? ""
            if trimmed[end.lowerBound] == ".", abbreviations.contains(word) {
                from = end.upperBound
                continue
            }
            return String(trimmed[..<end.upperBound])
        }
        return trimmed
    }

    /// The headline after its first sentence, which the top already says; nil when there is nothing more.
    static func afterFirstSentence(_ text: String) -> String? {
        let trimmed = text.trimmingCharacters(in: .whitespacesAndNewlines)
        let rest = trimmed.dropFirst(firstSentence(trimmed).count).trimmingCharacters(in: .whitespacesAndNewlines)
        return rest.isEmpty ? nil : rest
    }

    // MARK: Scores

    /// The rest of the headline and the skills' rows, in step with the radar at the top: hover a row to pick it out there.
    private func scores(_ report: CodebaseReport) -> some View {
        VStack(alignment: .leading, spacing: 10) {
            if let rest = Self.afterFirstSentence(report.headline) {
                Text(rest).font(.ui(12.5)).foregroundStyle(Palette.label2).fixedSize(horizontal: false, vertical: true)
                    .textSelection(.enabled)
                    .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
            }
            SkillScoreRows(
                rows: Self.skillRows(report, withAI: withAI, log: attempt.log, pins: timeline?.pins ?? [], earlier: earlier, history: history),
                maxScore: report.maxScore, focused: $focused, openRequest: openRequest)
        }
    }

    /// The skills' rows: each dimension's score, its change since the last report or review on this question, its line over the
    /// earlier ones in this format (`history`, oldest first), and the work log moments behind it with their pins' numbers.
    static func skillRows(_ report: CodebaseReport, withAI: Bool, log: [CodebaseWorkLogLine], pins: [SessionTimeline.Pin],
                          earlier: EarlierScores?, history: [EarlierScores]) -> [SkillScoreRow] {
        let before = history.suffix(SkillTrendPoint.window - 1)
        return report.ordered(withAI: withAI).map { d in
            let raw = d.dimension.rawValue
            let moments = d.moments.enumerated().map { index, moment in
                SkillMoment(
                    number: pins.first { $0.id == SessionTimeline.pinID(d.dimension, index) }?.number,
                    caption: "\(CodebaseLog.time(of: moment.line, in: log))  \(CodebaseLog.describe(moment.line, in: log))", text: moment.comment)
            }
            let change = d.score.flatMap { score in earlier?.scores[raw].map { score - $0 } }
            return SkillScoreRow(
                id: raw, name: d.dimension.title, score: d.score, summary: d.summary, moments: moments, change: change,
                trend: d.score.map { score in before.compactMap { $0.scores[raw] } + [score] } ?? [])
        }
    }

    static func rowID(_ dimension: CodebaseDimension) -> String { SkillScoreRows.rowID(dimension.rawValue) }

    /// A picked moment's text, opened under its score.
    private func show(_ pin: SessionTimeline.Pin) {
        guard let dimension = CodebaseDimension(rawValue: String(pin.id.prefix { $0 != "#" })) else { return }
        openRequest = .init(id: dimension.rawValue, serial: (openRequest?.serial ?? 0) + 1)
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.05) { scrollTo(Self.rowID(dimension)) }
    }

    // MARK: Facts: the tests, the bugs, the first minutes, the answers

    private func facts(_ report: CodebaseReport, stacked: Bool) -> some View {
        let bugs = CodebaseBugChip.chips(report)
        let readFirst = CodebaseWorkLogLine.readFirst(attempt.log)
        let layout = !stacked && width >= 900 ? AnyLayout(EqualColumns(count: 3, spacing: 28)) : AnyLayout(VStackLayout(alignment: .leading, spacing: 28))
        return layout {
            CodebaseOutcomeBars(attempt: attempt)
            VStack(alignment: .leading, spacing: 10) {
                SectionLabel("Planted bugs")
                if bugs.isEmpty {
                    Text(attempt.runs == nil ? "This attempt was saved before runs were kept, so which bug was fixed when isn't known." : "None in the phases this format runs.")
                        .font(.ui(12.5)).foregroundStyle(Palette.label3).fixedSize(horizontal: false, vertical: true)
                } else {
                    ChipFlow(spacing: 6) { ForEach(bugs) { BugChip(chip: $0) } }
                }
            }
            VStack(alignment: .leading, spacing: 16) {
                if let readFirst {
                    VStack(alignment: .leading, spacing: 8) {
                        SectionLabel("Before the first prompt")
                        HStack(alignment: .firstTextBaseline, spacing: 8) {
                            Text("\(readFirst.count)").font(.mono(22, .medium)).foregroundStyle(readFirst.isEmpty ? Palette.warning : Palette.label)
                            Text(readFirst.count == 1 ? "file read" : "files read").font(.ui(12.5)).foregroundStyle(Palette.label2)
                        }
                        if !readFirst.isEmpty {
                            Text(readFirst.joined(separator: ", ")).font(.mono(11.5)).foregroundStyle(Palette.label3).fixedSize(horizontal: false, vertical: true)
                        }
                    }
                }
                if !report.explain.isEmpty {
                    VStack(alignment: .leading, spacing: 8) {
                        SectionLabel("Your answers")
                        ForEach(report.explain) { e in
                            HStack(alignment: .firstTextBaseline, spacing: 8) {
                                VerdictChip(verdict: e.verdict).frame(width: 84, alignment: .leading)
                                Text(e.comment).font(.ui(12)).foregroundStyle(Palette.label2).fixedSize(horizontal: false, vertical: true)
                                    .textSelection(.enabled)
                            }
                        }
                    }
                }
            }
        }
    }

    // MARK: Writing

    private var writeCard: some View {
        VStack(alignment: .leading, spacing: 8) {
            SectionLabel(interview ? "The report" : "The review")
            if writing {
                HStack(spacing: 8) {
                    ProgressView().controlSize(.small)
                    Text(interview ? "Writing the report…" : "Reviewing how you used the assistant…").font(.ui(13)).foregroundStyle(Palette.label2)
                }
            } else {
                if !interview {
                    Text("One call on the report's model looks at how you read the code, directed and checked the assistant, and owned what you kept, and checks your answers against the key.")
                        .font(.ui(12.5)).foregroundStyle(Palette.label3).fixedSize(horizontal: false, vertical: true)
                        .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                }
                Button(interview ? "Write the report" : "Review how I used the assistant") { write() }
                    .buttonStyle(.opengrind(.primary, .regular))
                if let problem {
                    Label(problem, systemImage: "exclamationmark.triangle.fill").font(.ui(12.5)).foregroundStyle(Palette.negative)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
        }
    }

    private func write() {
        // One paid call per attempt at a time, however often the page opens.
        guard !writing, !app.codebaseReportsWriting.contains(sessionID) else { writing = app.codebaseReportsWriting.contains(sessionID); return }
        writing = true
        problem = nil
        Task {
            do {
                report = try await app.writeCodebaseReport(sessionID: sessionID, kind: interview ? .interview : .review)
            } catch {
                report = directory.readCodebaseReport()
                if report == nil { problem = error.localizedDescription }
            }
            writing = false
        }
    }
}

/// One of the next time points, numbered as the report ranks them; a Learn summary's next steps too, with the kind of step
/// above its words and its button under them.
struct NextTimeCard<Footer: View>: View {
    let number: Int
    let text: String
    var eyebrow: String? = nil
    @ViewBuilder var footer: Footer

    var body: some View {
        HStack(alignment: .top, spacing: 11) {
            Text("\(number)")
                .font(.system(size: 12, weight: .bold, design: .rounded))
                .foregroundStyle(Palette.accentText)
                .frame(width: 22, height: 22)
                .background(Palette.accentTint, in: Circle())
            VStack(alignment: .leading, spacing: 6) {
                if let eyebrow {
                    Text(eyebrow).font(.ui(12, .semibold)).foregroundStyle(Palette.label)
                        .frame(minHeight: 22, alignment: .leading)
                }
                Text(text)
                    .font(.ui(13))
                    .lineSpacing(3)
                    .foregroundStyle(eyebrow == nil ? Palette.label : Palette.label2)
                    .textSelection(.enabled)
                    .fixedSize(horizontal: false, vertical: true)
                footer
            }
            Spacer(minLength: 0)
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 12)
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

extension NextTimeCard where Footer == EmptyView {
    init(number: Int, text: String) { self.init(number: number, text: text) { EmptyView() } }
}

/// A planted bug and how it ended, in the colour that says it: green fixed, violet fixed with the assistant, red not fixed, grey
/// when nothing judged it.
private struct BugChip: View {
    let chip: CodebaseBugChip
    var body: some View {
        let (symbol, tint, fill, words): (String, Color, Color, String) = switch chip.state {
        case .byYou: ("checkmark", Palette.positive, Palette.positiveFill, "fixed by you")
        case .withAssistant: ("sparkles", Palette.violet, Palette.violetFill, "fixed with the assistant")
        case .byFinish: ("checkmark", Palette.positive, Palette.positiveFill, "fixed by Finish")
        case .notFixed: ("xmark", Palette.negative, Palette.negativeFill, "not fixed")
        case .notChecked: ("minus", Palette.label3, Palette.fill, "not checked")
        }
        HStack(spacing: 6) {
            Image(systemName: symbol).font(.ui(10, .bold)).foregroundStyle(tint)
            Text(chip.label).font(.ui(12, .medium)).foregroundStyle(Palette.label).lineLimit(1)
            Text(words).font(.ui(11.5)).foregroundStyle(tint)
        }
        .padding(.horizontal, 10)
        .frame(height: 26)
        .background(fill, in: Capsule())
        .help(Self.help(chip.state))
        .accessibilityElement(children: .combine)
    }
}

extension BugChip {
    static func help(_ state: CodebaseBugChip.State) -> String {
        switch state {
        case .byFinish: "Its tests passed at Finish; the hidden ones ran only then, so when it was fixed isn't known."
        case .notFixed: "Its tests didn't all pass at Finish."
        case .notChecked: "Nothing judged its tests: Finish didn't run them, or they weren't on this Mac."
        default: ""
        }
    }
}

/// An explain answer's verdict against the key.
private struct VerdictChip: View {
    let verdict: CodebaseReport.ExplainCheck.Verdict
    var body: some View {
        let (tint, fill): (Color, Color) = switch verdict {
        case .right: (Palette.positive, Palette.positiveFill)
        case .partly: (Palette.warning, Palette.warningFill)
        case .missed, .unanswered: (Palette.negative, Palette.negativeFill)
        }
        Text(verdict.rawValue.capitalized).font(.ui(11.5, .semibold)).foregroundStyle(tint)
            .padding(.horizontal, 9).frame(height: 22).background(fill, in: Capsule())
    }
}

/// Each phase's tests at Finish (an assessment: its Submit) as a bar: the share that passed, with the count beside it. No test
/// is named: a hidden test's id names the edge it checks.
struct CodebaseOutcomeBars: View {
    let attempt: CodebaseAttempt

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            SectionLabel(attempt.format.submits ? "At Submit" : "At Finish")
            let judged = attempt.format.submits ? attempt.submission : attempt.verdict
            if let judged, judged.status.ranTests, let outcomes = judged.outcomes, !outcomes.isEmpty {
                ForEach(outcomes, id: \.phase) { o in
                    let passed = o.examples.passed + o.hidden.passed + o.large.passed
                    let total = o.examples.total + o.hidden.total + o.large.total
                    VStack(alignment: .leading, spacing: 5) {
                        HStack(spacing: 8) {
                            Image(systemName: o.passed ? "checkmark.circle.fill" : "xmark.circle.fill")
                                .font(.ui(12)).foregroundStyle(o.passed ? Palette.positive : Palette.negative)
                            Text(o.title).font(.ui(13, .medium)).foregroundStyle(Palette.label).lineLimit(1)
                            Spacer(minLength: 8)
                            Text("\(passed)/\(total)").font(.mono(12, .semibold)).foregroundStyle(o.passed ? Palette.positive : Palette.negative)
                        }
                        if let failed = o.failed, !failed.isEmpty {
                            Text(failed.text).font(.ui(11.5)).foregroundStyle(Palette.label3)
                        }
                        GeometryReader { geo in
                            ZStack(alignment: .leading) {
                                Capsule().fill(Palette.fillStrong)
                                Capsule().fill(o.passed ? Palette.positive : Palette.negative)
                                    .frame(width: total > 0 ? geo.size.width * CGFloat(passed) / CGFloat(total) : 0)
                            }
                        }
                        .frame(height: 5)
                    }
                    .help(CodebaseVerdictSection.lines(attempt).first { $0.hasPrefix(o.title) } ?? "")
                }
            } else {
                ForEach(CodebaseVerdictSection.lines(attempt), id: \.self) { line in
                    Text(line).font(.ui(12.5)).foregroundStyle(Palette.label2).fixedSize(horizontal: false, vertical: true)
                }
            }
        }
    }
}

/// A work log line in a few words, and its time.
enum CodebaseLog {
    static func time(of id: Int, in log: [CodebaseWorkLogLine]) -> String {
        log.first { $0.id == id }.map { Format.clock(Double($0.at) / 1000) } ?? ""
    }

    static func describe(_ id: Int, in log: [CodebaseWorkLogLine]) -> String {
        guard let line = log.first(where: { $0.id == id }) else { return "" }
        switch line.action {
        case .open(let file): return "Opened \(file)"
        case .say(let who, let text): return (who == .candidate ? "You: " : "Interviewer: ") + "\"\(text.count > 120 ? String(text.prefix(120)) + "…" : text)\""
        case .prompt(_, let words): return "A prompt of \(words) words"
        case .reply(_, let lines, _): return "A reply of \(lines) lines"
        case .copy(_, _, let lines): return "Copied \(lines) lines"
        case .paste(let file, let lines, let reply): return "Pasted \(lines) lines into \(file)" + (reply == nil ? "" : " from the assistant")
        case .edit(let file, let added, let removed): return "Edited \(file) (+\(added) −\(removed))"
        case .rename(let file, let to): return "Renamed \(file) to \(to)"
        case .run(_, let passed, let of): return "Ran the tests: \(passed) of \(of)"
        case .phaseOpened(let phase): return "Opened the next phase (\(phase))"
        case .modelSwitched(let to): return "Switched to the \(to.rawValue) model"
        case .lookup(_, let tool, let target, let results):
            let text = CodebaseLookup.compact(tool: tool, target: target, results: results)
            return text.prefix(1).uppercased() + text.dropFirst()
        case .attach(_, let what, let target, let lines):
            let text = CodebaseAttached.compact(what: what, target: target, lines: lines)
            return text.prefix(1).uppercased() + text.dropFirst()
        }
    }
}
