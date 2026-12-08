"""Tests for the rank score, the Loop pages and the list engine. Run: python -m unittest discover -s jobs/publish -p 'test_*.py'

They check the claims that matter: a report's weight halves every six months, a tag with no band still ranks, a page appears at 5 reports and not
before, a thin level shows a wider group and says so, a number with too little behind it is NULL, a round counts once, questions attach by their own
domain, a page changes only when its reports grew 20% and its mix moved, a contributed page yields to a computed one, a list member leaves only after
two weeks past 1.25 x the size, and the same inputs give the same rows.
"""
import json, sqlite3, sys, tempfile, types, unittest
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import facts as facts_module, lists, loops, model, rank  # noqa: E402

ROOT = HERE.parents[1]
NOW = "2026-11"
TODAY = "2026-11-08"
TAXONOMY = {
    "role_families": [{"id": "swe", "name": "Software engineer"}, {"id": "sre", "name": "Site reliability engineer"}],
    "level_bands": [{"id": b, "name": b.title()} for b in ("intern", "entry", "mid", "senior", "staff", "principal")],
    "stages": [{"id": s, "name": s} for s in ("oa", "phone", "take-home", "loop", "team-match")],
    "round_kinds": [{"id": k, "category": c} for k, c in (("dsa", "dsa"), ("lld", "build"), ("machine-coding", "build"), ("implementation", "build"), ("system-design", "system-design"), ("sql", "sql"), ("ml", "fundamentals"),
                                                         ("behavioural", "behavioural"), ("fundamentals", "fundamentals"), ("resume", None), ("other", None))],
}
TIERS = [{"min": 100, "id": "a", "shown": True, "early": False, "wider": False}, {"min": 20, "id": "b", "shown": True, "early": False, "wider": False},
         {"min": 5, "id": "c", "shown": True, "early": True, "wider": False}, {"min": 3, "id": "d", "shown": False, "early": False, "wider": True},
         {"min": 0, "id": "e", "shown": False, "early": False, "wider": True}]
COMPANIES = {"acme": (11, "Acme"), "globex": (12, "Globex")}
RID = {"two-sum": 101, "lru-cache": 102, "url-shortener": 103, "parking-lot": 104}



def setUpModule():
    """The small test catalog doesn't hold the questions the real fixed lists name, so the builds here leave those lists out."""
    import lists
    real = lists.load_rules
    lists.load_rules = lambda root: [rule for rule in real(root) if not lists.is_fixed(rule)]
    unittest.addModuleCleanup(setattr, lists, "load_rules", real)


class Evidence:
    """Builds an evidence file one report at a time."""

    def __init__(self, path):
        self.path = path
        self.db = sqlite3.connect(path)
        self.db.executescript((ROOT / "formats/evidence.sql").read_text())
        self.n = 0

    def report(self, company="acme", family="swe", band="mid", month="2026-09", rounds=(), questions=()):
        """rounds: [(stage, [kinds], minutes, named)]; questions: [(round index or None, question, kind, vague)]"""
        self.n += 1
        key = f"{self.n:032x}"
        self.db.execute("INSERT INTO e_report VALUES (?, ?, ?, ?, 0, ?, NULL)", (key, company, family, band, month))
        for i, (stage, kinds, minutes, named) in enumerate(rounds):
            self.db.execute("INSERT INTO e_round VALUES (?, ?, ?, ?, ?)", (key, i, stage, minutes, named))
            for kind in kinds:
                self.db.execute("INSERT INTO e_round_kind VALUES (?, ?, ?)", (key, i, kind))
        for pos, question, kind, vague in questions:
            self.db.execute("INSERT OR IGNORE INTO e_sighting VALUES (?, ?, ?, ?, ?, ?)", (key, pos, question, kind, month, vague))
        return key

    def done(self, tags=()):
        for c, q, w, b in tags:
            self.db.execute("INSERT INTO e_tag VALUES (?, ?, ?, ?)", (c, q, w, b))
        self.db.commit()
        self.db.close()
        return self.path


WHOLE = [("loop", ["dsa"], 45, None), ("loop", ["dsa", "behavioural"], 45, None), ("loop", ["system-design", "dsa"], 60, "bar-raiser"), ("loop", ["behavioural"], 45, None)]


def read(path, **kw):
    return facts_module.Facts(path, set(RID), set(COMPANIES), {"swe", "sre"}, set(TAXONOMY["level_bands"][i]["id"] for i in range(6)), {"oa", "phone", "take-home", "loop", "team-match"})


class Rank(unittest.TestCase):
    def test_a_report_halves_every_six_months_and_a_vague_link_counts_half(self):
        self.assertAlmostEqual(rank.report_weight("2026-11", "2026-11"), 1.0)
        self.assertAlmostEqual(rank.report_weight("2026-05", "2026-11"), 0.5)
        self.assertAlmostEqual(rank.report_weight("2025-11", "2026-11"), 0.25)
        self.assertAlmostEqual(rank.report_weight("2026-11", "2026-11", vague=True), 0.5)

    def test_a_tag_is_six_points_when_fresh_and_often_and_a_missing_band_is_the_weakest_known_one(self):
        self.assertEqual(rank.tag_points("30d", "high"), 6.0)
        self.assertEqual(rank.tag_points("30d", None), rank.tag_points("30d", "low"))
        self.assertLess(rank.tag_points("30d", None), rank.tag_points("30d", "medium"))
        self.assertGreater(rank.tag_points("older", "low"), 0)           # a tag-only question still ranks

    def test_a_tag_only_question_scores_its_tag_and_a_window_leaves_out_what_is_too_old(self):
        self.assertEqual(rank.score([], ("30d", "high"), NOW), 6.0)
        self.assertEqual(rank.score([], ("older", "high"), NOW, window="6mo"), 0.0)
        self.assertEqual(rank.score([("2025-01", False)], None, NOW, window="6mo"), 0.0)
        self.assertGreater(rank.score([("2025-01", False)], None, NOW, window="all"), 0.0)

    def test_the_reports_and_the_tag_add(self):
        # two reports now and two six months ago are 2 + 1 = 3; a fresh, high tag is 6
        self.assertEqual(rank.score([("2026-11", False)] * 2 + [("2026-05", False)] * 2, ("30d", "high"), NOW), 9.0)
        self.assertEqual(rank.score([("2026-11", True)] * 2, None, NOW), 1.0)


class Pages(unittest.TestCase):
    def pages(self, evidence_path, previous=None, today=TODAY):
        facts = read(evidence_path)
        return loops.compute(facts, TAXONOMY, TIERS, {}, COMPANIES, RID, NOW, today, previous or {})

    def make(self, mid=6, whole_of=lambda i: True, extra=None):
        with tempfile.TemporaryDirectory() as d:
            e = Evidence(Path(d) / "e.db")
            for i in range(mid):
                e.report(rounds=WHOLE if whole_of(i) else WHOLE[:1], questions=[(0, "two-sum", "dsa", 0), (2, "url-shortener", "system-design", 0)])
            for fn in extra or []:
                fn(e)
            path = e.done()
            return self.pages(path)

    def test_a_page_appears_at_five_reports_and_not_at_four(self):
        self.assertEqual(sorted(str(p["head"]["band"]) for p in self.make(mid=5).values() if p["head"]["family"]), ["None", "mid"])
        self.assertEqual(self.make(mid=4), {})

    def test_the_wider_pages_are_the_family_and_the_whole_company(self):
        pages = self.make(mid=5, extra=[lambda e: [e.report(family=None, band=None) for _ in range(2)]])
        keys = {(p["head"]["family"], p["head"]["band"]) for p in pages.values()}
        self.assertEqual(keys, {("swe", "mid"), ("swe", None), (None, None)})
        company = next(p for p in pages.values() if p["head"]["family"] is None)
        self.assertEqual(company["head"]["n_reports"], 7)        # a report with no family counts on the whole-company page only
        family = next(p for p in pages.values() if p["head"]["family"] and p["head"]["band"] is None)
        self.assertEqual(family["head"]["n_reports"], 5)

    def test_a_round_with_coding_and_behavioural_counts_once_as_coding_and_design_wins_over_coding(self):
        page = next(p for p in self.make(mid=6).values() if p["head"]["band"] == "mid")
        per = {r["kind"]: r["per_loop"] for r in page["rounds"] if r["stage"] == "loop"}
        self.assertEqual(per, {"dsa": 2.0, "behavioural": 1.0, "system-design": 1.0})      # 4 rounds: dsa, dsa+beh, design+dsa, beh
        self.assertEqual(page["head"]["rounds"], 4.0)

    def test_questions_attach_by_the_mentions_own_domain_not_the_rounds(self):
        with tempfile.TemporaryDirectory() as d:
            e = Evidence(Path(d) / "e.db")
            for _ in range(5):
                e.report(rounds=WHOLE, questions=[(2, "two-sum", "dsa", 0)])        # the third round is a design round, and the question is a coding one
            pages = self.pages(e.done())
        page = next(p for p in pages.values() if p["head"]["band"] == "mid")
        self.assertEqual({(q["stage"], q["kind"], q["rid"], q["n"]) for q in page["questions"]}, {("loop", "dsa", 101, 5)})

    def test_a_round_with_a_build_format_counts_under_the_format_and_keeps_its_questions(self):
        rounds = [("loop", ["machine-coding", "lld"], 90, None), ("loop", ["implementation", "dsa"], 60, None), ("loop", ["lld", "dsa"], 60, None), ("loop", ["system-design", "machine-coding"], 60, None)]
        with tempfile.TemporaryDirectory() as d:
            e = Evidence(Path(d) / "e.db")
            for _ in range(5):
                e.report(rounds=rounds, questions=[(0, "parking-lot", "lld", 0), (1, "lru-cache", "lld", 0), (2, "two-sum", "dsa", 0)])
            pages = self.pages(e.done())
        page = next(p for p in pages.values() if p["head"]["band"] == "mid")
        self.assertEqual({r["kind"]: r["per_loop"] for r in page["rounds"]}, {"machine-coding": 1.0, "implementation": 1.0, "lld": 1.0, "system-design": 1.0})
        self.assertEqual({(q["kind"], q["rid"]) for q in page["questions"]}, {("machine-coding", 104), ("implementation", 102), ("dsa", 101)})

    def test_a_thin_level_shows_the_family_and_says_so(self):
        # 6 reports at the level, none describing a whole loop; 8 more at another level that do (the Meta E4 case)
        pages = self.make(mid=6, whole_of=lambda i: False, extra=[lambda e: [e.report(band="senior", rounds=WHOLE) for _ in range(8)]])
        page = next(p for p in pages.values() if p["head"]["band"] == "mid")
        self.assertEqual((page["head"]["scope"], page["head"]["n_level"], page["head"]["n_reports"]), ("family", 6, 14))
        self.assertEqual(page["head"]["confidence"], 1)      # 14 reports is under 20: early, and the scope says where the figures come from

    def test_with_too_few_whole_loops_anywhere_a_number_is_null_and_not_a_guess(self):
        page = next(p for p in self.make(mid=6, whole_of=lambda i: False).values() if p["head"]["band"] == "mid")
        self.assertIsNone(page["head"]["rounds"])
        self.assertEqual([r for r in page["rounds"] if r["stage"] == "loop"], [])
        self.assertEqual(page["head"]["scope"], "level")

    def test_reports_with_no_month_count_but_do_not_shape(self):
        with tempfile.TemporaryDirectory() as d:
            e = Evidence(Path(d) / "e.db")
            for _ in range(6):
                e.report(month=None, rounds=WHOLE)
            pages = self.pages(e.done())
        page = next(p for p in pages.values() if p["head"]["band"] == "mid")
        self.assertEqual((page["head"]["n_reports"], page["head"]["n_recent"], page["stages"]), (6, 0, []))

    def test_named_rounds_and_minutes_need_enough_behind_them(self):
        page = next(p for p in self.make(mid=6).values() if p["head"]["band"] == "mid")
        design = next(r for r in page["rounds"] if r["kind"] == "system-design")
        self.assertEqual(design["named"], [{"id": "bar-raiser", "n": 6}])
        self.assertEqual(design["minutes"], 60)
        self.assertEqual(page["stages"][0]["stage"], "loop")

    def test_the_stabilizer_keeps_a_page_unless_it_grew_twenty_percent_and_its_mix_moved(self):
        def page(n, per, rounds=4.0):
            return {"head": {"basis": "reports", "scope": "level", "n_reports": n, "rounds": rounds}, "stages": [{"stage": "loop", "seen": 0.9}],
                    "rounds": [{"stage": "loop", "kind": "dsa", "per_loop": per}]}
        old = page(100, 1.5)
        self.assertTrue(loops.keep_old(old, page(110, 2.5)))          # moved, not grown enough
        self.assertTrue(loops.keep_old(old, page(130, 1.55)))         # grown, not moved
        self.assertFalse(loops.keep_old(old, page(130, 2.0)))         # both
        self.assertFalse(loops.keep_old({**old, "head": {**old["head"], "basis": "contributed"}}, page(100, 1.5)))
        self.assertFalse(loops.keep_old(None, page(100, 1.5)))
        self.assertFalse(loops.keep_old(old, {**page(130, 2.0), "head": {**page(130, 2.0)["head"], "scope": "family"}}))

    def test_a_page_with_its_own_figures_keeps_them_while_it_has_four_whole_loops(self):
        with tempfile.TemporaryDirectory() as d:
            e = Evidence(Path(d) / "e.db")
            for i in range(9):
                e.report(rounds=WHOLE if i < 4 else WHOLE[:1])
            for _ in range(8):
                e.report(band="senior", rounds=WHOLE)
            path = e.done()
            fresh = {p["head"]["band"]: p for p in self.pages(path).values() if p["head"]["family"] and p["head"]["band"]}
            self.assertEqual(fresh["mid"]["head"]["scope"], "family")      # 4 whole loops is not enough to start with
            prior = {fresh["mid"]["head"]["loop_id"]: {**fresh["mid"], "head": {**fresh["mid"]["head"], "scope": "level"}}}
            kept = next(p for p in self.pages(path, prior).values() if p["head"]["band"] == "mid")
            self.assertEqual(kept["head"]["scope"], "level")
            self.assertEqual(kept["head"]["rounds"], 4.0)                   # and the rounds of the loop with it: 4 whole loops is enough once the page had its own
            self.assertTrue([r for r in kept["rounds"] if r["stage"] == "loop"])

    def test_the_same_evidence_gives_the_same_pages(self):
        a, b = self.make(mid=7), self.make(mid=7)
        self.assertEqual(a, b)


class UsualBuildFormat(unittest.TestCase):
    def test_it_needs_five_recent_build_rounds_and_a_format_above_half_of_them(self):
        machine, classic = ("2026-09", {"machine-coding"}, None), ("2026-09", {"lld"}, None)
        self.assertIsNone(loops.usual_build_format([machine] * 4, NOW))
        self.assertEqual(loops.usual_build_format([machine] * 5, NOW), "machine-coding")
        self.assertEqual(loops.usual_build_format([classic] * 4 + [machine] * 3, NOW), "classic")
        self.assertIsNone(loops.usual_build_format([classic] * 3 + [machine] * 3, NOW), "a tie is no usual format")
        self.assertIsNone(loops.usual_build_format([("2024-05", {"machine-coding"}, None)] * 9, NOW), "older than the window a Loop page uses")
        self.assertIsNone(loops.usual_build_format([(None, {"machine-coding"}, None)] * 9, NOW), "no month, no place in the window")

    def test_other_rounds_do_not_count_and_a_named_round_says_what_it_was(self):
        coding, implementation = ("2026-09", {"dsa"}, None), ("2026-09", {"implementation", "dsa"}, None)
        self.assertEqual(loops.usual_build_format([coding] * 20 + [implementation] * 5, NOW), "implementation")
        self.assertIsNone(loops.usual_build_format([("2026-09", {"system-design", "implementation"}, None)] * 9, NOW), "a round counts once, and this one is design")
        self.assertEqual(loops.usual_build_format([("2026-09", {"lld"}, "machine-coding")] * 5, NOW), "machine-coding")


class UsualCodebaseFormat(unittest.TestCase):
    """The same rule as a company's Build format, over rounds of kind ai-assisted that name a format."""

    def test_it_needs_five_recent_rounds_with_a_format_and_one_format_above_half(self):
        reading, project = ("2026-09", {"ai-assisted"}, "code-reading"), ("2026-09", {"ai-assisted"}, "inherited-project")
        self.assertIsNone(loops.usual_codebase_format([reading] * 4, NOW))
        self.assertEqual(loops.usual_codebase_format([reading] * 5, NOW), "code-reading")
        self.assertEqual(loops.usual_codebase_format([project] * 4 + [reading] * 3, NOW), "inherited-project")
        self.assertIsNone(loops.usual_codebase_format([project] * 3 + [reading] * 3, NOW), "a tie is no usual format")
        self.assertIsNone(loops.usual_codebase_format([project] * 2 + [reading] * 2 + [("2026-09", {"ai-assisted"}, "assessment")] * 2, NOW), "no format above half")
        self.assertIsNone(loops.usual_codebase_format([("2024-05", {"ai-assisted"}, "code-reading")] * 9, NOW), "older than the window a Loop page uses")
        self.assertIsNone(loops.usual_codebase_format([(None, {"ai-assisted"}, "code-reading")] * 9, NOW), "no month, no place in the window")

    def test_a_round_with_no_format_is_not_counted_and_a_round_counts_once(self):
        reading = ("2026-09", {"ai-assisted"}, "code-reading")
        self.assertEqual(loops.usual_codebase_format([reading] * 5 + [("2026-09", {"ai-assisted"}, None)] * 20, NOW), "code-reading", "an assistant with no format says nothing about it")
        self.assertIsNone(loops.usual_codebase_format([("2026-09", {"ai-assisted"}, None)] * 9, NOW))
        self.assertIsNone(loops.usual_codebase_format([("2026-09", {"system-design", "ai-assisted"}, "code-reading")] * 9, NOW), "a round counts once, and this one is design")
        self.assertEqual(loops.usual_codebase_format([("2026-09", {"dsa", "ai-assisted"}, "code-reading")] * 5, NOW), "code-reading", "before dsa")
        self.assertIsNone(loops.usual_codebase_format([("2026-09", {"dsa"}, "code-reading")] * 9, NOW), "the format of a round that isn't AI-assisted is not counted")

    def test_the_two_new_kinds_come_after_system_design_and_before_the_old_coding_kinds(self):
        order = loops.PRIORITY
        self.assertEqual(order.index("system-design"), 0)
        self.assertLess(order.index("ai-assisted"), order.index("debugging"))
        for old in ("machine-coding", "implementation", "lld", "dsa"):
            self.assertLess(order.index("debugging"), order.index(old))
        self.assertEqual(loops.primary({"dsa", "debugging", "lld"}), "debugging")
        self.assertEqual(loops.primary({"dsa", "ai-assisted", "debugging"}), "ai-assisted")
        self.assertEqual(loops.primary({"system-design", "ai-assisted"}), "system-design")

    def test_an_ai_assisted_round_is_not_a_build_round(self):
        project = ("2026-09", {"ai-assisted", "lld"}, None)
        self.assertIsNone(loops.usual_build_format([project] * 9, NOW))


class Rows(unittest.TestCase):
    """The tables, and a contributed page that a computed one replaces."""

    @classmethod
    def setUpClass(cls):
        cls.tmp = Path(tempfile.mkdtemp())

    def schema(self):
        db = sqlite3.connect(":memory:")
        db.executescript((ROOT / "formats/catalog.sql").read_text())
        return db

    def test_written_pages_fit_catalog_sql_and_read_back(self):
        e = Evidence(self.tmp / "e.db")
        for _ in range(6):
            e.report(rounds=WHOLE, questions=[(0, "two-sum", "dsa", 0)])
        facts = read(e.done())
        db = self.schema()
        pages = loops.build(db, facts, ROOT, TAXONOMY, TIERS, COMPANIES, RID, NOW, TODAY, None)
        got = {r[0] for r in db.execute("SELECT scope FROM loop")}
        self.assertTrue(got <= {"level", "family", "company"})
        self.assertEqual(db.execute("SELECT count(*) FROM loop").fetchone()[0], len(pages))

    def test_a_contributed_page_stands_until_a_computed_one_exists(self):
        folder = self.tmp / "repo"
        (folder / "catalog/loops").mkdir(parents=True, exist_ok=True)
        (folder / "catalog/ladders").mkdir(parents=True, exist_ok=True)
        (folder / "catalog/loops/globex.yaml").write_text("company: globex\npages:\n  - family: swe\n    band: mid\n    stages:\n      - {stage: loop, minutes: 120, rounds: [{kind: dsa, minutes: 45, questions: [two-sum]}]}\n")
        db = self.schema()
        pages = loops.contributed(folder, TAXONOMY, {}, COMPANIES, RID, TODAY, set(), {})
        page = next(iter(pages.values()))
        self.assertEqual((page["head"]["basis"], page["head"]["n_reports"], page["head"]["confidence"], page["head"]["rounds"]), ("contributed", None, None, None))
        self.assertIsNone(page["rounds"][0]["per_loop"])
        self.assertEqual(page["questions"], [{"stage": "loop", "kind": "dsa", "rid": 101, "n": None}])
        loops.write_page(db, page)           # the table's own CHECKs accept it
        taken = {loops.page_id("globex", "swe", "mid")}
        self.assertEqual(loops.contributed(folder, TAXONOMY, {}, COMPANIES, RID, TODAY, taken, {}), {})   # at 5 reports the computed page wins

    def test_a_contributed_page_keeps_its_date_when_its_file_did_not_change(self):
        folder = self.tmp / "repo2"
        (folder / "catalog/loops").mkdir(parents=True, exist_ok=True)
        (folder / "catalog/loops/globex.yaml").write_text("company: globex\npages:\n  - stages:\n      - {stage: oa, minutes: 60}\n")
        first = loops.contributed(folder, TAXONOMY, {}, COMPANIES, RID, "2026-10-01", set(), {})
        later = loops.contributed(folder, TAXONOMY, {}, COMPANIES, RID, TODAY, set(), first)
        self.assertEqual(next(iter(later.values()))["head"]["changed_on"], "2026-10-01")


class Lists(unittest.TestCase):
    def test_a_member_leaves_only_after_two_weeks_past_the_kept_zone_and_an_entrant_enters_at_once(self):
        previous = {1: None, 2: None, 3: None}
        members, adds, drops = lists.stabilize([1, 4], {1, 2}, previous, "2026-11-08")
        self.assertEqual((sorted(members), adds, drops), ([1, 2, 3, 4], [4], []))
        self.assertEqual((members[1], members[2], members[3], members[4]), (None, None, "2026-11-08", None))      # 3 is past the zone: the day is kept
        again, _, drops = lists.stabilize([1], {1, 2}, {r: v for r, v in members.items() if r != 4}, "2026-11-21")
        self.assertIn(3, again)                       # 13 days: still there
        self.assertEqual(drops, [])
        gone, _, drops = lists.stabilize([1], {1, 2}, again, "2026-11-22")
        self.assertEqual((3 in gone, drops), (False, [3]))                      # 14 days: gone
        back, _, _ = lists.stabilize([1], {1, 2, 3}, {1: None, 3: "2026-11-08"}, "2026-11-20")
        self.assertIsNone(back[3])                    # it ranked within the zone again, so the clock resets

    def test_a_list_changes_nothing_when_nothing_moved(self):
        members, adds, drops = lists.stabilize([1, 2, 3], {1, 2, 3, 4}, {1: None, 2: None, 3: None}, TODAY)
        self.assertEqual((sorted(members), adds, drops), ([1, 2, 3], [], []))

    def test_cover_spreads_picks_over_topics(self):
        engine = lists.Engine.__new__(lists.Engine)
        a = lambda i, topic, s: ({"rid": i, "id": f"q{i}", "topic": topic, "difficulty": 1}, s)
        cands = [a(1, "dp", 10), a(2, "dp", 9), a(3, "dp", 8), a(4, "graphs", 6), a(5, "trees", 5)]
        plain = [info["id"] for info, _ in engine.pick(cands, 3, 1.0)]
        spread = [info["id"] for info, _ in engine.pick(cands, 3, 0.5)]
        self.assertEqual(plain, ["q1", "q2", "q3"])
        self.assertEqual(spread, ["q1", "q4", "q5"])
        self.assertEqual(spread, [info["id"] for info, _ in engine.pick(cands, 3, 0.5)])      # the same picks every time


class FixedLists(unittest.TestCase):
    SPEC = {"id": "x-2", "name": "X 2", "description": "words", "kind": "path", "scope": {"category": ["dsa"]}, "groups": [{"name": "A", "groups": [{"name": "A1", "questions": [{"id": "q2"}]}]}, {"name": "B", "questions": [{"id": "q1"}]}]}

    class Known:
        questions = {"q1": {"rid": 1}, "q2": {"rid": 2}, "q3": {"rid": 3}}

    def test_the_file_decides_the_questions_their_order_and_their_groups_and_all_are_core(self):
        row, groups, items, changes = lists.fixed_rows(self.SPEC, self.Known, None, "2026-11-09")
        self.assertEqual([i[2] for i in items], [2, 1])
        self.assertEqual([g[4] for g in groups], ["A", "A1", "B"])
        self.assertEqual([g[2] is None for g in groups], [True, False, True], "a sub-topic hangs under its topic")
        self.assertEqual(items[0][3], groups[1][0], "a question sits in its sub-topic")
        self.assertEqual({i[4] for i in items}, {1})
        self.assertEqual((row[8], row[9], changes), ("dsa", 2, []))

    def test_an_unchanged_list_keeps_its_date_and_an_edit_is_reported(self):
        prior = {"built_on": "2026-11-02", "order": [2, 1], "items": {2: (1, None), 1: (1, None)}, "changes": []}
        self.assertEqual(lists.fixed_rows(self.SPEC, self.Known, prior, "2026-11-09")[0][10], "2026-11-02")
        edited = {**prior, "order": [3, 2], "items": {3: (1, None), 2: (1, None)}}
        row, _, _, changes = lists.fixed_rows(self.SPEC, self.Known, edited, "2026-11-09")
        self.assertEqual(row[10], "2026-11-09")
        self.assertEqual({c[1:3] for c in changes}, {(1, "add"), (3, "drop")})

    def test_a_question_the_catalog_lost_stops_the_run(self):
        spec = {**self.SPEC, "groups": [{"name": "A", "questions": [{"id": "gone"}]}]}
        with self.assertRaises(lists.Stop):
            lists.fixed_rows(spec, self.Known, None, "2026-11-09")


class Easiest(unittest.TestCase):
    """The order `easiest`, through the whole of lists.build, on a small catalog."""
    #          id        rid  difficulty
    CATALOG = [("a-hard", 1, 3), ("b-easy", 2, 1), ("c-easy", 3, 1), ("d-medium", 4, 2), ("e-easy", 5, 1), ("f-expert", 6, 4)]

    def order(self, rule, study=None):
        with tempfile.TemporaryDirectory() as d:
            root = Path(d)
            (root / "catalog/list-rules").mkdir(parents=True)
            (root / "catalog/list-rules/x.yaml").write_text(rule)
            if study is not None:
                (root / "catalog/study-order").mkdir(parents=True)
                (root / "catalog/study-order/sql.yaml").write_text("".join(f"- {q}\n" for q in study))
            db = sqlite3.connect(":memory:")
            db.executescript((ROOT / "formats/catalog.sql").read_text())
            db.executemany("INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, difficulty, answer, status, modes) VALUES (?, ?, 'sql', 't', 't/k', 'T', '', ?, 'query', 'verified', 1)",
                           [(rid, qid, level) for qid, rid, level in self.CATALOG])
            facts = types.SimpleNamespace(pairs={}, tags={}, sightings=[], reports={})
            taxonomy = {"categories": [{"id": "sql", "name": "SQL", "tracks": [{"id": "t", "name": "T", "topics": ["k"]}]}], "round_kinds": []}
            lists.build(db, facts, root, taxonomy, {}, {}, NOW, TODAY, None)
            ids = dict((rid, qid) for qid, rid, _ in self.CATALOG)
            self.assertEqual(db.execute("SELECT count(*) FROM list_group").fetchone()[0], 0)
            self.assertEqual({r[0] for r in db.execute("SELECT DISTINCT gid FROM list_item")}, {None})
            return [ids[r] for (r,) in db.execute("SELECT rid FROM list_item ORDER BY pos")]

    RULE = "id: x\nname: Xx\nkind: category\nscope: {category: [sql]}\nsize: all\ncore: 1\norder: easiest\ngroup: none\n"

    def test_levels_go_in_order_and_the_study_order_decides_inside_a_level(self):
        self.assertEqual(self.order(self.RULE, ["f-expert", "e-easy", "a-hard", "c-easy", "d-medium", "b-easy"]), ["e-easy", "c-easy", "b-easy", "d-medium", "a-hard", "f-expert"])

    def test_a_question_missing_from_the_order_goes_last_in_its_level(self):
        self.assertEqual(self.order(self.RULE, ["c-easy", "d-medium", "a-hard", "f-expert", "e-easy"]), ["c-easy", "e-easy", "b-easy", "d-medium", "a-hard", "f-expert"])

    def test_an_id_the_catalog_lacks_does_nothing(self):
        self.assertEqual(self.order(self.RULE, ["gone", "c-easy", "not-yet", "b-easy", "e-easy"]), self.order(self.RULE, ["c-easy", "b-easy", "e-easy"]))

    def test_with_no_file_for_the_category_a_level_goes_by_id(self):
        self.assertEqual(self.order(self.RULE), ["b-easy", "c-easy", "e-easy", "d-medium", "a-hard", "f-expert"])

    def test_a_bad_study_order_file_stops_the_run(self):
        for label, text, name in (("empty", "", "sql"), ("only a comment", "# nothing yet\n", "sql"), ("an id twice", "- a\n- b\n- a\n", "sql"),
                                  ("a mapping", "a: 1\nb: 2\n", "sql"), ("numbers", "- 1\n- 2\n", "sql"), ("broken YAML", "- [a\n", "sql"),
                                  ("an entry that isn't an id", "- Not An Id\n", "sql"), ("named for no category", "- a\n", "nope")):
            with self.subTest(label), tempfile.TemporaryDirectory() as d:
                (Path(d) / "catalog/study-order").mkdir(parents=True)
                (Path(d) / f"catalog/study-order/{name}.yaml").write_text(text)
                with self.assertRaises(lists.Stop):
                    lists.load_study_order(d, {"sql"})

    def test_the_repo_study_order_files_load(self):
        taxonomy = yaml.safe_load((ROOT / "catalog/taxonomy.yaml").read_text())
        study = lists.load_study_order(ROOT, {c["id"] for c in taxonomy["categories"]})
        self.assertEqual(set(study), {"build", "debug-review", "fundamentals", "sql", "system-design"})

    def test_a_rule_in_the_repo_that_goes_easiest_first_has_no_groups(self):
        rules = [yaml.safe_load(p.read_text()) for p in (ROOT / "catalog/list-rules").glob("*.yaml")]
        for rule in rules:
            if rule.get("order") == "easiest":
                self.assertEqual(rule.get("group"), "none", rule["id"])
                self.assertNotIn("tree", rule, rule["id"])


class FlatFixedLists(unittest.TestCase):
    SPEC = {"id": "x-3", "name": "X 3", "kind": "path", "scope": {"category": ["sql"]}, "questions": [{"id": "hard"}, {"id": "easy-2"}, {"id": "easy-1"}]}

    class Known:
        questions = {"hard": {"rid": 1, "id": "hard", "category": "sql", "difficulty": 3}, "easy-1": {"rid": 2, "id": "easy-1", "category": "sql", "difficulty": 1},
                     "easy-2": {"rid": 3, "id": "easy-2", "category": "sql", "difficulty": 1}}
        study = {"sql": {"easy-2": 0, "easy-1": 1, "gone": 2}}

    def test_a_flat_list_writes_no_groups_and_goes_easiest_first_all_core(self):
        row, groups, items, changes = lists.fixed_rows(self.SPEC, self.Known, None, "2026-11-09")
        self.assertEqual(groups, [])
        self.assertEqual([i[2] for i in items], [3, 2, 1])
        self.assertEqual([i[1] for i in items], [0, 1, 2])
        self.assertEqual({i[3] for i in items}, {None})
        self.assertEqual({i[4] for i in items}, {1})
        self.assertEqual((row[8], row[9], changes), ("sql", 3, []))

    def test_a_flat_list_naming_a_question_the_catalog_lost_stops_the_run(self):
        with self.assertRaises(lists.Stop):
            lists.fixed_rows({**self.SPEC, "questions": [{"id": "gone"}]}, self.Known, None, "2026-11-09")

    def test_a_grouped_list_still_writes_its_groups_in_the_files_order(self):
        spec = {k: v for k, v in self.SPEC.items() if k != "questions"} | {"groups": [{"name": "A", "questions": [{"id": "hard"}]}, {"name": "B", "questions": [{"id": "easy-1"}]}]}
        _, groups, items, _ = lists.fixed_rows(spec, self.Known, None, "2026-11-09")
        self.assertEqual([g[4] for g in groups], ["A", "B"])
        self.assertEqual([(i[2], i[3]) for i in items], [(1, groups[0][0]), (2, groups[1][0])])


class TrackRules(unittest.TestCase):
    def test_a_track_rule_skips_what_it_excepts_and_a_track_too_small(self):
        class Known:
            tracks = {"big": {"name": "Big", "category": "c"}, "small": {"name": "Small", "category": "c"}, "held": {"name": "Held", "category": "c"}}
            questions = {f"b{i}": {"track": "big"} for i in range(3)} | {"s": {"track": "small"}} | {f"h{i}": {"track": "held"} for i in range(3)}
            known = {}
        rule = {"each": "track", "id": "x-{track}", "name": "{track}", "kind": "category", "scope": {"category": ["c"]}, "when": {"questions": 2}, "except": ["held"], "size": "all"}
        specs = lists.expand([rule], Known, {}, {}, None)
        self.assertEqual([s["id"] for s in specs], ["x-big"])
        self.assertNotIn("except", specs[0])


class Whole(unittest.TestCase):
    """The Publisher's own build, on its small test catalog, with Loop pages and lists in it."""

    @classmethod
    def setUpClass(cls):
        import test_publish
        cls.tp = test_publish
        cls.tmp = Path(tempfile.mkdtemp())
        cls.dist = test_publish.make_dist(cls.tmp / "dist")

    def build(self, name, previous=None, today=TODAY):
        folder = self.tmp / name
        folder.mkdir(exist_ok=True)
        if not (folder / "dist").exists():
            (folder / "dist").symlink_to(self.dist)
        evidence = folder / "evidence.db"
        if not evidence.exists():
            self.tp.make_evidence(evidence, reports=60)
        model.build(folder / "dist", ROOT, folder / "published.db", folder / "out", folder / "cache", NOW, evidence, today=today, previous=previous)
        return folder / "published.db"

    def shard(self, published, name, folder):
        import shards
        return shards.build_shards(published, folder)[name]

    def test_pages_and_lists_are_in_the_build_and_stay_the_same_week_to_week(self):
        first = self.build("a")
        db = sqlite3.connect(first)
        self.assertGreater(db.execute("SELECT count(*) FROM loop").fetchone()[0], 0)
        self.assertGreater(db.execute("SELECT count(*) FROM list_item").fetchone()[0], 0)
        self.assertEqual(db.execute("SELECT count(*) FROM list_change").fetchone()[0], 0)       # a first week has no changes
        prev = {"loops": str(self.shard(first, "loops", self.tmp / "sa")), "lists": str(self.shard(first, "lists", self.tmp / "sa")), "carry": False}
        again = sqlite3.connect(self.build("b", prev))
        for table in ("loop", "loop_round", "list", "list_item"):
            self.assertEqual(db.execute(f"SELECT * FROM {table} ORDER BY 1, 2").fetchall(), again.execute(f"SELECT * FROM {table} ORDER BY 1, 2").fetchall(), table)

    def test_an_hourly_run_copies_last_weeks_rows_even_when_the_evidence_moved(self):
        first = self.build("c")
        prev = {"loops": str(self.shard(first, "loops", self.tmp / "sc")), "lists": str(self.shard(first, "lists", self.tmp / "sc")), "carry": True}
        folder = self.tmp / "d"
        folder.mkdir()
        (folder / "dist").symlink_to(self.dist)
        self.tp.make_evidence(folder / "evidence.db", reports=30)
        model.build(folder / "dist", ROOT, folder / "published.db", folder / "out", folder / "cache", NOW, folder / "evidence.db", today="2026-11-09", previous=prev)
        a, b = sqlite3.connect(first), sqlite3.connect(folder / "published.db")
        for table in ("loop", "loop_stage", "list", "list_item"):
            self.assertEqual(a.execute(f"SELECT * FROM {table} ORDER BY 1, 2").fetchall(), b.execute(f"SELECT * FROM {table} ORDER BY 1, 2").fetchall(), table)

    def test_the_ladder_and_the_leak_scan_know_a_company_named_like_a_site(self):
        import gates
        db = sqlite3.connect(self.build("a"))
        self.assertGreater(db.execute("SELECT count(*) FROM ladder").fetchone()[0], 0)
        db.execute("UPDATE company SET name = 'Media.net' WHERE id = 'amazon'")
        db.execute("UPDATE q_stats SET top_companies = replace(top_companies, 'Amazon', 'Media.net')")
        db.execute("UPDATE list SET name = 'Media.net: plan'")
        gates.leak_scan(db)
        db.execute("UPDATE list SET name = 'see example.com'")
        with self.assertRaises(gates.Stop):
            gates.leak_scan(db)


if __name__ == "__main__":
    unittest.main()


class Review(unittest.TestCase):
    """Things a review found: gates, ids, ties, dates, and the questions that were merged into others."""

    def test_the_weeks_moves_may_shrink_without_stopping_a_run(self):
        import gates
        db = sqlite3.connect(":memory:")
        db.executescript((ROOT / "formats/catalog.sql").read_text())
        self.assertIn("list_change", gates.STATUS_DRIVEN)
        self.assertNotIn("list_change", gates.guarded_counts(db))
        self.assertIn("list_item", gates.counts(db))               # the lists themselves are still held to the limit

    def test_the_threshold_for_a_loops_rounds_is_passed_through(self):
        facts = read(self.evidence(lambda e: [e.report(rounds=WHOLE if i < 4 else WHOLE[:1]) for i in range(6)]))
        group = [r for r in facts.reports.values()]
        self.assertIsNone(loops.figures(group, "2024-01")["rounds"])                      # 4 whole loops: not enough to start with
        self.assertEqual(loops.figures(group, "2024-01", loops.KEEP_FULL)["rounds"], 4.0)    # enough to keep
        self.assertTrue(loops.figures(group, "2024-01", loops.KEEP_FULL)["kinds"].get("loop"))
        self.assertFalse(loops.figures(group, "2024-01")["kinds"].get("loop"))

    def evidence(self, fill):
        self.tmp = getattr(self, "tmp", None) or Path(tempfile.mkdtemp())
        e = Evidence(self.tmp / f"e{len(list(self.tmp.iterdir()))}.db")
        fill(e)
        return e.done()

    def test_two_plan_lists_never_share_an_id(self):
        page = lambda cid, family, band: {"head": {"cid": cid, "family": family, "band": band, "label": "x"}}
        # company "acme-swe" with no family, and company "acme" with family "swe": both would have been "acme-swe"
        company_ids = {"acme": (11, "Acme"), "acme-swe": (13, "Acme Swe")}
        pages = {1: page(11, "swe", None), 2: page(13, None, None)}
        rule = yaml_rule("each: loop\nid: plan-{key}\nname: '{company} {label}'\nkind: loop-plan\ndescription: A plan for this loop.\nsize: 30\n")
        engine = type("E", (), {"known": {}, "tracks": {}})()
        ids = [s["id"] for s in lists.expand([rule], engine, pages, company_ids, None)]
        self.assertEqual(len(set(ids)), 2, ids)
        import gates
        with self.assertRaises(gates.Stop):                                  # a clash that does happen stops the run with a sentence, not a bare exit
            lists.expand([rule, dict(rule, id="plan-acme--swe")], engine, pages, company_ids, None)

    def test_the_same_scores_give_the_same_picks_whatever_the_hash_seed(self):
        import subprocess
        code = """
import sys, types
sys.path.insert(0, HERE)
import lists
pairs = {(f"c{c}", f"q{q}"): [(f"2026-0{1 + (c * q) % 9}", (c + q) % 3 == 0)] * (1 + (c + q) % 4) for c in range(40) for q in range(30)}
e = lists.Engine.__new__(lists.Engine)
e.facts, e.now, e._global, e._level = types.SimpleNamespace(pairs=pairs, tags={}), "2026-11", {}, None
scores = e.global_scores("all")
cands = [({"rid": int(q[1:]), "id": q, "topic": "t" + str(int(q[1:]) % 5), "difficulty": 1}, s) for q, s in scores.items()]
print([i["id"] for i, _ in e.pick(cands, 12, 0.85)], sorted(scores.items())[:5])
""".replace("HERE", repr(str(HERE)))
        out = {seed: subprocess.run([sys.executable, "-I", "-c", code], env={"PYTHONHASHSEED": seed}, capture_output=True, text=True, cwd=str(HERE)) for seed in ("1", "2", "3")}
        for r in out.values():
            self.assertEqual(r.returncode, 0, r.stderr[-500:])
        self.assertEqual(len({r.stdout for r in out.values()}), 1, {k: v.stdout for k, v in out.items()})

    def test_a_contributed_pages_date_survives_being_read_back_from_a_shard(self):
        folder = Path(tempfile.mkdtemp())
        (folder / "catalog/loops").mkdir(parents=True)
        (folder / "catalog/loops/globex.yaml").write_text("company: globex\npages:\n  - family: swe\n    band: mid\n    stages:\n      - {stage: loop, minutes: 120, rounds: [{kind: dsa, minutes: 45, questions: [two-sum]}]}\n")
        first = loops.contributed(folder, TAXONOMY, {}, COMPANIES, RID, "2026-10-01", set(), {})
        written = folder / "published.db"
        db = sqlite3.connect(written)
        db.executescript((ROOT / "formats/catalog.sql").read_text())
        for page in first.values():
            loops.write_page(db, page)
        db.commit()
        db.close()
        previous = loops.read_previous(written, set(RID.values()))
        later = loops.contributed(folder, TAXONOMY, {}, COMPANIES, RID, TODAY, set(), previous)
        self.assertEqual(next(iter(later.values()))["head"]["changed_on"], "2026-10-01")
        (folder / "catalog/loops/globex.yaml").write_text("company: globex\npages:\n  - family: swe\n    band: mid\n    stages:\n      - {stage: loop, minutes: 150}\n")
        edited = loops.contributed(folder, TAXONOMY, {}, COMPANIES, RID, TODAY, set(), previous)
        self.assertEqual(next(iter(edited.values()))["head"]["changed_on"], TODAY)

    def test_a_rerun_on_the_same_day_keeps_the_days_moves_and_a_move_back_cancels_one(self):
        before = [(7, "add", "2026-11-08"), (8, "drop", "2026-11-08"), (9, "add", "2026-11-03"), (5, "add", "2026-10-01")]
        got = lists.merge_changes(before, adds=[], drops=[], today="2026-11-08")
        self.assertEqual(sorted(got), [(7, "add", "2026-11-08"), (8, "drop", "2026-11-08"), (9, "add", "2026-11-03")])      # the old one (a week ago) is gone, today's stay
        got = lists.merge_changes(before, adds=[8], drops=[7, 4], today="2026-11-08")
        self.assertEqual(sorted(got), [(4, "drop", "2026-11-08"), (9, "add", "2026-11-03")])             # 7 added then dropped, 8 dropped then added back: nothing happened
        self.assertEqual(lists.merge_changes([], [1], [2], "2026-11-08"), [(1, "add", "2026-11-08"), (2, "drop", "2026-11-08")])

    def test_a_question_merged_into_another_is_the_other_and_a_report_naming_both_counts_once(self):
        def fill(e):
            e.report(questions=[(0, "old-two-sum", "dsa", 0)])                                    # an old id: counts for two-sum
            e.report(questions=[(0, "old-two-sum", "dsa", 0), (1, "two-sum", "dsa", 0)])          # both ids: once
            e.report(questions=[(0, "two-sum", "dsa", 0), (1, "two-sum", "dsa", 0)])              # one id twice, as two sightings: twice, as in the counts
            e.report(questions=[(0, "old-two-sum", "dsa", 0)])
            e.report(questions=[(0, "gone-for-good", "dsa", 0)])                                  # an id nothing maps: left out
        path = self.evidence(fill)
        facts = facts_module.Facts(path, set(RID), set(COMPANIES), {"swe", "sre"}, {"mid"}, {"loop"}, former={"old-two-sum": "two-sum"})
        self.assertEqual(len(facts.pairs[("acme", "two-sum")]), 5)
        self.assertEqual({q for _, _, q, *_ in facts.sightings}, {"two-sum"})
        self.assertNotIn(("acme", "old-two-sum"), facts.pairs)
        bare = facts_module.Facts(path, set(RID), set(COMPANIES), {"swe", "sre"}, {"mid"}, {"loop"})
        self.assertEqual(len(bare.pairs[("acme", "two-sum")]), 3)                               # without the mapping the old ids are simply dropped

    def test_tags_on_a_merged_question_join_the_one_that_kept_it_with_the_freshest_window(self):
        path = self.evidence(lambda e: e.report())
        db = sqlite3.connect(path)
        db.executemany("INSERT INTO e_tag VALUES (?, ?, ?, ?)", [("acme", "old-two-sum", "30d", "low"), ("acme", "two-sum", "6mo", "high")])
        db.commit()
        db.close()
        facts = facts_module.Facts(path, set(RID), set(COMPANIES), {"swe"}, {"mid"}, {"loop"}, former={"old-two-sum": "two-sum"})
        self.assertEqual(facts.tags, {("acme", "two-sum"): ("30d", "low")})

    def test_a_company_folded_into_another_is_the_other_in_reports_and_tags(self):
        def fill(e):
            e.report(company="old-acme", questions=[(0, "two-sum", "dsa", 0)])
            e.report(company="acme", questions=[(0, "two-sum", "dsa", 0)])
        path = self.evidence(fill)
        db = sqlite3.connect(path)
        db.executemany("INSERT INTO e_tag VALUES (?, ?, ?, ?)", [("old-acme", "lru-cache", "6mo", "high"), ("acme", "lru-cache", "30d", "low")])
        db.commit()
        db.close()
        facts = facts_module.Facts(path, set(RID), set(COMPANIES), {"swe"}, {"mid"}, {"loop"}, company_former={"old-acme": "acme"})
        self.assertEqual({r.company for r in facts.reports.values()}, {"acme"})
        self.assertEqual(len(facts.pairs[("acme", "two-sum")]), 2)
        self.assertEqual(facts.tags, {("acme", "lru-cache"): ("30d", "low")})
        bare = facts_module.Facts(path, set(RID), set(COMPANIES), {"swe"}, {"mid"}, {"loop"})
        self.assertEqual(len(bare.reports), 1)                                      # without the mapping the old id is simply dropped


def yaml_rule(text):
    import yaml
    return yaml.safe_load(text)


class PlanNames(unittest.TestCase):
    def test_a_plan_name_names_the_company_once(self):
        import loops
        label = loops.label_of("acme", None, None, {}, {"role_families": [], "level_bands": []}, "Acme")
        name = "{company} plan: {label}".format(company="Acme", label=label)
        self.assertEqual(name, "Acme plan: All roles")
        self.assertEqual(name.count("Acme"), 1)
