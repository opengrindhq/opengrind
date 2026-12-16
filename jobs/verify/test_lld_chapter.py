"""Tests for a Build chapter and its two figure kinds. Run: python -m unittest discover -s jobs/verify -p 'test_*.py'

A small made-up question stands in for a real one: a shelf of boxes with two ways to pick a box. Each test breaks one
thing and expects the check to name it, so a rule that stops working stops the tests.
"""
import re, sys, unittest
from pathlib import Path
from unittest import mock

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import lld_chapter as ch  # noqa: E402
import sd_figures as figs  # noqa: E402
import system_design as sd  # noqa: E402

JAVA = {
    "Shelf.java": """class Shelf {
    private final Store store = new Store();
    private final Picker first = new FirstFree();

    public Shelf(int size) {
    }

    /** Puts an item on the first free box. */
    public String put(String item) {
        return store.place(item, first);
    }
}
""",
    "Store.java": """import java.util.ArrayList;
import java.util.List;

class Store {
    private final List<Box> boxes = new ArrayList<>();

    String place(String item, Picker picker) {
        Box box = picker.pick(boxes);
        return box == null ? "" : box.label;
    }
}
""",
    "Box.java": """class Box {
    final String label;
    boolean full = false;

    Box(String label) {
        this.label = label;
    }
}
""",
    "Picker.java": """import java.util.List;

interface Picker {
    Box pick(List<Box> boxes);
}
""",
    "FirstFree.java": """import java.util.List;

class FirstFree implements Picker {
    @Override
    public Box pick(List<Box> boxes) {
        for (Box box : boxes) {
            if (!box.full) {
                return box;
            }
        }
        return null;
    }
}
""",
}
PYTHON = {
    "solution.py": """from store import Store, FirstFree


class Shelf:
    def __init__(self, size):
        self.store = Store()
        self.first = FirstFree()

    def put(self, item):
        return self.store.place(item, self.first)
""",
    "store.py": """from dataclasses import dataclass


@dataclass
class Box:
    label: str
    full: bool = False


class Store:
    def __init__(self):
        self.boxes = []

    def place(self, item, picker):
        box = picker.pick(self.boxes)
        return "" if box is None else box.label


class FirstFree:
    def pick(self, boxes):
        return next((b for b in boxes if not b.full), None)
""",
}
PROJECTS = {"java": JAVA, "python": PYTHON}

CLASSES = {
    "kind": "classes",
    "caption": "The shelf and its parts",
    "classes": [
        {"name": "Shelf", "fields": ["store: Store", "first: Picker"], "methods": ["put(item)"]},
        {"name": "Store", "fields": ["boxes: List<Box>"], "methods": ["place(item, picker)"]},
        {"name": "Picker", "stereotype": "interface", "methods": ["pick(boxes)"]},
        {"name": "FirstFree", "stage": "pick", "methods": ["pick(boxes)"]},
        {"name": "Box", "fields": ["label: String", {"text": "full: boolean", "stage": "pick"}]},
    ],
    "relations": [
        {"from": "Shelf", "to": "Store", "kind": "owns"},
        {"from": "Shelf", "to": "Picker", "kind": "owns", "label": "first"},
        {"from": "Store", "to": "Box", "kind": "holds", "many": "0..*"},
        {"from": "Store", "to": "Picker", "kind": "uses"},
        {"from": "FirstFree", "to": "Picker", "kind": "implements"},
    ],
}
STATES = {
    "kind": "states",
    "caption": "One box",
    "states": [{"id": "empty", "label": "Empty", "start": True}, {"id": "full", "label": "Full"}],
    "transitions": [
        {"from": "empty", "to": "full", "label": "put"},
        {"from": "full", "to": "full", "label": "put again: nothing"},
        {"from": "full", "to": "empty", "label": "take"},
    ],
}
SEQUENCE = {
    "kind": "sequence",
    "caption": "Putting an item",
    "actors": [{"id": "shelf", "label": "Shelf"}, {"id": "store", "label": "Store"}],
    "messages": [{"from": "shelf", "to": "store", "label": "place(item)"}, {"from": "store", "to": "shelf", "label": "B-1", "reply": True}],
}
BLUEPRINT = {
    "formats": ["classic", "machine-coding", "implementation"],
    "stages": [{"id": "put", "title": "Put things away", "minutes": {"machine-coding": 50, "implementation": 25}},
               {"id": "pick", "title": "Choose the box", "minutes": {"machine-coding": 40, "implementation": 20}}],
    "twists": [{"id": "heavy"}, {"id": "two-shelves"}],
    "figures": {"model": CLASSES, "box": STATES, "put": SEQUENCE},
}
TOPICS = [{"format": f, "title": f"What a {f} round checks", "headline": "One line.", "checks": ["One.", "Two.", "Three."]} for f in ch.FORMATS]

TALK = '<div class="talk"><p><b>Q</b> How many boxes?</p><p>Ten.</p></div>'
STRIP = '<div class="strip"><div class="cls changed">Box<small>gets a weight</small></div><div class="cls">Store<small>same</small></div></div>'
ALL = "classic machine-coding implementation"
GOOD = f"""<section part="clarify" formats="{ALL}">
<p>Ask first.</p>{TALK}{TALK}{TALK}
<p formats="classic">Only classic hears this.</p>
<ul><li>We build the shelf.</li><li>We leave out weights.</li></ul>
</section>
<section part="classes" formats="{ALL}">
<table class="compare"><thead><tr><th>Class</th><th>Owns</th><th>Does</th><th>Doesn't</th></tr></thead><tbody>
<tr><td>Shelf</td><td>a store</td><td>passes calls</td><td>rules</td></tr>
<tr><td>Store</td><td>boxes</td><td>places</td><td>picking</td></tr>
<tr><td>Picker</td><td>nothing</td><td>picks</td><td>storing</td></tr>
<tr><td>FirstFree</td><td>nothing</td><td>picks the first</td><td>storing</td></tr>
<tr><td>Box</td><td>a label</td><td>holds</td><td>picking</td></tr>
</tbody></table>
</section>
<section part="diagram" formats="{ALL}">
<p>{{{{fig:model}}}} shows the model.</p>
<figure data-figure="model"></figure>
</section>
<section part="flows" formats="{ALL}">
<p>{{{{fig:put}}}} shows a put, and {{{{fig:box}}}} the life of a box.</p>
<figure data-figure="put"></figure>
<figure data-figure="box"></figure>
</section>
<section part="patterns" formats="classic machine-coding">
<table class="compare"><thead><tr><th>Pattern</th><th>Where</th><th>What it makes cheap</th></tr></thead><tbody><tr><td>Strategy</td><td>Picker</td><td>new rules</td></tr></tbody></table>
</section>
<section part="choices" formats="{ALL}">
<table class="compare"><thead><tr><th>Choice</th><th>Why</th><th>Instead, and why not</th></tr></thead><tbody><tr><td>One list</td><td>small</td><td>a heap</td></tr></tbody></table>
</section>
<section part="concurrency" formats="classic machine-coding">
<p>Two puts race for one box, so the lock goes round place.</p>
</section>
<section part="layout" formats="machine-coding">
<pre>shelf/
  Shelf.java</pre>
<figure data-timeplan></figure>
</section>
<section part="stages" formats="implementation">
<h4 data-stage="put"></h4>
<p>One list.</p>
<pre data-code="Store.place"></pre>
<h4 data-stage="pick"></h4>
<p>A picker.</p>
<pre data-code="FirstFree"></pre>
</section>
<section part="twists" formats="{ALL}">
<h4 data-twist="heavy">"Boxes now have a weight limit."</h4>
{STRIP}
<h4 data-twist="two-shelves">"There are two shelves."</h4>
{STRIP}
</section>
<section part="mistakes" formats="{ALL}">
<ul><li>One.</li><li>Two.</li><li>Three.</li><li>Four.</li></ul>
</section>
"""


def problems(html=GOOD, b=BLUEPRINT, projects=PROJECTS):
    return ch.problems(html, b, projects, TOPICS, sd.OUTSIDE, sd.MATH)


class Figures(unittest.TestCase):
    def test_class_diagram_is_drawn_cleanly(self):
        layout = figs.classes_layout(CLASSES["classes"], CLASSES["relations"])
        self.assertEqual(figs.classes_problems(layout), [])
        self.assertLessEqual(layout["size"][0], 680)
        svg = figs.classes_svg(layout, CLASSES["classes"], "x")
        self.assertTrue(svg.startswith('<svg class="sd uml"'))
        for cls in ("rel-filled", "rel-hollow", "rel-open", 'class="rel dash"', "cls-added", "cls-stereo", "cls-member t-accent", "cls-head", "cls-rule", "«interface»"):
            self.assertIn(cls, svg)

    def test_owner_above_owned_and_interface_above_implementer(self):
        boxes = figs.classes_layout(CLASSES["classes"], CLASSES["relations"])["boxes"]
        self.assertLess(boxes["Shelf"][1], boxes["Store"][1])
        self.assertLess(boxes["Picker"][1], boxes["FirstFree"][1])

    def test_connectors_are_right_angled_and_end_on_their_boxes(self):
        layout = figs.classes_layout(CLASSES["classes"], CLASSES["relations"])
        for r in layout["routes"]:
            pts = r["points"]
            for a, b in zip(pts, pts[1:]):
                self.assertTrue(abs(a[0] - b[0]) < 0.01 or abs(a[1] - b[1]) < 0.01, f"{r['from']} -> {r['to']} has a slope")
            for end, name in ((pts[0], r["from"]), (pts[-1], r["to"])):
                x, y, w, h = layout["boxes"][name]
                self.assertTrue(x - 0.01 <= end[0] <= x + w + 0.01 and (abs(end[1] - y) < 0.01 or abs(end[1] - y - h) < 0.01), f"{r['from']} -> {r['to']} misses {name}")

    def test_a_loop_of_relations_and_a_relation_to_itself_still_draw(self):
        classes = [{"name": "Node", "fields": ["next: Node"]}, {"name": "Chooser", "stereotype": "interface", "methods": ["pick()"]},
                   {"name": "Fallback", "fields": ["otherwise: Chooser"], "methods": ["pick()"]}]
        relations = [{"from": "Node", "to": "Node", "kind": "knows", "label": "next"}, {"from": "Fallback", "to": "Chooser", "kind": "implements"},
                     {"from": "Fallback", "to": "Chooser", "kind": "holds", "label": "otherwise"}]
        layout = figs.classes_layout(classes, relations)
        self.assertEqual(figs.classes_problems(layout), [])
        self.assertEqual(len(layout["routes"]), 3)

    def test_rows_set_the_layer_and_keep_the_listed_order(self):
        classes = [dict(c, row=r) for c, r in zip(CLASSES["classes"], (0, 1, 1, 2, 2))]
        # Listed order inside a row, even against what the automatic order would pick.
        classes[1], classes[2] = classes[2], classes[1]
        layout = figs.classes_layout(classes, CLASSES["relations"])
        boxes = layout["boxes"]
        self.assertEqual(figs.classes_problems(layout), [])
        self.assertLess(boxes["Shelf"][1], boxes["Picker"][1])
        self.assertEqual(boxes["Picker"][1], boxes["Store"][1])
        self.assertEqual(boxes["FirstFree"][1], boxes["Box"][1])
        self.assertLess(boxes["Picker"][0], boxes["Store"][0])
        self.assertLess(boxes["FirstFree"][0], boxes["Box"][0])

    def test_a_relation_inside_a_row_runs_across(self):
        classes = [dict(c, row=r) for c, r in zip(CLASSES["classes"], (0, 1, 1, 2, 2))]
        layout = figs.classes_layout(classes, CLASSES["relations"])
        self.assertEqual(figs.classes_problems(layout), [])
        uses = next(r for r in layout["routes"] if r["kind"] == "uses")
        (x1, y1), (x2, y2) = uses["points"][0], uses["points"][-1]
        store, picker = layout["boxes"]["Store"], layout["boxes"]["Picker"]
        self.assertEqual(len(uses["points"]), 2)
        self.assertEqual(y1, y2)
        self.assertAlmostEqual(x1, store[0] + store[2])  # Store is listed first, so it sits left of Picker
        self.assertAlmostEqual(x2, picker[0])
        # With another class between them, the line runs under the row.
        far = [dict(c, row=r) for c, r in zip(CLASSES["classes"], (0, 1, 1, 1, 2))]
        far[2], far[3] = far[3], far[2]  # Store, FirstFree, Picker in row 1
        layout = figs.classes_layout(far, CLASSES["relations"])
        uses = next(r for r in layout["routes"] if r["kind"] == "uses")
        bottom = max(layout["boxes"][n][1] + layout["boxes"][n][3] for n in ("Store", "Picker"))
        self.assertGreater(max(y for _, y in uses["points"]), bottom)
        self.assertEqual(figs.classes_problems(layout), [])

    def test_lines_on_one_side_take_their_own_ports(self):
        classes = [{"name": "Hub", "methods": ["go()"]}] + [{"name": f"Part{i}", "methods": ["go()"]} for i in range(4)]
        relations = [{"from": "Hub", "to": f"Part{i}", "kind": "owns"} for i in range(4)]
        layout = figs.classes_layout(classes, relations)
        self.assertEqual(figs.classes_problems(layout), [])
        xs = sorted(r["points"][0][0] for r in layout["routes"])
        hub = layout["boxes"]["Hub"]
        self.assertTrue(all(b - a >= 2 * 5 + figs.MIN_END_GAP for a, b in zip(xs, xs[1:])), xs)
        self.assertTrue(all(hub[0] < x < hub[0] + hub[2] for x in xs))
        # The box grew to give four diamonds room; its text alone is narrower.
        self.assertGreater(hub[2], figs.class_size(classes[0])[0])

    def test_boxes_that_line_up_get_a_straight_line(self):
        classes = [{"name": "Lot", "fields": ["garage: Garage"]}, {"name": "Garage", "fields": ["spots: List<Spot>"]}, {"name": "Spot", "fields": ["name: String"]}]
        relations = [{"from": "Lot", "to": "Garage", "kind": "owns"}, {"from": "Garage", "to": "Spot", "kind": "owns", "many": "0..*", "label": "all"}]
        layout = figs.classes_layout(classes, relations)
        self.assertEqual(figs.classes_problems(layout), [])
        for r in layout["routes"]:
            self.assertEqual(len(r["points"]), 2, r)

    def test_ends_that_crowd_are_reported(self):
        layout = figs.classes_layout(CLASSES["classes"], CLASSES["relations"])
        shelf = layout["boxes"]["Shelf"]
        a, b = [r for r in layout["routes"] if r["from"] == "Shelf"][:2]
        x = shelf[0] + shelf[2] / 2
        a["points"][0] = (x, a["points"][0][1])
        b["points"][0] = (x + 6, b["points"][0][1])
        self.assertTrue(any("crowd on the bottom of Shelf" in p for p in figs.classes_problems(layout)))

    def test_a_label_on_its_own_line_is_reported(self):
        layout = figs.classes_layout(CLASSES["classes"], CLASSES["relations"])
        route = next(r for r in layout["routes"] if r.get("label"))
        (x1, y1), (x2, y2) = route["points"][-2:]
        route["label_at"] = ((x1 + x2) / 2, (y1 + y2) / 2)
        self.assertTrue(any("sits on its own line" in p for p in figs.classes_problems(layout)))

    def test_states_draw_a_start_and_a_loop(self):
        layout = figs.states_layout(STATES["states"], STATES["transitions"])
        self.assertEqual(figs.layout_problems(layout), [])
        svg = figs.states_svg(layout, STATES["states"], "x")
        self.assertTrue(svg.startswith('<svg class="sd states"'))
        self.assertIn('class="dot"', svg)
        self.assertIn('class="box state"', svg)
        self.assertEqual(svg.count('class="link"'), 4)  # the start, two moves and the loop
        self.assertIn("put again: nothing", svg)

    def test_a_way_back_from_a_stacked_state_goes_round_the_states_under_it(self):
        states = [{"id": "live", "label": "Playing", "start": True}, {"id": "won", "label": "Won"}, {"id": "draw", "label": "Draw"}, {"id": "lost", "label": "Lost"}]
        moves = [{"from": "live", "to": t, "label": t} for t in ("won", "draw", "lost")] + [{"from": t, "to": "live", "label": "undo " + t} for t in ("won", "draw")]
        layout = figs.states_layout(states, moves)
        self.assertEqual(figs.layout_problems(layout), [])
        # Before, the way back from Won dropped straight down through Draw and Lost; the check now names that.
        won = next(r for r in layout["routes"] if r["from"] == "won")
        x, y, w, h = layout["boxes"]["draw"]
        won["points"] = [(x + w / 2, y - 30), (x + w / 2, y + h + 30)]
        self.assertTrue(any("runs through draw" in p for p in figs.layout_problems(layout)))

    def test_a_short_stage_gets_a_smaller_title_rather_than_none(self):
        svg = figs.timeplan_svg([{"title": "Cars", "minutes": 80}, {"title": "Swappable policies", "minutes": 15}], 120, "x")
        wide = svg.split("</svg>")[0]
        self.assertIn('style="font-size:9.5px"', wide)
        self.assertIn(">Swappable</tspan>", wide)

    def test_time_plan_shows_every_stage_and_the_rest(self):
        svg = figs.timeplan_svg([{"title": "Put", "minutes": 50}, {"title": "Pick", "minutes": 40}], 120, "x")
        self.assertTrue(svg.startswith('<svg class="sd timeplan tp-wide"'))
        wide, tall = svg.split("</svg>")[:2]
        self.assertEqual(re.findall(r"tp-bar (tp-[a-z0-9]+)", wide), ["tp-1", "tp-2", "tp-rest"])
        self.assertIn("120 min", wide)
        # The same plan as rows, for a narrow panel: each stage's title and minutes, its stretch on one scale.
        self.assertIn('class="sd timeplan tp-tall"', tall)
        self.assertEqual(re.findall(r"tp-bar (tp-[a-z0-9]+)", tall), ["tp-1", "tp-2", "tp-rest"])
        self.assertEqual(re.findall(r'class="tp-min"[^>]*>([^<]+)<', tall), ["50 min", "40 min", "30 min"])
        self.assertIn(">120 min</text>", tall)

    def test_a_sequence_ends_just_under_its_last_message_or_bar(self):
        actors = [{"id": "a", "label": "A"}, {"id": "b", "label": "B"}, {"id": "c", "label": "Cee Cee Cee"}]
        messages = [{"from": "a", "to": "c", "label": "go"}, {"from": "c", "to": "c", "label": "itself"}]
        svg = figs.sequence_svg(actors, messages, "x", min_bar=18, self_tail=10, clear_lives=True, entry_bar=False, foot=12)
        height = float(re.search(r'viewBox="0 0 [\d.]+ ([\d.]+)"', svg).group(1))
        bottoms = [float(y) + float(h) for y, h in re.findall(r'class="bar-on" x="[\d.]+" y="([\d.]+)" width="9" height="([\d.]+)"', svg)]
        self.assertEqual(height, max(bottoms) + 12)
        # A long call's label sits in the widest gap it passes, clear of the bars at either end.
        xs = [float(x) for x in re.findall(r'class="life" x1="([\d.]+)"', svg)]
        mid = float(re.search(r'class="edge" x="([\d.]+)"[^>]*>go<', svg).group(1))
        widest = max(range(2), key=lambda k: xs[k + 1] - xs[k])
        self.assertTrue(xs[widest] < mid < xs[widest + 1])
        self.assertAlmostEqual(mid, (xs[widest] + xs[widest + 1]) / 2, delta=0.11)

    def test_a_loop_label_sits_close_above_its_loop(self):
        layout = figs.states_layout(STATES["states"], STATES["transitions"])
        loop = next(r for r in layout["routes"] if r.get("loop"))
        top = min(p[1] for p in loop["points"])
        self.assertLess(top - (loop["label_at"][1] + 8.5), 4)  # the label's box ends just over the loop's top line
        self.assertGreaterEqual(top - (loop["label_at"][1] + 8.5), 0)

    def test_a_long_stage_title_wraps_and_is_never_cut_to_a_word(self):
        self.assertEqual(figs._timeplan_lines("When to retry", 83), ["When to", "retry"])
        self.assertEqual(figs._timeplan_lines("Open accounts and move money", 91), ["Open", "accounts and", "move money"])
        self.assertEqual(figs._timeplan_lines("Interchangeable", 40), [])
        svg = figs.timeplan_svg([{"title": "Put", "minutes": 50}, {"title": "When to retry", "minutes": 20}], 120, "x")
        self.assertIn(">When to</tspan>", svg)
        self.assertIn(">retry</tspan>", svg)
        self.assertNotIn(">When</text>", svg)
        # Three lines make the bar taller; the time left falls back to its short name rather than three lines.
        svg = figs.timeplan_svg([{"title": "Open accounts and move money", "minutes": 22}, {"title": "Pay", "minutes": 88}], 120, "x")
        self.assertIn('height="46"', svg)
        self.assertIn(">Test</text>", svg)


class Chapter(unittest.TestCase):
    def setUp(self):
        self.words, ch.MIN_WORDS = ch.MIN_WORDS, 50

    def tearDown(self):
        ch.MIN_WORDS = self.words

    def test_good_chapter_passes(self):
        self.assertEqual(problems(), [])

    def test_build_gives_each_format_its_parts(self):
        out = ch.build(GOOD, BLUEPRINT, PROJECTS, TOPICS)
        self.assertEqual(list(out), BLUEPRINT["formats"])
        names = {f: [p["part"] for p in v["parts"]] for f, v in out.items()}
        self.assertEqual(names["classic"], ["checks", "clarify", "classes", "diagram", "flows", "patterns", "choices", "concurrency", "twists", "mistakes"])
        self.assertIn("layout", names["machine-coding"])
        self.assertNotIn("patterns", names["implementation"])
        self.assertIn("stages", names["implementation"])
        every = "".join(p["html"] for v in out.values() for p in v["parts"])
        self.assertNotIn("formats=", every)
        self.assertNotIn("{{", every)
        clarify = {f: next(p["html"] for p in v["parts"] if p["part"] == "clarify") for f, v in out.items()}
        self.assertIn("Only classic", clarify["classic"])
        self.assertNotIn("Only classic", clarify["implementation"])
        self.assertEqual(out["classic"]["parts"][0]["title"], "What a classic round checks")

    def test_figures_are_numbered_within_a_format(self):
        out = ch.build(GOOD, BLUEPRINT, PROJECTS, TOPICS)
        mc = "".join(p["html"] for p in out["machine-coding"]["parts"])
        self.assertEqual(re.findall(r"<b>Figure (\d+)\.</b>", mc), ["1", "2", "3", "4"])
        self.assertIn("Figure 1 shows the model", mc)
        self.assertIn('class="sd timeplan tp-wide"', mc)

    def test_the_time_plan_can_be_drawn_by_hand(self):
        html = GOOD.replace("<figure data-timeplan></figure>", '<figure data-timeplan data-look="sketch"></figure>')
        self.assertEqual(problems(html), [])
        layout = next(p["html"] for p in ch.build(html, BLUEPRINT, PROJECTS, TOPICS)["machine-coding"]["parts"] if p["part"] == "layout")
        self.assertIn('<figure class="sketch" style="--w:', layout)
        self.assertIn('<svg class="sd sketch"', layout)
        self.assertNotIn("tp-wide", layout)

    def test_a_twist_is_a_strip_of_classes_or_a_picture_of_them(self):
        html = GOOD.replace(STRIP, '<figure data-figure="change"></figure>')
        needs = "needs a picture figure or a div.strip of div.cls"
        with_kind = lambda kind: problems(html, b={**BLUEPRINT, "figures": {**BLUEPRINT["figures"], "change": {**SEQUENCE, "kind": kind}}})
        self.assertFails(needs, with_kind("sequence"))
        # Only the twists are asked about here: an old-format chapter has no picture kind of its own to draw.
        with mock.patch.object(ch, "figure_problems", return_value=[]), mock.patch.object(ch, "drawing_problems", return_value=[]):
            self.assertFalse([f for f in with_kind("picture") if needs in f])

    def test_a_written_figures_caption_says_its_values(self):
        html = '<section part="clarify" formats="classic"><p>{{fig:box}} shows it.</p><figure data-figure="box"></figure></section>'
        box = {"id": "box", "form": "row", "title": "Boxes", "caption": "A shelf of {{given.size}} boxes", "reveal": [{"id": "all-boxes", "role": "setup"}],
               "data": {"given": {"size": 3}}, "row": {"strips": [{"label": "Shelf", "cells": [{"text": "a box"}]}]}}
        out = ch.build(html, {**BLUEPRINT, "formats": ["classic"]}, PROJECTS, TOPICS, written_figures=[box])
        self.assertIn("A shelf of 3 boxes</figcaption>", out["classic"]["parts"][-1]["html"])

    def test_code_comes_from_both_references(self):
        out = ch.build(GOOD, BLUEPRINT, PROJECTS, TOPICS)
        stages = next(p["html"] for p in out["implementation"]["parts"] if p["part"] == "stages")
        self.assertIn('<pre class="code" data-lang="java"><code>String place(String item, Picker picker) {', stages)
        self.assertIn('<pre class="code" data-lang="python"><code>def place(self, item, picker):\n    box = picker.pick(self.boxes)', stages)
        self.assertIn("class FirstFree implements Picker {", stages)
        self.assertIn("Stage 1 · Put things away", stages)
        self.assertIn("about 25 min", stages)

    def assertFails(self, needle, found):
        self.assertTrue(any(needle in p for p in found), f"expected a failure about {needle!r}, got {found}")

    def test_missing_part(self):
        self.assertFails("part mistakes is missing for classic", problems(re.sub(r'<section part="mistakes".*?</section>', "", GOOD, flags=re.S)))

    def test_parts_out_of_order(self):
        a = re.search(r'<section part="clarify".*?</section>', GOOD, re.S).group(0)
        self.assertFails("parts out of order", problems(GOOD.replace(a, "") + a))

    def test_part_for_a_format_it_is_not_for(self):
        self.assertFails("part layout is not for classic", problems(GOOD.replace('<section part="layout" formats="machine-coding">', '<section part="layout" formats="classic machine-coding">')))

    def test_part_for_a_format_not_offered(self):
        b = {**BLUEPRINT, "formats": ["classic", "implementation"]}
        self.assertFails("names machine-coding, which this question doesn't offer", problems(b=b))

    def test_member_that_is_not_in_the_code(self):
        fig = {**CLASSES, "classes": [dict(c, methods=c.get("methods", []) + ["remove(item)"]) if c["name"] == "Store" else c for c in CLASSES["classes"]]}
        found = problems(b={**BLUEPRINT, "figures": {**BLUEPRINT["figures"], "model": fig}})
        self.assertFails("Store.remove is not a method of Store in Java", found)
        self.assertFails("Store.remove is not on Store in Python", found)

    def test_java_class_left_out_of_the_diagram(self):
        fig = {**CLASSES, "classes": [c for c in CLASSES["classes"] if c["name"] != "Box"], "relations": [r for r in CLASSES["relations"] if "Box" not in (r["from"], r["to"])]}
        self.assertFails("has a class Box that the diagram leaves out", problems(b={**BLUEPRINT, "figures": {**BLUEPRINT["figures"], "model": fig}}))

    def test_implements_that_the_code_does_not_say(self):
        fig = {**CLASSES, "relations": CLASSES["relations"] + [{"from": "Store", "to": "Picker", "kind": "implements"}]}
        self.assertFails("Store implements Picker, but the Java class doesn't say so", problems(b={**BLUEPRINT, "figures": {**BLUEPRINT["figures"], "model": fig}}))

    def test_relations_must_say_what_the_code_does(self):
        def with_relation(r):
            fig = {**CLASSES, "relations": CLASSES["relations"] + [r]}
            return problems(b={**BLUEPRINT, "figures": {**BLUEPRINT["figures"], "model": fig}})
        self.assertFails("Box owns Store, but no field of Box in Java holds a Store", with_relation({"from": "Box", "to": "Store", "kind": "owns"}))
        self.assertFails("FirstFree extends Picker, but the Java class says implements", with_relation({"from": "FirstFree", "to": "Picker", "kind": "extends"}))
        self.assertFails("Box uses Picker, but Box never names Picker in Java", with_relation({"from": "Box", "to": "Picker", "kind": "uses"}))
        fig = {**CLASSES, "relations": [dict(r, kind="holds") if r["from"] == "Shelf" and r["to"] == "Picker" else r for r in CLASSES["relations"]]}
        self.assertFails("Shelf makes its own Picker in Java, so it owns it", problems(b={**BLUEPRINT, "figures": {**BLUEPRINT["figures"], "model": fig}}))

    def test_fields_the_reference_declares_in_any_form(self):
        java = ch.java_classes({"A.java": "class A {\n    private int a, b;\n    int[] c = {1, 2}, d = f(1, 2);\n}\nrecord R(int x) {}\n"})
        self.assertEqual(java["A"]["fields"], {"a", "b", "c", "d"})
        py = ch.python_classes({"a.py": "from dataclasses import dataclass\n@dataclass\nclass Row:\n    a: int\nclass A:\n    def __init__(self, n):\n        self.a, self.b = n, n\n        (self.c, [self.d]) = n, [n]\n        for self.i in range(n):\n            pass\n"})
        self.assertEqual(py["A"]["fields"], {"a", "b", "c", "d", "i"})
        self.assertTrue(ch._python_member(py["Row"], "Row", "Row", True))

    def test_formats_in_any_quoting(self):
        for html in ("<p formats='classic'>x</p>", "<p formats=classic>x</p>", '<P FORMATS="classic">x</P>'):
            self.assertNotIn("formats", ch.for_format(html, "classic").lower())
            self.assertIn("x", ch.for_format(html, "classic"))
            self.assertNotIn("x", ch.for_format(html, "implementation"))

    def test_two_loops_on_one_class_are_both_seen(self):
        classes = [{"name": "Node", "fields": ["next: Node", "prev: Node"]}]
        layout = figs.classes_layout(classes, [{"from": "Node", "to": "Node", "kind": "knows"}] * 2)
        self.assertNotEqual(layout["routes"][0]["points"], layout["routes"][1]["points"])
        self.assertEqual(figs.classes_problems(layout), [])

    def test_a_label_crossed_by_another_line_is_reported(self):
        layout = figs.classes_layout(CLASSES["classes"], CLASSES["relations"])
        route = next(r for r in layout["routes"] if r.get("label"))
        other = next(r for r in layout["routes"] if r is not route)
        x, y = route["label_at"]
        other["points"] = [(x, y - 30), (x, y + 30)]
        self.assertTrue(any("is crossed by the line" in p for p in figs.classes_problems(layout)))

    def test_member_cut_short_by_yaml(self):
        fig = {**CLASSES, "classes": [dict(c, methods=["put(item"]) if c["name"] == "Shelf" else c for c in CLASSES["classes"]]}
        self.assertFails("is cut short", problems(b={**BLUEPRINT, "figures": {**BLUEPRINT["figures"], "model": fig}}))

    def test_code_that_is_not_in_the_reference(self):
        self.assertFails("FirstFree has no method choose in the java reference", problems(GOOD.replace('data-code="FirstFree"', 'data-code="FirstFree.choose"')))

    def test_figure_not_introduced_in_one_format(self):
        html = GOOD.replace("<p>{{fig:model}} shows the model.</p>", '<p formats="classic">{{fig:model}} shows the model.</p>')
        self.assertFails("for implementation: no sentence introduces figure model", problems(html))

    def test_stage_and_twist_must_resolve_in_order(self):
        self.assertFails("twists for classic needs one <h4 data-twist>", problems(GOOD.replace('data-twist="heavy"', 'data-twist="light"')))
        self.assertFails("data-stage later is not a stage", problems(GOOD.replace('data-stage="pick"', 'data-stage="later"')))

    def test_tags_classes_and_outside_names(self):
        found = problems(GOOD.replace("<p>Ask first.</p>", '<p class="shiny">Ask first. <a>more</a> See https://x</p>'))
        self.assertFails("class shiny", found)
        self.assertFails("tag <a> is not allowed", found)
        self.assertFails("outside site", found)

    def test_a_tree_for_each_language(self):
        pair = '<pre data-lang="java">shelf/\n  Shelf.java</pre>\n<pre data-lang="python">shelf/\n  shelf.py</pre>'
        self.assertEqual([], problems(GOOD.replace("<pre>shelf/\n  Shelf.java</pre>", pair)))
        self.assertFails("each needs its twin", problems(GOOD.replace("<pre>shelf/\n  Shelf.java</pre>", '<pre data-lang="java">shelf/</pre>')))
        self.assertFails("data-lang goes on a <pre>", problems(GOOD.replace("<pre>shelf/\n  Shelf.java</pre>", '<pre data-lang="rust">a</pre><pre data-lang="java">b</pre>')))

    def test_too_short(self):
        ch.MIN_WORDS = 1000
        self.assertFails("at least 1000", problems())

    def test_figure_that_draws_badly(self):
        wide = {**CLASSES, "classes": CLASSES["classes"] + [{"name": f"Extra{i}", "methods": ["a_rather_long_method_name_here(first, second)"]} for i in range(5)]}
        # Not in the Java reference either, but the width is what this test is about.
        self.assertFails("over 680", problems(b={**BLUEPRINT, "figures": {**BLUEPRINT["figures"], "model": wide}}))


if __name__ == "__main__":
    unittest.main()
