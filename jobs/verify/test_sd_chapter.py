"""Tests of the system design chapter checks and drawers for questions written in the figure format:
the ML standard, an estimate's unit said twice, and estimates in a chart bar's label and a caption.

    python -m unittest discover -s jobs/verify -p 'test_sd_chapter.py'
"""
import copy
import re
import sys
import unittest
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import system_design as sd  # noqa: E402
import sd_chapter  # noqa: E402
import question_figures as qf  # noqa: E402
import written_figures as written  # noqa: E402

ML = sd.SD / "ml/ml-video-recommendation"


class MlStandard(unittest.TestCase):
    """A format-1 ML chapter is held to the ML standard, read by each figure's form and style."""

    @classmethod
    def setUpClass(cls):
        _, _, cls.sol = sd.load(ML)
        cls.html = (ML / "chapter.html").read_text()
        cls.figures = qf.figures(ML)

    def fails(self, html):
        return sd.check_solution(self.sol, chapter=html, track="ml", written_figures=self.figures)

    def test_the_pilot_passes(self):
        self.assertEqual(self.fails(self.html), [])

    def test_a_figures_given_value_left_in_prose_fails(self):
        cut = self.html.replace("</p>", " The log ends at {{given.log_to}}.</p>", 1)
        self.assertTrue(any(f.startswith("{{given.log_to}} is not a figure or an estimate") for f in self.fails(cut)))

    def test_step_four_needs_its_table_before_the_deep_dives(self):
        four = re.search(r'<section step="4">.*?</section>', self.html, re.S).group(0)
        cut = self.html.replace(four, four.replace('class="compare"', 'class="note"', 1))
        self.assertIn("step 4 needs a table of the offline metrics and the experiment, before its deep dives", self.fails(cut))

    def test_step_two_needs_a_tables_figure_and_a_flow_figure(self):
        two = re.search(r'<section step="2">.*?</section>', self.html, re.S).group(0)
        tables = [f["id"] for f in self.figures if f["form"] == "network" and f["network"].get("style") == "tables"]
        flows = [f["id"] for f in self.figures if f["form"] == "network" and f["network"].get("style") == "flow"]
        moved = two
        for fid in tables + flows:
            moved = moved.replace(f'data-figure="{fid}"', 'data-figure="gone"')
        fails = self.fails(self.html.replace(two, moved))
        self.assertIn("step 2 needs a schema figure: what one training example holds", fails)
        self.assertIn("step 2 needs a graph or a picture figure: how logs become labels and features, in batch and at request time", fails)

    def test_a_picture_drawn_by_hand_counts_as_a_deep_dives_diagram(self):
        dive = 'Why?</h3><figure data-figure="lost"></figure><table class="compare"></table>We choose<p class="talk"></p><ul></ul>'
        self.assertEqual(sd_chapter._dive_problems([dive], {"lost": {"kind": "picture"}}), [])
        self.assertEqual(sd_chapter._dive_problems([dive], {"lost": {"kind": "schema"}}), ["deep dive 'Why?' needs a diagram"])

    def test_a_deep_dive_needs_its_five_parts(self):
        three = re.search(r'<section step="3">.*?</section>', self.html, re.S).group(0)
        cut = three.replace("We choose", "We pick")
        fails = self.fails(self.html.replace(three, cut))
        self.assertTrue(any(re.match(r"deep dive '.*' must say what we choose, and why", f) for f in fails), fails)

    def test_too_few_deep_dives(self):
        cut = self.html
        for step in (2, 3, 4):
            body = re.search(rf'<section step="{step}">.*?</section>', cut, re.S).group(0)
            cut = cut.replace(body, body.replace("<h3>", "<h4>").replace("</h3>", "</h4>"))
        fails = self.fails(cut)
        self.assertIn("steps 2 to 4 need at least 3 deep dives between them, each under an h3", fails)
        self.assertIn("step 3 needs a deep dive on the model, under an h3", fails)

    def test_a_written_figure_is_read_as_the_older_kind_the_standard_names(self):
        kinds = {f["id"]: sd_chapter.written_kind(f) for f in self.figures}
        self.assertEqual(kinds["diagram"], "graph")
        self.assertIn("schema", kinds.values())
        self.assertIn("sequence", kinds.values())


class HldStandard(unittest.TestCase):
    """A format-1 HLD chapter is held to HLD's standard (docs/catalog-format.md), read the same way."""

    def test_the_pilot_passes_and_a_deep_dive_without_its_choice_fails(self):
        d = sd.SD / "hld/hld-api-gateway"
        _, _, sol = sd.load(d)
        html, figures = (d / "chapter.html").read_text(), qf.figures(d)
        check = lambda h: sd.check_solution(sol, chapter=h, track="hld", written_figures=figures)
        self.assertEqual(check(html), [])
        four = re.search(r'<section step="4">.*?</section>', html, re.S).group(0)
        fails = check(html.replace(four, four.replace("We choose", "We pick")))
        self.assertTrue(any(re.match(r"deep dive '.*' must say what we choose, and why", f) for f in fails), fails)
        fails = check(html.replace("<pre>", "<p>").replace("</pre>", "</p>"))
        self.assertIn("step 2 needs the API as code", fails)


class UnitTwice(unittest.TestCase):
    ENTRIES = [
        {"id": "qps", "unit": "requests/s", "text": "133 requests/s"},
        {"id": "severe", "unit": "items/day", "text": "4 items/day"},
        {"id": "wait", "unit": "s", "text": "4 s"},
        {"id": "size", "unit": "bytes", "text": "3.2 TB"},
        {"id": "query", "unit": "queries", "text": "9 queries"},
    ]

    def repeats(self, text):
        return sd.unit_repeats(text, self.ENTRIES)

    def test_the_next_word_or_the_one_after_repeats_the_unit(self):
        self.assertEqual(len(self.repeats("About {{qps}} requests at peak.")), 1)
        self.assertIn("'4 items/day severe items'", self.repeats("It finds {{severe}} severe items a day.")[0])
        self.assertEqual(len(self.repeats("Wait {{wait}} s between them.")), 1)
        self.assertEqual(len(self.repeats("About {{size}} of disk")), 0)
        self.assertEqual(len(self.repeats("About {{size}} bytes")), 1)
        self.assertEqual(len(self.repeats("<b>{{qps}}</b> requests")), 1)

    def test_singular_and_plural_both_count(self):
        self.assertEqual(len(self.repeats("{{qps}} request")), 1)
        self.assertEqual(len(self.repeats("{{query}} query")), 1)
        self.assertEqual(len(self.repeats("{{severe}} item")), 1)

    def test_other_words_a_new_cell_and_punctuation_pass(self):
        self.assertEqual(self.repeats("About {{qps}} at peak, and requests wait."), [])
        self.assertEqual(self.repeats("<li>{{qps}}</li><li>Most requests</li>"), [])
        self.assertEqual(self.repeats("About {{qps}}. Requests then wait."), [])
        self.assertEqual(self.repeats("Every {{wait}} the node asks"), [])

    def test_every_question_with_a_chapter_is_free_of_it(self):
        for d in sorted(p for track in sorted(sd.SOLUTION_TRACKS) for p in (sd.SD / track).iterdir() if (p / "chapter.html").exists()):
            _, _, sol = sd.load(d)
            self.assertEqual(sd.unit_problems(d, sol, sd.load_dossier(d)), [], d.name)

    def test_the_check_reads_the_figures_and_the_dossier_too(self):
        d = sd.SD / "hld/hld-api-gateway"
        _, _, sol = sd.load(d)
        dossier = copy.deepcopy(sd.load_dossier(d))
        dossier["scale"] = ["About {{zones}} zones take traffic."]
        found = sd.unit_problems(d, sol, dossier)
        self.assertEqual(len(found), 1)
        self.assertTrue(found[0].startswith("dossier.yaml scale[0]: '{{zones}} zones take'"), found)


class Rounding(unittest.TestCase):
    """Three significant digits, but a whole number up to 9,999 exactly, on the board and the page alike."""

    def test_the_board_keeps_small_whole_numbers(self):
        self.assertEqual(sd.shown_estimate(1024.0), 1024)
        self.assertIs(type(sd.shown_estimate(4096.0)), int)
        self.assertEqual(sd.shown_estimate(9999.0), 9999)
        self.assertEqual(sd.shown_estimate(10240.0), 10200)
        self.assertEqual(sd.shown_estimate(1023.7), 1020)
        self.assertEqual(sd.shown_estimate(231481.4814814815), 231000)
        self.assertEqual(sd.shown_estimate(0.123456), 0.123)

    def test_the_page_shows_them_grouped_and_leaves_the_rest(self):
        self.assertEqual(sd.human(1024.0, "ids"), "1,024 ids")
        self.assertEqual(sd.human(4096.0, "bytes"), "4,096 B")
        self.assertEqual(sd.human(4096.0, "/s"), "4,096/s")
        self.assertEqual(sd.human(5000.0, "symbols"), "5K symbols")
        self.assertEqual(sd.human(1234567.0, "writes/s"), "1.23M writes/s")

    def test_unique_ids_bits(self):
        sol = {"estimation": {
            "assumptions": [{"id": "worker_bits", "label": "Bits given to the machine's number", "value": 10, "unit": "bits"},
                            {"id": "seq_bits", "label": "Bits given to the counter", "value": 12, "unit": "bits"}],
            "formulas": [{"id": "worker_ids", "label": "Machine numbers there are", "formula": "2 ** worker_bits", "unit": "numbers"},
                         {"id": "seq_values", "label": "Ids one node can make in one millisecond", "formula": "2 ** seq_bits",
                          "unit": "ids"}]}}
        texts = {e["id"]: e["text"] for e in sd.compute(sol)}
        self.assertTrue(texts["worker_ids"].startswith("1,024 "), texts["worker_ids"])
        self.assertTrue(texts["seq_values"].startswith("4,096 "), texts["seq_values"])


class ChartLabels(unittest.TestCase):
    CHART = {"id": "load", "form": "chart", "title": "Reads when {{batch}} join", "caption": "What {{batch}} cost",
             "reveal": [{"id": "rates", "role": "answer"}],
             "chart": {"x": {"kind": "category"}, "y": {"scale": "linear"},
                       "series": [{"id": "bars", "kind": "bars", "points": [
                           {"label": "{{batch}} join at once", "value": "{{reads}}"},
                           {"label": "One joins", "value": "{{one}}"}]}]}}

    def test_an_estimate_in_a_bars_label_is_filled_in_on_the_reading_page(self):
        values, texts = {"batch": 8, "reads": 4000, "one": 500}, {"batch": "8 servers", "reads": "4K reads/s", "one": "500 reads/s"}
        html = written.draw(copy.deepcopy(self.CHART), {}, values, texts)
        self.assertNotIn("{{", html)
        self.assertIn("8 servers join at once", html)

    def test_a_caption_is_filled_in_too(self):
        built = sd_chapter.build('<section step="1"><figure data-figure="load"></figure></section>', {}, [
            {"id": "batch", "value": 8, "text": "8 servers", "kind": "assumption", "label": "b"},
            {"id": "reads", "value": 4000, "text": "4K reads/s", "kind": "assumption", "label": "r"},
            {"id": "one", "value": 500, "text": "500 reads/s", "kind": "assumption", "label": "o"}],
            [{"step": 1, "title": "t", "minutes": "5", "headline": "h", "advice": "a"}], [copy.deepcopy(self.CHART)])
        html = built["steps"][0]["html"]
        self.assertNotIn("{{", html)
        self.assertIn("What 8 servers cost", html)


class Bands(unittest.TestCase):
    """A chart's bands on the reading page: spans along one axis, drawn and checked from the same input as the board's."""
    VALUES = {"lookup": 0.15, "classify": 0.25, "ready": 0.25, "first": 0.65, "done": 2.5, "tokens": 900}
    TEXTS = {"lookup": "0.15 s", "classify": "0.25 s", "ready": "0.25 s", "first": "0.65 s", "done": "2.5 s", "tokens": "900 tokens"}
    UNITS = {"lookup": "s", "classify": "s", "ready": "s", "first": "s", "done": "s", "tokens": "tokens"}

    def chart(self, bands, x=None):
        return {"id": "steps", "form": "chart", "title": "One turn", "reveal": [{"id": "all-of-it", "role": "answer"}],
                "data": {"given": {"sent": 0}}, "chart": {"x": x or {"kind": "number", "label": "seconds after the message"}, "bands": bands}}

    TURN = [{"id": "context", "label": "Context", "spans": [
                {"start": "{{given.sent}}", "end": "{{lookup}}", "label": "lookup"},
                {"start": "{{given.sent}}", "end": "{{classify}}", "label": "classify"}]},
            {"id": "reply", "label": "Reply", "ends": "half", "spans": [
                {"start": "{{ready}}", "end": "{{first}}", "label": "first token", "tone": "good"},
                {"start": "{{first}}", "end": "{{done}}", "label": "streaming", "tone": "accent"},
                {"start": "{{done}}", "end": "{{done}}", "label": "done", "tone": "bad"}]}]

    def problems(self, fig):
        return written.drawing_problems(fig, {}, self.VALUES, self.TEXTS, units=self.UNITS)

    def test_a_turn_draws_with_its_names_spans_and_axis(self):
        fig = self.chart(copy.deepcopy(self.TURN))
        self.assertEqual(self.problems(fig), [])
        html = written.draw(fig, {}, self.VALUES, self.TEXTS, units=self.UNITS)
        self.assertIn('class="sd bands"', html)
        for words in ("Context", "Reply", "lookup", "classify", "first token", "streaming", "seconds after the message"):
            self.assertIn(words, html)
        self.assertEqual(html.count("<rect"), 4)    # four spans with length
        self.assertEqual(html.count('r="6"'), 1)    # one that starts and ends at one value is a dot
        self.assertEqual(html.count('r="3.5"'), 2)  # half-open: a held start each, the end where the next begins left to it
        self.assertIn(">2.5<", html)                # ticks are bare numbers, as on the board

    def test_spans_that_meet_go_on_rows_of_their_own_and_half_open_parts_end_to_end_share_one(self):
        layout, _ = written._bands_layout(self.chart(copy.deepcopy(self.TURN)), self.VALUES, self.TEXTS, self.UNITS)
        self.assertEqual(layout["bands"][0]["rows"], 2)   # lookup and classify both start at nothing
        rows = {s["label"]: s["row"] for s in layout["bands"][1]["spans"]}
        self.assertEqual(rows["first token"], rows["streaming"])   # laid end to end, they read as one bar
        crowded = [{"id": "b", "label": "B", "ends": "half", "spans": [
            {"start": "{{given.sent}}", "end": "{{lookup}}", "label": "a long name for a short span"},
            {"start": "{{lookup}}", "end": "{{ready}}", "label": "another long name"},
            {"start": "{{done}}", "end": "{{done}}"}]}]   # a far end, so the first two are short on the axis
        layout, _ = written._bands_layout(self.chart(crowded), self.VALUES, self.TEXTS, self.UNITS)
        self.assertEqual([s["row"] for s in layout["bands"][0]["spans"]][:2], [0, 1])   # their words would meet
        closed = copy.deepcopy(self.TURN)
        del closed[1]["ends"]
        layout, _ = written._bands_layout(self.chart(closed), self.VALUES, self.TEXTS, self.UNITS)
        rows = {s["label"]: s["row"] for s in layout["bands"][1]["spans"]}
        self.assertNotEqual(rows["first token"], rows["streaming"])   # closed spans that share an end meet, as on the board

    def test_a_drawing_stays_inside_the_page(self):
        layout, _ = written._bands_layout(self.chart(copy.deepcopy(self.TURN)), self.VALUES, self.TEXTS, self.UNITS)
        self.assertLessEqual(layout["width"], 680)
        for band in layout["bands"]:
            for s in band["spans"]:
                self.assertGreaterEqual(s["x0"], layout["left"] - 0.01)
                self.assertLessEqual(s["x1"], layout["left"] + layout["plot"] + 0.01)

    def test_ends_in_two_units_are_refused(self):
        bands = copy.deepcopy(self.TURN)
        bands[1]["spans"][0]["end"] = "{{tokens}}"
        self.assertTrue(any("different units" in p for p in self.problems(self.chart(bands))))

    def test_an_axis_with_a_unit_must_say_it(self):
        fig = self.chart(copy.deepcopy(self.TURN), {"kind": "number"})
        self.assertTrue(any("name the axis" in p for p in self.problems(fig)))

    def test_a_span_that_ends_before_it_starts_is_refused(self):
        bands = [{"id": "b", "label": "B", "spans": [{"start": "{{done}}", "end": "{{lookup}}", "label": "backwards"}]}]
        self.assertTrue(any("ends before it starts" in p for p in self.problems(self.chart(bands))))

    def test_bands_need_a_number_or_time_axis(self):
        fig = self.chart(copy.deepcopy(self.TURN), {"kind": "category", "label": "steps"})
        self.assertTrue(any("number or time" in p for p in self.problems(fig)))

    def test_a_chart_is_bars_or_bands_not_both_and_only_bars_among_series(self):
        fig = self.chart(copy.deepcopy(self.TURN))
        fig["chart"]["series"] = [{"id": "bars", "kind": "bars", "points": [{"label": "x", "value": "{{done}}"}]}]
        self.assertTrue(any("not both" in p for p in self.problems(fig)))
        fig = {**ChartLabels.CHART, "chart": {**ChartLabels.CHART["chart"], "series": [{"id": "l", "kind": "line", "points": [{"value": "{{reads}}"}]}]}}
        self.assertTrue(any("only as bars" in p for p in written.drawing_problems(fig, {}, {"reads": 1}, {"reads": "1"})))

    def test_an_end_left_open_runs_off_the_axis(self):
        bands = [{"id": "b", "label": "Lease", "spans": [{"start": "{{first}}", "end": "null", "label": "held"}]}]
        fig = self.chart(bands)
        self.assertEqual(self.problems(fig), [])
        self.assertIn("<polygon", written.draw(fig, {}, self.VALUES, self.TEXTS, units=self.UNITS))

    def test_a_time_axis_is_ticked_at_the_times_written(self):
        fig = {"id": "day", "form": "chart", "title": "A day", "reveal": [{"id": "all-of-it", "role": "answer"}],
               "data": {"given": {"times": ["09:00", "09:30", "11:00"]}},
               "chart": {"x": {"kind": "time"}, "bands": [{"id": "b", "label": "Job", "spans": [
                   {"start": "{{given.times[0]}}", "end": "{{given.times[1]}}", "label": "run"},
                   {"start": "{{given.times[2]}}", "end": "{{given.times[2]}}", "label": "check"}]}]}}
        self.assertEqual(written.drawing_problems(fig, {}, {}, {}), [])
        html = written.draw(fig, {}, {}, {})
        for t in ("09:00", "09:30", "11:00"):
            self.assertIn(t, html)

    def test_the_standard_reads_bands_as_a_deep_dive_drawing(self):
        self.assertEqual(sd_chapter.written_kind(self.chart(copy.deepcopy(self.TURN))), "bands")
        self.assertEqual(sd_chapter.written_kind(ChartLabels.CHART), "bars")


if __name__ == "__main__":
    unittest.main()


class SystemSketch(unittest.TestCase):
    """The whole system on the reading page is drawn by the board's own engine (sketch.mjs), as the board draws it."""
    FIGURE = {"format": 1, "id": "diagram", "form": "network", "title": "The whole system", "caption": "Taking {{orders}}",
              "network": {"style": "system", "nodes": [
                  {"id": "app", "label": "Phone", "kind": "client"},
                  {"id": "orders", "label": "Order service", "kind": "service"},
                  {"id": "db", "label": "Order store", "kind": "database"}],
                  "edges": [{"from": "app", "to": "orders", "label": "place"}, {"from": "orders", "to": "db", "label": "write"}]}}

    def test_it_is_the_board_look_with_its_line_words_and_as_wide_as_its_drawing(self):
        svg = written.draw(copy.deepcopy(self.FIGURE), {}, {}, {"orders": "2K orders/s"})
        self.assertTrue(svg.startswith('<svg class="sd sketch"'), svg[:80])
        self.assertIn('aria-label="Taking 2K orders/s"', svg)
        self.assertGreaterEqual(svg.count("<use "), len("PhoneOrderserviceOrderstoreplacewrite"))
        self.assertEqual(written.drawing_problems(copy.deepcopy(self.FIGURE), {}, {}, {"orders": "2K orders/s"}), [])
        width = re.match(r'<svg class="sd sketch"[^>]*max-width:(\d+)px', svg).group(1)
        self.assertEqual(written.figure_attrs(svg), f' class="sketch" style="--w:{width}px"')

    def test_the_chapter_gives_its_figure_the_drawing_s_width(self):
        built = sd_chapter.build('<section step="1"><figure data-figure="diagram"></figure></section>', {}, [
            {"id": "orders", "value": 2000, "text": "2K orders/s", "kind": "assumption", "label": "o"}],
            [{"step": 1, "title": "t", "minutes": "5", "headline": "h", "advice": "a"}], [copy.deepcopy(self.FIGURE)])
        self.assertRegex(built["steps"][0]["html"], r'<figure class="sketch" style="--w:\d+px"><div class="plate"><svg class="sd sketch"')

    def test_another_drawing_keeps_its_plain_figure(self):
        self.assertEqual(written.figure_attrs('<svg class="sd" viewBox="0 0 10 10" style="max-width:10px">'), "")


class RingSketch(unittest.TestCase):
    """A ring of places and a tree on the reading page are drawn by the board's own engine, as the board draws them."""
    RING = {"format": 1, "id": "ring", "form": "network", "title": "Where a key lands",
            "network": {"style": "ring", "directed": True, "nodes": [
                {"id": "a", "label": "cache-a", "kind": "place"}, {"id": "k", "label": "user:42", "kind": "key"},
                {"id": "b", "label": "cache-b", "kind": "place"}, {"id": "c", "label": "cache-c", "kind": "place"}],
                "edges": [{"from": "k", "to": "b", "kind": "lands"}, {"id": "lit", "from": "a", "to": "b", "kind": "arc", "label": "this arc"}]}}
    TREE = {"format": 1, "id": "prefixes", "form": "tree", "title": "Typed so far",
            "tree": {"nodes": [{"id": "root", "label": ""}, {"id": "c", "label": "c", "parent": "root"},
                               {"id": "ca", "label": "ca", "parent": "c"}, {"id": "car", "label": "car", "parent": "ca", "end": True}]}}

    def test_a_ring_of_places_is_drawn_by_the_engine_with_nothing_wrong(self):
        self.assertTrue(written.engine_drawn(self.RING))
        svg = written.draw(copy.deepcopy(self.RING), {}, {}, {})
        self.assertTrue(svg.startswith('<svg class="sd sketch"'), svg[:80])
        self.assertEqual(written.drawing_problems(copy.deepcopy(self.RING), {}, {}, {}), [])

    def test_a_plain_ring_is_not_a_ring_of_places(self):
        plain = copy.deepcopy(self.RING)
        for node in plain["network"]["nodes"]:
            node.pop("kind")
        self.assertFalse(written.engine_drawn(plain))

    def test_a_tree_is_drawn_by_the_engine(self):
        self.assertTrue(written.engine_drawn(self.TREE))
        self.assertTrue(written.draw(copy.deepcopy(self.TREE), {}, {}, {}).startswith('<svg class="sd sketch"'))
        self.assertEqual(written.drawing_problems(copy.deepcopy(self.TREE), {}, {}, {}), [])


class QuestionSketch(unittest.TestCase):
    """A question picture (a flow with a node of kind unknown) on the reading page is drawn by the board's own engine."""
    QUESTION = {"format": 1, "id": "question", "form": "network", "title": "The question", "caption": "Who asks, the unknown, and what it serves",
                "reveal": [{"id": "ask", "role": "setup", "label": "who asks"}, {"id": "change", "role": "setup", "label": "what changes"}],
                "network": {"style": "flow", "direction": "across", "nodes": [
                    {"id": "callers", "kind": "many", "label": "Calling services", "note": "2,000 of them", "reveal": "ask"},
                    {"id": "unknown", "kind": "unknown", "label": "?", "note": "which server holds it?", "reveal": "ask"},
                    {"id": "servers", "kind": "many", "label": "Cache servers", "note": "100 today", "reveal": "ask"},
                    {"id": "dies", "kind": "event", "label": "one dies", "tone": "bad", "reveal": "change"},
                    {"id": "lookups", "kind": "chip", "label": "10M", "note": "lookups a second", "reveal": "ask"}],
                    "edges": [{"from": "callers", "to": "unknown", "label": "a key", "reveal": "ask"},
                              {"from": "unknown", "to": "servers", "reveal": "ask"},
                              {"from": "dies", "to": "servers", "reveal": "change"}]}}

    def test_a_question_picture_is_drawn_by_the_engine_within_the_page(self):
        self.assertTrue(written.engine_drawn(self.QUESTION))
        svg = written.draw(copy.deepcopy(self.QUESTION), {}, {}, {})
        self.assertTrue(svg.startswith('<svg class="sd sketch"'), svg[:80])
        self.assertLessEqual(float(re.search(r'max-width:([0-9.]+)px', svg).group(1)), 680)
        self.assertEqual(written.drawing_problems(copy.deepcopy(self.QUESTION), {}, {}, {}), [])

    def test_a_flow_with_no_unknown_keeps_its_older_drawing(self):
        plain = copy.deepcopy(self.QUESTION)
        plain["network"]["nodes"][1]["kind"] = "step"
        self.assertFalse(written.engine_drawn(plain))


class ExampleRows(unittest.TestCase):
    """A tables figure's example rows are headed by their own columns, which are often fewer than the table's."""

    FIG = {"form": "network", "network": {"style": "tables", "nodes": [{"id": "t", "label": "t", "compartments": [
        {"title": "columns", "lines": [{"text": "a", "sub": "int"}, {"text": "b", "sub": "int"}, {"text": "c", "sub": "int"}]},
        {"title": "example rows", "columns": ["a", "c"], "lines": [{"cells": ["1", "3"]}]}]}]}}

    def test_rows_are_headed_by_their_own_columns(self):
        html = written.figs.schema_html({"tables": written._tables(self.FIG)})
        rows = html.split('class="schema-rows"')[1]
        self.assertEqual(re.findall(r"<th>(.*?)</th>", rows), ["a", "c"])

    def test_a_row_that_does_not_fit_its_columns_fails(self):
        fig = copy.deepcopy(self.FIG)
        fig["network"]["nodes"][0]["compartments"][1]["lines"][0]["cells"] = ["1"]
        with self.assertRaises(ValueError):
            written.figs.schema_html({"tables": written._tables(fig)})


class RaggedTables(unittest.TestCase):
    def test_a_label_row_spanning_too_few_columns_is_found(self):
        html = '<table><thead><tr><th>a</th><th>b</th><th>c</th></tr></thead><tr><td colspan="2">x</td></tr><tr><td>1</td><td>2</td><td>3</td></tr></table>'
        self.assertEqual(len(sd.ragged_tables(html)), 1)

    def test_a_full_table_passes(self):
        html = '<table><tr><th></th><th>b</th></tr><tr><td colspan="2">x</td></tr><tr><td>1</td><td>2</td></tr></table>'
        self.assertEqual(sd.ragged_tables(html), [])
