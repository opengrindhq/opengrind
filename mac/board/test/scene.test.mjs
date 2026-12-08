import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { describe, test } from "node:test";

import { parseScene } from "../src/scene.js";

describe("parseScene", () => {
  test("reads .excalidraw JSON and the parsed object", async () => {
    const text = await readFile(new URL("./fixtures/array-and-tree.excalidraw", import.meta.url), "utf8");
    assert.equal(parseScene(text).elements.length, 24);
    assert.equal(parseScene(JSON.parse(text)).elements.length, 24);
  });

  test("fills in files and appState", () => {
    assert.deepEqual(parseScene({ elements: [] }), { elements: [], files: {}, appState: {} });
  });

  test("rejects what isn't a scene", () => {
    assert.throws(() => parseScene("{"), /not JSON/);
    assert.throws(() => parseScene("[]"), /must be an object/);
    assert.throws(() => parseScene(null), /must be an object/);
    assert.throws(() => parseScene({ type: "excalidrawlib", elements: [] }), /not "excalidraw"/);
    assert.throws(() => parseScene({ elements: {} }), /elements must be an array/);
  });
});
