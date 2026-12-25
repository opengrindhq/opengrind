// The reading page's drawer for a run (page/run.js): a figure of a run drawn at every step, each step a stage of one SVG.

import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";
import { fileURLToPath } from "node:url";

import { sketchRun } from "../../page/run.js";

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../../../..");
const read = (p) => JSON.parse(readFileSync(path.join(ROOT, p), "utf8"));

const trace = read("formats/examples/traces/two-sum.json");
const run = { solution: "one-pass-lookup", test: "example-1", args: { nums: [5, -2, 8, 1], target: 9 }, expected: [2, 3], walk: { steps: "loop", loop: 0 }, trace };
const facts = {
  kind: "function",
  params: [{ name: "nums", type: "list<int>", passed: true }, { name: "target", type: "int", passed: true }],
  example: { id: "example-1", args: run.args, out: [2, 3] },
  tests: ["example-1"],
  solutions: ["one-pass-lookup"],
};
// The stored run view of the same run, as a writer's figure: the list with i, the table with what each step wrote.
const written = { ...read("formats/examples/figures/run-view-two-sum.json"), id: "walk", made: "writer", look: "sketch" };

const stagesOf = (svg) => (/data-stages="([^"]*)"/.exec(svg)?.[1] ?? "").split(" ").filter(Boolean);

test("a writer's figure of a run is drawn at every step of the run, as stages of one SVG", () => {
  const got = sketchRun({ figure: written, facts, runs: [run], id: "f1", label: "Two Sum, one pass" });
  assert.deepEqual(got.problems, []);
  assert.deepEqual(got.stages, ["step-0", "step-1", "step-2", "step-3", "step-4"]);
  assert.deepEqual(stagesOf(got.svg), got.stages);
  // Parts that come and go (i's pointer, the table's entries) are tagged with the steps they show at.
  assert.match(got.svg, /<g data-in="1"/);
  assert.match(got.svg, /role="img" aria-label="Two Sum, one pass"/);
});

test("the run view code makes by rule is drawn the same way, in the sketch look", () => {
  const got = sketchRun({ run: { solution: "one-pass-lookup", test: "example-1" }, facts, runs: [run], id: "f2", label: "run" });
  assert.deepEqual(got.problems, []);
  assert.equal(got.stages.length, 5);
  assert.match(got.svg, /^<svg class="sd sketch"/);
});

test("it is the same every time", () => {
  const a = sketchRun({ figure: written, facts, runs: [run], id: "f1", label: "x" }).svg;
  assert.equal(a, sketchRun({ figure: written, facts, runs: [run], id: "f1", label: "x" }).svg);
});

test("a run the page holds no trace of is a problem, not a drawing", () => {
  const got = sketchRun({ figure: written, facts, runs: [], id: "f1", label: "x" });
  assert.equal(got.svg, undefined);
  assert.match(got.problems[0], /unbound-name/);
});

test("the map's arrow is drawn: the hand font has the arrows and signs a run's words use", () => {
  const glyphs = read("mac/board/page/glyphs.json").glyphs;
  for (const ch of ["→", "≤", "≥", "∞"]) assert.ok(glyphs[ch.codePointAt(0)], ch);
});

test("a kept mark stays on what it named before at a step whose when fails", () => {
  const crossed = {
    format: 1, id: "crossed", form: "row", made: "writer", look: "sketch", title: "nums",
    data: { test: "example-1", given: { two: 2 }, run: { solution: "one-pass-lookup", steps: "loop", loop: 0 } },
    row: { index: true, strips: [{ id: "nums", from: { each: "{{run.nums}}" } }] },
    marks: [{ id: "big", kind: "cross", at: ["nums.{{run.i}}"], keep: true, when: { left: "{{run.value}}", is: "gt", right: "{{given.two}}" } }],
  };
  const got = sketchRun({ figure: crossed, facts, runs: [run], id: "f3", label: "x" });
  assert.deepEqual(got.problems, []);
  // 5 at step 1 and 8 at step 3 are crossed; at step 4 the value 1 is not, and both earlier crosses still show there.
  const last = got.svg.split("<g ").filter((g) => /^data-in="[13]"/.test(g));
  assert.ok(last.length > 0, "the crosses are staged");
  assert.ok(last.every((g) => !/data-out=/.test(g)), "no cross leaves before the end: " + last.map((g) => g.slice(0, 40)).join(" | "));
});

test("say writes a sentence under the picture at each step, the first entry whose when holds, read at that step", () => {
  const said = {
    format: 1, id: "said", form: "row", made: "writer", look: "sketch", title: "nums",
    data: { test: "example-1", given: { two: 2 }, run: { solution: "one-pass-lookup", steps: "loop", loop: 0 } },
    row: { index: true, strips: [{ id: "nums", from: { each: "{{run.nums}}" } }] },
    say: {
      start: "Nothing is seen yet.",
      steps: [
        { text: "{{run.value}} is big.", when: { left: "{{run.value}}", is: "gt", right: "{{given.two}}" } },
        { text: "{{run.value}} is small." },
      ],
    },
  };
  const got = sketchRun({ figure: said, facts, runs: [run], id: "f4", label: "x" });
  assert.deepEqual(got.problems, []);
  assert.deepEqual(got.said, ["Nothing is seen yet.", "5 is big.", "-2 is small.", "8 is big.", "1 is small."]);
  // Each step's sentence is its own staged group under the picture, so the picture's height holds the longest.
  const plain = sketchRun({ figure: { ...said, say: undefined }, facts, runs: [run], id: "f4", label: "x" });
  assert.ok(got.height > plain.height);
  assert.equal(plain.said, undefined);
});

test("the last step keeps its sentence when a figure's title names a variable of a function that has returned", () => {
  const frames = [
    { enter: { fn: "main", args: [["n", 2]], text: "main(2)" }, line: 9, read: ["n"] },
    { enter: { fn: "f", args: [["n", 2]], text: "f(2)" }, line: 1, read: ["n"], set: { half: 1 } },
    { line: 2, loop: 0, set: { half: 2 } },
    { line: 2, loop: 1, set: { half: 3 } },
    { line: 3, exit: 3 },
    { line: 10, exit: 3 },
  ];
  const nested = { solution: "s", test: "t", args: { n: 2 }, expected: 3, walk: { steps: "loop", loop: 0, fn: "f" }, trace: { format: 1, entry: "main", language: "python", frames, result: 3 } };
  const known = { kind: "function", params: [{ name: "n", type: "int", passed: true }], example: { id: "t", args: nested.args, out: 3 }, tests: ["t"], solutions: ["s"] };
  const figure = {
    format: 1, id: "ends", form: "row", made: "writer", look: "sketch", title: "half",
    data: { test: "t", run: { solution: "s", steps: "loop", loop: 0, fn: "f" } },
    row: { strips: [{ id: "half", cells: [{ text: "{{run.half}}" }] }] },
    say: { start: "Before.", steps: [{ text: "half is {{run.half}}." }] },
  };
  const got = sketchRun({ figure, facts: known, runs: [nested], id: "f5", label: "x" });
  assert.deepEqual(got.problems, []);
  assert.deepEqual(got.said, ["Before.", "half is 2.", "half is 2."]);
});
