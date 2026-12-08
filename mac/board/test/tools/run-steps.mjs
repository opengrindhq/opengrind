// Plays runs on the board engine in node, the real layout over a recording host, and reports for each run how long `run`
// and each `step` took and the defect report (defects.mjs) of the figure at every step, so a stepped figure is counted as
// any other laid figure is.
//
//   node test/tools/run-steps.mjs [--pages DIR] [--synthetic] [--room lesson] [--json FILE]
//
// With no flag it plays the four run views of formats/examples. --pages plays every run of every built question page in DIR
// (q/<id>.json with board.runs). --synthetic adds runs made up at the limits: 20 steps, four figures, lists of 40 items (a
// lesson's strip) and of 256 (a trace's most, refused by the strip's limit after the replay and the reads it costs).

import { readFileSync, readdirSync, writeFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { performance } from "node:perf_hooks";

import { createBoard } from "../../src/engine/board.js";
import { check } from "../../src/engine/layout/check.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { fakeHost } from "../engine/board-fakes.mjs";
import { defectsOf, summarize, summaryLines } from "./defects.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(here, "../../../..");

/**
 * A made-up run of `steps` passes over a list of `n` numbers, with a stack, a list filled by position and a map, so the run
 * view holds four figures: f(nums) walks i, pushes i, pops every third pass, sets answer[i] and seen[nums[i]].
 */
export function syntheticRun({ n, steps, solution = `synthetic-${n}-${steps}` }) {
  const nums = Array.from({ length: n }, (_, i) => (i * 37) % 101);
  const frames = [
    { line: 1, enter: { fn: "f", text: "f(…)", args: [["nums", { $: "o1" }]] }, new: { o1: { kind: "list", items: nums } } },
    { line: 2, new: { o2: { kind: "list", items: Array(n).fill(0) } }, set: { answer: { $: "o2" } } },
    { line: 3, new: { o3: { kind: "list", items: [] } }, set: { stack: { $: "o3" } } },
    { line: 4, new: { o4: { kind: "map", entries: [] } }, set: { seen: { $: "o4" } } },
  ];
  let depth = 0;
  for (let i = 0; i < steps; i += 1) {
    frames.push({ line: 5, loop: i, set: { i, x: nums[i % n] } });
    frames.push({ line: 6, set: { [`o2[${i % n}]`]: nums[i % n] * 2 } });
    frames.push({ line: 7, set: { [`o3[${depth}]`]: i } });
    depth += 1;
    if (i % 3 === 2) {
      frames.push({ line: 8, del: [`o3[${depth - 1}]`] });
      depth -= 1;
    }
    frames.push({ line: 9, set: { [`o4[${nums[i % n]}]`]: i } });
  }
  frames.push({ line: 10, exit: { $: "o2" } });
  const trace = { format: 1, solution, test: "given", language: "python", entry: "f", roles: { f: { index: { i: ["nums", "answer"] }, positions: { stack: ["nums"] } } }, frames };
  const run = { solution, test: "given", args: { nums }, expected: null, walk: { steps: "loop", loop: 0 }, trace };
  const facts = { kind: "function", params: [{ name: "nums", type: "list<int>", passed: true, figure: null }], example: { id: "given", args: { nums }, out: null }, tests: ["given"] };
  return { name: solution, run, facts };
}

/** The four run views of formats/examples, as runs with their facts. */
async function examples() {
  const { EXAMPLES } = await import("../engine/run-examples.mjs");
  return EXAMPLES.map((e) => ({ name: e.name, run: e.run, facts: e.facts }));
}

/** Every run of every built page in a folder. */
function pages(dir) {
  const out = [];
  for (const file of readdirSync(dir).filter((f) => f.endsWith(".json")).sort()) {
    const page = JSON.parse(readFileSync(path.join(dir, file), "utf8"));
    for (const run of page.board?.runs ?? []) out.push({ name: `${file.replace(/\.json$/, "")}:${run.solution}:${run.test}`, run, facts: page.board.facts });
  }
  return out;
}

/** Plays one run: run, then step to its end. Returns the times, the steps and each step's defects. */
export function playOne({ name, run, facts }, room = "lesson") {
  const host = fakeHost();
  const board = createBoard({ layout, placeMarks, check, host });
  board.open({ room, facts, figures: [], values: {}, runs: [run] });
  let seq = 0;
  const apply = (text, verb) => board.apply({ text, cues: [{ verb, text, args: {} }] }, (seq += 1));
  const t0 = performance.now();
  const ran = apply(`run ${run.solution} on ${run.test}`, "run");
  const runMs = performance.now() - t0;
  const result = ran.results[0];
  if (!result.ok) return { name, refused: `${result.code}: ${result.hint}`, runMs };
  const id = ran.report.focus;
  const last = ran.report.run.last;
  const stepMs = [];
  const reports = [];
  const defects = () => {
    const written = host.written.get(id);
    reports.push({ form: "run", ...defectsOf(written.laid, written.markItems) });
  };
  defects();
  for (let k = 1; k <= last; k += 1) {
    const s0 = performance.now();
    const out = apply("step", "step");
    stepMs.push(performance.now() - s0);
    if (!out.results[0].ok) return { name, refused: `step ${k}: ${out.results[0].hint}`, runMs };
    defects();
  }
  const members = ran.report.figures.find((f) => f.id === id)?.members ?? [id];
  return { name, figures: members.length, members, steps: last, did: result.did, runMs, stepMs, reports };
}

async function main(argv) {
  const take = (flag) => (argv.includes(flag) ? argv[argv.indexOf(flag) + 1] : undefined);
  const room = take("--room") ?? "lesson";
  const runs = take("--pages") ? pages(path.resolve(take("--pages"))) : await examples();
  if (argv.includes("--synthetic")) for (const n of [8, 40, 256]) runs.push(syntheticRun({ n, steps: 20 }));
  const results = runs.map((r) => playOne(r, room));
  const ms = (v) => `${v.toFixed(1)} ms`;
  for (const r of results) {
    if (r.refused) {
      process.stdout.write(`${r.name}: refused (${r.refused}) after ${ms(r.runMs)}\n`);
      continue;
    }
    const mean = r.stepMs.reduce((a, b) => a + b, 0) / Math.max(1, r.stepMs.length);
    const kinds = Object.entries(r.reports.reduce((acc, rep) => {
      for (const [k, n] of Object.entries(rep.counts)) if (n) acc[k] = (acc[k] ?? 0) + n;
      return acc;
    }, {})).map(([k, n]) => `${k} ${n}`).join(", ");
    process.stdout.write(`${r.name}: ${r.figures} figures (${r.members.join(", ")}), ${r.steps} steps; run ${ms(r.runMs)}, step mean ${ms(mean)}, max ${ms(Math.max(0, ...r.stepMs))}; defects over the steps: ${kinds || "none"}\n`);
  }
  const all = results.flatMap((r) => r.reports ?? []);
  if (all.length) process.stdout.write(`defects, every step of every run:\n${summaryLines(summarize(all)).join("\n")}\n`);
  if (take("--json")) writeFileSync(take("--json"), JSON.stringify(results.map(({ reports, ...r }) => ({ ...r, defects: reports?.map((x) => x.counts) })), null, 1) + "\n");
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main(process.argv.slice(2)).catch((error) => {
    process.stderr.write(`run-steps: ${error.stack}\n`);
    process.exit(1);
  });
}

export { ROOT };
