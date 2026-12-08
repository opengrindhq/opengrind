// Marks: a figure's or a cue's marks, their ids and their caps (package P3), by formats/figure.json marks.

import { figure as RULES } from "./formats.js";
import { BRACES } from "./values.js";

const KEPT = new Set(RULES.identity.kept);
const ID_MOST = RULES.limits.names.id;

/** The kinds of mark, each with its targets, text, needsText, keeps and to (figure.json marks). */
export const KINDS = Object.fromEntries(RULES.closed.mark.map((kind) => [kind, RULES.marks[kind]]));

/** A mark's id from its text: figure.json identity.markId. */
export function markId(text) {
  let s = (text ?? "").replace(BRACES, "").toLowerCase().replace(/[^a-z0-9]+/g, "-").replace(/^-+|-+$/g, "");
  if (!s || /^[0-9]/.test(s) || KEPT.has(s)) s = `m-${s}`;
  return s.slice(0, ID_MOST).replace(/-+$/, "");
}

/**
 * The id a mark takes when none is written: its kind's id row. A pointer takes its text; a highlight
 * its tone. Kinds that add up take their kind and a count, after the ids already taken.
 */
export function idFor(mark, taken) {
  if (mark.id) return mark.id;
  if (mark.kind === "pointer") return markId(mark.text ?? mark.words ?? "");
  if (mark.kind === "highlight") return markId(mark.tone ?? "accent");
  for (let n = 1; ; n++) {
    const id = `${mark.kind}-${n}`;
    if (!taken.has(id)) return id;
  }
}

/**
 * A figure's marks after one more is set: the same id on the same figure replaces the old one, in its
 * place; when a kind holds more than it keeps, the oldest of that kind goes. Returns {marks, gone}.
 */
export function setMark(marks, mark) {
  const at = marks.findIndex((m) => m.id === mark.id);
  // A mark set again is set now: it goes last, as the reference keeps it, so it is the newest when its kind is full.
  let out = at >= 0 ? [...marks.filter((_, i) => i !== at), mark] : [...marks, mark];
  const gone = [];
  const keeps = KINDS[mark.kind]?.keeps ?? Infinity;
  // keeps counts only the marks cues set: a mark written with its figure is never taken off for a cue's (marks.about).
  while (out.filter((m) => m.kind === mark.kind && !m.stored).length > keeps) {
    const oldest = out.find((m) => m.kind === mark.kind && !m.stored);
    gone.push(oldest.id);
    out = out.filter((m) => m !== oldest);
  }
  return { marks: out, gone };
}
