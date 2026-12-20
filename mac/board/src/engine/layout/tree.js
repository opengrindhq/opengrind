// Lays out a tree, binary or general, down or across.
//
// A tidy layout: each subtree is packed against its left neighbour by its outline, level by level,
// and a parent sits over the middle of its children, so a lopsided tree stays narrow and no two
// nodes ever meet. A binary node with one child keeps an empty place on the other side, so a left
// child always reads as left. The words on an edge sit in the band above the child, on the side
// of its line away from the parent, and count in the outline like a node does; so does the foot of
// every line, so no words sit where another line lands. Where a line leaning in from further away
// would still cross words, that band is made deeper until it clears them.
//
// The work is done on two axes: u runs along siblings and v along depth. Down, u is x; across, u is y.

import { frame } from "./frame.js";

/** A JSON pointer into `figure`. */
function pointer(figure, path) {
  let node = figure;
  for (const piece of path.split("/").slice(1)) node = node?.[piece.replace(/~1/g, "/").replace(/~0/g, "~")];
  return node;
}

/** The figure's name: its title, or its id with hyphens as spaces. */
const titleOf = (figure) => figure.title ?? figure.id.replace(/-/g, " ");

/** Draws the title over everything drawn so far, wrapped to the drawing's width. */
function drawTitle(f, resolved) {
  const part = resolved.parts.find((p) => p.kind === "title");
  if (!part) return;
  const { style } = f;
  const body = f.bounds() ?? [0, 0, 0, 0];
  const size = style.sizes.title;
  const text = part.absent ? "" : titleOf(resolved.figure);
  const lines = f.measure.wrap(text, { font: "hand", size, max: Math.max(body[2], style.wrap.note) });
  const h = lines.length * f.measure.text("", { font: "hand", size }).h;
  if (part.absent || !text) {
    f.place(part.key, { box: [body[0], body[1] - h - style.gap.title, 0, h] });
    return;
  }
  f.words(part.key, { x: body[0], y: body[1] - h - style.gap.title, max: Math.max(body[2], style.wrap.note), text, size, role: "name" });
}

/** A side of a box, as a point: top, right, bottom or left middle. */
const sideOf = ([x, y, w, h], side) => ({ top: [x + w / 2, y], right: [x + w, y + h / 2], bottom: [x + w / 2, y + h], left: [x, y + h / 2] })[side];

/** Whether the segment a-b passes through box [u, v, w, h], kept a pixel clear of its edge. */
function through(a, b, [u, v, w, h]) {
  const [u0, v0, u1, v1] = [u - 1, v - 1, u + w + 1, v + h + 1];
  let t0 = 0;
  let t1 = 1;
  const d = [b[0] - a[0], b[1] - a[1]];
  for (const [p, q] of [[-d[0], a[0] - u0], [d[0], u1 - a[0]], [-d[1], a[1] - v0], [d[1], v1 - a[1]]]) {
    if (p === 0) {
      if (q < 0) return false;
    } else if (p < 0) t0 = Math.max(t0, q / p);
    else t1 = Math.min(t1, q / p);
  }
  return t1 - t0 > 1e-9;
}

/**
 * Packs outlines side by side. Each outline is {rows: [[lo, hi] | null]} from a common first row,
 * relative to its own centre. Returns each one's offset, the first at 0.
 */
function pack(outlines, gap) {
  const offsets = [];
  const right = [];
  outlines.forEach((outline, k) => {
    let at = 0;
    if (k > 0) {
      at = -Infinity;
      outline.rows.forEach((row, r) => {
        if (row && right[r] !== undefined) at = Math.max(at, right[r] - row[0] + gap);
      });
      if (at === -Infinity) at = offsets[k - 1];
    }
    offsets.push(at);
    outline.rows.forEach((row, r) => {
      if (row) right[r] = Math.max(right[r] ?? -Infinity, at + row[1]);
    });
  });
  return offsets;
}

/** Merges outlines placed at offsets into one, shifted by `by`. */
function merge(outlines, offsets, by) {
  const rows = [];
  outlines.forEach((outline, k) => {
    outline.rows.forEach((row, r) => {
      if (!row) return;
      const lo = row[0] + offsets[k] + by;
      const hi = row[1] + offsets[k] + by;
      rows[r] = rows[r] ? [Math.min(rows[r][0], lo), Math.max(rows[r][1], hi)] : [lo, hi];
    });
  });
  for (let r = 0; r < rows.length; r += 1) rows[r] ??= null;
  return rows;
}

/**
 * @param {object[]} resolvedList one Resolved per state (one in this build)
 * @param {{room: string, measure: object, style: object, plan: object[], layFor: Function}} ctx
 * @returns {object} a Laid (contracts/laid.schema.json), or {refuse: {code, at, hint}}
 */
export function lay(resolvedList, ctx) {
  const first = resolvedList[0];
  const f = frame(first, ctx);
  const { style, measure } = f;
  const tree = first.figure.tree ?? {};
  const across = tree.direction === "across";
  const binary = tree.style === "binary";
  const words = { font: "hand", size: style.sizes.words };
  const small = { font: "hand", size: style.sizes.small };
  const edgeWords = { font: "hand", size: style.sizes.label };
  const lineH = measure.text("", words).h;
  const g = style.gap.label;
  const texts = {};
  const shapes = {};

  // Each node's content and size, from the widest of its states.
  const parts = first.parts.filter((p) => p.kind === "node");
  const nodes = new Map();
  for (const part of parts) {
    const states = resolvedList.map((r) => pointer(r.figure, part.path) ?? {});
    const block = (node) => {
      const lines = node.label ? measure.wrap(node.label, { ...words, max: style.wrap.label }) : [];
      const value = node.value ? measure.text(node.value, small) : null;
      const lw = Math.max(0, ...lines.map((l) => measure.text(l, words).w));
      const w = lw + (value ? (lw ? g : 0) + value.w : 0);
      const h = Math.max(lines.length * lineH, value ? value.h : 0);
      return { lines, lw, value, w, h };
    };
    const blocks = states.map(block);
    const cw = Math.max(...blocks.map((b) => b.w));
    const ch = Math.max(...blocks.map((b) => b.h));
    // A one-line label goes in a ring: a circle that holds its words' box, a label gap clear each
    // side. Words on two lines or a value make a rounded box.
    const ring = Math.max(style.min.node[0], style.min.node[1], Math.ceil(Math.hypot(cw + 2 * g, ch)));
    const oneLine = !blocks.some((b) => b.lines.length > 1 || b.value);
    const edges = states.map((n) => n.edge ?? "");
    const edge = edges.some(Boolean)
      ? edges.map((e) => (e ? measure.text(e, edgeWords) : { w: 0, h: 0 })).reduce((a, b) => ({ w: Math.max(a.w, b.w), h: Math.max(a.h, b.h) }))
      : null;
    const node = states[0];
    nodes.set(part.key, {
      part,
      node,
      states,
      blocks,
      cw,
      ch,
      ring,
      oneLine,
      edge,
      eu: edge ? (across ? edge.h : edge.w) : 0,
      ev: edge ? (across ? edge.w : edge.h) : 0,
      kids: [],
      side: "right",
    });
  }

  // A tree's one-line nodes are all rings or all rounded boxes, and its rings are one size: rings
  // while the largest is at most a sibling gap wider than the smallest node, so a tree of short
  // values reads as circles and one long value doesn't blow every ring up.
  const lone = [...nodes.values()].filter((n) => n.oneLine);
  const ringSize = Math.max(0, ...lone.map((n) => n.ring));
  const rings = ringSize <= style.min.node[0] + style.gap.sibling;
  for (const n of nodes.values()) {
    const ringed = n.oneLine && rings;
    n.shape = n.node.end ? "double" : ringed ? "ellipse" : "round";
    // A node that is an end at some steps only (a word's last letter, once the word is stored) takes each step's shape.
    n.shapes = n.states.map((s) => (s.end ? "double" : ringed ? "ellipse" : "round"));
    [n.w, n.h] = ringed ? [ringSize, ringSize] : [Math.max(style.min.node[0], n.cw + 2 * style.pad.node[0]), Math.max(style.min.node[1], n.ch + 2 * style.pad.node[1])];
    [n.su, n.sv] = across ? [n.h, n.w] : [n.w, n.h];
  }

  // Children in the order written; a binary node keeps a left and a right place. A run that rewires a tree can leave its
  // parents in a loop (a link back to the root gives the root a parent), so no node of the loop is reached from a root:
  // the loop is cut at its node written first, which becomes a root, and every node is drawn once.
  const parentKey = new Map(parts.map((p) => [p.key, p.parent !== undefined && nodes.has(p.parent) && p.parent !== p.key ? p.parent : null]));
  const order = new Map(parts.map((p, i) => [p.key, i]));
  for (const part of parts) {
    const seen = [];
    let at = part.key;
    while (at !== null && !seen.includes(at)) {
      seen.push(at);
      at = parentKey.get(at);
    }
    if (at === null) continue;
    const loop = seen.slice(seen.indexOf(at));
    parentKey.set(loop.reduce((a, b) => (order.get(a) <= order.get(b) ? a : b)), null);
  }
  const roots = [];
  for (const part of parts) {
    const parent = parentKey.get(part.key) !== null ? nodes.get(parentKey.get(part.key)) : undefined;
    if (parent) parent.kids.push(nodes.get(part.key));
    else roots.push(nodes.get(part.key));
  }
  const phantom = () => ({ phantom: true, su: style.min.node[across ? 1 : 0], sv: style.min.node[across ? 0 : 1], kids: [], eu: 0, ev: 0 });
  for (const n of nodes.values()) {
    if (binary && n.kids.length > 0 && n.kids.length <= 2) {
      const slots = [null, null];
      const free = [];
      for (const kid of n.kids) {
        const want = kid.node.side === "left" ? 0 : kid.node.side === "right" ? 1 : -1;
        if (want >= 0 && !slots[want]) slots[want] = kid;
        else free.push(kid);
      }
      for (const kid of free) slots[slots[0] ? 1 : 0] = kid;
      n.kids = slots.map((kid) => kid ?? phantom());
      n.kids.forEach((kid, i) => (kid.side = i === 0 ? "left" : "right"));
    } else {
      const k = n.kids.length;
      n.kids.forEach((kid, i) => (kid.side = i < (k - 1) / 2 ? "left" : "right"));
    }
  }

  // The outline of each subtree: rows alternate band and node, from its own node row. A child's
  // band holds the foot of its line and its words, on the side away from its parent. Which side
  // that is shows only once the children are packed, so a general node packs again until the
  // sides it reserved are the sides its children ended on. When that never settles, as when a
  // middle child's own words decide which side of the middle it lands, that child keeps room on
  // both sides and its words go on the side it lands.
  const bandOf = (kid) => (kid.phantom ? null : !kid.edge ? [0, 0] : kid.both ? [-g - kid.eu, g + kid.eu] : kid.side === "left" ? [-g - kid.eu, 0] : [0, g + kid.eu]);
  const outline = (n) => {
    const rows = [[-n.su / 2, n.su / 2]];
    if (!n.kids.length) return (n.outline = { rows });
    const inner = n.kids.map(outline);
    let kids;
    let offsets;
    let mid;
    const tried = new Set();
    for (let settled = false; ; ) {
      tried.add(n.kids.map((kid) => kid.side).join());
      kids = n.kids.map((kid, i) => ({ rows: [bandOf(kid), ...inner[i].rows] }));
      offsets = pack(kids, style.gap.sibling);
      mid = (offsets[0] + offsets[offsets.length - 1]) / 2;
      if (binary) break;
      const sides = n.kids.map((kid, i) => (!kid.edge ? kid.side : offsets[i] < mid ? "left" : offsets[i] > mid ? "right" : kid.side));
      if (settled || sides.join() === n.kids.map((kid) => kid.side).join()) {
        n.kids.forEach((kid, i) => (kid.side = sides[i]));
        break;
      }
      if (tried.has(sides.join())) {
        n.kids.forEach((kid, i) => (kid.both = sides[i] !== kid.side));
        settled = true;
      } else n.kids.forEach((kid, i) => (kid.side = sides[i]));
    }
    n.offsets = offsets.map((o) => o - mid);
    rows.push(...merge(kids, offsets, -mid));
    return (n.outline = { rows });
  };
  const forest = roots.map(outline);
  const rootOffsets = pack(forest, style.gap.sibling);

  // Depth sizes: each node row as deep as its largest node, each band as deep as its words need.
  const depthOf = new Map();
  const walk = (n, d) => {
    depthOf.set(n, d);
    n.kids.forEach((kid) => walk(kid, d + 1));
  };
  roots.forEach((r) => walk(r, 0));
  const rowSize = [];
  const bandSize = [];
  for (const [n, d] of depthOf) {
    rowSize[d] = Math.max(rowSize[d] ?? 0, n.sv);
    if (d > 0) bandSize[d] = Math.max(bandSize[d] ?? style.gap.level, n.ev + 2 * g + style.line.arrow);
  }

  // Places along u, from the offsets down the tree. They do not depend on depth.
  const placeAt = (n, u) => {
    n.u = u;
    n.kids.forEach((kid, i) => placeAt(kid, u + n.offsets[i]));
  };
  roots.forEach((r, i) => placeAt(r, rootOffsets[i]));

  // Each band deep enough that no line crosses words in it. Measured from the bottom of the row
  // above, a line runs from its parent's far side to its child's near side, and a child's words
  // sit just before the child, beside the foot of its line.
  const wordsAt = (n, near) => {
    const u0 = n.side === "left" ? n.u - g - n.eu : n.u + g;
    return [u0, near - g - n.ev, n.eu, n.ev];
  };
  const parentOf = new Map();
  for (const n of depthOf.keys()) for (const kid of n.kids) parentOf.set(kid, n);
  for (let d = 1; d < rowSize.length; d += 1) {
    const kids = [...depthOf].filter(([n, k]) => k === d && !n.phantom && !n.part.absent && !parentOf.get(n).phantom).map(([n]) => n);
    const worded = kids.filter((n) => n.edge);
    const crossing = (depth) => {
      const near = (n) => depth + (rowSize[d] - n.sv) / 2;
      const lines = kids.map((n) => [[parentOf.get(n).u, -(rowSize[d - 1] - parentOf.get(n).sv) / 2], [n.u, near(n)]]);
      return worded.some((n) => lines.some(([a, b]) => through(a, b, wordsAt(n, near(n)))));
    };
    for (let k = 0; k < 200 && worded.length && crossing(bandSize[d]); k += 1) bandSize[d] += g;
  }

  const centreV = [];
  let v = 0;
  for (let d = 0; d < rowSize.length; d += 1) {
    if (d > 0) v += bandSize[d];
    centreV[d] = v + rowSize[d] / 2;
    v += rowSize[d];
  }
  for (const [n, d] of depthOf) n.v = centreV[d];

  const boxOf = (n) => (across ? [n.v - n.sv / 2, n.u - n.su / 2, n.w, n.h] : [n.u - n.su / 2, n.v - n.sv / 2, n.w, n.h]);
  const draw = (n, parent) => {
    if (n.phantom) return;
    const key = n.part.key;
    const box = boxOf(n);
    if (n.part.absent) {
      f.place(key, { box });
    } else {
      if (parent && !parent.phantom) {
        const from = sideOf(boxOf(parent), across ? "right" : "bottom");
        const to = sideOf(box, across ? "left" : "top");
        f.line(key, { pts: [from, to], stroke: "ink" });
        if (n.edge) {
          const text = n.states[0].edge ?? "";
          // The words sit in the band before the child, on the side of its line away from the parent.
          const [wu, wv] = wordsAt(n, n.v - n.sv / 2);
          const [x, y] = across ? [wv, wu] : [wu, wv];
          const i = f.text(key, { x, y, w: n.edge.w, h: n.edge.h, text, ...edgeWords, align: across || n.side === "left" ? "end" : "start", color: "muted" });
          if (resolvedList.length > 1) texts[i] = n.states.map((s) => s.edge ?? "");
        }
      }
      const tone = n.node.tone;
      const b = f.box(key, { x: box[0], y: box[1], w: box[2], h: box[3], shape: n.shape, stroke: tone ?? "ink", ...(tone ? { fill: tone } : {}) });
      if (resolvedList.length > 1 && new Set(n.shapes).size > 1) shapes[b] = n.shapes;
      const block = n.blocks[0];
      const cw = Math.max(...n.blocks.map((k) => k.w));
      let x = box[0] + (box[2] - cw) / 2;
      const top = box[1] + (box[3] - block.lines.length * lineH) / 2;
      const single = n.blocks.every((k) => k.lines.length <= 1);
      block.lines.forEach((line, i) => {
        const w = single ? Math.max(...n.blocks.map((k) => k.lw)) : measure.text(line, words).w;
        const lx = single ? x : box[0] + (box[2] - w) / 2;
        const index = f.text(key, { x: lx, y: top + i * lineH, w, h: lineH, text: line, ...words, align: "center", within: b });
        if (single && resolvedList.length > 1) texts[index] = n.states.map((s) => s.label ?? "");
      });
      const lw = single ? Math.max(...n.blocks.map((k) => k.lw)) : block.lw;
      const valueW = Math.max(0, ...n.blocks.map((k) => (k.value ? k.value.w : 0)));
      if (valueW) {
        const vh = measure.text("", small).h;
        const index = f.text(key, { x: x + (lw ? lw + g : 0), y: box[1] + (box[3] - vh) / 2, w: valueW, h: vh, text: n.node.value ?? "", ...small, within: b });
        if (resolvedList.length > 1) texts[index] = n.states.map((s) => s.value ?? "");
      }
    }
    n.kids.forEach((kid) => draw(kid, n));
  };
  roots.forEach((r) => draw(r, null));

  drawTitle(f, first);
  return f.finish({ plan: ctx.plan, ...(resolvedList.length > 1 && Object.keys(texts).length ? { texts } : {}), ...(Object.keys(shapes).length ? { shapes } : {}) });
}
