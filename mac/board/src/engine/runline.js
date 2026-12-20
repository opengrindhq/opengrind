// The board's run line: the run on the board in words built by code from formats/sheet.json report.run,
// the state now, what this step did and what the next step will do, so the teacher can say the next values truthfully in
// the same reply as step. A value is written by formats/figure.json steps.words. report.run in board.schema.json.

import { sheet as SHEET } from "./formats.js";
import { filled } from "./report.js";
import { applyFrame, classRun, entryOf, placeParts, rawPath } from "./run.js";
import { numberText } from "./values.js";

const WORDS = SHEET.report.run;
const MOST = SHEET.report.runMost;
const JOIN = SHEET.report.join;
const LONGEST = WORDS.longest;
const length = (text) => [...text].length;

/** Words cut to longest code points: one less and an ellipsis. */
const cut = (text) => (length(text) > LONGEST ? `${[...text].slice(0, LONGEST - 1).join("")}…` : text);

/**
 * A raw value of a trace as steps.words writes it, read in a state's heap: a number in its shortest form, a text in double
 * quotes, true, false and null, an endless number as the infinity sign; a list or a set in square brackets, a map in curly
 * brackets, an object with a field val as that value and any other as its class's name.
 */
export function words(heap, value, seen = new Set()) {
  if (value === null || value === undefined) return "null";
  if (typeof value === "boolean") return value ? "true" : "false";
  if (typeof value === "number") return numberText(value);
  if (typeof value === "string") return `"${value}"`;
  if (Array.isArray(value)) return `[${value.map((v) => words(heap, v, seen)).join(", ")}]`;
  if (typeof value === "object" && typeof value.$ === "string") {
    if (value.$ === "inf") return "∞";
    if (value.$ === "-inf") return "-∞";
    const obj = heap?.[value.$];
    if (!obj || seen.has(value.$)) return obj?.type ?? "…";
    const inner = new Set(seen).add(value.$);
    if (obj.kind === "list" || obj.kind === "set") return `[${obj.items.map((v) => words(heap, v, inner)).join(", ")}]`;
    if (obj.kind === "map") return `{${obj.entries.map(([k, v]) => `${words(heap, k, inner)}: ${words(heap, v, inner)}`).join(", ")}}`;
    return Object.hasOwn(obj.fields ?? {}, "val") ? words(heap, obj.fields.val, inner) : obj.type ?? "object";
  }
  if (typeof value === "object") return `{${Object.entries(value).map(([k, v]) => `${words(heap, k, seen)}: ${words(heap, v, seen)}`).join(", ")}}`;
  return String(value);
}

/** One value as the line writes it: steps.words, cut at longest. */
const said = (heap, value) => cut(words(heap, value));

/**
 * A place in an object written as the variable that reaches the object in the fewest steps, looked for in the innermost
 * call first and in each call in the order it first set its variables, then a position, a key or a field for each step.
 * null when no variable reaches it.
 */
function pathTo(state, target) {
  let best = null;
  for (let s = state.stack.length - 1; s >= 0; s -= 1) {
    for (const [name, value] of Object.entries(state.stack[s].names)) {
      const found = reachIn(state.heap, value, target, name);
      if (found && (!best || found.depth < best.depth)) best = found;
    }
  }
  return best?.text ?? null;
}

/** The fewest steps from a value to an object, breadth first: {depth, text}. */
function reachIn(heap, start, target, name) {
  if (!start || typeof start !== "object" || typeof start.$ !== "string") return null;
  const seen = new Set([start.$]);
  let level = [[start.$, name]];
  for (let depth = 0; level.length && depth < 32; depth += 1) {
    const next = [];
    for (const [id, text] of level) {
      if (id === target) return { depth, text };
      const obj = heap[id];
      if (!obj) continue;
      const step = (v, more) => {
        if (v && typeof v === "object" && typeof v.$ === "string" && heap[v.$] && !seen.has(v.$)) {
          seen.add(v.$);
          next.push([v.$, text + more]);
        }
      };
      if (obj.kind === "list") obj.items.forEach((v, i) => step(v, `[${i}]`));
      else if (obj.kind === "map") obj.entries.forEach(([k, v]) => step(v, `[${words(heap, k)}]`));
      else if (obj.kind === "object") Object.entries(obj.fields ?? {}).forEach(([f, v]) => step(v, `.${f}`));
    }
    level = next;
  }
  return null;
}

/** A place in an object as the line names it: the object's path, then its position, key or field. */
function placeName(state, obj, key) {
  const base = pathTo(state, obj);
  if (base === null) return null;
  const kind = state.heap[obj]?.kind;
  if (kind === "object") return `${base}.${key}`;
  if (kind === "map") return `${base}[${words(state.heap, key)}]`;
  return `${base}[${key}]`;
}

/** The function each frame runs in, and the call each exit leaves. */
function callsOf(frames) {
  const stack = [];
  const exits = new Map();
  let leaving = 0;
  frames.forEach((frame, i) => {
    if (leaving) stack.splice(stack.length - leaving);
    leaving = 0;
    if (frame.enter) stack.push(frame.enter.fn);
    if (Object.hasOwn(frame, "exit")) {
      exits.set(i, stack[stack.length - 1]);
      leaving = 1;
    }
  });
  return exits;
}

/**
 * What a step's frames did, in order (sheet.json report.run.build.did): calls of the function the run follows, the sets
 * and dels, and its returns, each write said once with the value it ends with.
 */
function didOf(play, k, followed, exits, object = false) {
  const step = play.steps[k];
  const frames = play.run.trace.frames ?? [];
  // Each frame's writes are said as they stood once that frame ran: the values then, a place by the variables then.
  const state = structuredClone(play.steps[k - 1].state);
  const heap = state.heap;
  const items = [];
  for (let i = Math.max(0, step.from); i <= step.to; i += 1) {
    const frame = frames[i];
    applyFrame(state, frame);
    // A class run stepped by the calls the test makes follows those calls; its constructor says only call (report.run.build.did).
    const bottom = object && state.stack.length === 1;
    if (frame.enter && (object ? bottom : frame.enter.fn === followed)) items.push({ text: filled(WORDS.call, { call: frame.enter.text }) });
    for (const [place, value] of Object.entries(frame.set ?? {})) {
      const [obj, key] = placeParts(place);
      if (obj === null) items.push({ set: place, text: filled(WORDS.value, { name: key, value: said(heap, value) }) });
      else if (heap[obj]?.kind === "set") {
        const at = pathTo(state, obj);
        if (at !== null) items.push({ set: place, text: filled(WORDS.adds, { place: at, value: said(heap, key) }) });
      } else {
        const at = placeName(state, obj, key);
        if (at !== null) items.push({ set: place, text: filled(WORDS.place, { place: at, value: said(heap, value) }) });
      }
    }
    for (const place of frame.del ?? []) {
      const [obj, key] = placeParts(place);
      if (obj === null) continue;
      if (heap[obj]?.kind === "set") {
        const at = pathTo(state, obj);
        if (at !== null) items.push({ del: place, text: filled(WORDS.drops, { place: at, value: said(heap, key) }) });
      } else {
        const at = placeName(state, obj, key);
        if (at !== null) items.push({ del: place, text: filled(WORDS.removed, { place: at }) });
      }
    }
    if (object) {
      const top = state.stack.at(-1);
      const text = top ? state.calls[top.call].text : "";
      if (Object.hasOwn(frame, "exit") && bottom && !text.startsWith(`${play.run.trace.entry ?? ""}(`)) items.push({ text: filled(WORDS.returns, { fn: top.fn, value: said(heap, frame.exit) }) });
    } else if (Object.hasOwn(frame, "exit") && exits.get(i) === followed) items.push({ text: filled(WORDS.returns, { fn: followed, value: said(heap, frame.exit) }) });
  }
  // A place set again later in the step, with no del of it between, is said once, with the value it ends with.
  return items
    .filter((item, n) => {
      if (!item.set) return true;
      for (const later of items.slice(n + 1)) {
        if (later.del === item.set) return true;
        if (later.set === item.set) return false;
      }
      return true;
    })
    .map((item) => item.text);
}

/**
 * The variables now names, in order (report.run.build.now). In a class run, a field figure's R.f is named at a step only when
 * its value there is a list, a set or a map (state).
 */
function nowNames(about, state = null) {
  const out = [];
  const add = (name) => {
    if (name && !out.includes(name)) out.push(name);
  };
  for (const f of about) {
    if (f.role !== "field" || !state) continue;
    const v = rawPath(state, f.name.split("."));
    if (v && typeof v === "object" && ["list", "set", "map"].includes(state.heap[v.$]?.kind)) add(f.name);
  }
  for (const f of about) if (f.role === "collection") add(f.name);
  for (const f of about) if (f.role === "param" && f.written) add(f.name);
  for (const f of about) if (f.role === "card") (f.items ?? []).forEach(add);
  for (const f of about) (f.pointers ?? []).forEach(add);
  return out;
}

/**
 * The numbers of the variables the run line names, at step k: each name with its value in the innermost call that has it.
 * Only a variable that holds a number is listed.
 */
export function nowValues(play, k, about) {
  const state = play.steps[k].state;
  const out = new Map();
  for (const name of nowNames(about, state)) {
    const value = rawPath(state, name.split("."));
    if (typeof value === "number" && Number.isFinite(value)) out.set(name, value);
  }
  return out;
}

/** A section's items cut from the end, `more` in their place, as cut says. */
const section = (template, items, lost) => (items === null || (!items.length && !lost) ? "" : filled(template, { items: [...items, ...(lost ? [filled(WORDS.more, { count: lost })] : [])].join(JOIN) }));

/**
 * report.run at step k of a played run (run.js playRun). about is what each figure of the run view shows (runview.js),
 * wrong whether the run's solution is a wrong idea.
 */
export function runLine(play, k, about, { wrong = false } = {}) {
  const run = play.run;
  const last = play.last;
  const state = play.steps[k].state;
  const frames = run.trace.frames ?? [];
  const followed = run.walk?.fn ?? entryOf(run.trace);
  const exits = callsOf(frames);
  const object = classRun(run.trace) && !run.walk?.fn;
  const by = run.walk?.steps !== "call" ? SHEET.session.byLoop : object ? SHEET.session.byOperation : filled(SHEET.session.byCall, { fn: run.walk.fn ?? followed });
  const given = run.test === "given";
  const head = filled(WORDS.head, { solution: run.solution, test: given ? WORDS.given : run.test, step: k, last, by });
  const now = [];
  for (const name of nowNames(about, object ? state : null)) {
    const value = rawPath(state, name.split("."));
    if (value !== undefined) now.push(filled(WORDS.value, { name, value: said(state.heap, value) }));
  }
  const did = k > 0 ? didOf(play, k, followed, exits, object) : null;
  const next = k < last ? didOf(play, k + 1, followed, exits, object) : null;
  let end = "";
  // A trace that ends in an error stopped there: its last step says the error where it would say what it returns (steps.stops).
  const error = frames.at(-1)?.error;
  if (k === last && typeof error === "string") end = filled(WORDS.stops, { error: cut(error) });
  else if (object) {
    // A class run's end is every call's answer (report.run.endCalls); a run cut short has none.
    if (k === last && Object.hasOwn(run.trace, "result")) end = filled(WORDS.endCalls, { value: said(null, run.trace.result) });
  } else if (k === last) {
    const call = state.calls[0];
    const value = call && Object.hasOwn(call, "out") ? said(state.heap, call.out) : Object.hasOwn(run.trace, "result") ? said(null, run.trace.result) : null;
    if (value !== null) end = filled(WORDS.end, { value });
  }
  // A wrong idea's or the learner's line says what the test expects, or on values given the right answer (report.run.build.line).
  const expects = wrong || run.solution === "yours" ? filled(given ? WORDS.right : WORDS.expects, { value: said(null, run.expected) }) : "";
  const lists = [now, did, next];
  const kept = lists.map((l) => (l === null ? null : [...l]));
  const lost = [0, 0, 0];
  const text = () => head + section(WORDS.now, kept[0], lost[0]) + section(WORDS.did, kept[1], lost[1]) + section(WORDS.next, kept[2], lost[2]) + end + expects;
  for (let s = 0; s < 3; s += 1) {
    while (length(text()) > MOST && kept[s] && kept[s].length) {
      kept[s].pop();
      lost[s] += 1;
    }
  }
  return { solution: run.solution, test: run.test, step: k, last, text: text() };
}
