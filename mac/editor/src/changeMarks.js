// Marks in the gutter for what the person changed in a project file since the room started: a bar on lines added and on lines
// changed, and a notch where lines were deleted. The app passes each file's starting text with the project (`openProject`); a
// file with no start is new, so every line of it is added. A single document has no start and no marks. `lineMarks` has no DOM
// and is tested in Node (test/changeMarks.test.mjs).

import { Chunk } from "@codemirror/merge";
import { RangeSetBuilder, StateEffect, StateField, Text } from "@codemirror/state";
import { EditorView, GutterMarker, gutter } from "@codemirror/view";

/** The diff gives up on precision past this many changed characters in a range, so a file pasted over whole stays quick. */
const DIFF_CONFIG = { scanLimit: 500 };

/**
 * The file's start: its text when the room opened, null for a file the person made, undefined for no start at all (no marks).
 * @type {import("@codemirror/state").StateEffectType<string | null | undefined>}
 */
export const setChangeStart = StateEffect.define();

/**
 * How each line of `doc` differs from `start`: lines added, lines changed, and the lines a deletion sits just above (the last
 * line when it was at the end). A line is marked once; a deletion next to an added or changed line leaves it as it was.
 * @param {Text | null | undefined} start
 * @param {Text} doc
 * @param {readonly Chunk[]} [chunks] Already worked out for these two texts.
 * @returns {Map<number, "added" | "modified" | "deleted">} 1-based line -> mark.
 */
export function lineMarks(start, doc, chunks) {
  const marks = new Map();
  if (start === undefined) return marks;
  if (start === null) {
    for (let n = 1; n <= doc.lines; n++) marks.set(n, "added");
    return marks;
  }
  const deletedAbove = (line) => {
    if (!marks.has(line)) marks.set(line, "deleted");
  };
  for (const chunk of chunks ?? Chunk.build(start, doc, DIFF_CONFIG)) {
    if (chunk.fromB === chunk.toB) {
      deletedAbove(doc.lineAt(Math.min(chunk.fromB, doc.length)).number);
      continue;
    }
    const firstB = doc.lineAt(chunk.fromB).number;
    const lastB = doc.lineAt(chunk.endB).number;
    if (chunk.fromA === chunk.toA) {
      for (let n = firstB; n <= lastB; n++) marks.set(n, "added");
      continue;
    }
    // A chunk joins changes close together, so its lines are matched up again: lines only added are added, lines that replace
    // others are changed, and lines only removed leave a notch.
    const a = start.sliceString(start.lineAt(chunk.fromA).from, chunk.endA).split("\n");
    const b = doc.sliceString(doc.line(firstB).from, chunk.endB).split("\n");
    for (const run of lineRuns(a, b)) {
      if (run.added === 0) {
        deletedAbove(Math.min(firstB + run.atB, doc.lines));
        continue;
      }
      const kind = run.removed > 0 ? "modified" : "added";
      for (let i = 0; i < run.added; i++) marks.set(firstB + run.atB + i, kind);
    }
  }
  return marks;
}

/** Past this many line pairs a chunk isn't matched line by line: all its new lines are changed. */
const MATCH_LIMIT = 250_000;

/**
 * The stretches where `b` differs from `a`, by whole lines: where each starts in `b` (0-based), and how many lines it adds and
 * removes. The longest common run of lines is kept.
 * @param {string[]} a
 * @param {string[]} b
 * @returns {{atB: number, added: number, removed: number}[]}
 */
export function lineRuns(a, b) {
  if (a.length * b.length > MATCH_LIMIT) return [{ atB: 0, added: b.length, removed: a.length }];
  // Longest common subsequence lengths of the suffixes.
  const width = b.length + 1;
  const table = new Uint32Array((a.length + 1) * width);
  for (let i = a.length - 1; i >= 0; i--) {
    for (let j = b.length - 1; j >= 0; j--) {
      table[i * width + j] = a[i] === b[j] ? table[(i + 1) * width + j + 1] + 1 : Math.max(table[(i + 1) * width + j], table[i * width + j + 1]);
    }
  }
  const runs = [];
  let run = null;
  const open = (j) => (run ??= { atB: j, added: 0, removed: 0 });
  let i = 0;
  let j = 0;
  while (i < a.length || j < b.length) {
    if (i < a.length && j < b.length && a[i] === b[j]) {
      if (run) runs.push(run);
      run = null;
      i++;
      j++;
    } else if (j < b.length && (i === a.length || table[i * width + j + 1] >= table[(i + 1) * width + j])) {
      open(j).added++;
      j++;
    } else {
      open(j).removed++;
      i++;
    }
  }
  if (run) runs.push(run);
  return runs;
}

/** The start as a Text, or null or undefined as given. */
function startText(value) {
  if (value === null || value === undefined) return value;
  if (typeof value !== "string") throw new TypeError(`a file's start must be a string or null, got ${typeof value}`);
  return Text.of(value.split(/\r\n?|\n/));
}

/** The file's start and the changed chunks against it, kept up to date as the file is edited. */
const changeField = StateField.define({
  create: () => ({ start: undefined, chunks: [] }),
  update(value, tr) {
    for (const effect of tr.effects) {
      if (!effect.is(setChangeStart)) continue;
      const start = startText(effect.value);
      return { start, chunks: start ? Chunk.build(start, tr.newDoc, DIFF_CONFIG) : [] };
    }
    if (!tr.docChanged || !value.start) return value;
    return { start: value.start, chunks: Chunk.updateB(value.chunks, value.start, tr.newDoc, tr.changes, DIFF_CONFIG) };
  },
});

/** The marks a state shows now, by line; empty without a start. */
export function changeMarksOf(state) {
  const value = state.field(changeField, false);
  if (!value || value.start === undefined) return new Map();
  return lineMarks(value.start, state.doc, value.start === null ? undefined : value.chunks);
}

class ChangeMarker extends GutterMarker {
  constructor(kind) {
    super();
    this.kind = kind;
    this.elementClass = `og-change-${kind}`;
  }

  eq(other) {
    return other.kind === this.kind;
  }
}

const MARKERS = { added: new ChangeMarker("added"), modified: new ChangeMarker("modified"), deleted: new ChangeMarker("deleted") };

const changeGutter = gutter({
  class: "og-change-gutter",
  markers(view) {
    const { start, chunks } = view.state.field(changeField);
    const builder = new RangeSetBuilder();
    if (start === undefined) return builder.finish();
    const doc = view.state.doc;
    const marks = lineMarks(start, doc, start === null ? undefined : chunks);
    for (const n of [...marks.keys()].sort((a, b) => a - b)) builder.add(doc.line(n).from, doc.line(n).from, MARKERS[marks.get(n)]);
    return builder.finish();
  },
});

/** The colours: green for added, amber for changed, red for deleted, as the app's file tree marks them. */
export const CHANGE_COLOURS = Object.freeze({
  light: Object.freeze({ added: "#2f9a47", modified: "#c27803", deleted: "#d4372c" }),
  dark: Object.freeze({ added: "#4cc764", modified: "#e8a93a", deleted: "#ff6f63" }),
});

// The bar sits in the line numbers' 22 px of clear space, so marks move no code.
const changeTheme = EditorView.baseTheme({
  ".cm-gutter.og-change-gutter": { width: "3px", marginLeft: "-15px", marginRight: "12px" },
  ".og-change-gutter .cm-gutterElement": { position: "relative" },
  // A marked error or info line keeps its one bar at the far left, not a second one here.
  ".og-change-gutter .cm-gutterElement.cm-opengrind-error, .og-change-gutter .cm-gutterElement.cm-opengrind-info": { boxShadow: "none" },
  "&light .og-change-added": { backgroundColor: CHANGE_COLOURS.light.added },
  "&dark .og-change-added": { backgroundColor: CHANGE_COLOURS.dark.added },
  "&light .og-change-modified": { backgroundColor: CHANGE_COLOURS.light.modified },
  "&dark .og-change-modified": { backgroundColor: CHANGE_COLOURS.dark.modified },
  // A notch on the line's top edge: lines were deleted just above it.
  ".og-change-deleted::after": {
    content: '""',
    position: "absolute",
    left: "0",
    top: "-4px",
    width: "0",
    height: "0",
    borderTop: "4px solid transparent",
    borderBottom: "4px solid transparent",
    borderLeft: "6px solid var(--og-change-deleted)",
  },
  "&light": { "--og-change-deleted": CHANGE_COLOURS.light.deleted },
  "&dark": { "--og-change-deleted": CHANGE_COLOURS.dark.deleted },
});

/** In every editor state: marks nothing until a start is set. */
export const changeMarks = [changeField, changeGutter, changeTheme];
