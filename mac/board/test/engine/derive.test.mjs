// Tests of src/engine/derive.js: data.derive as formats/figure.json numbers.derive says, the reference's numbers.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { derived } from "../../src/engine/derive.js";

const one = (given, formula) => derived({ given, derive: [{ name: "d", formula }] }).d;

describe("derive", () => {
  test("% and // floor as the solution's language does, on doubles too", () => {
    assert.equal(one({ a: 1, b: 0.1 }, "a % b"), 0.09999999999999995);
    assert.equal(one({ a: 1, b: 0.1 }, "a // b"), 9);
    assert.equal(one({ a: 421, b: 32.2 }, "a % b"), 2.399999999999963);
    assert.equal(one({ a: -7, b: 2 }, "a // b"), -4);
    assert.equal(one({ a: -7, b: 2 }, "a % b"), 1);
    assert.equal(one({ a: 7, b: -2 }, "a % b"), -1);
  });

  test("a formula is one line, spaces between its tokens and none first", () => {
    assert.equal(one({ a: 6, b: 4 }, "a + b"), 10);
    assert.equal(one({ a: 6, b: 4 }, "a+b "), 10);
    for (const formula of [" a + b", "a\n+ b", "a\t+ b", "a + b # sum", "round(a, )", "min(a, b,)"]) assert.equal(one({ a: 6, b: 4 }, formula), undefined, formula);
  });

  test("no finite number, a power past the doubles, or a function given the wrong values gives no value at all", () => {
    for (const [given, formula] of [
      [{ a: 1e200, b: 1e200 }, "a * b"],
      [{ a: 1e308, b: 1e308 }, "a * b - a * b"],
      [{ a: 1e200, b: 64 }, "a ** b"],
      [{ a: 1e200, b: 1e200 }, "ceil(a * b)"],
      [{ a: -8, b: 0.5 }, "a ** b"],
      [{ a: 6, b: 1.115 }, "round(a, b)"],
      [{ a: 6, b: 4 }, "min(a)"],
    ]) assert.deepEqual(derived({ given, derive: [{ name: "x", formula: "a" }, { name: "d", formula }] }), {}, formula);
    assert.equal(one({ a: 2.675, b: 2 }, "round(a, b)"), 2.67);
    assert.equal(one({ a: 0.125, b: 2 }, "round(a, b)"), 0.12);
    assert.equal(one({ a: 0.375, b: 2 }, "round(a, b)"), 0.38);
    assert.equal(one({ a: -2.5, b: 0 }, "round(a, b)"), -2);
  });
});
