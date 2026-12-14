// The system look: a network of style system drawn as a hand-drawn architecture sketch.
//
// Each kind has one silhouette, built from Excalidraw's own elements: a client is a laptop with a phone in front, an
// edge a pointed hexagon, a service a very round box, a worker three stacked cards, a database a cylinder, storage a
// bucket, a cache and a search box tight-cornered with a bolt or a magnifier, a queue a pipe stretched over its
// consumers, an external system a cloud. Four muted tints say the tier; outlines and words are dark ink, in Excalifont.
//
// The places follow one plan, read left to right: clients, then the entry, then each service a column after what calls
// it, a store in the column after its callers. Writers' rows stand over readers'; a leaf one service calls may tuck
// beside it; a queue may fold under its feeder, a loop turn back, a row too long turn back under itself (the plans).
// Columns are ordered to cross as few lines as the search finds. Lines run straight or with one or two elbows, at the
// least cost in crossings, bends and length, and carry their words on a patch of paper on or beside a run.
//
// A node's lane (write or read) and its note (the short grey line under its name) come from the figure; without a lane
// it is worked out from its lines (laneOf). A network this plan doesn't draw (groups, pictures, compartments, loops,
// counts, values) is laid out by the layered layout as before.

import { lay as layLayered } from "./layered.js";
import { readNetwork, segmentsOf, straighten } from "./network.js";
import { frame } from "./frame.js";
import { limitOf } from "./row.js";
import { check } from "./check.js";

const STORES = new Set(["database", "storage", "cache", "search"]);

/** What a node is in the plan: entry (client, edge), store, queue, external or caller (any other kind). */
export function roleOf(kind) {
  if (kind === "client" || kind === "edge") return "entry";
  if (STORES.has(kind)) return "store";
  if (kind === "queue") return "queue";
  if (kind === "external") return "external";
  return "caller";
}

/** The tint of a kind's tier. */
const TIER = { entry: "entry", external: "entry", store: "data", queue: "stream", caller: "compute" };

const READS = /\b(read|reads|get|gets|fetch|fetches|load|loads|lookup|look up|looks up|query|queries|search|searches|find|finds|list|lists|scan|scans|serve|serves|check|checks|match|matches|pull|pulls|download|downloads|poll|polls|watch|watches)\b/i;
const WRITES = /\b(write|writes|save|saves|store|stores|put|puts|insert|inserts|append|appends|add|adds|update|updates|upsert|upserts|delete|deletes|record|records|log|logs|publish|publishes|emit|emits|enqueue|enqueues|send|sends|push|pushes|index|indexes|increment|increments|set|sets|create|creates|upload|uploads|commit|commits|persist|persists|claim|claims)\b/i;

/**
 * Whether the system look draws this network: no groups, pictures, loops, counts or values. A node's compartments are its
 * insides: the closed box leaves them out, and a lesson's map opens the box in place by writing them under its note.
 */
export function drawsBand(model) {
  if (model.groups.some((g) => !g.absent && g.members.length)) return false;
  if (model.nodes.some((n) => n.node.picture || n.node.value !== undefined)) return false;
  if (model.edges.some((e) => e.edge.many || (e.from !== undefined && e.from === e.to))) return false;
  return model.nodes.some((n) => !n.absent);
}

/**
 * Each caller's lane, write or read: its own lane when it has one; else write when it takes from a queue, is a worker,
 * or one of its lines to a store or a queue writes (async, to a queue, or a writing word); read when it only reads
 * (a reading word, or every line to a store named and none writing) or when only readers call it; else write.
 */
export function laneOf(model, roles, edges) {
  const lane = new Map();
  const callers = model.nodes.filter((n) => roles[n.i] === "caller" || roles[n.i] === "external").map((n) => n.i);
  const label = (e) => e.edge.label ?? "";
  for (const v of callers) {
    const own = model.nodes[v].node.lane;
    if (own === "write" || own === "read") {
      lane.set(v, own);
      continue;
    }
    if (roles[v] === "external") continue;
    const kind = model.nodes[v].node.kind;
    const outs = edges.filter((e) => e.from === v && (roles[e.to] === "store" || roles[e.to] === "queue"));
    const ins = edges.filter((e) => e.to === v);
    if (kind === "worker" || ins.some((e) => roles[e.from] === "queue")) lane.set(v, "write");
    else if (outs.some((e) => e.edge.async || roles[e.to] === "queue" || WRITES.test(label(e)))) lane.set(v, "write");
    else if (outs.some((e) => READS.test(label(e))) || (outs.length && ins.some((e) => READS.test(label(e)) && !WRITES.test(label(e))))) lane.set(v, "read");
    else if (outs.length && outs.every((e) => label(e) !== "")) lane.set(v, "read");
  }
  // A caller with no say of its own is a reader when every caller that calls it reads.
  for (let pass = 0, changed = true; changed && pass < callers.length; pass += 1) {
    changed = false;
    for (const v of callers) {
      if (lane.has(v) || roles[v] === "external") continue;
      const from = edges.filter((e) => e.to === v && roles[e.from] === "caller").map((e) => e.from);
      if (from.length && from.every((u) => lane.get(u) === "read")) {
        lane.set(v, "read");
        changed = true;
      }
    }
  }
  for (const v of callers) if (!lane.has(v) && roles[v] !== "external") lane.set(v, "write");
  return lane;
}

// ---------------------------------------------------------------------------------------------------------------------
// Shapes

/** Text of the system look: its lines and their sizes, in Excalifont. */
function textBlock(ctx, text, size, max) {
  if (!text) return { lines: [], w: 0, h: 0 };
  const lines = ctx.measure.wrap(text, { font: "sketch", size, max }).map((t) => ({ text: t, ...ctx.measure.text(t, { font: "sketch", size }) }));
  return { lines, w: Math.max(0, ...lines.map((l) => l.w)), h: lines.reduce((s, l) => s + l.h, 0) };
}

/** A name on two lines, split where the longer line is shortest; one word stays one line. */
function twoLines(ctx, text, size) {
  const words = String(text).split(" ").filter((w) => w !== "");
  const one = (t) => ({ text: t, ...ctx.measure.text(t, { font: "sketch", size }) });
  if (words.length < 2) return { lines: [one(String(text))], w: one(String(text)).w, h: one(String(text)).h };
  let best = null;
  for (let k = 1; k < words.length; k += 1) {
    const a = one(words.slice(0, k).join(" "));
    const b = one(words.slice(k).join(" "));
    const w = Math.max(a.w, b.w);
    if (!best || w < best.w) best = { lines: [a, b], w, h: a.h + b.h };
  }
  return best;
}

/**
 * The name and note of a node as one block: the name in ink, the note in grey under it. max is how wide a name may be
 * before it wraps.
 */
function nameBlock(n, ctx, max, { split = false } = {}) {
  const Y = ctx.style.system;
  const label = n.node.label ?? n.node.id;
  const name = split ? twoLines(ctx, label, Y.sizes.name) : textBlock(ctx, label, Y.sizes.name, max);
  // A note of several lines (an opened box's insides under its job) wraps each line on its own.
  const parts = n.node.note ? String(n.node.note).split("\n").map((t) => textBlock(ctx, t, Y.sizes.note, Math.max(max, Y.wrap.note))) : [];
  const note = parts.length ? { lines: parts.flatMap((p) => p.lines), w: Math.max(...parts.map((p) => p.w)), h: parts.reduce((h, p) => h + p.h, 0) } : { lines: [], w: 0, h: 0 };
  const gap = note.lines.length ? Y.gap.note : 0;
  return { name, note, w: Math.max(name.w, note.w), h: name.h + gap + note.h, gap };
}

/** Draws a block's lines centred on cx, from top. */
function drawBlock(f, key, block, cx, top, within) {
  let y = top;
  for (const l of block.name.lines) {
    f.text(key, { x: cx - l.w / 2, y, text: l.text, size: block.nameSize, font: "sketch", color: "pen", align: "center", role: "words", ...(within !== undefined ? { within } : {}) });
    y += l.h;
  }
  y += block.gap;
  for (const l of block.note.lines) {
    f.text(key, { x: cx - l.w / 2, y, text: l.text, size: block.noteSize, font: "sketch", color: "grey", align: "center", role: "words", ...(within !== undefined ? { within } : {}) });
    y += l.h;
  }
}

/**
 * A node's shape in the system look: {w, h} of all it draws; body, the box its laser and marks take; sides, where lines
 * meet it ({top: [y, lo, hi], bottom, left: [x, lo, hi], right}, a side's line and the stretch of it lines may use);
 * meet(side, at) for a slanted side, the point a line at `at` meets; solids, the rects lines and words keep clear of;
 * draw(f, x, y). All relative to the footprint's top left. opts.width stretches a queue; opts.max wraps names.
 */
export function shapeOf(n, ctx, opts = {}) {
  const Y = ctx.style.system;
  const kind = n.node.kind ?? "";
  const role = roleOf(kind);
  const fill = n.node.tone ?? TIER[role];
  const [padX, padY] = Y.pad;
  const inset = Y.gap.inset;
  const max = opts.max ?? Y.wrap.name;
  const block = nameBlock(n, ctx, max, { split: kind === "edge" });
  block.nameSize = Y.sizes.name;
  block.noteSize = Y.sizes.note;
  const key = n.key;
  const sk = { sketch: true, stroke: "pen" };
  const absent = n.absent;
  const rect = (w, h) => ({ top: [0, inset, w - inset], bottom: [h, inset, w - inset], left: [0, inset * 0.6, h - inset * 0.6], right: [w, inset * 0.6, h - inset * 0.6] });
  const plain = (w, h, draw) => ({ w, h, body: [0, 0, w, h], sides: rect(w, h), solids: [[0, 0, w, h]], draw });
  const placeOnly = (shape) => ({
    ...shape,
    draw(f, x, y) {
      const [bx, by, bw, bh] = shape.body;
      f.place(key, { box: [x + bx, y + by, bw, bh] });
    },
  });
  let shape;

  if (kind === "client") {
    const [iw, ih] = Y.client;
    const w = Math.max(iw, block.w);
    const ox = (w - iw) / 2;
    const top = ih + Y.gap.note + 2;
    const h = top + block.h;
    shape = {
      w,
      h,
      body: [ox, 0, iw, ih],
      sides: { top: [0, ox + 16, ox + iw - 30], bottom: [h, ox + 12, ox + iw - 12], left: [ox + 10, 6, ih - 18], right: [ox + iw, 20, ih - 6] },
      solids: [[ox, 0, iw, ih], [(w - block.w) / 2, top, block.w, block.h]],
      draw(f, x, y) {
        const X = x + ox;
        f.box(key, { x: X + 10, y, w: 62, h: 41, shape: "round", radius: 5, fill: n.node.tone ?? "entry", ...sk });
        f.line(key, { pts: [[X + 5, y + 41], [X + 77, y + 41], [X + 84, y + 49], [X, y + 49], [X + 5, y + 41]], fill: "entry-deep", ...sk });
        f.box(key, { x: X + 57, y: y + 14, w: 25, h: 40, shape: "round", radius: 5, fill: "paper", ...sk });
        f.line(key, { pts: [[X + 65, y + 19], [X + 74, y + 19]], ...sk });
        drawBlock(f, key, block, x + w / 2, y + top);
        f.place(key, { box: [X, y, iw, ih] });
      },
    };
  } else if (kind === "edge") {
    const [mw, mh] = Y.min.edge;
    const h = Math.max(mh, block.h + 2 * padY);
    const cut = Math.min(Y.cut, h / 3);
    const w = Math.max(mw, block.w + 2 * cut + 2 * Y.gap.label);
    const slant = (side) => (at) => {
      const d = (Math.abs(at - h / 2) / (h / 2)) * cut;
      return side === "left" ? [d, at] : [w - d, at];
    };
    shape = {
      w,
      h,
      body: [0, 0, w, h],
      sides: { top: [0, cut + 4, w - cut - 4], bottom: [h, cut + 4, w - cut - 4], left: [0, h * 0.25, h * 0.75], right: [w, h * 0.25, h * 0.75] },
      meet: { left: slant("left"), right: slant("right") },
      solids: [[0, 0, w, h]],
      draw(f, x, y) {
        f.line(key, { pts: [[x + cut, y], [x + w - cut, y], [x + w, y + h / 2], [x + w - cut, y + h], [x + cut, y + h], [x, y + h / 2], [x + cut, y]], fill, ...sk });
        drawBlock(f, key, block, x + w / 2, y + (h - block.h) / 2);
        f.place(key, { box: [x, y, w, h] });
      },
    };
  } else if (kind === "database") {
    const ry = Y.ry;
    const w = Math.max(Y.min.store[0], block.w + 2 * padX * 0.75);
    const h = Math.max(Y.min.store[1], block.h + 4 * ry + 8);
    shape = {
      w,
      h,
      body: [0, 0, w, h],
      sides: { top: [0, inset, w - inset], bottom: [h, inset, w - inset], left: [0, 2 * ry, h - 2 * ry], right: [w, 2 * ry, h - 2 * ry] },
      solids: [[0, 0, w, h]],
      draw(f, x, y) {
        f.box(key, { x, y: y + h - 2 * ry, w, h: 2 * ry, shape: "ellipse", fill, ...sk });
        const body = f.box(key, { x, y: y + ry, w, h: h - 2 * ry, shape: "rect", fill, stroke: "none" });
        f.line(key, { pts: [[x, y + ry], [x, y + h - ry]], ...sk });
        f.line(key, { pts: [[x + w, y + ry], [x + w, y + h - ry]], ...sk });
        f.box(key, { x, y, w, h: 2 * ry, shape: "ellipse", fill: n.node.tone ?? "data-lit", ...sk });
        drawBlock(f, key, block, x + w / 2, y + (h - block.h) / 2 + ry / 2, body);
        f.place(key, { box: [x, y, w, h] });
      },
    };
  } else if (kind === "storage") {
    const [ry, slope] = Y.bucket;
    const w = Math.max(Y.min.store[0], block.w + 2 * slope + 2 * Y.gap.label + 4);
    const h = Math.max(Y.min.store[1] - 6, block.h + 2 * ry + 2 * padY);
    const side = (s) => (at) => {
      const d = (Math.max(0, at - ry) / (h - ry)) * slope;
      return s === "left" ? [d, at] : [w - d, at];
    };
    shape = {
      w,
      h,
      body: [0, 0, w, h],
      sides: { top: [0, inset, w - inset], bottom: [h, slope + inset * 0.6, w - slope - inset * 0.6], left: [0, 2 * ry + 2, h - inset], right: [w, 2 * ry + 2, h - inset] },
      meet: { left: side("left"), right: side("right") },
      solids: [[0, 0, w, h]],
      draw(f, x, y) {
        f.line(key, { pts: [[x, y + ry], [x + w, y + ry], [x + w - slope, y + h], [x + slope, y + h], [x, y + ry]], fill, ...sk });
        f.box(key, { x, y, w, h: 2 * ry, shape: "ellipse", fill: "data-deep", ...sk });
        drawBlock(f, key, block, x + w / 2, y + 2 * ry + (h - 2 * ry - block.h) / 2);
        f.place(key, { box: [x, y, w, h] });
      },
    };
  } else if (kind === "cache" || kind === "search") {
    const icon = Y.icon;
    const w = Math.max(Y.min.tight[0], block.w + 2 * padX + icon + Y.gap.label);
    const h = Math.max(Y.min.tight[1], block.h + 2 * padY);
    shape = plain(w, h, (f, x, y) => {
      const box = f.box(key, { x, y, w, h, shape: "round", radius: Y.radius, fill, ...sk });
      const ix = x + padX * 0.75 + icon / 2;
      const iy = y + h / 2;
      if (kind === "cache") {
        const s = icon / 34;
        const P = [[3, -17], [-8, 2], [-1, 2], [-4, 17], [9, -4], [2, -4], [6, -17], [3, -17]].map(([a, b]) => [ix + a * s, iy + b * s]);
        f.line(key, { pts: P, fill: "stream-deep", ...sk });
      } else {
        const r = icon * 0.36;
        f.box(key, { x: ix - r - 2, y: iy - r - 3, w: 2 * r, h: 2 * r, shape: "ellipse", fill: "data-lit", ...sk });
        f.line(key, { pts: [[ix - 2 + r * 0.6, iy - 3 + r * 0.6], [ix - 2 + r * 1.35, iy - 3 + r * 1.35]], ...sk });
      }
      const tx = x + padX * 0.75 + icon + Y.gap.label;
      drawBlock(f, key, block, tx + (x + w - padX * 0.75 - tx) / 2, y + (h - block.h) / 2, box);
      f.place(key, { box: [x, y, w, h] });
    });
  } else if (kind === "queue") {
    const h = Math.max(Y.min.queue[1], block.h + 2 * padY);
    const rx = Math.round(h * 0.2);
    const [sw, sg] = Y.slot;
    const least = 2 * rx + Y.gap.label + block.w + 2 * Y.gap.label + 3 * (sw + sg) + Y.flow + 2 * rx;
    const w = Math.max(Y.min.queue[0], least, opts.width ?? 0);
    shape = {
      w,
      h,
      body: [0, 0, w, h],
      sides: { top: [0, rx + inset, w - rx - inset], bottom: [h, rx + inset, w - rx - inset], left: [0, h * 0.3, h * 0.7], right: [w, h * 0.3, h * 0.7] },
      solids: [[0, 0, w, h]],
      least,
      draw(f, x, y) {
        f.box(key, { x, y, w: 2 * rx, h, shape: "ellipse", fill, ...sk });
        const body = f.box(key, { x: x + rx, y, w: w - 2 * rx, h, shape: "rect", fill, stroke: "none" });
        f.line(key, { pts: [[x + rx, y], [x + w - rx, y]], ...sk });
        f.line(key, { pts: [[x + rx, y + h], [x + w - rx, y + h]], ...sk });
        f.box(key, { x: x + w - 2 * rx, y, w: 2 * rx, h, shape: "ellipse", fill: "stream-deep", ...sk });
        const tx = x + 2 * rx + Y.gap.label;
        drawBlock(f, key, block, tx + block.w / 2, y + (h - block.h) / 2, body);
        // The slots, oldest at the right, and the arrow that says which way they go.
        let sx = tx + block.w + 2 * Y.gap.label;
        const end = x + w - 2 * rx - Y.flow;
        const sh = h - 2 * Y.gap.label - 6;
        for (let k = 0; k < Y.slots && sx + sw <= end; k += 1, sx += sw + sg) f.box(key, { x: sx, y: y + (h - sh) / 2, w: sw, h: sh, shape: "round", radius: 3, fill: "stream-lit", ...sk });
        const ax = Math.min(sx + 2, x + w - 2 * rx - Y.flow + 4);
        f.line(key, { pts: [[ax, y + h / 2], [x + w - rx - 6, y + h / 2]], end: "arrow", role: "box", ...sk });
        f.place(key, { box: [x, y, w, h] });
      },
    };
  } else if (kind === "external") {
    const [mw, mh] = Y.min.external;
    const w = Math.max(mw, block.w + 2 * Y.cloud);
    const h = Math.max(mh, block.h + 34);
    // The cloud's outline as the designer drew it, 156 by 87, stretched to w by h.
    const CLOUD = [[-56, 32], [0, 33], [56, 32], [74, 22], [78, 4], [66, -10], [52, -14], [46, -32], [28, -42], [10, -38], [-2, -50], [-24, -54], [-42, -44], [-48, -28], [-64, -24], [-78, -8], [-78, 14], [-56, 32]];
    shape = {
      w,
      h,
      body: [0, 0, w, h],
      sides: { top: [h * 0.08, w * 0.3, w * 0.42], bottom: [h, w * 0.2, w * 0.8], left: [0, h * 0.55, h * 0.75], right: [w, h * 0.55, h * 0.75] },
      solids: [[0, 0, w, h]],
      draw(f, x, y) {
        f.line(key, { pts: CLOUD.map(([a, b]) => [x + ((a + 78) / 156) * w, y + ((b + 54) / 87) * h]), curved: true, fill, ...sk });
        drawBlock(f, key, block, x + w / 2, y + h * 0.58 - block.h / 2);
        f.place(key, { box: [x, y, w, h] });
      },
    };
  } else {
    // A service, a worker, or a kind the look has no silhouette for: a very round box; a worker's has two cards behind.
    const stack = kind === "worker" ? Y.stack : 0;
    const bw = Math.max(Y.min.service[0], block.w + 2 * padX);
    const bh = Math.max(Y.min.service[1], block.h + 2 * padY);
    const w = bw + 2 * stack;
    const h = bh + 2 * stack;
    shape = {
      w,
      h,
      body: [0, 2 * stack, bw, bh],
      sides: {
        top: [0, 2 * stack + inset, bw - inset],
        bottom: [h, inset, bw - inset],
        left: [0, 2 * stack + inset * 0.8, h - inset * 0.8],
        right: [w, inset * 0.8, bh - inset * 0.8],
      },
      solids: [[0, 0, w, h]],
      draw(f, x, y) {
        for (let k = 2; k >= 1 && stack; k -= 1) f.box(key, { x: x + k * stack, y: y + (2 - k) * stack, w: bw, h: bh, shape: "round", fill: "compute-deep", ...sk });
        const front = f.box(key, { x, y: y + 2 * stack, w: bw, h: bh, shape: "round", fill, ...sk });
        drawBlock(f, key, block, x + bw / 2, y + 2 * stack + (bh - block.h) / 2, front);
        f.place(key, { box: [x, y + 2 * stack, bw, bh] });
      },
    };
  }
  return absent ? placeOnly(shape) : shape;
}

// ---------------------------------------------------------------------------------------------------------------------
// Geometry

const hits = (a, b, e = 0) => a[0] + e < b[0] + b[2] && b[0] + e < a[0] + a[2] && a[1] + e < b[1] + b[3] && b[1] + e < a[1] + a[3];
const grow = (r, by) => [r[0] - by, r[1] - by, r[2] + 2 * by, r[3] + 2 * by];

/** Whether the segment p..q runs through the inside of r (touching its edge is not through). */
function through([p, q], r, e = 0.5) {
  const x0 = r[0] + e;
  const y0 = r[1] + e;
  const x1 = r[0] + r[2] - e;
  const y1 = r[1] + r[3] - e;
  if (x1 <= x0 || y1 <= y0) return false;
  let t0 = 0;
  let t1 = 1;
  const dx = q[0] - p[0];
  const dy = q[1] - p[1];
  for (const [pp, qq] of [[-dx, p[0] - x0], [dx, x1 - p[0]], [-dy, p[1] - y0], [dy, y1 - p[1]]]) {
    if (pp === 0) {
      if (qq <= 0) return false;
    } else {
      const t = qq / pp;
      if (pp < 0) t0 = Math.max(t0, t);
      else t1 = Math.min(t1, t);
      if (t0 >= t1) return false;
    }
  }
  return t1 - t0 > 1e-9;
}

/** How long two parallel segments run on top of each other, within `near`. */
function along([a, b], [c, d], near = 3) {
  const level = (s) => Math.abs(s[0][1] - s[1][1]) < 0.5;
  const upright = (s) => Math.abs(s[0][0] - s[1][0]) < 0.5;
  if (level([a, b]) && level([c, d]) && Math.abs(a[1] - c[1]) < near) {
    return Math.max(0, Math.min(Math.max(a[0], b[0]), Math.max(c[0], d[0])) - Math.max(Math.min(a[0], b[0]), Math.min(c[0], d[0])));
  }
  if (upright([a, b]) && upright([c, d]) && Math.abs(a[0] - c[0]) < near) {
    return Math.max(0, Math.min(Math.max(a[1], b[1]), Math.max(c[1], d[1])) - Math.max(Math.min(a[1], b[1]), Math.min(c[1], d[1])));
  }
  return 0;
}

/** The smallest box holding every box given. */
function unionOf(boxes) {
  let [x0, y0, x1, y1] = [Infinity, Infinity, -Infinity, -Infinity];
  for (const [x, y, w, h] of boxes) {
    x0 = Math.min(x0, x);
    y0 = Math.min(y0, y);
    x1 = Math.max(x1, x + w);
    y1 = Math.max(y1, y + h);
  }
  return [x0, y0, x1 - x0, y1 - y0];
}

/**
 * Centres for items of known widths in one row, in their order, each as near its wish as it can be (least squares),
 * apart by their half widths and gaps, none left of `left`: isotonic regression by pooling adjacent violators.
 */
export function pack(widths, wishes, gaps, left) {
  const n = widths.length;
  const off = new Array(n).fill(0);
  for (let i = 1; i < n; i += 1) off[i] = off[i - 1] + (widths[i - 1] + widths[i]) / 2 + gaps[i - 1];
  const want = wishes.map((d, i) => d - off[i]);
  const blocks = [];
  for (let i = 0; i < n; i += 1) {
    blocks.push({ sum: want[i], count: 1 });
    while (blocks.length > 1 && blocks[blocks.length - 2].sum / blocks[blocks.length - 2].count > blocks[blocks.length - 1].sum / blocks[blocks.length - 1].count) {
      const b = blocks.pop();
      blocks[blocks.length - 1].sum += b.sum;
      blocks[blocks.length - 1].count += b.count;
    }
  }
  const z = [];
  for (const b of blocks) for (let k = 0; k < b.count; k += 1) z.push(b.sum / b.count);
  const floor = n ? left + widths[0] / 2 : 0;
  return z.map((v, i) => Math.max(v, floor) + off[i]);
}

// ---------------------------------------------------------------------------------------------------------------------
// The plan

/**
 * Lays out a system network in the system look; only a network the look can't draw at all (groups, pictures, loops)
 * goes to the layered layout. Each try
 * of names and gaps, widest first, is drawn in each of the plans (style.json system.plans: which leaves tuck beside the
 * one service that calls them, whether the stores stand in the last column, whether a queue folds under its feeder, a
 * node goes after its nearest caller or a long row loops back under itself); of the plans that pass the gate and fit the
 * room, the one that costs least is kept, a narrower try paying a little more, and no narrower try once one crosses none.
 */
export function lay(resolvedList, ctx) {
  ctx = { ...ctx, orders: new Map() };
  const resolved = resolvedList[0];
  const model = readNetwork(resolved);
  if (!ctx.style.system || !drawsBand(model)) return layLayered(resolvedList, ctx);
  const Y = ctx.style.system;
  // A page scrolls and shrinks a figure, so there a wide try is kept too: the one whose longer side is shortest, the narrowest
  // of those no taller than wide, so a page never gets a thin tower to scroll.
  const wideOk = ctx.room === "page" || !limitOf("width", ctx.room);
  let wide = null;
  let good = null;
  let least = null;
  for (const [k, t] of [...Y.tries, Y.tightest].entries()) {
    for (const p of Y.plans) {
      const out = layPlan(resolved, model, ctx, { ...t, ...p });
      const laid = out.f.finish({ plan: ctx.plan });
      const problems = check(laid, [], ctx.room, resolvedList);
      // Wider than the width the look aims for only where nothing narrower draws clean.
      const score = out.score + (p.cost ?? 0) + k * Y.narrower + Y.wide * Math.max(0, out.width - Y.width);
      const flaws = (out.through ? 1 : 0) + problems.filter((q) => q.code !== "too-big").length;
      if (!least || flaws < least.flaws || (flaws === least.flaws && score < least.score)) least = { laid, flaws, score };
      // A line through a hexagon, a bucket or a cloud is through a node too, though the gate reads only boxes.
      if (flaws) continue;
      if (problems.length === 0 && (!good || score < good.score)) good = { laid, score, crossings: out.crossings };
      const side = Math.max(out.width, laid.height);
      if (!wide || side < wide.side || (side === wide.side && out.width < wide.width)) wide = { laid, side, width: out.width };
    }
    // A narrower try only pays when it crosses less.
    if (good && good.crossings === 0) break;
  }
  if (good) return good.laid;
  if (wide && wideOk) return wide.laid;
  // No try passes: the least flawed one, so the gate names what to fix. A system diagram is never drawn plain.
  return least.laid;
}

/** How far a box of words stands from a line: the gap between the box and the nearest of its runs. */
function gapTo([x, y, w, h], pts) {
  let d = Infinity;
  for (const [p, q] of segmentsOf(pts)) {
    const dx = Math.max(Math.min(p[0], q[0]) - (x + w), x - Math.max(p[0], q[0]), 0);
    const dy = Math.max(Math.min(p[1], q[1]) - (y + h), y - Math.max(p[1], q[1]), 0);
    d = Math.min(d, Math.hypot(dx, dy));
  }
  return d;
}

/**
 * One try: columns left to right (clients, then the entry, then services by how deep they are called, then the stores),
 * an order in each column that crosses fewest lines, places that keep a path level, and lines drawn straight or with as
 * few bends as the nodes in the way allow. Returns {f, width, score, crossings, through, twice, unplaced, debug}.
 */
export function layPlan(resolved, model, ctx, { name, gap: scale = 1, tuck = 0, right = false, fold = false, near = false, loop = false }) {
  const S = ctx.style;
  const Y = S.system;
  const G = Object.fromEntries(Object.entries(Y.gap).map(([k, v]) => [k, k === "col" || k === "item" ? v * scale : v]));
  const nodes = model.nodes;
  const kinds = nodes.map((n) => n.node.kind ?? "");
  const roles = kinds.map(roleOf);
  const live = (v) => v !== undefined && !nodes[v].absent;
  const edges = model.edges.filter((e) => !e.absent && live(e.from) && live(e.to) && e.from !== e.to);
  const lanes = laneOf(model, roles, edges);
  const shapes = nodes.map((n) => shapeOf(n, ctx, { max: name }));
  const ids = nodes.map((n, v) => v).filter(live);
  const wrap = Math.min(Y.wrap.edge, Math.max(Y.wrap.least, name));
  const labelOf = new Map(edges.map((e) => [e.i, e.edge.label ? textBlock(ctx, e.edge.label, Y.sizes.edge, wrap) : null]));

  // Two lines between the same two nodes, opposite ways, are drawn as one with a head at each end.
  const twin = new Map();
  for (const e of edges) {
    if (twin.has(e.i) || [...twin.values()].includes(e)) continue;
    const o = edges.find((x) => x.i > e.i && x.from === e.to && x.to === e.from && !twin.has(x.i) && !x.edge.async === !e.edge.async && (x.edge.reveal ?? null) === (e.edge.reveal ?? null));
    if (o) twin.set(o.i, e);
  }
  const drawn = edges.filter((e) => !twin.has(e.i));
  const both = new Set([...twin.values()].map((e) => e.i));

  // Columns. Clients first, then the entry (load balancers, gateways, CDNs; one behind another a column further), then
  // each service a column further than what calls it. A line from a service into a client or the entry, or one that
  // closes a loop, goes back and sets no column.
  const isClient = (v) => kinds[v] === "client";
  const isEdge = (v) => kinds[v] === "edge";
  const hasClient = ids.some(isClient);
  const back = new Set();
  const state = new Map();
  const visit = (v) => {
    state.set(v, 1);
    for (const e of drawn) {
      if (e.from !== v) continue;
      const w = e.to;
      if (isClient(w) || (isEdge(w) && !isClient(v) && !isEdge(v)) || state.get(w) === 1) back.add(e.i);
      else if (!state.has(w)) visit(w);
    }
    state.set(v, 2);
  };
  for (const v of [...ids.filter(isClient), ...ids.filter(isEdge), ...ids]) if (!state.has(v)) visit(v);
  let F = drawn.filter((e) => !back.has(e.i));
  const ins = (v) => F.filter((e) => e.to === v);
  const outs = (v) => F.filter((e) => e.from === v);
  const first = (hasClient ? 1 : 0) + (ids.some(isEdge) ? 1 : 0);
  const rank = new Map(ids.map((v) => [v, isClient(v) ? 0 : isEdge(v) ? (hasClient ? 1 : 0) : roles[v] === "external" && !ins(v).length && outs(v).length ? 0 : first]));
  // A folded plan stands a queue under the service that feeds it, in its column, so async work adds no column.
  const step = (e) => (fold && roles[e.to] === "queue" && !isClient(e.from) && !isEdge(e.from) ? 0 : 1);
  for (let pass = 0; pass < ids.length; pass += 1) {
    let changed = false;
    for (const e of F) {
      if (rank.get(e.from) + step(e) > rank.get(e.to)) {
        rank.set(e.to, rank.get(e.from) + step(e));
        changed = true;
      }
    }
    if (!changed) break;
  }
  // A near plan puts each node a column after the nearest that calls it, not the furthest, so a loop that feeds the start
  // again (a model deployed to the service that uses it) turns back instead of stretching the figure.
  if (near) {
    const seed = new Map(ids.filter((v) => !ins(v).length).map((v) => [v, rank.get(v)]));
    for (const v of ids) rank.set(v, seed.has(v) ? seed.get(v) : Infinity);
    for (let pass = 0; pass < ids.length; pass += 1) {
      let changed = false;
      for (const v of ids) {
        if (seed.has(v)) continue;
        const r = Math.min(...ins(v).map((e) => rank.get(e.from) + step(e)));
        if (r !== rank.get(v)) {
          rank.set(v, r);
          changed = true;
        }
      }
      if (!changed) break;
    }
    for (const e of F) if (rank.get(e.to) < rank.get(e.from)) back.add(e.i);
    F = F.filter((e) => !back.has(e.i));
  }
  // Leaves, what calls nothing: one only one service calls may tuck beside it, in its column (style.json plans: none,
  // all but stores, all); the stores left stand in the last column.
  const leaf = (v) => !isClient(v) && !isEdge(v) && !outs(v).length && ins(v).length > 0 && roles[v] !== "queue";
  const anchor = new Map();
  for (const v of ids) {
    if (!leaf(v) || !tuck) continue;
    const callers = [...new Set(ins(v).map((e) => e.from))];
    const u = callers[0];
    if (callers.length !== 1 || isClient(u) || isEdge(u) || (tuck < 2 && roles[v] === "store")) continue;
    if (drawn.some((e) => back.has(e.i) && (e.from === v || e.to === v))) continue;
    anchor.set(v, u);
    rank.set(v, rank.get(u));
  }
  if (right) {
    const stores = ids.filter((v) => leaf(v) && roles[v] === "store" && !anchor.has(v));
    const end = Math.max(0, ...ids.filter((v) => !stores.includes(v)).map((v) => rank.get(v))) + 1;
    for (const v of stores) rank.set(v, end);
  }
  const used = [...new Set([...rank.values()])].sort((a, b) => a - b);
  for (const v of ids) rank.set(v, used.indexOf(rank.get(v)));
  let C = used.length;
  // A looped plan turns a row too long for the room back under itself: the columns after the turn run right to left,
  // below, as a loop that comes back to where it feeds.
  const lower = new Set();
  if (loop && C > 4) {
    const turn = Math.ceil((C - 1) / 2);
    for (const v of ids) {
      if (rank.get(v) <= turn) continue;
      lower.add(v);
      rank.set(v, 2 * turn + 1 - rank.get(v));
    }
    C = turn + 1;
  }

  // Items of each column: the nodes, and a place kept in each column a line passes, so long lines run between nodes.
  const cols = Array.from({ length: C }, () => []);
  for (const v of ids) if (!anchor.has(v)) cols[rank.get(v)].push({ key: `n${v}`, v, h: shapes[v].h, w: shapes[v].w });
  // Lines back take places too, so the orders keep them from crossing the rest.
  const placed = [...F, ...drawn.filter((e) => back.has(e.i))];
  const links = [];
  for (const e of placed) {
    if (anchor.get(e.to) === e.from) continue;
    const [ra, rb] = [rank.get(e.from), rank.get(e.to)];
    if (ra === rb) continue;
    const [lo, hi] = ra < rb ? [e.from, e.to] : [e.to, e.from];
    let prev = `n${lo}`;
    for (let c = Math.min(ra, rb) + 1; c < Math.max(ra, rb); c += 1) {
      const key = `d${e.i}@${c}`;
      cols[c].push({ key, dummy: e.i, h: G.pass, w: 0 });
      links.push([c - 1, prev, key]);
      prev = key;
    }
    links.push([Math.max(ra, rb) - 1, prev, `n${hi}`]);
  }
  const adj = new Map();
  for (const [, p, q] of links) {
    adj.set(p, [...(adj.get(p) ?? []), q]);
    adj.set(q, [...(adj.get(q) ?? []), p]);
  }

  // Orders: writers over readers to start, then median sweeps both ways, keeping the order that crosses fewest links.
  // What nothing calls (a worker on a timer) starts at the foot of its column, where its lines don't cross the paths in.
  const laneRank = (it) => (it.dummy !== undefined ? 1 : !ins(it.v).length && !isClient(it.v) && !isEdge(it.v) ? 3 : lanes.get(it.v) === "write" ? 0 : lanes.get(it.v) === "read" ? 2 : 1);
  // In a looped plan the row after the turn stays under the row before it, and a line between them between the two.
  const byI = new Map(placed.map((e) => [e.i, e]));
  const bandOf = (it) => {
    if (!lower.size) return 0;
    if (it.dummy === undefined) return lower.has(it.v) ? 2 : 0;
    const e = byI.get(it.dummy);
    return (lower.has(e.from) ? 1 : 0) + (lower.has(e.to) ? 1 : 0);
  };
  let order = cols.map((list) => [...list].sort((a, b) => bandOf(a) - bandOf(b) || laneRank(a) - laneRank(b)));
  const gapLinks = Array.from({ length: Math.max(0, C - 1) }, (_, c) => links.filter(([g]) => g === c));
  // A line within a column crosses the lines of whatever stands between its two ends: each counts as a crossing.
  const within = F.filter((e) => rank.get(e.from) === rank.get(e.to) && anchor.get(e.to) !== e.from && anchor.get(e.from) !== e.to);
  const crossingsOf = (o) => {
    const pos = new Map(o.flatMap((list) => list.map((it, i) => [it.key, i])));
    let n = 0;
    for (const e of within) n += Math.max(0, Math.abs(pos.get(`n${e.from}`) - pos.get(`n${e.to}`)) - 1);
    for (const list of gapLinks) {
      for (let i = 0; i < list.length; i += 1) {
        for (let j = i + 1; j < list.length; j += 1) {
          if ((pos.get(list[i][1]) - pos.get(list[j][1])) * (pos.get(list[i][2]) - pos.get(list[j][2])) < 0) n += 1;
        }
      }
    }
    return n;
  };
  // Sweeps from a start: medians each way, then neighbours swapped while that crosses fewer; the best order seen kept.
  // Several starts (the lanes' order, its mirror, and shuffles from a fixed seed, so a figure is always laid the same).
  let best = { o: order, n: crossingsOf(order) };
  // The orders don't depend on sizes, so a plan's are found once for all its tries (ctx.orders, kept by lay).
  const planKey = JSON.stringify([tuck, right, fold, near, loop]);
  const kept = ctx.orders?.get(planKey);
  const byKey = new Map(order.flat().map((it) => [it.key, it]));
  if (kept) best = { o: kept.map((keys) => keys.map((k) => byKey.get(k))), n: crossingsOf(kept.map((keys) => keys.map((k) => byKey.get(k)))) };
  const starts = kept ? [] : [order, order.map((list) => [...list].reverse())];
  let seed = 7;
  const random = () => ((seed = (seed * 48271) % 2147483647) / 2147483647);
  for (let k = 0; k < (kept ? 0 : Y.starts - 2); k += 1) starts.push(order.map((list) => list.map((it) => [random(), it]).sort((p, q) => bandOf(p[1]) - bandOf(q[1]) || p[0] - q[0]).map(([, it]) => it)));
  for (const start of starts) {
    if (best.n === 0) break;
    order = start.map((list) => [...list]);
    const n0 = crossingsOf(order);
    if (n0 < best.n) best = { o: order.map((list) => [...list]), n: n0 };
    for (let round = 0; round < Y.sweeps && best.n > 0; round += 1) {
      const o = order.map((list) => [...list]);
      const seq = round % 2 === 0 ? [...Array(C).keys()].slice(1) : [...Array(C).keys()].slice(0, -1).reverse();
      for (const c of seq) {
        const pos = new Map(o[c + (round % 2 === 0 ? -1 : 1)].map((it, i) => [it.key, i]));
        const m = new Map(o[c].map((it, i) => {
          const ps = (adj.get(it.key) ?? []).map((k) => pos.get(k)).filter((x) => x !== undefined).sort((a, b) => a - b);
          return [it.key, ps.length ? (ps[(ps.length - 1) >> 1] + ps[ps.length >> 1]) / 2 : i];
        }));
        o[c].sort((a, b) => bandOf(a) - bandOf(b) || m.get(a.key) - m.get(b.key) || laneRank(a) - laneRank(b));
      }
      // Neighbours swapped while that crosses fewer.
      for (let improved = true, guard = 0; improved && guard < 4; guard += 1) {
        improved = false;
        for (const list of o) {
          for (let i = 0; i + 1 < list.length; i += 1) {
            if (bandOf(list[i]) !== bandOf(list[i + 1])) continue;
            const before = crossingsOf(o);
            [list[i], list[i + 1]] = [list[i + 1], list[i]];
            if (crossingsOf(o) < before) improved = true;
            else [list[i], list[i + 1]] = [list[i + 1], list[i]];
          }
        }
      }
      order = o;
      const n = crossingsOf(o);
      if (n < best.n) best = { o: o.map((list) => [...list]), n };
    }
  }
  order = best.o;
  ctx.orders?.set(planKey, order.map((list) => list.map((it) => it.key)));
  // A tucked leaf stands next to its service: over it at the top of a column, else under it, more alternating.
  for (const [v, u] of anchor) {
    const list = order[rank.get(u)];
    const at = list.findIndex((it) => it.v === u && it.dummy === undefined);
    const mine = list.filter((it) => it.tuck === u).length;
    const over = (at === 0 && mine === 0) || mine % 2 === 1;
    const it = { key: `n${v}`, v, h: shapes[v].h, w: shapes[v].w, tuck: u };
    if (over) list.splice(at, 0, it);
    else list.splice(at + 1 + list.slice(at + 1).filter((x) => x.tuck === u).length, 0, it);
  }

  // Heights: each item as level with what it joins as its column allows (least squares, kept apart), sweeping both ways,
  // so a path stays on one level; a tucked leaf just over or under its service.
  const mid = (it) => (it.dummy !== undefined ? it.h / 2 : shapes[it.v].body[1] + shapes[it.v].body[3] / 2);
  const cy = new Map();
  for (const list of order) {
    let y = 0;
    for (const it of list) {
      cy.set(it.key, y + mid(it));
      y += it.h + G.item;
    }
  }
  const gapBetween = (a, b) => (a.tuck === b.v || b.tuck === a.v ? G.tuck : bandOf(a) !== bandOf(b) && bandOf(b) === 2 ? G.item * 2 : G.item);
  const colOf = new Map(order.flatMap((list, c) => list.map((it) => [it.key, c])));
  const median = (ys) => {
    const s = ys.filter((x) => x !== undefined).sort((a, b) => a - b);
    return s.length ? (s[(s.length - 1) >> 1] + s[s.length >> 1]) / 2 : undefined;
  };
  // Sweeping right, an item levels with what it joins on its left; sweeping left, with what it joins on its right. The
  // last sweep goes right, so a path stands level with where it starts.
  const rounds = Y.rounds % 2 ? Y.rounds : Y.rounds + 1;
  for (let round = 0; round < rounds; round += 1) {
    const rightward = round % 2 === 0;
    for (const c of rightward ? [...Array(C).keys()] : [...Array(C).keys()].reverse()) {
      const list = order[c];
      if (!list.length) continue;
      const wishes = list.map((it) => {
        if (it.tuck !== undefined) return cy.get(`n${it.tuck}`);
        const near = adj.get(it.key) ?? [];
        const side = near.filter((k) => (rightward ? colOf.get(k) < c : colOf.get(k) > c));
        return median((side.length ? side : near).map((k) => cy.get(k))) ?? cy.get(it.key);
      });
      // pack centres footprints; a wish is for the middle of the body.
      const top = list.map((it) => mid(it));
      const xs = pack(list.map((it) => it.h), wishes.map((w, i) => w - top[i] + list[i].h / 2), list.slice(1).map((it, i) => gapBetween(list[i], it)), -1e9);
      list.forEach((it, i) => cy.set(it.key, xs[i] - it.h / 2 + top[i]));
    }
  }

  // Widths: a column as wide as its widest node; the gap after it as wide as the words of a line across it need.
  const colW = order.map((list) => Math.max(0, ...list.map((it) => it.w)));
  const room = (e) => {
    const l = labelOf.get(e.i);
    return l ? l.w + 2 * Y.gap.patch + 2 * Y.gap.clear + Y.gap.arrow + Y.gap.start + Y.gap.end : 0;
  };
  const gapW = colW.slice(1).map((_, c) => Math.max(G.col, ...drawn.filter((e) => Math.min(rank.get(e.from), rank.get(e.to)) === c && Math.max(rank.get(e.from), rank.get(e.to)) === c + 1).map(room)));
  const colX = [];
  colW.forEach((w, c) => colX.push(c ? colX[c - 1] + colW[c - 1] + gapW[c - 1] : 0));
  const at = new Map();
  let y0 = Infinity;
  for (const list of order) for (const it of list) if (it.dummy === undefined) y0 = Math.min(y0, cy.get(it.key) - mid(it));
  for (const list of order) {
    for (const it of list) {
      if (it.dummy !== undefined) continue;
      const c = rank.get(it.v);
      at.set(it.v, [colX[c] + (colW[c] - it.w) / 2, cy.get(it.key) - mid(it) - y0]);
    }
  }
  const boxes = new Map([...at].map(([v, [x, y]]) => [v, [x, y, shapes[v].w, shapes[v].h]]));
  const solids = new Map([...at].map(([v, [x, y]]) => [v, shapes[v].solids.map(([p, q, w, h]) => [x + p, y + q, w, h])]));
  const all = unionOf([...boxes.values()]);

  // Lines. Each is tried straight, with one elbow, or with two through a gap between columns, between nodes of a column,
  // or round the outside; the cheapest that goes through no node is kept, paying for crossings, bends and length. Lines
  // from one node may share their first run (a trunk); no others share a run.
  const sideAt = (v, sd) => {
    const s = shapes[v].sides[sd];
    const [x, y] = at.get(v);
    return sd === "top" || sd === "bottom" ? { at: y + s[0], lo: x + s[1], hi: x + s[2] } : { at: x + s[0], lo: y + s[1], hi: y + s[2] };
  };
  const tip = (v, sd, c, out) => {
    const [x, y] = at.get(v);
    const s = sideAt(v, sd);
    if (sd === "top") return [c, s.at - out];
    if (sd === "bottom") return [c, s.at + out];
    const meet = shapes[v].meet?.[sd];
    if (meet) {
      const [mx, my] = meet(c - y);
      return [x + mx + (sd === "left" ? -out : out), y + my];
    }
    return [sd === "left" ? s.at - out : s.at + out, c];
  };
  const centreOf = (v) => {
    const [x, y] = at.get(v);
    const b = shapes[v].body;
    return [x + b[0] + b[2] / 2, y + b[1] + b[3] / 2];
  };
  const clamp = (s, c) => Math.min(s.hi, Math.max(s.lo, c));
  // Channels: the middle of each gap between columns (and tracks either side), and of each gap between two nodes of a
  // column; and round the outside.
  const tracks = (m, room0) => [0, 1, -1, 2, -2].map((k) => m + k * G.track).filter((x) => Math.abs(x - m) <= Math.max(0, room0 / 2 - G.chan / 2));
  const chanX = [...gapW.flatMap((w, c) => tracks(colX[c] + colW[c] + w / 2, w)), ...[0, 1, 2].flatMap((k) => [all[0] - G.chan - k * G.track, all[0] + all[2] + G.chan + k * G.track])];
  const chanY = [];
  for (const list of order) {
    const real = list.filter((it) => it.dummy === undefined).map((it) => boxes.get(it.v)).sort((a, b) => a[1] - b[1]);
    for (let i = 0; i + 1 < real.length; i += 1) {
      const lo = real[i][1] + real[i][3];
      const hi = real[i + 1][1];
      if (hi - lo > G.chan) chanY.push(...tracks((lo + hi) / 2, hi - lo));
    }
  }
  chanY.push(...[0, 1, 2].flatMap((k) => [all[1] - G.chan - k * G.track, all[1] + all[3] + G.chan + k * G.track]));
  const solidList = [...solids.entries()];
  // Each node's solids grown once: a line's own nodes a pixel in, the others half the clearance out.
  const inner = new Map(solidList.map(([v, rs]) => [v, rs.map((r) => grow(r, -1))]));
  const outer = new Map(solidList.map(([v, rs]) => [v, rs.map((r) => grow(r, G.clear / 2))]));
  const blockedBy = ([p, q], e) => {
    const lo = [Math.min(p[0], q[0]), Math.min(p[1], q[1])];
    const hi = [Math.max(p[0], q[0]), Math.max(p[1], q[1])];
    for (const [v] of solidList) {
      for (const r of v === e.from || v === e.to ? inner.get(v) : outer.get(v)) {
        if (hi[0] <= r[0] || lo[0] >= r[0] + r[2] || hi[1] <= r[1] || lo[1] >= r[1] + r[3]) continue;
        if (through([p, q], r)) return true;
      }
    }
    return false;
  };
  const paths = new Map();
  const ends = new Map();
  const proper = ([p, q], [c, d]) => {
    const den = (q[0] - p[0]) * (d[1] - c[1]) - (q[1] - p[1]) * (d[0] - c[0]);
    if (Math.abs(den) < 1e-9) return false;
    const t = ((c[0] - p[0]) * (d[1] - c[1]) - (c[1] - p[1]) * (d[0] - c[0])) / den;
    const u = ((c[0] - p[0]) * (q[1] - p[1]) - (c[1] - p[1]) * (q[0] - p[0])) / den;
    return t > 1e-6 && t < 1 - 1e-6 && u > 1e-6 && u < 1 - 1e-6;
  };
  const kin = (e, o) => e.from === o.from;
  // A line's own cost: its bends, its length, and what it goes out of its way, past the plain distance between its nodes.
  const lengthOf = (pts) => segmentsOf(pts).reduce((n, [p, q]) => n + Math.abs(q[0] - p[0]) + Math.abs(q[1] - p[1]), 0);
  const detourOf = (pts, e) => {
    const [ax, ay] = centreOf(e.from);
    const [bx, by] = centreOf(e.to);
    return Math.max(0, lengthOf(pts) - Math.abs(bx - ax) - Math.abs(by - ay));
  };
  // A call forward that runs right to left on its way (in at the far side of its node) pays for every pixel of it.
  const leftwardOf = (pts, e) => (back.has(e.i) ? 0 : segmentsOf(pts).reduce((n, [p, q]) => n + Math.max(0, p[0] - q[0]), 0));
  const own = (pts, e) => Y.cost.bend * (pts.length - 2) + (pts.length > 3 ? Y.cost.twice : 0) + Y.cost.length * lengthOf(pts) + Y.cost.detour * detourOf(pts, e) + Y.cost.leftward * leftwardOf(pts, e);
  const costOf = (pts, e) => {
    const ss = segmentsOf(pts);
    let cost = own(pts, e);
    for (const [j, q] of paths) {
      const o = model.edges[j];
      const os = segmentsOf(q);
      for (const s1 of ss) {
        for (const s2 of os) {
          if (proper(s1, s2)) cost += Y.cost.cross;
          else {
            const run = along(s1, s2, G.port - 2);
            // Lines from one node may run as one (a trunk), at a price, so they part where there is room; never side by side.
            if (run > 1) cost += kin(e, o) && along(s1, s2, 0.5) > 1 ? Y.cost.trunk : Y.cost.overlap + run;
          }
        }
      }
    }
    // An end on a side where another line already ends or starts, too near it.
    for (const [end, v, p] of [["a", e.from, pts[0]], ["b", e.to, pts[pts.length - 1]]]) {
      for (const [j, other] of ends) {
        for (const [oe, ov, op] of other) {
          if (ov !== v || Math.hypot(op[0] - p[0], op[1] - p[1]) >= G.port - 1) continue;
          if (!(end === "a" && oe === "a" && kin(e, model.edges[j]))) cost += Y.cost.port;
        }
      }
    }
    return cost;
  };
  const candidates = (e) => {
    const [a, b] = [e.from, e.to];
    const [ax, ay] = centreOf(a);
    const [bx, by] = centreOf(b);
    const out = [];
    const add = (pts) => {
      const p = straighten(pts);
      const ss = segmentsOf(p);
      // The last run is long enough for its head, the first clears its node.
      const len = ([s, t]) => Math.abs(t[0] - s[0]) + Math.abs(t[1] - s[1]);
      if (len(ss[ss.length - 1]) < G.arrow + 4 || len(ss[0]) < 2) return;
      // The last run points into its node and the first comes out of its own (an elbow straightened away can leave a
      // line that stops beside a node, its head pointing past it).
      const into = ([s0, t0], v, by) => {
        const l = len([s0, t0]) || 1;
        const [x, y] = [t0[0] + ((t0[0] - s0[0]) / l) * by, t0[1] + ((t0[1] - s0[1]) / l) * by];
        const box = boxes.get(v);
        return x > box[0] && x < box[0] + box[2] && y > box[1] && y < box[1] + box[3];
      };
      const [f0, f1] = ss[0];
      if (!into(ss[ss.length - 1], b, G.end + 3) || !into([f1, f0], a, G.start + 3)) return;
      if (ss.some((sg) => blockedBy(sg, e))) return;
      out.push(p);
    };
    const H = ["left", "right"];
    const V = ["top", "bottom"];
    const offsets = [0, G.port, -G.port, 2 * G.port, -2 * G.port];
    // Straight across or straight down.
    for (const [sa, sb] of [["right", "left"], ["left", "right"]]) {
      const A = sideAt(a, sa);
      const B = sideAt(b, sb);
      const lo = Math.max(A.lo, B.lo);
      const hi = Math.min(A.hi, B.hi);
      for (const d of offsets) if (hi >= lo) add([tip(a, sa, clamp({ lo, hi }, (ay + by) / 2 + d), G.start), tip(b, sb, clamp({ lo, hi }, (ay + by) / 2 + d), G.end)]);
    }
    for (const [sa, sb] of [["bottom", "top"], ["top", "bottom"]]) {
      const A = sideAt(a, sa);
      const B = sideAt(b, sb);
      const lo = Math.max(A.lo, B.lo);
      const hi = Math.min(A.hi, B.hi);
      for (const d of offsets) if (hi >= lo) add([tip(a, sa, clamp({ lo, hi }, (ax + bx) / 2 + d), G.start), tip(b, sb, clamp({ lo, hi }, (ax + bx) / 2 + d), G.end)]);
    }
    for (const da of offsets.slice(0, 3)) {
      for (const db of offsets.slice(0, 3)) {
        // One elbow: across out of a side and down into a top or bottom, or down and across into a side.
        for (const sa of H) {
          for (const sb of V) {
            const pa = tip(a, sa, clamp(sideAt(a, sa), ay + da), G.start);
            const pb = tip(b, sb, clamp(sideAt(b, sb), bx + db), G.end);
            add([pa, [pb[0], pa[1]], pb]);
          }
        }
        for (const sa of V) {
          for (const sb of H) {
            const pa = tip(a, sa, clamp(sideAt(a, sa), ax + da), G.start);
            const pb = tip(b, sb, clamp(sideAt(b, sb), by + db), G.end);
            add([pa, [pa[0], pb[1]], pb]);
          }
        }
      }
      // Two elbows: through a channel between columns (across, down, across) or between nodes (down, across, down).
      for (const sa of H) {
        for (const sb of H) {
          const pa = tip(a, sa, clamp(sideAt(a, sa), ay + da), G.start);
          const pb = tip(b, sb, clamp(sideAt(b, sb), by + da), G.end);
          for (const x of chanX) add([pa, [x, pa[1]], [x, pb[1]], pb]);
        }
      }
      for (const sa of V) {
        for (const sb of V) {
          const pa = tip(a, sa, clamp(sideAt(a, sa), ax + da), G.start);
          const pb = tip(b, sb, clamp(sideAt(b, sb), bx + da), G.end);
          for (const y of chanY) add([pa, [pa[0], y], [pb[0], y], pb]);
        }
      }
    }
    return out;
  };
  const endsOf = (e, pts) => [["a", e.from, pts[0]], ["b", e.to, pts[pts.length - 1]]];
  const routeOne = (e) => {
    // Cheapest first by the line's own cost, which every other cost only adds to: stop once that alone costs more.
    let bestPath = null;
    let bestCost = Infinity;
    for (const [pts, base] of candidates(e).map((pts) => [pts, own(pts, e)]).sort((p, q) => p[1] - q[1])) {
      if (base >= bestCost) break;
      const c = costOf(pts, e);
      if (c < bestCost) [bestPath, bestCost] = [pts, c];
    }
    if (!bestPath) {
      // Nothing clean: straight between the nearest sides; the gate will refuse it if it crosses a node.
      const [ax, ay] = centreOf(e.from);
      const [bx, by] = centreOf(e.to);
      const across = Math.abs(bx - ax) > Math.abs(by - ay);
      const [sa, sb] = across ? (bx > ax ? ["right", "left"] : ["left", "right"]) : by > ay ? ["bottom", "top"] : ["top", "bottom"];
      bestPath = [tip(e.from, sa, across ? clamp(sideAt(e.from, sa), ay) : clamp(sideAt(e.from, sa), ax), G.start), tip(e.to, sb, across ? clamp(sideAt(e.to, sb), by) : clamp(sideAt(e.to, sb), bx), G.end)];
    }
    paths.set(e.i, bestPath);
    ends.set(e.i, endsOf(e, bestPath));
  };
  // Short lines first, lines back last; then each line once more, the others in place.
  const span = (e) => (back.has(e.i) ? 100 : 0) + Math.abs(rank.get(e.from) - rank.get(e.to)) + (anchor.get(e.to) === e.from ? 0 : 0.5);
  const seq = [...drawn].sort((p, q) => span(p) - span(q) || p.i - q.i);
  for (const e of seq) routeOne(e);
  for (const e of seq) {
    paths.delete(e.i);
    ends.delete(e.i);
    routeOne(e);
  }

  // Measures over the drawn lines.
  const meets = (p, q) => {
    for (const s1 of segmentsOf(p)) for (const s2 of segmentsOf(q)) if (proper(s1, s2) || along(s1, s2, 2) > 1) return true;
    return false;
  };
  const hitsOf = (pts, e) => {
    let n = 0;
    const ss = segmentsOf(pts);
    ss.forEach((sg, k) => {
      for (const [v, rs] of solidList) {
        if ((k === 0 && v === e.from) || (k === ss.length - 1 && v === e.to)) continue;
        for (const r of rs) if (through(sg, v === e.from || v === e.to ? grow(r, -1) : grow(r, 1))) n += 1;
      }
    });
    return n;
  };
  // Two lines on one stretch, where one would hide the other, unless they part from one end they share (a trunk).
  const same = (u, v) => Math.abs(u[0] - v[0]) < 1 && Math.abs(u[1] - v[1]) < 1;
  const lying = (p, q) => {
    const shared = [p[0], p[p.length - 1]].filter((u) => same(u, q[0]) || same(u, q[q.length - 1]));
    const merging = (s1, s2) => shared.some((u) => (same(s1[0], u) || same(s1[1], u)) && (same(s2[0], u) || same(s2[1], u)));
    return segmentsOf(p).some((s1) => segmentsOf(q).some((s2) => along(s1, s2, 0.5) > 1 && !merging(s1, s2)));
  };
  let crossings = 0;
  let passing = 0;
  let bends = 0;
  let twice = 0;
  let length = 0;
  let detour = 0;
  const list = [...paths.entries()];
  for (let i = 0; i < list.length; i += 1) {
    const [ei, pts] = list[i];
    bends += pts.length - 2;
    if (pts.length > 3) twice += 1;
    for (const [p, q] of segmentsOf(pts)) length += Math.abs(q[0] - p[0]) + Math.abs(q[1] - p[1]);
    detour += detourOf(pts, model.edges[ei]);
    passing += hitsOf(pts, model.edges[ei]);
    for (let j = i + 1; j < list.length; j += 1) {
      if (meets(pts, list[j][1]) && !(kin(model.edges[ei], model.edges[list[j][0]]) && !segmentsOf(pts).some((s1) => segmentsOf(list[j][1]).some((s2) => proper(s1, s2))))) crossings += 1;
      if (lying(pts, list[j][1])) passing += 1;
    }
  }
  const score = Y.cost.cross * crossings + Y.cost.bend * bends + Y.cost.twice * twice + Y.cost.length * length + Y.cost.detour * detour;
  const pathOf = (e) => paths.get(e.i) ?? paths.get(twin.get(e.i)?.i);

  // Drawing: lines first, their words over them, then the nodes over both.
  const f = frame(resolved, ctx);
  const blocked = [...[...solids.values()].flat().map((r) => grow(r, 2))];
  const allSegs = [...paths.entries()].flatMap(([i, pts]) => segmentsOf(pts).map((s) => ({ i, s })));
  const words = [];
  const unplaced = [];
  for (const e of edges) {
    const pts = pathOf(e);
    const label = labelOf.get(e.i);
    if (!pts || !label) continue;
    const own = paths.has(e.i) ? e.i : twin.get(e.i).i;
    // Where the words may go: on a run long enough to hold them, else beside one.
    const placesFor = (label) => {
      const patch = Y.gap.patch;
      const w = label.w + 2 * patch;
      const h = label.h + patch;
      const last = segmentsOf(pts).length - 1;
      const tries = [];
      for (const { s, k, len } of ss) {
        const [p, q] = s;
        const extent = Math.abs(p[1] - q[1]) < 0.5 ? w : h;
        const room0 = k === 0 && both.has(own) ? G.arrow + Y.gap.clear : Y.gap.clear;
        const room1 = k === last ? G.arrow + Y.gap.clear : Y.gap.clear;
        if (len >= extent + room0 + room1) {
          for (const t of [0.5, 0.4, 0.6, 0.3, 0.7, 0.2, 0.8, 0.1, 0.9]) {
            const along0 = Math.min(len - room1 - extent / 2, Math.max(room0 + extent / 2, t * len));
            const c = [p[0] + ((q[0] - p[0]) * along0) / len, p[1] + ((q[1] - p[1]) * along0) / len];
            tries.push({ r: [c[0] - w / 2, c[1] - h / 2, w, h], on: true, label });
          }
        }
      }
      for (const { s } of ss) {
        const [p, q] = s;
        const level = Math.abs(p[1] - q[1]) < 0.5;
        for (const t of [0.5, 0.25, 0.75, 0.1, 0.9]) {
          const m = [p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t];
          if (level) {
            tries.push({ r: [m[0] - label.w / 2, p[1] - Y.gap.beside - label.h, label.w, label.h], on: false, label });
            tries.push({ r: [m[0] - label.w / 2, p[1] + Y.gap.beside, label.w, label.h], on: false, label });
          } else {
            tries.push({ r: [p[0] + Y.gap.beside, m[1] - label.h / 2, label.w, label.h], on: false, label });
            tries.push({ r: [p[0] - Y.gap.beside - label.w, m[1] - label.h / 2, label.w, label.h], on: false, label });
          }
        }
      }
      return tries;
    };
    const ss = segmentsOf(pts)
      .map((s, k) => ({ s, k, len: Math.hypot(s[1][0] - s[0][0], s[1][1] - s[0][1]) }))
      .sort((p, q) => q.len - p.len);
    const tries = placesFor(label);
    const ok = ({ r, on }) => {
      if (blocked.some((b) => hits(r, b))) return false;
      if (words.some((o) => hits(grow(r, 2), o.r))) return false;
      for (const { i, s } of allSegs) {
        if (i === own && on) continue;
        if (through(s, grow(r, i === own ? 1 : 3))) return false;
      }
      return true;
    };
    // Words wrapped to two lines that fit nowhere may fit as one, flat in a narrow gap between two boxes.
    if (!tries.some(ok) && label.lines.length > 1) tries.push(...placesFor(textBlock(ctx, label.lines.map((l) => l.text).join(" "), Y.sizes.edge, Infinity)));
    // Failing all of those, the clean place nearest the line, anywhere along it: rings round the middle of every run,
    // tried nearest the line first, so the words never wander off from a short run when a longer one has room.
    if (!tries.some(ok) && ss.length) {
      const near = [];
      for (const { s } of ss) {
        const m = [(s[0][0] + s[1][0]) / 2, (s[0][1] + s[1][1]) / 2];
        for (let ring = 1; ring <= 16; ring += 1) {
          for (let k = 0; k < 8 * ring; k += 1) {
            const a = (2 * Math.PI * k) / (8 * ring);
            const r = [m[0] + Math.cos(a) * ring * 14 - label.w / 2, m[1] + Math.sin(a) * ring * 12 - label.h / 2, label.w, label.h];
            near.push({ r, on: false, label, d: gapTo(r, pts) });
          }
        }
      }
      tries.push(...near.sort((x, y) => x.d - y.d));
    }
    const got = tries.find(ok) ?? tries[0];
    if (!tries.find(ok)) unplaced.push(e.i);
    if (got) words.push({ e, label: got.label, r: got.r, on: got.on });
  }

  // Title and key; then everything is drawn.
  const ink = unionOf([...boxes.values(), ...words.map((w) => w.r), ...[...paths.values()].flat().map(([x, y]) => [x, y, 0, 0])]);
  if (model.title) {
    const dim = ctx.measure.text(model.title.text, { font: "sketch", size: Y.sizes.title });
    const ty = ink[1] - Y.gap.title - dim.h;
    f.text(model.title.key, { x: ink[0], y: ty, text: model.title.text, size: Y.sizes.title, font: "sketch", color: "pen", role: "name" });
    f.place(model.title.key, { box: [ink[0], ty, dim.w, dim.h] });
  } else if (model.titleKey) f.place(model.titleKey, { box: [ink[0], ink[1], 0, 0] });

  for (const e of drawn) {
    const pts = paths.get(e.i);
    if (pts) f.line(e.key, { pts, start: both.has(e.i) ? "arrow" : null, end: "arrow", dash: e.edge.async ? "dashed" : undefined, stroke: e.edge.tone ?? "pen", sketch: true });
  }
  for (const { e, label, r, on } of words) {
    if (on) f.box(e.key, { x: r[0], y: r[1], w: r[2], h: r[3], shape: "rect", fill: "paper", stroke: "none", role: "words" });
    let y = r[1] + (r[3] - label.h) / 2;
    for (const l of label.lines) {
      f.text(e.key, { x: r[0] + (r[2] - l.w) / 2, y, text: l.text, size: Y.sizes.edge, font: "sketch", color: e.edge.tone ?? "pen", align: "center", role: "words" });
      y += l.h;
    }
  }
  nodes.forEach((n, v) => {
    const p = at.get(v);
    if (p) shapes[v].draw(f, p[0], p[1]);
    else f.place(n.key, { box: [ink[0], ink[1], 0, 0] });
    // A closed box's insides (its compartments) take the place of its body: a lesson's map opens them as lines of its note.
    const [bx, by, bw, bh] = shapes[v].body;
    const box = p ? [p[0] + bx, p[1] + by, bw, bh] : [ink[0], ink[1], 0, 0];
    for (const c of n.compartments) {
      f.place(c.key, { box });
      for (const l of c.lines) f.place(l.key, { box });
    }
  });
  // A line drawn as its twin's other head holds the place of that line; one not drawn, a place at its first end.
  for (const e of model.edges) {
    if (paths.has(e.i)) continue;
    const pts = pathOf(e);
    const b = pts ? unionOf(pts.map(([x, y]) => [x, y, 0, 0])) : (boxes.get(e.from) ?? boxes.get(e.to) ?? ink);
    f.place(e.key, { box: pts ? b : [b[0] + b[2] / 2, b[1] + b[3] / 2, 0, 0] });
  }

  // The key: a call and an async line, when the figure has both. It comes in with the first async line, as part of it;
  // that line's place stays its own line and words.
  const firstAsync = drawn.find((e) => e.edge.async && paths.has(e.i));
  const owner = firstAsync?.key ?? null;
  if (owner && drawn.some((e) => !e.edge.async)) {
    const label = words.find((w) => w.e === firstAsync);
    f.place(owner, { box: unionOf([...paths.get(firstAsync.i).map(([x, y]) => [x, y, 0, 0]), ...(label ? [label.r] : [])]) });
    const size = Y.sizes.key;
    const items = [["call", false], ["async", true]];
    const dims = items.map(([t]) => ctx.measure.text(t, { font: "sketch", size }));
    const width = items.reduce((s, _, k) => s + Y.keyLine + Y.gap.label + dims[k].w, 0) + Y.gap.key * (items.length - 1);
    const whole = unionOf([ink, ...words.map((w) => w.r)]);
    let x = whole[0] + whole[2] - width;
    const y = whole[1] + whole[3] + Y.gap.key;
    items.forEach(([t, dashed], k) => {
      f.line(owner, { pts: [[x, y + dims[k].h / 2], [x + Y.keyLine, y + dims[k].h / 2]], end: "arrow", dash: dashed ? "dashed" : undefined, stroke: "pen", sketch: true, role: "box" });
      x += Y.keyLine + Y.gap.label;
      f.text(owner, { x, y, text: t, size, font: "sketch", color: "grey", role: "words" });
      x += dims[k].w + Y.gap.key;
    });
  }

  const bounds = f.bounds() ?? [0, 0, 0, 0];
  return { f, width: bounds[2], score, crossings, through: passing, twice, bends, unplaced, debug: { rank, paths, edges, back, anchor, colW, gapW, order, orderCrossings: best.n } };
}

/**
 * The accent on what was just shown: the lines of the parts of `keys` and their words, or, when those parts hold no line,
 * their outlines. Items of the system look only; the rest of the figure stays in ink. Returns a Laid with the same base.
 */
export function accented(laid, keys, { whole = false } = {}) {
  if (!keys?.size) return laid;
  const sketchy = laid.items.some((it) => it.sketch);
  if (!sketchy) return laid;
  // Lit whole (a lesson's map, figure.json engine.map): the outlines of its parts and its lines, words and all.
  const lines = !whole && laid.items.some((it) => keys.has(it.part) && it.t === "line" && it.end && it.role === "line");
  const items = laid.items.map((it) => {
    if (!keys.has(it.part)) return it;
    if (lines) {
      if (it.t === "line" && it.end && it.role === "line" && it.stroke === "pen") return { ...it, stroke: "accent" };
      if (it.t === "text" && it.color === "pen" && laid.items.some((o) => o.part === it.part && o.t === "line" && o.end && o.role === "line")) return { ...it, color: "accent" };
      return it;
    }
    if ((it.t === "box" || it.t === "line") && it.sketch && it.stroke === "pen") return { ...it, stroke: "accent" };
    if (whole && it.t === "line" && it.end && it.role === "line" && it.stroke === "pen") return { ...it, stroke: "accent" };
    if (whole && it.t === "text" && it.color === "pen" && laid.items.some((o) => o.part === it.part && o.t === "line" && o.end && o.role === "line")) return { ...it, color: "accent" };
    return it;
  });
  return { ...laid, items, base: laid.base ?? laid };
}
