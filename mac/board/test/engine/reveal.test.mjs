// Tests of src/engine/reveal.js (package P3), on every resolved fixture: the plan shows every part
// once, never before what it hangs on, a step per group or per part of a group with each, and inside a
// step the name, then boxes, then lines, then words.

import assert from "node:assert/strict";
import { readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { resolve } from "../../src/engine/resolve.js";
import { revealPlan } from "../../src/engine/reveal.js";
import { statesOf } from "../../src/engine/state.js";

const here = path.dirname(fileURLToPath(import.meta.url));
const DIR = path.join(here, "fixtures/resolved");
const FIXTURES = readdirSync(DIR).filter((f) => f.endsWith(".json")).map((f) => [f, JSON.parse(readFileSync(path.join(DIR, f), "utf8"))]);
const RANK = { title: 0, edge: 2, message: 2, heading: 3, line: 3, cardline: 3, carditem: 3 };

// figure.json reveal.each, read here on its own: a message, a row of a grid, a cell, a line or an item of a
// card, a point, a span, a node, an item of a picture and a part of a sketch each come one at a time;
// everything else comes with what it hangs on, or with the first step.
const ONE_AT_A_TIME = new Set(["message", "gridrow", "cell", "cardline", "carditem", "point", "span", "node", "item", "sketchpart"]);

/** How many steps a group with each takes, by reveal.each. */
function eachSteps(resolved, g) {
  const mine = resolved.parts.filter((p) => p.group === g);
  const steps = mine.filter((p) => ONE_AT_A_TIME.has(p.kind)).length;
  return steps || (mine.length ? 1 : 0);
}

const lesson = { room: "lesson", facts: {}, values: {} };
const resolved = (figure) => {
  const got = resolve(figure, lesson, statesOf(figure, lesson)[0]);
  assert.ok(!got.refuse, JSON.stringify(got.refuse));
  return got;
};
const EACH = [{ id: "one", each: true }];

describe("revealPlan", () => {
  test("every part is shown once, in its group, and never before what it hangs on", () => {
    for (const [file, resolved] of FIXTURES) {
      const plan = revealPlan(resolved);
      const stepOf = new Map();
      plan.forEach((step, i) => step.keys.forEach((k) => {
        assert.ok(!stepOf.has(k), `${file}: ${k} twice`);
        stepOf.set(k, i);
      }));
      assert.deepEqual([...stepOf.keys()].sort(), resolved.parts.map((p) => p.key).sort(), file);
      for (const part of resolved.parts) {
        assert.equal(plan[stepOf.get(part.key)].group, resolved.groups[part.group].id, `${file}: ${part.key}'s group`);
        for (const k of part.hangs) assert.ok(stepOf.get(k) <= stepOf.get(part.key), `${file}: ${part.key} before ${k}`);
      }
    }
  });

  test("a group gives one step; a group with each one step per part, each naming its part", () => {
    for (const [file, resolved] of FIXTURES) {
      const plan = revealPlan(resolved);
      for (const group of resolved.groups) {
        const steps = plan.filter((s) => s.group === group.id);
        if (!group.each) assert.ok(steps.length <= 1 && steps.every((s) => s.part === undefined), `${file}: ${group.id}`);
        else for (const step of steps) assert.ok(step.keys.includes(step.part), `${file}: ${group.id}`);
      }
    }
  });

  test("inside a step: the name, then boxes, then lines, then words", () => {
    for (const [file, resolved] of FIXTURES) {
      const kind = new Map(resolved.parts.map((p) => [p.key, p.kind]));
      for (const step of revealPlan(resolved)) {
        const ranks = step.keys.map((k) => RANK[kind.get(k)] ?? 1);
        assert.deepEqual(ranks, [...ranks].sort((a, b) => a - b), `${file}: ${step.keys}`);
      }
    }
  });

  test("a group with each takes one step for each part reveal.each lists", () => {
    for (const [file, fixture] of FIXTURES) {
      const plan = revealPlan(fixture);
      fixture.groups.forEach((group, g) => {
        if (group.each) assert.equal(plan.filter((s) => s.group === group.id).length, eachSteps(fixture, g), `${file}: ${group.id}`);
      });
    }
  });

  test("cells of a strip come one at a time, the strip's name with the first", () => {
    const got = resolved({ format: 1, id: "f", form: "row", made: "writer", reveal: EACH, row: { strips: [{ id: "s", cells: [{ text: "p" }, { text: "q" }, { text: "r" }] }] } });
    const plan = revealPlan(got);
    const cells = got.parts.filter((p) => p.kind === "cell").map((p) => p.key);
    assert.equal(plan.length, cells.length);
    assert.deepEqual(plan.map((s) => s.part), cells);
    assert.ok(plan[0].keys.includes("s"));
  });

  test("parts made by from come one at a time: as many steps as the value has items", () => {
    const list = [5, 6, 7, 8];
    const strip = resolved({ format: 1, id: "f", form: "row", made: "code", reveal: EACH, data: { given: { v: list } }, row: { strips: [{ id: "s", from: { each: "{{given.v}}" } }] } });
    assert.equal(revealPlan(strip).length, list.length);
    const items = { a: 1, b: 2, c: 3 };
    const card = resolved({ format: 1, id: "f", form: "card", made: "code", reveal: EACH, data: { given: { m: items } }, card: { from: { each: "{{given.m}}" } } });
    assert.equal(revealPlan(card).length, Object.keys(items).length);
    const tree = resolved({ format: 1, id: "f", form: "tree", made: "code", reveal: EACH, data: { given: { t: [1, 2, 3, null, 4] } }, tree: { style: "binary", from: { root: "{{given.t}}", read: "level-order", links: [{ at: "left" }, { at: "right" }], label: "{{.val}}" } } });
    const nodes = tree.parts.filter((p) => p.kind === "node");
    assert.ok(nodes.length > 1);
    assert.equal(revealPlan(tree).length, nodes.length);
  });

  test("a row of a grid comes with its cells", () => {
    const rows = [["a", "b"], ["c", "d"], ["e", "f"]];
    const got = resolved({ format: 1, id: "f", form: "grid", made: "writer", reveal: EACH, grid: { cells: rows } });
    const plan = revealPlan(got);
    assert.equal(plan.length, rows.length);
    for (const step of plan) assert.equal(step.keys.length - (step.keys.includes("/title") ? 1 : 0), 1 + rows[0].length);
  });
});
