// Makes page/glyphs.json: the outline of every character the sketch font (Excalifont) draws, for page/sketch.js, which
// draws the system look on the reading page without a browser. A page may load no font (its content policy says so),
// so its words are drawn as these outlines.
//
//   node tools/glyphs.mjs           write glyphs.json
//   node tools/glyphs.mjs --check   fail if glyphs.json differs from what the font files give
//
// Outlines are SVG path data in font units, y up, from the files that ship in the board's folder. Only code points up to
// U+24FF are kept (Latin, punctuation, arrows, maths, shapes); words past them are drawn as the board's measure leaves
// room for, without ink, and page/sketch.js reports them.

import * as fontkit from "fontkit";
import { readFile, readdir, writeFile } from "node:fs/promises";
import path from "node:path";
import { fileURLToPath } from "node:url";

import { FONTS_DIR } from "./metrics.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
export const GLYPHS_FILE = path.resolve(here, "../page/glyphs.json");
const LAST = 0x24ff;

/** The file's text, as it should be. */
export async function glyphsText() {
  const dir = path.join(FONTS_DIR, "Excalifont");
  const files = (await readdir(dir)).filter((name) => name.endsWith(".woff2")).sort();
  const glyphs = new Map();
  let unitsPerEm = null;
  for (const name of files) {
    const font = fontkit.create(await readFile(path.join(dir, name)));
    unitsPerEm ??= font.unitsPerEm;
    for (const codePoint of font.characterSet) {
      if (codePoint > LAST || glyphs.has(codePoint)) continue;
      const glyph = font.glyphForCodePoint(codePoint);
      const d = glyph.path.toSVG().replace(/(\d+\.\d+)/g, (n) => String(Math.round(Number(n))));
      glyphs.set(codePoint, [glyph.advanceWidth, d]);
    }
  }
  const lines = [...glyphs.keys()].sort((a, b) => a - b).map((cp) => `  "${cp}": ${JSON.stringify(glyphs.get(cp))}`);
  return `{\n "made": "by mac/board/tools/glyphs.mjs from the shipped Excalifont files; do not edit",\n "unitsPerEm": ${unitsPerEm},\n "glyphs": {\n${lines.join(",\n")}\n }\n}\n`;
}

/** Why glyphs.json is out of date, or null. */
export async function glyphsProblem() {
  const want = await glyphsText();
  const have = await readFile(GLYPHS_FILE, "utf8").catch(() => "");
  return have === want ? null : "page/glyphs.json differs from the font files: run node tools/glyphs.mjs";
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  if (process.argv.includes("--check")) {
    const problem = await glyphsProblem();
    if (problem) {
      console.error(problem);
      process.exit(1);
    }
  } else {
    await writeFile(GLYPHS_FILE, await glyphsText());
  }
}
