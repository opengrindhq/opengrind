"""Tests for the Publisher. Run: python -m unittest discover -s jobs/publish -p 'test_*.py'

They build a small catalog and a small evidence file, then check the claims that matter: a run whose counts fall stops, tag rows
never drop, a live lease refuses a second run, the pointer's signature holds and one changed byte breaks it, two builds give
the same bytes, and a client built from the shards gets the published rows.
"""
import unittest.mock
import base64, hashlib, importlib.util, json, os, shutil, sqlite3, subprocess, sys, tempfile, threading, unittest
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from datetime import datetime, timedelta, timezone
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import cloud, community as people, evidence, gates, lease as leases, model, pointer, shards  # noqa: E402

ROOT = HERE.parents[1]
spec = importlib.util.spec_from_file_location("formats_check", ROOT / "jobs/verify/formats.py")
formats = importlib.util.module_from_spec(spec)
spec.loader.exec_module(formats)
NOW = "2026-11"
QUESTIONS = ["two-sum", "sql-top-earners", "hld-url-shortener"]


def page(domain, name):
    base = {"id": name, "schema": 2, "domain": domain, "title": name, "difficulty": "easy", "statement": "a"}
    if domain == "system-design":
        return base | {"track": "hld", "category": "building-blocks", "solution": {}}
    more = {"tests": {"examples": [], "hidden": [{"args": {"n": i}, "expected": i} for i in range(50)]}, "solutions": [], "editorial": "", "hints": [],
            "interview": {}, "learn": {}, "topics": {"primary": "arrays/scanning"}, "summary": "a", "status": "verified"}
    return base | more | ({"sql": {}} if domain == "sql" else {"signature": {}})


def make_dist(folder):
    folder = Path(folder)
    (folder / "q").mkdir(parents=True)
    listing = lambda i, domain, topic: {"id": i, "title": i, "summary": "s", "knownAs": None, "domain": domain, "difficulty": "easy", "topics": {"primary": topic}, "status": "verified", "modes": ["practice"]}
    (folder / "index.json").write_text(json.dumps({"questions": [listing("two-sum", "dsa", "arrays/scanning")]}))
    (folder / "sql.json").write_text(json.dumps({"questions": [listing("sql-top-earners", "sql", "aggregation/having")]}))
    (folder / "system-design.json").write_text(json.dumps({
        "tracks": {"hld": {"name": "High-level design", "categories": {"building-blocks": "Building Blocks"}}, "lld": {"name": "Low-level design", "categories": {}}},
        "questions": [{"id": "hld-url-shortener", "title": "URL shortener", "knownAs": None, "track": "hld", "category": "building-blocks", "difficulty": "hard", "modes": ["practice"]},
                      {"id": "lld-parking-lot", "title": "Parking lot", "knownAs": None, "track": "lld", "category": "applications", "difficulty": "medium", "modes": ["practice"]}]}))
    (folder / "topics.json").write_text(json.dumps({"dsa": {"arrays": {"name": "Arrays", "subtopics": {"scanning": "Linear scan"}}},
                                                    "sql": {"aggregation": {"name": "Aggregation", "subtopics": {"having": "Having"}}}}))
    for i, domain in zip(QUESTIONS, ("dsa", "sql", "system-design")):
        (folder / "q" / f"{i}.json").write_text(json.dumps(page(domain, i)))
    (folder / "q" / "lld-parking-lot.json").write_text(json.dumps(page("system-design", "lld-parking-lot") | {"track": "lld", "category": "applications"}))
    return folder


def make_evidence(path, reports=40, tags=3, drop=0.0):
    """A small evidence file. `drop` leaves out that share of the reports."""
    db = sqlite3.connect(path)
    db.executescript((ROOT / "formats/evidence.sql").read_text())
    companies = ["amazon", "google", "meta"]
    for n in range(int(reports * (1 - drop))):
        key = f"{n:032x}"
        db.execute("INSERT INTO e_report VALUES (?, ?, 'swe', 'mid', 0, ?, 'offer')", (key, companies[n % 3], f"2026-{1 + n % 10:02d}"))
        db.execute("INSERT INTO e_round VALUES (?, 1, 'loop', 45, NULL)", (key,))
        db.execute("INSERT INTO e_round_kind VALUES (?, 1, 'dsa')", (key,))
        for q in QUESTIONS:
            db.execute("INSERT INTO e_sighting VALUES (?, 1, ?, 'dsa', ?, ?)", (key, q, f"2026-{1 + n % 10:02d}", n % 4 == 0))
    for c, q, window, band in (("amazon", "two-sum", "30d", "high"), ("google", "two-sum", "6mo", "low"), ("meta", "sql-top-earners", "older", "medium"))[:tags]:
        db.execute("INSERT INTO e_tag VALUES (?, ?, ?, ?)", (c, q, window, band))
    db.commit()
    db.close()
    return path


def build_published(folder, evidence_db, now=NOW):
    folder = Path(folder)
    model.build(folder / "dist", ROOT, folder / "published.db", folder / "out", folder / "cache", now, evidence_db)
    return folder / "published.db"



def setUpModule():
    """The small test catalog doesn't hold the questions the real fixed lists name, so the builds here leave those lists out."""
    import lists
    real = lists.load_rules
    lists.load_rules = lambda root: [rule for rule in real(root) if not lists.is_fixed(rule)]
    unittest.addModuleCleanup(setattr, lists, "load_rules", real)


class Fixture(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.tmp = Path(tempfile.mkdtemp())
        cls.dist = make_dist(cls.tmp / "dist")

    @classmethod
    def tearDownClass(cls):
        shutil.rmtree(cls.tmp, ignore_errors=True)

    def made(self, name, **kw):
        folder = self.tmp / name
        folder.mkdir(exist_ok=True)
        if not (folder / "dist").exists():
            (folder / "dist").symlink_to(self.dist)
        return build_published(folder, make_evidence(folder / "evidence.db", **kw)), folder


class Gates(Fixture):
    def test_a_good_file_passes(self):
        published, _ = self.made("good")
        db = sqlite3.connect(published)
        gates.validate(db, None)
        gates.leak_scan(db)

    def test_counts_that_fall_about_30_percent_stop_the_run(self):
        live, _ = self.made("live", reports=40, tags=0)
        smaller, _ = self.made("smaller", reports=40, tags=0, drop=0.3)
        with self.assertRaisesRegex(gates.Stop, "rows down 3\\d%"):
            gates.validate(sqlite3.connect(smaller), sqlite3.connect(live))
        gates.validate(sqlite3.connect(smaller), sqlite3.connect(live), accept={"counts"})  # the maintainer can let one run through

    def test_small_changes_pass(self):
        live, _ = self.made("live2", reports=40, tags=0)
        near, _ = self.made("near", reports=40, tags=0, drop=0.05)
        gates.validate(sqlite3.connect(near), sqlite3.connect(live))

    def test_a_tag_row_can_never_drop(self):
        live, _ = self.made("tagged", tags=3)
        fewer, _ = self.made("fewer", tags=2)
        with self.assertRaisesRegex(gates.Stop, "tag rows would disappear"):
            gates.validate(sqlite3.connect(fewer), sqlite3.connect(live))
        gates.validate(sqlite3.connect(live), sqlite3.connect(fewer))  # more tags is fine

    def test_a_tag_that_moved_with_a_merged_question_has_not_disappeared(self):
        def db(questions, former, tags):
            d = sqlite3.connect(":memory:")
            d.executescript("CREATE TABLE question (rid INTEGER PRIMARY KEY, id TEXT); CREATE TABLE question_former (old_id TEXT, qid TEXT);"
                            "CREATE TABLE qc (cid INTEGER, rid INTEGER, tag INTEGER)")
            d.executemany("INSERT INTO question VALUES (?, ?)", questions)
            d.executemany("INSERT INTO question_former VALUES (?, ?)", former)
            d.executemany("INSERT INTO qc VALUES (?, ?, 1)", tags)
            return d
        live = db([(1, "add"), (2, "sum")], [], [(7, 1), (8, 1), (7, 2)])
        merged = db([(2, "sum")], [("add", "sum")], [(7, 2), (8, 2)])
        self.assertEqual(gates.lost_tags(merged, live), set())
        dropped = db([(2, "sum")], [("add", "sum")], [(7, 2)])
        self.assertEqual(gates.lost_tags(dropped, live), {(8, 1)}, "a tag the kept question lacks still disappears")
        gone = db([(2, "sum")], [], [(7, 2), (8, 2)])
        self.assertEqual(gates.lost_tags(gone, live), {(7, 1), (8, 1)}, "without formerIds the question just left")

    def test_a_link_in_a_word_column_is_caught(self):
        published, _ = self.made("leaky")
        db = sqlite3.connect(published)
        db.execute("UPDATE company SET aliases = 'see example.com' WHERE id = 'amazon'")
        gates.leak_scan(db)  # a company may carry a name that looks like a site
        db.execute("UPDATE company SET aliases = 'see https://example.com' WHERE id = 'amazon'")
        with self.assertRaisesRegex(gates.Stop, "company.aliases holds a link"):
            gates.leak_scan(db)
        db.execute("UPDATE company SET aliases = ''")
        db.execute("UPDATE question SET known_as = 'https://example.com/x'")
        with self.assertRaisesRegex(gates.Stop, "question.known_as"):
            gates.leak_scan(db)

    def test_a_company_named_like_a_site_is_not_a_leak_in_the_top_three(self):
        published, _ = self.made("sitelike")
        db = sqlite3.connect(published)
        db.execute("UPDATE company SET name = 'Media.net' WHERE id = 'amazon'")
        db.execute("UPDATE q_stats SET top_companies = 'Media.net, Nobody Inc'")
        with self.assertRaisesRegex(gates.Stop, "not a company"):
            gates.leak_scan(db)   # a name that is no company is still caught
        db.execute("UPDATE q_stats SET top_companies = 'Media.net'")
        gates.leak_scan(db)
        db.execute("UPDATE q_stats SET top_companies = 'Media.net, https://example.org'")
        with self.assertRaisesRegex(gates.Stop, "q_stats.top_companies holds a link"):
            gates.leak_scan(db)

    def test_every_text_column_of_the_catalog_is_in_a_scan(self):
        shape = sqlite3.connect(":memory:")
        shape.executescript((ROOT / "formats/catalog.sql").read_text())
        scanned = set(gates.WORDS_ONLY) | set(gates.LINKS_ONLY) | set(gates.POSTS) | gates.LOCAL | set(gates.NOT_TEXT_SCANNED)
        tables = {r[0] for r in shape.execute("SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE '%fts%' AND name NOT LIKE 'sqlite_%'")}
        self.assertEqual(sorted(tables - scanned), [], "a new table needs a place in gates.py, so its text is scanned")

    def test_contact_details_in_a_post_sightings_variant_or_place_stop_the_run(self):
        published, _ = self.made("variant")
        db = sqlite3.connect(published)
        db.execute("INSERT INTO sighting (rid, cid, on_date, post_id, variant, location) VALUES (1, 1, '2026-10-02', 1, 'ask for sam@example.org', 'Dublin')")
        with self.assertRaisesRegex(gates.Stop, "sighting.variant holds an email address"):
            gates._contact_scan(db)

    def test_the_drop_limit_leaves_post_tables_alone_but_not_sightings_with_no_post(self):
        live, _ = self.made("g-live", reports=40, tags=0)
        db = sqlite3.connect(live)
        db.execute("INSERT INTO post (post_id, posted_at) VALUES (1, '2026-11-01T00:00:00Z')")
        smaller, _ = self.made("g-smaller", reports=40, tags=0)
        gates.validate(sqlite3.connect(smaller), db)   # a post gone is a removal
        fewer, _ = self.made("g-fewer", reports=40, tags=0, drop=0.3)
        with self.assertRaisesRegex(gates.Stop, "rows down"):
            gates.validate(sqlite3.connect(fewer), sqlite3.connect(live))

    def test_a_long_run_of_months_is_fine_and_anything_else_in_that_column_is_not(self):
        published, _ = self.made("months")
        db = sqlite3.connect(published)
        db.execute("UPDATE q_stats SET months = ?", (",".join(f"{2010 + i // 12}-{i % 12 + 1:02d}:3" for i in range(190)),))
        gates.leak_scan(db)
        db.execute("UPDATE q_stats SET months = '2026-01:3,asked at a place'")
        with self.assertRaisesRegex(gates.Stop, "more than months and counts"):
            gates.leak_scan(db)

    def test_a_post_with_a_link_or_a_site_name_stops_the_run(self):
        published, _ = self.made("posts")
        db = sqlite3.connect(published)
        db.execute("INSERT INTO post (post_id, posted_at, notes, name) VALUES (1, '2026-11-07', 'a calm round', 'sam')")
        gates.leak_scan(db)
        for notes in ("details at example.com", "https://example.org/x"):
            db.execute("UPDATE post SET notes = ?", (notes,))
            with self.assertRaisesRegex(gates.Stop, "post.notes holds"):
                gates.leak_scan(db)
        db.execute("UPDATE post SET notes = 'fine', name = 'www.someone'")
        with self.assertRaisesRegex(gates.Stop, "post.name holds"):
            gates.leak_scan(db)

    def test_an_evidence_cell_that_names_no_company_stops_the_run(self):
        published, _ = self.made("names")
        db = sqlite3.connect(published)
        db.execute("UPDATE q_stats SET top_companies = 'Amazon, Somewhere Else Entirely'")
        with self.assertRaisesRegex(gates.Stop, "not a company"):
            gates.leak_scan(db)

    def test_a_small_table_cannot_lose_most_of_its_rows(self):
        live, _ = self.made("small-live")
        new, _ = self.made("small-new")
        db = sqlite3.connect(new)
        db.execute("DELETE FROM named_round")  # five rows to none
        db.commit()
        with self.assertRaisesRegex(gates.Stop, "named_round rows down from 5 to 0"):
            gates.validate(sqlite3.connect(new), sqlite3.connect(live))
        db.execute("INSERT INTO named_round VALUES ('bar-raiser', 'a'), ('hiring-manager', 'a'), ('team-match', 'a')")
        db.commit()
        gates.validate(sqlite3.connect(new), sqlite3.connect(live))  # losing two is allowed

    def test_what_accept_lets_through_is_reported(self):
        live, _ = self.made("acc-live", tags=3)
        fewer, _ = self.made("acc-fewer", tags=1, reports=40, drop=0.3)
        let = gates.validate(sqlite3.connect(fewer), sqlite3.connect(live), accept={"counts", "tags"})
        self.assertTrue(any("tag rows" in what for what in let) and any("rows down" in what for what in let), let)


class Bytes(Fixture):
    def test_two_builds_give_identical_bytes(self):
        one, folder_one = self.made("a")
        two, folder_two = self.made("b")
        first, second = shards.build_shards(one, folder_one / "shards"), shards.build_shards(two, folder_two / "shards")
        self.assertEqual(sorted(first), sorted(second))
        for name in first:
            self.assertEqual(shards.pack(first[name]), shards.pack(second[name]), name)
        again = shards.build_shards(one, folder_one / "shards-again")
        for name in first:
            self.assertEqual(Path(first[name]).read_bytes(), Path(again[name]).read_bytes(), name)

    def test_a_changed_question_changes_only_its_bucket(self):
        published, folder = self.made("bucket")
        before = shards.build_shards(published, folder / "s1")
        db = sqlite3.connect(published)
        db.execute("UPDATE question_page SET page = CAST(page || ' ' AS BLOB) WHERE rid = (SELECT rid FROM question WHERE id = 'two-sum')")
        db.commit()
        db.close()
        after = shards.build_shards(published, folder / "s2")
        changed = [n for n in before if Path(before[n]).read_bytes() != Path(after[n]).read_bytes()]
        self.assertEqual(len(changed), 1)
        self.assertTrue(changed[0].startswith("content-"))

    def test_a_client_gets_the_published_rows(self):
        published, folder = self.made("client")
        built = shards.build_shards(published, folder / "shards")
        shards.apply_all(built, folder / "client.db")
        gates.canary(published, folder / "client.db")

    def test_a_delta_over_the_old_full_file_gives_the_new_rows(self):
        old, old_folder = self.made("old", reports=40, tags=2)
        new, new_folder = self.made("new", reports=40, tags=3)
        old_shards = shards.build_shards(old, old_folder / "shards")
        new_shards = shards.build_shards(new, new_folder / "shards")
        delta = new_folder / "delta.db"
        self.assertTrue(shards.build_delta(old_shards["evidence"], new_shards["evidence"], delta))
        files = dict(new_shards) | {"evidence": old_shards["evidence"], "evidence-delta": delta}
        shards.apply_all(files, new_folder / "client.db")
        gates.canary(new, new_folder / "client.db")

    def test_a_broken_delta_fails_the_canary(self):
        old, old_folder = self.made("old2", reports=40, tags=2)
        new, new_folder = self.made("new2", reports=40, tags=3)
        old_shards = shards.build_shards(old, old_folder / "shards")
        new_shards = shards.build_shards(new, new_folder / "shards")
        delta = new_folder / "delta.db"
        shards.build_delta(old_shards["evidence"], new_shards["evidence"], delta)
        db = sqlite3.connect(delta)
        db.execute("DELETE FROM qc")
        db.commit()
        db.close()
        shards.apply_all(dict(new_shards) | {"evidence": old_shards["evidence"], "evidence-delta": delta}, new_folder / "client.db")
        with self.assertRaises(gates.Stop):
            gates.canary(new, new_folder / "client.db")

    def test_a_delta_with_the_right_counts_and_wrong_values_fails_the_canary(self):
        old, old_folder = self.made("old3", reports=40, tags=2)
        new, new_folder = self.made("new3", reports=40, tags=3)
        old_shards = shards.build_shards(old, old_folder / "shards")
        new_shards = shards.build_shards(new, new_folder / "shards")
        delta = new_folder / "delta.db"
        shards.build_delta(old_shards["evidence"], new_shards["evidence"], delta)
        db = sqlite3.connect(delta)
        db.execute("UPDATE qc SET n_all = n_all + 1, tag_window = '3mo' WHERE tag = 1")
        db.execute("UPDATE q_stats SET n_all = n_all + 1")
        db.commit()
        db.close()
        shards.apply_all(dict(new_shards) | {"evidence": old_shards["evidence"], "evidence-delta": delta}, new_folder / "client.db")
        with self.assertRaisesRegex(gates.Stop, "different rows in (qc|q_stats)"):
            gates.canary(new, new_folder / "client.db")

    def test_a_changed_page_with_the_same_length_fails_the_canary(self):
        published, folder = self.made("pages")
        built = shards.build_shards(published, folder / "shards")
        shards.apply_all(built, folder / "client.db")
        db = sqlite3.connect(folder / "client.db")
        db.execute("UPDATE question_page SET page = CAST(replace(CAST(page AS TEXT), 'easy', 'hard') AS BLOB)")
        db.commit()
        db.close()
        with self.assertRaises(gates.Stop):
            gates.canary(published, folder / "client.db")

    def test_the_published_file_has_the_shape_of_catalog_sql(self):
        published, _ = self.made("shape")
        run = subprocess.run([sys.executable, str(ROOT / "jobs/verify/formats.py"), "--db", str(published)], capture_output=True, text=True)
        self.assertEqual(run.returncode, 0, run.stdout)


class Answer(Fixture):
    def test_a_low_level_design_question_sits_in_build_with_the_answer_design(self):
        published, _ = self.made("answer")
        db = sqlite3.connect(published)
        self.assertEqual(db.execute("SELECT category_id, answer FROM question WHERE id='lld-parking-lot'").fetchone(), ("build", "design"))
        self.assertEqual(db.execute("SELECT category_id, answer FROM question WHERE id='hld-url-shortener'").fetchone(), ("system-design", "design"))


class BuildQuestions(Fixture):
    def test_a_blueprint_makes_the_answer_build_and_carries_its_formats_and_hidden_tests(self):
        folder = self.tmp / "blueprint"
        shutil.copytree(self.dist, folder / "dist")
        listing = json.loads((folder / "dist/system-design.json").read_text())
        next(q for q in listing["questions"] if q["id"] == "lld-parking-lot").update(formats=["classic", "implementation"], summary="Spots, tickets and fees.")
        (folder / "dist/system-design.json").write_text(json.dumps(listing))
        built = page("system-design", "lld-parking-lot") | {"domain": "build", "track": "lld", "category": "applications", "formats": ["classic", "implementation"], "build": {},
                                                            "signature": {}, "solutions": {}, "tests": {"examples": [{"stage": "s1"}], "hidden": [{"stage": "s1", "args": {}, "expected": 1}]}}
        del built["solution"]
        (folder / "dist/q/lld-parking-lot.json").write_text(json.dumps(built))
        db = sqlite3.connect(build_published(folder, make_evidence(folder / "evidence.db")))
        self.assertEqual(db.execute("SELECT category_id, answer, formats, summary, tests_hash IS NOT NULL FROM question WHERE id='lld-parking-lot'").fetchone(), ("build", "build", 5, "Spots, tickets and fees.", 1))
        self.assertIsNone(db.execute("SELECT formats FROM question WHERE id='hld-url-shortener'").fetchone()[0])
        stored = json.loads(db.execute("SELECT page FROM question_page WHERE rid = ?", (model.number_of("lld-parking-lot"),)).fetchone()[0])
        self.assertEqual(stored["tests"], {"examples": [{"stage": "s1"}]})
        run = subprocess.run([sys.executable, str(ROOT / "jobs/verify/formats.py"), "--db", str(folder / "published.db")], capture_output=True, text=True)
        self.assertEqual(run.returncode, 0, run.stdout)

    def test_a_companys_usual_format_comes_from_its_rounds_and_needs_enough_of_them(self):
        folder = self.tmp / "usual"
        (folder).mkdir()
        (folder / "dist").symlink_to(self.dist)
        path = make_evidence(folder / "evidence.db", reports=3)
        e = sqlite3.connect(path)
        for n, company in enumerate(["amazon"] * 5 + ["meta"] * 4):
            key = f"{1000 + n:032x}"
            e.execute("INSERT INTO e_report VALUES (?, ?, 'swe', 'mid', 0, '2026-09', NULL)", (key, company))
            e.execute("INSERT INTO e_round VALUES (?, 1, 'loop', 90, 'machine-coding')", (key,))
            e.execute("INSERT INTO e_round_kind VALUES (?, 1, 'lld')", (key,))
        e.commit()
        e.close()
        db = sqlite3.connect(build_published(folder, path))
        usual = lambda company: db.execute("SELECT build_format FROM c_stats WHERE cid = ?", (model.number_of(company),)).fetchone()[0]
        self.assertEqual(usual("amazon"), "machine-coding")
        self.assertIsNone(usual("meta"))


    def test_a_companys_usual_codebase_format_comes_from_the_evidence_and_an_old_file_names_none(self):
        folder = self.tmp / "codebase"
        folder.mkdir()
        (folder / "dist").symlink_to(self.dist)
        path = make_evidence(folder / "evidence.db", reports=3)
        e = sqlite3.connect(path)
        for n, company in enumerate(["amazon"] * 5 + ["meta"] * 4):
            key = f"{1000 + n:032x}"
            e.execute("INSERT INTO e_report VALUES (?, ?, 'swe', 'mid', 0, '2026-09', NULL)", (key, company))
            e.execute("INSERT INTO e_round VALUES (?, 1, 'loop', 60, NULL)", (key,))
            e.execute("INSERT INTO e_round_kind VALUES (?, 1, 'ai-assisted')", (key,))
            e.execute("INSERT INTO e_round_codebase VALUES (?, 1, 'inherited-project')", (key,))
        e.commit()
        e.close()
        usual = lambda made, company: sqlite3.connect(made).execute("SELECT codebase_format, build_format FROM c_stats WHERE cid = ?", (model.number_of(company),)).fetchone()
        made = build_published(folder, path)
        self.assertEqual(usual(made, "amazon"), ("inherited-project", None))
        self.assertEqual(usual(made, "meta"), (None, None), "4 rounds is a thin record")
        run = subprocess.run([sys.executable, str(ROOT / "jobs/verify/formats.py"), "--db", str(made)], capture_output=True, text=True)
        self.assertEqual(run.returncode, 0, run.stdout)
        old = self.tmp / "codebase-old"
        old.mkdir()
        (old / "dist").symlink_to(self.dist)
        before = sqlite3.connect(shutil.copy(path, old / "evidence.db"))      # an evidence file made before the table
        before.execute("DROP TABLE e_round_codebase")
        before.commit()
        before.close()
        self.assertEqual(usual(build_published(old, old / "evidence.db"), "amazon"), (None, None))


class Former(Fixture):
    def test_this_catalog_gives_89_former_ids_and_each_resolves_to_a_kept_question(self):
        rows = model.former_rows(ROOT)
        self.assertEqual(len(rows), 89)
        folders = {p.parent.name for p in (ROOT / "catalog/questions").rglob("question.yaml")}
        self.assertTrue(all(kept in folders and old not in folders for old, kept in rows))

    def test_the_published_table_holds_the_rows_whose_kept_question_is_in_the_build(self):
        published, _ = self.made("former")
        db = sqlite3.connect(published)
        ids = {r[0] for r in db.execute("SELECT id FROM question")}
        want = [(o, k) for o, k in model.former_rows(ROOT) if k in ids]
        self.assertEqual(sorted(db.execute("SELECT old_id, qid FROM question_former")), sorted(want))


class CompanyFormer(Fixture):
    def test_this_catalog_folds_ten_companies_into_the_one_listed_each_time(self):
        import yaml
        rows = model.company_former_rows(ROOT)
        listed = {c["id"] for c in yaml.safe_load((ROOT / "catalog/companies.yaml").read_text())}
        self.assertEqual(len(rows), 10)
        self.assertTrue(all(kept in listed and old not in listed for old, kept in rows))

    def test_an_old_id_that_is_still_listed_or_on_two_companies_stops_the_build(self):
        for name, text, message in (("listed", "- {id: a, name: A, formerIds: [b]}\n- {id: b, name: B}\n", "still companies"),
                                    ("twice", "- {id: a, name: A, formerIds: [x]}\n- {id: b, name: B, formerIds: [x]}\n", "is on a and on b")):
            root = self.tmp / f"cf-{name}"
            (root / "catalog").mkdir(parents=True)
            (root / "catalog/companies.yaml").write_text(text)
            with self.assertRaisesRegex(SystemExit, message):
                model.company_former_rows(root)

    def test_reports_and_tags_on_an_old_company_id_count_under_the_kept_one_once(self):
        taxonomy = model.taxonomy_from_topics(self.dist)
        companies = [{"id": "google", "name": "Google"}, {"id": "meta", "name": "Meta"}]
        evidence_db = self.tmp / "e-company-former.db"
        db = sqlite3.connect(evidence_db)
        db.executescript((ROOT / "formats/evidence.sql").read_text())
        db.execute("INSERT INTO e_report VALUES (?, 'google', 'swe', 'mid', 0, '2026-10', 'offer')", ("a" * 32,))
        db.execute("INSERT INTO e_report VALUES (?, 'old-google', 'swe', 'mid', 0, '2026-10', 'offer')", ("b" * 32,))
        for key in ("a" * 32, "b" * 32):
            db.execute("INSERT INTO e_sighting VALUES (?, NULL, 'two-sum', 'dsa', '2026-10', 0)", (key,))
        db.execute("INSERT INTO e_tag VALUES ('old-google', 'hld-url-shortener', '6mo', 'low')")
        db.execute("INSERT INTO e_tag VALUES ('google', 'hld-url-shortener', '30d', 'medium')")
        db.commit()
        shape = sqlite3.connect(":memory:")
        shape.executescript((ROOT / "formats/catalog.sql").read_text())
        rid = {i: model.number_of(i) for i in QUESTIONS}
        cid = {c["id"]: model.number_of(c["id"]) for c in companies}
        import collections
        stats = collections.Counter()
        model.evidence_rows(shape, evidence_db, rid, cid, companies, taxonomy, NOW, stats, None, None, {"old-google": "google"})
        self.assertEqual(shape.execute("SELECT n_all FROM qc WHERE rid = ? AND cid = ?", (rid["two-sum"], cid["google"])).fetchone()[0], 2)
        self.assertEqual(shape.execute("SELECT tag, tag_window, tag_band FROM qc WHERE rid = ? AND cid = ?", (rid["hld-url-shortener"], cid["google"])).fetchone(), (1, "30d", "medium"))
        self.assertEqual(shape.execute("SELECT count(*) FROM qc").fetchone()[0], 2)
        self.assertEqual(stats["sightings left out: an id is not in the catalog"], 0)


class Pointer(unittest.TestCase):
    seed = base64.b64encode(bytes(range(32))).decode()
    payload = {"schema": 1, "seq": 7, "data": "2026-11-07T00:00:00Z", "expires": "2026-11-21T00:00:00Z", "shards": {}}

    def keys(self):
        return {"test": pointer.public_of(self.seed)}

    def test_the_signature_verifies(self):
        signed = pointer.sign(self.payload, "test", self.seed)
        self.assertTrue(pointer.verify(signed, self.keys()))
        self.assertEqual(json.loads(signed["payload"]), self.payload)

    def test_the_other_implementation_agrees(self):
        """formats.py checks signatures with its own RFC 8032 code, so a bug in either shows here."""
        signed = pointer.sign(self.payload, "test", self.seed)
        message = ("opengrind-latest-v1\n" + signed["payload"]).encode()
        self.assertTrue(formats.ed25519_ok(base64.b64decode(self.keys()["test"]), message, base64.b64decode(signed["sig"])))

    def test_one_changed_byte_fails(self):
        signed = pointer.sign(self.payload, "test", self.seed)
        for bad in (dict(signed, payload=signed["payload"].replace('"seq":7', '"seq":8')), dict(signed, payload=signed["payload"] + " "),
                    dict(signed, sig=signed["sig"][:-3] + ("A" if signed["sig"][-3] != "A" else "B") + "=="), dict(signed, key="other")):
            self.assertFalse(pointer.verify(bad, self.keys()))

    def test_the_same_payload_gives_the_same_bytes(self):
        a, b = pointer.sign(self.payload, "test", self.seed), pointer.sign(dict(reversed(list(self.payload.items()))), "test", self.seed)
        self.assertEqual(pointer.pointer_bytes(a), pointer.pointer_bytes(b))

    def test_the_real_public_keys_belong_to_the_repo(self):
        keys = json.loads((ROOT / "formats/server.json").read_text())
        self.assertEqual(set(keys["pointerKeys"]), {"pub-1", "rescue-1"})
        self.assertEqual(keys["rescueKey"], "rescue-1")


class Lease(unittest.TestCase):
    def setUp(self):
        self.dir = tempfile.mkdtemp()
        self.now = datetime(2026, 11, 7, 12, 0, tzinfo=timezone.utc)
        self.db = os.path.join(self.dir, "lease.db")

    def tearDown(self):
        shutil.rmtree(self.dir, ignore_errors=True)

    def run_of(self, name, kind="daily"):
        return leases.Lease(leases.SqliteBackend(self.db), name, f"run-{name}", kind, clock=lambda: self.now)

    def test_a_second_run_is_refused_while_a_live_lease_holds(self):
        first, second = self.run_of("a"), self.run_of("b")
        self.assertTrue(first.acquire())
        self.assertFalse(second.acquire())
        self.now += timedelta(seconds=leases.TTL - 1)
        self.assertFalse(second.acquire())  # still live

    def test_the_body_follows_the_schema(self):
        import jsonschema
        first = self.run_of("a")
        first.acquire()
        schema = json.loads((ROOT / "formats/lease.schema.json").read_text())
        jsonschema.validate(first.current(), schema)

    def test_an_expired_lease_is_taken_over_after_the_skew_and_the_old_holder_cannot_renew(self):
        first, second = self.run_of("a"), self.run_of("b")
        first.acquire()
        self.now += timedelta(seconds=leases.TTL + 10)
        self.assertFalse(second.acquire())  # expired, but not yet past the skew
        self.now += timedelta(seconds=leases.SKEW)
        self.assertTrue(second.acquire())
        with self.assertRaises(leases.Held):
            first.renew()

    def test_renewing_keeps_it(self):
        first, second = self.run_of("a"), self.run_of("b")
        first.acquire()
        for _ in range(4):
            self.now += timedelta(seconds=leases.RENEW)
            first.renew()
        self.assertFalse(second.acquire())

    def test_release_expires_it_without_deleting_it(self):
        first, second = self.run_of("a"), self.run_of("b")
        first.acquire()
        first.release()
        self.assertIsNotNone(first.current())
        self.assertTrue(second.acquire())  # released, so no waiting
        first.release()  # a late release by the old holder changes nothing
        self.assertEqual(second.current()["holder"], "b")
        with self.assertRaises(leases.Held):
            first.renew()


class Evidence(Fixture):
    def test_a_packed_file_opens_only_with_its_key_and_name(self):
        key = base64.b64encode(bytes(32)).decode()
        db = make_evidence(self.tmp / "e.db")
        folder = self.tmp / "packed"
        folder.mkdir(exist_ok=True)
        path = evidence.pack(db, folder, "evidence-2026-11-07.db.xz.enc", key)
        self.assertEqual(evidence.newest(folder), path)
        out = evidence.unpack(path, key, self.tmp / "opened.db")
        self.assertEqual(Path(out).read_bytes(), Path(db).read_bytes())
        with self.assertRaises(Exception):
            evidence.unpack(path, base64.b64encode(bytes([1]) * 32).decode(), self.tmp / "x.db")
        renamed = folder / "evidence-2026-11-08.db.xz.enc"
        renamed.write_bytes(path.read_bytes())
        with self.assertRaises(Exception):
            evidence.unpack(renamed, key, self.tmp / "y.db")
        flipped = bytearray(path.read_bytes())
        flipped[20] ^= 1
        path.write_bytes(bytes(flipped))
        with self.assertRaises(Exception):
            evidence.unpack(path, key, self.tmp / "z.db")


class Nothing(BaseHTTPRequestHandler):
    """A files host with nothing on it yet: every GET is a 404."""

    def do_GET(self):
        self.send_response(404)
        self.end_headers()

    def log_message(self, *args):
        pass


class DryRun(Fixture):
    def setUp(self):
        self.server = ThreadingHTTPServer(("127.0.0.1", 0), Nothing)
        threading.Thread(target=self.server.serve_forever, daemon=True).start()

    def tearDown(self):
        self.server.shutdown()
        self.server.server_close()

    def test_a_dry_run_builds_and_passes_the_gates_without_a_network_key(self):
        folder = self.tmp / "dry"
        folder.mkdir()
        key = base64.b64encode(bytes(32)).decode()
        packed = folder / "packed"
        packed.mkdir()
        evidence.pack(make_evidence(folder / "e.db"), packed, "evidence-2026-11-07.db.xz.enc", key)
        env = {**os.environ, "OPENGRIND_CATALOG_DIR": str(self.dist), "OPENGRIND_EVIDENCE_DIR": str(packed), "OPENGRIND_EVIDENCE_KEY": key, "OPENGRIND_WORK": str(folder / "work"),
               "OPENGRIND_NOW": "2026-11-07T12:00:00+00:00", "OPENGRIND_COMMIT": "a" * 40, "OPENGRIND_TESTING": "1", "OPENGRIND_FILES_BASE": f"http://127.0.0.1:{self.server.server_port}"}
        for name in ("OPENGRIND_SIGNING_KEY", "OPENGRIND_SIGNING_KEYCHAIN", "OPENGRIND_CF_TOKEN", "OPENGRIND_ENV_FILE"):
            env.pop(name, None)
        run = subprocess.run([sys.executable, str(HERE / "publish.py"), "--dry-run"], capture_output=True, text=True, env=env, timeout=300)
        self.assertEqual(run.returncode, 0, run.stdout + run.stderr)
        self.assertIn("first publish", run.stdout)
        self.assertIn("gate 4 passed", run.stdout)
        self.assertIn("would publish seq 1 with 69 shards", run.stdout)  # core, 64 content, evidence, lists, loops, feed


class FakeHost:
    """The files host: what the last deploy left, served back as the live site would."""

    def __init__(self):
        self.files, self.deploys, self.stale, self.history = {}, 0, None, []

    def fetch(self, url, tries=3):
        path = url.removeprefix("http://fake")
        if self.stale is not None and path.endswith("latest.json"):
            return self.stale
        return self.files.get(path)

    def status(self, url):
        return 200 if url.removeprefix("http://fake") in self.files else 404


class FakeD1:
    def __init__(self, path):
        self.db = sqlite3.connect(path)

    def run(self, sql, params=()):
        return [list(r) for r in self.db.execute(sql, tuple(params))], 0


class FakeCloud:
    host, lease_db, lease_exists, fail_after, community = None, None, True, False, None

    def d1_find(self, name):
        assert name == json.loads((ROOT / "formats/publisher.json").read_text())["community"]["database"]
        return FakeD1(FakeCloud.community) if FakeCloud.community else None

    def __init__(self, account, token):
        pass

    def subdomain(self):
        return "fake"

    def d1_backend(self, name, create=False):
        if not create and not os.path.exists(FakeCloud.lease_db) and not FakeCloud.lease_exists:
            raise cloud.CloudError("the lease database doesn't exist")
        return leases.SqliteBackend(FakeCloud.lease_db)

    def deploy(self, worker, files, headers_text, say=print):
        new = {}
        for path, f in files.items():
            source = f["source"]
            data = source if isinstance(source, bytes) else FakeCloud.host.fetch(source) if isinstance(source, str) else source() if callable(source) else source.read_bytes()
            self_check = model.file_hash(data) == f["hash"] and len(data) == f["size"]
            assert self_check, f"{path}: the manifest says a hash or size the bytes don't have"
            new[path] = data
        FakeCloud.host.files, FakeCloud.host.stale = new, None if FakeCloud.host.stale is None else FakeCloud.host.stale
        FakeCloud.host.deploys += 1
        FakeCloud.host.history.append(new)
        if FakeCloud.fail_after:
            raise cloud.AfterLive("the address call failed")


class EndToEnd(Fixture):
    """The whole run, against a files host and a lease database that live in memory."""
    seed = base64.b64encode(bytes(range(32))).decode()
    key = base64.b64encode(bytes(32)).decode()

    def setUp(self):
        import publish
        from unittest import mock
        self.publish = publish
        self.folder = Path(tempfile.mkdtemp(dir=self.tmp))
        self.evidence = self.folder / "evidence"
        self.evidence.mkdir()
        server = json.loads((ROOT / "formats/server.json").read_text())
        server["pointerKeys"] = {"test": pointer.public_of(self.seed), **server["pointerKeys"]}
        (self.folder / "server.json").write_text(json.dumps(server))
        FakeCloud.host, FakeCloud.lease_db, FakeCloud.lease_exists, FakeCloud.fail_after, FakeCloud.community = FakeHost(), str(self.folder / "lease.db"), True, False, None
        self.host = FakeCloud.host
        env = {"OPENGRIND_CF_ACCOUNT": "a", "OPENGRIND_CF_TOKEN": "t", "OPENGRIND_FILES_BASE": "http://fake", "OPENGRIND_CATALOG_DIR": str(self.dist),
               "OPENGRIND_EVIDENCE_DIR": str(self.evidence), "OPENGRIND_EVIDENCE_KEY": self.key, "OPENGRIND_WORK": str(self.folder / "work"),
               "OPENGRIND_NOW": "2026-11-07T12:00:00+00:00", "OPENGRIND_COMMIT": "b" * 40, "OPENGRIND_SIGNING_KEY": self.seed, "OPENGRIND_KEY_ID": "test",
               "OPENGRIND_SERVER_JSON": str(self.folder / "server.json"), "OPENGRIND_TESTING": "1", "OPENGRIND_NO_COMMUNITY": "1",
               "OPENGRIND_MODELS_JSON": str(self.folder / "models.json")}
        self.model_parts = self.make_models()
        patches = [mock.patch.dict(os.environ, env), mock.patch.object(publish.cloud, "Cloud", FakeCloud), mock.patch.object(publish.cloud, "fetch", self.host.fetch),
                   mock.patch.object(publish.cloud, "status", self.host.status),
                   mock.patch.object(publish, "check_pointer"), mock.patch("time.sleep")]
        for patch in patches:
            patch.start()
            self.addCleanup(patch.stop)

    def make_models(self):
        """A speech model file of 100 bytes in two parts of 64 and 36, as formats/models.json would list it, with its parts in the Publisher's cache."""
        import models
        data = bytes(range(100))
        cache = self.folder / "work" / "models"
        cache.mkdir(parents=True)
        parts = [data[:64], data[64:]]
        for part in parts:
            (cache / model.file_hash(part)).write_bytes(part)
        entry = {"set": "t", "name": "a.bin", "size": 100, "sha256": hashlib.sha256(data).hexdigest(), "upstream": "http://upstream.invalid/a.bin",
                 "parts": [{"h": model.file_hash(p), "bytes": len(p)} for p in parts]}
        (self.folder / "models.json").write_text(json.dumps({"partBytes": 64, "files": [entry]}))
        self.assertEqual(models.problems(json.loads((self.folder / "models.json").read_text())), [])
        return [f"/m/{model.file_hash(p)}" for p in parts]

    def evidence_file(self, day, **kw):
        evidence.pack(make_evidence(self.folder / f"e{day}.db", **kw), self.evidence, f"evidence-2026-11-{day:02d}.db.xz.enc", self.key)

    def run_once(self, kind="hourly", accept=(), rescue_seq=None, setup=False, rollback=False, dry_run=False, models=False):
        import argparse
        return self.publish.run(argparse.Namespace(kind=kind, dry_run=dry_run, accept=list(accept), rescue_seq=rescue_seq, setup=setup, bundle=None, rollback=rollback, models=models))

    def live(self):
        pointer_file = json.loads(self.host.files["/v1/latest.json"])
        self.assertTrue(pointer.verify(pointer_file, {"test": pointer.public_of(self.seed)}))
        return json.loads(pointer_file["payload"])

    def test_first_publish_then_a_delta_then_nothing(self):
        self.evidence_file(1, tags=2)
        self.assertEqual(self.run_once("weekly"), 0)
        first = self.live()
        self.assertEqual((first["seq"], first["commit"], first["schema"]), (1, "b" * 40, 1))
        self.assertEqual(len(first["shards"]), 69)  # core, 64 content, evidence, lists, loops, feed
        self.assertNotIn("evidence-delta", first["shards"])
        self.assertEqual(sum(1 for p in self.host.files if p.startswith("/t/")), 1)  # the three fixture questions share one tests file
        self.evidence_file(2, tags=3)  # a new tag arrives
        self.assertEqual(self.run_once("hourly"), 0)
        second = self.live()
        self.assertEqual(second["seq"], 2)
        self.assertEqual(second["shards"]["evidence"], first["shards"]["evidence"])  # the full shard stays
        self.assertEqual(second["shards"]["evidence-delta"]["base"], first["shards"]["evidence"]["h"])
        self.assertIn(f"/s/{first['shards']['evidence']['h']}", self.host.files)  # and so do the files the last version named
        deploys = self.host.deploys
        self.assertEqual(self.run_once("hourly"), 0)  # nothing changed
        self.assertEqual((self.host.deploys, self.live()["seq"]), (deploys, 2))
        self.assertEqual(self.run_once("weekly"), 0)  # a weekly run starts a new full file
        third = self.live()
        self.assertNotIn("evidence-delta", third["shards"])
        self.assertEqual(third["seq"], 3)

    def test_new_files_are_up_before_a_pointer_names_them(self):
        from unittest import mock
        self.evidence_file(1, tags=2)
        self.assertEqual(self.run_once("weekly"), 0)
        self.assertEqual(self.host.deploys, 1)  # a first publish has no reader yet, so it goes up at once
        self.evidence_file(2, tags=3)
        with mock.patch("time.sleep") as slept:
            self.assertEqual(self.run_once("hourly"), 0)
        self.assertIn(mock.call(self.publish.SPREAD_SECONDS), slept.mock_calls)
        first, ahead, last = self.host.history
        named = {f"/s/{e['h']}" for e in self.live()["shards"].values()}
        self.assertEqual(ahead["/v1/latest.json"], first["/v1/latest.json"])  # the old pointer, with the new files beside it
        self.assertLess(named - set(first), named)
        self.assertTrue(named - set(first))
        self.assertLessEqual(named, set(ahead))
        self.assertEqual({p: b for p, b in ahead.items() if p != "/v1/latest.json"}, {p: b for p, b in last.items() if p != "/v1/latest.json"})

    def test_speech_model_parts_are_served_kept_and_put_back(self):
        self.evidence_file(1, tags=2)
        self.assertEqual(self.run_once("weekly"), 0)
        for path in self.model_parts:
            self.assertIn(path, self.host.files)
        self.assertEqual(self.host.files[self.model_parts[0]] + self.host.files[self.model_parts[1]], bytes(range(100)))
        deploys = self.host.deploys
        self.assertEqual(self.run_once("hourly"), 0)  # nothing changed, every part is served
        self.assertEqual(self.host.deploys, deploys)
        del self.host.files[self.model_parts[1]]  # the host lost a part
        self.assertEqual(self.run_once("hourly"), 0)
        self.assertEqual(self.host.deploys, deploys + 1)
        self.assertIn(self.model_parts[1], self.host.files)

    def test_an_hourly_run_on_the_inputs_of_the_live_version_builds_nothing(self):
        from unittest import mock
        dist = self.folder / "dist-with-manifest"
        shutil.copytree(self.dist, dist)
        (dist / "manifest.json").write_text('{"version": "a"}')
        os.environ["OPENGRIND_CATALOG_DIR"] = str(dist)
        self.evidence_file(1, tags=2)
        self.assertEqual(self.run_once("weekly"), 0)
        self.assertEqual(self.run_once("hourly"), 0)  # built: a weekly run's inputs are never taken as an hourly one's
        built = mock.patch.object(self.publish, "inputs", wraps=self.publish.inputs)
        with built as inputs:
            self.assertEqual(self.run_once("hourly"), 0)
            self.assertEqual(inputs.call_count, 0)
            self.assertEqual(self.run_once("daily"), 0)  # a daily run always builds
            self.assertEqual(inputs.call_count, 1)
            self.evidence_file(2, tags=3)  # a new evidence file
            deploys = self.host.deploys
            self.assertEqual(self.run_once("hourly"), 0)
            self.assertEqual((inputs.call_count, self.host.deploys, self.live()["seq"]), (2, deploys + 2, 2))  # the new files, then the pointer
            self.assertEqual(self.run_once("hourly"), 0)  # recorded after the publish
            self.assertEqual(inputs.call_count, 2)
            (dist / "manifest.json").write_text('{"version": "b"}')  # another catalog
            self.assertEqual(self.run_once("hourly"), 0)
            self.assertEqual(inputs.call_count, 3)
            del self.host.files[self.model_parts[1]]  # the host lost a part
            self.assertEqual(self.run_once("hourly"), 0)
            self.assertEqual((inputs.call_count, self.host.deploys), (4, deploys + 3))
            os.environ["OPENGRIND_NOW"] = "2026-11-08T12:00:00+00:00"  # a new day
            self.assertEqual(self.run_once("hourly"), 0)
            self.assertEqual(inputs.call_count, 5)
            os.environ["OPENGRIND_CATALOG_DIR"] = str(self.dist)  # a catalog with no manifest can't be compared
            self.assertEqual(self.run_once("hourly"), 0)
            self.assertEqual(self.run_once("hourly"), 0)
            self.assertEqual(inputs.call_count, 7)

    def test_models_deploys_the_live_version_again_with_the_parts_and_nothing_else_changed(self):
        self.evidence_file(1, tags=2)
        self.assertEqual(self.run_once("weekly"), 0)
        pointer_before = self.host.files["/v1/latest.json"]
        for path in self.model_parts:
            del self.host.files[path]
        self.assertEqual(self.run_once("manual", models=True), 0)
        self.assertEqual(self.host.files["/v1/latest.json"], pointer_before)
        self.assertEqual(self.live()["seq"], 1)
        for path in self.model_parts:
            self.assertIn(path, self.host.files)

    def test_a_part_that_is_nowhere_is_built_again_from_its_upstream_and_checked(self):
        import models
        from unittest import mock
        manifest = json.loads((self.folder / "models.json").read_text())
        entry = manifest["files"][0]
        folder = self.folder / "empty"
        folder.mkdir()
        part = entry["parts"][1]
        read = models.part_source(manifest, entry, part, folder, "http://fake", self.host.fetch)
        with mock.patch.object(models, "build_one", lambda e, size, f: [(f / part["h"]).write_bytes(bytes(range(100))[64:])]):
            self.assertEqual(read(), bytes(range(100))[64:])

    def test_a_run_whose_counts_fall_30_percent_changes_nothing(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        before = dict(self.host.files)
        self.evidence_file(2, tags=2, drop=0.3)
        with self.assertRaisesRegex(gates.Stop, "rows down"):
            self.run_once("daily")
        self.assertEqual(self.host.files, before)

    def test_a_run_is_refused_while_a_live_lease_holds(self):
        self.evidence_file(1, tags=2)
        other = leases.Lease(leases.SqliteBackend(FakeCloud.lease_db), "someone else", "their-run", "daily")
        self.assertTrue(other.acquire())
        self.assertEqual(self.run_once("hourly"), 0)
        self.assertEqual((self.host.files, self.host.deploys), ({}, 0))
        other.release()
        self.run_once("hourly")
        self.assertEqual(self.host.deploys, 1)
        self.assertEqual(leases.Lease(leases.SqliteBackend(FakeCloud.lease_db), "x", "y", "daily").current()["holder"], "publisher")  # released, never deleted

    def test_a_bad_read_back_goes_to_the_last_good_files_under_a_higher_seq(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        good = self.live()
        self.evidence_file(2, tags=3)
        self.host.stale = self.host.files["/v1/latest.json"]  # the edge keeps serving the old pointer
        self.assertEqual(self.run_once("hourly"), 2)
        self.host.stale = None
        back = self.live()
        self.assertEqual(back["seq"], 3)  # the failed publish was 2
        self.assertEqual(back["shards"], good["shards"])
        self.assertTrue(all(f"/s/{e['h']}" in self.host.files for e in back["shards"].values()))

    def lease_state(self, name):
        return leases.Lease(leases.SqliteBackend(FakeCloud.lease_db), "x", "y", "daily").recall(name)

    def test_a_malformed_live_pointer_is_a_stop_not_a_traceback(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        for junk in (b"<html>error</html>", b"{}", b'{"payload": "[]", "key": "test", "sig": "x"}'):
            self.host.files["/v1/latest.json"] = junk
            with self.assertRaisesRegex(gates.Stop, "malformed or doesn't verify"):
                self.run_once("hourly")

    def test_a_missing_live_pointer_after_a_publish_is_refused(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        self.host.files = {}  # a 404 from the host
        with self.assertRaisesRegex(gates.Stop, "seq 1 was published before"):
            self.run_once("hourly")
        self.assertEqual(self.host.files, {})
        self.run_once("hourly", accept=["missing"])
        self.assertEqual(self.live()["seq"], 2)  # above every floor, not back at 1

    def test_the_rescue_key_publishes_an_explicit_seq(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        self.run_once("weekly", accept=[])  # nothing changed
        self.evidence_file(2, tags=3)
        self.run_once("hourly")
        self.assertEqual(self.live()["seq"], 2)
        with self.assertRaisesRegex(gates.Stop, "rescue key"):  # the ordinary key can't
            self.run_once("manual", rescue_seq=1)
        server = json.loads((self.folder / "server.json").read_text())
        (self.folder / "server.json").write_text(json.dumps(server | {"rescueKey": "test"}))
        with unittest.mock.patch.dict(os.environ, {"OPENGRIND_KEY_ID": "test"}):
            self.run_once("manual", rescue_seq=1)
        self.assertEqual(self.live()["seq"], 1)
        self.assertEqual(self.lease_state("last_seq"), "1")
        self.evidence_file(3, tags=3, reports=44)
        self.run_once("hourly")  # an ordinary run goes on from the new floor
        self.assertEqual(self.live()["seq"], 2)

    def test_with_no_evidence_file_a_real_run_still_stops_on_lost_tags(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        before = dict(self.host.files)
        with unittest.mock.patch.dict(os.environ):
            for name in ("OPENGRIND_EVIDENCE_DIR", "OPENGRIND_EVIDENCE_KEY"):
                os.environ.pop(name)
            with self.assertRaisesRegex(gates.Stop, "tag rows would disappear"):
                self.run_once("manual")
        self.assertEqual(self.host.files, before)

    def test_with_no_evidence_file_and_no_signing_key_a_dry_run_finishes_and_says_what_it_left_out(self):
        import contextlib, io
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        before, deploys = dict(self.host.files), self.host.deploys
        said = io.StringIO()
        with unittest.mock.patch.dict(os.environ), contextlib.redirect_stdout(said):
            for name in ("OPENGRIND_EVIDENCE_DIR", "OPENGRIND_EVIDENCE_KEY", "OPENGRIND_SIGNING_KEY"):
                os.environ.pop(name)
            self.assertEqual(self.run_once("manual", dry_run=True), 0)
        out = said.getvalue()
        self.assertEqual(sum("were not enforced" in line for line in out.splitlines()), 1, out)
        self.assertIn("tag rows would disappear", out)
        self.assertNotIn("ACCEPTED by --accept", out)
        self.assertIn("unsigned (no key set)", out)
        self.assertEqual((self.host.files, self.host.deploys), (before, deploys))

    def test_a_dry_run_with_the_evidence_file_keeps_the_tag_gate(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        self.evidence_file(2, tags=1)
        with self.assertRaisesRegex(gates.Stop, "tag rows would disappear"):
            self.run_once("manual", dry_run=True)

    def test_accept_is_logged_and_kept(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        self.evidence_file(2, tags=2, drop=0.3)
        self.run_once("daily", accept=["counts"])
        kept = json.loads(self.lease_state("last_accept"))
        self.assertTrue(any("rows down" in what for what in kept["what"]), kept)

    def test_the_decrypted_evidence_is_not_kept(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        self.assertFalse((self.folder / "work" / "evidence.db").exists())

    def test_a_missing_lease_database_is_not_made_by_a_run(self):
        self.evidence_file(1, tags=2)
        FakeCloud.lease_exists = False
        with self.assertRaisesRegex(cloud.CloudError, "lease database"):
            self.run_once("weekly")
        self.assertEqual(self.host.deploys, 0)
        self.run_once("weekly", setup=True)  # --setup makes it
        FakeCloud.lease_exists = True
        self.run_once("weekly")
        self.assertEqual(self.host.deploys, 1)

    def test_a_failure_after_the_version_is_live_is_still_read_back(self):
        self.evidence_file(1, tags=2)
        FakeCloud.fail_after = True
        self.assertEqual(self.run_once("weekly"), 0)  # smoke ran and passed
        self.assertEqual(self.lease_state("last_seq"), "1")

    def test_overrides_are_for_tests_only(self):
        env = {"OPENGRIND_FILES_BASE": "http://elsewhere", "OPENGRIND_NOW": "2001-01-01T00:00:00+00:00", "OPENGRIND_COMMIT": "c" * 40}
        real = self.publish.Settings(env, True)
        hosts = json.loads((ROOT / "formats/publisher.json").read_text())["hosts"]
        self.assertEqual(real.files_base, hosts["files"])
        self.assertGreater(real.now.year, 2020)
        self.assertNotEqual(self.publish.commit_of(real), "c" * 40)
        testing = self.publish.Settings(env | {"OPENGRIND_TESTING": "1"}, True)
        self.assertEqual((testing.files_base, testing.now.year), ("http://elsewhere", 2001))

    # --- the plan's address ---------------------------------------------------------------------------------

    def with_plan(self, base="https://plan.example.test"):
        from unittest import mock
        patch = mock.patch.dict(os.environ, {"OPENGRIND_PLAN_BASE": base})
        patch.start()
        self.addCleanup(patch.stop)

    def test_with_no_plan_address_the_pointer_has_no_plan_base(self):
        self.evidence_file(1, tags=2)
        self.assertEqual(self.run_once("weekly"), 0)
        self.assertNotIn("planBase", self.live())

    def test_a_plan_address_is_published_and_counts_as_a_change(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        deploys = self.host.deploys
        self.with_plan()
        self.assertEqual(self.run_once("hourly"), 0)  # no shard changed, but the address did
        live = self.live()
        self.assertEqual((live["seq"], live["planBase"]), (2, "https://plan.example.test"))
        self.assertEqual(self.host.deploys, deploys + 1)
        self.assertEqual(self.run_once("hourly"), 0)  # and now nothing did
        self.assertEqual((self.host.deploys, self.live()["seq"]), (deploys + 1, 2))

    def test_a_rollback_keeps_todays_plan_address(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")  # no plan yet
        first = self.live()
        self.with_plan()
        self.evidence_file(2, tags=3)
        self.run_once("hourly")
        self.assertEqual(self.run_once(rollback=True), 0)
        back = self.live()
        self.assertEqual((back["shards"], back["planBase"]), (first["shards"], "https://plan.example.test"))

    def test_the_plan_address_is_a_test_override_and_must_match_the_schemas_pattern(self):
        env = {"OPENGRIND_PLAN_BASE": "https://elsewhere.test"}
        hosts = json.loads((ROOT / "formats/publisher.json").read_text())["hosts"]
        self.assertEqual(self.publish.Settings(env, True).plan_base, hosts.get("plan"))  # a real run takes publisher.json's
        self.assertEqual(self.publish.Settings(env | {"OPENGRIND_TESTING": "1"}, True).plan_base, "https://elsewhere.test")
        self.assertEqual(self.publish.Settings({"OPENGRIND_PLAN_BASE": "https://plan.example.test/v2", "OPENGRIND_TESTING": "1"}, True).plan_base,
                         "https://plan.example.test/v2")
        for bad in ["http://plan.test", "https://plan.test/", "https://Plan.Test", "https://plan.test:8443", "https://plan.test/a b", "https://"]:
            with self.subTest(bad=bad), self.assertRaisesRegex(SystemExit, "pattern"):
                self.publish.Settings({"OPENGRIND_PLAN_BASE": bad, "OPENGRIND_TESTING": "1"}, True)

    def test_a_failed_smoke_test_goes_back_without_reopening_a_plan_taken_out(self):
        self.with_plan()
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        self.assertEqual(self.live()["planBase"], "https://plan.example.test")
        os.environ.pop("OPENGRIND_PLAN_BASE")  # hosts.plan taken out
        self.evidence_file(2, tags=3)
        self.host.stale = self.host.files["/v1/latest.json"]  # the edge keeps serving the old pointer: smoke fails
        self.assertEqual(self.run_once("hourly"), 2)
        self.host.stale = None
        back = self.live()
        self.assertEqual(back["seq"], 3)
        self.assertNotIn("planBase", back, "the old pointer's address is not signed again")

    # --- the earlier version and the daily smoke test ----------------------------------------------------------

    def smoke_check(self, questions=50, tests=10):
        import random, smoke
        keys = {"test": pointer.public_of(self.seed), **json.loads((ROOT / "formats/server.json").read_text())["pointerKeys"]}
        with tempfile.TemporaryDirectory(dir=self.tmp) as tmp:
            return smoke.check("http://fake", 1, keys, tmp, questions, tests, random.Random(1), datetime(2026, 11, 7, 13, tzinfo=timezone.utc))

    def test_rollback_puts_the_earlier_version_back_under_a_higher_seq(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        first = self.live()
        self.evidence_file(2, tags=3)
        self.run_once("hourly")
        self.assertEqual(self.live()["seq"], 2)
        self.assertEqual(self.run_once(rollback=True), 0)
        back = self.live()
        self.assertEqual(back["seq"], 3)
        self.assertEqual(back["shards"], first["shards"])
        self.assertTrue(all(f"/s/{e['h']}" in self.host.files for e in back["shards"].values()))
        self.assertEqual(self.lease_state("last_seq"), "3")
        deploys = self.host.deploys
        self.assertEqual(self.run_once(rollback=True), 0)  # already there: nothing more
        self.assertEqual(self.host.deploys, deploys)

    def test_rollback_with_no_earlier_version_stops_and_changes_nothing(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        before = dict(self.host.files)
        with self.assertRaisesRegex(gates.Stop, "nothing to go back to"):
            self.run_once(rollback=True)
        self.assertEqual(self.host.files, before)

    def test_rollback_stops_when_the_earlier_version_is_damaged_too(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        first = self.live()
        self.evidence_file(2, tags=3)
        self.run_once("hourly")
        del self.host.files[f"/s/{first['shards']['core']['h']}"]
        before = dict(self.host.files)
        with self.assertRaises(gates.Stop):
            self.run_once(rollback=True)
        self.assertEqual(self.host.files, before)

    def test_rollback_is_not_a_dry_run_or_a_rescue(self):
        with self.assertRaisesRegex(gates.Stop, "real run of its own"):
            self.publish.run(__import__("argparse").Namespace(kind="manual", dry_run=True, accept=[], rescue_seq=None, setup=False, rollback=True, models=False))

    def test_smoke_passes_on_a_good_publish(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        got = self.smoke_check()
        self.assertRegex(got, r"\d+ questions, \d+ opened, 1 test files checked")
        self.assertIn("69 shards match their hashes", got)

    def test_smoke_finds_a_damaged_shard_a_missing_test_file_and_a_bad_signature(self):
        import smoke
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        good = dict(self.host.files)
        shard = f"/s/{self.live()['shards']['core']['h']}"
        self.host.files[shard] = good[shard][:-1] + bytes([good[shard][-1] ^ 1])
        with self.assertRaisesRegex(smoke.Broken, "core doesn't match its hash"):
            self.smoke_check()
        self.host.files = dict(good)
        tests = next(p for p in good if p.startswith("/t/"))
        del self.host.files[tests]
        with self.assertRaisesRegex(smoke.Broken, "tests of question .* missing"):
            self.smoke_check()
        self.host.files = dict(good)
        forged = pointer.sign(self.live(), "test", base64.b64encode(bytes([9]) * 32).decode())
        self.host.files["/v1/latest.json"] = pointer.pointer_bytes(forged)
        with self.assertRaisesRegex(smoke.Broken, "signature"):
            self.smoke_check()
        self.host.files = dict(good)
        del self.host.files["/v1/latest.json"]
        with self.assertRaisesRegex(smoke.Broken, "no pointer"):
            self.smoke_check()

    def test_smoke_exit_codes_and_the_rollback_it_asks_for(self):
        import smoke
        from unittest import mock
        def run(check, rolled=0, *argv):
            with mock.patch.object(smoke, "check", side_effect=check), mock.patch.object(smoke.subprocess, "run", return_value=mock.Mock(returncode=rolled)) as sub, \
                 mock.patch.object(sys, "argv", ["smoke", *argv]):
                return smoke.main(), sub.call_count
        broken = smoke.Broken("shard core doesn't match its hash")
        self.assertEqual(run(["seq 1: fine"]), (0, 0))
        self.assertEqual(run([broken, broken]), (2, 0))                                          # broken twice, no rollback asked for
        self.assertEqual(run([broken, "seq 1: fine"], 0, "--rollback"), (0, 0))                  # one bad look is not believed
        self.assertEqual(run([broken, broken, "seq 3: fine"], 0, "--rollback"), (1, 1))          # broken twice: rolled back, and fine again
        self.assertEqual(run([broken, broken], 1, "--rollback"), (2, 1))                         # the rollback itself failed
        self.assertEqual(run([broken, broken, broken], 0, "--rollback"), (2, 1))                 # still broken afterwards
        self.assertEqual(run([smoke.Stale("expires soon")], 0, "--rollback"), (3, 0))            # never rolled back for staleness
        self.assertEqual(run([cloud.CloudError("down")], 0, "--rollback"), (4, 0))
        self.assertEqual(run([ImportError("no jsonschema")], 0, "--rollback"), (5, 0))            # a crash in the test is not a broken catalog
        with unittest.mock.patch.object(smoke.publish, "Settings", side_effect=FileNotFoundError("env file")), unittest.mock.patch.object(sys, "argv", ["smoke"]):
            self.assertEqual(smoke.main(), 5)                                                     # a crash before the first look is 5, never 1
        with unittest.mock.patch.object(smoke, "IMPORT_ERROR", ImportError("no jsonschema")), unittest.mock.patch.object(sys, "argv", ["smoke"]):
            self.assertEqual(smoke.main(), 5)                                                     # nor is a library that will not import
        self.assertEqual(run([broken, broken], 3, "--rollback"), (6, 4))                          # lease held: asked four times, then "retry", not "still broken"
        self.assertEqual(run([smoke.Stale("expired"), "seq 4: fine"], 0, "--resign"), (0, 1))     # an expired pointer gets a fresh publish, then a look
        self.assertEqual(run([smoke.Stale("expired")], 1, "--resign"), (3, 1))                     # and if that fails it stays stale, nothing rolled back

    def test_smoke_asks_again_before_believing_a_404(self):
        import smoke
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        real, seen = self.host.fetch, set()

        def flaky(url, tries=3):
            if "/t/" in url and url not in seen:   # the edge answers 404 once for each tests file, then the file
                seen.add(url)
                return None
            return real(url, tries)

        with unittest.mock.patch.object(smoke.cloud, "fetch", flaky):
            self.assertIn("1 test files checked", self.smoke_check())

    def test_the_shards_that_were_rolled_back_are_not_published_again_until_they_change(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        self.evidence_file(2, tags=3)
        self.run_once("hourly")
        self.assertEqual(self.run_once(rollback=True), 0)
        self.assertEqual(self.live()["seq"], 3)
        barred = json.loads(self.lease_state("rolled_back"))
        self.assertTrue(barred)
        with self.assertRaisesRegex(gates.Stop, "exactly what was rolled back"):
            self.run_once("hourly")                       # the same evidence builds the same shards
        self.assertEqual(self.live()["seq"], 3)
        self.assertEqual(self.run_once("hourly", accept=["rollback"]), 0)   # looked at, and let through
        self.assertIn("rollback hold", self.lease_state("last_accept"))     # recorded like the other accepts
        self.assertEqual(self.lease_state("rolled_back"), "[]")             # a publish clears the hold

    def test_a_hold_is_on_shards_not_on_the_whole_build(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        self.evidence_file(2, tags=3)
        self.run_once("hourly")
        self.run_once(rollback=True)
        leases.Lease(leases.SqliteBackend(FakeCloud.lease_db), "x", "y", "daily").remember("rolled_back", json.dumps(["0" * 32]))   # the barred shards are not in this build
        self.assertEqual(self.run_once("hourly"), 0)
        self.assertEqual(self.live()["seq"], 4)

    def test_a_rollback_target_that_would_not_pass_the_smoke_test_is_not_put_back(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        self.evidence_file(2, tags=3)
        self.run_once("hourly")
        first = self.run_once  # noqa: F841
        gone = next(p for p in self.host.files if p.startswith("/t/"))
        del self.host.files[gone]                          # the earlier version's tests file is missing from the host
        before = dict(self.host.files)
        with self.assertRaisesRegex(gates.Stop, "not sound either"):
            self.run_once(rollback=True)
        self.assertEqual(self.host.files, before)

    def test_a_rollback_never_lowers_a_raised_minimum_app_version(self):
        self.assertEqual(self.publish.merged_apps({"mac": {"min": "0.3.0", "latest": "0.3.1"}}, {"mac": {"min": "0.1.0", "latest": "0.4.0", "notes": "n"}}),
                         {"mac": {"min": "0.3.0", "latest": "0.4.0", "notes": "n"}})
        self.assertEqual(self.publish.merged_apps({}, {"mac": {"min": "0.1.0", "latest": "0.1.0"}}), {"mac": {"min": "0.1.0", "latest": "0.1.0"}})
        self.assertEqual(self.publish.merged_apps({"mac": {"min": "0.10.0", "latest": "0.10.0"}}, {"mac": {"min": "0.9.0", "latest": "0.9.0"}})["mac"]["min"], "0.10.0")   # numbers, not text

    def test_a_rollback_asked_for_while_another_run_holds_the_lease_is_not_a_success(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        other = leases.Lease(leases.SqliteBackend(FakeCloud.lease_db), "someone else", "their-run", "daily")
        self.assertTrue(other.acquire())
        self.assertEqual(self.run_once(rollback=True), 3)
        self.assertEqual(self.run_once("hourly"), 0)      # an ordinary run that finds the lease held still exits 0
        other.release()

    def test_a_first_publish_forgets_the_version_to_go_back_to(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        self.evidence_file(2, tags=3)
        self.run_once("hourly")
        self.assertTrue(self.lease_state("previous_payload"))
        self.host.files = {}
        self.run_once("hourly", accept=["missing"])       # the host was emptied and started again
        self.assertEqual(self.lease_state("previous_payload"), "")
        with self.assertRaisesRegex(gates.Stop, "nothing to go back to"):
            self.run_once(rollback=True)

    def test_smoke_calls_an_expiring_or_expired_pointer_stale_never_broken(self):
        import random, smoke
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        keys = {"test": pointer.public_of(self.seed)}
        with tempfile.TemporaryDirectory(dir=self.tmp) as tmp:
            late = datetime(2026, 11, 7, 12, tzinfo=timezone.utc) + timedelta(days=12)  # expires in 2 days
            with self.assertRaises(smoke.Stale):
                smoke.check("http://fake", 1, keys, tmp, 5, 1, random.Random(1), late)
        with tempfile.TemporaryDirectory(dir=self.tmp) as tmp:
            with self.assertRaisesRegex(smoke.Stale, "expired at"):   # fine files that need signing again are not a reason to go back to older ones
                smoke.check("http://fake", 1, keys, tmp, 5, 1, random.Random(1), datetime(2026, 11, 7, 12, tzinfo=timezone.utc) + timedelta(days=15))


    def test_community_rows_are_read_and_published_with_the_evidence_and_without_it(self):
        FakeCloud.community = make_community(self.folder / "server.db")
        self.assertEqual(self.run_once("weekly"), 0)   # no evidence file: community data only
        first = self.live()
        feed = Path(self.folder / "work" / "published.db")
        self.assertEqual(sqlite3.connect(feed).execute("SELECT count(*) FROM post").fetchone()[0], 3)
        self.assertEqual(sqlite3.connect(feed).execute("SELECT count(*) FROM q_stats").fetchone()[0], 1)   # two-sum, from the posts
        self.evidence_file(2, tags=2)
        add_taps(FakeCloud.community, 3, "2025-12", 3)
        self.assertEqual(self.run_once("hourly"), 0)
        second = self.live()
        self.assertEqual(second["seq"], first["seq"] + 1)
        self.assertEqual(sqlite3.connect(feed).execute("SELECT count(*) FROM sighting WHERE post_id IS NULL AND on_date = '2025-12'").fetchone()[0], 3)
        c = sqlite3.connect(FakeCloud.community)
        c.execute("UPDATE posts SET status = 'removed', updated_at = '2026-11-20 00:00:00' WHERE id = 1")
        c.commit()
        self.assertEqual(self.run_once("hourly"), 0)
        self.assertEqual(sqlite3.connect(feed).execute("SELECT count(*) FROM post").fetchone()[0], 2)
        self.assertEqual((self.folder / "work" / "community.db").exists(), True)

    def test_a_missing_community_database_is_a_stop_unless_the_run_says_there_is_none(self):
        with unittest.mock.patch.dict(os.environ, {"OPENGRIND_NO_COMMUNITY": ""}):
            with self.assertRaisesRegex(gates.Stop, "isn't on this account"):
                self.run_once("weekly")
        self.assertEqual(self.run_once("weekly"), 0)   # --no-community

    def test_a_pointer_signed_by_an_untrusted_key_is_not_published_over(self):
        self.evidence_file(1, tags=2)
        self.run_once("weekly")
        changed = pointer.sign(self.live(), "test", base64.b64encode(bytes([9]) * 32).decode())
        self.host.files["/v1/latest.json"] = pointer.pointer_bytes(changed)
        self.evidence_file(2, tags=3)
        with self.assertRaisesRegex(gates.Stop, "doesn't verify"):
            self.run_once("hourly")


def make_community(path, posts=3):
    """A community database made by the Worker's own migration, with some people, posts and taps in it."""
    db = sqlite3.connect(path)
    db.executescript((ROOT / "server/migrations/0001_community.sql").read_text())
    for i in range(1, 6):
        db.execute("INSERT INTO users (github_hash, github_since, banned, created_at, updated_at) VALUES (?, '2015-01-01', ?, '2026-11-01 10:00:00', '2026-11-01 10:00:00')", (f"h{i}", 1 if i == 5 else 0))
    for n in range(1, posts + 1):
        db.execute("INSERT INTO posts (client_id, user_id, company_id, family, band, location, interviewed_on, outcome, notes, shown_name, status, helpful, created_at, updated_at) VALUES (?, ?, 'google', 'swe', 'senior', 'Dublin', ?, 'offer', 'A calm loop.', 'sam', 'live', 2, ?, ?)",
                   (f"00000000-0000-4000-8000-{n:012d}", 1 + n % 2, f"2026-10-{n:02d}", f"2026-11-0{n} 09:00:00", f"2026-11-0{n} 09:00:00"))
        db.execute("INSERT INTO post_rounds VALUES (?, 1, 'loop', 'dsa', 45, 'notes')", (n,))
        db.execute("INSERT INTO post_rounds VALUES (?, 2, 'loop', 'unheard-of', NULL, NULL)", (n,))
        db.execute("INSERT INTO post_questions VALUES (?, 1, 0, 'two-sum', NULL, 'with a twist')", (n,))
        db.execute("INSERT INTO post_questions VALUES (?, 1, 1, 'not-in-the-catalog', NULL, NULL)", (n,))
    db.execute("INSERT INTO question_requests (id, client_key, user_id, title, created_at, updated_at) VALUES (1, 'k1', 1, 'Design a pastebin', '2026-11-01 10:00:00', '2026-11-01 10:00:00')")
    db.execute("INSERT INTO post_questions VALUES (1, 2, 0, NULL, 1, NULL)")
    db.commit()
    db.close()
    return path


def add_taps(path, user, month, n, question="sql-top-earners", status="live", stamp="2026-11-10 10:00:00"):
    """n taps by one person: the first three on three companies for one question, the rest on questions the catalog doesn't know."""
    db = sqlite3.connect(path)
    for i in range(n):
        q, company = (question, ["amazon", "google", "meta"][i]) if i < 3 else (f"q-{user}-{month}-{i}", "meta")
        db.execute("INSERT INTO taps (user_id, month, question_id, company_id, stage, family, band, status, created_at, updated_at) VALUES (?, ?, ?, ?, 'loop', 'swe', 'mid', ?, ?, ?)",
                   (user, month, q, company, status, stamp, stamp))
    db.commit()
    db.close()


class Community(Fixture):
    def mirror(self, name, **kw):
        folder = self.tmp / name
        folder.mkdir(exist_ok=True)
        source = make_community(folder / "server.db", **kw)
        return folder, source, people.sync(people.SqliteBackend(source), folder / "community.db")

    def built(self, name, evidence_db=None, community=True, **kw):
        folder, source, stats = self.mirror(name, **kw)
        if not (folder / "dist").exists():
            (folder / "dist").symlink_to(self.dist)
        cap = people.cap_per_month(ROOT / "formats")
        model.build(folder / "dist", ROOT, folder / "published.db", folder / "out", folder / "cache", NOW, evidence_db,
                    community={"mirror": folder / "community.db", "tap_cap": cap} if community else None)
        return sqlite3.connect(folder / "published.db"), folder, source

    def test_the_first_read_gets_everything_and_the_next_only_what_changed(self):
        folder, source, first = self.mirror("sync")
        self.assertEqual((first["users"], first["posts"], first["rounds"], first["questions"]), (5, 3, 6, 7))
        again = people.sync(people.SqliteBackend(source), folder / "community.db")
        self.assertEqual((again["posts"], again.get("rounds", 0), again.get("questions", 0), again.get("taps", 0)), (1, 0, 0, 0))   # each table has its own watermark: only the newest post is inside the overlap, and a post read again adds no rounds or questions
        db = sqlite3.connect(source)
        db.execute("UPDATE posts SET status = 'removed', updated_at = '2026-11-08 08:00:00' WHERE id = 2")
        db.execute("UPDATE users SET banned = 1, updated_at = '2026-11-08 08:00:00' WHERE id = 2")
        db.commit()
        third = people.sync(people.SqliteBackend(source), folder / "community.db")
        self.assertEqual((third["posts"], third["users"]), (2, 5))   # the removed post, and the newest one that is inside the overlap
        self.assertEqual([p["id"] for p in people.live_posts(folder / "community.db")], [])   # post 2 is removed, and posts 1 and 3 are an account that is now banned

    def test_a_failed_read_changes_nothing(self):
        folder, source, _ = self.mirror("failed")
        mirror = sqlite3.connect(folder / "community.db")
        before = [mirror.execute(f"SELECT count(*) FROM {t}").fetchone()[0] for t in ("posts", "taps")]
        mirror.close()
        add_taps(source, 1, "2026-09", 2)

        class Breaks(people.SqliteBackend):
            def rows(self, sql, params=()):
                if "FROM taps" in sql:
                    raise RuntimeError("the network went")
                return super().rows(sql, params)
        with self.assertRaises(RuntimeError):
            people.sync(Breaks(source), folder / "community.db")
        mirror = sqlite3.connect(folder / "community.db")
        self.assertEqual(before, [mirror.execute(f"SELECT count(*) FROM {t}").fetchone()[0] for t in ("posts", "taps")])

    def test_paging_reads_every_row_once(self):
        folder, source, _ = self.mirror("paged")
        add_taps(source, 3, "2026-09", 17)
        with unittest.mock.patch.object(people, "PAGE", 5):
            counts = people.sync(people.SqliteBackend(source), folder / "community.db")
        self.assertEqual(counts["taps"], 17)

    def test_posts_are_reports_with_a_day_and_taps_are_months(self):
        db, folder, source = self.built("both")
        self.assertEqual(db.execute("SELECT count(*) FROM post").fetchone()[0], 3)
        self.assertEqual(db.execute("SELECT on_date, post_id, variant, location FROM sighting WHERE post_id = 1").fetchall(), [("2026-10-01", 1, "with a twist", "Dublin")])
        self.assertEqual(db.execute("SELECT stage, kind FROM post_round WHERE post_id = 1 ORDER BY pos").fetchall(), [("loop", "dsa"), ("loop", None)])   # a kind that isn't the taxonomy's is left empty
        self.assertEqual(db.execute("SELECT rid, title FROM post_question WHERE post_id = 1 ORDER BY pos, seq").fetchall()[1:], [(None, "Design a pastebin")])
        self.assertEqual(db.execute("SELECT count(*) FROM post_question WHERE post_id = 1").fetchone()[0], 2)   # the unknown id is left out
        self.assertEqual(db.execute("SELECT reports FROM c_stats WHERE cid = ?", (model.number_of("google"),)).fetchone()[0], 3)
        self.assertEqual(db.execute("SELECT created, 1 FROM (SELECT posted_at AS created FROM post WHERE post_id = 1)").fetchone()[0], "2026-11-01T09:00:00Z")
        add_taps(source, 3, "2026-09", 3)
        people.sync(people.SqliteBackend(source), folder / "community.db")
        model.build(folder / "dist", ROOT, folder / "published2.db", folder / "out", folder / "cache", NOW, None, community={"mirror": folder / "community.db", "tap_cap": 60})
        again = sqlite3.connect(folder / "published2.db")
        taps = again.execute("SELECT on_date, post_id, variant, location, stage FROM sighting WHERE post_id IS NULL").fetchall()
        self.assertEqual(taps, [("2026-09", None, None, None, "loop")] * 3)
        self.assertEqual(again.execute("SELECT reports FROM c_stats WHERE cid = ?", (model.number_of("google"),)).fetchone()[0], 3)   # a tap is a sighting, never a report
        gates.validate(again, None)
        gates.leak_scan(again)
        gates.community(again, folder / "community.db")

    def test_held_hidden_removed_and_banned_never_show(self):
        folder, source, _ = self.mirror("hidden")
        db = sqlite3.connect(source)
        for status, i in (("held", 1), ("hidden", 2)):
            db.execute("UPDATE posts SET status = ?, updated_at = '2026-11-08 08:00:00' WHERE id = ?", (status, i))
        db.commit()
        add_taps(source, 5, "2026-09", 2)
        add_taps(source, 3, "2026-09", 1, question="two-sum", status="removed")
        people.sync(people.SqliteBackend(source), folder / "community.db")
        self.assertEqual([p["id"] for p in people.live_posts(folder / "community.db")], [3])
        taps, over = people.live_taps(folder / "community.db", 60)
        self.assertEqual((taps, over), ([], 0))   # a banned account's taps, and a removed one

    def test_a_person_counts_for_at_most_the_cap_taps_a_month(self):
        folder, source, _ = self.mirror("flood")
        cap = people.cap_per_month(ROOT / "formats")
        add_taps(source, 3, "2026-09", cap + 40)
        add_taps(source, 4, "2026-09", 5)
        add_taps(source, 3, "2026-08", 2)
        people.sync(people.SqliteBackend(source), folder / "community.db")
        taps, over = people.live_taps(folder / "community.db", cap)
        self.assertEqual(over, 40)
        self.assertEqual(len(taps), cap + 5 + 2)
        self.assertEqual(json.loads((ROOT / "formats/publisher.json").read_text())["community"]["tapsPerPersonPerMonth"], cap)

    def test_evidence_and_community_add_up_and_a_removal_takes_effect_on_the_next_run(self):
        evidence_db = make_evidence(self.tmp / "e-community.db", reports=40, tags=3)
        db, folder, source = self.built("sum", evidence_db=evidence_db)
        google = model.number_of("google")
        alone = self.made("alone", reports=40, tags=3)[0]
        solo = sqlite3.connect(alone)
        self.assertEqual(db.execute("SELECT reports FROM c_stats WHERE cid = ?", (google,)).fetchone()[0], solo.execute("SELECT reports FROM c_stats WHERE cid = ?", (google,)).fetchone()[0] + 3)
        two_sum = model.number_of("two-sum")
        self.assertEqual(db.execute("SELECT n_all FROM q_stats WHERE rid = ?", (two_sum,)).fetchone()[0], solo.execute("SELECT n_all FROM q_stats WHERE rid = ?", (two_sum,)).fetchone()[0] + 3)
        gates.validate(db, solo)
        gates.leak_scan(db)
        c = sqlite3.connect(source)
        c.execute("UPDATE posts SET status = 'removed', updated_at = '2026-11-09 00:00:00' WHERE id = 1")
        c.commit()
        people.sync(people.SqliteBackend(source), folder / "community.db")
        model.build(folder / "dist", ROOT, folder / "after.db", folder / "out", folder / "cache", NOW, evidence_db, community={"mirror": folder / "community.db", "tap_cap": 60})
        after = sqlite3.connect(folder / "after.db")
        self.assertEqual(after.execute("SELECT n_all FROM q_stats WHERE rid = ?", (two_sum,)).fetchone()[0], solo.execute("SELECT n_all FROM q_stats WHERE rid = ?", (two_sum,)).fetchone()[0] + 2)
        self.assertEqual(after.execute("SELECT count(*) FROM post WHERE post_id = 1").fetchone()[0], 0)

    def test_community_alone_runs_and_so_does_the_evidence_file_alone(self):
        db, _, _ = self.built("only-community")
        self.assertEqual(db.execute("SELECT count(*) FROM post").fetchone()[0], 3)
        self.assertGreater(db.execute("SELECT count(*) FROM question").fetchone()[0], 0)
        gates.validate(db, None)
        alone, _ = self.made("only-evidence")
        self.assertEqual(sqlite3.connect(alone).execute("SELECT count(*) FROM post").fetchone()[0], 0)

    def test_a_post_with_a_site_name_the_worker_missed_is_held_back_and_cannot_stop_a_publish(self):
        folder, source, _ = self.mirror("spoiled")
        db = sqlite3.connect(source)
        db.execute("UPDATE posts SET notes = 'Great loop, more at foo.me', updated_at = '2026-11-12 00:00:00' WHERE id = 2")
        db.commit()
        people.sync(people.SqliteBackend(source), folder / "community.db")
        held = []
        self.assertEqual([p["id"] for p in people.live_posts(folder / "community.db", held)], [1, 3])
        self.assertEqual(held, [2])
        (folder / "dist").symlink_to(self.dist)
        model.build(folder / "dist", ROOT, folder / "p.db", folder / "out", folder / "cache", NOW, None, community={"mirror": folder / "community.db", "tap_cap": 60})
        built = sqlite3.connect(folder / "p.db")
        self.assertEqual(built.execute("SELECT count(*) FROM post").fetchone()[0], 2)
        gates.leak_scan(built)
        gates.community(built, folder / "community.db")

    def test_a_person_who_tapped_a_merged_question_and_the_one_that_kept_it_counts_once(self):
        folder, source, _ = self.mirror("merged-taps")
        add_taps(source, 3, "2026-09", 1, question="old-two-sum")
        add_taps(source, 3, "2026-09", 1, question="two-sum")
        people.sync(people.SqliteBackend(source), folder / "community.db")
        taps, _ = people.live_taps(folder / "community.db", 60)
        self.assertEqual(len(taps), 2)
        import collections
        shape = sqlite3.connect(":memory:")
        shape.executescript((ROOT / "formats/catalog.sql").read_text())
        rid = {i: model.number_of(i) for i in QUESTIONS}
        cid = {"amazon": model.number_of("amazon")}
        stats = collections.Counter()
        model.evidence_rows(shape, None, rid, cid, [{"id": "amazon", "name": "Amazon"}], model.taxonomy_from_topics(self.dist), NOW, stats,
                            {"mirror": folder / "community.db", "tap_cap": 60}, {"old-two-sum": "two-sum"})
        self.assertEqual(shape.execute("SELECT n_all FROM qc WHERE rid = ?", (rid["two-sum"],)).fetchone()[0], 1)
        self.assertEqual(stats["taps repeating a merged question, not counted"], 1)

    def test_a_post_and_a_tap_under_an_old_company_id_are_the_kept_companys_and_pass_the_gate(self):
        folder, source, _ = self.mirror("old-company")
        db = sqlite3.connect(source)
        db.execute("UPDATE posts SET company_id = 'fam-pay', updated_at = '2026-11-08 08:00:00' WHERE id = 1")      # folded into fampay in catalog/companies.yaml
        db.commit()
        db.close()
        add_taps(source, 3, "2026-09", 1, question="two-sum")
        db = sqlite3.connect(source)
        db.execute("UPDATE taps SET company_id = 'fam-pay' WHERE user_id = 3 AND month = '2026-09'")
        db.commit()
        db.close()
        people.sync(people.SqliteBackend(source), folder / "community.db")
        (folder / "dist").symlink_to(self.dist)
        model.build(folder / "dist", ROOT, folder / "p.db", folder / "out", folder / "cache", NOW, None, community={"mirror": folder / "community.db", "tap_cap": 60})
        built = sqlite3.connect(folder / "p.db")
        fampay = model.number_of("fampay")
        self.assertEqual(built.execute("SELECT count(*) FROM post WHERE cid = ?", (fampay,)).fetchone()[0], 1)
        self.assertEqual(built.execute("SELECT count(*) FROM sighting WHERE cid = ? AND post_id IS NULL", (fampay,)).fetchone()[0], 1)
        gates.community(built, folder / "community.db")

    def test_the_same_inputs_give_the_same_bytes(self):
        folder, source, _ = self.mirror("twice")
        (folder / "dist").symlink_to(self.dist)
        evidence_db = make_evidence(folder / "e.db")
        hashes = []
        for name in ("a", "b"):
            model.build(folder / "dist", ROOT, folder / f"{name}.db", folder / "out", folder / "cache", NOW, evidence_db, community={"mirror": folder / "community.db", "tap_cap": 60})
            db = sqlite3.connect(folder / f"{name}.db")
            hashes.append(gates.table_hashes(db))
        self.assertEqual(hashes[0], hashes[1])

    def test_merged_questions_are_one_and_a_pair_tagged_on_both_is_one_tag(self):
        self.assertEqual(model.freshest_tags([("acme", "old", "older", "high"), ("acme", "kept", "3mo", "low"), ("acme", "kept", "3mo", "medium"), ("beta", "old", None, None)], {"old": "kept"}),
                         {("acme", "kept"): ("3mo", "medium"), ("beta", "kept"): (None, None)})
        taxonomy = model.taxonomy_from_topics(self.dist)
        companies = [{"id": "google", "name": "Google"}, {"id": "meta", "name": "Meta"}]
        evidence_db = self.tmp / "e-former.db"
        db = sqlite3.connect(evidence_db)
        db.executescript((ROOT / "formats/evidence.sql").read_text())
        db.execute("INSERT INTO e_report VALUES (?, 'google', 'swe', 'mid', 0, '2026-10', 'offer')", ("a" * 32,))
        db.execute("INSERT INTO e_report VALUES (?, 'google', 'swe', 'mid', 0, '2026-10', 'offer')", ("b" * 32,))
        for key, question in (("a" * 32, "two-sum"), ("a" * 32, "retired-two-sum"), ("b" * 32, "retired-two-sum")):
            db.execute("INSERT INTO e_sighting VALUES (?, NULL, ?, 'dsa', '2026-10', 0)", (key, question))
        db.execute("INSERT INTO e_tag VALUES ('meta', 'retired-two-sum', '6mo', 'low')")
        db.execute("INSERT INTO e_tag VALUES ('meta', 'two-sum', '30d', 'medium')")
        db.commit()
        shape = sqlite3.connect(":memory:")
        shape.executescript((ROOT / "formats/catalog.sql").read_text())
        rid = {i: model.number_of(i) for i in QUESTIONS}
        cid = {c["id"]: model.number_of(c["id"]) for c in companies}
        import collections
        stats = collections.Counter()
        model.evidence_rows(shape, evidence_db, rid, cid, companies, taxonomy, NOW, stats, None, {"retired-two-sum": "two-sum"})
        self.assertEqual(shape.execute("SELECT n_all FROM qc WHERE rid = ? AND cid = ?", (rid["two-sum"], cid["google"])).fetchone()[0], 2)   # report a counts once, report b once
        self.assertEqual(shape.execute("SELECT tag, tag_window, tag_band FROM qc WHERE rid = ? AND cid = ?", (rid["two-sum"], cid["meta"])).fetchone(), (1, "30d", "medium"))
        self.assertEqual(shape.execute("SELECT count(*) FROM qc").fetchone()[0], 2)

    def test_the_gate_stops_what_must_never_reach_a_shard(self):
        db, folder, source = self.built("gate")
        published, mirror = folder / "published.db", folder / "community.db"
        gates.community(db, mirror)
        db.execute("INSERT INTO post (post_id, posted_at, notes) VALUES (99, '2026-11-01T00:00:00Z', 'a calm round')")
        with self.assertRaisesRegex(gates.Stop, "not live posts"):
            gates.community(db, mirror)
        db.execute("DELETE FROM post WHERE post_id = 99")
        db.execute("UPDATE post SET notes = 'write to sam@example.org'")
        with self.assertRaisesRegex(gates.Stop, "email address or a phone number"):
            gates.community(db, mirror)
        db.execute("UPDATE post SET notes = 'call 415-555-0100'")
        with self.assertRaisesRegex(gates.Stop, "phone number"):
            gates.community(db, mirror)
        db.execute("UPDATE post SET notes = NULL")
        db.execute("ALTER TABLE post ADD COLUMN user_id INTEGER")
        with self.assertRaisesRegex(gates.Stop, "names a person"):
            gates.community(db, mirror)

    def test_what_is_published_must_be_what_the_mirror_says(self):
        db, folder, source = self.built("equal")
        mirror = folder / "community.db"
        gates.community(db, mirror)
        for statement, name in (("DELETE FROM post WHERE post_id = 1", "post"), ("DELETE FROM post_round WHERE post_id = 2", "post_round"), ("DELETE FROM post_question WHERE post_id = 3", "post_question"),
                                ("DELETE FROM sighting WHERE post_id = 1", "sightings behind posts")):
            shutil.copy(folder / "published.db", folder / "broken.db")
            broken = sqlite3.connect(folder / "broken.db")
            broken.execute(statement)
            with self.assertRaisesRegex(gates.Stop, name):
                gates.community(broken, mirror)
            broken.close()
        # and a mirror cut short has fewer posts than the build that made the file from the whole one
        shutil.copy(mirror, folder / "short.db")
        short = sqlite3.connect(folder / "short.db")
        short.execute("DELETE FROM post_rounds WHERE post_id = 3")
        short.commit()
        short.close()
        with self.assertRaisesRegex(gates.Stop, "the community database says"):
            gates.community(db, folder / "short.db")

    def test_a_sighting_behind_a_post_that_went_away_stops_the_run(self):
        db, folder, source = self.built("gone")
        c = sqlite3.connect(source)
        c.execute("UPDATE posts SET status = 'hidden', updated_at = '2026-11-09 00:00:00' WHERE id = 2")
        c.commit()
        people.sync(people.SqliteBackend(source), folder / "community.db")
        with self.assertRaisesRegex(gates.Stop, "not live posts"):
            gates.community(db, folder / "community.db")   # `db` was built before the post went away


class Remote(unittest.TestCase):
    def test_the_remote_backend_asks_d1_for_rows(self):
        class D1:
            def run(self, sql, params=()):
                self.asked = (sql, params)
                return [[1, "a"]], 0
        d1 = D1()
        self.assertEqual(people.RemoteBackend(d1).rows("SELECT 1", (3,)), [[1, "a"]])
        self.assertEqual(d1.asked, ("SELECT 1", (3,)))


if __name__ == "__main__":
    unittest.main()
