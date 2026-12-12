// Lays out a ring of places: a network of style ring whose nodes are places and keys (formats/figure.json layout.ring).
//
// The circle is drawn, and every node stands on it, clockwise from the top in the order written, each at a slot of its own.
// A place is a dot with its words outside the circle; a place of a group with no label of its own is a short tick in the
// group's tone, one of many places of one server, and the group is named in the middle. A key is a small diamond with its
// words outside. Lines run inside the circle, clockwise along it: lands from a key to the place that holds it, moves from a
// key to the place it moves to when that place joins (a step further in), copy from a key to each place that keeps a copy,
// numbered in the order written, and arc lights the stretch of the circle between two places, its words in the middle.
// Any other line runs clockwise inside the circle as a plain arrow. Everything is drawn in the look: Excalifont and the pen.
//
// A slot is kept for every node, shown or not, so nothing moves when a place joins. The circle and the arrow that says
// clockwise go with the node that shows first. Each part's place is its own mark on the circle and its words, never the
// circle, and a highlight or a point tints round it (laid.schema.json tint): a disc round a node, a band along a line.

import { frame } from "./frame.js";
import { readNetwork } from "./network.js";

/** Node kinds that make a network of style ring a ring of places. */
export const DIAL_KINDS = new Set(["place", "key"]);

/** Whether this network is a ring of places: style ring and a node of kind place or key. */
export function isDial(figure) {
  const net = figure?.network;
  return figure?.form === "network" && net?.style === "ring" && (net.nodes ?? []).some((n) => DIAL_KINDS.has(n.kind));
}

/** The tones the groups take in turn when they name none: the key's colour (c2) is left out. */
const GROUP_TONES = ["c1", "c3", "c4", "c5", "c6"];

/** Sizes of the dial, in CSS px at zoom 1: derived from the look's own where one fits. */
function sizes(S) {
  const look = S.system.sizes;
  return {
    name: look.name,
    small: look.note,
    edge: look.edge,
    title: look.title,
    dot: 7,
    tick: 9,
    diamond: 7,
    badge: 10,
    out: 14, // from the circle to a node's words
    lane: 13, // between the circle and the first lane of lines inside it, and between lanes
    clear: S.gap.label + 4,
    least: 120,
    step: 10,
  };
}

const TAU = 2 * Math.PI;

/** Points of a circle of radius r round c, n of them, closed. */
function circlePts([cx, cy], r, n = 24) {
  const pts = [];
  for (let k = 0; k <= n; k += 1) pts.push([cx + r * Math.cos((TAU * k) / n), cy + r * Math.sin((TAU * k) / n)]);
  return pts;
}

/**
 * Points along an arc of radius r from angle a to angle b (b >= a), about one each `every` px. A line with an arrowhead
 * takes them far apart: the board sizes a head by the line's last stretch.
 */
function arcPts([cx, cy], r, a, b, every = 8) {
  const n = Math.max(2, Math.ceil((Math.abs(b - a) * r) / every));
  const pts = [];
  for (let k = 0; k <= n; k += 1) {
    const t = a + ((b - a) * k) / n;
    pts.push([cx + r * Math.cos(t), cy + r * Math.sin(t)]);
  }
  return pts;
}

/** A band round an arc: its outer edge there and its inner edge back, closed. */
function bandPts(c, r0, r1, a, b) {
  const outer = arcPts(c, r1, a, b);
  const inner = arcPts(c, r0, a, b).reverse();
  return [...outer, ...inner, outer[0]];
}

const boxOfPts = (pts) => {
  const xs = pts.map((p) => p[0]);
  const ys = pts.map((p) => p[1]);
  return [Math.min(...xs), Math.min(...ys), Math.max(...xs) - Math.min(...xs), Math.max(...ys) - Math.min(...ys)];
};
const unite = (boxes) => {
  const list = boxes.filter(Boolean);
  if (!list.length) return null;
  const x0 = Math.min(...list.map((b) => b[0]));
  const y0 = Math.min(...list.map((b) => b[1]));
  return [x0, y0, Math.max(...list.map((b) => b[0] + b[2])) - x0, Math.max(...list.map((b) => b[1] + b[3])) - y0];
};
const meets = (a, b, gap = 0) => a[0] < b[0] + b[2] + gap && b[0] < a[0] + a[2] + gap && a[1] < b[1] + b[3] + gap && b[1] < a[1] + a[3] + gap;

/**
 * @param {object[]} resolvedList one Resolved per state
 * @param {{measure: object, style: object, plan: object[]}} ctx
 * @returns {object} a Laid
 */
export function lay(resolvedList, ctx) {
  const resolved = resolvedList[0];
  const model = readNetwork(resolved);
  const S = ctx.style;
  const M = ctx.measure;
  const Z = sizes(S);
  const f = frame(resolved, ctx);
  const text = (t, size) => M.text(t, { font: "sketch", size });
  const n = model.nodes.length;
  const angle = (i) => -Math.PI / 2 + (TAU * i) / Math.max(n, 1);
  // The angle b, turned on past a: clockwise from a.
  const forward = (a, b) => (b - a <= 1e-9 ? b + TAU : b);
  const groupOf = new Map(resolved.parts.map((p) => [p.key, p.group]));

  // Servers: a group's tone, written or in turn, for the places in it.
  const toneOfGroup = new Map();
  let turn = 0;
  for (const g of model.groups) toneOfGroup.set(g.i, g.group.tone ?? GROUP_TONES[turn++ % GROUP_TONES.length]);
  const groupOfNode = new Map();
  for (const g of model.groups) for (const v of g.members) if (!groupOfNode.has(v)) groupOfNode.set(v, g.i);

  // Each node: what it draws on the circle and its words.
  const nodes = model.nodes.map((m) => {
    const node = m.node;
    const kind = node.kind === "key" ? "key" : node.kind === "place" ? "place" : "other";
    const g = groupOfNode.get(m.i);
    const tone = node.tone ?? (g !== undefined ? toneOfGroup.get(g) : kind === "key" ? "c2" : "pen");
    const tick = kind === "place" && g !== undefined && (node.label === undefined || node.label === node.id);
    const words = [];
    if (!tick) {
      words.push({ text: node.label ?? node.id, size: kind === "key" ? Z.edge : Z.name, color: tone === "pen" ? "pen" : tone });
      if (typeof node.value === "string" && node.value.trim()) words.push({ text: node.value, size: Z.small, color: "grey" });
      if (typeof node.note === "string" && node.note.trim()) words.push({ text: node.note, size: Z.small, color: "grey" });
    }
    const dims = words.map((w) => ({ ...w, ...text(w.text, w.size) }));
    const w = Math.max(0, ...dims.map((d) => d.w));
    const h = dims.reduce((s, d) => s + d.h, 0);
    return { m, kind, tone, tick, dims, w, h };
  });

  // Lines, sorted into lanes: lands and copies on the first, moves and plain arrows on the second.
  const edges = model.edges.filter((e) => e.from !== undefined && e.to !== undefined);
  const laneOf = (e) => (e.edge.kind === "arc" ? 0 : e.edge.kind === "moves" ? 2 : e.edge.kind === "lands" || e.edge.kind === "copy" ? 1 : 2);
  const copyNumber = new Map();
  for (const e of edges) {
    if (e.edge.kind !== "copy") continue;
    const before = edges.filter((o) => o.edge.kind === "copy" && o.from === e.from && o.i < e.i).length;
    copyNumber.set(e.i, before + 1);
  }

  // The middle: each group's name with its tone, and each arc's words.
  const middle = [];
  for (const g of model.groups) {
    const d = text(g.group.label, Z.edge);
    middle.push({ key: g.key, absent: g.absent, swatch: toneOfGroup.get(g.i), text: g.group.label, w: d.w + 30, h: d.h, d });
  }
  for (const e of edges) {
    if (e.edge.kind !== "arc" || !e.edge.label) continue;
    const d = text(e.edge.label, Z.edge);
    middle.push({ key: e.key, absent: e.absent, tone: e.edge.tone ?? "accent", text: e.edge.label, w: d.w, h: d.h, d });
  }
  const middleW = Math.max(0, ...middle.map((r) => r.w));
  const middleH = middle.reduce((s, r) => s + r.h, 0) + Math.max(0, middle.length - 1) * 4;
  const lanes = Math.max(1, ...edges.map(laneOf));
  const badgeDepth = edges.some((e) => e.edge.kind === "copy") ? Z.lane + 2 * Z.badge + 6 : 0;

  // The words of node i at radius R round the origin: their box, beside their slot outside the circle.
  const wordsBox = (i, R) => {
    const nd = nodes[i];
    if (!nd.dims.length) return null;
    const a = angle(i);
    const [ux, uy] = [Math.cos(a), Math.sin(a)];
    const reach = R + (nd.kind === "place" && !nd.tick ? Z.dot : Z.diamond) + Z.out - 6;
    const [px, py] = [reach * ux, reach * uy];
    return [px - nd.w / 2 + (ux * nd.w) / 2, py - nd.h / 2 + (uy * nd.h) / 2, nd.w, nd.h];
  };

  // The smallest radius at which every node's words keep clear of each other and the middle keeps clear of the lanes.
  const innerNeed = Math.hypot(middleW / 2, middleH / 2);
  let R = Math.max(Z.least, innerNeed + lanes * Z.lane + badgeDepth + Z.clear + 8);
  for (let tries = 0; tries < 80; tries += 1) {
    const boxes = nodes.map((_, i) => wordsBox(i, R));
    let clash = false;
    for (let i = 0; i < n && !clash; i += 1) {
      for (let j = i + 1; j < n && !clash; j += 1) if (boxes[i] && boxes[j] && meets(boxes[i], boxes[j], Z.clear)) clash = true;
      // Two marks on the circle too close to tell apart.
    }
    const chord = n > 1 ? 2 * R * Math.sin(Math.PI / n) : Infinity;
    if (!clash && chord >= 2 * Z.diamond + 6) break;
    R += Z.step;
  }
  const c = [0, 0];
  const onCircle = (i, r = R) => [r * Math.cos(angle(i)), r * Math.sin(angle(i))];

  // Who draws first: the circle goes with the node that shows first, of those the one that stays longest (figure.json reveal.drop).
  const stays = (m) => ctx.leaves?.get(m.key) ?? Infinity;
  const shownFirst = model.nodes.filter((m) => !m.absent).sort((a, b) => (groupOf.get(a.key) ?? 0) - (groupOf.get(b.key) ?? 0) || stays(b) - stays(a) || a.i - b.i)[0] ?? model.nodes[0];

  // The title, over the circle and every word.
  const wordBoxes = nodes.map((_, i) => wordsBox(i, R)).filter(Boolean);
  const all = unite([[-R - Z.tick, -R - Z.tick, 2 * (R + Z.tick), 2 * (R + Z.tick)], ...wordBoxes]);
  if (model.title) {
    const d = text(model.title.text, Z.title);
    f.text(model.title.key, { x: all[0], y: all[1] - S.system.gap.title - d.h, text: model.title.text, size: Z.title, font: "sketch", color: "pen", role: "name" });
  } else if (model.titleKey) f.place(model.titleKey, { box: [all[0], all[1], 0, 0] });

  // The circle, and a short arrow outside it that says clockwise, where no words are.
  if (shownFirst?.key) {
    f.line(shownFirst.key, { pts: circlePts(c, R, 48), curved: true, stroke: "grey", sketch: true, role: "line" });
    const r = R + Z.out + 4;
    for (let k = 0; k < 24; k += 1) {
      const a0 = -Math.PI / 2 + 0.12 + k * 0.13;
      const pts = arcPts(c, r, a0, a0 + 0.32, 18);
      const b = boxOfPts(pts);
      if (wordBoxes.some((w) => meets(w, b, 4))) continue;
      f.line(shownFirst.key, { pts, curved: true, end: "arrow", stroke: "grey", sketch: true, role: "line" });
      break;
    }
  }

  // Lines: each in its lane, clockwise from its first end to its second.
  const ends = (e) => {
    const a = angle(e.from);
    let b = forward(a, angle(e.to));
    if (e.from === e.to) b = a + TAU;
    return [a, b];
  };
  const gapAt = (i) => (nodes[i].kind === "place" ? (nodes[i].tick ? 3 : Z.dot + 2) : Z.diamond + 2) / R;
  for (const e of edges) {
    if (e.absent) continue;
    const kind = e.edge.kind;
    const [a, b] = ends(e);
    if (kind === "arc") {
      const [s, t] = [a + gapAt(e.from), b - gapAt(e.to)];
      const tone = e.edge.tone ?? "accent";
      if (t > s) {
        for (const r of [R - 2.5, R + 2.5]) f.line(e.key, { pts: arcPts(c, r, s, t), curved: true, stroke: tone, sketch: true });
      }
      f.place(e.key, { box: boxOfPts(bandPts(c, R - 10, R + 10, a, b)), tint: bandPts(c, R - 12, R + 12, a, b) });
      continue;
    }
    const lane = laneOf(e);
    const r = R - lane * Z.lane;
    const stroke = e.edge.tone ?? (kind === "lands" ? "good" : kind === "moves" || kind === "copy" ? "accent" : "pen");
    // A copy's line runs on from the copy before it, so a key's copies read as one arc, numbered.
    let start = a;
    if (kind === "copy") {
      const earlier = edges.filter((o) => o.edge.kind === "copy" && o.from === e.from && o.i < e.i).pop();
      if (earlier) start = ends(earlier)[1] + gapAt(earlier.to) / 2;
    }
    const s = start + (start === a ? (Z.diamond + 3) / r : 0);
    const t = b - (Z.dot + 4) / r;
    // A key's last copy ends in an arrowhead, so its copies read as one arc going clockwise.
    const last = kind !== "copy" || !edges.some((o) => o.edge.kind === "copy" && o.from === e.from && o.i > e.i);
    const every = last ? 22 : 8;
    const pts = t > s ? arcPts(c, r, s, t, every) : arcPts(c, r, s, s + 0.05, every);
    f.line(e.key, { pts, curved: true, end: last ? "arrow" : null, stroke, dash: e.edge.async ? "dashed" : undefined, sketch: true });
    const tint = bandPts(c, r - 8, r + 8, s, Math.max(t, s + 0.05));
    if (kind === "copy") {
      const k = copyNumber.get(e.i);
      const at = [(r - Z.lane - Z.badge) * Math.cos(angle(e.to)), (r - Z.lane - Z.badge) * Math.sin(angle(e.to))];
      f.line(e.key, { pts: circlePts(at, Z.badge, 16), stroke, fill: stroke, solid: true, role: "box" });
      const d = text(String(k), Z.small);
      f.text(e.key, { x: at[0] - d.w / 2, y: at[1] - d.h / 2, text: String(k), size: Z.small, font: "sketch", color: "paper", align: "center" });
      f.place(e.key, { box: unite([boxOfPts(pts), [at[0] - Z.badge, at[1] - Z.badge, 2 * Z.badge, 2 * Z.badge]]), tint });
    } else f.place(e.key, { box: boxOfPts(pts), tint });
  }

  // The middle, stacked round the centre.
  let y = -middleH / 2;
  for (const row of middle) {
    if (!row.absent) {
      if (row.swatch) {
        const x = -row.w / 2;
        f.line(row.key, { pts: [[x, y + row.h / 2], [x + 22, y + row.h / 2]], stroke: row.swatch, sketch: true });
        f.text(row.key, { x: x + 30, y, text: row.text, size: Z.edge, font: "sketch", color: row.swatch });
      } else {
        f.text(row.key, { x: -row.w / 2, y, text: row.text, size: Z.edge, font: "sketch", color: row.tone });
      }
    }
    y += row.h + 4;
  }
  for (const g of model.groups) if (g.absent || !middle.some((r) => r.key === g.key && !r.absent)) f.place(g.key, { box: [0, 0, 0, 0] });

  // Nodes, over the lines: a dot, a tick or a diamond on the circle, and their words outside it.
  for (let i = 0; i < n; i += 1) {
    const nd = nodes[i];
    const key = nd.m.key;
    const p = onCircle(i);
    const a = angle(i);
    let mark;
    if (!nd.m.absent) {
      if (nd.kind === "key") {
        const d = Z.diamond;
        const pts = [[p[0], p[1] - d], [p[0] + d, p[1]], [p[0], p[1] + d], [p[0] - d, p[1]], [p[0], p[1] - d]];
        f.line(key, { pts, stroke: nd.tone, fill: nd.tone, solid: true, role: "box" });
        mark = boxOfPts(pts);
      } else if (nd.tick) {
        const pts = [onCircle(i, R - Z.tick), onCircle(i, R + Z.tick)];
        f.line(key, { pts, stroke: nd.tone, sketch: true, role: "box" });
        mark = boxOfPts(pts);
      } else {
        const pts = circlePts(p, Z.dot, 14);
        f.line(key, { pts, stroke: nd.tone, fill: nd.tone, solid: true, role: "box" });
        mark = boxOfPts(pts);
      }
      const wb = wordsBox(i, R);
      if (wb) {
        let top = wb[1];
        const align = Math.cos(a) > 0.35 ? "start" : Math.cos(a) < -0.35 ? "end" : "center";
        for (const d of nd.dims) {
          const x = align === "start" ? wb[0] : align === "end" ? wb[0] + wb[2] - d.w : wb[0] + (wb[2] - d.w) / 2;
          f.text(key, { x, y: top, text: d.text, size: d.size, font: "sketch", color: d.color });
          top += d.h;
        }
      }
      f.place(key, { box: unite([mark, wb]), tint: circlePts(p, Z.dot + 9, 20) });
    } else {
      f.place(key, { box: [p[0], p[1], 0, 0] });
    }
  }
  for (const e of edges) if (e.absent) f.place(e.key, { box: [...onCircle(e.from), 0, 0] });
  for (const e of model.edges) if (e.from === undefined || e.to === undefined) f.place(e.key, { box: [0, 0, 0, 0] });
  return f.finish({ plan: ctx.plan });
}
