// Pointers that share a cell are all said, and a named drawing's title shows its name with spaces for underscores.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { createBoard } from "../../src/engine/board.js";
import { check } from "../../src/engine/layout/check.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { playRun } from "../../src/engine/run.js";
import { runView } from "../../src/engine/runview.js";
import { fakeHost } from "./board-fakes.mjs";

let seq = 0;

/** A run of three variables over one list: i, left and right walk it; at step 2 left and right stand on one cell. */
function twoPointerRun() {
  const nums = [-2, -2, 1, 3, 4];
  const trace = {
    format: 1, solution: "sweep", test: "example-1", language: "python", entry: "f",
    roles: { f: { index: { i: ["nums"], left: ["nums"], right: ["nums"] } } },
    frames: [
      { line: 1, enter: { fn: "f", text: "f(…)", args: [["nums", { $: "o1" }]] }, new: { o1: { kind: "list", items: nums } } },
      { line: 2, loop: 0, set: { i: 0, left: 1, right: 4 } },
      { line: 2, loop: 1, set: { i: 1, left: 2, right: 3 } },
      { line: 2, loop: 2, set: { i: 2, left: 3, right: 3 } },
      { line: 5, exit: 0 },
    ],
    result: 0,
  };
  const run = { solution: "sweep", test: "example-1", args: { nums }, expected: 0, walk: { steps: "loop" }, trace };
  const facts = {
    kind: "function",
    params: [{ name: "nums", type: "list<int>", passed: true, figure: null }],
    example: { id: "example-1", args: { nums }, out: 0 },
    tests: ["example-1"], solutions: ["sweep"],
    runs: [{ solution: "sweep", test: "example-1", steps: 3, by: "loop", shows: ["nums"] }],
  };
  return { run, facts };
}

function opened(facts = {}, runs = []) {
  const host = fakeHost();
  const board = createBoard({ layout, placeMarks, check, host });
  board.open({ room: "lesson", facts, figures: [], values: {}, runs });
  const apply = (...cues) => board.apply({ text: "[BOARD …]", cues }, ++seq).results;
  return { host, board, apply };
}

const cue = (verb, args) => ({ verb, text: `${verb} ${JSON.stringify(args)}`, args });
const wordsOf = (host, id, part) => host.written.get(id).markItems.filter((it) => it.t === "text" && (!part || it.part === part)).map((it) => it.text);

describe("pointers on one cell in a run", () => {
  test("the run view keeps three pointers on the list, not two", () => {
    const { run, facts } = twoPointerRun();
    const view = runView(run, playRun(run), facts);
    const marks = view.figures.flatMap((f) => f.figure.marks ?? []).filter((m) => m.kind === "pointer");
    assert.equal(marks.length, 3);
    assert.deepEqual(marks.map((m) => m.text).sort(), ["i", "left", "right"]);
  });

  test("a step with two of them on one cell draws one arrow saying both, and no pointer is refused", () => {
    const { run, facts } = twoPointerRun();
    const { host, apply } = opened(facts, [run]);
    const [made] = apply(cue("run", { solution: "sweep", test: "example-1" }));
    assert.ok(made.ok, JSON.stringify(made));
    const id = "sweep";
    // The second pass has i 1, left 2, right 3, each on a cell; the third has i 2, left 3, right 3.
    for (const want of [["i", "left", "right"], ["i", "left, right"]]) {
      const [stepped] = apply({ verb: "step", text: `step ${want.length === 3 ? 2 : 3}`, args: {} });
      assert.ok(stepped.ok, JSON.stringify(stepped));
      const said = wordsOf(host, id);
      assert.ok(said.length >= 1, JSON.stringify(said));
      const flat = said.join(" ").replace(/,/g, "");
      for (const name of want.join(" ").replace(/,/g, "").split(" ")) assert.match(flat, new RegExp(`\\b${name}\\b`), `${name} is said at ${want.join(" / ")}`);
    }
    const arrows = host.written.get(id).markItems.filter((it) => it.t === "line");
    assert.equal(arrows.length, 2, "i and the shared cell's one arrow");
  });
});

describe("a drawing's title", () => {
  test("shows each underscore of the name as a space, and the name stays as typed", () => {
    const { host, board, apply } = opened({ kind: "function", params: [] });
    const [put] = apply(cue("put", { sets: [{ name: "no_answer", rows: [[{ k: "n", t: "1" }, { k: "n", t: "2" }]] }] }));
    assert.ok(put.ok, JSON.stringify(put));
    const titles = host.written.get("no-answer").laid.items.filter((it) => it.part === "/title").map((it) => it.text);
    assert.deepEqual(titles, ["no answer"]);
    // The id, an address and what the teacher is told keep the name's own letters.
    const [pointer] = apply(cue("pointer", { where: "no-answer:0", words: "here" }));
    assert.ok(pointer.ok, JSON.stringify(pointer));
    const said = JSON.stringify(board.report());
    assert.match(said, /no-answer/);
    assert.doesNotMatch(said, /no answer/);
  });

  test("a name with no underscore is drawn as it is", () => {
    const { host, apply } = opened({ kind: "function", params: [] });
    apply(cue("put", { sets: [{ name: "stones", rows: [[{ k: "n", t: "1" }, { k: "n", t: "2" }]] }] }));
    assert.deepEqual(host.written.get("stones").laid.items.filter((it) => it.part === "/title").map((it) => it.text), ["stones"]);
  });
});
