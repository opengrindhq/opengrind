import Foundation
import OpenGrindSession
import Testing
@testable import OpenGrindApp

@Suite("Last asked, by month")
struct AgoAskedTests {
    private func utc(_ y: Int, _ m: Int, _ d: Int) -> Date {
        var c = Calendar(identifier: .gregorian)
        c.timeZone = TimeZone(identifier: "UTC")!
        return c.date(from: DateComponents(year: y, month: m, day: d, hour: 12))!
    }

    private func local(_ y: Int, _ m: Int, _ d: Int, hour: Int = 12) -> Date {
        Calendar.current.date(from: DateComponents(year: y, month: m, day: d, hour: hour))!
    }

    @Test func countsWholeMonthsInUTC() {
        let now = utc(2026, 11, 7)
        #expect(Ago.month(utc(2026, 11, 1), now: now) == "This month")
        #expect(Ago.month(utc(2026, 10, 1), now: now) == "Last month")
        #expect(Ago.month(utc(2026, 8, 1), now: now) == "3 months ago")
        #expect(Ago.month(utc(2024, 12, 1), now: now) == "23 months ago")
        #expect(Ago.month(utc(2024, 11, 1), now: now) == "2 years ago")
        #expect(Ago.month(nil, now: now) == "Not known")
    }

    @Test func whatYouAddedSaysItsMonthAsThePageDoes() {
        let now = utc(2026, 11, 15)
        #expect(QuestionAskedAtTab.addedLine(company: "Google", month: "2026-10", now: now) == "You added Google, last month")
        #expect(QuestionAskedAtTab.addedLine(company: "Google", month: "2026-08", now: now) == "You added Google, 3 months ago")
    }

    @Test func aDayKnownDateSaysDaysThenFallsToMonths() {
        let now = local(2026, 11, 9, hour: 8)
        #expect(Ago.day(local(2026, 11, 9, hour: 7), now: now) == "Today")
        #expect(Ago.day(local(2026, 11, 8, hour: 23), now: now) == "Yesterday", "a calendar day, not 24 hours")
        #expect(Ago.day(local(2026, 10, 29), now: now) == "11 days ago")
        #expect(Ago.day(local(2026, 10, 1), now: now) == "Last month")
        #expect(Ago.day(local(2026, 8, 1), now: now) == "3 months ago")
        #expect(Ago.day(nil, now: now) == "Not known")
    }

    @Test func aDateReadsAtThePrecisionItIsKnownTo() {
        let now = local(2026, 11, 9, hour: 12)
        let date = EvidenceDate.parse("2026-11-02")!
        #expect(Ago.at(date, precision: "day", now: now) == "7 days ago")
        #expect(Ago.at(date, precision: "month", now: now) == "This month")
        #expect(Ago.at(date, precision: "quarter", now: now) == "This month")
    }

    /// Stored as midnight UTC, which is still the day before west of UTC.
    @Test(arguments: ["America/New_York", "America/Los_Angeles", "Asia/Kolkata", "Pacific/Auckland", "UTC"])
    func aDayKnownDateIsThatDayInEveryTimeZone(zone: String) throws {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = try #require(TimeZone(identifier: zone))
        let evening = try #require(calendar.date(from: DateComponents(year: 2026, month: 11, day: 9, hour: 21)))
        let date = try #require(EvidenceDate.parse("2026-11-09"))
        #expect(Ago.at(date, precision: "day", now: evening, calendar: calendar) == "Today")
        let earlier = try #require(EvidenceDate.parse("2026-11-08"))
        #expect(Ago.at(earlier, precision: "day", now: evening, calendar: calendar) == "Yesterday")
    }
}
