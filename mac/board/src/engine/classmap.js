// A Build lesson's class map (formats/figure.json engine.classMap): the map the build makes of a class diagram (its classes
// and lines without members), worked out again from the class diagram itself, so no question writes anything for it.
//
// - A stage's change: the classes a stage of the diagram touched (a class it brings, or a member it adds) lit, each tagged
//   with the methods it gains or "new", the rest faded.
// - One class opened in place: the map with that class's members, only those of the stages taught so far.
//
// Pure functions over figures and laid items; board.js holds the state.

import { measure as shippedMeasure } from "./layout/measure.js";

/** The suffix of a map's id after its class diagram's (formats/question-figures.json map). */
export const MAP_SUFFIX = "-map";
/** How a lit class's tag reads, and the most method names it lists before "+N". */
export const NEW_WORD = "new";
const MOST_NAMES = 2;
/** How strongly what a change didn't touch is faded: Excalidraw's opacity, 0 to 100. */
export const FADED = 32;
/** The part key a class's tag is drawn under: its own, so the map's inset leaves it out and nothing lights it. */
export const TAG_SUFFIX = "#tag";

const methodName = (text) => String(text ?? "").split("(")[0].trim();
const isMethod = (text) => /\(/.test(String(text ?? ""));

/** The id of the class diagram a map was made from: classes for classes-map. */
export const diagramOf = (mapId) => (mapId.endsWith(MAP_SUFFIX) ? mapId.slice(0, -MAP_SUFFIX.length) : null);

/** The group ids of a class diagram, in order. */
export const groupsOf = (diagram) => (diagram?.reveal ?? []).map((g) => g.id);

/** A group's label, or null. */
export const groupLabel = (diagram, group) => (diagram?.reveal ?? []).find((g) => g.id === group)?.label ?? null;

/**
 * What a stage changed in a class diagram: {lit, tags}. lit holds the classes it brings and the classes it adds a member to;
 * tags, by class, "new" for a class it brings, else "+ name" for the methods it adds (at most two names, then "+N"). The
 * first group is the design before any stage: every class it holds is lit and nothing is tagged.
 */
export function stageChange(diagram, group) {
  const nodes = diagram?.network?.nodes ?? [];
  const first = groupsOf(diagram)[0];
  const lit = [];
  const tags = new Map();
  for (const node of nodes) {
    const own = node.reveal ?? first;
    if (group === first) {
      if (own === first) lit.push(node.id);
      continue;
    }
    if (own === group) {
      lit.push(node.id);
      tags.set(node.id, NEW_WORD);
      continue;
    }
    if (own !== first && groupsOf(diagram).indexOf(own) > groupsOf(diagram).indexOf(group)) continue;
    const added = (node.compartments ?? []).flatMap((c) => c.lines ?? []).filter((l) => l.reveal === group && typeof l.text === "string");
    if (!added.length) continue;
    lit.push(node.id);
    const names = added.filter((l) => isMethod(l.text)).map((l) => methodName(l.text));
    if (names.length) tags.set(node.id, `+ ${names.slice(0, MOST_NAMES).join(" · ")}${names.length > MOST_NAMES ? ` +${names.length - MOST_NAMES}` : ""}`);
  }
  return { lit, tags };
}

/**
 * The map with one class opened: its compartments from the class diagram, with only the lines of the groups taught (a set of
 * group ids; a line with no reveal is the first group's), and its title saying so. Null when the class diagram has no such
 * class.
 */
export function openedFigure(mapFigure, diagram, nodeId, taught) {
  const full = (diagram?.network?.nodes ?? []).find((n) => n.id === nodeId);
  if (!full) return null;
  const first = groupsOf(diagram)[0];
  const out = structuredClone(mapFigure);
  const node = out.network.nodes.find((n) => n.id === nodeId);
  if (!node) return null;
  const compartments = (full.compartments ?? [])
    .map((c) => ({ ...c, lines: (c.lines ?? []).filter((l) => taught.has(l.reveal ?? first)).map(({ reveal, ...l }) => l) }))
    .filter((c) => c.lines.length);
  if (compartments.length) node.compartments = compartments;
  out.title = `${node.label ?? node.id}, opened`;
  delete out.caption;
  return out;
}

/** The map titled for a stage's change: the group's label, capitalised, or the map's own title. */
export function changeFigure(mapFigure, diagram, group) {
  const label = groupLabel(diagram, group);
  if (!label || group === groupsOf(diagram)[0]) return mapFigure;
  return { ...mapFigure, title: label.charAt(0).toUpperCase() + label.slice(1) };
}

/**
 * The classes a lit map keeps bright: the lit classes and, around a class opened, the classes it has a line to. Null when no
 * class is lit (a line or a word lit alone fades nothing).
 */
export function kept(resolved, lit, opened = null) {
  const nodes = new Set((resolved?.parts ?? []).filter((p) => p.kind === "node").map((p) => p.key));
  const keep = new Set([...(lit ?? [])].filter((k) => nodes.has(k)));
  if (!keep.size) return null;
  if (opened) {
    for (const p of resolved.parts) if (p.kind === "edge" && (p.hangs ?? []).includes(opened)) for (const end of p.hangs) keep.add(end);
  }
  return keep;
}

/**
 * A lit class map drawn with the rest faded: a class not kept, and a line with no kept end. Returns a Laid with the same base.
 */
export function focused(laid, keep, resolved) {
  if (!keep) return laid;
  const parts = new Map((resolved?.parts ?? []).map((p) => [p.key, p]));
  const fades = (key) => {
    const part = parts.get(key);
    if (!part) return false;
    if (part.kind === "node") return !keep.has(key);
    if (part.kind === "edge") return !(part.hangs ?? []).some((end) => keep.has(end));
    return false;
  };
  const items = laid.items.map((it) => (fades(it.part) ? { ...it, fade: true } : it));
  return { ...laid, items, base: laid.base ?? laid };
}

/**
 * The laid map drawn for a change: what it didn't touch faded (a line fades when either of its ends does), and each tag a small
 * pill in the accent on the top edge of its class, at the right. Returns a Laid with the same base.
 */
export function changed(laid, change, resolved, { measure = shippedMeasure } = {}) {
  if (!change) return laid;
  const lit = new Set(change.lit);
  const parts = new Map((resolved?.parts ?? []).map((p) => [p.key, p]));
  const fades = (key) => {
    const part = parts.get(key);
    if (!part || part.kind === "title") return false;
    if (part.kind === "node") return !lit.has(key);
    if (part.kind === "edge") return (part.hangs ?? []).some((end) => !lit.has(end));
    return false;
  };
  const items = laid.items.map((it) => (fades(it.part) ? { ...it, fade: true } : it));
  const size = 13;
  for (const [key, text] of change.tags ?? []) {
    const box = laid.parts?.[key]?.box;
    if (!box) continue;
    const dims = measure.text(text, { font: "sketch", size });
    const w = dims.w + 16;
    const h = dims.h + 6;
    const y = box[1] - h + 6;
    // At the box's top right, else its top left or middle, wherever no line's words or other tag stand.
    const clear = (x) => !items.some((it) => it.part !== key && (it.t === "text" || String(it.part).endsWith(TAG_SUFFIX)) && it.x < x + w + 4 && it.x + (it.w ?? 0) > x - 4 && it.y < y + h + 2 && it.y + (it.h ?? 0) > y - 2);
    const spots = [box[0] + box[2] - w - 10, box[0] + 10, box[0] + (box[2] - w) / 2];
    const x = spots.find(clear) ?? spots[0];
    const part = `${key}${TAG_SUFFIX}`;
    items.push({ t: "box", part, x, y, w, h, shape: "round", fill: "accent", stroke: "accent", sketch: true, role: "box" });
    items.push({ t: "text", part, x: x + 8, y: y + 3, w: dims.w, h: dims.h, text, size, font: "sketch", color: "accent", align: "left", role: "words" });
  }
  return { ...laid, items, base: laid.base ?? laid };
}
