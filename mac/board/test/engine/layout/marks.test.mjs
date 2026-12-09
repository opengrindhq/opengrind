// Tests of src/engine/layout/marks.js: marks in the band and free space, never moving a part (R18).

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { figure as FIGURE } from "../../../src/engine/formats.js";
import { itemBounds } from "../../../src/engine/layout/frame.js";
import { check, intersects } from "../../../src/engine/layout/check.js";
import { placeMarks } from "../../../src/engine/layout/marks.js";
import { IDS, validator } from "../validate.mjs";
import { ROOMS, layOut, limit, markOn, resolvedFor, resolvedOf, words, gate } from "./written.mjs";

const { validate } = validator();
const KINDS = FIGURE.closed.mark;

/** A row of n cells, laid out in `room`: the figure marks are most often set on. */
function strip(n, room, extra = {}) {
  const resolved = resolvedOf({ format: 1, id: "probe", form: "row", made: "writer", title: "a row", row: { index: true, strips: [{ id: "list", cells: Array.from({ length: n }, (_, i) => ({ text: words(2, i) })) }] }, ...extra });
  return { resolved, laid: layOut(resolved, room) };
}
const key = (j) => `/row/strips/0/cells#${j}`;

/** `count` marks of `kind`, spread along n cells, with short words. */
function spread(kind, count, n) {
  const rule = FIGURE.marks[kind];
  return Array.from({ length: count }, (_, i) => {
    const at = Math.floor((i * n) / count);
    return markOn(`${kind}-${i}`, kind, [key(at)], { to: rule.to ? [key(Math.min(n - 1, at + 1))] : undefined, words: rule.text ? words(Math.min(6, rule.text), i) : undefined });
  });
}

/** Every item placed is a valid Laid item. */
function validItems(items) {
  const laid = { id: "x", width: 0, height: 0, inner: [0, 0, 0, 0], items, parts: {}, reveal: [] };
  return validate(IDS.laid, laid);
}

describe("layout/marks", () => {
  test("each kind filled up to its keeps on one cached Laid: all placed, no part moved, check clean", () => {
    for (const room of ROOMS) {
      const n = 12;
      const { laid } = strip(n, room);
      const before = structuredClone(laid);
      for (const kind of KINDS) {
        const marks = spread(kind, FIGURE.marks[kind].keeps, n);
        const out = placeMarks(laid, marks, { room });
        assert.deepEqual(out.refused, [], `${room} ${kind}`);
        assert.deepEqual(out.hidden, []);
        assert.deepEqual(validItems(out.items), []);
        assert.deepEqual(check(laid, out.items, room), [], `${room} ${kind}`);
        assert.ok(out.items.every((it) => it.role === "mark" && it.part.startsWith("mark:")));
      }
      assert.deepEqual(laid, before, "placing marks changes nothing of the Laid");
    }
  });

  test("a room's marks limit of mixed kinds fits one figure", () => {
    for (const room of ROOMS) {
      const n = 12;
      const { laid } = strip(n, room);
      const total = limit("marks", room);
      const marks = [];
      for (let i = 0; marks.length < total; i += 1) {
        const kind = KINDS[i % KINDS.length];
        const made = marks.filter((m) => m.kind === kind).length;
        if (made < FIGURE.marks[kind].keeps) marks.push(spread(kind, FIGURE.marks[kind].keeps, n)[made]);
      }
      const out = placeMarks(laid, marks, { room });
      assert.deepEqual(out.refused, [], room);
      assert.deepEqual(check(laid, out.items, room), [], room);
    }
  });

  test("one more that does not fit is refused too-big, and the rest stay placed", () => {
    const { laid } = strip(1, "lesson");
    const wide = "W".repeat(FIGURE.marks.pointer.text);
    const marks = [markOn("fits", "pointer", [key(0)], { words: "a" }), markOn("too-wide", "pointer", [key(0)], { words: wide })];
    const out = placeMarks(laid, marks, { room: "lesson" });
    assert.deepEqual(out.refused.map((r) => [r.id, r.code]), [["too-wide", "too-big"]]);
    assert.ok(out.items.some((it) => it.part === "mark:fits"));
    assert.ok(!out.items.some((it) => it.part === "mark:too-wide"));
    assert.ok(typeof out.refused[0].hint === "string" && out.refused[0].hint.length > 0);
  });

  test("words and lines of a mark sit on no part; a later mark on the same target is never nearer", () => {
    const { laid } = strip(6, "lesson");
    const marks = [markOn("near", "callout", [key(2)], { words: "one" }), markOn("far", "callout", [key(2)], { words: "two" })];
    const out = placeMarks(laid, marks, { room: "lesson" });
    const figure = laid.items.filter((it) => it.t !== "line").map(itemBounds);
    for (const it of out.items.filter((x) => x.t === "text")) assert.ok(!figure.some((r) => intersects(itemBounds(it), r)));
    const target = laid.parts[key(2)].box;
    const distance = (id) => {
      const [x, y, w, h] = itemBounds(out.items.find((it) => it.part === `mark:${id}` && it.t === "text"));
      return Math.hypot(x + w / 2 - (target[0] + target[2] / 2), y + h / 2 - (target[1] + target[3] / 2));
    };
    assert.ok(distance("far") >= distance("near") - 0.01);
  });

  test("pointers on one cell are one arrow whose words name each of them, at any room and any cell width", () => {
    for (const room of ROOMS) for (const n of [1, 2, 12]) for (const at of [0, n - 1]) {
      const { laid } = strip(n, room);
      for (const names of [["left", "right"], ["i", "left", "right"], ["i", "j", "k", "left", "right"]]) {
        const marks = names.map((w, i) => markOn(`step-${w}`, "pointer", [key(at)], { words: w }));
        const out = placeMarks(laid, marks, { room });
        const where = `${room} ${n} cells, at ${at}, ${names.join(" ")}`;
        assert.deepEqual(out.refused, [], where);
        assert.deepEqual(out.hidden, [], where);
        assert.deepEqual(check(laid, out.items, room), [], where);
        assert.equal(out.items.filter((it) => it.t === "line").length, 1, `${where}: one arrow`);
        assert.deepEqual([...new Set(out.items.map((it) => it.part))], ["mark:step-" + names[0]], where);
        const said = out.items.filter((it) => it.t === "text").map((it) => it.text).join(" ").replace(/,/g, "");
        assert.equal(said, names.join(" "), `${where}: every name is said, in the order set`);
      }
    }
  });

  test("pointers on different cells keep an arrow each, and a repeated word is said once", () => {
    const { laid } = strip(6, "lesson");
    const apart = placeMarks(laid, [markOn("a", "pointer", [key(1)], { words: "i" }), markOn("b", "pointer", [key(2)], { words: "j" })], { room: "lesson" });
    assert.equal(apart.items.filter((it) => it.t === "line").length, 2);
    const twice = placeMarks(laid, [markOn("a", "pointer", [key(1)], { words: "i" }), markOn("b", "pointer", [key(1)], { words: "i" })], { room: "lesson" });
    assert.equal(twice.items.filter((it) => it.t === "text").map((it) => it.text).join(" "), "i");
  });

  test("two callouts on one cell stand apart; they hold different notes and are not joined", () => {
    const { laid } = strip(6, "lesson");
    const out = placeMarks(laid, [markOn("a", "callout", [key(2)], { words: "first note" }), markOn("b", "callout", [key(2)], { words: "second note" })], { room: "lesson" });
    assert.deepEqual(out.refused, []);
    assert.equal(new Set(out.items.map((it) => it.part)).size, 2);
  });

  test("a pointer is an arrow to its target; a callout's line has no head", () => {
    const { laid } = strip(4, "lesson");
    const out = placeMarks(laid, [markOn("p", "pointer", [key(1)], { words: "here" }), markOn("c", "callout", [key(3)], { words: words(30) })], { room: "lesson" });
    const line = (id) => out.items.find((it) => it.part === `mark:${id}` && it.t === "line");
    assert.equal(line("p").end, "arrow");
    assert.equal(line("c").end, null);
    const tip = line("p").pts.at(-1);
    const box = laid.parts[key(1)].box;
    assert.ok(tip[0] >= box[0] && tip[0] <= box[0] + box[2], "the arrow ends at its target");
  });

  test("a highlight tints and a cross strikes the target's own box", () => {
    const { laid } = strip(4, "lesson");
    const out = placeMarks(laid, [markOn("h", "highlight", [key(0), key(2)], { tone: "good" }), markOn("x", "cross", [key(1)])], { room: "lesson" });
    const tints = out.items.filter((it) => it.part === "mark:h");
    assert.equal(tints.length, 2);
    assert.ok(tints.every((t) => t.t === "box" && t.fill === "good"));
    const cellBox = laid.items.find((it) => it.t === "box" && it.part === key(0));
    assert.deepEqual([tints[0].x, tints[0].y, tints[0].w, tints[0].h], [cellBox.x, cellBox.y, cellBox.w, cellBox.h]);
    assert.equal(out.items.filter((it) => it.part === "mark:x" && it.t === "line").length, 2);
  });

  test("a bracket braces from at to to, and an arrow curves between them, with their words", () => {
    const { laid } = strip(6, "lesson");
    const out = placeMarks(laid, [markOn("b", "bracket", [key(1)], { to: [key(3)], words: "these" }), markOn("a", "arrow", [key(0)], { to: [key(5)], words: "moves" })], { room: "lesson" });
    assert.deepEqual(out.refused, []);
    const brace = out.items.find((it) => it.part === "mark:b" && it.t === "line");
    const [bx, , bw] = itemBounds(brace);
    const [from, to] = [laid.parts[key(1)].box, laid.parts[key(3)].box];
    assert.ok(Math.abs(bx - from[0]) < 0.01 && Math.abs(bx + bw - (to[0] + to[2])) < 0.01, "it spans from at to to");
    const arrow = out.items.find((it) => it.part === "mark:a" && it.t === "line");
    assert.equal(arrow.curved, true);
    assert.equal(arrow.end, "arrow");
    assert.ok(out.items.some((it) => it.part === "mark:b" && it.text === "these"));
    assert.ok(out.items.some((it) => it.part === "mark:a" && it.text === "moves"));
    assert.deepEqual(check(laid, out.items, "lesson"), []);
  });

  test("arrows set together share no end, are listed in the order set, and each one's words sit by its own bend", () => {
    const { laid } = strip(5, "lesson");
    const pairs = [[1, 0], [2, 4], [3, 2], [4, 0]];
    const out = placeMarks(laid, pairs.map(([a, b], i) => markOn(`r${i}`, "arrow", [key(a)], { to: [key(b)], words: "random" })), { room: "lesson" });
    assert.deepEqual(out.refused, []);
    const lines = out.items.filter((it) => it.t === "line");
    assert.deepEqual(lines.map((l) => l.part), pairs.map((_, i) => `mark:r${i}`));
    const ends = lines.flatMap((l) => [l.pts[0], l.pts.at(-1)]);
    for (let i = 0; i < ends.length; i += 1) {
      for (let j = i + 1; j < ends.length; j += 1) assert.ok(Math.hypot(ends[i][0] - ends[j][0], ends[i][1] - ends[j][1]) >= 8 - 1e-6, `ends ${i} and ${j} meet`);
    }
    for (const l of lines) {
      const [mx, my] = l.pts[1];
      const [x, y, w, h] = itemBounds(out.items.find((it) => it.t === "text" && it.part === l.part));
      const far = Math.hypot(Math.max(x - mx, 0, mx - x - w), Math.max(y - my, 0, my - y - h));
      assert.ok(far <= 4 * 8, `${l.part}'s words are ${far} px from its bend`);
    }
    assert.deepEqual(check(laid, out.items, "lesson"), []);
  });

  test("a mark set hidden, or on a part that isn't there, is hidden", () => {
    const { laid } = strip(3, "lesson");
    const hidden = { ...markOn("h", "pointer", [key(0)], { words: "x" }), hidden: true };
    const gone = markOn("g", "highlight", ["no-such-part"]);
    const out = placeMarks(laid, [hidden, gone], { room: "lesson" });
    assert.deepEqual(out.hidden, ["h", "g"]);
    assert.deepEqual(out.items, []);
  });

  test("the slot just outside a list, named <list pointer>@before or @after, takes the marks resolve leaves shown (R7)", () => {
    for (const keep of [true, false]) {
      // With a place from a value the strip keeps its slots; without, the slot is one step past the end.
      const resolved = resolvedOf({ format: 1, id: "probe", form: "row", made: "writer", row: { strips: [{ id: "list", cells: [{ text: "a" }, { text: "b" }] }] } });
      if (keep) resolved.marks = [{ ...markOn("seed", "pointer", [key(0)], { words: "x" }), at: ["list.{{in.k}}"] }];
      const laid = layOut(resolved, "lesson");
      const list = "/row/strips/0/cells";
      const tint = { ...markOn("tint", "highlight", [`${list}@after`]), hidden: true };
      const out = placeMarks(laid, [markOn("past", "pointer", [`${list}@after`], { words: "end" }), markOn("before", "pointer", [`${list}@before`], { words: "start" }), tint], { room: "lesson", resolved });
      assert.deepEqual(out.refused, [], `keep ${keep}`);
      assert.deepEqual(out.hidden, ["tint"]);
      const tip = (id) => out.items.find((it) => it.part === `mark:${id}` && it.t === "line").pts.at(-1);
      assert.ok(tip("past")[0] > laid.parts[key(1)].box[0] + laid.parts[key(1)].box[2], "past the last");
      assert.ok(tip("before")[0] < laid.parts[key(0)].box[0], "before the first");
    }
  });

  test("a pointer at a table's cell ends well inside it, and its shaft crosses no other cell when a side is free of them", async () => {
    const { defectsOf } = await import("../../tools/defects.mjs");
    const rows = [["seat_no", "is_free"], ["1", "0"], ["2", "1"], ["4", "1"], ["5", "1"]];
    const resolved = resolvedOf({ format: 1, id: "seats", form: "grid", made: "writer", title: "ferry_seats", grid: { style: "table", columns: rows[0], cells: rows.slice(1) } });
    for (const room of ROOMS) {
      const laid = layOut(resolved, room);
      for (const [r, c] of [[0, 0], [1, 0], [2, 1], [3, 1]]) {
        const out = placeMarks(laid, [markOn("p", "pointer", [`/grid/cells/${r}#${c}`], { words: "seat 2" })], { room });
        assert.equal(out.refused.length, 0, JSON.stringify(out.refused));
        const counts = defectsOf(laid, out.items).counts;
        assert.deepEqual([counts["tip-short"], counts["leader-through-parts"], counts["tip-off-target"]], [0, 0, 0], `${room} ${r}/${c}`);
      }
    }
  });

  test("marks on every fixture and example with stored marks are placed or refused, never thrown", () => {
    for (const { name, resolved } of resolvedFor(["row", "grid", "card", "scene"])) {
      if (!resolved.marks.length) continue;
      for (const room of ROOMS) {
        const laid = layOut(resolved, room);
        const out = placeMarks(laid, resolved.marks, { room });
        assert.equal(out.items.length > 0 || out.hidden.length + out.refused.length === resolved.marks.length, true, `${name} ${room}`);
        assert.deepEqual(gate(check(laid, out.items, room), name, room), [], `${name} ${room}`);
      }
    }
  });
  // A target set on a maintainer's Mac: CI's shared machines (OPENGRIND_NO_MACHINE_CHECKS) miss it on a busy minute.
  test("placing a mark on the middle of a grid at its cell limit takes under the per-cue target, placed or refused", { skip: Boolean(process.env.OPENGRIND_NO_MACHINE_CHECKS) }, () => {
    // Plan section 5: a cue on a cached figure under 50 ms. The median of a few warm runs, so a
    // busy machine's one slow run does not fail it.
    const cap = limit("grid-cells", "lesson");
    const side = Math.floor(Math.sqrt(cap));
    const rows = Math.floor(cap / side);
    const resolved = resolvedOf({ format: 1, id: "probe", form: "grid", made: "writer", grid: { index: true, cells: Array.from({ length: rows }, (_, i) => Array.from({ length: side }, (_, j) => words(2, i + j))) } });
    const laid = layOut(resolved, "lesson");
    const middle = `/grid/cells/${Math.floor(rows / 2)}#${Math.floor(side / 2)}`;
    for (const kind of ["callout", "pointer"]) {
      const mark = markOn("m", kind, [middle], { words: words(FIGURE.marks[kind].text) });
      const times = [];
      for (let run = 0; run < 7; run += 1) {
        const start = performance.now();
        placeMarks(laid, [mark], { room: "lesson" });
        times.push(performance.now() - start);
      }
      // A machine slower than the one the target was set on (OPENGRIND_VERIFY_SLOWER, 3 on the Linux jobs machine) is judged by that much.
      const slower = Math.max(1, Number(process.env.OPENGRIND_VERIFY_SLOWER) || 1);
      const median = times.slice(2).sort((a, b) => a - b)[2] / slower;
      assert.ok(median < 50, `${kind}: ${median.toFixed(1)} ms${slower > 1 ? ` (measured time / ${slower})` : ""}`);
    }
  });

  test("arrows a row stores between its cells run in lanes beside it: none crosses another, none runs through words", () => {
    // Every set of up to six arrows on a row of three to ten cells that two sides can keep apart,
    // drawn from a fixed seed, with and without words and index numbers.
    let seed = 11;
    const next = (n) => Math.floor(((seed = (seed * 1103515245 + 12345) % 2147483648) / 2147483648) * n);
    const meet = (p, q) => {
      const cross = (o, a, b) => (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0]);
      for (let i = 1; i < p.length; i += 1) for (let j = 1; j < q.length; j += 1) {
        const [a, b, c, d] = [p[i - 1], p[i], q[j - 1], q[j]];
        if (cross(c, d, a) * cross(c, d, b) < 0 && cross(a, b, c) * cross(a, b, d) < 0) return true;
      }
      return false;
    };
    let tried = 0;
    for (let k = 0; k < 120; k += 1) {
      const n = 3 + next(8);
      const pairs = [];
      for (let i = 0, count = 1 + next(6); i < count; i += 1) {
        const a = next(n);
        pairs.push([a, (a + 1 + next(n - 1)) % n]);
      }
      const span = ([a, b]) => [Math.min(a, b), Math.max(a, b)];
      const interleave = (p, q) => { const [[a, b], [c, d]] = [span(p), span(q)]; return (a < c && c < b && b < d) || (c < a && a < d && d < b); };
      // Arrows whose ends interleave can't share a side; a ring of an odd count of them fits on no two.
      const side = pairs.map(() => -1);
      let two = true;
      for (let s = 0; s < pairs.length; s += 1) {
        if (side[s] >= 0) continue;
        side[s] = 0;
        for (const queue = [s]; queue.length; ) {
          const p = queue.shift();
          pairs.forEach((q, j) => {
            if (j === p || !interleave(pairs[p], q)) return;
            if (side[j] < 0) {
              side[j] = 1 - side[p];
              queue.push(j);
            } else if (side[j] === side[p]) two = false;
          });
        }
      }
      if (!two) continue;
      const marks = pairs.map(([a, b], i) => markOn(`a${i}`, "arrow", [key(a)], { to: [key(b)], ...(next(2) ? { words: words(1 + next(12), i) } : {}) }));
      const resolved = resolvedOf({ format: 1, id: "probe", form: "row", made: "writer", title: "a row", row: { index: next(2) === 1, strips: [{ id: "list", cells: Array.from({ length: n }, (_, i) => ({ text: words(2, i) })) }] } }, marks);
      const laid = layOut(resolved, "lesson");
      const out = placeMarks(laid, marks, { room: "lesson", resolved });
      if (laid.width > 1000) continue;
      tried += 1;
      assert.deepEqual(out.refused, [], `${JSON.stringify(pairs)}`);
      assert.deepEqual(check(laid, out.items, "lesson", resolved), [], `${JSON.stringify(pairs)}`);
      const arcs = out.items.filter((it) => it.t === "line");
      for (let i = 0; i < arcs.length; i += 1) for (let j = i + 1; j < arcs.length; j += 1) assert.ok(!meet(arcs[i].pts, arcs[j].pts), `${JSON.stringify(pairs)}: ${arcs[i].part} crosses ${arcs[j].part}`);
      const cells = laid.items.filter((it) => it.t === "box").map(itemBounds);
      for (const arc of arcs) for (const box of cells) assert.ok(!arc.pts.some(([x, y]) => x > box[0] + 1 && x < box[0] + box[2] - 1 && y > box[1] + 1 && y < box[1] + box[3] - 1), `${arc.part} runs through a cell`);
    }
    assert.ok(tried >= 60, `${tried} sets tried`);
  });
});
