// Tests of test/tools/defects.mjs: each kind is found on a scene drawn to have it, and not on the
// scenes the layouts draw on purpose.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { layOut, resolvedFor } from "../engine/layout/written.mjs";
import { CROWDED, FAR, KINDS, STACKED, defectsOf, summarize } from "./defects.mjs";

const box = (part, x, y, w, h) => ({ t: "box", x, y, w, h, shape: "rect", stroke: "ink", part, role: "box" });
const text = (part, x, y, w, h, words = "some words", within) => ({ t: "text", x, y, w, h, text: words, size: 16, align: "center", color: "ink", font: "hand", part, role: "words", ...(within === undefined ? {} : { within }) });
const line = (part, pts, extra = {}) => ({ t: "line", pts, stroke: "ink", part, role: "line", ...extra });
const scene = (items, parts = {}) => ({ id: "probe", width: 1000, height: 1000, inner: [56, 56, 888, 888], items, parts, reveal: [items.map((_, i) => i)] });
const kinds = (laid, marks) => Object.entries(defectsOf(laid, marks).counts).filter(([, n]) => n).map(([k]) => k).sort();

describe("defects", () => {
  test("every kind is counted, zero or more", () => {
    assert.deepEqual(Object.keys(defectsOf(scene([])).counts), KINDS);
  });

  test("two nodes joined by a labelled edge are clean", () => {
    const laid = scene([
      box("a", 100, 100, 100, 50), text("a", 100, 112, 100, 22, "A", 0),
      box("b", 400, 100, 100, 50), text("b", 400, 112, 100, 22, "B", 2),
      line("e", [[200, 125], [400, 125]], { end: "arrow" }), text("e", 250, 97, 100, 22, "calls"),
    ]);
    assert.deepEqual(kinds(laid), []);
  });

  test("box-on-box, words-on-box, words-on-words, words-out-of-box", () => {
    assert.deepEqual(kinds(scene([box("a", 100, 100, 100, 50), box("b", 150, 120, 100, 50)])), ["box-on-box"]);
    assert.deepEqual(kinds(scene([box("a", 100, 100, 100, 50), text("b", 90, 90, 40, 20, "x")])), ["words-on-box"]);
    // Words alone are no data either.
    assert.deepEqual(kinds(scene([text("a", 100, 100, 60, 20, "x"), text("b", 130, 105, 60, 20, "y")])), ["no-data", "words-on-words"]);
    assert.deepEqual(kinds(scene([box("a", 100, 100, 100, 50), text("a", 150, 110, 120, 20, "long", 0)])), ["words-out-of-box"]);
  });

  test("round-not-round: an ellipse that holds words is a circle; one that holds none may be any ellipse", () => {
    const shaped = (shape, w, h) => ({ ...box("n", 100, 100, w, h), shape });
    assert.deepEqual(kinds(scene([shaped("ellipse", 54, 44), text("n", 107, 112, 40, 20, "512", 0)])), ["round-not-round"]);
    assert.deepEqual(kinds(scene([shaped("ellipse", 54, 54), text("n", 107, 117, 40, 20, "512", 0)])), []);
    assert.deepEqual(kinds(scene([shaped("ellipse", 80, 30), line("e", [[180, 115], [300, 115]])])), []);
  });

  test("words-out-of-shape: words inside a round or pointed box's bounds but past its outline", () => {
    const shaped = (shape) => ({ ...box("n", 100, 100, 60, 60), shape });
    // The words' corners reach past the circle's curve, though inside its square.
    assert.deepEqual(kinds(scene([shaped("ellipse"), text("n", 102, 102, 56, 20, "x", 0)])), ["words-out-of-shape"]);
    assert.deepEqual(kinds(scene([shaped("ellipse"), text("n", 115, 120, 30, 20, "x", 0)])), []);
    assert.deepEqual(kinds(scene([shaped("diamond"), text("n", 105, 120, 50, 20, "x", 0)])), ["words-out-of-shape"]);
    assert.deepEqual(kinds(scene([shaped("rect"), text("n", 102, 102, 56, 20, "x", 0)])), []);
  });

  test("token-broken: a word or number cut by a line break, or wider than its words' box", () => {
    assert.deepEqual(kinds(scene([box("n", 100, 100, 60, 60), text("n", 110, 105, 40, 50, "1\n2", 0)])), ["token-broken"]);
    // At 16 px "2048" is about 37 px: in a box 20 px wide a renderer that wraps to the box breaks it.
    assert.deepEqual(kinds(scene([box("n", 100, 100, 60, 60), text("n", 120, 120, 20, 20, "2048", 0)])), ["token-broken"]);
    // Words wrapped at their spaces onto lines of their own are whole.
    assert.deepEqual(kinds(scene([box("n", 100, 100, 200, 60), text("n", 110, 105, 180, 22, "two words", 0), text("n", 110, 127, 180, 22, "on lines", 0)])), []);
  });

  test("mark-covers-words: a tint drawn after the words it lies on", () => {
    const tint = { ...box("mark:m", 95, 105, 110, 40), fill: "good", stroke: "good", role: "mark" };
    const laid = scene([box("a", 100, 100, 100, 50), text("a", 100, 112, 100, 22, "A", 0)]);
    // The ink skin puts a tint just before the first words it touches.
    assert.deepEqual(kinds(laid, [tint]), []);
    // Drawn after every item of the figure, as the skin once did, it covers them.
    const after = (l, marks) => [...l.items.map((_, i) => ["i", i]), ...marks.map((_, i) => ["m", i])];
    assert.deepEqual(Object.entries(defectsOf(laid, [tint], { order: after }).counts).filter(([, n]) => n).map(([k]) => k), ["mark-covers-words"]);
  });

  test("marks-cross: a line of one mark across a line of another, not its own", () => {
    const laid = scene([box("a", 100, 100, 100, 50), box("b", 300, 100, 100, 50)]);
    const leader = (part, pts) => line(part, pts, { role: "mark" });
    assert.deepEqual(kinds(laid, [leader("mark:c1", [[150, 160], [350, 220]]), leader("mark:c2", [[350, 160], [150, 220]])]), ["marks-cross"]);
    assert.deepEqual(kinds(laid, [leader("mark:a", [[150, 160], [350, 220]]), leader("mark:a", [[350, 160], [150, 220]])]), []);
    assert.deepEqual(kinds(laid, [leader("mark:c1", [[150, 160], [150, 220]]), leader("mark:c2", [[350, 160], [350, 220]])]), []);
  });

  test("tip-off-target: a leader that names its target ending on another part, not on its own or on nothing", () => {
    const laid = scene([box("r0", 100, 100, 100, 40), box("r1", 100, 140, 100, 40)]);
    const leader = (tip) => ({ ...line("mark:p", [[260, 190], tip], { role: "mark" }), end: "arrow", aim: [100, 100, 100, 40] });
    const off = (marks) => kinds(laid, marks).filter((k) => k === "tip-off-target");
    assert.deepEqual(off([leader([150, 144])]), ["tip-off-target"], "4 px past the first row's side, in the next row");
    assert.deepEqual(off([leader([150, 132])]), [], "inside its own row");
    assert.deepEqual(off([{ ...leader([204, 120]) }]), [], "4 px past its side, on nothing");
  });

  test("tip-short and leader-through-parts: a pointer's tip on its target's edge, and its shaft through the other rows", () => {
    const laid = scene([box("t", 100, 100, 100, 160), box("r0", 100, 100, 100, 40), box("r1", 100, 140, 100, 40), box("r2", 100, 180, 100, 40), box("r3", 100, 220, 100, 40)]);
    const pointer = (pts) => ({ ...line("mark:p", pts, { role: "mark" }), end: "arrow", aim: [100, 140, 100, 40] });
    assert.deepEqual(kinds(laid, [pointer([[60, 160], [106, 160]])]), [], "from the left, its tip 6 px in");
    assert.deepEqual(kinds(laid, [pointer([[60, 160], [100, 160]])]), ["tip-short"], "on the edge");
    assert.deepEqual(kinds(laid, [pointer([[150, 300], [150, 174]])]), ["leader-through-parts"], "up through rows 3 and 2");
  });

  test("every mark kind on every form: no tint over words, and every tint has room", async () => {
    const { markSweep } = await import("./stress.mjs");
    const found = [];
    for (const { name, kind, laid, markItems } of await markSweep()) {
      for (const f of defectsOf(laid, markItems).found) if (f.kind === "mark-covers-words") found.push(`${name} ${kind}: ${f.hint}`);
      for (const it of markItems) if (it.t === "box" && (it.w < 1 || it.h < 1)) found.push(`${name} ${kind}: a tint ${it.w} by ${it.h}`);
    }
    assert.deepEqual(found, []);
  });

  test("the layouts keep round nodes round and every word whole on the stress set", async () => {
    const { stressFigures } = await import("./stress.mjs");
    const { runOne } = await import("./layout-all.mjs");
    const watched = ["round-not-round", "words-out-of-shape", "token-broken"];
    const found = [];
    for (const { name, figure, session } of stressFigures()) {
      const out = await runOne(figure, session("lesson"), "lesson");
      assert.ok(out.laid, `${name} was laid out`);
      for (const f of defectsOf(out.laid, out.markItems).found) if (watched.includes(f.kind)) found.push(`${name}: ${f.hint}`);
    }
    assert.deepEqual(found, []);
  });

  test("a background holds parts: its edge may be crossed and words may sit in it", () => {
    const laid = scene([
      box("group", 50, 50, 500, 300), text("group", 60, 55, 100, 20, "Group"),
      box("a", 100, 100, 100, 50), line("e", [[200, 125], [700, 125]], { end: "arrow" }), box("b", 700, 100, 100, 50),
    ]);
    assert.deepEqual(kinds(laid), []);
  });

  test("line-through-words and line-through-box, but not the box a line ends at or a bar it passes", () => {
    // A bare straight line and words are no data either.
    assert.deepEqual(kinds(scene([line("e", [[0, 110], [300, 110]]), text("w", 100, 100, 60, 20, "x")])), ["line-through-words", "no-data"]);
    assert.deepEqual(kinds(scene([line("e", [[0, 125], [300, 125]]), box("n", 100, 100, 100, 50)])), ["line-through-box"]);
    assert.deepEqual(kinds(scene([line("e", [[0, 125], [150, 125]], { end: "arrow" }), box("n", 100, 100, 100, 50)])), []);
    assert.deepEqual(kinds(scene([line("m", [[0, 125], [300, 125]], { end: "arrow" }), box("bar", 100, 100, 8, 80), box("n", 300, 100, 60, 50)])), []);
  });

  test("a mark's line wholly inside a box strikes its words", () => {
    const laid = scene([box("c", 100, 100, 100, 50), text("c", 100, 114, 100, 22, "7", 0)]);
    assert.deepEqual(kinds(laid, [line("mark:x", [[105, 105], [195, 145]])]), []);
    assert.deepEqual(kinds(laid, [line("mark:x", [[50, 125], [250, 125]])]), ["line-through-words"]);
  });

  test("lines-cross: two links crossing, but not at their ends, nor a lifeline a message passes", () => {
    const four = [box("a", 0, 0, 40, 40), box("b", 300, 300, 40, 40), box("c", 300, 0, 40, 40), box("d", 0, 300, 40, 40)];
    assert.deepEqual(kinds(scene([...four, line("e1", [[40, 40], [300, 300]]), line("e2", [[300, 40], [40, 300]])])), ["lines-cross"]);
    // Sharing an end is meeting, not crossing.
    assert.deepEqual(kinds(scene([...four, line("e1", [[40, 40], [300, 300]]), line("e2", [[40, 40], [300, 20]])])), []);
    // A line of a part with a box (a lifeline) is that part's drawing; a message crosses it.
    const actor = [box("p", 100, 0, 60, 30), line("p", [[130, 30], [130, 400]])];
    assert.deepEqual(kinds(scene([box("x", 0, 100, 40, 40), box("y", 300, 100, 40, 40), ...actor, line("m", [[40, 120], [300, 120]], { end: "arrow" })])), []);
  });

  test("line-jog: a short step aside between two runs going the same way", () => {
    const ends = [box("a", 0, 0, 40, 40), box("b", 0, 300, 40, 40)];
    assert.deepEqual(kinds(scene([...ends, line("e", [[20, 40], [20, 150], [28, 150], [28, 300]], { end: "arrow" })])), ["line-jog"]);
    // A turn round a corner, or a long step, is no jog.
    assert.deepEqual(kinds(scene([...ends, line("e", [[20, 40], [20, 150], [80, 150], [80, 300]], { end: "arrow" })])), []);
    assert.deepEqual(kinds(scene([box("a", 0, 0, 40, 40), box("b", 300, 300, 40, 40), line("e", [[40, 20], [320, 20], [320, 300]], { end: "arrow" })])), []);
  });

  test("gap-nearer-other: a wrapped line no nearer its own list than the next list", () => {
    const cell = (list, i, x, y) => box(`/r/${list}/cells#${i}`, x, y, 52, 52);
    const wrapped = [cell(0, 0, 0, 0), cell(0, 1, 52, 0), cell(0, 2, 0, 108)];
    assert.deepEqual(kinds(scene([...wrapped, cell(1, 0, 0, 188), cell(1, 1, 52, 188)])), ["gap-nearer-other"]);
    assert.deepEqual(kinds(scene([...wrapped, cell(1, 0, 0, 244), cell(1, 1, 52, 244)])), []);
  });

  test("no-data: a figure of words and bare rules alone", () => {
    const axes = [line("x", [[50, 300], [400, 300]]), line("y", [[50, 50], [50, 300]])];
    assert.deepEqual(kinds(scene([...axes, text("/title", 50, 10, 60, 20, "out")])), ["no-data"]);
    assert.deepEqual(kinds(scene([...axes, text("/title", 50, 10, 60, 20, "out"), box("bar", 60, 200, 20, 100)])), []);
  });

  test("heads-stacked and heads-crowded", () => {
    const n = box("n", 100, 100, 100, 50);
    const into = (part, x) => line(part, [[x, 0], [x, 100]], { end: "arrow" });
    assert.deepEqual(kinds(scene([n, into("e1", 150), into("e2", 150 + STACKED / 2)])), ["heads-stacked"]);
    assert.deepEqual(kinds(scene([n, into("e1", 150), into("e2", 150 + CROWDED - 2)])), ["heads-crowded"]);
    assert.deepEqual(kinds(scene([n, into("e1", 120), into("e2", 150 + CROWDED)])), []);
  });

  test("label-far, unless lined up with its drawing with nothing between", () => {
    const far = 100 + 50 + FAR + 20;
    const edge = line("e", [[100, 150], [400, 150]], { end: "arrow" });
    assert.deepEqual(kinds(scene([edge, text("e", 200, far, 100, 20, "adrift"), box("x", 180, 170, 140, 20)])), ["label-far"]);
    assert.deepEqual(kinds(scene([edge, text("e", 200, far, 100, 20, "caption")])), []);
  });

  test("label-nearer-other: an edge's words nearer another edge", () => {
    const laid = scene([
      line("e1", [[100, 100], [100, 400]], { end: "arrow" }), text("e1", 108, 200, 60, 20, "mine"),
      line("e2", [[170, 100], [170, 400]], { end: "arrow" }),
    ]);
    assert.deepEqual(kinds(laid), ["label-nearer-other"]);
  });

  test("a link's words are far from it even lined up with it, with nothing between", () => {
    const a = box("a", 100, 300, 100, 50);
    const b = box("b", 400, 300, 100, 50);
    const link = line("e", [[200, 325], [400, 325]], { end: "arrow" });
    assert.deepEqual(kinds(scene([a, b, link, text("e", 250, 325 - 20 - FAR - 10, 100, 20, "adrift")])), ["label-far"]);
    assert.deepEqual(kinds(scene([a, b, link, text("e", 250, 299, 100, 20, "calls")])), []);
  });

  test("label-between: a link's words with another link less than twice as far as their own", () => {
    const boxes = [box("a", 100, 100, 100, 200), box("b", 400, 100, 100, 200)];
    const two = (gap) => scene([...boxes, line("e1", [[200, 150], [400, 150]], { end: "arrow" }), text("e1", 250, 156, 100, 20, "mine"), line("e2", [[200, 176 + gap], [400, 176 + gap]], { end: "arrow" })]);
    assert.deepEqual(kinds(two(8)), ["label-between"]);
    assert.deepEqual(kinds(two(12)), []);
  });

  test("outside-figure", () => {
    assert.deepEqual(kinds(scene([]), [text("mark:far", 990, 10, 40, 20, "past")]), ["outside-figure"]);
  });

  test("the summary counts kinds and figures by form", () => {
    const s = summarize([
      { form: "row", counts: { "label-far": 2 } },
      { form: "row", counts: {} },
      { form: "tree", counts: { "heads-stacked": 1 } },
    ]);
    assert.equal(s.row.figures, 2);
    assert.equal(s.row.clean, 1);
    assert.equal(s.row.counts["label-far"], 2);
    assert.equal(s.all.figuresWith["heads-stacked"], 1);
  });

  test("the engine's own fixtures of row, grid, card and tree draw nothing on anything", () => {
    // Labels are measured, not asserted: a strip's closing words centred under the strip read as
    // its last cell's (row-2), an open layout problem (docs/mac/modules/board.md).
    const cases = resolvedFor(["row", "grid", "card", "tree"]);
    assert.ok(cases.length > 0);
    for (const { name, resolved } of cases) {
      const found = defectsOf(layOut(resolved, "lesson")).found.filter((f) => !f.kind.startsWith("label-"));
      assert.deepEqual(found, [], name);
    }
  });
});
