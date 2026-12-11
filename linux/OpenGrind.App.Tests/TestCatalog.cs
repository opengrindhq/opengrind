using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// Fast in-temp SQLite catalog fixture with categories, tracks, topics, starter & area lists,
/// companies, sightings, and questions across all domains for Avalonia screen tests.
internal static class TestCatalog
{
    public static AppModel CreateAppWithCatalog(string tempDir, Action<SQLiteDatabase>? extraSql = null, bool demo = false)
    {
        BuildCatalogDb(tempDir, extraSql);
        var args = demo
            ? new[] { "--demo", "--data-root=" + tempDir, "--no-credential-store", "--appearance=light" }
            : new[] { "--data-root=" + tempDir, "--no-credential-store", "--appearance=light" };
        var app = new AppModel(LaunchOptions.Parse(args))
        {
            PreloadsSpeech = false,
        };
        app.CompleteOnboarding();
        app.StopWatchingNetwork();
        var config = new CatalogConfig(tempDir, new ServerConfig("x.invalid", null, [], null), CatalogSchema.Bundled(), ShardRules.Bundled(), null);
        var file = new CatalogFile(config);
        app.LoadCatalogForTest(file);
        return app;
    }

    public static void BuildCatalogDb(string folder, Action<SQLiteDatabase>? extraSql = null)
    {
        var config = new CatalogConfig(folder, new ServerConfig("x.invalid", null, [], null), CatalogSchema.Bundled(), ShardRules.Bundled(), null);
        var file = new CatalogFile(config);
        file.MakeEmpty();
        using var db = new SQLiteDatabase(config.File);
        db.Transaction(() =>
        {
            db.ExecuteScript("""
                INSERT INTO category VALUES ('dsa', 'DSA', 'code', 1, 6);
                INSERT INTO category VALUES ('system-design', 'System Design', 'design', 2, 3);
                INSERT INTO category VALUES ('build', 'Build', 'code', 3, 2);
                INSERT INTO category VALUES ('sql', 'SQL', 'query', 4, 2);
                INSERT INTO category VALUES ('behavioural', 'Behavioural', 'story', 5, 2);
                INSERT INTO category VALUES ('fundamentals', 'Fundamentals', 'card', 6, 3);
                INSERT INTO category VALUES ('debug-review', 'Codebase', 'fix', 7, 2);

                INSERT INTO track VALUES ('arrays', 'dsa', 'Arrays & Hashing', 1, 4);
                INSERT INTO track VALUES ('graphs', 'dsa', 'Graphs', 2, 2);
                INSERT INTO track VALUES ('hld-core', 'system-design', 'Core HLD', 1, 2);
                INSERT INTO track VALUES ('hld-genai', 'system-design', 'Gen AI', 2, 1);
                INSERT INTO track VALUES ('lld', 'build', 'Low-level design', 1, 2);
                INSERT INTO track VALUES ('sql-joins', 'sql', 'Joins & Grouping', 1, 2);
                INSERT INTO track VALUES ('leadership', 'behavioural', 'Leadership', 1, 2);
                INSERT INTO track VALUES ('os', 'fundamentals', 'Operating Systems', 1, 2);
                INSERT INTO track VALUES ('net', 'fundamentals', 'Networks', 2, 1);
                INSERT INTO track VALUES ('codebase-fix', 'debug-review', 'Bug fixes', 1, 2);

                INSERT INTO topic VALUES ('arrays/hash', 'arrays', 'Hash Maps');
                INSERT INTO topic VALUES ('graphs/bfs', 'graphs', 'BFS & Shortest Path');
                INSERT INTO topic VALUES ('hld-core/cache', 'hld-core', 'Caching');
                INSERT INTO topic VALUES ('hld-genai/rag', 'hld-genai', 'RAG');
                INSERT INTO topic VALUES ('lld/cache', 'lld', 'Cache Design');
                INSERT INTO topic VALUES ('sql-joins/basic', 'sql-joins', 'Joins');
                INSERT INTO topic VALUES ('leadership/conflict', 'leadership', 'Conflict');
                INSERT INTO topic VALUES ('os/memory', 'os', 'Virtual Memory');
                INSERT INTO topic VALUES ('net/tcp', 'net', 'TCP');
                INSERT INTO topic VALUES ('codebase-fix/perf', 'codebase-fix', 'Performance');

                INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes) VALUES
                  (1, 'two-sum', 'dsa', 'arrays', 'arrays/hash', 'Two Sum', 'Find two indices adding up to target.', '', 1, 'code', 'verified', 7),
                  (2, 'lru-cache', 'dsa', 'arrays', 'arrays/hash', 'LRU Cache', 'Least recently used cache.', '', 2, 'code', 'verified', 7),
                  (3, 'trapping-rain-water', 'dsa', 'arrays', 'arrays/hash', 'Trapping Rain Water', 'Compute trapped water.', '', 3, 'code', 'verified', 7),
                  (4, 'valid-anagram', 'dsa', 'arrays', 'arrays/hash', 'Valid Anagram', 'Check anagram strings.', '', 1, 'code', 'verified', 1),
                  (5, 'word-ladder', 'dsa', 'graphs', 'graphs/bfs', 'Word Ladder', 'Shortest transformation sequence.', '', 3, 'code', 'verified', 7),
                  (6, 'number-of-islands', 'dsa', 'graphs', 'graphs/bfs', 'Number of Islands', 'Count connected islands.', '', 2, 'code', 'verified', 7),
                  (7, 'design-url-shortener', 'system-design', 'hld-core', 'hld-core/cache', 'Design a URL Shortener', 'Shorten URLs at scale.', '', 2, 'design', 'verified', 7),
                  (8, 'design-rate-limiter', 'system-design', 'hld-core', 'hld-core/cache', 'Design a Rate Limiter', 'Limit API traffic.', '', 2, 'design', 'verified', 7),
                  (9, 'design-rag-pipeline', 'system-design', 'hld-genai', 'hld-genai/rag', 'Design a RAG Pipeline', 'Retrieval-augmented generation.', '', 3, 'design', 'verified', 1),
                  (10, 'build-in-memory-cache', 'build', 'lld', 'lld/cache', 'Build an In-Memory Cache', 'Implement TTL cache.', '', 2, 'build', 'verified', 1),
                  (11, 'build-parking-lot', 'build', 'lld', 'lld/cache', 'Design a Parking Lot', 'Object-oriented parking lot.', '', 2, 'design', 'verified', 1),
                  (12, 'sql-second-highest', 'sql', 'sql-joins', 'sql-joins/basic', 'Second Highest Salary', 'Query second highest salary.', '', 1, 'query', 'verified', 7),
                  (13, 'sql-top-earners', 'sql', 'sql-joins', 'sql-joins/basic', 'Department Top Earners', 'Window function ranking.', '', 3, 'query', 'verified', 7),
                  (14, 'tell-me-conflict', 'behavioural', 'leadership', 'leadership/conflict', 'Disagreement With a Teammate', 'Handle technical conflict.', '', 2, 'story', 'verified', 1),
                  (15, 'tell-me-failure', 'behavioural', 'leadership', 'leadership/conflict', 'A Project That Missed the Mark', 'Own a mistake.', '', 2, 'story', 'verified', 1),
                  (16, 'card-page-fault', 'fundamentals', 'os', 'os/memory', 'What happens on a page fault?', 'OS virtual memory fault handling.', '', 2, 'card', 'verified', 1),
                  (17, 'card-deadlock', 'fundamentals', 'os', 'os/memory', 'Four Coffman conditions for deadlock', 'Deadlock conditions.', '', 1, 'card', 'verified', 1),
                  (18, 'card-tcp-handshake', 'fundamentals', 'net', 'net/tcp', 'TCP three-way handshake', 'SYN, SYN-ACK, ACK.', '', 1, 'card', 'verified', 1),
                  (19, 'codebase-fix-leak', 'debug-review', 'codebase-fix', 'codebase-fix/perf', 'Fix Memory Leak in Worker Pool', 'Trace leak in pool.', '', 2, 'fix', 'verified', 9),
                  (20, 'codebase-slow-query', 'debug-review', 'codebase-fix', 'codebase-fix/perf', 'Speed Up Slow Report Query', 'Index and batch query.', '', 3, 'fix', 'verified', 1);

                INSERT INTO company (cid, id, name, aliases) VALUES
                  (1, 'acme', 'Acme', 'Acme Corp'),
                  (2, 'globex', 'Globex', 'Globex Inc'),
                  (3, 'initech', 'Initech', '');

                INSERT INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on, score) VALUES
                  (1, 1, 40, 20, 35, '2026-10', 95.0),
                  (1, 2, 32, 16, 28, '2026-09', 88.0),
                  (1, 7, 25, 14, 22, '2026-10', 80.0),
                  (2, 1, 18, 9, 15, '2026-08', 60.0),
                  (2, 5, 22, 12, 20, '2026-10', 75.0),
                  (3, 3, 14, 6, 12, '2026-07', 50.0);

                INSERT INTO q_stats (rid, n_all, n_90d, n_6mo, n_12mo, companies, tagged, last_on, score, months, top_companies)
                SELECT rid, sum(n_all), sum(n_6mo), sum(n_6mo), sum(n_12mo), count(*), 0, max(last_on), sum(score),
                       '2026-09:4,2026-10:6', 'Acme, Globex'
                FROM qc GROUP BY rid;

                INSERT INTO c_stats (cid, tier, reports, questions, times, last_on)
                SELECT cid, 1, sum(n_all), count(*), sum(n_all), max(last_on) FROM qc GROUP BY cid;

                INSERT INTO list (lid, id, name, description, kind, cid, family, band, category_id, n, built_on) VALUES
                  (1, 'blind-75', 'Blind 75', 'Classic coding set', 'path', NULL, NULL, NULL, 'dsa', 4, '2026-10-01'),
                  (2, 'system-design-hld-core', 'System Design Core', 'Core HLD set', 'path', NULL, NULL, NULL, 'system-design', 2, '2026-10-01'),
                  (3, 'build-core', 'Build Core', 'Core LLD set', 'path', NULL, NULL, NULL, 'build', 2, '2026-10-01'),
                  (4, 'sql-essential-50', 'SQL Essential 50', 'Core SQL set', 'path', NULL, NULL, NULL, 'sql', 2, '2026-10-01'),
                  (5, 'behavioural-core', 'Behavioural Core', 'Core stories', 'path', NULL, NULL, NULL, 'behavioural', 2, '2026-10-01'),
                  (6, 'cs-core', 'CS Core', 'Core fundamentals', 'path', NULL, NULL, NULL, 'fundamentals', 3, '2026-10-01'),
                  (7, 'codebase-core', 'Codebase Core', 'Core codebase tasks', 'path', NULL, NULL, NULL, 'debug-review', 2, '2026-10-01'),
                  (8, 'system-design-genai', 'System Design: Gen AI', 'Gen AI designs', 'path', NULL, NULL, NULL, 'system-design', 1, '2026-10-01');

                INSERT INTO list_group (gid, lid, parent, pos, name) VALUES
                  (1, 1, NULL, 1, 'Arrays'),
                  (2, 1, NULL, 2, 'Graphs');

                INSERT INTO list_item (lid, pos, rid, gid, tier) VALUES
                  (1, 1, 1, 1, 1),
                  (1, 2, 2, 1, 1),
                  (1, 3, 3, 1, 1),
                  (1, 4, 5, 2, 1),
                  (2, 1, 7, NULL, 1),
                  (2, 2, 8, NULL, 1),
                  (3, 1, 10, NULL, 1),
                  (3, 2, 11, NULL, 1),
                  (4, 1, 12, NULL, 1),
                  (4, 2, 13, NULL, 1),
                  (5, 1, 14, NULL, 1),
                  (5, 2, 15, NULL, 1),
                  (6, 1, 16, NULL, 1),
                  (6, 2, 17, NULL, 1),
                  (6, 3, 18, NULL, 1),
                  (7, 1, 19, NULL, 1),
                  (7, 2, 20, NULL, 1),
                  (8, 1, 9, NULL, 1);

                INSERT INTO question_page
                SELECT rid, CAST('{"id":"' || id || '","title":"' || title || '","statement":"' || summary || '","question":"' || summary || '","answer":"Sample answer.","points":["Key mechanism","Trade-off"],"theme":"' || track_id || '","difficulty":"' || CASE difficulty WHEN 1 THEN 'easy' WHEN 2 THEN 'medium' ELSE 'hard' END || '"}' AS BLOB)
                FROM question;

                INSERT INTO question_fts(question_fts) VALUES ('rebuild');
                INSERT INTO company_fts(company_fts) VALUES ('rebuild');
                """);
            extraSql?.Invoke(db);
        });
    }
}
