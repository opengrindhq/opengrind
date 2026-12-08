// Lays out a sequence: actors and the messages between them.
//
// The rules are today's reading pages' (jobs/verify/sd_figures.py, sequence_svg), ported, not the
// code. Actors stand across the top in the order written, each with a dashed lifeline under it, and
// time runs down. Two neighbours are as far apart as their boxes need, and a message's words widen
// the gaps it spans, evenly, until they fit; a message to oneself widens the gap to its right. A
// call is a solid line with a filled head, a reply is dashed, and a message nobody waits for has an
// open head. A bar shows while an actor is busy: it opens when it is called and closes when it
// replies, when its caller moves on without waiting, or at its last part in the sequence. A frame
// is a box round the messages that name it, with its kind and its label at the top.
//
// A message marked same sits level with the one before it. A lost message stops halfway, with a
// cross. Words that cross other lifelines sit in the widest gap they pass, when they fit, and keep
// an arrowhead's length clear of the head. A lifeline is cut where words stand on it.
//
// A busy bar belongs to the message that opens it, so it appears with that message, and runs
// unbroken until the actor is done: a message to someone else passes in front of it, as on the
// reading pages. A lifeline is cut where a bar stands. A message's words never sit on a bar: when
// a bar stands under words that span several gaps, the widest of those gaps grows to hold them.

import { frame } from "./frame.js";
import { JOBS } from "./look.js";
import { budgetWidth } from "./row.js";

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
  const max = Math.max(body[2], style.wrap.note);
  const lines = f.measure.wrap(text, { font: "hand", size, max });
  const h = lines.length * f.measure.text("", { font: "hand", size }).h;
  if (part.absent || !text) f.place(part.key, { box: [body[0], body[1] - h - style.gap.title, 0, h] });
  else f.words(part.key, { x: body[0], y: body[1] - h - style.gap.title, max, text, size, role: "name" });
}

/**
 * @param {object[]} resolvedList one Resolved per state (one in this build)
 * @param {{room: string, measure: object, style: object, plan: object[], layFor: Function}} ctx
 * @returns {object} a Laid (contracts/laid.schema.json), or {refuse: {code, at, hint}}
 */
export function lay(resolvedList, ctx) {
  // A sequence too wide for the room is drawn more compactly, a step at a time, and the first step
  // that fits wins: actors' names wrap, then messages' words wrap narrower and the room between
  // actors shrinks, down to a word a line. Text never gets smaller. A step fits when it leaves the
  // band for marks clear on both sides; failing that, the first step the room itself holds is drawn.
  // When none fits, it is drawn as the first step draws it, which reads best, and the check says it
  // is too big: a figure squeezed and still refused gains nothing.
  const S = ctx.style;
  const budget = budgetWidth(ctx, S);
  const steps = [
    { name: S.wrap.label, say: S.wrap.message, apart: S.gap.actor },
    { name: (S.wrap.label * 3) / 4, say: S.wrap.message, apart: S.gap.actor },
    { name: S.wrap.label / 2, say: (S.wrap.message * 3) / 4, apart: (S.gap.actor * 5) / 6 },
    { name: 0, say: S.wrap.message / 2, apart: (S.gap.actor * 2) / 3 },
    { name: 0, say: 0, apart: S.gap.actor / 2 },
    { name: 0, say: 0, apart: S.gap.actor / 2, word: true },
  ];
  const laids = [];
  for (const step of steps) {
    const laid = layAt(resolvedList, ctx, step);
    if (laid.inner[2] <= budget + 0.5) return laid;
    laids.push(laid);
  }
  // None leaves the band for marks clear: the first that the room itself holds, else the first.
  const room = budget + 2 * S.markRoom;
  return laids.find((laid) => laid.inner[2] <= room + 0.5) ?? laids[0];
}

/**
 * The sequence laid out with names wrapped at step.name, words at step.say (each at least as wide as
 * its widest word, or one word a line with step.word, a message's number kept with its first word),
 * and step.apart between actors' boxes.
 */
function layAt(resolvedList, ctx, step) {
  const first = resolvedList[0];
  const fig = first.figure;
  const seq = fig.sequence ?? {};
  const f = frame(first, ctx);
  const { style, measure } = f;
  const g = style.gap.label;
  const nub = style.line.pair;
  const bar = style.min.dot[0];
  const loop = style.line.loop;
  const drop = style.line.loop / 2;
  const names = { font: "hand", size: style.sizes.words };
  const says = { font: "hand", size: style.sizes.label };
  const kindWords = { font: "hand", size: style.sizes.small };
  const nameH = measure.text("", names).h;
  const sayH = measure.text("", says).h;
  const kindH = measure.text("", kindWords).h;
  // Words keep this far from the head of their own line.
  const clear = style.line.arrow + g;
  const statesOf = (part) => resolvedList.map((r) => pointer(r.figure, part.path) ?? {});
  const texts = {};
  // A wrap at a text's widest word puts as many words on a line as that word's width holds.
  const widestWord = (text, font) => Math.max(0, ...(String(text).trim() ? String(text).split(" ") : [String(text)]).map((w) => measure.text(w, font).w));

  // Actors: a box with the name, or a picture with the name under it.
  const actors = first.parts.filter((p) => p.kind === "actor").map((part) => {
    const states = statesOf(part);
    const actor = states[0];
    const blocks = states.map((a) => measure.wrap(a.label ?? a.id ?? "", { ...names, max: step.word ? Math.max(1, widestWord((a.label ?? a.id ?? "").trim() ? "" : a.label ?? a.id ?? "", names)) : Math.max(step.name, widestWord(a.label ?? a.id ?? "", names)) }));
    const lines = blocks[0];
    const tw = Math.max(0, ...blocks.flat().map((l) => measure.text(l, names).w));
    const th = Math.max(...blocks.map((b) => b.length)) * nameH;
    const pic = actor.picture ? style.min.actor[1] : 0;
    const w = actor.picture ? Math.max(pic, tw) : Math.max(style.min.actor[0], tw + 2 * style.pad.box[0]);
    const h = actor.picture ? pic + g + th : Math.max(style.min.actor[1], th + 2 * style.pad.box[1]);
    return { part, actor, id: actor.id ?? part.key, lines, tw, th, pic, w, h };
  });
  const index = new Map(actors.map((a, i) => [a.id, i]));
  const count = actors.length;
  const header = Math.max(0, ...actors.map((a) => a.h));

  // Messages, with the words each carries.
  const messages = first.parts.filter((p) => p.kind === "message").map((part, k) => {
    const states = statesOf(part);
    const m = states[0];
    const say = (s) => `${seq.numbered ? `${k + 1}. ` : ""}${s.label ?? ""}`;
    // The widest word of a message's words, its number kept with the first.
    const sayWord = (s) => Math.max(widestWord(s.label ?? "", says), measure.text(say({ label: (s.label ?? "").split(" ")[0] }), says).w);
    const blocks = states.map((s) => measure.wrap(say(s), { ...says, max: step.word ? sayWord(s) : Math.max(step.say, sayWord(s)) }));
    const i = index.get(m.from) ?? 0;
    const j = index.get(m.to ?? m.from) ?? i;
    return {
      part,
      m,
      i,
      j,
      lines: blocks[0],
      w: Math.max(0, ...blocks.flat().map((l) => measure.text(l, says).w)),
      h: Math.max(...blocks.map((b) => b.length)) * sayH,
      self: i === j,
      states,
      single: blocks.every((b) => b.length === 1),
      texts: states.map(say),
    };
  });

  // Rows: each message's line, a frame's top kept clear for its kind and label.
  const frames = new Map(first.parts.filter((p) => p.kind === "frame").map((p) => [pointer(fig, p.path)?.id ?? p.key, { part: p, frame: pointer(fig, p.path) ?? {}, runs: [] }]));
  const tabH = Math.max(kindH, sayH) + 2 * style.pad.frame[1];
  let cursor = header + style.gap.line;
  let current = null;
  let previous = null;
  for (const [k, m] of messages.entries()) {
    const inFrame = m.m.frame && frames.has(m.m.frame) ? m.m.frame : null;
    if (inFrame !== current && !(m.m.same && k > 0)) {
      if (current) {
        const run = frames.get(current).runs.at(-1);
        run.to = k;
        run.bottom = Math.max(...messages.slice(run.from, k).map((x) => x.bottom)) + nub + style.pad.frame[1];
        cursor = Math.max(cursor, run.bottom + style.gap.line);
      }
      if (inFrame) {
        // A frame opens clear of the message before it, its head and the bars it ends.
        if (previous) cursor = Math.max(cursor, previous.bottom + nub + style.gap.line);
        frames.get(inFrame).runs.push({ from: k, top: cursor });
        cursor += tabH + style.gap.line;
      }
      current = inFrame;
    }
    if (m.m.same && previous) {
      m.y = previous.y;
    } else {
      const above = m.self ? Math.max(0, m.h / 2 - drop / 2) : m.h + g / 2;
      m.y = Math.max(cursor + above, previous ? previous.y + style.gap.message : -Infinity);
    }
    m.bottom = m.self ? m.y + Math.max(drop, drop / 2 + m.h / 2) : m.y;
    cursor = Math.max(cursor, m.bottom + style.gap.line);
    previous = m;
  }
  if (current) {
    const run = frames.get(current).runs.at(-1);
    run.to = messages.length;
    run.bottom = Math.max(...messages.slice(run.from).map((x) => x.bottom)) + nub + style.pad.frame[1];
    cursor = Math.max(cursor, run.bottom + style.gap.line);
  }

  // Busy bars, by today's rules.
  const bars = [];
  const opened = new Map();
  const caller = new Map();
  const lastUse = new Map();
  messages.forEach((m, k) => {
    lastUse.set(m.i, k);
    lastUse.set(m.j, k);
  });
  const close = (who, at) => {
    if (!opened.has(who)) return;
    const o = opened.get(who);
    opened.delete(who);
    bars.push({ who, top: o.top, bottom: at, owner: o.owner });
    for (const [other, by] of [...caller]) if (by === who && opened.has(other)) close(other, at);
    caller.delete(who);
  };
  const open = (who, at, owner, by) => {
    if (opened.has(who)) return;
    opened.set(who, { top: at, owner });
    if (by !== undefined) caller.set(who, by);
  };
  let before = null;
  messages.forEach((m, k) => {
    const { i: a, j: b, y } = m;
    const owner = m.part.key;
    open(a, y - nub, owner);
    if (m.m.reply) {
      close(a, y + nub / 2);
      open(b, y, owner);
    } else {
      if (before !== null) for (const [other, by] of [...caller]) if (by === a && opened.has(other) && other !== b) close(other, before + nub);
      if (a !== b && !m.m.lost) {
        if (m.m.async) {
          if (!opened.has(b)) bars.push({ who: b, top: y, bottom: y + 2 * nub, owner });
        } else open(b, y, owner, a);
      }
    }
    before = y;
    for (const who of [...opened.keys()]) {
      const busy = [...caller].some(([o, c]) => c === who && opened.has(o));
      if (lastUse.get(who) === k && !busy) close(who, (m.self && who === a ? m.bottom : y) + nub);
    }
  });
  for (const who of [...opened.keys()]) close(who, (messages.at(-1)?.bottom ?? header) + nub);
  for (const b of bars) b.bottom = Math.max(b.bottom, b.top + 2 * nub);

  // One actor's bars that meet become one.
  const merged = [];
  for (const b of [...bars].sort((p, q) => p.who - q.who || p.top - q.top)) {
    const last = merged.at(-1);
    if (last && last.who === b.who && b.top <= last.bottom) last.bottom = Math.max(last.bottom, b.bottom);
    else merged.push({ ...b });
  }
  bars.splice(0, bars.length, ...merged);

  // Gaps between neighbours' centres: their boxes, then what each message's words need.
  const gaps = [];
  for (let i = 0; i < count - 1; i += 1) gaps.push((actors[i].w + actors[i + 1].w) / 2 + step.apart);
  const selfReach = (m) => bar / 2 + loop + g + m.w + g;
  for (const m of messages) {
    if (m.self) {
      if (m.i < count - 1) gaps[m.i] = Math.max(gaps[m.i], selfReach(m));
      continue;
    }
    const lo = Math.min(m.i, m.j);
    const hi = Math.max(m.i, m.j);
    // Room for the words, a gap at the start and the head's length clear at the tip, bars at both ends.
    const need = m.w + Math.max(2 * (g + bar), m.m.lost ? 0 : bar + g + clear);
    const have = gaps.slice(lo, hi).reduce((a, b) => a + b, 0);
    if (have < need) for (let k = lo; k < hi; k += 1) gaps[k] += (need - have) / (hi - lo);
    const top = m.y - g / 2 - m.h;
    if (hi - lo > 1 && !m.part.absent && bars.some((b) => b.who > lo && b.who < hi && b.top < m.y && b.bottom > top)) {
      let widest = lo;
      for (let k = lo + 1; k < hi; k += 1) if (gaps[k] > gaps[widest]) widest = k;
      gaps[widest] = Math.max(gaps[widest], need);
    }
  }
  const xs = [actors[0] ? actors[0].w / 2 : 0];
  for (let i = 1; i < count; i += 1) xs.push(xs[i - 1] + gaps[i - 1]);
  const barAt = (who, y) => bars.some((b) => b.who === who && b.top <= y && y <= b.bottom);
  const end = Math.max(cursor, ...bars.map((b) => b.bottom + style.gap.line));
  const width = Math.max(...actors.map((a, i) => xs[i] + a.w / 2), ...messages.filter((m) => m.self).map((m) => xs[m.i] + selfReach(m)));
  // Where words stand, for cutting the lifelines they cross.
  const standing = [];

  // Each message's line and where its words sit: over the line, in the widest gap they cross when they fit there, and
  // an arrowhead's length clear of the head.
  for (const m of messages) {
    if (m.self || m.part.absent) continue;
    const a = xs[m.i];
    const b = xs[m.j];
    const d = b > a ? 1 : -1;
    m.start = a + d * (barAt(m.i, m.y) ? bar / 2 : 0);
    m.tip = b - d * (barAt(m.j, m.y) ? bar / 2 : 0);
    // A lost message stops halfway between its target's lifeline and the one before it, so it never seems to
    // arrive on a lifeline, and ends in a cross drawn as two strokes (a skin may have no cross head).
    if (m.m.lost) m.tip = (xs[m.j - d] + b) / 2;
    let mid = (a + b) / 2;
    if (Math.abs(m.j - m.i) > 1) {
      const step = m.j > m.i ? 1 : -1;
      let best = null;
      for (let k = m.i; k !== m.j; k += step) {
        const [lo, hi] = [Math.min(xs[k], xs[k + step]), Math.max(xs[k], xs[k + step])];
        if (hi - lo - 2 * (g + bar) >= m.w && (!best || hi - lo > best[0])) best = [hi - lo, (lo + hi) / 2];
      }
      if (best) mid = best[1];
    }
    if (!m.m.lost) {
      const [lo, hi] = d > 0 ? [m.start + g, m.tip - clear] : [m.tip + clear, m.start - g];
      if (hi - lo >= m.w) mid = Math.min(Math.max(mid, lo + m.w / 2), hi - m.w / 2);
    }
    m.mid = Math.min(Math.max(mid, m.w / 2), width - m.w / 2);
    // A lost message's words rise by the cross's half, so the cross never strikes them.
    m.top = m.y - g / 2 - m.h - (m.m.lost ? bar / 2 : 0);
    standing.push([m.mid - m.w / 2, m.top, m.w, m.h]);
  }

  // Frames first, behind everything.
  for (const fr of frames.values()) {
    const kind = fr.frame.kind ?? "opt";
    const label = fr.frame.label ? `[${fr.frame.label}]` : "";
    const kw = measure.text(kind, kindWords).w;
    const lw = label ? measure.text(label, says).w : 0;
    const tabW = kw + (label ? g + lw : 0) + style.pad.frame[0];
    if (!fr.runs.length) {
      f.place(fr.part.key, { box: [0, header, 0, 0] });
      continue;
    }
    for (const run of fr.runs) {
      const inside = messages.slice(run.from, run.to);
      const touched = inside.flatMap((m) => [xs[m.i], xs[m.j]]);
      const reach = inside.flatMap((m) => {
        if (m.self) return [xs[m.i] + selfReach(m)];
        const [lo, hi] = [Math.min(xs[m.i], xs[m.j]), Math.max(xs[m.i], xs[m.j])];
        return [lo, hi];
      });
      const x0 = Math.min(...touched) - bar / 2 - style.pad.frame[0] - g;
      const x1 = Math.max(Math.max(...touched) + bar / 2 + style.pad.frame[0] + g, ...reach.map((r) => r + style.pad.frame[0]));
      if (fr.part.absent) {
        f.place(fr.part.key, { box: [x0, run.top, x1 - x0, run.bottom - run.top] });
        continue;
      }
      // The kind and label start just right of the first lifeline, past any bar standing there.
      const ty = run.top + style.pad.frame[1];
      let tx = Math.min(...touched) + bar / 2 + g;
      for (let moved = true; moved; ) {
        moved = false;
        for (const bb of bars) {
          const bx = xs[bb.who] - bar / 2;
          if (bb.top < run.top + tabH && bb.bottom > run.top && bx < tx + tabW && bx + bar > tx) {
            tx = bx + bar + g;
            moved = true;
          }
        }
      }
      const right = Math.max(x1, tx + tabW);
      standing.push([tx, ty, tabW - style.pad.frame[0], Math.max(kindH, sayH)]);
      f.box(fr.part.key, { x: x0, y: run.top, w: right - x0, h: run.bottom - run.top, stroke: "muted" });
      f.text(fr.part.key, { x: tx, y: ty + (tabH - 2 * style.pad.frame[1] - kindH) / 2, w: kw, h: kindH, text: kind, ...kindWords, color: "muted" });
      if (label) f.text(fr.part.key, { x: tx + kw + g, y: ty, w: lw, h: sayH, text: label, ...says, color: "muted" });
    }
  }

  // Actors and their lifelines, cut round their bars.
  actors.forEach((a, i) => {
    const x = xs[i];
    const key = a.part.key;
    const box = [x - a.w / 2, 0, a.w, a.h];
    if (a.part.absent) {
      f.place(key, { box });
      return;
    }
    let top = 0;
    let within;
    f.head(key, box);
    if (a.actor.picture) {
      f.pic(key, { x: x - a.pic / 2, y: 0, w: a.pic, h: a.pic, name: a.actor.picture });
      top = a.pic + g;
    } else {
      // A class of the question wears its job's fill (look.js), as it does in the classes figure.
      within = f.box(key, { x: box[0], y: 0, w: a.w, h: a.h, shape: "round", stroke: a.actor.tone ?? "ink", ...(Object.hasOwn(JOBS, a.actor.kind ?? "") ? { fill: JOBS[a.actor.kind] } : {}) });
      top = (a.h - a.lines.length * nameH) / 2;
    }
    a.lines.forEach((line, k) => {
      f.text(key, { x: x - a.tw / 2, y: top + k * nameH, w: a.tw, h: nameH, text: line, ...names, align: "center", ...(within !== undefined ? { within } : {}) });
    });
    // Cut where a bar stands, and where words stand on the line, with a little room round them.
    const words = standing.filter(([wx, , ww]) => wx - g / 2 < x && x < wx + ww + g / 2).map(([, wy, , wh]) => ({ top: wy - g / 2, bottom: wy + wh + g / 2 }));
    const cuts = [...bars.filter((b) => b.who === i), ...words].sort((p, q) => p.top - q.top);
    let from = a.h;
    for (const b of cuts) {
      if (b.top > from) f.line(key, { pts: [[x, from], [x, b.top]], dash: "dashed", stroke: "muted" });
      from = Math.max(from, b.bottom);
    }
    if (end > from) f.line(key, { pts: [[x, from], [x, end]], dash: "dashed", stroke: "muted" });
  });

  // Bars, with the message that opens each.
  const byKey = new Map(messages.map((m) => [m.part.key, m]));
  for (const b of bars) {
    if (byKey.get(b.owner)?.part.absent) continue;
    f.box(b.owner, { x: xs[b.who] - bar / 2, y: b.top, w: bar, h: b.bottom - b.top, fill: "wash", stroke: "ink" });
  }

  // Messages.
  for (const m of messages) {
    const key = m.part.key;
    const tone = m.m.tone;
    const stroke = tone ?? "ink";
    const a = xs[m.i];
    const b = xs[m.j];
    if (m.part.absent) {
      f.place(key, { box: m.self ? [a, m.y - m.h / 2, selfReach(m), Math.max(drop, m.h)] : [Math.min(a, b), m.y - m.h - g / 2, Math.abs(b - a), m.h + g / 2] });
      continue;
    }
    if (m.self) {
      const sx = a + (barAt(m.i, m.y) ? bar / 2 : 0);
      f.line(key, { pts: [[sx, m.y], [sx + loop, m.y], [sx + loop, m.y + drop], [sx, m.y + drop]], end: "triangle", stroke });
      const top = m.y + drop / 2 - m.h / 2;
      m.lines.forEach((line, k) => {
        const w = m.single ? m.w : measure.text(line, says).w;
        const i = f.text(key, { x: sx + loop + g, y: top + k * sayH, w, h: sayH, text: line, ...says, color: stroke });
        if (m.single && resolvedList.length > 1) texts[i] = m.texts;
      });
      continue;
    }
    const { start, tip } = m;
    const head = m.m.lost ? null : m.m.reply || m.m.async ? "arrow" : "triangle";
    f.line(key, { pts: [[start, m.y], [tip, m.y]], ...(head ? { end: head } : {}), stroke, ...(m.m.reply ? { dash: "dashed" } : {}) });
    if (m.m.lost) {
      const c = bar / 2;
      f.line(key, { pts: [[tip - c, m.y - c], [tip + c, m.y + c]], stroke });
      f.line(key, { pts: [[tip - c, m.y + c], [tip + c, m.y - c]], stroke });
    }
    const { mid, top } = m;
    m.lines.forEach((line, k) => {
      const w = m.single ? m.w : measure.text(line, says).w;
      const i = f.text(key, { x: mid - w / 2, y: top + k * sayH, w, h: sayH, text: line, ...says, align: "center", color: stroke });
      if (m.single && resolvedList.length > 1) texts[i] = m.texts;
    });
  }

  drawTitle(f, first);
  return f.finish({ plan: ctx.plan, ...(resolvedList.length > 1 && Object.keys(texts).length ? { texts } : {}) });
}

