// The run view at its last step (formats/figure.json steps.view final): each figure keeps its last values, and a figure
// of a list that empties never takes the place of another list that holds the same objects.

import assert from "node:assert/strict";
import { test } from "node:test";

import { createBoard } from "../../src/engine/board.js";
import { figure as RULES } from "../../src/engine/formats.js";
import { check } from "../../src/engine/layout/check.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { fakeHost } from "./board-fakes.mjs";

const node = (val, left = null, right = null) => ({ kind: "object", type: "TreeNode", fields: { val, left, right } });
const ref = (id) => ({ $: id });

/** A tree walked a level a pass: row holds the level, below the next one, built from the same nodes. */
function levels(fn) {
  const frames = [
    { enter: { fn: "f", args: [["root", ref("o1")]], text: "f(1)" }, line: 1, new: { o1: node(1, ref("o2"), ref("o3")), o2: node(2), o3: node(3), o4: { kind: "list", items: [ref("o1")] } }, read: ["root"], set: { row: ref("o4") } },
    { line: 2, loop: 0 },
    { line: 3, new: { o5: { kind: "list", items: [] } }, set: { below: ref("o5") } },
    { line: 4, set: { "o5[0]": ref("o2") } },
    { line: 4, set: { "o5[1]": ref("o3") } },
    { line: 5, set: { row: ref("o5") } },
    { line: 2, loop: 1 },
    { line: 3, new: { o6: { kind: "list", items: [] } }, set: { below: ref("o6") } },
    { line: 6, read: ["o2.val"], exit: 2 },
  ];
  if (!fn) return frames;
  // The same walk in a function the test's call calls, which returns before the run ends.
  return [{ enter: { fn: "main", args: [["root", ref("o1")]], text: "main(1)" }, line: 9, new: frames[0].new, read: ["root"] },
    { ...frames[0], new: undefined, enter: { fn: "f", args: [["root", ref("o1")]], text: "f(1)" } }, ...frames.slice(1),
    { line: 10, exit: 2 }].map((f) => Object.fromEntries(Object.entries(f).filter(([, v]) => v !== undefined)));
}

function boardFor(fn) {
  const trace = { format: 1, entry: fn ? "main" : "f", language: "python", frames: levels(fn), result: 2 };
  const run = { solution: "levels", test: "t", args: { root: [1, 2, 3] }, expected: 2, walk: { steps: "loop", loop: 0, ...(fn ? { fn: "f" } : {}) }, trace };
  const facts = { kind: "function", params: [{ name: "root", type: "tree<int>", passed: true, figure: null }], example: { id: "t", args: run.args, out: 2 }, tests: ["t"], solutions: ["levels"] };
  const host = fakeHost();
  const board = createBoard({ layout, placeMarks, check, host });
  board.open({ room: "lesson", facts, figures: [], values: {}, runs: [run] });
  let seq = 0;
  const say = (text) => board.apply({ text: `[BOARD ${text}]`, cues: [{ verb: text.split(" ")[0], text, args: {} }] }, (seq += 1));
  return { host, say };
}

/** The words shown under a title in the run view, by title, at the step drawn last. */
function shownBy(host) {
  const { laid, shown } = host.written.get("levels");
  const on = new Set(shown);
  const out = {};
  let title = null;
  laid.items.forEach((item, i) => {
    if (item.t !== "text" || !on.has(i)) return;
    if (item.role === "name") out[(title = item.text)] ??= [];
    else if (title) out[title].push(item.text);
  });
  return out;
}

test("at the end, a list that emptied says only empty and the list holding its old objects shows them", () => {
  const { host, say } = boardFor(false);
  assert.equal(say("run levels on t").results[0].ok, true);
  say("step end");
  const got = shownBy(host);
  assert.deepEqual(Object.keys(got).filter((t) => t !== "root"), ["below", "row"]);
  assert.deepEqual(got.below, ["empty"], JSON.stringify(got));
  assert.deepEqual(got.row.filter((t) => t === "2" || t === "3"), ["2", "3"], JSON.stringify(got));
});

test("at the end, a figure of a function that has returned keeps its last values and is marked final", () => {
  const { host, say } = boardFor(true);
  const out = say("run levels on t");
  assert.equal(out.results[0].ok, true, JSON.stringify(out.results[0]));
  say("step end");
  const got = shownBy(host);
  const final = `row ${RULES.steps.view.finalWord}`;
  assert.ok(got[final], JSON.stringify(got));
  assert.deepEqual(got[final].filter((t) => t === "2" || t === "3"), ["2", "3"]);
  say("step back");
  assert.equal(shownBy(host)[final], undefined, "only the last step is marked");
});
