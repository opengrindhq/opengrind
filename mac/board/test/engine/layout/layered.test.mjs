// Tests of src/engine/layout/layered.js (package P7): flow, and system networks the system look hands it.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { layout } from "../../../src/engine/layout/index.js";
import { madeUp, planOf, problems, resolveWritten } from "./network-kit.mjs";

const lay = (figure, room = "lesson") => {
  const resolved = resolveWritten(figure);
  return { resolved, laid: layout([resolved], { room, plan: planOf(resolved) }) };
};
const lineOf = (laid, key) => laid.parts[key].items.map((i) => laid.items[i]).find((it) => it.t === "line");
const centre = (box) => [box[0] + box[2] / 2, box[1] + box[3] / 2];
const network = (style, nodes, edges, more = {}) => ({ format: 1, id: "made", form: "network", made: "writer", network: { style, nodes: nodes.map((id) => ({ id })), edges: edges.map(([from, to]) => ({ from, to })), ...more } });

describe("layout/layered", () => {
  for (const style of ["flow"]) {
    test(`${style}: lines that never go back all run one way, down or across`, () => {
      for (let seed = 1; seed <= 25; seed += 1) {
        for (const direction of ["down", "across"]) {
          const figure = madeUp(style, seed);
          figure.network.direction = direction;
          const { resolved, laid } = lay(figure);
          const axis = direction === "down" ? 1 : 0;
          resolved.parts.filter((p) => p.kind === "edge").forEach((p) => {
            const edge = figure.network.edges[Number(p.path.split("/").pop())];
            const [a, b] = [laid.parts[edge.from].box, laid.parts[edge.to].box];
            assert.ok(a[axis] + a[axis + 2] <= b[axis] + 0.5, `${style} ${seed} ${direction}`);
          });
        }
      }
    });

    test(`${style}: every line is right-angled`, () => {
      for (let seed = 1; seed <= 25; seed += 1) {
        const { laid } = lay(madeUp(style, seed));
        for (const it of laid.items.filter((i) => i.t === "line" && i.role === "line" && !i.curved && i.part.startsWith("/network/edges"))) {
          it.pts.slice(1).forEach((q, i) => {
            const p = it.pts[i];
            assert.ok(Math.abs(p[0] - q[0]) < 0.01 || Math.abs(p[1] - q[1]) < 0.01, `${style} ${seed}`);
          });
        }
      }
    });
  }

  test("a line that goes back is drawn back: its arrow still ends at the node it names", () => {
    for (const direction of ["down", "across"]) {
      const figure = network("flow", ["a", "b", "c"], [["a", "b"], ["b", "c"], ["c", "a"]], { direction });
      const { resolved, laid } = lay(figure);
      assert.deepEqual(problems(laid, resolved), []);
      const back = lineOf(laid, "/network/edges#2");
      const end = back.pts[back.pts.length - 1];
      const box = laid.parts.a.box;
      assert.ok(end[0] >= box[0] - 0.5 && end[0] <= box[0] + box[2] + 0.5 && end[1] >= box[1] - 0.5 && end[1] <= box[1] + box[3] + 0.5, direction);
      assert.equal(back.end, "arrow");
    }
  });

  test("across the page a way back runs on a rail under every box", () => {
    const figure = network("flow", ["a", "b", "c", "d"], [["a", "b"], ["b", "c"], ["c", "d"], ["d", "a"]], { direction: "across" });
    const { laid } = lay(figure);
    const back = lineOf(laid, "/network/edges#3");
    const lowest = Math.max(...["a", "b", "c", "d"].map((k) => laid.parts[k].box[1] + laid.parts[k].box[3]));
    assert.ok(Math.max(...back.pts.map((p) => p[1])) > lowest);
  });

  test("a way there and a way back between two nodes are two lines side by side", () => {
    const figure = network("flow", ["a", "b"], [["a", "b"], ["b", "a"]], { direction: "across" });
    const { laid } = lay(figure);
    const [there, back] = [lineOf(laid, "/network/edges#0"), lineOf(laid, "/network/edges#1")];
    assert.notDeepEqual(there.pts.map((p) => p[1]), back.pts.map((p) => p[1]));
    assert.ok(Math.max(...back.pts.map((p) => p[1])) <= laid.parts.a.box[1] + laid.parts.a.box[3]);
  });

  test("a layer the writer asks for is kept", () => {
    const figure = network("flow", ["a", "b", "c"], [["a", "c"]]);
    figure.network.nodes[1].layer = 2;
    figure.network.nodes[2].layer = 1;
    const { laid } = lay(figure);
    assert.ok(laid.parts.c.box[1] < laid.parts.b.box[1]);
  });

  test("a group's nodes stand together and its box holds no other node", () => {
    for (let seed = 1; seed <= 60; seed += 1) {
      const figure = madeUp("flow", seed, { nodes: 8 });
      if (!figure.network.groups) continue;
      const { resolved, laid } = lay(figure);
      assert.deepEqual(problems(laid, resolved), [], `${seed}`);
    }
  });

  test("a decision's other branch leaves by its side when its node stands clear of it", () => {
    const figure = network("flow", ["ask", "yes", "mid", "no"], [["ask", "yes"], ["ask", "no"]]);
    figure.network.nodes[0].kind = "decision";
    figure.network.nodes[0].label = "ok?";
    const { laid } = lay(figure);
    const box = laid.parts.ask.box;
    const starts = ["/network/edges#0", "/network/edges#1"].map((k) => lineOf(laid, k).pts[0]);
    const onTip = (p) => Math.abs(p[0] - centre(box)[0]) < 0.5 && Math.abs(p[1] - (box[1] + box[3])) < 0.5;
    const onSide = (p) => Math.abs(p[1] - centre(box)[1]) < 0.5 && (Math.abs(p[0] - box[0]) < 0.5 || Math.abs(p[0] - box[0] - box[2]) < 0.5);
    assert.ok(starts.every((p) => onTip(p) || onSide(p)), JSON.stringify(starts));
    assert.equal(starts.filter(onSide).length, 1, `one branch leaves by a side: ${JSON.stringify(starts)}`);
  });

  // Heads and ends: where every line with a head has its tip, by line.
  const tips = (laid) =>
    laid.items.flatMap((it) => (it.t !== "line" ? [] : [...(it.end ? [it.pts[it.pts.length - 1]] : []), ...(it.start ? [it.pts[0]] : [])].map((p) => ({ p, it }))));
  const crowded = (laid) => {
    const all = tips(laid);
    const out = [];
    for (let a = 0; a < all.length; a += 1) for (let b = a + 1; b < all.length; b += 1) if (all[a].it !== all[b].it && Math.hypot(all[a].p[0] - all[b].p[0], all[a].p[1] - all[b].p[1]) < 14) out.push([all[a].it.part, all[b].it.part]);
    return out;
  };

  test("no two heads on a box touch: each line meets its side at a place of its own", () => {
    for (const style of ["flow", "states", "free"]) {
      for (let seed = 1; seed <= 30; seed += 1) {
        const { resolved, laid } = lay(madeUp(style, seed));
        assert.deepEqual(problems(laid, resolved), [], `${style} ${seed}`);
        assert.deepEqual(crowded(laid), [], `${style} ${seed}`);
      }
    }
  });

  test("a box grows for the lines that meet one side, and lines side by side keep room for their words", () => {
    const figure = network("flow", ["a", "b"], [["a", "b"], ["a", "b"], ["a", "b"], ["b", "a"], ["b", "a"]], { direction: "across" });
    figure.network.edges.forEach((e, i) => (e.label = `step ${i}`));
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    assert.deepEqual(crowded(laid), []);
    const ys = figure.network.edges.map((_, i) => lineOf(laid, `/network/edges#${i}`).pts[0][1]).sort((p, q) => p - q);
    // Five straight lines, each far enough from the next for a line of words between them.
    for (let i = 1; i < ys.length; i += 1) assert.ok(ys[i] - ys[i - 1] >= 30, JSON.stringify(ys));
    assert.ok(laid.parts.a.box[3] >= ys[ys.length - 1] - ys[0], "the box holds them all");
    // Each line's words are nearer it than any other line.
    for (let i = 0; i < 5; i += 1) {
      const words = laid.parts[`/network/edges#${i}`].items.map((k) => laid.items[k]).find((it) => it.t === "text");
      const mid = words.y + words.h / 2;
      const dist = (k) => Math.abs(lineOf(laid, `/network/edges#${k}`).pts[0][1] - mid);
      assert.ok([0, 1, 2, 3, 4].every((k) => k === i || dist(i) < dist(k)), `edge ${i}`);
    }
  });

  test("a decision is met at places of its own along its edges when several lines come in or go out by its point", () => {
    const figure = network("flow", ["a", "b", "ask", "c", "d", "e"], [["a", "ask"], ["b", "ask"], ["ask", "c"], ["ask", "d"], ["ask", "e"]]);
    figure.network.nodes[2].kind = "decision";
    figure.network.nodes[2].label = "ok?";
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    assert.deepEqual(crowded(laid), []);
    const ends = [0, 1].map((i) => lineOf(laid, `/network/edges#${i}`).pts.at(-1));
    assert.ok(Math.abs(ends[0][0] - ends[1][0]) >= 14, JSON.stringify(ends));
    // Each meets the diamond's edge: |dx| / (w / 2) + |dy| / (h / 2) = 1.
    const box = laid.parts.ask.box;
    const [cx, cy] = centre(box);
    for (const [x, y] of ends) assert.ok(Math.abs(Math.abs(x - cx) / (box[2] / 2) + Math.abs(y - cy) / (box[3] / 2) - 1) < 0.02, JSON.stringify([x, y, box]));
  });

  test("down the page a node's note stands beside its box, out of the way of the line leaving it", () => {
    const figure = network("flow", ["a", "b"], [["a", "b"]]);
    figure.network.nodes[0].note = "a note long enough to be seen beside the box it belongs to";
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    const box = laid.items.find((it) => it.t === "box" && it.part === "a");
    const notes = laid.items.filter((it) => it.t === "text" && it.part === "a" && it.color === "muted");
    assert.ok(notes.length >= 1);
    for (const t of notes) assert.ok(t.x >= box.x + box.w, "beside the box, on its right");
    const out = lineOf(laid, "/network/edges#0");
    assert.ok(Math.abs(out.pts[0][1] - (box.y + box.h)) < 0.5, "the line leaves from the box's own bottom");
  });

  test("with no lines, the nodes stand in rows, not in one long row", () => {
    const figure = network("flow", Array.from({ length: 9 }, (_, i) => `n${i}`), []);
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    const tops = new Set(figure.network.nodes.map((n) => Math.round(laid.parts[n.id].box[1])));
    assert.equal(tops.size, 3);
  });

  test("a line that can run straight does, its spacers and its ends moving onto one line", () => {
    // c sits under a and b; d under c, with a long line from a passing c. c's line to d had a jog.
    const figure = network("flow", ["a", "b", "c", "d"], [["a", "c"], ["b", "c"], ["a", "d"], ["c", "d"]]);
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    const line = lineOf(laid, "/network/edges#3");
    assert.equal(line.pts.length, 2, JSON.stringify(line.pts));
  });
});

