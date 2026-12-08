import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { Text } from "@codemirror/state";

import { matchRange } from "../src/find.js";

const doc = Text.of(["def f(x):", "    y = x + 1", "    return y"]);

describe("a Search view hit", () => {
  test("selects the hit in its line", () => {
    // Line 2 starts at 10; "x" is at 8 in it.
    assert.deepEqual(matchRange(doc, 2, 8, 1), { anchor: 18, head: 19 });
  });

  test("a line past the end goes to the last, and a hit past the line's end is cut at it", () => {
    const last = doc.line(3);
    assert.deepEqual(matchRange(doc, 99, 4, 6), { anchor: last.from + 4, head: last.from + 10 });
    assert.deepEqual(matchRange(doc, 1, 7, 50), { anchor: 7, head: 9 });
    assert.deepEqual(matchRange(doc, 1, 40, 2), { anchor: 9, head: 9 });
    assert.deepEqual(matchRange(doc, 0, -3, -1), { anchor: 0, head: 0 });
  });
});
