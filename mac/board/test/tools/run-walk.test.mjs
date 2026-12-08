// Tests of test/tools/run-walk.mjs: the calls a walk of a page's runs makes, and its counts. The browser part is the board
// replay's, tested there.

import assert from "node:assert/strict";
import { mkdtempSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import path from "node:path";
import { test } from "node:test";

import { RUN_MOST, hostCalls, liveCases, totals, walkCalls, yoursCalls, yoursTotals } from "./run-walk.mjs";

const page = {
  id: "q",
  board: {
    facts: { kind: "function", runs: [{ solution: "a", test: "t", steps: 2, by: "loop", shows: ["x"] }, { solution: "b", test: "u", steps: 3, by: "call", fn: "f", shows: ["x"] }] },
    runs: [{ solution: "a", test: "t" }, { solution: "b", test: "u" }],
  },
};

test("a walk opens the page as a lesson with its runs, then runs each and steps it to its last step, a tag a call", () => {
  const { calls, cues } = walkCalls(page);
  assert.equal(calls[0].request.op, "open");
  assert.equal(calls[0].request.room, "lesson");
  assert.deepEqual(calls[0].request.runs, page.board.runs);
  const texts = calls.slice(1).map((c) => c.request.tag.cues[0].text);
  assert.deepEqual(texts, ["run a on t", "step", "step", "run b on u", "step", "step", "step"]);
  assert.deepEqual(calls.slice(1).map((c) => c.request.seq), [1, 2, 3, 4, 5, 6, 7]);
  assert.deepEqual(cues.map((c) => c.seq), [1, 2, 3, 4, 5, 6, 7]);
  assert.ok(cues.every((c) => c.reader === "accepted"));
});

test("the counts add the pages up, and the run line's limit is sheet.json's", () => {
  const view = { cues: 1, cuedOut: 1, edge: 0, smallest: 10 };
  const row = { id: "q", runs: 2, calls: 7, refused: [], noRunLine: 0, runLineMost: 300, runLineOver: 0, runView: view, steps: view };
  const all = totals([row, { ...row, refused: [{ cue: "step" }], runLineMost: 320 }]);
  assert.equal(all.runs, 4);
  assert.equal(all.refused, 1);
  assert.equal(all.runLineMost, 320);
  assert.equal(all.steps.cuedOut, 2);
  assert.equal(RUN_MOST, 320);
});

// The learner's run (--yours).
const kase = (test, before = []) => ({ id: "k", session: { room: "lesson", facts: { runs: [] }, runs: [] }, before, run: { solution: "yours", test, args: { x: 1 }, expected: 2, trace: { format: 1 } } });

test("the host's calls forget before the learner's run and bring it with no walk; a run on values given forgets nothing", () => {
  const ops = (c) => hostCalls(c).map((x) => (x.forget ? `forget ${x.forget}` : `trace ${x.run.solution} on ${x.run.test}`));
  assert.deepEqual(ops(kase("example-2")), ["forget yours", "trace yours on example-2"]);
  assert.deepEqual(ops(kase("given")), ["trace yours on given"]);
  assert.deepEqual(ops(kase("example-2", [{ solution: "yours", test: "example-1" }])), ["trace yours on example-1", "forget yours", "trace yours on example-2"]);
  assert.ok(!("walk" in hostCalls(kase("example-2")).at(-1).run));
});

test("a walk of the learner's run opens, makes the host's calls, runs yours without a test, and steps to the last step", () => {
  const { calls, cues } = yoursCalls(kase("example-2"), 3);
  assert.deepEqual(calls.map((c) => c.request.op), ["open", "trace", "trace", "cue", "cue", "cue", "cue"]);
  assert.equal(calls[0].request.room, "lesson");
  assert.deepEqual(cues.map((c) => c.cue), ["run yours", "step", "step", "step"]);
  assert.deepEqual(calls.filter((c) => c.request.op === "cue").map((c) => c.request.seq), [1, 2, 3, 4]);
  assert.equal(yoursCalls(kase("given"), 1).cues[0].cue, "run yours on given");
});

test("the live cases the walk takes are the runs of yours, a refused call (an error out) aside", () => {
  const dir = mkdtempSync(path.join(tmpdir(), "run-walk-test-"));
  try {
    const file = path.join(dir, "trace.json");
    writeFileSync(file, JSON.stringify({ cases: [
      { id: "a", run: { solution: "yours" }, out: { held: {} } },
      { id: "b", run: { solution: "s" }, out: { held: {} } },
      { id: "c", forget: "yours", out: { holds: [] } },
      { id: "d", run: { solution: "yours" }, out: { error: { code: "bad-request" } } },
      { id: "e", run: { solution: "yours" }, out: { refuse: { code: "unbound-name" } } },
    ] }));
    assert.deepEqual(liveCases(file).map((c) => c.id), ["a", "e"]);
  } finally {
    rmSync(dir, { recursive: true, force: true });
  }
});

test("the learner's counts add the runs up, and a run with no end clause or a mismatch is counted", () => {
  const view = { cues: 2, cuedOut: 1, edge: 0, smallest: 10 };
  const row = { id: "k", held: true, steps: 3, mismatch: null, calls: 4, refused: [], noRunLine: 0, endClause: true, runLineMost: 200, runLineOver: 0, runView: view, stepView: view };
  const all = yoursTotals([row, { ...row, endClause: false, runLineMost: 250 }, { id: "m", held: false, steps: 0, mismatch: "x", calls: 0, refused: [], noRunLine: 0, runLineMost: 0, runLineOver: 0, runView: null, stepView: null }, { id: "n", held: false, steps: 0, mismatch: null, calls: 0, refused: [], noRunLine: 0, runLineMost: 0, runLineOver: 0, runView: null, stepView: null }]);
  assert.equal(all.runs, 4);
  assert.equal(all.held, 2);
  assert.equal(all.mismatch, 1);
  assert.equal(all.notHeld, 1);
  assert.equal(all.noEnd, 1);
  assert.equal(all.runLineMost, 250);
  assert.equal(all.stepView.cuedOut, 2);
});
