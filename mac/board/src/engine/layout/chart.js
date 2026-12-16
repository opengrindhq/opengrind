// Lays out a chart: series and bands along an axis.
//
// From the top: the title, a legend when two series or more have names, the y axis's name, the
// plot (lines, columns and points over one x axis), the x axis with its ticks and name, the bands
// (spans along the same x, stacked when they overlap), and last any bars, which lie across with
// their names beside them and their values at their ends.
//
// A value reaches a layout as text: a number, a time, or a value written as a placeholder that
// holds it ("{{4}}"). An empty value, or an endless one, has no place: a point with none draws
// nothing and holds its slot, and a span's end with none runs off the axis.
//
// The axis is drawn by the series or band that is shown first, so it appears with the first data.
// An index or category's tick names go with the point they name, so they appear one at a time with
// it. A line between two points belongs to the later point, so a line grows as its points appear.

import { figure as FIGURE } from "../formats.js";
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
  const max = Math.max(body[2], style.wrap.note);
  const lines = f.measure.wrap(text, { font: "hand", size, max });
  const h = lines.length * f.measure.text("", { font: "hand", size }).h;
  if (part.absent || !text) f.place(part.key, { box: [body[0], body[1] - h - style.gap.title, 0, h] });
  else f.words(part.key, { x: body[0], y: body[1] - h - style.gap.title, max, text, size, role: "name" });
}

const NUMBER = /^[-+]?(?:\d+\.?\d*|\.\d+)(?:[eE][-+]?\d+)?$/;
const ENDLESS = /^([-−]?)∞$/;
const GROUPED = /^-?[0-9]{1,3}(?:,[0-9]{3})+(?:\.[0-9]+)?$/;

/** A value as the layout reads it: {text, num} with num null when it has no place. */
export function valueOf(raw) {
  if (raw === undefined || raw === null) return { text: "", num: null };
  if (typeof raw === "number") return { text: String(raw), num: Number.isFinite(raw) ? raw : null };
  let text = String(raw);
  const held = /^\{\{([\s\S]*)\}\}$/.exec(text);
  if (held) text = held[1];
  text = text.trim();
  if (text === "null" || text === "") return { text: "", num: null };
  if (ENDLESS.test(text)) return { text, num: null, endless: true };
  // An estimate's whole part may be grouped in threes by commas (figure.json placeholders.estimates).
  const plain = GROUPED.test(text) ? text.replace(/,/g, "") : text;
  return { text, num: NUMBER.test(plain) ? Number(plain) : null };
}

/** A date or a time as seconds: YYYY-MM-DD, HH:MM, HH:MM:SS, or a date and a time. null otherwise. */
export function timeOf(text) {
  const m = /^(?:(\d{4})-(\d{2})-(\d{2}))?[ T]?(?:(\d{1,2}):(\d{2})(?::(\d{2}(?:\.\d+)?))?)?$/.exec(text);
  if (!m || (!m[1] && !m[4])) return null;
  const day = m[1] ? Date.UTC(Number(m[1]), Number(m[2]) - 1, Number(m[3])) / 1000 : 0;
  return day + (m[4] ? Number(m[4]) * 3600 + Number(m[5]) * 60 + Number(m[6] ?? 0) : 0);
}

/** A step of 1, 2 or 5 times a power of ten near `raw`, and its decimal places. */
function niceStep(raw) {
  const e = Math.floor(Math.log10(raw));
  const m = raw / 10 ** e;
  const [mult, exp] = m <= 1 ? [1, e] : m <= 2 ? [2, e] : m <= 5 ? [5, e] : [1, e + 1];
  return { step: mult * 10 ** exp, places: Math.max(0, -exp) };
}

/** A tick's text: positional, never an exponent, and never minus zero. */
function tickText(v, places) {
  if (Math.abs(v) >= 1e21) return BigInt(Math.round(v)).toString();
  const text = v.toFixed(places).replace(/(\.\d*?)0+$/, "$1").replace(/\.$/, "");
  return text === "-0" ? "0" : text;
}

/** Power-of-ten ticks for a log scale. */
const powerText = (k) => (k >= 0 ? `1${"0".repeat(k)}` : `0.${"0".repeat(-k - 1)}1`);

/** Ticks over [lo, hi] for about `count` steps: {lo, hi, ticks: [{v, text}]}. */
function linearTicks(lo, hi, count) {
  if (hi === lo) hi = lo + 1;
  const { step, places } = niceStep((hi - lo) / Math.max(1, count));
  const from = Math.floor(lo / step + 1e-9);
  const to = Math.ceil(hi / step - 1e-9);
  const ticks = [];
  for (let k = from; k <= to; k += 1) ticks.push({ v: k * step, text: tickText(k * step, places) });
  return { lo: from * step, hi: to * step, ticks };
}

/**
 * @param {object[]} resolvedList one Resolved per state (one in this build)
 * @param {{room: string, measure: object, style: object, plan: object[], layFor: Function}} ctx
 * @returns {object} a Laid (contracts/laid.schema.json), or {refuse: {code, at, hint}}
 */
export function lay(resolvedList, ctx) {
  const first = resolvedList[0];
  const fig = first.figure;
  const chart = fig.chart ?? {};
  const f = frame(first, ctx);
  const { style, measure } = f;
  const g = style.gap.label;
  const dot = style.min.dot;
  const axisWords = { font: "hand", size: style.sizes.axis };
  const labelWords = { font: "hand", size: style.sizes.label };
  const axisH = measure.text("", axisWords).h;
  const labelH = measure.text("", labelWords).h;
  const tick = style.chart.tick;
  const allParts = first.parts;
  const kidsOf = (key) => allParts.filter((p) => p.parent === key);
  const statesOf = (part) => resolvedList.map((r) => pointer(r.figure, part.path) ?? {});

  const seriesParts = allParts.filter((p) => p.kind === "series");
  const bandParts = allParts.filter((p) => p.kind === "band");
  const plotSeries = seriesParts.filter((p) => pointer(fig, p.path)?.kind !== "bars");
  const barSeries = seriesParts.filter((p) => pointer(fig, p.path)?.kind === "bars");
  const anyX = plotSeries.some((s) => kidsOf(s.key).some((p) => pointer(fig, p.path)?.x !== undefined));
  const kind = chart.x?.kind ?? (bandParts.length || anyX ? "number" : "index");
  const slotted = kind === "index" || kind === "category";
  const log = chart.y?.scale === "log";
  const roomWidth = FIGURE.limits.list.find((l) => l.id === "width")?.[ctx.room];
  const texts = {};

  // Where along x: a slot for an index or a category, a place for a number or a time.
  const readX = (text) => {
    if (kind === "time") return timeOf(text);
    const v = valueOf(text);
    return v.num;
  };
  const categories = [];
  if (kind === "category") {
    for (const s of plotSeries) {
      kidsOf(s.key).forEach((p, j) => {
        const label = pointer(fig, p.path)?.label;
        if (categories[j] === undefined) categories[j] = label ?? "";
      });
    }
  }
  const slotOf = (text) => {
    if (kind === "category") {
      const at = categories.indexOf(valueOf(text).text);
      if (at >= 0) return at;
    }
    return valueOf(text).num;
  };

  // Every place on x, from every state.
  const xs = [];
  const pointX = new Map();
  for (const s of plotSeries) {
    kidsOf(s.key).forEach((p, j) => {
      const xsOfStates = statesOf(p).map((pt) => (slotted || pt.x === undefined ? j : readX(valueOf(pt.x).text)));
      pointX.set(p.key, xsOfStates[0]);
      xsOfStates.forEach((x) => x !== null && xs.push(x));
    });
  }
  const spanEnds = new Map();
  for (const b of bandParts) {
    for (const sp of kidsOf(b.key)) {
      const ends = statesOf(sp).map((span) => [span.start, span.end].map((raw) => {
        const v = valueOf(raw);
        if (v.num === null && !v.text) return null;
        return slotted ? slotOf(raw) : kind === "time" ? timeOf(v.text) : v.num;
      }));
      spanEnds.set(sp.key, ends[0]);
      ends.flat().forEach((x) => x !== null && xs.push(x));
    }
  }

  // The y scale, over every value of every state.
  const H = style.chart.height;
  const values = [];
  for (const s of plotSeries) for (const p of kidsOf(s.key)) for (const pt of statesOf(p)) {
    const v = valueOf(pt.value).num;
    if (v !== null && (!log || v > 0)) values.push(v);
  }
  let yPos = () => H;
  // The value axis, as a mark reads it (marks.js stretchOf): y = H - (v - lo) / (hi - lo) * H, on log10 v when log.
  let valueAxis = null;
  let yTicks = [];
  if (plotSeries.length) {
    if (log) {
      const lo = values.length ? Math.floor(Math.log10(Math.min(...values))) : 0;
      let hi = values.length ? Math.ceil(Math.log10(Math.max(...values))) : 1;
      if (hi === lo) hi = lo + 1;
      const every = Math.max(1, Math.ceil((hi - lo) / Math.max(1, Math.floor(H / (axisH + style.gap.band)))));
      for (let k = lo; k <= hi; k += every) yTicks.push({ v: 10 ** k, text: powerText(k) });
      yPos = (v) => (v > 0 ? H - ((Math.log10(v) - lo) / (hi - lo)) * H : H);
      valueAxis = { H, lo, hi, log: true };
    } else {
      const lo = Math.min(0, ...values);
      const hi = Math.max(0, ...values);
      const t = linearTicks(lo, hi, Math.max(1, Math.floor(H / (axisH + style.gap.band))));
      yTicks = t.ticks;
      yPos = (v) => H - ((v - t.lo) / (t.hi - t.lo)) * H;
      valueAxis = { H, lo: t.lo, hi: t.hi };
    }
  }

  // The column left of the axis holds the y ticks and the bands' names. The plot is no wider
  // than the room leaves, where the room has a width.
  const leftW = tick + g + Math.max(0, ...yTicks.map((t) => measure.text(t.text, axisWords).w), ...bandParts.map((b) => measure.text(pointer(fig, b.path)?.label ?? "", labelWords).w));
  const cap = roomWidth ? Math.max(style.chart.height, roomWidth - 2 * style.markRoom - leftW) : Infinity;
  const columnSeries = plotSeries.filter((s) => pointer(fig, s.path)?.kind === "columns");
  const dotSeries = plotSeries.filter((s) => pointer(fig, s.path)?.kind !== "columns");
  let valueLabels = false;
  let colW = style.chart.column;
  // Series of dots stand side by side round each place, a dot apart, so two series' points at one
  // place, or close by, never cover each other. dotsW is the room they take together.
  const spread = (di) => (di - (dotSeries.length - 1) / 2) * (dot[0] + 1);
  const dotsW = dot[0] + Math.max(0, dotSeries.length - 1) * (dot[0] + 1);

  // The x scale.
  let xPos;
  let xTicks = [];
  let W;
  // The x scale as a line, v at scale[0] + scale[1] × v, for the marks that name a stretch of the axis.
  let scale = null;
  if (slotted) {
    const slots = Math.max(1, ...plotSeries.map((s) => kidsOf(s.key).length), ...xs.map((x) => Math.floor(x) + 1));
    const tickNames = [];
    for (let j = 0; j < slots; j += 1) tickNames.push(kind === "category" ? categories[j] ?? "" : String(j));
    const valueWidths = columnSeries.length === 1
      ? kidsOf(columnSeries[0].key).flatMap((p) => statesOf(p).map((pt) => measure.text(pt.shown ?? valueOf(pt.value).text, axisWords).w))
      : [];
    let slotW = Math.max(
      style.chart.column * Math.max(1, columnSeries.length) + g,
      ...tickNames.map((t) => measure.text(t, axisWords).w + g),
      ...valueWidths.map((w) => w + g),
      (dot[0] + 1) * Math.max(1, dotSeries.length) + g,
    );
    // Too many slots for the room, counting the slot kept just outside each end: narrower slots,
    // down to a dot, or a column a dot wide.
    if ((slots + 2) * slotW > cap) {
      const least = Math.max(dot[0] * Math.max(1, columnSeries.length), (dot[0] + 1) * Math.max(1, dotSeries.length)) + g / 2;
      slotW = Math.max(least, cap / (slots + 2));
    }
    colW = Math.min(style.chart.column, (slotW - g / 2) / Math.max(1, columnSeries.length));
    valueLabels = columnSeries.length === 1 && valueWidths.every((w) => w + g <= slotW);
    W = slots * slotW;
    xPos = (x) => (x + 0.5) * slotW;
    scale = [0.5 * slotW, slotW];
    xTicks = tickNames.map((text, j) => ({ v: j, text }));
    xPos.slot = slotW;
  } else {
    const finite = xs.filter((x) => x !== null);
    let lo = finite.length ? Math.min(...finite) : 0;
    let hi = finite.length ? Math.max(...finite) : 1;
    if (hi === lo) {
      lo -= 1;
      hi += 1;
    }
    // Each named span is wide enough for its name, measured to the axis's start for a span with
    // no start, and no two places are closer than the dots standing at them need.
    let k = 0;
    for (const b of bandParts) {
      for (const sp of kidsOf(b.key)) {
        const [s, e] = spanEnds.get(sp.key);
        const label = pointer(fig, sp.path)?.label;
        const from = s === null ? lo : s;
        if (label && e !== null && e > from) k = Math.max(k, (measure.text(label, labelWords).w + 2 * g) / (e - from));
      }
    }
    const sorted = [...new Set(finite)].sort((a, b) => a - b);
    for (let i = 1; i < sorted.length; i += 1) k = Math.max(k, (dotsW + 2 * g) / (sorted[i] - sorted[i - 1]));
    let ticks;
    if (kind === "time") {
      ticks = sorted.map((v) => ({ v, text: null }));
    } else {
      const count = Math.max(2, Math.floor(Math.max(style.chart.height, k * (hi - lo)) / (measure.text(tickText(hi, 0), axisWords).w + 4 * g)));
      const t = linearTicks(lo, hi, count);
      [lo, hi, ticks] = [t.lo, t.hi, t.ticks];
    }
    W = Math.min(Math.max(style.chart.height, k * (hi - lo)), cap);
    const pad = dotsW / 2 + g;
    xPos = (x) => pad + ((x - lo) / (hi - lo)) * (W - 2 * pad);
    scale = [pad - (lo * (W - 2 * pad)) / (hi - lo), (W - 2 * pad) / (hi - lo)];
    if (kind === "time") {
      // A time's tick says the time as written, once for each place, thinned so no two meet.
      const written = new Map();
      const note = (raw) => {
        const v = valueOf(raw);
        const t = timeOf(v.text);
        if (t !== null && !written.has(t)) written.set(t, v.text);
      };
      for (const s of plotSeries) for (const p of kidsOf(s.key)) note(pointer(fig, p.path)?.x);
      for (const b of bandParts) for (const sp of kidsOf(b.key)) [pointer(fig, sp.path)?.start, pointer(fig, sp.path)?.end].forEach(note);
      let right = -Infinity;
      xTicks = [];
      for (const { v } of ticks) {
        const text = written.get(v) ?? "";
        const w = measure.text(text, axisWords).w;
        const at = xPos(v);
        if (at - w / 2 >= right + g) {
          xTicks.push({ v, text });
          right = at + w / 2;
        }
      }
    } else {
      // Thin number ticks the same way, keeping the first.
      let right = -Infinity;
      xTicks = [];
      for (const t of ticks) {
        const w = measure.text(t.text, axisWords).w;
        if (xPos(t.v) - w / 2 >= right + g) {
          xTicks.push(t);
          right = xPos(t.v) + w / 2;
        }
      }
    }
  }

  // Who draws the axis: the series or band shown first.
  const owner = [...plotSeries, ...bandParts, ...barSeries].sort((a, b) => a.group - b.group || a.order - b.order)[0]?.key
    ?? allParts.find((p) => p.kind === "title")?.key;

  // Dots at the lowest value keep clear of the x axis.
  const yPad = dotSeries.length ? dot[1] / 2 + g / 2 : 0;
  const headroom = valueLabels ? axisH + g : 0;
  // A negative column's value sits under it; when that would reach the axis, it goes under the
  // ticks instead, and the tick names move down a row to make room.
  const floor = H + yPad;
  let under = false;
  const placed = new Map();
  const addBox = (key, box) => placed.set(key, [...(placed.get(key) ?? []), box]);

  // The plot.
  if (plotSeries.length) {
    const base = log ? H : yPos(Math.max(0, Math.min(...yTicks.map((t) => t.v))));
    columnSeries.forEach((s, ci) => {
      const series = pointer(fig, s.path) ?? {};
      kidsOf(s.key).forEach((p) => {
        const pt = pointer(fig, p.path) ?? {};
        const v = valueOf(pt.value);
        const cx = xPos(pointX.get(p.key));
        const x = cx - (colW * columnSeries.length) / 2 + ci * colW;
        if (p.absent || v.num === null) {
          f.place(p.key, { box: [x, base, colW, 0] });
          return;
        }
        const top = Math.min(yPos(v.num), base);
        const h = Math.abs(yPos(v.num) - base) + (base === H && v.num >= 0 ? yPad : 0);
        const tone = pt.tone ?? series.tone;
        f.box(p.key, { x, y: top, w: colW, h, fill: tone ?? "accent", stroke: tone ?? "ink" });
        addBox(s.key, [x, top, colW, h]);
        if (valueLabels) {
          const widths = statesOf(p).map((st) => measure.text((st.shown ?? valueOf(st.value).text), axisWords).w);
          const w = Math.max(...widths);
          let y = v.num >= 0 ? top - axisH - g / 2 : top + h + g / 2;
          if (v.num < 0 && y + axisH + g / 2 > floor) {
            y = floor + tick + g / 2;
            under = true;
          }
          const i = f.text(p.key, { x: cx - w / 2, y, w, h: axisH, text: pt.shown ?? v.text, ...axisWords, align: "center" });
          if (resolvedList.length > 1) texts[i] = statesOf(p).map((st) => (st.shown ?? valueOf(st.value).text));
        }
      });
    });
    dotSeries.forEach((s, di) => {
      const series = pointer(fig, s.path) ?? {};
      const shift = spread(di);
      let last = null;
      kidsOf(s.key).forEach((p) => {
        const pt = pointer(fig, p.path) ?? {};
        const v = valueOf(pt.value);
        const x = pointX.get(p.key);
        const cx = (x === null ? 0 : xPos(x)) + shift;
        if (p.absent || v.num === null || x === null || (log && v.num <= 0)) {
          f.place(p.key, { box: [cx - dot[0] / 2, H - dot[1] / 2, dot[0], dot[1]] });
          return;
        }
        const cy = yPos(v.num);
        const tone = pt.tone ?? series.tone;
        if (series.kind === "line" && last) {
          // From the edge of one dot's square to the next's, so the line meets no dot.
          const [dx, dy] = [cx - last[0], cy - last[1]];
          const out = (dot[0] / 2) / Math.max(Math.abs(dx), Math.abs(dy));
          if (out < 0.5) f.line(p.key, { pts: [[last[0] + dx * out, last[1] + dy * out], [cx - dx * out, cy - dy * out]], stroke: series.tone ?? "ink" });
        }
        f.box(p.key, { x: cx - dot[0] / 2, y: cy - dot[1] / 2, w: dot[0], h: dot[1], shape: "ellipse", fill: tone ?? "ink", stroke: tone ?? "ink", solid: true });
        addBox(s.key, [cx - dot[0] / 2, cy - dot[1] / 2, dot[0], dot[1]]);
        last = [cx, cy];
      });
    });

    // Axes, ticks and names, drawn by the owner.
    f.line(owner, { pts: [[0, 0], [0, H + yPad]], stroke: "muted" });
    f.line(owner, { pts: [[0, H + yPad], [W, H + yPad]], stroke: "muted" });
    for (const t of yTicks) {
      const y = yPos(t.v);
      f.line(owner, { pts: [[-tick, y], [0, y]], stroke: "muted" });
      const w = measure.text(t.text, axisWords).w;
      f.text(owner, { x: -tick - g - w, y: y - axisH / 2, w, h: axisH, text: t.text, ...axisWords, align: "end", color: "muted" });
    }
    if (chart.y?.label) {
      const w = measure.text(chart.y.label, labelWords).w;
      f.text(owner, { x: 0, y: -headroom - labelH - g, w, h: labelH, text: chart.y.label, ...labelWords, color: "muted" });
    }
  }

  // The x axis's ticks and name, under the plot, or under the bands when there is no plot.
  const drawXAxis = (y0) => {
    if (!plotSeries.length) f.line(owner, { pts: [[0, y0], [W, y0]], stroke: "muted" });
    const namesAt = y0 + tick + g / 2 + (under ? axisH + g / 2 : 0);
    for (const t of xTicks) {
      const x = xPos(t.v);
      f.line(owner, { pts: [[x, y0], [x, y0 + tick]], stroke: "muted" });
    }
    if (slotted) {
      // Each tick's name goes with the first point at that place; a name that would meet the one
      // before it is left out.
      let right = -Infinity;
      xTicks.forEach((t, j) => {
        const who = plotSeries.map((s) => kidsOf(s.key)[j]).find(Boolean)?.key ?? owner;
        const w = measure.text(t.text, axisWords).w;
        if (!t.text || xPos(t.v) - w / 2 < right + g) return;
        f.text(who, { x: xPos(t.v) - w / 2, y: namesAt, w, h: axisH, text: t.text, ...axisWords, align: "center", color: "muted" });
        right = xPos(t.v) + w / 2;
      });
    } else {
      for (const t of xTicks) {
        const w = measure.text(t.text, axisWords).w;
        if (t.text) f.text(owner, { x: xPos(t.v) - w / 2, y: namesAt, w, h: axisH, text: t.text, ...axisWords, align: "center", color: "muted" });
      }
    }
    let bottom = (xTicks.some((t) => t.text) ? namesAt + axisH : y0 + tick + g / 2 + (under ? axisH + g / 2 : 0));
    if (chart.x?.label) {
      const w = measure.text(chart.x.label, labelWords).w;
      f.text(owner, { x: W / 2 - w / 2, y: bottom + g, w, h: labelH, text: chart.x.label, ...labelWords, align: "center", color: "muted" });
      bottom += g + labelH;
    }
    return bottom;
  };

  let y = plotSeries.length ? drawXAxis(H + yPad) + style.gap.band : 0;
  // How far down the axis reaches: the plot, and every band under it.
  let reachDown = plotSeries.length ? [0, H + yPad] : null;

  // The bands: spans on rows, a span on the first row where it meets no other.
  if (bandParts.length) {
    const r = dot[0] / 2;
    const anyLabel = bandParts.some((b) => kidsOf(b.key).some((sp) => pointer(fig, sp.path)?.label));
    const rowH = (anyLabel ? labelH + g / 2 : 0) + dot[1] + g;
    for (const b of bandParts) {
      const band = pointer(fig, b.path) ?? {};
      const spans = kidsOf(b.key);
      // Each row keeps how far right it reaches, where its last span ends, and how far right its
      // words reach. A span sits on the first row it fits after; in a band whose ends are half or
      // open, a span that starts where the row's last one ended doesn't meet it (they share no
      // point), so it goes on that row too when its words keep clear: parts laid end to end read
      // as one line (figure.json chart.bands).
      const rows = [];
      const touching = (band.ends ?? "closed") !== "closed";
      const placedSpans = spans.map((sp) => {
        const span = pointer(fig, sp.path) ?? {};
        const [s, e] = spanEnds.get(sp.key) ?? [null, null];
        const x0 = s === null ? 0 : xPos(s);
        const x1 = e === null ? W : xPos(e);
        const label = span.label ?? "";
        const lw = label ? measure.text(label, labelWords).w : 0;
        // The words are centred on the span, but never start before the axis, where the band's
        // name stands, and never run past its end when they fit.
        const mid = Math.max(lw / 2, Math.min((x0 + x1) / 2, Math.max(lw / 2, W - lw / 2)));
        const lo = Math.min(x0 - r, mid - lw / 2);
        const hi = Math.max(x1 + r, mid + lw / 2);
        const wordsLo = label ? mid - lw / 2 : Infinity;
        let row = rows.findIndex((it) => it.right + g <= lo
          || (touching && s !== null && s === it.lastEnd && it.words + g <= wordsLo));
        if (row < 0) row = rows.push({ right: -Infinity, lastEnd: null, words: -Infinity }) - 1;
        rows[row] = { right: hi, lastEnd: e, words: label ? mid + lw / 2 : rows[row].words };
        return { sp, span, s, e, x0, x1, label, lw, mid, row };
      });
      // Where a span starts on its row at the value the one before it ended, that point is the later
      // span's (a half or open end doesn't hold it), so only the later span draws a dot there.
      const joined = new Set(placedSpans.filter((it, i) => it.e !== null
        && placedSpans.some((o, j) => j > i && o.row === it.row && o.s === it.e)).map((it) => it.sp.key));
      const top = y;
      const height = Math.max(1, rows.length) * rowH;
      for (const it of placedSpans) {
        const { sp, span, s, e, x0, x1, label, lw, mid, row } = it;
        if (sp.absent) {
          f.place(sp.key, { box: [x0, top + row * rowH, Math.max(0, x1 - x0), rowH] });
          continue;
        }
        const ly = top + row * rowH + (anyLabel ? labelH + g / 2 : 0) + dot[1] / 2;
        const tone = span.tone ?? band.tone ?? "ink";
        const ends = band.ends ?? "closed";
        const held = [ends !== "open", ends === "closed"];
        if (s !== null && e !== null && s === e) {
          f.box(sp.key, { x: x0 - r, y: ly - r, w: dot[0], h: dot[1], shape: "ellipse", stroke: tone, ...(held[0] ? { fill: tone, solid: true } : {}) });
        } else {
          const a = s === null ? x0 : x0 + r;
          const z = e === null ? x1 : x1 - r;
          if (z > a) f.line(sp.key, { pts: [[a, ly], [z, ly]], stroke: tone, start: s === null ? "arrow" : null, end: e === null ? "arrow" : null });
          if (s !== null) f.box(sp.key, { x: x0 - r, y: ly - r, w: dot[0], h: dot[1], shape: "ellipse", stroke: tone, ...(held[0] ? { fill: tone, solid: true } : {}) });
          if (e !== null && !joined.has(sp.key)) f.box(sp.key, { x: x1 - r, y: ly - r, w: dot[0], h: dot[1], shape: "ellipse", stroke: tone, ...(held[1] ? { fill: tone, solid: true } : {}) });
        }
        if (label) f.text(sp.key, { x: mid - lw / 2, y: ly - r - g / 2 - labelH, w: lw, h: labelH, text: label, ...labelWords, align: "center", color: tone === "ink" ? "ink" : tone });
      }
      if (band.label && !b.absent) {
        const w = measure.text(band.label, labelWords).w;
        const ly = top + (anyLabel ? labelH + g / 2 : 0) + dot[1] / 2;
        f.text(b.key, { x: -tick - g - w, y: ly - labelH / 2, w, h: labelH, text: band.label, ...labelWords, align: "end", color: band.tone ?? "ink" });
      }
      f.place(b.key, { box: [0, top, W, height] });
      reachDown = [reachDown ? reachDown[0] : top, top + height];
      y = top + height + style.gap.band;
    }
    if (!plotSeries.length) y = drawXAxis(y - style.gap.band + g) + style.gap.band;
  }

  // The bars, under everything: a name, a bar, its value.
  if (barSeries.length) {
    const rows = barSeries.flatMap((s) => kidsOf(s.key).map((p, j) => ({ s, p, j })));
    const nameOf = ({ p, j }) => pointer(fig, p.path)?.label ?? String(j);
    const nameW = Math.max(0, ...rows.map((row) => measure.text(nameOf(row), labelWords).w));
    const vals = rows.flatMap(({ p }) => statesOf(p).map((pt) => valueOf(pt.value).num)).filter((v) => v !== null);
    const lo = Math.min(0, ...vals);
    const hi = Math.max(0, ...vals, lo + 1e-12);
    const L = H;
    const x0 = nameW + g;
    const xv = (v) => x0 + ((v - lo) / (hi - lo)) * L;
    const rowH = Math.max(style.chart.bar, labelH, axisH) + g;
    for (const s of barSeries) {
      const series = pointer(fig, s.path) ?? {};
      if (series.label && !s.absent) {
        const w = measure.text(series.label, labelWords).w;
        f.text(s.key, { x: 0, y, w, h: labelH, text: series.label, ...labelWords, color: series.tone ?? "ink" });
        y += labelH + g;
      }
      const start = y;
      kidsOf(s.key).forEach((p, j) => {
        const pt = pointer(fig, p.path) ?? {};
        const v = valueOf(pt.value);
        const cy = y + rowH / 2;
        if (p.absent) {
          f.place(p.key, { box: [0, y, x0 + L, rowH] });
          y += rowH;
          return;
        }
        const name = nameOf({ p, j });
        const nw = measure.text(name, labelWords).w;
        f.text(p.key, { x: nameW - nw, y: cy - labelH / 2, w: nw, h: labelH, text: name, ...labelWords, align: "end" });
        if (v.num !== null) {
          const a = xv(Math.min(0, v.num));
          const z = xv(Math.max(0, v.num));
          const tone = pt.tone ?? series.tone;
          f.box(p.key, { x: a, y: cy - style.chart.bar / 2, w: z - a, h: style.chart.bar, fill: tone ?? "accent", stroke: tone ?? "ink" });
          const widths = statesOf(p).map((st) => measure.text((st.shown ?? valueOf(st.value).text), axisWords).w);
          const w = Math.max(...widths);
          const i = f.text(p.key, { x: z + g, y: cy - axisH / 2, w, h: axisH, text: pt.shown ?? v.text, ...axisWords });
          if (resolvedList.length > 1) texts[i] = statesOf(p).map((st) => (st.shown ?? valueOf(st.value).text));
        } else {
          f.place(p.key, { box: [0, y, x0, rowH] });
        }
        y += rowH;
      });
      if (!(series.label && !s.absent)) f.place(s.key, { box: [0, start, x0 + L, Math.max(0, y - start)] });
      y += style.gap.band;
    }
  }

  // A legend when two series or more have names.
  const named = plotSeries.length > 1 ? plotSeries.filter((s) => pointer(fig, s.path)?.label) : [];
  if (named.length) {
    const top = (f.bounds()?.[1] ?? 0) - labelH - g;
    const swatch = style.chart.column / 2;
    let x = 0;
    for (const s of named) {
      const series = pointer(fig, s.path);
      const tone = series.tone ?? "ink";
      if (series.kind === "columns") f.box(s.key, { x, y: top + (labelH - swatch) / 2, w: swatch, h: swatch, fill: tone === "ink" ? "accent" : tone, stroke: tone });
      else if (series.kind === "line") f.line(s.key, { pts: [[x, top + labelH / 2], [x + swatch, top + labelH / 2]], stroke: tone });
      else f.box(s.key, { x: x + (swatch - dot[0]) / 2, y: top + (labelH - dot[1]) / 2, w: dot[0], h: dot[1], shape: "ellipse", fill: tone, stroke: tone, solid: true });
      const w = measure.text(series.label, labelWords).w;
      f.text(s.key, { x: x + swatch + g, y: top, w, h: labelH, text: series.label, ...labelWords });
      x += swatch + g + w + style.gap.item;
    }
  }

  // A series' box is its points'. A series along slots keeps a slot just outside each end (R7).
  for (const s of plotSeries) {
    const own = placed.get(s.key);
    const box = own?.length
      ? own.reduce((a, b) => {
          const x = Math.min(a[0], b[0]);
          const top = Math.min(a[1], b[1]);
          return [x, top, Math.max(a[0] + a[2], b[0] + b[2]) - x, Math.max(a[1] + a[3], b[1] + b[3]) - top];
        })
      : [0, 0, W, H];
    const n = kidsOf(s.key).length;
    const outside = slotted ? { before: [xPos(-1) - xPos.slot / 2, 0, xPos.slot, H], after: [xPos(n) - xPos.slot / 2, 0, xPos.slot, H] } : undefined;
    f.place(s.key, { box, ...(outside ? { outside } : {}) });
  }

  drawTitle(f, first);
  const axes = scale && reachDown ? [{ figure: fig.id, kind, scale, slot: slotted ? scale[1] : 0, reach: [0, W], span: reachDown, ...(kind === "category" ? { names: Array.from(categories, (c) => String(c ?? "")) } : {}) }] : [];
  // The value axis rides along off the contract (laid fixtures hold none), for a mark's y stretch (marks.js levelOf).
  if (axes[0] && valueAxis) Object.defineProperty(axes[0], "values", { value: valueAxis, enumerable: false });
  return f.finish({ plan: ctx.plan, axes, ...(resolvedList.length > 1 && Object.keys(texts).length ? { texts } : {}) });
}
