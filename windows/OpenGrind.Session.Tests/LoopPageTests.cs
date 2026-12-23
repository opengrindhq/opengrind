using OpenGrind.Data;

namespace OpenGrind.Session.Tests;

/// Which Loop page a role and level get: the level's own, else the family's, else the company's; never another
/// company's. A contributed page carries no figures.
public class LoopPageTests
{
    public static (CatalogRepository Repo, TemporaryDirectory Temp) Repo()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var db = new SQLiteDatabase(temp.File("catalog.db"));
        db.ExecuteScript("""
            INSERT INTO stage VALUES ('oa', 'Online assessment', 0), ('loop', 'The loop', 3);
            INSERT INTO round_kind VALUES ('dsa', 'Coding', 'dsa', 0), ('behavioural', 'Behavioural', 'behavioural', 5);
            INSERT INTO named_round VALUES ('bar-raiser', 'Bar raiser');
            INSERT INTO ladder VALUES (1, 'swe', 'entry', 'SDE I', ''), (1, 'swe', 'mid', 'SDE II', ''), (1, 'swe', 'senior', 'SDE III', ''), (1, 'swe', 'staff', 'Staff', '');
            INSERT INTO loop VALUES (1, 1, 'swe', 'mid', 'reports', 'SDE II', 120, 70, 2, 4.0, 'level', '2026-11-08', 120);
            INSERT INTO loop VALUES (2, 1, 'swe', 'senior', 'contributed', 'SDE III', NULL, NULL, NULL, NULL, 'level', '2026-10-01', NULL);
            INSERT INTO loop VALUES (3, 1, 'swe', NULL, 'reports', 'Software engineer', 300, 200, 2, 4.0, 'family', '2026-11-08', NULL);
            INSERT INTO loop VALUES (4, 1, 'swe', 'staff', 'reports', 'Staff', 300, 200, 2, 4.0, 'family', '2026-11-08', 7);
            INSERT INTO loop_stage VALUES (1, 0, 'oa', 0.55, 90), (1, 1, 'loop', 0.8, NULL);
            INSERT INTO loop_round VALUES (1, 'loop', 0, 'dsa', 1.4, 60, '[]', '[]'), (1, 'loop', 1, 'behavioural', 1.1, 45, '[]', '[{"id": "bar-raiser", "n": 7}]');
            INSERT INTO loop_question VALUES (1, 'loop', 'dsa', 7, 12), (1, 'loop', 'dsa', 8, 4);
            INSERT INTO loop_stage VALUES (2, 0, 'loop', NULL, NULL);
            """);
        return (repo, temp);
    }

    [Fact]
    public void ALevelWithItsOwnPageGetsItWithItsFigures()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        var page = repo.LoopPageFor("amazon", "swe", "mid") ?? throw new InvalidOperationException("no page");
        Assert.True(page.Basis == CatalogRepository.LoopPage.BasisType.Reports && !page.IsWider && page.Reports == 120 && page.Rounds == 4);
        Assert.Equal(["oa", "loop"], page.Stages.Select(s => s.Id));
        var loop = page.Stages[^1];
        Assert.Equal(["Coding", "Behavioural"], loop.Rounds.Select(r => r.KindName)); // the category's name, whatever the catalog calls the kind
        Assert.Equal(["q-7", "q-8"], loop.Rounds[0].Questions.Select(q => q.Id)); // most reported first
        Assert.True(loop.Rounds[^1].Named.FirstOrDefault().Name == "Bar raiser" && loop.Rounds[^1].Named.FirstOrDefault().N == 7);
    }

    [Fact]
    public void AContributedPageHasNoFigures()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        var page = repo.LoopPageFor("amazon", "swe", "senior") ?? throw new InvalidOperationException("no page");
        Assert.True(page.Basis == CatalogRepository.LoopPage.BasisType.Contributed && !page.IsWider);
        Assert.True(page.Reports is null && page.Rounds is null);
    }

    [Fact]
    public void ALevelWithoutAPageGetsTheFamilysAndSaysSo()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        var page = repo.LoopPageFor("amazon", "swe", "entry") ?? throw new InvalidOperationException("no page");
        Assert.True(page.IsWider && page.Scope == CatalogRepository.LoopPage.ScopeType.Family);
        Assert.Null(repo.LoopPageFor("company-2", "swe", "mid")); // nothing is borrowed from another company
    }

    [Fact]
    public void TheLadderGoesFromJuniorToSenior()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        var ladder = repo.Ladder("amazon");
        Assert.True(ladder.Count == 1 && ladder[0].Family.Id == "swe");
        Assert.Equal(new HashSet<string> { "SDE I", "SDE II", "SDE III", "Staff" }, ladder[0].Rungs.Select(r => r.Label).ToHashSet());
    }

    /// A level with reports but too few whole loops: the Publisher writes its row with the family's figures and its own count.
    [Fact]
    public void ALevelsOwnRowWithTheFamilysFiguresSaysItIsWider()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        var page = repo.LoopPageFor("amazon", "swe", "staff") ?? throw new InvalidOperationException("no page");
        Assert.True(page.IsWider, "shown as the family's figures, not the level's");
    }

    [Fact]
    public void AFamilyWithPagesButNoLadderStillHasAPlace()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        using (var db = new SQLiteDatabase(temp.File("catalog.db")))
        {
            db.ExecuteScript("""
                INSERT INTO role_family VALUES ('data-eng', 'Data engineer', 4);
                INSERT INTO level_band VALUES ('mid', 'Mid level', 2);
                INSERT INTO loop VALUES (5, 1, 'data-eng', 'mid', 'contributed', 'Data engineer', NULL, NULL, NULL, NULL, 'level', '2026-10-01', NULL);
                """);
        }
        var ladder = repo.Ladder("amazon");
        var data = ladder.FirstOrDefault(l => l.Family.Id == "data-eng");
        Assert.NotNull(data.Family);
        Assert.True(data.Family.Name == "Data engineer" && data.Rungs.Select(r => r.Label).SequenceEqual(["Mid level"]));
    }
}
