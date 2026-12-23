// A tint is drawn under what it marks: over its target's filled body, under its outline, icon, lines and words.

import assert from "node:assert/strict";
import { test } from "node:test";

import { inkOrder, tintsOver } from "../../src/engine/ink.js";
import { runOne } from "../tools/layout-all.mjs";

test("a highlight on a sketched database goes over its body and under its sides, lid and words", async () => {
  const fig = {
    format: 1, id: "m", form: "network",
    network: { style: "system", nodes: [{ id: "web", label: "Trending page", kind: "client" }, { id: "db", label: "Views table", note: "a row per video a minute", kind: "database" }], edges: [{ from: "web", to: "db", label: "reads" }] },
    marks: [{ kind: "highlight", at: ["db"] }],
  };
  const out = await runOne(fig, { values: {} }, "lesson");
  assert.deepEqual(out.problems, []);
  const order = inkOrder(out.laid, out.markItems);
  assert.deepEqual(tintsOver(out.laid, out.markItems, order), []);
  const at = order.findIndex(([from]) => from === "m");
  const after = order.slice(at + 1).map(([, i]) => out.laid.items[i]).filter((it) => it.part === "db");
  assert.ok(after.some((it) => it.t === "line"), "the sides are drawn over the tint");
  assert.ok(after.some((it) => it.t === "text" && it.text === "Views table"));
});

test("tintsOver names an item a tint is drawn over", () => {
  const laid = { items: [{ t: "line", pts: [[0, 10], [100, 10]], part: "a" }, { t: "text", x: 10, y: 0, w: 40, h: 16, text: "word", part: "a" }] };
  const tint = [{ t: "box", x: 0, y: 0, w: 100, h: 20, fill: "accent", part: "mark:m", role: "mark" }];
  assert.deepEqual(tintsOver(laid, tint, [["i", 0], ["i", 1], ["m", 0]]), [{ mark: 0, item: 0 }, { mark: 0, item: 1 }]);
  assert.deepEqual(tintsOver(laid, tint), []);
});

test("a highlight on a bent link follows its line, and one on a straight link is a band round it", async () => {
  const fig = {
    format: 1, id: "m", form: "network",
    network: { style: "free", directed: false, nodes: ["a", "b", "c", "d"].map((id) => ({ id, label: id })), edges: [{ from: "a", to: "b" }, { from: "a", to: "c" }, { from: "c", to: "d" }] },
    marks: [{ kind: "highlight", at: ["a>b"] }, { kind: "highlight", at: ["c>d"], tone: "good" }],
  };
  const out = await runOne(fig, { values: {} }, "lesson");
  assert.deepEqual(out.problems, []);
  const link = out.laid.items.find((it) => it.t === "line" && it.part === "/network/edges#0");
  assert.ok(link.pts.length > 2, "the link bends");
  const bent = out.markItems.find((it) => it.fill === "accent");
  assert.equal(bent.t, "line");
  assert.deepEqual(bent.pts[0], bent.pts[bent.pts.length - 1], "a closed shape");
  assert.equal(bent.pts.length, 2 * link.pts.length + 1);
  for (const [i, p] of link.pts.entries()) assert.ok(Math.hypot(p[0] - bent.pts[i][0], p[1] - bent.pts[i][1]) < 12, "it stays beside the line");
  assert.equal(out.markItems.find((it) => it.fill === "good").t, "box");
});
