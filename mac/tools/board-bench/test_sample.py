"""Tests for the board bench's sampler. Run: python -m unittest discover -s mac/tools/board-bench -p 'test_*.py'

Most tests build a small catalog in a temporary folder, so they say exactly what a rule does. The last class runs on
the real catalog: two draws on one tree give the same ids, and the dev and sealed sets share none.
"""
import copy
import io
import json
import shutil
import sys
import tempfile
import unittest
from collections import Counter
from contextlib import redirect_stdout
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import sample  # noqa: E402

RULES = sample.load_rules(sample.RULES)

TAXONOMY = {"categories": [
    {"id": "algo", "answer": "code", "tracks": [
        {"id": "lists", "topics": {"scan": "Scan", "sort": "Sort"}},
        {"id": "trees", "topics": {"walk": "Walk"}},
        {"id": "rare", "topics": {"odd": "Odd"}},
        {"id": "unused", "topics": {"none": "None"}},
    ]},
    {"id": "query", "answer": "query", "tracks": [{"id": "joins", "topics": {"inner": "Inner"}}]},
    {"id": "systems", "answer": "design", "tracks": [{"id": "big", "topics": {"web": "Web"}},
                                                    {"id": "small", "answer": "talk", "topics": {"parts": "Parts"}}]},
]}


def write(path, text):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding="utf-8")


def code_question(root, qid, track, topic, ptype="list<int>", value=None):
    d = root / "catalog/questions/algo" / qid
    write(d / "question.yaml", yaml.safe_dump({
        "id": qid, "domain": "algo", "task": f"Solve {qid}.", "topics": {"primary": f"{track}/{topic}"},
        "signature": {"kind": "function", "name": "f", "params": [{"name": "nums", "type": ptype}, {"name": "k", "type": "int"}],
                      "returns": "int"}}))
    write(d / "tests/examples.json", json.dumps([
        {"id": "example-1", "args": {"nums": value if value is not None else [4, 7, 9], "k": 2}, "expected": 3},
        {"id": "example-2", "args": {"nums": [1], "k": 1}, "expected": 1}]))
    write(d / "tests/hidden.json", json.dumps([{"id": "trap-one", "args": {"nums": [5, 5], "k": 3}, "expected": 0}]))
    write(d / "solutions/solutions.yaml", yaml.safe_dump({"wrongApproaches": [
        {"id": f"greedy-{qid}", "idea": "Take the first.", "counterexample": "trap-one", "say": "Try two fives."},
        {"id": "said-only", "idea": "Guess.", "counterexample": "A list where every value is the same."}]}))
    return d


def build_catalog(root):
    write(root / "catalog/taxonomy.yaml", yaml.safe_dump(TAXONOMY))
    for i in range(20):
        code_question(root, f"list-{i:02d}", "lists", "scan" if i % 2 else "sort")
    for i in range(8):
        code_question(root, f"tree-{i:02d}", "trees", "walk", ptype="tree<int>", value=[3, 1, None, 2])
    for i in range(3):
        code_question(root, f"rare-{i:02d}", "rare", "odd", ptype="string", value="abc")
    for i in range(6):
        d = root / "catalog/questions/query" / f"sql-{i:02d}"
        write(d / "question.yaml", yaml.safe_dump({"id": f"sql-{i:02d}", "domain": "query", "task": "Count rows.",
                                                   "topics": {"primary": "joins/inner"}, "output": {"columns": ["n"]}}))
        write(d / "schema.sql", "CREATE TABLE pets (pet_id INTEGER PRIMARY KEY, kind TEXT NOT NULL, age INTEGER);")
        write(d / "tests/datasets.yaml", yaml.safe_dump([
            {"id": "example-1", "kind": "example",
             "sql": "INSERT INTO pets (pet_id, kind, age) VALUES (1, 'cat', 3), (2, 'dog', 5);"}]))
        write(d / "tests/expected.json", json.dumps({"example-1": {"columns": ["n"], "rows": [[2]]}}))
    for i in range(10):
        d = root / "catalog/questions/systems/big" / f"web-{i:02d}"
        write(d / "question.yaml", yaml.safe_dump({"id": f"web-{i:02d}", "track": "big", "category": "web",
                                                   "task": "Design a site."}))
    d = root / "catalog/questions/systems/big/web-00"
    write(d / "solution.yaml", yaml.safe_dump({"estimation": {"assumptions": [
        {"id": "daily_people", "label": "People a day", "value": 25000000, "unit": "people"}]}}))
    for i in range(7):
        d = root / "catalog/questions/systems/small" / f"part-{i:02d}"
        write(d / "question.yaml", yaml.safe_dump({"id": f"part-{i:02d}", "track": "small", "category": "parts",
                                                   "task": "Talk it through."}))
    write(root / "mac/tools/board-bench/prompts/drawer.txt", "Draw what is asked. Use a list or a tree.")
    write(root / "formats/figure.schema.json", json.dumps({"properties": {"form": {"enum": ["strip", "tree"]}}}))


class Fake(unittest.TestCase):
    def setUp(self):
        self.root = Path(tempfile.mkdtemp())
        build_catalog(self.root)
        self.rules = copy.deepcopy(RULES)
        self.rules["dev"]["n"] = 10
        self.rules["sealed"]["n"] = 10
        self.rules["preflight"]["distinctive_share"] = 0.05  # 54 questions: a token in at most 2 of them

    def tearDown(self):
        shutil.rmtree(self.root)

    def population(self):
        return sample.load_population(self.root, self.rules)[0]

    def by_id(self, qid):
        return next(q for q in self.population() if q.id == qid)


class StrataTests(Fake):
    def test_strata_come_from_the_question_and_the_taxonomy(self):
        q = self.by_id("tree-03")
        self.assertEqual((q.category, q.subtopic, q.answer), ("algo", "trees", "code"))
        self.assertEqual(q.types, ("int", "tree"))
        self.assertEqual(self.by_id("sql-01").types, ("rows", "table"))
        self.assertEqual(self.by_id("web-04").types, ("none",))

    def test_a_track_answer_overrides_its_category(self):
        self.assertEqual(self.by_id("part-02").answer, "talk")
        self.assertEqual(self.by_id("web-02").answer, "design")

    def test_topic_level_is_a_rule_not_code(self):
        self.rules["strata"]["subtopic_level"] = "topic"
        self.assertEqual(self.by_id("list-03").subtopic, "lists/scan")


class DrawTests(Fake):
    def test_the_same_seed_gives_the_same_ids_in_the_same_order(self):
        pop = self.population()
        a, _ = sample.draw(pop, "s", 10)
        b, _ = sample.draw(list(reversed(pop)), "s", 10)
        self.assertEqual([q.id for q, _ in a], [q.id for q, _ in b])

    def test_another_seed_draws_other_questions(self):
        pop = self.population()
        a = {q.id for q, _ in sample.draw(pop, "one", 10)[0]}
        b = {q.id for q, _ in sample.draw(pop, "two", 10)[0]}
        self.assertNotEqual(a, b)

    def test_shares_follow_the_catalog_and_floors_cover_every_stratum_over_five(self):
        pop = self.population()
        picks, unsampled = sample.draw(pop, "s", 10)
        share = Counter(q.subtopic for q, why in picks if why == "share")
        # 54 questions: lists 20, trees 8, big 10, small 7, joins 6, rare 3 -> 3.7, 1.48, 1.85, 1.3, 1.11, 0.56
        self.assertEqual(sum(share.values()), 10)
        self.assertEqual(share["lists"], 4)
        drawn = {d: {v for q, _ in picks for v in q.strata(d)} for d in sample.DIMENSIONS}
        for dim in sample.DIMENSIONS:
            for value, k in Counter(v for q in pop for v in q.strata(dim)).items():
                if k > 5:
                    self.assertIn(value, drawn[dim], f"{dim} {value}")

    def test_a_small_stratum_can_be_missed_and_is_reported(self):
        pop = self.population()
        picks, unsampled = sample.draw(pop, "s", 1)
        missed = {(u["dimension"], u["stratum"]) for u in unsampled}
        if not any(q.subtopic == "rare" for q, _ in picks):
            self.assertIn(("subtopic", "rare"), missed)
        self.assertTrue(all("trees" != s for d, s in missed if d == "subtopic"))

    def test_weights_add_up_to_the_catalog(self):
        pop = self.population()
        picks, _ = sample.draw(pop, "s", 10)
        w = sample.weights(pop, picks)
        covered = {q.subtopic for q, _ in picks}
        self.assertAlmostEqual(sum(w.values()), sum(1 for q in pop if q.subtopic in covered), places=1)


class SealTests(Fake):
    def test_sealed_is_disjoint_from_dev_and_redraws_when_a_prompt_changes(self):
        dev, _ = sample.make(self.root, self.rules, "dev")
        sealed, _ = sample.make(self.root, self.rules, "sealed")
        self.assertFalse({q["id"] for q in dev["questions"]} & {q["id"] for q in sealed["questions"]})
        again, _ = sample.make(self.root, self.rules, "sealed")
        self.assertEqual(again["ids_sha256"], sealed["ids_sha256"])
        write(self.root / "mac/tools/board-bench/prompts/drawer.txt", "Draw what is asked.")
        changed, _ = sample.make(self.root, self.rules, "sealed")
        self.assertNotEqual(changed["seed"], sealed["seed"])

    def test_a_format_file_is_under_test_too(self):
        before, _ = sample.sealed_seed(self.root, self.rules)
        write(self.root / "formats/figure.schema.json", json.dumps({"properties": {"form": {"enum": ["strip"]}}}))
        self.assertNotEqual(before, sample.sealed_seed(self.root, self.rules)[0])

    def test_the_dev_size_is_fixed(self):
        with self.assertRaises(SystemExit):
            sample.make(self.root, self.rules, "dev", n=5)

    def test_a_sealed_summary_shows_no_ids(self):
        out = io.StringIO()
        with redirect_stdout(out):
            sample.main(["--root", str(self.root), "--rules", str(self.write_rules()), "draw", "sealed"])
        sealed, _ = sample.make(self.root, self.rules, "sealed")
        for q in sealed["questions"]:
            self.assertNotIn(q["id"], out.getvalue())

    def write_rules(self):
        path = self.root / "rules.json"
        path.write_text(json.dumps(self.rules))
        return path


class MomentTests(Fake):
    def moments(self, qid, seed="s"):
        return sample.moments(self.by_id(qid), seed)

    def test_example_wrong_ideas_and_opening_come_from_the_files(self):
        ms = self.moments("list-04")
        kinds = [m["kind"] for m in ms]
        self.assertEqual(kinds, ["opening", "example", "mutation", "wrong", "wrong"])
        example = ms[1]
        self.assertEqual((example["id"], example["input"], example["expected"]), ("example-1", {"nums": [4, 7, 9], "k": 2}, 3))
        wrong = {m["id"]: m["trap"] for m in ms if m["kind"] == "wrong"}
        self.assertEqual(wrong["greedy-list-04"], {"test": "trap-one", "input": {"nums": [5, 5], "k": 3}, "said": "Try two fives."})
        self.assertEqual(wrong["said-only"]["test"], None)
        self.assertEqual(wrong["said-only"]["said"], "A list where every value is the same.")

    def test_a_mutation_changes_one_value_and_keeps_its_type(self):
        m = next(m for m in self.moments("list-04") if m["kind"] == "mutation")
        before = dict(sample.leaves({"nums": [4, 7, 9], "k": 2}))
        after = dict(sample.leaves(m["input"]))
        diff = [p for p in before if before[p] != after[p]]
        self.assertEqual(len(diff), 1)
        self.assertIs(type(after[diff[0]]), type(before[diff[0]]))
        self.assertIsNone(m["expected"])

    def test_a_mutation_prefers_a_value_its_parameter_already_holds(self):
        m = next(m for m in self.moments("list-04") if m["kind"] == "mutation")
        if m["changed"]["at"][0] == "nums":
            self.assertIn(m["changed"]["to"], [4, 7, 9])

    def test_a_tree_keeps_its_gaps(self):
        m = next(m for m in self.moments("tree-01") if m["kind"] == "mutation")
        if m["changed"]["at"][0] == "nums":
            self.assertIsNone(m["input"]["nums"][2])

    def test_a_query_mutation_keeps_keys_and_takes_a_value_of_the_same_column(self):
        for seed in ("a", "b", "c", "d"):
            m = next(m for m in self.moments("sql-02", seed) if m["kind"] == "mutation")
            self.assertNotEqual(m["changed"]["column"], "pet_id")
            if m["changed"]["column"] == "kind":
                self.assertIn(m["changed"]["to"], ("cat", "dog"))
            self.assertIn("INSERT INTO pets", m["input"]["sql"])

    def test_an_estimate_is_said_aloud(self):
        m = next(m for m in self.moments("web-00") if m["kind"] == "estimate")
        self.assertEqual(m["said"], "People a day: about 25 million people")

    def test_a_question_with_nothing_but_a_task_gets_an_opening(self):
        self.assertEqual([m["kind"] for m in self.moments("part-01")], ["opening"])


class PreflightTests(Fake):
    def drawn(self, *ids):
        return [(self.by_id(i), self.moments_of(i)) for i in ids]

    def moments_of(self, qid):
        return sample.moments(self.by_id(qid), "s")

    def test_clean_prompts_pass(self):
        self.assertTrue(sample.preflight(self.root, self.rules, self.population(), self.drawn("list-04", "sql-01"))["ok"])

    def test_a_prompt_holding_a_wrong_idea_id_fails(self):
        write(self.root / "mac/tools/board-bench/prompts/voice.txt", "For example, the greedy-rare-01 idea fails.")
        got = sample.preflight(self.root, self.rules, self.population(), self.drawn("rare-01"))
        self.assertFalse(got["ok"])
        self.assertEqual({h["token"] for h in got["overlaps"]}, {"greedy-rare-01"})

    def test_a_prompt_holding_an_example_value_fails(self):
        write(self.root / "mac/tools/board-bench/prompts/voice.txt", "Say the estimate: 25000000 a day.")
        got = sample.preflight(self.root, self.rules, self.population(), self.drawn("web-00"))
        self.assertEqual({h["token"] for h in got["overlaps"]}, {"25000000"})

    def test_a_word_of_the_format_is_allowed(self):
        # "strip" is rare in the catalog but an enum of the format, so a prompt may say it.
        d = code_question(self.root, "strip-q", "rare", "odd", value=[1, 2])
        write(d / "tests/examples.json", json.dumps([{"id": "strip", "args": {"nums": [1, 2], "k": 1}, "expected": 1}]))
        write(self.root / "mac/tools/board-bench/prompts/voice.txt", "Use a strip.")
        got = sample.preflight(self.root, self.rules, self.population(), self.drawn("strip-q"))
        self.assertTrue(got["ok"], got["overlaps"])

    def test_a_common_word_is_not_distinctive(self):
        write(self.root / "mac/tools/board-bench/prompts/voice.txt", "Solve it, then say why. nums k")
        got = sample.preflight(self.root, self.rules, self.population(), self.drawn("list-04"))
        self.assertTrue(got["ok"], got["overlaps"])


class RealCatalogTests(unittest.TestCase):
    """The proposal's two promises, on today's tree."""

    def test_two_draws_agree_and_dev_and_sealed_are_disjoint(self):
        population, _ = sample.load_population(sample.REPO, RULES)
        dev = sample.dev_ids(population, RULES)
        seed, _ = sample.sealed_seed(sample.REPO, RULES)
        first, _ = sample.draw(population, seed, RULES["sealed"]["n"], RULES["strata"]["floor_above"], dev)
        second, _ = sample.draw(population, seed, RULES["sealed"]["n"], RULES["strata"]["floor_above"], dev)
        self.assertEqual([q.id for q, _ in first], [q.id for q, _ in second])
        self.assertFalse(dev & {q.id for q, _ in first})
        self.assertGreaterEqual(len(first), RULES["sealed"]["n"])


if __name__ == "__main__":
    unittest.main()
