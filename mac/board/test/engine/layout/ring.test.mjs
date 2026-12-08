// Tests of src/engine/layout/ring.js (package P7).

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { layout } from "../../../src/engine/layout/index.js";
import { madeUp, planOf, problems, resolveWritten } from "./network-kit.mjs";

const centre = (b) => [b[0] + b[2] / 2, b[1] + b[3] / 2];

/** A node's own box: the largest box it draws, not its note or its start dot. */
const boxOf = (laid, key) => laid.parts[key].items.map((i) => laid.items[i]).filter((it) => it.t === "box").reduce((a, b) => (b.w * b.h > a.w * a.h ? b : a));
const rect = (it) => [it.x, it.y, it.w, it.h];

describe("layout/ring", () => {
  test("nodes stand on a circle, clockwise from the top, in the order written", () => {
    for (let seed = 1; seed <= 25; seed += 1) {
      const figure = madeUp("ring", seed);
      const resolved = resolveWritten(figure);
      const laid = layout([resolved], { room: "lesson", plan: planOf(resolved) });
      assert.deepEqual(problems(laid, resolved), [], `${seed}`);
      const points = figure.network.nodes.map((n) => centre(rect(boxOf(laid, n.id))));
      if (points.length < 3) continue;
      const mid = [points.reduce((s, p) => s + p[0], 0) / points.length, points.reduce((s, p) => s + p[1], 0) / points.length];
      const radii = points.map((p) => Math.hypot(p[0] - mid[0], p[1] - mid[1]));
      assert.ok(Math.max(...radii) - Math.min(...radii) < 1, `${seed}: on one circle`);
      assert.ok(points.every((p) => p[1] >= points[0][1] - 0.5), `${seed}: the first on top`);
      // Clockwise on the page (y down): each turn from one node to the next has the same sign.
      const angle = (p) => Math.atan2(p[1] - mid[1], p[0] - mid[0]);
      for (let i = 1; i < points.length; i += 1) {
        const turn = (angle(points[i]) - angle(points[i - 1]) + 2 * Math.PI) % (2 * Math.PI);
        assert.ok(turn > 0 && turn < Math.PI + 1e-6, `${seed}: clockwise`);
      }
      const lines = laid.items.filter((i) => i.t === "line" && i.part.startsWith("/network/edges") && !i.curved);
      assert.ok(lines.every((i) => (i.end === "arrow") === (figure.network.directed === true)), `${seed}: arrowheads as directed says`);
    }
  });

  test("lines into one side of a node meet it at places of their own, and lines the same way between two nodes run apart", () => {
    const figure = { format: 1, id: "made", form: "network", made: "writer", network: { style: "ring", directed: true, nodes: ["a", "b", "c", "d", "e"].map((id) => ({ id })), edges: [["a", "c"], ["b", "c"], ["e", "c"], ["d", "c"], ["a", "b"], ["a", "b"]].map(([from, to]) => ({ from, to })) } };
    const resolved = resolveWritten(figure);
    const laid = layout([resolved], { room: "lesson", plan: planOf(resolved) });
    assert.deepEqual(problems(laid, resolved), []);
    const tips = laid.items.filter((it) => it.t === "line" && it.end).map((it) => it.pts.at(-1));
    for (let i = 0; i < tips.length; i += 1) for (let j = i + 1; j < tips.length; j += 1) assert.ok(Math.hypot(tips[i][0] - tips[j][0], tips[i][1] - tips[j][1]) >= 14, JSON.stringify([tips[i], tips[j]]));
  });
});

