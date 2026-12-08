// Tests of src/engine/types.js (package P3): a stored value read as its type's row in
// formats/types.json says. The loops go over the table's rows, so a new row is tested as it lands.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { types as TYPES } from "../../src/engine/formats.js";
import { readValue, typeRow } from "../../src/engine/types.js";
import { Obj, Row } from "../../src/engine/values.js";

const rows = Object.entries(TYPES.types);
const byReading = (reading) => rows.filter(([, row]) => row.stored === reading).map(([name]) => name.replace("<T>", "<int>"));
const classOf = (name) => {
  const { row } = typeRow(name);
  return row.is?.class ?? (row.is?.list ? typeRow(row.is.list).row.is?.class : undefined);
};

describe("readValue", () => {
  test("a type with no row, and a plain one, keep the stored value as it is", () => {
    assert.deepEqual(readValue([1, 2], "no-such-type"), [1, 2]);
    for (const name of byReading("plain")) assert.deepEqual(readValue(1, name), 1, name);
  });

  test("lookup: the same name, then the outer word with <T>, then unknown", () => {
    for (const [name, row] of rows) assert.equal(typeRow(name).row, row, name);
    assert.equal(typeRow("no-such-type").row, TYPES.reading.unknown);
  });

  test("level-order: null is a missing child, and a node's position counts the gaps", () => {
    for (const name of byReading("level-order")) {
      const root = readValue([1, 2, 3, null, 4], name);
      assert.ok(root instanceof Obj, name);
      assert.equal(root.cls, classOf(name), name);
      const children = Object.values(root.places).filter((v) => v instanceof Obj);
      assert.deepEqual(children.map((c) => c.pos), [1, 2], name);
      const grand = Object.values(children[0].places).filter((v) => v instanceof Obj);
      assert.deepEqual(grand.map((c) => c.pos), [4], name);
      assert.equal(readValue([], name), null, name);
    }
  });

  test("in-order: each value linked to the next, in stored order", () => {
    for (const name of byReading("in-order")) {
      const head = readValue([1, 2, 3], name);
      const seen = [];
      for (let node = head, guard = 0; node instanceof Obj && guard < 5; guard++) {
        seen.push(node.pos);
        node = Object.values(node.places).find((v) => v instanceof Obj && v.pos === node.pos + 1);
      }
      assert.deepEqual(seen, [0, 1, 2], name);
    }
  });

  test("records: one object for each record, position 0 the one passed", () => {
    for (const name of byReading("records")) {
      const { row } = typeRow(name);
      const width = (row.record ?? []).length || 1;
      const record = (v) => [v, ...Array(width - 1).fill(null)];
      const got = readValue([record(7), record(8)], name);
      const first = Array.isArray(got) ? got[0] : got;
      assert.ok(first instanceof Obj, name);
      assert.equal(first.pos, 0, name);
      assert.equal(first.cls, classOf(name), name);
    }
  });

  test("hidden: an object with no places, known by its class", () => {
    for (const name of byReading("hidden")) {
      const got = readValue({}, name);
      assert.ok(got instanceof Obj && got.hidden && Object.keys(got.places).length === 0, name);
    }
  });

  test("table-rows: rows that answer to a position and to a column's name", () => {
    const [row] = readValue([[1, "a"]], "table", ["id", "name"]);
    assert.ok(row instanceof Row);
    assert.deepEqual([row.cells[0], row.columns[1]], [1, "name"]);
  });
});
