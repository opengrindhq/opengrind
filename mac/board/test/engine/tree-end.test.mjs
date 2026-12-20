// A tree of a run whose nodes are marked as ends (figure.json builder.mark): a node that becomes an end at a later step is
// drawn plain until that step, and with its second ring from it on, though the layout is made once over every step.

import assert from "node:assert/strict";
import { test } from "node:test";

import { createBoard } from "../../src/engine/board.js";
import { check } from "../../src/engine/layout/check.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { fakeHost } from "./board-fakes.mjs";

const ref = (id) => ({ $: id });

/** Two words put in a tree of letters, a pass each: "ab" makes a and b and ends at b, then "a" ends at a, which was there. */
const frames = [
  { enter: { fn: "f", args: [], text: "f()" }, line: 1, new: { o1: { kind: "map", entries: [] } }, set: { root: ref("o1") } },
  { line: 2, loop: 0 },
  { line: 3, new: { o2: { kind: "map", entries: [] }, o3: { kind: "map", entries: [] } }, set: { "o1[\"a\"]": ref("o2"), "o2[\"b\"]": ref("o3") } },
  { line: 4, set: { "o3[\"$\"]": true } },
  { line: 2, loop: 1 },
  { line: 4, set: { "o2[\"$\"]": true } },
  { line: 5, read: ["root"], exit: 2 },
];
const trace = { format: 1, entry: "f", language: "python", frames, result: 2 };
const run = { solution: "letters", test: "t", args: {}, expected: 2, walk: { steps: "loop", loop: 0 }, trace };
const facts = { kind: "function", params: [], example: { id: "t", args: {}, out: 2 }, tests: ["t"], solutions: ["letters"] };
const figure = {
  format: 1, id: "letters", form: "tree", title: "letters", data: { run: { solution: "letters", test: "t", steps: "loop" } },
  tree: { style: "general", from: { root: "{{run.root}}", links: [{ at: "." }], label: "{{.$key}}", mark: '["$"]' } },
};

/** Each object node's shape at each step, by the object it was made from. */
function shapes() {
  const host = fakeHost();
  const board = createBoard({ layout, placeMarks, check, host });
  board.open({ room: "lesson", facts, figures: [figure], values: {}, runs: [run] });
  let seq = 0;
  const say = (verb, args) => board.apply({ text: `[BOARD ${verb}]`, cues: [{ verb, text: verb, args }] }, (seq += 1)).results[0];
  const shown = say("show", { figure: "letters", upto: "all" });
  assert.equal(shown.ok, true, shown.hint);
  const out = [];
  for (let k = 0; k <= board.report().run.last; k += 1) {
    if (k) assert.equal(say("step", { to: k }).ok, true);
    const laid = host.written.get("letters").laid;
    out.push(Object.fromEntries(laid.items.filter((i) => i.t === "box" && /^o:/.test(i.part)).map((i) => [i.part, i.shape])));
  }
  return out;
}

test("a node takes its second ring at the step it becomes an end, not before", () => {
  const [, first, second] = shapes();
  assert.deepEqual(first, { "o:o1": "ellipse", "o:o2": "ellipse", "o:o3": "double" });
  assert.deepEqual(second, { "o:o1": "ellipse", "o:o2": "double", "o:o3": "double" });
});
