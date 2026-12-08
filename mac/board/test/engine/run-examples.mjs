// The four run views of formats/examples, as stored runs with the facts a page would give: what the run tests and the
// conformance stand-ins use until the reference's cases land.

import { readFileSync } from "node:fs";
import path from "node:path";

import { ROOT } from "./validate.mjs";

const read = (file) => JSON.parse(readFileSync(path.join(ROOT, "formats/examples", file), "utf8"));

/** Each example: its trace, the run view the format shows, the test's args and answer and the question's params. */
export const EXAMPLES = [
  { name: "daily-temperatures", params: { temperatures: "list<int>" }, args: { temperatures: [50, 52, 49, 55, 51] }, expected: [1, 2, 1, 0, 0] },
  { name: "two-sum", params: { nums: "list<int>", target: "int" }, args: { nums: [5, -2, 8, 1], target: 9 }, expected: [2, 3] },
  { name: "islands", params: { grid: "grid<char>" }, args: { grid: [["1", "1", "0", "0"], ["0", "0", "1", "0"], ["0", "0", "0", "1"]] }, expected: 3 },
  { name: "diameter", params: { root: "tree<int>" }, args: { root: [4, 6, null, 1, 9, null, null, 2, 8] }, expected: 3 },
].map((e) => {
  const trace = read(`traces/${e.name}.json`);
  const view = read(`figures/run-view-${e.name}.json`);
  const { solution, ...walk } = view.data.run;
  const run = { solution, test: view.data.test, args: e.args, expected: e.expected, walk, trace };
  const facts = {
    kind: "function",
    params: Object.entries(e.params).map(([name, type]) => ({ name, type, passed: true, figure: null })),
    example: { id: view.data.test, args: e.args, out: e.expected },
    tests: [view.data.test],
    solutions: [solution],
    runs: [{ solution, test: view.data.test, steps: 2, by: walk.steps, ...(walk.fn ? { fn: walk.fn } : {}), shows: (view.figures ?? [view]).map((f) => f.id) }],
  };
  return { ...e, trace, view, run, facts };
});
