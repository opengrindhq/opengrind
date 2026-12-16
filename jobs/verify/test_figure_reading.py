"""Tests of the reference reading's second half and of the conformance set it writes.

Every test loops over the set, over formats/examples by directory listing, or over the type table. No test names an example,
a question or one of their values.
"""
import json
import re
import sys
import unittest
from pathlib import Path

import jsonschema
from referencing import Registry, Resource

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import conformance  # noqa: E402
import figure_format as ff  # noqa: E402
import figure_reading as fr  # noqa: E402

ROOT = HERE.parents[1]
FIGURE = json.loads((ROOT / "formats/figure.schema.json").read_text())
BOARD = json.loads((ROOT / "formats/board.schema.json").read_text())
RESOLVED = json.loads((ROOT / "mac/board/src/engine/contracts/resolved.schema.json").read_text())
REGISTRY = Registry().with_resources([(FIGURE["$id"], Resource.from_contents(FIGURE)), (RESOLVED["$id"], Resource.from_contents(RESOLVED)),
                                      ("opengrind/engine/opengrind/figure.schema.json", Resource.from_contents(FIGURE)),
                                      (BOARD.get("$id", "opengrind/board.schema.json"), Resource.from_contents(BOARD))])
SET = None


def the_set():
    global SET
    if SET is None:
        SET = conformance.the_set()
    return SET


def validator(schema, ref=None):
    return jsonschema.Draft202012Validator({"$ref": ref} if ref else schema, registry=REGISTRY)


def board_def(name):
    return jsonschema.Draft202012Validator({"$ref": f"#/$defs/{name}", "$defs": BOARD["$defs"]})


def cases(prefix):
    _, files = the_set()
    for name, body in files.items():
        if name.startswith(prefix):
            for case in body["cases"]:
                yield name, case


def resolved_outs(runs=False):
    """Every resolved figure of the set; with runs, every step of runs/steps too."""
    for name, case in cases("resolve/"):
        if "refuse" not in case["out"]:
            yield name, case["id"], case["out"]
    for name, case in cases("made/"):
        out = case["out"].get("resolved")
        if out and "refuse" not in out:
            yield name, case["id"], out
    for name, case in cases("runs/steps") if runs else ():
        for k, out in enumerate(case["out"]):
            if "refuse" not in out:
                yield name, f"{case['id']} step {k}", out


class TheSet(unittest.TestCase):
    def test_written_set_matches_the_reference(self):
        texts, _ = the_set()
        out = HERE / "conformance"
        for name, text in texts.items():
            self.assertEqual((out / name).read_text(encoding="utf-8"), text, f"{name}: run conformance.py write")

    def test_the_set_is_the_same_when_made_again(self):
        again, _ = conformance.the_set()
        self.assertEqual(again, the_set()[0])

    def test_nothing_is_missing(self):
        self.assertEqual(conformance.coverage(the_set()[1]), [])

    def test_no_case_holds_a_source_path_or_an_example_name(self):
        names = {p.stem for p in (ROOT / "formats/examples/figures").glob("*.json")}
        for name, text in the_set()[0].items():
            for case in json.loads(text).get("cases", []):
                held = json.dumps(case, ensure_ascii=False)
                self.assertNotIn("formats/", held, name)
                for stem in names:
                    self.assertNotIn(f"{stem}.json", held, name)
                self.assertRegex(case["id"], r"^[a-z]+(?:-[a-z0-9<>]+)*-[0-9]+$", name)

    def test_case_ids_are_unique(self):
        seen = set()
        for name, body in the_set()[1].items():
            for case in body.get("cases", []):
                self.assertNotIn((name.split("/")[0], case["id"]), seen)
                seen.add((name.split("/")[0], case["id"]))

    def test_a_figure_bound_to_a_run_needs_one_and_is_refused_without(self):
        found = 0
        for name, case in cases("resolve/"):
            if fr.needs_run(case["figure"]):
                found += 1
                self.assertEqual(case.get("needs"), ["run"], case["id"])
                self.assertEqual((case["out"]["refuse"]["code"], case["out"]["refuse"]["at"]), ("unbound-name", "data.run"), case["id"])
        self.assertGreater(found, 0)

    def test_a_count_limit_is_met_as_too_many_where_a_room_holds_less(self):
        refused = {}
        for name, case in cases("resolve/mutations"):
            m = re.match(r"one past the limit ([a-z-]+)", case.get("what", ""))
            if m and "refuse" in case["out"]:
                refused.setdefault(m.group(1), set()).add((case["out"]["refuse"]["code"], case["out"]["refuse"]["at"]))
        for limit in ff.RULES["limits"]["list"]:
            if limit["id"] in refused and len({limit[r] for r in ("page", "lesson", "interview")}) > 1:
                self.assertIn(("too-many", limit["count"]), refused[limit["id"]], limit["id"])
        self.assertTrue(refused)

    def test_closed_words_count_only_from_cases_a_runner_reads(self):
        for name, case in cases("resolve/"):
            got = conformance.read_words_of(case, case["out"])
            if "refuse" in case["out"] and case.get("needs") != ["run"]:
                self.assertEqual(got, [], case["id"])


class Shapes(unittest.TestCase):
    def test_every_resolved_figure_fits_the_contract(self):
        v = validator(RESOLVED, RESOLVED["$id"])
        for name, cid, out in resolved_outs(runs=True):
            errors = list(v.iter_errors(out))
            self.assertEqual(errors, [], f"{name} {cid}: {errors[:1]}")

    def test_parts_are_keyed_once_and_point_into_the_figure(self):
        for name, cid, out in resolved_outs(runs=True):
            keys = [p["key"] for p in out["parts"]]
            self.assertEqual(len(keys), len(set(keys)), f"{name} {cid}")
            for p in out["parts"]:
                node = out["figure"]
                for step in p["path"].split("/")[1:]:
                    node = node[int(step)] if isinstance(node, list) else node[step]
                for h in p["hangs"] + ([p["parent"]] if "parent" in p else []):
                    self.assertIn(h, keys, f"{name} {cid}")
                self.assertEqual(p["names"], sorted(set(p["names"])))
                self.assertGreaterEqual(p["group"], max([out["parts"][keys.index(h)]["group"] for h in p["hangs"]] or [0]))

    def test_every_made_figure_is_a_stored_figure(self):
        v = jsonschema.Draft202012Validator(FIGURE)
        for name, case in cases("made/"):
            fig = case["out"]["figure"]
            if "refuse" not in fig:
                self.assertEqual(list(v.iter_errors(fig)), [], case["id"])

    def test_cues_and_reports_fit_the_board_schema(self):
        tag, drop, report, facts = board_def("cueTag"), board_def("drop"), board_def("report"), board_def("facts")
        for name, case in cases("cues/"):
            if case["out"]["tag"] is not None:
                self.assertEqual(list(tag.iter_errors(case["out"]["tag"])), [], case["id"])
        for name, case in cases("board/"):
            if case["session"]["facts"] is not None:
                self.assertEqual(list(facts.iter_errors(case["session"]["facts"])), [], case["id"])
            for step in case["steps"]:
                if "tag" in step:
                    self.assertEqual(list(tag.iter_errors(step["tag"])), [], case["id"])
                self.assertEqual(list(report.iter_errors(step["out"]["report"])), [], case["id"])
                self.assertLessEqual(len(step["out"]["report"]["text"]), fr.SHEET["report"]["most"])
        for name, case in cases("resolve/"):
            if case["session"]["facts"] is not None:
                self.assertEqual(list(facts.iter_errors(case["session"]["facts"])), [], case["id"])

    def test_every_written_text_of_a_figure_is_filled(self):
        for name, cid, out in resolved_outs():
            fig = out["figure"]
            for node in [fig] + fig.get("figures", []):
                for k in ("title", "caption", "alt", "use"):
                    self.assertNotIn("{{", node.get(k, ""), f"{name} {cid} {k}")
                    self.assertNotEqual(node.get(k), "", f"{name} {cid} {k}")

    def test_the_texts_of_every_figure_of_a_scene_are_filled(self):
        kept = set()
        for name, case in cases("resolve/examples"):
            example = (case["session"]["facts"] or {}).get("example") or {}
            names = list(example.get("args") or {}) + list(example.get("tables") or {})
            if "refuse" in case["out"] or not names:
                continue
            doc = json.loads(json.dumps(case["figure"]))
            for m in doc.get("figures", [doc]):
                m["title"] = m["caption"] = "{{in." + names[0] + ".$len}} in all"
            got = fr.resolve(doc, case["session"])
            if "refuse" in got:   # the format's own check refused the name
                continue
            kept.add(form_of(doc))
            for m in got["figure"].get("figures", [got["figure"]]):
                for k in ("title", "caption"):
                    self.assertNotIn("{{", m[k], case["id"])
                    self.assertTrue(m[k].endswith(" in all") and len(m[k]) > len(" in all"), case["id"])
            for p in got["parts"]:
                self.assertFalse(any("{{" in n for n in p["names"]), case["id"])
        self.assertIn("scene", kept)

    def test_every_reveal_step_holds_parts_once(self):
        for name, case in cases("reveal/"):
            keys = [k for step in case["out"] for k in step["keys"]]
            self.assertEqual(len(keys), len(set(keys)), case["id"])


def tag(text):
    return {"text": f"[BOARD {text}]", "cues": [{"verb": c.split(" ", 1)[0], "text": c, "args": fr.cue_args(c)} for c in text.split("; ")]}


def form_of(doc):
    return doc.get("form", "scene")


def menu_figures():
    """Every example figure that resolves in its own room, with a session whose menu is that figure."""
    for name, case in cases("resolve/examples"):
        if "refuse" not in case["out"] and case["figure"].get("form") != "picture":
            yield case["figure"], dict(case["session"], figures=[case["figure"]])


class Rulings(unittest.TestCase):
    def test_estimates_of_one_figure_are_grouped_together(self):
        values = {"estimates": {"write_qps": 1160, "read_qps": 116000}}
        session = {"room": "lesson", "facts": conformance.facts(estimates=[("write_qps", 0), ("read_qps", 0)]), "values": values, "figures": []}
        def words(text):
            fig = {"format": 1, "id": "f", "form": "card", "made": "writer", "card": {"lines": [{"text": text}]}}
            return fr.resolve(fig, session)["figure"]["card"]["lines"][0]["text"]
        self.assertEqual(words("{{write_qps}} beside {{read_qps}}"), "1,160 beside 116,000")
        self.assertEqual(words("{{write_qps}} alone"), "1160 alone")

    def test_a_report_never_passes_the_most(self):
        for name, case in cases("reports/"):
            self.assertLessEqual(len(case["out"]), fr.SHEET["report"]["most"], case["id"])
            for f in case["report"]["figures"]:
                # a head longer than the most alone is cut, ending in an ellipsis (sheet.json report.cut)
                self.assertTrue(f["id"] in case["out"] or "older not listed" in case["out"] or case["out"].endswith("…"))

    def test_the_slot_just_outside_takes_a_pointer_and_hides_the_rest(self):
        found, shown = 0, 0
        for name, case in cases("resolve/rulings"):
            if case["what"].startswith("R7") and "refuse" not in case["out"]:
                found += 1
                written = sum(len(m.get("marks", [])) for m in [case["figure"]] + case["figure"].get("figures", []))
                for mark in case["out"]["marks"][:written]:   # the marks the ruling wrote, before any a join draws
                    keys = [k for t in mark["targets"] for k in t]
                    outside = any(k.endswith(("@before", "@after")) for k in keys)
                    if mark["kind"] in ("pointer", "highlight") and not mark["hidden"]:
                        self.assertTrue(outside, case["id"])
                        shown += 1
                    if mark["kind"] not in ("pointer", "highlight"):
                        self.assertTrue(mark["hidden"], case["id"])
        self.assertGreater(found, 0)
        self.assertGreater(shown, 0)

    def test_the_slot_just_outside_is_measured_on_its_own_figure(self):
        for name, case in cases("resolve/rulings"):
            if not case["what"].startswith("R7") or "refuse" in case["out"] or "figures" not in case["figure"]:
                continue
            for i, member in enumerate(case["figure"]["figures"]):
                for mark in member.get("marks", []):
                    got = next(m for m in case["out"]["marks"] if m["kind"] == mark["kind"])
                    self.assertFalse(got["hidden"], case["id"])
                    self.assertTrue(all(k.startswith(f"/figures/{i}/") for t in got["targets"] for k in t), case["id"])

    def test_a_run_of_cells_in_a_grid_row_or_column_names_each_cell(self):
        grid = {"format": 1, "id": "pairs", "form": "grid", "made": "writer", "grid": {"cells": [["a", "b", "c"], ["d", "e", "f"], ["g", "h", "i"]]}}
        out = fr.resolve(grid, {"room": "lesson", "facts": {}, "values": {}})
        cells = lambda keys: [k.split("/cells/")[1] for k in keys]
        self.assertEqual(cells(fr.addressed(out, "0/1..2")), ["0#1", "0#2"])
        self.assertEqual(cells(fr.addressed(out, "1..2/0")), ["1#0", "2#0"])
        for wrong in ("1/2..0", "0/2..3", "1/2..1"):
            self.assertEqual(fr.addressed(out, wrong)["refuse"]["code"], "bad-target", wrong)

    def test_a_literal_position_out_of_range_is_bad_target(self):
        for name, cid, out in resolved_outs():
            positions = [int(n) for p in out["parts"] for n in p["names"] if re.fullmatch(r"[0-9]+", n)]
            if positions and out["figure"].get("form") != "grid":
                got = fr.addressed(out, str(max(positions) + 1))
                self.assertEqual(got["refuse"]["code"], "bad-target", cid)

    def test_words_fold_and_match_whole(self):
        matched = 0
        for name, cid, out in resolved_outs():
            for p in out["parts"]:
                for w in fr.part_words(p):
                    if '"' in w or "[" in w or "]" in w or not 0 < len(w) <= 60:
                        continue
                    got = fr.addressed(out, '"' + w.upper().replace(" ", "  ") + '"')
                    if "refuse" in got:
                        continue
                    matched += 1
                    self.assertIn(fr.fold(w), [fr.fold(x) for k in got for q in out["parts"] if q["key"] == k for x in fr.part_words(q)], cid)
        self.assertGreater(matched, 0)

    def test_add_with_nothing_left_says_so(self):
        said = 0   # the set keeps no hint, so the hint is checked on boards made here
        for name, case in cases("board/"):
            for step in [s for s in case["steps"] if "tag" in s]:
                for cue, result in zip(step["tag"]["cues"], step["out"]["results"]):
                    if cue["verb"] == "add" and not result["ok"] and case["session"]["figures"]:
                        # in an interview a figure past its example groups, or with none, is refused with no-right (reveal.role)
                        self.assertEqual(result["code"], "no-right" if case["session"]["room"] == "interview" else "bad-target")
                        said += 1
        self.assertGreater(said, 0)
        for fig, session in menu_figures():   # every figure shown whole has nothing left to add
            board = fr.Board(session)
            board.apply(1, tag(f"show {fig['id']}:all"))
            got = board.apply(2, tag(f"add {fig['id']}"))["results"][0]
            if session.get("room", "lesson") == "lesson":   # in a lesson that add is done, nothing added (figure.json engine.showAdd)
                self.assertEqual((got["ok"], got["did"]), (True, f"{fig['id']} is up already"), fig["id"])
            else:
                self.assertEqual((got["ok"], got.get("code"), got.get("hint")), (False, "bad-target", "nothing left to add"), fig["id"])

    def test_show_puts_up_the_whole_first_group(self):
        checked = 0
        for fig, session in menu_figures():
            groups = [g["id"] for g in fr.resolve(fig, session)["groups"]]
            if not groups:
                continue
            reports = []
            for text in (f"show {fig['id']}", f"show {fig['id']}:{groups[0]}"):
                board = fr.Board(session)
                reports.append(board.apply(1, tag(text))["report"]["figures"])
            self.assertEqual(reports[0], reports[1], fig["id"])
            first = reports[0][0]["groups"][0]
            self.assertEqual(first["partsShown"], first["parts"], fig["id"])
            checked += first["parts"] > 1
        self.assertGreater(checked, 0)

    def test_a_point_runs_after_the_show_written_after_it(self):
        for fig, session in menu_figures():
            board = fr.Board(session)
            got = board.apply(1, tag(f"point {fig['id']}:all; show {fig['id']}"))
            self.assertTrue(got["results"][0]["ok"], (fig["id"], got["results"][0]))
            self.assertEqual([r["cue"] for r in got["results"]], [f"point {fig['id']}:all", f"show {fig['id']}"])

    def test_words_two_cells_share_are_refused_naming_both_even_after_a_point_at_one(self):
        # figure.json address.wordsMatch: no tie-break by where the laser last was; the refusal names the parts.
        tried = 0
        for fig, session in menu_figures():
            got = fr.resolve(fig, session)
            cells = [p for p in got["parts"] if p["kind"] == "cell"]
            path = cells[0]["path"].rsplit("/", 1)[0] if len(cells) >= 2 else None
            if not path or "from" in json.dumps(fig) or len(fr.member_parts(got, None)) != len(got["parts"]):
                continue
            doc = json.loads(json.dumps(fig))
            node = doc
            for step in path.split("/")[1:]:
                node = node[int(step)] if isinstance(node, list) else node[step]
            if not all(isinstance(c, dict) for c in node):
                continue
            node[-1]["text"] = node[-2]["text"] = "twin"
            session = dict(session, figures=[doc])
            board = fr.Board(session)
            board.apply(1, tag(f"show {doc['id']}:all"))
            last = [p for p in fr.resolve(doc, session)["parts"] if p["kind"] == "cell" and p["path"].startswith(path + "/")][-1]   # the twins are this list's last two
            near = next(n for n in last["names"] if re.fullmatch(r"[0-9]+|[a-z][a-z0-9-]*\.[0-9]+", n))
            board.apply(2, tag(f"point {doc['id']}:{near}"))
            got = board.apply(3, tag(f'highlight {doc["id"]}:"twin"'))["results"][0]
            self.assertFalse(got["ok"], doc["id"])
            self.assertEqual(got["code"], "ambiguous", doc["id"])
            self.assertIn(" or ", got["hint"], doc["id"])
            self.assertEqual([m for m in board.get(doc["id"])["marks"] if not m.get("own")], [], doc["id"])
            tried += 1
        self.assertGreater(tried, 0)

    def test_a_view_whose_builder_reads_a_run_is_refused_for_want_of_one(self):
        for name, case in cases("made/"):
            view = case["cue"]["args"].get("view") if case["cue"]["verb"] == "see" else None
            alias = (conformance.ff.CUES["views"].get(view) or {}).get("alias") if view else None
            if alias and fr.needs_run(fr.ALIASES[alias]):
                self.assertEqual(case["out"]["figure"], {"refuse": {"code": "unbound-name", "at": "data.run"}}, case["id"])

    def test_a_text_counted_by_characters_takes_several_values_as_one_text(self):
        rows = [t for t, r in conformance.type_rows().items() if r.get("size") == "characters"]
        self.assertTrue(rows)
        for type_name in rows:
            facts = conformance.facts(params=[("a", type_name)])
            got = fr.made({"verb": "put", "text": "put a = p q", "args": fr.cue_args("put a = p q")}, {"room": "lesson", "facts": facts})
            self.assertEqual(got["data"]["given"]["a"], "pq", type_name)

    def test_points_run_last_and_results_keep_written_order(self):
        board = None
        for name, case in cases("board/"):
            board = fr.Board(case["session"], case["learner"])
            for step in case["steps"]:
                if "erase" in step:
                    board.erase(step["erase"])
                    continue
                if "reply" in step:
                    board.reply(step["reply"])
                    continue
                if "trial" in step:
                    board.trial(step["trial"]["tags"], step["trial"]["tag"])
                    continue
                got = board.apply(step["seq"], step["tag"])
                self.assertEqual([r["cue"] for r in got["results"]], [c["text"] for c in step["tag"]["cues"]])
        self.assertIsNotNone(board)

    def test_a_mark_over_two_figures_keeps_its_words_and_is_then_not_sure(self):
        """figure.json refusal.fixes apart, as the engine's fixes.test.mjs checks it."""
        session = next(c for _, c in cases("board/") if c["what"].startswith("a cue's effects"))["session"]
        board = fr.Board(session)
        cue = lambda t, **args: {"verb": t.split(" ", 1)[0], "text": t, "args": args or fr.cue_args(t)}
        board.apply(1, {"text": "", "cues": [cue("see a"), cue("put a = 1 2 3 named b")]})
        fix = lambda verb, **args: board.apply(2, {"text": "", "cues": [cue(verb + " x", **args)]})["results"][0]["fix"]
        self.assertEqual(fix("pointer", where=["a:a.0", "b:b.1"], words="look"), {"cue": 'pointer a:a.0 "look"; pointer b:b.1 "look"', "sure": False})
        self.assertEqual(fix("highlight", where=["a:a.0", "b:b.1"], words="look"), {"cue": "highlight a:a.0; highlight b:b.1", "sure": False})
        self.assertEqual(fix("highlight", where=["a:a.0", "b:b.1"], tone="good"), {"cue": "highlight a:a.0 as good; highlight b:b.1 as good", "sure": True})

    def test_a_trial_leaves_no_trace_and_every_fix_reads_and_draws(self):
        """figure.json engine.trial and refusal.fixes: a trial before each tag changes nothing the board reports or does next; each
        fix a refusal carries is cues the reader keeps, and each is done on the board as it was when the cue was refused."""
        fixes = 0
        for name, case in cases("board/"):
            board, twin = fr.Board(case["session"], case["learner"]), fr.Board(case["session"], case["learner"])
            for step in case["steps"]:
                if "erase" in step or "trial" in step:
                    continue
                if "reply" in step:
                    self.assertEqual(board.reply(step["reply"]), twin.reply(step["reply"]))
                    continue
                twin.trial([], step["tag"])
                before = board.copy()
                got = board.apply(step["seq"], step["tag"])
                self.assertEqual(got, twin.apply(step["seq"], step["tag"]), f"{case['id']}: a trial left a trace")
                for i, r in enumerate(got["results"]):
                    if "fix" not in r:
                        continue
                    fixes += 1
                    cues = [{"verb": t.split(" ", 1)[0], "text": t, "args": fr.cue_args(t)} for t in ff.split_cues(r["fix"]["cue"])]
                    for cue in cues:
                        self.assertTrue(ff.VERBS[cue["verb"]].fullmatch(cue["text"]), cue["text"])
                    at = before.copy()
                    at.apply_tag({"text": "", "cues": step["tag"]["cues"][:i]})
                    self.assertTrue(all(at.run_cue(c)["ok"] for c in cues), f"{case['id']}: {r['fix']['cue']}")
        self.assertGreater(fixes, 5)

    def test_a_trial_skips_a_tag_its_seq_says_is_applied(self):
        """figure.json engine.trial: a tag listed with a seq the board has applied is not applied again and answers nothing."""
        for name, case in cases("board/"):
            tags = [s for s in case["steps"] if "tag" in s and "seq" in s]
            if len(tags) < 2:
                continue
            board, twin = fr.Board(case["session"], case["learner"]), fr.Board(case["session"], case["learner"])
            board.apply(tags[0]["seq"], tags[0]["tag"])
            twin.apply(tags[0]["seq"], tags[0]["tag"])
            tried = board.trial([tags[0]["tag"]], tags[1]["tag"], [tags[0]["seq"]])
            self.assertEqual(tried[0], [])
            self.assertEqual(tried[1], twin.apply(tags[1]["seq"], tags[1]["tag"])["results"])
            return
        self.fail("no board case with two tags")

    def test_cue_args_round_trip_the_grammar(self):
        for name, case in cases("cues/"):
            tag = case["out"]["tag"]
            for cue in (tag or {}).get("cues", []):
                self.assertTrue(ff.VERBS[cue["verb"]].fullmatch(cue["text"]))
                if cue["verb"] in ("show", "unmark", "clear") and cue["args"].get("figure"):
                    self.assertIn(cue["args"]["figure"], cue["text"])

    def test_number_text_has_no_exponent(self):
        for name, case in cases("numbers"):
            self.assertNotIn("e", case["out"].lower().replace("∞", ""))

    def test_tone_by_value_compares_a_number_as_a_number(self):
        session = {"room": "lesson", "facts": {}, "values": {}}
        row = lambda tones, **more: {"format": 1, "id": "f", "form": "row", "made": "code", "data": {"given": {"v": [10, 5, 1, 100, 9], "mid": 5}},
                                     "row": {"strips": [{"id": "s", "from": {"each": "{{given.v}}", "tones": tones, **more}}]}}
        tones = lambda doc: [c.get("tone") for c in fr.resolve(doc, session)["figure"]["row"]["strips"][0]["cells"]]
        self.assertEqual(tones(row([{"is": "{{given.mid}}", "by": "lt", "tone": "good"}])), [None, None, "good", None, None])
        self.assertEqual(tones(row([{"is": "5", "by": "lt", "tone": "good"}])), [None, None, "good", None, None])
        self.assertEqual(tones(row([{"is": "{{given.mid}}", "by": "ge", "tone": "good"}], digits={"base": 2})), ["good", "good", None, "good", "good"])

    def test_a_grid_whose_row_tones_clash_on_a_text_is_refused(self):
        session = {"room": "lesson", "facts": {}, "values": {}}
        grid = lambda rows: {"format": 1, "id": "f", "form": "grid", "made": "code", "data": {"given": {"rows": rows}}, "grid": {"from": {"each": "{{given.rows}}", "tone": "{{.[0]}}"}}}
        self.assertEqual(fr.resolve(grid([["a", "x"], ["b", "x"]]), session)["refuse"]["at"], "grid.tones")
        self.assertNotIn("refuse", fr.resolve(grid([["a", "x"], ["a", "y"]]), session))

    def test_an_at_sign_in_words_is_no_live_address(self):
        self.assertFalse(fr.needs_run({"data": {}, "row": {"strips": [{"cells": [{"text": "b@W-1"}]}]}}))
        self.assertTrue(fr.needs_run({"data": {}, "marks": [{"kind": "pointer", "at": ["s.@i"]}]}))

    def test_a_list_of_records_reads_as_objects_of_its_items_class(self):
        employees = fr.read([[7, 4, [9]], [9, 1, []]], "list<employee>")
        self.assertEqual([e.cls for e in employees], ["Employee", "Employee"])
        self.assertEqual(employees[0].places["importance"], 4)

    def test_derive_refuses_what_is_no_formula_on_one_line_and_what_gives_no_finite_number(self):
        given = {"a": 6, "b": 4, "big": 1e200, "n": 64}
        for formula in (" a + b", "a\n+ b", "a + b # sum", "round(a, )", "big ** n", "big * big - big * big", "min(a)"):
            with self.assertRaises(ValueError, msg=formula):
                ff.derived({"given": given, "derive": [{"name": "d", "formula": formula}]})
        self.assertEqual(ff.derived({"given": {"a": 1, "b": 0.1}, "derive": [{"name": "d", "formula": "a // b"}]}), {"d": 9})


class Runs(unittest.TestCase):
    """A run on the board: the reference against the formats' own examples and the set's run files."""

    @staticmethod
    def views():
        import yaml
        index = yaml.safe_load((ROOT / "formats/examples/figures.yaml").read_text())["figures"]
        for entry in index:
            if entry["file"].startswith("run-view-"):
                doc = json.loads((ROOT / "formats/examples/figures" / entry["file"]).read_text())
                trace = json.loads((ROOT / "formats/examples/traces" / entry["trace"]).read_text())
                yield entry, doc, trace

    def test_the_reference_makes_every_run_view_example(self):
        import run_reading as rr
        n = 0
        for entry, doc, trace in self.views():
            test = entry["question"]["tests"][trace["test"]]
            run = {"solution": trace["solution"], "test": trace["test"], "args": test["args"], "expected": test.get("expected"),
                   "walk": ff.choose_steps(trace), "trace": trace}
            made = rr.view(run, conformance.question_facts(entry["question"]))
            self.assertEqual(made.get("figure"), doc, entry["file"])
            n += 1
        self.assertGreaterEqual(n, 4)

    def test_every_run_view_example_walks_as_the_rule_chooses(self):
        for entry, doc, trace in self.views():
            walk = {k: v for k, v in doc["data"]["run"].items() if k != "solution"}
            self.assertEqual(ff.choose_steps(trace), walk, entry["file"])

    def test_a_kept_mark_needs_keep(self):
        for entry, doc, trace in self.views():
            steps = ff.replay(trace, doc["data"]["run"])
            for fig in doc.get("figures", [doc]):
                if not any(m.get("keep") for m in fig.get("marks", [])):
                    self.assertEqual(ff.kept(fig, steps, len(steps) - 1, "wrote"), [], entry["file"])

    def test_one_plain_step_a_reply(self):
        can = list(conformance.CLIENT["verbs"]) + ["run", "step"]
        now = {"room": "lesson", "has": conformance.EVERY, "can": can, "counts": {"cues": 0, "points": 0}}
        got = fr.cue_read("BOARD step; step back; step; step end", now)
        self.assertEqual([c["text"] for c in got["tag"]["cues"]], ["step", "step back", "step end"])
        self.assertEqual([d["code"] for d in got["drops"]], ["too-many"])
        self.assertEqual(got["counts"].get("steps"), 1)
        self.assertNotIn("steps", fr.cue_read("BOARD step back", now)["counts"])

    def test_every_run_line_fits_its_budget_and_says_its_step(self):
        most = fr.SHEET["report"]["runMost"]
        n = 0
        for name, case in cases("runs/lines"):
            for k, line in enumerate(case["out"]):
                self.assertLessEqual(len(line["text"]), most, case["id"])
                self.assertEqual(line["step"], k, case["id"])
                n += 1
        self.assertTrue(n)

    def test_every_run_case_file_is_listed_for_a_client_with_run(self):
        _, files = the_set()
        index = files["index.json"]
        runs = [name for name in files if name.startswith("runs/")]
        self.assertTrue(runs)
        listed = index["files"] if "run" in conformance.CLIENT["verbs"] else index["runs"]
        self.assertEqual(sorted(runs), sorted(n for n in listed if n.startswith("runs/")))

    def test_every_step_of_every_run_view_resolves(self):
        for name, case in cases("runs/steps"):
            self.assertTrue(case["out"], case["id"])
            for k, out in enumerate(case["out"]):
                self.assertNotIn("refuse", out, f"{case['id']} step {k}")


class Live(unittest.TestCase):
    """Live try: the trace call, forget, args and the try cue, and the live files of the set."""

    @staticmethod
    def board(runs=()):
        import live_cases as lc
        q, stored = lc.question()
        session, board = lc.opened(conformance, q, [stored], runs)
        return lc, q, board

    def test_the_live_files_are_listed_under_live_until_the_client_performs_try(self):
        _, files = the_set()
        index = files["index.json"]
        live = [name for name in files if name.startswith("live/")]
        self.assertTrue(live)
        if "try" in conformance.CLIENT["verbs"]:
            self.assertTrue(set(live) <= set(index["files"]))
        else:
            self.assertEqual(sorted(live), index["live"])
            self.assertFalse(set(live) & set(index["files"]))

    def test_every_answer_and_run_of_the_live_files_fits_the_schema(self):
        held, args, run = board_def("response/properties/held"), board_def("response/properties/args"), board_def("run")
        _, files = the_set()
        n = 0
        for name, body in files.items():
            if not name.startswith("live/"):
                continue
            for case in body["cases"]:
                if name == "live/trace.json":
                    for r in [case["run"]] if "run" in case else []:
                        if case["out"].get("error") is None:
                            self.assertEqual(list(run.iter_errors(r)), [], case["id"])
                    if "held" in case["out"]:
                        self.assertEqual(list(held.iter_errors(case["out"]["held"])), [], case["id"])
                        n += 1
                for step in case.get("steps", []):
                    if "args" in step:
                        self.assertEqual(list(args.iter_errors(step["out"]["args"] | ({"hint": "x"} if not step["out"]["args"]["ok"] else {}))), [], case["id"])
                        n += 1
                    if "trace" in step:
                        self.assertEqual(list(run.iter_errors(step["trace"])), [], case["id"])
                    if step.get("out", {}).get("report", {}).get("run"):
                        self.assertEqual(list(board_def("report").iter_errors(step["out"]["report"])), [], case["id"])
        self.assertGreater(n, 10)

    def test_a_run_of_yours_replaces_only_the_run_of_its_test_and_forget_lets_go_of_all(self):
        lc, q, board = self.board()
        nums = q["tests"]["example-2"]["args"]["nums"]
        short, _ = lc.walk_learner_sum(nums, 2, "example-2")
        given, _ = lc.walk_learner_sum([4, 4], 1, "given")
        board.trace(lc.recorded(short, {"nums": nums}, 10))
        board.trace(lc.recorded(given, {"nums": [4, 4]}, 8))
        self.assertEqual(board.holds(), [["sum-by-index", "example-1"], ["yours", "example-2"], ["yours", "given"]])
        board.trace(lc.recorded(short, {"nums": nums}, 10))
        self.assertEqual(board.holds(), [["sum-by-index", "example-1"], ["yours", "given"], ["yours", "example-2"]])
        board.forget()
        self.assertEqual(board.holds(), [["sum-by-index", "example-1"]])

    def test_a_refused_run_replaces_nothing_and_a_bad_one_is_an_error(self):
        lc, q, board = self.board()
        nums = q["tests"]["example-2"]["args"]["nums"]
        short, _ = lc.walk_learner_sum(nums, 2, "example-2")
        closed, _ = lc.walk_learner_closed(nums, "example-2")
        before = board.holds()
        self.assertIn("refuse", board.trace(lc.recorded(closed, {"nums": nums}, 10)))
        self.assertEqual(board.holds(), before)
        self.assertEqual(board.trace({"solution": "yours"})["error"]["code"], "bad-request")

    def test_forget_takes_a_run_of_yours_off_the_board_and_no_other(self):
        lc, q, board = self.board()
        nums = q["tests"]["example-2"]["args"]["nums"]
        short, _ = lc.walk_learner_sum(nums, 2, "example-2")
        given, _ = lc.walk_learner_sum([4, 4], 1, "given")
        board.trace(lc.recorded(short, {"nums": nums}, 10))
        board.apply(1, {"cues": [{"verb": "run", "text": "run yours", "args": {}}]})
        board.trace(lc.recorded(given, {"nums": [4, 4]}, 8))
        self.assertEqual(board.report()["run"]["solution"], "yours")
        board.forget()
        self.assertNotIn("run", board.report())
        self.assertNotIn("yours", [f["id"] for f in board.report()["figures"]])
        board.apply(3, {"cues": [{"verb": "run", "text": "run sum-by-index", "args": {}}]})
        board.forget()
        self.assertEqual(board.report()["run"]["solution"], "sum-by-index")

    def test_run_yours_with_no_test_names_the_recorded_test_before_given(self):
        lc, q, board = self.board()
        nums = q["tests"]["example-2"]["args"]["nums"]
        short, _ = lc.walk_learner_sum(nums, 2, "example-2")
        given, _ = lc.walk_learner_sum([4, 4], 1, "given")
        board.trace(lc.recorded(given, {"nums": [4, 4]}, 8))
        board.trace(lc.recorded(short, {"nums": nums}, 10))
        board.apply(1, {"cues": [{"verb": "run", "text": "run yours", "args": {}}]})
        self.assertEqual(board.report()["run"]["test"], "example-2")

    def test_every_branch_of_the_trace_call_has_a_case(self):
        _, files = the_set()
        outs = [c["out"] for c in files["live/trace.json"]["cases"]]
        kinds = {("held" if "held" in o else "refuse:" + o["refuse"]["code"] if "refuse" in o else "error" if "error" in o else "forget") for o in outs}
        self.assertEqual(kinds, {"held", "refuse:unbound-name", "refuse:too-many", "error", "forget"})
        steps = [o["held"]["steps"] for o in outs if "held" in o]
        self.assertIn(0, steps)
        self.assertTrue(any(o["held"]["walk"]["steps"] == "call" for o in outs if "held" in o))

    def test_no_question_of_the_catalog_names_an_approach_or_wrong_idea_yours_or_given(self):
        found = []
        for path in (ROOT / "catalog/questions").glob("*/*/solutions/solutions.yaml"):
            if re.search(r"^\s*(?:-\s*)?id:\s*[\"']?(?:yours|given)[\"']?\s*$", path.read_text(), re.M):
                found.append(str(path.relative_to(ROOT)))
        self.assertEqual(found, [])

    def test_every_live_run_line_says_its_step_and_fits_its_budget(self):
        most = fr.SHEET["report"]["runMost"]
        n = 0
        for name, case in cases("live/lines"):
            for k, line in enumerate(case["out"]):
                self.assertLessEqual(len(line["text"]), most, case["id"])
                self.assertEqual(line["step"], k, case["id"])
                n += 1
        self.assertTrue(n)
        stops = [c["out"][-1]["text"] for _, c in cases("live/lines") if "stops here" in c["out"][-1]["text"]]
        self.assertGreaterEqual(len(stops), 3)



class PutAndNote(unittest.TestCase):
    """The put endings, a view's type reading and a note's lines (formats/cues.json verbs.put and verbs.note)."""
    FREE = {"room": "lesson", "facts": {"params": [{"name": "p", "type": "list<int>"}], "example": {"id": "t", "args": {"p": [1]}}}, "values": {}}

    def test_put_reads_its_ending_off(self):
        self.assertEqual(fr.cue_args("put a = 1 2 as array part by part named f"),
                         {"sets": [{"name": "a", "rows": [[{"k": "n", "t": "1"}, {"k": "n", "t": "2"}]]}], "view": "array", "parts": True, "named": "f"})
        self.assertNotIn("parts", fr.cue_args("put a = part by part"))

    def test_a_note_joins_its_lines(self):
        self.assertEqual(fr.cue_args('note "one" "two" named n'), {"words": "one\ntwo", "named": "n"})

    def test_a_view_that_names_a_type_reads_by_it(self):
        fig = fr.made({"verb": "put", "args": fr.cue_args("put t = 5 3 8 null 4 as tree")}, self.FREE)
        self.assertEqual(fig["tree"]["from"]["read"], "level-order")
        got = fr.resolve(fig, self.FREE)
        self.assertEqual(sum(1 for part in got["parts"] if part["kind"] == "node"), 4)

    def test_part_by_part_shows_one_part_and_add_the_next(self):
        board = fr.Board(self.FREE)
        board.apply(1, {"cues": [{"verb": "put", "text": "", "args": fr.cue_args("put w = 4 2 7 part by part")}]})
        self.assertEqual(board.get("w")["shown"], 1)
        board.apply(2, {"cues": [{"verb": "add", "text": "", "args": {"figure": "w"}}]})
        self.assertEqual(board.get("w")["shown"], 2)

    def test_named_never_takes_the_examples_id(self):
        board = fr.Board(self.FREE)
        board.apply(1, {"cues": [{"verb": "see", "text": "", "args": {"scope": None, "name": "p"}}]})
        got = board.apply(2, {"cues": [{"verb": "put", "text": "", "args": fr.cue_args("put p = 9 9 named p")}]})
        self.assertEqual(got["results"][0]["code"], "bad-target")

    def test_a_row_view_takes_one_row_and_an_empty_note_is_refused(self):
        self.assertEqual(fr.made({"verb": "put", "args": fr.cue_args("put b = 1 0 / 0 1 as array")}, self.FREE)["refuse"]["code"], "bad-body")
        self.assertEqual(fr.made({"verb": "note", "args": {"words": "\n"}}, self.FREE)["refuse"]["code"], "bad-format")

    def test_named_puts_stand_together(self):
        board = fr.Board(self.FREE)
        board.apply(1, {"cues": [{"verb": "put", "text": "", "args": fr.cue_args(t)} for t in ("put p = 1 2 named before", "put p = 1 3 named after")]})
        self.assertEqual([e["id"] for e in board.on], ["before", "after"])


if __name__ == "__main__":
    unittest.main()


class CallsBy(unittest.TestCase):
    """{{run.$calls}}: each call carries $by, its caller's variables as they stood when the call was made (figure.json
    builder.calls), so two calls one loop makes tell apart the choice that made each; a tree's from.edge reads it."""

    TRACE = {"format": 1, "solution": "s", "test": "t", "language": "python", "entry": "pay", "frames": [
        {"line": 1, "enter": {"fn": "pay", "text": "pay(2)", "args": [["rest", 2]]}},
        {"line": 3, "set": {"coin": 1}},
        {"line": 1, "enter": {"fn": "pay", "text": "pay(1)", "args": [["rest", 1]]}, "exit": None},
        {"line": 3, "set": {"coin": 2}},
        {"line": 1, "enter": {"fn": "pay", "text": "pay(0)", "args": [["rest", 0]]}, "exit": None},
        {"line": 5, "exit": None}]}

    def test_two_calls_from_one_loop_carry_the_coin_each_was_made_with(self):
        import figure_reading as fr
        state = ff.replay(self.TRACE, {"steps": "call", "fn": "pay"})[-1]
        top = ff.calls_tree(state, "pay")[0]
        self.assertEqual(top["$by"], {})   # the first call has no caller the run follows
        self.assertEqual([(k["rest"], k["$by"]["coin"]) for k in top["$kids"]], [(1, 1), (0, 2)])
        read = fr.run_calls(state, "pay", {})[0]
        self.assertEqual([k["$by"]["coin"] for k in read["$kids"]], [1, 2])
