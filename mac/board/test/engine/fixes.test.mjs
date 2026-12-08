// A refused cue's fix keeps what the cue asked for, or says it is not sure (formats/figure.json refusal.fixes): a mark over
// two figures keeps its words on each, and is then not sure. The session is the conformance set's own list input.

import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";

import { createBoard } from "../../src/engine/board.js";
import { fakeHost, fakeLayout, fakePlaceMarks } from "./board-fakes.mjs";
import { ROOT } from "./validate.mjs";

const cases = JSON.parse(readFileSync(path.join(ROOT, "jobs/verify/conformance/board/cases.json"), "utf8")).cases;
const session = cases.find((c) => c.what.startsWith("a cue's effects")).session;
const n = (t) => ({ k: "n", t });
const cue = (verb, text, args) => ({ verb, text, args });

test("a mark over two figures keeps its words on each figure's mark, and is not sure", () => {
  const board = createBoard({ layout: fakeLayout, placeMarks: fakePlaceMarks(), check: () => [], host: fakeHost() });
  board.open({ room: "lesson", facts: session.facts, figures: [], values: {} });
  board.apply({ text: "", cues: [cue("see", "see a", { scope: null, name: "a" }), cue("put", "put a = 1 2 3 named b", { sets: [{ name: "a", rows: [[n("1"), n("2"), n("3")]] }], named: "b" })] }, 1);
  const tried = (verb, args) => board.apply({ text: "", cues: [cue(verb, `${verb} …`, args)] }, 2).results[0].fix;
  assert.deepEqual(tried("pointer", { where: ["a:a.0", "b:b.1"], words: "look" }), { cue: 'pointer a:a.0 "look"; pointer b:b.1 "look"', sure: false });
  assert.deepEqual(tried("highlight", { where: ["a:a.0", "b:b.1"], words: "look" }), { cue: "highlight a:a.0; highlight b:b.1", sure: false });
  assert.deepEqual(tried("highlight", { where: ["a:a.0", "b:b.1"], tone: "good" }), { cue: "highlight a:a.0 as good; highlight b:b.1 as good", sure: true });
});
