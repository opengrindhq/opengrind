// A stored run played back: a trace replayed to each step of its walk, and what a placeholder of the run
// reads at a step (formats/figure.json steps and placeholders.scopes.run).
//
// The page never records. A stored run comes with its trace and its walk (formats/board.schema.json run); a run the trace call
// brings with no walk is given one by chooseSteps (figure.json steps.choose). This replays the frames step for step with the reference's figure_format.replay, apply_frame and value_at. A value of
// the run reaches the rest of the engine as the engine's own values (values.js): a list or a set as an array, a map as a
// Map in its order, an object as an Obj, each known by its trace id (RUN_IDS), so a part made from it can say which place it
// was made from ($wrote, $read) and a mark can name the part made from an object.

import { CALL_IDS, NONE, Obj, RUN_IDS, SETS, follow, stepsOf } from "./values.js";

/** 'best' -> [null, 'best']; 'o3.next' -> ['o3', 'next']; 'o2[5]' -> ['o2', 5]; 'o5[[0,1]]' -> ['o5', [0, 1]]. */
export function placeParts(place) {
  const m = /^(o[0-9]+)(?:\.(\w+)|\[(.+)\])$/.exec(place);
  if (!m) return [null, place];
  return [m[1], m[2] !== undefined ? m[2] : JSON.parse(m[3])];
}

/** A key as the trace writes it in a place: JSON with no spaces outside a text. */
export const keyText = (key) => JSON.stringify(key);

/** The call whose variable a write to a bare name sets (trace.schema.json enter.shares). */
function owner(stack, name) {
  const top = stack[stack.length - 1];
  if (!top.shares.includes(name)) return top;
  for (let i = stack.length - 2; i >= 0; i -= 1) if (Object.hasOwn(stack[i].names, name) && !stack[i].shares.includes(name)) return stack[i];
  return stack[0];
}

const sameKey = (a, b) => a === b || keyText(a) === keyText(b);

/** One frame, in the order the trace schema gives: enter, new, set, del, exit. Throws when a place is no place. */
export function applyFrame(state, frame) {
  const { stack, heap } = state;
  if (state.leaving) stack.splice(stack.length - state.leaving);
  state.leaving = 0;
  if (frame.enter) {
    const args = Object.fromEntries((frame.enter.args ?? []).map(([name, value]) => [name, value]));
    // by: the caller's variables as they stand when it makes the call ({{.$by}} of a call in {{run.$calls}}).
    const by = stack.length ? { ...stack[stack.length - 1].names } : {};
    state.calls.push({ fn: frame.enter.fn, text: frame.enter.text, args, parent: stack.length ? stack[stack.length - 1].call : null, by });
    stack.push({ fn: frame.enter.fn, names: { ...args }, call: state.calls.length - 1, shares: [...(frame.enter.shares ?? [])] });
  }
  if (!stack.length) throw new Error("a frame runs inside a call, and no call has started");
  for (const [name, made] of Object.entries(frame.new ?? {})) heap[name] = structuredClone(made);
  for (const [place, value] of Object.entries(frame.set ?? {})) {
    const [obj, key] = placeParts(place);
    if (obj === null) owner(stack, key).names[key] = value;
    else if (!heap[obj]) throw new Error(`${place} is a place in an object the trace never made`);
    else if (heap[obj].kind === "object") heap[obj].fields[key] = value;
    else if (heap[obj].kind === "map") {
      const entries = heap[obj].entries;
      const at = entries.findIndex(([k]) => sameKey(k, key));
      if (at >= 0) entries[at] = [entries[at][0], value];
      else entries.push([key, value]);
    } else if (heap[obj].kind === "set") {
      if (!heap[obj].items.some((m) => sameKey(m, key))) heap[obj].items.push(key);
    } else {
      const items = heap[obj].items;
      if (!Number.isInteger(key) || key < 0 || key > items.length) throw new Error(`${place} is no position of its list`);
      items[key] = value;
    }
    state.written.add(place);
  }
  for (const place of frame.del ?? []) {
    const [obj, key] = placeParts(place);
    if (obj === null) delete owner(stack, key).names[key];
    else if (!heap[obj]) throw new Error(`${place} is a place in an object the trace never made`);
    else if (heap[obj].kind === "object") delete heap[obj].fields[key];
    else if (heap[obj].kind === "map") heap[obj].entries = heap[obj].entries.filter(([k]) => !sameKey(k, key));
    else if (heap[obj].kind === "set") heap[obj].items = heap[obj].items.filter((m) => !sameKey(m, key));
    else heap[obj].items.length = Math.min(heap[obj].items.length, key);
  }
  if (Object.hasOwn(frame, "loop")) {
    // A pass of one loop starts, and every loop written after it is no longer in progress.
    const which = frame.of ?? 0;
    const top = stack[stack.length - 1];
    top.loops = Object.fromEntries(Object.entries(top.loops ?? {}).filter(([n]) => Number(n) < which));
    top.loops[which] = frame.loop;
    top.loop = frame.loop;
  }
  if (Object.hasOwn(frame, "exit")) {
    state.calls[stack[stack.length - 1].call].out = frame.exit;
    state.leaving = 1;
  }
}

/** The function the test calls: the first frame's call. */
export const entryOf = (trace) => trace.frames?.[0]?.enter?.fn ?? trace.entry;

/**
 * The state at each step of a run, by figure.json's step rules, for a walk of loop or call (board.schema.json run.walk).
 * Step 0 is the start. Each step is {state, from, to}: the state at its end and the frames it ran, from..to inclusive (the
 * start's to is -1 when no frame comes before the first step). state holds stack, heap, calls, written (every place set so
 * far), wrote and read (the places the step's own frames set and read).
 */
export function replay(trace, walk) {
  const frames = trace.frames ?? [];
  const kind = walk?.steps;
  const fn = walk?.fn ?? null;
  // Where the stack stands at each frame: the call it runs in, whether the run follows that call, and where each call ends.
  const stack = [];
  const runsIn = [];
  const follows = [];
  const endsAt = new Map();
  let leaving = 0;
  frames.forEach((frame, i) => {
    if (leaving) stack.splice(stack.length - leaving);
    leaving = 0;
    if (frame.enter) stack.push([i, frame.enter.fn]);
    runsIn.push(stack.length ? stack[stack.length - 1][0] : null);
    follows.push(stack.length > 0 && (fn ? stack[stack.length - 1][1] === fn : stack.length === 1));
    if (Object.hasOwn(frame, "exit") && stack.length) {
      endsAt.set(stack[stack.length - 1][0], i);
      leaving = 1;
    }
  });
  let starts = [];
  if (kind === "loop") starts = frames.map((f, i) => i).filter((i) => Object.hasOwn(frames[i], "loop") && follows[i] && (walk.loop ?? frames[i].of ?? 0) === (frames[i].of ?? 0));
  else if (kind === "call") starts = frames.map((f, i) => i).filter((i) => frames[i].enter && follows[i]);
  const last = frames.length - 1;
  // A pass of one loop also ends before the next pass of a loop written before it in the same call: the loop round it moving
  // on belongs to the next step, so an inner pass never ends on the outer loop's next row.
  const outer = (at, upto) => {
    if (kind !== "loop" || walk.loop == null) return upto;
    for (let j = at + 1; j <= upto; j += 1) {
      if (Object.hasOwn(frames[j], "loop") && runsIn[j] === runsIn[at] && (frames[j].of ?? 0) < (frames[at].of ?? 0)) return j - 1;
    }
    return upto;
  };
  const ends = new Set(starts.slice(0, -1).map((at, n) => outer(at, Math.min(starts[n + 1] - 1, endsAt.get(runsIn[at]) ?? last))));
  if (starts.length) ends.add(last);
  if (kind === "line") frames.forEach((_, i) => ends.add(i));
  // A walk by line opens on the first frame; one by change opens at its first watched write, so the start shows the state
  // after every frame before it, the call's arguments among them (figure.json steps.start).
  const opens = kind === "loop" || kind === "call" ? (starts.length ? starts[0] : frames.length) : kind === "change" ? -1 : 0;
  const watch = kind === "change" ? walk.watch ?? [] : [];
  const state = { stack: [], heap: {}, calls: [], leaving: 0, written: new Set(), wrote: new Set(), read: new Set() };
  const steps = [];
  let from = 0;
  const keep = (to) => {
    steps.push({ state: structuredClone(state), from, to });
    from = to + 1;
    state.wrote = new Set();
    state.read = new Set();
  };
  frames.forEach((frame, i) => {
    let body = frame;
    if (i === opens) {
      // A loop that opens on the frame that enters the call: the start shows the call's arguments, not an empty board.
      if (kind === "loop" && frame.enter) {
        const { enter, new: made, line } = frame;
        applyFrame(state, { line, enter, ...(made ? { new: made } : {}) });
        body = Object.fromEntries(Object.entries(frame).filter(([k]) => k !== "enter" && k !== "new"));
      }
      keep(i - 1);
    }
    const before = kind === "change" ? reach(state, watch) : null;
    const was = kind === "change" && !steps.length ? structuredClone(state) : null;
    applyFrame(state, body);
    const places = Object.keys(frame.set ?? {});
    for (const place of places) state.wrote.add(place);
    for (const place of frame.read ?? []) state.read.add(place);
    if (kind === "change") {
      // A step ends at each frame that writes a watched variable or a place reached from one (steps.change).
      const inside = new Set([...before, ...reach(state, watch)]);
      if (places.some((p) => watch.includes(p) || inside.has(placeParts(p)[0]))) {
        if (was) {
          steps.push({ state: was, from: 0, to: i - 1 });
          from = i;
          state.wrote = new Set(places);
          state.read = new Set(frame.read ?? []);
        }
        keep(i);
      }
    } else if (ends.has(i) && i >= opens) keep(i);
  });
  if (opens === frames.length || !steps.length) keep(frames.length - 1);
  return steps;
}

/** The ids of every list, map, set and object reached from these variables, in every call. */
function reach(state, names) {
  const seen = new Set();
  const queue = state.stack.flatMap((scope) => names.map((n) => scope.names[n]));
  while (queue.length) {
    const v = queue.pop();
    if (!v || typeof v !== "object" || typeof v.$ !== "string" || !state.heap[v.$] || seen.has(v.$)) continue;
    seen.add(v.$);
    const obj = state.heap[v.$];
    queue.push(...(obj.items ?? []), ...(obj.entries ?? []).map((e) => e[1]), ...Object.values(obj.fields ?? {}));
  }
  return seen;
}

/** For each frame, the function of the call it runs in and that call's number, from 0 in the order calls start. */
export function runsIn(trace) {
  const stack = [];
  const out = [];
  let leaving = 0;
  let n = 0;
  for (const frame of trace.frames ?? []) {
    if (leaving) stack.splice(stack.length - leaving);
    leaving = 0;
    if (frame.enter) stack.push([frame.enter.fn, n++]);
    out.push(stack.length ? stack[stack.length - 1] : [null, null]);
    if (Object.hasOwn(frame, "exit") && stack.length) leaving = 1;
  }
  return out;
}

/** How often each function is entered, in the order each is first entered. */
export function entered(trace) {
  const out = new Map();
  for (const frame of trace.frames ?? []) if (frame.enter) out.set(frame.enter.fn, (out.get(frame.enter.fn) ?? 0) + 1);
  return out;
}

/** How many calls the test makes: the frames that enter with nothing under them (figure.json steps.choose). */
export function bottomCalls(trace) {
  let depth = 0;
  let leaving = 0;
  let n = 0;
  for (const frame of trace.frames ?? []) {
    depth -= leaving;
    leaving = 0;
    if (frame.enter) {
      if (depth === 0) n += 1;
      depth += 1;
    }
    if (Object.hasOwn(frame, "exit") && depth) leaving = 1;
  }
  return n;
}

/** A class's run: its test makes two calls or more, the constructor and the methods it calls. A function's trace holds one. */
export const classRun = (trace) => bottomCalls(trace) >= 2;

/**
 * formats/figure.json steps.choose, step for step with the reference's choose_steps: how a run of a solution is stepped, as a
 * walk ({steps, loop}, {steps} for every loop, or {steps, fn}), or null when the solution is not stepped. teach and most are
 * the room's limits of those names.
 */
export function chooseSteps(trace, { teach, most, least = 2 }) {
  const calls = entered(trace);
  if (!calls.size) return null;
  const candidates = [];
  if (classRun(trace)) {
    // A step for each call the test makes.
    candidates.push({ steps: "call" });
  } else {
    const f = calls.keys().next().value;
    const where = runsIn(trace);
    const frames = trace.frames ?? [];
    const loops = [...new Set(frames.filter((frame, i) => Object.hasOwn(frame, "loop") && where[i][0] === f).map((frame) => frame.of ?? 0))].sort((a, b) => a - b);
    candidates.push(...loops.map((k) => ({ steps: "loop", loop: k })), ...(loops.length ? [{ steps: "loop" }] : []));
    if (calls.get(f) > 1) candidates.push({ steps: "call", fn: f });
    // The function other than F entered most often, the one entered first on a tie.
    let other = null;
    for (const [g, n] of calls) if (g !== f && (!other || n > other[1])) other = [g, n];
    if (other && other[1] >= 2) candidates.push({ steps: "call", fn: other[0] });
  }
  const counted = candidates.map((walk) => [walk, replay(trace, walk).length - 1]);
  const first = counted.find(([, n]) => n >= 2 && n <= teach);
  if (first) return first[0];
  let best = null;
  for (const [walk, n] of counted) if (n > teach && n <= most && (!best || n < best[1])) best = [walk, n];
  if (best) return best[0];
  // The learner's own code (steps.yours) may be stepped through a single pass.
  const single = counted.find(([, n]) => n >= least && n < 2);
  return single ? single[0] : null;
}

/** The value {{run.$steps}} stands for until it is read at a step. */
const STEPS = Symbol("steps");

/** The calls on the stack a run follows (figure.json steps.follows). */
const followed = (state, fn) => state.stack.filter((scope, i) => (fn ? scope.fn === fn : i === 0));

/** The calls of the followed function so far, in the order made (its own index in state.calls with each). */
const mine = (state, fn) => state.calls.map((call, i) => [call, i]).filter(([call]) => (fn ? call.fn === fn : call.parent === null));

/** A variable in the innermost call that has it; undefined when none has. */
export function nameAt(state, name) {
  for (let i = state.stack.length - 1; i >= 0; i -= 1) if (Object.hasOwn(state.stack[i].names, name)) return state.stack[i].names[name];
  return undefined;
}

/**
 * A path of names from a variable through objects' fields (self.root, self.low.items), read raw in one state: the variable in
 * the innermost call that has it, then each field; undefined when any step has no value.
 */
export function rawPath(state, path) {
  let value = nameAt(state, path[0]);
  for (const step of path.slice(1)) {
    const obj = value !== null && typeof value === "object" && typeof value.$ === "string" ? state.heap[value.$] : null;
    if (!obj || obj.kind !== "object" || !Object.hasOwn(obj.fields ?? {}, step)) return undefined;
    value = obj.fields[step];
  }
  return value;
}

/**
 * A raw value of the trace as an engine value, read in one state. cache keeps one engine value per trace object for the
 * state, so an object reached twice is one value and a ring of objects ends.
 */
export function engineValue(state, value, cache) {
  if (value === null || typeof value !== "object") return value;
  if (Array.isArray(value)) return value.map((v) => engineValue(state, v, cache));
  const id = value.$;
  if (id === "inf") return Infinity;
  if (id === "-inf") return -Infinity;
  if (typeof id !== "string") return Object.fromEntries(Object.entries(value).map(([k, v]) => [k, engineValue(state, v, cache)]));
  if (cache.has(id)) return cache.get(id);
  const obj = state.heap[id];
  if (!obj) return NONE;
  let out;
  if (obj.kind === "list" || obj.kind === "set") {
    out = [];
    cache.set(id, out);
    for (const item of obj.items) out.push(engineValue(state, item, cache));
    if (obj.kind === "set") SETS.add(out);
  } else if (obj.kind === "map") {
    out = new Map();
    cache.set(id, out);
    for (const [k, v] of obj.entries) out.set(engineValue(state, k, cache), engineValue(state, v, cache));
  } else {
    out = new Obj(obj.type ?? "object", {}, null);
    cache.set(id, out);
    for (const [k, v] of Object.entries(obj.fields ?? {})) out.places[k] = engineValue(state, v, cache);
  }
  RUN_IDS.set(out, id);
  return out;
}

/** {{run.$calls}}: the calls of the followed function so far, each under the nearest such call that made it. */
function callsTree(state, fn, cache) {
  const own = mine(state, fn);
  const nodes = new Map();
  for (const [call, i] of own) {
    const node = new Map();
    for (const [name, v] of Object.entries(call.args)) node.set(name, engineValue(state, v, cache));
    node.set("$call", call.text);
    if (Object.hasOwn(call, "out")) node.set("$out", engineValue(state, call.out, cache));
    node.set("$kids", []);
    node.set("$by", new Map(Object.entries(call.by ?? {}).map(([name, v]) => [name, engineValue(state, v, cache)])));
    CALL_IDS.set(node, i);
    nodes.set(i, node);
  }
  const roots = [];
  for (const [call, i] of own) {
    let up = call.parent;
    while (up !== null && !nodes.has(up)) up = state.calls[up].parent;
    (up !== null ? nodes.get(up).get("$kids") : roots).push(nodes.get(i));
  }
  return roots;
}

/**
 * A run held by the page and played back: its steps, laid out once, and the reads of a placeholder at a step. run is a
 * stored run (board.schema.json run).
 */
export function playRun(run) {
  const steps = replay(run.trace, run.walk);
  const caches = steps.map(() => new Map());
  const calls = steps.map(() => null);
  const fn = run.walk?.fn ?? null;
  const items = new Map();

  /** A step of {{run.$steps}}: every variable as it stood at the end of step j, the innermost call's over the others. */
  function stepItem(j) {
    if (!items.has(j)) {
      const state = steps[j].state;
      const item = new Map();
      for (const scope of state.stack) for (const [n, v] of Object.entries(scope.names)) item.set(n, engineValue(state, v, caches[j]));
      items.set(j, item);
    }
    return items.get(j);
  }

  /** The raw value of one run name at step k (a recorder name included), or undefined when it has none. */
  function raw(k, name, rest) {
    const state = steps[k].state;
    if (name === "$step") return [k, rest];
    // {{run.$steps}}: an item for each step so far, whose {{.name}} is what that variable held at the end of that step.
    if (name === "$steps") return [STEPS, rest];
    if (name === "$loop") {
      const scope = followed(state, fn).at(-1);
      if (!scope) return [undefined, rest];
      if (rest[0] && /^\[\d+\]$/.test(rest[0])) return [scope.loops?.[Number(rest[0].slice(1, -1))], rest.slice(1)];
      return [scope.loop, rest];
    }
    if (name === "$call" || name === "$out") {
      const last = mine(state, fn).at(-1)?.[0];
      if (!last) return [undefined, rest];
      return [name === "$call" ? last.text : last.out, rest];
    }
    const value = nameAt(state, name);
    return [value === undefined ? ended(k, name) : value, rest];
  }

  /**
   * At the run's last step, a variable whose call has returned reads what it held when it last had a value, so the run view
   * keeps each figure's last values at the end (figure.json steps.view final); undefined otherwise.
   */
  function ended(k, name) {
    if (k !== steps.length - 1) return undefined;
    for (let j = k - 1; j >= 0; j -= 1) {
      const v = nameAt(steps[j].state, name);
      if (v !== undefined) return v;
    }
    return undefined;
  }

  return {
    run,
    steps,
    last: steps.length - 1,
    fn,
    /** A run name's value at step k as an engine value, its path followed; NONE when it has none there. */
    read(k, steps_, ctx = {}) {
      if (k < 0 || k >= steps.length) return NONE;
      const [name, ...more] = steps_;
      if (name === "$calls") {
        calls[k] ??= callsTree(steps[k].state, fn, caches[k]);
        return follow(calls[k], more, ctx);
      }
      const [value, rest] = raw(k, name, more);
      if (value === undefined) return NONE;
      if (value === STEPS) return follow(Array.from({ length: k }, (_, i) => stepItem(i + 1)), rest, ctx);
      return follow(engineValue(steps[k].state, value, caches[k]), rest, ctx);
    },
    /** The engine value of a raw trace value at step k. */
    value(k, value) {
      return engineValue(steps[k].state, value, caches[k]);
    },
    /** Whether a variable is read at step k from a call that has returned (ended). */
    ended(k, name) {
      return nameAt(steps[k].state, name) === undefined && ended(k, name) !== undefined;
    },
    /** The node of the calls tree for the call in progress at step k ({{run.$call}}'s node), or null. */
    callInProgress(k) {
      const last = mine(steps[k].state, fn).at(-1);
      return last ? last[1] : null;
    },
  };
}

/** A placeholder's path that reads the run: run.name... or was.name...; [scope, steps after the scope]. */
export function runPath(ref) {
  const steps = stepsOf(ref);
  return [steps[0], steps.slice(1)];
}
