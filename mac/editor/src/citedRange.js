// The lines an assistant reply cited, marked when the candidate clicks the citation: a calm violet
// tint (the assistant's colour), not the red of an error. One range per file at most; it goes
// as soon as the candidate edits the file or moves the cursor out of the range.

import { RangeSetBuilder, StateEffect, StateField } from "@codemirror/state";
import { Decoration, EditorView, GutterMarker, gutterLineClass } from "@codemirror/view";

const CLASS = "cm-opengrind-cited";

const lineDecoration = Decoration.line({ class: CLASS });

class CitedNumber extends GutterMarker {
  elementClass = CLASS;
  eq(other) {
    return other instanceof CitedNumber;
  }
}

const gutterMarker = new CitedNumber();

/**
 * Marks lines `first` to `last` (1-based, inclusive; clamped to the document), replacing any
 * earlier mark. `null` clears it. Value: `{first: number, last: number} | null`.
 */
export const setCitedRange = StateEffect.define();

/** The marked lines, from Swift's or C#'s point of view: `[first, last]` or `null`. */
export function citedRange(state) {
  const marks = state.field(citedRangeField);
  let first = null;
  let last = null;
  for (let cursor = marks.iter(); cursor.value; cursor.next()) {
    const n = state.doc.lineAt(cursor.from).number;
    first = first === null ? n : Math.min(first, n);
    last = last === null ? n : Math.max(last, n);
  }
  return first === null ? null : [first, last];
}

/**
 * The 1-based lines `first`..`last` clamped to `doc`, or null when `first` is past its end: a
 * citation of lines the file no longer has marks nothing rather than its last line.
 */
export function clampLines(doc, first, last) {
  if ((Math.trunc(first) || 1) > doc.lines) return null;
  const clamp = (n) => Math.min(Math.max(1, Math.trunc(n) || 1), doc.lines);
  const from = clamp(first);
  const to = Math.max(clamp(last ?? first), from);
  return { first: from, last: to };
}

function build(doc, first, last) {
  const builder = new RangeSetBuilder();
  for (let n = first; n <= last; n += 1) builder.add(doc.line(n).from, doc.line(n).from, lineDecoration);
  return builder.finish();
}

/**
 * Holds the mark. Any edit clears it, since the cited text is no longer what was cited; so does
 * a cursor move by the candidate (a click or a key) that leaves the marked lines.
 */
export const citedRangeField = StateField.define({
  create: () => Decoration.none,

  update(marks, tr) {
    if (tr.docChanged) {
      marks = Decoration.none;
    } else if (marks.size > 0 && tr.selection && tr.isUserEvent("select")) {
      const range = citedRange(tr.startState);
      const line = tr.state.doc.lineAt(tr.state.selection.main.head).number;
      if (range && (line < range[0] || line > range[1])) marks = Decoration.none;
    }
    for (const effect of tr.effects) {
      if (!effect.is(setCitedRange)) continue;
      if (effect.value === null) {
        marks = Decoration.none;
      } else {
        const lines = clampLines(tr.state.doc, effect.value.first, effect.value.last);
        marks = lines ? build(tr.state.doc, lines.first, lines.last) : Decoration.none;
      }
    }
    return marks;
  },

  provide: (field) => [
    EditorView.decorations.from(field),
    gutterLineClass.compute([field], (state) => {
      const builder = new RangeSetBuilder();
      for (let cursor = state.field(field).iter(); cursor.value; cursor.next()) builder.add(cursor.from, cursor.from, gutterMarker);
      return builder.finish();
    }),
  ],
});

// The assistant's violet (the app's Palette.violet and violetFill), in the editor's light or dark.
const VIOLET = {
  light: { bar: "#7B3BD6", fill: "rgba(123, 59, 214, 0.10)" },
  // Brighter than the app's violetFill: on the dark editor that wash barely showed.
  dark: { bar: "#C09BFF", fill: "rgba(170, 120, 255, 0.26)" },
};

const citedTheme = EditorView.baseTheme(
  Object.fromEntries(
    Object.entries(VIOLET).flatMap(([appearance, { bar, fill }]) => [
      [`&${appearance} .cm-line.${CLASS}`, { backgroundColor: fill }],
      [`&${appearance} .cm-gutterElement.${CLASS}`, { color: bar, backgroundColor: fill, boxShadow: `inset 3px 0 0 ${bar}`, fontWeight: "600" }],
    ]),
  ),
);

/** The field and its look, for the editor's extensions. */
export const citedRangeExtension = [citedRangeField, citedTheme];
