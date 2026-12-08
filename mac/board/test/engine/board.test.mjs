// Tests of src/engine/board.js (package P3), with a fake layout, mark placer and host
// (board-fakes.mjs). The menu is the resolved fixtures' figures; values come from small made-up facts.

import assert from "node:assert/strict";
import { readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { client, cues as CUES, figure as CUES_FIGURE } from "../../src/engine/formats.js";
import { NOTHING_LEFT } from "../../src/engine/board.js";
import { limitOf } from "../../src/engine/limits.js";
import { KINDS } from "../../src/engine/marks.js";
import { fakeBoard } from "./board-fakes.mjs";
import { IDS, validator } from "./validate.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
const DIR = path.join(here, "fixtures/resolved");
const RESOLVED = readdirSync(DIR).filter((f) => f.endsWith(".json")).map((f) => JSON.parse(readFileSync(path.join(DIR, f), "utf8")));
const MENU = RESOLVED.map((r) => r.figure);
const { validate } = validator();

const FACTS = { kind: "function", params: [{ name: "xs", type: "list<int>" }, { name: "n", type: "int" }], example: { id: "t", args: { xs: [3, 1, 2], n: 4 }, out: 2 } };
let seq = 0;
const tag = (...cues) => ({ text: "[BOARD …]", cues: cues.map(([verb, args]) => ({ verb, text: `${verb} ${JSON.stringify(args)}`, args })) });
const apply = (board, ...cues) => board.apply(tag(...cues), ++seq);
const ok = (result) => assert.ok(result.ok, JSON.stringify(result));
const fails = (result, code) => assert.deepEqual([result.ok, result.code], [false, code], JSON.stringify(result));

async function opened(room = "lesson", options = {}) {
  const fake = await fakeBoard(options);
  fake.board.open({ room, facts: FACTS, figures: MENU, values: {} });
  return fake;
}

describe("board", () => {
  test("open gives this client's engine info and an empty report", async () => {
    const { board } = await fakeBoard();
    const out = board.open({ room: "lesson", facts: FACTS, figures: MENU, values: {} });
    assert.deepEqual(out.engine, client);
    assert.deepEqual([out.report.through, out.report.focus, out.report.figures], [0, null, []]);
    assert.deepEqual(validate({ $ref: `${IDS.board}#/$defs/report` }, out.report), []);
  });

  test("show puts every menu figure up, oldest first, and the last shown is in focus", async () => {
    const { board, host } = await opened();
    for (const figure of MENU) ok(apply(board, ["show", { figure: figure.id }]).results[0]);
    const { report } = apply(board);
    assert.deepEqual(report.figures.map((f) => f.id), MENU.map((f) => f.id));
    assert.equal(report.focus, MENU.at(-1).id);
    assert.deepEqual(validate({ $ref: `${IDS.board}#/$defs/report` }, report), []);
    for (const figure of MENU) assert.ok(host.written.has(figure.id));
  });

  test("show f:g shows up to g, add shows the next, and nothing left is refused (R12), outside a lesson", async () => {
    for (const resolved of RESOLVED.filter((r) => r.groups.length > 1)) {
      const { board, host } = await opened("debrief");
      const id = resolved.figure.id;
      ok(apply(board, ["show", { figure: id }]).results[0]);
      let first = apply(board).report.figures[0].groups;
      assert.equal(first[0].shown, true, id);
      assert.ok(!first.at(-1).shown, id);
      const before = host.written.get(id).shown.length;
      let steps = 0;
      while (apply(board, ["add", {}]).results[0].ok) steps += 1;
      assert.ok(steps >= 1, id);
      assert.ok(host.written.get(id).shown.length > before, id);
      const last = apply(board, ["add", {}]).results[0];
      fails(last, "bad-target");
      assert.equal(last.hint, NOTHING_LEFT);
      // In a lesson an add of what is up already is done, nothing added (figure.json engine.showAdd).
      const { board: lesson } = await opened();
      ok(apply(lesson, ["show", { figure: id, upto: "all" }]).results[0]);
      const done = apply(lesson, ["add", {}]).results[0];
      ok(done);
      assert.match(done.did, /up already/);
      const { board: again } = await opened();
      ok(apply(again, ["show", { figure: id, upto: resolved.groups.at(-1).id }]).results[0]);
      assert.ok(apply(again).report.figures[0].groups.every((g) => g.shown), id);
      fails(apply(again, ["show", { figure: id, upto: "no-such-group" }]).results[0], "bad-target");
    }
  });

  test("a group with each comes one part at a time, and the report counts them", async () => {
    for (const resolved of RESOLVED.filter((r) => r.groups.some((g) => g.each))) {
      const { board } = await opened();
      const id = resolved.figure.id;
      apply(board, ["show", { figure: id, upto: "all" }]);
      const each = apply(board).report.figures[0].groups.find((g) => resolved.groups.find((r) => r.id === g.id).each);
      assert.equal(each.partsShown, each.parts, id);
      const { board: slow } = await opened();
      apply(slow, ["show", { figure: id }]);
      let report = apply(slow).report;
      for (let i = 0; i < 20 && !report.figures[0].groups.every((g) => g.shown); i++) {
        const before = report.figures[0].groups.find((g) => g.id === each.id).partsShown;
        report = apply(slow, ["add", {}]).report;
        const after = report.figures[0].groups.find((g) => g.id === each.id).partsShown;
        assert.ok(after - before <= 1, `${id}: one part at a time`);
      }
    }
  });

  test("a mark on a part; the same words move it; a kind keeps what figure.json says", async () => {
    const { board } = await opened();
    const resolved = RESOLVED.find((r) => r.parts.some((p) => p.kind === "cell"));
    const id = resolved.figure.id;
    apply(board, ["show", { figure: id, upto: "all" }]);
    ok(apply(board, ["pointer", { where: `${id}:0`, words: "this one" }]).results[0]);
    ok(apply(board, ["pointer", { where: "1", words: "this one" }]).results[0]);
    let marks = apply(board).report.figures[0].marks.filter((m) => m.kind === "pointer");
    assert.deepEqual(marks.filter((m) => m.at[0] === "1").length, 1);
    const stored = resolved.marks.length;
    const keeps = KINDS.cross.keeps;
    for (let i = 0; i <= keeps; i++) ok(apply(board, ["cross", { where: ["0"] }]).results[0]);
    marks = apply(board).report.figures[0].marks;
    assert.equal(marks.filter((m) => m.kind === "cross").length, keeps);
    ok(apply(board, ["unmark", {}]).results[0]);
    assert.equal(apply(board).report.figures[0].marks.length, stored, "stored marks stay");
    fails(apply(board, ["unmark", { figure: id, mark: "no-such" }]).results[0], "bad-target");
  });

  test("a mark the placer refuses is refused with its code and leaves nothing", async () => {
    const { board } = await opened("lesson", { refuseMarks: new Set(["big"]) });
    const id = RESOLVED.find((r) => r.parts.some((p) => p.kind === "cell")).figure.id;
    apply(board, ["show", { figure: id, upto: "all" }]);
    fails(apply(board, ["bracket", { from: "0", to: "1", words: "too wide", named: "big" }]).results[0], "too-big");
    assert.ok(!apply(board).report.figures[0].marks.some((m) => m.id === "big"));
  });

  test("a callout with no room becomes a pointer with its words cut, then a point; each said by a fallback effect", async () => {
    const { board, host } = await opened("lesson", { refuseMarks: new Set(["big", "the-smaller-half"]) });
    const id = RESOLVED.find((r) => r.parts.some((p) => p.kind === "cell")).figure.id;
    apply(board, ["show", { figure: id, upto: "all" }]);
    const one = apply(board, ["callout", { where: "0", words: "keep the larger half, then drop it", named: "big" }]);
    ok(one.results[0]);
    const cut = "keep-the-larger";
    assert.ok([..."keep the larger"].length <= CUES_FIGURE.marks.pointer.text);
    assert.deepEqual(one.results[0].effects.slice(0, 2), [{ kind: "fallback", figure: id, id: cut, became: "pointer", reason: "too-big" }, { kind: "marked", figure: id, id: cut }]);
    assert.ok(one.report.figures[0].marks.some((m) => m.kind === "pointer" && m.id === cut && m.words === "keep the larger"), JSON.stringify(one.report.figures[0].marks));
    assert.deepEqual(validate({ $ref: `${IDS.board}#/$defs/result` }, one.results[0]), []);
    // Its pointer refused too: a point, which leaves nothing.
    const lasers = host.calls.filter(([c]) => c === "laser").length;
    const two = apply(board, ["callout", { where: "1", words: "the smaller half", named: "big" }]);
    ok(two.results[0]);
    assert.deepEqual(two.results[0].effects, [{ kind: "fallback", figure: id, became: "point", reason: "too-big" }]);
    assert.equal(host.calls.filter(([c]) => c === "laser").length, lasers + 1);
    assert.ok(!two.report.figures[0].marks.some((m) => m.id === "big" || m.id === "the-smaller-half"));
  });

  test("an arrow with no room becomes a straight one, said by a fallback effect", async () => {
    const { board } = await opened("lesson", { refuseMarks: new Set(["bent"]), refuseUnless: (m) => m.straight });
    const id = RESOLVED.find((r) => r.parts.some((p) => p.kind === "cell")).figure.id;
    apply(board, ["show", { figure: id, upto: "all" }]);
    const out = apply(board, ["arrow", { from: "0", to: "1", named: "bent" }]);
    ok(out.results[0]);
    assert.deepEqual(out.results[0].effects[0], { kind: "fallback", figure: id, id: "bent", became: "line", reason: "too-big" });
  });

  test("points run last, results stay in written order, and the laser goes where the parts are", async () => {
    const { board, host } = await opened();
    const id = RESOLVED.find((r) => r.parts.some((p) => p.kind === "cell")).figure.id;
    const out = apply(board, ["point", { where: [`${id}:0`] }], ["show", { figure: id }]);
    assert.deepEqual(out.results.map((r) => r.ok), [true, true]);
    assert.ok(out.results[0].cue.startsWith("point"));
    assert.equal(host.calls.filter(([c]) => c === "laser").length, 1);
    assert.equal(out.report.through, seq);
  });

  test("words: the focus first, then the other figures, then the learner's words in a lesson only (R11)", async () => {
    for (const room of ["lesson", "interview"]) {
      const { board } = await opened(room, { learner: ["a word of mine"] });
      const id = MENU[0].id;
      apply(board, ["show", { figure: id }]);
      const result = apply(board, ["point", { where: ['"word of mine"'] }]).results[0];
      if (room === "lesson") ok(result);
      else fails(result, "bad-target");
    }
  });

  test("see and put make figures in focus; the same name again replaces in place, but never the question's example", async () => {
    const { board, host } = await opened();
    ok(apply(board, ["see", { scope: null, name: "xs" }]).results[0]);
    let report = apply(board).report;
    assert.deepEqual([report.focus, report.figures.length], ["xs", 1]);
    ok(apply(board, ["highlight", { where: ["0"], tone: "good" }]).results[0]);
    const value = (t) => ({ k: "n", t });
    // Another example under the question's name: the question's example stays, with its marks, as xs-example (engine.example).
    const did = apply(board, ["put", { sets: [{ name: "xs", rows: [[value("5"), value("6"), value("7"), value("8")]] }] }]).results[0].did;
    assert.match(did, /xs-example/);
    report = apply(board).report;
    assert.deepEqual(report.figures.map((f) => [f.id, f.title, f.marks.map((m) => m.id)]), [["xs-example", "xs", ["good"]], ["xs", "xs, another example", []]]);
    assert.equal(report.focus, "xs");
    assert.deepEqual(host.calls.filter(([c]) => c === "rename"), [["rename", "xs", "xs-example"]]);
    // Made again from other data, it takes off the marks on it and says so (address.replace).
    ok(apply(board, ["highlight", { where: ["xs:1"], tone: "bad" }]).results[0]);
    assert.match(apply(board, ["put", { sets: [{ name: "xs", rows: [[value("9")]] }] }]).results[0].did, /took off bad/);
    assert.deepEqual(apply(board).report.figures.map((f) => [f.id, f.marks.map((m) => m.id)]), [["xs-example", ["good"]], ["xs", []]]);
    // The question's example again takes the kept copy back under its name and takes the other example off.
    assert.match(apply(board, ["put", { sets: [{ name: "xs", rows: [["3", "1", "2"].map(value)] }] }]).results[0].did, /took off xs, the other example/);
    report = apply(board).report;
    assert.deepEqual(report.figures.map((f) => [f.id, f.title]), [["xs", "xs"]]);
    ok(apply(board, ["note", { words: "a line", named: "card" }]).results[0]);
    ok(apply(board, ["picture", { items: [{ name: "thing" }] }]).results[0]);
    assert.equal(apply(board).report.figures.length, 3);
  });

  test("put named stands beside the figure of its name, the question's example untouched", async () => {
    const { board } = await opened();
    const value = (t) => ({ k: "n", t });
    ok(apply(board, ["see", { scope: null, name: "xs" }]).results[0]);
    ok(apply(board, ["put", { sets: [{ name: "xs", rows: [["1", "2"].map(value)] }], named: "before" }]).results[0]);
    ok(apply(board, ["put", { sets: [{ name: "xs", rows: [["1", "3"].map(value)] }], named: "after" }]).results[0]);
    const report = apply(board).report;
    assert.deepEqual(report.figures.map((f) => [f.id, f.title]), [["xs", "xs"], ["before", "xs"], ["after", "xs"]]);
    assert.equal(report.focus, "after");
    // Without named, a put of the name still replaces in place (cues.json reading.named).
    ok(apply(board, ["put", { sets: [{ name: "left", rows: [["1"].map(value)] }] }]).results[0]);
    ok(apply(board, ["put", { sets: [{ name: "left", rows: [["2"].map(value)] }] }]).results[0]);
    assert.equal(apply(board).report.figures.filter((f) => f.id === "left").length, 1);
  });

  test("named never takes an id the question's example, its kept copy or a menu figure holds", async () => {
    const { board } = await opened();
    const value = (t) => ({ k: "n", t });
    ok(apply(board, ["see", { scope: null, name: "xs" }]).results[0]);
    ok(apply(board, ["highlight", { where: ["0"], tone: "good" }]).results[0]);
    const taken = apply(board, ["put", { sets: [{ name: "xs", rows: [["9", "9"].map(value)] }], named: "xs" }]).results[0];
    fails(taken, "bad-target");
    assert.match(taken.hint, /taken/);
    ok(apply(board, ["put", { sets: [{ name: "xs", rows: [["9", "8"].map(value)] }] }]).results[0]);
    fails(apply(board, ["note", { words: "w", named: "xs-example" }]).results[0], "bad-target");
    fails(apply(board, ["see", { scope: null, name: "xs", named: "xs-example" }]).results[0], "bad-target");
    fails(apply(board, ["picture", { items: [{ name: "thing" }], named: MENU[0].id }]).results[0], "bad-target");
    assert.deepEqual(apply(board).report.figures.map((f) => [f.id, f.marks.map((m) => m.id)]), [["xs-example", ["good"]], ["xs", []]]);
  });

  test("a put part by part goes up with its first part, and add shows the next until nothing is left", async () => {
    const { board, host } = await opened("debrief");
    const value = (t) => ({ k: "n", t });
    ok(apply(board, ["put", { sets: [{ name: "w", rows: [["4", "2", "7"].map(value)] }], view: "array", parts: true }]).results[0]);
    const shown = () => host.written.get("w").shown.length;
    const first = shown();
    ok(apply(board, ["add", { figure: "w" }]).results[0]);
    assert.ok(shown() > first);
    ok(apply(board, ["add", {}]).results[0]);
    const last = apply(board, ["add", {}]).results[0];
    fails(last, "bad-target");
    assert.equal(last.hint, NOTHING_LEFT);
    // show figure:all puts the whole of a fresh one up at once.
    ok(apply(board, ["put", { sets: [{ name: "v", rows: [["4", "2", "7"].map(value)] }], parts: true }]).results[0]);
    ok(apply(board, ["show", { figure: "v", upto: "all" }]).results[0]);
    fails(apply(board, ["add", { figure: "v" }]).results[0], "bad-target");
  });

  test("an arrow joins two figures on the board: a mark of the first, drawn by the board, hidden once the other goes", async () => {
    const { board, host } = await opened();
    const value = (t) => ({ k: "n", t });
    ok(apply(board, ["see", { scope: null, name: "xs" }]).results[0]);
    ok(apply(board, ["put", { sets: [{ name: "left", rows: [["1", "2"].map(value)] }] }]).results[0]);
    ok(apply(board, ["arrow", { from: "xs:0", to: "left:1", words: "same" }]).results[0]);
    let report = apply(board).report;
    assert.deepEqual(report.figures.map((f) => [f.id, f.marks.map((m) => [m.id, m.hidden])]), [["xs", [["arrow-1", false]]], ["left", []]]);
    const links = host.written.get("@links");
    assert.ok(links && links.markItems.some((it) => it.t === "line" && it.end === "arrow"), "the board draws the arrow");
    assert.ok(links.markItems.some((it) => it.t === "text" && it.text === "same"));
    // Any other mark keeps its two ends on one figure.
    fails(apply(board, ["bracket", { from: "xs:0", to: "left:1" }]).results[0], "bad-mark");
    ok(apply(board, ["clear", { figure: "left" }]).results[0]);
    report = apply(board).report;
    assert.deepEqual(report.figures[0].marks.map((m) => [m.id, m.hidden]), [["arrow-1", true]]);
    assert.ok(!host.written.has("@links"), "the board's arrow ink goes with it");
  });

  test("clear removes one figure, or every one", async () => {
    const { board, host } = await opened();
    for (const figure of MENU.slice(0, 3)) apply(board, ["show", { figure: figure.id }]);
    ok(apply(board, ["clear", { figure: MENU[0].id }]).results[0]);
    assert.deepEqual(apply(board).report.figures.map((f) => f.id), MENU.slice(1, 3).map((f) => f.id));
    fails(apply(board, ["clear", { figure: MENU[0].id }]).results[0], "bad-target");
    ok(apply(board, ["clear", {}]).results[0]);
    assert.deepEqual(apply(board).report.figures, []);
    assert.ok(host.calls.some(([c]) => c === "remove"));
  });

  test("a figure the learner erased is reported gone", async () => {
    const id = MENU[0].id;
    const { board } = await opened("lesson", { gone: new Set([id]) });
    apply(board, ["show", { figure: id }]);
    assert.equal(apply(board).report.figures[0].gone, true);
  });

  test("a figure that is not on the menu, or that the engine refused, is refused when shown", async () => {
    const { board } = await fakeBoard();
    const needsRun = { format: 1, id: "later", form: "row", made: "code", row: { strips: [{ id: "s", from: { each: "{{run.xs}}" } }] } };
    board.open({ room: "lesson", facts: FACTS, figures: [...MENU, needsRun], values: {} });
    fails(apply(board, ["show", { figure: "no-such" }]).results[0], "bad-target");
    const refused = apply(board, ["show", { figure: "later" }]).results[0];
    assert.deepEqual([refused.code, refused.at], ["unbound-name", "data.run"]);
  });

  test("the board performs exactly the verbs of formats/client.json (R2)", async () => {
    // run and step are performed ahead of client.json, which lists them when the app that reads them lands (see the
    // `about` in formats/client.json). Until then the reader drops them, so none reaches the page. try is performed ahead the same
    // way until client.json names it.
    const AHEAD = ["run", "step", "try"];
    const { board } = await opened();
    for (const verb of Object.keys(CUES.verbs)) {
      const result = apply(board, [verb, {}]).results[0];
      if (client.verbs.includes(verb) || AHEAD.includes(verb)) assert.notEqual(result.code, "newer-format", verb);
      else fails(result, "newer-format");
    }
  });

  test("every result and report is one formats/board.schema.json takes", async () => {
    const { board } = await opened();
    const out = apply(board, ["show", { figure: MENU[0].id }], ["add", {}], ["point", { where: ["nothing-here"] }], ["clear", {}]);
    for (const result of out.results) assert.deepEqual(validate({ $ref: `${IDS.board}#/$defs/result` }, result), [], JSON.stringify(result));
    assert.deepEqual(validate({ $ref: `${IDS.board}#/$defs/report` }, out.report), []);
  });

  test("close takes the engine's ink away, and open starts again", async () => {
    const { board, host } = await opened();
    apply(board, ["show", { figure: MENU[0].id }]);
    board.close();
    assert.ok(host.calls.some(([c, id]) => c === "remove" && id === MENU[0].id));
    assert.deepEqual(board.report().figures, []);
  });

  test("in a group with each, add puts up one cell at a time; show puts up the first group whole", async () => {
    const cells = ["p", "q", "r"].map((text) => ({ text }));
    const figure = { format: 1, id: "f", form: "row", made: "writer", reveal: [{ id: "one", each: true }], row: { strips: [{ id: "s", cells }] } };
    const { board } = await fakeBoard();
    board.open({ room: "lesson", facts: {}, figures: [figure], values: {} });
    ok(apply(board, ["add", { figure: "f" }]).results[0]);
    let group = apply(board).report.figures[0].groups[0];
    assert.deepEqual([group.parts, group.partsShown], [cells.length, 1]);
    for (let shown = 2; shown <= cells.length; shown++) {
      const out = apply(board, ["add", {}]);
      ok(out.results[0]);
      group = out.report.figures[0].groups[0];
      assert.deepEqual([group.partsShown, group.shown], [shown, true]);
    }
    // In a lesson an add with nothing left is done, nothing added (figure.json engine.showAdd).
    assert.match(apply(board, ["add", {}]).results[0].did, /up already/);
    const { board: other } = await fakeBoard();
    other.open({ room: "lesson", facts: {}, figures: [figure], values: {} });
    ok(apply(other, ["show", { figure: "f" }]).results[0]);
    group = apply(other).report.figures[0].groups[0];
    assert.deepEqual([group.partsShown, group.shown], [cells.length, true]);
  });

  test("a stored mark on a made part is hidden until that part is shown", async () => {
    const items = { a: 1, b: 2, c: 3 };
    const figure = { format: 1, id: "f", form: "card", made: "code", reveal: [{ id: "one", each: true }], data: { given: { m: items } }, card: { from: { each: "{{given.m}}" } }, marks: [{ kind: "cross", at: [String(Object.keys(items).length - 1)] }] };
    const { board, host } = await fakeBoard();
    board.open({ room: "lesson", facts: {}, figures: [figure], values: {} });
    ok(apply(board, ["add", { figure: "f" }]).results[0]);
    let report = apply(board).report;
    assert.equal(report.figures[0].groups[0].partsShown, 1);
    assert.deepEqual(report.figures[0].marks.map((m) => m.hidden), [true]);
    assert.equal(host.written.get("f").markItems.length, 0);
    ok(apply(board, ["show", { figure: "f", upto: "all" }]).results[0]);
    report = apply(board).report;
    assert.deepEqual(report.figures[0].marks.map((m) => m.hidden), [false]);
    assert.equal(host.written.get("f").markItems.length, 1);
  });

  test("a menu figure refused at open for its size keeps have and limit when shown", async () => {
    const most = limitOf("strip-cells", "lesson");
    const figure = { format: 1, id: "f", form: "row", made: "writer", row: { strips: [{ id: "s", cells: Array.from({ length: most + 1 }, () => ({ text: "x" })) }] } };
    const { board } = await fakeBoard();
    board.open({ room: "lesson", facts: {}, figures: [figure], values: {} });
    const result = apply(board, ["show", { figure: "f" }]).results[0];
    fails(result, "too-many");
    assert.deepEqual([result.have, result.limit], [most + 1, most]);
  });
});
