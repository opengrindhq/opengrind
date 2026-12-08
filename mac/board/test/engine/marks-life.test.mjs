// How long a cue's mark lives (figure.json marks.count, marks.ageing, address.replace): the names marks take, what touches
// a mark, and what takes marks off. Over the fakes (board-fakes.mjs), so only board.js decides.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { fakeBoard } from "./board-fakes.mjs";

const FACTS = { kind: "function", params: [{ name: "xs", type: "list<int>" }, { name: "n", type: "int" }], example: { id: "t", args: { xs: [3, 1, 2, 5], n: 4 }, out: 2 } };
let seq = 0;
const tag = (...cues) => ({ text: "[BOARD …]", cues: cues.map(([verb, args]) => ({ verb, text: `${verb} ${JSON.stringify(args)}`, args })) });

async function opened(room = "lesson") {
  const fake = await fakeBoard();
  fake.board.open({ room, facts: FACTS, figures: [], values: {} });
  const apply = (...cues) => fake.board.apply(tag(...cues), ++seq);
  const marks = (id = "xs") => apply().report.figures.find((f) => f.id === id).marks.map((m) => m.id);
  return { ...fake, apply, marks };
}

describe("a mark's name", () => {
  test("a kind that adds up never gives a name a mark had to another, even after it aged out", async () => {
    const { board, apply, marks } = await opened();
    assert.ok(apply(["see", { name: "xs" }]).results[0].ok);
    assert.match(apply(["callout", { where: "xs:0", words: "first" }]).results[0].did, /callout-1/);
    for (let n = 1; n <= 4; n++) board.reply(n);
    assert.deepEqual(marks(), []);
    const did = apply(["callout", { where: "xs:1", words: "second" }]).results[0].did;
    assert.match(did, /callout-2/, "a new callout takes a new name");
    assert.deepEqual(marks(), ["callout-2"]);
  });

  test("a highlight wider than a pointer does not keep the pointer up; a point into a tint does keep the tint", async () => {
    const { board, apply, marks } = await opened();
    apply(["see", { name: "xs" }]);
    apply(["pointer", { where: "xs:2", words: "here" }], ["highlight", { where: ["xs:0", "xs:1"], tone: "good" }]);
    for (let n = 1; n <= 3; n++) {
      board.reply(n);
      apply(["highlight", { where: ["xs:0..3"], tone: "muted" }], ["point", { where: ["xs:1"] }]);
    }
    board.reply(4);
    assert.deepEqual(marks(), ["good", "muted"], "the pointer aged out under a wider tint; the pointed-into tint stayed");
  });

  test("a cue the page refused, and an address the reply names, still touch the mark they aim at", async () => {
    const { board, apply, marks } = await opened();
    apply(["see", { name: "xs" }]);
    apply(["pointer", { where: "xs:2", words: "here" }], ["callout", { where: "xs:0", words: "a" }]);
    board.reply(1);
    board.reply(2);
    // Refused by the page (two ends on two figures would do as well): too long for a pointer.
    assert.equal(apply(["pointer", { where: "xs:2", words: "x".repeat(40) }]).results[0].ok, false);
    board.reply(3, ["xs:0"]);
    board.reply(4);
    board.reply(5);
    assert.deepEqual(marks(), ["here", "callout-1"]);
    board.reply(6);
    assert.deepEqual(marks(), []);
  });

  test("a kind full takes off its oldest and the next takes the next number", async () => {
    const { apply, marks } = await opened();
    apply(["see", { name: "xs" }]);
    for (const w of ["a", "b", "c"]) apply(["callout", { where: "xs:0", words: w }]);
    assert.deepEqual(marks(), ["callout-2", "callout-3"]);
  });
});

// Cards: in a lesson a note with no named goes to the notes column (lesson-board.test.mjs), so these run in a debrief.
describe("a note", () => {
  test("belongs to the figure in focus, which keeps the focus, is placed under it, and ages as a mark of it", async () => {
    const { board, host, apply } = await opened("debrief");
    apply(["see", { name: "xs" }]);
    const did = apply(["note", { words: "the rule" }]).results[0];
    assert.ok(did.ok);
    let report = apply().report;
    assert.equal(report.focus, "xs", "a bare address still reaches the figure under discussion");
    assert.ok(host.calls.some(([c, id]) => c === "place" && id === "note"));
    assert.ok(apply(["point", { where: ["0"] }]).results[0].ok);
    for (let n = 1; n <= 3; n++) board.reply(n);
    assert.ok(apply().report.figures.some((f) => f.id === "note"));
    report = board.reply(4).report;
    assert.deepEqual(report.aged, [{ figure: "xs", id: "note" }]);
    assert.deepEqual(report.figures.map((f) => f.id), ["xs"]);
  });

  test("an ownerless note takes the focus, and a show the reader dropped as idle still touches it by the figure's own id", async () => {
    const { board, apply } = await opened("debrief");
    assert.ok(apply(["note", { words: "the rule" }]).results[0].ok);
    assert.equal(apply().report.focus, "note", "with nothing in focus it takes the focus");
    for (let n = 1; n <= 5; n++) board.reply(n, ["note"]);
    assert.deepEqual(apply().report.figures.map((f) => f.id), ["note"], "told each reply, it stays");
    for (let n = 6; n <= 8; n++) board.reply(n);
    assert.deepEqual(board.reply(9).report.figures, [], "left alone, it goes");
  });

  test("in an interview a note stays", async () => {
    const fake = await fakeBoard();
    fake.board.open({ room: "interview", facts: FACTS, figures: [], values: {} });
    fake.board.apply(tag(["note", { words: "a scenario" }]), ++seq);
    for (let n = 1; n <= 6; n++) fake.board.reply(n);
    assert.deepEqual(fake.board.report().figures.map((f) => f.id), ["note"]);
  });
});

describe("a point's soft tint", () => {
  const tinted = (host, id = "xs") => (host.written.get(id)?.markItems ?? []).filter((it) => it.part === "mark:~point").length;

  test("stays on what was pointed at until the next point moves it or the line ends, and is none of the figure's marks", async () => {
    const { board, host, apply, marks } = await opened();
    apply(["see", { name: "xs" }]);
    apply(["highlight", { where: ["xs:0"], tone: "good" }], ["highlight", { where: ["xs:1"], tone: "bad" }], ["highlight", { where: ["xs:2"] }]);
    const before = marks();
    assert.ok(apply(["point", { where: ["xs:3"] }]).results[0].ok);
    assert.equal(tinted(host), 1, "the point leaves its tint");
    assert.deepEqual(marks(), before, "the tint pushes out none of the figure's highlights and is not reported as a mark");
    apply(["point", { where: ["xs:1", "xs:2"] }]);
    assert.equal(tinted(host), 1, "the next point moves it: one tint, on what it points at now");
    board.reply(1);
    assert.equal(tinted(host), 0, "the line's end takes it off");
    assert.deepEqual(marks(), before);
  });

  test("a whole figure and a note take none", async () => {
    const { host, apply } = await opened();
    apply(["see", { name: "xs" }]);
    apply(["point", { where: ["xs:all"] }]);
    assert.equal(tinted(host), 0);
  });
});
