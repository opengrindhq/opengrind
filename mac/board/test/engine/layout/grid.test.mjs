// Tests of src/engine/layout/grid.js: a matrix or a table.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { check } from "../../../src/engine/layout/check.js";
import { toneByValue } from "../../../src/engine/layout/grid.js";
import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { IDS, validator } from "../validate.mjs";
import { ROOMS, layOut, limit, planOf, resolvedFor, resolvedOf, words, gate } from "./written.mjs";

const { validate } = validator();
const grid = (body, extra = {}) => ({ format: 1, id: "probe", form: "grid", made: "writer", title: "a grid", ...extra, grid: body });
const square = (rows, cols, size = 2) => Array.from({ length: rows }, (_, i) => Array.from({ length: cols }, (_, j) => words(size, i + j)));
const cell = (laid, i, j) => laid.parts[`/grid/cells/${i}#${j}`];
const own = (laid, part, t) => part.items.map((i) => laid.items[i]).filter((it) => it.t === t);

describe("layout/grid", () => {
  test("every grid fixture and example lays out valid and clean in every room", () => {
    for (const { name, resolved } of resolvedFor(["grid"])) {
      for (const room of ROOMS) {
        const laid = layOut(resolved, room);
        assert.ok(!laid.refuse, `${name} ${room}`);
        assert.deepEqual(validate(IDS.laid, laid), [], `${name} ${room}`);
        assert.deepEqual(gate(check(laid, [], room), name, room), [], `${name} ${room}`);
      }
    }
  });

  test("cells touch in rows and columns; a column is as wide as its widest text", () => {
    const cells = square(3, 3);
    cells[1][2] = words(15);
    const laid = layOut(resolvedOf(grid({ cells })), "lesson");
    for (let i = 0; i < 3; i += 1) {
      for (let j = 1; j < 3; j += 1) {
        const [a, b] = [cell(laid, i, j - 1).box, cell(laid, i, j).box];
        assert.ok(Math.abs(b[0] - (a[0] + a[2])) < 0.01 && a[1] === b[1]);
      }
    }
    assert.ok(cell(laid, 0, 2).box[2] > cell(laid, 0, 1).box[2]);
    assert.equal(cell(laid, 0, 2).box[2], cell(laid, 2, 2).box[2]);
  });

  test("a long text wraps at its column's width, a note's at most, and only its row grows", () => {
    const long = words(140, 1);
    const laid = layOut(resolvedOf(grid({ style: "table", columns: ["one", "two"], cells: [[words(4), long], [words(4), words(6)]] })), "lesson");
    const box = cell(laid, 0, 1).box;
    assert.ok(box[2] <= STYLE.wrap.note + 2 * STYLE.pad.cell[0] + 0.01);
    const lines = own(laid, cell(laid, 0, 1), "text");
    assert.ok(lines.length > 1);
    for (const t of lines) assert.ok(t.x >= box[0] && t.x + t.w <= box[0] + box[2] + 0.01 && t.y >= box[1] && t.y + t.h <= box[1] + box[3] + 0.01);
    assert.ok(cell(laid, 0, 0).box[3] === box[3] && cell(laid, 1, 1).box[3] < box[3], "the row grows, the next does not");
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("a table wider than the room narrows its widest columns until it fits, never below a word", () => {
    const sentence = (i) => words(200, i);
    const laid = layOut(resolvedOf(grid({ style: "table", columns: ["a", "b", "c", "d"], cells: [[sentence(0), sentence(1), sentence(2), sentence(3)]] })), "interview");
    assert.deepEqual(check(laid, [], "interview").filter((p) => /wider/.test(p.hint)), []);
    assert.deepEqual(validate(IDS.laid, laid), []);
  });

  test("a matrix centres its cells; a table starts at the leading edge unless align says otherwise", () => {
    const cells = [[words(1), words(9)]];
    const matrix = layOut(resolvedOf(grid({ style: "matrix", cells: [...cells, [words(9), words(1)]] })), "lesson");
    assert.equal(own(matrix, cell(matrix, 0, 0), "text")[0].align, "center");
    const table = layOut(resolvedOf(grid({ style: "table", columns: ["one", "two"], cells: [...cells, [words(9), words(1)]] })), "lesson");
    const [t0] = own(table, cell(table, 0, 0), "text");
    assert.equal(t0.align, "start");
    assert.equal(t0.x, cell(table, 0, 0).box[0] + STYLE.pad.cell[0]);
    const aligned = layOut(resolvedOf(grid({ style: "table", align: ["start", "end"], columns: ["one", "two"], cells: [...cells, [words(9), words(1)]] })), "lesson");
    const [t1] = own(aligned, cell(aligned, 1, 1), "text");
    const box = cell(aligned, 1, 1).box;
    assert.ok(Math.abs(t1.x + t1.w - (box[0] + box[2] - STYLE.pad.cell[0])) < 0.01, "the last align word serves the columns after it, and end is flush right");
  });

  test("a table's headings are a band of boxes over the cells; row headings sit to the left", () => {
    const laid = layOut(resolvedOf(grid({ style: "table", lead: "corner", columns: ["one", "two"], rows: ["first", "second"], cells: square(2, 2) })), "lesson");
    const head = laid.parts["/grid/columns#0"];
    assert.equal(own(laid, head, "box")[0].fill, "wash");
    assert.ok(head.box[1] + head.box[3] <= cell(laid, 0, 0).box[1] + 0.01);
    const rowHead = laid.parts["/grid/rows#1"];
    assert.ok(rowHead.box[0] + rowHead.box[2] <= cell(laid, 1, 0).box[0] + 0.01);
    assert.ok(laid.items.some((it) => it.t === "text" && it.text === "corner"));
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("index numbers rows on the left and columns on top, outside every cell", () => {
    const laid = layOut(resolvedOf(grid({ index: true, cells: square(3, 4) })), "lesson");
    const numbers = laid.items.filter((it) => it.t === "text" && it.color === "muted");
    assert.equal(numbers.length, 3 + 4);
    assert.deepEqual(check(laid, [], "lesson"), []);
  });

  test("a missing value draws an empty cell", () => {
    const laid = layOut(resolvedOf(grid({ cells: [["a", null], ["b", "c"]] })), "lesson");
    assert.equal(own(laid, cell(laid, 0, 1), "box").length, 1);
    assert.equal(own(laid, cell(laid, 0, 1), "text").length, 0);
  });

  test("tones by value colour the cells that hold (figure.json tone.byValue)", () => {
    const tones = [{ is: "x", tone: "accent" }, { is: "5", by: "gt", tone: "good" }];
    assert.equal(toneByValue(tones, "x"), "accent");
    assert.equal(toneByValue(tones, "7"), "good");
    assert.equal(toneByValue(tones, "3"), undefined);
    assert.equal(toneByValue(tones, "y"), undefined);
    const laid = layOut(resolvedOf(grid({ tones, cells: [["x", "7"], ["3", "y"]] })), "lesson");
    assert.equal(own(laid, cell(laid, 0, 0), "box")[0].fill, "accent");
    assert.equal(own(laid, cell(laid, 0, 1), "box")[0].fill, "good");
    assert.equal(own(laid, cell(laid, 1, 0), "box")[0].fill, undefined);
  });

  test("a group with each reveals a row at a time, its cells with it", () => {
    const resolved = resolvedOf(grid({ cells: square(3, 2) }, { reveal: [{ id: "rows", each: true }] }));
    const laid = layOut(resolved, "lesson");
    assert.equal(laid.reveal.length, planOf(resolved).length);
    const rows = laid.reveal.filter((step) => step.some((i) => laid.items[i].part.startsWith("/grid/cells/")));
    assert.equal(rows.length, 3);
    for (const step of rows) assert.equal(step.filter((i) => laid.items[i].t === "box").length, 2);
  });

  test("two states with different values give one layout, as wide as the wider", () => {
    const narrow = resolvedOf(grid({ cells: [["a", "b"]] }));
    const wide = structuredClone(narrow);
    wide.figure.grid.cells[0][1] = words(12);
    const both = layOut([narrow, wide], "lesson");
    assert.deepEqual(validate(IDS.laid, both), []);
    assert.equal(cell(both, 0, 1).box[2], cell(layOut(wide, "lesson"), 0, 1).box[2]);
    assert.ok(Object.values(both.texts).some((t) => t[0] === "b" && t[1] === words(12)));
  });

  test("every room's grid-cells limit lays out, in a shape the room's width holds", () => {
    for (const room of ROOMS) {
      const n = limit("grid-cells", room);
      // Whole rows only, as the format asks: as many as the limit holds.
      const resolved = (cols) => resolvedOf(grid({ index: true, cells: square(Math.floor(n / cols), cols) }));
      // The most columns the width holds, found by laying out.
      let cols = 1;
      while (cols < 64 && !check(layOut(resolved(cols + 1), room), [], room).some((p) => /wider/.test(p.hint))) cols += 1;
      const laid = layOut(resolved(cols), room);
      assert.deepEqual(check(laid, [], room), [], `${room}: ${n} cells in ${cols} columns`);
      assert.ok(cols >= Math.sqrt(n) / 2, `${room}: at least a squarish grid fits (${cols} columns)`);
    }
  });
});
