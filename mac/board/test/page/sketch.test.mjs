// The reading page's drawer (page/sketch.js): a system network or a grid drawn by the board's engine, as one SVG, the same every time.

import assert from "node:assert/strict";
import { test } from "node:test";

import { draw, drawLaid, lay, sketch } from "../../page/sketch.js";

const figure = {
  format: 1,
  id: "diagram",
  form: "network",
  title: "The whole system",
  network: {
    style: "system",
    nodes: [
      { id: "app", label: "Phone", kind: "client" },
      { id: "gw", label: "Gateway", kind: "edge" },
      { id: "orders", label: "Order service", kind: "service", lane: "write" },
      { id: "reads", label: "Read service", kind: "service", lane: "read" },
      { id: "db", label: "Order store", kind: "database" },
      { id: "q", label: "Order events", kind: "queue" },
    ],
    edges: [
      { from: "app", to: "gw", label: "HTTPS" },
      { from: "gw", to: "orders", label: "place" },
      { from: "gw", to: "reads", label: "look" },
      { from: "orders", to: "db", label: "write" },
      { from: "reads", to: "db", label: "read" },
      { from: "orders", to: "q", async: true },
    ],
  },
};

test("a system network is drawn in the system look, as one SVG cropped to its ink", () => {
  const got = sketch(figure, { id: "f1", label: "The whole system" });
  assert.deepEqual(got.problems, []);
  assert.deepEqual(got.missing, []);
  assert.match(got.svg, /^<svg class="sd sketch" [^>]*role="img" aria-label="The whole system"/);
  assert.match(got.svg, new RegExp(`style="max-width:${got.width}px"`));
  assert.ok(got.width > 300 && got.height > 100, `${got.width} x ${got.height}`);
});

test("it is the same every time: the board's seeds, nothing random", () => {
  assert.equal(sketch(figure, { id: "f1", label: "x" }).svg, sketch(figure, { id: "f1", label: "x" }).svg);
});

test("every letter drawn is an outline defined once in the SVG, under the page's own id", () => {
  const { svg } = sketch(figure, { id: "f1", label: "x" });
  const used = new Set([...svg.matchAll(/<use href="#([^"]+)"/g)].map((m) => m[1]));
  const defined = [...svg.matchAll(/<path id="([^"]+)"/g)].map((m) => m[1]);
  assert.ok(used.size > 10);
  assert.deepEqual(new Set(defined), used);
  assert.equal(defined.length, used.size);
  assert.ok(defined.every((id) => id.startsWith("f1-")));
});

test("the board's title is left to the page's caption", () => {
  const titled = sketch(figure, { id: "f1", label: "x" }).svg;
  const untitled = sketch({ ...figure, title: "Another title altogether, much longer" }, { id: "f1", label: "x" }).svg;
  assert.equal(titled, untitled);
});

test("a plain network is not the system look, and it says so", () => {
  const plain = { ...figure, network: { ...figure.network, style: "flow" } };
  assert.ok(sketch(plain, { id: "f1", label: "x" }).problems.some((p) => p.includes("plain")));
});

test("a grid is drawn in the board's look too, its words as SVG text in the page's faces", () => {
  const grid = {
    format: 1,
    id: "gate",
    form: "grid",
    title: "When can the rule change?",
    grid: {
      style: "table",
      lead: "the board",
      columns: ["a known name", "anything else"],
      rows: ["an empty board", "a mark is on it"],
      cells: [["yes", "no"], ["no", "no"]],
      tones: [{ is: "yes", tone: "good" }, { is: "no", tone: "bad" }],
    },
  };
  const got = sketch(grid, { id: "g1", label: "When can the rule change?" });
  assert.deepEqual(got.problems, []);
  assert.match(got.svg, /^<svg class="sd sketch" /);
  assert.ok(got.svg.includes(">an empty board<") && got.svg.includes(">yes<"));
  assert.equal(got.svg, sketch(grid, { id: "g1", label: "When can the rule change?" }).svg);
});

test("a picture's text shape fills its placeholders, and a network's labels follow a group's given", () => {
  const picture = {
    format: 1, id: "clock", form: "picture", look: "sketch",
    data: { given: { at: "nine" } },
    reveal: [{ id: "first" }, { id: "later", given: { at: "six" } }],
    picture: { sketch: { parts: [{ id: "time", name: "time", shapes: ["rect 0 0 120 40", "text 4 20 14 ready at {{given.at}}"] }] } },
  };
  const first = sketch(picture, { id: "p1", label: "clock", at: "first" });
  assert.deepEqual(first.problems, []);
  // Words are drawn as glyphs: "ready at nine" is eleven, "ready at six" ten, and the bare placeholder many more.
  const glyphs = (svg) => (svg.match(/<use /g) ?? []).length;
  assert.equal(glyphs(first.svg), 11);
  assert.equal(glyphs(sketch(picture, { id: "p1", label: "clock", at: "later" }).svg), 10);

  const net = {
    format: 1, id: "jobs", form: "network",
    data: { given: { job: "Midnight job" } },
    reveal: [{ id: "a" }, { id: "b", given: { job: "Recount" } }],
    network: { style: "system", nodes: [{ id: "j", label: "{{given.job}}", kind: "service" }, { id: "s", label: "Store", kind: "database" }], edges: [{ from: "j", to: "s" }] },
  };
  const whole = sketch(net, { id: "n1", label: "jobs" });
  assert.deepEqual(whole.problems, []);
  assert.match(whole.svg, /data-stages="a b"/);
  assert.notEqual(sketch(net, { id: "n1", label: "jobs", at: "a" }).svg, sketch(net, { id: "n1", label: "jobs", at: "b" }).svg);
});

test("tables drawn by hand are in plain ink, not the accent", () => {
  const tables = {
    format: 1, id: "rows", form: "network", look: "sketch", title: "One row",
    network: { style: "tables", nodes: [{ id: "payments", label: "payments", compartments: [{ title: "columns", lines: [{ text: "id", sub: "string", badge: "pk" }] }] }] },
  };
  const got = sketch(tables, { id: "t1", label: "One row" });
  assert.deepEqual(got.problems, []);
  assert.doesNotMatch(got.svg, /#5146f5/i);
});

test("a class that owns another wears a filled diamond, one that holds another a hollow one", () => {
  const heads = (kind) => {
    const svg = sketch({
      format: 1, id: "classes", form: "network", look: "sketch", title: "Two classes",
      network: { style: "classes", nodes: [{ id: "shelf", label: "Shelf" }, { id: "box", label: "Box" }], edges: [{ from: "shelf", to: "box", kind }] },
    }, { id: "c1", label: "Two classes" }).svg;
    return svg;
  };
  const [owns, holds, knows] = ["owns", "holds", "knows"].map(heads);
  assert.notEqual(owns, holds);
  assert.match(holds, /fill="#ffffff"/i, "hollow, so the line does not show through");
  assert.ok((owns.match(/<path/g) ?? []).length > 0 && owns !== knows);
});

test("a figure laid out once draws each of its stages as a fresh layout does", () => {
  const staged = { ...figure, reveal: [{ id: "take", show: ["app", "gw", "orders", "db"] }, { id: "read", show: ["reads"] }, { id: "tell", show: ["q"] }] };
  const laid = lay(staged);
  for (const at of ["take", "read", "tell", undefined, "take", "nowhere"]) {
    const options = { id: "f1", label: "The whole system", ...(at ? { at } : {}) };
    assert.deepEqual(drawLaid(laid, options), sketch(staged, options), String(at));
  }
  assert.ok(drawLaid(laid, { id: "f1", label: "x", at: "read" }).svg);
});

test("two members of a scene may name a mark alike, and each shows from its own member's stage", () => {
  const member = (id, title, group, from, to) => ({
    id, form: "row", title, reveal: [{ id: group, role: "answer" }],
    row: { strips: [{ id: "s", cells: ["d", "v", "w", "f"].map((t, i) => ({ id: `c${i}`, text: t })) }] },
    marks: [{ id: "span", kind: "bracket", at: [`c${from}`], to: `c${to}`, text: "walk" }],
  });
  const scene = { format: 1, id: "walks", look: "sketch", figures: [member("first", "first start", "one", 0, 1), member("second", "second start", "two", 1, 3)], rows: [["first"], ["second"]] };
  const laid = lay(scene);
  assert.deepEqual(laid.problems, []);
  const words = (stage) => laid.drawn[stage].filter((el) => el.type === "text" && el.text === "walk").length;
  assert.equal(words(0), 1, "the first member's walk shows at the first stage");
  assert.equal(words(1), 2, "both walks show at the second");
});

test("a highlight on a table's row tints every cell of it, over each cell's own fill", () => {
  const table = {
    format: 1, id: "pay", form: "grid", look: "sketch", title: "pay", data: { given: { rows: [["Ann", "5"], ["Bo", "4"]] } },
    reveal: [{ id: "rows", role: "example" }],
    grid: { style: "table", columns: ["name", "pay"], from: { each: "{{given.rows}}", pick: ["[0]", "[1]"], tone: "{{.[0]}}" } },
    marks: [{ id: "out", kind: "highlight", at: ["1/*"], tone: "bad" }],
  };
  const laid = lay(table);
  assert.deepEqual(laid.problems, []);
  const els = laid.drawn.at(-1);
  const tints = els.filter((el) => el.customData?.engine?.part === "mark:out");
  assert.equal(tints.length, 2, "one tint for each cell of the row");
  // Each tint is drawn after the body of the cell it covers.
  for (const tint of tints) {
    const cell = els.findIndex((el) => el.type === "rectangle" && !String(el.customData?.engine?.part).startsWith("mark") && Math.abs(el.x - tint.x) < 1 && Math.abs(el.y - tint.y) < 1);
    assert.ok(cell >= 0 && cell < els.indexOf(tint), "the tint is over its cell");
  }
});

test("a highlight with a stretch of x and one of y tints water between two columns' centres up to a level, behind the columns", () => {
  const walls = {
    format: 1, id: "walls", form: "chart", look: "sketch", title: "walls",
    data: { given: { heights: [3, 7, 2, 5], ground: 0, level: 3, a: 0, b: 3 } },
    chart: { x: { kind: "index" }, y: { label: "height" }, series: [{ id: "walls", kind: "columns", from: { each: "{{given.heights}}" } }] },
    marks: [{ id: "water", kind: "highlight", at: ["x={{given.a}}..{{given.b}}", "y={{given.ground}}..{{given.level}}"], tone: "c1" }],
  };
  const laid = lay(walls);
  assert.deepEqual(laid.problems, []);
  const els = laid.drawn.at(-1);
  const [tint] = els.filter((el) => el.customData?.engine?.part === "mark:water");
  assert.ok(tint, "the water is drawn");
  const bodies = els.filter((el) => el.type === "rectangle" && !String(el.customData?.engine?.part).startsWith("mark") && el.backgroundColor && el.backgroundColor !== "transparent" && el !== tint);
  const tallest = bodies.reduce((a, b) => (a.height > b.height ? a : b));
  const first = bodies.reduce((a, b) => (a.x < b.x ? a : b));
  const last = bodies.reduce((a, b) => (a.x > b.x ? a : b));
  // From the first column's centre to the last one's, as high as 3 is on the axis, so lower than the tallest column.
  assert.ok(Math.abs(tint.x - (first.x + first.width / 2)) < 1.5);
  assert.ok(Math.abs(tint.x + tint.width - (last.x + last.width / 2)) < 1.5);
  assert.ok(Math.abs(tint.y + tint.height - (tallest.y + tallest.height)) < 1.5, "it stands on the ground");
  assert.ok(Math.abs(tint.height - (tallest.height * 3) / 7) < 3, "up to the level");
  // Behind every column it reaches, even the one it holds whole (the 2).
  for (const body of bodies) assert.ok(els.indexOf(tint) < els.indexOf(body), "the water is behind a column");
});

test("say.stages writes each reveal group's sentence under the picture, read with the values given at that stage", () => {
  const steps = {
    format: 1, id: "steps", form: "grid", look: "sketch", title: "rows", data: { given: { kept: 2 } },
    reveal: [{ id: "all", role: "example", label: "every row" }, { id: "kept", role: "answer", label: "the rows kept", given: { kept: 1 } }],
    grid: { cells: [["a", "b"], ["c", "d"]] },
    say: { stages: { all: "Every row is here: {{given.kept}} of them.", kept: "Only {{given.kept}} is kept." } },
  };
  const laid = lay(steps);
  assert.deepEqual(laid.problems, []);
  const words = laid.drawn.map((els) => els.filter((el) => el.type === "text").map((el) => el.text).at(-1));
  assert.deepEqual(words, ["Every row is here: 2 of them.", "Only 1 is kept."]);
  const wrong = lay({ ...steps, say: { stages: { nope: "x" } } });
  assert.deepEqual(wrong.problems, ["say names no reveal group nope"]);
});

test("every stage keeps its own drawing order, so a tint a later stage adds never covers words drawn earlier", () => {
  const box = (x, fill) => ({ type: "rectangle", x, y: 0, width: 40, height: 20, strokeColor: "#000000", backgroundColor: fill,
    fillStyle: "solid", strokeWidth: 1, roughness: 0, seed: 1, opacity: 100 });
  const word = box(0, "#111111");
  const tint = box(0, "#ddddff");
  const other = box(100, "#eeeeee");
  // Stage 0 draws the word before another part; stage 1 draws that part, then a tint, then the word on it.
  const { svg } = draw([[word, other], [other, tint, word]], { id: "f", label: "f", ids: ["a", "b"] });
  // What stage 1 shows, in drawing order: the tint, then the word over it.
  const shown = [...svg.matchAll(/<g data-in="(\d+)"(?: data-out="(\d+)")?[^>]*>(.*?)<\/g><\/g>|<g transform[^>]*>(.*?)<\/g>/g)];
  const inStage = (m, s) => (m[1] === undefined ? true : +m[1] <= s && (m[2] === undefined || s < +m[2]));
  const fills = shown.filter((m) => inStage(m, 1)).map((m) => (m[0].includes("#ddddff") ? "tint" : m[0].includes("#eeeeee") ? "other" : "word"));
  assert.deepEqual(fills, ["other", "tint", "word"]);
});
