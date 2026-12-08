// Tests of src/engine/made.js (package P3). For the facts of every sheet in the conformance set, each
// parameter seen in its own drawing and in every view the facts list, and the sheet's own put line, must
// make a figure the schema takes that resolves, or be refused with a code of the format.

import assert from "node:assert/strict";
import { existsSync, readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";

import { cues as CUES, figure as RULES, types as TYPES } from "../../src/engine/formats.js";
import { typeRow } from "../../src/engine/types.js";
import { addressed } from "../../src/engine/address.js";
import { made } from "../../src/engine/made.js";
import { resolve } from "../../src/engine/resolve.js";
import { statesOf } from "../../src/engine/state.js";
import { IDS, ROOT, validator } from "./validate.mjs";

const { validate } = validator();
const SHEETS = path.join(ROOT, "jobs/verify/conformance/sheets");
const FACTS = existsSync(SHEETS) ? readdirSync(SHEETS).filter((f) => f.endsWith(".json")).map((f) => [f, JSON.parse(readFileSync(path.join(SHEETS, f), "utf8")).facts]) : [];
const has = (o, k) => o != null && Object.hasOwn(o, k);
const CODES = new Set(Object.keys(RULES.refusal.codes));

/** Cue values as the reader gives them: a / starts a row; a number, a quoted text or a bare word. */
function rowsOf(text) {
  return text.split(" / ").map((row) => (row.match(/"[^"]*"|\S+/g) ?? []).map((t) => (t.startsWith('"') ? { k: "s", t: t.slice(1, -1) } : /^-?\d+(?:\.\d+)?$/.test(t) ? { k: "n", t } : { k: "w", t })));
}

/** A made figure is valid and resolves, or the cue is refused with a code of the format. */
function check(where, cue, session) {
  const figure = made(cue, session);
  if (figure.refuse) {
    assert.ok(CODES.has(figure.refuse.code), `${where}: ${figure.refuse.code}`);
    return "refused";
  }
  assert.deepEqual(validate(IDS.figure, figure), [], `${where}: ${JSON.stringify(figure).slice(0, 300)}`);
  const got = resolve(figure, session, statesOf(figure, session)[0]);
  if (got.refuse) {
    assert.ok(CODES.has(got.refuse.code), `${where}: resolve ${got.refuse.code}`);
    return "refused";
  }
  assert.deepEqual(validate(IDS.resolved, got), [], `${where}: resolved`);
  return "made";
}

describe("made", () => {
  test("see makes each parameter's figure, in its own drawing and in each view the facts list", { skip: FACTS.length ? false : "no sheets" }, () => {
    let count = 0;
    for (const [file, facts] of FACTS) {
      const session = { room: "lesson", facts, values: {} };
      for (const param of facts.params) {
        if (check(`${file} see ${param.name}`, { verb: "see", text: "", args: { scope: null, name: param.name } }, session) === "made") count += 1;
        for (const view of facts.views.norun) check(`${file} see ${param.name} as ${view}`, { verb: "see", text: "", args: { scope: null, name: param.name, view } }, session);
      }
    }
    assert.ok(count > 0);
  });

  test("a see of a parameter is named after it, and named gives it an id", { skip: FACTS.length ? false : "no sheets" }, () => {
    for (const [file, facts] of FACTS) {
      for (const param of facts.params.filter((p) => p.figure)) {
        const session = { room: "lesson", facts, values: {} };
        const figure = made({ verb: "see", text: "", args: { scope: null, name: param.name } }, session);
        if (figure.refuse) continue;
        assert.equal(figure.id, param.figure, `${file}: ${param.name}`);
        assert.equal(made({ verb: "see", text: "", args: { scope: null, name: param.name, named: "mine" } }, session).id, "mine");
      }
    }
  });

  test("put makes a figure of the sheet's own put line", { skip: FACTS.length ? false : "no sheets" }, () => {
    let count = 0;
    for (const [file, facts] of FACTS) {
      if (!facts.put) continue;
      const [name, values] = facts.put;
      const session = { room: "lesson", facts, values: {} };
      if (check(`${file} put ${name}`, { verb: "put", text: "", args: { sets: [{ name, rows: rowsOf(values) }] } }, session) === "made") count += 1;
    }
    assert.ok(count > 0);
  });

  test("a value nobody can see is refused, and a run is not there to see", () => {
    const session = { room: "lesson", facts: { params: [], example: { id: "t", args: {} } }, values: {} };
    assert.equal(made({ verb: "see", text: "", args: { scope: null, name: "nothing" } }, session).refuse.code, "unbound-name");
    assert.deepEqual(made({ verb: "see", text: "", args: { scope: "run", name: "i" } }, session).refuse.at, "data.run");
  });

  test("note and picture make a card and a row of pictures, named or not", () => {
    const session = { room: "lesson", facts: {}, values: {} };
    for (const cue of [
      { verb: "note", text: "", args: { words: "one line" } },
      { verb: "note", text: "", args: { words: "one line", named: "aside" } },
      { verb: "picture", text: "", args: { items: [{ name: "thing", words: "a thing" }, { name: "other" }] } },
    ]) assert.equal(check(cue.verb, cue, session), "made");
  });

  // Every type a view names, under a name that is no parameter: the values are read as that type stores them.
  const FREE = { room: "lesson", facts: { params: [{ name: "p", type: "list<int>" }], example: { id: "t", args: { p: [1] } } }, values: {} };
  const put = (text, extra = {}) => ({ verb: "put", text: "", args: { sets: [{ name: "w", rows: rowsOf(text) }], ...extra } });

  test("a view that names a type reads the values by that type, for every such view", () => {
    for (const [name, view] of Object.entries(CUES.views).filter(([, v]) => v && typeof v === "object" && v.type)) {
      const { row } = typeRow(has(TYPES.types, `${view.type}<T>`) ? `${view.type}<int>` : view.type);
      // A sequence's rows are a message each, three values to a row: who sends it, who gets it, and its words.
      const values = view.form === "sequence" ? 'a b "c" / b a "d"' : view.type === "grid" ? "1 2 / 3 4" : view.type === "tree" ? "5 3 8 null 4" : view.type === "string" ? '"abc"' : "3 2 1";
      const cue = put(values, { view: name });
      assert.equal(check(`as ${name}`, cue, FREE), "made", name);
      const figure = made(cue, FREE);
      const from = JSON.stringify(figure);
      if ((row.stored ?? "plain") !== "plain" && row.draw?.form === view.form && !view.alias) assert.ok(from.includes(`"read":"${row.stored}"`), `${name} reads ${row.stored}`);
    }
  });

  test("a tree put as tree has its nodes linked, so it draws every node", () => {
    const figure = made(put("5 3 8 null 4", { view: "tree" }), FREE);
    const got = resolve(figure, FREE, statesOf(figure, FREE)[0]);
    assert.equal(got.parts.filter((p) => p.kind === "node").length, 4);
  });

  test("named gives a put its id, for one name or several", () => {
    assert.equal(made(put("1 2", { named: "before" }), FREE).id, "before");
    const two = made({ verb: "put", text: "", args: { sets: [{ name: "a", rows: rowsOf("1 2") }, { name: "b", rows: rowsOf("3 4") }], named: "both" } }, FREE);
    assert.equal(two.id, "both");
  });

  test("part by part gives a put one group with each, in every form", () => {
    for (const [values, view] of [["1 2 3", null], ["1 2 / 3 4", "grid"], ["5 3 8", "tree"], ["3 1 2", "chart"]]) {
      const figure = made(put(values, { parts: true, ...(view ? { view } : {}) }), FREE);
      assert.deepEqual(figure.reveal, [{ id: "parts", each: true }], view ?? "row");
      assert.equal(check(`parts ${view}`, put(values, { parts: true, ...(view ? { view } : {}) }), FREE), "made");
    }
  });

  test("array writes positions under a row, and reads a text as its letters", () => {
    assert.equal(made(put("5 8 13", { view: "array" }), FREE).row.index, true);
    const text = made(put('"abc"', { view: "array" }), FREE);
    assert.deepEqual([text.row.index, resolve(text, FREE, statesOf(text, FREE)[0]).parts.filter((p) => p.kind === "cell").length], [true, 3]);
    assert.equal(made(put("5 8 13", { view: "row" }), FREE).row.index, undefined);
  });

  test("a view drawn as one row refuses several rows, and says what works", () => {
    for (const view of ["array", "row", "stack", "linked"]) {
      const got = made(put("1 0 / 0 1", { view }), FREE);
      assert.equal(got.refuse?.code, "bad-body", view);
      assert.match(got.refuse.hint, /as grid or as table/);
    }
    assert.equal(made(put("1 0 / 0 1", { view: "grid" }), FREE).refuse, undefined);
  });

  test("a note of empty lines is refused", () => {
    assert.equal(made({ verb: "note", text: "", args: { words: "\n\n" } }, { room: "lesson", facts: {}, values: {} }).refuse.code, "bad-format");
  });

  test("a note has a line for each line of its words, an empty one left out", () => {
    const session = { room: "lesson", facts: {}, values: {} };
    const note = made({ verb: "note", text: "", args: { words: "first\n\nsecond" } }, session);
    assert.deepEqual(note.card.lines.map((l) => l.text), ["{{given.lines[0]}}", "{{given.lines[1]}}"]);
    assert.equal(check("note", { verb: "note", text: "", args: { words: "first\nsecond" } }, session), "made");
    assert.deepEqual(made({ verb: "note", text: "", args: { words: "one" } }, session).data.given, { words: "one" });
  });
});

describe("made from rows of values", () => {
  const lesson = { room: "lesson", facts: {}, values: {} };
  const put = (name, values, view) => made({ verb: "put", text: `put ${name} = ${values} as ${view}`, args: { sets: [{ name, rows: rowsOf(values) }], view } }, lesson);
  const resolved = (figure) => resolve(figure, lesson, statesOf(figure, lesson)[0]);

  test("a graph's third value is its line's words", () => {
    const r = resolved(put("net", 'a b "uses" / b c', "graph"));
    assert.deepEqual(r.figure.network.edges.map((e) => e.label ?? null), ["uses", null]);
  });

  test("a graph whose lines make no cycle is laid out in layers, with its arrowheads; one with a cycle keeps the ring", () => {
    for (const [values, style] of [["a b / b c / a c", "free"], ["a b / b c / c a", "ring"], ["a a", "ring"]]) {
      const figure = put("net", values, "graph");
      assert.equal(figure.network.style, style, values);
      assert.equal(resolved(figure).figure.network.directed, true, values);
    }
  });

  test("a hierarchy's rows are a node each, its name, its parent's and its words, so two nodes with the same words stay two", () => {
    const figure = put("calls", '0 "f 3" / 1 0 "f 2" / 2 0 "f 2" / 3 1 "f 1"', "hierarchy");
    assert.equal(figure.form, "tree");
    const nodes = resolved(figure).figure.tree.nodes;
    assert.deepEqual(nodes.map((n) => [n.label, n.parent ?? null]), [["f 3", null], ["f 2", "n0"], ["f 2", "n0"], ["f 1", "n1"]]);
  });

  test("a sequence's rows are messages, the parties those the rows name in the order first met", () => {
    const figure = put("flow", 'alpha beta "asks" / beta beta "checks" / beta alpha "answers"', "sequence");
    assert.deepEqual(validate(IDS.figure, figure), []);
    const seq = resolved(figure).figure.sequence;
    assert.deepEqual(seq.actors.map((a) => [a.id, a.label]), [["alpha", "alpha"], ["beta", "beta"]]);
    assert.deepEqual(seq.messages.map((m) => [m.from, m.to ?? null, m.label]), [["alpha", "beta", "asks"], ["beta", null, "checks"], ["beta", "alpha", "answers"]]);
    assert.equal(put("flow", "alpha beta", "sequence").refuse.code, "bad-body");
  });

  test("a node named in capitals answers to its name in small letters, as to its words", () => {
    const r = resolved(put("rel", "Owner Pet / Pet Vet", "graph"));
    const owner = r.parts.find((p) => p.names.includes('"Owner"')).key;
    assert.deepEqual(addressed(r, "owner"), [owner]);
    assert.deepEqual(addressed(r, '"owner"'), [owner]);
    assert.equal(addressed(r, "owner", { stored: true }).refuse.code, "bad-target");
  });
});
