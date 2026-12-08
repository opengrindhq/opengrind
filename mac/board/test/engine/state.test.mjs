// Tests of src/engine/state.js (package P3): the one state a figure is shown in, in this build.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { statesOf } from "../../src/engine/state.js";

describe("statesOf", () => {
  test("the state reads a test's arguments by their types, and tables by their columns", () => {
    const facts = {
      params: [{ name: "xs", type: "list<int>" }],
      example: { id: "t", args: { xs: [1, 2] }, tables: { people: { columns: ["id", "name"], rows: [[1, "a"]] } }, out: { columns: ["id"], rows: [[1]] } },
    };
    const [state] = statesOf({ data: { given: { g: 1 } } }, { room: "lesson", facts, values: { estimates: { e: 3 } } });
    assert.deepEqual(state.in.xs, [1, 2]);
    assert.equal(state.in.people[0].cells[1], "a");
    assert.deepEqual(state.given, { g: 1 });
    assert.deepEqual(state.estimates, { e: 3 });
    assert.equal(state.out.rows[0].cells[0], 1);
    assert.equal(state.run, null);
    assert.equal(state.steps, 1);
  });
});
