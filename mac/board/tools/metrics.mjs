// Makes src/engine/layout/metrics.json: the advance of every character of the three fonts the board
// draws in, read from the font files that ship in the page's folder.
//
//   node tools/metrics.mjs           write metrics.json
//   node tools/metrics.mjs --check   fail if metrics.json differs from what the fonts give
//
// Text width is never asked of the platform: layout is a pure function, the same in
// node, on the Mac and on Windows. The engine names its fonts by role: hand, mono and sketch. Which font
// files give each role is said here, for this tool, and in the ink skin, which draws in them.
//
// Advances are in font units; a font's unitsPerEm turns them into ems. The format: per role, runs of
// consecutive code points, each either [start, count, advance] when every one has the same advance,
// or [start, [advance, advance, ...]]. A code point in no run is one the font can't draw.

import * as fontkit from "fontkit";
import { readFile, readdir, writeFile } from "node:fs/promises";
import path from "node:path";
import { fileURLToPath } from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));
export const FONTS_DIR = path.resolve(here, "../../../shared/web/board/fonts");
export const METRICS_FILE = path.resolve(here, "../src/engine/layout/metrics.json");

/** Which shipped font folder gives each role. */
const ROLES = { hand: "Nunito", mono: "Cascadia", sketch: "Excalifont" };

/** A stretch of equal advances at least this long is written as one [start, count, advance]. */
const SAME_RUN = 4;

async function roleMetrics(dir) {
  const files = (await readdir(dir)).filter((name) => name.endsWith(".woff2")).sort();
  if (!files.length) throw new Error(`no .woff2 files in ${dir}`);
  const advances = new Map();
  let head = null;
  for (const name of files) {
    const font = fontkit.create(await readFile(path.join(dir, name)));
    const facts = { unitsPerEm: font.unitsPerEm, ascent: font.ascent, descent: font.descent };
    if (head && JSON.stringify(head) !== JSON.stringify(facts)) throw new Error(`${name}: its metrics differ from the other files of ${dir}`);
    head = facts;
    for (const codePoint of font.characterSet) {
      const advance = font.glyphForCodePoint(codePoint).advanceWidth;
      if (advances.has(codePoint) && advances.get(codePoint) !== advance) {
        throw new Error(`${name}: U+${codePoint.toString(16)} has two advances across the files of ${dir}`);
      }
      advances.set(codePoint, advance);
    }
  }
  return { ...head, files: files.length, runs: runs(advances) };
}

/** The advances as runs of consecutive code points, smallest first. */
function runs(advances) {
  const points = [...advances.keys()].sort((a, b) => a - b);
  const out = [];
  let i = 0;
  while (i < points.length) {
    let end = i;
    while (end + 1 < points.length && points[end + 1] === points[end] + 1) end += 1;
    // points[i..end] are consecutive: split into stretches of one advance and mixed stretches.
    let mixed = null;
    let j = i;
    while (j <= end) {
      let k = j;
      while (k + 1 <= end && advances.get(points[k + 1]) === advances.get(points[j])) k += 1;
      if (k - j + 1 >= SAME_RUN) {
        if (mixed) out.push(mixed), (mixed = null);
        out.push([points[j], k - j + 1, advances.get(points[j])]);
      } else {
        for (let m = j; m <= k; m += 1) {
          if (!mixed) mixed = [points[m], []];
          mixed[1].push(advances.get(points[m]));
        }
      }
      j = k + 1;
    }
    if (mixed) out.push(mixed);
    i = end + 1;
  }
  return out;
}

/** The text of metrics.json, as the fonts in `fontsDir` give it. */
export async function metricsText(fontsDir = FONTS_DIR) {
  const fonts = {};
  for (const [role, folder] of Object.entries(ROLES)) fonts[role] = await roleMetrics(path.join(fontsDir, folder));
  const lines = [];
  for (const [role, font] of Object.entries(fonts)) {
    const runLines = font.runs.map((run) => `        ${JSON.stringify(run)}`).join(",\n");
    lines.push(
      `    ${JSON.stringify(role)}: {\n` +
        `      "unitsPerEm": ${font.unitsPerEm}, "ascent": ${font.ascent}, "descent": ${font.descent}, "files": ${font.files},\n` +
        `      "runs": [\n${runLines}\n      ]\n    }`,
    );
  }
  return `{\n  "metrics": 1,\n  "made": "by mac/board/tools/metrics.mjs from the shipped font files; do not edit",\n  "fonts": {\n${lines.join(",\n")}\n  }\n}\n`;
}

/** "" when metrics.json matches the fonts, else what is wrong. */
export async function metricsProblem() {
  let committed = "";
  try {
    committed = await readFile(METRICS_FILE, "utf8");
  } catch {
    return `${path.relative(process.cwd(), METRICS_FILE)} is missing; run node tools/metrics.mjs`;
  }
  return committed === (await metricsText()) ? "" : `${path.relative(process.cwd(), METRICS_FILE)} differs from the shipped fonts; run node tools/metrics.mjs`;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  if (process.argv.includes("--check")) {
    const problem = await metricsProblem();
    if (problem) {
      console.error(problem);
      process.exitCode = 1;
    } else console.log("metrics.json matches the fonts.");
  } else {
    await writeFile(METRICS_FILE, await metricsText());
    console.log(`Wrote ${path.relative(process.cwd(), METRICS_FILE)}`);
  }
}
