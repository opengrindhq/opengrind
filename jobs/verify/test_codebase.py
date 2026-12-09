"""The Codebase check (codebase.py, codebase_chapter.py) on the tiny project in fixtures/codebase-tally, and on broken copies of it.

The whole check runs once in Python and Java (about ten seconds); each broken copy runs only the step that must catch it,
in Python alone.
"""
import json, shutil, sys, tempfile, unittest
from unittest import mock
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import codebase  # noqa: E402
import codebase_chapter  # noqa: E402
import codebase_names  # noqa: E402

FIXTURE = HERE / "fixtures/codebase-tally"
SCHEMAS, REGISTRY = codebase.load_schemas()
TAXONOMY = yaml.safe_load((HERE.parents[1] / "catalog/taxonomy.yaml").read_text())


class Fixture(unittest.TestCase):
    def setUp(self):
        self.tmp = Path(tempfile.mkdtemp(prefix="opengrind-codebase-"))
        self.dir = self.tmp / "codebase-tally"
        shutil.copytree(FIXTURE, self.dir)
        (self.dir / "statement.md").write_text("You have joined the team that owns a small word counter. The tests call Tally.\n")

    def tearDown(self):
        shutil.rmtree(self.tmp, ignore_errors=True)

    def edit(self, rel, change):
        path = self.dir / rel
        if path.suffix == ".json":
            tree = json.loads(path.read_text())
            change(tree)
            path.write_text(json.dumps(tree))
        elif path.suffix == ".yaml":
            tree = yaml.safe_load(path.read_text())
            change(tree)
            path.write_text(yaml.safe_dump(tree, sort_keys=False))
        else:
            path.write_text(change(path.read_text()))

    def static(self):
        c = codebase.Question(self.dir)
        return c, codebase.static_problems(c, SCHEMAS, REGISTRY, TAXONOMY)

    def ready(self):
        c, fails = self.static()
        self.assertEqual(fails, [])
        return c


class WholeCheck(Fixture):
    def test_the_fixture_passes_every_check_in_python_and_java(self):
        self.assertEqual(codebase.check(self.dir, SCHEMAS, REGISTRY, TAXONOMY), [])

    def test_fill_writes_a_long_answer_as_its_fingerprint_and_the_rest_as_values(self):
        for part in ("fix/examples.json", "scale/hidden.json"):
            self.edit(f"tests/{part}", lambda tests: [t.update(expected=None) for t in tests])
        self.assertEqual(codebase.check(self.dir, SCHEMAS, REGISTRY, TAXONOMY, fill=True, langs=["python"]), [])
        large = json.loads((self.dir / "tests/scale/hidden.json").read_text())[0]["expected"]
        self.assertEqual(set(large), {"sha256", "bytes"})
        self.assertEqual(json.loads((self.dir / "tests/fix/examples.json").read_text())[1]["expected"], [None, None, 2])


class Rules(Fixture):
    def test_a_held_back_word_in_a_brief_fails(self):
        self.edit("codebase.yaml", lambda b: b["phases"][0].update(brief="Words should be stored in lowercase, users say."))
        self.assertTrue(any("neverReveal 'lowercase'" in f for f in self.static()[1]))

    def test_a_held_back_word_in_an_example_id_or_a_comment_fails(self):
        self.edit("codebase.yaml", lambda b: b["bugs"][1]["neverReveal"].append("plum"))
        self.assertTrue(any("neverReveal 'plum' is in example fix-pear-then-plum" in f for f in self.static()[1]))
        self.edit("codebase.yaml", lambda b: b["bugs"][1].update(neverReveal=["missing word"]))
        self.edit("start/python/tally/words.py", lambda s: s.replace("    def count(self, word):", "    def count(self, word):  # a missing word fails here"))
        fails = self.static()[1]
        self.assertTrue(any("neverReveal 'missing word' is in a comment of start/python/tally/words.py" in f for f in fails), fails)

    def test_a_held_back_word_in_an_explain_key_fails(self):
        self.edit("codebase.yaml", lambda b: b.update(formats=["on-your-own"], phases=[{"id": "explain", "title": "Explain", "brief": "Say what the code does."}] + [{k: v for k, v in p.items() if k != "minutes"} for p in b["phases"]]))
        (self.dir / "tests/explain").mkdir()
        key = "It counts each spelling apart, because nothing makes a word lowercase."
        (self.dir / "tests/explain/questions.json").write_text(json.dumps([{"id": "spellings", "question": "What does add do with Apple and apple?", "key": key}]))
        fails = self.static()[1]
        self.assertTrue(any("neverReveal 'lowercase' is in the key of explain question spellings" in f for f in fails), fails)

    def test_a_file_named_in_pythons_form_fails_in_java(self):
        self.edit("codebase.yaml", lambda b: b["phases"][0].update(brief="Users say a word typed with capitals is counted apart. Read split.py first."))
        fails = self.static()[1]
        self.assertTrue(any("names split.py, which isn't in the project in java" in f for f in fails), fails)

    def test_a_marker_is_filled_in_for_each_language(self):
        self.edit("codebase.yaml", lambda b: b["phases"][0].update(brief="Users say a word typed with capitals is counted apart. Read {{file:split}} first, then {{path:split}}."))
        self.assertEqual(self.static()[1], [])

    def test_a_marker_with_no_name_in_a_language_fails(self):
        self.edit("codebase.yaml", lambda b: b["phases"][0].update(brief="Users say a word typed with capitals is counted apart. Read {{file:words}} first."))
        fails = self.static()[1]
        self.assertTrue(any("{{file:words}}, which has no name in java" in f for f in fails), fails)

    def test_a_test_that_calls_a_later_phases_method_fails(self):
        self.edit("tests/fix/hidden.json", lambda t: t.append({"id": "fix-hidden-total", "args": {"calls": ["Tally", "total"], "inputs": [[], []]}, "expected": None, "covers": ["typical"]}))
        self.assertTrue(any("arrives in the later phase build" in f for f in self.static()[1]))

    def test_a_large_test_outside_a_scale_phase_fails(self):
        big = {"id": "fix-hidden-big", "generator": "many_questions", "seed": 1, "timeMs": 1000, "expected": None, "covers": ["max-size"]}
        self.edit("tests/fix/hidden.json", lambda t: t.append(big))
        self.assertTrue(any("a large test belongs to a scale or speed-up phase" in f for f in self.static()[1]))

    def test_a_patch_that_does_not_apply_fails(self):
        self.edit("fixes/D2/python.patch", lambda s: s.replace("return self.counts[word.lower()]", "return nothing", 1))
        self.assertTrue(any(f.startswith("fixes/D2/python.patch: patch -p1 refuses it") for f in self.static()[1]))

    def test_a_test_named_by_two_bugs_fails(self):
        self.edit("codebase.yaml", lambda b: b["bugs"][1]["tests"].append("fix-apple-twice"))
        self.assertTrue(any("named by two bugs" in f for f in self.static()[1]))

    def test_code_reading_needs_an_explain_phase_first(self):
        self.edit("codebase.yaml", lambda b: b.update(formats=["code-reading"]))
        self.assertTrue(any("code-reading opens with an explain phase" in f for f in self.static()[1]))

    def test_a_phase_named_otherwise_names_its_kind(self):
        self.edit("codebase.yaml", lambda b: b["phases"][2].update(id="big-sheets"))
        self.assertTrue(any("phase big-sheets: name its kind" in f for f in self.static()[1]))

    def test_a_missing_java_project_fails(self):
        shutil.rmtree(self.dir / "wrong/list-scan/java")
        self.assertTrue(any("wrong/list-scan/ has ['python']" in f for f in self.static()[1]))

    def test_a_patch_is_a_unified_diff_applied_exactly(self):
        diff = "--- a/a.py\n+++ b/a.py\n@@ -1 +1 @@\n-x = 1\n+x = 2\n"
        self.assertEqual(codebase.apply_patch({"a.py": "x = 1\n"}, diff), {"a.py": "x = 2\n"})
        with self.assertRaises(ValueError):
            codebase.apply_patch({"a.py": "y = 1\n"}, diff)


class Dossier(Fixture):
    GOOD = {
        "schema": 1,
        "orientation": "Show the two files, then the tests view, and press Run once.",
        "minutes": {"inherited-project": {"intro": 3, "fix": 15, "build": 25, "scale": 15, "wrap-up": 2},
                    "on-your-own": {"intro": 3, "fix": 15, "build": 25, "scale": 15, "wrap-up": 2}},
        "probes": {"fix": [{"ask": "What does asking for a word nobody added give?", "listen": "Zero, not a crash."}],
                   "scale": [{"ask": "What does one question cost after a day of words?", "listen": "The same however many were added."}]},
        "watch": [{"id": "paste-then-nothing", "phase": "fix", "trap": "Pastes a reply whole and moves on.", "signals": ["big-paste"], "probe": "What changed in that file?"},
                  {"id": "list-walk", "phase": "scale", "trap": "Walks a list on every question.", "wrong": ["list-scan"], "probe": "How many words does a question look at?"}],
        "wrapUp": "Ask what they would change next, and where the assistant saved or cost time.",
        "neverReveal": ["dictionary"],
    }

    def setUp(self):
        super().setUp()
        self.put(self.GOOD)

    def put(self, dossier):
        (self.dir / "dossier.yaml").write_text(yaml.safe_dump(dossier, sort_keys=False))

    def change(self, edit):
        dossier = json.loads(json.dumps(self.GOOD))
        edit(dossier)
        self.put(dossier)
        return self.static()[1]

    def test_a_good_dossier_passes(self):
        self.assertEqual(self.static()[1], [])

    def test_a_shape_the_schema_refuses_fails(self):
        fails = self.change(lambda d: d["watch"][0].pop("signals"))
        self.assertTrue(any("dossier.yaml watch" in f for f in fails), fails)
        fails = self.change(lambda d: d.update(extra=1))
        self.assertTrue(any("dossier.yaml" in f for f in fails), fails)

    def test_minutes_cover_every_format_with_an_interviewer_and_sum_to_the_hour(self):
        fails = self.change(lambda d: d["minutes"].pop("on-your-own"))
        self.assertTrue(any("one entry for each format with an interviewer" in f for f in fails), fails)
        fails = self.change(lambda d: d["minutes"]["on-your-own"].pop("scale"))
        self.assertTrue(any("minutes on-your-own: the keys are" in f for f in fails), fails)
        fails = self.change(lambda d: d["minutes"]["on-your-own"].update(build=30))
        self.assertTrue(any("add up to 65, not 60" in f for f in fails), fails)
        fails = self.change(lambda d: d["minutes"]["inherited-project"].update(fix=20, build=20))
        self.assertTrue(any("minutes inherited-project: fix is 20, but codebase.yaml says 15" in f for f in fails), fails)

    def test_probes_and_watch_name_real_phases_and_wrong_versions(self):
        fails = self.change(lambda d: d["probes"].update(later=d["probes"]["fix"]))
        self.assertTrue(any("probes: later is not a phase" in f for f in fails), fails)
        fails = self.change(lambda d: d["watch"][0].update(phase="later"))
        self.assertTrue(any("watch paste-then-nothing: later is not a phase" in f for f in fails), fails)
        fails = self.change(lambda d: d["watch"][1].update(wrong=["no-such-version"]))
        self.assertTrue(any("wrong no-such-version is not in codebase.yaml" in f for f in fails), fails)
        fails = self.change(lambda d: d["watch"][1].update(id="paste-then-nothing"))
        self.assertTrue(any("watch: ids are unique" in f for f in fails), fails)

    def test_a_held_back_word_anywhere_the_interviewer_speaks_fails(self):
        places = [lambda d: d.update(orientation="Show the files, and say they should be lowercase."),
                  lambda d: d.update(wrapUp="Ask whether a KeyError was a surprise."),
                  lambda d: d["probes"]["fix"][0].update(ask="Does it make the words Lowercase?"),
                  lambda d: d["probes"]["fix"][0].update(listen="Says add lowercases the word."),
                  lambda d: d["watch"][0].update(trap="Never makes a word lowercase."),
                  lambda d: d["watch"][1].update(probe="Would a dictionary be quicker?")]
        for edit in places:
            fails = self.change(edit)
            self.assertTrue(any("neverReveal" in f and "dossier.yaml" in f for f in fails), fails)

    def test_held_back_words_are_read_the_way_the_voice_filter_reads_them(self):
        found = codebase.held_back_in
        self.assertEqual(found("It was getting truncated.", ["truncat"]), ["truncat"])
        self.assertEqual(found("The cellsBetween helper, or cells_between.", ["cells between"]), ["cells between"])
        self.assertEqual(found("Two kinds of floor divisions.", ["floor division"]), ["floor division"])
        self.assertEqual(found("Take it to base twenty-six.", ["base 26"]), ["base 26"])
        self.assertEqual(found("A tokenizer splits it.", ["tokenizer"]), ["tokenizer"])
        self.assertEqual(found("It was checked for the end of each log.", ["ends last"]), [])
        self.assertEqual(found("The last call ends first.", ["ends last"]), [])
        self.assertEqual(found("Whichever call ends last wins.", ["ends last"]), ["ends last"])
        self.assertEqual(found("It is a dictionary of words.", ["column number"]), [])


class Runs(Fixture):
    def test_a_failing_test_no_bug_names_fails_check_1(self):
        self.edit("codebase.yaml", lambda b: b["bugs"][0].update(tests=["fix-apple-twice"]))
        c = self.ready()
        self.assertEqual(codebase.start_problems(c, ["python"]),
                         ["start/python: fix-hidden-three-ways fails (a wrong answer), and no bug names it"])

    def test_a_patch_that_mends_another_bug_too_fails_check_2(self):
        c = self.ready()
        c.patched[("D1", "python")] = c.patched[(None, "python")]   # as if D1's patch mended D2 as well
        self.assertIn("fixes/D1/python.patch: fix-pear-then-plum passes after this fix, but another bug names it", codebase.fix_problems(c, ["python"]))

    # A check calibrated on a maintainer's Mac, which CI turns off (OPENGRIND_NO_MACHINE_CHECKS): the test turns it on to check it.
    @mock.patch.object(codebase, "MACHINE_CHECKS", True)
    def test_a_wrong_version_as_fast_as_the_reference_fails_check_4(self):
        shutil.rmtree(self.dir / "wrong/list-scan/python")
        shutil.copytree(self.dir / "solutions/python", self.dir / "wrong/list-scan/python")
        c = self.ready()
        self.assertEqual(codebase.wrong_problems(c, ["python"]), ["wrong/list-scan/python: passes scale-many-questions, which caughtBy names"])

    def test_a_wrong_version_that_does_not_load_catches_nothing(self):
        self.edit("wrong/list-scan/python/tally/words.py", lambda s: s.replace("def count(self, word):", "def count(self, word)"))
        c = self.ready()
        fails = codebase.wrong_problems(c, ["python"])
        self.assertEqual(len(fails), 1)
        self.assertTrue(fails[0].startswith("wrong/list-scan/python: doesn't load or run (compile)"), fails)

    def test_a_starting_project_that_does_not_load_fails_check_1(self):
        self.edit("start/python/tally/split.py", lambda s: s + "\nthis is not python\n")
        c = self.ready()
        self.assertTrue(codebase.start_problems(c, ["python"])[0].startswith("start/python: doesn't load or run"))

    def test_caught_by_may_differ_by_language_and_must_name_each(self):
        self.edit("codebase.yaml", lambda b: b["wrong"][0].update(caughtBy={"python": ["scale-many-questions"]}))
        self.assertTrue(any("a wrong version is caught in every language" in f for f in self.static()[1]))
        self.edit("codebase.yaml", lambda b: b["wrong"][0].update(caughtBy={"python": ["scale-many-questions"], "java": ["scale-many-questions"]}))
        self.assertEqual(codebase.wrong_problems(self.ready(), ["python"]), [])

    # A check calibrated on a maintainer's Mac, which CI turns off (OPENGRIND_NO_MACHINE_CHECKS): the test turns it on to check it.
    @mock.patch.object(codebase, "MACHINE_CHECKS", True)
    def test_a_reference_too_slow_for_its_limit_fails_check_4(self):
        # The times are given, not measured: a real run's speed is the machine's, and on a busy Mac a test timed out instead (28 Nov).
        self.edit("tests/scale/hidden.json", lambda t: t[0]["timeMs"].update(python=500))
        c = self.ready()
        timed = lambda c, lang, proj, sig, tests, memory=None: {t["id"]: {"value": None, "ms": 200 if "timeMs" in t else 1} for t in tests}
        with mock.patch.object(codebase, "run", timed):
            self.assertTrue(any("not under a third of its 500 ms" in f for f in codebase.reference_problems(c, ["python"])))
        quick = lambda c, lang, proj, sig, tests, memory=None: {t["id"]: {"value": None, "ms": 1} for t in tests}
        with mock.patch.object(codebase, "run", quick):
            self.assertFalse(any("not under a third" in f for f in codebase.reference_problems(c, ["python"])))

    def test_a_smaller_java_stack_reaches_the_harness(self):
        deep = {"id": "scale-hidden-deep", "args": {"calls": ["Tally", "count"], "inputs": [[], ["deep"]]}, "expected": [None, 0], "covers": ["trap"]}
        self.edit("tests/scale/hidden.json", lambda t: t.append(deep))
        self.edit("solutions/java/Tally.java", lambda s: s.replace("    public int count(String word) {\n",
                                                                     "    private int down(int n) { if (n == 0) return 0; long[] keep = {n, n + 1, n + 2}; return down(n - 1) + (int) (keep[2] - keep[1]) - 1; }\n\n    public int count(String word) {\n        down(200_000);\n"))
        c = self.ready()
        got = codebase.run(c, "java", c.reference["java"], c.signature(), [t for t in c.built if t["id"] == "scale-hidden-deep"])
        self.assertIn("error", got["scale-hidden-deep"], "200,000 frames fit 64 MB but not the phase's 8 MB")
        c.stack["scale"] = None
        got = codebase.run(c, "java", c.reference["java"], c.signature(), [t for t in c.built if t["id"] == "scale-hidden-deep"])
        self.assertNotIn("error", got["scale-hidden-deep"])


class Chapter(unittest.TestCase):
    PROJECTS = {"java": {"Queries.java": "public final class Queries {\n    public static String criticalPath(String t) {\n        return t;\n    }\n}\n"},
                "python": {"traces/queries.py": "def critical_path(t):\n    return t\n"}}
    B = {"formats": ["code-reading", "on-your-own"], "phases": [{"id": "explain", "kind": "explain", "title": "Explain"}, {"id": "fix", "kind": "fix", "title": "Fix"}]}

    def chapter(self, parts):
        return "".join(f'<section part="{p}" formats="{f}"><p>{body}</p></section>' for p, f, body in parts)

    def test_a_python_function_stands_for_a_java_method(self):
        ref = codebase_chapter.lc.read_reference(self.PROJECTS)
        found = codebase_chapter.code_of(ref, codebase_chapter.python_functions(self.PROJECTS["python"]), "Queries.criticalPath")
        self.assertEqual(found["python"], "def critical_path(t):\n    return t")

    def test_parts_are_orient_the_phases_and_traps_in_order(self):
        both = "code-reading on-your-own"
        good = self.chapter([("explain", both, "x"), ("fix", both, '<pre data-code="Queries.criticalPath"></pre>'), ("traps", both, "x")])
        fails = codebase_chapter.problems(good, self.B, self.PROJECTS, codebase.sd.OUTSIDE, codebase.sd.MATH)
        self.assertEqual([f for f in fails if "words" not in f], [])
        bad = self.chapter([("fix", both, "x"), ("explain", both, "x"), ("mistakes", "classic", "x")])
        fails = codebase_chapter.problems(bad, self.B, self.PROJECTS, codebase.sd.OUTSIDE, codebase.sd.MATH)
        for want in ("parts out of order", 'part "mistakes" is not a part', "names the format classic", "part traps is missing for code-reading"):
            self.assertTrue(any(want in f for f in fails), want)

    def test_build_fills_the_code_in_both_languages(self):
        html = self.chapter([("fix", "code-reading", '<pre data-code="Queries.criticalPath"></pre>')])
        built = codebase_chapter.build(html, self.B, self.PROJECTS)
        self.assertEqual(list(built), ["code-reading"])
        part = built["code-reading"]["parts"][0]
        self.assertEqual((part["part"], part["title"]), ("fix", "Fix"))
        self.assertIn('data-lang="python"', part["html"])


class BugPointers(unittest.TestCase):
    """A probe or trap that names a bug's file, function or input waits for it (after:), on a real pilot."""

    def test_the_pilots_bugs_are_pointed_at_by_their_inputs_files_and_functions(self):
        c = codebase.Question(HERE.parents[1] / "catalog/questions/codebase/spreadsheet-formulas")
        c.read()
        p = codebase.bug_pointers(c)
        self.assertTrue({"AZ", "AAA", "addresses", "column_number"} <= p["D1"])
        self.assertIn("cells_between", p["D2"])
        self.assertTrue(codebase.points_at("Where do AZ and AAA land?", "AZ"))
        self.assertFalse(codebase.points_at("Where does az land?", "AZ"))
        self.assertTrue(codebase.points_at("Look at Addresses.py", "addresses"))


class Names(unittest.TestCase):
    """The marker fill, on the table CodebaseNamesTests in the Mac app reads too: the two fills must agree."""
    TABLE = json.loads((HERE / "fixtures/codebase-names.json").read_text())

    def test_every_case_of_the_shared_table_fills_as_written(self):
        names = self.TABLE["names"]
        methods = [{"name": n, "params": [{"name": p} for p in params]} for n, params in names["calls"].items()]
        for case in self.TABLE["cases"]:
            for lang in codebase_names.LANGUAGES:
                self.assertEqual(codebase_names.render(case["text"], names, lang, methods), case[lang], f"{case['text']} in {lang}")

    def test_a_member_after_a_class_or_a_call_is_a_name_even_when_plain(self):
        java = {"A.java": "class SpanTree { void link() {} }"}
        self.assertEqual(codebase_names.unknown("`SpanTree.link` and `SpanTree.walk` and `.add(`", java), ["add", "walk"])
        self.assertEqual(codebase_names.unknown("No dots here, and e.g. a sentence.Then more", java), [])


if __name__ == "__main__":
    unittest.main()