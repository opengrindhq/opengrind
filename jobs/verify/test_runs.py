"""Stored runs: how a run is stepped, what its view shows, which runs a question's page holds. The questions here are
made for the tests in a temporary folder; the worked traces are the ones formats/examples holds.

    python -m unittest discover -s jobs/verify -p 'test_*.py'
"""
import json
import shutil
import sys
import tempfile
import unittest
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
sys.path.insert(0, str(HERE.parents[1] / "mac/tools/board-bench"))
import runs  # noqa: E402
import sheet  # noqa: E402

EXAMPLES = HERE.parents[1] / "formats/examples"


def trace_of(name):
    return json.loads((EXAMPLES / "traces" / f"{name}.json").read_text())


def write(path, text):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding="utf-8")


class Choosing(unittest.TestCase):
    def test_the_first_loop_that_gives_a_lesson_sized_walk_wins(self):
        self.assertEqual(runs.choose_walk(trace_of("daily-temperatures")), ({"steps": "loop", "loop": 0}, 5))
        self.assertEqual(runs.choose_walk(trace_of("two-sum")), ({"steps": "loop", "loop": 0}, 4))

    def test_a_function_that_calls_itself_or_a_helper_is_stepped_by_call(self):
        self.assertEqual(runs.choose_walk(trace_of("diameter")), ({"steps": "call", "fn": "depth"}, 13))

    def test_a_run_with_nothing_to_step_has_no_walk(self):
        t = trace_of("two-sum")
        t["frames"] = [{k: v for k, v in f.items() if k not in ("loop", "of")} for f in t["frames"]]
        self.assertIsNone(runs.choose_walk(t))

    def test_the_view_has_the_figures_the_hand_made_examples_have(self):
        """formats/examples/figures/run-view-*.json were made by hand from the rule; the rule in code must agree on which figures exist."""
        cases = {
            "daily-temperatures": ([("temperatures", "list<int>", {"form": "row"})], "run-view-daily-temperatures.json"),
            "two-sum": ([("nums", "list<int>", {"form": "row"}), ("target", "int", {"form": "card"})], "run-view-two-sum.json"),
            "islands": ([("grid", "grid<int>", {"form": "grid", "style": "matrix"})], "run-view-islands.json"),
            "diameter": ([("root", "tree<int>", {"form": "tree", "style": "binary"})], "run-view-diameter.json"),
        }
        for name, (params, view) in cases.items():
            doc = json.loads((EXAMPLES / "figures" / view).read_text())
            walk = {k: v for k, v in doc["data"]["run"].items() if k != "solution"}
            facts = {"params": [{"name": n, "type": t, "passed": True, "draw": d, "figure": n} for n, t, d in params]}
            self.assertEqual(runs.view_ids(trace_of(name), walk, facts), [f["id"] for f in doc["figures"]], name)

    def test_the_build_chooses_every_walk_of_the_conformance_set(self):
        """runs/choose.json is the build's file: the page never chooses a walk, the build does."""
        cases = json.loads((HERE / "conformance/runs/choose.json").read_text())["cases"]
        self.assertTrue(cases)
        for c in cases:
            got = runs.choose_walk(c["trace"])
            self.assertEqual(got and got[0], c["out"], c["id"])

    def test_the_build_asks_the_reference_so_the_two_cannot_drift(self):
        """The walk a page stores and the figures its sheet lists come from figure_format.choose_steps and run_reading.view, the
        same functions the conformance cases are written from, on every worked trace."""
        import figure_format as ff
        import run_reading as rr
        for path in sorted((EXAMPLES / "traces").glob("*.json")):
            trace = json.loads(path.read_text())
            walk = ff.choose_steps(trace)
            got = runs.choose_walk(trace)
            self.assertEqual(got and got[0], walk, path.name)
            if walk is None:
                continue
            run = {"solution": trace["solution"], "test": trace["test"], "args": {}, "expected": None, "walk": walk, "trace": trace}
            facts = {"params": []}
            want = rr.view(run, facts, "lesson")
            self.assertEqual(runs.view_of(run, facts)[0], want.get("shows"), path.name)


class Page(unittest.TestCase):
    """A question made for the test: a function with two solutions, one wrong idea, three examples and a hidden counterexample."""

    def setUp(self):
        self.root = Path(tempfile.mkdtemp())
        d = self.root / "catalog/questions/dsa/q-sum"
        write(self.root / "catalog/schema/rng.py", (HERE.parents[1] / "catalog/schema/rng.py").read_text())
        write(d / "question.yaml", yaml.safe_dump({"id": "q-sum", "signature": {"kind": "function", "name": "total", "returns": "list<int>",
                                                                              "params": [{"name": "nums", "type": "list<int>"}]}}))
        write(d / "statement.md", "Running totals.\n")
        write(d / "tests/examples.json", json.dumps([{"id": "example-1", "args": {"nums": [1, 2, 3]}, "expected": [1, 3, 6]},
                                                     {"id": "example-2", "args": {"nums": [4]}, "expected": [4]},
                                                     {"id": "example-3", "args": {"nums": [5, 5]}, "expected": [5, 10]}]))
        write(d / "tests/hidden.json", json.dumps([{"id": "trap", "args": {"nums": [2, 2, 2]}, "expected": [2, 4, 6]}]))
        write(d / "solutions/solutions.yaml", yaml.safe_dump({
            "approaches": [{"id": "slow", "code": {"python": "slow.py"}}, {"id": "fast", "optimal": True, "code": {"python": "fast.py"}}],
            "wrongApproaches": [{"id": "first-only", "counterexample": "trap", "code": "first-only.py"}]}))
        write(d / "solutions/fast.py", "def total(nums):\n    out = []\n    s = 0\n    for x in nums:\n        s += x\n        out.append(s)\n    return out\n")
        write(d / "solutions/slow.py", "def total(nums):\n    out = []\n    for i in range(len(nums)):\n        out.append(sum(nums[:i + 1]))\n    return out\n")
        write(d / "wrong/first-only.py", "def total(nums):\n    out = []\n    for x in nums:\n        out.append(nums[0] + x)\n    return out\n")
        self.dir = d

    def tearDown(self):
        shutil.rmtree(self.root)
        runs._cache.clear()

    def facts(self):
        return sheet.facts(self.dir, [])

    def test_the_first_solution_on_every_example_the_others_on_the_first_and_each_wrong_idea_on_its_counterexample(self):
        got = runs.runs_of(self.dir, self.facts())
        self.assertEqual([(e["solution"], e["test"]) for e in got["facts"]],
                         [("fast", "example-1"), ("first-only", "trap"), ("fast", "example-3"), ("slow", "example-1")])
        self.assertEqual(got["dropped"], [("fast", "example-2", "1 steps on this test")])   # a one-item input has one pass: not a run
        self.assertTrue(got["facts"][1]["wrong"])
        self.assertEqual([r["expected"] for r in got["runs"]], [[1, 3, 6], [2, 4, 6], [5, 10], [1, 3, 6]])
        self.assertEqual(got["runs"][1]["args"], {"nums": [2, 2, 2]})   # a hidden test's input travels with its run
        self.assertEqual(got["runs"][1]["trace"]["result"], [4, 4, 4])   # and a wrong idea's answer is not the expected one

    def test_every_run_fits_the_formats_and_is_the_judged_run(self):
        checks, got = runs.check_question(self.dir, self.facts(), twice=True)
        self.assertEqual([m for ok, m in checks if not ok], [])
        self.assertEqual(len(got["runs"]), 4)

    def test_a_solution_is_stepped_the_same_way_on_every_test(self):
        got = runs.runs_of(self.dir, self.facts())
        fast = [r["walk"] for r in got["runs"] if r["solution"] == "fast"]
        self.assertEqual(fast, [{"steps": "loop", "loop": 0}] * 2)

    def test_a_run_a_figure_steps_comes_right_after_the_first_so_the_cap_keeps_it(self):
        write(self.dir / "figures.yaml", yaml.safe_dump({"figures": [
            {"id": "slow-walk", "form": "rows", "rows": {}, "data": {"run": {"solution": "slow", "test": "example-3"}}},
            {"id": "first", "form": "rows", "rows": {}, "data": {"run": {"solution": "fast"}}}]}))
        got = runs.runs_of(self.dir, self.facts())
        self.assertEqual([(e["solution"], e["test"]) for e in got["facts"]],
                         [("fast", "example-1"), ("slow", "example-3"), ("first-only", "trap"), ("fast", "example-3"), ("slow", "example-1")])

    def test_a_figure_may_step_a_wrong_idea_on_its_counterexample(self):
        import figure_convert as fc
        ctx = fc.question_context(self.dir, [])
        self.assertIn("first-only", ctx["solutions"])
        self.assertEqual(ctx["tests"]["trap"]["args"], {"nums": [2, 2, 2]})
        self.assertEqual(set(ctx["tests"]), {"example-1", "example-2", "example-3", "trap"})   # no other hidden test

    def test_what_is_over_the_cap_is_left_out_in_order(self):
        old, runs.CAP = runs.CAP, 3000
        try:
            got = runs.runs_of(self.dir, self.facts())
        finally:
            runs.CAP = old
        self.assertLessEqual(got["bytes"], 3000)
        self.assertTrue(any("bytes a page's runs may take" in why for _, _, why in got["dropped"]))
        self.assertEqual(got["facts"][0]["solution"], "fast")

    def test_a_solution_whose_id_is_too_long_for_the_board_has_no_run(self):
        d = self.dir / "solutions/solutions.yaml"
        d.write_text(d.read_text().replace("id: slow", "id: " + "a-very-long-name-for-a-solution-" + "x"))
        got = runs.runs_of(self.dir, self.facts())
        self.assertNotIn("slow", {e["solution"] for e in got["facts"]})

    def test_a_question_that_is_neither_a_function_nor_a_class_has_no_run(self):
        facts = self.facts()
        facts["kind"] = "query"
        self.assertEqual(runs._runs_of(self.dir, facts)["runs"], [])

    def test_the_facts_hold_the_runs_and_the_page_asks_for_them(self):
        f = sheet.facts(self.dir, [], runs=True)
        self.assertEqual([e["solution"] for e in f["runs"]], ["fast", "first-only", "fast", "slow"])
        self.assertNotIn("runs", sheet.facts(self.dir, []))
        self.assertEqual(f["runs"][0]["shows"], ["nums", "out", "variables"])


class Replay(unittest.TestCase):
    def test_the_frames_taken_together_are_the_answer(self):
        self.assertIsNone(runs.replay_problem(trace_of("daily-temperatures")))

    def test_a_trace_that_says_something_else_is_found(self):
        t = trace_of("daily-temperatures")
        t["result"] = [9]
        self.assertIn("the run answered", runs.replay_problem(t))

    def test_a_class_run_is_checked_call_by_call(self):
        """Each call the test makes returns its own entry of the answers: one that disagrees in the middle is named."""
        t = {"format": 1, "solution": "s", "test": "t", "language": "python", "runtime": "python 3", "entry": "Box", "frames": [
            {"line": 2, "enter": {"fn": "__init__", "text": "Box()", "args": [["self", {"$": "o1"}]]}, "new": {"o1": {"kind": "object", "type": "Box", "fields": {}}}, "set": {"o1.n": 0}},
            {"line": 2, "exit": None},
            {"line": 5, "enter": {"fn": "put", "text": "put(3)", "args": [["self", {"$": "o1"}], ["x", 3]]}, "set": {"o1.n": 3}},
            {"line": 6, "exit": 3},
            {"line": 8, "enter": {"fn": "get", "text": "get()", "args": [["self", {"$": "o1"}]]}, "exit": 3}],
            "result": [None, 3, 3]}
        self.assertIsNone(runs.replay_problem(t))
        t["result"] = [None, 4, 3]
        self.assertEqual(runs.replay_problem(t), "the frames end put(3) with 3 and the run answered 4")
        t["result"] = [3, 3]
        self.assertIn("the frames make 3 calls", runs.replay_problem(t))
        t["result"] = [None, None, 3]   # a method that returns nothing answers null, whatever the code gave back
        self.assertIsNone(runs.replay_problem(t))


class Classes(unittest.TestCase):
    """A class question's runs: one test each, the constructor and every call, stepped a call the test makes at a time."""

    FOLDER = HERE.parents[1] / "catalog/questions/dsa/implement-trie-prefix-tree"

    def tearDown(self):
        runs._cache.clear()

    def test_a_design_question_whose_class_is_in_its_build_has_no_run(self):
        folder = HERE.parents[1] / "catalog/questions/system-design/lld/lld-digital-wallet"
        facts = sheet.facts(folder)
        self.assertEqual(facts["kind"], "class")
        self.assertEqual(runs.runs_of(folder, facts)["runs"], [])
        self.assertNotIn("runs", sheet.facts(folder, runs=True))

    def test_a_class_question_has_runs_stepped_by_the_calls_the_test_makes(self):
        got = runs.runs_of(self.FOLDER, sheet.facts(self.FOLDER))
        self.assertGreater(got["recorded"], 0)
        self.assertEqual(got["faults"], [])
        self.assertTrue(got["runs"])
        self.assertEqual({json.dumps(r["walk"]) for r in got["runs"]}, {'{"steps": "call"}'})
        for entry in got["facts"]:
            self.assertEqual(entry["by"], "call")
            self.assertNotIn("fn", entry)
        checks, _ = runs.check_question(self.FOLDER, sheet.facts(self.FOLDER))
        self.assertEqual([m for ok, m in checks if not ok], [])


if __name__ == "__main__":
    unittest.main()
