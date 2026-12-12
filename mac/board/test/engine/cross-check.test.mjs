// A cross strikes the words of the part it marks on purpose: the layout check lets its lines through them, and still
// refuses a cross line through any other words.

import assert from "node:assert/strict";
import { test } from "node:test";

import { check } from "../../src/engine/layout/check.js";

test("a cross's lines may run through its own part's words and no one else's", () => {
  const laid = {
    width: 400,
    height: 200,
    items: [
      { t: "text", x: 20, y: 40, w: 100, h: 16, text: "Views table", part: "db" },
      { t: "text", x: 150, y: 40, w: 100, h: 16, text: "Cache", part: "cache" },
    ],
  };
  const line = (struck) => ({ t: "line", pts: [[10, 30], [260, 60]], start: null, end: null, part: "mark:cross-1", role: "mark", struck });
  const through = (marks) => check(laid, marks, "page").filter((p) => p.code === "overlap").map((p) => p.hint);
  assert.deepEqual(through([line(["db"])]), ['a line of mark:cross-1 runs through the words "Cache"']);
  assert.equal(through([line(undefined)]).length, 2);
});
