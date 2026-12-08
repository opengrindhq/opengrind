// The order a write's new elements come in: by the Laid's reveal steps, marks last.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { animate } from "../../src/engine/animate.js";
import { REVEAL } from "../../src/reveal.js";

const entries = [
  { id: "a", key: "i:0" },
  { id: "b", key: "i:1" },
  { id: "b2", key: "i:1" },
  { id: "c", key: "i:2" },
  { id: "m", key: "m:0" },
  { id: "d", key: "i:3" },
];

describe("animate", () => {
  test("new elements come by reveal step, in the step's order, marks after", () => {
    const steps = [[2, 0], [1]];
    const { order, timeline } = animate(steps, entries, { fresh: new Set(["a", "b", "b2", "c", "m", "d"]) });
    assert.deepEqual(order, ["c", "a", "b", "b2", "d", "m"]);
    assert.ok(timeline.end <= REVEAL.total);
  });

  test("only what is new appears", () => {
    const { order } = animate([[0, 1, 2]], entries, { fresh: new Set(["b"]) });
    assert.deepEqual(order, ["b"]);
  });

  test("nothing new and nothing moving: no animation", () => {
    assert.deepEqual(animate([[0]], entries, { fresh: new Set() }), { order: [], timeline: null });
    assert.notEqual(animate([[0]], entries, { fresh: new Set(), moving: true }).timeline, null);
  });

  test("reduced motion: everything at once", () => {
    assert.deepEqual(animate([[0]], entries, { fresh: new Set(["a"]), reducedMotion: true }), { order: [], timeline: null });
  });
});
