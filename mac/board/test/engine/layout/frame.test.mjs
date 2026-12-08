// The builder every layout draws through.

import assert from "node:assert/strict";
import { readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { anchorsOf, frame, itemBounds, union } from "../../../src/engine/layout/frame.js";
import { measure } from "../../../src/engine/layout/measure.js";
import { IDS, validator } from "../validate.mjs";

const fixtures = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../fixtures/resolved");
const RESOLVED = readdirSync(fixtures).filter((f) => f.endsWith(".json")).sort().map((f) => JSON.parse(readFileSync(path.join(fixtures, f), "utf8")));
const { validate } = validator();
const M = STYLE.markRoom;

/** One step showing every part. */
const allAtOnce = (resolved) => [{ group: resolved.groups[0].id, keys: resolved.parts.map((p) => p.key) }];

/** Every part as a labelled box, one under another: enough to exercise finish(). */
function column(resolved) {
  const f = frame(resolved);
  let y = 0;
  for (const part of resolved.parts) {
    const b = f.box(part.key, { x: 0, y, w: 120, h: 30 });
    f.text(part.key, { x: 4, y: y + 4, text: part.kind, within: b, size: STYLE.sizes.small });
    y += 40;
  }
  return f;
}

/** A small resolved figure of two parts, written here, not taken from any example. */
function tiny() {
  return {
    figure: { format: 1, id: "tiny", form: "card", made: "writer", card: { lines: [{ id: "a", text: "x" }, { id: "b", text: "y" }] } },
    groups: [{ id: "first", each: false }],
    parts: [
      { key: "a", path: "/card/lines/0", kind: "cardline", names: ["a"], group: 0, order: 0, hangs: [] },
      { key: "b", path: "/card/lines/1", kind: "cardline", names: ["b"], group: 0, order: 1, hangs: [] },
    ],
    marks: [{ id: "here", kind: "callout", at: ["a"], targets: [["a"]], words: "here", hidden: false }],
  };
}

describe("frame", () => {
  test("finish gives a valid Laid for every resolved fixture, inside the band for marks", () => {
    for (const resolved of RESOLVED) {
      const laid = column(resolved).finish({ plan: allAtOnce(resolved) });
      assert.deepEqual(validate(IDS.laid, laid), [], resolved.figure.id);
      assert.equal(laid.id, resolved.figure.id);
      assert.deepEqual(laid.inner.slice(0, 2), [M, M]);
      assert.equal(laid.width, laid.inner[2] + 2 * M);
      assert.equal(laid.height, laid.inner[3] + 2 * M);
      assert.deepEqual(Object.keys(laid.parts).sort(), resolved.parts.map((p) => p.key).sort());
      for (const item of laid.items) {
        const [x, y, w, h] = itemBounds(item);
        assert.ok(x >= M && y >= M && x + w <= M + laid.inner[2] + 1e-6 && y + h <= M + laid.inner[3] + 1e-6, "every item inside inner");
      }
    }
  });

  test("moves a drawing that starts anywhere so its top left sits at the band", () => {
    const resolved = tiny();
    const f = frame(resolved);
    f.box("a", { x: -40, y: 300, w: 10, h: 10 });
    f.box("b", { x: 100, y: 500, w: 10, h: 10 });
    const laid = f.finish({ plan: allAtOnce(resolved) });
    assert.deepEqual(laid.items[0].x, M);
    assert.deepEqual(laid.items[0].y, M);
    assert.deepEqual(laid.inner, [M, M, 150, 210]);
  });

  test("a part's box is its items' union, and its anchors the middles of its sides", () => {
    const resolved = tiny();
    const f = frame(resolved);
    f.box("a", { x: 0, y: 0, w: 100, h: 40 });
    f.line("a", { pts: [[100, 20], [160, 20]], end: "arrow" });
    f.box("b", { x: 160, y: 0, w: 40, h: 40 });
    const laid = f.finish({ plan: allAtOnce(resolved) });
    const a = laid.parts.a;
    assert.deepEqual(a.box, [M, M, 160, 40]);
    assert.deepEqual(a.anchors, anchorsOf(a.box));
    assert.deepEqual(a.anchors.top, [M + 80, M]);
    assert.deepEqual(a.items, [0, 1]);
  });

  test("place sets a box for a part that draws nothing, and the slots just outside a list", () => {
    const resolved = tiny();
    const f = frame(resolved);
    f.box("a", { x: 0, y: 0, w: 50, h: 50 });
    f.place("b", { box: [60, 0, 50, 50], outside: { before: [-50, 0, 50, 50], after: [110, 0, 50, 50] } });
    const laid = f.finish({ plan: allAtOnce(resolved) });
    assert.deepEqual(laid.parts.b.items, []);
    assert.deepEqual(laid.parts.b.box, [M + 110, M, 50, 50]);
    assert.deepEqual(laid.parts.b.outside.before, [M, M, 50, 50]);
    assert.deepEqual(laid.parts.b.outside.after, [M + 160, M, 50, 50]);
    assert.deepEqual(validate(IDS.laid, laid), []);
  });

  test("orders each reveal step's items name, boxes, lines, words", () => {
    const resolved = tiny();
    const f = frame(resolved);
    const w = f.text("a", { x: 0, y: 0, text: "words" });
    const l = f.line("a", { pts: [[0, 0], [10, 0]] });
    const b = f.box("a", { x: 0, y: 0, w: 80, h: 30 });
    const n = f.text("a", { x: 0, y: -30, text: "name", role: "name" });
    const other = f.box("b", { x: 0, y: 40, w: 80, h: 30 });
    const laid = f.finish({ plan: [{ group: "first", part: "a", keys: ["a"] }, { group: "first", part: "b", keys: ["b"] }] });
    assert.deepEqual(laid.reveal, [[n, b, l, w], [other]]);
  });

  test("a text is measured unless given a size, and words wraps at max", () => {
    const resolved = tiny();
    const f = frame(resolved);
    const i = f.text("a", { x: 0, y: 0, text: "some words", size: 16 });
    assert.equal(f.items[i].w, measure.text("some words", { font: "hand", size: 16 }).w);
    const block = f.words("b", { x: 0, y: 40, max: 60, text: "one two three four five six", size: 16 });
    assert.ok(block.indices.length > 1);
    assert.equal(block.indices.map((k) => f.items[k].text).join(" "), "one two three four five six");
    const laid = f.finish({ plan: allAtOnce(resolved) });
    assert.deepEqual(validate(IDS.laid, laid), []);
  });

  test("texts by state are kept and must name text items", () => {
    const resolved = tiny();
    const f = frame(resolved);
    const t = f.text("a", { x: 0, y: 0, text: "1" });
    const b = f.box("b", { x: 0, y: 30, w: 10, h: 10 });
    assert.deepEqual(f.finish({ plan: allAtOnce(resolved), texts: { [t]: ["1", "2"] } }).texts, { [t]: ["1", "2"] });
    assert.throws(() => f.finish({ plan: allAtOnce(resolved), texts: { [b]: ["1", "2"] } }), /not a text/);
  });

  test("is strict about mistakes in a layout", () => {
    const resolved = tiny();
    assert.throws(() => frame(resolved).box("nothing", { x: 0, y: 0, w: 1, h: 1 }), /no part/);
    assert.throws(() => frame(resolved).box("a", { x: 0, y: 0, w: 1, h: 1, shape: "star" }), /shape/);
    assert.throws(() => frame(resolved).box("a", { x: Number.NaN, y: 0, w: 1, h: 1 }), /finite/);
    assert.throws(() => frame(resolved).line("a", { pts: [[0, 0]] }), /two points/);
    assert.throws(() => frame(resolved).text("a", { x: 0, y: 0, text: "x", font: "serif" }), /font/);
    assert.throws(() => frame(resolved).text("a", { x: 0, y: 0, text: "x", role: "label" }), /role/);
    const f = frame(resolved);
    const line = f.line("a", { pts: [[0, 0], [1, 1]] });
    assert.throws(() => f.text("a", { x: 0, y: 0, text: "x", within: line }), /not a box/);
    const lonely = frame(resolved);
    lonely.box("a", { x: 0, y: 0, w: 1, h: 1 });
    assert.throws(() => lonely.finish({ plan: allAtOnce(resolved) }), /no items and no place/);
    const unshown = frame(resolved);
    unshown.box("a", { x: 0, y: 0, w: 1, h: 1 });
    unshown.box("b", { x: 0, y: 2, w: 1, h: 1 });
    assert.throws(() => unshown.finish({ plan: [{ group: "first", keys: ["a"] }] }), /no reveal step/);
    assert.throws(() => unshown.finish({}), /reveal plan/);
  });

  test("a mark's items may be drawn through a frame and stay out of the reveal", () => {
    const resolved = tiny();
    const f = frame(resolved);
    f.box("a", { x: 0, y: 0, w: 10, h: 10 });
    f.box("b", { x: 0, y: 20, w: 10, h: 10 });
    const m = f.text("mark:here", { x: 20, y: 0, text: "here", role: "mark" });
    const laid = f.finish({ plan: allAtOnce(resolved) });
    assert.ok(!laid.reveal.flat().includes(m));
    assert.throws(() => frame(resolved).text("mark:elsewhere", { x: 0, y: 0, text: "x" }), /no part/);
  });

  test("union and itemBounds", () => {
    assert.equal(union([]), null);
    assert.deepEqual(union([[0, 0, 10, 10], [20, 5, 10, 10]]), [0, 0, 30, 15]);
    assert.deepEqual(itemBounds({ t: "line", pts: [[5, 9], [1, 3], [7, 4]] }), [1, 3, 6, 6]);
  });
});
