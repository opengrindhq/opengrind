// Tests of a lesson's notes column and map in src/engine/board.js (formats/figure.json engine.column and engine.map), over
// the fakes of board-fakes.mjs.

import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { fakeBoard } from "./board-fakes.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
const SYSTEM = JSON.parse(readFileSync(path.join(here, "fixtures/resolved/network-system.json"), "utf8")).figure;
const MAP = { ...SYSTEM, id: "diagram" };
const FACTS = { kind: null, params: [] };
let seq = 0;
const tag = (...cues) => ({ text: "[BOARD …]", cues: cues.map(([verb, args, text]) => ({ verb, text: text ?? `${verb} ${JSON.stringify(args)}`, args })) });
const ok = (result) => assert.ok(result.ok, JSON.stringify(result));

async function opened(room = "lesson") {
  const fake = await fakeBoard();
  const columns = [];
  const insets = [];
  fake.host.column = (groups) => columns.push(JSON.parse(JSON.stringify(groups)));
  fake.host.inset = (info) => insets.push(info);
  fake.board.open({ room, facts: FACTS, figures: [MAP, SYSTEM], values: {} });
  const apply = (heading, ...cues) => fake.board.apply(tag(...cues), ++seq, heading);
  return { ...fake, columns, insets, apply };
}

describe("a lesson's notes column", () => {
  test("a note with no named writes its lines under the heading, a new heading starts a group, and no figure is made", async () => {
    const { apply, columns } = await opened();
    ok(apply(null, ["show", { figure: "parts" }]).results[0]);
    const first = apply("The big picture", ["note", { words: "a line" }]).results[0];
    ok(first);
    assert.deepEqual(first.effects, []);
    ok(apply("The big picture", ["note", { words: "two\nlines" }]).results[0]);
    ok(apply("Sizes", ["note", { words: "30 TB" }]).results[0]);
    const { report } = apply("Sizes");
    assert.deepEqual(report.figures.map((f) => f.id), ["parts"]);
    assert.equal(report.focus, "parts");
    assert.deepEqual(columns.at(-1), [{ title: "The big picture", lines: ["a line", "two\nlines"] }, { title: "Sizes", lines: ["30 TB"] }]);
  });

  test("the column's last lines sent again are that note; a clear leaves the column; named makes a card", async () => {
    const { apply, columns } = await opened();
    apply("A", ["note", { words: "same" }]);
    const again = apply("A", ["note", { words: "same" }]).results[0];
    ok(again);
    assert.deepEqual(columns.at(-1), [{ title: "A", lines: ["same"] }]);
    ok(apply("A", ["clear", {}]).results[0]);
    ok(apply("A", ["note", { words: "a card", named: "card" }]).results[0]);
    assert.deepEqual(apply("A").report.figures.map((f) => f.id), ["card"]);
    assert.deepEqual(columns.at(-1), [{ title: "A", lines: ["same"] }]);
  });

  test("a line the step's group holds already, or the line just before, is not written again, case, spacing and closing marks aside", async () => {
    const { apply, columns } = await opened();
    apply("A", ["note", { words: "One." }]);
    apply("A", ["note", { words: "two" }]);
    ok(apply("A", ["note", { words: "one" }]).results[0]);
    apply("B", ["note", { words: "TWO!" }]);
    apply("B", ["note", { words: "one" }]);
    apply("B", ["note", { words: "two  " }]);
    assert.deepEqual(columns.at(-1), [{ title: "A", lines: ["One.", "two"] }, { title: "B", lines: ["one", "two  "] }]);
  });

  test("a debrief and an interview keep cards", async () => {
    for (const room of ["debrief", "interview"]) {
      const { apply, columns } = await opened(room);
      ok(apply("A", ["note", { words: "a card" }]).results[0]);
      assert.deepEqual(apply("A").report.figures.map((f) => f.id), ["note"], room);
      assert.ok(columns.every((c) => c.length === 0), room);
    }
  });

  test("a trial leaves the column as it was", async () => {
    const { board, apply, columns } = await opened();
    apply("A", ["note", { words: "kept" }]);
    const before = columns.length;
    board.trial([], tag(["note", { words: "tried" }]));
    apply("A", ["note", { words: "next" }]);
    assert.equal(columns.length, before + 1);
    assert.deepEqual(columns.at(-1), [{ title: "A", lines: ["kept", "next"] }]);
  });
});

describe("a lesson's map", () => {
  test("pinned from its first group: a group shown or added again lights it, a clear keeps it, clear diagram takes it off", async () => {
    const { apply, host, insets } = await opened();
    ok(apply(null, ["show", { figure: "diagram", upto: "first" }]).results[0]);
    assert.equal(insets.at(-1).figure, "diagram");
    ok(apply(null, ["show", { figure: "diagram", upto: "all" }]).results[0]);
    assert.equal(insets.at(-1).figure, "diagram");
    const lit = apply(null, ["show", { figure: "diagram", upto: "first" }]).results[0];
    ok(lit);
    assert.match(lit.did, /^lit diagram:first/);
    assert.ok(apply(null).report.figures[0].groups.every((g) => g.shown));
    ok(apply(null, ["add", { figure: "diagram", group: "first" }]).results[0]);
    assert.ok(insets.at(-1).keys.length > 0);
    ok(apply(null, ["show", { figure: "parts" }]).results[0]);
    ok(apply(null, ["clear", {}]).results[0]);
    assert.deepEqual(apply(null).report.figures.map((f) => f.id), ["diagram"]);
    ok(apply(null, ["clear", { figure: "diagram" }]).results[0]);
    assert.deepEqual(apply(null).report.figures, []);
    assert.equal(insets.at(-1), null);
    assert.ok(host.calls.some(([c, id]) => c === "remove" && id === "diagram"));
  });

  test("it grows in place a group at a time and never shows less", async () => {
    const { apply } = await opened();
    ok(apply(null, ["show", { figure: "diagram", upto: "first" }]).results[0]);
    const shown = () => apply(null).report.figures[0].groups.map((g) => g.shown);
    assert.deepEqual(shown(), [true, false]);
    ok(apply(null, ["clear", {}]).results[0]);
    ok(apply(null, ["add", { figure: "diagram", group: "later" }]).results[0]);
    assert.deepEqual(shown(), [true, true]);
    ok(apply(null, ["show", { figure: "diagram", upto: "first" }]).results[0]);
    assert.deepEqual(shown(), [true, true]);
  });

  test("a box with insides opens in place, and a figure of the map's boxes lights them", async () => {
    const fake = await fakeBoard();
    const insets = [];
    fake.host.inset = (info) => insets.push(info);
    const keeper = { id: "keeper", label: "keeper", kind: "database", compartments: [{ title: "each row", lines: [{ text: "a key", reveal: "later" }] }] };
    const map = { ...MAP, network: { ...MAP.network, groups: undefined, nodes: [...MAP.network.nodes.slice(0, 2), keeper] } };
    const walk = { format: 1, id: "walk", form: "sequence", title: "One ask", reveal: [{ id: "hops" }],
      sequence: { actors: [{ id: "caller", of: "diagram" }, { id: "middle", of: "diagram" }], messages: [{ from: "caller", to: "middle", label: "asks" }] } };
    fake.board.open({ room: "lesson", facts: FACTS, figures: [map, walk], values: {} });
    const apply = (...cues) => fake.board.apply(tag(...cues), ++seq, null);
    ok(apply(["show", { figure: "diagram", upto: "first" }]).results[0]);
    ok(apply(["show", { figure: "diagram", upto: "later" }]).results[0]);
    assert.deepEqual(insets.at(-1).keys, ["keeper"]);
    assert.deepEqual(apply().report.figures[0].title, "Three parts");
    ok(apply(["show", { figure: "walk" }]).results[0]);
    assert.deepEqual(insets.at(-1).keys, ["caller", "middle"]);
  });

  test("a new step's heading darkens what the last step lit, unless the tag lights it again, and the view stays", async () => {
    const { apply, host, insets } = await opened();
    apply("One", ["show", { figure: "diagram", upto: "all" }]);
    apply("One", ["show", { figure: "diagram", upto: "first" }]);
    assert.ok(insets.at(-1).keys.length > 0);
    const writes = host.calls.length;
    apply("Two", ["note", { words: "a line" }]);
    assert.deepEqual(insets.at(-1).keys, []);
    assert.ok(host.calls.length > writes);
    apply("Three", ["add", { figure: "diagram", group: "first" }]);
    assert.ok(insets.at(-1).keys.length > 0);
  });

  test("only a lesson pins it, and only the menu's system figure called diagram", async () => {
    const { apply } = await opened("debrief");
    ok(apply(null, ["show", { figure: "diagram", upto: "all" }]).results[0]);
    ok(apply(null, ["clear", {}]).results[0]);
    assert.deepEqual(apply(null).report.figures, []);
    const lesson = await opened();
    ok(lesson.apply(null, ["show", { figure: "parts", upto: "all" }]).results[0]);
    ok(lesson.apply(null, ["clear", {}]).results[0]);
    assert.deepEqual(lesson.apply(null).report.figures, []);
  });
});

describe("a Build lesson's class map", () => {
  const [CLASSES, CLASS_MAP] = JSON.parse(readFileSync(path.join(here, "fixtures/class-map.json"), "utf8")).figures;

  async function mapped(room = "lesson") {
    const fake = await fakeBoard();
    const insets = [];
    fake.host.inset = (info) => insets.push(info);
    fake.board.open({ room, facts: FACTS, figures: [CLASSES, CLASS_MAP], values: {} });
    const apply = (heading, ...cues) => fake.board.apply(tag(...cues), ++seq, heading);
    const written = () => fake.host.written.get("classes-map").laid;
    return { ...fake, insets, apply, written };
  }
  const tagsOf = (laid) => laid.items.filter((it) => String(it.part).endsWith("#tag") && it.t === "text").map((it) => `${it.part.split("#")[0]} ${it.text}`).sort();
  const boardLines = (laid) => laid.items.filter((it) => String(it.part).startsWith("/network/nodes/2/")).length;

  test("shown whole it is pinned as diagram is, and the inset names the lit classes", async () => {
    const { apply, insets } = await mapped();
    ok(apply("Big", ["show", { figure: "classes-map", upto: "all" }]).results[0]);
    assert.equal(insets.at(-1).figure, "classes-map");
    ok(apply("Big", ["point", { where: ["classes-map:game"] }]).results[0]);
    assert.equal(insets.at(-1).lit, "Game");
    ok(apply("Big", ["clear", {}]).results[0]);
    assert.deepEqual(apply("Big").report.figures.map((f) => f.id), ["classes-map"]);
  });

  test("a stage's group lights the classes it touched, tags each with its new methods or new, and fades the rest", async () => {
    const { apply, written } = await mapped();
    apply("Big", ["show", { figure: "classes-map", upto: "all" }]);
    // The map itself has no group boards, which adds only members: the class diagram's groups are the stages.
    const did = apply("Rules", ["show", { figure: "classes-map", upto: "rules" }]).results[0];
    ok(did);
    assert.match(did.did, /^lit classes-map:rules on the whole map/);
    assert.deepEqual(tagsOf(written()), ["board + isEmpty", "game + setRule", "misere-rule new", "tic-tac-toe + setRule"]);
    const faded = new Set(written().items.filter((it) => it.fade).map((it) => it.part));
    assert.ok(faded.has("win-rule") && faded.has("standard-rule") && !faded.has("game") && !faded.has("misere-rule"));
    ok(apply("Boards", ["add", { figure: "classes-map", group: "boards" }]).results[0]);
    assert.deepEqual(tagsOf(written()), ["game + start", "tic-tac-toe + startGame"]);
    assert.equal(apply("Boards", ["show", { figure: "classes-map", upto: "nothing" }]).results[0].code, "bad-target");
    // The first group is the design before any stage: lit with nothing tagged, only a later stage's class faded.
    ok(apply("Base", ["show", { figure: "classes-map", upto: "base" }]).results[0]);
    assert.deepEqual(tagsOf(written()), []);
    assert.deepEqual([...new Set(written().items.filter((it) => it.fade && !String(it.part).startsWith("/")).map((it) => it.part))], ["misere-rule"]);
  });

  test("lit by a step, the rest of the map fades; a class opened keeps its neighbours", async () => {
    const { apply, written } = await mapped();
    apply("Big", ["show", { figure: "classes-map", upto: "all" }]);
    apply("Win", ["point", { where: ["classes-map:win-rule"] }]);
    const faded = () => new Set(written().items.filter((it) => it.fade).map((it) => it.part));
    assert.ok(faded().has("tic-tac-toe") && !faded().has("win-rule"));
    apply("Board", ["add", { figure: "classes-map", group: "board" }]);
    // Board's neighbours (Game holds it, WinRule reads it) stay; the rest fade.
    assert.ok(!faded().has("board") && !faded().has("game") && !faded().has("win-rule"));
    assert.ok(faded().has("tic-tac-toe") && faded().has("standard-rule"));
  });

  test("a class opens in place with the members of the stages taught so far, and a new step closes it", async () => {
    const { apply, written, insets } = await mapped();
    apply("Big", ["show", { figure: "classes-map", upto: "all" }]);
    assert.equal(boardLines(written()), 0);
    const opened = apply("Board", ["add", { figure: "classes-map", group: "board" }]).results[0];
    ok(opened);
    assert.equal(opened.did, "opened Board on the whole map");
    const base = boardLines(written());
    assert.ok(base > 0);
    assert.equal(insets.at(-1).lit, "Board");
    // Each stage taught opens it with more: isEmpty comes with rules.
    apply("Rules", ["show", { figure: "classes-map", upto: "rules" }]);
    assert.equal(boardLines(written()), 0);
    apply("Rules", ["add", { figure: "classes-map", group: "board" }]);
    assert.equal(boardLines(written()), base + 1);
    apply("Next", ["note", { words: "a line" }]);
    assert.equal(boardLines(written()), 0);
    assert.deepEqual(insets.at(-1).keys, []);
    assert.equal(apply("Next", ["add", { figure: "classes-map", part: "game>board" }]).results[0].code, "bad-target");
    // Also when the new step's tag lights the map itself.
    apply("Open again", ["add", { figure: "classes-map", group: "board" }]);
    assert.ok(boardLines(written()) > 0);
    apply("A move", ["point", { where: ["classes-map:game"] }]);
    assert.equal(boardLines(written()), 0);
  });

  test("outside a lesson the class map is a figure like any other", async () => {
    const { apply } = await mapped("debrief");
    ok(apply(null, ["show", { figure: "classes-map", upto: "all" }]).results[0]);
    ok(apply(null, ["clear", {}]).results[0]);
    assert.deepEqual(apply(null).report.figures, []);
  });
});
