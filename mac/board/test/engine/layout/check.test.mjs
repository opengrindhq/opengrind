// Tests of src/engine/layout/check.js: too-big, overlap and clipped.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { figure as FIGURE } from "../../../src/engine/formats.js";
import { check, inside, intersects, lineCrosses, roomSize, segmentCrossesDiamond, segmentsMeet } from "../../../src/engine/layout/check.js";
import { ROOMS, layOut, resolvedFor, resolvedOf, words, gate } from "./written.mjs";

const MINE = ["row", "grid", "card", "scene"];
const codes = (problems) => [...new Set(problems.map((p) => p.code))].sort();

/** A clean Laid to break, written fresh: a row of three cells under a title. */
function clean() {
  const resolved = resolvedOf({ format: 1, id: "probe", form: "row", made: "writer", title: "a row", row: { index: true, strips: [{ cells: Array.from({ length: 3 }, (_, i) => ({ text: words(2, i) })) }] } });
  return structuredClone(layOut(resolved, "lesson"));
}
const firstOf = (laid, t, part) => laid.items.findIndex((it) => it.t === t && (!part || it.part === part));

describe("layout/check", () => {
  test("check is empty on every fixture and example of this package's forms at lesson size", () => {
    const cases = resolvedFor(MINE);
    assert.ok(cases.length > 0);
    for (const { name, resolved } of cases) assert.deepEqual(gate(check(layOut(resolved, "lesson"), [], "lesson"), name, "lesson"), [], name);
  });

  test("room sizes are formats/figure.json's width and height; a height of 0 means no limit", () => {
    for (const room of ROOMS) {
      const { width, height } = roomSize(room);
      assert.equal(width, FIGURE.limits.list.find((l) => l.id === "width")[room]);
      assert.equal(height, FIGURE.limits.list.find((l) => l.id === "height")[room]);
    }
    const tall = clean();
    const title = tall.items[firstOf(tall, "text", "/title")];
    tall.items.push({ ...title, y: title.y + 3000 });
    assert.deepEqual(codes(check(tall, [], "page")), [], "a page has no height limit");
    assert.ok(check(tall, [], "lesson").some((p) => p.code === "too-big" && p.at === "/" && p.have > p.limit));
  });

  test("too-big: ink wider than the room, counted on the figure and on its marks, never on the empty band", () => {
    const laid = clean();
    assert.deepEqual(check(laid, [], "interview"), []);
    const wide = { ...laid, width: 5000 };
    assert.deepEqual(check(wide, [], "interview"), [], "the band is room, not ink");
    const far = { t: "text", x: laid.inner[0] + 2000, y: laid.inner[1], w: 20, h: 20, text: "x", size: 15, align: "start", color: "accent", font: "hand", part: "mark:far", role: "mark" };
    const problems = check(laid, [far], "interview");
    assert.deepEqual(codes(problems), ["too-big"]);
    assert.equal(problems[0].limit, roomSize("interview").width);
  });

  test("overlap: a box on a box", () => {
    const laid = clean();
    const a = laid.items[firstOf(laid, "box", "/row/strips/0/cells#0")];
    // The whole second cell slides half onto the first.
    const shift = a.x + a.w / 2 - laid.items[firstOf(laid, "box", "/row/strips/0/cells#1")].x;
    for (const item of laid.items) if (item.part === "/row/strips/0/cells#1") item.x += shift;
    const problems = check(laid, [], "lesson");
    assert.deepEqual(codes(problems), ["overlap"]);
    assert.ok(problems.some((p) => /a box of .* sits on a box of/.test(p.hint)));
  });

  test("a box wholly inside another is a part in a group, not an overlap", () => {
    const laid = clean();
    const a = laid.items[firstOf(laid, "box", "/row/strips/0/cells#0")];
    laid.items.push({ ...a, x: a.x - 8, y: a.y - 8, w: a.w * 4, h: a.h * 2, part: "/title" });
    assert.ok(!check(laid, [], "lesson").some((p) => /sits on a box/.test(p.hint) && /a box of/.test(p.hint) && p.hint.includes("cells#0") && p.hint.includes("/title")));
  });

  test("overlap: a label on a label, and a label on another part's box", () => {
    const laid = clean();
    const title = laid.items[firstOf(laid, "text", "/title")];
    const cellText = laid.items.find((it) => it.t === "text" && it.part === "/row/strips/0/cells#0" && it.within !== undefined);
    title.y = cellText.y;
    title.x = cellText.x;
    const problems = check(laid, [], "lesson");
    assert.deepEqual(codes(problems), ["overlap"]);
    assert.ok(problems.some((p) => /sit on the words/.test(p.hint)));
    assert.ok(problems.some((p) => /sit on a box/.test(p.hint)));
  });

  test("overlap: a line through a box", () => {
    const laid = clean();
    const a = laid.items[firstOf(laid, "box", "/row/strips/0/cells#0")];
    const c = laid.items[firstOf(laid, "box", "/row/strips/0/cells#2")];
    laid.items.push({ t: "line", pts: [[a.x + a.w / 2, a.y + a.h / 2], [c.x + c.w / 2, c.y + c.h / 2]], start: null, end: "arrow", stroke: "ink", part: "/row/strips/0/cells#2", role: "line" });
    const problems = check(laid, [], "lesson");
    assert.deepEqual(codes(problems), ["overlap"]);
    assert.ok(problems.some((p) => /runs through a box of \/row\/strips\/0\/cells#[01]/.test(p.hint)));
  });

  test("a line that only touches a box's edge is not an overlap", () => {
    const laid = clean();
    const a = laid.items[firstOf(laid, "box", "/row/strips/0/cells#0")];
    const b = laid.items[firstOf(laid, "box", "/row/strips/0/cells#1")];
    laid.items.push({ t: "line", pts: [[a.x + a.w, a.y + a.h / 2], [b.x, b.y + b.h / 2]], start: null, end: null, stroke: "ink", part: "/row/strips/0/cells#1", role: "line" });
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("clipped: a text wider than the box it is drawn within", () => {
    const laid = clean();
    const text = laid.items.find((it) => it.t === "text" && it.within !== undefined);
    text.w = laid.items[text.within].w * 2;
    const problems = check(laid, [], "lesson");
    assert.ok(problems.some((p) => p.code === "clipped" && p.at === text.part && p.have > p.limit));
  });

  test("given the Resolved, at is a path into the figure: a part's, a stored mark's, or / for the whole", () => {
    const resolved = resolvedOf({ format: 1, id: "probe", form: "row", made: "writer", title: "a row", row: { strips: [{ id: "named", label: "a label", cells: [{ text: "a" }, { text: "b" }] }] }, marks: [{ id: "stored", kind: "pointer", at: "named.0", text: "here" }] });
    resolved.marks = [{ id: "stored", kind: "pointer", at: ["named.0"], targets: [["/row/strips/0/cells#0"]], words: "here", hidden: false }];
    const laid = layOut(resolved, "lesson");
    const label = laid.items.find((it) => it.t === "text" && it.part === "named");
    const cell = laid.items.find((it) => it.t === "box" && it.part === "/row/strips/0/cells#1");
    label.within = laid.items.indexOf(cell);
    const words = { t: "text", x: cell.x, y: cell.y, w: 20, h: 20, text: "x", size: 15, align: "start", color: "accent", font: "hand", part: "mark:stored", role: "mark" };
    const wide = { ...words, x: -5000, part: "mark:made" };
    const keyed = check(laid, [words, wide], "lesson");
    const pathed = check(laid, [words, wide], "lesson", resolved);
    assert.ok(keyed.some((p) => p.code === "clipped" && p.at === "named"));
    assert.ok(pathed.some((p) => p.code === "clipped" && p.at === "/row/strips/0"));
    assert.ok(pathed.some((p) => p.code === "overlap" && p.at === "/marks/0" && p.hint.includes("/row/strips/0/cells/1")));
    assert.ok(pathed.some((p) => p.code === "too-big" && p.at === "/"));
    assert.ok(!pathed.some((p) => p.at === "named" || p.at === "mark:stored"));
  });

  test("marks: words on the figure overlap; a strike inside its box and a tint do not", () => {
    const laid = clean();
    const box = laid.items[firstOf(laid, "box", "/row/strips/0/cells#1")];
    const tint = { t: "box", x: box.x, y: box.y, w: box.w, h: box.h, shape: "rect", fill: "accent", stroke: "accent", part: "mark:tint", role: "mark" };
    const strike = { t: "line", pts: [[box.x + 4, box.y + 4], [box.x + box.w - 4, box.y + box.h - 4]], start: null, end: null, stroke: "bad", part: "mark:strike", role: "mark" };
    assert.deepEqual(check(laid, [tint, strike], "lesson"), []);
    const onTop = { t: "text", x: box.x, y: box.y, w: 20, h: 20, text: "x", size: 15, align: "start", color: "accent", font: "hand", part: "mark:words", role: "mark" };
    assert.deepEqual(codes(check(laid, [onTop], "lesson")), ["overlap"]);
    const through = { t: "line", pts: [[box.x - 200, box.y + box.h / 2], [box.x + 200, box.y + box.h / 2]], start: null, end: "arrow", stroke: "accent", part: "mark:line", role: "mark" };
    assert.deepEqual(codes(check(laid, [through], "lesson")), ["overlap"], "a mark's line may cross a box's edge, never words");
  });

  test("geometry: touching is not intersecting; a segment along an edge does not cross", () => {
    assert.equal(intersects([0, 0, 10, 10], [10, 0, 10, 10]), false);
    assert.equal(intersects([0, 0, 10, 10], [9, 0, 10, 10]), true);
    assert.equal(inside([1, 1, 2, 2], [0, 0, 10, 10]), true);
    assert.equal(lineCrosses([[0, 0], [10, 0]], [0, 0, 10, 10]), false);
    assert.equal(lineCrosses([[-5, 5], [15, 5]], [0, 0, 10, 10]), true);
    assert.equal(lineCrosses([[-5, -5], [-1, 15]], [0, 0, 10, 10]), false);
    assert.equal(segmentsMeet([0, 0], [10, 10], [0, 10], [10, 0]), true);
    assert.equal(segmentsMeet([0, 0], [1, 1], [5, 5], [6, 7]), false);
  });

  test("a line through a diamond is one through its inside: meeting its edge anywhere is not", () => {
    const r = [0, 0, 100, 50];
    assert.equal(segmentCrossesDiamond([50, -10], [50, 0], r), false, "to its top point");
    assert.equal(segmentCrossesDiamond([25, -10], [25, 12.5], r), false, "to its edge, off the point");
    assert.equal(segmentCrossesDiamond([5, -10], [5, 25], r), true, "past the edge into it");
    assert.equal(segmentCrossesDiamond([-10, 25], [110, 25], r), true, "right through it");
    assert.equal(segmentCrossesDiamond([0, 0], [10, 2], r), false, "across a corner of its rect, outside it");
  });
});

