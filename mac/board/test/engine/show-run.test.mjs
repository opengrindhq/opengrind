// show of a stored figure bound to a run the page holds (figure.json engine.noRun): it goes up stepped, as the run on the board.

import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";
import { fileURLToPath } from "node:url";

import { createBoard } from "../../src/engine/board.js";
import { check } from "../../src/engine/layout/check.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { fakeHost } from "./board-fakes.mjs";

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../../../..");
const read = (p) => JSON.parse(readFileSync(path.join(ROOT, p), "utf8"));
const trace = read("formats/examples/traces/two-sum.json");
const run = { solution: "one-pass-lookup", test: "example-1", args: { nums: [5, -2, 8, 1], target: 9 }, expected: [2, 3], walk: { steps: "loop", loop: 0 }, trace };
const facts = { kind: "function", params: [{ name: "nums", type: "list<int>", passed: true }, { name: "target", type: "int", passed: true }],
  example: { id: "example-1", args: run.args, out: [2, 3] }, tests: ["example-1"], solutions: ["one-pass-lookup"] };
const walk = { ...read("formats/examples/figures/run-view-two-sum.json"), id: "walk", made: "writer" };

function lesson(runs) {
  const host = fakeHost();
  const board = createBoard({ layout, placeMarks, check, host });
  board.open({ room: "lesson", facts, figures: [walk], values: {}, runs });
  let seq = 0;
  const say = (verb, args) => board.apply({ text: `[BOARD ${verb}]`, cues: [{ verb, text: verb, args }] }, (seq += 1)).results[0];
  return { board, host, say };
}

test("a figure of a held run goes up at the run's start, and step moves it", () => {
  const { board, say } = lesson([run]);
  const shown = say("show", { figure: "walk", upto: "all" });
  assert.equal(shown.ok, true, shown.hint);
  assert.match(shown.did, /step 0 of 4/);
  assert.equal(board.report().run.last, 4);
  const moved = say("step", { to: 3 });
  assert.equal(moved.ok, true, moved.hint);
  assert.equal(board.report().run.step, 3);
});

test("without the run held it is refused, as before", () => {
  const { say } = lesson([]);
  const shown = say("show", { figure: "walk", upto: "all" });
  assert.equal(shown.ok, false);
  assert.equal(shown.code, "unbound-name");
});
