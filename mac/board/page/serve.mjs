// The reading page's drawer for the page builder (jobs/verify/written_figures.py): one JSON request a line on stdin,
// {figure, id, label, at?, wide?}, one JSON answer a line on stdout, {svg, width, height, stages, problems}. One process serves a whole
// build, so the engine loads once.
//
// mac/board/build.mjs bundles this with the engine, rough.js and the glyphs into jobs/verify/sketch.mjs, the file the
// page builder runs: building pages needs Node and nothing installed.

import { createInterface } from "node:readline";

import { sketch } from "./sketch.js";

const lines = createInterface({ input: process.stdin });
for await (const line of lines) {
  if (!line.trim()) continue;
  let answer;
  try {
    const { figure, id, label, at, values, figures, wide } = JSON.parse(line);
    const got = sketch(figure, { id, label, ...(typeof at === "string" ? { at } : {}), ...(wide === true ? { wide } : {}), ...(values ? { values } : {}), ...(Array.isArray(figures) ? { figures } : {}) });
    const problems = [...got.problems, ...(got.missing?.length ? [`the sketch font has no ${got.missing.join(" ")}: say it in other words`] : [])];
    answer = { svg: got.svg ?? null, width: got.width ?? null, height: got.height ?? null, ...(got.stages ? { stages: got.stages } : {}), problems };
  } catch (error) {
    answer = { svg: null, problems: [`the board's engine failed on it: ${String(error.message).split("\n")[0]}`] };
  }
  process.stdout.write(`${JSON.stringify(answer)}\n`);
}
