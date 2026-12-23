import Foundation
import OpenGrindCore
import OpenGrindSession

/// One of Your progress's tabs: a kind of interview whose reports score the same skills.
enum ProgressTrack: String, CaseIterable, Hashable {
    case coding, sql, systemDesign, mlDesign, build, codebase

    var title: String {
        switch self {
        case .coding: "Coding"
        case .sql: "SQL"
        case .systemDesign: "System design"
        case .mlDesign: "ML design"
        case .build: HomeFile.shared.name(ofCategory: "build")
        case .codebase: HomeFile.shared.name(ofCategory: "debug-review")
        }
    }

    /// The skills its reports score, in the rubric's order: ids as the radar keys them, and names.
    var skills: [ProgressSkill] {
        switch self {
        case .coding, .sql: Self.rubric(RubricDimension.dimensions(for: .coding))
        case .systemDesign: Self.rubric(RubricDimension.dimensions(for: .systemDesign, round: .hld))
        case .mlDesign: Self.rubric(RubricDimension.dimensions(for: .systemDesign, round: .ml))
        case .build: Self.rubric(RubricDimension.dimensions(for: .build))
        // A Codebase Interview's report scores what an interview with the assistant shows.
        case .codebase: CodebaseDimension.allCases.map { ProgressSkill(id: $0.rawValue, name: $0.title) }
        }
    }

    private static func rubric(_ dimensions: [RubricDimension]) -> [ProgressSkill] {
        dimensions.map { ProgressSkill(id: $0.rawValue, name: Format.rubricDimension($0)) }
    }

    /// The tab an interview report in History is on; nil for anything else (a lesson, a practice, an interview with no verdict, a
    /// Codebase Interview, whose report is its own file and is read apart).
    static func of(_ entry: SessionHistoryEntry) -> ProgressTrack? {
        guard entry.overall != nil, !entry.isLearn, !entry.isPractice else { return nil }
        switch entry.problem.sessionFormat {
        case .coding: return entry.record.language == .sql ? .sql : .coding
        case .systemDesign: return entry.problem.designRound == .ml ? .mlDesign : .systemDesign
        case .build: return .build
        default: return nil
        }
    }
}

struct ProgressSkill: Equatable, Hashable {
    var id: String
    var name: String
}

/// One report as Your progress reads it: when, its scores by skill id, and its verdict.
struct ProgressReport: Equatable {
    var id: String
    var date: Date
    var scores: [String: Int]
    var overall: Report.HireSignal?
}

/// One tab of Your progress: a track's reports, oldest first, and what the page says about them. Every figure is read from the reports;
/// a skill that a report didn't score is left out of that report's point.
struct ProgressData: Equatable {
    let track: ProgressTrack
    /// Oldest first.
    let reports: [ProgressReport]

    /// Every report is on 5, a Codebase Interview's included (one on 4 is left out of the tab).
    static let maxScore = 5
    /// The radar compares the latest report with the latest one at least this many days older.
    static let compareDays = 28
    /// The verdict chips: the last this many.
    static let verdictCount = 10

    var skills: [ProgressSkill] { track.skills }
    var latest: ProgressReport? { reports.last }

    /// The radar's dashed outline: the latest report at least four weeks before the latest; else the oldest; nil with one report.
    var compared: ProgressReport? {
        guard let latest, reports.count > 1 else { return nil }
        let cutoff = latest.date.addingTimeInterval(-Double(Self.compareDays) * 86_400)
        return reports.last { $0.date <= cutoff } ?? reports.first
    }

    /// The radar's skills: the latest report's scores, in the rubric's order.
    var radar: [(skill: ProgressSkill, score: Int)] {
        guard let latest else { return [] }
        return skills.compactMap { skill in latest.scores[skill.id].map { (skill, $0) } }
    }

    /// Each skill's scores over the last `SkillTrendPoint.window` reports, oldest first; a skill with fewer than two is left out.
    var lines: [(skill: ProgressSkill, values: [Int])] {
        let window = reports.suffix(SkillTrendPoint.window)
        return skills.compactMap { skill in
            let values = window.compactMap { $0.scores[skill.id] }
            return values.count >= 2 ? (skill, values) : nil
        }
    }

    struct Weakest: Equatable {
        var skill: ProgressSkill
        var score: Int
        /// How many reports in a row, back from the latest, have had this score; 1 when it just changed.
        var flatFor: Int
    }

    /// The skill with the lowest score in the latest report (the first in the rubric's order on a tie).
    var weakest: Weakest? {
        guard let latest else { return nil }
        let scored = skills.compactMap { skill in latest.scores[skill.id].map { (skill, $0) } }
        guard let low = scored.min(by: { $0.1 < $1.1 }) else { return nil }
        var flat = 0
        for report in reports.reversed() {
            guard let score = report.scores[low.0.id] else { continue }
            guard score == low.1 else { break }
            flat += 1
        }
        return Weakest(skill: low.0, score: low.1, flatFor: flat)
    }

    /// "Flat for 4 reports." when it hasn't moved; else nil.
    var weakestNote: String? {
        guard let weakest, weakest.flatFor >= 2 else { return nil }
        return "Flat for \(weakest.flatFor) reports."
    }

    struct Improved: Equatable {
        var skill: ProgressSkill
        var from: Int
        var to: Int
        var since: Date
        var change: Int { to - from }
    }

    /// The skill that rose most from the radar's dashed report to the latest; nil when none rose.
    var mostImproved: Improved? {
        guard let latest, let compared else { return nil }
        var best: Improved?
        for skill in skills {
            guard let now = latest.scores[skill.id], let then = compared.scores[skill.id], now > then else { continue }
            if best.map({ now - then > $0.change }) ?? true {
                best = Improved(skill: skill, from: then, to: now, since: compared.date)
            }
        }
        return best
    }

    /// The last `verdictCount` verdicts, oldest first.
    var verdicts: [ProgressReport] { Array(reports.filter { $0.overall != nil }.suffix(Self.verdictCount)) }

    /// "Lean hire in the last 2." when the latest verdicts agree; else "Last: Lean hire."; nil with none.
    var verdictNote: String? {
        guard let last = verdicts.last?.overall else { return nil }
        let step = VerdictScale.step(last)
        let same = verdicts.reversed().prefix { $0.overall.map(VerdictScale.step) == step }.count
        let name = VerdictScale.names[step]
        return same >= 2 ? "\(name) in the last \(same)." : "Last: \(name)."
    }

    /// The header's line: "5 interviews · 14 Nov – 8 Dec".
    var summary: String {
        guard let first = reports.first, let last = reports.last else { return "No interviews yet" }
        let count = "\(reports.count) interview\(reports.count == 1 ? "" : "s")"
        let from = Self.day(first.date), to = Self.day(last.date)
        return from == to ? "\(count) · \(to)" : "\(count) · \(from) – \(to)"
    }

    /// "14 Nov": the short day the page names dates by.
    static func day(_ date: Date) -> String {
        dayFormat.string(from: date)
    }

    private static let dayFormat: DateFormatter = {
        let format = DateFormatter()
        format.locale = Locale(identifier: "en_US_POSIX")
        format.dateFormat = "d MMM"
        return format
    }()
}

extension ProgressData {
    /// Every tab that has a report, in the tabs' order: History's interview reports by track, and Codebase Interviews' reports on 5.
    nonisolated static func load(history: [SessionHistoryEntry], store: SessionStore) -> [ProgressData] {
        var byTrack: [ProgressTrack: [ProgressReport]] = [:]
        for entry in history {
            if let track = ProgressTrack.of(entry) {
                guard let report = (try? store.load(id: entry.id))?.report else { continue }
                byTrack[track, default: []].append(ProgressReport(
                    id: entry.id, date: entry.date,
                    scores: Dictionary(report.dimensions.map { ($0.dimension.rawValue, $0.score) }, uniquingKeysWith: { first, _ in first }),
                    overall: report.overall))
            } else if entry.practice?.codebaseInterview == true {
                // An old Codebase report is on 4 and has no verdict: it isn't comparable, so it stays off the tab.
                guard let report = SessionDirectory(url: entry.directory).readCodebaseReport(), report.maxScore == maxScore else { continue }
                let scores = report.dimensions.compactMap { d in d.score.map { (d.dimension.rawValue, $0) } }
                guard !scores.isEmpty else { continue }
                byTrack[.codebase, default: []].append(ProgressReport(
                    id: entry.id, date: entry.date, scores: Dictionary(scores, uniquingKeysWith: { first, _ in first }), overall: report.overall))
            }
        }
        return ProgressTrack.allCases.compactMap { track in
            guard let reports = byTrack[track], !reports.isEmpty else { return nil }
            return ProgressData(track: track, reports: reports.sorted { $0.date < $1.date })
        }
    }
}

extension AppModel {
    /// `ProgressData.load` off the main thread, History read again first.
    func progressTabs() async -> [ProgressData] {
        await reloadHistory()
        let history = self.history, store = self.store
        return await Task.detached { ProgressData.load(history: history, store: store) }.value
    }
}
