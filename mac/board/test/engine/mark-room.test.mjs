// Marks on a small figure, on the real layout and mark placer: a mark taken off to make room is said, leaders stay short
// and cross no other mark's line, and an arrow between neighbouring cells is long and high enough to read.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { createBoard } from "../../src/engine/board.js";
import { check } from "../../src/engine/layout/check.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { figure as FIGURE } from "../../src/engine/formats.js";
import STYLE from "../../src/engine/layout/style.json" with { type: "json" };
import { defectsOf } from "../tools/defects.mjs";
import { fakeHost } from "./board-fakes.mjs";

let seq = 0;
const cue = (verb, args) => ({ verb, text: `${verb} ${JSON.stringify(args)}`, args });
const row = (name, values) => cue("put", { sets: [{ name, rows: [values.map((t) => ({ k: "n", t: String(t) }))] }] });

function opened() {
  const host = fakeHost();
  const board = createBoard({ layout, placeMarks, check, host });
  board.open({ room: "lesson", facts: {}, figures: [], values: {} });
  const apply = (...cues) => board.apply({ text: "[BOARD …]", cues }, ++seq).results;
  return { host, apply };
}

/** A mark's lines and its words' box, by mark id. */
function marksOf(markItems) {
  const out = new Map();
  for (const item of markItems) {
    const id = item.part.slice("mark:".length);
    if (!out.has(id)) out.set(id, { lines: [], words: [] });
    if (item.t === "line") out.get(id).lines.push(item.pts);
    if (item.t === "text") out.get(id).words.push([item.x, item.y, item.w, item.h]);
  }
  return out;
}

describe("marks on a small figure", () => {
  test("a mark taken off when its kind is full is said in the cue's answer", () => {
    const { apply } = opened();
    apply(row("stones", [0, 1, 3, 4, 6, 9]));
    const keeps = FIGURE.marks.callout.keeps;
    const results = ["one", "two", "three"].map((w, i) => apply(cue("callout", { where: `stones:${i * 2}`, words: w }))[0]);
    assert.ok(results.every((r) => r.ok), JSON.stringify(results));
    assert.doesNotMatch(results[keeps - 1].did, /took off/);
    assert.match(results[keeps].did, new RegExp(`took off callout-1: a figure keeps ${keeps} callouts`));
  });

  test("leaders stay short and no mark's line crosses another's, or the mark is refused", () => {
    const { host, apply } = opened();
    apply(row("stones", [0, 1, 3, 4, 6, 9]));
    const cues = [
      cue("arrow", { from: "stones:1", to: "stones:2", words: "jump of 2" }),
      cue("callout", { where: "stones:2", words: "same stone, same last jump" }),
      cue("callout", { where: "stones:2", words: "jumps that land here" }),
      cue("callout", { where: "stones:0", words: "start: last jump 0" }),
      cue("arrow", { from: "stones:0", to: "stones:5" }),
      cue("callout", { where: "stones:3", words: "set is at most about n" }),
    ];
    for (const c of cues) {
      const [result] = apply(c);
      assert.ok(result.ok || result.code === "too-big", JSON.stringify(result));
      const { laid, markItems } = host.written.get("stones");
      const found = defectsOf(laid, markItems).found.filter((f) => f.kind === "marks-cross");
      assert.deepEqual(found, [], c.text);
      for (const [id, { lines }] of marksOf(markItems)) {
        if (!id.startsWith("callout")) continue;
        const [[a, b]] = lines;
        assert.ok(Math.hypot(b[0] - a[0], b[1] - a[1]) <= 2 * STYLE.markRoom, `${id}'s leader is short`);
      }
    }
  });

  test("an arrow between neighbouring cells leaves from their middles, and its words clear its head", () => {
    const { host, apply } = opened();
    apply(row("stones", [0, 1, 3, 4, 6, 9]));
    assert.ok(apply(cue("arrow", { from: "stones:1", to: "stones:2", words: "jump of 2" }))[0].ok);
    const { laid, markItems } = host.written.get("stones");
    const cells = Object.entries(laid.parts).filter(([k]) => /cells#[12]$/.test(k)).map(([, p]) => p.box);
    const { lines, words } = marksOf(markItems).get("arrow-1");
    const pts = lines[0];
    const [start, end] = [pts[0], pts.at(-1)];
    assert.equal(Math.round(start[0]), Math.round(cells[0][0] + cells[0][2] / 2), "from the first cell's middle");
    assert.equal(Math.round(end[0]), Math.round(cells[1][0] + cells[1][2] / 2), "to the second cell's middle");
    const last = pts.at(-2);
    assert.ok(Math.hypot(end[0] - last[0], end[1] - last[1]) >= STYLE.line.arrow, "the run into the box is one piece an arrowhead long, so the head is drawn whole");
    const headBack = end[1] - STYLE.line.arrow;
    const bottom = Math.max(...words.map((w) => w[1] + w[3]));
    assert.ok(headBack - bottom >= STYLE.gap.label, `the words stand ${headBack - bottom} px over the head's back`);
  });

  test("a callout or pointer at the whole figure is one mark at its bounds, and a refusal for room names what is full", () => {
    const { host, apply } = opened();
    apply(row("stones", [0, 1, 3]));
    for (const at of ["stones:all", "stones:stones"]) {
      const [got] = apply(cue("callout", { where: at, words: "the whole row" }));
      assert.ok(got.ok, JSON.stringify(got));
    }
    const { markItems } = host.written.get("stones");
    const marks = marksOf(markItems);
    assert.deepEqual([...marks.keys()], ["callout-1", "callout-2"]);
    for (const [, { lines }] of marks) assert.equal(lines.length, 1, "one line, to the figure, not one for each part");
    // Two callouts fill the kind; pointers crowd the room round one cell until one is refused, and the hint says by what.
    let refused = null;
    for (const words of ["one", "two", "three", "four", "five", "six"]) {
      const [got] = apply(cue("pointer", { where: "stones:0", words }));
      if (!got.ok) {
        refused = got;
        break;
      }
    }
    if (refused) assert.match(refused.hint, /holds|band|parts round it/, refused.hint);
  });

  test("a pointer at a cell with neighbours all round ends inside that cell, never on the next row", () => {
    const { host, apply } = opened();
    const value = (t) => ({ k: "n", t: String(t) });
    apply(cue("put", { sets: [{ name: "pay", rows: [[1, 100, 7], [2, 200, 8], [3, 200, 9], [4, 300, 1]].map((r) => r.map(value)) }] }));
    for (const at of ["0/2", "0/1", "1/1", "3/0"]) {
      const [got] = apply(cue("pointer", { where: `pay:${at}`, words: "alone" }));
      assert.ok(got.ok, JSON.stringify(got));
      const { laid, markItems } = host.written.get("pay");
      const line = markItems.find((i) => i.t === "line" && i.part === "mark:alone");
      const [x, y] = line.pts.at(-1);
      const [bx, by, bw, bh] = line.aim;
      assert.ok(x > bx && x < bx + bw && y > by && y < by + bh || !Object.values(laid.parts).some((p) => p.box !== line.aim && x > p.box[0] && x < p.box[0] + p.box[2] && y > p.box[1] && y < p.box[1] + p.box[3] && p.box[2] * p.box[3] < bw * bh * 4), `${at}: the tip ${x},${y} is in its cell ${line.aim} or on nothing`);
      assert.equal(defectsOf(laid, markItems).counts["tip-off-target"], 0, at);
    }
  });

  test("a straight arrow, the fallback of one with no room, runs between the nearest sides of its ends", () => {
    // A placer that finds no room for any curved arrow, the real one for everything else.
    const bent = (m) => m.kind === "arrow" && !m.straight;
    const placer = (laid, marks, ctx) => {
      const out = placeMarks(laid, marks.filter((m) => !bent(m)), ctx);
      return { ...out, refused: [...(out.refused ?? []), ...marks.filter(bent).map((m) => ({ id: m.id, code: "too-big", hint: "no room" }))] };
    };
    const host = fakeHost();
    const board = createBoard({ layout, placeMarks: placer, check, host });
    board.open({ room: "lesson", facts: {}, figures: [], values: {} });
    board.apply({ text: "[BOARD …]", cues: [row("stones", [0, 1, 3, 4, 6, 9])] }, ++seq);
    const [r] = board.apply({ text: "[BOARD …]", cues: [cue("arrow", { from: "stones:0", to: "stones:4", words: "goes there" })] }, ++seq).results;
    assert.ok(r.ok, JSON.stringify(r));
    assert.deepEqual(r.effects[0], { kind: "fallback", figure: "stones", id: "arrow-1", became: "line", reason: "too-big" });
    const mine = marksOf(host.written.get("stones").markItems).get("arrow-1");
    assert.equal(mine.lines.length, 1);
    assert.equal(mine.lines[0].length, 2, "a straight line");
    const parts = host.written.get("stones").laid.parts;
    const ends = mine.lines[0];
    const keys = Object.keys(parts).filter((k) => /cells#0$|cells#4$/.test(k));
    assert.equal(keys.length, 2, Object.keys(parts).join(" "));
    const near = (p, box) => p[0] >= box[0] - 1 && p[0] <= box[0] + box[2] + 1 && p[1] >= box[1] - 1 && p[1] <= box[1] + box[3] + 1;
    assert.ok(near(ends[0], parts[keys[0]].box) && near(ends[1], parts[keys[1]].box), JSON.stringify({ ends, a: parts[keys[0]].box, b: parts[keys[1]].box }));
  });
});
