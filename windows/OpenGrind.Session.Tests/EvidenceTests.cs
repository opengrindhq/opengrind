namespace OpenGrind.Session.Tests;

/// The evidence files as the Publisher writes them: compact JSON, nulls written out, dates as the database keeps them
/// (`2026-10-30`, `2026-09`), `generatedAt` and `postedAt` as ISO timestamps.
public class EvidenceTests
{
    private static DateTimeOffset Utc(int year, int month, int day, int hour = 0, int minute = 0) => new(year, month, day, hour, minute, 0, TimeSpan.Zero);

    private static QuestionEvidence.CompanyCount Count(int n, DateTimeOffset? last, Dictionary<string, int> months, Dictionary<string, int>? windowCounts = null) =>
        new(n, last, months, windowCounts);

    [Fact]
    public void ParsesDatesAtEveryPrecision()
    {
        Assert.Equal(Utc(2026, 10, 30), EvidenceDate.Parse("2026-10-30"));
        Assert.Equal(Utc(2026, 10, 1), EvidenceDate.Parse("2026-10"));
        Assert.Equal(Utc(2026, 1, 1), EvidenceDate.Parse("2026"));
        Assert.Equal(Utc(2026, 10, 31, 9, 15), EvidenceDate.Parse("2026-10-31T09:15:00Z"));
        Assert.Equal(Utc(2026, 11, 1, 10), EvidenceDate.Parse("2026-11-01T10:00:00+00:00"));
        Assert.Equal(Utc(2026, 11, 1, 10), EvidenceDate.Parse("2026-11-01T12:00:00+02:00"));
        Assert.Null(EvidenceDate.Parse("soon"));
        Assert.Null(EvidenceDate.Parse(""));
    }

    [Fact]
    public void MonthsAreUTCBuckets()
    {
        Assert.Equal("2026-10", EvidenceDate.Month(Utc(2026, 10, 31, 23, 59)));
        Assert.Equal("2026-11", EvidenceDate.Month(Utc(2026, 11, 1)));
        Assert.Equal(["2025-11", "2025-12", "2026-01"], EvidenceDate.RecentMonths(3, Utc(2026, 1, 15)));
        Assert.Equal(["2026-03"], EvidenceDate.RecentMonths(1, Utc(2026, 3, 31)));
        Assert.Equal(["2026-02", "2026-03"], EvidenceDate.RecentMonths(2, Utc(2026, 3, 31)));  // no month is skipped at a month's end
    }

    [Fact]
    public void WindowsCountWholeMonths()
    {
        var now = Utc(2026, 11, 15);
        Assert.True(EvidenceWindow.Days30.Includes("2026-11", now));
        Assert.True(EvidenceWindow.Days30.Includes("2026-10", now));  // 30 days is this month and the last
        Assert.False(EvidenceWindow.Days30.Includes("2026-09", now));
        Assert.True(EvidenceWindow.Days90.Includes("2026-09", now));
        Assert.False(EvidenceWindow.Days90.Includes("2026-08", now));
        Assert.True(EvidenceWindow.Months6.Includes("2026-06", now));
        Assert.False(EvidenceWindow.Months6.Includes("2026-05", now));
        Assert.True(EvidenceWindow.Months12.Includes("2025-12", now));
        Assert.False(EvidenceWindow.Months12.Includes("2025-11", now));
        Assert.True(EvidenceWindow.Ever.Includes("1999-01", now));
        // Across a year's end.
        Assert.True(EvidenceWindow.Days90.Includes("2025-11", Utc(2026, 1, 2)));
        Assert.False(EvidenceWindow.Days90.Includes("2025-10", Utc(2026, 1, 2)));
        // A date is counted in its month.
        Assert.True(EvidenceWindow.Days30.Includes(Utc(2026, 10, 1), now));
        Assert.False(EvidenceWindow.Days30.Includes(Utc(2026, 9, 30, 23), now));
    }

    [Fact]
    public void CountsTimesAndCompaniesWithinAWindow()
    {
        var coins = new QuestionEvidence(4, Utc(2026, 10, 30), new() { ["2026-10"] = 2, ["2026-09"] = 1, ["2025-03"] = 1 }, new()
        {
            ["google"] = Count(2, Utc(2026, 10, 30), new() { ["2026-10"] = 1, ["2026-09"] = 1 }),
            ["acme"] = Count(2, Utc(2026, 10, 12), new() { ["2026-10"] = 1, ["2025-03"] = 1 }),
        });
        var now = Utc(2026, 11, 15);
        Assert.Equal(2, coins.Times(EvidenceWindow.Days30, now));
        Assert.Equal(3, coins.Times(EvidenceWindow.Days90, now));
        Assert.Equal(3, coins.Times(EvidenceWindow.Months12, now));
        Assert.Equal(4, coins.Times(EvidenceWindow.Ever, now));  // ever is the total

        // Most times first; equal counts, most recently asked first.
        Assert.Equal(["google", "acme"], coins.CompaniesIn(EvidenceWindow.Ever, now).Select(c => c.Id));
        Assert.Equal([2, 2], coins.CompaniesIn(EvidenceWindow.Ever, now).Select(c => c.Times));
        Assert.Equal(["google", "acme"], coins.CompaniesIn(EvidenceWindow.Days90, now).Select(c => c.Id));
        Assert.Equal([2, 1], coins.CompaniesIn(EvidenceWindow.Days90, now).Select(c => c.Times));
        Assert.Equal(["google", "acme"], coins.CompaniesIn(EvidenceWindow.Days30, now).Select(c => c.Id));  // 1 each: google asked it last
        Assert.Empty(coins.CompaniesIn(EvidenceWindow.Days30, Utc(2027, 6, 1)));  // companies outside the window are left out

        var ordered = new QuestionEvidence(6, null, [], new()
        {
            ["a"] = Count(1, Utc(2026, 1, 1), new() { ["2026-01"] = 1 }),
            ["b"] = Count(3, Utc(2025, 1, 1), new() { ["2025-01"] = 3 }),
            ["c"] = Count(1, Utc(2026, 6, 1), new() { ["2026-06"] = 1 }),
            ["d"] = Count(1, null, new() { ["2026-02"] = 1 }),
        });
        Assert.Equal(["b", "c", "a", "d"], ordered.CompaniesIn(EvidenceWindow.Ever).Select(c => c.Id));
        Assert.Equal(3, ordered.Companies["b"].Times(EvidenceWindow.Ever));
    }

    [Fact]
    public void CountsFromTheDatabaseAnswerWithoutMonths()
    {
        var counted = new QuestionEvidence(
            40, null, [],
            new() { ["a"] = Count(9, null, [], new() { ["6mo"] = 3, ["12mo"] = 5, ["all"] = 9 }) },
            new() { ["90d"] = 4, ["6mo"] = 12, ["12mo"] = 25, ["all"] = 40 });
        Assert.True(counted.Times(EvidenceWindow.Days90) == 4 && counted.Times(EvidenceWindow.Months6) == 12 && counted.Times(EvidenceWindow.Ever) == 40);
        var a = counted.Companies["a"];
        Assert.True(a.Times(EvidenceWindow.Months6) == 3 && a.Times(EvidenceWindow.Months12) == 5 && a.Times(EvidenceWindow.Ever) == 9);
        Assert.Equal(["a"], counted.CompaniesIn(EvidenceWindow.Months6).Select(c => c.Id));
    }

    [Fact]
    public void AWindowTheCountsDontHoldIsNeverAnsweredWithAnother()
    {
        var counted = new QuestionEvidence(
            40, null, new() { ["2026-10"] = 2, ["2026-11"] = 1, ["2026-06"] = 5 },
            new() { ["a"] = Count(9, null, [], new() { ["6mo"] = 3, ["12mo"] = 5, ["all"] = 9 }) },
            new() { ["90d"] = 4, ["6mo"] = 12, ["12mo"] = 25, ["all"] = 40 });
        // The company counts keep no 90-day figure: none, not the six months'.
        Assert.Equal(0, counted.Companies["a"].Times(EvidenceWindow.Days90));
        Assert.Empty(counted.CompaniesIn(EvidenceWindow.Days90));
        // The question's 30 days come from its months (this month and the last), not from its 90-day count.
        Assert.Equal(3, counted.Times(EvidenceWindow.Days30, Utc(2026, 11, 20)));
    }

    [Fact]
    public void RoundKindsReadTheirTitles()
    {
        Assert.Equal("Online assessment", RoundKindWords.Title("online-assessment"));
        Assert.Equal("System Design", RoundKindWords.Title("system-design"));
        Assert.Equal("Behavioural", RoundKindWords.Title("behavioral"));  // the app's spelling; the API's word stays
        Assert.Equal("tea", RoundKindWords.Title("tea"));  // an unknown kind shows as written
        Assert.True(!RoundKind.Behavioral.TakesQuestions() && RoundKind.Coding.TakesQuestions());
    }
}
