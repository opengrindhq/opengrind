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
 * only the first state's (a network) is laid out with each changed name at its longest, so every stage's words fit, and each
 * state's words are read from that state laid out alone: a text by its part and its place among that part's texts.
 */
export function laidStaged(staged, layout, options) {
  const laid = layout(staged.list, options);
  if (laid.refuse || staged.list.length < 2 || laid.texts || !staged.wide) return laid;
  const base = layout([staged.wide], options);
  if (base.refuse) return laid;
  const keyed = (items) => {
    const seen = new Map();
    return items.map((item) => {
      if (item.t !== "text") return null;
      const n = seen.get(item.part) ?? 0;
      seen.set(item.part, n + 1);
      return `${item.part}#${n}`;
    });
  };
  const baseKeys = keyed(base.items);
  const words = staged.list.map((r) => {
    const alone = layout([r], options);
    if (alone.refuse) return new Map();
    const keys = keyed(alone.items);
    const out = new Map(alone.items.flatMap((item, i) => (keys[i] ? [[keys[i], item.text]] : [])));
    out.parts = new Set(alone.items.filter((item) => item.t === "text").map((item) => item.part));
    return out;
  });
  const texts = {};
  base.items.forEach((item, i) => {
    if (!baseKeys[i]) return;
    // A part whose words wrap to fewer lines at a state leaves its other lines empty there.
    const each = words.map((w) => w.get(baseKeys[i]) ?? (w.parts?.has(item.part) ? "" : item.text));
    if (each.some((w) => w !== item.text)) texts[i] = each;
  });
  // The geometry is the widest state's; until a stage changes them, its words are the first state's.
  const items = base.items.map((item, i) => (texts[i] ? { ...item, text: texts[i][0] } : item));
  return { ...base, items, ...(Object.keys(texts).length ? { texts } : {}) };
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
