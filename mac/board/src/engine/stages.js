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
  for (const group of groups) {
    const change = byId.get(group.id)?.given;
    if (change && Object.keys(change).length) {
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
  return { list, stateOf, leaves };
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
