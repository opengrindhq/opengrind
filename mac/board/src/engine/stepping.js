// A figure of a run laid out over every step and drawn at one (formats/figure.json reveal.whole and
// moves.still). Each step is resolved from the state the trace replays to; the layout then sizes every part for every
// step at once, a box as wide as the widest value any step gives it and a slot for every place a list ever has, so a
// step lays nothing out again. Drawing a step only swaps the words, the tints of fill, the second ring of a tree's node that
// is an end at some steps only, and which parts are there.
//
// The layout's states are given in one order: first the step with the most parts, which holds the structure of a tree
// that grows (the calls so far), then every step from the start. A tree's nodes are known by the object they were made
// from, so each step's nodes are lined up with that first one's before the layout reads them.

import { figure as RULES } from "./formats.js";
import { revealPlan } from "./reveal.js";
import { resolve } from "./resolve.js";
import { statesOf } from "./state.js";
import { pointer, toneWord } from "./layout/row.js";

const DRAWN = new Set(["too-big", "overlap", "clipped"]);

/** The session a run's figure reads: the question's facts with the run's test as the example in view. */
export function runSession(session, run) {
  const facts = session?.facts ?? {};
  return { ...session, facts: { ...facts, example: { id: run.test, args: run.args ?? {}, out: run.expected } } };
}

/** The state a figure of the run is resolved in at step k (state.js, with the run's names). */
export function stateAt(figure, session, play, k, shared) {
  const [base] = statesOf(figure, session);
  return { ...base, test: play.run.test, run: { play, k, written: play.steps[k].state.written, kept: shared } };
}

/**
 * What a node is at every step: the object or the call it was made from (a node of the calls so far is keyed by its place,
 * which moves as the tree grows), else its key.
 */
const ident = (r, p) => (p.kind === "node" ? r.from?.get(p.key)?.obj : null) ?? p.key;

/** The tree list a node part belongs to, or null. */
const treeOf = (p) => (p.kind === "node" ? /^(.*\/tree\/nodes)\/\d+$/.exec(p.path)?.[1] ?? null : null);

/**
 * Each tree of a step's figure with its nodes in the order of the first state's, by what they are; nodes the first lacks
 * dropped. A node is known by its tree and what it is: two trees of a scene drawn from one object (a variable that holds a
 * node of the tree a parameter holds) are two nodes, each lined up in its own tree.
 */
function lined(first, r) {
  const trees = new Map();
  for (const p of first.parts) {
    const list = treeOf(p);
    if (list === null) continue;
    if (!trees.has(list)) trees.set(list, []);
    trees.get(list)[Number(p.path.slice(list.length + 1))] = ident(first, p);
  }
  if (!trees.size) return r;
  const figure = JSON.parse(JSON.stringify(r.figure));
  const known = (state, p) => `${treeOf(p)} ${ident(state, p)}`;
  const keep = new Set(first.parts.filter((p) => treeOf(p) !== null).map((p) => known(first, p)));
  for (const [list, keys] of trees) {
    const own = new Map(r.parts.filter((p) => treeOf(p) === list).map((p) => [ident(r, p), pointer(r.figure, p.path)]));
    const firstNodes = pointer(first.figure, list) ?? [];
    const nodes = keys.map((key, i) => ({ ...(own.get(key) ?? { label: "" }), id: firstNodes[i]?.id ?? `n${i}` }));
    const at = list.split("/").slice(1);
    let holder = figure;
    for (const piece of at.slice(0, -1)) holder = holder[piece];
    holder[at.at(-1)] = nodes;
  }
  // A node of a step the first state lacks has no place in the layout; a node kept answers to the first state's key.
  const firstKey = new Map(first.parts.filter((p) => treeOf(p) !== null).map((p) => [known(first, p), p.key]));
  const parts = r.parts
    .filter((p) => treeOf(p) === null || keep.has(known(r, p)))
    .map((p) => (treeOf(p) !== null ? { ...p, key: firstKey.get(known(r, p)), parent: undefined, hangs: [] } : p));
  return { ...r, figure, parts };
}

/**
 * The last step's figure with the title of each figure whose variable is read from a call that has returned marked final
 * (figure.json steps.view final): the run view keeps its last values, and says they are the last.
 */
function markedFinal(r, play, k) {
  const ended = (t) => typeof t === "string" && play.ended?.(k, t);
  const subs = r.figure.figures ?? [];
  if (!ended(r.figure.title) && !subs.some((f) => ended(f.title))) return r;
  const final = (t) => `${t} ${RULES.steps.view.finalWord}`;
  const figure = { ...r.figure, ...(ended(r.figure.title) ? { title: final(r.figure.title) } : {}) };
  if (subs.length) figure.figures = subs.map((f) => (ended(f.title) ? { ...f, title: final(f.title) } : f));
  // A copy with the parts resolve() keeps off the contract (the step's sentence, what each part was made from) kept too.
  return Object.create(Object.getPrototypeOf(r), { ...Object.getOwnPropertyDescriptors(r), figure: { value: figure, enumerable: true, configurable: true, writable: true } });
}

/**
 * A figure of a run, resolved at every step and laid out over all of them. Returns {refuse} for the first step a rule
 * refuses, or for a layout or a check that refuses the whole; else {figure, steps, laid, drawnAt}. steps[k] is the
 * Resolved at step k. drawnAt(k, shown) gives the Laid drawn at step k with the step's part keys and the item indices of
 * shown that are there at that step.
 */
export function prepareStepped({ figure, session, play, layout, check, room, measure }) {
  const shared = new Map();
  const runSess = runSession(session, play.run);
  const steps = [];
  for (let k = 0; k <= play.last; k += 1) {
    const r = resolve(figure, runSess, stateAt(figure, runSess, play, k, shared));
    if (r.refuse) return { refuse: { ...r.refuse, step: k } };
    steps.push(k === play.last ? markedFinal(r, play, k) : r);
  }
  const most = steps.reduce((best, r, k) => (r.parts.length >= steps[best].parts.length ? k : best), 0);
  const first = steps[most];
  const list = [first, ...steps.map((r) => lined(first, r))];
  // A place the first state lacks is drawn from a later one (a list longer at another step): its part is shown with the
  // first state's first group, so the reveal holds every part the layout draws.
  // A place's key in the layout: the part the layout draws there (row.js statesOf: the first state's, else a later one's
  // that is not absent).
  const byPath = new Map();
  for (const r of list) {
    for (const p of r.parts) {
      const had = byPath.get(p.path);
      if (!had || (had.absent && !p.absent)) byPath.set(p.path, p);
    }
  }
  const plan = revealPlan(first);
  const planned = new Set(plan.flatMap((s) => s.keys));
  const extra = [...new Set([...byPath.values()].map((p) => p.key))].filter((key) => !planned.has(key));
  if (extra.length && plan.length) plan[0] = { ...plan[0], keys: [...plan[0].keys, ...extra] };
  let laid;
  try {
    laid = layout(list, { room, plan, ...(measure ? { measure } : {}) });
  } catch (error) {
    return { refuse: { code: "newer-format", at: "", hint: `this board can't lay out the run: ${error.message}` } };
  }
  if (!laid || laid.refuse) return { refuse: laid?.refuse ?? { code: "too-big", at: "", hint: "the layout gave nothing" } };
  const problems = check(laid, [], room, first) ?? [];
  const drawn = problems.find((p) => DRAWN.has(p.code));
  if (drawn) return { refuse: drawn };

  const hangsOn = new Map(first.parts.filter((p) => treeOf(p) !== null && p.parent !== undefined).map((p) => [p.key, p.parent]));
  const nodeOf = (r, p) => `${treeOf(p)} ${ident(r, p)}`;
  const firstNodes = new Map(first.parts.filter((p) => p.kind === "node").map((p) => [nodeOf(first, p), p.key]));

  function drawnAt(k, shown) {
    const r = steps[k];
    const toStep = new Map();
    const there = new Set();
    for (const p of r.parts) {
      // A node by what it is, any other part by its place, as the layout draws it (row.js statesOf), else by its key. Keyed
      // first, an object met twice (a node held by two lists) took another list's place once the first list emptied.
      const key = p.kind === "node" && firstNodes.has(nodeOf(r, p)) ? firstNodes.get(nodeOf(r, p)) : byPath.get(p.path)?.key ?? (laid.parts[p.key] ? p.key : undefined);
      if (!key || toStep.has(key)) continue;
      toStep.set(key, p);
      if (!p.absent) there.add(key);
    }
    const items = laid.items.map((item, i) => {
      const p = toStep.get(item.part);
      // A part not there at this step keeps its place under a key no part of the step has (a node of the calls so far is
      // keyed by its place, which another node holds at another step).
      const out = { ...item, part: p ? p.key : item.part.startsWith("mark:") ? item.part : `~${item.part}` };
      const words = laid.texts?.[i];
      if (words) out.text = words[k + 1];
      const shape = laid.shapes?.[i];
      if (shape) out.shape = shape[k + 1];
      // A cell's own box takes the tint its step gives it. A place fill dim shows muted until a frame writes it is drawn
      // with muted words and no tint, so the tint of what a step wrote, kept, stands apart from it.
      if (p && p.kind === "cell") {
        const dim = r.from?.get(p.key)?.dim === true;
        if (item.t === "box" && item.role === "box") {
          const tone = dim ? undefined : toneWord(pointer(r.figure, `${p.path}/tone`));
          if (tone) out.fill = tone;
          else delete out.fill;
        } else if (item.t === "text" && item.color === "ink" && dim) out.color = "muted";
      }
      return out;
    });
    const parts = {};
    for (const [key, part] of Object.entries(laid.parts)) parts[toStep.get(key)?.key ?? `~${key}`] = part;
    // A tree's line belongs to the child it leads to, and is drawn only while the parent it leaves is there too.
    const on = [...shown].filter((i) => {
      const item = laid.items[i];
      const key = item?.part;
      if (item?.t === "line" && hangsOn.has(key) && !there.has(hangsOn.get(key))) return false;
      return key === undefined || key.startsWith("mark:") || there.has(key);
    });
    return { laid: { ...laid, items, parts, base: laid.base ?? laid }, shown: on };
  }

  return { figure, steps, laid, drawnAt };
}

/** The refusals that drop the run view's last figure and try again (figure.json steps.view refused). */
const LIMITS = new Set(["too-many", "too-big"]);

/**
 * The run view of a played run (runview.js), prepared over every step, its last figure dropped while it is refused for a
 * limit, down to the parameters' figures (steps.view refused). Returns {prep, about, dropped, shows} or {refuse}.
 */
export function prepareRunView({ view, session, play, layout, check, room, measure }) {
  let list = view.figures;
  const dropped = [];
  let refusal = { code: "unbound-name", at: "data.run", hint: "the run view has nothing to show of this run" };
  while (list.length) {
    const prep = prepareStepped({ figure: view.scene(list), session, play, layout, check, room, measure });
    // shows names what an address can name: a lone figure is the run view itself, under the scene's id (steps.view scene).
    if (!prep.refuse) return { prep, about: list, dropped, shows: list.length > 1 ? list.map((f) => f.figure.id) : [prep.figure.id] };
    refusal = prep.refuse;
    if (!LIMITS.has(refusal.code) || list.every((f) => f.role === "param")) break;
    dropped.unshift(list.at(-1).figure.id);
    list = list.slice(0, -1);
  }
  return { refuse: refusal };
}
