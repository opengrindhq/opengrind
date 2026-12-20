"""The figure format's standing rules, as tests that need no question in hand.

formats.py runs every worked example and every broken case. These are the few rules that must hold whatever the examples are:
a closed word has an example, a type of the catalog has a row, a path is followed into its type, and what a session may do is a
function of the room and of what the question has.

    python -m unittest discover -s jobs/verify -p 'test_*.py'
"""
import json
import sys
import unittest
from pathlib import Path

import yaml

sys.path.insert(0, str(Path(__file__).resolve().parent))
import figure_format as ff  # noqa: E402
import formats  # noqa: E402

EXAMPLES = ff.F / "examples"
INDEX = yaml.safe_load((EXAMPLES / "figures.yaml").read_text())["figures"]
DOCS = {entry["file"]: json.loads((EXAMPLES / "figures" / entry["file"]).read_text()) for entry in INDEX}
HAS = lambda **which: {name: name in which for name in ff.CUES["rights"]["has"]}  # noqa: E731


def codes(found):
    return {code for code, _, _ in found}


class ClosedWords(unittest.TestCase):
    def test_every_closed_word_has_an_example(self):
        self.assertEqual(formats.closed_words_unused(DOCS), [])

    def test_a_word_with_no_example_is_found(self):
        for name in DOCS:
            without = {k: v for k, v in DOCS.items() if k != name}
            if formats.closed_words_unused(without):
                return
        self.fail("no closed word rests on a single example, so the check was never seen to fail")

    def test_every_field_of_the_builder_has_an_example(self):
        self.assertEqual(formats.builder_fields_unused(DOCS), [])

    def test_the_schema_closes_no_list_figure_json_does_not_hold(self):
        self.assertEqual(ff.format_agrees(), [])

    def test_every_admission_names_an_example(self):
        for admitted in ff.RULES["admission"]["admitted"]:
            self.assertIn(admitted["example"], DOCS, admitted["how"])


class TypeTable(unittest.TestCase):
    def test_every_type_of_the_catalog_has_a_row_and_no_row_is_spare(self):
        self.assertEqual(formats.type_table_problems(formats.signature_types()), [])

    def test_an_unknown_type_is_a_plain_card(self):
        row, _ = ff.type_row("nobody<listed<this>>")
        self.assertEqual(row["draw"], {"form": "card"})
        self.assertEqual(ff.shape_of("nobody"), {"k": "any"})

    def test_a_type_inside_a_type_is_read(self):
        shape = ff.shape_of("list<tree<int>>")
        node = ff.step_shape(shape, "[0]")
        self.assertEqual(node["class"], "TreeNode")
        self.assertEqual(ff.path_shape(node, ["left", "right", "val"]), {"k": "number"})
        with self.assertRaises(LookupError):
            ff.path_shape(node, ["left", "value"])


class Paths(unittest.TestCase):
    def check(self, spec, holder, context, data=None):
        return ff.builder_problems(spec, "from", holder, data or {"test": "t"}, context)

    def test_a_path_is_followed_into_the_parameters_type(self):
        context = {"params": {"root": "narytree"}, "tests": {"t": {"args": {"root": []}}}}
        good = {"root": "{{in.root}}", "links": [{"at": "children"}], "label": "{{.val}}"}
        self.assertEqual(self.check(good, "tree", context), [])
        self.assertEqual(codes(self.check(good | {"label": "{{.name}}"}, "tree", context)), {"unbound-name"})
        self.assertEqual(codes(self.check(good | {"links": [{"at": "kids"}]}, "tree", context)), {"unbound-name"})

    def test_a_path_is_followed_into_a_tables_columns(self):
        context = {"tables": {"t1": ["a", "b"]}, "tests": {"t": {"args": {"t1": []}}}}
        self.assertEqual(self.check({"each": "{{in.t1}}", "pick": ["a", "[1]"]}, "grid", context), [])
        self.assertEqual(codes(self.check({"each": "{{in.t1}}", "pick": ["c"]}, "grid", context)), {"unbound-name"})

    def test_a_path_is_followed_into_a_given_value(self):
        data = {"given": {"m": {"x": {"n": 1}, "y": {"n": 2, "z": {"n": 3}}}}}
        spec = {"root": "{{given.m}}", "links": [{"at": "."}], "label": "{{.$key}}", "value": "{{.n}}"}
        self.assertEqual(self.check(spec, "tree", None, data), [])
        self.assertEqual(codes(self.check(spec | {"value": "{{.count}}"}, "tree", None, data)), {"unbound-name"})

    def test_a_run_has_no_type_until_it_is_replayed(self):
        data = {"run": {"solution": "s", "steps": "line"}}
        self.assertEqual(self.check({"each": "{{run.anything}}", "label": "{{.any.place}}"}, "strip", {}, data), [])


class Rights(unittest.TestCase):
    def test_no_track_has_an_entry(self):
        words = json.dumps(ff.CUES["rights"])
        for track in ("coding", "sql", "design", "build", "behavioural", "fundamentals"):
            self.assertNotIn(f'"{track}', words)

    def test_rights_follow_the_room_and_what_the_question_has(self):
        self.assertEqual(ff.rights("interview", HAS())["verbs"], {"note", "clear"})
        # try waits for the interview's silent try and for estimates: a lesson's and a debrief's with tests only.
        self.assertEqual(ff.rights("interview", HAS(estimates=True))["verbs"], {"note", "clear"})
        self.assertEqual(ff.rights("interview", HAS(tests=True))["verbs"], {"see", "put", "point", "clear", "note"})
        self.assertNotIn("try", ff.rights("lesson", HAS(estimates=True))["verbs"])
        self.assertIn("try", ff.rights("lesson", HAS(tests=True))["verbs"])
        self.assertNotIn("run", ff.rights("lesson", HAS(estimates=True))["verbs"])
        self.assertIn("draw", ff.rights("lesson", HAS())["verbs"])
        self.assertEqual(ff.rights("debrief", HAS(tests=True))["verbs"], ff.rights("lesson", HAS(tests=True))["verbs"])
        # A help room has a lesson's rights but try, which tries the reference with no run of theirs up, and draw, which a help
        # room gets once the solution is shown and it becomes a lesson; the rest it holds back until then is a
        # host check (reading.help). Its views are a lesson's.
        for has in (HAS(), HAS(tests=True), HAS(estimates=True), HAS(figures=True, stages=True)):
            help_, lesson = ff.rights("help", has), ff.rights("lesson", has)
            self.assertEqual(help_["verbs"], lesson["verbs"] - {"try", "draw"})
            self.assertEqual({k: v for k, v in help_.items() if k != "verbs"}, {k: v for k, v in lesson.items() if k != "verbs"})

    def test_the_drawers_values_follow_what_the_question_has(self):
        self.assertEqual(ff.rights("lesson", HAS(tests=True))["values"], "tests")
        self.assertEqual(ff.rights("lesson", HAS(estimates=True))["values"], "estimates")
        self.assertEqual(ff.rights("lesson", HAS(tests=True, estimates=True))["values"], "tests")
        self.assertEqual(ff.rights("lesson", HAS())["values"], "neither")
        self.assertTrue(ff.rights("lesson", HAS())["illustration"])
        self.assertFalse(ff.rights("interview", HAS())["illustration"])

    def test_a_drawer_states_values_only_where_the_question_has_neither(self):
        drawn = DOCS["drawer-derive.json"]
        self.assertEqual(ff.drawn_problems(drawn, {}, "lesson"), [])
        for context, room in (({"tests": {"t": {"args": {}}}}, "lesson"), ({"estimates": ["e"]}, "lesson"), (None, "lesson"), ({}, "interview")):
            self.assertEqual(codes(ff.drawn_problems(drawn, context, room)), {"no-right"})


class Numbers(unittest.TestCase):
    def test_a_drawers_text_holds_no_digit(self):
        drawn = dict(DOCS["drawer-output.json"])
        for title in ("Lights v2", "2 lights", "Lights²", "Lights ２"):
            self.assertEqual(codes(ff.drawn_problems(drawn | {"title": title})), {"typed-number"}, title)
        self.assertEqual(ff.drawn_problems(drawn | {"title": "Lights, version two"}), [])

    def test_one_shape_rule_reads_a_stored_text(self):
        self.assertEqual(ff.typed_numbers("10K rows, 5TB, 800M a day"), ["10", "5", "800"])
        self.assertEqual(ff.typed_numbers("p99 on v2 with MD5"), [])

    def test_a_formula_holds_no_number_of_its_own(self):
        self.assertEqual(ff.derived({"given": {"a": 6, "b": 3}, "derive": [{"name": "c", "formula": "a / b"}, {"name": "d", "formula": "c + a"}]}), {"c": 2.0, "d": 8.0})
        with self.assertRaises(ValueError):
            ff.derived({"given": {"a": 6}, "derive": [{"name": "c", "formula": "a * 7"}]})


class NoSpecialCase(unittest.TestCase):
    """Rules that once held a special case, a fixed name or a cap nobody named."""

    def test_a_view_is_refused_in_an_interview_wherever_it_sits_in_the_cue(self):
        for cue in ("see a as chart", "see a as chart named t", "put a = 3 2 as chart", "put a = x, b = y as table"):
            self.assertEqual(codes(ff.cue_problems(f"[BOARD {cue}]", "interview", HAS(tests=True))), {"no-right"}, cue)
        for cue in ("see a", "see a named t", 'put a = "plain as day"', "put a = null 3"):
            self.assertEqual(ff.cue_problems(f"[BOARD {cue}]", "interview", HAS(tests=True)), [], cue)

    def test_trys_numbers_are_read_against_the_learners_last_turn_alone(self):
        tag = "[BOARD try nums = 3 3, target = 6]"
        verdict = lambda turn, said=(): codes(ff.cue_verdicts(tag, "lesson", HAS(tests=True), said=list(said), turn=turn)[1])
        self.assertEqual(verdict("three, three and six"), set())
        self.assertEqual(verdict("3 and 3", said=["the target is 6"]), {"typed-number"})
        self.assertEqual(verdict(None), {"typed-number"})
        self.assertEqual(codes(ff.cue_verdicts('[BOARD try s = "ab12"]', "lesson", HAS(tests=True), said=[], turn="that word")[1]), set())

    def test_a_bare_value_is_never_a_word_a_cue_keeps(self):
        for word in ff.RULES["identity"]["kept"]:
            self.assertTrue(ff.cue_problems(f"[BOARD try a = {word}]"), word)
            self.assertEqual(ff.cue_problems(f'[BOARD try a = "{word}"]'), [], word)
        self.assertEqual(ff.cue_problems("[BOARD try a = total asked]"), [])

    def test_a_calls_own_argument_is_never_hidden_by_a_recorders_name(self):
        state = {"calls": [{"fn": "f", "text": "f(1)", "args": {"kids": 1, "out": 2}, "parent": None}, {"fn": "f", "text": "f(0)", "args": {"kids": 0, "out": 3}, "parent": 0, "out": 9}]}
        top = ff.calls_tree(state, "f")[0]
        self.assertEqual((top["kids"], top["out"], top["$kids"][0]["$out"]), (1, 2, 9))
        self.assertTrue(all(name.startswith("$") for name in set(top) - {"kids", "out"}))

    def test_a_row_of_the_type_table_is_used_when_a_used_row_is_made_of_it(self):
        self.assertEqual(formats.type_table_problems(formats.signature_types()), [])
        self.assertNotIn("employee", formats.signature_types())
        self.assertNotIn("employee", Path(formats.__file__).read_text().split("def type_table_problems")[1].split("\ndef ")[0])

    def test_no_list_of_a_figure_is_capped_by_a_number_nobody_named(self):
        source = Path(ff.__file__).read_text()
        for cap in ("400", "500"):
            self.assertNotRegex(source, rf"len\(\w+\) [<>]=? {cap}")
        self.assertEqual(len(ff.held({"heap": {}}, 10 ** 9)), ff.MOST_PARTS + 1)

    def test_every_limit_says_who_can_count_it(self):
        self.assertEqual({limit.get("for") for limit in ff.RULES["limits"]["list"]}, {"maker", "engine"})
        self.assertEqual(ff.LIMITS["sketch-words"]["for"], "maker")

    def test_a_path_reads_what_a_placeholder_reads(self):
        path = ff.sub_schema("path")
        for place in ("$out", "$call", "$kids", "$at", "$key", "name.$len", "[0].$last", '["a b"]', "."):
            self.assertEqual(list(path.iter_errors(place)), [], place)
            if place != ".":
                self.assertTrue(ff.PLACEHOLDER.match("." + place), place)
        for place in ("$loop", "upper(name)", "a + b", "{{.}}"):
            self.assertTrue(list(path.iter_errors(place)), place)

    def test_the_head_of_a_dotted_address_is_a_written_part(self):
        doc = json.loads(json.dumps(DOCS["stock-history.json"]))
        context = next(e for e in INDEX if e["file"] == "stock-history.json")["question"]
        doc["marks"][0]["at"] = ["nowhere.2"]
        self.assertEqual(codes(ff.problems(doc, context, "lesson")), {"bad-target"})

    def test_what_an_answer_is_follows_from_the_question(self):
        expected = {"columns": ["a"], "rows": [[1]]}
        table = {"tables": {"t1": ["a"]}, "tests": {"t": {"args": {"t1": []}, "expected": expected}}}
        self.assertEqual(ff.bound_shape("out.rows", {"test": "t"}, table)["k"], "list")
        function = {"returns": "int", "tests": {"t": {"args": {}, "expected": expected}}}
        with self.assertRaises(LookupError):
            ff.bound_shape("out.rows", {"test": "t"}, function)

    def test_no_closed_word_of_the_trace_is_one_languages(self):
        kinds = ff.TRACE["$defs"]["object"]["properties"]["kind"]["enum"]
        self.assertTrue(set(kinds) <= set(ff.TYPES["values"]), kinds)
        self.assertNotRegex(json.dumps(ff.TRACE), r"\bself\b|python|tuple|dict\b")



class ClassRuns(unittest.TestCase):
    """steps.choose: a class run (two calls the test makes or more) is stepped a call the test makes at a time."""

    @staticmethod
    def trace(name):
        return json.loads((EXAMPLES / "traces" / f"{name}.json").read_text())

    def test_a_class_run_is_stepped_by_the_calls_the_test_makes(self):
        for name in ("trie", "lru-cache"):
            t = self.trace(name)
            self.assertTrue(ff.class_run(t), name)
            self.assertEqual(ff.choose_steps(t), {"steps": "call"}, name)

    def test_a_function_that_calls_itself_is_chosen_as_before(self):
        t = self.trace("diameter")
        self.assertEqual(ff.bottom_calls(t), 1)
        self.assertFalse(ff.class_run(t))
        self.assertEqual(ff.choose_steps(t), {"steps": "call", "fn": "depth"})

    def test_a_class_answer_has_no_type_of_its_own(self):
        self.assertIs(ff.bound_shape("out", {}, {"returns": None}), ff.ANY)
        self.assertIsNot(ff.bound_shape("out", {}, {"returns": "list<int>"}), ff.ANY)


if __name__ == "__main__":
    unittest.main()
