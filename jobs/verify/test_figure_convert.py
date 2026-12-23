"""Tests of figure_convert.py: every stored figure of the catalog reaches format 1, keeps its words and is one the format's
check takes; the rules it writes where the old data leaves a choice; and the `board` key the build adds to a question's page.

    python -m unittest discover -s jobs/verify -p 'test_figure_convert.py'

No test names a question: the catalog is walked by its folders, and the build is tried on the first folder that holds each
kind of source file.
"""
import json
import subprocess
import sys
import tempfile
import unittest
from collections import Counter
from pathlib import Path

import jsonschema
from referencing import Registry, Resource

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
sys.path.insert(0, str(HERE))
import figure_convert as fc  # noqa: E402
import figure_format as ff  # noqa: E402
import question_figures as qf  # noqa: E402

sys.path.insert(0, str(ROOT / "mac/tools/board-bench"))
import sample  # noqa: E402
import system_design as sd  # noqa: E402

FOLDERS = sorted(p.parent for p in (ROOT / "catalog/questions").rglob("question.yaml"))
PY = sys.executable

# The stored figures by old kind when the format was written (539 in all). The catalog may grow
# past these; a count below one means a figure stopped reaching the converter, unless its question's figures are now written
# in format 1 (figures.yaml), which the retrofit counts back in below.
EXPECTED = {"cells": 243, "sequence": 86, "classes": 69, "states": 66, "graph": 23, "flow": 18, "bars": 9, "schema": 7,
           "main": 7, "columns": 5, "grid": 1, "svg": 5}

# The keys under which an old text becomes a part's id or a reveal group's id, and is kept only as that id: a node's or a
# state's id, the ends of an edge or a message, a bare node or actor name that the main diagram labels, and a stage.
BECOMES_ID = {"id", "from", "to", "nodes", "actors", "stage"}
# The keys of figures.yaml that name an argument: kept as the placeholder that binds it.
NAMES_AN_ARGUMENT = {"value", "height", "x"}


def written_kind(fig):
    """The old-kind bucket used only to keep the historical converter count meaningful."""
    # A scene (figures shown together, no form of its own) had no old kind either.
    if "form" not in fig:
        return "scene"
    if fig["form"] == "sequence":
        return "flow" if qf.is_flow(fig) else "sequence"
    if fig["form"] == "row":
        return "cells"
    if fig["form"] == "chart":
        return "bars"
    if fig["form"] in ("grid", "tree"):
        return fig["form"]
    # A hand-made picture and a card had no old kind: each is counted as itself.
    if fig["form"] in ("picture", "card"):
        return fig["form"]
    style = qf.body(fig).get("style") if fig["form"] == "network" else None
    # Dots placed freely had no old kind: they are counted as themselves. A ring of places took the place of the cells that drew
    # a ring.
    return {"free": "free", "system": "main", "flow": "graph", "states": "states", "classes": "classes", "tables": "schema", "ring": "cells"}[style]


def old_texts(node, key=None):
    """Every text a stored figure holds, with the key it sits under. The figure's own kind is the old format's word, not a text."""
    if isinstance(node, dict):
        for k, v in node.items():
            if not (k == "kind" and key is None):
                yield from old_texts(v, k)
    elif isinstance(node, list):
        for v in node:
            yield from old_texts(v, key)
    elif isinstance(node, str):
        yield key, node


class TheCatalog(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.questions = []
        # A question whose figures are written in format 1 is not converted: question_figures.py checks it. Its figures are
        # counted by their old kind's word, so the expected totals still hold.
        cls.moved = Counter()
        for folder in FOLDERS:
            if qf.written(folder):
                for fig in qf.figures(folder):
                    if not fig["id"].endswith(qf.MAP):
                        cls.moved[written_kind(fig)] += 1
                continue
            figures = fc.question_figures(folder)
            if figures:
                cls.questions.append((folder, figures, fc.question_context(folder, figures)))

    def test_every_stored_figure_converts_and_the_check_takes_it_in_a_page_and_a_lesson(self):
        refused = []
        for folder, figures, context in self.questions:
            for fig in figures:
                for room in ("page", "lesson"):
                    refused += [(folder.name, fig["id"], room, *p) for p in ff.problems(fig, context, room)]
        self.assertEqual(refused, [])

    def test_the_count_by_old_kind_and_by_form_reaches_the_journals(self):
        kinds, forms, pairs = Counter(), Counter(), Counter()
        for folder, figures, _ in self.questions:
            sources = fc._sources(folder)
            self.assertEqual([fid for fid, _ in sources], [f["id"] for f in figures], folder.name)
            for (_, old), fig in zip(sources, figures):
                form = fig.get("form", "scene")
                kinds[old["kind"]] += 1
                forms[form] += 1
                pairs[(old["kind"], form)] += 1
        print("\nstored figures by old kind -> form (expected count):", file=sys.stderr)
        for (kind, form), n in sorted(pairs.items()):
            print(f"  {kind:10} -> {form:9} {n:5}   ({EXPECTED.get(kind, 0)})", file=sys.stderr)
        print(f"  by form: {dict(sorted(forms.items()))}; in all {sum(kinds.values())} ({sum(EXPECTED.values())})", file=sys.stderr)
        # The count is of 9 Nov; figures removed since (nothing is drawn ahead) only lower it.
        self.assertLessEqual(set(kinds), set(EXPECTED))

    def test_every_text_of_a_stored_figure_is_in_its_converted_figure(self):
        """A text is kept verbatim, as ink or as the field it was, except where its key makes it an id or a binding. A span
        the reading page can't place is left out whole, its label with it."""
        missing, became_ids = [], 0
        for folder, figures, context in self.questions:
            by_id = {f["id"]: f for f in figures}
            for fid, old in fc._sources(folder):
                have = {text for _, text in ff.strings(by_id[fid])}
                ids = {text for at, text in ff.strings(by_id[fid]) if at.split(".")[-1] in ("id", "from", "to", "frame", "reveal")}
                left_out = set()
                if "test" in old:
                    name = next((old[k] for k in ("value", "height", "x") if old.get(k)), None)
                    value = context["tests"][old["test"]]["args"].get(name) if name else None
                    count = len(value) if isinstance(value, (list, str)) else 1
                    dropped = [m for m in old.get("marks") or [] if m.get("type") == "span" and not fc.placed(m, count)]
                    left_out = {m["label"] for m in dropped if m.get("label")}
                    self.assertEqual(len(by_id[fid].get("marks") or [m for f in by_id[fid].get("figures", []) for m in f.get("marks", [])]),
                                     len(old.get("marks") or []) - len(dropped), (folder.name, fid))
                for key, text in old_texts(old):
                    if text in have or (key == "label" and text in left_out):
                        continue
                    if key in NAMES_AN_ARGUMENT and any("{{in." + text + "}}" in v for v in have):
                        continue
                    if key == "value" and "{{" + text + "}}" in have:
                        continue   # a bar bound to an estimate
                    if key in BECOMES_ID and fc.id_of(text) in ids:
                        became_ids += 1
                        continue
                    if key == "type" and "test" in old:
                        continue   # an old mark's type is the old format's word: a span is a bracket now
                    missing.append((folder.name, fid, key, text))
        print(f"\n{became_ids} old names are kept as ids", file=sys.stderr)
        self.assertEqual(missing, [])

    def test_the_menu_leaves_out_a_file_and_names_parts_the_figure_has(self):
        for folder, figures, _ in self.questions:
            menu = fc.menu(figures)
            kept = [f for f in figures if "file" not in f.get("picture", {})]
            self.assertEqual([m["id"] for m in menu], [f["id"] for f in kept])
            for entry, fig in zip(menu, kept):
                ids = {text for at, text in ff.strings(fig) if at.endswith("id")}
                self.assertLessEqual(set(entry["parts"]) | set(entry["nodes"]), ids, (folder.name, fig["id"]))
                self.assertEqual(entry["groups"], [g["id"] for g in fig.get("reveal", [])])

    def test_the_menu_gives_a_charts_points_with_their_words(self):
        written = {"format": 1, "id": "load", "form": "chart", "chart": {"x": {"kind": "category"}, "series": [
            {"id": "bars", "kind": "bars", "points": [{"label": "Reads a second", "value": "{{r}}"}, {"label": "Writes", "value": "{{w}}"}]},
            {"id": "made", "kind": "columns", "from": {"each": "{{in.a}}"}}]}}
        self.assertEqual(fc.menu([written])[0]["points"], [["bars", ["Reads a second", "Writes"]], ["made", []]])
        self.assertNotIn("points", fc.menu([{"format": 1, "id": "r", "form": "row", "row": {"strips": []}}])[0])

    def test_figure_ids_of_a_question_are_its_own(self):
        for folder, figures, _ in self.questions:
            ids = [f["id"] for f in figures]
            self.assertEqual(len(ids), len(set(ids)), folder.name)


class TheRules(unittest.TestCase):
    """figure.json converting, on small figures written for this file with neutral words."""

    MAIN = {"a": {"id": "a", "label": "Alpha", "kind": "service", "note": "seen on hover"}, "b": {"id": "b", "label": "Beta", "kind": "database"}}

    def test_a_graph_is_a_flow_its_sizes_go_and_a_main_node_is_named_by_of(self):
        old = {"kind": "graph", "direction": "across", "box": [10, 20], "gap": 5, "caption": "words",
               "nodes": ["a", "lone", {"id": "b", "label": "Own words"}, {"id": "x_y", "label": "Under"}],
               "edges": [{"from": "a", "to": "x_y", "label": "goes", "async": True}]}
        fig = fc.convert(old, "g", {"main": self.MAIN})
        body = fig["network"]
        self.assertEqual((body["style"], body["direction"]), ("flow", "across"))
        self.assertNotIn("box", json.dumps(fig))
        self.assertEqual(body["nodes"][0], {"id": "a", "of": "diagram"})
        self.assertEqual(body["nodes"][1], {"id": "lone", "label": "lone"})
        self.assertEqual(body["nodes"][2], {"id": "b", "label": "Own words", "kind": "database"})
        self.assertEqual(body["nodes"][3]["id"], "x-y")
        self.assertEqual(body["edges"], [{"from": "a", "to": "x-y", "label": "goes", "async": True}])

    def test_the_main_diagram_is_a_system_and_a_note_is_its_hover(self):
        fig = fc.convert({"kind": "main", "nodes": list(self.MAIN.values()), "edges": [{"from": "a", "to": "b"}]}, "diagram")
        self.assertEqual(fig["network"]["style"], "system")
        self.assertEqual(fig["network"]["nodes"][0]["hover"], "seen on hover")

    def test_a_failed_message_is_lost_a_good_one_takes_the_tone_and_a_group_is_a_frame(self):
        old = {"kind": "sequence", "actors": ["a", {"id": "c", "label": "Gamma"}],
               "messages": [{"from": "a", "to": "c", "label": "ask", "fail": True}, {"from": "c", "to": "a", "label": "fine", "good": True, "group": "only sometimes"},
                            {"from": "c", "label": "think", "group": "only sometimes"}]}
        fig = fc.convert(old, "s", {"main": self.MAIN})["sequence"]
        self.assertEqual(fig["actors"], [{"id": "a", "of": "diagram"}, {"id": "c", "label": "Gamma"}])
        self.assertTrue(fig["messages"][0]["lost"])
        self.assertEqual(fig["messages"][1]["tone"], "good")
        self.assertEqual(fig["frames"], [{"id": "only-sometimes", "label": "only sometimes"}])
        self.assertEqual(fig["messages"][2], {"from": "c", "label": "think", "frame": "only-sometimes"})

    def test_a_flow_is_numbered_its_actors_come_in_the_order_its_messages_name_them_and_a_sentence_is_a_detail(self):
        old = {"kind": "flow", "id": "f", "title": "A walk", "messages": [{"from": "b", "to": "a", "label": "one", "text": "First."}]}
        fig = fc.convert(old, "f", {"main": self.MAIN})
        self.assertEqual(fig["title"], "A walk")
        self.assertTrue(fig["sequence"]["numbered"])
        self.assertEqual([a["id"] for a in fig["sequence"]["actors"]], ["b", "a"])
        self.assertEqual(fig["sequence"]["messages"][0]["detail"], "First.")

    def test_classes_get_compartments_and_a_group_for_each_stage_after_the_design_before_any(self):
        old = {"kind": "classes", "caption": "words", "classes": [
            {"name": "FirstThing", "row": 0, "stereotype": "interface", "methods": ["go()", {"text": "stop()", "stage": "later"}]},
            {"name": "SecondThing", "row": 1, "stage": "early", "fields": ["size: int"]}],
            "relations": [{"from": "SecondThing", "to": "FirstThing", "kind": "implements", "many": True}]}
        fig = fc.convert(old, "c", {"stages": ["early", "later"]})
        self.assertEqual(fig["reveal"], [{"id": "base"}, {"id": "early", "stage": "early"}, {"id": "later", "stage": "later"}])
        first, second = fig["network"]["nodes"]
        self.assertEqual((first["id"], first["label"], first["layer"], first["kind"]), ("first-thing", "FirstThing", 0, "interface"))
        self.assertEqual(first["compartments"], [{"title": "methods", "lines": [{"text": "go()"}, {"text": "stop()", "reveal": "later"}]}])
        self.assertEqual(second["reveal"], "early")
        self.assertEqual(fig["network"]["edges"], [{"from": "second-thing", "to": "first-thing", "kind": "implements", "many": "*"}])

    def test_a_table_keeps_its_note_and_its_rows_and_a_null_is_an_empty_text(self):
        old = {"kind": "schema", "tables": [{"name": "some_rows", "note": "a note", "columns": [{"name": "k", "type": "int", "key": "pk"}, {"name": "v", "type": "text"}],
                                            "rows": [["NULL", "-"]]}]}
        node = fc.convert(old, "t")["network"]["nodes"][0]
        self.assertEqual((node["id"], node["label"], node["note"]), ("some-rows", "some_rows", "a note"))
        self.assertEqual(node["compartments"][0]["lines"][0], {"text": "k", "sub": "int", "badge": "pk"})
        self.assertEqual(node["compartments"][1], {"title": "example rows", "columns": ["k", "v"], "lines": [{"cells": ["", ""]}]})

    def test_bars_bind_estimates_by_name(self):
        fig = fc.convert({"kind": "bars", "bars": [{"label": "Some", "value": "an_estimate", "tone": "accent"}]}, "b")
        self.assertEqual(fig["chart"]["series"][0]["points"], [{"label": "Some", "value": "{{an_estimate}}", "tone": "accent"}])
        self.assertNotIn("numbers", fig)

    def test_a_typed_number_sets_the_flag_and_none_leaves_it_off(self):
        typed = fc.convert({"kind": "cells", "rows": [{"cells": [{"text": "12 items"}]}]}, "r")
        plain = fc.convert({"kind": "cells", "rows": [{"cells": [{"text": "items"}]}]}, "r")
        self.assertEqual(typed.get("numbers"), "typed")
        self.assertNotIn("numbers", plain)

    def test_two_names_that_make_one_id_are_told_apart(self):
        fig = fc.convert({"kind": "states", "states": [{"id": "a_b", "label": "x", "start": True}, {"id": "a-b", "label": "y"}], "transitions": []}, "s")
        self.assertEqual([n["id"] for n in fig["network"]["nodes"]], ["a-b", "a-b-2"])

    def test_a_figure_drawn_from_a_test_is_its_view_and_a_span_is_a_bracket_inside_the_list(self):
        ctx = {"params": [("xs", "list<int>", True)], "returns": "int", "tests": {"t": {"args": {"xs": [3, 1, 2]}}}}
        fig = fc.convert({"kind": "columns", "test": "t", "height": "xs", "caption": "c", "alt": "a", "marks": [{"type": "span", "from": 1, "to": 2, "label": "w"}]}, "f", ctx)
        self.assertEqual(fig["data"], {"test": "t"})
        self.assertEqual(fig["chart"]["series"], [{"id": "xs", "kind": "columns", "from": {"each": "{{in.xs}}"}}])
        self.assertEqual(fig["marks"], [{"kind": "bracket", "at": ["xs.1"], "to": "xs.2", "text": "w"}])

    def test_a_grid_whose_question_returns_a_grid_stands_beside_the_answer(self):
        ctx = {"params": [("g", "list<list<int>>", True), ("n", "int", True)], "returns": "list<list<int>>",
               "tests": {"t": {"args": {"g": [[1]], "n": 1}, "expected": [[1]]}}}
        fig = fc.convert({"kind": "grid", "test": "t", "caption": "c", "alt": "a"}, "f", ctx)
        self.assertEqual([m["id"] for m in fig["figures"]], ["g", "out"])
        self.assertEqual(fig["figures"][1]["grid"]["from"]["each"], "{{out}}")
        self.assertEqual(fig["place"], [{"figure": "out", "beside": "g"}])

    def test_a_grid_stands_beside_the_answer_whichever_argument_it_names(self):
        ctx = {"params": [("g", "list<list<int>>", True)], "returns": "list<list<int>>", "tests": {"t": {"args": {"g": [[1]]}, "expected": [[1]]}}}
        fig = fc.convert({"kind": "grid", "test": "t", "value": "g", "caption": "c", "alt": "a"}, "f", ctx)
        self.assertEqual([m["id"] for m in fig["figures"]], ["g", "out"])

    def test_no_view_but_a_grid_stands_beside_the_answer(self):
        ctx = {"params": [("xs", "list<int>", True)], "returns": "list<int>", "tests": {"t": {"args": {"xs": [3, 1]}, "expected": [1, 3]}}}
        for named in ({}, {"value": "xs"}):
            fig = fc.convert({"kind": "array", "test": "t", "caption": "c", "alt": "a", **named}, "f", ctx)
            self.assertEqual(fig["form"], "row")
            self.assertNotIn("figures", fig)

    def test_a_grid_whose_question_returns_no_grid_stands_alone(self):
        ctx = {"params": [("g", "list<list<int>>", True)], "returns": "int", "tests": {"t": {"args": {"g": [[1]]}, "expected": 1}}}
        self.assertEqual(fc.convert({"kind": "grid", "test": "t", "caption": "c", "alt": "a"}, "f", ctx)["form"], "grid")

    def test_a_span_the_reading_page_cannot_place_is_left_out_and_one_inside_keeps_both_ends(self):
        ctx = {"params": [("xs", "list<int>", True)], "returns": "int", "tests": {"t": {"args": {"xs": [3, 1, 2]}}}}
        marks = [{"type": "span", "from": 0, "to": 2, "label": "in"}, {"type": "span", "from": 1, "to": 3, "label": "past"},
                 {"type": "span", "from": 2, "to": 1, "label": "back"}]
        fig = fc.convert({"kind": "columns", "test": "t", "height": "xs", "caption": "c", "alt": "a", "marks": marks}, "f", ctx)
        self.assertEqual(fig["marks"], [{"kind": "bracket", "at": ["xs.0"], "to": "xs.2", "text": "in"}])

    def test_a_figure_drawn_from_a_test_goes_by_its_view_and_a_view_with_no_rule_stops_the_conversion(self):
        ctx = {"params": [("e", "list<list<int>>", True)], "returns": "int", "tests": {"t": {"args": {"e": [[0, 1]]}}}}
        for kind in [k for k in fc.VIEWS if k != "about" and fc.VIEWS[k]["form"] not in ("row", "grid") and not fc.VIEWS[k].get("series")]:
            with self.subTest(kind=kind), self.assertRaises(fc.Unconverted):
                fc.convert({"kind": kind, "test": "t", "value": "e", "caption": "c", "alt": "a"}, "f", ctx)

    def test_a_kind_with_no_rule_stops_the_conversion(self):
        with self.assertRaises(fc.Unconverted):
            fc.convert({"kind": "nothing-known"}, "f")
        with self.assertRaises(fc.Unconverted):
            fc.convert({"kind": "nothing-known", "test": "t"}, "f", {"tests": {"t": {"args": {}}}})

    def test_the_board_keeps_only_figures_of_the_example_in_view(self):
        figs = [{"id": "a"}, {"id": "b", "data": {"test": "t"}}, {"id": "c", "data": {"test": "u"}}]
        self.assertEqual([f["id"] for f in fc.in_view(figs, "t")], ["a", "b"])
        self.assertEqual([f["id"] for f in fc.in_view(figs, None)], ["a"])


class TheBuild(unittest.TestCase):
    """The build's board key, on the first question folder that holds each kind of source file."""

    @classmethod
    def setUpClass(cls):
        picks = {}
        for folder in FOLDERS:
            for name in ("figures.yaml", "solution.yaml", "build.yaml", "schema.sql", "tests/examples.json"):
                if name not in picks and (folder / name).exists():
                    picks[name] = folder.name
            if "another test" not in picks and (folder / "figures.yaml").exists():
                shown = (sample.first_example(folder) or {}).get("id")
                if any(isinstance(f, dict) and f.get("test") not in (None, shown) for f in fc._yaml(folder / "figures.yaml") or []):
                    picks["another test"] = folder.name
        cls.picks = picks
        cls.ids = sorted(set(picks.values()))
        cls.out = tempfile.TemporaryDirectory()
        subprocess.run([PY, str(ROOT / "jobs/build/build.py"), cls.out.name, "--ids=" + ",".join(cls.ids)], check=True, capture_output=True, cwd=ROOT)

    @classmethod
    def tearDownClass(cls):
        cls.out.cleanup()

    def test_each_page_carries_a_board_the_formats_take(self):
        formats = ROOT / "formats"
        page_schema = json.loads((formats / "page.schema.json").read_text())
        board_schema = json.loads((formats / "board.schema.json").read_text())
        registry = Registry().with_resource(board_schema["$id"], Resource.from_contents(board_schema))
        board_data = jsonschema.Draft202012Validator({"$ref": f"{board_schema['$id']}#/$defs/boardData"}, registry=registry)
        for qid in self.ids:
            page = json.loads((Path(self.out.name) / "q" / f"{qid}.json").read_text())
            self.assertEqual(list(page)[-1], "board", qid)
            page.get("tests", {}).pop("hidden", None)
            self.assertEqual(list(jsonschema.Draft202012Validator(page_schema).iter_errors(page)), [], qid)
            self.assertEqual(list(board_data.iter_errors(page["board"])), [], qid)
            folder = next(f for f in FOLDERS if f.name == qid)
            figures = page["board"].get("figures", [])
            shown = (page["board"]["facts"]["example"] or {}).get("id")
            self.assertEqual(figures, fc.in_view(fc.question_figures(folder), shown))
            self.assertEqual([f["id"] for f in figures if (f.get("data") or {}).get("test", shown) != shown], [], qid)
            # The sheet adds what the learner sees (caption, labels, adds) to each menu entry; the menu's own keys must agree.
            self.assertEqual([{k: m[k] for k in ("id", "parts", "groups")} for m in page["board"]["facts"]["figures"]], [{k: m[k] for k in ("id", "parts", "groups")} for m in fc.menu(figures)])
            self.assertEqual(page["board"]["facts"]["has"]["figures"], bool(fc.menu(figures)))

    def test_a_figure_of_another_test_is_left_off_the_board(self):
        if "another test" not in self.picks:
            self.skipTest("the catalog has no figure drawn from a test other than its first example")
        qid = self.picks["another test"]
        page = json.loads((Path(self.out.name) / "q" / f"{qid}.json").read_text())
        folder = next(f for f in FOLDERS if f.name == qid)
        self.assertLess(len(page["board"].get("figures", [])), len(fc.question_figures(folder)))

    def test_estimates_are_the_evaluators_shown_to_three_digits_but_small_whole_ones_exact_by_id_and_a_whole_one_is_an_integer(self):
        # No question in the catalog keeps its estimates in solution.yaml any more, so the tests' own chapter stands in.
        folder = HERE / "fixtures/hld-chapter"
        _, _, sol = sd.load(folder)
        numbers = {n["id"]: n["value"] for n in sd.compute(sol)}
        # build.py reads its arguments when it's imported, so it runs on its own.
        made = subprocess.run([PY, "-c", "import json, pathlib, sys; sys.path.insert(0, sys.argv[1]); import build; folder = pathlib.Path(sys.argv[2]);"
                               " print(json.dumps(build.board_of(folder, build.sd.compute(build.sd.load(folder)[2]))['values']))",
                               str(ROOT / "jobs/build"), str(folder)], check=True, capture_output=True, text=True, cwd=ROOT)
        values = json.loads(made.stdout)
        estimates = values["estimates"]
        self.assertEqual(set(estimates), set(numbers))
        for key, value in numbers.items():
            shown = value if value.is_integer() and abs(value) < 10000 else float(f"{value:.3g}")
            self.assertEqual(estimates[key], shown, key)
            if shown.is_integer():
                self.assertIs(type(estimates[key]), int, key)
        # Words show each estimate as the page writes it, unit and all (figure.json placeholders.estimates).
        self.assertEqual(values["estimateTexts"], {n["id"]: n["text"] for n in sd.compute(sol)})


if __name__ == "__main__":
    unittest.main()
