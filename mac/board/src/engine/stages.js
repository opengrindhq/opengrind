// A figure shown a stage at a time (formats/figure.json reveal.drop and reveal.given): the parts that leave at a group, and
// the values a group changes. The board and the reading page both read a figure's stages from here, so a step on the board
// and a stage on the page show the same thing.
//
// A group's given changes values under data.given from that group on. Each distinct set of values is one state, resolved on
// its own and laid out with the others (layout/index.js sizes every part for every state, as for a run), so a stage changes
// words and nothing moves. A group's drop takes parts away from that group on, with everything that hangs on them; their
// space stays.

import { addressed } from "./address.js";
import { derived } from "./derive.js";
import { measure as shippedMeasure } from "./layout/measure.js";
import { resolve } from "./resolve.js";
import { statesOf } from "./state.js";

/** The written groups of a figure or a scene, as the writer wrote them (with drop and given). */
function written(figure) {
  return Array.isArray(figure?.figures) ? figure.figures.flatMap((f) => f.reveal ?? []) : figure?.reveal ?? [];
}

/** Whether a figure changes values or takes parts away between stages. */
export function isStaged(figure) {
  return written(figure).some((g) => g.drop?.length || (g.given && Object.keys(g.given).length));
}

/**
 * The figure resolved in each of its states. Returns {refuse} or {list, stateOf, leaves}: list holds one Resolved per state,
 * the first the figure before any group's given; stateOf[g] is the state group g is shown in; leaves maps a part's key to the
 * group it leaves at. A figure that changes nothing has one state and no leaves.
 */
export function stagedResolve(figure, session, resolveFn = resolve) {
  const [base] = statesOf(figure, session);
  const first = resolveFn(figure, session, base);
  if (first.refuse) return first;
  const groups = first.groups;
  const byId = new Map();
  for (const g of written(figure)) if (!byId.has(g.id)) byId.set(g.id, g);
  const list = [first];
  const stateOf = [];
  let values = {};
  // The longest value each changed name takes at any stage, for a layout that sizes by one state's words (laidStaged).
  const widest = {};
  const keep = (change) => {
    for (const [name, value] of Object.entries(change)) if (!(name in widest) || String(value).length > String(widest[name]).length) widest[name] = value;
  };
  for (const group of groups) {
    const change = byId.get(group.id)?.given;
    if (change && Object.keys(change).length) {
      for (const name of Object.keys(change)) if (!(name in widest)) keep({ [name]: figure.data?.given?.[name] ?? "" });
      keep(change);
      values = { ...values, ...change };
      const data = { ...(figure.data ?? {}), given: { ...(figure.data?.given ?? {}), ...values } };
      const state = { ...base, given: { ...data.given, ...derived(data) } };
      const r = resolveFn(figure, session, state);
      if (r.refuse) return { refuse: { ...r.refuse, hint: `at ${group.id}: ${r.refuse.hint ?? r.refuse.code}` } };
      list.push(r);
    }
    stateOf.push(list.length - 1);
  }
  const leaves = leavesOf(first, byId);
  if (leaves.refuse) return leaves;
  let wide = null;
  if (list.length > 1) {
    const data = { ...(figure.data ?? {}), given: { ...(figure.data?.given ?? {}), ...widest } };
    wide = resolveFn(figure, session, { ...base, given: { ...data.given, ...derived(data) } });
    if (wide.refuse) wide = null;
  }
  return { list, stateOf, leaves, wide };
}

/**
 * The staged figure laid out. A layout that keeps every state's words (laid.texts) takes all the states at once. One that keeps
 * only the first state's (a network) is laid out with each changed name at its longest and every changed text measured as all
 * it says at any stage (roomForAll), so every stage's words fit. What each state says is read from that state laid out alone,
 * a block of text by its part and how it is drawn (a name and its note apart), and set in the lines the shared layout has.
 * Words a stage has no line for are listed in laid.lost, [{state, part, text}], for the page builder to refuse.
 */
export function laidStaged(staged, layout, options = {}) {
  const { measure = shippedMeasure } = options;
  const laid = layout(staged.list, options);
  if (laid.refuse || staged.list.length < 2 || laid.texts || !staged.wide) return laid;
  const room = roomForAll(staged, measure);
  const base = layout([staged.wide], { ...options, measure: room.measure });
  if (base.refuse) return laid;
  const blocks = blocksOf(base);
  const parts = new Set([...blocks.values()].map((b) => b.part));
  const texts = {};
  const lost = [];
  staged.list.forEach((r, state) => {
    const alone = layout([r], options);
    if (alone.refuse) return;
    const said = blocksOf(alone);
    for (const [key, { at, part, lines }] of blocks) {
      // A part laid out alone with no words here says nothing at this state.
      const own = said.get(key)?.lines ?? [];
      const now = own.join(" ") === lines.join(" ") ? lines : room.set(own, lines);
      if (now.length > at.length) lost.push({ state, part, text: now.slice(at.length).join(" ") });
      at.forEach((i, line) => {
        (texts[i] ??= staged.list.map(() => base.items[i].text))[state] = now[line] ?? "";
      });
    }
    for (const [key, { part, lines }] of said) if (!blocks.has(key) && parts.has(part)) lost.push({ state, part, text: lines.join(" ") });
  });
  for (const i of Object.keys(texts)) if (texts[i].every((w) => w === base.items[i].text)) delete texts[i];
  // The geometry is the widest state's; until a stage changes them, its words are the first state's.
  const items = base.items.map((item, i) => (texts[i] ? { ...item, text: texts[i][0] } : item));
  return { ...base, items, ...(Object.keys(texts).length ? { texts } : {}), ...(lost.length ? { lost } : {}) };
}

/** A layout's texts as blocks: a part's words drawn alike, {part, at: the items, lines: their words}, by key. */
function blocksOf(laid) {
  const blocks = new Map();
  laid.items.forEach((item, i) => {
    if (item.t !== "text") return;
    const key = `${item.part} ${item.font} ${item.color}`;
    const block = blocks.get(key) ?? { part: item.part, at: [], lines: [] };
    block.at.push(i);
    block.lines.push(item.text);
    blocks.set(key, block);
  });
  return blocks;
}

/**
 * A measurer that wraps a changed text as all its stages at once: as many lines as the stage with the most, each the widest any
 * stage has there. The longest text by its letters may take fewer lines than a shorter one, or narrower ones. set gives one
 * stage's words in the lines such a wrap made: wrapped as wide as those were.
 */
function roomForAll(staged, measure) {
  const says = new Map();
  const walk = (wide, now) => {
    if (typeof wide === "string" && typeof now === "string" && wide !== now) {
      const [a, b] = [wide.split("\n"), now.split("\n")];
      a.forEach((line, i) => b[i] !== undefined && b[i] !== line && says.set(line, (says.get(line) ?? new Set()).add(b[i])));
    } else if (wide && now && typeof wide === "object" && typeof now === "object") for (const key of Object.keys(wide)) walk(wide[key], now[key]);
  };
  for (const r of staged.list) walk(staged.wide.figure, r.figure);
  const made = new Map();
  const wrap = (text, options) => {
    const all = [text, ...(says.get(String(text)) ?? [])].map((t) => measure.wrap(t, options));
    const widest = (a, b) => (measure.text(b, options).w > measure.text(a, options).w ? b : a);
    const lines = Array.from({ length: Math.max(...all.map((l) => l.length)) }, (_, i) => all.flatMap((l) => (l[i] === undefined ? [] : [l[i]])).reduce(widest));
    const key = lines.join("\n");
    made.set(key, [...(made.get(key) ?? []), options]);
    return lines;
  };
  const set = (own, lines) => {
    if (!own.length) return own;
    const fits = (made.get(lines.join("\n")) ?? [])
      .map((options) => ({ options, now: measure.wrap(own.join(" "), options) }))
      .find(({ options, now }) => now.length <= lines.length && now.every((line, i) => measure.text(line, options).w <= measure.text(lines[i], options).w));
    return fits?.now ?? own;
  };
  return { measure: { ...measure, wrap }, set };
}

/** The group each part leaves at, by key: its own group's drop, or the earliest of what it hangs on. */
function leavesOf(resolved, byId) {
  const index = new Map(resolved.groups.map((g, i) => [g.id, i]));
  const leaves = new Map();
  for (const [id, def] of byId) {
    const g = index.get(id);
    for (const address of def.drop ?? []) {
      const keys = addressed(resolved, address);
      if (keys.refuse) return { refuse: { ...keys.refuse, at: `reveal.${id}.drop` } };
      for (const key of keys) {
        const part = resolved.parts.find((p) => p.key === key);
        if (part && part.group >= g) return { refuse: { code: "bad-target", at: `reveal.${id}.drop`, hint: `${address} is not shown before ${id}, so it can't leave there` } };
        leaves.set(key, Math.min(leaves.get(key) ?? Infinity, g));
      }
    }
  }
  if (!leaves.size) return leaves;
  // What hangs on a part that leaves goes with it: a line with either end, a cell with its strip, a child with its parent.
  for (let changed = true; changed; ) {
    changed = false;
    for (const p of resolved.parts) {
      let at = leaves.get(p.key) ?? Infinity;
      for (const k of [...p.hangs, ...(p.parent ? [p.parent] : [])]) at = Math.min(at, leaves.get(k) ?? Infinity);
      if (at < (leaves.get(p.key) ?? Infinity)) {
        leaves.set(p.key, at);
        changed = true;
      }
    }
  }
  return leaves;
}

/** The keys gone by group g. */
export function goneAt(leaves, g) {
  const out = new Set();
  for (const [key, at] of leaves ?? []) if (at <= g) out.add(key);
  return out;
}

/** The Laid with each text's words at state s (the layout keeps a text's words for every state in laid.texts). */
export function wordsAt(laid, s) {
  if (!laid.texts || s === 0) return laid;
  const items = laid.items.map((item, i) => {
    const words = laid.texts[i];
    return words && words[s] !== undefined && words[s] !== item.text ? { ...item, text: words[s] } : item;
  });
  return { ...laid, items, base: laid.base ?? laid };
}
