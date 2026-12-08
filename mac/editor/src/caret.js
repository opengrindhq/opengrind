// Where the caret goes when code is loaded: a starter opens where its code goes, a kept draft at its end.

import { ensureSyntaxTree } from "@codemirror/language";
import { EditorSelection } from "@codemirror/state";

// The nodes that hold a function's statements, in each language's tree, and the nodes they belong to.
const BODY = new Set(["Block", "CompoundStatement", "ConstructorBody", "Body"]);
const FUNCTION = /Function|Method|Constructor|Lambda|Arrow/;

/** A function's body: its own braces (or Python's colon and block), not a class's or a loop's. */
function isFunctionBody(node) {
  return BODY.has(node.name) && node.parent !== null && FUNCTION.test(node.parent.name);
}

/**
 * Whether a blank line lies inside a function's body, between its first and last line, and not inside a comment.
 * @param {import("@lezer/common").Tree} tree
 * @param {{from: number, to: number}} line
 */
function blankInBody(tree, line) {
  for (let node = tree.resolveInner(line.from, 1); node; node = node.parent) {
    if (node.name.includes("Comment")) return false;
    if (isFunctionBody(node) && node.from < line.from && node.to > line.to) return true;
  }
  return false;
}

/**
 * The selection a fresh starter opens with: the first blank line inside a function body, at the end of its indentation; else
 * Python's first `pass` in a function, selected so typing replaces it; else the end of the code. SQL's starter ends where the
 * query goes (after `SELECT `), so it opens at the end.
 * @param {import("@codemirror/state").EditorState} state With the language's support in it.
 * @param {string} language
 * @returns {import("@codemirror/state").EditorSelection}
 */
export function starterSelection(state, language) {
  const end = EditorSelection.single(state.doc.length);
  if (language === "sql") return end;
  const tree = ensureSyntaxTree(state, state.doc.length, 500);
  if (!tree) return end;
  for (let n = 1; n <= state.doc.lines; n++) {
    const line = state.doc.line(n);
    if (line.text.trim() === "" && blankInBody(tree, line)) return EditorSelection.single(line.to);
  }
  let pass = null;
  tree.iterate({
    enter: (node) => {
      if (pass) return false;
      if (node.name === "PassStatement" && node.node.parent && isFunctionBody(node.node.parent)) {
        pass = EditorSelection.single(node.from, node.to);
        return false;
      }
      return undefined;
    },
  });
  return pass ?? end;
}

/**
 * Checks a caret request: "start" (a fresh starter), "end" (code of the person's own), a 1-based `{line, column}` (where they left
 * it), or undefined / null for the top of the document.
 * @param {unknown} caret
 */
export function checkCaret(caret) {
  if (caret === undefined || caret === null || caret === "start" || caret === "end") return caret ?? null;
  if (typeof caret === "object" && Number.isFinite(caret.line) && Number.isFinite(caret.column)) return { line: caret.line, column: caret.column };
  throw new TypeError(`caret must be "start", "end" or {line, column}, got ${JSON.stringify(caret)}`);
}

/**
 * The selection to load code with, for a checked caret request. A line or column past the code goes to the nearest place in it.
 * @param {import("@codemirror/state").EditorState} state
 * @param {string} language
 * @param {"start" | "end" | {line: number, column: number} | null} caret
 * @returns {import("@codemirror/state").EditorSelection}
 */
export function caretSelection(state, language, caret) {
  const doc = state.doc;
  if (caret === null) return EditorSelection.single(0);
  if (caret === "start") return starterSelection(state, language);
  if (caret === "end") return EditorSelection.single(doc.length);
  const line = doc.line(Math.min(Math.max(1, Math.trunc(caret.line)), doc.lines));
  const column = Math.min(Math.max(1, Math.trunc(caret.column)), line.length + 1);
  return EditorSelection.single(line.from + column - 1);
}
