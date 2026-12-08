import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { MAX_LONG_EDGE, candidateElementCount, elementCount, pictureDimensions, sceneVersion } from "../src/picture.js";

describe("picture size", () => {
  test("small drawings at twice their size", () => {
    assert.deepEqual(pictureDimensions(248, 168), { width: 496, height: 336, scale: 2 });
  });

  test("large ones shrunk so the long edge is 1200", () => {
    const wide = pictureDimensions(3000, 1000);
    assert.equal(wide.width, MAX_LONG_EDGE);
    assert.equal(wide.height, 400);
    const tall = pictureDimensions(700, 2100);
    assert.equal(tall.height, 1200);
    assert.equal(tall.width, 400);
  });

  test("never above 1200 or below 1 on either edge", () => {
    for (const [w, h] of [[601, 601], [599.7, 10], [1, 100_000], [0, 0]]) {
      const d = pictureDimensions(w, h);
      assert.ok(d.width >= 1 && d.width <= 1200 && d.height >= 1 && d.height <= 1200, `${w}×${h} → ${d.width}×${d.height}`);
    }
  });
});

describe("scene bookkeeping", () => {
  const elements = [{ version: 3 }, { version: 7, isDeleted: true }, { version: 1 }];

  test("the version sums every element's, deleted ones included", () => {
    assert.equal(sceneVersion(elements), 11);
    assert.equal(sceneVersion([]), 0);
  });

  test("the count leaves deleted elements out", () => {
    assert.equal(elementCount(elements), 2);
  });
});

describe("whose marks are on the board", () => {
  const mine = { version: 1, customData: { opengrind: "interviewer", drawing: "array:n", part: "cell" } };

  test("only the interviewer's drawing: none are the candidate's", () => {
    assert.equal(candidateElementCount([mine, { ...mine }], "interviewer"), 0);
    assert.equal(candidateElementCount([], "interviewer"), 0);
  });

  test("anything else counts: a stroke, a typed label, a pasted image", () => {
    assert.equal(candidateElementCount([mine, { version: 1 }, { version: 2, customData: {} }, { version: 1, customData: { opengrind: "other" } }], "interviewer"), 3);
  });

  test("a deleted element of either kind counts for nobody", () => {
    assert.equal(candidateElementCount([mine, { version: 4, isDeleted: true }, { ...mine, isDeleted: true }], "interviewer"), 0);
  });

  test("the candidate editing a drawing of the interviewer's doesn't make it theirs", () => {
    assert.equal(candidateElementCount([{ ...mine, version: 9, x: 400 }], "interviewer"), 0);
  });
});
