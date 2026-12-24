// Tests of src/engine/layout/scene.js: figures side by side or below, and the joins between grids.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { check, intersects, lineCrosses } from "../../../src/engine/layout/check.js";
import { itemBounds } from "../../../src/engine/layout/frame.js";
import { placeMarks } from "../../../src/engine/layout/marks.js";
import { layout } from "../../../src/engine/layout/index.js";
import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { runOne } from "../../tools/layout-all.mjs";
import { IDS, validator } from "../validate.mjs";
import { ROOMS, layOut, limit, planOf, resolvedFor, resolvedOf, words, gate } from "./written.mjs";

const { validate } = validator();
const strip = (id, n) => ({ id, form: "row", row: { strips: [{ cells: Array.from({ length: n }, (_, i) => ({ text: words(2, i) })) }] } });
const note = (id) => ({ id, form: "card", card: { lines: [{ text: words(12) }] } });
const table = (id, columns, cells) => ({ id, form: "grid", grid: { style: "table", columns, cells } });
const scene = (figures, extra = {}) => ({ format: 1, id: "probe", made: "writer", title: "a scene", figures, ...extra });
const boxOfFigure = (laid, i) => {
  const boxes = Object.entries(laid.parts).filter(([key]) => key.startsWith(`/figures/${i}/`)).map(([, p]) => p.box);
  const x0 = Math.min(...boxes.map((b) => b[0]));
  const y0 = Math.min(...boxes.map((b) => b[1]));
  return [x0, y0, Math.max(...boxes.map((b) => b[0] + b[2])) - x0, Math.max(...boxes.map((b) => b[1] + b[3])) - y0];
};

describe("layout/scene", () => {
  test("every scene fixture and example lays out valid and clean in every room", () => {
    for (const { name, resolved } of resolvedFor(["scene"])) {
      for (const room of ROOMS) {
        const laid = layOut(resolved, room);
        assert.ok(!laid.refuse, `${name} ${room}`);
        assert.deepEqual(validate(IDS.laid, laid), [], `${name} ${room}`);
        assert.deepEqual(gate(check(laid, [], room), name, room), [], `${name} ${room}`);
      }
    }
  });

  test("a chart's closed ends stay filled when it is one figure among several", async () => {
    const lists = { id: "lists", form: "chart", chart: { x: { label: "number line", kind: "number" }, bands: [{ id: "second", label: "second", ends: "closed", tone: "c1", spans: [{ start: 1, end: 6 }] }] } };
    for (const figure of [{ format: 1, made: "writer", title: "a chart", ...lists }, scene([lists, note("right")])]) {
      const out = await runOne(figure, { values: {} }, "lesson");
      const dots = out.laid.items.filter((it) => it.t === "box" && it.shape === "ellipse");
      assert.deepEqual(dots.map((it) => [it.fill, it.solid]), [["c1", true], ["c1", true]]);
    }
  });

  test("figures sit side by side in the order written, unless place puts one below", () => {
    const beside = layOut(resolvedOf(scene([strip("left", 3), note("right")])), "lesson");
    const [a, b] = [boxOfFigure(beside, 0), boxOfFigure(beside, 1)];
    assert.ok(b[0] >= a[0] + a[2] + STYLE.gap.figure - 0.01 && a[1] === b[1]);
    const below = layOut(resolvedOf(scene([strip("upper", 3), note("lower")], { place: [{ figure: "lower", below: "upper" }] })), "lesson");
    const [c, d] = [boxOfFigure(below, 0), boxOfFigure(below, 1)];
    assert.ok(d[1] >= c[1] + c[3] + STYLE.gap.figure - 0.01 && c[0] === d[0]);
    for (const laid of [beside, below]) assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("a figure laid in a scene keeps the shape it has alone", () => {
    const child = strip("only", 4);
    const alone = layOut(resolvedOf({ format: 1, made: "writer", ...child }), "lesson");
    const laid = layOut(resolvedOf(scene([child, note("other")])), "lesson");
    const key = (j) => `/row/strips/0/cells#${j}`;
    const sceneKey = (j) => `/figures/0${key(j)}`;
    for (let j = 1; j < 4; j += 1) {
      const dx = (k) => laid.parts[sceneKey(k)].box[0] - alone.parts[key(k)].box[0];
      assert.ok(Math.abs(dx(j) - dx(0)) < 0.01);
      assert.equal(laid.parts[sceneKey(j)].box[2], alone.parts[key(j)].box[2]);
    }
  });

  test("with no place written, a figure that passes the room's width starts a new line", () => {
    for (const room of ROOMS) {
      const n = limit("scene-figures", room);
      const laid = layOut(resolvedOf(scene(Array.from({ length: n }, (_, i) => strip(`part-${i}`, 8)))), room);
      assert.deepEqual(check(laid, [], room), [], room);
      const boxes = Array.from({ length: n }, (_, i) => boxOfFigure(laid, i));
      for (let i = 0; i < n; i += 1) for (let j = i + 1; j < n; j += 1) assert.ok(!intersects(boxes[i], boxes[j]), `${room}: figures ${i} and ${j} apart`);
    }
  });

  test("a join with on draws an arrow between each two rows whose columns hold the same text", () => {
    const left = table("left", ["key", "name"], [["k1", "a"], ["k2", "b"], ["k3", "c"]]);
    const right = table("right", ["ref", "size"], [["k2", "x"], ["k1", "y"], ["k2", "z"], ["k9", "w"]]);
    const resolved = resolvedOf(scene([left, right], { joins: [{ from: "left", to: "right", label: "by key", on: { from: "key", to: "ref" } }] }));
    const laid = layOut(resolved, "lesson");
    const arrows = laid.items.filter((it) => it.t === "line" && it.end === "arrow");
    assert.equal(arrows.length, 3);
    assert.ok(laid.items.some((it) => it.t === "text" && it.text === "by key"));
    assert.deepEqual(validate(IDS.laid, laid), []);
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("a join's arrow leaves its row's own edge, not a wider title's", () => {
    const left = { ...table("left", ["key"], [["k1"], ["k2"]]), title: words(40) };
    const right = table("right", ["ref"], [["k2"], ["k1"]]);
    const laid = layOut(resolvedOf(scene([left, right], { joins: [{ from: "left", to: "right", on: { from: "key", to: "ref" } }] })), "lesson");
    const rowOf = (i) => laid.parts[`/figures/0/grid/cells#${i}`].box;
    const arrows = laid.items.filter((it) => it.t === "line" && it.end === "arrow");
    assert.equal(arrows.length, 2);
    for (const arrow of arrows) {
      const [x, y] = arrow.pts[0];
      assert.ok([0, 1].some((i) => Math.abs(x - (rowOf(i)[0] + rowOf(i)[2])) < 0.01 && y > rowOf(i)[1] && y < rowOf(i)[1] + rowOf(i)[3]), `starts at ${x},${y}`);
    }
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("a join's arrows go round a figure that sits between the two joined grids", () => {
    const figures = [table("left", ["key"], [["k1"], ["k2"]]), table("middle", ["other"], [["a"], ["b"]]), table("right", ["ref"], [["k2"], ["k1"]])];
    const laid = layOut(resolvedOf(scene(figures, { joins: [{ from: "left", to: "right", label: "by key", on: { from: "key", to: "ref" } }] })), "lesson");
    assert.ok(!laid.refuse);
    const arrows = laid.items.filter((it) => it.t === "line" && it.end === "arrow");
    assert.equal(arrows.length, 2);
    const middle = boxOfFigure(laid, 1);
    for (const arrow of arrows) assert.ok(!lineCrosses(arrow.pts, middle), "an arrow runs through the figure between");
    assert.deepEqual(validate(IDS.laid, laid), []);
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("a figure in a scene keeps the slots just outside a list when a mark's place comes from a value (R7)", () => {
    const resolved = resolvedOf(scene([strip("first", 3), note("second")]));
    const key = "/figures/0/row/strips/0";
    assert.ok(!Object.values(layOut(resolved, "lesson").parts).some((p) => p.outside));
    resolved.marks = [{ id: "here", kind: "pointer", at: ["first:0.{{in.k}}"], targets: [[`${key}/cells#3`]], words: "here", hidden: false }];
    const laid = layOut(resolved, "lesson");
    const holder = Object.values(laid.parts).find((p) => p.outside);
    assert.ok(holder, "a part of the first figure keeps its slots");
    const { before, after } = holder.outside;
    for (const item of laid.items) assert.ok(![before, after].some((slot) => intersects(itemBounds(item), slot)), "nothing drawn in a slot");
    const placed = placeMarks(laid, resolved.marks, { room: "lesson" });
    assert.deepEqual(placed.refused, []);
    assert.deepEqual(check(laid, placed.items, "lesson"), []);
  });

  test("a join without on is not drawn in this build (R6)", () => {
    const resolved = resolvedOf(scene([table("left", ["key"], [["k1"]]), table("right", ["ref"], [["k1"]])], { joins: [{ from: "left", to: "right" }] }));
    assert.equal(layOut(resolved, "lesson").items.filter((it) => it.t === "line").length, 0);
  });

  test("a join drawing more arrows than join-arrows is refused too-many; at the limit it lays out", () => {
    const cap = limit("join-arrows", "lesson");
    const keys = (n, m) => Array.from({ length: n }, (_, i) => [`k${i % m}`]);
    // Every row of one grid against every row of the other with the same key: rows × rows / keys arrows.
    const make = (a, b, m) => resolvedOf(scene([table("left", ["key"], keys(a, m)), table("right", ["ref"], keys(b, m))], { joins: [{ from: "left", to: "right", on: { from: "key", to: "ref" } }] }));
    const at = layOut(make(8, 12, 4), "lesson");
    assert.ok(!at.refuse);
    assert.equal(at.items.filter((it) => it.t === "line").length, cap);
    assert.deepEqual(check(at, [], "lesson"), []);
    const over = layOut(make(9, 12, 4), "lesson");
    assert.equal(over.refuse.code, "too-many");
    assert.equal(over.refuse.at, "/joins/0");
  });

  test("a figure the scene can't lay out refuses the scene, at that figure's path", () => {
    const resolved = resolvedOf(scene([strip("one", 2), note("two")]));
    resolved.figure = structuredClone(resolved.figure);
    resolved.figure.figures[1].form = "hologram";
    const out = layout([resolved], { room: "lesson", plan: planOf(resolved) });
    assert.equal(out.refuse.code, "newer-format");
    assert.equal(out.refuse.at, "/figures/1/form");
  });
});
