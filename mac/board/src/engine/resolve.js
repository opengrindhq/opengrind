// A figure as if its writer had written every part by hand (package P3): the Resolved of plan
// section 3.5 and src/engine/contracts/resolved.schema.json.
//
// Every placeholder is filled from the state, every from is written out as parts, a default style and
// direction are written, the data block goes, and the parts are listed flat in written order with the
// names an address may call them, the group each is shown in and what each hangs on.

import { addressed, at, ID } from "./address.js";
import { bound, build, byValue, compares, untyped } from "./builder.js";
import { derived } from "./derive.js";
import { client, figure as RULES, figureSchema } from "./formats.js";
import { overLimit } from "./limits.js";
import { builderProblem, contextOf } from "./shapes.js";
import { idFor, KINDS } from "./marks.js";
import { jobsOf } from "./layout/look.js";
import { statesOf } from "./state.js";
import { CALL_IDS, NONE, RUN_IDS, caught, fill, isPlaceholder, namesEstimate, readsRun, refsIn, refuse, shown, soleRef, textOf, valueOf } from "./values.js";

const FORMAT = client.figure;
const FORMS = new Set(client.forms);
const FIRST = "first";

/** The style each network style runs in when none is written (figure.json layout.direction). */
const DIRECTION = { system: "down", flow: "down", states: "across", classes: "across" };

/** Whether a figure needs a run: data.run, a run. or was. placeholder, an @name in a mark's at or to, keep, when or fill (R3). */
export function needsRun(figure) {
  if (figure?.data?.run) return true;
  const walk = (node, key) => {
    if (typeof node === "string") return refsIn(node).some(readsRun) || ((key === "at" || key === "to") && /@[A-Za-z_]/.test(node));
    if (Array.isArray(node)) return node.some((item) => walk(item, key));
    if (node && typeof node === "object") {
      return Object.entries(node).some(([k, v]) => k === "keep" || k === "when" || k === "fill" || walk(v, k));
    }
    return false;
  };
  return walk(figure, null);
}

/** A path into a figure with a field added: "" and "figures[0]." take the field as it is. */
const joined = (where, field) => (where === "" || where.endsWith(".") ? `${where}${field}` : `${where}.${field}`);

/** A JSON pointer piece. */
const piece = (s) => String(s).replace(/~/g, "~0").replace(/\//g, "~1");

/** The resolution of one figure. */
class Resolution {
  constructor(session, state, data) {
    this.session = session;
    this.state = state;
    this.data = data ?? {};
    this.context = contextOf(session);
    this.apart = new Map();
    this.arrows = [];
    this.parts = [];
    this.groups = [];
  }

  ctx(where, extra = {}) {
    return { state: this.state, apart: this.apart, where, ...extra };
  }

  /**
   * A text with its placeholders filled. Left empty, it is taken out where the schema lets it go, kept empty where it may
   * be (keep), and one space where the schema needs a text (needed): the reference's tidy.
   */
  text(obj, field, where, { keep = false, needed = false } = {}) {
    if (typeof obj[field] !== "string") return;
    const filled = fill(obj[field], this.ctx(joined(where, field))).text;
    if (filled === "" && needed) obj[field] = " ";
    else if (filled === "" && !keep) delete obj[field];
    else obj[field] = filled;
  }

  /** A list of texts where one placeholder holding a list stands for its items (grid columns and rows). */
  texts(list, where) {
    if (!Array.isArray(list)) return list;
    const out = [];
    list.forEach((item, i) => {
      if (typeof item !== "string") return void out.push(item);
      const sole = soleRef(item);
      if (sole !== null) {
        const value = valueOf(sole, this.ctx(`${where}[${i}]`));
        if (Array.isArray(value)) return void out.push(...value.map(shown));
        return void out.push(textOf(sole, value, this.state));
      }
      out.push(fill(item, this.ctx(`${where}[${i}]`)).text);
    });
    return out;
  }

  /** A value the schema wants as one placeholder: filled and written back as one. A literal stays. */
  bound(obj, field, where) {
    const sole = soleRef(obj[field]);
    if (sole === null || !isPlaceholder(sole)) return;
    obj[field] = bound(valueOf(sole, this.ctx(joined(where, field))), namesEstimate(sole), Boolean(this.state?.grouped));
    // A point's value that is an estimate with a text on the page is labelled with that text, unit and all (figure.json).
    const texts = this.state?.estimateTexts ?? {};
    if (field === "value" && obj[field] !== "{{ }}" && namesEstimate(sole) && typeof texts[sole] === "string") obj.shown = texts[sole];
  }

  /**
   * A from written out in its holder. base is the JSON pointer of the list its parts go in: the arrows its arrow links
   * draw are kept by the paths of their two parts, to become arrow marks.
   */
  made(kind, holder, where, extra = {}, base = null) {
    const spec = holder.from;
    delete holder.from;
    // The reference checks every from against its value's type before it builds (figure_format.builder_problems).
    const problem = builderProblem(spec, `${where}.from`, this.data, this.context);
    if (problem) refuse(...problem);
    const built = build(kind, spec, { ...this.ctx(`${where}.from`), ...extra }, `${where}.from`);
    if (base !== null) for (const [a, b, words] of built.arrows ?? []) this.arrows.push([`${base}/${a}`, `${base}/${b}`, words]);
    return built;
  }
}

/** The common texts of a figure, a part of a scene included. */
function common(r, fig, where) {
  for (const field of ["title", "caption", "alt", "use"]) r.text(fig, field, where);
}

/** A form's body, filled and written out. */
function body(r, fig, where, session, pointer = "") {
  const form = fig.form;
  if (!FORMS.has(form)) refuse("newer-format", `${where}form`, `this board does not draw ${form}`);
  const b = fig[form];
  const at = `${where}${form}`;
  if (!b || typeof b !== "object") refuse("bad-body", at, `a ${form} needs its body`);
  const made = {};
  switch (form) {
    case "row": {
      b.style ??= "cells";
      b.strips.forEach((strip, i) => {
        const w = `${at}.strips[${i}]`;
        r.text(strip, "label", w);
        r.text(strip, "then", w);
        if (strip.from) {
          const built = r.made("strip", strip, w, {}, `${pointer}/row/strips/${i}/cells`);
          strip.cells = built.cells;
          if (built.back) b.back = true;
          made[`/strips/${i}/cells`] = built.made;
        } else (strip.cells ?? []).forEach((cell, j) => {
          r.text(cell, "text", `${w}.cells[${j}]`, { keep: true });
          r.text(cell, "sub", `${w}.cells[${j}]`);
        });
      });
      break;
    }
    case "grid": {
      let cellTones = null;
      let toned = false;
      if (b.from) {
        const built = r.made("grid", b, at);
        if (built.clash !== undefined) refuse("newer-format", `${at}.tones`, `this board tints a grid's cells only by their own text, and two cells reading ${JSON.stringify(built.clash)} take different tones`);
        b.cells = built.cells;
        if (!b.columns && built.columns) b.columns = built.columns;
        made["/cells"] = built.made;
        // A grid made by from holds its tones as the texts that take them (the reference's build_grid).
        const tones = [...(b.tones ?? []), ...built.tones.filter((t) => !(b.tones ?? []).some((w) => !w.by && w.is === t.is))];
        if (tones.length) b.tones = tones;
        toned = true;
      } else {
        b.cells = (b.cells ?? []).map((row, i) => row.map((cell, j) => (typeof cell === "string" ? fill(cell, r.ctx(`${at}.cells[${i}][${j}]`)).text : cell)));
      }
      if (b.columns) b.columns = r.texts(b.columns, `${at}.columns`);
      if (b.rows) b.rows = r.texts(b.rows, `${at}.rows`);
      r.text(b, "lead", at, { keep: true });
      b.style ??= b.columns ? "table" : "matrix";
      if (!toned && (b.tones || cellTones?.some((row) => row.some(Boolean)))) {
        cellTones ??= b.cells.map((row) => row.map((text) => byValue(b.tones, text ?? "", r.ctx(at), null, `${at}.tones`, untyped(text ?? ""))));
        b.tones = textTones(b.cells, cellTones, `${at}.tones`);
        if (!b.tones) delete b.tones;
      }
      break;
    }
    case "chart": {
      if (b.x) r.text(b.x, "label", `${at}.x`);
      // A y with no scale is linear; the reference writes none, and the layout reads none as linear.
      if (b.y) r.text(b.y, "label", `${at}.y`);
      if (b.x) b.x.kind ??= "index";
      (b.series ?? []).forEach((series, i) => {
        const w = `${at}.series[${i}]`;
        r.text(series, "label", w);
        if (series.from) {
          const built = r.made("series", series, w);
          series.points = built.points;
          made[`/series/${i}/points`] = built.made;
        } else (series.points ?? []).forEach((point, j) => {
          r.text(point, "label", `${w}.points[${j}]`);
          r.bound(point, "x", `${w}.points[${j}]`);
          r.bound(point, "value", `${w}.points[${j}]`);
        });
      });
      (b.bands ?? []).forEach((band, i) => {
        const w = `${at}.bands[${i}]`;
        r.text(band, "label", w);
        if (band.from) {
          const built = r.made("band", band, w);
          band.spans = built.spans;
          made[`/bands/${i}/spans`] = built.made;
        } else (band.spans ?? []).forEach((span, j) => {
          r.text(span, "label", `${w}.spans[${j}]`);
          r.bound(span, "start", `${w}.spans[${j}]`);
          r.bound(span, "end", `${w}.spans[${j}]`);
        });
      });
      break;
    }
    case "tree": {
      b.direction ??= "down";
      if (b.from) {
        b.style ??= "general";
        const built = r.made("tree", b, at, { treeStyle: b.style }, `${pointer}/tree/nodes`);
        b.nodes = built.nodes;
        made["/nodes"] = built.made;
      } else {
        b.style ??= (b.nodes ?? []).some((n) => n.side) ? "binary" : "general";
        (b.nodes ?? []).forEach((node, i) => {
          for (const field of ["label", "value", "edge"]) r.text(node, field, `${at}.nodes[${i}]`, { keep: field === "label" });
        });
      }
      break;
    }
    case "network": {
      b.style ??= "free";
      b.directed ??= b.style !== "free"; // written, as every default is: lines have arrows but in free
      if (DIRECTION[b.style]) b.direction ??= DIRECTION[b.style];
      if (b.from) {
        const built = r.made("network", b, at, { directed: b.directed === true });
        b.nodes = built.nodes;
        b.edges = built.edges;
        made["/nodes"] = built.made;
      } else {
        (b.nodes ?? []).forEach((node, i) => {
          const w = `${at}.nodes[${i}]`;
          for (const field of ["label", "value", "hover", "note"]) r.text(node, field, w);
          if (node.of) taken(node, node.of, session);
          (node.compartments ?? []).forEach((comp, c) => {
            const cw = `${w}.compartments[${c}]`;
            if (comp.columns) comp.columns = r.texts(comp.columns, `${cw}.columns`);
            comp.lines.forEach((line, l) => {
              for (const field of ["text", "sub", "ref", "note"]) r.text(line, field, `${cw}.lines[${l}]`, { needed: field === "text" });
              if (line.cells) line.cells = line.cells.map((cell, k) => fill(cell, r.ctx(`${cw}.lines[${l}].cells[${k}]`)).text);
            });
          });
        });
        (b.edges ?? []).forEach((edge, i) => {
          r.text(edge, "label", `${at}.edges[${i}]`);
          r.text(edge, "many", `${at}.edges[${i}]`);
        });
      }
      (b.groups ?? []).forEach((group, i) => r.text(group, "label", `${at}.groups[${i}]`, { needed: true }));
      break;
    }
    case "sequence": {
      b.actors.forEach((actor, i) => {
        r.text(actor, "label", `${at}.actors[${i}]`);
        if (actor.of) taken(actor, actor.of, session);
        jobOf(actor, session);
      });
      (b.frames ?? []).forEach((frame, i) => r.text(frame, "label", `${at}.frames[${i}]`, { needed: true }));
      b.messages.forEach((message, i) => {
        r.text(message, "label", `${at}.messages[${i}]`, { needed: true });
        r.text(message, "detail", `${at}.messages[${i}]`);
      });
      break;
    }
    case "picture": {
      if (b.file) refuse("newer-format", `${at}.file`, "the board can't show a stored picture file");
      (b.items ?? []).forEach((item, i) => r.text(item, "label", `${at}.items[${i}]`));
      (b.sketch?.parts ?? []).forEach((part, i) => {
        r.text(part, "name", `${at}.sketch.parts[${i}]`);
        // A text shape's words are a text like any other (placeholders.form): "text x y size words".
        if (Array.isArray(part.shapes))
          part.shapes = part.shapes.map((shape, j) => {
            const m = typeof shape === "string" ? /^(\s*text(?:\s+\S+){3}\s+)(.*)$/.exec(shape) : null;
            if (!m || !m[2].includes("{{")) return shape;
            return m[1] + fill(m[2], r.ctx(`${at}.sketch.parts[${i}].shapes[${j}]`)).text;
          });
      });
      break;
    }
    case "card": {
      if (b.from) {
        const built = r.made("card", b, at);
        // A value of a hidden type gives one line, its class's name.
        if (built.lines) b.lines = built.lines;
        else {
          b.items = built.items;
          made["/items"] = built.made;
        }
      }
      (b.lines ?? []).forEach((line, i) => r.text(line, "text", `${at}.lines[${i}]`, { needed: true }));
      (b.items ?? []).forEach((item, i) => {
        r.text(item, "key", `${at}.items[${i}]`, { needed: true });
        r.text(item, "value", `${at}.items[${i}]`, { needed: true });
      });
      break;
    }
    default:
      break;
  }
  return made;
}

/**
 * A grid's tones as the format writes them on a resolved grid: one tone word for each cell text. A grid
 * cell holds only its text, so the tones computed cell by cell must be a function of the text. Where two
 * cells with one text take different tones (a row's tone, or a comparison with another place of the row),
 * the format has no way to say it, and the grid is refused rather than tinted wrongly.
 */
function textTones(cells, cellTones, where) {
  const byText = new Map();
  cells.forEach((row, i) => row.forEach((text, j) => {
    if (text === null) return;
    const tone = cellTones[i]?.[j] ?? null;
    if (!byText.has(text)) byText.set(text, tone);
    else if (byText.get(text) !== tone) refuse("newer-format", where, `this board tints a grid's cells only by their own text, and two cells reading ${JSON.stringify(text)} take different tones`);
  }));
  const toned = [...byText].filter(([, tone]) => tone).map(([is, tone]) => ({ is, tone }));
  const most = figureSchema.$defs.tones.maxItems;
  if (toned.length > most) refuse("too-many", where, `a grid's tones list at most ${most} texts`, { have: toned.length, limit: most });
  return toned.length ? toned : null;
}

/** The state a figure ends in: its given values with those its groups change (reveal.given). Another figure calls its parts what it ends up calling them. */
function lastState(figure, session) {
  const [base] = statesOf(figure, session);
  const changed = Object.assign({}, ...(figure.reveal ?? []).map((g) => g.given ?? {}));
  const data = { ...(figure.data ?? {}), given: { ...(figure.data?.given ?? {}), ...changed } };
  return { ...base, given: { ...data.given, ...derived(data) } };
}

/** An actor or a node with of takes the label and kind of that node of another figure of the question. */
function taken(node, of, session) {
  // of names another figure of the question; the node of the same id there lends its label and kind (identity.of).
  const other = (session?.figures ?? []).find((f) => f && f.id === of);
  const found = other?.network?.nodes?.find((n) => n.id === node.id);
  if (!found) return;
  if (node.label === undefined && found.label !== undefined) node.label = fill(found.label, { state: lastState(other, session) }).text;
  if (node.kind === undefined && found.kind !== undefined) node.kind = found.kind;
}

/**
 * An actor that is a class of the question (through of, or by the same label as a class in a classes figure) takes
 * that class's job (layout/look.js jobsOf) as its kind, so it wears the class's fill. A kind of its own stays.
 */
function jobOf(actor, session) {
  if (actor.kind !== undefined && actor.kind !== "interface" && actor.kind !== "abstract") return;
  for (const f of session?.figures ?? []) {
    if (f?.network?.style !== "classes") continue;
    const node = f.network.nodes?.find((n) => (actor.of ? f.id === actor.of && n.id === actor.id : n.label !== undefined && n.label === actor.label));
    if (!node) continue;
    const job = jobsOf(f.network).get(node.id);
    if (job) actor.kind = job;
    return;
  }
}

/** Parts, listed in written order. */
class Parts {
  constructor(groups) {
    this.list = [];
    this.groupIndex = new Map(groups.map((g, i) => [g.id, i]));
    this.byKey = new Map();
    this.first = 0;
    // Where each part made from a value of a run came from, by key (builder.js runFrom): what $wrote and $read reach.
    this.from = new Map();
  }

  group(reveal, fallback = this.first) {
    return reveal && this.groupIndex.has(reveal) ? this.groupIndex.get(reveal) : fallback;
  }

  add({ key, path, kind, names, group, hangs = [], parent, absent, from }) {
    const own = Math.max(group ?? 0, this.first);
    const later = Math.max(own, ...hangs.map((k) => this.byKey.get(k)?.group ?? 0));
    let unique = key;
    for (let n = 2; this.byKey.has(unique); n++) unique = `${key}~${n}`;
    const part = {
      key: unique,
      path,
      kind,
      names: [...new Set(names.filter((n) => typeof n === "string" && n !== ""))].sort(),
      group: later,
      order: this.list.length,
      hangs: [...new Set(hangs)].sort(),
    };
    if (parent) part.parent = parent;
    if (absent) part.absent = true;
    if (from) this.from.set(unique, from);
    this.list.push(part);
    this.byKey.set(unique, part);
    return part;
  }
}

/** The name a line of a compartment is known by: the text before ( or :, or its first cell. */
const lineName = (line) => (typeof line.text === "string" ? line.text.split(/[(:]/)[0].trim() : Array.isArray(line.cells) ? line.cells[0] : undefined);

/** A part's own words as a name: in double quotes, as a words address writes them, so they never pass for an id or a position. */
const W = (text) => (typeof text === "string" && text !== "" ? `"${text}"` : null);

/** A member name that can follow a dot: a line's name, a made part's name under its strip. */
const MEMBER = /^[A-Za-z_][A-Za-z0-9_-]*$/;

/** Whether a made part's name stands in an address as written: an id, or in a network also a number. */
const isId = (name) => typeof name === "string" && ID.test(name);
const addressLike = (name) => typeof name === "string" && (ID.test(name) || /^(?:0|[1-9][0-9]*)$/.test(name));

/** A made part's name, when it is an id: outside a network a bare number is a position, so only an id answers. */
const madeName = (m) => (m?.named && isId(m.name) ? m.name : null);

/** A made part's position: the one its value's reading gives, else its place among the parts made. */
const posOf = (m, i) => (m && Number.isInteger(m.pos) ? m.pos : i);

/**
 * The key of a node made by from (figure.json identity.made): its name, else the object of the run it was made from, so a
 * node keeps its key at every step whatever the order the walk reaches it in, else its position.
 */
const madeKey = (m, list, i) => objectKey(m) ?? (m.named ? `k:${m.name}` : `${list}#${posOf(m, i)}`);

/** A part made from a list, a map or an object of a run is known by that object: o: and its trace id (identity.made). */
const objectKey = (m) => (m?.from?.obj && !m.from.obj.startsWith("call:") ? `o:${m.from.obj}` : null);

/** An edge's names: from>to by its ends' names, and to>from too when the lines have no direction (address.targets.edge). */
function edgeNames(a, b, tail, nth, directed) {
  if (!addressLike(a) || !addressLike(b) || nth > 9) return [];
  return directed ? [`${a}>${b}${tail}`] : [`${a}>${b}${tail}`, `${b}>${a}${tail}`];
}

/** Every part of one figure (or a part of a scene), in written order. base is its JSON pointer. */
function partsOf(P, fig, base, made, top) {
  if (typeof fig.title === "string" && (top || fig.title)) P.add({ key: `${base}/title`, path: `${base}/title`, kind: "title", names: [W(fig.title)], group: 0 });
  const form = fig.form;
  const b = fig[form];
  const at = `${base}/${form}`;
  const madeOf = (list) => made[list] ?? null;
  const keyFor = (listPointer, i, written, info) => objectKey(info) ?? (written?.id ? written.id : info?.named ? `k:${info.name}` : `${listPointer}#${posOf(info, i)}`);
  switch (form) {
    case "row": {
      // A bare position is a cell's place across the strips, the earlier strips' cells counted first (figure.json address.targets).
      const placed = new Set();
      let before = 0;
      const placeOf = (m, i) => {
        const pos = posOf(m, i);
        const place = String(typeof pos === "number" ? before + pos : pos);
        if (placed.has(place)) return null;
        placed.add(place);
        return place;
      };
      b.strips.forEach((strip, s) => {
        const sp = `${at}/strips/${s}`;
        const stripKey = strip.id ?? `${at}/strips#${s}`;
        const stripGroup = P.group(strip.reveal);
        P.add({ key: stripKey, path: sp, kind: "strip", names: [strip.id, W(strip.label)], group: stripGroup });
        const info = madeOf(`/strips/${s}/cells`);
        (strip.cells ?? []).forEach((cell, i) => {
          const m = info?.[i];
          P.add({
            key: keyFor(`${sp}/cells`, i, cell, m),
            path: `${sp}/cells/${i}`,
            kind: "cell",
            names: [
              placeOf(m, i),
              W(cell.text),
              strip.id ? `${strip.id}.${posOf(m, i)}` : null,
              cell.id,
              madeName(m),
              m?.named && strip.id && MEMBER.test(m.name) ? `${strip.id}.${m.name}` : null,
            ],
            group: P.group(cell.reveal, stripGroup),
            hangs: [stripKey],
            parent: stripKey,
            absent: m?.absent,
            from: m?.from,
          });
        });
        before += (strip.cells ?? []).length;
      });
      break;
    }
    case "grid": {
      (b.columns ?? []).forEach((text, c) => P.add({ key: `${at}/columns#${c}`, path: `${at}/columns/${c}`, kind: "heading", names: [`*/${c}`, W(text)], group: 0 }));
      const info = madeOf("/cells");
      // A grid's rows can name no group: under column headings or an index, with two groups or more, they are the grid's second
      // group; with neither they are its first, which nothing else would fill (figure.json reveal.order).
      const rowGroup = (fig.reveal ?? []).length >= 2 && ((b.columns ?? []).length || b.index) ? P.group(fig.reveal[1].id) : P.first;
      (b.cells ?? []).forEach((row, r) => {
        const m = info?.[r];
        const rowKey = objectKey(m) ?? (m?.named ? `k:${m.name}` : `${at}/cells#${r}`);
        const gridRow = P.add({ key: rowKey, path: `${at}/cells/${r}`, kind: "gridrow", names: [`${r}/*`], group: rowGroup, absent: m?.absent, from: m?.from });
        // A cell of a row made from a list of the run was made from that list's place (figure.json steps.wrote).
        const rowObj = m?.from?.obj && !m.from.obj.startsWith("call:") ? m.from.obj : null;
        // A row's heading is a part of its own, named with its row.
        if (r < (b.rows ?? []).length) {
          P.add({ key: `${at}/rows#${r}`, path: `${at}/rows/${r}`, kind: "heading", names: [`${r}/*`, W(b.rows[r])], group: gridRow.group, hangs: [gridRow.key], parent: gridRow.key });
        }
        row.forEach((text, c) =>
          P.add({ key: `${at}/cells/${r}#${c}`, path: `${at}/cells/${r}/${c}`, kind: "gridcell", names: [`${r}/${c}`, `*/${c}`, W(text)], group: 0, hangs: [gridRow.key], parent: gridRow.key, from: rowObj ? { obj: null, place: `${rowObj}[${c}]` } : undefined }),
        );
      });
      break;
    }
    case "chart": {
      (b.series ?? []).forEach((series, s) => {
        const sp = `${at}/series/${s}`;
        const g = P.group(series.reveal);
        P.add({ key: series.id, path: sp, kind: "series", names: [series.id, W(series.label)], group: g });
        const info = madeOf(`/series/${s}/points`);
        (series.points ?? []).forEach((point, i) => {
          const m = info?.[i];
          P.add({
            key: keyFor(`${sp}/points`, i, point, m),
            path: `${sp}/points/${i}`,
            kind: "point",
            names: [s === 0 ? String(posOf(m, i)) : null, `${series.id}.${posOf(m, i)}`, W(point.label), point.id, madeName(m)],
            group: P.group(point.reveal, g),
            hangs: [series.id],
            parent: series.id,
            absent: m?.absent,
            from: m?.from,
          });
        });
      });
      (b.bands ?? []).forEach((band, s) => {
        const sp = `${at}/bands/${s}`;
        const g = P.group(band.reveal);
        P.add({ key: band.id, path: sp, kind: "band", names: [band.id, W(band.label)], group: g });
        const info = madeOf(`/bands/${s}/spans`);
        (band.spans ?? []).forEach((span, i) => {
          const m = info?.[i];
          P.add({
            key: keyFor(`${sp}/spans`, i, span, m),
            path: `${sp}/spans/${i}`,
            kind: "span",
            names: [`${band.id}.${posOf(m, i)}`, W(span.label), span.id, madeName(m)],
            group: P.group(span.reveal, g),
            hangs: [band.id],
            parent: band.id,
            absent: m?.absent,
            from: m?.from,
          });
        });
      });
      break;
    }
    case "tree": {
      const info = madeOf("/nodes");
      // A parent is the key its part took: in a scene, a node made from an object another figure drew too takes ~2, and its
      // children hang on that one, as the reference keeps them.
      const keys = new Map();
      (b.nodes ?? []).forEach((node, i) => {
        const m = info?.[i];
        const parent = node.parent ? keys.get(node.parent) : undefined;
        // A number is a node's position from 0, never its name or its words (address.targets.position).
        const part = P.add({
          key: info ? madeKey(info[i], `${at}/nodes`, i) : node.id,
          path: `${at}/nodes/${i}`,
          kind: "node",
          names: [m ? madeName(m) : node.id, String(posOf(m, i)), W(node.label)],
          group: P.group(node.reveal),
          hangs: parent ? [parent] : [],
          parent,
          absent: m?.absent,
          from: m?.from,
        });
        keys.set(node.id, part.key);
      });
      break;
    }
    case "network": {
      const info = madeOf("/nodes");
      const keys = new Map();
      const dataNames = new Map();
      (b.nodes ?? []).forEach((node, i) => {
        keys.set(node.id, info ? madeKey(info[i], `${at}/nodes`, i) : node.id);
        dataNames.set(node.id, info ? (info[i].named ? info[i].name : String(posOf(info[i], i))) : node.id);
      });
      (b.nodes ?? []).forEach((node, n) => {
        const np = `${at}/nodes/${n}`;
        const nodeKey = keys.get(node.id);
        const g = P.group(node.reveal);
        // In a network made by from a node is known by its name, a number included; its words are only words.
        const name = dataNames.get(node.id);
        P.add({ key: nodeKey, path: np, kind: "node", names: [info ? (addressLike(name) ? name : null) : node.id, W(node.label)], group: g, absent: info?.[n]?.absent, from: info?.[n]?.from });
        (node.compartments ?? []).forEach((comp, c) => {
          const cp = `${np}/compartments/${c}`;
          const compKey = comp.id ?? `${np}/compartments#${c}`;
          const cg = P.group(comp.reveal, g);
          P.add({ key: compKey, path: cp, kind: "compartment", names: [comp.id, comp.id && !info ? `${node.id}.${comp.id}` : null, W(comp.title)], group: cg, hangs: [nodeKey], parent: nodeKey });
          comp.lines.forEach((line, l) => {
            const name = lineName(line);
            P.add({
              key: line.id ?? `${cp}/lines#${l}`,
              path: `${cp}/lines/${l}`,
              kind: "line",
              // A line is known by its class: node.name. A bare member name is no address (address.targets.child).
              names: [
                line.id,
                name && MEMBER.test(name) && !info ? `${node.id}.${name}` : null,
                line.id && !info ? `${node.id}.${line.id}` : null,
                W(typeof line.text === "string" ? line.text : Array.isArray(line.cells) ? line.cells[0] : undefined),
              ],
              group: P.group(line.reveal, cg),
              hangs: [compKey],
              parent: compKey,
            });
          });
        });
      });
      const pairs = new Map();
      const directed = b.directed ?? (b.style ?? "free") !== "free";
      (b.edges ?? []).forEach((edge, e) => {
        const pair = !directed ? [edge.from, edge.to].sort().join(">") : `${edge.from}>${edge.to}`;
        const nth = (pairs.get(pair) ?? 0) + 1;
        pairs.set(pair, nth);
        const tail = nth > 1 ? `~${nth}` : "";
        const ends = [keys.get(edge.from) ?? edge.from, keys.get(edge.to) ?? edge.to];
        P.add({
          key: edge.id ?? `${at}/edges#${e}`,
          path: `${at}/edges/${e}`,
          kind: "edge",
          names: edgeNames(dataNames.get(edge.from), dataNames.get(edge.to), tail, nth, directed).concat([W(edge.label), edge.id]),
          group: P.group(edge.reveal),
          hangs: ends,
        });
      });
      (b.groups ?? []).forEach((group, i) => P.add({ key: group.id, path: `${at}/groups/${i}`, kind: "group", names: [group.id, W(group.label)], group: P.group(group.reveal) }));
      break;
    }
    case "sequence": {
      const keys = new Map();
      b.actors.forEach((actor, i) => {
        keys.set(actor.id, actor.id);
        P.add({ key: actor.id, path: `${at}/actors/${i}`, kind: "actor", names: [actor.id, W(actor.label || actor.id)], group: P.group(actor.reveal) });
      });
      (b.frames ?? []).forEach((frame, i) => P.add({ key: frame.id, path: `${at}/frames/${i}`, kind: "frame", names: [frame.id, W(frame.label)], group: 0 }));
      b.messages.forEach((message, i) =>
        P.add({
          key: message.id ?? `${at}/messages#${i}`,
          path: `${at}/messages/${i}`,
          kind: "message",
          names: [`#${i + 1}`, W(message.label), message.id],
          group: P.group(message.reveal),
          hangs: [message.from, message.to ?? message.from].filter(Boolean),
        }),
      );
      break;
    }
    case "picture": {
      (b.items ?? []).forEach((item, i) =>
        P.add({ key: item.id ?? `${at}/items#${i}`, path: `${at}/items/${i}`, kind: "item", names: [String(i), W(item.label || item.name), item.id], group: P.group(item.reveal) }),
      );
      (b.sketch?.parts ?? []).forEach((part, i) =>
        P.add({ key: part.id ?? `${at}/sketch/parts#${i}`, path: `${at}/sketch/parts/${i}`, kind: "sketchpart", names: [String(i), W(part.name), part.id], group: P.group(part.reveal) }),
      );
      break;
    }
    case "card": {
      const lineInfo = madeOf("/lines");
      (b.lines ?? []).forEach((line, i) =>
        P.add({ key: keyFor(`${at}/lines`, i, line, lineInfo?.[i]), path: `${at}/lines/${i}`, kind: "cardline", names: [String(posOf(lineInfo?.[i], i)), W(line.text || line.key), line.id, madeName(lineInfo?.[i])], group: P.group(line.reveal) }),
      );
      const itemInfo = madeOf("/items");
      (b.items ?? []).forEach((item, i) =>
        P.add({ key: keyFor(`${at}/items`, i, item, itemInfo?.[i]), path: `${at}/items/${i}`, kind: "carditem", names: [String(posOf(itemInfo?.[i], i)), W(item.text || item.key), item.id, madeName(itemInfo?.[i])], group: P.group(item.reveal) }),
      );
      break;
    }
    default:
      break;
  }
}

/** The reveal groups of a figure or a scene, in order; a figure with none has one, first. */
function groupsOf(fig) {
  const lists = Array.isArray(fig.figures) ? fig.figures.map((f) => f.reveal ?? []) : [fig.reveal ?? []];
  // A figure of a scene with no reveal is in a group first that comes before every other.
  const out = Array.isArray(fig.figures) && lists.some((l) => !l.length) ? [{ id: FIRST, each: false }] : [];
  for (const group of lists.flat()) {
    if (out.some((g) => g.id === group.id)) continue;
    const g = { id: group.id };
    if (group.label) g.label = group.label;
    g.each = group.each === true;
    out.push(g);
  }
  return out.length ? out : [{ id: FIRST, each: false }];
}

/**
 * A stored figure's marks, each resolved: its id, its targets as part keys, its words. taken holds the ids of every mark of
 * the figure or scene, and out the marks resolved so far, which a later mark of the same id replaces.
 */
function marksOf(r, resolved, fig, where, taken, out) {
  (fig.marks ?? []).forEach((mark, i) => {
    const w = `${where}marks[${i}]`;
    const words = typeof mark.text === "string" ? fill(mark.text, r.ctx(`${w}.text`)).text : undefined;
    // An address of the run ($wrote, $read, $call, a placeholder alone) names parts by what they were made from; any
    // other is filled and read as written (figure.json address.targets.run).
    const ofRun = (address, aw) => (r.state.run ? runTargets(r, resolved, address, aw) : null);
    const fillAddress = (address, aw) => (ofRun(address, aw) ? address : filledAddress(address, (ref) => valueOf(ref, r.ctx(aw))));
    const at = mark.at.map((a, j) => fillAddress(a, `${w}.at[${j}]`));
    const rawTo = mark.to;
    const to = mark.to ? fillAddress(mark.to, `${w}.to`) : undefined;
    const id = idFor({ ...mark, text: words }, taken);
    taken.add(id);
    const targets = at.map((address, j) => ofRun(mark.at[j], `${w}.at[${j}]`) ?? targetsOf(resolved, address, w, { raw: mark.at[j], kind: mark.kind }));
    // when: drawn only at a step where its two sides compare as it says (figure.json steps.when).
    const off = mark.when && r.state.run ? !holdsWhen(r, mark.when, w) : false;
    mark.at = at;
    if (to !== undefined) mark.to = to;
    // A mark's text a placeholder left empty is one space, as the schema needs a text (the reference's tidy).
    if (words !== undefined) mark.text = words === "" ? " " : words;
    const entry = { id, kind: mark.kind, at, targets: targets.map((t) => t.keys) };
    // The group a stored mark comes with (figure.json reveal.drop): kept off the contract, read by stages.js and the board.
    if (mark.reveal) Object.defineProperty(entry, "group", { value: resolved.groups.findIndex((g) => g.id === mark.reveal), enumerable: false });
    let toHidden = false;
    if (to !== undefined) {
      const end = ofRun(rawTo, `${w}.to`) ?? targetsOf(resolved, to, w, { raw: rawTo, kind: mark.kind });
      entry.to = end.keys;
      toHidden = end.hidden;
    }
    if (words !== undefined) entry.words = mark.text;
    if (mark.kind === "highlight") entry.tone = mark.tone ?? "accent";
    else if (mark.tone) entry.tone = mark.tone;
    entry.hidden = toHidden || off || targets.some((t) => t.hidden);
    // A mark whose when fails names nothing at this step.
    if (off) {
      entry.targets = entry.targets.map(() => []);
      if (entry.to) entry.to = [];
    }
    // keep: what the mark named at each earlier step stays, with its words then; one mark (figure.json steps.keep).
    if (mark.keep && r.state.run) {
      const kept = keptBefore(r, `${where}${i}`, entry);
      if (kept.length) entry.kept = kept;
      entry.hidden = entry.hidden && !kept.length;
    }
    // A mark replaces one of the same id on its own figure; a scene's figures each hold their own (the run view's
    // step-wrote stands on every figure a step writes into).
    const same = out.findIndex((m) => m.id === id && OWNER.get(m) === where);
    if (same >= 0) out.splice(same, 1);
    OWNER.set(entry, where);
    out.push(entry);
  });
  return out;
}

/** The figure of a scene each resolved mark was written on, by its where. */
const OWNER = new WeakMap();

const RUN_WORD = /^(?:([a-z][a-z0-9]*(?:-[a-z0-9]+)*):)?(\$wrote|\$read|\$call)$/;
const ALONE = /^(?:([a-z][a-z0-9]*(?:-[a-z0-9]+)*):)?\{\{((?:run|was)\.[^{}]+)\}\}$/;

/**
 * The parts an address of the run names in one figure at the step shown, {keys, hidden}, or null for an address that is
 * not one (figure.json address.targets.run). $wrote and $read are the parts made from a place the step wrote or read, or
 * from an object that holds one; $call the node of the call in progress; a placeholder alone the part made from the
 * object it holds, else, for a list or a set no part is made from, every part its members name: positions, or [row,
 * column] pairs on a grid. A member that names nothing is passed over; a mark that names nothing is hidden.
 */
function runTargets(r, resolved, address, where) {
  const run = r.state.run;
  const word = RUN_WORD.exec(address);
  const alone = word ? null : ALONE.exec(address);
  if (!word && !alone) return null;
  const from = r.from ?? new Map();
  // A figure of a scene named before the colon narrows the parts to its own.
  const member = (word ?? alone)[1];
  const index = member && Array.isArray(resolved.figure.figures) ? resolved.figure.figures.findIndex((f) => f.id === member) : -1;
  const own = index >= 0 ? resolved.parts.filter((p) => p.path.startsWith(`/figures/${index}/`)) : resolved.parts;
  const prefix = index >= 0 ? `${member}:` : "";
  const parts = own.filter((p) => from.has(p.key));
  let keys = [];
  if (word?.[2] === "$call") {
    const call = run.play.callInProgress(run.k);
    keys = parts.filter((p) => from.get(p.key).obj === `call:${call}`).map((p) => p.key);
  } else if (word) {
    const places = run.play.steps[run.k].state[word[2] === "$wrote" ? "wrote" : "read"];
    const objects = new Set([...places].map((p) => /^(o[0-9]+)[.[]/.exec(p)?.[1]).filter(Boolean));
    keys = parts.filter((p) => {
      const f = from.get(p.key);
      // A grid's row answers through its cells, never as a whole (the reference names its own place as a bare position, which a grid has none of).
      if (p.kind === "gridrow") return false;
      return (f.place && places.has(f.place)) || (f.obj && objects.has(f.obj));
    }).map((p) => p.key);
  } else {
    const value = valueOf(alone[2], r.ctx(where));
    const id = value && typeof value === "object" ? RUN_IDS.get(value) ?? (CALL_IDS.has(value) ? `call:${CALL_IDS.get(value)}` : undefined) : undefined;
    if (id !== undefined) keys = parts.filter((p) => from.get(p.key).obj === id).map((p) => p.key);
    const grid = own.some((p) => p.kind === "gridrow");
    const name = (m) => (grid && Array.isArray(m) && m.length === 2 ? `${shown(m[0])}/${shown(m[1])}` : typeof m === "number" ? shown(m) : null);
    // A list or a set no part is made from names what its members name; a number alone is a position (address.targets.live).
    const members = !keys.length && Array.isArray(value) ? value : typeof value === "number" ? [value] : [];
    // A position or a cell is a name its part answers to (resolve's partsOf), so each member is looked up, not parsed.
    const byName = new Map();
    if (members.length) for (const p of own) for (const n of p.names) if (!n.startsWith('"')) byName.set(n, [...(byName.get(n) ?? []), p.key]);
    for (const m of members) {
      const named = name(m);
      for (const k of (named === null ? null : byName.get(named)) ?? []) if (!keys.includes(k)) keys.push(k);
    }
  }
  return { keys, hidden: keys.length === 0 };
}

/**
 * The part keys a cue's mark that follows the run names at the step shown: its address as stored ({{run.name}} for @name,
 * $wrote, $read) read in a state of the run (figure.json address.targets.live). Returns keys, or {refuse}.
 */
export function liveTargets(resolved, address, state) {
  return caught(() => {
    const r = { state, from: resolved.from ?? new Map(), ctx: (where) => ({ state, where }) };
    const got = runTargets(r, resolved, address, "at");
    if (got) return got.keys;
    const filled = filledAddress(address, (ref) => valueOf(ref, { state, where: "at" }));
    const keys = addressed(resolved, filled);
    if (keys.refuse) refuse(keys.refuse.code, keys.refuse.at, keys.refuse.hint);
    return keys;
  });
}

/**
 * What a mark with keep named at each earlier step where it named something, earliest first, with its far end and words
 * then (figure.json steps.keep; contracts/resolved.schema.json kept). The steps are resolved in order from the start, so
 * the step before has left its list.
 */
function keptBefore(r, key, entry) {
  const run = r.state.run;
  run.kept ??= new Map();
  const earlier = run.kept.get(`${key}@${run.k - 1}`) ?? [];
  const names = entry.targets.some((t) => t.length) || (entry.to ?? []).length;
  const now = { targets: entry.targets, ...(entry.to ? { to: entry.to } : {}), ...(entry.words !== undefined ? { words: entry.words } : {}) };
  run.kept.set(`${key}@${run.k}`, names && run.k > 0 ? [...earlier, now] : earlier);
  return earlier;
}

/** Whether a mark's when holds at the step shown (figure.json steps.when): a side with no value makes it false. */
function holdsWhen(r, when, where) {
  const side = (text) => {
    const ref = soleRef(text);
    return ref === null ? untyped(text) : valueOf(ref, r.ctx(`${where}.when`));
  };
  const [left, right] = [side(when.left), side(when.right)];
  if (left === NONE || right === NONE) return false;
  return compares(left, when.is, right);
}

/** The sentence say gives at the step shown: start before the first step, else the first entry whose when holds. */
function saidOf(r, say) {
  const step = fill("{{run.$step}}", r.ctx("say")).text;
  if (step === "0") return typeof say.start === "string" ? fill(say.start, r.ctx("say.start")).text : "";
  const i = (say.steps ?? []).findIndex((entry, j) => !entry.when || holdsWhen(r, entry.when, `say.steps[${j}]`));
  return i < 0 ? "" : fill(say.steps[i].text, r.ctx(`say.steps[${i}].text`)).text;
}

/** An arrow's next id: arrow and the first number from 1 not taken. */
function arrowId(taken) {
  let n = 1;
  while (taken.has(`arrow-${n}`)) n += 1;
  taken.add(`arrow-${n}`);
  return `arrow-${n}`;
}

/** An address that names one part: the first of its names that names it alone, else its words; in a scene, with its figure before the colon. */
function addressFor(resolved, part) {
  const names = [...part.names.filter((n) => !n.startsWith('"')), ...part.names.filter((n) => n.startsWith('"'))];
  const own =
    names.find((n) => {
      const got = addressed(resolved, n);
      return !got.refuse && got.length === 1 && got[0] === part.key;
    }) ?? names[0] ?? part.key;
  const member = /^\/figures\/(\d+)\//.exec(part.path);
  return member ? `${resolved.figure.figures[Number(member[1])].id}:${own}` : own;
}

/**
 * The arrows a join with on draws between the rows of two grids of a scene that hold the same value (R6), as
 * [from row's pointer, to row's pointer, words]. The scene's layout draws them; they are marks too, so a reveal and the
 * report reach them.
 */
export function joinArrows(fig, fillText = (t) => t) {
  if (!Array.isArray(fig.figures)) return [];
  const index = new Map(fig.figures.map((m, i) => [m.id, i]));
  const out = [];
  for (const join of fig.joins ?? []) {
    if (!join.on) continue;
    const start = join.from.split(":")[0].split(".")[0];
    if (!index.has(start) || !index.has(join.to)) continue;
    const [ia, ib] = [index.get(start), index.get(join.to)];
    const [a, b] = [fig.figures[ia], fig.figures[ib]];
    if (a.form !== "grid" || b.form !== "grid") continue;
    const [ca, cb] = [(a.grid.columns ?? []).indexOf(join.on.from), (b.grid.columns ?? []).indexOf(join.on.to)];
    if (ca < 0 || cb < 0) continue;
    const words = typeof join.label === "string" ? fillText(join.label) || undefined : undefined;
    a.grid.cells.forEach((row, r) =>
      b.grid.cells.forEach((other, s) => {
        if (ca < row.length && cb < other.length && row[ca] !== null && row[ca] !== "" && row[ca] !== "NULL" && row[ca] === other[cb]) out.push([`/figures/${ia}/grid/cells/${r}`, `/figures/${ib}/grid/cells/${s}`, words]);
      }),
    );
  }
  return out;
}

/**
 * Whether a mark of a resolved figure is one of the arrows a scene's join draws. They are marks, so a reveal and the report
 * reach them, but the scene's layout routes and draws them itself: whatever places marks leaves these.
 */
export function joinDrawnMark(resolved) {
  const keyOf = new Map(resolved.parts.map((p) => [p.path, p.key]));
  const joined = new Set(joinArrows(resolved.figure).map(([a, b]) => `${keyOf.get(a)}>${keyOf.get(b)}`));
  return (mark) => mark.kind === "arrow" && joined.has(`${mark.targets?.[0]?.[0]}>${mark.to?.[0]}`);
}

/** The arrows a from's arrow links and a scene's joins draw, as arrow marks after the figure's own. */
function drawnArrows(r, resolved, taken) {
  const byPath = new Map(resolved.parts.map((p) => [p.path, p]));
  const lines = [...r.arrows, ...joinArrows(resolved.figure, (t) => fill(t, r.ctx("joins")).text)];
  return lines
    .filter(([a, b]) => byPath.has(a) && byPath.has(b))
    .map(([a, b, words]) => {
      const entry = { id: arrowId(taken), kind: "arrow", at: [addressFor(resolved, byPath.get(a))], targets: [[byPath.get(a).key]], to: [byPath.get(b).key], hidden: false };
      if (words) entry.words = words;
      return entry;
    });
}

/**
 * The keys a stored mark's address names (R7, figure.json address.outside). An axis place names no part.
 * A position filled from a value that lands one before the first part of a list or one past its last is
 * the slot just outside, keyed "<list pointer>@before" or "@after"; only a pointer is drawn there. A row
 * or a column address of a grid that lands just outside it is drawn there whatever the mark. Any other
 * mark there is hidden, and so is one at a filled place further out or read through nothing. A typed
 * position out of range is refused with bad-target.
 */
function targetsOf(resolved, address, where, { raw = address, kind } = {}) {
  if (address.includes("{{")) return { keys: [], hidden: true };
  if (/^[xy]=/.test(address)) return { keys: [], hidden: false };
  // A filled bare position counts on the first list only: past its end it is the slot or further out, never a later strip's
  // cell, which only a typed position reaches (figure.json address.targets).
  if (filledPosition(raw) && /^(?:[a-z][a-z0-9-]*:)?-?\d+$/.test(address)) {
    const slot = slotOf(resolved, address);
    if (slot?.past) return { keys: [], hidden: true };
    if (slot) return kind === "pointer" ? { keys: [slot.key], hidden: false } : { keys: [], hidden: true };
  }
  const got = addressed(resolved, address, { stored: true });
  if (!got.refuse) return { keys: got, hidden: false };
  if (got.refuse.code === "bad-target" && filledPosition(raw)) {
    const slot = slotOf(resolved, address);
    return slot?.key && (slot.grid || kind === "pointer") ? { keys: [slot.key], hidden: false } : { keys: [], hidden: true };
  }
  refuse(got.refuse.code, where, got.refuse.hint);
}

/**
 * A stored address with its placeholders filled, each with its sum if it has one (figure.json
 * address.sum and address.filled): strip.{{name}}+1. A sum over anything but numbers leaves the text as
 * written, which then names nothing.
 */
function filledAddress(address, valueOfRef) {
  return address.replace(/\{\{([^{}]*)\}\}((?:[+-](?:\d+|\{\{[^{}]*\}\}))*)/g, (whole, ref, steps) => {
    const first = valueOfRef(ref);
    // A name of the run with no value at the step shown leaves the address as written; its mark is hidden.
    if (first === NONE) return whole;
    if (!steps) return shown(first);
    let total = first;
    for (const [, sign, step] of steps.matchAll(/([+-])(\d+|\{\{[^{}]*\}\})/g)) {
      const value = step.startsWith("{{") ? valueOfRef(step.slice(2, -2)) : Number(step);
      if (typeof total !== "number" || typeof value !== "number") return whole.replace(/\{\{([^{}]*)\}\}/g, (_, r) => shown(valueOfRef(r)));
      total = sign === "+" ? total + value : total - value;
    }
    return shown(total);
  });
}

/** A placeholder, masked so the dots of its path don't read as an address's dots. */
const MASK = "\u0001";
const masked = (text) => text.replace(/\{\{[^{}]*\}\}/g, MASK);

/** Whether an address's position (a list's place, or a grid's row or column) is filled from a value. */
function filledPosition(raw) {
  const text = masked(raw);
  const grid = /^(?:[a-z][a-z0-9-]*:)?([^/]+)\/([^/]+)$/.exec(text);
  if (grid) return grid[1].includes(MASK) || grid[2].includes(MASK);
  const list = /^(?:[a-z][a-z0-9-]*[:.])?([^:.]+)$/.exec(text);
  return Boolean(list && list[1].includes(MASK));
}

/** The child list of each kind of list part, by the schema's names. */
const CHILDREN = { strip: "cells", series: "points", band: "spans" };

/** The slot just outside a list or a grid that a filled address names, or null. */
function slotOf(resolved, address) {
  const fig = resolved.figure;
  const scopeOf = (name) => {
    const i = Array.isArray(fig.figures) && name ? fig.figures.findIndex((f) => f.id === name) : -1;
    return i < 0 ? resolved.parts : resolved.parts.filter((p) => p.path.startsWith(`/figures/${i}/`));
  };
  const grid = /^(?:([a-z][a-z0-9-]*):)?(-?\d+|\*)\/(-?\d+|\*)$/.exec(address);
  if (grid) {
    const [, name, row, col] = grid;
    if ((row === "*") === (col === "*")) return null;
    const rows = scopeOf(name).filter((p) => p.kind === "gridrow");
    if (!rows.length) return null;
    const base = rows[0].path.replace(/\/cells\/\d+$/, "");
    const width = Math.max(0, ...rows.map((p) => (at(fig, p.path) ?? []).length));
    const [n, count, list] = row === "*" ? [Number(col), width, `${base}/columns`] : [Number(row), rows.length, `${base}/cells`];
    return n === -1 || n === count ? { key: `${list}@${n < 0 ? "before" : "after"}`, grid: true } : null;
  }
  const place = /^(?:([a-z][a-z0-9-]*)([:.]))?(-?\d+)$/.exec(address);
  if (!place) return null;
  const [, name, sep, number] = place;
  const parts = scopeOf(sep === ":" ? name : null);
  let holder;
  if (sep === ".") holder = parts.find((p) => CHILDREN[p.kind] && (p.key === name || at(fig, p.path)?.id === name));
  else {
    const first = parts.find((p) => p.kind === "cell" || p.kind === "point");
    holder = first && parts.find((p) => p.key === first.parent);
  }
  if (!holder) return null;
  const n = Number(number);
  const count = parts.filter((p) => p.parent === holder.key).length;
  if (n < -1 || n > count) return sep === "." ? null : { past: true };
  return n === -1 || n === count ? { key: `${holder.path}/${CHILDREN[holder.kind]}@${n < 0 ? "before" : "after"}`, grid: false } : null;
}

/** The texts a placeholder can leave empty (the reference's TEXTS). */
const TEXTS = new Set(["title", "caption", "alt", "use", "label", "text", "sub", "then", "value", "edge", "hover", "note", "detail", "key", "ref", "lead", "many"]);
/** Texts the schema needs not empty, by the list that holds them and the field: one space when a placeholder left them empty. */
const NEEDED = new Set(["items key", "items value", "messages label", "groups label", "frames label", "lines text"]);

/**
 * Ruling (the reference's tidy): a text a placeholder left empty (R4) is left out where the schema lets it go, and is one
 * space where the schema needs a text that is not empty. A cell's text and a tree node's label may be empty, and stay so.
 */
function tidy(fig, tree = fig.form === "tree") {
  const keep = new Set(tree ? ["cells text", "nodes label"] : ["cells text"]);
  const walk = (node, holder) => {
    if (Array.isArray(node)) return node.forEach((item) => walk(item, holder));
    if (!node || typeof node !== "object") return;
    for (const [k, v] of Object.entries(node)) {
      if (v === "" && TEXTS.has(k)) {
        if (NEEDED.has(`${holder} ${k}`)) node[k] = " ";
        else if (!keep.has(`${holder} ${k}`)) delete node[k];
      } else if (v && typeof v === "object") walk(v, Array.isArray(v) ? k : holder);
    }
  };
  walk(fig, null);
}

/** A deep copy of plain JSON. */
const copy = (value) => JSON.parse(JSON.stringify(value));

/**
 * A figure resolved in its session's room. In an interview a writer's figure is only its example groups (figure.json
 * reveal.role): its groups up to the first that is no example. It is resolved whole in a lesson first;
 * every part that resolution puts in a later group is cut from the figure as written, with the later groups, their
 * marks, its alt and its caption; and what is left is resolved in the interview. So nothing of the design reaches the
 * layout, the report or an address. A writer's figure with no example group, or whose example groups don't stand without
 * the rest, is refused with no-right at reveal; a figure neither a writer nor code made, with no-right at made.
 * @returns {object} a Resolved (contracts/resolved.schema.json), or {refuse: {code, at, hint}}
 */
export function resolve(figure, session, state) {
  const plain = !figure || typeof figure !== "object" || typeof figure.id !== "string" || (figure.format ?? FORMAT) > FORMAT;
  if (plain || session?.room !== "interview" || figure.made === "code") return resolveWhole(figure, session, state);
  return caught(() => {
    if ((figure.made ?? "writer") !== "writer") refuse("no-right", "made", "an interview shows an input and nothing else, and code makes that figure");
    const groups = groupsOf(figure);
    const shown = examplesOf(figure, groups);
    if (!shown.length) refuse("no-right", "reveal", `an interview shows only a figure's example groups, and ${figure.id} has none`);
    if (shown.length === groups.length) return resolveWhole(figure, session, state, true);
    const whole = resolveWhole(figure, { ...session, room: "lesson" }, state);
    if (whole.refuse) return whole;
    const got = resolveWhole(cutTo(figure, whole, new Set(shown)), session, state, true);
    if (got.refuse && APART.has(got.refuse.code)) refuse("no-right", "reveal", `the example groups of ${figure.id} don't stand without the rest: ${got.refuse.hint}`);
    return got;
  });
}

/** Refusals of a cut figure that say its example groups lean on the parts cut, not that the room is too small. */
const APART = new Set(["bad-format", "bad-body", "bad-target", "bad-id", "unbound-name"]);

/** The ids of a figure's example groups: its groups in order, up to the first whose role is not example. */
function examplesOf(figure, groups = groupsOf(figure)) {
  const roles = new Map();
  for (const member of Array.isArray(figure.figures) ? figure.figures : [figure]) for (const g of member.reveal ?? []) if (!roles.has(g.id)) roles.set(g.id, g.role);
  const out = [];
  for (const g of groups) {
    if (roles.get(g.id) !== "example") break;
    out.push(g.id);
  }
  return out;
}

/**
 * In an interview, the groups of a stored figure its resolution leaves out: every group after its examples. None outside
 * an interview, and none for code's figures, which are shown whole.
 */
export function heldBack(figure, resolved, room) {
  if (room !== "interview" || !figure || figure.made === "code" || !resolved?.groups) return [];
  const kept = new Set(resolved.groups.map((g) => g.id));
  return groupsOf(figure).map((g) => g.id).filter((id) => !kept.has(id));
}

/** A path's pieces, a list's index as a number. */
const pieces = (path) => path.split("/").slice(1).map((p) => (/^\d+$/.test(p) ? Number(p) : p.replace(/~1/g, "/").replace(/~0/g, "~")));

/** Two paths in reverse written order: a later item of a list before an earlier, so cutting one never moves another. */
function later(a, b) {
  const [x, y] = [pieces(a), pieces(b)];
  for (let i = 0; i < Math.min(x.length, y.length); i++) {
    if (x[i] === y[i]) continue;
    if (typeof x[i] === "number" && typeof y[i] === "number") return y[i] - x[i];
    return String(y[i]) < String(x[i]) ? -1 : 1;
  }
  return y.length - x.length;
}

/**
 * The figure as written, cut to the groups kept: each part the whole resolution puts in another group is taken out at its
 * path, outermost only, with the other groups, the stored marks of those groups, and its alt and caption, which speak of
 * the whole figure. A part with no place of its own in the figure as written can't be cut, and a list the cut leaves empty
 * can't stand: either refuses the figure.
 */
function cutTo(figure, whole, kept) {
  const fig = copy(figure);
  const paths = [...new Set(whole.parts.filter((p) => !kept.has(whole.groups[p.group].id)).map((p) => p.path))];
  const outer = paths.filter((p) => !paths.some((q) => q !== p && p.startsWith(`${q}/`)));
  for (const path of outer.sort(later)) {
    const ps = pieces(path);
    const holder = ps.slice(0, -1).reduce((node, piece) => (node == null ? node : node[piece]), fig);
    const last = ps[ps.length - 1];
    if (holder == null || holder[last] === undefined) refuse("no-right", "reveal", `the example groups of ${figure.id} don't stand without the rest: ${path} is made, not written`);
    if (Array.isArray(holder)) holder.splice(last, 1);
    else delete holder[last];
    if (Array.isArray(holder) && !holder.length) refuse("no-right", "reveal", `the example groups of ${figure.id} don't stand without the rest: cutting the rest leaves ${ps.slice(0, -1).join(".")} empty`);
  }
  for (const member of Array.isArray(fig.figures) ? fig.figures : [fig]) {
    if (member.reveal) member.reveal = member.reveal.filter((g) => kept.has(g.id));
    if (member.reveal && !member.reveal.length) delete member.reveal;
    if (member.marks) member.marks = member.marks.filter((m) => !m.reveal || kept.has(m.reveal));
    if (member.marks && !member.marks.length) delete member.marks;
  }
  delete fig.alt;
  delete fig.caption;
  return fig;
}

function resolveWhole(figure, session, state, examplesOnly = false) {
  return caught(() => {
    if (!figure || typeof figure !== "object" || typeof figure.id !== "string") refuse("bad-format", "", "a figure needs an id");
    if ((figure.format ?? FORMAT) > FORMAT) refuse("newer-format", "format", `this board reads format ${FORMAT}`);
    if (session?.room === "interview" && figure.made !== "code" && !examplesOnly) refuse("no-right", "made", "an interview shows an input and nothing else, and code makes that figure");
    if (figure.illustration && session?.room === "interview") refuse("no-right", "illustration", "an interview never shows an illustration");
    // A run's names have values only from a trace the page holds, played to the step shown (figure.json engine.noRun).
    if (needsRun(figure) && !state?.run) refuse("unbound-name", "data.run", "this board holds no run of this figure: show its data without one");
    const test = figure.data?.test;
    if (test && state?.test && test !== state.test) refuse("unbound-name", "data.test", `this board holds only the test ${state.test}`);
    const r = new Resolution(session, state ?? {}, figure.data);
    const fig = copy(figure);
    delete fig.data;
    const groups = groupsOf(fig);
    const P = new Parts(groups);
    if (Array.isArray(fig.figures)) {
      common(r, fig, "");
      const made = fig.figures.map((inner, i) => {
        common(r, inner, `figures[${i}].`);
        const own = body(r, inner, `figures[${i}].`, session, `/figures/${i}`);
        tidy(inner, false); // the reference keeps a tree node's empty label only in a figure that is a tree, not in a scene
        return own;
      });
      // Only joins with on are drawn by a client with no run; with one, a join without on stays in the figure (engine.join).
      fig.joins = (fig.joins ?? []).filter((join) => join.on || r.state.run);
      if (!fig.joins.length) delete fig.joins;
      if (typeof fig.title === "string") P.add({ key: "/title", path: "/title", kind: "title", names: [W(fig.title)], group: 0 });
      fig.figures.forEach((inner, i) => {
        // A figure's parts with no group of their own are in its first group.
        P.first = inner.reveal?.length ? P.group(inner.reveal[0].id, 0) : 0;
        partsOf(P, { ...inner, title: inner.title }, `/figures/${i}`, made[i], false);
      });
      P.first = 0;
    } else {
      common(r, fig, "");
      const made = body(r, fig, "", session);
      tidy(fig);
      partsOf(P, fig, "", made, true);
    }
    const resolved = { figure: fig, groups, parts: P.list, marks: [] };
    r.from = P.from;
    // What each part of a run was made from, for the board's run line and the layout over steps; not a field of the contract.
    if (r.state.run) Object.defineProperty(resolved, "from", { value: P.from, enumerable: false });
    // Every id a mark is written with is taken before any is given one (the reference's stored_marks).
    const taken = new Set([fig, ...(fig.figures ?? [])].flatMap((f) => (f.marks ?? []).map((m) => m.id).filter(Boolean)));
    const marks = marksOf(r, resolved, fig, "", taken, []);
    (fig.figures ?? []).forEach((inner, i) => marksOf(r, within(resolved, i), inner, `figures[${i}].`, taken, marks));
    marks.push(...drawnArrows(r, resolved, taken));
    resolved.marks = marks;
    // say: the sentence under the picture at the step shown, on a reading page (figure.json steps.say). Off the contract.
    if (fig.say && r.state.run) Object.defineProperty(resolved, "said", { value: saidOf(r, fig.say), enumerable: false });
    // say.stages: a sentence for each reveal group, filled with the values given at this state (figure.json steps.say).
    if (fig.say?.stages && !r.state.run) {
      const stages = Object.fromEntries(Object.entries(fig.say.stages).map(([id, text]) => [id, fill(text, r.ctx(`say.stages.${id}`)).text]));
      Object.defineProperty(resolved, "saidStages", { value: stages, enumerable: false });
    }
    delete fig.say;
    const over = overLimit(fig, session?.room ?? "lesson");
    if (over) refuse(over.code, over.at, over.hint, { have: over.have, limit: over.limit });
    return resolved;
  });
}

/** A resolved scene narrowed to one of its figures, for that figure's own marks. */
function within(resolved, i) {
  const prefix = `/figures/${i}/`;
  return { ...resolved, parts: resolved.parts.filter((p) => p.path.startsWith(prefix)) };
}

export { KINDS, NONE };
