"""Tests of question_figures.py: a broken case for each rule of formats/question-figures.json it checks.

    python -m unittest discover -s jobs/verify -p 'test_question_figures.py'
"""
import copy
import sys
import tempfile
import unittest
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import question_figures as qf  # noqa: E402

DIAGRAM = {"id": "diagram", "form": "network", "title": "The whole system",
           "reveal": [{"id": "start", "role": "setup", "label": "the caller"}, {"id": "store", "role": "answer", "label": "where it keeps things"}],
           "network": {"style": "system", "nodes": [{"id": "client", "label": "Browser", "kind": "client"},
                                                    {"id": "api", "label": "Service", "kind": "service", "lane": "read"},
                                                    {"id": "db", "label": "Store", "kind": "database", "reveal": "store"}],
                       "edges": [{"from": "client", "to": "api"}, {"from": "api", "to": "db"}]}}
FLOW = {"id": "read", "form": "sequence", "title": "Reading one thing", "reveal": [{"id": "hops", "role": "answer", "each": True}],
        "sequence": {"numbered": True, "actors": [{"id": "client", "of": "diagram"}, {"id": "api", "of": "diagram"}, {"id": "db", "of": "diagram"}],
                     "messages": [{"from": "client", "to": "api", "label": "get", "detail": "The browser asks."},
                                  {"from": "api", "to": "db", "label": "read", "detail": "The service reads the store."},
                                  {"from": "api", "to": "client", "label": "{{given.ok}}", "reply": True, "detail": "It answers."}]}}
CASE = {"id": "twice", "form": "row", "title": "An event that arrives twice",
        "reveal": [{"id": "sent", "role": "example", "label": "what arrives"}, {"id": "kept", "role": "answer", "label": "what is kept"}],
        "row": {"strips": [{"label": "What arrives", "cells": [{"text": "e1"}, {"text": "e1"}]},
                           {"label": "What is kept", "reveal": "kept", "cells": [{"text": "e1"}]}]}}
GOOD = {"format": 1, "given": {"ok": "200"}, "figures": [DIAGRAM, FLOW, CASE]}


class Written(unittest.TestCase):
    def folder(self, doc):
        d = Path(tempfile.mkdtemp())
        (d / qf.FILE).write_text(yaml.safe_dump(doc, sort_keys=False))
        return d

    def problems(self, doc, track="hld"):
        return qf.problems(self.folder(doc), {"estimates": []}, track)

    def broken(self, change):
        doc = copy.deepcopy(GOOD)
        change(doc)
        return self.problems(doc)

    def test_the_good_file_passes_and_reaches_the_board_as_written(self):
        self.assertEqual(self.problems(GOOD), [])
        figs = qf.figures(self.folder(GOOD))
        self.assertEqual([f["id"] for f in figs], ["diagram", "read", "twice"])
        self.assertEqual(figs[1]["data"], {"given": {"ok": "200"}})
        self.assertEqual({f["made"] for f in figs}, {"writer"})

    def test_a_flow_names_a_part_as_the_system_ends_up_calling_it(self):
        import written_figures as written
        diagram = copy.deepcopy(DIAGRAM)
        diagram["network"]["nodes"][1]["label"] = "{{given.api}}"
        diagram["data"] = {"given": {"api": "Service"}}
        diagram["reveal"][1]["given"] = {"api": "Two services"}
        self.assertEqual(written._nodes(["api"], diagram)[0]["label"], "Two services")
        import figure_reading as reading
        flow = {"id": "read", "form": "sequence", "sequence": {"actors": [{"id": "api", "of": "diagram"}]}}
        reading.of_nodes(flow, {"figures": [diagram]})
        self.assertEqual(flow["sequence"]["actors"][0]["label"], "Two services")

    def test_a_dsa_list_is_not_this_file(self):
        d = Path(tempfile.mkdtemp())
        (d / qf.FILE).write_text(yaml.safe_dump([{"id": "a", "kind": "array"}]))
        self.assertFalse(qf.written(d))

    def test_every_group_has_a_role_in_order_and_a_label_when_there_are_two(self):
        self.assertTrue(any("role" in p for p in self.broken(lambda d: d["figures"][2]["reveal"][0].pop("role"))))
        self.assertTrue(any("run example, then setup, then answer" in p for p in self.broken(lambda d: d["figures"][2]["reveal"].reverse())))
        self.assertTrue(any("labels each" in p for p in self.broken(lambda d: d["figures"][2]["reveal"][1].pop("label"))))

    def test_a_picture_that_replays_a_run_has_no_example_group(self):
        def refusal(**change):
            fig = {**copy.deepcopy(CASE), "data": {"test": "example-1", "run": {"solution": "scan", "steps": "loop"}}, **change}
            return [p for p in self.problems({**GOOD, "figures": [DIAGRAM, FLOW, fig]}) if "replays a run" in p]
        walk = [{"id": "sent", "role": "example"}]
        self.assertIn("role: answer", refusal(reveal=walk)[0])
        self.assertIn("role: setup", refusal(reveal=walk, id="question")[0])
        self.assertIn("role: setup", refusal()[0])
        self.assertEqual(refusal(reveal=[{"id": "sent", "role": "answer"}]), [])
        self.assertEqual(refusal(data={"test": "example-1"}), [], "a still picture's example is what an interview shows")
        scene = {"id": "both", "title": "Two lists", "data": {"test": "example-1", "run": {"solution": "scan", "steps": "loop"}},
                 "figures": [{k: v for k, v in {**CASE, "reveal": walk}.items() if k != "title"}], "rows": [["twice"]]}
        self.assertEqual([p for p in self.problems({**GOOD, "figures": [DIAGRAM, FLOW, scene]}) if "replays a run" in p], [])

    def test_a_title_is_required_and_short(self):
        self.assertTrue(self.broken(lambda d: d["figures"][2].pop("title")))
        self.assertTrue(self.broken(lambda d: d["figures"][2].update(title="x" * 61)))

    def test_a_service_has_a_lane_no_other_kind_does_and_a_note_is_short(self):
        nodes = lambda d: d["figures"][0]["network"]["nodes"]
        self.assertTrue(any("no lane" in p for p in self.broken(lambda d: nodes(d)[1].pop("lane"))))
        self.assertTrue(self.broken(lambda d: nodes(d)[1].update(lane="up")))
        self.assertTrue(any("no lane" in p for p in self.broken(lambda d: nodes(d)[2].update(lane="write"))))
        self.assertEqual(self.broken(lambda d: nodes(d)[2].update(note="kept for days")), [])
        self.assertTrue(any("at most 24" in p for p in self.broken(lambda d: nodes(d)[2].update(note="x" * 25))))

    def test_a_typed_number_is_refused_and_the_converters_flag_too(self):
        self.assertTrue(any("typed-number" in p for p in self.broken(lambda d: d["figures"][2]["row"]["strips"][0]["cells"].append({"text": "3 opens"}))))
        self.assertTrue(self.broken(lambda d: d["figures"][2].update(numbers="typed")))

    def test_given_values_are_shown_and_named(self):
        self.assertTrue(any("no figure shows it" in p for p in self.broken(lambda d: d["given"].update(spare=1))))
        self.assertTrue(any("names no value" in p for p in self.broken(lambda d: d.pop("given"))))
        self.assertTrue(self.broken(lambda d: d["figures"][2].update(data={"given": {"x": 1}})))

    def test_the_diagram_a_flow_and_lines_along_its_edges(self):
        self.assertTrue(any("has a figure diagram" in p for p in self.broken(lambda d: d["figures"].pop(0))))
        self.assertTrue(any("no flow" in p for p in self.broken(lambda d: d["figures"][1]["sequence"].pop("numbered"))))
        self.assertTrue(any("runs along no edge" in p for p in self.broken(lambda d: d["figures"][1]["sequence"]["messages"].append({"from": "client", "to": "db", "label": "peek", "detail": "It skips the service."}))))
        self.assertEqual(self.problems({"format": 1, "figures": [CASE]}, track="lld"), [])

    def test_a_map_is_the_builds_and_follows_each_class_diagram(self):
        self.assertTrue(any("-map" in p for p in self.broken(lambda d: d["figures"][2].update(id="twice-map"))))
        classes = {"id": "classes", "form": "network", "title": "The classes",
                   "reveal": [{"id": "base", "role": "answer", "label": "the first design"}, {"id": "later", "role": "answer", "label": "a stage", "stage": "two"}],
                   "network": {"style": "classes", "nodes": [{"id": "a", "label": "A", "compartments": [{"title": "methods", "lines": [{"text": "go()", "reveal": "later"}]}]},
                                                             {"id": "b", "label": "B"}], "edges": [{"from": "a", "to": "b", "kind": "owns"}]}}
        figs = qf.figures(self.folder({"format": 1, "figures": [classes]}))
        self.assertEqual([f["id"] for f in figs], ["classes", "classes-map"])
        self.assertNotIn("compartments", figs[1]["network"]["nodes"][0])
        self.assertEqual([g["id"] for g in figs[1]["reveal"]], ["base"], "a group left with no part goes")
        # A group whose given changes a class's note stays: the map moves on though only members are added.
        noted = copy.deepcopy(classes)
        noted["network"]["nodes"][0]["note"] = "{{given.a_note}}"
        noted["reveal"][1]["given"] = {"a_note": "it goes"}
        figs = qf.figures(self.folder({"format": 1, "given": {"a_note": "it stands"}, "figures": [noted]}))
        self.assertEqual([g["id"] for g in figs[1]["reveal"]], ["base", "later"])
        # The board guesses data from fields with no method: the map, which has no members, says so in words.
        classes["network"]["nodes"][1]["compartments"] = [{"title": "fields", "lines": [{"text": "n: int"}]}]
        figs = qf.figures(self.folder({"format": 1, "figures": [classes]}))
        self.assertEqual([n.get("kind") for n in figs[1]["network"]["nodes"]], [None, "data"])

    def test_the_dossier_names_figures_and_groups_the_file_has(self):
        folder = self.folder(GOOD)
        dossier = {"clarifications": [{"question": "q", "answer": "a", "figures": ["twice:sent"]}],
                   "deepDives": [{"question": "q", "goodAnswer": "a", "push": "a second push", "figures": ["read"]}],
                   "neverReveal": ["keep it secret"], "teaching": {"lesson": [{"ask": "a question", "goal": "a goal", "figures": ["diagram:start"]}]}}
        self.assertEqual(qf.dossier_problems(dossier, folder), [])
        for change, found in ((lambda d: d["deepDives"][0].update(figures=["nope"]), "is not a figure"),
                              (lambda d: d["teaching"]["lesson"][0].update(figures=["diagram:nope"]), "has no group"),
                              (lambda d: d["clarifications"][0].update(figures=["twice:kept"]), "not an example group"),
                              (lambda d: d["deepDives"][0].pop("push"), "second push"),
                              (lambda d: d["teaching"].update(visualScripts=[{"title": "t", "input": "i", "steps": ["a", "b"]}]), "visualScripts"),
                              (lambda d: d.update(neverReveal=["arrives twice"]), "neverReveal holds back"),
                              (lambda d: d.update(safeWords=[{"for": "not held", "say": "words"}]), "not a phrase of neverReveal")):
            d = copy.deepcopy(dossier)
            change(d)
            self.assertTrue(any(found in p for p in qf.dossier_problems(d, folder)), found)

def net(nodes, edges=(), reveal=None, fid="build", style="system"):
    """A small figure for the held-back-word checks: groups default to a setup and an answer."""
    return {"id": fid, "form": "network", "title": "A design",
            "reveal": reveal or [{"id": "first", "role": "setup", "label": "what it starts from"}, {"id": "later", "role": "answer", "label": "what comes next"}],
            "network": {"style": style, "nodes": nodes, "edges": list(edges)}}


class Held(unittest.TestCase):
    """The held-back-word check of a dossier (dossier_problems): where each text shows, and what matches."""

    def folder(self, *figs, given=None):
        d = Path(tempfile.mkdtemp())
        doc = {"format": 1, "figures": list(figs)}
        if given:
            doc["given"] = given
        (d / qf.FILE).write_text(yaml.safe_dump(doc, sort_keys=False))
        return d

    def held(self, figs, held, given=None):
        """Only the held-back-word failures of a dossier with the given phrases held back."""
        folder = self.folder(*figs, given=given)
        dossier = {"neverReveal": held, "teaching": {"lesson": [{"ask": "q", "goal": "g", "figures": [figs[0]["id"]]}]}}
        return [p for p in qf.dossier_problems(dossier, folder) if "neverReveal holds back" in p]

    def test_a_part_with_no_reveal_is_placed_by_what_it_hangs_on(self):
        two = [{"id": "a", "label": "Orders"}, {"id": "q", "label": "Queue", "reveal": "later"}]
        # An edge comes with the later of its ends: this one reaches the queue, so it is in the answer group.
        late = net(two, [{"from": "a", "to": "q", "label": "outbox relay"}])
        self.assertEqual(self.held([late], ["outbox relay"]), [])
        # The same edge between two nodes already up is setup, and the phrase shows early.
        early = net([{"id": "a", "label": "Orders"}, {"id": "b", "label": "Billing"}], [{"from": "a", "to": "b", "label": "outbox relay"}])
        self.assertTrue(self.held([early], ["outbox relay"]))
        # A compartment's line comes with its node.
        cls = net([{"id": "k", "label": "Spot", "reveal": "later", "compartments": [{"title": "methods", "lines": [{"text": "pickCharger()"}]}]}], style="classes")
        self.assertEqual(self.held([cls], ["charger"]), [])
        # A message comes with the later of its actors.
        flow = {"id": "flow", "form": "sequence", "title": "A request", "reveal": [{"id": "first", "role": "setup", "label": "who"}, {"id": "later", "role": "answer", "label": "what"}],
                "sequence": {"numbered": True, "actors": [{"id": "x", "label": "Client"}, {"id": "y", "label": "Relay", "reveal": "later"}],
                             "messages": [{"from": "x", "to": "y", "label": "outbox relay", "detail": "It sends."}]}}
        self.assertEqual(self.held([flow], ["outbox relay"]), [])
        # A cell comes with its strip, and a mark with its target.
        row = {"id": "row", "form": "row", "title": "A row", "reveal": [{"id": "first", "role": "setup", "label": "a"}, {"id": "later", "role": "answer", "label": "b"}],
               "row": {"strips": [{"id": "s", "label": "Kept", "reveal": "later", "cells": [{"text": "cursor"}]}]},
               "marks": [{"kind": "ring", "at": ["s"], "text": "cursor here"}]}
        self.assertEqual(self.held([row], ["cursor"]), [])

    def test_a_grids_rows_are_in_its_second_group_and_its_headings_in_its_first(self):
        grid = {"id": "g", "form": "grid", "title": "A table", "reveal": [{"id": "first", "role": "setup", "label": "a"}, {"id": "later", "role": "answer", "label": "b"}],
                "grid": {"columns": ["Name", "Cursor"], "rows": ["a"], "cells": [["x", "y"]]}}
        found = self.held([grid], ["cursor"])
        self.assertEqual(len(found), 1)
        self.assertIn("column 1", found[0])
        grid["grid"].update(columns=["Name", "Value"], cells=[["x", "cursor"]])
        self.assertEqual(self.held([grid], ["cursor"]), [])

    def test_every_shown_text_is_read_tooltips_and_inherited_labels_too(self):
        tip = net([{"id": "a", "label": "Orders", "hover": "It keeps a cursor."}])
        self.assertTrue(self.held([tip], ["cursor"]))
        note = net([{"id": "a", "label": "Orders", "note": "the cursor"}])
        self.assertTrue(self.held([note], ["cursor"]))
        # A flow actor takes its label from the diagram's node: the label shows where the actor does.
        diagram = net([{"id": "a", "label": "Client"}, {"id": "p", "label": "Relay cursor", "reveal": "later"}], [{"from": "a", "to": "p"}], fid="diagram")
        flow = {"id": "flow", "form": "sequence", "title": "A request", "reveal": [{"id": "first", "role": "setup", "label": "who"}],
                "sequence": {"numbered": True, "actors": [{"id": "a", "of": "diagram"}, {"id": "p", "of": "diagram"}],
                             "messages": [{"from": "a", "to": "p", "label": "go", "detail": "It sends."}]}}
        found = self.held([diagram, flow], ["cursor"])
        self.assertEqual(len([p for p in found if "flow" in p]), 1, found)
        self.assertEqual([p for p in found if "diagram" in p], [], "in the diagram it is in the answer group")
        # A group label is read when its group waits for no stage.
        shown = net([{"id": "a", "label": "Orders"}, {"id": "b", "label": "Billing", "reveal": "later"}],
                    reveal=[{"id": "first", "role": "setup", "label": "start"}, {"id": "later", "role": "answer", "label": "the cursor"}])
        self.assertTrue(self.held([shown], ["cursor"]))

    def test_a_group_that_names_a_stage_waits_label_and_all_and_a_figure_of_them_waits_whole(self):
        nodes = [{"id": "a", "label": "Orders"}, {"id": "b", "label": "The cursor", "reveal": "mid"}]
        both = [{"id": "first", "role": "setup", "label": "start"}, {"id": "mid", "role": "setup", "label": "the cursor", "stage": "s2"}]
        # A group that names a stage: its part and its label are exempt.
        self.assertEqual(self.held([net(nodes, reveal=both)], ["cursor"]), [])
        # The same group with no stage is checked, its label and its part.
        unstaged = [both[0], {k: v for k, v in both[1].items() if k != "stage"}]
        self.assertEqual(len(self.held([net(nodes, reveal=unstaged)], ["cursor"])), 2)
        # A first group that names a stage waits too, and what is in the groups that don't is checked.
        first = [{"id": "first", "role": "setup", "label": "start", "stage": "s1"}, {"id": "mid", "role": "setup", "label": "more"}]
        leak = [{"id": "a", "label": "The cursor"}, {"id": "b", "label": "Billing", "reveal": "mid"}, {"id": "c", "label": "The cursor again", "reveal": "mid"}]
        found = self.held([net(leak, reveal=first)], ["cursor"])
        self.assertEqual(len(found), 1, found)
        self.assertIn("node c", found[0])
        # A figure whose groups all name a stage waits whole: its title is exempt too.
        every = [{**both[0], "stage": "s1"}, both[1]]
        titled = net(nodes, reveal=every)
        titled["title"] = "The cursor"
        self.assertEqual(self.held([titled], ["cursor"]), [])
        titled["reveal"] = [both[0], {k: v for k, v in both[1].items() if k != "stage"}]
        self.assertTrue(any("title" in p for p in self.held([titled], ["cursor"])))

    def test_a_class_diagram_names_no_stage_first_then_build_yamls_stages_in_order_and_skips_none_that_adds(self):
        stages = {"stages": ["one", "two", "three"], "adds": {"one": ["go"], "two": ["stop"], "three": ["wait"]}}

        def classes(*groups):
            lines = [{"text": f"m{i}()", "reveal": g} for i, (g, _) in enumerate(groups[1:])]
            return {"id": "classes", "form": "network", "title": "The classes",
                    "reveal": [{"id": g, "role": "answer", "label": f"label of {g}", **({"stage": s} if s else {})} for g, s in groups],
                    "network": {"style": "classes", "nodes": [{"id": "a", "label": "A", "compartments": [{"title": "methods", "lines": lines or [{"text": "m()"}]}]}]}}

        def found(fig, context=stages):
            d = Path(tempfile.mkdtemp())
            (d / qf.FILE).write_text(yaml.safe_dump({"format": 1, "figures": [fig]}, sort_keys=False))
            return [p for p in qf.problems(d, context, "lld") if "stage" in p]

        self.assertEqual(found(classes(("base", None), ("g2", "two"), ("g3", "three"))), [])
        self.assertEqual(found(classes(("base", "one"), ("g2", "two"), ("g3", "three"))), [], "the first stage means from the start")
        self.assertTrue(any("first group" in p and "names no stage or the first stage" in p for p in found(classes(("base", "two"), ("g3", "three")))))
        self.assertTrue(any("is no stage of build.yaml" in p for p in found(classes(("base", None), ("g2", "two"), ("g3", "nope")))))
        self.assertTrue(any("out of build.yaml's order" in p for p in found(classes(("base", None), ("g3", "three"), ("g2", "two")))))
        skipped = found(classes(("base", None), ("g3", "three")))
        self.assertTrue(any("no group names stage two" in p and "adds stop" in p for p in skipped), skipped)
        self.assertTrue(any("names the stage of build.yaml" in p for p in found(classes(("base", None), ("g2", None), ("g3", "three")))))
        # A stage that adds no member may be left out.
        self.assertEqual(found(classes(("base", None), ("g3", "three")), dict(stages, adds={"one": ["go"], "three": ["wait"]})), [])

    def test_matching_is_whole_word_case_blind_and_takes_plurals(self):
        hit = qf.held_in
        self.assertTrue(hit("The library", "Library"))
        self.assertTrue(hit("The Library", "library"))
        self.assertTrue(hit("Chargers and libraries", "charger"))
        self.assertTrue(hit("many libraries", "library"))
        self.assertTrue(hit("two caches", "cache"))
        self.assertFalse(hit("It was attached", "attach"))
        self.assertFalse(hit("a cursory look", "cursor"))
        self.assertFalse(hit("subcursor", "cursor"))
        self.assertTrue(hit("a double entry book", "double-entry"))
        self.assertTrue(hit("Fan-out on write", "fan out on write"))
        self.assertTrue(hit("an idempotency key, then", "idempotency key"))
        self.assertTrue(hit("two idempotency keys", "idempotency key"))
        self.assertFalse(hit("the key idempotency", "idempotency key"))
        self.assertFalse(hit("an idempotency keyboard", "idempotency key"))
        self.assertTrue(hit("ChargerFirst wins", "ChargerFirst"))

    def test_a_placeholders_name_is_not_shown_but_the_value_it_reads_is(self):
        def cell(text):
            return {"id": "row", "form": "row", "title": "A row", "reveal": [{"id": "first", "role": "example", "label": "what came in"}],
                    "row": {"strips": [{"label": "In", "cells": [{"text": text}]}]}}
        self.assertEqual(self.held([cell("watched {{given.long_watch_time}}")], ["long watch"], {"long_watch_time": "ten minutes"}), [])
        self.assertTrue(self.held([cell("saw {{given.what}}")], ["long watch"], {"what": "a long watch"}))

    def test_a_held_back_actor_of_an_answer_group_is_the_answer_and_passes(self):
        flow = {"id": "flow", "form": "sequence", "title": "A request", "reveal": [{"id": "walk", "role": "answer", "label": "the walk", "each": True}],
                "sequence": {"numbered": True, "actors": [{"id": "a", "label": "Client"}, {"id": "p", "label": "SpotPicker"}],
                             "messages": [{"from": "a", "to": "p", "label": "pick", "detail": "It asks."}]}}
        self.assertEqual(self.held([flow], ["SpotPicker"]), [])
        # Put in a group shown before the answer, the same actor is a leak.
        early = copy.deepcopy(flow)
        early["reveal"][0]["role"] = "setup"
        self.assertTrue(self.held([early], ["SpotPicker"]))


class Reading(unittest.TestCase):
    """What the file says when it cannot be read, and the paths it can."""

    def folder(self, text, name=qf.FILE):
        d = Path(tempfile.mkdtemp())
        (d / name).write_text(text)
        return d

    def test_a_yaml_error_is_a_failure_that_names_the_file_and_the_line(self):
        d = self.folder("format: 1\nfigures:\n  - {id: a, form: row, title: free: fits}\n")
        self.assertTrue(qf.written(d))
        found = qf.problems(d, {}, "hld")
        self.assertEqual(len(found), 1)
        self.assertIn("figures.yaml line 3", found[0])
        self.assertIn("quote any text that holds", found[0])
        self.assertEqual(qf.figures(d), [])
        self.assertEqual(qf.dossier_problems({"teaching": {"lesson": [{"ask": "q", "goal": "g", "figures": ["x"]}]}}, d), [], "no cascade of unknown figures")
        found = qf.yaml_errors(self.folder("a: [{b: c: d}]\n", "dossier.yaml") / "dossier.yaml")
        self.assertIn("dossier.yaml line 1", found[0])
        self.assertEqual(qf.yaml_errors(self.folder("a: 1\n", "dossier.yaml") / "dossier.yaml"), [])

    def test_a_tab_is_named_without_the_inline_hint(self):
        found = qf.yaml_errors(self.folder("a:\n\t- b\n", "dossier.yaml") / "dossier.yaml")
        self.assertIn("line 2", found[0])
        self.assertNotIn("inline", found[0])

    def test_a_schema_failure_on_a_long_list_names_the_cause_and_not_the_list(self):
        import jsonschema
        errors = list(jsonschema.Draft202012Validator({"type": "array", "maxItems": 3}).iter_errors([{"for": f"phrase {i}", "say": "words"} for i in range(30)]))
        said = qf.schema_message(errors[0])
        self.assertIn("30 items", said)
        self.assertIn("at most 3", said)
        self.assertNotIn("phrase 1", said)
        figures = [{**CASE, "id": f"c{i}"} for i in range(40)]
        found = qf.problems(self.folder(yaml.safe_dump({"format": 1, "figures": figures})), {}, "lld")
        self.assertTrue(any("40 items; at most 32" in p for p in found), found)

    def test_a_given_path_into_a_list_a_nested_list_or_a_map_is_read(self):
        given = {"ok": "200", "status": {"expired": "410", "gone": "404"}, "grid": [["a", "b"], ["c", "d"]], "rows": [{"id": "r1"}]}
        cells = ['{{given.status["expired"]}}', "{{given.grid[1][0]}}", '{{given.rows[0]["id"]}}', "{{given.ok}}", "{{given.grid[-1][1]}}", '{{given.status["gone"]}}']
        shown = {"id": "paths", "form": "row", "title": "Paths", "reveal": [{"id": "every", "role": "answer", "label": "all"}],
                 "row": {"strips": [{"label": "One", "cells": [{"text": c} for c in cells]}]}}
        doc = {"format": 1, "given": given, "figures": [shown]}
        folder = self.folder(yaml.safe_dump(doc, sort_keys=False))
        self.assertEqual(qf.problems(folder, {"estimates": []}, "lld"), [])
        self.assertEqual(set(qf.figures(folder)[0]["data"]["given"]), {"status", "grid", "rows", "ok"})
        for ref in ('{{given.status["nope"]}}', "{{given.grid[2][0]}}", "{{given.grid[0][5]}}", '{{given.rows[0]["x"]}}'):
            broken = copy.deepcopy(doc)
            broken["figures"][0]["row"]["strips"][0]["cells"][3]["text"] = ref
            found = qf.problems(self.folder(yaml.safe_dump(broken, sort_keys=False)), {"estimates": []}, "lld")
            self.assertTrue(any("leads nowhere" in p for p in found), (ref, found))
        unused = copy.deepcopy(doc)
        unused["given"]["spare"] = {"k": 1}
        found = qf.problems(self.folder(yaml.safe_dump(unused, sort_keys=False)), {"estimates": []}, "lld")
        self.assertTrue(any("given.spare: no figure shows it" in p for p in found), found)


if __name__ == "__main__":
    unittest.main()


class SqlTables(unittest.TestCase):
    """An SQL question's tables block: rows from queries, NULL shown as a word, the answer checked against the reference."""

    def folder(self, figures_doc):
        d = Path(tempfile.mkdtemp())
        (d / "schema.sql").write_text("CREATE TABLE people (id INTEGER PRIMARY KEY, name TEXT, boss INTEGER);\n")
        (d / "tests").mkdir()
        (d / "tests/datasets.yaml").write_text(yaml.safe_dump([{"id": "example-1", "kind": "example", "sql": "INSERT INTO people VALUES (1, 'Ada', NULL), (2, 'Bo', 1);"}]))
        (d / "tests/expected.json").write_text('{"example-1": {"columns": ["name"], "rows": [["Bo"]]}}')
        (d / "figures.yaml").write_text(yaml.safe_dump(figures_doc, sort_keys=False))
        return d

    def doc(self, **queries):
        return {"format": 1, "tables": {"dataset": "example-1", "queries": queries or {"people": "SELECT id, name, boss FROM people ORDER BY id"}},
                "figures": [{"id": "people", "form": "grid", "title": "The people", "reveal": [{"id": "rows", "role": "setup"}],
                             "grid": {"style": "table", "columns": ["id", "name", "boss"], "from": {"each": "{{given.people}}", "pick": ["[0]", "[1]", "[2]"]}}}]}

    def test_rows_come_from_the_query(self):
        figs = qf.figures(self.folder(self.doc()))
        self.assertEqual(figs[0]["data"]["given"]["people"], [[1, "Ada", "NULL"], [2, "Bo", 1]])
        self.assertEqual(qf.problems(self.folder(self.doc()), track="sql"), [])

    def test_a_query_that_fails_is_named(self):
        doc = self.doc(people="SELECT nope FROM people")
        self.assertTrue(any("tables.queries.people: does not run" in p for p in qf.problems(self.folder(doc), track="sql")))

    def test_the_answer_must_be_the_reference(self):
        doc = self.doc()
        doc["tables"]["queries"]["answer"] = "SELECT name FROM people"
        doc["tables"]["answer"] = "answer"
        self.assertTrue(any("tables.answer" in p for p in qf.problems(self.folder(doc), track="sql")))
        doc["tables"]["queries"]["answer"] = "SELECT name FROM people WHERE boss IS NOT NULL"
        self.assertFalse(any("tables.answer" in p for p in qf.problems(self.folder(doc), track="sql")))

    def test_a_value_query_gives_its_one_cell_to_a_sentence(self):
        doc = self.doc()
        doc["tables"]["queries"]["boss"] = {"sql": "SELECT name FROM people WHERE boss IS NULL", "value": True}
        doc["figures"][0]["say"] = {"stages": {"rows": "{{given.boss}} has no boss."}}
        self.assertEqual(qf.figures(self.folder(doc))[0]["data"]["given"]["boss"], "Ada")
        self.assertEqual(qf.problems(self.folder(doc), track="sql"), [])
        doc["tables"]["queries"]["boss"]["sql"] = "SELECT name FROM people"
        self.assertTrue(any("tables.queries.boss: is marked value" in p for p in qf.problems(self.folder(doc), track="sql")))
