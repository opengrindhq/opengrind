// A figure's caption, alt and label with their values filled in (page/words.js), and the drawer's answer that carries them.

import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { test } from "node:test";
import { fileURLToPath } from "node:url";

import { wordsOf } from "../../page/words.js";

const facts = {
  params: [{ name: "grid", type: "list<list<int>>" }, { name: "word", type: "string" }],
  example: { id: "example-1", args: { grid: [[3, 1], [4, 12345]], word: "abc" }, out: [7, 8] },
};
const figure = {
  format: 1, id: "case", form: "row", look: "sketch", title: "A row for {{in.word}}",
  data: { given: { two: 2, list: [5, 6] }, derive: [{ name: "twice", formula: "two + two" }] },
  row: { strips: [{ id: "a", cells: [{ text: "{{in.grid[1][1]}}" }] }] },
};

test("a caption and an alt read the case, the given values, the answer and the estimates, written as the picture writes them", () => {
  const got = wordsOf({
    ...figure,
    caption: "{{in.grid[1][1]}} in {{in.grid.$len}} rows, {{given.list[1]}} and {{given.twice}}, gives {{out}}.",
    alt: "{{reads}} reads of {{in.word.$len}} letters.",
  }, { facts: { ...facts, formulas: [{ id: "reads" }] }, values: { estimates: { reads: 1200 }, estimateTexts: { reads: "1,200/s" } } });
  assert.deepEqual(got, {
    caption: "12,345 in 2 rows, 6 and 4, gives [7, 8].", alt: "1,200/s reads of 3 letters.",
    label: "12,345 in 2 rows, 6 and 4, gives [7, 8].", problems: [],
  });
});

test("with no caption the label is the title, filled, and the caption stays empty", () => {
  const got = wordsOf(figure, { facts });
  assert.deepEqual(got, { caption: "", alt: "", label: "A row for abc", problems: [] });
});

test("the words read as at the first stage, with the values its first group gives", () => {
  const staged = { ...figure, caption: "{{given.two}}, then {{given.twice}}",
    reveal: [{ id: "a", role: "example", given: { two: 3 } }, { id: "b", role: "answer", given: { two: 9 } }] };
  assert.equal(wordsOf(staged, { facts }).caption, "3, then 6");
});

test("a run's figure reads its run's own test, not the example in view", () => {
  const bound = { ...figure, caption: "{{in.word}} gives {{out}}", data: { test: "trap", run: { solution: "scan" } } };
  const runs = [{ solution: "scan", test: "example-1", args: { word: "no" }, expected: 0 }, { solution: "scan", test: "trap", args: { word: "yes" }, expected: 1 }];
  assert.equal(wordsOf(bound, { facts, runs }).caption, "yes gives 1");
});

test("a placeholder with no value is a problem that names it", () => {
  for (const [caption, said] of [
    ["{{given.nope}}", /its caption can't be filled: nothing is given by the name nope/],
    ["{{given.list[7]}}", /its caption can't be filled: \{\{given\.list\[7\]\}\} has no value/],
    ["{{in.other}}", /no argument named other/],
    ["{{run.i}}", /its caption can't be filled/],
    ["{{given.two}", /never closed/],
  ]) assert.match(wordsOf({ ...figure, caption }, { facts }).problems[0] ?? "", said, caption);
});

test("the drawer answers with the filled words and names the drawing by them, and draws nothing it can't fill", () => {
  const ask = (caption) => JSON.stringify({ figure: { ...figure, caption, alt: "The word {{in.word}}." }, id: "f1", words: true, facts });
  const out = spawnSync(process.execPath, [fileURLToPath(new URL("../../../../jobs/verify/sketch.mjs", import.meta.url))],
    { input: `${ask("From {{in.word}}")}\n${ask("From {{given.nope}}")}\n`, encoding: "utf8" });
  const [good, bad] = out.stdout.trim().split("\n").map((line) => JSON.parse(line));
  assert.deepEqual([good.caption, good.alt, good.problems], ["From abc", "The word abc.", []]);
  assert.match(good.svg, /aria-label="From abc"/);
  assert.equal(bad.svg, null);
  assert.match(bad.problems[0], /its caption can't be filled/);
});
