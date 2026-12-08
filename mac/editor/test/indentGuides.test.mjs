import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { Text } from "@codemirror/state";

import { hangColumns, indentColumns, indentLevels } from "../src/indentGuides.js";

describe("indent guides", () => {
  test("columns count spaces, a tab is a whole unit, blank lines have none", () => {
    assert.equal(indentColumns("def f():"), 0);
    assert.equal(indentColumns("    return 1"), 4);
    assert.equal(indentColumns("\tx"), 4);
    assert.equal(indentColumns("  \t x"), 7);
    assert.equal(indentColumns(""), null);
    assert.equal(indentColumns("      "), null);
  });

  test("two-space indentation has a guide per two columns", () => {
    const doc = Text.of(["class A {", "  f() {", "    return 1;", "  }", "}"]);
    assert.deepEqual(indentLevels(doc, 1, doc.lines, 2), [0, 1, 2, 1, 0]);
    assert.equal(hangColumns("  x", 2), 4);
  });

  test("a blank line inside a block keeps its guides; one after the block drops them", () => {
    const doc = Text.of([
      "def max_profit(prices):",
      "    lowest = prices[0]",
      "",
      "    for price in prices:",
      "        best = max(best, price - lowest)",
      "",
      "    return best",
      "",
      "print(1)",
    ]);
    assert.deepEqual(indentLevels(doc, 1, doc.lines), [0, 1, 1, 1, 2, 1, 1, 0, 0]);
  });

  test("a range in the middle of the document looks outside it for blank lines", () => {
    const doc = Text.of(["class A {", "    void f() {", "", "        g();", "    }", "}"]);
    assert.deepEqual(indentLevels(doc, 3, 3), [1]);
  });

  test("a wrapped line goes on one level past its own indent", () => {
    assert.equal(hangColumns("def f():"), 4);
    assert.equal(hangColumns("        return self._spot_name(spot)"), 12);
    assert.equal(hangColumns(""), 0);
    assert.equal(hangColumns("    "), 0);
  });
});
