// The run view: the scene a run cue puts up, made by rule from the run's trace, its walk, its roles and
// the question's parameters (formats/figure.json steps.view), as see makes a figure. Nothing in it is chosen for one
// question. The reference reading makes the same scene from the same data, and conformance holds the two equal.
//
// This module writes the figures only. Whether the scene fits (the limits, too big at any step) is the board's to tell,
// by laying it out over every step; the board drops the last figure and asks again (steps.view refused).

import { builderOf } from "./aliases.js";
import { figure as RULES } from "./formats.js";
import { bodyFor, builderFor, idFromName } from "./made.js";
import { markId } from "./marks.js";
import { applyFrame, classRun, entryOf, placeParts, rawPath } from "./run.js";
import { typeRow } from "./types.js";
import { NONE, Obj } from "./values.js";

const limit = (id, room) => {
  const found = RULES.limits.list.find((l) => l.id === id);
  return found?.[room === "debrief" ? "lesson" : room] ?? found?.lesson;
};
const KEEPS = RULES.marks.highlight.keeps;
const CARD_ITEMS = 6;
const POINTERS = 3;

const isPointer = (v) => v !== null && typeof v === "object" && typeof v.$ === "string" && /^o[0-9]+$/.test(v.$);

/** The type row of a parameter's type, and how it draws: {draw, stored}. */
function drawOf(type) {
  const { row } = typeRow(type ?? "unknown");
  return { draw: row?.draw ?? null, stored: row?.stored ?? "plain" };
}

/** Every object id reached from these raw values in a heap. */
function reach(heap, values) {
  const seen = new Set();
  const queue = [...values];
  while (queue.length) {
    const v = queue.pop();
    if (!isPointer(v) || seen.has(v.$) || !heap[v.$]) continue;
    seen.add(v.$);
    const obj = heap[v.$];
    queue.push(...(obj.items ?? []), ...(obj.entries ?? []).flat(), ...Object.values(obj.fields ?? {}));
  }
  return seen;
}

/**
 * What the rule needs from a pass over the frames: for each variable of F and of the function the test calls, when a frame
 * first writes it, in which steps it is written, whether it ever holds a list, set, map or object and which, whether that
 * object is reached from the test's arguments, and how many frames write into what it reaches; and for each list, how it
 * changes.
 */
function study(run, play, F, entry) {
  const frames = run.trace.frames ?? [];
  const stepOf = new Array(frames.length).fill(0);
  play.steps.forEach((s, k) => {
    for (let i = Math.max(0, s.from); i <= s.to; i += 1) stepOf[i] = k;
  });
  const state = { stack: [], heap: {}, calls: [], leaving: 0, written: new Set() };
  const vars = new Map();
  const v = (name) => {
    if (!vars.has(name)) vars.set(name, { name, firstF: Infinity, firstAny: Infinity, firstOwn: Infinity, stepsF: new Set(), sets: 0, passed: 0, objects: [], kinds: [], fromArgs: true, intoFrames: 0, other: false });
    return vars.get(name);
  };
  const lists = new Map();
  const list = (id) => {
    if (!lists.has(id)) lists.set(id, { atEnd: true, lost: false, equalAtNew: false, setByPos: false });
    return lists.get(id);
  };
  const ours = (fn) => fn === F || fn === entry;
  // Functions of the trace other than the one the test calls that have a variable of a name (steps.view params).
  const otherNames = new Set();
  // For each variable a for loop sets to an item: the lists it walked, and the loop, while every pass so far agrees.
  const elements = new Map();
  frames.forEach((frame, i) => {
    // How a list changes, read before the frame applies: at its end only, or anywhere.
    for (const place of Object.keys(frame.set ?? {})) {
      const [obj, key] = placeParts(place);
      const o = obj && state.heap[obj];
      if (o?.kind === "list") {
        const l = list(obj);
        l.setByPos = true;
        if (key !== o.items.length && key !== o.items.length - 1) l.atEnd = false;
      }
    }
    for (const place of frame.del ?? []) {
      const [obj, key] = placeParts(place);
      const o = obj && state.heap[obj];
      if (o?.kind === "list") {
        const l = list(obj);
        if (key === o.items.length - 1) l.lost = true;
        else l.atEnd = false;
      }
    }
    for (const [id, made] of Object.entries(frame.new ?? {})) {
      if (made.kind === "list") list(id).equalAtNew = made.items.length > 0 && made.items.every((x) => JSON.stringify(x) === JSON.stringify(made.items[0]));
    }
    applyFrame(state, frame);
    const top = state.stack[state.stack.length - 1];
    const here = top.fn;
    if (Object.hasOwn(frame, "loop") && ours(here)) {
      const pass = frame.loop;
      for (const [name, value] of Object.entries(frame.set ?? {})) {
        if (placeParts(name)[0] !== null || isPointer(value)) continue;
        // The lists the loop head read that hold this value at the pass: a list's item, or a text's character.
        const walked = (frame.read ?? []).filter((read) => {
          const held = [...state.stack].reverse().find((scope) => Object.hasOwn(scope.names, read))?.names[read];
          const items = isPointer(held) ? (state.heap[held.$]?.kind === "list" ? state.heap[held.$].items : null) : typeof held === "string" ? [...held] : null;
          return items !== null && items[pass] === value;
        });
        const so = elements.get(name);
        const kept = so ? so.lists.filter((l) => walked.includes(l)) : walked;
        elements.set(name, { lists: kept, of: frame.of ?? 0, passes: (so?.passes ?? 0) + 1 });
      }
    }
    if (frame.enter) {
      for (const [name] of frame.enter.args ?? []) {
        if (here !== entry) otherNames.add(name);
        const x = v(name);
        x.passed += 1;
        // A call's arguments are written by the frame that enters it.
        if (here === F) {
          x.firstF = Math.min(x.firstF, i);
          if (stepOf[i] > 0) x.stepsF.add(stepOf[i]);
        }
        if (ours(here)) x.firstOwn = Math.min(x.firstOwn, i);
        x.firstAny = Math.min(x.firstAny, i);
      }
    }
    for (const place of Object.keys(frame.set ?? {})) {
      const [obj, name] = placeParts(place);
      if (obj !== null) continue;
      if (here !== entry) otherNames.add(name);
      const x = v(name);
      x.sets += 1;
      x.firstAny = Math.min(x.firstAny, i);
      if (ours(here)) x.firstOwn = Math.min(x.firstOwn, i);
      if (here === F) {
        x.firstF = Math.min(x.firstF, i);
        if (stepOf[i] > 0) x.stepsF.add(stepOf[i]);
      }
    }
    // What each variable of F and of the function the test calls holds now, and whether the test's arguments reach it.
    const bottom = state.calls[state.stack[0].call];
    const fromArgs = reach(state.heap, Object.values(bottom.args));
    const touched = new Set([...Object.keys(frame.set ?? {}), ...(frame.del ?? [])].map((p) => placeParts(p)[0]).filter(Boolean));
    for (const scope of state.stack) {
      if (!ours(scope.fn)) continue;
      for (const [name, value] of Object.entries(scope.names)) {
        if (!isPointer(value) || !state.heap[value.$]) continue;
        const x = v(name);
        if (!x.objects.includes(value.$)) {
          x.objects.push(value.$);
          x.kinds.push(state.heap[value.$].kind);
        }
        if (!fromArgs.has(value.$)) x.fromArgs = false;
        if (touched.size && [...reach(state.heap, [value])].some((id) => touched.has(id))) x.intoFrames += 1;
      }
    }
  });
  // A loop variable that held an item of one list at every pass, over two passes or more, reads that list at the pass in progress.
  for (const [name, e] of [...elements]) if (!e.lists.length || e.passes < 2) elements.delete(name);
  return { vars, lists, otherNames, stepOf, elements };
}

/** A name made a figure's id, with -2, -3 on a clash with an id taken (steps.view collections). */
function freeId(name, taken) {
  const base = idFromName(name);
  let id = base;
  for (let n = 2; taken.has(id); n += 1) id = `${base}-${n}`.slice(0, RULES.limits.names.id);
  taken.add(id);
  return id;
}

/** A mark's id: step- and the name made an id as a figure's is (steps.view marks). */
const stepId = (name) => `step-${idFromName(name)}`.slice(0, RULES.limits.names.id).replace(/-+$/, "");

/**
 * The run view of a stored run (board.schema.json run), played (run.js playRun). facts are the question's facts (its
 * params with their types). Returns {figure, about}: the scene, or the one figure with the scene's id and data, and for
 * each figure what it shows (the board's run line reads it); or {refuse}.
 */
export function runView(run, play, facts, room = "lesson") {
  const trace = run.trace;
  const entry = entryOf(trace);
  const F = run.walk?.fn ?? entry;
  const { vars, lists, otherNames, elements } = study(run, play, F, entry);
  // A class run stepped by the calls the test makes: the object rule takes the place of the rest (steps.view object).
  if (classRun(trace) && !run.walk?.fn) return objectView(run, play, lists, room);
  const last = play.last;
  const holdsAt = (name) => {
    for (let k = 0; k <= last; k += 1) if (play.read(k, [name]) !== NONE) return true;
    return false;
  };
  const everHolds = new Map();
  const holds = (name) => {
    if (!everHolds.has(name)) everHolds.set(name, holdsAt(name));
    return everHolds.get(name);
  };
  const roles = { index: new Map(), cell: [], positions: new Map() };
  for (const fn of [F, entry]) {
    const own = trace.roles?.[fn];
    if (!own) continue;
    for (const [name, ls] of Object.entries(own.index ?? {})) roles.index.set(name, [...new Set([...(roles.index.get(name) ?? []), ...ls])]);
    for (const c of own.cell ?? []) if (!roles.cell.some((d) => d.join() === c.join())) roles.cell.push(c);
    for (const [name, ls] of Object.entries(own.positions ?? {})) roles.positions.set(name, [...new Set([...(roles.positions.get(name) ?? []), ...ls])]);
  }
  const most = limit("scene-figures", room) ?? 4;
  const taken = new Set();
  const figures = [];
  const params = (facts?.params ?? []).filter((p) => p && typeof p.name === "string");
  const paramNames = new Set(params.map((p) => p.name));
  const writtenInto = (name) => (vars.get(name)?.intoFrames ?? 0) > 0;
  const lastState = play.steps[last].state;

  // Parameters: at most two, each drawn and not as a card, as see draws it, from {{run.name}} (or {{in.name}} when a
  // function other than the one the test calls has a variable of that name).
  for (const p of params) {
    const { draw, stored } = drawOf(p.type);
    if (!draw || draw.form === "card" || stored === "hidden" || !holds(p.name)) continue;
    if (figures.length >= Math.min(2, most)) break;
    const scope = otherNames.has(p.name) ? "in" : "run";
    const id = p.figure && !taken.has(p.figure) ? p.figure : freeId(p.name, taken);
    taken.add(id);
    let made;
    try {
      const [form, style, series, spec] = builderFor(p.type, null, `{{${scope}.${p.name}}}`, p.name);
      if (spec === null) continue;
      made = { id, form, title: p.name, [form]: bodyFor(form, style, spec, id, series) };
    } catch {
      continue;
    }
    const value = play.read(last, [p.name]);
    figures.push({ figure: made, role: "param", name: p.name, list: made.form === "row" && Array.isArray(value), written: writtenInto(p.name) });
  }

  // The solution's own collections, ranked by how many frames write into them.
  const candidates = [...vars.values()]
    .filter((x) => !paramNames.has(x.name) && x.objects.length && !x.fromArgs && x.firstOwn !== Infinity && holds(x.name))
    .sort((a, b) => b.intoFrames - a.intoFrames || a.firstOwn - b.firstOwn || (a.name < b.name ? -1 : 1));
  for (const x of candidates) {
    if (figures.length >= most) break;
    const made = collectionFigure(x, freeId(x.name, taken), play, lists);
    if (made) figures.push(made);
  }

  // A card of the values that change.
  if (figures.length < most) {
    const items = [];
    for (const p of params) {
      const { draw, stored } = drawOf(p.type);
      if (draw?.form === "card" && stored !== "hidden" && holds(p.name)) items.push(p.name);
    }
    const scalars = [...vars.values()]
      .filter((x) => x.firstF !== Infinity && !x.objects.length && !paramNames.has(x.name) && x.stepsF.size >= 2 && holds(x.name))
      .sort((a, b) => a.firstF - b.firstF);
    for (const x of scalars) items.push(x.name);
    const shown = items.slice(0, CARD_ITEMS);
    if (shown.length) {
      const id = freeId("variables", taken);
      figures.push({ figure: { id, form: "card", title: "variables", card: { items: shown.map((name) => ({ key: name, value: `{{run.${name}}}` })) } }, role: "card", items: shown });
    }
  }

  // The calls so far, for a walk by call.
  if (figures.length < most && run.walk?.steps === "call") {
    const calls = lastState.calls.filter((c) => c.fn === F).length;
    if (calls <= (limit("tree-nodes", room) ?? 31)) {
      const id = freeId("calls", taken);
      figures.push({
        figure: { id, form: "tree", title: "calls", tree: { style: "general", from: { root: "{{run.$calls}}", links: [{ at: "$kids" }], label: "{{.$call}}" } }, marks: [{ id: "step-call", kind: "highlight", at: ["$call"], tone: "accent" }] },
        role: "calls",
      });
    }
  }

  // Marks, written with their figures: pointers, writes, the cell, positions.
  const positionsOn = new Map();
  for (const [S, ls] of roles.positions) {
    if (!holds(S)) continue;
    const on = figures.find((f) => (f.role === "param" || f.role === "collection") && ls.includes(f.name));
    if (on) positionsOn.set(S, on);
  }
  const rank = (name) => {
    const x = vars.get(name);
    return [(x?.sets ?? 0) + (x?.passed ?? 0), x?.firstAny ?? Infinity];
  };
  for (const f of figures) {
    if (f.role !== "param" && f.role !== "collection") continue;
    const pointers = [];
    if (f.list) {
      for (const [name, ls] of roles.index) if (ls.includes(f.name) && name !== f.name && holds(name)) pointers.push({ name, at: `${f.figure.id}.{{run.${name}}}` });
    }
    // A loop that takes its items one by one from the list or text: a pointer on the one in hand, at the pass in progress.
    if (f.figure.form === "row" && f.figure.row.style !== "stack") {
      for (const [name, e] of elements) {
        if (!e.lists.includes(f.name) || name === f.name || paramNames.has(name) || pointers.some((p) => p.name === name) || !holds(name)) continue;
        if ([...roles.index].some(([, ls]) => ls.includes(f.name))) continue;
        pointers.push({ name, at: `${f.figure.id}.{{run.$loop[${e.of}]}}` });
      }
    }
    if (f.role === "param") {
      const parts = partObjects(play, f.name);
      for (const x of vars.values()) {
        if (x.name === f.name || paramNames.has(x.name) || x.firstOwn === Infinity || pointers.some((p) => p.name === x.name)) continue;
        if (x.objects.some((id) => parts.has(id)) && holds(x.name)) pointers.push({ name: x.name, at: `{{run.${x.name}}}` });
      }
    }
    pointers.sort((a, b) => {
      const [ca, fa] = rank(a.name);
      const [cb, fb] = rank(b.name);
      return cb - ca || fa - fb;
    });
    const marks = pointers.slice(0, POINTERS).map((p) => ({ id: stepId(p.name), kind: "pointer", at: [p.at], text: p.name }));
    const highlights = [];
    if (writtenInto(f.name)) highlights.push({ id: "step-wrote", kind: "highlight", at: ["$wrote"], tone: "accent", ...(f.dim ? { keep: true } : {}) });
    if (f.figure.form === "grid") {
      const cell = roles.cell.find(([, , G]) => G === f.name);
      if (cell && holds(cell[0]) && holds(cell[1])) highlights.push({ id: "step-cell", kind: "highlight", at: [`{{run.${cell[0]}}}/{{run.${cell[1]}}}`], tone: "accent" });
    }
    for (const [S, on] of positionsOn) if (on === f) highlights.push({ id: stepId(S), kind: "highlight", at: [`{{run.${S}}}`], tone: "muted" });
    marks.push(...highlights.slice(0, KEEPS));
    if (marks.length) f.figure.marks = marks;
    f.pointers = pointers.slice(0, POINTERS).map((p) => p.name);
  }

  return { figures, scene: (list) => sceneOf(run, list, room) };
}

/** Every object id reached from a raw value, by the reference's reach (the value's own included). */
const reachOf = (state, value) => reach(state.heap, [value]);

/** The kind of what a raw value points to in a state, or null. */
const kindIn = (state, value) => (isPointer(value) && state.heap[value.$] ? state.heap[value.$].kind : null);

/**
 * steps.view object, step for step with the reference's plan for a class run (run_reading.py object_figures and
 * add_object_marks): the field figures of the object the calls the test makes are made on, ranked, then the variables
 * card, then the calls row.
 */
function objectView(run, play, lists, room) {
  const frames = run.trace.frames ?? [];
  const last = play.last;
  const at = (k, path) => rawPath(play.steps[k].state, path);
  const holds = (path) => play.steps.some((_, k) => at(k, path) !== undefined);
  // Pass one: the object R, the frames that run in a call the test makes, the names each frame writes.
  let R = null;
  const bottom = [];
  const writes = [];
  {
    const state = { stack: [], heap: {}, calls: [], leaving: 0, written: new Set() };
    frames.forEach((frame, i) => {
      applyFrame(state, frame);
      bottom.push(state.stack.length === 1);
      writes.push([...(frame.enter?.args ?? []).map(([name]) => name), ...Object.keys(frame.set ?? {}).filter((p) => placeParts(p)[0] === null)]);
      const first = frame.enter?.args?.[0];
      if (R === null && frame.enter && state.stack.length === 1 && first && kindIn(state, first[1]) === "object") R = first[0];
    });
  }
  const stepOf = new Array(frames.length).fill(0);
  play.steps.forEach((s, k) => {
    for (let i = Math.max(0, s.from); i <= s.to; i += 1) stepOf[i] = k;
  });
  const objectIn = (state) => {
    if (!state.stack.length || R === null) return null;
    const v = state.stack[0].names[R];
    return kindIn(state, v) === "object" ? v.$ : null;
  };
  const fieldIn = (state, f) => {
    const o = objectIn(state);
    return o !== null && Object.hasOwn(state.heap[o].fields ?? {}, f) ? state.heap[o].fields[f] : undefined;
  };
  // Every field R holds at the end of some step, in the order first seen; those that hold a list, set, map or object.
  const fields = [];
  if (R !== null) {
    play.steps.forEach((step, k) => {
      const v = at(k, [R]);
      if (kindIn(step.state, v) === "object") for (const f of Object.keys(step.state.heap[v.$].fields ?? {})) if (!fields.includes(f)) fields.push(f);
    });
  }
  const collections = fields.filter((f) => play.steps.some((step, k) => kindIn(step.state, at(k, [R, f]))));
  // Pass two, per frame: whether it sets or removes a place reached from each field, before or after it ran; when each field
  // first holds a value; the objects each path holds; the steps that set each plain field; the fields that ever hold an object.
  const touch = new Map(fields.map((f) => [f, []]));
  const first = new Map();
  const pathIds = new Map();
  const paths = [];
  const stepsOfField = new Map();
  const objectField = new Set();
  const state = { stack: [], heap: {}, calls: [], leaving: 0, written: new Set() };
  const holdsAt = (st, path) => {
    const o = objectIn(st);
    if (o === null) return undefined;
    let value = { $: o };
    for (const step of path) {
      const obj = isPointer(value) ? st.heap[value.$] : null;
      if (!obj || obj.kind !== "object" || !Object.hasOwn(obj.fields ?? {}, step)) return undefined;
      value = obj.fields[step];
    }
    return value;
  };
  const wanted = (path) => {
    const key = path.join(".");
    if (!pathIds.has(key)) {
      pathIds.set(key, []);
      paths.push(path);
    }
    return pathIds.get(key);
  };
  for (const f of collections) wanted([f]);
  // A wrapped list is read through its one field: its objects are known once the field figures are drawn, so every
  // field's one-field path is followed too.
  frames.forEach((frame, i) => {
    const reached = (st) => {
      const out = new Map();
      for (const f of fields) {
        const v = fieldIn(st, f);
        out.set(f, v === undefined ? new Set() : reachOf(st, v));
      }
      return out;
    };
    const before = reached(state);
    const objectsBefore = objectIn(state);
    applyFrame(state, frame);
    const after = reached(state);
    const objectsAfter = objectIn(state);
    const sets = Object.keys(frame.set ?? {});
    const all = [...sets, ...(frame.del ?? [])];
    for (const f of fields) {
      const inside = new Set([...before.get(f), ...after.get(f)]);
      touch.get(f).push({ any: all.some((p) => inside.has(placeParts(p)[0])), set: sets.some((p) => inside.has(placeParts(p)[0])) });
      if (!first.has(f) && fieldIn(state, f) !== undefined) first.set(f, i);
      if (kindIn(state, fieldIn(state, f))) objectField.add(f);
    }
    for (const f of fields) {
      const v = fieldIn(state, f);
      if (kindIn(state, v) === "object") for (const g of Object.keys(state.heap[v.$].fields ?? {})) wanted([f, g]);
    }
    for (const path of paths) {
      const v = holdsAt(state, path);
      const ids = pathIds.get(path.join("."));
      if (kindIn(state, v) && !ids.includes(v.$)) ids.push(v.$);
    }
    if (stepOf[i] > 0) {
      const objects = new Set([objectsBefore, objectsAfter].filter((o) => o !== null));
      for (const place of sets) {
        const [o, key] = placeParts(place);
        if (o !== null && objects.has(o) && fields.includes(key)) {
          if (!stepsOfField.has(key)) stepsOfField.set(key, new Set());
          stepsOfField.get(key).add(stepOf[i]);
        }
      }
    }
  });
  const firstOf = (f) => first.get(f) ?? frames.length;
  const count = (f) => touch.get(f).filter((t) => t.any).length;
  const ranked = [...collections].sort((a, b) => count(b) - count(a) || firstOf(a) - firstOf(b) || (a < b ? -1 : a > b ? 1 : 0));
  const most = limit("scene-figures", room) ?? 4;
  const taken = new Set();
  const figures = [];
  for (const f of ranked) {
    const id = freeId(f, taken);
    const made = fieldFigure(play, at, [R, f], id, lists, pathIds);
    figures.push({ ...made, role: "field", name: `${R}.${f}`, field: f });
  }
  const plainFields = fields.filter((f) => !collections.includes(f));
  const cardFields = plainFields
    .filter((f) => !objectField.has(f) && (stepsOfField.get(f)?.size ?? 0) >= 2 && holds([R, f]))
    .sort((a, b) => firstOf(a) - firstOf(b))
    .slice(0, CARD_ITEMS);
  if (cardFields.length) {
    const id = freeId("variables", taken);
    figures.push({ figure: { id, form: "card", title: "variables", card: { items: cardFields.map((f) => ({ key: f, value: `{{run.${R}.${f}}}` })) } }, role: "card", items: cardFields.map((f) => `${R}.${f}`) });
  }
  const callsId = freeId("calls", taken);
  figures.push({
    figure: { id: callsId, form: "row", title: "calls", row: { strips: [{ id: callsId, from: { each: "{{run.$calls}}", label: "{{.$call}}", value: "{{.$out}}" } }] }, marks: [{ id: "step-call", kind: "highlight", at: ["$call"], tone: "accent" }] },
    role: "calls",
  });
  const kept = figures.slice(0, most);

  // Marks: pointers by object for the variables of the calls the test makes, R left out, then the write highlight.
  const every = [];
  frames.forEach((_, i) => {
    if (bottom[i]) for (const n of writes[i]) if (!every.includes(n) && n !== R) every.push(n);
  });
  const written = (n) => writes.filter((w) => w.includes(n)).length;
  const firstAny = (n) => {
    const i = writes.findIndex((w) => w.includes(n));
    return i === -1 ? frames.length : i;
  };
  for (const f of kept) {
    if (f.role !== "field") continue;
    const parts = new Set();
    play.steps.forEach((step, k) => {
      const v = at(k, f.reads);
      const kind = kindIn(step.state, v);
      if (!kind) return;
      const ids = reachOf(step.state, v);
      if (["list", "set", "map"].includes(kind)) ids.delete(v.$);
      for (const id of ids) parts.add(id);
    });
    const pointers = every.filter((n) => holds([n]) && play.steps.some((step, k) => {
      const v = at(k, [n]);
      return kindIn(step.state, v) && parts.has(v.$);
    }));
    pointers.sort((a, b) => written(b) - written(a) || firstAny(a) - firstAny(b));
    const marks = pointers.slice(0, POINTERS).map((n) => ({ id: stepId(n), kind: "pointer", at: [`{{run.${n}}}`], text: n }));
    const highlights = [];
    const into = touch.get(f.field).some((t, i) => t.set && stepOf[i] > 0);
    if (into) highlights.push({ id: "step-wrote", kind: "highlight", at: ["$wrote"], tone: "accent", ...(f.dim ? { keep: true } : {}) });
    marks.push(...highlights.slice(0, KEEPS));
    if (marks.length) f.figure.marks = marks;
    f.pointers = pointers.slice(0, POINTERS);
  }
  void last;
  return { figures: kept, scene: (list) => sceneOf(run, list, room) };
}

/**
 * How a field of the object is drawn (steps.view object): (b) a node of its own class, as a tree through the field that
 * holds its children; (a) nested maps, as a tree; (c) an object whose one field holds a list, as that list; otherwise as a
 * collection. Returns {figure, reads, dim?}.
 */
function fieldFigure(play, at, path, id, lists, pathIds) {
  const ref = `{{run.${path.join(".")}}}`;
  const title = path.at(-1);
  const held = play.steps.map((step, k) => [step.state, at(k, path)]).filter(([st, v]) => isPointer(v) && st.heap[v.$]);
  const node = nodeShape(held);
  if (node) {
    const from = { root: ref, links: [{ at: node.link }], label: "{{.$key}}", ...(node.mark ? { mark: node.mark } : {}) };
    return { figure: { id, form: "tree", title, tree: { style: "general", from } }, reads: path };
  }
  if (held.some(([st, v]) => st.heap[v.$].kind === "map" && st.heap[v.$].entries.some(([, x]) => kindIn(st, x) === "map"))) {
    return { figure: { id, form: "tree", title, tree: { style: "general", from: builderOf("nested", ref) } }, reads: path };
  }
  const inner = wrappedList(held);
  const reads = inner === null ? path : [...path, inner];
  const objects = pathIds.get(reads.slice(1).join(".")) ?? [];
  const x = { name: reads.join("."), path: reads, objects, kinds: objects.map((o) => play.steps.at(-1).state.heap[o]?.kind ?? "list") };
  const made = collectionFigure(x, id, play, lists);
  made.figure.title = title;
  return { ...made, reads };
}

/** steps.view object (b): {link, mark} when a field holds an object of class C one of whose fields holds a map or a list of
 * objects of class C at some step; mark is C's first field, in the order first written, that is true or false at every step
 * it has a value. null otherwise. */
function nodeShape(held) {
  if (!held.length || held.some(([st, v]) => st.heap[v.$].kind !== "object")) return null;
  const types = new Set(held.map(([st, v]) => st.heap[v.$].type));
  if (types.size !== 1) return null;
  const [cls] = types;
  let link = null;
  for (const [st, v] of held) {
    for (const [f, inner] of Object.entries(st.heap[v.$].fields ?? {})) {
      const obj = isPointer(inner) ? st.heap[inner.$] : null;
      if (!obj || (obj.kind !== "map" && obj.kind !== "list")) continue;
      const values = obj.kind === "list" ? obj.items : obj.entries.map(([, x]) => x);
      if (values.some((x) => kindIn(st, x) === "object" && st.heap[x.$].type === cls)) {
        link = f;
        break;
      }
    }
    if (link !== null) break;
  }
  if (link === null) return null;
  const order = [];
  const plain = new Map();
  for (const [st, v] of held) {
    const ids = [...reachOf(st, v)].filter((o) => st.heap[o].kind === "object" && st.heap[o].type === cls).sort((a, b) => Number(a.slice(1)) - Number(b.slice(1)));
    for (const o of ids) {
      for (const [f, x] of Object.entries(st.heap[o].fields ?? {})) {
        if (!order.includes(f)) order.push(f);
        plain.set(f, (plain.get(f) ?? true) && typeof x === "boolean");
      }
    }
  }
  return { link, mark: order.find((f) => plain.get(f)) ?? null };
}

/** steps.view object (c): the one field of an object that holds a list at every step it has a value, or null. */
function wrappedList(held) {
  const fields = [];
  let found = false;
  for (const [st, v] of held) {
    const obj = st.heap[v.$];
    if (obj.kind !== "object") return null;
    for (const f of Object.keys(obj.fields ?? {})) if (!fields.includes(f)) fields.push(f);
    if (fields.length > 1) return null;
    if (fields.length && Object.hasOwn(obj.fields, fields[0])) {
      if (kindIn(st, obj.fields[fields[0]]) !== "list") return null;
      found = true;
    }
  }
  return found ? fields[0] : null;
}

/**
 * see run.name with a run on the board (steps.view see): the variable drawn as the run view draws a collection, or as an
 * item of the variables card when it holds no list, set, map or object, under the id see gives it, bound to the run.
 * Returns the figure, or {refuse} when no step of the run has a variable of that name.
 */
export function runVariableFigure(run, play, name, fid) {
  const entry = entryOf(run.trace);
  const F = run.walk?.fn ?? entry;
  const { vars, lists } = study(run, play, F, entry);
  if (!play.steps.some((_, k) => play.read(k, [name]) !== NONE)) return { refuse: { code: "unbound-name", at: "name", hint: `no step of the run has a variable named ${name}` } };
  const x = vars.get(name);
  const data = { test: run.test, run: { solution: run.solution, ...run.walk } };
  const made = x?.objects.length ? collectionFigure(x, fid, play, lists)?.figure : null;
  if (made) {
    const { id: _id, title: _title, marks: _marks, form, ...rest } = made;
    return { format: 1, id: fid, form, made: "code", title: name, data, ...rest };
  }
  return { format: 1, id: fid, form: "card", made: "code", title: name, data, card: { items: [{ key: name, value: `{{run.${name}}}` }] } };
}

/** The objects a parameter's figure makes parts from at some step: what its value reaches, its own list left out. */
function partObjects(play, name) {
  const out = new Set();
  for (const step of play.steps) {
    const value = (() => {
      for (let i = step.state.stack.length - 1; i >= 0; i -= 1) if (Object.hasOwn(step.state.stack[i].names, name)) return step.state.stack[i].names[name];
      return undefined;
    })();
    if (!isPointer(value)) continue;
    const ids = reach(step.state.heap, [value]);
    if (["list", "set", "map"].includes(step.state.heap[value.$]?.kind)) ids.delete(value.$);
    for (const id of ids) out.add(id);
  }
  return out;
}

/** A collection's figure, by the first drawing that fits it (steps.view collections). */
function collectionFigure(x, id, play, lists) {
  const kind = x.kinds[0];
  const ref = `{{run.${x.name}}}`;
  const base = { id, title: x.name };
  const at = (k) => play.read(k, x.path ?? [x.name]);
  const steps = play.steps.map((_, k) => at(k)).filter((v) => v !== NONE && v !== null);
  if (kind === "map") return { figure: { ...base, form: "row", row: { strips: [{ id, from: builderOf("entries", ref) }] } }, role: "collection", name: x.name };
  if (kind === "set") return { figure: { ...base, form: "row", row: { strips: [{ id, from: { each: ref } }] } }, role: "collection", name: x.name };
  if (kind === "object") {
    const fields = new Set();
    for (const v of steps) if (v instanceof Obj) for (const f of Object.keys(v.places)) fields.add(f);
    if (fields.has("val") && fields.has("next")) {
      const [form, style, series, spec] = builderFor("linked<int>", null, ref, x.name);
      return { figure: { ...base, form, [form]: bodyFor(form, style, spec, id, series) }, role: "collection", name: x.name };
    }
    if (fields.has("val") && fields.has("left") && fields.has("right")) {
      const [form, style, series, spec] = builderFor("tree<int>", null, ref, x.name);
      return { figure: { ...base, form, [form]: bodyFor(form, style, spec, id, series) }, role: "collection", name: x.name };
    }
    return { figure: { ...base, form: "card", card: { items: [...fields].map((f) => ({ key: f, value: `{{run.${x.name}.${f}}}` })) } }, role: "collection", name: x.name };
  }
  if (kind !== "list") return null;
  const listIds = x.objects.filter((o, i) => x.kinds[i] === "list");
  const changes = listIds.map((o) => lists.get(o)).filter(Boolean);
  const valCells = steps.some((v) => Array.isArray(v) && v.length > 0) && steps.every((v) => Array.isArray(v) && v.every((item) => item instanceof Obj && Object.hasOwn(item.places, "val")));
  const cells = (more = {}) => ({ each: ref, ...(valCells ? { label: "{{.val}}" } : {}), ...more });
  if (changes.length && changes.every((c) => c.atEnd) && changes.some((c) => c.lost)) {
    return { figure: { ...base, form: "row", row: { style: "stack", strips: [{ id, from: cells() }] } }, role: "collection", name: x.name, list: true };
  }
  const grid = steps.length > 0 && steps.every((v) => Array.isArray(v) && v.every(Array.isArray) && new Set(v.map((r) => r.length)).size <= 1) && steps.some((v) => v.length > 0);
  if (grid) return { figure: { ...base, form: "grid", grid: { style: "matrix", from: { each: ref } } }, role: "collection", name: x.name };
  const first = lists.get(listIds[0]);
  if (first?.equalAtNew && first.setByPos) {
    return { figure: { ...base, form: "row", row: { index: true, strips: [{ id, from: cells({ fill: "dim" }) }] } }, role: "collection", name: x.name, list: true, dim: true };
  }
  return { figure: { ...base, form: "row", row: { index: true, strips: [{ id, from: cells() }] } }, role: "collection", name: x.name, list: true };
}

/**
 * The scene of a list of the rule's figures: id the solution's, data the test and the walk, and a given run's values; or the
 * one figure alone.
 */
function sceneOf(run, list, room) {
  const id = markId(run.solution);
  const data = { test: run.test, run: { solution: run.solution, steps: run.walk.steps, ...(run.walk.steps === "loop" && Number.isInteger(run.walk.loop) ? { loop: run.walk.loop } : {}), ...(run.walk.steps === "call" && run.walk.fn ? { fn: run.walk.fn } : {}) } };
  // A run on values given in the session reads them under in. (steps.view scene).
  if (run.test === "given") data.given = structuredClone(run.args ?? {});
  const members = list.map((f) => f.figure);
  // The reading page draws a run by hand, as it draws a story's pictures (figure.json open.look); a board keeps the form's own look.
  const look = room === "page" ? { look: "sketch" } : {};
  if (members.length === 1) return { format: 1, ...members[0], id, made: "code", data, ...look };
  // The board is wider than it is tall: the inputs side by side across the top, the data structures in the row under them, the
  // variables card at their right.
  const ids = (roles) => list.filter((f) => roles.includes(f.role)).map((f) => f.figure.id);
  const rows = [ids(["param", "field"]), ids(["collection", "calls"])].filter((row) => row.length);
  const [card] = ids(["card"]);
  return { format: 1, id, made: "code", data, figures: members, rows, ...(card ? { aside: card } : {}), ...look };
}
