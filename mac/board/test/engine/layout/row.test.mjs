// Tests of src/engine/layout/row.js: strips of cells, linked or stacked.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { itemBounds } from "../../../src/engine/layout/frame.js";
import { check, intersects as overlaps } from "../../../src/engine/layout/check.js";
import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { IDS, validator } from "../validate.mjs";
import { ROOMS, layOut, limit, resolvedFor, resolvedOf, words } from "./written.mjs";

const { validate } = validator();
const cells = (n, size = 2) => Array.from({ length: n }, (_, i) => ({ text: words(size, i) }));
const row = (body, extra = {}) => ({ format: 1, id: "probe", form: "row", made: "writer", title: "a row", ...extra, row: body });
const boxOf = (laid, key) => laid.parts[key].box;
const cellKey = (i, j) => `/row/strips/${i}/cells#${j}`;

describe("layout/row", () => {
  test("every row fixture and example lays out valid and clean in every room", () => {
    for (const { name, resolved } of resolvedFor(["row"])) {
      for (const room of ROOMS) {
        const laid = layOut(resolved, room);
        assert.ok(!laid.refuse, `${name} ${room}`);
        assert.deepEqual(validate(IDS.laid, laid), [], `${name} ${room}`);
        assert.deepEqual(check(laid, [], room), [], `${name} ${room}`);
      }
    }
  });

  test("cells of a strip touch, read left to right, and share one width", () => {
    const laid = layOut(resolvedOf(row({ strips: [{ cells: [{ text: "a" }, { text: words(12) }, { text: "b" }] }] })), "lesson");
    const boxes = [0, 1, 2].map((j) => boxOf(laid, cellKey(0, j)));
    assert.equal(new Set(boxes.map((b) => b[2])).size, 1);
    for (let j = 1; j < 3; j += 1) assert.ok(Math.abs(boxes[j][0] - (boxes[j - 1][0] + boxes[j - 1][2])) < 0.01);
  });

  test("index puts each position under its cell, inside the cell's part", () => {
    const laid = layOut(resolvedOf(row({ index: true, strips: [{ cells: cells(4) }] })), "lesson");
    for (let j = 0; j < 4; j += 1) {
      const part = laid.parts[cellKey(0, j)];
      const label = part.items.map((i) => laid.items[i]).find((it) => it.t === "text" && it.text === String(j));
      assert.ok(label, `position ${j}`);
      const box = part.items.map((i) => laid.items[i]).find((it) => it.t === "box");
      assert.ok(label.y >= box.y + box.h);
    }
  });

  test("a linked strip has an arrow into each cell after the first, and with back one out of it too", () => {
    for (const back of [false, true]) {
      const laid = layOut(resolvedOf(row({ style: "linked", back, strips: [{ cells: cells(4) }] })), "lesson");
      const lines = laid.items.filter((it) => it.t === "line");
      assert.equal(lines.length, back ? 6 : 3);
      assert.ok(lines.every((l) => l.end === "arrow"));
      assert.ok(!laid.parts[cellKey(0, 0)].items.some((i) => laid.items[i].t === "line"), "the first cell has none");
    }
  });

  test("a stack stands up: its first cell is at the bottom", () => {
    const laid = layOut(resolvedOf(row({ style: "stack", strips: [{ cells: cells(3) }] })), "lesson");
    const ys = [0, 1, 2].map((j) => boxOf(laid, cellKey(0, j))[1]);
    assert.ok(ys[0] > ys[1] && ys[1] > ys[2]);
  });

  test("a written wrap starts a new line after that many cells", () => {
    const laid = layOut(resolvedOf(row({ index: true, strips: [{ wrap: 3, cells: cells(7) }] })), "lesson");
    const ys = [...new Set(Array.from({ length: 7 }, (_, j) => boxOf(laid, cellKey(0, j))[1]))];
    assert.equal(ys.length, 3);
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("a strip too wide for the room wraps, and every room's strip-cells limit fits its width", () => {
    for (const room of ROOMS) {
      for (const style of ["cells", "linked"]) {
        const n = limit("strip-cells", room);
        const laid = layOut(resolvedOf(row({ style, index: true, strips: [{ cells: cells(n, 3) }] })), room);
        const problems = check(laid, [], room);
        assert.deepEqual(problems.filter((p) => !(p.code === "too-big" && /taller/.test(p.hint))), [], `${room} ${style}`);
        assert.ok(laid.inner[2] <= limit("width", room) - 2 * STYLE.markRoom, `${room} ${style} stays inside the room with its band`);
      }
    }
  });

  test("a stack at the strip-cells limit is taller than the lesson and interview boards (a limit reported as too high)", () => {
    const tooTall = ROOMS.filter((room) => {
      const laid = layOut(resolvedOf(row({ style: "stack", strips: [{ cells: cells(limit("strip-cells", room)) }] })), room);
      return check(laid, [], room).some((p) => p.code === "too-big");
    });
    assert.deepEqual(tooTall, ["lesson", "interview"]);
  });

  test("strips stack down with their labels in one column", () => {
    const laid = layOut(resolvedOf(row({ strips: [{ id: "one", label: "upper", cells: cells(3) }, { id: "two", label: "a longer label", cells: cells(2) }] })), "lesson");
    assert.equal(boxOf(laid, cellKey(0, 0))[0], boxOf(laid, cellKey(1, 0))[0], "cells start level");
    assert.ok(boxOf(laid, cellKey(1, 0))[1] > boxOf(laid, cellKey(0, 0))[1]);
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("then is a caption under the strip, shown with its last cell, with no arrow and clear space before the next strip", () => {
    const resolved = resolvedOf(row({ strips: [{ id: "one", cells: cells(2), then: "after" }, { id: "two", cells: cells(2) }, { id: "three", cells: cells(2) }] }));
    const laid = layOut(resolved, "lesson");
    const then = laid.items.find((it) => it.t === "text" && it.text === "after");
    assert.equal(then.part, resolved.parts.filter((p) => p.parent === "one").at(-1).key);
    assert.ok(!laid.items.some((it) => it.t === "line"));
    const [first, next] = [boxOf(laid, cellKey(0, 0)), boxOf(laid, cellKey(1, 0))];
    const [second, third] = [boxOf(laid, cellKey(1, 0)), boxOf(laid, cellKey(2, 0))];
    // It starts where the cells do, close under its own strip, and the next strip stands further off than
    // strips with no caption between them.
    assert.equal(then.x, first[0]);
    assert.ok(then.y >= first[1] + first[3] && then.y - (first[1] + first[3]) <= STYLE.gap.label + 0.01);
    assert.ok(next[1] - (then.y + then.h) >= STYLE.gap.strips + 0.01);
    assert.ok(next[1] - (then.y + then.h) > third[1] - (second[1] + second[3]));
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("a long label or then wraps, so it never makes the row wider than its cells and the label width", () => {
    const long = words(120, 3);
    const laid = layOut(resolvedOf(row({ strips: [{ id: "one", label: long, cells: cells(3), then: long }, { id: "two", label: "b", cells: cells(3) }] })), "lesson");
    const texts = laid.items.filter((it) => it.t === "text" && it.part !== "/title");
    const label = texts.filter((it) => it.part === "one");
    assert.ok(label.length > 1 && label.every((it) => it.w <= STYLE.wrap.label));
    const cellsRight = boxOf(laid, cellKey(0, 2))[0] + boxOf(laid, cellKey(0, 2))[2];
    const thenLines = texts.filter((it) => it.part === cellKey(0, 2));
    assert.ok(thenLines.length > 1 && thenLines.every((it) => it.x + it.w <= Math.max(cellsRight, boxOf(laid, cellKey(0, 0))[0] + STYLE.wrap.note) + 0.01));
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("a then caption of a strip before an absent one draws no arrow (R4)", () => {
    const resolved = resolvedOf(row({ strips: [{ id: "one", cells: cells(2), then: "after" }, { id: "two", cells: cells(1) }] }));
    for (const part of resolved.parts) if (part.key === "two" || part.parent === "two") part.absent = true;
    resolved.figure.row.strips[1].cells[0].text = "";
    const laid = layOut(resolved, "lesson");
    assert.deepEqual(laid.parts.two.items, []);
    assert.ok(!laid.items.some((it) => it.t === "line"));
    assert.deepEqual(validate(IDS.laid, laid), []);
  });

  test("an absent cell holds its slot and draws nothing (R4)", () => {
    const resolved = resolvedOf(row({ strips: [{ cells: cells(3) }] }));
    resolved.parts.find((p) => p.key === cellKey(0, 1)).absent = true;
    resolved.figure.row.strips[0].cells[1].text = "";
    const laid = layOut(resolved, "lesson");
    assert.deepEqual(laid.parts[cellKey(0, 1)].items, []);
    const [a, b, c] = [0, 1, 2].map((j) => boxOf(laid, cellKey(0, j)));
    assert.ok(Math.abs(b[0] - (a[0] + a[2])) < 0.01 && Math.abs(c[0] - (b[0] + b[2])) < 0.01);
  });

  test("two states with different values give one layout, as wide as the wider", () => {
    const narrow = resolvedOf(row({ strips: [{ cells: [{ text: "a" }, { text: "b" }] }] }));
    const wide = structuredClone(narrow);
    wide.figure.row.strips[0].cells[1].text = words(14);
    const both = layOut([narrow, wide], "lesson");
    const alone = layOut(wide, "lesson");
    assert.deepEqual(validate(IDS.laid, both), []);
    assert.equal(boxOf(both, cellKey(0, 1))[2], boxOf(alone, cellKey(0, 1))[2]);
    assert.ok(boxOf(both, cellKey(0, 1))[2] > boxOf(layOut(narrow, "lesson"), cellKey(0, 1))[2]);
    const texts = Object.values(both.texts);
    assert.ok(texts.some((t) => t[0] === "b" && t[1] === words(14)));
  });

  test("the slots just outside a strip are kept when a mark's place comes from a value (R7)", () => {
    const resolved = resolvedOf(row({ strips: [{ id: "list", cells: cells(3) }] }));
    const without = layOut(resolved, "lesson");
    assert.equal(without.parts.list.outside, undefined);
    resolved.marks = [{ id: "here", kind: "pointer", at: ["list.{{in.k}}"], targets: [[cellKey(0, 0)]], words: "here", hidden: false }];
    const laid = layOut(resolved, "lesson");
    const { before, after } = laid.parts.list.outside;
    const first = boxOf(laid, cellKey(0, 0));
    const last = boxOf(laid, cellKey(0, 2));
    assert.ok(before[0] + before[2] <= first[0] + 0.01 && after[0] >= last[0] + last[2] - 0.01);
    for (const item of laid.items) assert.ok(![before, after].some((slot) => overlaps(itemBounds(item), slot)), "nothing drawn in a slot");
  });

  test("the reading page keeps the slots only when a mark stands in one, so no empty room sits between a label and its cells", () => {
    const resolved = resolvedOf(row({ strips: [{ id: "list", label: "coins", cells: cells(3) }] }));
    resolved.marks = [{ id: "here", kind: "pointer", at: ["list.{{in.k}}"], targets: [[cellKey(0, 0)]], words: "here", hidden: false }];
    const inside = layOut(resolved, "page");
    assert.equal(inside.parts.list.outside, undefined);
    assert.ok(boxOf(inside, cellKey(0, 0))[0] < boxOf(layOut(resolved, "lesson"), cellKey(0, 0))[0], "the cells start nearer their label");
    resolved.marks = [{ id: "here", kind: "pointer", at: ["list.{{in.k}}"], targets: [["list@before"]], words: "here", hidden: false }];
    assert.ok(layOut(resolved, "page").parts.list.outside, "a pointer that stands outside keeps its slot");
  });
});
