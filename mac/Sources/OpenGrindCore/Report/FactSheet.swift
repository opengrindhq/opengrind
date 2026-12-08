import Foundation

/// Facts about what ran, worked out by code for the report: the final run, each
/// quiet check in brief, and each bug with when it appeared and went. Pure, and computed when the
/// report is written, so a report written again from History follows the rules of that day.
///
/// A bug is a test that failed after it had passed, or after a run of the candidate's own
/// included it. Failures before either are code still being written, listed only by when each
/// test first passed. A run that didn't compile or load, or whose runner failed, says nothing
/// about any one test. Spans are kept per language: switching language is neither a fix nor a
/// bug. Whether the interviewer asked about the failing input is not worked out: interviewers
/// describe a kind of case rather than the literal input, and speech recognition writes numbers
/// many ways, so the report reads the transcript inside each bug's window instead.
public struct FactSheet: Sendable {
    public struct Bug: Sendable, Hashable {
        public var language: CodeLanguage
        public var tests: [String]
        public var hidden: Set<String>
        public var appearedAt: TimeInterval
        /// Nil: still failing at the end, or when they left the language.
        public var wentAt: TimeInterval?
        /// When they switched away from the language with it still failing.
        public var leftAtSwitch: TimeInterval?
        /// One of its tests had passed before.
        public var regression: Bool
        /// The smallest failing input when it appeared.
        public var smallest: FailedCase?
        /// Their first run inside the span that showed one of its tests with input, expected and
        /// output (the room shows the examples and one failure: the first failing example, else the
        /// first failing hidden test).
        public var shownToThemAt: TimeInterval?
        /// Their first run inside the span that showed it only as a failing count.
        public var countedForThemAt: TimeInterval?
        /// How many of their own runs fell inside the span.
        public var theirRuns: Int
    }

    public struct CheckLine: Sendable, Hashable {
        public var from: TimeInterval
        public var to: TimeInterval
        public var count: Int
        public var text: String
    }

    public let finalRun: QuietCheck?
    /// Their own last run, when it ran exactly the code the final check ran.
    public let finalAlsoTheirRunAt: TimeInterval?
    public let checks: [CheckLine]
    public let omittedChecks: Int
    public let bugs: [Bug]
    /// When each test first passed, per language, in time order.
    public let firstPassed: [(language: CodeLanguage, test: String, at: TimeInterval)]
    /// Checks were on for this interview (the input has a list, maybe empty).
    public let checksWereOn: Bool
    let switched: Bool

    static let maxCheckLines = 30

    public init(_ input: ReportInput) {
        let quiet = input.quietChecks ?? []
        checksWereOn = input.quietChecks != nil
        switched = !(input.languageSwitches ?? []).isEmpty
        let finalCheck = quiet.last { $0.isFinal }
        finalRun = finalCheck
        if let finalCheck, let last = input.testRuns.last, let finalCode = input.codeTimeline.last?.code,
           last.code == finalCode, RunBrief(last.result, in: input.config.dossier).sameOutcome(as: finalCheck.brief) {
            finalAlsoTheirRunAt = last.at
        } else {
            finalAlsoTheirRunAt = nil
        }
        (checks, omittedChecks) = Self.checkLines(quiet.filter { !$0.isFinal }, switched: switched)
        (bugs, firstPassed) = Self.bugs(input)
    }

    // MARK: - Checks in brief

    static func checkLines(_ checks: [QuietCheck], switched: Bool) -> ([CheckLine], Int) {
        var lines: [CheckLine] = []
        var lastBrief: RunBrief?
        var lastLanguage: CodeLanguage?
        for check in checks {
            if let previous = lastBrief, previous.sameOutcome(as: check.brief), lastLanguage == check.language, var line = lines.popLast() {
                line.to = check.at
                line.count += 1
                lines.append(line)
            } else {
                lines.append(CheckLine(from: check.at, to: check.at, count: 1, text: describe(check, switched: switched)))
            }
            lastBrief = check.brief
            lastLanguage = check.language
        }
        guard lines.count > maxCheckLines else { return (lines, 0) }
        let head = maxCheckLines / 3
        let omitted = lines.count - maxCheckLines
        return (Array(lines.prefix(head)) + Array(lines.suffix(maxCheckLines - head)), omitted)
    }

    static func describe(_ check: QuietCheck, switched: Bool) -> String {
        let brief = check.brief
        var text = (switched ? "\(check.language.displayName), " : "") + brief.tally(in: check.language)
        if brief.saysWhichTestsPass && !brief.failingIDs.isEmpty {
            text += " (failing " + brief.failingIDs.prefix(6).joined(separator: ", ") + (brief.failingIDs.count > 6 ? ", …" : "") + ")"
        }
        if let stages = brief.stages { text += "; by stage: \(stages)" }
        return text
    }

    // MARK: - Bugs

    private struct Observation {
        var at: TimeInterval
        var language: CodeLanguage
        var brief: RunBrief
        /// Their own run, and which failing test it showed in full.
        var theirs: Bool
        var shown: Set<String>
    }

    private struct Span {
        var appearedAt: TimeInterval
        var regression: Bool
        var smallest: FailedCase?
        var hidden: Bool
        var shownAt: TimeInterval?
        var countedAt: TimeInterval?
        var theirRuns: Int
        var wentAt: TimeInterval?
        var leftAt: TimeInterval?
    }

    private struct Key: Hashable { var language: CodeLanguage; var test: String }

    static func bugs(_ input: ReportInput) -> ([Bug], [(language: CodeLanguage, test: String, at: TimeInterval)]) {
        let dossier = input.config.dossier
        let examples = Set(dossier.tests.filter(\.visible).map(\.id))
        var observations: [Observation] = input.testRuns.map { run in
            let visible = Set(run.result.cases.filter(\.visible).map(\.testID))
            let shown = visible.union(run.result.shownFailure.map { [$0.testID] } ?? [])
            return Observation(at: run.at, language: run.result.language, brief: RunBrief(run.result, in: dossier), theirs: true, shown: shown)
        }
        observations += (input.quietChecks ?? []).filter { $0.fromTheirRun != true }.map {
            Observation(at: $0.at, language: $0.language, brief: $0.brief, theirs: false, shown: [])
        }
        // Their runs first at the same moment: a final check that copies one adds nothing.
        observations.sort { ($0.at, $0.theirs ? 0 : 1) < ($1.at, $1.theirs ? 0 : 1) }
        let switches = (input.languageSwitches ?? []).sorted { $0.at < $1.at }

        var open: [Key: Span] = [:]
        var closed: [Key: [Span]] = [:]
        var everPassed: Set<Key> = []
        var armed: Set<Key> = []
        var firstPass: [Key: TimeInterval] = [:]
        var switchIndex = 0

        func close(_ key: Key, went: TimeInterval?, left: TimeInterval?) {
            guard var span = open.removeValue(forKey: key) else { return }
            span.wentAt = went
            span.leftAt = left
            closed[key, default: []].append(span)
        }

        for o in observations {
            while switchIndex < switches.count, switches[switchIndex].at <= o.at {
                let change = switches[switchIndex]
                for key in open.keys where key.language == change.from { close(key, went: nil, left: change.at) }
                switchIndex += 1
            }
            guard o.brief.saysWhichTestsPass else { continue }
            let hiddenFailing = o.brief.hiddenFailingIDs(examples: examples)
            for id in o.brief.passingIDs {
                let key = Key(language: o.language, test: id)
                if open[key] != nil { close(key, went: o.at, left: nil) }
                everPassed.insert(key)
                armed.insert(key)
                if firstPass[key] == nil { firstPass[key] = o.at }
            }
            for id in o.brief.failingIDs {
                let key = Key(language: o.language, test: id)
                let shown = o.theirs && o.shown.contains(id)
                if var span = open[key] {
                    if o.theirs {
                        span.theirRuns += 1
                        if shown, span.shownAt == nil { span.shownAt = o.at }
                        if !shown, span.countedAt == nil { span.countedAt = o.at }
                    }
                    open[key] = span
                } else if armed.contains(key) || o.theirs {
                    open[key] = Span(
                        appearedAt: o.at, regression: everPassed.contains(key),
                        smallest: o.brief.failing.first { $0.testID == id }, hidden: hiddenFailing.contains(id),
                        shownAt: shown ? o.at : nil, countedAt: o.theirs && !shown ? o.at : nil, theirRuns: o.theirs ? 1 : 0)
                }
                if o.theirs { armed.insert(key) }
            }
        }
        for key in Array(open.keys) { close(key, went: nil, left: nil) }

        // Spans that opened and closed together are one bug.
        struct Group: Hashable { var language: CodeLanguage; var appeared: TimeInterval; var went: TimeInterval?; var left: TimeInterval? }
        let order = Dictionary(dossier.tests.enumerated().map { ($1.id, $0) }, uniquingKeysWith: { a, _ in a })
        func rank(_ c: FailedCase) -> (Int, Int, String) { (c.size, order[c.testID] ?? .max, c.testID) }
        var grouped: [Group: Bug] = [:]
        for (key, spans) in closed {
            for span in spans {
                let g = Group(language: key.language, appeared: span.appearedAt, went: span.wentAt, left: span.leftAt)
                var bug = grouped[g] ?? Bug(
                    language: key.language, tests: [], hidden: [], appearedAt: span.appearedAt, wentAt: span.wentAt,
                    leftAtSwitch: span.leftAt, regression: false, smallest: nil, shownToThemAt: nil, countedForThemAt: nil, theirRuns: 0)
                bug.tests.append(key.test)
                if span.hidden { bug.hidden.insert(key.test) }
                bug.regression = bug.regression || span.regression
                // Ties go to the earlier test in the dossier: `closed` has no fixed order.
                if let s = span.smallest, bug.smallest.map({ rank(s) < rank($0) }) ?? true { bug.smallest = s }
                bug.shownToThemAt = [bug.shownToThemAt, span.shownAt].compactMap { $0 }.min()
                bug.countedForThemAt = [bug.countedForThemAt, span.countedAt].compactMap { $0 }.min()
                bug.theirRuns = max(bug.theirRuns, span.theirRuns)
                grouped[g] = bug
            }
        }
        let bugs = grouped.values.map { bug -> Bug in
            var bug = bug
            bug.tests.sort { (order[$0] ?? .max, $0) < (order[$1] ?? .max, $1) }
            return bug
        }.sorted { ($0.appearedAt, $0.tests.first ?? "") < ($1.appearedAt, $1.tests.first ?? "") }
        let passes = firstPass.map { (language: $0.key.language, test: $0.key.test, at: $0.value) }
            .sorted { ($0.at, order[$0.test] ?? .max, $0.test) < ($1.at, order[$1.test] ?? .max, $1.test) }
        return (bugs, passes)
    }

    // MARK: - Rendering

    /// The section for the report's input; empty when this interview had no quiet checks.
    public func lines() -> [String] {
        guard checksWereOn else { return [] }
        let clock = DossierRenderer.clock
        var lines = ["\n## Facts worked out by code",
                     "These are the truth about what ran. Quiet checks were the app's own runs of the candidate's code on every "
                     + "test, hidden ones too, made when their code had settled and once at the end; they were never shown to the "
                     + "candidate. The test runs above are the ones they made and saw."]

        if let final = finalRun {
            var line = "Final run, on the code as it stood at the end (\(clock(final.at))): \(Self.describe(final, switched: switched))."
            if let smallest = final.brief.smallestFailure, final.brief.saysWhichTestsPass {
                line += " Smallest failing input: (\(smallest.input)) expected \(smallest.expected), got \(smallest.got)."
            } else if final.brief.status == .compileError || final.brief.loadError == true, let message = final.brief.message {
                line += " " + String(message.prefix(300))
            }
            if let theirs = finalAlsoTheirRunAt { line += " Their own last run, at \(clock(theirs)), ran this same code." }
            lines.append(line)
        } else {
            lines.append("Final run: none was recorded (the code was empty or only the starter, the check gave up, or the app quit).")
        }

        lines.append("Quiet checks during the interview:")
        if checks.isEmpty {
            lines.append("- None: their code never stayed unchanged long enough, or only code they had run themselves stood still.")
        }
        for (i, c) in checks.enumerated() {
            if omittedChecks > 0 && i == Self.maxCheckLines / 3 { lines.append("- (\(omittedChecks) more lines left out here)") }
            let when = c.count > 1 ? "\(clock(c.from))–\(clock(c.to))" : clock(c.from)
            lines.append("- \(when): \(c.text)" + (c.count > 1 ? ", the same each time (\(c.count) checks)" : ""))
        }

        lines.append("Bugs (a test that failed after it had passed, or after one of their own runs included it):")
        if bugs.isEmpty { lines.append("- None.") }
        for bug in bugs {
            let tests = bug.tests.map { bug.hidden.contains($0) ? "\($0) (hidden)" : $0 }.joined(separator: ", ")
            var line = "- " + (switched ? "\(bug.language.displayName), " : "") + "\(tests): appeared at \(clock(bug.appearedAt))"
            if bug.regression { line += " (it had passed before)" }
            if let went = bug.wentAt {
                line += ", went at \(clock(went))."
            } else if let left = bug.leftAtSwitch {
                line += ", still failing when they switched language at \(clock(left)); not fixed, left behind."
            } else {
                line += ", still failing at the end."
            }
            if let s = bug.smallest { line += " Smallest failing input: (\(s.input)) expected \(s.expected), got \(s.got)." }
            if let shown = bug.shownToThemAt {
                line += " Their run at \(clock(shown)) showed them this failure with its input."
            } else if let counted = bug.countedForThemAt {
                line += " Their runs showed it only as a failing count (first at \(clock(counted))), never with its input."
            } else {
                line += " No run of theirs showed it."
            }
            if bug.theirRuns == 0, bug.wentAt != nil {
                line += " It came and went with no run of theirs in between: it happened while they were writing, not a bug they found and fixed."
            }
            lines.append(line)
        }

        if !firstPassed.isEmpty {
            let shown = firstPassed.prefix(20).map { (switched ? "\($0.language.displayName) " : "") + "\($0.test) \(clock($0.at))" }
            lines.append("When each test first passed: " + shown.joined(separator: ", ") + (firstPassed.count > 20 ? ", …" : "") + ".")
        }
        lines.append("Whether the interviewer asked about a failing input is not worked out here: read the transcript between those times.")
        return lines
    }
}
