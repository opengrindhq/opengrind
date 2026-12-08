// Lays out a network of style ring: nodes on a circle (package P7).
//
// figure.json: nodes on a circle, clockwise from the top, in the order written. The circle is wide
// enough that neighbours keep a node's gap apart, and wider still while a straight line between two
// nodes would cross a third. Lines are straight, from border to border; a line that would cross its
// node's note leaves from the edge of the node's whole footprint instead, below the note. A way back
// beside a way there is drawn as a pair side by side; a line to its own node is a loop outside the
// circle. A ring whose nodes are places and keys is a ring of places, laid out by dial.js.

import { isDial, lay as layDial } from "./dial.js";
import { bestAttempt, borderPoint, directedOf, drawNetwork, edgeWords, endsOf, nodeLook, packPorts, readNetwork, segmentHits, spacing } from "./network.js";

/**
 * @param {object[]} resolvedList one Resolved per state (one in this build)
 * @param {{room: string, measure: object, style: object, plan: object[], layFor: Function}} ctx
 * @returns {object} a Laid (contracts/laid.schema.json)
 */
export function lay(resolvedList, ctx) {
  if (isDial(resolvedList[0].figure)) return layDial(resolvedList, ctx);
  // Words that find no clear place get a wider circle.
  const tried = [];
  for (let attempt = 0; attempt < 4; attempt += 1) {
    tried.push(attemptLayout(resolvedList, ctx, 1 + attempt / 4));
    if (tried[attempt].clean) break;
  }
  return bestAttempt(tried).f.finish({ plan: ctx.plan });
}

function attemptLayout(resolvedList, ctx, wider) {
  const resolved = resolvedList[0];
  const model = readNetwork(resolved);
  const S = ctx.style;
  const sp = spacing(S, "ring");
  const looks = model.nodes.map((n) => nodeLook(n, ctx));
  const n = looks.length;
  const ends = (edge) => endsOf(edge, "ring", directedOf("ring", model.net));
  const angle = (i) => -Math.PI / 2 + (2 * Math.PI * i) / Math.max(n, 1);
  const diag = looks.map((l) => Math.hypot(l.w, l.h));

  const lines = model.edges.filter((e) => e.from !== undefined && e.to !== undefined && e.from !== e.to && !e.absent && !model.nodes[e.from].absent && !model.nodes[e.to].absent);
  const twin = (e) => lines.some((o) => o !== e && o.from === e.to && o.to === e.from);

  let radius = 0;
  if (n > 1) {
    for (let i = 0; i < n; i += 1) {
      const j = (i + 1) % n;
      const need = (diag[i] + diag[j]) / 2 + S.gap.node;
      radius = Math.max(radius, need / (2 * Math.sin(Math.PI / n)));
    }
    radius *= wider;
  }
  let place;
  for (let round = 0; round < 12; round += 1) {
    const centre = (i) => [radius * Math.cos(angle(i)), radius * Math.sin(angle(i))];
    const box = (i) => {
      const [cx, cy] = centre(i);
      return [cx - looks[i].box[2] / 2, cy - looks[i].box[3] / 2, looks[i].box[2], looks[i].box[3]];
    };
    // All a node draws (its box, its note under it), and the note's own rect when it has one.
    const foot = (i) => {
      const b = box(i);
      return [b[0] - looks[i].box[0], b[1] - looks[i].box[1], looks[i].w, looks[i].h];
    };
    const noteOf = (i) => {
      const b = box(i);
      const f = foot(i);
      const below = f[1] + f[3] - (b[1] + b[3]);
      return below > 0.5 ? [f[0], b[1] + b[3], f[2], below] : null;
    };
    // Where a line from `from` towards `toward` leaves node i: its box, or past its note.
    const leave = (i, from, toward) => {
      const p = exitPoint(box(i), from, toward);
      const note = noteOf(i);
      return note && segmentHits([p, toward], note) ? exitPoint(foot(i), from, toward) : p;
    };
    const routes = new Map();
    let crosses = false;
    for (const e of lines) {
      const [a, b] = [box(e.from), box(e.to)];
      const ca = [a[0] + a[2] / 2, a[1] + a[3] / 2];
      const cb = [b[0] + b[2] / 2, b[1] + b[3] / 2];
      // Lines between the same two nodes run side by side. A way there and a way back are a pair's gap
      // apart; with two or more going the same way, a port's step apart, so their heads keep clear.
      const len = Math.max(Math.hypot(cb[0] - ca[0], cb[1] - ca[1]), 1e-9);
      const bundle = lines.filter((o) => (o.from === e.from && o.to === e.to) || (o.from === e.to && o.to === e.from));
      const sameWay = bundle.some((o) => o !== e && o.from === e.from) || bundle.some((o, i) => bundle.some((q, j) => j > i && q.from === o.from));
      // Offsets are taken across the line from the node written first to the other, so both ways agree.
      const flip = e.from < e.to ? 1 : -1;
      const slot = bundle.indexOf(e) - (bundle.length - 1) / 2;
      const d = bundle.length < 2 ? 0 : sameWay ? slot * sp.port * flip : twin(e) ? sp.pair / 2 : 0;
      const off = [(-(cb[1] - ca[1]) / len) * d, ((cb[0] - ca[0]) / len) * d];
      const oa = [ca[0] + off[0], ca[1] + off[1]];
      const ob = [cb[0] + off[0], cb[1] + off[1]];
      const p = leave(e.from, oa, ob);
      const q = leave(e.to, ob, oa);
      routes.set(e.i, [p, q]);
    }
    // Ends that meet one side of a box spread along it, each at a place of its own a port's step from
    // the next, as near as they can to where their lines met it; each line then runs to its new ends.
    const sides = new Map();
    for (const e of lines) {
      const pts = routes.get(e.i);
      [[e.from, 0], [e.to, 1]].forEach(([v, end]) => {
        const [x, y, w, h] = box(v);
        const p = pts[end];
        const side = Math.abs(p[1] - y) < 0.5 ? "top" : Math.abs(p[1] - y - h) < 0.5 ? "bottom" : Math.abs(p[0] - x) < 0.5 ? "left" : Math.abs(p[0] - x - w) < 0.5 ? "right" : null;
        if (side) sides.set(`${v}:${side}`, [...(sides.get(`${v}:${side}`) ?? []), { e, end, v, level: side === "top" || side === "bottom" }]);
      });
    }
    for (const ends of sides.values()) {
      if (ends.length < 2) continue;
      const [x, y, w, h] = box(ends[0].v);
      const along = (p, level) => (level ? p[0] : p[1]);
      ends.sort((a, b) => along(routes.get(a.e.i)[a.end], a.level) - along(routes.get(b.e.i)[b.end], b.level) || a.e.i - b.e.i);
      const level = ends[0].level;
      const [lo, hi] = level ? [x + sp.portEdge, x + w - sp.portEdge] : [y + sp.portEdge, y + h - sp.portEdge];
      const { xs } = packPorts(ends.map((a) => [along(routes.get(a.e.i)[a.end], level), 0]), lo, hi, sp.port, 0);
      ends.forEach((a, i) => {
        const pts = [...routes.get(a.e.i)];
        pts[a.end] = level ? [xs[i], pts[a.end][1]] : [pts[a.end][0], xs[i]];
        routes.set(a.e.i, pts);
      });
    }
    for (const e of lines) {
      const [p, q] = routes.get(e.i);
      for (let k = 0; k < n; k += 1) {
        if (k === e.from || k === e.to) continue;
        const r = foot(k);
        if (segmentHits([p, q], [r[0] - S.gap.label, r[1] - S.gap.label, r[2] + 2 * S.gap.label, r[3] + 2 * S.gap.label])) crosses = true;
      }
    }
    place = { centre, box, foot, noteOf, routes };
    if (!crosses || n < 3) break;
    radius *= 1.15;
  }

  // Loops outside the circle: an arc out from the node's outer side.
  const loops = new Map();
  const byNode = new Map();
  for (const e of model.edges) {
    if (e.from === undefined || e.from !== e.to || e.absent || model.nodes[e.from].absent) continue;
    byNode.set(e.from, [...(byNode.get(e.from) ?? []), e]);
  }
  for (const [v, es] of byNode) {
    const b = place.box(v);
    const loopRound = (out, k) => {
      const side = [-out[1], out[0]];
      const [cx, cy] = [b[0] + b[2] / 2, b[1] + b[3] / 2];
      const reach = sp.loop + k * 2 * sp.pair;
      const spreadBy = Math.min(b[2], b[3]) / 4 + k * sp.pair;
      const p1 = borderPoint(b, [cx + out[0] * 1000 + side[0] * spreadBy * 40, cy + out[1] * 1000 + side[1] * spreadBy * 40]);
      const p2 = borderPoint(b, [cx + out[0] * 1000 - side[0] * spreadBy * 40, cy + out[1] * 1000 - side[1] * spreadBy * 40]);
      const edge = borderPoint(b, [cx + out[0] * 1000, cy + out[1] * 1000]);
      return [p1, [edge[0] + out[0] * reach, edge[1] + out[1] * reach], p2];
    };
    // Out from the circle; a loop that would cross its node's note stands on the box's side instead.
    const note = place.noteOf(v);
    const hitsNote = (pts) => note && pts.slice(1).some((q, i) => segmentHits([pts[i], q], note));
    let out = n > 1 ? [Math.cos(angle(v)), Math.sin(angle(v))] : [0, -1];
    if (es.some((e, k) => hitsNote(loopRound(out, k)))) out = [out[0] < -1e-9 ? -1 : 1, 0];
    es.forEach((e, k) => {
      const pts = loopRound(out, k);
      const apex = pts[1];
      const d = e.edge.label ? edgeWords(e.edge.label, ctx) : { w: 0, h: 0 };
      const far = Math.abs(out[0]) * (d.w / 2) + Math.abs(out[1]) * (d.h / 2) + S.gap.label;
      loops.set(e.i, { pts, words: [[apex[0] + out[0] * far, apex[1] + out[1] * far]] });
    });
  }

  const at = looks.map((l, i) => {
    const [cx, cy] = place.centre(i);
    return [cx - l.box[2] / 2 - l.box[0], cy - l.box[3] / 2 - l.box[1]];
  });
  return drawNetwork(resolved, model, ctx, { at, looks, routes: place.routes, loops, ends });
}

/** Where the ray from `from`, inside box r, towards `toward` leaves the box. */
function exitPoint([x, y, w, h], from, toward) {
  const dx = toward[0] - from[0];
  const dy = toward[1] - from[1];
  let t = Infinity;
  if (dx > 1e-9) t = Math.min(t, (x + w - from[0]) / dx);
  if (dx < -1e-9) t = Math.min(t, (x - from[0]) / dx);
  if (dy > 1e-9) t = Math.min(t, (y + h - from[1]) / dy);
  if (dy < -1e-9) t = Math.min(t, (y - from[1]) / dy);
  if (!Number.isFinite(t)) return [...from];
  return [from[0] + dx * t, from[1] + dy * t];
}
