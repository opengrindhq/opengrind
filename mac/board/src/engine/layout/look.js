// The system look for class and state diagrams: the boxes of a network of style classes or states, drawn as the system
// diagrams are (system.js): Excalifont, the plain pen, rounded boxes filled with one of four muted tints.
//
// A class's tint says its job, an open node-kind word (formats/figure.json open.nodeKind): front, the class the tests
// call; logic, a class that runs the rules; data, a class that holds what the others read; rule, a rule or a strategy
// that can be swapped. A class with no job word takes one from its place in the figure (jobOf). A state is a rounded
// pill in the logic tint; an end state has a ring.
//
// A class keeps its UML compartments, its members in mono. The full diagram is trimmed so it fits (trimsOf): a field
// whose type is a class its line already joins is not drawn, and a class that only hands its calls on to a class it
// owns lists their names in one compartment, "passes along".

/** A class's job word to the tint of its tier (ink.js TONES). */
export const JOBS = Object.freeze({ front: "entry", logic: "compute", data: "data", rule: "stream" });

/** Kinds that are a contract another class fulfils: drawn as a rule, with their «kind» over the name. */
const CONTRACTS = new Set(["interface", "abstract"]);

/** The relations that hold another class in a field. */
const HOLDING = new Set(["owns", "holds", "knows", "uses", undefined]);

const isMethod = (text) => /\(/.test(String(text ?? ""));
const methodName = (text) => String(text ?? "").split("(")[0].trim();

/**
 * Each class's job word, by node id: the written kind when it is a job word; else rule for an interface or an abstract
 * class and for a class that implements an interface; front for the one class nothing holds when it holds others; data
 * for a class with fields and no methods; else logic.
 */
export function jobsOf(net) {
  const nodes = net?.nodes ?? [];
  const edges = net?.edges ?? [];
  const byId = new Map(nodes.map((n) => [n.id, n]));
  const out = new Map();
  const held = new Set(edges.filter((e) => e.from !== e.to && HOLDING.has(e.kind)).map((e) => e.to));
  const holders = new Set(edges.filter((e) => e.from !== e.to && HOLDING.has(e.kind)).map((e) => e.from));
  const implementers = new Set(edges.filter((e) => e.kind === "implements" && CONTRACTS.has(byId.get(e.to)?.kind)).map((e) => e.from));
  const extenders = new Set(edges.filter((e) => e.kind === "implements" || e.kind === "extends").map((e) => e.from));
  const roots = nodes.filter((n) => !held.has(n.id) && !extenders.has(n.id) && holders.has(n.id) && !CONTRACTS.has(n.kind));
  for (const n of nodes) {
    if (Object.hasOwn(JOBS, n.kind ?? "")) out.set(n.id, n.kind);
    else if (CONTRACTS.has(n.kind) || implementers.has(n.id)) out.set(n.id, "rule");
    else if (roots.length === 1 && roots[0] === n) out.set(n.id, "front");
    else {
      const lines = (n.compartments ?? []).flatMap((c) => c.lines ?? []).filter((l) => typeof l.text === "string");
      out.set(n.id, lines.length && !lines.some((l) => isMethod(l.text)) ? "data" : "logic");
    }
  }
  return out;
}

/** The tint of a node of a network in the look: a state's, or a class's by its job. */
export function tintOf(node, jobs) {
  if (node.tone) return node.tone;
  if (jobs) return JOBS[jobs.get(node.id) ?? "logic"] ?? "compute";
  return "compute";
}

/** The type a field line names, or null: what follows its first colon. */
function fieldType(text) {
  const s = String(text ?? "");
  if (isMethod(s)) return null;
  const at = s.indexOf(":");
  return at < 0 ? null : s.slice(at + 1).trim();
}

const COLLECTIONS = /^(?:List|ArrayList|LinkedList|Set|HashSet|TreeSet|Collection|Queue|Deque|ArrayDeque|Iterable|Optional|vector|list|set|deque|optional|Array)<\s*([A-Za-z_][A-Za-z0-9_]*)\s*>$/;

/** The class a type names, and whether it is a collection of it: Board, Board[], List<Board>; null for anything else. */
function namedClass(type) {
  if (!type) return null;
  const t = type.replace(/\s+/g, " ").trim();
  const plain = /^([A-Za-z_][A-Za-z0-9_]*)\??$/.exec(t);
  if (plain) return { name: plain[1], many: false };
  const array = /^([A-Za-z_][A-Za-z0-9_]*)\[\]$/.exec(t);
  if (array) return { name: array[1], many: true };
  const coll = COLLECTIONS.exec(t);
  if (coll) return { name: coll[1], many: true };
  return null;
}

/** Whether the method a class passes on is the owned class's: the same name, or one name starting with the other. */
const passesOn = (a, b) => a === b || (a.length >= 3 && b.length >= 3 && (a.startsWith(b) || b.startsWith(a)));

/**
 * What the full diagram leaves out, per node index: {hidden: Set of "compartment:line", passes: compartment index or
 * null}. A field is left out when its type is a class this one's line already reaches (owns, holds, knows or uses it),
 * a collection of it only when that line carries a count. A class whose fields are all left out, that owns or holds
 * one class, and whose methods (two or more) are all that class's, passes them along: one compartment of their names.
 */
export function trimsOf(model) {
  const out = new Map();
  const labelOf = (n) => n.node.label ?? n.node.id;
  const byName = new Map(model.nodes.map((n) => [labelOf(n), n]));
  for (const n of model.nodes) {
    const hidden = new Set();
    const lines = (e) => e.from === n.i && e.to !== undefined && e.to !== n.i && HOLDING.has(e.edge.kind);
    const outs = model.edges.filter(lines);
    n.compartments.forEach((c, ci) => {
      c.lines.forEach((l, li) => {
        const named = namedClass(fieldType(l.line.text));
        const target = named && byName.get(named.name);
        if (!target) return;
        if (outs.some((e) => e.to === target.i && (!named.many || e.edge.many))) hidden.add(`${ci}:${li}`);
      });
    });
    let passes = null;
    const fieldsLeft = n.compartments.some((c, ci) => c.lines.some((l, li) => !hidden.has(`${ci}:${li}`) && !isMethod(l.line.text)));
    const owned = [...new Set(outs.filter((e) => e.edge.kind === "owns" || e.edge.kind === "holds").map((e) => e.to))];
    const methods = n.compartments.flatMap((c, ci) => c.lines.map((l, li) => ({ ci, li, text: l.line.text })).filter((m) => isMethod(m.text)));
    const methodComps = [...new Set(methods.map((m) => m.ci))];
    if (!fieldsLeft && owned.length === 1 && methods.length >= 2 && methodComps.length === 1) {
      const theirs = model.nodes[owned[0]].compartments.flatMap((c) => c.lines.map((l) => l.line.text)).filter(isMethod).map(methodName);
      if (methods.every((m) => theirs.some((t) => passesOn(methodName(m.text), t)))) passes = methodComps[0];
    }
    // A method a class repeats from the contract it fulfils is named, not spelled out again: winner(…).
    const short = new Map();
    const contracts = model.edges.filter((e) => e.from === n.i && e.to !== undefined && (e.edge.kind === "implements" || e.edge.kind === "extends") && CONTRACTS.has(model.nodes[e.to].node.kind));
    const promised = new Set(contracts.flatMap((e) => model.nodes[e.to].compartments.flatMap((c) => c.lines.map((l) => l.line.text)).filter(isMethod).map(methodName)));
    for (const mth of methods) {
      const name = methodName(mth.text);
      if (promised.has(name) && !/\(\s*\)/.test(mth.text)) short.set(`${mth.ci}:${mth.li}`, `${name}(…)`);
    }
    out.set(n.i, { hidden, passes, short });
  }
  return out;
}

/**
 * A member's text in lines no wider than max, broken after a comma, each line after the first indented under the
 * opening bracket (or by two characters when that is far in). [{text, indent}] with indent in characters.
 */
export function memberLines(text, width, max) {
  if (width(text) <= max) return [{ text, indent: 0 }];
  const pieces = text.split(/(?<=, )/);
  if (pieces.length < 2) return [{ text, indent: 0 }];
  const open = text.indexOf("(");
  const indent = open >= 0 && open + 1 <= 8 ? open + 1 : 2;
  const pad = " ".repeat(indent);
  const out = [];
  let line = "";
  for (const piece of pieces) {
    const lead = out.length ? pad : "";
    if (line && width(lead + (line + piece).trimEnd()) > max) {
      out.push(line.trimEnd());
      line = piece;
    } else line += piece;
  }
  if (line) out.push(line.trimEnd());
  return out.map((t, i) => ({ text: t, indent: i ? indent : 0 }));
}

/** How round a state's corners are: a pill while the box is low, a well rounded box once ports have made it taller. */
export const pillRadius = (w, h, most) => Math.min(h / 2, w / 2, most);

/**
 * A state's outline as a closed run of points: corners of radius r (half circles at the ends when r is half the
 * height), spaced evenly all the way round from the middle of the top so a curve through them bends only at the corners.
 */
export function pill(x, y, w, h, r) {
  const step = Math.max(4, (Math.PI * r) / 8);
  const pts = [[x + w / 2, y]];
  const straight = (to) => {
    const [x0, y0] = pts[pts.length - 1];
    const n = Math.round(Math.hypot(to[0] - x0, to[1] - y0) / step);
    for (let k = 1; k <= n; k += 1) pts.push([x0 + ((to[0] - x0) * k) / n, y0 + ((to[1] - y0) * k) / n]);
  };
  const corner = (cx, cy, from) => {
    for (let k = 1; k <= 4; k += 1) {
      const a = from + (Math.PI * k) / 8;
      pts.push([cx + r * Math.cos(a), cy + r * Math.sin(a)]);
    }
  };
  straight([x + w - r, y]);
  corner(x + w - r, y + r, -Math.PI / 2);
  straight([x + w, y + h - r]);
  corner(x + w - r, y + h - r, 0);
  straight([x + r, y + h]);
  corner(x + r, y + h - r, Math.PI / 2);
  straight([x, y + r]);
  corner(x + r, y + r, Math.PI);
  straight([x + w / 2, y]);
  return pts.filter((p, i) => i === 0 || Math.hypot(p[0] - pts[i - 1][0], p[1] - pts[i - 1][1]) > 0.5);
}

/**
 * Where a line meeting a state's box at `pt` meets the outline itself: on a rounded corner it moves in, square
 * across the side, onto the round. A point on a straight stretch, or on no box, stays.
 */
export function ontoPill([x, y], [bx, by, bw, bh], most) {
  const r = pillRadius(bw, bh, most);
  const near = (a, b) => Math.abs(a - b) < 1;
  // How far in from the side the round is, d along the side from its end.
  const inset = (d) => (d >= r ? 0 : r - Math.sqrt(Math.max(0, r * r - (r - d) * (r - d))));
  if ((near(x, bx) || near(x, bx + bw)) && y >= by - 1 && y <= by + bh + 1) {
    const into = inset(Math.max(0, Math.min(y - by, by + bh - y)));
    return [near(x, bx) ? bx + into : bx + bw - into, y];
  }
  if ((near(y, by) || near(y, by + bh)) && x >= bx - 1 && x <= bx + bw + 1) {
    const into = inset(Math.max(0, Math.min(x - bx, bx + bw - x)));
    return [x, near(y, by) ? by + into : by + bh - into];
  }
  return [x, y];
}

/**
 * The look of a node of a classes or states network: the same contract as network.js nodeLook ({w, h, box, beside,
 * under, head, draw}). opts.kind is "class" or "state"; opts.tint its fill; opts.trim what trimsOf left out of it;
 * opts.minW and opts.minH the least size of its box.
 */
export function lookNode(n, ctx, opts = {}) {
  const S = ctx.style;
  const Y = S.system;
  const L = S.look;
  const m = ctx.measure;
  const node = n.node;
  const state = opts.kind === "state";
  const named = !n.absent;
  const sk = { sketch: true, stroke: "pen" };
  const one = (text, font, size) => ({ text, ...m.text(text, { font, size }) });
  const block = (text, font, size, max) => (text ? m.wrap(String(text), { font, size, max }).map((t) => one(t, font, size)) : []);
  const tall = (ls) => ls.reduce((s, l) => s + l.h, 0);
  const wide = (ls) => Math.max(0, ...ls.map((l) => l.w));

  const name = named ? block(node.label ?? node.id, "sketch", Y.sizes.name, L.name) : [];
  const stereo = named && !state && CONTRACTS.has(node.kind) ? [one(`«${node.kind}»`, "sketch", Y.sizes.note)] : [];
  // A class's note is a line inside its box under its name; a state's stands under its box.
  const note = named && node.note ? block(node.note, "sketch", Y.sizes.note, L.note) : [];
  const inNote = state ? [] : note;
  const underNote = state ? note : [];
  const ring = state && node.kind === "end" ? L.ring : 0;

  // Compartments, trimmed: the lines left, or the names a class passes along, a few to a line.
  const trim = opts.trim ?? { hidden: new Set(), passes: null };
  const comps = state
    ? []
    : n.compartments.map((c, ci) => {
        const rows = [];
        const gone = [];
        if (trim.passes === ci) {
          const names = c.lines.filter((l) => !l.absent && isMethod(l.line.text)).map((l) => ({ l, name: methodName(l.line.text) }));
          const dot = one(" · ", "mono", L.member);
          let row = [];
          let w = 0;
          for (const it of names) {
            const nw = m.text(it.name, { font: "mono", size: L.member }).w;
            if (row.length && w + dot.w + nw > L.passes) {
              rows.push(row);
              row = [];
              w = 0;
            }
            row.push(it);
            w += (row.length > 1 ? dot.w : 0) + nw;
          }
          if (row.length) rows.push(row);
          gone.push(...c.lines.filter((l) => !names.some((it) => it.l === l)));
          const rowsOut = rows.map((r) => {
            const pieces = r.map((it, k) => ({ l: it.l, text: k ? `· ${it.name}` : it.name, pad: k ? m.text(" ", { font: "mono", size: L.member }).w : 0 }));
            for (const p of pieces) p.w = m.text(p.text, { font: "mono", size: L.member }).w;
            return { pieces, w: pieces.reduce((s, p) => s + p.w + p.pad, 0) };
          });
          return { c, title: one(L.passesTitle, "sketch", L.title), rows: rowsOut, gone };
        }
        const mono = (t) => m.text(t, { font: "mono", size: L.member }).w;
        for (const [li, l] of c.lines.entries()) {
          if (trim.hidden.has(`${ci}:${li}`)) {
            gone.push(l);
            continue;
          }
          const text = l.absent ? "" : String(trim.short?.get(`${ci}:${li}`) ?? l.line.text ?? (l.line.cells ?? []).join("  "));
          // A long member breaks after a comma, the rest indented under its bracket.
          for (const piece of memberLines(text, mono, L.memberMax)) rows.push({ pieces: [{ l, text: piece.text, pad: mono(" ".repeat(piece.indent)) }] });
        }
        for (const r of rows) for (const p of r.pieces) p.w = m.text(p.text, { font: "mono", size: L.member }).w;
        for (const r of rows) r.w = r.pieces.reduce((s, p) => s + p.w + p.pad, 0);
        return { c, title: c.comp.title && !c.absent ? one(c.comp.title, "sketch", L.title) : null, rows, gone };
      });
  const shown = comps.filter((k) => k.rows.length);
  const rowH = m.text("Ag", { font: "mono", size: L.member }).h;
  const [cpx, cpy] = L.compartment;
  const compH = (k) => cpy + (k.title ? k.title.h : 0) + k.rows.length * rowH + cpy;
  const compW = (k) => 2 * cpx + Math.max(k.title?.w ?? 0, ...k.rows.map((r) => r.w));

  const [padX, padY] = state ? L.statePad : Y.pad;
  const headW = Math.max(wide(name), wide(stereo), wide(inNote));
  const headH = tall(stereo) + tall(name) + (inNote.length ? Y.gap.note + tall(inNote) : 0);
  const least = state ? L.state : Y.min.service;
  let bw = Math.max(least[0], headW + 2 * padX, ...shown.map(compW));
  let bh = shown.length ? padY + headH + padY + shown.reduce((s, k) => s + compH(k), 0) : Math.max(least[1], headH + 2 * padY);
  bw = Math.max(bw + 2 * ring, opts.minW ?? 0);
  bh = Math.max(bh + 2 * ring, opts.minH ?? 0);
  // A state is a pill: its ends are half circles, its words on the straight stretch between them.
  const r = state ? pillRadius(bw, bh, L.pillMost) : 0;
  if (state) bw = Math.max(bw, bh, headW + 2 * r + 2 * L.statePad[1]);
  const headTop = shown.length ? padY : (bh - headH) / 2;
  const noteDims = underNote;
  const w = Math.max(bw, wide(noteDims));
  const bx = (w - bw) / 2;
  const h = bh + (noteDims.length ? S.gap.label + tall(noteDims) : 0);

  return {
    w,
    h,
    box: [bx, 0, bw, bh],
    beside: [0, 0],
    under: h - bh > 0.5 ? h - bh : 0,
    head: shown.length ? headTop + headH + padY : bh,
    draw(f, x, y) {
      const X = x + bx;
      const Y0 = y;
      const placeAll = () => {
        for (const k of comps) {
          f.place(k.c.key, { box: [X, Y0, bw, bh] });
          for (const l of k.c.lines) f.place(l.key, { box: [X, Y0, bw, bh] });
        }
      };
      if (n.absent) {
        f.place(n.key, { box: [X, Y0, bw, bh] });
        placeAll();
        return [X, Y0, bw, bh];
      }
      let within;
      if (state) {
        // The pill is a closed line; the box words fit is its straight stretch, unseen, which lines meeting the ends keep out of.
        f.line(n.key, { pts: pill(X, Y0, bw, bh, r), fill: opts.tint ?? "compute", curved: true, ...sk, role: "box" });
        if (ring) f.line(n.key, { pts: pill(X + ring, Y0 + ring, bw - 2 * ring, bh - 2 * ring, r - ring), curved: true, ...sk, role: "box" });
        within = f.box(n.key, { x: X + r, y: Y0, w: Math.max(0, bw - 2 * r), h: bh, shape: "rect", stroke: "none" });
        f.place(n.key, { box: [X, Y0, bw, bh] });
      } else within = f.box(n.key, { x: X, y: Y0, w: bw, h: bh, shape: "round", radius: L.radius, fill: opts.tint ?? "compute", ...sk });
      const mid = X + bw / 2;
      let top = Y0 + headTop;
      for (const l of stereo) {
        f.text(n.key, { x: mid - l.w / 2, y: top, text: l.text, size: Y.sizes.note, font: "sketch", color: "grey", align: "center", role: "name", within });
        top += l.h;
      }
      for (const l of name) {
        f.text(n.key, { x: mid - l.w / 2, y: top, text: l.text, size: Y.sizes.name, font: "sketch", color: "pen", align: "center", role: shown.length ? "name" : "words", within });
        top += l.h;
      }
      if (inNote.length) top += Y.gap.note;
      for (const l of inNote) {
        f.text(n.key, { x: mid - l.w / 2, y: top, text: l.text, size: Y.sizes.note, font: "sketch", color: "grey", align: "center", role: "words", within });
        top += l.h;
      }
      if (shown.length) {
        top = Y0 + headTop + headH + padY;
        f.head(n.key, [X, Y0, bw, top - Y0]);
      }
      for (const k of comps) {
        if (!k.rows.length) {
          // A compartment the trim emptied: it and its lines hold the box's place, and draw nothing.
          f.place(k.c.key, { box: [X, Y0, bw, bh] });
          for (const l of k.c.lines) f.place(l.key, { box: [X, top, bw, 0] });
          continue;
        }
        if (k.c.absent) {
          f.place(k.c.key, { box: [X, top, bw, compH(k)] });
          for (const l of k.c.lines) f.place(l.key, { box: [X, top, bw, compH(k)] });
          top += compH(k);
          continue;
        }
        f.line(k.c.key, { pts: [[X, top], [X + bw, top]], stroke: "grey", sketch: true });
        f.place(k.c.key, { box: [X, top, bw, compH(k)] });
        // A line left out holds a place on its compartment's rule, so a cue that names it still finds it.
        for (const l of k.gone) f.place(l.key, { box: [X + cpx, top, bw - 2 * cpx, 0] });
        let ty = top + cpy;
        if (k.title) {
          f.text(k.c.key, { x: X + cpx, y: ty, text: k.title.text, size: L.title, font: "sketch", color: "grey", role: "name", within });
          ty += k.title.h;
        }
        for (const r of k.rows) {
          let px = X + cpx;
          for (const p of r.pieces) {
            px += p.pad;
            if (p.l.absent || p.text === "") f.place(p.l.key, { box: [px, ty, Math.max(p.w, 1), rowH] });
            else f.text(p.l.key, { x: px, y: ty, text: p.text, size: L.member, font: "mono", color: p.l.line.tone ?? "pen", within });
            px += p.w;
          }
          ty += rowH;
        }
        top += compH(k);
      }
      let ny = Y0 + bh + S.gap.label;
      for (const l of noteDims) {
        f.text(n.key, { x: X + bw / 2 - l.w / 2, y: ny, text: l.text, size: Y.sizes.note, font: "sketch", color: "grey", align: "center", role: "words" });
        ny += l.h;
      }
      return [X, Y0, bw, bh];
    },
  };
}
