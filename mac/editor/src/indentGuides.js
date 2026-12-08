// Indent guides: a 1 px line at each indent level, so nesting reads at a glance at interview
// font sizes. Drawn as background gradients on line decorations rather than extra DOM, so
// they cost nothing in layout and never take the cursor or the selection.
//
// The same decoration gives a long line a hanging indent: with line wrapping on, the rest of
// a wrapped line starts one level past the line's own indent instead of at the left edge, so
// it stays inside its block.

import { getIndentUnit } from "@codemirror/language";
import { RangeSetBuilder } from "@codemirror/state";
import { Decoration, ViewPlugin } from "@codemirror/view";

/** Columns per indent level by default; the editor's indent setting (2 or 4) is the state's indent unit. */
const DEFAULT_UNIT = 4;

/** The indent of a line in columns, a tab counting as one unit; null for a blank line. */
export function indentColumns(text, unit = DEFAULT_UNIT) {
  let columns = 0;
  for (const char of text) {
    if (char === " ") columns += 1;
    else if (char === "\t") columns += unit;
    else return columns;
  }
  return null;
}

/**
 * Indent levels for lines `from`…`to` (1-based) of `doc`. A blank line takes the smaller
 * level of the nearest non-blank lines above and below, so a guide runs unbroken through an
 * empty line inside a block and stops at one after it.
 * @param {{lines: number, line: (n: number) => {text: string}}} doc
 */
export function indentLevels(doc, from, to, unit = DEFAULT_UNIT) {
  const level = (n) => {
    const columns = indentColumns(doc.line(n).text, unit);
    return columns === null ? null : Math.floor(columns / unit);
  };
  const nearest = (n, step) => {
    for (let i = n + step, seen = 0; i >= 1 && i <= doc.lines && seen < 200; i += step, seen++) {
      const found = level(i);
      if (found !== null) return found;
    }
    return 0;
  };
  const levels = [];
  for (let n = from; n <= to; n++) {
    const own = level(n);
    levels.push(own ?? Math.min(nearest(n, -1), nearest(n, 1)));
  }
  return levels;
}

const cache = new Map();

/** Where the rest of a wrapped line starts, in columns: one level past the line's own indent. */
export function hangColumns(text, unit = DEFAULT_UNIT) {
  const columns = indentColumns(text, unit);
  return columns === null ? 0 : columns + unit;
}

/**
 * A line decoration drawing `levels` guides, at the middle of each level's first column, and
 * wrapping the line `hang` columns in. The guides sit on the padding box, so the padding that
 * makes the hang doesn't move them.
 */
function lineDecoration(levels, hang, unit) {
  const key = `${levels}:${hang}:${unit}`;
  if (!cache.has(key)) {
    const images = [];
    const positions = [];
    for (let k = 0; k < levels; k++) {
      images.push("linear-gradient(var(--opengrind-indent-guide), var(--opengrind-indent-guide))");
      positions.push(`calc(${k * unit + 0.5}ch) 0`);
    }
    const guides =
      levels > 0
        ? `background-image: ${images.join(", ")}; background-size: 1px 100%; ` +
          `background-repeat: no-repeat; background-position: ${positions.join(", ")};`
        : "";
    const wrap = hang > 0 ? `padding-left: ${hang}ch; text-indent: -${hang}ch;` : "";
    cache.set(key, Decoration.line({ attributes: { style: guides + wrap } }));
  }
  return cache.get(key);
}

function build(view) {
  const builder = new RangeSetBuilder();
  const doc = view.state.doc;
  const unit = getIndentUnit(view.state) || DEFAULT_UNIT;
  for (const { from, to } of view.visibleRanges) {
    const first = doc.lineAt(from).number;
    const last = doc.lineAt(to).number;
    const levels = indentLevels(doc, first, last, unit);
    for (let n = first; n <= last; n++) {
      const line = doc.line(n);
      const level = levels[n - first];
      const hang = hangColumns(line.text, unit);
      if (level > 0 || hang > 0) builder.add(line.from, line.from, lineDecoration(level, hang, unit));
    }
  }
  return builder.finish();
}

export const indentGuides = ViewPlugin.fromClass(
  class {
    constructor(view) {
      this.decorations = build(view);
    }
    update(update) {
      const unitChanged = getIndentUnit(update.startState) !== getIndentUnit(update.state);
      if (update.docChanged || update.viewportChanged || unitChanged) this.decorations = build(update.view);
    }
  },
  { decorations: (plugin) => plugin.decorations },
);
