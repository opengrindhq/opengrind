// Lays out a question picture: a network of style flow with a node of kind unknown (formats/figure.json layout.question).
//
// The picture shows the question only, never a part of the answer. The unknown, the system to build, stands in the middle:
// a dashed round box with a big "?" in the accent and its words in grey under it. Who uses it stands on the left, each with
// an arrow into the unknown; what it serves or returns stands on the right, each with an arrow out of it. A node is on the
// left when a line runs from it to the unknown, on the right when a line runs from the unknown to it, else on the side it
// is written on. Its kind picks its glyph: person a stick figure with its words under it, many a stack of cards, link a
// pill with its words in the accent, page a sheet with lines on it and its words under it, any other a plain card.
// An event (kind event) stands under the drawing with a short arrow up into what it changes, in its tone. Chips (kind
// chip) are the key numbers, a row of them under everything: the label big, the note in grey under it, all one width.
// Everything is drawn in the system look: Excalifont, the pen, its tints.
//
// Every node and line keeps its place whether it is shown yet or not, so a stage that adds the events moves nothing. It is laid
// with names, line words and chips wrapped at a few widths, and the first that fits the room with its chips in the fewest rows
// is kept.

import { roomSize } from "./check.js";
import { frame } from "./frame.js";
import { readNetwork } from "./network.js";

/** The node kinds a question picture gives a meaning to. Any other kind on a side is a plain card. */
export const QUESTION_KINDS = new Set(["unknown", "person", "many", "link", "page", "event", "chip"]);

/** Whether this network is a question picture: style flow and a node of kind unknown. */
export function isQuestion(figure) {
  const net = figure?.network;
  return figure?.form === "network" && net?.style === "flow" && (net.nodes ?? []).some((n) => n.kind === "unknown");
}

const unite = (boxes) => {
  const list = boxes.filter(Boolean);
  if (!list.length) return null;
  const x0 = Math.min(...list.map((b) => b[0]));
  const y0 = Math.min(...list.map((b) => b[1]));
  return [x0, y0, Math.max(...list.map((b) => b[0] + b[2])) - x0, Math.max(...list.map((b) => b[1] + b[3])) - y0];
};

/**
 * @param {object[]} resolvedList one Resolved per state
 * @param {{room: string, measure: object, style: object, plan: object[]}} ctx
 * @returns {object} a Laid
 */
export function lay(resolvedList, ctx) {
  // The room less the hand-drawn strokes' wobble and the page's margin, so the drawn picture fits too.
  const width = roomSize(ctx.room, resolvedList).width;
  const room = typeof width === "number" ? width - ctx.style.question.slack : width;
  // The first try that fits the room with its chips in the fewest rows; none fits, the narrowest.
  let best = null;
  let narrowest = null;
  for (const t of ctx.style.question.tries) {
    const f = attempt(resolvedList[0], ctx, t);
    const w = f.bounds()?.[2] ?? 0;
    if (!narrowest || w < narrowest.w) narrowest = { f, w };
    if ((typeof room !== "number" || w <= room) && (!best || f.chipRows < best.f.chipRows)) best = { f };
  }
  return (best ?? narrowest).f.finish({ plan: ctx.plan });
}

function attempt(resolved, ctx, wraps) {
  const model = readNetwork(resolved);
  const S = ctx.style;
  const Y = S.system;
  const Q = S.question;
  const M = ctx.measure;
  const f = frame(resolved, ctx);
  const sk = { sketch: true, stroke: "pen" };
  const block = (text, size, max, color) => {
    if (text === undefined || text === null || String(text).trim() === "") return { lines: [], w: 0, h: 0, size, color };
    const lines = M.wrap(String(text), { font: "sketch", size, max }).map((t) => ({ text: t, ...M.text(t, { font: "sketch", size }) }));
    return { lines, w: Math.max(0, ...lines.map((l) => l.w)), h: lines.reduce((s, l) => s + l.h, 0), size, color };
  };
  const stack = (...blocks) => {
    const list = blocks.filter((b) => b.lines.length);
    return { list, w: Math.max(0, ...list.map((b) => b.w)), h: list.reduce((s, b) => s + b.h, 0) + Math.max(0, list.length - 1) * Y.gap.note };
  };
  // Draws stacked blocks centred on cx from top; within keeps them in a box.
  const write = (key, st, cx, top, within) => {
    let y = top;
    for (const b of st.list) {
      for (const l of b.lines) {
        f.text(key, { x: cx - l.w / 2, y, text: l.text, size: b.size, font: "sketch", color: b.color, align: "center", role: "words", ...(within !== undefined ? { within } : {}) });
        y += l.h;
      }
      y += Y.gap.note;
    }
  };

  const unknown = model.nodes.find((n) => n.node.kind === "unknown");
  const ui = unknown.i;
  const kindOf = (n) => n.node.kind;
  const chips = model.nodes.filter((n) => kindOf(n) === "chip");
  const events = model.nodes.filter((n) => kindOf(n) === "event");
  const edges = model.edges.filter((e) => e.from !== undefined && e.to !== undefined);
  const sides = model.nodes.filter((n) => n.i !== ui && kindOf(n) !== "chip" && kindOf(n) !== "event");
  const sideOf = new Map();
  for (const n of sides) {
    if (edges.some((e) => e.from === n.i && e.to === ui)) sideOf.set(n.i, "left");
    else if (edges.some((e) => e.from === ui && e.to === n.i)) sideOf.set(n.i, "right");
    else sideOf.set(n.i, n.i < ui ? "left" : "right");
  }
  const left = sides.filter((n) => sideOf.get(n.i) === "left");
  const right = sides.filter((n) => sideOf.get(n.i) === "right");

  // Each side's node: its size, the box lines meet and marks take, and how to draw it at x, y (its top left).
  const shapeOf = (n, side) => {
    const kind = kindOf(n);
    const label = n.node.label ?? n.node.id;
    const name = block(label, Y.sizes.name, wraps.name, kind === "link" ? "accent" : "pen");
    const note = block(n.node.note, Y.sizes.note, Math.max(wraps.name, Y.wrap.least), "grey");
    const fill = n.node.tone ?? (side === "left" ? "entry" : "compute");
    const key = n.key;
    if (kind === "person") {
      const [gw, gh] = Q.person;
      const words = stack(name, note);
      const w = Math.max(gw, words.w);
      const top = gh + Y.gap.label;
      return {
        w,
        h: top + words.h,
        body: [(w - gw) / 2, 0, gw, gh],
        port: gh * 0.42,
        draw(x, y) {
          const cx = x + w / 2;
          const r = gw * 0.3;
          f.box(key, { x: cx - r, y, w: 2 * r, h: 2 * r, shape: "ellipse", ...sk });
          const neck = y + 2 * r;
          const hip = y + gh * 0.68;
          f.line(key, { pts: [[cx, neck], [cx, hip]], role: "box", ...sk });
          f.line(key, { pts: [[cx - gw / 2, neck + gh * 0.24], [cx, neck + gh * 0.1], [cx + gw / 2, neck + gh * 0.24]], role: "box", ...sk });
          f.line(key, { pts: [[cx - gw * 0.36, y + gh], [cx, hip], [cx + gw * 0.36, y + gh]], role: "box", ...sk });
          write(key, words, cx, y + top);
          f.place(key, { box: [cx - gw / 2, y, gw, gh + Y.gap.label + words.h] });
        },
      };
    }
    if (kind === "page") {
      const [pw, ph] = Q.page;
      const words = stack(name, note);
      const w = Math.max(pw, words.w);
      const top = ph + Y.gap.label;
      return {
        w,
        h: top + words.h,
        body: [(w - pw) / 2, 0, pw, ph],
        port: ph / 2,
        draw(x, y) {
          const bx = x + (w - pw) / 2;
          f.box(key, { x: bx, y, w: pw, h: ph, shape: "round", radius: Y.radius, fill: n.node.tone ?? "paper", ...sk });
          for (let k = 0; k < 3; k += 1) {
            const ly = y + 16 + k * ((ph - 30) / 2);
            f.line(key, { pts: [[bx + 14, ly], [bx + (k < 2 ? pw - 14 : pw * 0.6), ly]], stroke: "grey", sketch: true, role: "box" });
          }
          write(key, words, x + w / 2, y + top);
          f.place(key, { box: [bx, y, pw, ph] });
        },
      };
    }
    if (kind === "link") {
      const pad = Q.pill;
      const bw = Math.max(Y.min.service[0], name.w + 2 * pad);
      const bh = name.h + 2 * Y.pad[1] + 4;
      const words = stack(note);
      const w = Math.max(bw, words.w);
      return {
        w,
        h: bh + (words.h ? Y.gap.label + words.h : 0),
        body: [(w - bw) / 2, 0, bw, bh],
        port: bh / 2,
        draw(x, y) {
          const bx = x + (w - bw) / 2;
          const box = f.box(key, { x: bx, y, w: bw, h: bh, shape: "round", radius: bh / 2, fill: n.node.tone ?? "entry", ...sk });
          write(key, stack(name), x + w / 2, y + (bh - name.h) / 2, box);
          if (words.h) write(key, words, x + w / 2, y + bh + Y.gap.label);
          f.place(key, { box: [bx, y, bw, bh] });
        },
      };
    }
    // many: a stack of cards; any other kind: one card. The words inside.
    const many = kind === "many" ? Y.stack : 0;
    const words = stack(name, note);
    const bw = Math.max(Y.min.service[0], words.w + 2 * Y.pad[0]);
    const bh = Math.max(Y.min.service[1], words.h + 2 * Y.pad[1]);
    return {
      w: bw + 2 * many,
      h: bh + 2 * many,
      right: bw + 2 * many,
      body: [0, 2 * many, bw, bh],
      port: 2 * many + bh / 2,
      draw(x, y) {
        for (let k = 2; k >= 1 && many; k -= 1) f.box(key, { x: x + k * many, y: y + (2 - k) * many, w: bw, h: bh, shape: "round", radius: Y.radius, fill: `${fill === "entry" || fill === "compute" ? fill : "compute"}-deep`, ...sk });
        const front = f.box(key, { x, y: y + 2 * many, w: bw, h: bh, shape: "round", radius: Y.radius, fill, ...sk });
        write(key, words, x + bw / 2, y + 2 * many + (bh - words.h) / 2, front);
        f.place(key, { box: [x, y + 2 * many, bw, bh] });
      },
    };
  };

  const shapes = new Map();
  for (const n of left) shapes.set(n.i, shapeOf(n, "left"));
  for (const n of right) shapes.set(n.i, shapeOf(n, "right"));
  const colW = (list) => Math.max(0, ...list.map((n) => shapes.get(n.i).w));
  // Each side's nodes down its column. With as many on each side, the two sides pair off row by row, their lines level.
  const paired = left.length > 1 && left.length === right.length;
  const column = (list, other) => {
    const ys = [];
    let y = 0;
    list.forEach((n, k) => {
      const s = shapes.get(n.i);
      if (paired) {
        const o = shapes.get(other[k].i);
        const port = Math.max(s.port, o.port);
        ys.push(y + port - s.port);
        y += port + Math.max(s.h - s.port, o.h - o.port) + Q.row;
      } else {
        ys.push(y);
        y += s.h + Q.row;
      }
    });
    return { ys, h: Math.max(0, y - Q.row) };
  };
  const cols = { left: column(left, right), right: column(right, left) };
  const colH = (list) => (list === left ? cols.left.h : cols.right.h);

  // The unknown: a big "?" and its words in grey under it.
  const mark = M.text("?", { font: "sketch", size: Q.mark });
  const said = (n) => (n.node.label && n.node.label !== "?" ? n.node.label : undefined);
  const uWords = stack(block(said(unknown), Y.sizes.note, wraps.name, "grey"), block(unknown.node.note, Y.sizes.note, wraps.name, "grey"));
  const uw = Math.max(Q.unknown[0], uWords.w + 2 * Q.inset);
  const uh = Math.max(Q.unknown[1], mark.h + uWords.h + 2 * Q.inset, colH(left) + 2 * Q.inset, colH(right) + 2 * Q.inset);

  // A line's words: its label, and its count in grey under it.
  const edgeWords = (e) => stack(block(e.edge.label, Y.sizes.edge, wraps.edge, e.edge.tone ?? "pen"), block(e.edge.many, Y.sizes.edge, wraps.edge, "grey"));
  const wordsOf = new Map(edges.map((e) => [e.i, edgeWords(e)]));
  const reach = (list) => {
    let need = Q.arrow;
    for (const n of list) {
      for (const e of edges) {
        if (!((e.from === n.i && e.to === ui) || (e.from === ui && e.to === n.i))) continue;
        need = Math.max(need, wordsOf.get(e.i).w + 2 * (Q.clear + Q.tail) + Y.gap.arrow);
      }
    }
    return need;
  };
  const lw = colW(left);
  const rw = colW(right);
  const lgap = left.length ? reach(left) : 0;
  const rgap = right.length ? reach(right) : 0;
  const ux = lw + lgap;
  const mainW = ux + uw + rgap + rw;

  // Title, then the drawing; the stacks behind cards reach 2 * stack above their front.
  const titleH = model.title ? M.text(model.title.text, { font: "sketch", size: Y.sizes.title }).h + Y.gap.title : 0;
  const top = titleH;
  const uy = top;
  const boxOf = new Map();
  const placeColumn = (list, x0, width) => {
    const col = list === left ? cols.left : cols.right;
    if (!list.length) return;
    // The column's lines are centred on the unknown's middle.
    const portAt = (k) => col.ys[k] + shapes.get(list[k].i).port;
    const top = Math.min(Math.max(uy + uh / 2 - (portAt(0) + portAt(list.length - 1)) / 2, uy), uy + uh - col.h);
    list.forEach((n, k) => {
      const s = shapes.get(n.i);
      const y = top + col.ys[k];
      const x = x0 + (width - s.w) / 2;
      boxOf.set(n.i, { x, y, s, body: [x + s.body[0], y + s.body[1], s.body[2], s.body[3]], port: y + s.port, bottom: y + s.h, right: x + (s.right ?? s.body[0] + s.body[2]) });
    });
  };
  placeColumn(left, 0, lw);
  placeColumn(right, ux + uw + rgap, rw);
  const uBox = [ux, uy, uw, uh];
  boxOf.set(ui, { body: uBox, port: uy + uh / 2, bottom: uy + uh });
  const mainBottom = Math.max(uy + uh, ...[...boxOf.values()].map((b) => b.bottom));

  // Events: under the drawing, each under what it changes, an arrow up into it.
  const targetOf = (n) => edges.find((e) => e.from === n.i)?.to ?? edges.find((e) => e.to === n.i)?.from ?? ui;
  const evs = events.map((n) => {
    const tone = n.node.tone ?? "pen";
    const words = stack(block(n.node.label ?? n.node.id, Y.sizes.edge, wraps.event, tone), block(n.node.note, Y.sizes.note, wraps.event, "grey"));
    const t = boxOf.get(targetOf(n)) ?? boxOf.get(ui);
    return { n, tone, words, t };
  });
  // Spread under each target, in the order written, then pushed apart left to right.
  const byTarget = new Map();
  for (const ev of evs) byTarget.set(ev.t, [...(byTarget.get(ev.t) ?? []), ev]);
  for (const [t, list] of byTarget) {
    const total = list.reduce((s, ev) => s + ev.words.w, 0) + (list.length - 1) * Q.spread;
    let x = t.body[0] + t.body[2] / 2 - total / 2;
    for (const ev of list) {
      ev.x = x;
      x += ev.words.w + Q.spread;
    }
  }
  const order = [...evs].sort((a, b) => a.x - b.x);
  for (let k = 1; k < order.length; k += 1) order[k].x = Math.max(order[k].x, order[k - 1].x + order[k - 1].words.w + Q.spread);
  const over = order.length ? order[order.length - 1].x + order[order.length - 1].words.w - mainW : 0;
  if (over > 0) for (const ev of order) ev.x -= over;
  const under = order.length ? -order[0].x : 0;
  if (under > 0) for (const ev of order) ev.x += under;
  // The events stand just under the lowest thing above them.
  const spanOf = (b) => (b.s ? [b.x, b.x + b.s.w] : [b.body[0], b.body[0] + b.body[2]]);
  const above = [...boxOf.values()].filter((b) => evs.some((ev) => spanOf(b)[0] < ev.x + ev.words.w + Q.spread && ev.x - Q.spread < spanOf(b)[1]));
  const evTop = (above.length ? Math.max(...above.map((b) => b.bottom)) : mainBottom) + Q.event;
  const evBottom = evs.length ? evTop + Math.max(...evs.map((ev) => ev.words.h)) : mainBottom;

  // Chips: one width, as many to a row as the room takes, the row as wide as the drawing.
  const roomW = (roomSize(ctx.room, [resolved]).width ?? Infinity) - Q.slack;
  const chipSt = chips.map((n) => stack(block(n.node.label ?? n.node.id, Q.big, wraps.chip, n.node.tone ?? "accent"), block(n.node.note, Y.sizes.note, wraps.chip, "grey")));
  const chipNeed = Math.max(Q.chipLeast, ...chipSt.map((st) => st.w + 2 * Q.chip[0]));
  const evRight = evs.length ? Math.max(...evs.map((ev) => ev.x + ev.words.w)) : 0;
  let perRow = chips.length;
  const rowNeed = (k) => k * chipNeed + (k - 1) * Q.chipGap;
  while (perRow > 1 && rowNeed(perRow) > roomW) perRow -= 1;
  const W = Math.max(mainW, evRight, chips.length ? rowNeed(perRow) : 0);
  const chipW = chips.length ? Math.max(chipNeed, (W - (perRow - 1) * Q.chipGap) / perRow) : 0;
  const chipH = chips.length ? Math.max(...chipSt.map((st) => st.h)) + 2 * Q.chip[1] : 0;
  const shift = (W - mainW) / 2;

  // Draw: title, sides, the unknown, lines, events, chips.
  if (model.title) f.text(model.title.key, { x: 0, y: 0, text: model.title.text, size: Y.sizes.title, font: "sketch", color: "pen", role: "name" });
  else if (model.titleKey) f.place(model.titleKey, { box: [0, 0, 0, 0] });

  for (const n of [...left, ...right]) {
    const b = boxOf.get(n.i);
    b.body = [b.body[0] + shift, b.body[1], b.body[2], b.body[3]];
    b.right += shift;
    if (!n.absent) b.s.draw(b.x + shift, b.y);
    else f.place(n.key, { box: b.body });
  }
  uBox[0] += shift;
  if (!unknown.absent) {
    const [x, y, w, h] = uBox;
    f.box(unknown.key, { x, y, w, h, shape: "round", radius: Q.radius, dash: "dashed", sketch: true, stroke: "grey" });
    const all = mark.h + (uWords.h ? Y.gap.note + uWords.h : 0);
    const t0 = y + (h - all) / 2;
    f.text(unknown.key, { x: x + (w - mark.w) / 2, y: t0, text: "?", size: Q.mark, font: "sketch", color: unknown.node.tone ?? "accent", align: "center", role: "words" });
    write(unknown.key, uWords, x + w / 2, t0 + mark.h + Y.gap.note);
    f.place(unknown.key, { box: uBox });
  } else f.place(unknown.key, { box: uBox });

  // Lines between a side and the unknown run straight across at the side's node; any other runs straight between the two.
  const atUnknown = (y) => Math.min(Math.max(y, uBox[1] + Q.inset), uBox[1] + uBox[3] - Q.inset);
  for (const e of model.edges) {
    const fromEv = e.from !== undefined && kindOf(model.nodes[e.from]) === "event";
    const toEv = e.to !== undefined && kindOf(model.nodes[e.to]) === "event";
    if (e.from === undefined || e.to === undefined || fromEv || toEv || kindOf(model.nodes[e.from]) === "chip" || kindOf(model.nodes[e.to]) === "chip") continue;
    const other = e.from === ui ? e.to : e.to === ui ? e.from : null;
    let a;
    let b;
    if (other !== null && boxOf.has(other)) {
      const side = sideOf.get(other);
      const ob = boxOf.get(other);
      const y = atUnknown(ob.port);
      const p = [side === "left" ? ob.right + Q.clear : ob.body[0] - Q.clear, y];
      const q = [side === "left" ? uBox[0] - Q.clear : uBox[0] + uBox[2] + Q.clear, y];
      [a, b] = e.from === ui ? [q, p] : [p, q];
    } else {
      const fb = boxOf.get(e.from)?.body;
      const tb = boxOf.get(e.to)?.body;
      if (!fb || !tb) {
        f.place(e.key, { box: [0, 0, 0, 0] });
        continue;
      }
      a = [fb[0] + fb[2] / 2, fb[1] + fb[3] / 2];
      b = [tb[0] + tb[2] / 2, tb[1] + tb[3] / 2];
    }
    const mid = [(a[0] + b[0]) / 2, (a[1] + b[1]) / 2];
    if (e.absent) {
      f.place(e.key, { box: [mid[0], mid[1], 0, 0] });
      continue;
    }
    f.line(e.key, { pts: [a, b], end: "arrow", start: e.edge.both ? "arrow" : null, dash: e.edge.async ? "dashed" : undefined, stroke: e.edge.tone ?? "pen", sketch: true });
    const words = wordsOf.get(e.i);
    if (words.h) {
      const r = [mid[0] - words.w / 2 - Y.gap.patch, mid[1] - words.h / 2 - 1, words.w + 2 * Y.gap.patch, words.h + 2];
      f.box(e.key, { x: r[0], y: r[1], w: r[2], h: r[3], shape: "rect", fill: "paper", stroke: "none", role: "words" });
      write(e.key, words, mid[0], mid[1] - words.h / 2);
    }
  }

  // Events.
  for (const ev of evs) {
    ev.x = Math.min(ev.x + shift, W - ev.words.w);
    const cx = ev.x + ev.words.w / 2;
    const [tx, , tw] = ev.t.body;
    const tb = ev.t.body[1] + ev.t.body[3];
    const end = [Math.min(Math.max(ev.t.body[0] + tw / 2 + (cx - (tx + tw / 2)) * 0.4, tx + Q.inset), tx + tw - Q.inset), tb + Y.gap.end];
    const startPt = [cx, evTop - Y.gap.label];
    if (ev.n.absent) {
      f.place(ev.n.key, { box: [ev.x, evTop, ev.words.w, ev.words.h] });
      continue;
    }
    f.line(ev.n.key, { pts: [startPt, end], end: "arrow", stroke: ev.tone, sketch: true });
    write(ev.n.key, ev.words, cx, evTop);
    f.place(ev.n.key, { box: unite([[ev.x, evTop, ev.words.w, ev.words.h], [Math.min(startPt[0], end[0]), end[1], Math.abs(end[0] - startPt[0]), startPt[1] - end[1]]]) });
  }
  // A line from or to an event is drawn with the event.
  for (const e of model.edges) {
    const touches = [e.from, e.to].some((v) => v !== undefined && ["event", "chip"].includes(kindOf(model.nodes[v])));
    if (!touches) continue;
    const ev = evs.find((x) => x.n.i === e.from || x.n.i === e.to);
    f.place(e.key, { box: ev ? [ev.x, evTop, ev.words.w, 0] : [0, 0, 0, 0] });
  }

  // Chips.
  const chipTop = Math.max(evBottom, mainBottom) + Q.chipTop;
  chips.forEach((n, k) => {
    const row = Math.floor(k / perRow);
    const inRow = Math.min(perRow, chips.length - row * perRow);
    const rowW = inRow * chipW + (inRow - 1) * Q.chipGap;
    const x = (W - rowW) / 2 + (k % perRow) * (chipW + Q.chipGap);
    const y = chipTop + row * (chipH + Q.chipGap);
    if (n.absent) return void f.place(n.key, { box: [x, y, chipW, chipH] });
    const box = f.box(n.key, { x, y, w: chipW, h: chipH, shape: "round", radius: Y.radius, stroke: "grey", sketch: true });
    write(n.key, chipSt[k], x + chipW / 2, y + (chipH - chipSt[k].h) / 2, box);
    f.place(n.key, { box: [x, y, chipW, chipH] });
  });

  for (const g of model.groups) f.place(g.key, { box: [0, 0, 0, 0] });
  f.chipRows = chips.length ? Math.ceil(chips.length / perRow) : 0;
  return f;
}
