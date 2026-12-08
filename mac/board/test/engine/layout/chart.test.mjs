// Tests of src/engine/layout/chart.js (package P5).

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { figure as FIGURE } from "../../../src/engine/formats.js";
import { timeOf, valueOf } from "../../../src/engine/layout/chart.js";
import { layout } from "../../../src/engine/layout/index.js";
import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { IDS, validator } from "../validate.mjs";
import { fits, planOf, problems, sharedTests, word, written } from "./layout-b.mjs";

const { validate } = validator();
const ROOMS = ["page", "lesson", "interview"];
const lay = (resolved, room = "lesson") => layout([resolved], { room, plan: planOf(resolved) });
const v = (n) => `{{${n}}}`;
const chart = (body, title = "made up") => written({ id: "made-up", form: "chart", title, chart: body });
const itemsOf = (laid, key, t) => laid.parts[key].items.map((i) => laid.items[i]).filter((it) => !t || it.t === t);
const limitOf = (id, room) => FIGURE.limits.list.find((l) => l.id === id)[room];

await sharedTests("chart", { describe, test, assert, layout, validate, IDS, FIGURE });

describe("chart", () => {
  test("a value is read from a number, a held number, or text, and an empty or endless one has no place", () => {
    assert.deepEqual(valueOf("{{4}}"), { text: "4", num: 4 });
    assert.deepEqual(valueOf("2.5"), { text: "2.5", num: 2.5 });
    assert.deepEqual(valueOf(7), { text: "7", num: 7 });
    assert.equal(valueOf("{{}}").num, null);
    assert.equal(valueOf("").num, null);
    assert.equal(valueOf("∞").num, null);
    assert.equal(valueOf("-∞").endless, true);
    assert.equal(valueOf("words").num, null);
    assert.ok(timeOf("10:30") < timeOf("11:00"));
    assert.ok(timeOf("2026-01-02") > timeOf("2026-01-01 23:59"));
    assert.equal(timeOf("words"), null);
  });

  test("columns stand as high as their values, on one base, in the order written", () => {
    const values = [3, 1, 4, 0, 2];
    const laid = lay(chart({ x: { kind: "index" }, series: [{ id: "s", kind: "columns", points: values.map((n) => ({ value: v(n) })) }] }));
    const columns = values.map((_, j) => itemsOf(laid, `/chart/series/0/points#${j}`, "box")[0]);
    const bottoms = columns.map((c) => c.y + c.h);
    assert.ok(bottoms.every((b) => Math.abs(b - bottoms[0]) < 0.02));
    const per = (columns[0].h - columns[3].h) / 3;
    columns.forEach((c, j) => assert.ok(Math.abs(c.h - columns[3].h - per * values[j]) < 0.05));
    for (let j = 1; j < columns.length; j += 1) assert.ok(columns[j].x > columns[j - 1].x);
    const label = itemsOf(laid, "/chart/series/0/points#2", "text").find((t) => t.text === "4");
    assert.ok(label && label.y + label.h <= columns[2].y, "a column's value sits over it");
  });

  test("a negative column's value sits under it, clear of the axis and its names", () => {
    for (const values of [[-10, 3, 2], [-5, 3, 2], [-1, -2, -3], [-7, 0, 7]]) {
      const resolved = chart({ x: { kind: "index" }, series: [{ id: "s", kind: "columns", points: values.map((n) => ({ value: v(n) })) }] });
      const laid = lay(resolved);
      assert.deepEqual(problems(laid, resolved), [], values.join(" "));
      values.forEach((n, j) => {
        if (n >= 0) return;
        const column = itemsOf(laid, `/chart/series/0/points#${j}`, "box")[0];
        const label = itemsOf(laid, `/chart/series/0/points#${j}`, "text").find((t) => t.text === String(n));
        assert.ok(label && label.y >= column.y + column.h, `${values.join(" ")}: the value of ${n} sits under its column`);
      });
    }
  });

  test("a span with no start keeps its words on its own side of the band's name", () => {
    for (const [start, end] of [["", v(1)], [v(99), ""]]) {
      const resolved = chart({ x: { kind: "number" }, bands: [{ id: "b", label: "band name", spans: [{ id: "o", start, end, label: "a fairly long label here" }, { id: "t", start: v(0), end: v(100) }] }] });
      for (const room of ROOMS) {
        const laid = lay(resolved, room);
        assert.deepEqual(problems(laid, resolved), [], `${start || "no start"} to ${end || "no end"}, ${room}`);
      }
    }
  });

  test("points of two series at one place on a number or time axis stand apart", () => {
    for (const [kind, xs] of [["number", ["1", "2", "3"]], ["time", ["10:00", "10:30", "11:00"]]]) {
      const resolved = chart({
        x: { kind },
        series: [
          { id: "a", kind: "points", points: [{ x: xs[0], value: v(5) }, { x: xs[1], value: v(6) }, { x: xs[2], value: v(2) }] },
          { id: "b", kind: "points", points: [{ x: xs[0], value: v(5) }, { x: xs[1], value: v(1) }, { x: xs[2], value: v(2) }] },
          { id: "c", kind: "points", points: [{ x: xs[0], value: v(5) }, { x: xs[2], value: v(2) }] },
        ],
      });
      for (const room of ROOMS) assert.deepEqual(problems(lay(resolved, room), resolved), [], `${kind}, ${room}`);
    }
  });

  test("a series along slots keeps the slot just outside each end (R7)", () => {
    const laid = lay(chart({ x: { kind: "index" }, series: [{ id: "s", kind: "line", points: [1, 2, 3].map((n) => ({ value: v(n) })) }] }));
    const { before, after } = laid.parts.s.outside;
    const first = laid.parts["/chart/series/0/points#0"].box;
    const last = laid.parts["/chart/series/0/points#2"].box;
    assert.ok(before[0] + before[2] <= first[0] + 0.02);
    assert.ok(after[0] >= last[0] + last[2] - 0.02);
  });

  test("a line runs from dot to dot without touching one, and grows with its points", () => {
    const resolved = chart({ x: { kind: "index" }, series: [{ id: "s", kind: "line", points: [5, 1, 4].map((n) => ({ value: v(n) })) }] });
    const laid = lay(resolved);
    assert.equal(itemsOf(laid, "/chart/series/0/points#0", "line").length, 0);
    assert.equal(itemsOf(laid, "/chart/series/0/points#1", "line").length, 1);
    assert.deepEqual(problems(laid, resolved), []);
  });

  test("an empty value holds its slot and draws nothing", () => {
    const laid = lay(chart({ x: { kind: "index" }, series: [{ id: "s", kind: "points", points: [v(1), v(""), v(3)].map((value) => ({ value })) }] }));
    assert.deepEqual(laid.parts["/chart/series/0/points#1"].items.filter((i) => laid.items[i].t === "box"), []);
    assert.ok(laid.parts["/chart/series/0/points#1"].box);
  });

  test("a log scale ticks at powers of ten, written in full", () => {
    const laid = lay(chart({ x: { kind: "index" }, y: { scale: "log" }, series: [{ id: "s", kind: "points", points: [3, 300, 30000].map((n) => ({ value: v(n) })) }] }));
    const ticks = itemsOf(laid, "s", "text").filter((t) => t.align === "end").map((t) => t.text);
    assert.ok(ticks.length >= 2 && ticks.includes("1"));
    assert.ok(ticks.every((t) => /^10*$/.test(t)), ticks.join(" "));
  });

  test("spans that overlap stack in the order written; a span of one value is a dot; an endless end runs off the axis", () => {
    const resolved = chart({
      x: { kind: "number" },
      bands: [{ id: "b", label: "a band", ends: "half", spans: [
        { id: "one", start: v(1), end: v(4), label: "one" },
        { id: "two", start: v(2), end: v(5), label: "two" },
        { id: "three", start: v(6), end: v(6) },
        { id: "four", start: v(7), end: "{{∞}}" },
      ] }],
    });
    const laid = lay(resolved);
    assert.deepEqual(problems(laid, resolved), []);
    const lineOf = (key) => itemsOf(laid, key, "line")[0];
    assert.ok(lineOf("two").pts[0][1] > lineOf("one").pts[0][1], "the second overlapping span goes under the first");
    assert.equal(itemsOf(laid, "three", "box").length, 1);
    assert.equal(itemsOf(laid, "three", "line").length, 0);
    const dots = itemsOf(laid, "one", "box");
    assert.equal(dots.length, 2);
    assert.equal(dots[0].fill, "ink", "half: its start is held");
    assert.equal(dots[1].fill, undefined, "half: its end is not");
    assert.equal(lineOf("four").end, "arrow");
    assert.equal(itemsOf(laid, "four", "box").length, 1);
  });

  test("half-open spans laid end to end share a row; closed ones that touch still stack", () => {
    const parts = [
      { id: "a", start: v(0), end: v(75), label: "pause" },
      { id: "b", start: v(75), end: v(155), label: "context" },
      { id: "c", start: v(155), end: v(200), label: "read" },
    ];
    const rowOf = (laid, key) => itemsOf(laid, key, "line")[0].pts[0][1];
    for (const room of ROOMS) {
      const half = chart({ x: { kind: "number" }, bands: [{ id: "b", label: "a turn", ends: "half", spans: parts }] });
      const laid = lay(half, room);
      assert.deepEqual(problems(laid, half), [], room);
      assert.equal(rowOf(laid, "b"), rowOf(laid, "a"), `${room}: a span that starts where the last ended shares its row`);
      assert.equal(rowOf(laid, "c"), rowOf(laid, "a"), room);
      const closed = chart({ x: { kind: "number" }, bands: [{ id: "b", label: "a turn", spans: parts }] });
      const laidClosed = lay(closed, room);
      assert.notEqual(rowOf(laidClosed, "b"), rowOf(laidClosed, "a"), `${room}: closed spans that share an end meet`);
    }
    // Words that would meet still put the span on a row of its own.
    const crowded = chart({ x: { kind: "number" }, bands: [{ id: "b", ends: "half", spans: [
      { id: "a", start: v(0), end: v(10), label: "a long name for a short span" },
      { id: "b", start: v(10), end: v(20), label: "another long name" },
      { id: "z", start: v(500), end: v(500) },
    ] }] });
    const laid = lay(crowded);
    assert.notEqual(rowOf(laid, "b"), rowOf(laid, "a"));
  });

  test("a highlight on a stretch of the axis tints that stretch down the plot and every band", async () => {
    const { placeMarks } = await import("../../../src/engine/layout/marks.js");
    const body = (kind, x) => ({
      x: { kind },
      series: [{ id: "s", kind: "columns", points: [0, 1, 2, 3, 4].map((i) => ({ value: v(i + 1), ...(x ? { x: v(x[i]) } : {}) })) }],
      bands: [{ id: "b", spans: [{ id: "one", start: v(x ? x[1] : 1), end: v(x ? x[3] : 3) }] }],
    });
    for (const [kind, x, a, b] of [["number", [10, 20, 30, 40, 50], 20, 40], ["index", null, 1, 3]]) {
      const resolved = chart(body(kind, x));
      const laid = lay(resolved);
      assert.deepEqual(validate(IDS.laid, laid), []);
      const mark = { id: "bad", kind: "highlight", at: [`x=${a}..${b}`], targets: [[]], tone: "bad", hidden: false };
      const out = placeMarks(laid, [mark], { room: "lesson", resolved });
      assert.deepEqual(out.hidden, []);
      const [tint] = out.items;
      assert.equal(tint.fill, "bad");
      const middle = (key) => { const box = laid.parts[key].box; return box[0] + box[2] / 2; };
      // From the place of a to the place of b; on slots, their whole slots.
      assert.ok(tint.x <= middle("/chart/series/0/points#1") && tint.x + tint.w >= middle("/chart/series/0/points#3"), kind);
      assert.ok(tint.x > middle("/chart/series/0/points#0") && tint.x + tint.w < middle("/chart/series/0/points#4"), kind);
      const bandBox = laid.parts.b.box;
      assert.ok(tint.y <= laid.parts.s.box[1] && tint.y + tint.h >= bandBox[1] + bandBox[3] - 0.01, `${kind}: down the plot and the band`);
    }
  });

  test("a time axis puts times in their order, and names them as written", () => {
    const times = ["09:00", "09:30", "11:00"];
    const resolved = chart({ x: { kind: "time" }, series: [{ id: "s", kind: "points", points: times.map((x, j) => ({ x, value: v(j + 1) })) }] });
    const laid = lay(resolved);
    const xs = times.map((_, j) => laid.parts[`/chart/series/0/points#${j}`].box[0]);
    assert.ok(xs[0] < xs[1] && xs[1] < xs[2]);
    assert.ok((xs[2] - xs[1]) > (xs[1] - xs[0]), "places follow the times, not the order");
    const names = itemsOf(laid, "s", "text").map((t) => t.text);
    for (const t of times) assert.ok(names.includes(t), t);
  });

  test("bars lie across with their names beside them and their values at their ends", () => {
    const resolved = chart({ x: { kind: "category" }, series: [{ id: "s", kind: "bars", points: [["one", 2], ["two", 6]].map(([label, n]) => ({ label, value: v(n) })) }] });
    const laid = lay(resolved);
    assert.deepEqual(problems(laid, resolved), []);
    for (const j of [0, 1]) {
      const [name, value] = itemsOf(laid, `/chart/series/0/points#${j}`, "text");
      const bar = itemsOf(laid, `/chart/series/0/points#${j}`, "box")[0];
      assert.ok(name.x + name.w <= bar.x);
      assert.ok(value.x >= bar.x + bar.w);
    }
    const [a, b] = [0, 1].map((j) => itemsOf(laid, `/chart/series/0/points#${j}`, "box")[0]);
    assert.ok(Math.abs(b.w - 3 * a.w) < 0.05);
  });

  test("two named series get a legend; ticks never show an exponent or minus zero", () => {
    const resolved = chart({
      x: { kind: "index" },
      series: [
        { id: "a", kind: "line", label: "upper", points: [-0.5, 0.25, 1.5].map((n) => ({ value: v(n) })) },
        { id: "b", kind: "points", label: "lower", tone: "accent", points: [1, 0, -1].map((n) => ({ value: v(n) })) },
      ],
    });
    const laid = lay(resolved);
    assert.deepEqual(problems(laid, resolved), []);
    assert.ok(itemsOf(laid, "b", "text").some((t) => t.text === "lower"));
    const texts = laid.items.filter((t) => t.t === "text").map((t) => t.text);
    assert.ok(!texts.includes("-0") && texts.every((t) => !/\de/.test(t)));
  });

  test("at its limits in each room: laid out without a fault, its size reported", (t) => {
    for (const room of ROOMS) {
      const series = limitOf("series", room);
      const points = limitOf("points", room);
      const bands = limitOf("bands", room);
      const shapes = {
        [`${series} column series of ${points}`]: chart({ x: { kind: "index" }, series: Array.from({ length: series }, (_, s) => ({ id: word(s), kind: "columns", points: Array.from({ length: points }, (_, j) => ({ value: v((j * 7 + s) % 11) })) })) }),
        [`${series} line series of ${points}`]: chart({ x: { kind: "index" }, series: Array.from({ length: series }, (_, s) => ({ id: word(s), kind: "line", label: word(s), points: Array.from({ length: points }, (_, j) => ({ value: v((j * 7 + s * 3) % 11) })) })) }),
        [`bars of ${points}`]: chart({ x: { kind: "category" }, series: [{ id: "a", kind: "bars", points: Array.from({ length: points }, (_, j) => ({ label: word(j), value: v(j + 1) })) }] }),
        [`${bands} bands`]: chart({ x: { kind: "number" }, bands: Array.from({ length: bands }, (_, b) => ({ id: word(b), label: word(b), spans: Array.from({ length: 4 }, (_, k) => ({ start: v(k * 2 + b), end: v(k * 2 + b + 3), label: word(k) })) })) }),
      };
      for (const [name, resolved] of Object.entries(shapes)) {
        const laid = lay(resolved, room);
        assert.deepEqual(validate(IDS.laid, laid), [], name);
        assert.deepEqual(problems(laid, resolved), [], `${name} ${room}`);
        t.diagnostic(`chart, ${name}: ${fits(FIGURE, laid, room).line}`);
      }
    }
  });

  test("its sizes come from style.json", () => {
    const laid = lay(chart({ x: { kind: "index" }, series: [{ id: "s", kind: "columns", points: [{ value: v(1) }] }] }));
    assert.equal(itemsOf(laid, "/chart/series/0/points#0", "box")[0].w, STYLE.chart.column);
  });
});
