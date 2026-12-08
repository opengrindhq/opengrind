// Checks the committed build output, the files the app actually ships. OPENGRIND_BOARD_DIR points
// it at a scratch build instead (node build.mjs --out DIR).

import assert from "node:assert/strict";
import { readFile, readdir } from "node:fs/promises";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";
import vm from "node:vm";

const testDir = path.dirname(fileURLToPath(import.meta.url));
const dir = process.env.OPENGRIND_BOARD_DIR ? path.resolve(process.env.OPENGRIND_BOARD_DIR) : path.resolve(testDir, "../../../shared/web/board");

// board.js's size cap. The bundle is committed, so its size is a review signal: a jump past the cap
// means an unintended dependency got bundled. Raise the cap only for code that belongs in the board,
// to just above the new size.
const CAP = 2_140_000;
const read = (name) => readFile(path.join(dir, name), "utf8");

describe("committed bundle", () => {
  test("index.html loads board.js as a classic script and board.css next to it", async () => {
    const html = await read("index.html");
    const scripts = [...html.matchAll(/<script\b([^>]*)>/g)].map((m) => m[1].trim());
    assert.deepEqual(scripts, ['src="board.js"']);
    assert.match(html, /<link rel="stylesheet" href="board.css">/);
    assert.match(html, /<div id="board"><\/div>/);
  });

  test("index.html forbids network access", async () => {
    const html = await read("index.html");
    const csp = html.match(/http-equiv="Content-Security-Policy" content="([^"]+)"/)?.[1];
    assert.ok(csp, "has a CSP");
    assert.match(csp, /default-src 'none'/);
    assert.match(csp, /font-src 'self'/);
    assert.doesNotMatch(csp, /https?:/);
    assert.doesNotMatch(html, /\b(?:src|href)="(?:https?:)?\/\//, "no remote resources");
  });

  test("board.js parses as a classic script", async () => {
    const code = await read("board.js");
    assert.doesNotThrow(() => new vm.Script(code, { filename: "board.js" }));
    assert.doesNotMatch(code.slice(0, 200), /^\s*(?:import|export)\b/m, "not an ES module");
  });

  test("board.js sets the asset path before Excalidraw needs it, and keeps the phone layout off", async () => {
    const code = await read("board.js");
    assert.match(code, /EXCALIDRAW_ASSET_PATH=new URL\("\.\/",document\.baseURI\)\.href/);
    assert.match(code, /"isMobileBreakpoint",\(\)=>!1/);
  });

  test("board.js copies a settled word's cached picture at a whole screen pixel", async () => {
    const code = await read("board.js");
    assert.match(code, /\.element\.type==="text"&&!\w+\.imageSmoothingEnabled\)\{let \w+=\w+\.getTransform\(\);[^}]*Math\.round\(/);
  });

  test("the trimmed parts are gone", async () => {
    const code = await read("board.js");
    assert.doesNotMatch(code, /"Comment ça marche|Bienvenue/, "no other languages");
    assert.ok(Buffer.byteLength(code) < CAP, `board.js is ${Buffer.byteLength(code)} bytes; a jump means an unintended dependency got bundled`);
  });

  test("the drawing fonts ship, Xiaolai and Assistant don't", async () => {
    const families = (await readdir(path.join(dir, "fonts"))).sort();
    assert.deepEqual(families, ["Cascadia", "ComicShanns", "Excalifont", "Kalam", "Liberation", "Lilita", "Nunito", "Virgil"]);
    const css = await read("board.css");
    assert.doesNotMatch(css, /fonts\/Assistant/);
  });

  test("board.css ends with the app's own styles", async () => {
    const css = await read("board.css");
    assert.ok(css.indexOf("--opengrind-panel") > css.indexOf(".excalidraw{--theme-filter"), "opengrind.css comes after Excalidraw's");
  });

  test("every bundled package's licence and the fonts' are shipped", async () => {
    const notices = await read("THIRD_PARTY_LICENSES.txt");
    for (const name of ["@excalidraw/excalidraw", "react", "react-dom", "roughjs", "perfect-freehand", "jotai"]) {
      assert.match(notices, new RegExp(`^${name.replace("/", "\\/")}@\\d`, "m"), name);
    }
    assert.match(notices, /SIL OPEN FONT LICENSE Version 1\.1/);
    assert.match(notices, /^Excalifont, by/m);
    assert.match(notices, /^Kalam, by/m);
  });

  test("the picture library's notice ships", async () => {
    const notices = await read("THIRD_PARTY_LICENSES.txt");
    assert.match(notices, /The pictures \(pictures\/pictures\.json\)/);
  });
});
