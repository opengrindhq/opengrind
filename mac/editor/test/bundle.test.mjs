// Checks the committed build output, the files the app actually ships.

import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";
import vm from "node:vm";

const dir = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../../../shared/web/editor");
const read = (name) => readFile(path.join(dir, name), "utf8");

describe("committed bundle", () => {
  test("index.html loads editor.js as a classic script next to it", async () => {
    const html = await read("index.html");
    const scripts = [...html.matchAll(/<script\b([^>]*)>/g)].map((m) => m[1].trim());
    assert.deepEqual(scripts, ['src="editor.js"']);
    assert.match(html, /<div id="editor"><\/div>/);
  });

  test("index.html forbids network access", async () => {
    const html = await read("index.html");
    const csp = html.match(/http-equiv="Content-Security-Policy" content="([^"]+)"/)?.[1];
    assert.ok(csp, "has a CSP");
    assert.match(csp, /default-src 'none'/);
    assert.doesNotMatch(html, /\b(?:src|href)="(?:https?:)?\/\//, "no remote resources");
  });

  test("editor.js parses as a classic script", async () => {
    const code = await read("editor.js");
    assert.doesNotThrow(() => new vm.Script(code, { filename: "editor.js" }));
    assert.doesNotMatch(code.slice(0, 200), /^\s*(?:import|export)\b/m, "not an ES module");
  });

  test("scrollbars.js parses as a classic script on its own", async () => {
    const code = await read("scrollbars.js");
    assert.doesNotThrow(() => new vm.Script(code, { filename: "scrollbars.js" }));
    assert.ok(Buffer.byteLength(code) < 8_000, "the fading scroll bars are a small script, with nothing bundled in");
  });

  test("editor.js and scrollbars.js have no network, eval or worker use", async () => {
    const code = (await read("editor.js")) + (await read("scrollbars.js"));
    for (const pattern of [/\bfetch\(/, /XMLHttpRequest/, /WebSocket/, /\bimport\(/, /new Worker/, /\beval\(/, /new Function\(/]) {
      assert.doesNotMatch(code, pattern);
    }
  });

  test("editor.js stays a reasonable size", async () => {
    const bytes = Buffer.byteLength(await read("editor.js"));
    assert.ok(bytes < 1_200_000, `editor.js is ${bytes} bytes; a jump means an unintended dependency got bundled`);
  });

  test("every bundled package's licence is shipped", async () => {
    const notices = await read("THIRD_PARTY_LICENSES.txt");
    for (const name of ["@codemirror/view", "@codemirror/state", "@lezer/python", "@replit/codemirror-vim", "style-mod"]) {
      assert.match(notices, new RegExp(`^${name.replace("/", "\\/")}@\\d`, "m"), name);
    }
  });
});
