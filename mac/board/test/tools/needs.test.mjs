// Tests of test/tools/needs.mjs's pure parts: filling templates from facts, picking by rule, the outcome rules, what a sheet
// tells as read through formats/sheet.json's templates, the prompt tag check and the baseline's diff. The reader and the board
// are tested by their own suites; the bench run itself is in local.sh check.

import assert from "node:assert/strict";
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import path from "node:path";
import { test } from "node:test";

import { sheet as SHEET } from "../../src/engine/formats.js";
import {
  NEEDS_FILE, category, diff, fill, fillAttempt, fixTag, needLevel, outcome, pick, pickedBefore, probeOutcome, promptMisfit, scanPage, shortfall, slotsOf, sorted, strata,
  templatePattern, toldOf, typeRow, untold, valueEnd,
} from "./needs.mjs";

const W = SHEET.session;
const say = (key, slots) => W[key].replace(/\{([a-zA-Z]+)\}/g, (_, k) => slots[k]);
const line = (key, slots) => say("name", { line: say(key, slots) });

const facts = {
  params: [
    { name: "xs", type: "list<int>", passed: true, draw: { form: "row" }, figure: "xs", values: "4 5 6", one: "0", pair: ["0", "1"] },
    { name: "word", type: "string", passed: true, draw: { form: "row" }, figure: "word", values: "\"ab\"", one: "0", pair: ["0", "1"] },
    { name: "head", type: "linked<int>", passed: true, draw: { form: "row", style: "linked" }, figure: "head", values: "1 2", one: "0", pair: ["0", "1"] },
    { name: "k", type: "int", passed: true, draw: { form: "card" }, figure: "k", values: "3", one: "all", pair: null },
    { name: "hidden", type: "int", passed: false, draw: { form: "card" }, figure: null, values: null, one: "all", pair: null },
  ],
  tables: [{ name: "people", figure: "people", values: "1 \"a\"" }],
  figures: [{ id: "flow", parts: ["start", "end"], groups: ["g1"] }],
  runs: [{ solution: "walk", test: "t1" }],
  tests: ["t1", "t2"],
  pictures: [],
  put: ["xs", "4 5 6"],
};

test("slots come from the facts' own fields: draw form, style, a type read as a word, tables, menu, runs, tests and put", () => {
  const s = slotsOf(facts);
  assert.equal(s.row.name, "xs");
  assert.equal(s.linked.name, "head");
  assert.equal(s.text.name, "word");
  assert.equal(s.number.name, "k");
  assert.equal(s.card.name, "k");
  assert.equal(s.param.name, "xs");
  assert.equal(s.table.name, "people");
  assert.equal(s.table2, undefined);
  assert.equal(s.figure.id, "flow");
  assert.equal(s.run.name, "walk on t1");
  assert.deepEqual(s.put, { name: "xs", values: "4 5 6", figure: "xs", form: "row" });
  assert.equal(s.picture, undefined);
  assert.ok(!Object.values(s).some((v) => v.name === "hidden"), "a parameter not passed fills no slot");
});

test("a template fills its slots by name and path, and doesn't fill when one is missing or not a word", () => {
  const s = slotsOf(facts);
  assert.equal(fill("see {row}", s), "see xs");
  assert.equal(fill("point {row.figure}:{row.pair.1}", s), "point xs:1");
  assert.equal(fill("show {figure}; point {figure}:{figure.parts.0}", s), "show flow; point flow:start");
  assert.equal(fill("run {run}", s), "run walk on t1");
  assert.equal(fill("try {run.test}", s), "try t1");
  assert.equal(fill("put prefix = 1 2", s), "put prefix = 1 2");
  assert.equal(fill("see {tree}", s), null);
  assert.equal(fill("see {table2}", s), null);
  assert.equal(fill("point {number.pair.0}", s), null);
  assert.equal(fill("see {row.pair}", s), null);
});

test("an attempt fills whole or not at all: tags, expected ids and said", () => {
  const s = slotsOf(facts);
  const need = { expect: { figures: [{ id: "{row.figure}", form: "row" }, { id: "prefix" }], marks: 1 } };
  const a = fillAttempt({ role: "best", tags: ["see {row}", "put prefix = 1"], said: ["{row.values}"] }, need, s);
  assert.deepEqual(a.tags, ["see xs", "put prefix = 1"]);
  assert.deepEqual(a.said, ["4 5 6"]);
  assert.deepEqual(a.expect, { figures: [{ id: "xs", form: "row" }, { id: "prefix" }], marks: 1 });
  assert.equal(fillAttempt({ role: "best", tags: ["see {grid}"] }, need, s), null);
  assert.equal(fillAttempt({ role: "best", tags: ["note \"x\""] }, { expect: { figures: [{ id: "{tree.figure}" }] } }, s), null);
  const probe = fillAttempt({ role: "probe", tags: ["put {row} = 1"], expect: { count: 2 } }, need, s);
  assert.deepEqual(probe.expect, { count: 2, figures: [] });
  const formed = fillAttempt({ role: "best", tags: ["see {param}"] }, { expect: { figures: [{ id: "{param.figure}", form: "{param.draw.form}" }] } }, s);
  assert.deepEqual(formed.expect.figures, [{ id: "xs", form: "row" }], "a form may be a template filled from the facts");
  assert.equal(fillAttempt({ role: "best", tags: ["see {param}"] }, { expect: { figures: [{ form: "{param.draw.style}" }] } }, s), null);
});

test("types are looked up as formats/types.json says: the name, then the outer word with <T>, then unknown", () => {
  assert.equal(typeRow("int"), "int");
  assert.equal(typeRow("list<list<int>>"), "list<T>");
  assert.equal(typeRow("no-such-type"), "unknown");
});

test("picking takes, for each stratum, the page of lowest rank under the seed, and is the same every time", () => {
  const page = (id, extra = {}) => ({ id, domain: "dsa", track: null, board: { facts: { params: [{ type: "list<int>" }], tables: [], figures: [], ...extra } } });
  const pages = [page("a"), page("b"), page("c", { tables: [{}] }), { id: "d", domain: "system-design", track: "hld", board: { facts: { params: [], tables: [], figures: [] } } }];
  assert.deepEqual(strata(pages[3]), ["track hld", "design without menu figures"]);
  const { picks: one, changes } = pick(pages, "seed");
  assert.deepEqual(changes, []);
  assert.deepEqual(pick([...pages].reverse(), "seed").picks, one);
  const why = one.flatMap((p) => p.why).sort();
  assert.deepEqual(why, ["design without menu figures", "has tables", "track dsa", "track hld", "type list<T>"]);
  assert.ok(one.some((p) => p.id === "c") && one.some((p) => p.id === "d"));
});

test("picks stick: a stratum keeps its earlier page while it is there and fits, and a new page reshuffles nothing", () => {
  const page = (id, type, extra = {}) => ({ id, domain: "dsa", track: null, board: { facts: { params: [{ type }], tables: [], figures: [], ...extra } } });
  const pages = ["a", "b", "c", "d", "e", "f"].map((id) => page(id, "list<int>"));
  const first = pick(pages, "seed").picks;
  const before = pickedBefore(Object.fromEntries(first.map((p) => [p.id, p.why.join(", ")])));
  assert.deepEqual(Object.keys(before).sort(), ["track dsa", "type list<T>"]);
  // Whatever the new pages rank, the earlier picks stay, and a new stratum takes its own lowest page.
  const more = [...pages, ...["g", "h", "i", "j"].map((id) => page(id, "list<int>")), page("k", "int")];
  const again = pick(more, "seed", before);
  assert.deepEqual(again.picks.filter((p) => p.why.some((w) => w !== "type int")), first);
  assert.deepEqual(again.changes, ["type int: a new stratum, k"]);
  // A pick that is gone, or no longer fits its stratum, is replaced and said so.
  const id = before["type list<T>"];
  const gone = pick(more.filter((p) => p.id !== id), "seed", before);
  assert.ok(gone.changes.some((c) => c.startsWith(`type list<T>: ${id} is gone, now `)));
  const changed = pick(more.map((p) => (p.id === id ? page(id, "int") : p)), "seed", before);
  assert.ok(changed.changes.some((c) => c.startsWith(`type list<T>: ${id} no longer fits it, now `)));
  // A stratum no page fills any more is dropped.
  assert.deepEqual(pick(pages, "seed", { ...before, "has tables": "a" }).changes, ["has tables: no page fits it now; dropped"]);
});

test("an attempt's board falls short with the first thing missing: empty, missing, form, words, few, marks", () => {
  const report = { figures: [{ id: "a", form: "row", style: "stack", marks: [{ hidden: false }, { hidden: true }] }, { id: "b", form: "grid", gone: true }] };
  const drawn = (id) => (id === "a" ? ["a", "1", "2"] : []);
  assert.equal(shortfall({ figures: [] }, { count: 1 }), "empty");
  assert.equal(shortfall(report, { figures: [{ id: "b" }] }), "missing");
  assert.equal(shortfall(report, { figures: [{ id: "a", form: "grid" }] }), "form");
  assert.equal(shortfall(report, { figures: [{ id: "a", form: ["grid", "row"], style: "linked" }] }), "form");
  assert.equal(shortfall(report, { figures: [{ id: "a", form: "row", words: ["3"] }] }, drawn), "words");
  assert.equal(shortfall(report, { figures: [{ id: "a", form: "row", without: ["1"] }] }, drawn), "words", "what the last put took away must be gone");
  assert.equal(shortfall(report, { figures: [{ id: "a", form: "row", without: ["3"] }] }, drawn), null);
  assert.equal(shortfall(report, { count: 2 }), "few");
  assert.equal(shortfall(report, { words: ["9"] }, drawn), "words");
  assert.equal(shortfall(report, { marks: 2 }), "marks");
  assert.equal(shortfall(report, { figures: [{ id: "a", form: "row", style: "stack", words: ["2"] }], count: 1, marks: 1 }, drawn), null);
});

test("a need's outcome leads with its category, then the reasons and every best attempt that fails, by its place", () => {
  const r = (role, blocks, why = []) => ({ role, blocks, untold: why });
  assert.equal(outcome([r("best", []), r("best", [], ["name x"])]), "told");
  assert.equal(outcome([r("best", ["bad-mark"]), r("best", [])]), "told | #1 bad-mark", "a passing need records the best attempt that fails");
  assert.equal(outcome([r("best", [], ["name x", "view table"]), r("best", ["bad-mark", "empty", "bad-mark"])]), "untold: name x; view table | #2 bad-mark,empty");
  assert.equal(outcome([r("best", ["typed-number", "empty"]), r("best", ["typed-number"])]), "number: #1 typed-number,empty | #2 typed-number");
  assert.equal(outcome([r("best", ["typed-number"]), r("best", ["unbound-name", "empty"])]), "refused: #1 typed-number | #2 unbound-name,empty");
  assert.equal(outcome([r("best", ["words"])]), "refused: #1 words");
  assert.equal(outcome([r("best", ["bad-mark"]), r("probe", [])]), "refused: #1 bad-mark", "a probe never makes a need pass, and isn't listed");
  assert.equal(outcome([r("probe", []), r("best", ["bad-mark"]), r("best", ["too-big", "marks"])]), "refused: #1 bad-mark | #2 too-big,marks");
  for (const [o, c] of [["told | #1 x", "told"], ["untold: name x", "untold"], ["number: #1 typed-number", "number"], ["refused: #1 x", "refused"], ["uncovered", "uncovered"]]) assert.equal(category(o), c);
  assert.equal(probeOutcome(r("probe", ["bad-body", "empty", "bad-body"])), "refused:bad-body,empty");
  assert.equal(probeOutcome(r("probe", [])), "passes");
  // The effects beyond made, shown and marked are said, once each (formats/figure.json engine.effects).
  assert.equal(probeOutcome({ ...r("probe", []), effects: ["made", "replaced", "marked", "replaced", "took-off"] }), "passes [replaced, took-off]");
  assert.equal(probeOutcome({ ...r("probe", ["held"]), effects: ["made"] }), "refused:held");
});

test("a fix runs in its tag: the cues before the refused one, then the fix in its place", () => {
  const tag = { cues: [{ text: "see a" }, { text: "put a = 1 / 2" }, { text: "point a:0" }] };
  assert.equal(fixTag(tag, 1, "put a = 1 named a-1; put a = 2 named a-2"), "see a; put a = 1 named a-1; put a = 2 named a-2");
  assert.equal(fixTag(tag, 0, "see b"), "see b");
});

test("a need's level is its worst over the questions it covers, by category", () => {
  assert.equal(needLevel([]), "uncovered");
  assert.equal(needLevel(["told", "untold: name x", "told | #2 bad-mark"]), "untold: name x");
  assert.equal(needLevel(["number: #1 typed-number", "refused: #1 x", "told"]), "refused: #1 x");
  assert.equal(needLevel(["told", "number: #1 typed-number"]), "number: #1 typed-number");
});

test("what a sheet tells is read through formats/sheet.json's own templates", () => {
  const ownRow = line("own", { what: W.ownLesson });
  const ownViewsRow = line("ownViews", { views: ["table", "grid"].join(W.join.words) });
  const rows = [
    W.head,
    say("verbs", { verbs: ["show", "see", "put", "run", "pointer"].join(W.join.list) }),
    "",
    W.names,
    line("menu", {}),
    say("name", { line: say("menuFigure", { id: "flow", caption: say("menuCaption", { caption: "The flow" }), bits: say("menuBits", { bits: "parts a, b" }) }) }),
    say("name", { line: say("menuFigure", { id: "bare", caption: "", bits: "" }) }),
    line("params", { verbs: "see and put", params: [say("param", { name: "xs", type: "map<int, int>", drawn: "drawn as a row" }), say("param", { name: "k", type: "int", drawn: "drawn as a card" })].join(W.join.list) }),
    line("tables", { tables: [say("table", { name: "people", columns: "id, name" }), say("table", { name: "pets", columns: "id" })].join(W.join.items) }),
    line("named", { pairs: [say("makes", { name: "xs", figure: "xs" }), say("makes", { name: "people", figure: "people-fig" })].join(W.join.list) }),
    line("runs", { runs: [say("run", { solution: "walk", test: "t1", steps: 3, by: W.byLoop, shows: "xs, answer" }), say("runWrong", { solution: "bad", test: "t2", steps: 2, by: W.byLoop, shows: "xs" })].join(W.join.items) }),
    line("tests", { verbs: "run", tests: ["t1", "t2"].join(W.join.list) }),
    line("views", { views: ["row", "stack"].join(W.join.words) }),
    ownRow,
    ownViewsRow,
    line("tones", { tones: ["good", "bad"].join(W.join.words) }),
    "",
  ];
  const told = toldOf(rows.join(W.join.lines));
  const bare = toldOf(rows.filter((r) => r !== ownRow && r !== ownViewsRow).join(W.join.lines));
  assert.deepEqual([...told.verbs], ["show", "see", "put", "run", "pointer"]);
  assert.deepEqual([...told.views], ["row", "stack"]);
  assert.deepEqual([...told.ownViews], ["table", "grid"]);
  assert.deepEqual([...told.tones], ["good", "bad"]);
  assert.deepEqual([...told.names].sort(), ["k", "people", "pets", "xs"]);
  assert.deepEqual([...told.figures].sort(), ["bare", "flow", "people-fig", "xs"]);
  assert.deepEqual([...told.solutions].sort(), ["bad", "walk"]);
  assert.deepEqual([...told.tests].sort(), ["t1", "t2"]);
  assert.equal(told.own, true, "the sheet carries the own-names line");
  assert.equal(bare.own, false, "without the own-names line no free name is told");

  const cue = (verb, args) => ({ verb, args });
  assert.deepEqual(untold(cue("put", { sets: [{ name: "xs" }] }), told), []);
  assert.deepEqual(untold(cue("put", { sets: [{ name: "prefix" }], view: "table" }), bare), ["name prefix", "view table"]);
  assert.deepEqual(untold(cue("put", { sets: [{ name: "prefix" }], view: "table" }), told), [], "a free name takes the views told for such names");
  assert.deepEqual(untold(cue("put", { sets: [{ name: "prefix" }], view: "chart" }), told), ["view chart"]);
  assert.deepEqual(untold(cue("put", { sets: [{ name: "xs" }], view: "table" }), told), ["view table"], "an input takes only its own views");
  assert.deepEqual(untold(cue("pointer", { where: "people-fig:0/0", words: "x" }), told), []);
  assert.deepEqual(untold(cue("pointer", { where: "mine:0", words: "x" }), bare), ["figure mine"]);
  assert.deepEqual(untold(cue("pointer", { where: "mine:0", words: "x" }), told), []);
  assert.deepEqual(untold(cue("run", { solution: "other", test: "t9" }), told), ["solution other", "test t9"]);
  assert.deepEqual(untold(cue("note", { words: "x" }), told), ["verb note"]);
  assert.deepEqual(untold(cue("note", { words: "x" }), { ...told, verbs: new Set(["note"]) }), [], "a verb is told by the sheet's verbs line alone");
  assert.deepEqual(untold(cue("put", { sets: [{ name: "prefix" }] }), { ...bare, own: true }), [], "with the free-name rule told, a free name is told");
});

test("a template becomes a whole-line pattern with a group per slot", () => {
  const m = templatePattern("Views, after as: {views}.").exec("Views, after as: row card.");
  assert.equal(m.groups.views, "row card");
  assert.equal(templatePattern("a {x}.").exec("a b.c"), null);
});

test("prompt tags in meta-names are checked against the grammar", () => {
  for (const ok of ["BOARD point F:W", "BOARD point F:W F:W", "BOARD put P = VALS", "BOARD arrow F:W to F:W WORDS", "BOARD show F", "BOARD note WORDS", "BOARD CUE; CUE", "BOARD …", "BOARD see D as VIEW", "BOARD unmark F:M"]) {
    assert.equal(promptMisfit(ok), null, ok);
  }
  assert.match(promptMisfit("BOARD frob F"), /frob is not a verb/);
  assert.equal(promptMisfit("BOARD put P = VALS named F"), null, "put takes named");
  assert.match(promptMisfit("BOARD put P = VALS named F part by part"), /does not fit put/);
  assert.match(promptMisfit("BOARD show FIG"), /FIG is no meta-name/);
});

test("the baseline's diff names every changed, new and gone key, and nothing when equal", () => {
  const a = sorted({ about: "x", outcomes: { "n@q@lesson": "told", "m@q@lesson": "untold: name x", "p@q@lesson": "refused: #1 bad-mark | #2 too-big" }, prompts: {} });
  assert.deepEqual(diff(a, a), []);
  const b = { about: "y", outcomes: { "n@q@lesson": "refused: #1 bad-mark", "o@q@lesson": "told", "p@q@lesson": "refused: #1 bad-mark | #2 marks" }, prompts: { "f.md:1 [BOARD x]": "why" } };
  assert.deepEqual(diff(a, b), [
    'outcomes gone m@q@lesson: was "untold: name x"',
    'outcomes n@q@lesson: "told" -> "refused: #1 bad-mark"',
    'outcomes new o@q@lesson: "told"',
    'outcomes p@q@lesson: "refused: #1 bad-mark | #2 too-big" -> "refused: #1 bad-mark | #2 marks"',
    'prompts new f.md:1 [BOARD x]: "why"',
  ]);
  assert.deepEqual(Object.keys(sorted({ b: 1, a: { d: 1, c: 2 } })), ["a", "b"]);
});

test("the board is cut from a page's tail by matching brackets, strings and escapes", () => {
  const text = 'x {"a": "}\\"{", "b": [1, {"c": 2}]} tail';
  assert.equal(text.slice(2, valueEnd(text, 2)), '{"a": "}\\"{", "b": [1, {"c": 2}]}');
});

test("needs.json names no question: every need's tags use slots or the bench's own names", () => {
  const spec = JSON.parse(readFileSync(NEEDS_FILE, "utf8"));
  const ids = new Set();
  for (const need of spec.needs) {
    assert.ok(!ids.has(need.id), `${need.id} twice`);
    ids.add(need.id);
    assert.ok(need.need && need.attempts.some((a) => a.role === "best"), `${need.id} has words and a best attempt`);
    for (const a of need.attempts) assert.ok(["best", "probe"].includes(a.role), `${need.id}: role ${a.role}`);
  }
});

test("a page's board data is read, and a test's input called board is not taken for it", () => {
  const dir = mkdtempSync(path.join(tmpdir(), "needs-"));
  const read = (page) => {
    const file = path.join(dir, `${page.id}.json`);
    writeFileSync(file, JSON.stringify(page));
    return scanPage(file);
  };
  try {
    assert.deepEqual(read({ id: "a", domain: "dsa", board: { facts: { params: [] } } }).board, { facts: { params: [] } });
    assert.equal(read({ id: "b", tests: [{ args: { board: [[1, 2]] }, note: "f(x) {return x}" }] }), null);
    assert.equal(read({ id: "c", tests: [{ args: { board: { a: 1 } } }] }), null);
  } finally {
    rmSync(dir, { recursive: true });
  }
});
