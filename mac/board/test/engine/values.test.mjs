// Tests of src/engine/values.js (package P3): placeholders and values shown as text. Number text is
// also run against the conformance set's numbers.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { NONE, Obj, fill, follow, held, numberText, shown, valueOf } from "../../src/engine/values.js";

const state = { in: { xs: [3, 4, 5], m: { k: [1, 2] } }, given: { g: "w" }, estimates: { e: 2.5 }, out: [9] };
const ctx = (where = "f") => ({ state, where });

describe("values", () => {
  test("a number is shown with no exponent and no trailing point", () => {
    assert.equal(numberText(4), "4");
    assert.equal(numberText(-0), "0");
    assert.equal(numberText(1e21), "1000000000000000000000");
    assert.equal(numberText(1.5e-10), "0.00000000015");
    assert.equal(numberText(NaN), "");
  });

  test("a value is shown by types.json text: lists, maps and objects", () => {
    assert.equal(shown([1, "a", null, true]), "[1, a, , true]");
    assert.equal(shown({ a: 1 }), "{a: 1}");
    assert.equal(shown(new Obj("Box")), "Box");
    assert.equal(shown(NONE), "");
  });

  test("a path reads places, positions from either end, keys, $len and $last", () => {
    assert.equal(follow(state.in.xs, ["[-1]"]), 5);
    assert.equal(follow(state.in.xs, ["$len"]), 3);
    assert.equal(follow(state.in.xs, ["$last"]), 2);
    assert.equal(follow(state.in.m, ["k", "[1]"]), 2);
    assert.equal(follow(state.in.xs, ["[7]"]), NONE);
  });

  test("each scope reads its own values", () => {
    assert.equal(valueOf("in.xs[0]", ctx()), 3);
    assert.equal(valueOf("given.g", ctx()), "w");
    assert.equal(valueOf("e", ctx()), 2.5);
    assert.deepEqual(valueOf("out", ctx()), [9]);
    for (const ref of ["in.nothing", "given.nothing", "nothing"]) assert.throws(() => valueOf(ref, ctx()), (e) => e.refuse.code === "unbound-name", ref);
    assert.throws(() => valueOf("run.i", ctx()), (e) => e.refuse.at === "data.run");
  });

  test("a text that is one placeholder takes the value; any other has it shown", () => {
    assert.deepEqual(fill("{{in.xs}}", ctx()).value, [3, 4, 5]);
    assert.equal(fill("at {{in.xs[1]}} now", ctx()).text, "at 4 now");
    assert.equal(fill("{{in.xs[9]}}", ctx()).text, "");
  });

  test("held counts a whole number from 1 and takes a text's characters", () => {
    assert.deepEqual(held(2), [[0, 1], [1, 2]]);
    assert.deepEqual(held("ab"), [[0, "a"], [1, "b"]]);
    assert.deepEqual(held({ p: 1 }), [["p", 1]]);
  });
});
