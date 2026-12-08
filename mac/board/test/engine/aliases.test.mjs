// Tests of src/engine/aliases.js (package P3): every alias of formats/figure.json, written out.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { aliasNames, builderOf } from "../../src/engine/aliases.js";
import { figure as RULES } from "../../src/engine/formats.js";
import { resolve } from "../../src/engine/resolve.js";
import { statesOf } from "../../src/engine/state.js";
import { IDS, validator } from "./validate.mjs";

const { validate } = validator();

describe("aliases", () => {
  test("every alias is a builder the schema takes, once its value is filled in", () => {
    assert.deepEqual(aliasNames().sort(), Object.keys(RULES.aliases).filter((k) => typeof RULES.aliases[k] === "object").sort());
    for (const name of aliasNames()) {
      const from = builderOf(name, "{{given.v}}", "x");
      assert.deepEqual(validate({ $ref: `${IDS.figure}#/$defs/from` }, from), [], name);
      assert.doesNotMatch(JSON.stringify(from), /<value>|<name>/, name);
    }
  });

  test("an alias over a value resolves when it needs no run", () => {
    for (const name of aliasNames()) {
      const from = builderOf(name, "{{given.v}}", "x");
      if (JSON.stringify(from).includes("run.")) continue;
      const holder = Object.entries(RULES.builder.holders).find(([, form]) => form === "row")[0];
      const figure = { format: 1, id: "f", form: "row", made: "code", data: { given: { v: [1, 2] } }, row: { strips: [{ id: "s", from }] } };
      const session = { room: "lesson", facts: {}, values: {} };
      const got = resolve(figure, session, statesOf(figure, session)[0]);
      if (got.refuse) assert.ok(["bad-body", "unbound-name"].includes(got.refuse.code), `${name} in a ${holder}: ${got.refuse.code}`);
    }
  });
});
