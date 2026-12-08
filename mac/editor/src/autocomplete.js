// The Autocomplete switch: a list of words from the open document(s) and the language's keywords,
// and nothing that knows what a name is (no types, no members), no snippet that writes code.
// Off, none of this is in the editor. No DOM here beyond what CodeMirror makes, so it is tested in Node
// (test/autocomplete.test.mjs). See docs/mac/modules/editor.md.

import { acceptCompletion, autocompletion, closeCompletion, completionKeymap, ifNotIn, selectedCompletion } from "@codemirror/autocomplete";
import { Prec } from "@codemirror/state";
import { keymap } from "@codemirror/view";

/** The language data a language's keywords are kept under (`languages.js` sets it). Each is a completion source. */
export const KEYWORD_SOURCES = "opengrindKeywordSources";

// A word: letters, digits, `_` and `$`, in any script.
const WORD = /[\p{L}\p{N}_$]+/gu;
const WORD_BEFORE = /[\p{L}\p{N}_$]+$/u;
const WORD_ALL = /^[\p{L}\p{N}_$]*$/u;

// Where nothing is suggested: inside a comment or a string, whichever language's tree names them.
const QUIET_IN = ["String", "StringLiteral", "FormatString", "TemplateString", "RawString", "CharLiteral", "CharacterLiteral","Comment", "LineComment", "BlockComment", "QuotedIdentifier"];

/** Fewest letters typed before the list opens by itself; Ctrl-Space opens it at any length. */
export const MIN_TYPED = 2;
/** Shortest word that is offered: a one-letter name is no help to complete. */
const MIN_WORD = 3;

/**
 * A completion source for a language's keywords.
 * @param {string[]} words
 */
export function keywordSource(words) {
  const options = words.map((label) => ({ label, type: "keyword" }));
  return (context) => {
    const typed = context.matchBefore(WORD_BEFORE);
    if (!typed && !context.explicit) return null;
    if (typed && typed.to - typed.from < MIN_TYPED && !context.explicit) return null;
    return { from: typed ? typed.from : context.pos, options, validFor: WORD_ALL };
  };
}

const counts = new WeakMap();

/** How often each word of a document of at least MIN_WORD letters appears in it; kept per document, which is immutable. */
function wordCounts(doc) {
  let found = counts.get(doc);
  if (!found) {
    found = new Map();
    for (const word of doc.toString().match(WORD) ?? []) {
      if ([...word].length < MIN_WORD) continue;
      found.set(word, (found.get(word) ?? 0) + 1);
    }
    counts.set(doc, found);
  }
  return found;
}

/**
 * A completion source for the words of the open document, and of the project's other files when there are some.
 * The word being typed is not offered to itself: it is only there when something else spells it.
 * @param {() => Iterable<import("@codemirror/state").Text>} [others] The project's other documents.
 */
export function wordSource(others = () => []) {
  return (context) => {
    const typed = context.matchBefore(WORD_BEFORE);
    if (!typed && !context.explicit) return null;
    if (typed && typed.to - typed.from < MIN_TYPED && !context.explicit) return null;
    const from = typed ? typed.from : context.pos;
    const total = new Map();
    for (const doc of [context.state.doc, ...others()]) {
      for (const [word, n] of wordCounts(doc)) total.set(word, (total.get(word) ?? 0) + n);
    }
    // The whole word under each cursor, not only the part typed so far: with several cursors, a fragment typed at the others is no word
    // of the document either. A word spelled only where a cursor is, is being typed, and is not offered to itself.
    const under = new Map();
    for (const range of context.state.selection.ranges) {
      const line = context.state.doc.lineAt(range.head);
      const before = WORD_BEFORE.exec(line.text.slice(0, range.head - line.from))?.[0] ?? "";
      const after = /^[\p{L}\p{N}_$]*/u.exec(line.text.slice(range.head - line.from))[0];
      const word = before + after;
      if (word) under.set(word, (under.get(word) ?? 0) + 1);
    }
    for (const [word, n] of under) if ((total.get(word) ?? 0) <= n) total.delete(word);
    const options = [];
    for (const word of total.keys()) options.push({ label: word, type: "text" });
    return { from, options, validFor: WORD_ALL };
  };
}

/**
 * Asks each source the language gives, then the words.
 * @param {() => Iterable<import("@codemirror/state").Text>} others
 */
export function completionSources(others = () => []) {
  const words = wordSource(others);
  const quiet = (source) => ifNotIn(QUIET_IN, source);
  return [
    quiet((context) => {
      // The language at the cursor: a Markdown file's fenced block is its own, and has none of these.
      const list = context.state.languageDataAt(KEYWORD_SOURCES, context.pos).flat();
      for (const source of list) {
        const result = source(context);
        if (result) return result;
      }
      return null;
    }),
    quiet(words),
  ];
}

/**
 * Enter accepts the chosen suggestion, unless the word before the cursor is already that very word: then it closes the list and
 * lets Enter make its newline (`return` typed in full and Enter must not swallow the line break).
 * @param {import("@codemirror/view").EditorView} view
 */
export function acceptUnlessTyped(view) {
  const chosen = selectedCompletion(view.state);
  if (!chosen) return false;
  const head = view.state.selection.main.head;
  const line = view.state.doc.lineAt(head);
  const word = WORD_BEFORE.exec(line.text.slice(0, head - line.from))?.[0];
  if (word === chosen.label) {
    closeCompletion(view);
    return false;
  }
  return acceptCompletion(view);
}

/**
 * The completion list, with Tab accepting as Enter does (CodeMirror binds only Enter). The keys are CodeMirror's own (arrows, Esc,
 * Ctrl-Space) but for Enter, and act only while the list is open, so the room's keys (⌘↩) and Vim's are never in their way.
 * @param {() => Iterable<import("@codemirror/state").Text>} [others] The project's other files' documents.
 */
export function autocompleteExtension(others = () => []) {
  return [
    autocompletion({
      override: completionSources(others),
      activateOnTyping: true,
      icons: false,
      defaultKeymap: false,
    }),
    // Tab indents when there is no list: acceptCompletion lets it through then.
    Prec.highest(
      keymap.of([
        ...completionKeymap.filter((binding) => binding.key !== "Enter"),
        { key: "Enter", run: acceptUnlessTyped },
        { key: "Tab", run: acceptCompletion },
      ]),
    ),
  ];
}
