// The engine's seams: the two contract schemas, the fixtures every package builds against, the
// exports each module promises, and the rule that the engine stays pure.

import assert from "node:assert/strict";
import { readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import { describe, test } from "node:test";
import { fileURLToPath } from "node:url";

import { client, figure as FIGURE } from "../../src/engine/formats.js";
import { LOOK_WORDS, MARK_WORDS } from "../../src/engine/ink.js";
import { CONTRACTS, IDS, validator } from "./validate.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));
const ENGINE = path.resolve(here, "../../src/engine");
const FIXTURES = path.resolve(here, "fixtures");
const { validate } = validator();

const list = (dir) => readdirSync(dir).filter((f) => f.endsWith(".json")).sort();
const load = (file) => JSON.parse(readFileSync(file, "utf8"));
const RESOLVED = list(path.join(FIXTURES, "resolved")).map((f) => [f, load(path.join(FIXTURES, "resolved", f))]);
const LAID = list(path.join(FIXTURES, "laid")).map((f) => [f, load(path.join(FIXTURES, "laid", f))]);
const schema = (name) => load(path.join(CONTRACTS, name));

/** Engine files that may touch the page: the protocol, the host, the ink skin and animation (package P6). */
const PAGE_FILES = new Set(["host.js", "ink.js", "protocol.js", "animate.js"]);

/** What each module promises, from the contracts of the board engine's plan (section 3). */
const EXPORTS = {
  "state.js": ["statesOf"],
  "resolve.js": ["resolve"],
  "made.js": ["made"],
  "address.js": ["addressed"],
  "reveal.js": ["revealPlan"],
  "report.js": ["reportText"],
  "board.js": ["createBoard"],
  "host.js": ["HOST_METHODS", "createHost"],
  "ink.js": ["ink"],
  "protocol.js": ["createProtocol"],
  "animate.js": ["animate"],
  "formats.js": ["cues", "figure", "figureSchema", "sheet", "client", "types", "strip"],
  "layout/index.js": ["layout", "moduleFor", "layFor"],
  "layout/measure.js": ["measure", "makeMeasure"],
  "layout/frame.js": ["frame"],
  "layout/marks.js": ["placeMarks"],
  "layout/check.js": ["check"],
};
const LAYOUT_MODULES = ["row", "grid", "chart", "tree", "sequence", "picture", "sketch", "card", "scene", "layered", "states", "classes", "tables", "ring", "free"];

function* jsFiles(dir, prefix = "") {
  for (const entry of readdirSync(dir, { withFileTypes: true })) {
    const name = path.join(prefix, entry.name);
    if (entry.isDirectory()) yield* jsFiles(path.join(dir, entry.name), name);
    else if (entry.name.endsWith(".js")) yield name;
  }
}

describe("contract schemas", () => {
  test("a laid colour is a tone word of formats/figure.json, ink or wash, or a word of the system look", () => {
    assert.deepEqual([...schema("laid.schema.json").$defs.colour.enum].sort(), [...FIGURE.open.tone.words, "ink", "wash", ...LOOK_WORDS, ...MARK_WORDS].sort());
  });

  test("a resolved mark's kind is a mark of formats/figure.json", () => {
    assert.deepEqual(schema("resolved.schema.json").$defs.mark.properties.kind.enum, FIGURE.closed.mark);
  });
});

describe("fixtures", () => {
  test("every resolved fixture is valid, and so is every laid one", () => {
    assert.ok(RESOLVED.length && LAID.length);
    for (const [file, value] of RESOLVED) assert.deepEqual(validate(IDS.resolved, value), [], `resolved/${file}`);
    for (const [file, value] of LAID) assert.deepEqual(validate(IDS.laid, value), [], `laid/${file}`);
  });

  test("two per form this client lays out, and one per network style", () => {
    const forms = new Map();
    const styles = new Set();
    for (const [, { figure }] of RESOLVED) {
      if (figure.figures) continue;
      forms.set(figure.form, (forms.get(figure.form) ?? 0) + 1);
      if (figure.form === "network") styles.add(figure.network.style);
    }
    for (const form of client.forms) assert.ok((forms.get(form) ?? 0) >= 2, `${form}: ${forms.get(form) ?? 0}`);
    assert.deepEqual([...styles].sort(), [...FIGURE.closed.networkStyle].sort());
  });

  test("each laid fixture is the layout of the resolved fixture of its name", () => {
    assert.deepEqual(LAID.map(([f]) => f), RESOLVED.map(([f]) => f));
    for (const [file, laid] of LAID) {
      const resolved = load(path.join(FIXTURES, "resolved", file));
      assert.equal(laid.id, resolved.figure.id, file);
      assert.deepEqual(Object.keys(laid.parts).sort(), resolved.parts.map((p) => p.key).sort(), file);
      const keys = new Set(resolved.parts.map((p) => p.key));
      for (const item of laid.items) assert.ok(keys.has(item.part), `${file}: ${item.part}`);
      const shown = laid.reveal.flat();
      assert.equal(new Set(shown).size, shown.length, `${file}: an item in two steps`);
      assert.equal(shown.length, laid.items.length, `${file}: every item is shown once`);
    }
  });

  test("a resolved fixture's figure has no data, and its parts and groups agree", () => {
    for (const [file, { figure, groups, parts, marks }] of RESOLVED) {
      assert.ok(!("data" in figure), file);
      const keys = new Set(parts.map((p) => p.key));
      assert.equal(keys.size, parts.length, `${file}: keys are unique`);
      parts.forEach((p, i) => {
        assert.equal(p.order, i, `${file}: order`);
        assert.ok(p.group < groups.length, `${file}: group`);
        for (const k of [...p.hangs, ...(p.parent ? [p.parent] : [])]) assert.ok(keys.has(k), `${file}: ${p.key} hangs on ${k}`);
        assert.deepEqual(p.names, [...p.names].sort(), `${file}: names sorted`);
        assert.deepEqual(p.hangs, [...p.hangs].sort(), `${file}: hangs sorted`);
      });
      for (const m of marks) for (const t of m.targets.flat()) assert.ok(keys.has(t), `${file}: mark ${m.id}`);
    }
  });

  test("no fixture holds a source path (R21)", () => {
    for (const dir of ["resolved", "laid"]) {
      for (const file of list(path.join(FIXTURES, dir))) {
        assert.doesNotMatch(readFileSync(path.join(FIXTURES, dir, file), "utf8"), /formats\/examples|catalog\//, `${dir}/${file}`);
      }
    }
  });
});

describe("engine modules", () => {
  test("each exports what its contract names", async () => {
    for (const [file, names] of Object.entries(EXPORTS)) {
      const mod = await import(path.join(ENGINE, file));
      for (const name of names) assert.ok(name in mod, `${file} exports ${name}`);
    }
    for (const name of LAYOUT_MODULES) {
      const mod = await import(path.join(ENGINE, "layout", `${name}.js`));
      assert.equal(typeof mod.lay, "function", `layout/${name}.js exports lay`);
    }
  });

  test("the host interface is the one fixed for the board", async () => {
    const { HOST_METHODS } = await import(path.join(ENGINE, "host.js"));
    assert.deepEqual([...HOST_METHODS], ["place", "write", "remove", "laser", "lastLaser", "learnerTexts", "alive", "rename"]);
  });

  test("the board opens with this client's engine info and answers every cue", async () => {
    const { createBoard } = await import(path.join(ENGINE, "board.js"));
    const board = createBoard({ layout: () => ({}), placeMarks: () => ({}), check: () => [], host: {} });
    const opened = board.open({ room: "lesson", facts: {}, figures: [], values: {} });
    assert.deepEqual(opened.engine, client);
    const applied = board.apply({ text: "[BOARD clear]", cues: [{ verb: "clear", text: "clear", args: {} }] }, 1);
    assert.equal(applied.results.length, 1);
    assert.deepEqual(validate({ $ref: `${IDS.board}#/$defs/result` }, applied.results[0]), []);
    assert.equal(typeof board.report().through, "number");
  });

  test("outside the page's own files, the engine imports no package and touches no page", () => {
    for (const file of jsFiles(ENGINE)) {
      if (PAGE_FILES.has(file)) continue;
      const source = readFileSync(path.join(ENGINE, file), "utf8");
      for (const [, spec] of source.matchAll(/\bfrom\s+["']([^"']+)["']/g)) assert.ok(spec.startsWith("."), `${file} imports ${spec}`);
      assert.doesNotMatch(source, /\bimport\s*\(/, `${file} imports at run time`);
      assert.doesNotMatch(source, /\b(?:document|window|globalThis|navigator|localStorage|requestAnimationFrame)\b/, `${file} touches the page`);
    }
  });
});
