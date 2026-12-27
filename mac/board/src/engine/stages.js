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
 * it says at any stage (roomForAll), so every stage's words fit. Each state's words are then set in the lines the shared layout
 * has, a block of text by its part and how it is drawn (a name and its note apart). What a state says is read from the figure
 * where the block's text says which words it is. Where it doesn't, that state is laid out alone, which is most of the work.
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
  const known = new Map([...blocks].map(([key, { lines }]) => [key, room.said(lines)]));
  const alone = [...known.values()].every(Boolean) ? null : staged.list.map((r) => layout([r], options));
  staged.list.forEach((_, state) => {
    if (alone?.[state].refuse) return;
    const drawn = alone ? blocksOf(alone[state]) : null;
    for (const [key, { at, part, lines }] of blocks) {
      // A part laid out alone with no words here says nothing at this state.
      const own = known.get(key)?.[state] ?? drawn.get(key)?.lines.join(" ") ?? "";
      const now = own === lines.join(" ") ? lines : (room.set(own, lines) ?? drawn?.get(key)?.lines ?? [own]);
      if (now.length > at.length) lost.push({ state, part, text: now.slice(at.length).join(" ") });
      at.forEach((i, line) => {
        (texts[i] ??= staged.list.map(() => base.items[i].text))[state] = now[line] ?? "";
      });
    }
    for (const [key, { part, lines }] of drawn ?? []) if (!blocks.has(key) && parts.has(part)) lost.push({ state, part, text: lines.join(" ") });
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
 * stage has there. The longest text by its letters may take fewer lines than a shorter one, or narrower ones.
 *
 * said(lines) is what each state says where the layout drew those lines, or null when they don't tell: no wrap made them, or
 * two texts of the figure read alike at their longest and differ at a stage. set(own, lines) is one state's words in the lines
 * a wrap made, wrapped as wide as those were, or null when they don't fit.
 */
function roomForAll(staged, measure) {
  // Each line of text in the figure with its longest values, and the ways the states say it.
  const says = new Map();
  const walk = (wide, now) => {
    if (typeof wide === "string") {
      const each = now.map((n) => String(n ?? "").split("\n"));
      wide.split("\n").forEach((line, i) => {
        const ways = says.get(line) ?? new Map();
        const way = each.map((e) => e[i] ?? "");
        says.set(line, ways.set(way.join("\n"), way));
      });
    } else if (wide && typeof wide === "object") for (const key of Object.keys(wide)) walk(wide[key], now.map((n) => n?.[key]));
  };
  // Its values and its groups hold the same words, and nothing is drawn from there.
  const drawnFrom = ({ data, reveal, say, ...figure }) => figure;
  walk(drawnFrom(staged.wide.figure), staged.list.map((r) => drawnFrom(r.figure)));
  const made = new Map();
  const widest = (options) => (a, b) => (measure.text(b, options).w > measure.text(a, options).w ? b : a);
  const wrap = (text, options) => {
    const all = [...new Set([String(text), ...[...(says.get(String(text))?.values() ?? [])].flat()])].map((t) => measure.wrap(t, options));
    const lines = Array.from({ length: Math.max(...all.map((l) => l.length)) }, (_, i) => all.flatMap((l) => (l[i] === undefined ? [] : [l[i]])).reduce(widest(options)));
    const key = lines.join("\n");
    const before = made.get(key) ?? [];
    if (!before.some((m) => m.text === String(text) && m.options.max === options.max && m.options.size === options.size && m.options.font === options.font)) made.set(key, [...before, { text: String(text), options }]);
    return lines;
  };
  const said = (lines) => {
    const wraps = made.get(lines.join("\n"));
    const from = new Set(wraps ? wraps.map((m) => m.text) : [lines.join(" ")]);
    const ways = new Map([...from].flatMap((text) => [...(says.get(text) ?? [[null, null]])]));
    const [way] = ways.values();
    // Words no wrap made can't be set in another stage's lines, so they tell only where no stage changes them.
    return ways.size === 1 && way && (wraps || way.every((w) => from.has(w))) ? way : null;
  };
  const set = (own, lines) => {
    if (!own) return [];
    const wraps = (made.get(lines.join("\n")) ?? []).map(({ options }) => ({ options, now: measure.wrap(own, options) }));
    const fits = ({ options, now }) => now.length <= lines.length && now.every((line, i) => measure.text(line, options).w <= measure.text(lines[i], options).w);
    return wraps.find(fits)?.now ?? null;
  };
  return { measure: { ...measure, wrap }, said, set };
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
