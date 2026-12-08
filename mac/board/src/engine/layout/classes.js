// Lays out a network of style classes (package P7).
//
// Today's rules, from the chapters' class diagrams. Classes in layers, top down, with right-angled
// lines in the gaps. Boxes differ in size, so a layer is as tall as its tallest box and its boxes
// hang from one top line. Which way a relation points: the owner above what it owns, an interface
// or a parent above who implements it; a relation that would close a loop is drawn against the
// flow. A line longer than one layer passes a spacer in each layer it crosses. A node's layer is
// kept, and the nodes of one layer keep the order they are written in. A relation inside one layer
// runs straight between neighbours, and under the layer when others stand between. Lines on one
// side of a box take their own ports, spread so their ends keep apart; a box with many grows wide
// enough for them; a line between two boxes that line up runs straight; two lines never run down the
// same x in one gap; a loop to itself stands on the box's right.

import { otherGap, assignTracks, bestAttempt, directedOf, drawNetwork, edgeWords, endsOf, nodeLook, packPorts, readNetwork, spacing, straighten } from "./network.js";
import { jobsOf, trimsOf } from "./look.js";

const range = (n) => Array.from({ length: n }, (_, i) => i);
const mean = (xs) => xs.reduce((s, x) => s + x, 0) / xs.length;
const clamp = (x, lo, hi) => Math.min(Math.max(x, lo), hi);

/** Which relations run upward on the page, and the order relations are taken in when layering. */
const UPWARD = new Set(["implements", "extends"]);
const PRIORITY = ["implements", "extends", "owns", "holds", "knows", "uses"];
const priority = (kind) => (PRIORITY.includes(kind) ? PRIORITY.indexOf(kind) : PRIORITY.length);

/**
 * @param {object[]} resolvedList one Resolved per state (one in this build)
 * @param {{room: string, measure: object, style: object, plan: object[], layFor: Function}} ctx
 * @returns {object} a Laid (contracts/laid.schema.json)
 */
export function lay(resolvedList, ctx) {
  // In the system look (look.js), each class tinted by its job and the full diagram trimmed. Across the page unless the
  // figure says down, the room asks for it (index.js narrower), or it has groups, whose frames keep to rows.
  const model = readNetwork(resolvedList[0]);
  const across = ctx.down ? false : model.net.direction !== "down" && !model.groups.length;
  ctx = { ...ctx, across, look: { kind: "class", jobs: jobsOf(model.net), trims: trimsOf(model) } };
  // Words that find no clean place get room on the next try: first beside their line's ends on its
  // boxes' sides, then beside its spacers too, then more room between layers and neighbours.
  const tried = [];
  const reserve = new Set();
  for (let attempt = 0; attempt < 4; attempt += 1) {
    const more = Math.max(0, attempt - 2);
    const extra = { gap: more * ctx.style.sizes.small * 2, sep: more * (ctx.style.gap.sibling / 2), port: more * (ctx.style.sizes.small / 2), single: more >= 1, reserve, spacers: attempt >= 2 };
    tried.push(attemptLayout(resolvedList, ctx, extra));
    if (tried[attempt].clean) break;
    for (const i of tried[attempt].unclean) reserve.add(i);
  }
  return bestAttempt(tried).f.finish({ plan: ctx.plan });
}

function attemptLayout(resolvedList, ctx, extra) {
  const resolved = resolvedList[0];
  const model = readNetwork(resolved);
  const S = ctx.style;
  const sp = spacing(S, "classes");
  // Across the page the layout below works on the figure turned on its side: layers are columns, a layer's order runs
  // down. Every box and every line's words are measured turned, and the places turned back at the end.
  const across = ctx.across;
  const turn = (look) => (across ? { ...look, w: look.h, h: look.w, box: [look.box[1], look.box[0], look.box[3], look.box[2]], head: 0, under: 0 } : look);
  const ew = (text) => {
    const d = edgeWords(text, ctx);
    return across ? { ...d, w: d.h, h: d.w } : d;
  };
  const ends = (edge) => endsOf(edge, "classes", directedOf("classes", model.net));
  /** [length along the line, half its width] of what an edge draws at one end. */
  const marker = (edge, atFrom) => {
    const e = ends(edge);
    return (atFrom ? e.start : e.end) ? [S.line.arrow, S.line.arrow / 2] : [0, 0];
  };
  const portGap = sp.port + extra.port;
  const endGap = S.gap.lane;
  const sideRoom = S.gap.sibling + S.gap.line;
  // A line in extra.reserve has room for its words beside its ends, before the next end on that side:
  // their width and their gap on both sides (otherGap). The last end on a side has the outside to itself.
  const wordRoom = (e) => (e && extra.reserve.has(e.i) && e.edge.label ? ew(e.edge.label).w + otherGap(sp.label) : 0);

  const n = model.nodes.length;
  let drawn = model.nodes.map((node) => nodeLook(node, ctx));
  let looks = drawn.map(turn);
  const rels = model.edges.filter((e) => e.from !== undefined && e.to !== undefined && !e.absent && !model.nodes[e.from].absent && !model.nodes[e.to].absent);
  const selfs = rels.filter((e) => e.from === e.to);
  const others = rels.filter((e) => e.from !== e.to);

  // Layers: a relation joins the downward graph unless it would close a loop; then it is drawn going up.
  const downOf = range(n).map(() => []);
  const reaches = (a, b) => {
    const seen = new Set();
    const todo = [a];
    while (todo.length) {
      const u = todo.pop();
      if (u === b) return true;
      if (seen.has(u)) continue;
      seen.add(u);
      todo.push(...downOf[u]);
    }
    return false;
  };
  const flow = [];
  for (const k of range(others.length).sort((a, b) => priority(others[a].edge.kind) - priority(others[b].edge.kind) || a - b)) {
    const e = others[k];
    let [a, b] = [e.from, e.to];
    if (UPWARD.has(e.edge.kind)) [a, b] = [b, a];
    if (reaches(b, a)) [a, b] = [b, a];
    else downOf[a].push(b);
    flow.push([a, b]);
  }
  let layer = new Array(n).fill(0);
  for (let changed = true, pass = 0; changed && pass <= n + 1; pass += 1) {
    changed = false;
    for (const [a, b] of flow) {
      if (layer[b] < layer[a] + 1) {
        layer[b] = layer[a] + 1;
        changed = true;
      }
    }
  }
  // A class only pointed down from sits just above the highest thing it points at.
  for (let u = 0; u < n; u += 1) {
    if (flow.some(([, b]) => b === u)) continue;
    const below = flow.filter(([a]) => a === u).map(([, b]) => layer[b]);
    if (below.length) layer[u] = Math.min(...below) - 1;
  }
  // With no relation to order them, the classes stand in rows about as many as they are long, in the
  // order written, not in one long row.
  if (!others.length && n > 3 && !model.nodes.some((node) => Number.isInteger(node.node.layer))) {
    const perRow = Math.ceil(Math.sqrt(n));
    layer = layer.map((_, v) => Math.floor(v / perRow));
  }
  // The writer's layers win; a class without one keeps its own. Empty layers close up.
  model.nodes.forEach((node) => {
    if (Number.isInteger(node.node.layer)) layer[node.i] = node.node.layer;
  });
  const used = [...new Set(layer)].sort((a, b) => a - b);
  layer = layer.map((l) => used.indexOf(l));

  // Each relation runs down from the upper class to the lower one, or across a layer.
  const edges = [];
  const acrossRow = [];
  for (const e of others) {
    const [a, b] = [e.from, e.to];
    if (layer[a] === layer[b]) acrossRow.push([a, b, e]);
    else if (layer[a] < layer[b]) edges.push([a, b, e, false]);
    else edges.push([b, a, e, true]);
  }

  // Spacers for relations longer than one layer.
  const vLayer = [...layer];
  const dummy = new Array(n).fill(false);
  const chains = [];
  for (const [a, b] of edges) {
    const chain = [a];
    for (let l = layer[a] + 1; l < layer[b]; l += 1) {
      vLayer.push(l);
      dummy.push(true);
      chain.push(vLayer.length - 1);
    }
    chains.push([...chain, b]);
  }
  const vertices = vLayer.length;
  const up = range(vertices).map(() => []);
  const under = range(vertices).map(() => []);
  const segments = [];
  for (const chain of chains) {
    for (let i = 0; i + 1 < chain.length; i += 1) {
      segments.push([chain[i], chain[i + 1]]);
      up[chain[i + 1]].push(chain[i]);
      under[chain[i]].push(chain[i + 1]);
    }
  }
  const layers = Math.max(0, ...vLayer) + 1;
  let rows = range(layers).map((l) => range(vertices).filter((v) => vLayer[v] === l));

  const positions = (rs) => {
    const p = new Array(vertices).fill(0);
    for (const r of rs) r.forEach((v, i) => (p[v] = i));
    return p;
  };
  // What an order costs: lines between two layers that cross, and for a relation inside a layer
  // that runs under it, each line down from a vertex standing between its two ends.
  const crossings = (rs) => {
    const p = positions(rs);
    let count = 0;
    for (let i = 0; i < segments.length; i += 1) {
      for (let j = i + 1; j < segments.length; j += 1) {
        const [s, t] = [segments[i], segments[j]];
        if (vLayer[s[0]] === vLayer[t[0]] && (p[s[0]] - p[t[0]]) * (p[s[1]] - p[t[1]]) < 0) count += 1;
      }
    }
    for (const [a, b] of acrossRow) {
      const row = rs[layer[a]];
      const [lo, hi] = [p[a], p[b]].sort((x, y) => x - y);
      for (let i = lo + 1; i < hi; i += 1) count += Math.max(1, under[row[i]].length);
    }
    return count;
  };
  // The order inside a layer is the engine's, so lines cross least (figure.json layout.classes); the
  // order written breaks ties. Sweeps by the mean place of each vertex's neighbours, then swaps of
  // neighbours while a swap crosses fewer; an order is kept only when it crosses fewer than the best.
  const written = (v) => (v < n ? v : n + v);
  const reorder = (rs, l, near) => {
    const p = positions(rs);
    const key = (v) => (near[v].length ? mean(near[v].map((x) => p[x])) : p[v]);
    rs[l].sort((a, b) => key(a) - key(b) || written(a) - written(b));
  };
  let best = rows.map((r) => [...r]);
  let bestCount = crossings(rows);
  for (let round = 0; round < 8 && bestCount > 0; round += 1) {
    for (const downward of [true, false]) {
      for (const l of downward ? range(layers).slice(1) : range(layers).slice(0, -1).reverse()) reorder(rows, l, downward ? up : under);
      const count = crossings(rows);
      if (count < bestCount) {
        best = rows.map((r) => [...r]);
        bestCount = count;
      }
    }
  }
  rows = best;
  for (let changed = true, pass = 0; changed && bestCount > 0 && pass < 2 * vertices; pass += 1) {
    changed = false;
    for (const row of rows) {
      for (let i = 0; i + 1 < row.length; i += 1) {
        [row[i], row[i + 1]] = [row[i + 1], row[i]];
        const count = crossings(rows);
        if (count < bestCount) {
          bestCount = count;
          changed = true;
        } else [row[i], row[i + 1]] = [row[i + 1], row[i]];
      }
    }
  }

  // Across a layer: neighbours are joined straight, others under the layer.
  const pos = new Map();
  rows.forEach((row) => row.forEach((v, i) => pos.set(v, i)));
  const side = [];
  const below = [];
  const room = new Map();
  acrossRow.forEach(([a, b, e], j) => {
    const row = rows[layer[a]];
    const [lo, hi] = [pos.get(a), pos.get(b)].sort((x, y) => x - y);
    const pairKey = `${row[lo]}:${row[hi]}`;
    // On a late attempt, a second line between the same neighbours goes under the row, where its words have room.
    if (hi - lo > 1 || (extra.single && room.has(pairKey))) {
      below.push(j);
      return;
    }
    side.push(j);
    // Room for the line's ends, its words over it, and its count beside its far end, clear of the box.
    const many = e.edge.many ? ew(e.edge.many).w + 2 * sp.label : 0;
    const need = marker(e.edge, true)[0] + marker(e.edge, false)[0] + S.pad.box[0] + Math.max(e.edge.label ? ew(e.edge.label).w + 2 * sp.label : 0, many);
    room.set(pairKey, Math.max(room.get(pairKey) ?? 0, sideRoom, need));
  });

  // A box with many lines on one side grows wide enough to give each its own port.
  const halves = new Map();
  const afters = new Map();
  const addHalf = (v, where, half, after = 0) => {
    halves.set(`${v}:${where}`, [...(halves.get(`${v}:${where}`) ?? []), half]);
    afters.set(`${v}:${where}`, [...(afters.get(`${v}:${where}`) ?? []), after]);
  };
  chains.forEach((chain, k) => {
    const [, , e, flipped] = edges[k];
    addHalf(chain[0], "bottom", marker(e.edge, !flipped)[1], wordRoom(e));
    addHalf(chain[chain.length - 1], "top", marker(e.edge, flipped)[1], wordRoom(e));
  });
  for (const j of below) {
    const [a, b, e] = acrossRow[j];
    addHalf(a, "bottom", marker(e.edge, true)[1]);
    addHalf(b, "bottom", marker(e.edge, false)[1]);
  }
  const widen = new Array(n).fill(0);
  for (const [key, hs] of halves) {
    const v = Number(key.split(":")[0]);
    const room = [...afters.get(key)].sort((a, b) => a - b).slice(0, -1).reduce((sum, x) => sum + x, 0);
    const least = (hs.length - 1) * Math.max(portGap, 2 * Math.max(...hs) + endGap) + room + 2 * sp.portEdge;
    widen[v] = Math.max(widen[v], least);
  }
  drawn = model.nodes.map((node, v) => (widen[v] > looks[v].box[2] ? nodeLook(node, ctx, across ? { minH: widen[v] } : { minW: widen[v] }) : drawn[v]));
  looks = drawn.map(turn);
  const boxW = (v) => looks[v].box[2];
  const boxX = (v) => looks[v].box[0];

  // Room for loops to itself on a box's right.
  const loopRoom = new Array(n).fill(0);
  const loopsOf = new Map();
  for (const e of selfs) loopsOf.set(e.from, [...(loopsOf.get(e.from) ?? []), e]);
  for (const [u, es] of loopsOf) {
    const widest = Math.max(0, ...es.map((e) => (e.edge.label ? ew(e.edge.label).w + sp.label : 0)));
    loopRoom[u] = sp.loop + sp.pair * 2 * (es.length - 1) + widest + sp.label;
  }

  // Places across: each row packed as near as it can to its neighbours' mean.
  // A spacer of a line with words is, with extra.spacers, wide enough for the words on either side of it.
  const spacerOf = new Map();
  chains.forEach((chain, k) => chain.slice(1, -1).forEach((u) => spacerOf.set(u, edges[k][2])));
  const width = range(vertices).map((v) => (v < n ? looks[v].w + 2 * loopRoom[v] : (extra.spacers && spacerOf.get(v) && wordRoom(spacerOf.get(v)) ? sp.dummyCross + 2 * wordRoom(spacerOf.get(v)) : sp.dummyCross)));
  const sep = (a, b) => (width[a] + width[b]) / 2 + Math.max(dummy[a] || dummy[b] ? sp.sepDummy : sp.sep + extra.sep, room.get(`${a}:${b}`) ?? 0);
  const c = new Array(vertices).fill(0);
  const pack = (row, desired) => {
    if (!row.length) return;
    const fwd = [...desired];
    const bwd = [...desired];
    for (let i = 1; i < row.length; i += 1) fwd[i] = Math.max(desired[i], fwd[i - 1] + sep(row[i - 1], row[i]));
    for (let i = row.length - 2; i >= 0; i -= 1) bwd[i] = Math.min(desired[i], bwd[i + 1] - sep(row[i], row[i + 1]));
    row.forEach((v, i) => (c[v] = (fwd[i] + bwd[i]) / 2));
  };
  const toward = (vs, v) => (vs.length ? mean(vs.map((x) => c[x])) : c[v]);
  for (const r of rows) pack(r, r.map(() => 0));
  for (let round = 0; round < 4; round += 1) {
    for (let l = 1; l < layers; l += 1) pack(rows[l], rows[l].map((v) => toward(up[v], v)));
    for (let l = layers - 2; l >= 0; l -= 1) pack(rows[l], rows[l].map((v) => toward(under[v], v)));
  }
  for (let l = 1; l < layers; l += 1) pack(rows[l], rows[l].map((v) => toward(up[v], v)));
  // The drawing is as wide as its widest row packed tight: that row closes up, and no other row reaches past it.
  const need = rows.map((r) => (r.length ? (width[r[0]] + width[r[r.length - 1]]) / 2 + r.slice(1).reduce((s, b, i) => s + sep(r[i], b), 0) : 0));
  if (rows.some((r) => r.length)) {
    const widest = range(layers).reduce((m, l) => (need[l] > need[m] ? l : m), 0);
    const wr = rows[widest];
    const middle = (c[wr[0]] - width[wr[0]] / 2 + c[wr[wr.length - 1]] + width[wr[wr.length - 1]] / 2) / 2;
    const lo = middle - need[widest] / 2;
    const hi = middle + need[widest] / 2;
    for (const r of rows) {
      r.forEach((v, i) => (c[v] = Math.max(c[v], i === 0 ? lo + width[v] / 2 : c[r[i - 1]] + sep(r[i - 1], v))));
      for (let i = r.length - 1; i >= 0; i -= 1) {
        const v = r[i];
        c[v] = Math.min(c[v], i === r.length - 1 ? hi - width[v] / 2 : c[r[i + 1]] - sep(v, r[i + 1]));
      }
    }
  }
  const margin = sp.margin;
  const low = Math.min(...range(vertices).map((v) => c[v] - width[v] / 2));
  for (let v = 0; v < vertices; v += 1) c[v] += margin - low;
  // A node's box, across: its footprint is centred on c.
  const boxLeft = (v) => c[v] - looks[v].w / 2 + boxX(v);
  const boxMid = (v) => boxLeft(v) + boxW(v) / 2;

  // Ports: every line into or out of the top or bottom of a box takes its own place along that side.
  const span = (v) => [boxLeft(v) + sp.portEdge, boxLeft(v) + boxW(v) - sp.portEdge];
  const half = (edge, atFrom) => marker(edge, atFrom)[1] || 1.5;
  const endsAt = new Map();
  const addEnd = (v, where, item) => endsAt.set(`${v}:${where}`, [...(endsAt.get(`${v}:${where}`) ?? []), item]);
  const manyRoom = (e) => (e.edge.many ? sp.label + ew(e.edge.many).w / 2 : 0);
  const at = (v) => (v < n ? boxMid(v) : c[v]);
  chains.forEach((chain, k) => {
    const [a, b] = [chain[0], chain[chain.length - 1]];
    const [, , e, flipped] = edges[k];
    let da;
    let db;
    if (chain.length === 2) {
      const lo = Math.max(span(a)[0], span(b)[0]);
      const hi = Math.min(span(a)[1], span(b)[1]);
      if (lo <= hi) da = db = clamp((at(a) + at(b)) / 2, lo, hi);
      else [da, db] = [clamp(at(b), ...span(a)), at(b)];
    } else {
      da = clamp(c[chain[1]], ...span(a));
      db = clamp(c[chain[chain.length - 2]], ...span(b));
    }
    // The end with a count keeps room for it beside the line.
    const r = manyRoom(e);
    addEnd(a, "bottom", { key: `c:${k}:0`, desired: da, other: at(chain[1]), half: Math.max(half(e.edge, !flipped), flipped ? r : 0), after: wordRoom(e) });
    addEnd(b, "top", { key: `c:${k}:1`, desired: db, other: at(chain[chain.length - 2]), half: Math.max(half(e.edge, flipped), flipped ? 0 : r), after: wordRoom(e) });
  });
  for (const j of below) {
    const [a, b, e] = acrossRow[j];
    addEnd(a, "bottom", { key: `u:${j}:0`, desired: clamp(at(b), ...span(a)), other: at(b), half: half(e.edge, true) });
    addEnd(b, "bottom", { key: `u:${j}:1`, desired: clamp(at(a), ...span(b)), other: at(a), half: half(e.edge, false) });
  }
  const port = new Map();
  const gapsOf = new Map();
  for (const [where, items] of endsAt) {
    items.sort((p, q) => p.other - q.other || p.desired - q.desired || (p.key < q.key ? -1 : 1));
    const v = Number(where.split(":")[0]);
    const { xs, gaps } = packPorts(items.map((it) => [it.desired, it.half, it.after ?? 0]), ...span(v), portGap, endGap);
    items.forEach((it, i) => port.set(it.key, xs[i]));
    gapsOf.set(where, gaps);
  }
  /** Whether the end `key` can move to x and keep its order and its distance from its neighbours. */
  const fits = (key, x) => {
    for (const [where, items] of endsAt) {
      const i = items.findIndex((it) => it.key === key);
      if (i < 0) continue;
      const gaps = gapsOf.get(where);
      const [lo, hi] = span(Number(where.split(":")[0]));
      if (x < lo - 0.01 || x > hi + 0.01) return false;
      if (i > 0 && x - port.get(items[i - 1].key) < gaps[i - 1] - 0.01) return false;
      if (i < items.length - 1 && port.get(items[i + 1].key) - x < gaps[i] - 0.01) return false;
      return true;
    }
    return false;
  };
  // A line between two boxes that line up runs straight down when one end can move to the other's place.
  for (let round = 0; round < 2; round += 1) {
    chains.forEach((chain, k) => {
      if (chain.length !== 2) return;
      const [o, i] = [`c:${k}:0`, `c:${k}:1`];
      if (Math.abs(port.get(o) - port.get(i)) < 0.5) return;
      if (fits(i, port.get(o))) port.set(i, port.get(o));
      else if (fits(o, port.get(i))) port.set(o, port.get(i));
    });
  }
  // A spacer close to where its line already runs moves onto it, so the line has no small jog: always
  // when it is very close, and from a step aside of up to a lane when its row keeps its room there. A
  // first spacer that can't move takes its line's port instead, when the port can move there.
  const spacerRoom = (v, x) => {
    const row = rows[vLayer[v]];
    const i = row.indexOf(v);
    return (i === 0 || x - c[row[i - 1]] >= sep(row[i - 1], v) - 0.5) && (i === row.length - 1 || c[row[i + 1]] - x >= sep(v, row[i + 1]) - 0.5);
  };
  // Rounds until nothing moves, since a spacer's room opens when its neighbour has moved.
  for (let round = 0, moved = true; moved && round < 8; round += 1) {
    moved = false;
    const was = [...c];
    chains.forEach((chain, k) => {
      let here = port.get(`c:${k}:0`);
      chain.slice(1, -1).forEach((v, i) => {
        const d = Math.abs(c[v] - here);
        if (d >= 0.5 && (d < sp.snap || (d < sp.lane && spacerRoom(v, here)))) c[v] = here;
        else if (d >= 0.5 && i === 0 && d < sp.lane && fits(`c:${k}:0`, c[v])) [moved] = [true, port.set(`c:${k}:0`, c[v])];
        here = c[v];
      });
      const d = Math.abs(port.get(`c:${k}:1`) - here);
      if (chain.length > 2 && d >= 0.5 && d < sp.lane && fits(`c:${k}:1`, here)) [moved] = [true, port.set(`c:${k}:1`, here)];
      // From the far end too: the last spacers, standing on one line just aside of the end they run
      // to, move onto it together when their rows have room.
      const end = port.get(`c:${k}:1`);
      const inner = chain.slice(1, -1);
      const last = inner.length ? c[inner[inner.length - 1]] : end;
      const tail = [];
      for (let j = inner.length - 1; j >= 0 && Math.abs(c[inner[j]] - last) < 0.5; j -= 1) tail.push(inner[j]);
      if (tail.length && Math.abs(last - end) >= 0.5 && Math.abs(last - end) < sp.lane && tail.every((v) => spacerRoom(v, end))) for (const v of tail) c[v] = end;
    });
    if (c.some((x, v) => Math.abs(x - was[v]) >= 0.5)) moved = true;
  }
  // A line still not straight runs straight where its two ends and every spacer it passes can all
  // stand at one place, keeping their order and step on their side and in their row.
  const roomOf = (key) => {
    for (const [where, items] of endsAt) {
      const i = items.findIndex((it) => it.key === key);
      if (i < 0) continue;
      const gaps = gapsOf.get(where);
      let [lo, hi] = span(Number(where.split(":")[0]));
      if (i > 0) lo = Math.max(lo, port.get(items[i - 1].key) + gaps[i - 1]);
      if (i < items.length - 1) hi = Math.min(hi, port.get(items[i + 1].key) - gaps[i]);
      return [lo, hi];
    }
    return [Infinity, -Infinity];
  };
  const rowRoom = (v) => {
    const row = rows[vLayer[v]];
    const i = row.indexOf(v);
    return [i === 0 ? -Infinity : c[row[i - 1]] + sep(row[i - 1], v), i === row.length - 1 ? Infinity : c[row[i + 1]] - sep(v, row[i + 1])];
  };
  chains.forEach((chain, k) => {
    const [o, i] = [`c:${k}:0`, `c:${k}:1`];
    const inner = chain.slice(1, -1);
    if (inner.every((v) => Math.abs(c[v] - port.get(o)) < 0.5) && Math.abs(port.get(i) - port.get(o)) < 0.5) return;
    let [lo, hi] = [-Infinity, Infinity];
    for (const [a, b] of [roomOf(o), roomOf(i), ...inner.map(rowRoom)]) [lo, hi] = [Math.max(lo, a - 0.01), Math.min(hi, b + 0.01)];
    if (lo > hi) return;
    const x = [port.get(o), port.get(i)].find((p) => p >= lo && p <= hi) ?? Math.min(Math.max((port.get(o) + port.get(i)) / 2, lo), hi);
    port.set(o, x);
    port.set(i, x);
    for (const v of inner) c[v] = x;
  });
  // Two lines must not run down the same x in one gap, where one would hide the other: a port moves aside.
  const uprights = () => {
    const out = [];
    chains.forEach((chain, k) => {
      let here = port.get(`c:${k}:0`);
      for (let i = 0; i + 1 < chain.length; i += 1) {
        const last = i === chain.length - 2;
        const there = last ? port.get(`c:${k}:1`) : c[chain[i + 1]];
        const gi = vLayer[chain[i]];
        if (Math.abs(there - here) < 0.5) out.push({ gi, x: here, line: `c${k}`, upper: true, lower: true, moves: i === 0 ? `c:${k}:0` : last ? `c:${k}:1` : null });
        else {
          out.push({ gi, x: here, line: `c${k}`, upper: true, lower: false, moves: i === 0 ? `c:${k}:0` : null });
          out.push({ gi, x: there, line: `c${k}`, upper: false, lower: true, moves: last ? `c:${k}:1` : null });
        }
        here = there;
      }
    });
    for (const j of below) {
      const [a] = acrossRow[j];
      out.push({ gi: layer[a], x: port.get(`u:${j}:0`), line: `u${j}`, upper: true, lower: false, moves: `u:${j}:0` });
      out.push({ gi: layer[a], x: port.get(`u:${j}:1`), line: `u${j}`, upper: true, lower: false, moves: `u:${j}:1` });
    }
    return out;
  };
  const nudges = [1, -1, 1.5, -1.5, 2, -2, 3, -3, 4, -4].map((m) => m * S.gap.line);
  for (let round = 0; round < 12; round += 1) {
    let moved = false;
    const pieces = uprights();
    outer: for (let i = 0; i < pieces.length; i += 1) {
      const p = pieces[i];
      for (const q of pieces.slice(i + 1)) {
        if (p.gi !== q.gi || p.line === q.line || Math.abs(p.x - q.x) >= 3 || !((p.upper && q.lower) || (p.lower && q.upper))) continue;
        for (const key of [q.moves, p.moves]) {
          if (key === null) continue;
          for (const d of nudges) {
            const x = port.get(key) + d;
            if (fits(key, x) && pieces.every((r) => r.gi !== p.gi || r.moves === key || Math.abs(x - r.x) >= 3)) {
              port.set(key, x);
              moved = true;
              break outer;
            }
          }
        }
      }
    }
    if (!moved) break;
  }

  // Level runs in one gap take separate tracks. The last gap is under the bottom row, for lines across it.
  const runs = range(layers).map(() => []);
  chains.forEach((chain, k) => {
    let here = port.get(`c:${k}:0`);
    for (let i = 0; i + 1 < chain.length; i += 1) {
      const there = i === chain.length - 2 ? port.get(`c:${k}:1`) : c[chain[i + 1]];
      if (Math.abs(there - here) >= 0.5) runs[vLayer[chain[i]]].push({ lo: Math.min(here, there), hi: Math.max(here, there), key: `${k}:${i}`, up: [here], down: [there] });
      here = there;
    }
  });
  for (const j of below) {
    const [a] = acrossRow[j];
    const [xa, xb] = [port.get(`u:${j}:0`), port.get(`u:${j}:1`)];
    runs[layer[a]].push({ lo: Math.min(xa, xb), hi: Math.max(xa, xb), key: `u${j}`, up: [xa, xb], down: [] });
  }
  const tracks = new Map();
  const trackCount = runs.map((group) => {
    const got = assignTracks(group, sp.track);
    for (const [key, t] of got.tracks) tracks.set(key, t);
    return Math.max(got.count, 1);
  });

  const band = range(layers).map((l) => Math.max(0, ...rows[l].filter((v) => v < n).map((v) => looks[v].h)));
  const labelled = range(layers).map((gi) => {
    const rs = edges.filter((_, k) => vLayer[chains[k][0]] <= gi && gi < vLayer[chains[k][chains[k].length - 1]]).map((x) => x[2]);
    for (const j of below) if (layer[acrossRow[j][0]] === gi) rs.push(acrossRow[j][2]);
    return Math.max(0, ...rs.map((e) => Math.max(e.edge.label ? ew(e.edge.label).h : 0, e.edge.many ? ew(e.edge.many).h : 0)));
  });
  const halfGap = S.gap.layer / 2;
  const gaps = range(layers - 1).map((gi) => halfGap + sp.track * (trackCount[gi] - 1) + halfGap + (labelled[gi] ? labelled[gi] + sp.label + extra.gap : 0));
  const bottomRuns = below.some((j) => layer[acrossRow[j][0]] === layers - 1);
  gaps.push(bottomRuns ? halfGap + sp.track * (trackCount[layers - 1] - 1) + sp.label + (labelled[layers - 1] ? labelled[layers - 1] + sp.label : 0) : 0);
  const tops = [margin];
  for (let l = 1; l < layers; l += 1) tops.push(tops[l - 1] + band[l - 1] + gaps[l - 1]);
  const trackAt = (key, gi) => tops[gi] + band[gi] + halfGap + (labelled[gi] ? (labelled[gi] + sp.label) / 2 : 0) + tracks.get(key) * sp.track;
  const boxTop = (v) => tops[vLayer[v]] + looks[v].box[1];
  const boxBottom = (v) => tops[vLayer[v]] + looks[v].box[1] + looks[v].box[3];
  const outBottom = (v) => tops[vLayer[v]] + looks[v].h;

  const routes = new Map();
  chains.forEach((chain, k) => {
    const [, , e, flipped] = edges[k];
    const start = chain[0];
    const pts = [[port.get(`c:${k}:0`), outBottom(start)]];
    let here = port.get(`c:${k}:0`);
    for (let i = 0; i + 1 < chain.length; i += 1) {
      const [u, v] = [chain[i], chain[i + 1]];
      const last = i === chain.length - 2;
      let there = last ? port.get(`c:${k}:1`) : c[v];
      if (Math.abs(there - here) < 0.5) there = here;
      if (tracks.has(`${k}:${i}`) && Math.abs(there - here) >= 0.5) {
        const t = trackAt(`${k}:${i}`, vLayer[u]);
        pts.push([here, t], [there, t]);
      }
      if (last) pts.push([there, boxTop(v)]);
      else pts.push([there, tops[vLayer[v]] + band[vLayer[v]]]);
      here = there;
    }
    const straight = straighten(pts);
    routes.set(e.i, flipped ? straight.reverse() : straight);
  });
  for (const j of below) {
    const [a, b, e] = acrossRow[j];
    const [xa, xb, t] = [port.get(`u:${j}:0`), port.get(`u:${j}:1`), trackAt(`u${j}`, layer[a])];
    routes.set(e.i, [[xa, outBottom(a)], [xa, t], [xb, t], [xb, outBottom(b)]]);
  }
  // Neighbours: level lines between the facing sides, spread down the shorter box, below both names.
  const pairs = new Map();
  for (const j of side) {
    const [a, b] = acrossRow[j];
    const [l, r] = pos.get(a) < pos.get(b) ? [a, b] : [b, a];
    pairs.set(`${l}:${r}`, [...(pairs.get(`${l}:${r}`) ?? []), j]);
  }
  for (const [key, js] of pairs) {
    const [l, r] = key.split(":").map(Number);
    const top = Math.max(boxTop(l), boxTop(r));
    const h = Math.min(boxBottom(l), boxBottom(r)) - top;
    const head = Math.max(looks[l].head, looks[r].head);
    // Below both names when there is room for every line there; else down the whole shorter box.
    const step = portGap;
    let lo = top + head + S.gap.line;
    let hi = top + h - S.gap.line;
    if (hi - lo < step * (js.length - 1)) [lo, hi] = [top + sp.portEdge, top + h - S.gap.line];
    const used = Math.min(step * (js.length - 1), Math.max(0, hi - lo));
    const first = clamp(top + h / 2 - used / 2, lo, Math.max(lo, hi - used));
    js.forEach((j, i) => {
      const [a, b, e] = acrossRow[j];
      const y = js.length > 1 ? first + (used * i) / (js.length - 1) : clamp(top + h / 2, lo, hi);
      const edgeX = new Map([
        [l, boxLeft(l) + boxW(l)],
        [r, boxLeft(r)],
      ]);
      routes.set(e.i, [[edgeX.get(a), y], [edgeX.get(b), y]]);
    });
  }
  // Loops to itself on a box's right (on its left when a neighbour's line meets its right), one under
  // another while they fit, else one around another.
  const meetsRight = new Set();
  const meetsLeft = new Set();
  const sideYs = new Map();
  for (const [key, js] of pairs) {
    const [l, r] = key.split(":").map(Number);
    meetsRight.add(l);
    meetsLeft.add(r);
    for (const j of js) {
      const y = routes.get(acrossRow[j][2].i)[0][1];
      sideYs.set(`${l}:right`, [...(sideYs.get(`${l}:right`) ?? []), y]);
      sideYs.set(`${r}:left`, [...(sideYs.get(`${r}:left`) ?? []), y]);
    }
  }
  for (const [u, es] of loopsOf) {
    const toLeft = meetsRight.has(u) && !meetsLeft.has(u);
    const x = boxLeft(u);
    const w = boxW(u);
    const y = boxTop(u);
    const h = boxBottom(u) - y;
    const head = looks[u].head;
    const reach = sp.loop;
    const tall = S.gap.sibling;
    let y0 = Math.max(y + Math.min(h - sp.portEdge, head + S.gap.line), y + S.gap.line);
    const total = (tall + sp.port) * (es.length - 1) + tall;
    // Clear of a neighbour's line meeting the same side.
    const blockers = sideYs.get(`${u}:${toLeft ? "left" : "right"}`) ?? [];
    const clear = (top) => blockers.every((by) => by < top - S.gap.line || by > top + total + S.gap.line);
    if (!clear(y0)) {
      for (let top = y + S.gap.index; top + total <= y + h - S.gap.index; top += S.gap.line) {
        if (clear(top)) {
          y0 = top;
          break;
        }
      }
    }
    const stacked = y0 + total <= y + h - S.gap.index;
    es.forEach((e, k) => {
      let y1;
      let y2;
      let out;
      if (stacked) {
        y1 = y0 + (tall + sp.port) * k;
        y2 = y1 + tall;
        out = reach;
      } else {
        const mid = y + h / 2;
        y1 = Math.max(y + S.gap.index, mid - tall / 2 - sp.port * k);
        y2 = Math.min(y + h - S.gap.index, mid + tall / 2 + sp.port * k);
        out = reach + 2 * sp.pair * k;
      }
      const [edge, outside] = toLeft ? [x, x - out] : [x + w, x + w + out];
      routes.set(e.i, [[edge, y1], [outside, y1], [outside, y2], [edge, y2]]);
    });
  }

  const at_ = model.nodes.map((node, v) => [c[v] - looks[v].w / 2, tops[vLayer[v]]]);
  straightenJogs(routes, model.nodes.map((n, v) => [at_[v][0] + looks[v].box[0], at_[v][1] + looks[v].box[1], looks[v].box[2], looks[v].box[3]]), S.gap.lane, sp.port);
  if (!across) return drawNetwork(resolved, model, ctx, { at: at_, looks: drawn, routes, ends });
  const back = ([x, y]) => [y, x];
  return drawNetwork(resolved, model, ctx, { at: at_.map(back), looks: drawn, routes: new Map([...routes].map(([k, pts]) => [k, pts.map(back)])), ends });
}

/**
 * A line that steps aside by less than a lane between its two upright runs ends straight instead: its end on the box
 * that has room for it slides along that box's side to stand level with the other end, where no other line meets that
 * side within a port's step. In the laid-down frame (layers as rows); routes change in place.
 */
function straightenJogs(routes, boxes, jog, port) {
  const near = (a, b) => Math.abs(a - b) < 0.5;
  const onSide = ([x, y], [bx, by, bw, bh]) => x >= bx - 0.5 && x <= bx + bw + 0.5 && (near(y, by) || near(y, by + bh));
  const ends = () => [...routes.values()].flatMap((pts) => [pts[0], pts[pts.length - 1]]);
  for (const [k, pts] of routes) {
    if (pts.length !== 4) continue;
    const [p0, p1, p2, p3] = pts;
    if (!near(p0[0], p1[0]) || !near(p2[0], p3[0]) || !near(p1[1], p2[1])) continue;
    const d = Math.abs(p0[0] - p3[0]);
    if (d < 0.5 || d >= jog) continue;
    // Try moving the far end to the near end's x, then the near end to the far end's.
    for (const [move, to, at] of [[p3, p0[0], 3], [p0, p3[0], 0]]) {
      const box = boxes.find((b) => onSide(move, b));
      if (!box || to < box[0] + port / 2 || to > box[0] + box[2] - port / 2) continue;
      const others = ends().filter((q) => q !== move && near(q[1], move[1]) && q[0] >= box[0] - 0.5 && q[0] <= box[0] + box[2] + 0.5);
      if (others.some((q) => Math.abs(q[0] - to) < port)) continue;
      const fixed = at === 3 ? p0 : p3;
      routes.set(k, at === 3 ? [fixed, [to, move[1]]] : [[to, move[1]], fixed]);
      break;
    }
  }
}
