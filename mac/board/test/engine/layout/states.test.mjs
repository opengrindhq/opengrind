// Tests of src/engine/layout/states.js (package P7).

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { layout } from "../../../src/engine/layout/index.js";
import { widthsAgainstPython } from "./compare-python.mjs";
import { madeUp, networkFixtures, planOf, problems, python, pythonJob, resolveWritten, writtenNetworkExamples } from "./network-kit.mjs";

const lay = (figure) => {
  const resolved = resolveWritten(figure);
  return { resolved, laid: layout([resolved], { room: "lesson", plan: planOf(resolved) }) };
};
const lineOf = (laid, key) => laid.parts[key].items.map((i) => laid.items[i]).find((it) => it.t === "line" && it.role === "line");
const states = (ids, edges, start) => ({
  format: 1,
  id: "made",
  form: "network",
  made: "writer",
  network: { style: "states", nodes: ids.map((id) => ({ id, ...(id === start ? { start: true } : {}) })), edges: edges.map(([from, to, label]) => ({ from, to, ...(label ? { label } : {}) })) },
});

/** A node's own box: where its pill stands, not its note or its start dot. */
const boxOf = (laid, key) => {
  const [x, y, w, h] = laid.parts[key].box;
  return { x, y, w, h };
};
const rect = (it) => [it.x, it.y, it.w, it.h];

describe("layout/states", () => {
  test("the start state comes first, with a dot and an arrow into it", () => {
    for (let seed = 1; seed <= 25; seed += 1) {
      const figure = madeUp("states", seed);
      const { resolved, laid } = lay(figure);
      assert.deepEqual(problems(laid, resolved), []);
      const start = figure.network.nodes.find((n) => n.start).id;
      const own = laid.parts[start].items.map((i) => laid.items[i]);
      assert.ok(own.some((it) => it.t === "box" && it.shape === "ellipse" && it.fill === "pen"), `${seed}`);
      // Every state its lines reach stands after it.
      const reached = new Set([start]);
      for (let grew = true; grew; ) {
        grew = false;
        for (const e of figure.network.edges) if (reached.has(e.from) && !reached.has(e.to)) grew = reached.add(e.to) && true;
      }
      // Across, or laid down when across is too wide for the room: after is right of it, or under it.
      const { x, y } = boxOf(laid, start);
      const after = (axis, at) => [...reached].every((id) => boxOf(laid, id)[axis] >= at - 0.5);
      assert.ok(after("x", x) || after("y", y), `${seed}`);
    }
  });

  test("the start state is first even when a state it doesn't reach points into it", () => {
    const { resolved, laid } = lay(states(["s", "a", "x"], [["s", "a"], ["x", "s"]], "s"));
    assert.deepEqual(problems(laid, resolved), []);
    for (const id of ["a", "x"]) assert.ok(laid.parts[id].box[0] > laid.parts.s.box[0], id);
    const into = lineOf(laid, "/network/edges#1");
    const end = into.pts[into.pts.length - 1];
    const box = boxOf(laid, "s");
    assert.ok(end[0] >= box.x - 0.5 && end[0] <= box.x + box.w + 0.5 && end[1] >= box.y - 0.5 && end[1] <= box.y + box.h + 0.5, "it still ends at the start state");
  });

  test("the others follow in the order the lines reach them, not the order written", () => {
    const { laid } = lay(states(["c", "b", "a"], [["a", "b"], ["b", "c"]], "a"));
    assert.ok(laid.parts.a.box[0] < laid.parts.b.box[0] && laid.parts.b.box[0] < laid.parts.c.box[0]);
  });

  test("a loop sits on top of its state, a way back runs underneath, and a pair bows apart", () => {
    const { resolved, laid } = lay(states(["a", "b", "c"], [["a", "b", "go"], ["b", "b", "again"], ["b", "c", "on"], ["c", "a", "reset"], ["b", "a", "undo"]], "a"));
    assert.deepEqual(problems(laid, resolved), []);
    const loop = lineOf(laid, "/network/edges#1");
    assert.ok(Math.min(...loop.pts.map((p) => p[1])) < laid.parts.b.box[1]);
    const back = lineOf(laid, "/network/edges#3");
    const bottom = Math.max(...["a", "b", "c"].map((k) => laid.parts[k].box[1] + laid.parts[k].box[3]));
    assert.ok(Math.max(...back.pts.map((p) => p[1])) > bottom);
    const [there, undo] = [lineOf(laid, "/network/edges#0"), lineOf(laid, "/network/edges#4")];
    // The way there bows over, its way back under, both above the rail.
    assert.ok(there.curved && undo.curved);
    assert.ok(Math.min(...there.pts.map((p) => p[1])) < laid.parts.a.box[1] + laid.parts.a.box[3] / 2, "the way there bows up");
    assert.ok(Math.max(...undo.pts.map((p) => p[1])) > laid.parts.a.box[1] + laid.parts.a.box[3] / 2, "the way back bows down");
    assert.ok(Math.max(...undo.pts.map((p) => p[1])) < Math.max(...back.pts.map((p) => p[1])), "a pair stays off the rail");
  });

  test("every state keeps its own size: a short name makes a narrower pill", () => {
    const { resolved, laid } = lay(states(["s", "a much longer name"], [["s", "a much longer name"]], "s"));
    assert.deepEqual(problems(laid, resolved), []);
    assert.ok(boxOf(laid, "s").w < boxOf(laid, "a much longer name").w);
    assert.equal(boxOf(laid, "s").h, boxOf(laid, "a much longer name").h);
  });

  test("down runs the states down, loops on the right", () => {
    const figure = states(["a", "b"], [["a", "b"], ["b", "b", "again"]], "a");
    figure.network.direction = "down";
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    assert.ok(laid.parts.a.box[1] < laid.parts.b.box[1]);
    const loop = lineOf(laid, "/network/edges#1");
    assert.ok(Math.max(...loop.pts.map((p) => p[0])) > laid.parts.b.box[0] + laid.parts.b.box[2]);
  });

  const exe = python();
  test("no wider than the chapters' layout by more than 10%, both with Python's fixed widths", { skip: exe ? false : "no Python on this machine" }, () => {
    const figures = [...networkFixtures().map((r) => r.figure), ...writtenNetworkExamples()].filter((f) => f.network.style === "states");
    // Made-up figures the chapters' layout can take (it needs every label to differ), enough for thirty comparisons.
    for (let seed = 1, taken = 0; taken < 90 && seed <= 300; seed += 1) {
      const figure = madeUp("states", seed);
      if (pythonJob(figure)) {
        figures.push(figure);
        taken += 1;
      }
    }
    const rows = widthsAgainstPython(exe, figures);
    assert.ok(rows.length >= 30);
    for (const [id, ours, theirs] of rows) assert.ok(ours <= theirs * 1.1, `${id}: ${ours} against ${theirs}`);
  });

  test("loops on one state stand side by side on feet of their own, each with its words beside it", () => {
    const figure = states(["a", "b"], [["a", "b", "go"], ["a", "a", "ask again: no answer yet"], ["a", "a", "wait"], ["a", "a", "a third way round"], ["b", "a", "back"]], "a");
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    const loops = [1, 2, 3].map((i) => lineOf(laid, `/network/edges#${i}`));
    const feet = loops.flatMap((l) => [l.pts[0][0], l.pts.at(-1)[0]]).sort((p, q) => p - q);
    for (let i = 1; i < feet.length; i += 1) assert.ok(feet[i] - feet[i - 1] >= 14, `feet ${JSON.stringify(feet)}`);
    const box = boxOf(laid, "a");
    for (const l of loops) assert.ok(l.pts.every(([x]) => x >= box.x - 0.5 && x <= box.x + box.w + 0.5), "on the box's own top");
    // Each loop's words are nearer it than any other loop.
    const dist = (t, l) => Math.min(...l.pts.map(([x, y]) => Math.hypot(Math.max(t.x - x, 0, x - t.x - t.w), Math.max(t.y - y, 0, y - t.y - t.h))));
    [1, 2, 3].forEach((i, k) => {
      const t = laid.parts[`/network/edges#${i}`].items.map((j) => laid.items[j]).find((it) => it.t === "text");
      assert.ok(loops.every((l, m) => m === k || dist(t, loops[k]) < dist(t, l)), `edge ${i}`);
    });
  });

  test("a loop whose long words go over its neighbours stands taller, its words over the box and nearer it than loops further off", () => {
    const figure = states(["a", "b"], [["a", "b", "go"], ["a", "a", "add again: false"], ["a", "a", "brew, order: the stock decides"], ["a", "a", "set: replaces it"], ["b", "a", "back"]], "a");
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    const loops = [1, 2, 3].map((i) => lineOf(laid, `/network/edges#${i}`));
    const top = (l) => Math.min(...l.pts.map((p) => p[1]));
    assert.ok(top(loops[1]) < top(loops[0]) - 4 && top(loops[1]) < top(loops[2]) - 4, "the middle loop stands taller");
    // Distance from words to a loop's polyline, and to its own: within a label's gap and a little, every other twice as far.
    const seg = ([x0, y0], [x1, y1], [px, py]) => {
      const len = (x1 - x0) ** 2 + (y1 - y0) ** 2;
      const t = len ? Math.max(0, Math.min(1, ((px - x0) * (x1 - x0) + (py - y0) * (y1 - y0)) / len)) : 0;
      return Math.hypot(px - x0 - t * (x1 - x0), py - y0 - t * (y1 - y0));
    };
    const toRect = (l, t) => {
      let d = Infinity;
      for (let i = 1; i < l.pts.length; i += 1) for (const c of [[t.x, t.y], [t.x + t.w, t.y], [t.x, t.y + t.h], [t.x + t.w, t.y + t.h], [t.x + t.w / 2, t.y + t.h]]) d = Math.min(d, seg(l.pts[i - 1], l.pts[i], c));
      return d;
    };
    [1, 2, 3].forEach((i, k) => {
      const ts = laid.parts[`/network/edges#${i}`].items.map((j) => laid.items[j]).filter((it) => it.t === "text");
      const block = { x: Math.min(...ts.map((t) => t.x)), y: Math.min(...ts.map((t) => t.y)), w: Math.max(...ts.map((t) => t.x + t.w)) - Math.min(...ts.map((t) => t.x)), h: Math.max(...ts.map((t) => t.y + t.h)) - Math.min(...ts.map((t) => t.y)) };
      const own = toRect(loops[k], block);
      // The look keeps words off the end the lines leave by, so in a crowded row words may stand rows higher: always
      // over the box, and nearer their own loop than any loop not next to it.
      assert.ok(block.y + block.h < laid.parts.a.box[1], `edge ${i}: over the box`);
      for (const [m, l] of loops.entries()) if (Math.abs(m - k) > 1) assert.ok(toRect(l, block) > own, `edge ${i}: loop ${m + 1} too near`);
    });
  });

  test("a line and its way back past a state between them run straight, with no jogs, the way back dashed", () => {
    const { resolved, laid } = lay(states(["idle", "up", "down"], [["idle", "up", "press up"], ["up", "down", "turn round"], ["idle", "down", "press down"], ["down", "idle", "last stop"], ["up", "idle", "last stop"], ["down", "up", "turn round"]], "idle"));
    assert.deepEqual(problems(laid, resolved), []);
    const [there, back] = [lineOf(laid, "/network/edges#2"), lineOf(laid, "/network/edges#3")];
    for (const line of [there, back]) {
      assert.equal(line.pts.length, 2);
      assert.ok(Math.abs(line.pts[0][1] - line.pts[1][1]) < 0.5, "level");
    }
    assert.ok(Math.abs(there.pts[0][1] - back.pts[0][1]) >= 20, "apart");
    assert.ok(back.dash && !there.dash);
  });
});
