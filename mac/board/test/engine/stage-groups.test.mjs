// A reveal group with no parts of its own is still a stage on the live board when it does something: brings stored
// marks, changes values (reveal.given) or drops parts (reveal.drop). Each can be shown by name, and shows its change.

import assert from "node:assert/strict";
import { test } from "node:test";

import { createBoard } from "../../src/engine/board.js";
import { check } from "../../src/engine/layout/check.js";
import { layout } from "../../src/engine/layout/index.js";
import { placeMarks } from "../../src/engine/layout/marks.js";
import { fakeHost } from "./board-fakes.mjs";

const figure = {
  format: 1,
  id: "map",
  form: "network",
  data: { given: { job: "Midnight job" } },
  reveal: [
    { id: "start" },
    { id: "mark" },
    { id: "rename", given: { job: "Recount" } },
    { id: "leave", drop: ["db"] },
  ],
  network: {
    style: "system",
    nodes: [
      { id: "web", label: "Trending page", kind: "client" },
      { id: "job", label: "{{given.job}}", kind: "service" },
      { id: "db", label: "Views table", kind: "database" },
    ],
    edges: [{ from: "web", to: "db", label: "reads" }, { from: "job", to: "db" }],
  },
  marks: [{ kind: "cross", at: ["db"], reveal: "mark" }],
};

let seq = 0;
const tag = (...cues) => ({ text: "[BOARD …]", cues: cues.map(([verb, args]) => ({ verb, text: `${verb} ${JSON.stringify(args)}`, args })) });

test("groups that only mark, rename or drop are stages the board shows by name", () => {
  const host = fakeHost();
  const board = createBoard({ layout, placeMarks, check, host });
  board.open({ room: "lesson", facts: {}, figures: [figure], values: {} });
  const show = (upto) => board.apply(tag(["show", { figure: "map", upto }]), ++seq).results[0];
  const groups = () => board.apply(tag(), ++seq).report.figures[0].groups.filter((g) => g.shown).map((g) => g.id);
  const written = () => host.written.get("map");
  const marks = () => written().markItems.length;
  const shownParts = () => new Set(written().shown.map((i) => written().laid.items[i]?.part));
  const words = () => written().shown.map((i) => written().laid.items[i]).filter((it) => it?.t === "text").map((it) => it.text).join(" ");

  const first = show("start");
  assert.ok(first.ok, JSON.stringify(first));
  assert.deepEqual(groups(), ["start"]);
  assert.equal(marks(), 0, "the cross waits for its group");
  assert.match(words(), /Midnight/);
  const step = (g) => {
    const got = show(g);
    assert.ok(got.ok, `${g}: ${JSON.stringify(got)}`);
  };
  step("mark");
  assert.ok(marks() > 0, "the cross comes with its group");
  step("rename");
  assert.match(words(), /Recount/);
  assert.doesNotMatch(words(), /Midnight/);
  assert.ok(shownParts().has("db"));
  step("leave");
  assert.ok(!shownParts().has("db"), "the table has left");
  assert.deepEqual(groups(), ["start", "mark", "rename", "leave"]);
});
