import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

/// The evidence files as the Publisher writes them: compact JSON, nulls written
/// out, dates as the database keeps them (`2026-10-30`, `2026-09`), `generatedAt` and
/// `postedAt` as ISO timestamps.
@Suite("Evidence")
struct EvidenceTests {
    static func utc(_ year: Int, _ month: Int, _ day: Int, _ hour: Int = 0, _ minute: Int = 0) -> Date {
        DateComponents(calendar: Calendar(identifier: .gregorian), timeZone: TimeZone(identifier: "UTC"), year: year, month: month, day: day,
                       hour: hour, minute: minute).date!
    }

    @Test func parsesDatesAtEveryPrecision() {
        #expect(EvidenceDate.parse("2026-10-30") == Self.utc(2026, 10, 30))
        #expect(EvidenceDate.parse("2026-10") == Self.utc(2026, 10, 1))
        #expect(EvidenceDate.parse("2026") == Self.utc(2026, 1, 1))
        #expect(EvidenceDate.parse("2026-10-31T09:15:00Z") == Self.utc(2026, 10, 31, 9, 15))
        #expect(EvidenceDate.parse("2026-11-01T10:00:00+00:00") == Self.utc(2026, 11, 1, 10))
        #expect(EvidenceDate.parse("2026-11-01T12:00:00+02:00") == Self.utc(2026, 11, 1, 10))
        #expect(EvidenceDate.parse("soon") == nil)
        #expect(EvidenceDate.parse("") == nil)
    }

    @Test func monthsAreUTCBuckets() {
        #expect(EvidenceDate.month(Self.utc(2026, 10, 31, 23, 59)) == "2026-10")
        #expect(EvidenceDate.month(Self.utc(2026, 11, 1)) == "2026-11")
        #expect(EvidenceDate.recentMonths(3, now: Self.utc(2026, 1, 15)) == ["2025-11", "2025-12", "2026-01"])
        #expect(EvidenceDate.recentMonths(1, now: Self.utc(2026, 3, 31)) == ["2026-03"])
        #expect(EvidenceDate.recentMonths(2, now: Self.utc(2026, 3, 31)) == ["2026-02", "2026-03"], "no month is skipped at a month's end")
    }

    @Test func windowsCountWholeMonths() {
        let now = Self.utc(2026, 11, 15)
        #expect(EvidenceWindow.days30.includes(month: "2026-11", now: now))
        #expect(EvidenceWindow.days30.includes(month: "2026-10", now: now), "30 days is this month and the last")
        #expect(!EvidenceWindow.days30.includes(month: "2026-09", now: now))
        #expect(EvidenceWindow.days90.includes(month: "2026-09", now: now))
        #expect(!EvidenceWindow.days90.includes(month: "2026-08", now: now))
        #expect(EvidenceWindow.months6.includes(month: "2026-06", now: now))
        #expect(!EvidenceWindow.months6.includes(month: "2026-05", now: now))
        #expect(EvidenceWindow.months12.includes(month: "2025-12", now: now))
        #expect(!EvidenceWindow.months12.includes(month: "2025-11", now: now))
        #expect(EvidenceWindow.ever.includes(month: "1999-01", now: now))
        // Across a year's end.
        #expect(EvidenceWindow.days90.includes(month: "2025-11", now: Self.utc(2026, 1, 2)))
        #expect(!EvidenceWindow.days90.includes(month: "2025-10", now: Self.utc(2026, 1, 2)))
        // A date is counted in its month.
        #expect(EvidenceWindow.days30.includes(Self.utc(2026, 10, 1), now: now))
        #expect(!EvidenceWindow.days30.includes(Self.utc(2026, 9, 30, 23), now: now))
    }

    @Test func countsTimesAndCompaniesWithinAWindow() throws {
        let coins = QuestionEvidence(total: 4, last: Self.utc(2026, 10, 30), months: ["2026-10": 2, "2026-09": 1, "2025-03": 1], companies: [
            "google": .init(n: 2, last: Self.utc(2026, 10, 30), months: ["2026-10": 1, "2026-09": 1]),
            "acme": .init(n: 2, last: Self.utc(2026, 10, 12), months: ["2026-10": 1, "2025-03": 1]),
        ])
        let now = Self.utc(2026, 11, 15)
        #expect(coins.times(in: .days30, now: now) == 2)
        #expect(coins.times(in: .days90, now: now) == 3)
        #expect(coins.times(in: .months12, now: now) == 3)
        #expect(coins.times(in: .ever, now: now) == 4, "ever is the total")

        // Most times first; equal counts, most recently asked first.
        #expect(coins.companies(in: .ever, now: now).map(\.id) == ["google", "acme"])
        #expect(coins.companies(in: .ever, now: now).map(\.times) == [2, 2])
        #expect(coins.companies(in: .days90, now: now).map(\.id) == ["google", "acme"])
        #expect(coins.companies(in: .days90, now: now).map(\.times) == [2, 1])
        #expect(coins.companies(in: .days30, now: now).map(\.id) == ["google", "acme"], "1 each: google asked it last")
        #expect(coins.companies(in: .days30, now: Self.utc(2027, 6, 1)).isEmpty, "companies outside the window are left out")

        let ordered = QuestionEvidence(total: 6, last: nil, months: [:], companies: [
            "a": .init(n: 1, last: Self.utc(2026, 1, 1), months: ["2026-01": 1]),
            "b": .init(n: 3, last: Self.utc(2025, 1, 1), months: ["2025-01": 3]),
            "c": .init(n: 1, last: Self.utc(2026, 6, 1), months: ["2026-06": 1]),
            "d": .init(n: 1, last: nil, months: ["2026-02": 1]),
        ])
        #expect(ordered.companies(in: .ever).map(\.id) == ["b", "c", "a", "d"])
        #expect(ordered.companies["b"]?.times(in: .ever) == 3)
    }

    @Test func countsFromTheDatabaseAnswerWithoutMonths() {
        let counted = QuestionEvidence(
            total: 40, last: nil, months: [:],
            companies: ["a": .init(n: 9, last: nil, months: [:], windowCounts: ["6mo": 3, "12mo": 5, "all": 9])],
            windowCounts: ["90d": 4, "6mo": 12, "12mo": 25, "all": 40])
        #expect(counted.times(in: .days90) == 4 && counted.times(in: .months6) == 12 && counted.times(in: .ever) == 40)
        #expect(counted.companies["a"]?.times(in: .months6) == 3 && counted.companies["a"]?.times(in: .months12) == 5 && counted.companies["a"]?.times(in: .ever) == 9)
        #expect(counted.companies(in: .months6).map(\.id) == ["a"])
    }

    @Test func aWindowTheCountsDontHoldIsNeverAnsweredWithAnother() {
        let counted = QuestionEvidence(
            total: 40, last: nil, months: ["2026-10": 2, "2026-11": 1, "2026-06": 5],
            companies: ["a": .init(n: 9, last: nil, months: [:], windowCounts: ["6mo": 3, "12mo": 5, "all": 9])],
            windowCounts: ["90d": 4, "6mo": 12, "12mo": 25, "all": 40])
        // The company counts keep no 90-day figure: none, not the six months'.
        #expect(counted.companies["a"]?.times(in: .days90) == 0)
        #expect(counted.companies(in: .days90).isEmpty)
        // The question's 30 days come from its months (this month and the last), not from its 90-day count.
        #expect(counted.times(in: .days30, now: Self.utc(2026, 11, 20)) == 3)
    }

    @Test func roundKindsReadTheirTitles() {
        #expect(RoundKind.title("online-assessment") == "Online assessment")
        #expect(RoundKind.title("system-design") == "System Design")
        #expect(RoundKind.title("behavioral") == "Behavioural", "the app's spelling; the API's word stays")
        #expect(RoundKind.title("tea") == "tea", "an unknown kind shows as written")
        #expect(!RoundKind.behavioral.takesQuestions && RoundKind.coding.takesQuestions)
    }
}
