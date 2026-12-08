// Tests of src/engine/layout/free.js (package P7): R15, the layered layout with free's spacing.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { layout } from "../../../src/engine/layout/index.js";
import { madeUp, planOf, problems, resolveWritten } from "./network-kit.mjs";

const lay = (figure) => {
  const resolved = resolveWritten(figure);
  return { resolved, laid: layout([resolved], { room: "lesson", plan: planOf(resolved) }) };
};

/** The middle, top to bottom, of a node's own box: the largest box it draws, not its note. */
const middleOf = (laid, key) => {
  const box = laid.parts[key].items.map((i) => laid.items[i]).filter((it) => it.t === "box").reduce((a, b) => (b.w * b.h > a.w * a.h ? b : a));
  return box.y + box.h / 2;
};

describe("layout/free", () => {
  test("lines with no direction are ranked by breadth from the first node written", () => {
    for (let seed = 1; seed <= 30; seed += 1) {
      const figure = madeUp("free", seed);
      figure.network.directed = false;
      const { resolved, laid } = lay(figure);
      assert.deepEqual(problems(laid, resolved), []);
      // A layer's boxes are centred on one line, so a node's layer shows in its box's middle.
      const middle = (id) => middleOf(laid, id);
      const first = middle(figure.network.nodes[0].id);
      for (const node of figure.network.nodes) assert.ok(middle(node.id) >= first - 0.5, `${seed}`);
      assert.ok(laid.items.filter((i) => i.t === "line" && i.part.startsWith("/network/edges")).every((i) => i.end === null && i.start === null));
    }
  });

  test("each node's layer is its breadth-first distance from the first node, not its written place", () => {
    // Written a, b, c, d; met from a in the order a, c, b, d, so each stands one layer below the last.
    const figure = { format: 1, id: "made", form: "network", made: "writer", network: { style: "free", nodes: ["a", "b", "c", "d"].map((id) => ({ id })), edges: [["a", "c"], ["c", "b"], ["b", "d"]].map(([from, to]) => ({ from, to })) } };
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    const y = (id) => middleOf(laid, id);
    assert.ok(y("a") < y("c") && y("c") < y("b") && y("b") < y("d"), JSON.stringify(["a", "b", "c", "d"].map(y)));
  });

  test("a free network takes no direction: across is laid out as without it", () => {
    for (let seed = 1; seed <= 10; seed += 1) {
      const plain = lay(madeUp("free", seed)).laid;
      const figure = madeUp("free", seed);
      figure.network.direction = "across";
      assert.deepEqual(lay(figure).laid, plain, `${seed}`);
    }
  });

  test("a directed free network has arrowheads, and no style at all is free", () => {
    const figure = madeUp("free", 4);
    figure.network.directed = true;
    delete figure.network.style;
    const { resolved, laid } = lay(figure);
    assert.deepEqual(problems(laid, resolved), []);
    const lines = laid.items.filter((i) => i.t === "line" && i.part.startsWith("/network/edges") && !i.curved);
    assert.ok(lines.length > 0 && lines.every((i) => i.end === "arrow"));
  });
});
