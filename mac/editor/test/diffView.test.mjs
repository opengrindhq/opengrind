import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { DIFF_CSS, checkDiffMode, diffTitle } from "../src/diffView.js";

describe("diff view", () => {
  test("the layouts are unified and side by side", () => {
    assert.equal(checkDiffMode("unified"), "unified");
    assert.equal(checkDiffMode("split"), "split");
    assert.throws(() => checkDiffMode("sideBySide"), TypeError);
  });

  test("the bar names the file, its folder and what happened to it", () => {
    assert.deepEqual(diffTitle("src/clinic/api.js", "a", "b"), { name: "api.js", folder: "src/clinic", kind: "Changed", canRevert: true });
    assert.deepEqual(diffTitle("notes.md", null, "x"), { name: "notes.md", folder: "", kind: "New file", canRevert: true });
    assert.deepEqual(diffTitle("old.py", "x", null), { name: "old.py", folder: "", kind: "Deleted", canRevert: true });
  });

  test("its styles follow the page's light and dark", () => {
    assert.match(DIFF_CSS, /:root\[data-theme="dark"\] \.og-diff/);
    assert.match(DIFF_CSS, /\.og-diff\.og-shown \{ display: flex; \}/);
  });
});
