#!/usr/bin/env node
// The drawing-needs bench: can the teacher draw what a lesson needs, from what it is told? Each need of test/needs/needs.json
// is filled from the facts of questions picked by rule, read by a cue reader and applied by the board engine in node with the
// real layout, as worked-lines.mjs does. An attempt passes when no cue is dropped or refused and what the need expects is on
// the board at the end. A passing need is told when its verbs are on the sheet's verbs line and every name and view it uses
// is on the session sheet, so the instructions, the reader and the engine are tested together. A name of the teacher's own
// counts as told only when formats/sheet.json has the free-name line under the key session.own and the sheet carries it. The prompt templates' meta-name tags are checked against the
// grammar, and the picked questions' worked lines are applied as well. A probe's outcome names the effects the page reported
// beyond made, shown and marked. Every fix the page gives, for a refusal or a replacement, is read by the reader and applied
// where it was given, and must draw. Before each tag the trial call is asked and timed, and must answer what the tag then does
// (formats/figure.json engine.effects, engine.trial and refusal.fixes). Every outcome is held in test/needs/baseline.json,
// and any difference from it fails, so a later change shows each case it flips.
//
//   node test/tools/needs.mjs --pages DIR [--reader python|swift] [--write] [--shots DIR] [--only ID]
//
// --reader python (the default) reads tags and renders sheets with the Python reference (reference_dev.py); swift uses
// $OPENGRIND_CLI dev cues and dev sheet. --write rewrites the baseline. --shots DIR writes a PNG of each need's passing or
// best attempt in headless Chrome, and an index.html. --only ID runs one need and compares nothing.

import { createHash } from "node:crypto";
import { closeSync, existsSync, mkdirSync, openSync, readFileSync, readSync, readdirSync, statSync, writeFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";

import { expand } from "../../src/engine/address.js";
import { drawNamed } from "../../src/engine/board.js";
import { client, cues as CUES, sheet as SHEET, types as TYPES } from "../../src/engine/formats.js";
import { fakeHost } from "../engine/board-fakes.mjs";
import { boardFor, cli, jsonLines, nowFor, pieces, workedFailures, workedJobs, workedReads } from "./worked-lines.mjs";

const HERE = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(HERE, "../../../..");
export const NEEDS_FILE = path.resolve(HERE, "../needs/needs.json");
export const BASELINE_FILE = path.resolve(HERE, "../needs/baseline.json");
const PROMPTS = path.join(ROOT, "mac/Sources/OpenGrindCore/Resources/Prompts");
const RANK = ["told", "untold", "number", "refused", "uncovered"];

function options(argv) {
  const out = { pages: null, reader: "python", write: false, shots: null, only: null };
  for (let i = 2; i < argv.length; i++) {
    const flag = argv[i];
    if (flag === "--write") { out.write = true; continue; }
    const value = argv[++i];
    if (flag === "--pages") out.pages = value;
    else if (flag === "--reader") out.reader = value;
    else if (flag === "--shots") out.shots = value;
    else if (flag === "--only") out.only = value;
    else throw new Error(`unknown argument ${flag}`);
  }
  if (!out.pages) throw new Error("--pages DIR is needed: the built question pages");
  if (!["python", "swift"].includes(out.reader)) throw new Error("--reader is python or swift");
  return out;
}

// ---------------------------------------------------------------------------------------------------------------------------
// Pages. A page's tests can run to megabytes and its board is its last key, so the board is cut from the file's tail, and the
// few fields picking reads from its head; a picked page is read whole.

/** The end of the JSON value that starts at `at` in `text`. */
export function valueEnd(text, at) {
  let depth = 0;
  let quoted = false;
  for (let i = at; i < text.length; i++) {
    const c = text[i];
    if (quoted) {
      if (c === "\\") i++;
      else if (c === '"') quoted = false;
    } else if (c === '"') quoted = true;
    else if (c === "{" || c === "[") depth++;
    else if (c === "}" || c === "]") {
      depth--;
      if (depth === 0) return i + 1;
    }
  }
  return -1;
}

function readHead(file, bytes) {
  const buf = Buffer.alloc(bytes);
  const fd = openSync(file, "r");
  try {
    return buf.toString("utf8", 0, readSync(fd, buf, 0, bytes, 0));
  } finally {
    closeSync(fd);
  }
}

function readTail(file, bytes) {
  const size = statSync(file).size;
  const n = Math.min(size, bytes);
  const buf = Buffer.alloc(n);
  const fd = openSync(file, "r");
  try {
    readSync(fd, buf, 0, n, size - n);
  } finally {
    closeSync(fd);
  }
  return { text: buf.toString("utf8"), whole: n === size };
}

/** A page's board data and the fields picking reads: {id, domain, track, board}, or null for a page with no board. */
export function scanPage(file) {
  for (let bytes = 1 << 16; ; bytes *= 4) {
    const { text, whole } = readTail(file, bytes);
    const at = text.lastIndexOf('"board":');
    if (at >= 0) {
      // Only an object can be board data: a test's input may be called "board" too, and the next brace after a grid is anything's.
      const start = /^"board":\s*\{/.test(text.slice(at, at + 64)) ? text.indexOf("{", at) : -1;
      const end = start < 0 ? -1 : valueEnd(text, start);
      const board = end > 0 ? JSON.parse(text.slice(start, end)) : null;
      // The board is the page's last key; a "board" found anywhere else is no board data, so the page is read whole.
      if (board?.facts && text.slice(end).trim() === "}") {
        const head = readHead(file, 4096);
        const field = (name) => new RegExp(`"${name}":\\s*"([^"]*)"`).exec(head)?.[1] ?? null;
        return { id: field("id") ?? path.basename(file, ".json"), domain: field("domain"), track: field("track"), board };
      }
    }
    if (whole || at >= 0) {
      const page = JSON.parse(readFileSync(file, "utf8"));
      return page.board ? { id: page.id, domain: page.domain ?? null, track: page.track ?? null, board: page.board } : null;
    }
  }
}

function scanPages(dir) {
  const out = [];
  for (const name of readdirSync(dir).filter((f) => f.endsWith(".json")).sort()) {
    const page = scanPage(path.join(dir, name));
    if (page) out.push(page);
  }
  return out;
}

// ---------------------------------------------------------------------------------------------------------------------------
// Picking questions by rule: no id is named; each stratum takes its lowest-ranked page.

/** A type's row of formats/types.json, by its own lookup: the same name, then the outer word with <T>, then unknown. */
export function typeRow(type) {
  if (Object.hasOwn(TYPES.types, type)) return type;
  const outer = type.split("<")[0];
  if (type.includes("<") && Object.hasOwn(TYPES.types, `${outer}<T>`)) return `${outer}<T>`;
  return "unknown";
}

const rank = (seed, id) => createHash("sha256").update(`${seed}\n${id}`).digest("hex");

/** The strata a page fills: its track, each parameter type's row, and whether it has tables or menu figures. */
export function strata(page) {
  const facts = page.board.facts;
  const out = [`track ${page.track ?? page.domain}`];
  for (const p of facts.params ?? []) out.push(`type ${typeRow(p.type)}`);
  if ((facts.tables ?? []).length) out.push("has tables");
  if ((facts.figures ?? []).length) out.push("has menu figures");
  else if (page.domain === "system-design") out.push("design without menu figures");
  return [...new Set(out)];
}

/**
 * The picks: each stratum keeps its earlier pick (`before`, stratum -> id) while that page is there and still fits it; a
 * stratum with no earlier pick, or whose pick is gone or no longer fits, takes the page of lowest rank. So a new question
 * never reshuffles the picks. Returns {picks: [{id, why}] in id order, changes: [line…]}.
 */
export function pick(pages, seed, before = {}) {
  const order = [...pages].sort((a, b) => (rank(seed, a.id) < rank(seed, b.id) ? -1 : 1));
  const fits = new Map(pages.map((p) => [p.id, new Set(strata(p))]));
  const lowest = new Map();
  for (const page of order) for (const s of fits.get(page.id)) if (!lowest.has(s)) lowest.set(s, page.id);
  const chosen = new Map();
  const changes = [];
  for (const s of [...lowest.keys()].sort()) {
    const was = before[s];
    let id = lowest.get(s);
    if (was && fits.get(was)?.has(s)) id = was;
    else if (was) changes.push(`${s}: ${was} ${fits.has(was) ? "no longer fits it" : "is gone"}, now ${id}`);
    else if (Object.keys(before).length) changes.push(`${s}: a new stratum, ${id}`);
    if (!chosen.has(id)) chosen.set(id, { id, why: [] });
    chosen.get(id).why.push(s);
  }
  for (const s of Object.keys(before).filter((s) => !lowest.has(s)).sort()) changes.push(`${s}: no page fits it now; dropped`);
  return { picks: [...chosen.values()].sort((a, b) => (a.id < b.id ? -1 : 1)), changes };
}

/** The strata of a baseline's picks (id -> "stratum, stratum"), as stratum -> id. */
export const pickedBefore = (picks = {}) => Object.fromEntries(Object.entries(picks).flatMap(([id, why]) => why.split(", ").map((s) => [s, id])));

// ---------------------------------------------------------------------------------------------------------------------------
// Slots and templates.

/** The slots a question's facts fill: name -> the fact it stands for. */
export function slotsOf(facts) {
  const slots = {};
  const set = (key, value) => {
    if (key && !(key in slots)) slots[key] = value;
  };
  const passed = (facts.params ?? []).filter((p) => p.passed);
  // A parameter with values goes first, so a slot is one a put can fill.
  for (const p of [...passed.filter((p) => p.values != null), ...passed.filter((p) => p.values == null)]) {
    const is = TYPES.types[typeRow(p.type)]?.is;
    set(p.draw?.form, p);
    set(p.draw?.style, p);
    if (typeof is === "string") set(is, p);
    set("param", p);
  }
  const tables = facts.tables ?? [];
  if (tables[0]) slots.table = tables[0];
  if (tables[1]) slots.table2 = tables[1];
  if ((facts.figures ?? [])[0]) slots.figure = facts.figures[0];
  const run = (facts.runs ?? [])[0];
  if (run) slots.run = { ...run, name: `${run.solution} on ${run.test}` };
  if ((facts.tests ?? [])[0]) slots.test = { name: facts.tests[0] };
  if ((facts.pictures ?? [])[0]) slots.picture = { name: facts.pictures[0] };
  if (Array.isArray(facts.put) && facts.put.length >= 2) {
    const [name, values] = facts.put;
    const data = [...(facts.params ?? []), ...tables].find((d) => d.name === name);
    const form = data ? (data.draw?.form ?? (tables.includes(data) ? "grid" : null)) : null;
    slots.put = { name, values, figure: data?.figure ?? null, form };
  }
  return slots;
}

/** A template with its slots filled, or null when one doesn't fill. A slot alone is its name, or its id. */
export function fill(template, slots) {
  let missing = false;
  const out = template.replace(/\{([a-z0-9]+)((?:\.[A-Za-z0-9_]+)*)\}/g, (_, slot, trail) => {
    let value = slots[slot];
    if (value !== undefined && !trail) value = value.name ?? value.id;
    for (const key of trail.split(".").filter(Boolean)) value = value == null ? undefined : value[key];
    if (value == null || (typeof value !== "string" && typeof value !== "number")) {
      missing = true;
      return "";
    }
    return String(value);
  });
  return missing ? null : out;
}

/** A need's attempt with every template filled, or null. */
export function fillAttempt(attempt, need, slots) {
  const filled = (list) => (list ?? []).map((t) => fill(t, slots));
  const tags = filled(attempt.tags);
  if (tags.some((t) => t === null)) return null;
  const expect = attempt.expect ?? need.expect ?? {};
  const filledField = (v) => (typeof v === "string" ? fill(v, slots) : v);
  const figures = (expect.figures ?? []).map((f) => ({ ...f, ...Object.fromEntries(["id", "form", "style"].filter((k) => k in f).map((k) => [k, filledField(f[k])])) }));
  if (figures.some((f) => f.id === null || f.form === null || f.style === null)) return null;
  const said = filled(attempt.said);
  if (said.some((t) => t === null)) return null;
  const sentence = attempt.sentence === undefined ? undefined : fill(attempt.sentence, slots);
  const turn = attempt.turn === undefined ? undefined : fill(attempt.turn, slots);
  if (sentence === null || turn === null) return null;
  return { role: attempt.role, tags, said, sentence, turn, ...(attempt.drawer ? { drawer: attempt.drawer } : {}), expect: { ...expect, figures } };
}

// ---------------------------------------------------------------------------------------------------------------------------
// What the teacher is told: the sheet's lines found through formats/sheet.json's own templates.

const WORDS = SHEET.session;
const escape = (s) => s.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");

/** A template as a whole-line pattern, each slot a lazy group. */
export function templatePattern(template) {
  const parts = template.split(/(\{[a-zA-Z]+\})/);
  return new RegExp(`^${parts.map((p) => (/^\{[a-zA-Z]+\}$/.test(p) ? `(?<${p.slice(1, -1)}>.*?)` : escape(p))).join("")}$`);
}

/** The text of a list slot cut into its items. */
const items = (text, join) => text.split(join).map((s) => s.trim()).filter(Boolean);
/** The first slot's value of each item, cut where the item template's text after it begins. */
function heads(list, template) {
  const m = /^\{[a-zA-Z]+\}(.*?)(\{|$)/.exec(template);
  const after = m ? m[1] : "";
  return list.map((it) => (after && it.includes(after) ? it.slice(0, it.indexOf(after)) : after ? null : it)).filter(Boolean);
}

/**
 * The drawer's replies to the draw cues a tag's results did (formats/figure.json engine.drawer): the attempt's fixture reply,
 * brought by the figure call as the app brings the model's, for each draw cue the page answered ok. Returns the draw cues'
 * results for the figure call.
 */
export function drawerCalls(tag, results, reply) {
  const calls = [];
  tag.cues.forEach((cue, j) => {
    if (cue.verb !== "draw" || !results[j]?.ok) return;
    const named = drawNamed(cue.text);
    calls.push({ cue: cue.text, ...(named ? { named } : {}), figure: reply ?? null });
  });
  return calls;
}

/** The keys of sheet.json's name lines other than the menu's figures (sheet.json session.build names). */
const NAME_LINES = ["noMenu", "params", "notPassed", "tables", "class", "named", "solutions", "wrong", "runs", "tests", "assumptions", "formulas", "stages", "views", "own", "ownViews", "viewsTeach", "tones", "pictures", "reach"];

/** What a sheet tells: {verbs, views, ownViews, tones, names, figures, solutions, tests, pictures, own}. */
export function toldOf(text, words = WORDS) {
  const lines = text.split(words.join.lines);
  const j = words.join;
  const told = { verbs: new Set(), views: new Set(), viewsOf: new Map(), ownViews: new Set(), tones: new Set(), names: new Set(), figures: new Set(), solutions: new Set(), tests: new Set(), pictures: new Set(), own: false };
  const prefix = words.name.replace("{line}", "");
  const bare = (l) => (l.startsWith(prefix) ? l.slice(prefix.length) : l);
  const line = (key) => {
    const re = templatePattern(words[key]);
    for (const l of lines) {
      const m = re.exec(bare(l));
      if (m) return m.groups ?? {};
    }
    return null;
  };
  const add = (set, list) => list.forEach((x) => set.add(x));
  const v = line("verbs");
  if (v) add(told.verbs, items(v.verbs, j.list));
  const views = line("views");
  // The question's inputs' views, each input's own (sheet.json session.viewsOf) and a run's (viewsRun), or one plain list.
  if (views) {
    const of = typeof words.viewsOf === "string" ? templatePattern(words.viewsOf) : null;
    const ran = typeof words.viewsRun === "string" ? templatePattern(words.viewsRun) : null;
    for (const item of of ? items(views.views, j.items) : [views.views]) {
      const m = of?.exec(item);
      const r = ran?.exec(item);
      const list = items((m ?? r)?.groups.views ?? item, j.words);
      add(told.views, list);
      if (m) told.viewsOf.set(m.groups.name, new Set(list));
    }
  }
  // The views a name of the teacher's own takes (sheet.json session.ownViews), told apart from the question's inputs' views.
  const ownViews = typeof words.ownViews === "string" ? line("ownViews") : null;
  if (ownViews) add(told.ownViews, items(ownViews.views, j.words));
  const tones = line("tones");
  if (tones) add(told.tones, items(tones.tones, j.words));
  const params = line("params");
  if (params) add(told.names, heads(items(params.params, j.list), words.param));
  const hidden = line("notPassed");
  if (hidden) add(told.names, items(hidden.names, j.list));
  const tables = line("tables");
  if (tables) add(told.names, heads(items(tables.tables, j.items), words.table));
  const named = line("named");
  if (named) {
    const re = templatePattern(words.makes);
    for (const it of items(named.pairs, j.list)) {
      const m = re.exec(it);
      if (m) {
        told.names.add(m.groups.name);
        told.figures.add(m.groups.figure);
      }
    }
  }
  const runs = line("runs");
  if (runs) {
    for (const key of ["runWrong", "run"]) {
      const head = words[key].split("{test}")[0];
      const re = templatePattern(`${head}{test}`);
      for (const it of items(runs.runs, j.items)) {
        const cut = it.split(",")[0];
        const m = re.exec(cut);
        if (m) {
          told.solutions.add(m.groups.solution);
          told.tests.add(m.groups.test);
        }
      }
    }
  }
  const solutions = line("solutions");
  if (solutions) add(told.solutions, items(solutions.solutions, j.list));
  const tests = line("tests");
  if (tests) add(told.tests, items(tests.tests, j.list));
  const pictures = line("pictures");
  if (pictures) add(told.pictures, items(pictures.pictures, j.list));
  // Menu figures: the name lines after the menu line, up to the first line of another name template (sheet.json build.names).
  const menu = lines.indexOf(prefix + words.menu);
  if (menu >= 0) {
    const others = NAME_LINES.filter((k) => typeof words[k] === "string").map((k) => templatePattern(words[k]));
    const caption = words.menuCaption.split("{")[0];
    const bits = words.menuBits.split("{")[0];
    for (const l of lines.slice(menu + 1)) {
      if (!l.startsWith(prefix)) break;
      const body = l.slice(prefix.length);
      if (body === words.roles || body === words.rolesWalk || body === words.rolesHeld) continue;
      if (others.some((re) => re.exec(body))) break;
      const cuts = [caption, bits].map((c) => body.indexOf(c)).filter((i) => i > 0);
      told.figures.add(cuts.length ? body.slice(0, Math.min(...cuts)) : body);
    }
  }
  // The free-name rule: told only when the format has the line and the sheet carries it.
  if (typeof words.own === "string") {
    const re = templatePattern(words.own);
    told.own = lines.some((l) => re.test(bare(l)));
  }
  return told;
}

/** The figure an address names before its colon, or null. */
const figureOf = (address) => (typeof address === "string" && address.includes(":") ? address.slice(0, address.indexOf(":")) : null);

/** Why a kept cue is not told, as short reasons; none when everything it uses is on the sheet. */
export function untold(cue, told) {
  const why = [];
  const args = cue.args ?? {};
  if (!told.verbs.has(cue.verb)) why.push(`verb ${cue.verb}`);
  const free = (kind, name) => {
    if (!told.own) why.push(`${kind} ${name}`);
  };
  const name = (n) => (told.names.has(n) ? null : free("name", n));
  const figure = (f) => (told.figures.has(f) || told.names.has(f) ? null : free("figure", f));
  if (cue.verb === "put") for (const s of args.sets ?? []) name(s.name);
  if (cue.verb === "see" && typeof args.data === "string" && args.data !== "out") name(args.data.replace(/^(?:in|run|given)\./, ""));
  if ((cue.verb === "try") && args.test && !told.tests.has(args.test)) why.push(`test ${args.test}`);
  if (cue.verb === "try") for (const s of args.sets ?? []) name(s.name);
  if (cue.verb === "run") {
    if (args.solution && !told.solutions.has(args.solution)) why.push(`solution ${args.solution}`);
    if (args.test && !told.tests.has(args.test)) why.push(`test ${args.test}`);
  }
  if ((cue.verb === "show" || cue.verb === "add") && args.figure) figure(args.figure);
  if (cue.verb === "picture") for (const it of args.items ?? []) if (!told.pictures.has(it.name)) why.push(`picture ${it.name}`);
  const where = Array.isArray(args.where) ? args.where : args.where ? [args.where] : [];
  for (const a of [...where, args.from, args.to]) {
    const f = figureOf(a);
    if (f) figure(f);
  }
  // A put of a name of the teacher's own takes the views told for such names; any other cue, the question's inputs' views.
  const own = cue.verb === "put" && (args.sets ?? []).some((s) => !told.names.has(s.name));
  // An input with views of its own on the sheet takes only those.
  const input = cue.verb === "see" ? (typeof args.data === "string" ? args.data.replace(/^(?:in|given)\./, "") : null) : cue.verb === "put" && !own ? args.sets?.[0]?.name : null;
  const inputViews = input && told.viewsOf.has(input) ? told.viewsOf.get(input) : told.views;
  if (args.view && !inputViews.has(args.view) && !(own && told.ownViews.has(args.view))) why.push(`view ${args.view}`);
  if (args.tone && !told.tones.has(args.tone)) why.push(`tone ${args.tone}`);
  return [...new Set(why)];
}

// ---------------------------------------------------------------------------------------------------------------------------
// Outcomes.

/** Whether the board at the end holds what an attempt expects; the first shortfall as a code, or null. */
export function shortfall(report, expect, drawn = () => [], column = []) {
  // A lesson's notes column (formats/figure.json engine.column): the lines it holds, in order.
  if (expect.column && !expect.column.every((line) => column.includes(line))) return column.length ? "words" : "empty";
  const figures = report.figures ?? [];
  const live = figures.filter((f) => !f.gone);
  const wanted = expect.figures ?? [];
  if ((wanted.length || expect.count) && !live.length) return "empty";
  for (const want of wanted) {
    const forms = want.form === undefined ? null : [want.form].flat();
    const found = live.filter((f) => (want.id === undefined || f.id === want.id));
    if (!found.length) return "missing";
    const fits = found.filter((f) => (!forms || forms.includes(f.form)) && (want.style === undefined || f.style === want.style));
    if (!fits.length) return "form";
    if (want.words && !fits.some((f) => want.words.every((w) => drawn(f.id).includes(w)))) return "words";
    if (want.without && !fits.some((f) => !want.without.some((w) => drawn(f.id).includes(w)))) return "words";
  }
  if (expect.count && live.length < expect.count) return "few";
  if (expect.words && !expect.words.every((w) => live.some((f) => drawn(f.id).includes(w)))) return "words";
  const marks = live.reduce((n, f) => n + (f.marks ?? []).filter((m) => !m.hidden).length, 0);
  if (expect.marks && marks < expect.marks) return "marks";
  return null;
}

/**
 * One need's outcome on one question from its attempts' results. Each result is {role, blocks: [code…], untold: [reason…]};
 * blocks are the reader's drops, the page's refusals and the shortfall, in order. The category leads: told, untold (with its
 * reasons), number or refused; then every best attempt that fails, by its place among the best, with its codes:
 * "untold: name left; view table | #2 bad-mark", "refused: #1 bad-mark | #2 too-big,marks".
 */
export function outcome(results) {
  const best = results.filter((r) => r.role === "best");
  const passing = best.filter((r) => !r.blocks.length);
  const cued = (r) => r.blocks.filter((b) => !SHORT.has(b));
  const numberOnly = (r) => cued(r).length > 0 && cued(r).every((b) => b === "typed-number");
  const failing = best.map((r, i) => (r.blocks.length ? `#${i + 1} ${[...new Set(r.blocks)].join(",")}` : null)).filter(Boolean);
  const tail = (lead) => [lead, ...failing].join(" | ");
  if (passing.length) {
    const told = passing.find((r) => !r.untold.length);
    return tail(told ? "told" : `untold: ${passing[0].untold.join("; ")}`);
  }
  if (best.length && best.every(numberOnly)) return `number: ${failing.join(" | ")}`;
  return `refused: ${failing.join(" | ")}`;
}

/** An outcome's leading category: told, untold, number, refused or uncovered. */
export const category = (o) => /^[a-z]+/.exec(o)[0];
const SHORT = new Set(["empty", "missing", "form", "words", "few", "marks"]);

/**
 * A probe's outcome: passes, or refused: and every code that blocked it, in order; then, in brackets, every kind of effect the
 * page reported beyond made, shown and marked (formats/figure.json engine.effects), so a replacement or a mark taken off shows.
 */
const ROUTINE = new Set(["made", "shown", "marked"]);
export const probeOutcome = (r) => {
  const said = [...new Set((r.effects ?? []).filter((k) => !ROUTINE.has(k)))];
  return `${r.blocks.length ? `refused:${[...new Set(r.blocks)].join(",")}` : "passes"}${said.length ? ` [${said.join(", ")}]` : ""}`;
};

/**
 * Where a fix is run (formats/figure.json refusal.fixes): the tags before the refused one, then that tag's cues before the
 * refused cue and the fix in its place. tags are the attempt's read tags; cue is the refused cue's place in its tag.
 */
export function fixTag(tag, cue, fix) {
  return [...tag.cues.slice(0, cue).map((c) => c.text), fix].join("; ");
}

/** A need's outcome over the questions it covers: its worst, refused before number before untold before told. */
export function needLevel(list) {
  if (!list.length) return "uncovered";
  const at = (o) => RANK.indexOf(category(o));
  return list.reduce((worst, o) => (at(o) > at(worst) ? o : worst));
}

/** Differences between two baselines, one line each: changed, new and gone keys of every section. */
export function diff(before, after) {
  const out = [];
  for (const section of new Set([...Object.keys(before ?? {}), ...Object.keys(after ?? {})])) {
    if (section === "about") continue;
    const a = before?.[section] ?? {};
    const b = after?.[section] ?? {};
    if (typeof a !== "object" || typeof b !== "object") {
      if (JSON.stringify(a) !== JSON.stringify(b)) out.push(`${section}: ${JSON.stringify(a)} -> ${JSON.stringify(b)}`);
      continue;
    }
    for (const key of [...new Set([...Object.keys(a), ...Object.keys(b)])].sort()) {
      const [x, y] = [JSON.stringify(a[key]), JSON.stringify(b[key])];
      if (x === y) continue;
      if (x === undefined) out.push(`${section} new ${key}: ${y}`);
      else if (y === undefined) out.push(`${section} gone ${key}: was ${x}`);
      else out.push(`${section} ${key}: ${x} -> ${y}`);
    }
  }
  return out;
}

/** An object with its keys sorted, deep, so the baseline's order is stable. */
export function sorted(value) {
  if (Array.isArray(value)) return value.map(sorted);
  if (value && typeof value === "object") return Object.fromEntries(Object.keys(value).sort().map((k) => [k, sorted(value[k])]));
  return value;
}

// ---------------------------------------------------------------------------------------------------------------------------
// The prompt templates' tags: each written in meta-names, checked against formats/cues.json.

/** What each meta-name of the prompts stands for, as samples a token of formats/cues.json or figure.json address takes. */
export const META = {
  F: ["f"], G: ["g"], M: ["m"], NAME: ["n"], D: ["d"], P: ["p"], VIEW: ["row"], TONE: ["good"],
  W: ["f:1", "1"], VALS: ["1 2"], WORDS: ['"a b"'], REQUEST: ['"a short request here"'],
};
const CUE_META = "CUE";

/** Why one prompt tag doesn't fit the grammar, or null. */
export function promptMisfit(inner) {
  const body = inner.replace(/^BOARD\s+/, "");
  if (body.trim() === "…" || body.trim() === "...") return null;
  for (const cue of body.split(";").map((c) => c.trim())) {
    if (cue === CUE_META) continue;
    const verb = cue.split(" ")[0];
    if (!Object.hasOwn(CUES.verbs, verb)) return `${verb} is not a verb of formats/cues.json`;
    const unknown = (cue.match(/\b[A-Z]{1,}\b/g) ?? []).filter((m) => !Object.hasOwn(META, m));
    if (unknown.length) return `${unknown[0]} is no meta-name`;
    const pattern = new RegExp(`^(?:${expand(CUES.verbs[verb].pattern)})$`, "u");
    let texts = [cue];
    for (const name of Object.keys(META)) {
      texts = texts.flatMap((t) => (new RegExp(`\\b${name}\\b`).test(t) ? META[name].map((s) => t.replace(new RegExp(`\\b${name}\\b`, "g"), s)) : [t]));
    }
    if (!texts.some((t) => pattern.test(t))) return `${cue} does not fit ${verb}'s pattern`;
  }
  return null;
}

function promptMisfits() {
  const out = {};
  const wrapper = new RegExp(CUES.tag.wrapper, "g");
  for (const file of readdirSync(PROMPTS).filter((f) => f.endsWith(".md")).sort()) {
    const lines = readFileSync(path.join(PROMPTS, file), "utf8").split("\n");
    lines.forEach((text, i) => {
      for (const m of text.matchAll(wrapper)) {
        const why = promptMisfit(m[1]);
        if (why) out[`${file}:${i + 1} ${m[0]}`] = why;
      }
    });
  }
  return out;
}

// ---------------------------------------------------------------------------------------------------------------------------
// The run.

const PY = process.env.PYTHON ?? (existsSync(path.join(ROOT, ".venv/bin/python")) ? path.join(ROOT, ".venv/bin/python") : "python3");
const reference = path.join(HERE, "reference_dev.py");

function dev(reader, args, lines) {
  if (reader === "swift") return cli(["dev", ...args], lines);
  return jsonLines(PY, [reference, ...args], lines);
}

/** The texts a question gives values in (the app's questionTexts): its statement, its examples and its facts. */
function questionTexts(page) {
  const tests = typeof page.tests === "string" ? JSON.parse(page.tests) : page.tests;
  const examples = (tests?.examples ?? []).flatMap((e) => [JSON.stringify(e.args ?? e.input ?? ""), JSON.stringify(e.expected ?? e.output ?? ""), e.explain ?? ""]);
  const statement = typeof page.statement === "string" ? page.statement : JSON.stringify(page.statement ?? "");
  return [statement, ...examples, JSON.stringify(page.board.facts)].filter(Boolean);
}

/** How each input is drawn (the app's CueRights.inputs). */
function inputsOf(facts) {
  const out = {};
  for (const p of facts.params ?? []) out[p.name] = p.draw?.form ?? "none";
  for (const t of facts.tables ?? []) if (!(t.name in out)) out[t.name] = "grid";
  return out;
}

async function main() {
  const opts = options(process.argv);
  const started = Date.now();
  const spec = JSON.parse(readFileSync(NEEDS_FILE, "utf8"));
  const needs = spec.needs.filter((n) => !opts.only || n.id === opts.only);
  if (!needs.length) throw new Error(`no need ${opts.only}`);

  const scanned = scanPages(opts.pages);
  const before = existsSync(BASELINE_FILE) ? JSON.parse(readFileSync(BASELINE_FILE, "utf8")) : {};
  const { picks, changes: pickChanges } = pick(scanned, spec.seed, pickedBefore(before.picks));
  console.log(`needs: ${needs.length} needs; ${picks.length} questions picked from ${scanned.length} pages (${((Date.now() - started) / 1000).toFixed(1)}s)`);
  for (const p of picks) console.log(`  ${p.id}: ${p.why.join(", ")}`);
  for (const c of pickChanges) console.log(`  pick changed: ${c}`);
  const pages = new Map(picks.map((p) => [p.id, JSON.parse(readFileSync(path.join(opts.pages, `${p.id}.json`), "utf8"))]));

  const rooms = ["lesson", "interview"];
  const sheets = dev(opts.reader, ["sheet", ...rooms.flatMap((r) => ["--room", r])], picks.map((p) => ({ id: p.id, facts: pages.get(p.id).board.facts })));
  const sheetOf = new Map(sheets.map((s) => [`${s.id}@${s.room}`, s.text]));

  // Every attempt of every need on every question it fills, its tags read in one call.
  const runs = [];
  for (const need of needs) {
    const room = need.room ?? "lesson";
    for (const p of picks) {
      const page = pages.get(p.id);
      const slots = slotsOf(page.board.facts);
      const attempts = need.attempts.map((a) => fillAttempt(a, need, slots));
      if (attempts.some((a) => a === null)) continue;
      runs.push({ need, room, page, attempts });
    }
  }
  const lines = [];
  for (const run of runs) {
    const facts = run.page.board.facts;
    const said = questionTexts(run.page);
    for (const a of run.attempts) {
      a.reads = [];
      a.tags.forEach((tag, i) => {
        a.reads[i] = lines.length;
        const extra = { said: [...said, ...a.said], inputs: inputsOf(facts), ...(a.sentence ? { sentence: a.sentence } : {}), ...(a.turn ? { turn: a.turn } : {}) };
        lines.push({ inner: `BOARD ${tag}`, now: nowFor(run.room, facts, { cues: 0, points: 0 }, extra) });
      });
    }
  }
  const reads = dev(opts.reader, ["cues"], lines);
  const parts = await pieces("real");

  const outcomes = {};
  const probes = {};
  const detail = new Map();
  // Every fix a refusal or a replaced effect carries, to be run where it was given (formats/figure.json refusal.fixes).
  const fixJobs = [];
  // The trial call before each tag (engine.trial): its time, and whether it answered what the tag then did.
  const trialTimes = [];
  const trialMisses = [];
  for (const run of runs) {
    const told = toldOf(sheetOf.get(`${run.page.id}@${run.room}`) ?? "");
    const results = run.attempts.map((a, k) => {
      const host = fakeHost();
      let column = [];
      host.column = (groups) => (column = groups.flatMap((g) => g.lines));
      const board = boardFor(parts, run.page.board, run.room, run.page.board.runs, host);
      const blocks = [];
      const why = [];
      const effects = [];
      const where = `${run.need.id}#${k}@${run.page.id}@${run.room}`;
      a.tags.forEach((tag, i) => {
        const read = reads[a.reads[i]];
        if (read.error) blocks.push("reader-error");
        for (const d of read.drops ?? []) blocks.push(d.code);
        if (!read.tag) return;
        for (const cue of read.tag.cues) why.push(...untold(cue, told));
        const started = performance.now();
        const tried = board.trial([], read.tag)[0];
        trialTimes.push(performance.now() - started);
        const applied = board.apply(read.tag, i + 1).results;
        if (JSON.stringify(tried) !== JSON.stringify(applied)) trialMisses.push(`${where} tag ${i}`);
        applied.forEach((r, j) => {
          if (!r.ok) blocks.push(r.code);
          for (const e of r.effects ?? []) effects.push(e.kind);
          const fix = r.fix ?? (r.effects ?? []).find((e) => e.fix)?.fix;
          if (fix) fixJobs.push({ run, a, before: i, key: `${where}#${i}.${j}`, fix, inner: `BOARD ${fixTag(read.tag, j, fix.cue)}` });
        });
        // A draw cue's figure comes later, from the drawer: here the attempt's fixture reply, checked by the page as any is.
        for (const call of drawerCalls(read.tag, applied, a.drawer)) {
          const drawn = board.figure(call).drawn;
          if (!drawn.ok) blocks.push(drawn.code);
          for (const e of drawn.effects ?? []) effects.push(e.kind);
        }
      });
      const drawn = (id) => texts(host, id);
      const short = shortfall(board.report(), a.expect, drawn, column);
      if (short) blocks.push(short);
      return { role: a.role, blocks, untold: [...new Set(why)], effects, index: k, tags: a.tags, attempt: a };
    });
    const key = `${run.need.id}@${run.page.id}@${run.room}`;
    outcomes[key] = outcome(results);
    results.filter((r) => r.role === "probe").forEach((r) => {
      probes[`${run.need.id}#${r.index}@${run.page.id}@${run.room}`] = probeOutcome(r);
    });
    detail.set(key, results);
  }

  // Each fix, read by the reader as the teacher's own tag would be and applied where it was given: it must draw.
  const fixReads = dev(opts.reader, ["cues"], fixJobs.map((f) => {
    const extra = { said: [...questionTexts(f.run.page), ...f.a.said], inputs: inputsOf(f.run.page.board.facts) };
    return { inner: f.inner, now: nowFor(f.run.room, f.run.page.board.facts, { cues: 0, points: 0 }, extra) };
  }));
  const fixes = {};
  fixJobs.forEach((f, n) => {
    const board = boardFor(parts, f.run.page.board, f.run.room, f.run.page.board.runs, fakeHost());
    for (let i = 0; i < f.before; i++) if (reads[f.a.reads[i]].tag) board.apply(reads[f.a.reads[i]].tag, i + 1);
    const read = fixReads[n];
    const blocks = [...(read.error ? ["reader-error"] : []), ...(read.drops ?? []).map((d) => d.code)];
    if (read.tag) for (const r of board.apply(read.tag, f.before + 1).results) if (!r.ok) blocks.push(r.code);
    fixes[f.key] = `${blocks.length ? `refused:${[...new Set(blocks)].join(",")}` : "draws"}${f.fix.sure ? "" : ", not sure"}: ${f.fix.cue}`;
  });
  for (const need of needs) {
    const room = need.room ?? "lesson";
    if (!runs.some((r) => r.need === need)) outcomes[`${need.id}@-@${room}`] = "uncovered";
  }

  // The picked questions' worked lines, every room.
  const jobs = workedJobs(sheets, new Map(picks.map((p) => [p.id, pages.get(p.id).board])));
  const worked = {};
  // A try whose run the page doesn't hold yet is the app's to record (worked-lines.mjs appRecords): never counted as a failure.
  const { failures, lines: workedCount } = workedFailures(jobs, dev(opts.reader, ["cues"], workedReads(jobs)), parts, { runs: true });
  for (const [code, { all }] of failures) for (const line of all) worked[line.replace(/\] \(.*$/s, "]")] = code;

  const prompts = promptMisfits();
  const now = sorted({ picks: Object.fromEntries(picks.map((p) => [p.id, p.why.join(", ")])), outcomes, probes, fixes, prompts, worked });

  report(needs, now);
  const fixFails = Object.entries(now.fixes).filter(([, o]) => !o.startsWith("draws"));
  console.log(`fixes the page gave: ${Object.keys(now.fixes).length}, ${Object.keys(now.fixes).length - fixFails.length} draw`);
  for (const [k, o] of fixFails) console.log(`  does not draw: ${k}: ${o}`);
  const ms = [...trialTimes].sort((x, y) => x - y);
  const at = (p) => (ms.length ? ms[Math.floor(p * (ms.length - 1))].toFixed(2) : "-");
  console.log(`trial before each tag: ${ms.length} tags, median ${at(0.5)} ms, p90 ${at(0.9)} ms, max ${at(1)} ms; ${trialMisses.length} answered otherwise than the tag then did`);
  for (const m of trialMisses) console.log(`  trial differs: ${m}`);
  console.log(`worked lines of the picked questions: ${workedCount} read, ${Object.keys(now.worked).length} fail`);
  for (const [k, code] of Object.entries(now.worked)) console.log(`  ${code}: ${k}`);
  if (opts.only) {
    for (const [key, results] of detail) {
      console.log(`${now.outcomes[key].padEnd(22)} ${key}`);
      for (const r of results) console.log(`    ${r.role} ${r.blocks.join(" ") || "passes"}${r.untold.length ? ` [untold: ${r.untold.join(", ")}]` : ""}: ${r.tags.join(" | ")}`);
    }
  }
  if (opts.shots) await shots(opts.shots, needs, runs, detail);

  const took = ((Date.now() - started) / 1000).toFixed(1);
  if (opts.only) return void console.log(`took ${took}s; --only compares nothing`);
  if (opts.write) {
    writeFileSync(BASELINE_FILE, JSON.stringify({ about: BASELINE_ABOUT, ...now }, null, 1) + "\n");
    return void console.log(`took ${took}s; wrote ${path.relative(process.cwd(), BASELINE_FILE)}`);
  }
  const changes = diff(before, now);
  // A fix that does not draw, or a trial that answered otherwise than its tag did, fails the bench whatever the baseline holds.
  if (fixFails.length || trialMisses.length) process.exitCode = 1;
  if (changes.length) {
    console.log(`\n${changes.length} differences from the baseline (rerun with --write to accept them):`);
    for (const c of changes) console.log(`  ${c}`);
  } else console.log("\nno difference from the baseline");
  console.log(`took ${took}s`);
  process.exitCode = changes.length || fixFails.length || trialMisses.length ? 1 : 0;
}

const BASELINE_ABOUT = "The drawing-needs bench's outcomes (mac/board/test/tools/needs.mjs): written by --write, compared on every run. picks is each picked question and the strata it was picked for. outcomes is need@question@room: told, untold, number or refused:CODE, or uncovered with no question. probes is need#attempt@question@room, with the effects beyond made, shown and marked in brackets. fixes is need#attempt@question@room#tag.cue: each fix the page gave, read and applied where it was given, draws or refused, and whether it is sure. prompts is each prompt tag that doesn't fit the grammar; worked is each worked line of a picked question that fails.";

/** The words drawn in one figure and its marks, from what the fake host was last given: what is on the board now. */
function texts(host, id) {
  const written = host?.written?.get?.(id);
  return [...(written?.laid?.items ?? []), ...(written?.markItems ?? [])].map((it) => it?.text).filter((t) => typeof t === "string");
}

function report(needs, now) {
  const counts = (values) => values.reduce((m, o) => ((m[category(o)] = (m[category(o)] ?? 0) + 1), m), {});
  const fmt = (m) => RANK.filter((k) => m[k]).map((k) => `${k} ${m[k]}`).join(", ");
  console.log(`\noutcomes, need on question: ${fmt(counts(Object.values(now.outcomes)))}`);
  const mine = (need) => Object.entries(now.outcomes).filter(([k]) => k.startsWith(`${need.id}@`) && k.endsWith(`@${need.room ?? "lesson"}`)).map(([, o]) => o).filter((o) => o !== "uncovered");
  const level = Object.fromEntries(needs.map((need) => [need.id, needLevel(mine(need))]));
  console.log(`needs, each at its worst: ${fmt(counts(Object.values(level)))}`);
  for (const need of needs) {
    const room = need.room ?? "lesson";
    const all = mine(need);
    console.log(`  ${category(level[need.id]).padEnd(9)} ${need.id}${room === "lesson" ? "" : ` [${room}]`}: ${all.length} questions, ${fmt(counts(all))}; worst: ${level[need.id]}`);
  }
  const probeCounts = {};
  for (const [k, o] of Object.entries(now.probes)) {
    const id = k.split("@")[0];
    probeCounts[id] ??= {};
    probeCounts[id][o] = (probeCounts[id][o] ?? 0) + 1;
  }
  console.log("probes:");
  for (const [id, m] of Object.entries(probeCounts)) console.log(`  ${id}: ${Object.entries(m).map(([o, n]) => `${o} ${n}`).join(", ")}`);
  console.log(`prompt tags that don't fit the grammar: ${Object.keys(now.prompts).length}`);
  for (const [k, why] of Object.entries(now.prompts)) console.log(`  ${k}: ${why}`);
}

/** A PNG of each need's passing attempt, else its first best, on its first question; and an index page. */
async function shots(dir, needs, runs, detail) {
  const { openBoardPage } = await import("./board-page.mjs");
  mkdirSync(dir, { recursive: true });
  const rows = [];
  const page = await openBoardPage({});
  try {
    for (const need of needs) {
      const run = runs.find((r) => r.need === need);
      if (!run) continue;
      const key = `${need.id}@${run.page.id}@${run.room}`;
      const results = detail.get(key).filter((r) => r.role === "best");
      const chosen = results.find((r) => !r.blocks.length) ?? results[0];
      const b = run.page.board;
      await page.call({ v: 1, id: "o", op: "open", room: run.room, facts: b.facts, figures: b.figures ?? [], values: b.values ?? {}, runs: b.runs ?? [] });
      const facts = b.facts;
      const read = dev(READER_FOR_SHOTS.value, ["cues"], chosen.tags.map((tag) => ({ inner: `BOARD ${tag}`, now: nowFor(run.room, facts, { cues: 0, points: 0 }, { said: [...questionTexts(run.page), ...chosen.attempt.said], inputs: inputsOf(facts) }) })));
      let seq = 0;
      for (const r of read) {
        if (!r.tag) continue;
        const done = await page.call({ v: 1, id: `c${++seq}`, op: "cue", seq, tag: r.tag });
        for (const call of drawerCalls(r.tag, done.results ?? [], chosen.attempt.drawer)) await page.call({ v: 1, id: `f${seq}`, op: "figure", ...call });
      }
      await page.settle();
      const file = `${need.id}.png`;
      await page.shot(path.join(dir, file));
      rows.push({ need, key, outcome: chosen.blocks.length ? chosen.blocks.join(" ") : "passes", tags: chosen.tags, file });
    }
  } finally {
    await page.close();
  }
  const esc = (s) => String(s).replace(/&/g, "&amp;").replace(/</g, "&lt;");
  const html = `<!doctype html><meta charset="utf-8"><title>Drawing needs</title><style>body{font:14px system-ui;margin:16px}figure{display:inline-block;margin:8px;width:460px;vertical-align:top}img{width:450px;border:1px solid #ccc}code{font-size:12px}</style>
${rows.map((r) => `<figure><img src="${r.file}"><figcaption><b>${esc(r.need.id)}</b>: ${esc(r.outcome)}<br>${esc(r.key)}<br>${r.tags.map((t) => `<code>${esc(t)}</code>`).join("<br>")}</figcaption></figure>`).join("\n")}`;
  writeFileSync(path.join(dir, "index.html"), html);
  console.log(`shots: ${rows.length} in ${dir}`);
}
const READER_FOR_SHOTS = { value: "python" };

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  const opts = (() => { try { return options(process.argv); } catch { return null; } })();
  if (opts) READER_FOR_SHOTS.value = opts.reader;
  main().catch((error) => {
    console.error(error.stack ?? error.message);
    process.exitCode = 2;
  });
}
