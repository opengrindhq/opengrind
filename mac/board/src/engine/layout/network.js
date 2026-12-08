// What the network layouts share (package P7): reading a resolved network into nodes, edges and
// groups with their part keys; sizing and drawing a node by its kind; the ends a line gets; a
// placer that puts a line's words beside it, clear of boxes, other words and other lines; loops;
// group boxes; and the last step that hands every part to frame.finish.
//
// Each style's module decides only where nodes go and how lines run. Sizes come from style.json and
// widths from the measurer, so a layout is the same in node, on the Mac and on Windows.

import { figure as FORMAT } from "../formats.js";
import { frame } from "./frame.js";
import { lookNode, tintOf } from "./look.js";

// ---------------------------------------------------------------------------------------------
// Reading

/**
 * The network of `resolved`, with each node, compartment, line, edge and group joined to its part
 * key by its path. An edge whose end is no node keeps from or to undefined and is drawn as nothing.
 */
export function readNetwork(resolved) {
  const fig = resolved.figure;
  const net = fig.network ?? {};
  const byPath = new Map(resolved.parts.map((p) => [p.path, p]));
  const keyOf = (path) => byPath.get(path)?.key ?? null;
  const absentAt = (path) => byPath.get(path)?.absent === true;
  const nodes = (net.nodes ?? []).map((node, i) => {
    const path = `/network/nodes/${i}`;
    return {
      i,
      node,
      key: keyOf(path),
      absent: absentAt(path),
      compartments: (node.compartments ?? []).map((comp, j) => {
        const cpath = `${path}/compartments/${j}`;
        return {
          comp,
          key: keyOf(cpath),
          absent: absentAt(cpath),
          lines: (comp.lines ?? []).map((line, k) => ({ line, key: keyOf(`${cpath}/lines/${k}`), absent: absentAt(`${cpath}/lines/${k}`) })),
        };
      }),
    };
  });
  const index = new Map(nodes.map((n) => [n.node.id, n.i]));
  const edges = (net.edges ?? []).map((edge, i) => ({
    i,
    edge,
    key: keyOf(`/network/edges/${i}`),
    absent: absentAt(`/network/edges/${i}`),
    from: index.get(edge.from),
    to: index.get(edge.to),
  }));
  const groups = (net.groups ?? []).map((group, i) => ({
    i,
    group,
    key: keyOf(`/network/groups/${i}`),
    absent: absentAt(`/network/groups/${i}`),
    members: [...new Set((group.nodes ?? []).map((id) => index.get(id)).filter((v) => v !== undefined))],
  }));
  const titlePart = byPath.get("/title");
  const title = titlePart && typeof fig.title === "string" && fig.title !== "" && !titlePart.absent ? { key: titlePart.key, text: fig.title } : null;
  return { figure: fig, net, nodes, edges, groups, title, titleKey: titlePart?.key ?? null };
}

// ---------------------------------------------------------------------------------------------
// Spacing: every number a network layout uses, taken from style.json and nothing else.

/**
 * The gaps of one network style. sep keeps two neighbours in a layer apart; gap is the room
 * between layers; track and rail keep runs that share a gap, or the space under the figure, apart.
 */
export function spacing(style, name) {
  const g = style.gap;
  const l = style.line;
  const wide = name === "flow" || name === "free";
  return {
    sep: wide ? g.node : g.sibling,
    sepDummy: g.lane,
    dummyCross: g.lane,
    gap: name === "free" ? g.rank : g.layer,
    track: g.lane,
    rail: l.loop,
    lane: g.lane,
    port: g.sibling - g.index,
    portEdge: style.pad.node[0],
    snap: g.line + 1,
    label: g.label,
    arrow: l.arrow,
    loop: l.loop,
    pair: l.pair,
    groupPad: style.pad.frame[0],
    groupPadMain: style.pad.frame[1],
    margin: style.pad.node[0],
  };
}

// ---------------------------------------------------------------------------------------------
// Geometry helpers

export const hit = (a, b) => a[0] < b[0] + b[2] && b[0] < a[0] + a[2] && a[1] < b[1] + b[3] && b[1] < a[1] + a[3];
export const inflate = (r, by) => [r[0] - by, r[1] - by, r[2] + 2 * by, r[3] + 2 * by];

/** Whether the segment p..q passes through rect r (a box's inside, not just its edge). */
export function segmentHits([p, q], r) {
  const [x0, y0, w, h] = r;
  const x1 = x0 + w;
  const y1 = y0 + h;
  let t0 = 0;
  let t1 = 1;
  const dx = q[0] - p[0];
  const dy = q[1] - p[1];
  for (const [num, den] of [
    [p[0] - x0, -dx],
    [x1 - p[0], dx],
    [p[1] - y0, -dy],
    [y1 - p[1], dy],
  ]) {
    if (Math.abs(den) < 1e-12) {
      if (num < 0) return false;
      continue;
    }
    const t = num / den;
    if (den < 0) t0 = Math.max(t0, t);
    else t1 = Math.min(t1, t);
    if (t0 > t1) return false;
  }
  return t1 - t0 > 1e-9;
}

/** The shortest distance between rect r and the segment s, 0 when they meet. */
export function rectToSegment(r, [p, q]) {
  if (segmentHits([p, q], r)) return 0;
  const [x0, y0, w, h] = r;
  const corners = [[x0, y0], [x0 + w, y0], [x0 + w, y0 + h], [x0, y0 + h]];
  const toSeg = (pt, [a, b]) => {
    const dx = b[0] - a[0];
    const dy = b[1] - a[1];
    const len = dx * dx + dy * dy;
    const t = len ? Math.max(0, Math.min(1, ((pt[0] - a[0]) * dx + (pt[1] - a[1]) * dy) / len)) : 0;
    return Math.hypot(pt[0] - a[0] - t * dx, pt[1] - a[1] - t * dy);
  };
  const sides = corners.map((c, i) => [c, corners[(i + 1) % 4]]);
  return Math.min(...corners.map((c) => toSeg(c, [p, q])), ...[p, q].flatMap((pt) => sides.map((sd) => toSeg(pt, sd))));
}

/** The segments of a polyline. */
export const segmentsOf = (pts) => pts.slice(1).map((q, i) => [pts[i], q]);

/** Drops repeated points and points on a straight run, so a line keeps only the corners it needs. */
export function straighten(pts) {
  const out = [];
  for (const p of pts) {
    const last = out[out.length - 1];
    if (last && Math.abs(last[0] - p[0]) < 0.5 && Math.abs(last[1] - p[1]) < 0.5) continue;
    if (out.length >= 2) {
      const a = out[out.length - 2];
      const b = out[out.length - 1];
      if ((Math.abs(a[0] - b[0]) < 0.5 && Math.abs(b[0] - p[0]) < 0.5) || (Math.abs(a[1] - b[1]) < 0.5 && Math.abs(b[1] - p[1]) < 0.5)) {
        out[out.length - 1] = p;
        continue;
      }
    }
    out.push(p);
  }
  return out.length >= 2 ? out : [pts[0], pts[pts.length - 1]];
}

/** Where the ray from a box's middle towards `toward` leaves the box. */
export function borderPoint([x, y, w, h], toward) {
  const cx = x + w / 2;
  const cy = y + h / 2;
  const dx = toward[0] - cx;
  const dy = toward[1] - cy;
  if (Math.abs(dx) < 1e-9 && Math.abs(dy) < 1e-9) return [cx, cy];
  const t = Math.min(Math.abs(dx) > 1e-9 ? w / 2 / Math.abs(dx) : Infinity, Math.abs(dy) > 1e-9 ? h / 2 / Math.abs(dy) : Infinity);
  return [cx + dx * t, cy + dy * t];
}

/**
 * Tracks for level runs sharing one gap, each apart from its neighbours by `clearance`. A run is
 * {lo, hi, key, up, down}: up and down list where it meets the gap's near side and its far side. A
 * run that leaves the near side where another arrives at the far side takes a track nearer than that
 * one, so the one leaving is gone before the other comes, and they never share a stretch. Returns
 * {tracks: key -> index from the near side, count}.
 */
export function assignTracks(runs, clearance) {
  const tracks = new Map();
  const within = (d) => (q, r) => q !== r && q.up.some((x) => r.down.some((y) => Math.abs(x - y) < d));
  const near = within(clearance / 2);
  const onto = within(1);
  // Of two runs that share a stretch, the one whose order crosses fewer of the other's uprights goes
  // nearer: an upright from the near side down to a run crosses every run nearer than it that spans
  // it, and one from a run to the far side every run further than it that spans it.
  const spans = (r, x) => r.lo + 0.5 < x && x < r.hi - 0.5;
  const crossed = (q, r) => r.up.filter((x) => spans(q, x)).length + q.down.filter((x) => spans(r, x)).length;
  const share = (q, r) => q.lo - clearance <= r.hi && r.lo <= q.hi + clearance;
  const prefer = (q, r) => q !== r && share(q, r) && !near(r, q) && crossed(q, r) < crossed(r, q);
  const before = new Map(runs.map((r) => [r, runs.filter((q) => near(q, r) || prefer(q, r))]));
  const taken = [];
  const done = new Set();
  const todo = [...runs].sort((a, b) => a.lo - b.lo || a.hi - b.hi);
  while (todo.length) {
    // The first run whose runs-before are placed. If they wait on each other, keep at least the ones
    // that would lie on it; failing even that, the first in order.
    let at = todo.findIndex((r) => before.get(r).every((q) => done.has(q)));
    if (at < 0) at = Math.max(0, todo.findIndex((r) => before.get(r).every((q) => done.has(q) || !onto(q, r))));
    const r = todo.splice(at, 1)[0];
    let t = Math.max(-1, ...before.get(r).filter((q) => done.has(q)).map((q) => tracks.get(q.key))) + 1;
    while (taken[t]?.some(([lo, hi]) => lo - clearance <= r.hi && r.lo <= hi + clearance)) t += 1;
    (taken[t] ??= []).push([r.lo, r.hi]);
    tracks.set(r.key, t);
    done.add(r);
  }
  return { tracks, count: taken.length };
}

/**
 * Places the ends on one side of a box as near as it can to where each wants to be, in order, each
 * far enough from the next that their ends don't touch. items are [desired, half width of its end,
 * room it keeps before the next end, if any].
 */
export function packPorts(items, lo, hi, portGap, endGap) {
  const m = items.length;
  const clamp = (x, a, b) => Math.min(Math.max(x, a), b);
  if (hi < lo) lo = hi = (lo + hi) / 2;
  let gaps = Array.from({ length: Math.max(m - 1, 0) }, (_, i) => Math.max(portGap, items[i][1] + items[i + 1][1] + endGap, items[i][2] ?? 0));
  const total = gaps.reduce((s, x) => s + x, 0);
  if (total > hi - lo) gaps = gaps.map((x) => (x * (hi - lo)) / total);
  const d = items.map((it) => clamp(it[0], lo, hi));
  const f = [...d];
  for (let i = 1; i < m; i += 1) f[i] = Math.max(d[i], f[i - 1] + gaps[i - 1]);
  if (m) f[m - 1] = Math.min(f[m - 1], hi);
  for (let i = m - 2; i >= 0; i -= 1) f[i] = Math.min(f[i], f[i + 1] - gaps[i]);
  const g = [...d];
  for (let i = m - 2; i >= 0; i -= 1) g[i] = Math.min(d[i], g[i + 1] - gaps[i]);
  if (m) g[0] = Math.max(g[0], lo);
  for (let i = 1; i < m; i += 1) g[i] = Math.max(g[i], g[i - 1] + gaps[i - 1]);
  return { xs: f.map((x, i) => (x + g[i]) / 2), gaps };
}

// ---------------------------------------------------------------------------------------------
// Nodes

/** What a node's kind draws: its shape and the extras round it. An open word: unknown is a plain box. */
const LOOKS = {
  client: { shape: "round" },
  database: { shape: "double" },
  storage: { shape: "double" },
  cache: { fill: "wash" },
  search: { fill: "wash" },
  queue: { slots: 3 },
  worker: { stack: true },
  external: { dash: "dashed" },
  decision: { shape: "diamond" },
  state: { shape: "round" },
  end: { shape: "round", ring: true },
  interface: { stereo: true },
  abstract: { stereo: true },
};

const lookOf = (node) => (Object.hasOwn(LOOKS, node.kind ?? "") ? LOOKS[node.kind] : {});

/**
 * The size of a node and how to draw it. The footprint (w, h) holds everything the node draws: its
 * box, a stack behind it, its note under it. box is where lines meet it, inside the footprint.
 * draw(f, x, y) draws it with the footprint's top left at x, y and returns the box as [x, y, w, h].
 *
 * opts.minW makes the box at least that wide, opts.minH at least that tall, its words where they were.
 */
export function nodeLook(n, ctx, opts = {}) {
  // Classes and states in the system look (look.js): ctx.look says which, with the classes' jobs and trims.
  if (ctx.look) return lookNode(n, ctx, { ...opts, kind: ctx.look.kind, tint: tintOf(n.node, ctx.look.jobs), trim: ctx.look.trims?.get(n.i) });
  const { style: S, measure: m } = ctx;
  const node = n.node;
  const look = lookOf(node);
  const [padX, padY] = S.pad.node;
  const nameSize = S.sizes.label;
  const smallSize = S.sizes.small;
  const one = (text, font, size) => m.text(text, { font, size });
  const label = node.label ?? node.id;
  const named = !n.absent;
  const nameLines = named ? m.wrap(label, { font: "hand", size: nameSize, max: S.wrap.label }) : [""];
  const nameDims = nameLines.map((t) => one(t, "hand", nameSize));
  const stereo = look.stereo && named ? `«${node.kind}»` : null;
  const stereoDim = stereo ? one(stereo, "hand", smallSize) : null;
  const value = node.value !== undefined && named ? String(node.value) : null;
  const valueDim = value !== null ? one(value, "mono", smallSize) : null;
  // A note wraps at a note's width, or under a box wider than that, at the box's width.
  const wrapNote = (max) => (node.note && named ? m.wrap(node.note, { font: "hand", size: S.sizes.note, max }) : null);
  let note = wrapNote(S.wrap.note);
  let noteDims = note ? note.map((t) => one(t, "hand", S.sizes.note)) : [];
  let noteW = Math.max(0, ...noteDims.map((d) => d.w));
  let noteH = noteDims.reduce((s, d) => s + d.h, 0);

  // A picture in place of a box, its name under it.
  if (node.picture) {
    const [pw, ph] = S.min.item;
    const nameW = Math.max(0, ...nameDims.map((d) => d.w));
    const nameH = nameDims.reduce((s, d) => s + d.h, 0);
    const w = Math.max(pw, nameW, noteW);
    const h = ph + S.gap.label + nameH + (note ? S.gap.label + noteH : 0);
    const bodyH = ph + S.gap.label + nameH;
    return {
      w,
      h,
      box: [0, 0, w, bodyH],
      beside: [0, 0],
      under: h - bodyH,
      head: bodyH,
      draw(f, x, y) {
        if (n.absent) {
          f.place(n.key, { box: [x, y, w, bodyH] });
          return [x, y, w, bodyH];
        }
        f.pic(n.key, { x: x + (w - pw) / 2, y, w: pw, h: ph, name: node.picture });
        let top = y + ph + S.gap.label;
        nameLines.forEach((t, i) => {
          f.text(n.key, { x: x + (w - nameDims[i].w) / 2, y: top, text: t, size: nameSize, align: "center", role: "name", color: toneOr(node.tone, "ink") });
          top += nameDims[i].h;
        });
        drawNote(f, n.key, note, noteDims, x + w / 2, y + bodyH + S.gap.label, S);
        return [x, y, w, bodyH];
      },
    };
  }

  const comps = n.compartments.map((c) => compartmentLook(c, ctx, opts));
  const compW = Math.max(0, ...comps.map((c) => c.w));
  const compH = comps.reduce((s, c) => s + c.h, 0);
  const nameW = Math.max(0, ...nameDims.map((d) => d.w));
  const nameH = nameDims.reduce((s, d) => s + d.h, 0);
  const headW = Math.max(nameW, stereoDim?.w ?? 0, valueDim?.w ?? 0);
  const headH = (stereoDim?.h ?? 0) + nameH + (valueDim ? valueDim.h : 0);
  const slots = look.slots ? look.slots * S.gap.line + padX : 0;

  let bw;
  let bh;
  let headTop;
  if (comps.length) {
    bw = Math.max(S.min.box[0], headW + 2 * padX, compW);
    headTop = S.pad.compartment[1];
    bh = headTop + headH + S.pad.compartment[1] + compH;
  } else if (look.shape === "diamond") {
    bw = Math.max(S.min.box[0], 2 * headW + 2 * padX);
    bh = Math.max(S.min.box[1], 2 * headH + 2 * padY);
    headTop = (bh - headH) / 2;
  } else {
    bw = Math.max(S.min.box[0], headW + 2 * padX + slots);
    bh = Math.max(S.min.box[1], headH + 2 * padY);
    headTop = (bh - headH) / 2;
  }
  const ring = look.ring ? S.gap.index : 0;
  bw = Math.max(bw, (opts.minW ?? 0) - 2 * ring);
  bh = Math.max(bh, (opts.minH ?? 0) - 2 * ring);
  bw += 2 * ring;
  bh += 2 * ring;
  // Words stay in the middle of the box as drawn, however much it grew for its lines; over
  // compartments the name stays at the top.
  if (comps.length) headTop += ring;
  else headTop = (bh - headH) / 2;
  const stack = look.stack ? S.line.pair : 0;
  // A note goes under the box, or beside it (opts.note "right" or "left") where lines leave by the
  // box's bottom: there it would sit in the line's way.
  const side = note && (opts.note === "right" || opts.note === "left") ? opts.note : null;
  if (note && !side && bw + stack > S.wrap.note) {
    note = wrapNote(bw + stack);
    noteDims = note.map((t) => one(t, "hand", S.sizes.note));
    noteW = Math.max(0, ...noteDims.map((d) => d.w));
    noteH = noteDims.reduce((s, d) => s + d.h, 0);
  }
  const besideW = side ? S.gap.label + noteW : 0;
  const w = side ? bw + stack + besideW : Math.max(bw + stack, noteW);
  const bx = side === "left" ? besideW : side ? 0 : (w - bw - stack) / 2;
  const by = stack;
  const h = side ? by + Math.max(bh, noteH) : by + bh + (note ? S.gap.label + noteH : 0);

  return {
    w,
    h,
    box: [bx, by, bw, bh],
    beside: side === "left" ? [besideW, 0] : side ? [0, besideW + stack] : [0, stack],
    under: h - by - bh > 0.5 && !side ? h - by - bh : 0,
    head: headTop + headH,
    draw(f, x, y) {
      const X = x + bx;
      const Y = y + by;
      if (n.absent) {
        f.place(n.key, { box: [X, Y, bw, bh] });
        for (const c of n.compartments) {
          f.place(c.key, { box: [X, Y, bw, bh] });
          for (const l of c.lines) f.place(l.key, { box: [X, Y, bw, bh] });
        }
        return [X, Y, bw, bh];
      }
      if (look.stack) {
        f.line(n.key, { pts: [[X + stack, Y], [X + stack, Y - stack], [X + bw + stack, Y - stack], [X + bw + stack, Y + bh - stack], [X + bw, Y + bh - stack]], role: "box" });
      }
      const boxItem = f.box(n.key, { x: X, y: Y, w: bw, h: bh, shape: look.shape ?? "rect", fill: node.tone ?? look.fill, stroke: "ink", dash: look.dash });
      let within = boxItem;
      if (look.ring) within = f.box(n.key, { x: X + ring, y: Y + ring, w: bw - 2 * ring, h: bh - 2 * ring, shape: look.shape ?? "rect", stroke: "ink" });
      if (look.slots) {
        for (let s = 0; s < look.slots; s += 1) {
          const lx = X + bw - (s + 1) * S.gap.line;
          f.line(n.key, { pts: [[lx, Y + 1], [lx, Y + bh - 1]], role: "box" });
        }
      }
      const mid = X + (bw - slots) / 2;
      let top = Y + headTop;
      if (stereo) {
        f.text(n.key, { x: mid - stereoDim.w / 2, y: top, text: stereo, size: smallSize, align: "center", color: "muted", role: "name", within });
        top += stereoDim.h;
      }
      const nameRole = comps.length ? "name" : "words";
      nameLines.forEach((t, i) => {
        f.text(n.key, { x: mid - nameDims[i].w / 2, y: top, text: t, size: nameSize, align: "center", role: nameRole, within });
        top += nameDims[i].h;
      });
      if (value !== null) {
        f.text(n.key, { x: mid - valueDim.w / 2, y: top, text: value, size: smallSize, align: "center", font: "mono", role: "words", within });
        top += valueDim.h;
      }
      if (comps.length) {
        top += S.pad.compartment[1];
        f.head(n.key, [X, Y, bw, top - Y]);
        comps.forEach((c) => {
          c.draw(f, X, top, bw, within);
          top += c.h;
        });
      }
      if (side === "right") drawNote(f, n.key, note, noteDims, X + bw + stack + S.gap.label, Y, S, "start");
      else if (side === "left") drawNote(f, n.key, note, noteDims, X - S.gap.label, Y, S, "end");
      else drawNote(f, n.key, note, noteDims, X + bw / 2, Y + bh + S.gap.label, S);
      return [X, Y, bw, bh];
    },
  };
}

const toneOr = (tone, otherwise) => tone ?? otherwise;

/** A note's lines from `top` down: centred on x, or starting at x, or ending at x. */
function drawNote(f, key, note, dims, x, top, S, align = "center") {
  if (!note) return;
  let y = top;
  note.forEach((t, i) => {
    const left = align === "start" ? x : align === "end" ? x - dims[i].w : x - dims[i].w / 2;
    f.text(key, { x: left, y, text: t, size: S.sizes.note, align, color: "muted", role: "words" });
    y += dims[i].h;
  });
}

/**
 * A heading's pieces, the places it may break (figure.json layout.compartments): at a space, which is dropped, and after an
 * underscore, which stays at the end of its line. spaced says a piece starts a new word.
 */
export function headingPieces(text) {
  const out = [];
  String(text)
    .split(" ")
    .filter((w) => w !== "")
    .forEach((word) => {
      const pieces = word.match(/[^_]*_+|[^_]+$/g) ?? [word];
      pieces.forEach((p, i) => out.push({ text: p, spaced: i === 0 && out.length > 0 }));
    });
  return out.length ? out : [{ text: String(text), spaced: false }];
}

/** A heading in lines no wider than max where its pieces allow, filled in turn. */
export function headingWrap(text, max, width) {
  const lines = [];
  for (const piece of headingPieces(text)) {
    const last = lines.length - 1;
    const joined = last >= 0 ? lines[last] + (piece.spaced ? " " : "") + piece.text : null;
    if (joined !== null && width(joined) <= max) lines[last] = joined;
    else lines.push(piece.text);
  }
  return lines;
}

/**
 * A compartment: a rule across the box, its title, the headings of its columns, then its lines. A
 * line holds text or cells, with its badge before it and its sub, ref and note after it. A compartment
 * the layout left out (c.dropped) takes no room and holds its places on its upper edge. With opts.lineMax, a
 * line wider than that wraps its note under itself, at the note's own left edge, when that makes it fit.
 */
function compartmentLook(c, ctx, opts = {}) {
  const { style: S, measure: m } = ctx;
  const comp = c.comp;
  if (c.dropped) {
    return {
      w: 0,
      h: 0,
      draw(f, x, y, bw) {
        f.place(c.key, { box: [x, y, bw, 0] });
        for (const l of c.lines) f.place(l.key, { box: [x, y, bw, 0] });
      },
    };
  }
  const size = S.sizes.small;
  const [cpx, cpy] = S.pad.compartment;
  const gap = S.gap.label;
  const colGap = 2 * S.pad.cell[0];
  const one = (text, font) => m.text(text, { font, size });
  const rowH = Math.max(one("", "mono").h, one("", "hand").h);
  const title = comp.title && !c.absent ? comp.title : null;
  const titleDim = title ? one(title, "hand") : null;
  const columns = Array.isArray(comp.columns) && !c.absent ? comp.columns : null;

  // Column widths: the widest heading or cell in each column. When the figure is laid narrower (ctx.headings "wrap",
  // figure.json layout.compartments), a heading wraps at a space or after an underscore, so a column is as wide as its
  // widest cell or the widest piece of its heading.
  const colW = [];
  const wrapHeadings = columns && ctx.headings === "wrap";
  if (columns) columns.forEach((t, i) => (colW[i] = Math.max(colW[i] ?? 0, wrapHeadings ? Math.max(0, ...headingPieces(t).map((p) => one(p.text, "hand").w)) : one(t, "hand").w)));
  for (const l of c.lines) {
    if (l.absent || !Array.isArray(l.line.cells)) continue;
    l.line.cells.forEach((t, i) => (colW[i] = Math.max(colW[i] ?? 0, one(t, "mono").w)));
  }
  const cellsW = colW.length ? colW.reduce((s, w) => s + w, 0) + colGap * (colW.length - 1) : 0;
  const headingLines = columns ? columns.map((t, i) => (wrapHeadings ? headingWrap(t, colW[i], (p) => one(p, "hand").w) : [t])) : [];
  const headingsH = columns ? rowH * Math.max(1, ...headingLines.map((lines) => lines.length)) : 0;

  // figure.json open.badge: a word not in its list is no badge.
  const badgeText = (line) => (FORMAT.open.badge.words.includes(line.badge) ? line.badge.toUpperCase() : null);
  const rows = c.lines.map((l) => {
    if (l.absent) return { l, pieces: [], w: 0 };
    const line = l.line;
    const pieces = [];
    const badge = badgeText(line);
    if (badge) pieces.push({ text: badge, font: "hand", color: "muted", lead: true });
    if (Array.isArray(line.cells)) pieces.push({ cells: line.cells, w: cellsW });
    else if (line.text !== undefined) pieces.push({ text: line.text, font: "mono", color: line.tone ?? "ink" });
    if (line.sub) pieces.push({ text: line.sub, font: "mono", color: "muted" });
    if (line.ref) pieces.push({ text: `→ ${line.ref}`, font: "hand", color: "muted" });
    if (line.note) pieces.push({ text: line.note, font: "hand", color: "muted" });
    for (const p of pieces) if (p.text !== undefined) p.w = one(p.text, p.font).w;
    const w = pieces.reduce((s, p) => s + p.w, 0) + gap * Math.max(0, pieces.length - 1);
    return { l, pieces, w, lines: 1 };
  });
  const badgeRoom = Math.max(0, ...rows.map((r) => (r.pieces[0]?.lead ? r.pieces[0].w + gap : 0)));
  // A row's badge takes the widest badge's room, as it is drawn, so a narrow badge beside a wide one can't push its row out.
  const rowW = (r) => (r.pieces[0]?.lead ? r.w - r.pieces[0].w - (r.pieces.length > 1 ? gap : 0) + badgeRoom : r.w + badgeRoom);
  // A line too wide for opts.lineMax wraps its note under itself, if the rest of the line leaves the note room for its longest word.
  if (opts.lineMax) {
    const room = opts.lineMax - 2 * cpx;
    for (const r of rows) {
      const p = r.pieces[r.pieces.length - 1];
      if (!p || p.text === undefined || p.text !== r.l.line.note || r.pieces.length < 2 || rowW(r) <= room) continue;
      const rest = rowW(r) - p.w - gap;
      const longest = Math.max(0, ...p.text.split(/\s+/).map((word) => one(word, p.font).w));
      if (room - rest < Math.max(longest, 6 * size)) continue;
      const lines = m.wrap(p.text, { font: p.font, size, max: room - rest });
      if (lines.length < 2) continue;
      r.noteLines = lines;
      r.lines = lines.length;
      r.w = r.w - p.w + Math.max(...lines.map((t) => one(t, p.font).w));
    }
  }
  const headW = Math.max(titleDim?.w ?? 0, columns ? cellsW + badgeRoom : 0);
  const w = 2 * cpx + Math.max(headW, ...rows.map(rowW), 0);
  const h = cpy + (titleDim ? titleDim.h : 0) + headingsH + rows.reduce((sum, r) => sum + r.lines * rowH, 0) + cpy;

  return {
    w,
    h,
    draw(f, x, y, bw, within) {
      if (c.absent) {
        f.place(c.key, { box: [x, y, bw, h] });
        for (const l of c.lines) f.place(l.key, { box: [x, y, bw, h] });
        return;
      }
      f.line(c.key, { pts: [[x, y], [x + bw, y]], stroke: "muted" });
      // Its place is its band of the box, not its divider alone, so a mark on it has room.
      f.place(c.key, { box: [x, y, bw, h] });
      let top = y + cpy;
      if (titleDim) {
        f.text(c.key, { x: x + cpx, y: top, text: title, size, color: "muted", role: "name", within });
        top += titleDim.h;
      }
      const colX = [];
      let cx = x + cpx + badgeRoom;
      colW.forEach((cw, i) => {
        colX[i] = cx;
        cx += cw + colGap;
      });
      if (columns) {
        headingLines.forEach((lines, i) => lines.forEach((t, k) => t !== "" && f.text(c.key, { x: colX[i], y: top + k * rowH, text: t, size, color: "muted", role: "name", within })));
        top += headingsH;
      }
      for (const r of rows) {
        if (r.l.absent) {
          f.place(r.l.key, { box: [x + cpx, top, bw - 2 * cpx, rowH] });
          top += rowH;
          continue;
        }
        let px = x + cpx + (r.pieces[0]?.lead ? 0 : badgeRoom);
        let drew = false;
        for (const p of r.pieces) {
          if (p.cells) {
            p.cells.forEach((t, i) => {
              if (t === "") return;
              f.text(r.l.key, { x: colX[i], y: top, text: t, size, font: "mono", color: r.l.line.tone ?? "ink", within });
              drew = true;
            });
            px = colX.length ? colX[colX.length - 1] + colW[colW.length - 1] + gap : px;
            continue;
          }
          if (r.noteLines && p.text === r.l.line.note) {
            r.noteLines.forEach((t, k) => f.text(r.l.key, { x: px, y: top + k * rowH, text: t, size, font: p.font, color: p.color, within }));
            drew = true;
          } else if (p.text !== "") {
            f.text(r.l.key, { x: px, y: top, text: p.text, size, font: p.font, color: p.color, within });
            drew = true;
          }
          px += p.lead ? badgeRoom : p.w + gap;
        }
        if (!drew) f.place(r.l.key, { box: [x + cpx, top, bw - 2 * cpx, rowH] });
        top += r.lines * rowH;
      }
    },
  };
}

// ---------------------------------------------------------------------------------------------
// Lines

/**
 * The ends and dash of an edge. In classes the kind says it: a filled diamond on the owner for
 * owns, a hollow one for holds, a hollow triangle on the parent for implements and extends, dashes
 * for implements and uses. Elsewhere a line has an arrow when the style is directed.
 */
export function endsOf(edge, styleName, directed) {
  let start = null;
  let end = directed ? "arrow" : null;
  let dash = edge.async ? "dashed" : undefined;
  if (styleName === "classes") {
    start = null;
    end = "arrow";
    if (edge.kind === "owns") [start, end] = ["diamond", null];
    else if (edge.kind === "holds") [start, end] = ["hollow-diamond", "arrow"];
    else if (edge.kind === "implements" || edge.kind === "extends") end = "hollow-triangle";
    if (edge.kind === "implements" || edge.kind === "uses") dash = "dashed";
  }
  return { start, end, dash };
}

/** Whether lines of this style point (system, flow, states and classes always do; ring and free when directed says so). */
export function directedOf(styleName, net) {
  if (styleName === "tables") return false;
  if (styleName === "ring" || styleName === "free") return net.directed === true;
  return true;
}

/**
 * A line's words as they are drawn: wrapped in balanced lines to the edge width, with the block's
 * width and height. Every layout sizes the room it keeps for words from this, so the room fits them.
 */
export function edgeWords(text, ctx) {
  // In the system look (ctx.look) a line's words are Excalifont at the system diagrams' size.
  const font = ctx.look ? "sketch" : "hand";
  const size = ctx.look ? ctx.style.system.sizes.edge : ctx.style.sizes.small;
  const max = ctx.look ? ctx.style.system.wrap.edge : ctx.style.wrap.edge;
  const lines = ctx.measure.wrap(text, { font, size, max }).map((t) => ({ text: t, ...ctx.measure.text(t, { font, size }) }));
  return { text, lines, w: Math.max(0, ...lines.map((l) => l.w)), h: lines.reduce((s, l) => s + l.h, 0) };
}

/** The words an edge shows beside it, and its count at its far end. */
export function edgeTexts(e, ctx) {
  const out = {};
  if (e.edge.label) out.label = edgeWords(e.edge.label, ctx);
  if (e.edge.many) out.many = edgeWords(e.edge.many, ctx);
  return out;
}

/** Of a line's words, how much more than their own line's distance another line or a box must keep at least. */
export const NEARER = 4;

/**
 * How far another line keeps from a line's words that are `own` from their own line: twice as far
 * and NEARER more at least, so that of two lines in parallel the words plainly name the nearer.
 */
export const otherGap = (own) => Math.max(own + NEARER, 2 * own);

/**
 * Puts a line's words beside one straight run of it, where they read as that line's: on no line,
 * their own included, and on no box or other words. Best is a place where every other line keeps
 * apart from them (twice their own line's distance), and the clearance at least, with the words along their
 * run (within its two ends); then such a place past the run's ends; then one that is only nearer
 * their own line than any other. Of the places in a tier, the one most open to other lines (up to
 * twice the clearance) wins. Any of these is clean. A layout whose words found no clean place makes
 * more room and lays out again; the place it falls back on meanwhile keeps the words off every line.
 */
export class Placer {
  /** clear: how far other lines and boxes keep from clean words at least. */
  constructor(clear = 0) {
    this.rects = [];
    this.segs = [];
    this.walls = [];
    this.clear = clear;
  }

  /** Edges no words may cross: a group's box. */
  wall(pts) {
    for (const s of segmentsOf(pts)) this.walls.push(s);
  }

  /** A rect no words may sit on. */
  block(rect) {
    this.rects.push(rect);
  }


  lines(owner, pts) {
    for (const s of segmentsOf(pts)) this.segs.push({ owner, s });
  }

  /**
   * Top left of a w × h rect centred on one of `centres` ([cx, cy, along?]: along says the words lie
   * within their run's ends), whether the place is clean, and `on` when the words could only go on a
   * line. The first `planned` centres were worked out with the lines round them in mind (a loop's):
   * they are taken first while they are clean. further() gives places to try when none of `centres`
   * is off every line.
   */
  place(owner, { w, h }, centres, planned = 0, further = null) {
    const cap = 2 * this.clear;
    const look = (r) => {
      if (this.rects.some((o) => hit(r, o))) return null;
      const grown = inflate(r, 1);
      if (this.walls.some((s) => segmentHits(s, grown))) return null;
      let own = Infinity;
      let through = false;
      for (const { owner: o, s } of this.segs) {
        if (o !== owner) continue;
        if (segmentHits(s, grown)) through = true;
        own = Math.min(own, rectToSegment(r, s));
      }
      // Other lines are measured as far as they matter: the most open counted, or how far apart their own line's distance asks.
      let other = Math.max(cap, own === Infinity ? 0 : otherGap(own));
      for (const { owner: o, s } of this.segs) {
        if (o === owner) continue;
        const [p, q] = s;
        if (Math.min(p[0], q[0]) > r[0] + r[2] + other || Math.max(p[0], q[0]) < r[0] - other || Math.min(p[1], q[1]) > r[1] + r[3] + other || Math.max(p[1], q[1]) < r[1] - other) continue;
        if (segmentHits(s, grown)) through = true;
        other = Math.min(other, rectToSegment(r, s));
      }
      return { through, own, other };
    };
    const tiers = [[], [], [], []];
    const consider = (list, first) => {
      for (const [cx, cy, along] of list) {
        const r = [cx - w / 2, cy - h / 2, w, h];
        const got = look(r);
        if (!got || got.through) continue;
        // Words of no line drawn yet are clean anywhere off every line.
        const clean = got.own === Infinity || got.other >= Math.max(this.clear, otherGap(got.own));
        if (clean && first) return r;
        const tier = clean ? (along ? 0 : 1) : got.other >= got.own + 1 ? 2 : 3;
        tiers[tier].push({ r, other: got.other, miss: Math.max(0, got.own + 1 - got.other) });
        if (tier === 0 && got.other >= cap - 0.5) return r;
      }
      return null;
    };
    const take = (rect, clean, miss = 0) => {
      this.rects.push(rect);
      return { at: [rect[0], rect[1]], clean, miss };
    };
    if (planned) {
      const r = consider(centres.slice(0, planned), true);
      if (r) return take(r, true);
      tiers.forEach((t) => (t.length = 0));
    }
    const quick = consider(centres, false);
    if (quick) return take(quick, true);
    // With no place off every line, places further out, when the layout gives them.
    if (!tiers.some((t) => t.length) && further) {
      const far = consider(further(), false);
      if (far) return take(far, true);
    }
    for (const [i, tier] of tiers.entries()) {
      if (!tier.length) continue;
      // The most open place of the first tier that has one; in the last, the one another line comes least nearer.
      const best = tier.reduce((a, b) => (i < 3 ? b.other > a.other + 0.5 : b.miss < a.miss - 0.5) ? b : a);
      return take(best.r, i < 3, best.miss);
    }
    const [cx, cy] = centres[0];
    return { ...take([cx - w / 2, cy - h / 2, w, h], false, Infinity), on: true };
  }
}

/**
 * Where words may sit beside a polyline: beside an upright stretch, above or below a level one,
 * to either side of a slanted one; the longest stretches first, the middle of each first, then
 * flush with either end. Each place says whether the words lie within the stretch's ends.
 */
export function besideLine(pts, { w, h }, gap) {
  const stretches = segmentsOf(pts)
    .map((s) => ({ s, len: Math.hypot(s[1][0] - s[0][0], s[1][1] - s[0][1]) }))
    .sort((a, b) => b.len - a.len);
  const out = [];
  for (const { s, len } of stretches) {
    if (len < 1) continue;
    const [p, q] = s;
    const dx = (q[0] - p[0]) / len;
    const dy = (q[1] - p[1]) / len;
    const upright = Math.abs(dx) < 1e-6;
    const level = Math.abs(dy) < 1e-6;
    // How long the words are along the stretch, and where along it their middle may go.
    const extent = upright ? h : level ? w : 0;
    const ts = [0.5, 0.35, 0.65, 0.2, 0.8];
    if (extent && extent + 2 * gap < len) ts.push((extent / 2 + gap) / len, 1 - (extent / 2 + gap) / len);
    for (const t of ts) {
      const x = p[0] + (q[0] - p[0]) * t;
      const y = p[1] + (q[1] - p[1]) * t;
      const along = extent ? Math.min(t, 1 - t) * len >= extent / 2 : len >= Math.max(w, h);
      if (upright) out.push([x + w / 2 + gap, y, along], [x - w / 2 - gap, y, along]);
      else if (level) out.push([x, y - h / 2 - gap, along], [x, y + h / 2 + gap, along]);
      else {
        // Off the line by the rect's own half extent across the line's normal.
        const nx = -dy;
        const ny = dx;
        const reach = Math.abs(nx) * (w / 2) + Math.abs(ny) * (h / 2) + gap;
        out.push([x + nx * reach, y + ny * reach, along], [x - nx * reach, y - ny * reach, along]);
      }
    }
  }
  return out;
}

/** Where a count sits: beside the line just before its far end, clear of the arrowhead; then further back along it. */
export function besideEnd(pts, { w, h }, arrow, gap) {
  const tip = pts[pts.length - 1];
  const before = pts[pts.length - 2];
  const len = Math.max(Math.hypot(tip[0] - before[0], tip[1] - before[1]), 1e-9);
  const dx = (tip[0] - before[0]) / len;
  const dy = (tip[1] - before[1]) / len;
  const out = [];
  const room = Math.hypot(tip[0] - before[0], tip[1] - before[1]);
  // Half the words' length along the line: their height beside an upright line, their width beside a level one.
  const half = Math.abs(dx) * (w / 2) + Math.abs(dy) * (h / 2);
  const steps = [arrow + half, arrow + 2 * half + gap];
  for (let more = steps[1] + half + gap; more + half <= room; more += half + gap) steps.push(more);
  for (const along of steps) {
    const x = tip[0] - dx * along;
    const y = tip[1] - dy * along;
    const nx = -dy;
    const ny = dx;
    const reach = Math.abs(nx) * (w / 2) + Math.abs(ny) * (h / 2) + gap;
    out.push([x + nx * reach, y + ny * reach], [x - nx * reach, y - ny * reach]);
  }
  return out;
}

// ---------------------------------------------------------------------------------------------
// Drawing a laid-out network

/**
 * Draws a network whose places a style has worked out, and finishes nothing: it returns the frame.
 *
 *   at        node index -> [x, y] of its look's footprint
 *   looks     node index -> nodeLook
 *   routes    edge index -> points, for each edge drawn as a line
 *   loops     edge index -> {pts, words: [[cx, cy], ...]} for a loop to its own node
 *   ends      edge -> endsOf
 *   extras    rects the words must keep clear of (a start dot)
 *   decorate  functions (f) that draw more items, after the lines and before the nodes
 *
 * Returns {f, clean, unclean: [edge index whose words found no clear place]}.
 */
export function drawNetwork(resolved, model, ctx, { at, looks, routes, loops = new Map(), ends, extras = [], decorate = [] }) {
  const S = ctx.style;
  const f = frame(resolved, ctx);
  const sp = spacing(S, "system");
  const small = S.sizes.small;
  const nodeBoxes = new Map();
  const footprints = new Map();
  model.nodes.forEach((n) => {
    const look = looks[n.i];
    const [x, y] = at[n.i];
    footprints.set(n.i, [x, y, look.w, look.h]);
    nodeBoxes.set(n.i, [x + look.box[0], y + look.box[1], look.box[2], look.box[3]]);
  });

  // Groups: a dashed box round their nodes, its label at its top left inside it. A box holds its own
  // nodes and no other: where the nodes a style placed can't all be boxed without another inside,
  // the group is drawn as several boxes, each round members that can be, and each labelled.
  const groupHead = ctx.measure.text("", { font: "hand", size: small }).h;
  const padded = (u) => [u[0] - sp.groupPad, u[1] - sp.groupPadMain - groupHead, u[2] + 2 * sp.groupPad, u[3] + 2 * sp.groupPadMain + groupHead];
  const groupRects = [];
  // What a member brings into its group's box: all it draws, with its loops and their words.
  const extent = new Map(model.nodes.map((n) => [n.i, [footprints.get(n.i)]]));
  for (const e of model.edges) {
    if (e.from === undefined || e.from !== e.to) continue;
    const pts = loops.get(e.i)?.pts ?? routes.get(e.i);
    if (!pts) continue;
    extent.get(e.from).push(...pts.map(([x, y]) => [x, y, 0, 0]));
    const d = edgeTexts(e, ctx).label;
    for (const [cx, cy] of d ? (loops.get(e.i)?.words ?? []).slice(0, 1) : []) extent.get(e.from).push([cx - d.w / 2, cy - d.h / 2, d.w, d.h]);
  }
  const reach = (vs) => unionOf(vs.flatMap((v) => extent.get(v)));
  // Words a loop has a fixed place for, which a group's label keeps clear of.
  const loopWords = model.edges.flatMap((e) => {
    const d = edgeTexts(e, ctx).label;
    return d ? (loops.get(e.i)?.words ?? []).slice(0, 1).map(([cx, cy]) => [cx - d.w / 2, cy - d.h / 2, d.w, d.h]) : [];
  });
  for (const g of model.groups) {
    if (!g.members.length || g.absent) continue;
    // A box may not reach a node outside it, even one of the group's own in another of its boxes.
    const holdsOnly = (vs) => !model.nodes.some((n) => !vs.includes(n.i) && hit(padded(reach(vs)), footprints.get(n.i)));
    const clusters = g.members.map((v) => [v]);
    for (let merged = true; merged; ) {
      merged = false;
      for (let a = 0; a < clusters.length && !merged; a += 1) {
        for (let b = a + 1; b < clusters.length && !merged; b += 1) {
          if (!holdsOnly([...clusters[a], ...clusters[b]])) continue;
          clusters[a].push(...clusters.splice(b, 1)[0]);
          merged = true;
        }
      }
    }
    const dim = ctx.measure.text(g.group.label, { font: "hand", size: small });
    const crossed = (r) => [...routes.values(), ...[...loops.values()].map((l) => l.pts)].some((pts) => segmentsOf(pts).some((sg) => segmentHits(sg, inflate(r, 1))));
    for (const members of clusters) {
      const rect = padded(reach(members));
      // Its label at the top left inside it; else further right along its top where no line crosses;
      // else just above the box, or just under it.
      const xs = [rect[0] + sp.groupPad, rect[0] + rect[2] - sp.groupPad - dim.w];
      for (let x = rect[0] + sp.groupPad + dim.w / 2; x < rect[0] + rect[2] - sp.groupPad - dim.w; x += dim.w / 2) xs.push(x);
      const ys = [rect[1] + sp.groupPadMain / 2, rect[1] - S.gap.label - dim.h, rect[1] + rect[3] + S.gap.label];
      const spots = ys.flatMap((y) => xs.map((x) => [x, y, dim.w, dim.h]));
      const within = (r, b) => r[0] >= b[0] && r[1] >= b[1] && r[0] + r[2] <= b[0] + b[2] && r[1] + r[3] <= b[1] + b[3];
      const taken = (r) => [...footprints.values(), ...loopWords].some((b) => hit(r, b)) || groupRects.some((o) => hit(r, o.words) || (hit(r, o.rect) && !within(r, o.rect)));
      groupRects.push({ g, rect, words: spots.find((r) => !crossed(r) && !taken(r)) ?? spots[0] });
    }
  }

  // Where each line's words go.
  const placer = new Placer(S.gap.label + 2);
  for (const b of nodeBoxes.values()) placer.block(inflate(b, 2));
  // The lines a node draws on its box (a compartment's rule, a stack, a queue's slots) are lines words keep from too.
  model.nodes.forEach((n) => {
    const drawsOn = { line: (key, { pts }) => placer.lines(`node:${n.i}`, pts), box() {}, text() {}, place() {}, head() {}, pic() {} };
    looks[n.i].draw(drawsOn, at[n.i][0], at[n.i][1]);
  });
  for (const b of footprints.values()) placer.block(b);
  for (const { words, rect } of groupRects) {
    placer.block(inflate(words, 2));
    // Words sit inside a group's box or outside it, never across its edge.
    placer.wall([[rect[0], rect[1]], [rect[0] + rect[2], rect[1]], [rect[0] + rect[2], rect[1] + rect[3]], [rect[0], rect[1] + rect[3]], [rect[0], rect[1]]]);
  }
  for (const r of extras) placer.block(r);
  const drawn = [];
  for (const e of model.edges) {
    const pts = routes.get(e.i) ?? loops.get(e.i)?.pts;
    if (!pts) continue;
    placer.lines(e.i, pts);
    drawn.push({ e, pts });
    // In the look a head is drawn by hand and wider than its line: words keep off it as off a box.
    if (ctx.look) {
      const { start, end } = ends(e.edge);
      for (const [tip, before] of [start ? [pts[0], pts[1]] : null, end ? [pts[pts.length - 1], pts[pts.length - 2]] : null].filter(Boolean)) {
        const len = Math.hypot(tip[0] - before[0], tip[1] - before[1]) || 1;
        const reach = Math.min(len, S.line.arrow + 4);
        const base = [tip[0] + ((before[0] - tip[0]) * reach) / len, tip[1] + ((before[1] - tip[1]) * reach) / len];
        placer.block(inflate([Math.min(tip[0], base[0]), Math.min(tip[1], base[1]), Math.abs(tip[0] - base[0]), Math.abs(tip[1] - base[1])], S.line.arrow / 2 + 2));
      }
    }
  }
  const unclean = [];
  const onLines = [];
  let miss = 0;
  const words = [];
  // Words with a planned place (a loop's) go first: their room was kept for them, and other words can move.
  const planFirst = [...drawn].sort((a, b) => (loops.get(b.e.i)?.words?.length ? 1 : 0) - (loops.get(a.e.i)?.words?.length ? 1 : 0));
  for (const { e, pts } of planFirst) {
    const t = edgeTexts(e, ctx);
    for (const which of ["many", "label"]) {
      const d = t[which];
      if (!d) continue;
      // A loop's words have their own places first; failing those, anywhere beside the loop.
      const planned = which === "many" ? [] : (loops.get(e.i)?.words ?? []);
      const centres = which === "many" ? besideEnd(pts, d, sp.arrow, S.gap.index) : [...planned, ...besideLine(pts, d, S.gap.label)];
      const further = () => [1, 2, 3].flatMap((k) => (which === "many" ? besideEnd(pts, d, sp.arrow, S.gap.index + k * S.gap.line) : besideLine(pts, d, S.gap.label + k * S.gap.line)));
      const got = placer.place(e.i, d, centres, planned.length, further);
      if (!got.clean && !unclean.includes(e.i)) unclean.push(e.i);
      if (got.on && !onLines.includes(e.i)) onLines.push(e.i);
      if (!got.on) miss += got.miss;
      words.push({ e, d, at: got.at, w: d.w, h: d.h, align: alignBeside(pts, [got.at[0], got.at[1], d.w, d.h]) });
    }
  }

  // The title, over everything else.
  const look = ctx.look ? { title: S.system.sizes.title, edge: S.system.sizes.edge, gap: S.system.gap.title } : null;
  if (model.title) {
    const all = [...footprints.values(), ...groupRects.map((g) => g.rect), ...words.map((w) => [w.at[0], w.at[1], w.w, w.h]), ...extras];
    for (const { pts } of drawn) for (const [x, y] of pts) all.push([x, y, 0, 0]);
    const u = all.length ? unionOf(all) : [0, 0, 0, 0];
    const dim = ctx.measure.text(model.title.text, { font: look ? "sketch" : "hand", size: look?.title ?? S.sizes.title });
    if (look) f.text(model.title.key, { x: u[0], y: u[1] - look.gap - dim.h, text: model.title.text, size: look.title, font: "sketch", color: "pen", role: "name" });
    else f.text(model.title.key, { x: u[0], y: u[1] - S.gap.title - dim.h, text: model.title.text, size: S.sizes.title, role: "name" });
  } else if (model.titleKey) {
    const first = [...footprints.values()][0] ?? [0, 0, 0, 0];
    f.place(model.titleKey, { box: [first[0], first[1], 0, 0] });
  }

  for (const { g, rect, words: wr } of groupRects) {
    f.box(g.key, { x: rect[0], y: rect[1], w: rect[2], h: rect[3], shape: "round", stroke: g.group.tone ?? "muted", dash: "dashed" });
    f.text(g.key, { x: wr[0], y: wr[1], text: g.group.label, size: small, color: "muted", role: "name" });
  }
  for (const g of model.groups) {
    if (groupRects.some((r) => r.g === g)) continue;
    const boxes = g.members.map((v) => footprints.get(v));
    f.place(g.key, { box: boxes.length ? unionOf(boxes) : [0, 0, 0, 0] });
  }
  // In the look a line is drawn by hand in the pen, or in the colour its ends ask for (a way back in grey).
  for (const { e, pts } of drawn) {
    const { start, end, dash, stroke } = ends(e.edge);
    const curved = (loops.has(e.i) && !loops.get(e.i).straight) || undefined;
    if (look) f.line(e.key, { pts, start, end, dash, stroke: e.edge.tone ?? stroke ?? "pen", curved, sketch: true });
    else f.line(e.key, { pts, start, end, dash, stroke: e.edge.tone ?? "ink", curved });
  }
  for (const w of words) {
    let y = w.at[1];
    const colour = look ? (w.e.edge.tone ?? ends(w.e.edge).stroke ?? "pen") : "muted";
    for (const line of w.d.lines) {
      const x = w.align === "start" ? w.at[0] : w.align === "end" ? w.at[0] + w.w - line.w : w.at[0] + (w.w - line.w) / 2;
      if (look) f.text(w.e.key, { x, y, text: line.text, size: look.edge, font: "sketch", color: colour, align: w.align });
      else f.text(w.e.key, { x, y, text: line.text, size: small, color: "muted", align: w.align });
      y += line.h;
    }
  }
  for (const draw of decorate) draw(f);

  // Nodes, over the lines.
  for (const n of model.nodes) looks[n.i].draw(f, at[n.i][0], at[n.i][1]);

  // A line that is not drawn holds a place at its first end, so the Laid still names it.
  for (const e of model.edges) {
    if (drawn.some((d) => d.e === e)) continue;
    const b = nodeBoxes.get(e.from) ?? nodeBoxes.get(e.to) ?? [...footprints.values()][0] ?? [0, 0, 0, 0];
    f.place(e.key, { box: [b[0] + b[2] / 2, b[1] + b[3] / 2, 0, 0] });
  }
  return { f, clean: unclean.length === 0, unclean, onLines, miss, nodeBoxes };
}

/**
 * How the lines of words placed at r line up: toward the upright stretch of their line they stand
 * beside (start when the line is on their left, end when on their right), else centred.
 */
function alignBeside(pts, r) {
  let near = null;
  for (const s of segmentsOf(pts)) {
    const d = rectToSegment(r, s);
    if (!near || d < near.d) near = { d, s };
  }
  if (!near) return "center";
  const [p, q] = near.s;
  if (Math.abs(p[0] - q[0]) > 0.5) return "center";
  return p[0] <= r[0] ? "start" : p[0] >= r[0] + r[2] ? "end" : "center";
}

/**
 * Of a layout's attempts, the one to keep: the first whose words all found a clean place, else the
 * one with fewest words on a line, then the least by which other lines come nearer words than their
 * own, then fewest not clean, the earliest on a tie, since later attempts only add room.
 */
export function bestAttempt(attempts) {
  let best = null;
  const worse = (a, b) => a.onLines.length - b.onLines.length || a.miss - b.miss || a.unclean.length - b.unclean.length;
  for (const a of attempts) {
    if (a.clean) return a;
    if (!best || worse(a, best) < 0) best = a;
  }
  return best;
}

export function unionOf(boxes) {
  let [x0, y0, x1, y1] = [Infinity, Infinity, -Infinity, -Infinity];
  for (const [x, y, w, h] of boxes) {
    x0 = Math.min(x0, x);
    y0 = Math.min(y0, y);
    x1 = Math.max(x1, x + w);
    y1 = Math.max(y1, y + h);
  }
  return [x0, y0, x1 - x0, y1 - y0];
}

/** The widest a room lets a figure be (formats/figure.json limits width), or Infinity. */
export function roomWidth(limits, room) {
  const entry = limits?.list?.find((l) => l.id === "width");
  const value = entry?.[room];
  return typeof value === "number" && value > 0 ? value : Infinity;
}
