// Lays out a network of style system or flow: the layered layout (package P7). states and free
// use its geometry too.
//
// The rules are today's, from the chapters' graph layout: layers along the page so a request reads
// one way; right-angled lines; a line longer than one layer passes a spacer in each layer it
// crosses, so it goes round the boxes; runs that share a gap take tracks of their own; a line that
// goes back is drawn back, and across the page it runs on a rail under the boxes; a decision is
// left and entered at its points, and its other branches leave by its sides. Two things are new:
// boxes differ in size, so a layer is as thick as its thickest box; and a group's nodes stay
// together in each layer, with room kept for the group's box.

import { ontoPill, pillRadius } from "./look.js";
import { NEARER, otherGap, assignTracks, bestAttempt, directedOf, drawNetwork, edgeWords, endsOf, nodeLook, readNetwork, spacing, straighten } from "./network.js";

const range = (n) => Array.from({ length: n }, (_, i) => i);
const mean = (xs) => xs.reduce((s, x) => s + x, 0) / xs.length;

/**
 * A vertex for the geometry from a node's look: its extent along the layers (main) and across them
 * (cross), where its box sits inside, where lines leave and enter, and room kept before or after it
 * across the layers (for loops) or before it along them (for a start dot). beyond is what the node
 * draws past its box's sides across the layers, level with its middle: loops, or across the page its
 * note under the box.
 */
export function vertexOf(look, across, { crossBefore = 0, crossAfter = 0, mainBefore = 0, mainAfter = 0 } = {}) {
  const [bx, by, bw, bh] = look.box;
  const crossLen = across ? bh : bw;
  const mainLen = across ? bw : bh;
  const crossOff = (across ? by : bx) + crossBefore;
  const mainOff = (across ? bx : by) + mainBefore;
  const cross = (across ? look.h : look.w) + crossBefore + crossAfter;
  const main = (across ? look.w : look.h) + mainBefore + mainAfter;
  // Down the page a line leaves from under what hangs under the box (a note), never through it.
  const under = across ? 0 : (look.under ?? 0);
  const beside = look.beside ?? [0, 0];
  return {
    main,
    cross,
    boxCross: [crossOff, crossLen],
    boxMain: [mainOff, mainLen],
    inAt: mainOff,
    outAt: mainOff + mainLen + under,
    mid: mainOff + mainLen / 2,
    pc: crossOff + crossLen / 2 - cross / 2,
    span: crossLen / 2,
    lookOff: across ? [mainBefore, crossBefore] : [crossBefore, mainBefore],
    beyond: across ? [crossBefore, look.h - by - bh] : [crossBefore + beside[0], crossAfter + beside[1]],
  };
}

/**
 * The geometry of a layered graph.
 *
 *   g.verts     one vertexOf per node
 *   g.links     [{from, to, label: {w, h} | null}], by edge index; loops and lines to no node are skipped
 *   g.hint      node -> layer asked for, or null
 *   g.rank      node -> its place in the first order of a layer (default its index)
 *   g.roots     nodes the search for lines that go back starts from
 *   g.first     a node that heads the drawing: every line into it goes back, so it takes the first layer
 *   g.decision  node -> whether it is a decision
 *   g.group     node -> the group it is in, or -1
 *   o           spacing(), plus across, align ("centre" or "start"), extraGap and extraSep
 *
 * Returns {at: node -> [x, y] of its footprint, routes: Map(edge index -> points), gapOf: Map(edge
 * index -> the gap its first stretch crosses), size: [w, h], need and needMain: node -> how long its
 * box must be across the layers and along them to hold the ports the geometry gave it}.
 */
export function layeredGeometry(g, o) {
  const n = g.verts.length;
  const across = !!o.across;
  const links = [];
  g.links.forEach((l, k) => {
    if (l && l.from !== undefined && l.to !== undefined && l.from !== l.to) links.push({ ...l, k });
  });
  const groupOf = (v) => (v < n ? (g.group?.[v] ?? -1) : -1);

  // Which lines go back: a depth-first search from the roots, then from nodes nothing enters.
  const out = range(n).map(() => []);
  const indeg = new Array(n).fill(0);
  links.forEach((l, j) => {
    out[l.from].push(j);
    indeg[l.to] += 1;
  });
  const seen = new Array(n).fill(0);
  const back = new Array(links.length).fill(false);
  const visit = (u) => {
    seen[u] = 1;
    for (const j of out[u]) {
      const v = links[j].to;
      if (seen[v] === 1) back[j] = true;
      else if (seen[v] === 0) visit(v);
    }
    seen[u] = 2;
  };
  for (const u of [...(g.roots ?? []), ...range(n).filter((u) => indeg[u] === 0), ...range(n)]) if (seen[u] === 0) visit(u);
  // A node that must come first (the start state): every line into it is drawn as a way back.
  if (g.first !== undefined && g.first !== null) links.forEach((l, j) => l.to === g.first && (back[j] = true));
  // A way back beside a way there is drawn as the second of a pair, never on the rail.
  const twin = links.map((l, j) => back[j] && links.some((m, i) => i !== j && !back[i] && m.from === l.to && m.to === l.from));
  const down = links.map((l, j) => (back[j] ? [l.to, l.from, j] : [l.from, l.to, j]));

  // Layers: the longest path down; a node only pointed down from sits just above what it points at.
  let layer = new Array(n).fill(0);
  const waiting = new Array(n).fill(0);
  for (const [, b] of down) waiting[b] += 1;
  const ready = range(n).filter((u) => waiting[u] === 0);
  for (let i = 0; i < ready.length; i += 1) {
    const u = ready[i];
    for (const [a, b] of down) {
      if (a !== u) continue;
      layer[b] = Math.max(layer[b], layer[u] + 1);
      waiting[b] -= 1;
      if (waiting[b] === 0) ready.push(b);
    }
  }
  for (let u = 0; u < n; u += 1) {
    if (u === g.first || down.some(([, b]) => b === u)) continue;
    const below = down.filter(([a]) => a === u).map(([, b]) => layer[b]);
    if (below.length) layer[u] = Math.min(...below) - 1;
  }
  // A layer the writer asked for is kept when every line can still run down; otherwise none is.
  if (g.hint?.some((h) => h !== null && h !== undefined)) {
    const asked = (v) => g.hint[v] !== null && g.hint[v] !== undefined;
    const L = layer.map((l, v) => (asked(v) ? g.hint[v] : l));
    for (let pass = 0, changed = true; changed && pass <= n * n; pass += 1) {
      changed = false;
      for (const [a, b] of down) {
        if (L[b] > L[a]) continue;
        if (!asked(b)) L[b] = L[a] + 1;
        else if (!asked(a)) L[a] = L[b] - 1;
        else continue;
        changed = true;
      }
    }
    if (down.every(([a, b]) => L[b] > L[a])) layer = L;
  }
  // With no line to order them, the nodes stand in rows about as many as they are long, not in one long row.
  if (!links.length && n > 3 && !g.hint?.some((h) => h !== null && h !== undefined)) {
    const perRow = Math.ceil(Math.sqrt(n));
    range(n)
      .sort((a, b) => (g.rank?.[a] ?? a) - (g.rank?.[b] ?? b) || a - b)
      .forEach((v, i) => (layer[v] = Math.floor(i / perRow)));
  }
  const used = [...new Set(layer)].sort((a, b) => a - b);
  layer = layer.map((l) => used.indexOf(l));

  // Spacers for lines longer than one layer; a way back takes a rail instead: under the boxes across the page, beside
  // them down it, round the outside, so it never runs up between the lines going down. Down the page only between two
  // boxes alone in their layers, which go straight out to the rail: from a box with neighbours its line crossed theirs,
  // and draw nothing past their box (a note, a loop), which the line would have to pass.
  const bare = (v) => {
    const t = g.verts[v];
    return t.boxCross[0] < 0.5 && t.cross - t.boxCross[1] < 0.5 && t.boxMain[0] < 0.5 && t.main - t.boxMain[1] < 0.5;
  };
  const alone = (v) => bare(v) && !range(n).some((u) => u !== v && layer[u] === layer[v]);
  const vLayer = [...layer];
  const dummy = new Array(n).fill(false);
  const chains = [];
  const chainLink = [];
  const rails = [];
  for (const [a, b, j] of down) {
    if (back[j] && !twin[j] && (across || (alone(a) && alone(b)))) {
      rails.push([a, b, j]);
      continue;
    }
    const chain = [a];
    for (let l = layer[a] + 1; l < layer[b]; l += 1) {
      vLayer.push(l);
      dummy.push(true);
      chain.push(vLayer.length - 1);
    }
    chain.push(b);
    chains.push(chain);
    chainLink.push(j);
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
  const rank = (v) => (v < n ? (g.rank?.[v] ?? v) : n + v);
  let rows = range(layers).map((l) => range(vertices).filter((v) => vLayer[v] === l).sort((a, b) => rank(a) - rank(b)));

  // Fewer crossings: sweeps by the mean place of each vertex's neighbours, keeping the best order.
  const positions = (rs) => {
    const p = new Array(vertices).fill(0);
    for (const r of rs) r.forEach((v, i) => (p[v] = i));
    return p;
  };
  const crossings = (rs) => {
    const p = positions(rs);
    let count = 0;
    for (let i = 0; i < segments.length; i += 1) {
      const s = segments[i];
      for (let j = i + 1; j < segments.length; j += 1) {
        const t = segments[j];
        if (vLayer[s[0]] === vLayer[t[0]] && (p[s[0]] - p[t[0]]) * (p[s[1]] - p[t[1]]) < 0) count += 1;
      }
    }
    return count;
  };
  const reorder = (rs, l, near) => {
    const p = positions(rs);
    const key = new Map(rs[l].map((v) => [v, near[v].length ? mean(near[v].map((x) => p[x])) : p[v]]));
    const groupKey = new Map();
    for (const v of rs[l]) {
      const gi = groupOf(v);
      if (gi >= 0) groupKey.set(gi, [...(groupKey.get(gi) ?? []), key.get(v)]);
    }
    const primary = (v) => (groupOf(v) >= 0 ? mean(groupKey.get(groupOf(v))) : key.get(v));
    rs[l].sort((a, b) => primary(a) - primary(b) || groupOf(a) - groupOf(b) || key.get(a) - key.get(b) || p[a] - p[b]);
  };
  // The first order already keeps a group together.
  for (let l = 0; l < layers; l += 1) {
    const p = positions(rows);
    const first = new Map();
    for (const v of rows[l]) if (groupOf(v) >= 0 && !first.has(groupOf(v))) first.set(groupOf(v), p[v]);
    rows[l].sort((a, b) => (groupOf(a) >= 0 ? first.get(groupOf(a)) : p[a]) - (groupOf(b) >= 0 ? first.get(groupOf(b)) : p[b]) || p[a] - p[b]);
  }
  let best = rows.map((r) => [...r]);
  let bestCount = crossings(rows);
  for (let round = 0; round < 8; round += 1) {
    for (const downward of [true, false]) {
      const order = downward ? range(layers).slice(1) : range(layers).slice(0, -1).reverse();
      for (const l of order) reorder(rows, l, downward ? up : under);
      const count = crossings(rows);
      if (count < bestCount) {
        best = rows.map((r) => [...r]);
        bestCount = count;
      }
    }
  }
  rows = best;

  // Places across the layers: each row packed as near as it can to the mean of its neighbours.
  const verts = g.verts;
  const lead = across ? o.groupPadMain + o.groupHead : o.groupPad;
  const trail = across ? o.groupPadMain : o.groupPad;
  const width = range(vertices).map((v) => (dummy[v] ? o.dummyCross : verts[v].cross));
  const groupSep = (a, b) => (groupOf(a) === groupOf(b) ? 0 : (groupOf(a) >= 0 ? trail : 0) + (groupOf(b) >= 0 ? lead : 0));
  const sep = (a, b) => (width[a] + width[b]) / 2 + (dummy[a] || dummy[b] ? o.sepDummy + (o.extraSep ?? 0) : o.sep + (o.extraSep ?? 0)) + groupSep(a, b);
  const c = new Array(vertices).fill(0);
  const pack = (row, desired) => {
    if (!row.length) return;
    const fwd = [...desired];
    const bwd = [...desired];
    for (let i = 1; i < row.length; i += 1) fwd[i] = Math.max(desired[i], fwd[i - 1] + sep(row[i - 1], row[i]));
    for (let i = row.length - 2; i >= 0; i -= 1) bwd[i] = Math.min(desired[i], bwd[i + 1] - sep(row[i], row[i + 1]));
    row.forEach((v, i) => (c[v] = (fwd[i] + bwd[i]) / 2));
  };
  const toward = (vs, v) => (vs.length ? mean(vs.map((x) => c[x] + (x < n ? verts[x].pc : 0))) - (v < n ? verts[v].pc : 0) : c[v]);
  for (const r of rows) pack(r, r.map(() => 0));
  for (let round = 0; round < 4; round += 1) {
    for (let l = 1; l < layers; l += 1) pack(rows[l], rows[l].map((v) => toward(up[v], v)));
    for (let l = layers - 2; l >= 0; l -= 1) pack(rows[l], rows[l].map((v) => toward(under[v], v)));
  }
  for (let l = 1; l < layers; l += 1) pack(rows[l], rows[l].map((v) => toward(up[v], v)));

  // A group over several layers: whatever is not in it moves out of the band its nodes take, so its
  // box holds its own nodes and no other.
  for (let round = 0; round < 3; round += 1) {
    for (let gi = 0; gi < (o.groups ?? 0); gi += 1) {
      const members = range(n).filter((v) => groupOf(v) === gi);
      const ls = members.map((v) => vLayer[v]);
      if (members.length < 2 || Math.min(...ls) === Math.max(...ls)) continue;
      // First its nodes draw together, round their mean, so the band is no wider than it must be.
      if (round === 0) {
        const middle = mean(members.map((v) => c[v]));
        for (let l = Math.min(...ls); l <= Math.max(...ls); l += 1) {
          const own = rows[l].filter((v) => groupOf(v) === gi);
          if (!own.length) continue;
          const span = own.reduce((sum, v) => sum + width[v], 0) + o.sep * (own.length - 1);
          let at = middle - span / 2;
          const want = new Map();
          for (const v of own) {
            want.set(v, at + width[v] / 2);
            at += width[v] + o.sep;
          }
          pack(rows[l], rows[l].map((v) => want.get(v) ?? c[v]));
        }
      }
      const lo = Math.min(...members.map((v) => c[v] - width[v] / 2)) - lead;
      const hi = Math.max(...members.map((v) => c[v] + width[v] / 2)) + trail;
      for (let l = Math.min(...ls); l <= Math.max(...ls); l += 1) {
        const row = rows[l];
        const first = row.findIndex((v) => groupOf(v) === gi);
        const last = row.length - 1 - [...row].reverse().findIndex((v) => groupOf(v) === gi);
        const split = first >= 0 ? first : row.findIndex((v) => c[v] >= (lo + hi) / 2);
        const left = row.slice(0, split < 0 ? row.length : split);
        const right = first >= 0 ? row.slice(last + 1) : split < 0 ? [] : row.slice(split);
        for (let i = left.length - 1; i >= 0; i -= 1) {
          const v = left[i];
          const limit = i === left.length - 1 ? lo - o.sep - width[v] / 2 : c[left[i + 1]] - sep(v, left[i + 1]);
          c[v] = Math.min(c[v], limit);
        }
        right.forEach((v, i) => {
          const limit = i === 0 ? hi + o.sep + width[v] / 2 : c[right[i - 1]] + sep(right[i - 1], v);
          c[v] = Math.max(c[v], limit);
        });
      }
    }
  }

  const margin = o.margin;
  const edgeLead = (v) => (groupOf(v) >= 0 ? lead : 0);
  const edgeTrail = (v) => (groupOf(v) >= 0 ? trail : 0);
  const low = Math.min(0, ...range(vertices).map((v) => c[v] - width[v] / 2 - edgeLead(v)));
  for (let v = 0; v < vertices; v += 1) c[v] += margin - low;
  const high = Math.max(0, ...range(vertices).map((v) => c[v] + width[v] / 2 + edgeTrail(v)));
  const isDecision = (v) => v < n && !!g.decision?.[v];
  const portMid = (v) => c[v] + (v < n ? verts[v].pc : 0);

  // Ports. Every line meets the side of a box at a place of its own: the ends on one side spread
  // along it in the order of where their lines go, a port's step apart so no two heads touch, and
  // further apart where two lines run side by side between the same two boxes with words to fit
  // between them. need is how long each side must be to hold its ports; the layout grows a box that
  // is too short and lays out again.
  const leaving = range(n).map(() => []);
  const entering = range(n).map(() => []);
  chains.forEach((chain, k) => {
    leaving[chain[0]].push(k);
    entering[chain[chain.length - 1]].push(k);
  });
  const portOut = new Array(chains.length).fill(0);
  const portIn = new Array(chains.length).fill(0);
  const railPort = new Map();
  let dotPort = null;
  const need = new Array(n).fill(0);
  const needMain = new Array(n).fill(0);
  const exitSide = new Array(chains.length).fill(0);
  const pairOf = (k) => (typeof k === "number" && chains[k].length === 2 ? `${Math.min(...chains[k])}:${Math.max(...chains[k])}` : null);
  const pairCount = new Map();
  chains.forEach((_, k) => pairCount.set(pairOf(k), (pairCount.get(pairOf(k)) ?? 0) + 1));
  const labelOf = (k) => links[chainLink[k]].label;
  // straight: the step a line keeps when it moves to run straight, where room kept only for words gives way.
  const stepBetween = (a, b, straight = false) => {
    if (typeof a !== "number" || typeof b !== "number") return o.port;
    const [la, lb] = [labelOf(a), labelOf(b)];
    if (!la && !lb) return o.port;
    // Words beside a level line sit over or under it, so across the page two lines between the same
    // two boxes keep a line of words between them, its gap to its own line and twice that to the
    // other (otherGap); with o.reserve, any two lines next to each other on a side do. Down the page words go
    // beside an upright line, where the first and the last of the lines between the same two boxes
    // have the outside to themselves.
    // With arcs a lone way there and back bow apart and need no room here; three or more lines between two boxes still do.
    const twin = pairOf(a) && pairOf(a) === pairOf(b);
    const keeps = !o.arcs || (twin && pairCount.get(pairOf(a)) > 2);
    if (across && keeps && ((o.reserve && !straight) || twin)) return Math.max(o.port, Math.max(la?.h ?? 0, lb?.h ?? 0) + o.label + otherGap(o.label));
    if (across) return o.port;
    return pairOf(a) && pairOf(a) === pairOf(b) && pairCount.get(pairOf(a)) > 2 ? Math.max(o.port, Math.max(la?.w ?? 0, lb?.w ?? 0) + 2 * o.label + 4) : o.port;
  };
  const order = (k) => (typeof k === "number" ? k : k === "dot" ? -0.5 : chains.length + Number(k.slice(1)));
  const spread = (items, v, other, set) => {
    if (!items.length) return;
    const sorted = [...items].sort((a, b) => other(a) - other(b) || order(a) - order(b));
    const gaps = sorted.slice(1).map((k, i) => stepBetween(sorted[i], k));
    const total = gaps.reduce((s, x) => s + x, 0);
    need[v] = Math.max(need[v], total + 2 * o.portEdge);
    const room = Math.max(0, 2 * verts[v].span - 2 * o.portEdge);
    const scale = total > room ? room / total : 1;
    let at = portMid(v) - (total * scale) / 2;
    sorted.forEach((k, i) => {
      if (i) at += gaps[i - 1] * scale;
      set(k, at);
    });
  };
  const setOut = (k, at) => (typeof k === "number" ? (portOut[k] = at) : railPort.set(k, at));
  const setIn = (k, at) => (k === "dot" ? (dotPort = at) : typeof k === "number" ? (portIn[k] = at) : railPort.set(k, at));
  const towardOut = (k) => (typeof k === "number" ? c[chains[k][1]] : Infinity);
  const towardIn = (k) => (k === "dot" ? -Infinity : typeof k === "number" ? c[chains[k][chains[k].length - 2]] : Infinity);

  // Ways back across the page run on rails under the boxes. A box with another under it in its layer,
  // or its own note under it, can't drop to the rail through that: its line leaves by the side, last
  // of that side's ports, and goes down in the gap beside the layer. The others drop from the box's
  // lower side, each at a place of its own: a line to a nearer rail nearer the way it goes, so a line
  // dropping to a further rail never crosses it.
  const noteUnder = (v) => v < n && verts[v].cross - (verts[v].boxCross[0] + verts[v].boxCross[1]) > 0.5;
  const blocked = (v) => noteUnder(v) || rows[vLayer[v]].some((u) => !dummy[u] && u !== v && c[u] > c[v]);
  if (rails.some(([, b]) => blocked(b))) rails.sort((p, q) => vLayer[q[1]] - vLayer[p[1]] || c[q[1]] - c[p[1]]);
  const railEnds = range(n).map(() => []);
  rails.forEach(([a, b], i) => {
    if (blocked(b)) leaving[b].push(`r${i}`);
    else railEnds[b].push({ key: `${i}:out`, i, heading: -1 });
    if (blocked(a)) entering[a].push(`q${i}`);
    else railEnds[a].push({ key: `${i}:in`, i, heading: 1 });
  });
  const railOffset = new Map();
  railEnds.forEach((es, v) => {
    es.sort((p, q) => p.heading - q.heading || (p.heading < 0 ? p.i - q.i : q.i - p.i));
    const total = o.port * Math.max(0, es.length - 1);
    if (es.length > 1) needMain[v] = total + 2 * o.portEdge;
    const room = Math.max(0, verts[v].boxMain[1] - 2 * o.portEdge);
    const scale = total > room ? room / total : 1;
    es.forEach((e, at) => railOffset.set(e.key, (at * o.port - total / 2) * scale));
  });

  const clearBetween = (v, from, to) => {
    const lo = Math.min(from, to);
    const hi = Math.max(from, to);
    return rows[vLayer[v]].every((u) => u === v || dummy[u] || c[u] + width[u] / 2 < lo || c[u] - width[u] / 2 > hi);
  };
  // A side branch turns down at its target's place; no spacer of another line may pass there.
  const downFree = (v, x) => rows[vLayer[v]].every((u) => !dummy[u] || Math.abs(c[u] - x) >= o.track);
  for (let v = 0; v < n; v += 1) {
    if (isDecision(v)) {
      // A decision is left at its point. It is entered at its point too, or, with several lines coming
      // in, at places of their own along the edges either side of the point.
      for (const k of leaving[v]) setOut(k, typeof k === "number" ? portMid(v) : portMid(v) + verts[v].span - o.label);
      if (entering[v].length > 1) spread(entering[v], v, towardIn, setIn);
      else for (const k of entering[v]) setIn(k, typeof k === "number" ? portMid(v) : portMid(v) + verts[v].span - o.label);
      const outs = leaving[v].filter((k) => typeof k === "number");
      if (outs.length > 1) {
        const usedSides = new Set();
        const byNear = [...outs].sort((a, b) => Math.abs(c[chains[a][1]] - portMid(v)) - Math.abs(c[chains[b][1]] - portMid(v)));
        for (const k of byNear) {
          const target = chains[k][1];
          const d = c[target] - portMid(v);
          const side = d < 0 ? -1 : 1;
          // Not through what the node draws past that side, and down clear of its whole footprint.
          const free = verts[v].beyond[side < 0 ? 0 : 1] < 0.5;
          const reach = Math.max(verts[v].span, Math.abs(c[v] + (side * verts[v].cross) / 2 - portMid(v)));
          if (free && downFree(v, c[target]) && Math.abs(d) >= reach + o.label / 2 && !usedSides.has(side) && clearBetween(v, portMid(v) + side * verts[v].span, c[target] + side * (width[target] / 2))) {
            exitSide[k] = side;
            usedSides.add(side);
          }
        }
      }
      // Lines still leaving by the point, if more than one, leave at places of their own along the edges either side of it.
      const rest = outs.filter((k) => !exitSide[k]);
      if (rest.length > 1) spread(rest, v, towardOut, setOut);
    } else {
      spread(leaving[v], v, towardOut, setOut);
      // A start dot's line enters beside the others, in a port of its own.
      spread(g.dot === v ? [...entering[v], "dot"] : entering[v], v, towardIn, setIn);
    }
  }
  // Whether an end may move to x on its side and still keep a head's width and more from every other end there.
  const apart = o.arrow + 4;
  const posOf = (k, side) => (k === "dot" ? dotPort : typeof k === "number" ? (side === "out" ? portOut[k] : portIn[k]) : railPort.get(k));
  const roomAt = (v, side, self, x) => (side === "out" ? leaving[v] : g.dot === v ? [...entering[v], "dot"] : entering[v]).every((k) => k === self || Math.abs(posOf(k, side) - x) >= apart);
  // A line runs straight when it can: both its ends, and the spacers it passes, move to one place
  // where each keeps its order and its step from the others on its side or in its layer.
  const sideRange = (v) => [portMid(v) - verts[v].span + o.portEdge, portMid(v) + verts[v].span - o.portEdge];
  const portsOn = (v, side) => (side === "out" ? leaving[v] : g.dot === v ? [...entering[v], "dot"] : entering[v]);
  const spacerCan = (u, x) => {
    const row = rows[vLayer[u]];
    const i = row.indexOf(u);
    return (i === 0 || x - c[row[i - 1]] >= sep(row[i - 1], u) - 0.5) && (i === row.length - 1 || c[row[i + 1]] - x >= sep(u, row[i + 1]) - 0.5);
  };
  // Where an end may stand on its side: between its neighbours there, a step from each, within the
  // side. A decision's ends stay where they are.
  const portRoom = (v, side, self) => {
    const at = posOf(self, side);
    if (isDecision(v)) return [at, at];
    let [lo, hi] = sideRange(v);
    for (const k of portsOn(v, side)) {
      if (k === self) continue;
      const p = posOf(k, side);
      const step = (typeof k === "number" ? stepBetween(self, k, true) : o.port) - 0.5;
      if (p <= at) lo = Math.max(lo, p + step);
      else hi = Math.min(hi, p - step);
    }
    return [lo, hi];
  };
  // Where a spacer may stand in its layer: a separation from each neighbour.
  const spacerRoom = (u) => {
    const row = rows[vLayer[u]];
    const i = row.indexOf(u);
    return [i === 0 ? -Infinity : c[row[i - 1]] + sep(row[i - 1], u) - 0.5, i === row.length - 1 ? Infinity : c[row[i + 1]] - sep(u, row[i + 1]) + 0.5];
  };
  chains.forEach((chain, k) => {
    if (exitSide[k]) return;
    const inner = chain.slice(1, -1);
    const same = (p, x) => Math.abs(p - x) < 0.5;
    if (same(portOut[k], portIn[k]) && inner.every((u) => same(c[u], portOut[k]))) return;
    // A place every part of the line can stand at: where one of its ends is, else nearest their middle.
    let [lo, hi] = [-Infinity, Infinity];
    for (const r of [portRoom(chain[0], "out", k), portRoom(chain[chain.length - 1], "in", k), ...inner.map(spacerRoom)]) {
      lo = Math.max(lo, r[0]);
      hi = Math.min(hi, r[1]);
    }
    if (lo > hi + 0.01) return;
    // Elsewhere only when the line is nearly straight already: a long move would carry it from its boxes.
    const all = [portOut[k], portIn[k], ...inner.map((u) => c[u])];
    const near = Math.max(...all) - Math.min(...all) < o.lane;
    const x = [portOut[k], portIn[k]].find((p) => p >= lo - 0.01 && p <= hi + 0.01) ?? (near ? Math.min(Math.max((portOut[k] + portIn[k]) / 2, lo), hi) : undefined);
    if (x === undefined) return;
    portOut[k] = x;
    portIn[k] = x;
    for (const u of inner) c[u] = x;
  });
  // A long line that can't run straight still passes every layer between on one line when each
  // spacer can stand there: the place of one of its spacers, the one furthest out first.
  chains.forEach((chain, k) => {
    const inner = chain.slice(1, -1);
    if (exitSide[k] || inner.length < 2 || inner.every((u) => Math.abs(c[u] - c[inner[0]]) < 0.5)) return;
    const mid = (portOut[k] + portIn[k]) / 2;
    const places = [...new Set(inner.map((u) => c[u]))].sort((a, b) => Math.abs(b - mid) - Math.abs(a - mid) || a - b);
    const x = places.find((p) => inner.every((u) => Math.abs(c[u] - p) < 0.5 || spacerCan(u, p)));
    if (x !== undefined) for (const u of inner) c[u] = x;
  });
  chains.forEach((chain, k) => {
    // No small jog: a line that can run straight does.
    if (chain.length === 2 && Math.abs(portOut[k] - portIn[k]) < o.snap && !isDecision(chain[0]) && !isDecision(chain[1]) && roomAt(chain[1], "in", k, portOut[k])) portIn[k] = portOut[k];
    // A spacer too close to where its line already runs to take a track of its own moves onto it.
    let here = exitSide[k] ? null : portOut[k];
    for (let i = 1; i < chain.length; i += 1) {
      const last = i === chain.length - 1;
      const there = last ? portIn[k] : c[chain[i]];
      if (here !== null && Math.abs(there - here) < 2) {
        if (!last) c[chain[i]] = here;
        else if (!isDecision(chain[i]) && roomAt(chain[i], "in", k, here)) portIn[k] = here;
      }
      here = last ? portIn[k] : c[chain[i]];
    }
  });

  // Two lines must not run along one place in one gap, one leaving where the other arrives: an end on
  // a box moves aside, within its side and clear of the other ends there.
  const ends = () => {
    const out = [];
    chains.forEach((chain, k) => {
      for (let i = 0; i + 1 < chain.length; i += 1) {
        if (i === 0 && exitSide[k]) continue;
        const last = i === chain.length - 2;
        const up = i === 0 ? portOut[k] : c[chain[i]];
        const down = last ? portIn[k] : c[chain[i + 1]];
        out.push({ gi: vLayer[chain[i]], k, x: up, up: true, move: i === 0 && !isDecision(chain[0]) ? ["out", k, chain[0]] : null });
        out.push({ gi: vLayer[chain[i]], k, x: down, up: false, move: last && !isDecision(chain[i + 1]) ? ["in", k, chain[i + 1]] : null });
      }
    });
    return out;
  };
  const clash = o.track / 2;
  for (let round = 0; round < 2 * chains.length; round += 1) {
    const all = ends();
    const pair = all.flatMap((p) => all.filter((q) => q.gi === p.gi && q.k !== p.k && p.up && !q.up && Math.abs(p.x - q.x) < clash).map((q) => [p, q])).find(([p, q]) => p.move || q.move);
    if (!pair) break;
    let moved = false;
    for (const e of [pair[1], pair[0]]) {
      if (!e.move || moved) continue;
      const [which, k, v] = e.move;
      const lo = portMid(v) - verts[v].span + o.portEdge;
      const hi = portMid(v) + verts[v].span - o.portEdge;
      for (const d of [1, -1, 2, -2, 3, -3].map((m) => m * clash)) {
        const x = e.x + d;
        const others = all.filter((q) => q.gi === e.gi && q.k !== k);
        if (x < lo || x > hi || others.some((q) => Math.abs(q.x - x) < clash) || !roomAt(v, which, k, x)) continue;
        if (which === "out") portOut[k] = x;
        else portIn[k] = x;
        moved = true;
        break;
      }
    }
    if (!moved) break;
  }

  // Runs across one gap take separate tracks, so they never lie on each other.
  const runs = range(Math.max(layers - 1, 0)).map(() => []);
  chains.forEach((chain, k) => {
    let here = portOut[k];
    for (let i = 0; i + 1 < chain.length; i += 1) {
      const there = i === chain.length - 2 ? portIn[k] : c[chain[i + 1]];
      if (i === 0 && exitSide[k]) {
        here = there;
        continue;
      }
      if (Math.abs(there - here) >= 0.5) runs[vLayer[chain[i]]].push({ lo: Math.min(here, there), hi: Math.max(here, there), key: `${k}:${i}`, up: [here], down: [there] });
      here = there;
    }
  });
  const tracks = new Map();
  const trackCount = runs.map((group) => {
    const got = assignTracks(group, o.track);
    for (const [key, t] of got.tracks) tracks.set(key, t);
    return Math.max(got.count, 1);
  });

  // Room along the layers: each gap holds its tracks and its lines' words; a group keeps room for
  // its box and its label before its first layer and after its last.
  const before = new Array(layers).fill(0);
  const after = new Array(layers).fill(0);
  for (let gi = 0; gi < (o.groups ?? 0); gi += 1) {
    const ls = range(n).filter((v) => groupOf(v) === gi).map((v) => layer[v]);
    if (!ls.length) continue;
    before[Math.min(...ls)] = Math.max(before[Math.min(...ls)], across ? o.groupPad : o.groupPadMain + o.groupHead);
    after[Math.max(...ls)] = Math.max(after[Math.max(...ls)], across ? o.groupPad : o.groupPadMain);
  }
  const labelsIn = range(Math.max(layers - 1, 0)).map((gi) =>
    chains.map((ch, k) => (vLayer[ch[0]] === gi ? links[chainLink[k]].label : null)).filter(Boolean),
  );
  const core = labelsIn.map((labels, gi) => {
    const extra = o.track * (trackCount[gi] - 1) + (o.extraGap?.[gi] ?? 0);
    if (!labels.length) return o.gap + extra;
    if (across) return Math.max(o.gap, ...labels.map((l) => l.w + 2 * o.arrow + 2 * o.label)) + extra;
    return o.gap + Math.max(...labels.map((l) => l.h)) + extra;
  });
  // The boxes of one layer line up on their middles; a note or a loop hangs past its own box.
  const midAt = range(layers).map((l) => Math.max(0, ...rows[l].filter((v) => v < n).map((v) => (o.align === "start" ? 0 : verts[v].mid))));
  const offIn = (v) => (o.align === "start" ? 0 : midAt[vLayer[v]] - verts[v].mid);
  const band = range(layers).map((l) => Math.max(0, ...rows[l].filter((v) => v < n).map((v) => offIn(v) + verts[v].main)));
  const starts = [margin + before[0]];
  for (let l = 1; l < layers; l += 1) starts.push(starts[l - 1] + band[l - 1] + after[l - 1] + core[l - 1] + before[l]);
  const totalMain = (layers ? starts[layers - 1] + band[layers - 1] + after[layers - 1] : 0) + margin;
  const mStart = (v) => starts[vLayer[v]] + offIn(v);
  const trackAt = (key, gi) => starts[gi] + band[gi] + after[gi] + core[gi] / 2 + (tracks.get(key) - (trackCount[gi] - 1) / 2) * o.track;
  const place = (cr, mn) => (across ? [mn, cr] : [cr, mn]);

  const at = range(n).map((v) => place(c[v] - verts[v].cross / 2, mStart(v)));
  // A line meeting a decision away from its point meets the diamond's edge, further in the further out it is.
  const edgeIn = (v, x) => (isDecision(v) ? (Math.min(1, Math.abs(x - portMid(v)) / Math.max(verts[v].span, 1e-9)) * verts[v].boxMain[1]) / 2 : 0);
  const routes = new Map();
  const gapOf = new Map();
  chains.forEach((chain, k) => {
    const link = links[chainLink[k]];
    const start = chain[0];
    let pts;
    let here;
    if (exitSide[k]) {
      const firstThere = chain.length === 2 ? portIn[k] : c[chain[1]];
      const mid = mStart(start) + verts[start].mid;
      pts = [[portMid(start) + exitSide[k] * verts[start].span, mid], [firstThere, mid]];
      here = firstThere;
    } else {
      pts = [[portOut[k], mStart(start) + verts[start].outAt - edgeIn(start, portOut[k])]];
      here = portOut[k];
    }
    for (let i = 0; i + 1 < chain.length; i += 1) {
      const u = chain[i];
      const v = chain[i + 1];
      const last = i === chain.length - 2;
      const there = last ? portIn[k] : c[v];
      const key = `${k}:${i}`;
      if (tracks.has(key) && !(i === 0 && exitSide[k])) {
        const t = trackAt(key, vLayer[u]);
        pts.push([here, t], [there, t]);
      }
      if (last) pts.push([there, mStart(v) + verts[v].inAt + edgeIn(v, there)]);
      else pts.push([there, starts[vLayer[v]]], [there, starts[vLayer[v]] + band[vLayer[v]]]);
      here = there;
    }
    const final = straighten(pts.map(([a, b]) => place(a, b)));
    routes.set(link.k, back[chainLink[k]] ? final.reverse() : final);
    gapOf.set(link.k, vLayer[start] < layers - 1 ? vLayer[start] : null);
  });

  // The rails themselves, under every box (their ends were placed with the ports).
  const lowEdge = (v) => c[v] - verts[v].cross / 2 + verts[v].boxCross[0] + verts[v].boxCross[1];
  const railBase = high + margin + (o.railExtra ?? 0);
  // Down the page a rail's words stand beside it, outside it: the next rail out keeps their room.
  const railStep = rails.map(([, , j]) => (across || !links[j].label ? o.rail : Math.max(o.rail, links[j].label.w + 2 * o.label + 4)));
  const railAt = (i) => railBase + o.label + railStep.slice(0, i).reduce((s, x) => s + x, 0);
  const lanesOut = new Map();
  const lanesIn = new Map();
  rails.forEach(([a, b, j], i) => {
    const rail = railAt(i);
    const src = b;
    const tgt = a;
    const corner = railPort.get(`r${i}`);
    const cornerIn = railPort.get(`q${i}`);
    let pts;
    if (blocked(src)) {
      const jj = (lanesOut.get(vLayer[src]) ?? -1) + 1;
      lanesOut.set(vLayer[src], jj);
      const lane = starts[vLayer[src]] + band[vLayer[src]] + o.portEdge + jj * o.lane;
      pts = [[corner, mStart(src) + verts[src].boxMain[0] + verts[src].boxMain[1]], [corner, lane], [rail, lane]];
    } else {
      const m = mStart(src) + verts[src].mid + railOffset.get(`${i}:out`);
      pts = [[lowEdge(src), m], [rail, m]];
    }
    if (blocked(tgt)) {
      const jj = (lanesIn.get(vLayer[tgt]) ?? -1) + 1;
      lanesIn.set(vLayer[tgt], jj);
      const lane = starts[vLayer[tgt]] - o.portEdge - jj * o.lane;
      pts.push([rail, lane], [cornerIn, lane], [cornerIn, mStart(tgt) + verts[tgt].boxMain[0]]);
    } else {
      const m = mStart(tgt) + verts[tgt].mid + railOffset.get(`${i}:in`);
      pts.push([rail, m], [lowEdge(tgt), m]);
    }
    routes.set(links[j].k, straighten(pts.map(([p, q]) => place(p, q))));
    gapOf.set(links[j].k, null);
  });
  const totalCross = high + margin + (rails.length ? (o.railExtra ?? 0) + o.label + railStep.reduce((s, x) => s + x, 0) : 0);
  return { at, routes, gapOf, size: place(totalCross, totalMain), layerOf: layer, dotAt: dotPort ?? (g.dot !== undefined && g.dot !== null ? portMid(g.dot) : null), need, needMain };
}

/**
 * Loops to a node's own self, side by side along its top (across) or down its right (down), each on
 * feet of its own, so no two heads meet and no loop runs round another. A loop's words go over its
 * top; where they would meet another loop's words, the first and the last loop's go beside it on its
 * outer side, and the rest a row further out. Nothing depends on where the node stands: the plan is
 * made once, and placed on each box as it is drawn.
 *
 *   need          node -> how long the box's side must be for its loops' feet
 *   fit(looks)    {room: node -> how far loops and words reach out past that side,
 *                  over: node -> [before, after] how far words reach past the box's ends along it}
 *   draw(boxes)   edge -> {pts, words: [[cx, cy]]} once each node's box is known
 */
export function loopsOf(model, ctx, across, sp, { past = true } = {}) {
  const S = ctx.style;
  const g = S.gap.label;
  // In the system look (look.js) a loop is a round one standing at the box's far corner, its words beside it.
  const look = !!ctx.look;
  const foot = look ? S.look.loop[0] : S.gap.sibling + S.gap.index;
  const between = S.line.arrow + S.gap.index + (look ? S.look.loopGap : 0);
  const reach = look ? S.look.loop[1] : sp.loop;
  const byNode = new Map();
  for (const e of model.edges) {
    if (e.from === undefined || e.from !== e.to || e.absent || model.nodes[e.from].absent) continue;
    byNode.set(e.from, [...(byNode.get(e.from) ?? []), e]);
  }
  // Each node's plan in its own frame: u along the side from the first foot, w out from the side.
  const plans = new Map();
  const need = new Map();
  for (const [v, es] of byNode) {
    const dims = es.map((e) => (e.edge.label ? edgeWords(e.edge.label, ctx) : { w: 0, h: 0 }));
    // [along, out] extent of each loop's words.
    const ext = dims.map((d) => (across ? [d.w, d.h] : [d.h, d.w]));
    const step = Math.max(foot + between, across ? 0 : Math.max(0, ...ext.map((x) => x[0])) + g);
    const total = (es.length - 1) * step + foot;
    need.set(v, total + 2 * (look ? S.look.pill : sp.portEdge));
    // Each loop's rect [u, w, along, out]; a loop whose words go over the row stands taller, its top
    // just under them, so its words are nearer it than any other loop. Raising one comes before the
    // outer sides, which widen the figure, unless that leaves a loop's words no place of their own.
    const plan = (raiseFirst) => {
      const taken = es.map((_, i) => [i * step, 0, foot, reach]);
      const heights = es.map(() => reach);
      let lost = 0;
      // Words keep 2 px from their own loop and other words, and from another loop twice their own gap (otherGap).
      const hits = (r, self) =>
        taken.some((t, j) => {
          if (!t) return false;
          const m = j < es.length && j !== self ? otherGap(g) : 2;
          return r[0] < t[0] + t[2] + m && t[0] < r[0] + r[2] + m && r[1] < t[1] + t[3] + m && t[1] < r[1] + r[3] + m;
        });
      // A loop raised to `high` keeps clear of words already placed, as words keep clear of a loop.
      const loopHits = (i, high) => taken.slice(es.length).some((t) => t && i * step < t[0] + t[2] + otherGap(g) && t[0] < i * step + foot + otherGap(g) && t[1] < high + otherGap(g));
      const words = es.map((e, i) => {
        const [du, dw] = ext[i];
        if (!du) {
          taken.push(null);
          return null;
        }
        const mid = i * step + foot / 2;
        // Over the row r rows out, the loop as it is or (lift) raised to just under the words.
        const rows = (r, lift = 0) => [mid, reach + lift + g + dw / 2 + r * (dw + g), lift];
        const raised = (r) => rows(r, otherGap(g) - g);
        // Beside the first or the last loop, on its outer side; with three or more, the middle ones
        // have the room over the row to themselves, so the outer ones go beside first.
        const outer = [];
        const besideAt = look ? Math.max(reach / 2, dw / 2 + g) : Math.max(reach / 2, dw / 2 + 2);
        if (across && i === 0) outer.push([i * step - g - du / 2, besideAt, 0]);
        // In the look a lone loop stands at the far corner, where lines leave: nothing goes past it.
        if (across && i === es.length - 1 && past && !(look && es.length === 1)) outer.push([i * step + foot + g + du / 2, besideAt, 0]);
        const cands = es.length >= 3 || look ? [...outer, rows(0), raised(0)] : raiseFirst ? [rows(0), raised(0), ...outer] : [rows(0), ...outer, raised(0)];
        for (let r = 1; r <= es.length; r += 1) cands.push(raised(r));
        const fits = ([cu, cw, lift]) => {
          const r = [cu - du / 2, cw - dw / 2, du, dw];
          const high = lift ? r[1] - g : reach;
          return !hits(r, i) && (!lift || !loopHits(i, high)) ? { r, high } : null;
        };
        let got = cands.reduce((found, c) => found ?? fits(c), null);
        if (!got) {
          lost += 1;
          got = { r: [mid - du / 2, rows(es.length)[1] - dw / 2, du, dw], high: reach };
        }
        heights[i] = got.high;
        taken[i] = [i * step, 0, foot, got.high];
        taken.push(got.r);
        return got.r;
      });
      return { words, heights, lost };
    };
    const first = plan(true);
    const { words, heights } = first.lost ? [first, plan(false)].reduce((a, b) => (b.lost < a.lost ? b : a)) : first;
    const lo = Math.min(0, ...words.filter(Boolean).map((r) => r[0]));
    const hi = Math.max(total, ...words.filter(Boolean).map((r) => r[0] + r[2]));
    const out = Math.max(...heights, ...words.filter(Boolean).map((r) => r[1] + r[3]));
    plans.set(v, { es, step, total, words, heights, lo, hi, out });
  }
  const sideOf = (box) => (across ? box[2] : box[3]);
  // Where the first foot stands along the side: centred, or in the look a lone loop at the far corner, clear of its rounding.
  // A pill's round ends are clear too: its feet stand on the straight stretch.
  const startOf = (box, p) => {
    const len = sideOf(box);
    if (!look || p.es.length > 1) return (len - p.total) / 2;
    const clear = ctx.look.kind === "state" ? Math.max(S.look.pill, pillRadius(box[2], box[3], S.look.pillMost)) : S.look.pill;
    return Math.max(clear, len - p.total - clear);
  };
  const fit = (looks) => {
    const room = new Map();
    const over = new Map();
    for (const [v, p] of plans) {
      const len = sideOf(looks[v].box);
      const start = startOf(looks[v].box, p);
      room.set(v, p.out + g);
      over.set(v, [Math.max(0, -(start + p.lo)), Math.max(0, start + p.hi - len)]);
    }
    return { room, over };
  };
  const draw = (boxes) => {
    const out = new Map();
    for (const [v, p] of plans) {
      const [x, y, w, h] = boxes.get(v);
      const start = startOf([x, y, w, h], p);
      // From the plan's frame to the board: along the top going right, or down the right side.
      const at = (u, o) => (across ? [x + start + u, y - o] : [x + w + o, y + start + u]);
      p.es.forEach((e, i) => {
        const u0 = i * p.step;
        const r = p.words[i];
        const high = p.heights[i];
        // A round loop: up from one foot, over, and down into the other, wider at its top than at its feet.
        const pts = look ? [at(u0, 0), at(u0 - foot * 0.2, high * 0.7), at(u0 + foot / 2, high), at(u0 + foot * 1.2, high * 0.7), at(u0 + foot, 0)] : [at(u0, 0), at(u0 + foot / 2, high), at(u0 + foot, 0)];
        out.set(e.i, { pts, words: r ? [at(r[0] + r[2] / 2, r[1] + r[3] / 2)] : [] });
      });
    }
    return out;
  };
  return { need, fit, draw };
}

/**
 * Lays out a network with the layered geometry: shared by system, flow, states and free. opts:
 * name (the style), across, links (edge index -> {from, to} as laid; default as written), roots,
 * first (a node placed first), rank, dot (the node that gets a start dot), align.
 *
 * Boxes are sized twice. First by their words and their loops; then, once the geometry knows how many
 * lines meet each side of each box, any side too short for its ports grows and the layout runs again.
 * Both passes see the whole figure, so a box is the same size whatever part of the figure is shown.
 */
export function layLayered(resolvedList, ctx, opts) {
  const resolved = resolvedList[0];
  const model = readNetwork(resolved);
  const S = ctx.style;
  const name = opts.name;
  // In the system look ports stand closer and nearer a box's ends, so a box keeps its natural size where it can.
  const sp = ctx.look ? { ...spacing(S, name), port: S.look.port, portEdge: S.look.portEdge } : spacing(S, name);
  const across = !!opts.across;
  let loops = loopsOf(model, ctx, across, sp);
  // Down the page lines leave a box by its bottom, so its note stands beside it: on the right, or on
  // the left when loops take the right.
  const note = (v) => (across ? undefined : loops.need.has(v) ? "left" : "right");
  // [width, height] each box must have for its loops' feet and its ports.
  const grow = model.nodes.map((_, v) => (across ? [loops.need.get(v) ?? 0, 0] : [0, loops.need.get(v) ?? 0]));
  const dotRoom = S.min.dot[0] + 2 * S.line.arrow + S.gap.label;
  let looks;
  let verts;
  const size = () => {
    looks = model.nodes.map((n, v) => nodeLook(n, ctx, { note: note(v), minW: grow[v][0], minH: grow[v][1] }));
    if (opts.even) {
      // Every box as wide as the widest, as a hand-drawn diagram of states keeps them.
      const widest = Math.max(0, ...looks.map((l) => l.box[2]));
      looks = model.nodes.map((n, v) => nodeLook(n, ctx, { note: note(v), minW: widest, minH: grow[v][1] }));
    }
    const fit = loops.fit(looks);
    verts = model.nodes.map((n, v) =>
      vertexOf(looks[v], across, {
        crossBefore: across ? (fit.room.get(v) ?? 0) : 0,
        crossAfter: across ? 0 : (fit.room.get(v) ?? 0),
        mainBefore: Math.max(opts.dot === v ? dotRoom : 0, fit.over.get(v)?.[0] ?? 0),
        mainAfter: fit.over.get(v)?.[1] ?? 0,
      }),
    );
  };
  size();
  // A way back drawn as an arc under its way there (arcsOf) is dashed and grey, so the two never read as one.
  const waysBack = new Set();
  // Whether two states have a line each way, which arcsOf may draw under the boxes, above any rail.
  const paired = model.edges.some((e) => e.from !== e.to && model.edges.some((x) => x.from === e.to && x.to === e.from));
  const ends = (edge) => ({ ...endsOf(edge, name, directedOf(name, model.net)), ...(waysBack.has(edge) ? { dash: "dashed", stroke: "grey" } : {}) });
  const small = S.sizes.small;
  const groupHead = ctx.measure.text("", { font: "hand", size: small }).h;
  const groupOfNode = model.nodes.map((n) => model.groups.findIndex((g) => !g.absent && g.members.includes(n.i)));
  const laidLinks = opts.links ?? model.edges.map((e) => ({ from: e.from, to: e.to }));
  const links = model.edges.map((e, k) => {
    const l = laidLinks[k];
    if (!l || e.absent || e.from === undefined || e.to === undefined || model.nodes[e.from].absent || model.nodes[e.to].absent) return null;
    const label = e.edge.label ? edgeWords(e.edge.label, ctx) : null;
    return { from: l.from, to: l.to, label };
  });

  let extraGap = [];
  let extraSep = 0;
  let reserve = false;
  let loopsAgain = false;
  let sepFirst = false;
  const tried = [];
  const geometry = () =>
    layeredGeometry(
      {
        verts,
        links,
        hint: model.nodes.map((n) => n.node.layer ?? null),
        rank: opts.rank,
        roots: opts.roots,
        first: opts.first,
        dot: opts.dot,
        decision: model.nodes.map((n) => n.node.kind === "decision"),
        group: groupOfNode,
      },
      { ...sp, across, align: opts.align, extraGap, extraSep, reserve, groupHead, groups: model.groups.length, arcs: !!opts.arcs, railExtra: opts.arcs && paired ? S.look.bulge + 2 * edgeWords("Ag", ctx).h + S.gap.label : 0 },
    );
  for (let attempt = 0; attempt < 5; attempt += 1) {
    let geo = geometry();
    // The second pass: a side too short for the ports the geometry gave it grows, and the layout runs
    // again. Which lines meet which side doesn't depend on sizes, so one more pass settles it.
    for (let pass = 0; pass < 2; pass += 1) {
      let grew = false;
      model.nodes.forEach((n, v) => {
        const want = across ? [geo.needMain[v], geo.need[v]] : [geo.need[v], geo.needMain[v]];
        for (const d of [0, 1]) {
          if (want[d] > looks[v].box[2 + d] + 0.5 && want[d] > grow[v][d]) {
            grow[v][d] = want[d];
            grew = true;
          }
        }
      });
      if (!grew) break;
      size();
      geo = geometry();
    }
    const at = model.nodes.map((n, v) => [geo.at[v][0] + verts[v].lookOff[0], geo.at[v][1] + verts[v].lookOff[1]]);
    const boxes = new Map(model.nodes.map((n, v) => [v, [at[v][0] + looks[v].box[0], at[v][1] + looks[v].box[1], looks[v].box[2], looks[v].box[3]]]));
    const loopRoutes = loops.draw(boxes);
    waysBack.clear();
    const routes = new Map(opts.arcs ? arcsOf(model, geo, boxes, across, ctx, loopRoutes, waysBack) : geo.routes);
    // A line meeting a pill's round end meets the round, not the corner of its box.
    const onto = (pt) => {
      if (ctx.look?.kind !== "state") return pt;
      for (const b of boxes.values()) {
        const q = ontoPill(pt, b, S.look.pillMost);
        if (q[0] !== pt[0] || q[1] !== pt[1]) return q;
      }
      return pt;
    };
    const ontoEnds = (pts) => [onto(pts[0]), ...pts.slice(1, -1), onto(pts[pts.length - 1])];
    for (const [k, pts] of routes) routes.set(k, ontoEnds(pts));
    for (const [k, l] of loopRoutes) loopRoutes.set(k, { ...l, pts: ontoEnds(l.pts) });
    const extras = [];
    const decorate = [];
    const dotInk = ctx.look ? { fill: "pen", stroke: "pen" } : { fill: "ink" };
    const lineInk = ctx.look ? { stroke: "pen", sketch: true } : {};
    if (opts.dot !== undefined && opts.dot !== null && !model.nodes[opts.dot].absent) {
      const [x, y, w, h] = boxes.get(opts.dot);
      const d = S.min.dot[0];
      const key = model.nodes[opts.dot].key;
      if (across) {
        const cy = geo.dotAt ?? y + h / 2;
        const dx = x - dotRoom;
        extras.push([dx, cy - d / 2, dotRoom, d]);
        decorate.push((f) => {
          f.box(key, { x: dx, y: cy - d / 2, w: d, h: d, shape: "ellipse", ...dotInk });
          f.line(key, { pts: [[dx + d, cy], onto([x, cy])], end: "arrow", ...lineInk });
        });
      } else {
        const cx = geo.dotAt ?? x + w / 2;
        const dy = y - dotRoom;
        extras.push([cx - d / 2, dy, d, dotRoom]);
        decorate.push((f) => {
          f.box(key, { x: cx - d / 2, y: dy, w: d, h: d, shape: "ellipse", ...dotInk });
          f.line(key, { pts: [[cx, dy + d], onto([cx, y])], end: "arrow", ...lineInk });
        });
      }
    }
    const drawn = drawNetwork(resolved, model, ctx, { at, looks, routes, loops: loopRoutes, ends, extras, decorate });
    tried.push(drawn);
    if (drawn.clean) break;
    // In the look the lines leaving a box's end bow up past its last loop: first keep that loop's words off that side.
    if (ctx.look && across && !loopsAgain && loops.need.size) {
      loopsAgain = true;
      loops = loopsOf(model, ctx, across, sp, { past: false });
      size();
      continue;
    }
    // Words that found no clean place: across the page, first a line of words between every two
    // lines next to each other on a side; then more room in the gaps their lines cross, and between neighbours.
    if (across && !reserve) {
      reserve = true;
      continue;
    }
    // Across the page more room between neighbours comes first: it makes the figure taller, not wider.
    if (across && !sepFirst) {
      sepFirst = true;
      extraSep += sp.sep;
      continue;
    }
    extraGap = [...extraGap];
    for (const k of drawn.unclean) {
      const gi = geo.gapOf.get(k);
      const label = links[k]?.label ?? { w: 0, h: 0 };
      if (gi !== null && gi !== undefined) extraGap[gi] = (extraGap[gi] ?? 0) + (across ? label.w / 2 : label.h) + sp.label;
    }
    extraSep += sp.sep / 2;
  }
  return bestAttempt(tried).f.finish({ plan: ctx.plan });
}

/**
 * A line and its way back between two states in layers next to each other, drawn as two arcs that bow apart, each
 * with its words on its outer side: the way there outward, over when the other state stands level or higher (across
 * the page), under when it stands lower; the way back the other way, dashed and grey. The arcs go into `loops` (drawn curved, their words planned first); their routes leave the plain ones.
 */
function arcsOf(model, geo, boxes, across, ctx, loops, waysBack) {
  const routes = new Map(geo.routes);
  const L = ctx.style.look;
  const g = ctx.style.gap.label;
  const layer = geo.layerOf;
  const pairs = new Map();
  for (const e of model.edges) {
    if (!routes.has(e.i) || e.from === undefined || e.to === undefined || e.from === e.to) continue;
    if (Math.abs(layer[e.from] - layer[e.to]) !== 1) continue;
    const key = `${Math.min(e.from, e.to)}:${Math.max(e.from, e.to)}`;
    pairs.set(key, [...(pairs.get(key) ?? []), e]);
  }
  for (const es of pairs.values()) {
    const there = es.filter((e) => layer[e.from] < layer[e.to]);
    const back = es.filter((e) => layer[e.from] > layer[e.to]);
    if (there.length !== 1 || back.length !== 1) continue;
    const [a, b] = [there[0].from, there[0].to];
    // Each line's ends where the layout put them on the two facing sides, the nearer the outside going to each arc.
    const ra = routes.get(there[0].i);
    const rb = routes.get(back[0].i);
    // The end nearer the box: down the page a line leaves from under a state's note, outside its box, so "the end inside
    // the box" picked the far end for both and drew the arc from a state back to itself, a stub beside it.
    const side = (pts, v) => (gapTo(pts[0], boxes.get(v)) <= gapTo(pts[pts.length - 1], boxes.get(v)) ? pts[0] : pts[pts.length - 1]);
    const ends = [side(ra, a), side(rb, a), side(ra, b), side(rb, b)];
    const cross = (p) => (across ? p[1] : p[0]);
    const [aHi, aLo] = [ends[0], ends[1]].sort((p, q) => cross(p) - cross(q));
    const [bHi, bLo] = [ends[2], ends[3]].sort((p, q) => cross(p) - cross(q));
    const bow = (p, q, sign) => {
      const mid = [(p[0] + q[0]) / 2, (p[1] + q[1]) / 2];
      return across ? [mid[0], Math.min(p[1], q[1]) * (sign < 0 ? 1 : 0) + Math.max(p[1], q[1]) * (sign > 0 ? 1 : 0) + sign * L.bulge] : [Math.min(p[0], q[0]) * (sign < 0 ? 1 : 0) + Math.max(p[0], q[0]) * (sign > 0 ? 1 : 0) + sign * L.bulge, mid[1]];
    };
    const arc = (e, from, to, sign) => {
      const top = bow(from, to, sign);
      const d = e.edge.label ? edgeWords(e.edge.label, ctx) : { w: 0, h: 0 };
      const words = across ? [top[0], top[1] + sign * (d.h / 2 + g)] : [top[0] + sign * (d.w / 2 + g), top[1]];
      routes.delete(e.i);
      loops.set(e.i, { pts: [from, top, to], words: e.edge.label ? [words] : [] });
    };
    // The way there bows away from the boxes' middle line (up when it goes up or level, down when it goes down), so of
    // several pairs out of one state the ways there stay outside and the ways back inside.
    // Between states that don't stand level the way back runs straight, inside its way there, so the ways back of
    // several pairs out of one state don't bow into each other; its words sit between it and its way there.
    const straight = (e, from, to, sign) => {
      const m = [(from[0] + to[0]) / 2, (from[1] + to[1]) / 2];
      const d = e.edge.label ? edgeWords(e.edge.label, ctx) : { w: 0, h: 0 };
      const run = across ? to[0] - from[0] : to[1] - from[1];
      const slope = Math.abs(run) > 1 ? Math.abs(across ? (to[1] - from[1]) / run : (to[0] - from[0]) / run) : 0;
      const words = across ? [m[0], m[1] - sign * ((slope * d.w) / 2 + d.h / 2 + g)] : [m[0] - sign * ((slope * d.h) / 2 + d.w / 2 + g), m[1]];
      routes.delete(e.i);
      loops.set(e.i, { pts: [from, m, to], words: e.edge.label ? [words] : [] });
    };
    const mid = (v) => (across ? boxes.get(v)[1] + boxes.get(v)[3] / 2 : boxes.get(v)[0] + boxes.get(v)[2] / 2);
    const size = (v) => (across ? boxes.get(v)[3] : boxes.get(v)[2]);
    const level = Math.abs(mid(b) - mid(a)) < Math.min(size(a), size(b)) / 2;
    const down = () => {
      arc(there[0], aLo, bLo, 1);
      (level ? arc : straight)(back[0], bHi, aHi, -1);
    };
    const up = () => {
      arc(there[0], aHi, bHi, -1);
      (level ? arc : straight)(back[0], bLo, aLo, 1);
    };
    // Of the two ways round, the one whose arcs cross fewer of the other lines; on a tie, the rule above.
    const crossings = (draw) => {
      const before = new Map(routes);
      const kept = [there[0].i, back[0].i].map((i) => loops.get(i));
      draw();
      const mine = [there[0].i, back[0].i].map((i) => loops.get(i).pts);
      const others = [...routes.values(), ...[...loops].filter(([i]) => i !== there[0].i && i !== back[0].i).map(([, l]) => l.pts)];
      const n = mine.reduce((s, p) => s + others.reduce((t, q) => t + crossCount(p, q), 0), 0);
      for (const [i, l] of [there[0].i, back[0].i].map((i, k) => [i, kept[k]])) (l ? loops.set(i, l) : loops.delete(i));
      routes.clear();
      for (const [k, v] of before) routes.set(k, v);
      return n;
    };
    const lower = mid(b) > mid(a) + 1;
    const [first, second] = lower ? [down, up] : [up, down];
    (crossings(second) < crossings(first) ? second : first)();
    waysBack.add(back[0].edge);
  }
  straightenLongPairs(model, geo, boxes, across, routes, waysBack, ctx, loops);
  straightenSmallJogs(boxes, across, routes, loops);
  return routes;
}

/**
 * A line and its way back between states a layer or more apart, each drawn as one straight run with no jogs where a straight
 * run fits: across the page, at a height inside both boxes that passes no other box. The way back is dashed and grey, as an
 * arc's is. A pair with no such run keeps its routes.
 */
function straightenLongPairs(model, geo, boxes, across, routes, waysBack, ctx, loops) {
  const layer = geo.layerOf;
  const pairs = new Map();
  for (const e of model.edges) {
    if (!routes.has(e.i) || e.from === undefined || e.to === undefined || e.from === e.to) continue;
    if (Math.abs(layer[e.from] - layer[e.to]) < 2) continue;
    const key = `${Math.min(e.from, e.to)}:${Math.max(e.from, e.to)}`;
    pairs.set(key, [...(pairs.get(key) ?? []), e]);
  }
  const cross = (p) => (across ? p[1] : p[0]);
  const run = (p) => (across ? p[0] : p[1]);
  const span = (v) => (across ? [boxes.get(v)[1], boxes.get(v)[1] + boxes.get(v)[3]] : [boxes.get(v)[0], boxes.get(v)[0] + boxes.get(v)[2]]);
  const margin = 8;
  const apart = 26;
  for (const es of pairs.values()) {
    const there = es.filter((e) => layer[e.from] < layer[e.to]);
    const back = es.filter((e) => layer[e.from] > layer[e.to]);
    if (there.length !== 1 || back.length !== 1) continue;
    const [e1, e2] = [there[0], back[0]];
    const [p1, p2] = [routes.get(e1.i), routes.get(e2.i)];
    // Already two straight runs side by side: only their words are planned.
    if (p1.length < 3 && p2.length < 3) {
      if (cross(p1[0]) === cross(p1[1]) && cross(p2[0]) === cross(p2[1])) wordsOutside([[e1, p1], [e2, p2]], across, ctx, routes, loops);
      continue;
    }
    // Both runs inside both boxes, `apart` from each other round the middle of where the layout put them, in its order.
    const [a0, a1] = span(e1.from);
    const [b0, b1] = span(e1.to);
    const lo = Math.max(a0, b0) + margin;
    const hi = Math.min(a1, b1) - margin;
    if (hi - lo < apart) continue;
    const at = (pts) => (cross(pts[0]) + cross(pts[pts.length - 1])) / 2;
    // Away from the boxes the pair passes (a state between them, with its own lines), else round where the layout put them.
    const [m0, m1] = [lo + apart / 2, hi - apart / 2];
    const [r0, r1] = [Math.min(run(p1[0]), run(p1[p1.length - 1])), Math.max(run(p1[0]), run(p1[p1.length - 1]))];
    const passes = ([x, y, w, h]) => (across ? x + w > r0 && x < r1 : y + h > r0 && y < r1);
    const between = [...boxes].filter(([v, box]) => v !== e1.from && v !== e1.to && passes(box)).map(([, box]) => (across ? box[1] + box[3] / 2 : box[0] + box[2] / 2));
    const middle = between.length && between.every((c) => c < lo) ? m1 : between.length && between.every((c) => c > hi) ? m0 : Math.min(m1, Math.max(m0, (at(p1) + at(p2)) / 2));
    const sign = at(p1) <= at(p2) ? -1 : 1;
    const plan = [[e1, p1, middle + (sign * apart) / 2], [e2, p2, middle - (sign * apart) / 2]].map(([e, pts, c]) => {
      const [s, t] = [pts[0], pts[pts.length - 1]];
      return [e, across ? [[s[0], c], [t[0], c]] : [[c, s[1]], [c, t[1]]]];
    });
    const blocked = plan.some(([e, pts]) => {
      const c = cross(pts[0]);
      const [r0, r1] = [Math.min(run(pts[0]), run(pts[1])), Math.max(run(pts[0]), run(pts[1]))];
      return [...boxes].some(([v, box]) => {
        if (v === e.from || v === e.to) return false;
        const [x, y, w, h] = box;
        const [c0, c1, q0, q1] = across ? [y, y + h, x, x + w] : [x, x + w, y, y + h];
        return c >= c0 - 4 && c <= c1 + 4 && q1 > r0 && q0 < r1;
      });
    });
    if (blocked) continue;
    for (const [e, pts] of plan) routes.set(e.i, pts);
    waysBack.add(back[0].edge);
    wordsOutside(plan, across, ctx, routes, loops);
  }
}

/**
 * Two straight runs side by side, each with its words planned on its own outer side, never between the two, where they
 * read as either's: across the page over the upper run and under the lower one, along it where nothing else stands.
 * The runs move from `routes` into `loops`, whose words are placed first.
 */
function wordsOutside(pair, across, ctx, routes, loops) {
  const g = ctx.style.gap.label;
  const cross = (p) => (across ? p[1] : p[0]);
  const [c0, c1] = pair.map(([, pts]) => cross(pts[0]));
  pair.forEach(([e, pts], k) => {
    const mine = k === 0 ? c0 : c1;
    const other = k === 0 ? c1 : c0;
    const sign = mine <= other ? -1 : 1;
    const d = e.edge.label ? edgeWords(e.edge.label, ctx) : null;
    const [s, t] = [pts[0], pts[pts.length - 1]];
    const words = !d
      ? []
      : [0.5, 0.35, 0.65, 0.25, 0.75].map((f) => {
          const along = [s[0] + (t[0] - s[0]) * f, s[1] + (t[1] - s[1]) * f];
          return across ? [along[0], mine + sign * (d.h / 2 + g)] : [mine + sign * (d.w / 2 + g), along[1]];
        });
    routes.delete(e.i);
    loops.set(e.i, { pts, words, straight: true });
  });
}

/**
 * Between states in neighbouring layers a line with one small step aside (a jog the ports' places left) is drawn as one
 * straight slanted run, as a hand-drawn line between two states is.
 */
function straightenSmallJogs(boxes, across, routes, loops) {
  const run = (p) => (across ? p[0] : p[1]);
  const cross = (p) => (across ? p[1] : p[0]);
  for (const [k, pts] of routes) {
    if (pts.length !== 4) continue;
    const step = Math.abs(cross(pts[2]) - cross(pts[1]));
    const length = Math.abs(run(pts[3]) - run(pts[0]));
    if (cross(pts[0]) !== cross(pts[1]) || cross(pts[2]) !== cross(pts[3]) || step < 0.5 || step > length) continue;
    const straight = [pts[0], pts[3]];
    const through = [...boxes.values()].some((b) => segmentThrough(straight, b));
    // Only where the slanted run crosses no more of the other lines than the stepped one did.
    const others = [...[...routes].filter(([j]) => j !== k).map(([, q]) => q), ...[...loops.values()].map((l) => l.pts)];
    const crossed = (p) => others.reduce((n, q) => n + crossCount(p, q), 0);
    if (!through && crossed(straight) <= crossed(pts)) routes.set(k, straight);
  }
}

/** Whether a straight run passes through the inside of a box (its ends on the box's edge don't count). */
function segmentThrough([p, q], [x, y, w, h]) {
  const steps = 24;
  for (let i = 1; i < steps; i += 1) {
    const a = [p[0] + ((q[0] - p[0]) * i) / steps, p[1] + ((q[1] - p[1]) * i) / steps];
    if (a[0] > x + 1 && a[0] < x + w - 1 && a[1] > y + 1 && a[1] < y + h - 1) return true;
  }
  return false;
}

/** How many times two runs of points cross, each a polyline. */
function crossCount(p, q) {
  const side = (a, b, c) => Math.sign((b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]));
  let n = 0;
  for (let i = 1; i < p.length; i += 1) {
    for (let j = 1; j < q.length; j += 1) {
      const [a, b, c, d] = [p[i - 1], p[i], q[j - 1], q[j]];
      if (side(a, b, c) * side(a, b, d) < 0 && side(c, d, a) * side(c, d, b) < 0) n += 1;
    }
  }
  return n;
}

/** How far a point is from a box, 0 inside it. */
const gapTo = ([x, y], [bx, by, bw, bh]) => Math.hypot(Math.max(bx - x, 0, x - bx - bw), Math.max(by - y, 0, y - by - bh));

/** system and flow. Without direction they run down. */
export function lay(resolvedList, ctx) {
  const figure = resolvedList[0].figure;
  const name = figure.network?.style ?? "system";
  return layLayered(resolvedList, ctx, { name, across: figure.network?.direction === "across" });
}

