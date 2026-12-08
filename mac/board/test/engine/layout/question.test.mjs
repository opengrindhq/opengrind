// Tests of src/engine/layout/question.js: a question picture, a network of style flow with a node of kind unknown.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { check } from "../../../src/engine/layout/check.js";
import { itemBounds } from "../../../src/engine/layout/frame.js";
import { layout, moduleFor } from "../../../src/engine/layout/index.js";
import { placeMarks } from "../../../src/engine/layout/marks.js";
import { isQuestion } from "../../../src/engine/layout/question.js";
import { revealPlan } from "../../../src/engine/reveal.js";
import { resolve } from "../../../src/engine/resolve.js";
import { statesOf } from "../../../src/engine/state.js";
import { IDS, validator } from "../validate.mjs";
import { HASHING, LONG, SHORTENER } from "./question-figures.mjs";

const { validate } = validator();
const ROOMS = ["page", "lesson", "interview"];

function resolved(figure, room = "lesson") {
  const session = { room, facts: null, values: { estimates: {} } };
  const r = resolve(figure, session, statesOf(figure, session)[0]);
  assert.ok(!r.refuse, JSON.stringify(r.refuse));
  return r;
}
const lay = (figure, room = "lesson") => {
  // An interview shows a writer's figure's example groups only; code's figure is shown whole.
  const r = resolved(room === "interview" ? { ...figure, made: "code" } : figure, room);
  return { r, laid: layout([r], { room, plan: revealPlan(r) }) };
};
const own = (laid, part) => laid.parts[part].items.map((i) => laid.items[i]);
const box = (laid, part) => laid.parts[part].box;
const middle = (b) => [b[0] + b[2] / 2, b[1] + b[3] / 2];
const ink = (laid) => {
  const all = laid.items.map(itemBounds);
  const x0 = Math.min(...all.map((b) => b[0]));
  return Math.max(...all.map((b) => b[0] + b[2])) - x0;
};

describe("layout/question", () => {
  test("a flow is a question picture only when a node is of kind unknown", () => {
    assert.ok(isQuestion(HASHING));
    assert.equal(moduleFor(HASHING), "question");
    const plain = { ...HASHING, network: { ...HASHING.network, nodes: HASHING.network.nodes.map((n) => (n.kind === "unknown" ? { ...n, kind: "step" } : n)) } };
    assert.ok(!isQuestion(plain));
    assert.equal(moduleFor(plain), "layered");
    assert.ok(!isQuestion({ ...HASHING, network: { ...HASHING.network, style: "system" } }));
  });

  test("callers on the left, the unknown in the middle, what it serves on the right, the chips under everything", () => {
    const { laid } = lay(HASHING);
    const [callers, unknown, servers] = ["callers", "unknown", "servers"].map((id) => box(laid, id));
    assert.ok(callers[0] + callers[2] < unknown[0], "callers left of the unknown");
    assert.ok(unknown[0] + unknown[2] < servers[0], "servers right of it");
    assert.ok(Math.abs(middle(callers)[1] - middle(unknown)[1]) < 2 && Math.abs(middle(servers)[1] - middle(unknown)[1]) < 2, "on one level");
    const chips = ["lookups", "count", "batch", "moves"].map((id) => box(laid, id));
    const bottom = Math.max(...["callers", "unknown", "servers", "joins", "dies"].map((id) => box(laid, id)[1] + box(laid, id)[3]));
    for (const c of chips) assert.ok(c[1] > bottom, "chips under the drawing and the events");
    assert.equal(new Set(chips.map((c) => c[2])).size, 1, "one width");
    assert.equal(new Set(chips.map((c) => c[1])).size, 1, "one row");
    for (let k = 1; k < chips.length; k += 1) assert.ok(chips[k][0] > chips[k - 1][0], "in the order written");
  });

  test("the unknown is a dashed box with a big ? in the accent and its words in grey", () => {
    const { laid } = lay(HASHING);
    const items = own(laid, "unknown");
    const outline = items.find((it) => it.t === "box");
    assert.equal(outline.dash, "dashed");
    assert.ok(outline.sketch);
    const mark = items.find((it) => it.t === "text" && it.text === "?");
    assert.equal(mark.color, "accent");
    assert.ok(mark.size > 30);
    assert.ok(items.some((it) => it.t === "text" && it.text === "which server holds it?" && it.color === "grey"));
  });

  test("each kind has its glyph: a stack of cards, a person, a pill, a sheet", () => {
    const { laid } = lay(HASHING);
    assert.equal(own(laid, "callers").filter((it) => it.t === "box").length, 3, "many: three cards");
    const url = lay(SHORTENER).laid;
    const person = own(url, "maker");
    assert.ok(person.some((it) => it.t === "box" && it.shape === "ellipse"), "a head");
    assert.ok(person.filter((it) => it.t === "line").length >= 3, "a body, arms and legs");
    const name = person.find((it) => it.t === "text" && it.text === "Ana");
    assert.ok(name.y > person.find((it) => it.shape === "ellipse").y + 40, "the name under the figure");
    const pill = own(url, "short");
    assert.ok(pill.some((it) => it.t === "box" && it.radius >= 15));
    assert.equal(pill.find((it) => it.t === "text").color, "accent");
    assert.ok(own(url, "page").filter((it) => it.t === "line").length === 3, "a sheet with three lines");
  });

  test("a line runs into the unknown from the left and out of it to the right, its words on it", () => {
    const { laid } = lay(SHORTENER);
    const line = (part) => own(laid, part).find((it) => it.t === "line");
    const u = box(laid, "unknown");
    const into = line("long");
    assert.ok(into.pts[0][0] < u[0] && Math.abs(into.pts.at(-1)[0] - u[0]) < 10, "ends at the unknown's left side");
    assert.equal(into.end, "arrow");
    const out = line("gives");
    assert.ok(Math.abs(out.pts[0][0] - (u[0] + u[2])) < 10 && out.pts.at(-1)[0] > u[0] + u[2], "leaves its right side");
    assert.equal(into.pts[0][1], into.pts.at(-1)[1], "level");
    // With as many on each side, rows pair off: the two lines of a row are level.
    assert.equal(line("long").pts[0][1], line("gives").pts[0][1]);
    assert.equal(line("open").pts[0][1], line("sends").pts[0][1]);
    const words = own(laid, "long").find((it) => it.t === "text");
    assert.equal(words.text, "a long address");
    assert.ok(words.x > into.pts[0][0] && words.x + words.w < into.pts.at(-1)[0], "on the line, short of both ends");
  });

  test("an event stands under what it changes, an arrow up into it in its tone", () => {
    const { laid } = lay(HASHING);
    const servers = box(laid, "servers");
    for (const [id, tone] of [["joins", "good"], ["dies", "bad"]]) {
      const items = own(laid, id);
      const arrow = items.find((it) => it.t === "line");
      assert.equal(arrow.stroke, tone);
      assert.equal(arrow.end, "arrow");
      const tip = arrow.pts.at(-1);
      assert.ok(tip[0] >= servers[0] && tip[0] <= servers[0] + servers[2], "into the servers");
      assert.ok(tip[1] > servers[1] + servers[3] && tip[1] < servers[1] + servers[3] + 10, "just under them");
      assert.ok(arrow.pts[0][1] > tip[1] + 20, "from below");
      assert.equal(items.find((it) => it.t === "text").color, tone);
    }
  });

  test("each stage shows its own parts, and nothing moves when the events come", () => {
    const { r, laid } = lay(HASHING);
    assert.deepEqual(revealPlan(r).map((s) => s.group), ["ask", "change"]);
    const parts = (k) => [...new Set(laid.reveal[k].map((i) => laid.items[i].part))].sort();
    assert.deepEqual(parts(1), ["/network/edges#2", "/network/edges#3", "batch", "dies", "joins", "moves"].filter((p) => laid.parts[p]?.items.length).sort());
    assert.ok(parts(0).includes("unknown") && parts(0).includes("lookups") && !parts(0).includes("joins"));
    // One layout for every stage: the second only adds items, so what the first showed stays where it was.
    assert.equal(laid.reveal[0].filter((i) => laid.reveal[1].includes(i)).length, 0);
  });

  test("every part has a box a highlight or a point can take, and a lit chip tints under its words", () => {
    const { r, laid } = lay(HASHING);
    for (const id of ["callers", "unknown", "servers", "joins", "dies", "lookups", "count", "batch", "moves"]) assert.ok(box(laid, id)[2] > 0, id);
    const out = placeMarks(laid, [{ id: "lit", kind: "highlight", at: ["moves"], targets: [["moves"]], tone: "accent" }], { room: "lesson", resolved: r });
    assert.deepEqual(out.hidden, []);
    assert.deepEqual(check(laid, out.items, "lesson", r), []);
  });

  test("no overlap and no clipping in any room, within the page's width, and the Laid keeps its contract", () => {
    for (const figure of [HASHING, SHORTENER, LONG]) {
      for (const room of ROOMS) {
        const { r, laid } = lay(figure, room);
        assert.deepEqual(validate(IDS.laid, laid), [], `${figure.id} ${room}`);
        const faults = check(laid, [], room, r).filter((p) => !(figure === LONG && room === "interview" && p.code === "too-big" && /taller/.test(p.hint)));
        assert.deepEqual(faults, [], `${figure.id} ${room}`);
        if (room === "page") assert.ok(ink(laid) <= 680 - 12, `${figure.id}: ${ink(laid)} wide, with room for the page's margin`);
      }
    }
  });

  test("long words wrap: narrower on the page than on a lesson board", () => {
    const page = lay(LONG, "page").laid;
    const lesson = lay(LONG, "lesson").laid;
    assert.ok(ink(page) < ink(lesson));
    const lines = own(page, "callers").filter((it) => it.t === "text");
    assert.ok(lines.length >= 3, "the name and the note wrap");
  });
});
