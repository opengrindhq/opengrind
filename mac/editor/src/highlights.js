// Whole-line highlights that Swift places: failing lines after a test run ("error"), or a
// line the interviewer is talking about ("info").

import { RangeSetBuilder, StateEffect, StateField } from "@codemirror/state";
import { Decoration, EditorView, GutterMarker, gutterLineClass } from "@codemirror/view";

/** Highlight kinds and the CSS class each one adds to its line and line number. */
export const HIGHLIGHT_KINDS = Object.freeze({ error: "cm-opengrind-error", info: "cm-opengrind-info" });

const lineDecorations = Object.fromEntries(
  Object.entries(HIGHLIGHT_KINDS).map(([kind, cls]) => [kind, Decoration.line({ class: cls, kind })]),
);

class LineNumberClass extends GutterMarker {
  constructor(elementClass) {
    super();
    this.elementClass = elementClass;
  }
  eq(other) {
    return other.elementClass === this.elementClass;
  }
}

const gutterMarkers = Object.fromEntries(
  Object.entries(HIGHLIGHT_KINDS).map(([kind, cls]) => [kind, new LineNumberClass(cls)]),
);

/**
 * Replaces every highlight of `kind` with highlights on `lines` (1-based).
 * Value: `{kind: "error" | "info", lines: number[]}`.
 */
export const setHighlights = StateEffect.define();

/** Removes the highlights of one kind, or of every kind when the value is `null`. */
export const clearHighlights = StateEffect.define();

/**
 * Throws a TypeError naming the accepted values unless `kind` is a highlight kind.
 * @param {unknown} kind
 * @returns {string}
 */
export function checkHighlightKind(kind) {
  if (typeof kind !== "string" || !Object.hasOwn(HIGHLIGHT_KINDS, kind)) {
    throw new TypeError(
      `unknown highlight kind ${JSON.stringify(kind)}; expected one of ${Object.keys(HIGHLIGHT_KINDS).join(", ")}`,
    );
  }
  return kind;
}

const notKind = (kind) => (_from, _to, decoration) => decoration.spec.kind !== kind;

// True when the changes remove the whole line starting at `pos` in the old document, its
// line break included. Plain position mapping would slide that line's highlight onto the
// line below, which never had the problem.
function lineDeleted(changes, oldDoc, pos) {
  const line = oldDoc.lineAt(pos);
  const hasBreakAfter = line.to < oldDoc.length;
  let deleted = false;
  changes.iterChangedRanges((fromA, toA) => {
    if (hasBreakAfter ? fromA <= line.from && toA > line.to : fromA < line.from && toA >= line.to) deleted = true;
  });
  return deleted;
}

/**
 * Holds the line highlights. They move with their lines as the candidate edits, so a
 * highlight placed after a test run stays on the right line when code is inserted above.
 */
export const highlightField = StateField.define({
  create: () => Decoration.none,

  update(highlights, tr) {
    if (tr.docChanged) {
      const oldDoc = tr.startState.doc;
      const doc = tr.state.doc;
      highlights = highlights
        .update({ filter: (from) => !lineDeleted(tr.changes, oldDoc, from) })
        .map(tr.changes)
        // A line decoration must sit at a line start. Edits that join lines can map one
        // into the middle of a line; such a highlight no longer names a line, so drop it.
        .update({ filter: (from) => doc.lineAt(from).from === from });
    }
    for (const effect of tr.effects) {
      if (effect.is(setHighlights)) {
        const { kind, lines } = effect.value;
        const doc = tr.state.doc;
        const valid = [...new Set(lines)]
          .filter((n) => Number.isInteger(n) && n >= 1 && n <= doc.lines)
          .sort((a, b) => a - b);
        highlights = highlights.update({
          filter: notKind(kind),
          add: valid.map((n) => lineDecorations[kind].range(doc.line(n).from)),
          sort: true,
        });
      } else if (effect.is(clearHighlights)) {
        highlights = effect.value === null ? Decoration.none : highlights.update({ filter: notKind(effect.value) });
      }
    }
    return highlights;
  },

  provide: (field) => [
    EditorView.decorations.from(field),
    gutterLineClass.compute([field], (state) => {
      const builder = new RangeSetBuilder();
      for (let cursor = state.field(field).iter(); cursor.value; cursor.next()) {
        builder.add(cursor.from, cursor.from, gutterMarkers[cursor.value.spec.kind]);
      }
      return builder.finish();
    }),
  ],
});

/**
 * The highlighted line numbers of one kind, ascending.
 * @param {import("@codemirror/state").EditorState} state
 * @param {string} kind
 * @returns {number[]}
 */
export function highlightedLines(state, kind) {
  const lines = [];
  for (let cursor = state.field(highlightField).iter(); cursor.value; cursor.next()) {
    if (cursor.value.spec.kind === kind) lines.push(state.doc.lineAt(cursor.from).number);
  }
  return [...new Set(lines)];
}

