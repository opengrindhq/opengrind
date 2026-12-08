// The board report's text for a model, from formats/sheet.json's words (package P3).
// At most `most` characters, oldest figures cut first; byte for byte the reference's report_text.
// sheet.json report.build and report.cut state the rule; this follows them line by line.

import { figure as FIGURE, sheet as SHEET } from "./formats.js";

const WORDS = SHEET.report;
const SLOT = /(?<!\{)\{([a-z_]+)\}(?!\})/g;
const length = (text) => [...text].length;

/** A sentence of sheet.json with its slots filled. */
export function filled(template, values) {
  return template.replace(SLOT, (whole, name) => (Object.hasOwn(values, name) ? String(values[name]) : whole));
}

/** A group's part of the shown list: its id, or partly when it shows only some of its parts. */
function shownGroup(group) {
  if (group.partsShown > 0 && group.partsShown < group.parts) return filled(WORDS.partly, { group: group.id, shown: group.partsShown, parts: group.parts });
  return group.id;
}

const VALUES = WORDS.valuesOf;

/** The value at a JSON pointer of a figure, or undefined. */
function at(figure, pointer) {
  let node = figure;
  for (const step of pointer.split("/").slice(1)) {
    if (node === null || typeof node !== "object") return undefined;
    node = Array.isArray(node) ? node[Number(step)] : node[step];
  }
  return node;
}

/** A path before its last step: the row, strip or list a part is in. */
const holder = (path) => path.slice(0, path.lastIndexOf("/"));

/**
 * A figure's values on view in short (sheet.json report.valuesOf): {values, count}, or {} with none. resolved is the figure's
 * resolution and shown the part keys on view. The part count of a whole figure is shown = every key.
 */
export function valuesOf(resolved, shown) {
  let text = "";
  let count = 0;
  let last = null;
  for (const part of resolved.parts) {
    const template = VALUES.of[part.kind];
    if (template === undefined || (shown && !shown.has(part.key))) continue;
    const value = at(resolved.figure, part.path);
    const fields = typeof value === "string" ? { text: value } : value && typeof value === "object" && !Array.isArray(value) ? value : null;
    if (!fields) continue;
    let missing = false;
    const written = template.replace(SLOT, (whole, name) => {
      const v = fields[name];
      if (typeof v !== "string" || v === "") missing = true;
      return typeof v === "string" ? v : "";
    });
    if (missing) continue;
    if (last) text += holder(last.path) !== holder(part.path) ? VALUES.rows : VALUES.close[part.kind] !== undefined && last.kind === part.kind ? VALUES.close[part.kind] : VALUES.apart;
    text += written;
    count += 1;
    last = part;
  }
  if (!count) return {};
  const chars = [...text];
  return { values: chars.length > VALUES.most ? `${chars.slice(0, VALUES.most - 1).join("")}…` : text, count };
}

/** One mark of a figure's line: its id, where it is, its words; hidden around it. */
function markOf(mark) {
  const where = { id: mark.id, at: mark.at.join(WORDS.atJoin), ...(mark.to !== undefined ? { to: mark.to } : {}) };
  let out = filled(mark.to !== undefined ? WORDS.markTo : WORDS.mark, where);
  if (mark.words !== undefined) out += filled(WORDS.markWords, { words: mark.words });
  return mark.hidden ? filled(WORDS.hidden, { mark: out }) : out;
}

const isShown = (group) => group.shown || group.partsShown > 0;
const hasLeft = (group) => !group.shown || group.partsShown < group.parts;

/** One figure's full line. */
function lineOf(figure) {
  if (figure.gone) return filled(WORDS.gone, { id: figure.id });
  const values = { id: figure.id, form: figure.form, style: figure.style ?? "", title: figure.title };
  let line = filled(figure.style ? WORDS.styled : WORDS.figure, values);
  if (figure.illustration) line += WORDS.illustration;
  const shown = figure.groups.filter(isShown);
  if (shown.length) line += filled(WORDS.shown, { groups: shown.map(shownGroup).join(WORDS.join) });
  const next = figure.groups.find(hasLeft);
  line += next ? filled(WORDS.next, { group: next.id }) : WORDS.all;
  if (figure.values !== undefined) line += filled(WORDS.values, { values: figure.values });
  if (figure.marks.length) line += filled(WORDS.marks, { marks: figure.marks.map(markOf).join(WORDS.join) });
  return line;
}

/**
 * @param {object} report a Report without its text
 * @returns {string}
 */
export function reportText(report) {
  const figures = report.figures ?? [];
  if (!figures.length) return WORDS.empty;
  const lines = figures.map(lineOf);
  const top = [WORDS.head];
  if (report.focus) top.push(filled(WORDS.focus, { id: report.focus }));
  // The marks the last reply took off for age (figure.json marks.ageing), so the model doesn't talk about them.
  if (report.aged?.length) {
    const marks = report.aged.map((a) => filled(WORDS.agedMark, { id: a.id, figure: a.figure })).join(WORDS.join);
    top.push(filled(WORDS.aged, { replies: FIGURE.marks.ages, marks }));
  }
  let dropped = 0;
  const text = () => [...top, ...(dropped ? [filled(WORDS.dropped, { count: dropped })] : []), ...lines.slice(dropped)].join("\n");
  // Over the budget the aged list folds to its count first, so the figure lines stay (sheet.json report.cut).
  if (report.aged?.length && length(text()) > WORDS.most) top[top.length - 1] = filled(WORDS.agedCount, { replies: FIGURE.marks.ages, count: report.aged.length });
  for (let i = 0; i < lines.length && length(text()) > WORDS.most; i++) lines[i] = filled(WORDS.short, { id: figures[i].id, form: figures[i].form, count: figures[i].count ?? 0, marks: figures[i].marks.length });
  while (dropped < lines.length && length(text()) > WORDS.most) dropped += 1;
  const out = [...text()];
  return out.length > WORDS.most ? `${out.slice(0, WORDS.most - 1).join("")}…` : out.join("");
}
