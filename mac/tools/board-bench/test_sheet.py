"""Tests for the session sheet. Run: python -m unittest discover -s mac/tools/board-bench -p 'test_*.py'

Each test builds a small question in a temporary folder, so it says exactly what a rule does. The whole catalog is
proved by `sheet.py check`, which takes minutes and is not run here.
"""
import json
import re
import shutil
import sys
import tempfile
import unittest
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import sheet  # noqa: E402

ff = sheet.ff
LIBRARY = [("lamp", ["lamp", "light"]), ("door", ["door"])]


def write(path, text):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding="utf-8")


class Folder(unittest.TestCase):
    def setUp(self):
        self.root = Path(tempfile.mkdtemp())

    def tearDown(self):
        shutil.rmtree(self.root)

    def code_question(self, args=None, hidden=None, ptype="list<int>"):
        d = self.root / "q-code"
        write(d / "question.yaml", yaml.safe_dump({"id": "q-code", "signature": {"kind": "function", "name": "f", "returns": "int",
                                                                               "params": [{"name": "nums", "type": ptype}, {"name": "k", "type": "int"}]}}))
        write(d / "statement.md", "Each lamp is a number.\n")
        write(d / "tests/examples.json", json.dumps([{"id": "example-1", "args": args or {"nums": [4, 7, 9], "k": 2}, "expected": 3},
                                                     {"id": "example-2", "args": {"nums": [1], "k": 1}, "expected": 1}]))
        write(d / "tests/hidden.json", json.dumps([{"id": "trap-one", "args": hidden or {"nums": [8642, 9753], "k": 31415}, "expected": 0}]))
        write(d / "solutions/solutions.yaml", yaml.safe_dump({
            "approaches": [{"id": "slow-way", "code": {"python": "slow-way.py"}}, {"id": "fast-way", "optimal": True, "code": {"python": "fast-way.py"}}],
            "wrongApproaches": [{"id": "first-only", "counterexample": "trap-one"}]}))
        return sheet.Question(d)

    def design_question(self):
        d = self.root / "q-design"
        write(d / "question.yaml", yaml.safe_dump({"id": "q-design", "track": "x"}))
        write(d / "statement.md", "A door opens.\n")
        write(d / "solution.yaml", yaml.safe_dump({
            "estimation": {"assumptions": [{"id": "users_per_day", "label": "Users", "value": 2500000}],
                           "formulas": [{"id": "per_second", "label": "Per second", "formula": "users_per_day / DAY"}]},
            "figures": {"flat": {"kind": "bars", "bars": [{"label": "a", "value": "per_second"}]},
                        "parts": {"kind": "graph", "nodes": [{"id": "front"}, {"id": "store"}], "edges": [{"from": "front", "to": "store"}]}}}))
        return sheet.Question(d)

    def bare_question(self):
        d = self.root / "q-bare"
        write(d / "question.yaml", yaml.safe_dump({"id": "q-bare"}))
        write(d / "statement.md", "Tell a story.\n")
        return sheet.Question(d)


class WorkedLines(Folder):
    def test_every_line_parses_and_is_allowed_in_its_room(self):
        for q in (self.code_question(), self.design_question(), self.bare_question()):
            for room in sheet.ROOMS:
                s = sheet.Session(q, room, LIBRARY)
                for verb, cue in s.lines.items():
                    self.assertEqual(ff.cue_problems(sheet.tag(cue), room, q.has), [], f"{q.id} {room} {verb}: {cue}")
                    self.assertIn(verb, s.rights["verbs"])

    def test_values_come_from_the_first_example_and_never_a_hidden_test(self):
        s = sheet.Session(self.code_question(), "interview", LIBRARY)
        self.assertEqual(s.lines["put"], "put nums = 4 7 9")
        self.assertNotIn("try", s.lines)   # try is a lesson's for now
        self.assertEqual(sheet.Session(self.with_runs(self.code_question()), "lesson").lines["try"], "try example-2")
        self.assertNotIn("try", sheet.Session(self.code_question(), "lesson", LIBRARY).verbs, "no run to try")
        text = s.text()
        for hidden in ("8642", "9753", "31415"):
            self.assertNotIn(hidden, text)

    RUNS = [{"solution": "fast-way", "test": "example-1", "steps": 3, "by": "loop", "shows": ["nums", "variables"]},
            {"solution": "recursive-way", "test": "example-1", "steps": 7, "by": "call", "fn": "visit", "shows": ["nums", "calls"]},
            {"solution": "first-only", "test": "trap-one", "steps": 2, "by": "loop", "shows": ["nums"], "wrong": True}]

    def with_runs(self, q, runs=None):
        facts = sheet.facts_of(q, LIBRARY)
        facts["runs"] = list(self.RUNS if runs is None else runs)
        return facts

    def test_a_name_appears_but_never_a_hidden_tests_values(self):
        text = sheet.Session(self.with_runs(self.code_question()), "lesson").text()
        self.assertIn("first-only on trap-one, 2 steps, a pass of a loop each (nums), a wrong idea", text)
        self.assertNotIn("8642", text)

    def test_the_first_run_is_the_worked_line(self):
        s = sheet.Session(self.with_runs(self.code_question()), "lesson")
        self.assertEqual(s.lines["run"], "run fast-way on example-1")
        self.assertEqual(s.lines["step"], "step")
        self.assertEqual(s.lines["try"], "try example-2")

    def test_no_run_in_the_facts_means_no_verb_to_run_or_step(self):
        s = sheet.Session(self.code_question(), "lesson", LIBRARY)
        self.assertNotIn("run", s.verbs)
        self.assertNotIn("step", s.verbs)
        self.assertNotIn("Runs, for", s.text())

    def test_a_caller_that_records_keeps_run_and_step_with_no_run_of_the_pages(self):
        s = sheet.Session(self.code_question(), "lesson", LIBRARY, record=True)
        self.assertIn("run", s.verbs)
        self.assertIn("step", s.verbs)
        self.assertNotIn("run", s.lines)   # no run of the page's to name in a worked line
        self.assertNotIn("Runs, for", s.text())
        for room in ("interview",):
            self.assertNotIn("run", sheet.Session(self.code_question(), room, LIBRARY, record=True).verbs)   # a lesson's and a debrief's only

    def test_the_runs_line_says_what_a_step_is_and_what_the_run_shows_ranked_within_its_budget(self):
        many = [dict(self.RUNS[0], test=f"example-{n}") for n in range(1, 7)]
        text = sheet.Session(self.with_runs(self.code_question(), many), "lesson").text()
        line = next(x for x in text.split("\n") if "Runs, for" in x)
        self.assertEqual(line.count(" on example-"), 6, "every run, while the line holds them")
        self.assertIn("fast-way on example-1, 3 steps, a pass of a loop each (nums, variables); ", line)
        # Each solution's first run comes before another test of a solution listed already, so a cut never hides a solution.
        ranked = many[:2] + [dict(self.RUNS[0], solution="other-way")]
        line = next(x for x in sheet.Session(self.with_runs(self.code_question(), ranked), "lesson").text().split("\n") if "Runs, for" in x)
        self.assertLess(line.index("other-way on"), line.index("fast-way on example-2"))
        # Past the budget the rest are counted, not listed.
        lots = [dict(self.RUNS[0], test=f"example-{n}") for n in range(1, 40)]
        line = next(x for x in sheet.Session(self.with_runs(self.code_question(), lots), "lesson").text().split("\n") if "Runs, for" in x)
        self.assertIn(sheet.say("runsLeft", count=39 - line.count(" on example-")), line)
        self.assertLess(line.count(" on example-"), 39)
        calls = sheet.Session(self.with_runs(self.code_question()), "lesson").text()
        self.assertIn("recursive-way on example-1, 7 steps, a call of visit each (nums, calls); ", calls)

    def test_an_interview_never_names_a_run(self):
        s = sheet.Session(self.with_runs(self.code_question()), "interview")
        self.assertNotIn("run", s.verbs)
        self.assertNotIn("Runs, for", s.text())

    def test_a_verb_with_nothing_to_name_gets_no_line(self):
        s = sheet.Session(self.code_question(), "lesson", LIBRARY)
        self.assertNotIn("show", s.lines)       # no menu figure
        self.assertEqual(s.skipped["show"], "no-menu")
        s = sheet.Session(self.code_question(args={"nums": {"a": 1}, "k": 2}, ptype="map"), "interview", LIBRARY)
        self.assertEqual(s.lines["put"], "put k = 2")   # a map can't be written as values; the next parameter can

    def test_add_needs_a_second_group_and_a_put_is_one_the_reference_makes(self):
        q = self.design_question()
        s = sheet.Session(q, "lesson", LIBRARY)
        menu = next(f for f in s.f["figures"] if f["id"] == "parts")
        self.assertEqual("add" in s.lines, len(menu["groups"]) > 1)   # show puts up the first group
        self.assertFalse(sheet.puts("put nums = 1 2 / 3 4", self.code_question(ptype="list<int>")))   # one row: no /
        self.assertTrue(sheet.puts("put nums = 1 2 3", self.code_question(ptype="list<int>")))

    def test_a_text_is_quoted_with_its_brackets_escaped(self):
        s = sheet.Session(self.code_question(args={"nums": "a[b]\"c", "k": 2}, ptype="string"), "interview", LIBRARY)
        self.assertEqual(s.lines["put"], 'put nums = "a\\x5bb\\x5d\\x22c"')

    def test_estimates_bind_by_name_and_try_an_assumption(self):
        q = self.design_question()
        s = sheet.Session(q, "lesson", LIBRARY)
        self.assertNotIn("try", s.lines)   # try on estimates is not built yet
        self.assertEqual(s.lines["show"], "show parts")   # the first figure that names two parts
        self.assertEqual(s.lines["bracket"], 'bracket parts:front to parts:store "both"')
        self.assertEqual(sheet.Session(q, "interview", LIBRARY).verbs, ["clear", "note"])
        self.assertIn("{{per_second}}", sheet.drawer_sheet(q, "lesson", LIBRARY))

    def test_an_interview_with_nothing_to_run_or_bind_has_only_a_note(self):
        s = sheet.Session(self.bare_question(), "interview", LIBRARY)
        self.assertEqual(s.verbs, ["clear", "note"])
        self.assertIn("Verbs: none.", sheet.Session(self.bare_question(), "interview", [], library=LIBRARY).text())
        self.assertIn("never asked", sheet.drawer_sheet(self.bare_question(), "interview", LIBRARY))

    def test_pictures_are_the_ones_the_question_names(self):
        self.assertEqual(sheet.Session(self.code_question(), "lesson", LIBRARY).lines["picture"], "picture lamp")
        self.assertNotIn("picture", sheet.Session(self.bare_question(), "lesson", LIBRARY).lines)

    def test_common_picture_names_do_not_offer_a_picture(self):
        self.assertEqual(sheet.pictures_named("Choose a target person in each group and play a key under a lamp.", [("group", ["group"]), ("lamp", ["lamp"]), ("key", ["key"]), ("person", ["person"]), ("play", ["play"]), ("target", ["target"])], 6), ["lamp"])


class Facts(Folder):
    """The sheet renders from a question's facts alone (formats/board.schema.json facts), so another language renders the same text."""

    def query_question(self):
        d = self.root / "q-query"
        write(d / "question.yaml", yaml.safe_dump({"id": "q-query"}))
        write(d / "statement.md", "Count the rows.\n")
        write(d / "schema.sql", "CREATE TABLE shelf (id INTEGER, label TEXT);\n")
        write(d / "tests/datasets.yaml", yaml.safe_dump([{"id": "example-1", "kind": "example", "sql": "INSERT INTO shelf VALUES (1, 'a'), (2, 'b');"}]))
        write(d / "tests/expected.json", json.dumps({"example-1": {"columns": ["n"], "rows": [[2]]}}))
        write(d / "solutions/solutions.yaml", yaml.safe_dump({"approaches": [{"id": "count-all", "file": "count-all.sql"}]}))
        write(d / "solutions/count-all.sql", "SELECT COUNT(*) AS n FROM shelf;\n")
        return sheet.Question(d)

    def questions(self):
        return (self.code_question(), self.design_question(), self.bare_question(), self.query_question())

    def round_trip(self, q):
        return json.loads(sheet.as_json(sheet.facts_of(q, LIBRARY)))

    def test_facts_fit_the_board_schema_and_survive_json(self):
        import jsonschema
        board = json.loads((sheet.REPO / "formats" / "board.schema.json").read_text(encoding="utf-8"))
        check = jsonschema.Draft202012Validator({"$ref": "#/$defs/facts", "$defs": board["$defs"]})
        for q in self.questions():
            f = self.round_trip(q)
            self.assertEqual([e.message for e in check.iter_errors(f)], [], q.id)
            self.assertEqual(f, sheet.facts_of(q, LIBRARY), q.id)

    def test_the_sheet_from_facts_is_the_sheet_from_the_question(self):
        for q in self.questions():
            f = self.round_trip(q)
            for room in sheet.ROOMS:
                self.assertEqual(sheet.Session(f, room).text(), sheet.Session(q, room, LIBRARY).text(), f"{q.id} {room}")

    def test_a_query_question_has_its_tables_and_its_answer(self):
        f = self.round_trip(self.query_question())
        self.assertEqual(f["kind"], "query")
        self.assertEqual(f["example"]["tables"]["shelf"], {"columns": ["id", "label"], "rows": [[1, "a"], [2, "b"]]})
        self.assertEqual(f["example"]["out"], {"columns": ["n"], "rows": [[2]]})
        self.assertEqual(f["put"], ["shelf", '1 "a" / 2 "b"'])

    def test_the_sheet_names_only_the_verbs_the_caller_allows(self):
        f = self.round_trip(self.code_question())
        client = sheet.CLIENT["verbs"]
        for room in sheet.ROOMS:
            s = sheet.Session(f, room, client)
            self.assertTrue(set(s.verbs) <= set(client) & s.rights["verbs"], room)
            room_line = sheet.say("room", room=room, about=sheet.CUES["rights"]["rooms"][room])
            text = s.text().replace(room_line, "", 1)   # the room's own words are cues.json's, not the sheet's
            for verb in set(sheet.VERBS) - set(client):
                self.assertNotRegex(text, rf"\b{verb}\b", f"{room} names {verb}")
        none = sheet.Session(f, "lesson", [])
        self.assertEqual(none.verbs, [])
        self.assertIn("Verbs: none.", none.text())

    def test_a_session_that_draws_when_asked_says_so_once(self):
        f = self.round_trip(self.code_question())
        asked = sheet.Session(f, "interview", sheet.CLIENT["verbs"], "asked").text()
        always = sheet.Session(f, "interview", sheet.CLIENT["verbs"]).text()
        self.assertEqual(asked.count(sheet.SHEET["asked"]), 1)
        self.assertEqual(asked.replace(sheet.SHEET["asked"] + "\n", "", 1), always)
        self.assertNotIn(sheet.SHEET["asked"], sheet.Session(f, "interview", [], "asked").text())

    def test_numbers_are_written_in_positional_form(self):
        big, small = 1e16, 1.5e-7
        q = self.code_question(args={"nums": [big, small], "k": 2}, ptype="list<float>")
        self.assertEqual(sheet.facts_of(q, LIBRARY)["put"][1], f"{sheet.ff.number_text(big)} {sheet.ff.number_text(small)}")
        self.assertNotIn("e", sheet.facts_of(q, LIBRARY)["put"][1])

    def test_the_library_is_the_pages(self):
        pics = json.loads(sheet.PICTURES.read_text(encoding="utf-8"))["pictures"]
        self.assertEqual(sheet.PICTURES.relative_to(sheet.REPO).parts[:2], ("mac", "board"))
        self.assertEqual({n for n, _ in sheet.load_library()}, {sheet.slug(p["name"]) for p in pics if sheet.slug(p["name"])})

    def test_render_and_twin_agree_and_twin_finds_a_difference(self):
        facts = self.root / "facts.jsonl"
        facts.write_text("".join(sheet.as_json({"id": q.id, "facts": sheet.facts_of(q, LIBRARY)}) + "\n" for q in self.questions()), encoding="utf-8")
        rendered = self.root / "rendered.jsonl"
        import contextlib
        import io
        out = io.StringIO()
        with contextlib.redirect_stdout(out):
            self.assertEqual(sheet.main(["render", "--facts", str(facts), "--room", "lesson", "--verbs", ",".join(sheet.CLIENT["verbs"])]), 0)
        rendered.write_text(out.getvalue(), encoding="utf-8")
        rows = sheet.read_lines(rendered)
        self.assertEqual(len(rows), len(self.questions()))
        self.assertEqual(sheet.twin(rows, {r["id"]: r["facts"] for r in sheet.read_lines(facts)}), [])
        rows[0]["text"] += "x"
        diffs = sheet.twin(rows, {r["id"]: r["facts"] for r in sheet.read_lines(facts)})
        self.assertEqual([d["id"] for d in diffs], [rows[0]["id"]])


class ReachWords(unittest.TestCase):
    """A figure with no part ids: its places count across every strip, and its words come from every strip (R8)."""

    @staticmethod
    def row(*strips):
        return {"strips": [{"cells": cells} for cells in strips]}

    @staticmethod
    def letters(text):
        return [{"text": c} for c in text]

    def test_places_count_every_cell_of_every_strip(self):
        got = sheet.reach_words(self.row(self.letters("ABC"), self.letters("DEF"), self.letters("GHI")))
        self.assertEqual(got["cells"], 9)
        self.assertEqual(got["quotes"], list("ADGBEHCFI"))

    def test_strips_of_different_lengths_all_count(self):
        got = sheet.reach_words(self.row(self.letters("ab"), self.letters("cdefg")))
        self.assertEqual(got["cells"], 7)

    def test_every_strip_offers_words_even_when_the_first_has_many(self):
        got = sheet.reach_words(self.row(self.letters("abcdefghij"), self.letters("xyz")))
        self.assertLessEqual(len(got["quotes"]), sheet.QUOTES_ON_SHEET)
        self.assertTrue({"x", "y", "z"} <= set(got["quotes"]))

    def test_words_stay_within_the_sheets_budget(self):
        long = [{"text": "w" * 15 + str(i)} for i in range(6)]
        got = sheet.reach_words(self.row(long))
        self.assertEqual(len(got["quotes"]), 2)
        self.assertLessEqual(sum(map(len, got["quotes"])), sheet.QUOTE_CHARS)

    def test_a_strip_made_from_a_value_gives_no_count_but_the_others_still_give_words(self):
        got = sheet.reach_words(self.row(self.letters("ab"), "{{given.xs}}"))
        self.assertNotIn("cells", got)
        self.assertEqual(got["quotes"], ["a", "b"])

    def test_unquotable_words_are_not_offered(self):
        got = sheet.reach_words(self.row([{"text": 'say "hi"'}, {"text": "{{x}}"}, {"text": "ok"}]))
        self.assertEqual(got["quotes"], ["ok"])
        self.assertEqual(got["cells"], 3)

    def test_the_wording_says_places_are_counted_across_the_strips(self):
        facts = {"id": "letters", "parts": [], "groups": [], "caption": None, "labels": [], "adds": [], "cells": 9, "quotes": list("ABCDEFGHI")}
        self.assertIn("0..8 by place across the strips", sheet.say("menuCells", last=8))
        self.assertEqual(sheet.reach_words(self.row(*[self.letters(r) for r in ("ABC", "DEF", "GHI")]))["cells"], facts["cells"])


class Roles(unittest.TestCase):
    """A figure written in format 1: its title names it, and each group says its role and label."""

    FIG = {"id": "steps-up", "form": "network", "title": "Reading a page twice", "caption": "The cache answers the second read",
           "reveal": [{"id": "seen", "role": "example", "label": "two reads"}, {"id": "start", "role": "setup"},
                      {"id": "faster", "role": "answer", "label": 'the "fast" path'}],
           "network": {"nodes": [{"id": "ask"}, {"id": "store"}, {"id": "cache", "reveal": "faster"}]}}

    def test_the_title_names_it_and_each_group_has_its_role(self):
        got = sheet.menu_words(self.FIG, ["ask", "store", "cache"])
        self.assertEqual(got["caption"], "Reading a page twice")
        self.assertEqual(got["roles"], [["seen", "example", "two reads"], ["start", "setup", None], ["faster", "answer", None]])

    def test_a_figure_with_no_role_has_none(self):
        fig = {**self.FIG, "reveal": [{"id": "seen"}, {"id": "faster"}]}
        self.assertNotIn("roles", sheet.menu_words(fig, ["ask"]))
        self.assertEqual(sheet.roles_of({**self.FIG, "reveal": [{"id": "a", "role": "setup"}, {"id": "b"}]})["roles"][1], ["b", "answer", None])

    def test_the_sheet_says_each_role_and_when_it_goes_up(self):
        facts = json.loads((sheet.CONFORMANCE / "01.json").read_text(encoding="utf-8"))["facts"]
        facts["figures"] = [{"id": "steps-up", "parts": ["ask", "cache"], "groups": ["seen", "start", "faster"], "caption": "Reading a page twice",
                             "labels": [], "adds": [["faster", ["cache"]]], "roles": [["seen", "example", "two reads"], ["start", "setup", None], ["faster", "answer", None]]}]
        facts["has"] = {**facts["has"], "figures": True}
        text = sheet.Session(facts, "lesson").text()
        self.assertIn('- steps-up: Reading a page twice (parts ask, cache; groups seen (example, "two reads"), start (setup), faster (answer) adds cache)', text)
        self.assertIn(sheet.WORDS["roles"], text)
        self.assertNotIn(sheet.WORDS["rolesHeld"], text)

    def test_an_interview_lists_only_example_groups_and_their_parts(self):
        figures = [{"id": "steps-up", "parts": ["ask", "cache"], "groups": ["seen", "faster"], "caption": "Reading a page twice",
                    "labels": [["cache", "Page cache"]], "adds": [["faster", ["cache"]]], "cells": 4, "quotes": ["hit"],
                    "roles": [["seen", "example", "two reads"], ["faster", "answer", None]]},
                   {"id": "design", "parts": ["a"], "groups": ["start"], "caption": None, "labels": [], "adds": [], "roles": [["start", "setup", None]]},
                   {"id": "old", "parts": ["a"], "groups": ["g"], "caption": None, "labels": [], "adds": []}]
        got = sheet.interview_menu(figures)
        self.assertEqual([x["id"] for x in got], ["steps-up"])
        self.assertEqual((got[0]["parts"], got[0]["groups"], got[0]["labels"], got[0]["adds"]), (["ask"], ["seen"], [], []))
        self.assertNotIn("cells", got[0])


class Conformance(unittest.TestCase):
    """jobs/verify/conformance/sheets: whatever files are there, each case renders byte for byte from its facts."""

    def test_every_sheet_case_renders_from_its_facts(self):
        files = sorted(sheet.CONFORMANCE.glob("*.json"))
        self.assertTrue(files)
        for p in files:
            body = json.loads(p.read_text(encoding="utf-8"))
            for i, case in enumerate(body["cases"]):
                want = case["text"] if "text" in case else body["cases"][case["as"]]["text"]
                got = sheet.Session(body["facts"], case["room"], body["sets"][case["set"]], case["when"], record=bool(case.get("record"))).text()
                self.assertEqual(got, want, f"{p.name} case {i}")


class Templates(unittest.TestCase):
    def test_static_templates_hold_no_digit_and_fill_every_slot(self):
        number = re.compile(sheet.RULES["numbers"]["token"])
        text = (sheet.PROMPTS / "voice.txt").read_text(encoding="utf-8")
        self.assertEqual(number.findall(sheet.SLOT.sub("", text)), [], "voice.txt")
        self.assertTrue(set(sheet.SLOT.findall(text)) <= {"sheet"}, "voice.txt")
        # The drawer's template is the app's, filled as the app fills it.
        text = sheet.DRAWER_TEMPLATE.read_text(encoding="utf-8")
        self.assertEqual(number.findall(sheet.APP_SLOT.sub("", text)), [], "drawer.md")
        self.assertEqual(set(sheet.APP_SLOT.findall(text)), {"SHEET", "SHAPE", "REQUEST", "SAID"}, "drawer.md")

    def test_the_shape_is_the_drawers_schema(self):
        shape = sheet.shape_text()
        drawn = sheet.SCHEMA["$defs"]["drawn"]["properties"]
        for form in drawn["form"]["enum"]:
            self.assertRegex(shape, rf"(?m)^{form.upper()}: \{{")
        self.assertIn("refuse?: needs-run", shape)


class Rooms(unittest.TestCase):
    """Every sheet says only what its room allows: a teach part, an address form or a right shows only where the room has it."""

    def test_each_rooms_sheet_names_only_its_verbs_addresses_and_rights(self):
        cases = 0
        for path in sorted(sheet.CONFORMANCE.glob("*.json")):
            f = json.loads(path.read_text(encoding="utf-8"))["facts"]
            for room in sheet.ROOMS:
                for _, verbs in sheet.VERB_SETS:
                    s = sheet.Session(f, room, verbs, "asked" if room == "interview" else "always")
                    text = s.text().replace(sheet.say("room", room=room, about=sheet.CUES["rights"]["rooms"][room]), "")
                    text = text.replace(sheet.SHEET["asked"], "")
                    # The room's and the question's own descriptions are cues.json's words, about the room and not a verb's use.
                    text = "\n".join(l for l in text.split("\n") if not l.startswith(sheet.WORDS["has"].split("{")[0]))
                    where = f"{path.name} {room} {sorted(s.verbs)}"
                    said = re.sub(r'"[^"\n]*"', '""', text)   # words in quotes are the question's own, not the sheet's
                    # So are the figures' captions on the menu, which aren't quoted: "What the old filter let us see" names no verb.
                    for fig in f.get("figures") or []:
                        if fig.get("caption"):
                            said = said.replace(fig["caption"], "")
                    # And the ids of a menu figure's groups: a story's figure may have one called "try" or "run".
                    said = re.sub(r"(?m)^(- [\w-]+: .*; groups )(.*)$",
                                  lambda m: m[1] + re.sub(r"(^|, )[\w-]+(?= \()", r"\1", m[2]), said)
                    for verb in set(sheet.VERBS) - set(s.verbs):
                        self.assertNotRegex(said, rf"(?<![\w.-]){verb}(?![\w-])", f"{where} names {verb}")
                    flags = s.flags
                    addresses = next((l for l in text.split("\n") if l.startswith("- Addresses:")), "")
                    for form, need, within in (("R/C", {"views", "grid"}, addresses), ("#N", {"views"}, addresses), ("FROM>TO", {"views"}, addresses),
                                               ("@NAME", {"run"}, text), ("run.", {"run"}, text), ("out is", {"out"}, text),
                                               ("[as VIEW]", {"views"}, text), ("-example", {"tests"}, text)):
                        if not flags & need:
                            self.assertNotIn(form, within, f"{where} says {form}")
                    cases += 1
        self.assertGreater(cases, 100)

    def test_the_own_names_line_says_what_the_reference_draws(self):
        """sheet.json ownLesson's look rule, held to the reference's made(), which the conformance cases tie to the engine."""
        import figure_reading as fr
        facts = {"params": [], "tables": []}

        def made(cue):
            r = fr.made({"verb": "put", "text": cue, "args": fr.cue_args(cue)}, {"room": "lesson", "facts": facts})
            return r["refuse"]["code"] if "refuse" in r else (r["form"], r["id"])
        words = sheet.WORDS["ownLesson"]
        for phrase, cue, want in (("one number or truth as a card", "put a = 5", ("card", "a")), ("one number or truth as a card", "put a = true", ("card", "a")),
                                  ("one text as its letters", 'put a = "ab"', ("row", "a")), ("a row as a row", "put a = 1 2", ("row", "a")),
                                  ("rows as a grid", "put a = 1 2 / 3 4", ("grid", "a")), ("null alone is no value", "put a = null", "bad-body"),
                                  ("called by the first name", "put a = 1 2, b = 3 4", ("row", "a"))):
            self.assertIn(phrase, words)
            self.assertEqual(made(cue), want, cue)
        teach = sheet.parts(sheet.CUES["verbs"]["put"]["teach"], {"views"})
        self.assertIn("take no view but a row's", teach)
        self.assertEqual(made("put a = 1 2, b = 3 4 as table"), "bad-body")
        self.assertEqual(made("put a = 1 2, b = 3 4 as stack"), ("row", "a"))


if __name__ == "__main__":
    unittest.main()
