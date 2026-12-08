// Tests of src/engine/resolve.js (package P3).
//
// The fixtures every layout builds against must come out of resolve unchanged, and every worked example
// of the format must either resolve to a valid Resolved or be refused with a code of the format. The
// small figures below are made up here with neutral words.

import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { existsSync, readFileSync, readdirSync } from "node:fs";
import os from "node:os";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { figure as RULES } from "../../src/engine/formats.js";
import { needsRun, resolve } from "../../src/engine/resolve.js";
import { statesOf } from "../../src/engine/state.js";
import { IDS, ROOT, validator } from "./validate.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
const FIXTURES = path.join(here, "fixtures/resolved");
const EXAMPLES = path.join(ROOT, "formats/examples/figures");
const { validate } = validator();
const load = (file) => JSON.parse(readFileSync(file, "utf8"));
const CODES = new Set(Object.keys(RULES.refusal.codes));
const lesson = { room: "lesson", facts: {}, values: {} };
const run = (figure, session = lesson) => resolve(figure, session, statesOf(figure, session)[0]);

/**
 * What each example of the format needs from its question, from formats/examples/figures.yaml, read by
 * the project's Python (the one jobs/local/local.sh finds), since node has no YAML reader. null when no
 * such Python is here.
 */
function exampleQuestions() {
  const pythons = [process.env.PYTHON, path.join(ROOT, ".venv/bin/python"), "python3"];
  const python = pythons.find((p) => p && (p === "python3" || existsSync(p)));
  if (!python) return null;
  const read = spawnSync(python, ["-c", "import json, sys, yaml; print(json.dumps(yaml.safe_load(open(sys.argv[1], encoding='utf-8'))))", path.join(ROOT, "formats/examples/figures.yaml")], { encoding: "utf8" });
  if (read.status !== 0) return null;
  return new Map(JSON.parse(read.stdout).figures.map((entry) => [entry.file, entry.question ?? {}]));
}

/** A session for an example: its test as the facts' example, and a made-up number for each estimate it names. */
function exampleSession(figure, question) {
  const tables = question.tables ?? {};
  const tests = question.tests ?? {};
  const id = figure.data?.test ?? Object.keys(tests)[0];
  const test = tests[id];
  const facts = { params: Object.entries(question.params ?? {}).map(([name, type]) => ({ name, type })) };
  if (test) {
    const args = Object.fromEntries(Object.entries(test.args ?? {}).filter(([name]) => !tables[name]));
    const example = { id, args };
    const fromTables = Object.entries(tables).filter(([name]) => test.args && name in test.args);
    if (fromTables.length) example.tables = Object.fromEntries(fromTables.map(([name, columns]) => [name, { columns, rows: test.args[name] }]));
    if ("expected" in test) example.out = test.expected;
    facts.example = example;
  }
  const estimates = question.estimates ?? [];
  facts.assumptions = estimates.map((name) => ({ id: name }));
  return { room: "lesson", facts, values: { estimates: Object.fromEntries(estimates.map((name, i) => [name, i + 1])) } };
}

const asSets = (parts) => parts.map((p) => ({ ...p, names: [...p.names].sort(), hangs: [...p.hangs].sort() }));

describe("resolve", () => {
  test("every resolved fixture is what its figure resolves to", () => {
    for (const file of readdirSync(FIXTURES).filter((f) => f.endsWith(".json"))) {
      const want = load(path.join(FIXTURES, file));
      const got = run(want.figure);
      assert.ok(!got.refuse, `${file}: ${JSON.stringify(got.refuse)}`);
      assert.deepEqual(got.figure, want.figure, `${file}: figure`);
      assert.deepEqual(got.groups, want.groups, `${file}: groups`);
      assert.deepEqual(asSets(got.parts), asSets(want.parts), `${file}: parts`);
      assert.deepEqual(got.marks, want.marks, `${file}: marks`);
    }
  });

  const QUESTIONS = exampleQuestions();
  test("every example of the format that needs no run resolves on its question's test to a valid Resolved", { skip: QUESTIONS ? false : "no Python with yaml to read formats/examples/figures.yaml" }, () => {
    let resolved = 0;
    for (const file of readdirSync(EXAMPLES).filter((f) => f.endsWith(".json"))) {
      const figure = load(path.join(EXAMPLES, file));
      // A drawer's output is not a stored figure until code stamps it, and this build has no drawer.
      if (!("format" in figure)) continue;
      assert.ok(QUESTIONS.has(file), `${file}: an entry in figures.yaml`);
      const got = run(figure, exampleSession(figure, QUESTIONS.get(file)));
      if (needsRun(figure)) {
        assert.deepEqual([got.refuse?.code, got.refuse?.at], ["unbound-name", "data.run"], `${file}: R3`);
        continue;
      }
      // A stored picture file is never on the board's menu (R13).
      if (figure.picture?.file) {
        assert.deepEqual([got.refuse?.code, got.refuse?.at], ["newer-format", "picture.file"], file);
        continue;
      }
      assert.ok(!got.refuse, `${file}: ${JSON.stringify(got.refuse)}`);
      resolved += 1;
      assert.deepEqual(validate(IDS.resolved, got), [], file);
      assert.ok(!("data" in got.figure), `${file}: no data`);
      assert.doesNotMatch(JSON.stringify(got.figure), /"from":\{/, `${file}: a from is left`);
      const keys = new Set(got.parts.map((p) => p.key));
      assert.equal(keys.size, got.parts.length, `${file}: keys are unique`);
      got.parts.forEach((p, i) => {
        assert.equal(p.order, i, `${file}: order`);
        for (const k of p.hangs) assert.ok(keys.has(k), `${file}: ${p.key} hangs on ${k}`);
        for (const k of p.hangs) assert.ok(got.parts.find((q) => q.key === k).group <= p.group, `${file}: ${p.key} shown before ${k}`);
      });
      const paths = got.parts.map((p) => `${p.path}/`);
      const slot = (k) => /@(?:before|after)$/.test(k) && paths.some((p) => p.startsWith(`${k.replace(/@(?:before|after)$/, "")}/`));
      for (const mark of got.marks) for (const k of mark.targets.flat()) assert.ok(keys.has(k) || slot(k), `${file}: mark ${mark.id} on ${k}`);
      assert.doesNotMatch(JSON.stringify(got.figure), /\{\{(?:in|out|given|estimates?)\.|\{\{\.|\{\{[a-z_]+\}\}/, `${file}: a placeholder is left`);
    }
    assert.ok(resolved > 0);
  });

  test("every example of the format resolves, or is refused with a code of the format, with no facts", () => {
    for (const file of readdirSync(EXAMPLES).filter((f) => f.endsWith(".json"))) {
      const figure = load(path.join(EXAMPLES, file));
      if (!("format" in figure)) continue;
      const got = run(figure);
      if (got.refuse) {
        assert.ok(CODES.has(got.refuse.code), `${file}: ${got.refuse.code}`);
        assert.ok(got.refuse.hint, `${file}: a hint`);
      } else assert.deepEqual(validate(IDS.resolved, got), [], file);
    }
  });

  test("a figure that needs a run is refused at data.run (R3)", () => {
    const strip = { id: "s", from: { each: "{{run.xs}}" } };
    const got = run({ format: 1, id: "f", form: "row", made: "code", row: { strips: [strip] } });
    assert.deepEqual([got.refuse.code, got.refuse.at], ["unbound-name", "data.run"]);
  });

  test("a placeholder with no value gives an empty text; a name that does not exist is refused (R4)", () => {
    const figure = (text) => ({ format: 1, id: "f", form: "card", made: "writer", data: { given: { xs: ["a", "b"] } }, card: { lines: [{ text }] } });
    const empty = run(figure("x {{given.xs[5]}} y"));
    assert.equal(empty.figure.card.lines[0].text, "x  y");
    const filled = run(figure("x {{given.xs[1]}} y"));
    assert.equal(filled.figure.card.lines[0].text, "x b y");
    assert.equal(run(figure("{{given.nothing}}")).refuse.code, "unbound-name");
  });

  test("an illustration is refused in an interview with no-right", () => {
    const figure = { format: 1, id: "f", form: "card", made: "drawer", illustration: true, card: { lines: [{ text: "a" }] } };
    assert.equal(run(figure, { ...lesson, room: "interview" }).refuse.code, "no-right");
    assert.ok(!run(figure).refuse);
  });

  test("a format above this client's is refused with newer-format", () => {
    assert.equal(run({ format: 2, id: "f", form: "card", made: "writer", card: { lines: [{ text: "a" }] } }).refuse.code, "newer-format");
  });

  test("a part made by from with no value at its path is absent and holds its slot", () => {
    const got = run({ format: 1, id: "f", form: "row", made: "code", data: { given: { xs: [{ v: "a" }, {}] } }, row: { strips: [{ id: "s", from: { each: "{{given.xs}}", label: "{{.v}}" } }] } });
    const cells = got.parts.filter((p) => p.kind === "cell");
    assert.equal(cells.length, 2);
    assert.equal(cells[1].absent, true);
    assert.equal(got.figure.row.strips[0].cells[1].text, "");
  });

  test("a from makes no more parts than a list holds", () => {
    const most = RULES.limits.general.list;
    const got = run({ format: 1, id: "f", form: "row", made: "code", data: { given: { n: most + 1 } }, row: { strips: [{ id: "s", from: { each: "{{given.n}}" } }] } });
    assert.equal(got.refuse.code, "too-many");
  });

  test("a room's drawing limit refuses with too-many, and the same figure passes in a larger room", () => {
    const limit = RULES.limits.list.find((l) => l.count === "row.strips[].cells");
    const n = limit.interview + 1;
    assert.ok(n <= limit.lesson, "the interview's limit is the smaller");
    const figure = { format: 1, id: "f", form: "row", made: "code", data: { given: { n } }, row: { strips: [{ id: "s", from: { each: "{{given.n}}" } }] } };
    const tight = run(figure, { ...lesson, room: "interview" });
    assert.deepEqual([tight.refuse.code, tight.refuse.have, tight.refuse.limit], ["too-many", n, limit.interview]);
    assert.ok(!run(figure).refuse);
  });

  describe("the slot just outside a list (R7)", () => {
    const strips = [{ id: "a", cells: [{ text: "p" }, { text: "q" }] }, { id: "b", cells: ["p", "q", "r", "s"].map((text) => ({ text })) }];
    const counts = strips.map((s) => s.cells.length);
    const figure = (marks, given) => ({ format: 1, id: "f", form: "row", made: "writer", data: { given }, row: { strips }, marks });
    const pointer = (at) => ({ kind: "pointer", at: [at], text: "here" });

    test("a filled position one past the last of a named list is that list's slot, for a pointer", () => {
      const got = run(figure([pointer("b.{{given.k}}")], { k: counts[1] }));
      assert.deepEqual(got.marks[0].targets, [["/row/strips/1/cells@after"]]);
      assert.equal(got.marks[0].hidden, false);
    });

    test("a filled bare position one before or one past is the first list's slot", () => {
      for (const [k, side] of [[-1, "before"], [counts[0], "after"]]) {
        const got = run(figure([pointer("{{given.k}}")], { k }));
        assert.deepEqual([got.marks[0].targets, got.marks[0].hidden], [[[`/row/strips/0/cells@${side}`]], false], String(k));
      }
    });

    test("a position's sum is worked out before the address is read", () => {
      const got = run(figure([pointer("b.{{given.k}}-{{given.k}}-1")], { k: counts[1] }));
      assert.deepEqual([got.marks[0].at, got.marks[0].targets], [["b.-1"], [["/row/strips/1/cells@before"]]]);
      const past = run(figure([pointer("a.{{given.k}}+1")], { k: counts[0] - 1 }));
      assert.deepEqual(past.marks[0].targets, [["/row/strips/0/cells@after"]]);
    });

    test("any other mark there is hidden, and so is a pointer further out", () => {
      const other = run(figure([{ kind: "highlight", at: ["b.{{given.k}}"] }], { k: counts[1] }));
      assert.deepEqual([other.marks[0].targets, other.marks[0].hidden], [[[]], true]);
      const far = run(figure([pointer("{{given.k}}")], { k: counts[0] + 2 }));
      assert.deepEqual([far.marks[0].targets, far.marks[0].hidden], [[[]], true]);
    });

    test("a typed position past every cell is bad-target; one past the first strip is the next strip's first cell", () => {
      const got = run(figure([{ kind: "highlight", at: [String(counts[0] + counts[1])] }], {}));
      assert.deepEqual([got.refuse?.code, got.refuse?.at], ["bad-target", "marks[0]"]);
      const later = run(figure([{ kind: "highlight", at: [String(counts[0])] }], {}));
      assert.deepEqual([later.refuse, later.marks[0].targets], [undefined, [["/row/strips/1/cells#0"]]]);
    });

    test("a filled row or column of a grid just outside it is the grid's slot, for any mark", () => {
      const cells = [["p", "q"], ["r", "s"], ["t", "u"]];
      const grid = (mark, given) => ({ format: 1, id: "f", form: "grid", made: "writer", data: { given }, grid: { cells }, marks: [mark] });
      const row = run(grid({ kind: "highlight", at: ["{{given.n}}/*"] }, { n: cells.length }));
      assert.deepEqual([row.marks[0].targets, row.marks[0].hidden], [[["/grid/cells@after"]], false]);
      const column = run(grid(pointer("*/{{given.n}}"), { n: -1 }));
      assert.deepEqual([column.marks[0].targets, column.marks[0].hidden], [[["/grid/columns@before"]], false]);
    });
  });

  test("a grid's tones by value are written as tones by text, and refused when the text can't say them", () => {
    const grid = (rows) => ({ format: 1, id: "f", form: "grid", made: "code", data: { given: { rows } }, grid: { from: { each: "{{given.rows}}", tone: "{{.[0]}}" } } });
    const fine = run(grid([["p", "q"], ["p", "r"]]));
    assert.ok(!fine.refuse, JSON.stringify(fine.refuse));
    const tones = new Map(fine.figure.grid.tones.map((t) => [t.is, t.tone]));
    assert.deepEqual([...tones.keys()].sort(), ["p", "q", "r"]);
    assert.equal(new Set(tones.values()).size, 1);
    const clash = run(grid([["p", "q"], ["r", "q"]]));
    assert.deepEqual([clash.refuse?.code, clash.refuse?.at], ["newer-format", "grid.tones"]);
    const ragged = run(grid([["p", "q"], ["r"]]));
    assert.ok(!ragged.refuse, "the padding that squares a grid is no cell of a row");
  });
});

describe("keys of a scene", () => {
  test("a tree's node that takes ~2 in a scene is the parent its children hang on", () => {
    const one = (id) => ({ id, form: "tree", tree: { nodes: [{ id: "top", label: "1" }, { id: "kid", label: "2", parent: "top" }] } });
    const r = run({ format: 1, id: "two-trees", figures: [one("left"), one("right")] });
    assert.ok(!r.refuse, JSON.stringify(r.refuse));
    const kid2 = r.parts.find((p) => p.path === "/figures/1/tree/nodes/1");
    assert.equal(kid2.key, "kid~2");
    assert.equal(kid2.parent, "top~2");
    assert.deepEqual(kid2.hangs, ["top~2"]);
  });
});

