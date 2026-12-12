// Stages of a figure (formats/figure.json reveal.drop, reveal.given, open.look): what leaves, what changes, and the page's tags.
import assert from "node:assert/strict";
import fs from "node:fs";
import { test } from "node:test";

import { sketch } from "../../page/sketch.js";
import { goneAt, stagedResolve } from "../../src/engine/stages.js";

const example = (name) => JSON.parse(fs.readFileSync(new URL(`../../../../formats/examples/figures/${name}`, import.meta.url), "utf8"));
const session = { room: "page", facts: null, values: { estimates: {} } };

test("a dropped part leaves with the lines that hang on it", () => {
  const { leaves, list } = stagedResolve(example("stages-replace.json"), session);
  assert.equal(list.length, 1);
  const gone = goneAt(leaves, 2);
  assert.ok(gone.has("db"));
  assert.ok([...gone].some((k) => k !== "db"), "the lines to the table go with it");
  assert.equal(goneAt(leaves, 1).size, 0);
});

test("each group's given is a state, and the groups before it share the earlier one", () => {
  const { list, stateOf } = stagedResolve(example("stages-values.json"), session);
  assert.equal(list.length, 4);
  assert.deepEqual(stateOf, [0, 1, 2, 3]);
});

test("the page tags what some stages show, and at draws one stage in the whole frame", () => {
  const fig = example("stages-replace.json");
  const all = sketch(fig, { id: "t", label: "t" });
  assert.deepEqual(all.problems, []);
  assert.match(all.svg, /data-stages="one-table rank-once count-in-memory final"/);
  assert.match(all.svg, /data-in="0" data-out="2" opacity="0"/);
  const one = sketch(fig, { id: "t", label: "t", at: "one-table" });
  assert.equal(one.width, all.width);
  assert.equal(one.height, all.height);
  assert.doesNotMatch(one.svg, /data-in/);
});

test("a look draws any form in it", () => {
  const fig = { id: "g", form: "grid", look: "sketch", grid: { cells: [["a", "b"]] } };
  const svg = sketch(fig, { id: "g", label: "g" }).svg;
  assert.doesNotMatch(svg, /<text/, "words are the sketch font's outlines, not page text");
});
