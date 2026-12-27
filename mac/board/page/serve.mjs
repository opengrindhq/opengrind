// The reading page's drawer for the page builder (jobs/verify/written_figures.py): one JSON request a line on stdin,
// {figure, id, label, at?, wide?, facts?} or, for a run, {figure? | run, facts, runs, id, label}, one JSON answer a line on stdout,
// {svg, width, height, stages, problems}. With words: true in place of a label, the answer also has the figure's caption and alt
// with their values filled in, and the SVG is named by them (page/words.js). One process serves a whole build, so the engine
// loads once.
//
// mac/board/build.mjs bundles this with the engine, rough.js and the glyphs into jobs/verify/sketch.mjs, the file the
// page builder runs: building pages needs Node and nothing installed.

import { createInterface } from "node:readline";

import { sketchRun } from "./run.js";
import { drawLaid, lay } from "./sketch.js";
import { wordsOf } from "./words.js";

/** The last few figures laid out. A story asks for its system's map once for each step, and laying it out is nearly all the work. */
const KEPT = 8;
const kept = new Map();
function laidOut(figure, options) {
  const key = JSON.stringify([figure, options]);
  const laid = kept.get(key) ?? lay(figure, options);
  kept.delete(key);
  kept.set(key, laid);
  if (kept.size > KEPT) kept.delete(kept.keys().next().value);
  return laid;
}

const lines = createInterface({ input: process.stdin });
for await (const line of lines) {
  if (!line.trim()) continue;
  let answer;
  try {
    const { figure, id, label: given, words, at, values, figures, wide, run, facts, runs } = JSON.parse(line);
    const said = words === true ? wordsOf(figure, { facts, values, runs }) : null;
    const label = said ? said.label : given;
    let got;
    if (run || figure?.data?.run) {
      // A figure of a run, or the run view of a run, drawn at every step of it (page/run.js).
      got = sketchRun({ figure, run, facts, runs, values, figures, id, label });
    } else {
      const laid = laidOut(figure, { ...(values ? { values } : {}), ...(Array.isArray(figures) ? { figures } : {}), ...(wide === true ? { wide } : {}), ...(facts ? { facts } : {}) });
      got = drawLaid(laid, { id, label, ...(typeof at === "string" ? { at } : {}) });
    }
    const problems = [...(said?.problems ?? []), ...got.problems, ...(got.missing?.length ? [`the sketch font has no ${got.missing.join(" ")}: say it in other words`] : [])];
    // A figure whose words can't be filled is refused, never shown with a raw placeholder.
    answer = { svg: said?.problems.length ? null : (got.svg ?? null), width: got.width ?? null, height: got.height ?? null, ...(got.stages ? { stages: got.stages } : {}), ...(said ? { caption: said.caption, alt: said.alt } : {}), problems };
  } catch (error) {
    answer = { svg: null, problems: [`the board's engine failed on it: ${String(error.message).split("\n")[0]}`] };
  }
  process.stdout.write(`${JSON.stringify(answer)}\n`);
}
