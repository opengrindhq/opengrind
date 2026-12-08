using System.Diagnostics;

namespace OpenGrind.Session.Tests;

/// The reads behind Home, a question's page and a company's page, timed. Bounds are loose so a busy machine passes.
public class ScreenTimingTests
{
    public static double Median(int runs, Action body) =>
        Enumerable.Range(0, runs).Select(_ =>
        {
            var start = Stopwatch.GetTimestamp();
            body();
            return Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        }).Order().ElementAt(runs / 2);

    [Fact]
    public void HomeAPageAndACompanyAreQuick()
    {
        var (repo, temp) = LoopPageTests.Repo();
        using var _ = temp;
        var home = Median(101, () =>
        {
            repo.Categories();
            repo.Companies(limit: 4);
            repo.Lists();
        });
        var page = Median(101, () =>
        {
            repo.Entry("q-77");
            repo.Page("q-77");
        });
        var facts = Median(101, () => repo.Facts("q-77"));
        var company = Median(51, () =>
        {
            repo.Ladder("amazon");
            repo.LoopPageFor("amazon", "swe", "mid");
            foreach (var category in repo.Categories()) repo.CompanyQuestions("amazon", category.Id, "swe", "mid");
        });
        Console.WriteLine($"Screen timings: home {home} ms, page {page} ms, its counts {facts} ms, company {company} ms");
        Budgets.WithinBudget(home < 10 && page < 5 && facts < 10 && company < 30, $"home {home}, page {page}, facts {facts}, company {company} ms");
    }
}
