// The editor itself and the API Swift drives it with.

import { closeBrackets } from "@codemirror/autocomplete";
import { history } from "@codemirror/commands";
import { bracketMatching, indentOnInput, indentUnit } from "@codemirror/language";
import { highlightSelectionMatches, openSearchPanel } from "@codemirror/search";
import { Compartment, EditorSelection, EditorState, Prec } from "@codemirror/state";
import {
  EditorView,
  crosshairCursor,
  drawSelection,
  dropCursor,
  highlightActiveLine,
  highlightActiveLineGutter,
  highlightSpecialChars,
  keymap,
  lineNumbers,
  rectangularSelection,
} from "@codemirror/view";
import { vim } from "@replit/codemirror-vim";

import { autocompleteExtension } from "./autocomplete.js";
import { caretSelection, checkCaret } from "./caret.js";
import { changeMarks, setChangeStart } from "./changeMarks.js";
import { citedRangeExtension, clampLines, setCitedRange } from "./citedRange.js";
import { DiffPane } from "./diffView.js";
import { ProjectDocuments } from "./documents.js";
import { matchRange } from "./find.js";
import { checkHighlightKind, clearHighlights, highlightField, setHighlights } from "./highlights.js";
import { indentGuides } from "./indentGuides.js";
import { editorBindings } from "./keys.js";
import { checkLanguage, languageForPath, languageSupport } from "./languages.js";
import { PreviewStore, createPreviewElement } from "./preview.js";
import { Reporter, selectedLines } from "./reporter.js";
import { ProjectSymbols } from "./symbolNav.js";
import { DEFAULT_ACCENT, FONT_SIZE, checkAccent, checkFontSize, checkThemeName, fontSizeExtension, themeExtension } from "./theme.js";

// Four spaces in every language by default, JavaScript included (the usual judges' default), or two from Settings. The app
// indents starter code by the same unit, or Tab and auto-indent would fight the template.
const INDENT_SIZES = [2, 4];

function checkIndentSize(size) {
  if (!INDENT_SIZES.includes(size)) throw new TypeError(`indent size must be 2 or 4, got ${JSON.stringify(size)}`);
  return size;
}

function indentExtension(size) {
  return [EditorState.tabSize.of(size), indentUnit.of(" ".repeat(size))];
}

/** `setCode`'s and `replaceCode`'s options: where the caret goes. */
function checkCodeOptions(options) {
  if (options === undefined || options === null) return { caret: null };
  if (typeof options !== "object") throw new TypeError(`options must be an object, got ${typeof options}`);
  return { caret: checkCaret(options.caret) };
}

/** `openProject`'s starts as a map from path to text, or null when there are none. */
function startsMap(starts) {
  if (starts === null || starts === undefined) return null;
  if (!Array.isArray(starts)) throw new TypeError(`starts must be an array of {path, code}, got ${typeof starts}`);
  const map = new Map();
  for (const file of starts) {
    if (typeof file?.path !== "string" || typeof file?.code !== "string") throw new TypeError(`a start must be {path, code}, got ${JSON.stringify(file)}`);
    map.set(file.path, file.code);
  }
  return map;
}

function checkBoolean(name, value) {
  if (typeof value !== "boolean") throw new TypeError(`${name} must be a boolean, got ${JSON.stringify(value)}`);
  return value;
}

/**
 * One CodeMirror editor plus the settings Swift controls. Settings live here rather than
 * only in the editor state because `setCode` builds a fresh state (to clear undo history)
 * and has to rebuild every compartment from them.
 *
 * It shows one document, or one file of a project at a time: a project keeps a state per file
 * (`ProjectDocuments`) and shows one with `view.setState`, so undo, cursor and scroll stay with
 * their file. Every message then carries the file's path.
 */
export class OpenGrindEditor {
  #view;
  #reporter;
  #post;
  #version = 0;
  #settings;
  /** Goes up whenever a setting changes, so a file that was off screen catches up when it is shown. */
  #settingsGeneration = 0;
  /** Null for a single document. */
  #project = null;
  #prefersDark;
  /** Markdown files shown as read text, and the element they show in. */
  #previews = new PreviewStore();
  #preview;
  /** What the read-mode element holds now: the file and its HTML. */
  #previewShown = { path: null, html: null };
  /** Go to definition, Find usages and the count lines, for a room with a file tree (symbolNav.js). */
  #symbols;
  /** Each project file's text when the room started (`openProject`'s `starts`), for the change marks and the diff; null without. */
  #starts = null;
  #diff;
  #compartments = {
    vim: new Compartment(),
    autocomplete: new Compartment(),
    language: new Compartment(),
    theme: new Compartment(),
    fontSize: new Compartment(),
    readOnly: new Compartment(),
    indent: new Compartment(),
  };

  /**
   * @param {object} options
   * @param {HTMLElement} options.parent Element the editor fills.
   * @param {(message: object) => void} options.post Delivers a message to Swift.
   * @param {MediaQueryList} options.prefersDark `(prefers-color-scheme: dark)`, for the "system" theme.
   * @param {object} [options.initial] Optional starting state; see `window.opengrindConfig` in docs/mac/modules/editor.md.
   * @param {(message: string) => void} [options.warn] Reports an unusable `initial` value.
   */
  constructor({ parent, post, prefersDark, initial = {}, warn = () => {} }) {
    this.#post = post;
    this.#prefersDark = prefersDark;
    this.#settings = { language: "python", theme: "system", accent: DEFAULT_ACCENT, fontSize: FONT_SIZE.default, vimMode: false, autocomplete: false, readOnly: false, indentSize: 4 };
    // A bad initial value must not stop the editor from loading; report it and keep the default.
    const apply = (key, check) => {
      if (initial[key] === undefined) return;
      try {
        this.#settings[key] = check(initial[key]);
      } catch (error) {
        warn(`opengrindConfig.${key}: ${error.message}`);
      }
    };
    apply("language", checkLanguage);
    apply("theme", checkThemeName);
    apply("accent", checkAccent);
    apply("fontSize", checkFontSize);
    apply("vimMode", (v) => checkBoolean("vimMode", v));
    apply("autocomplete", (v) => checkBoolean("autocomplete", v));
    apply("readOnly", (v) => checkBoolean("readOnly", v));
    apply("indentSize", checkIndentSize);
    let doc = "";
    if (initial.code !== undefined) {
      if (typeof initial.code === "string") doc = initial.code;
      else warn(`opengrindConfig.code: code must be a string, got ${typeof initial.code}`);
    }

    this.#reporter = new Reporter({
      post,
      snapshot: () => {
        const snapshot = { code: this.getCode(), version: this.#version };
        return this.#project ? { ...snapshot, path: this.#project.active } : snapshot;
      },
    });
    this.#symbols = new ProjectSymbols({ docs: () => this.#project?.docs(this.#view.state) ?? null, active: () => this.#project?.active ?? null, post });
    let caret = null;
    try {
      caret = checkCaret(initial.caret);
    } catch (error) {
      warn(`opengrindConfig.caret: ${error.message}`);
    }
    this.#view = new EditorView({ parent, state: this.#createState(doc, this.#settings.language, caret) });
    this.#preview = createPreviewElement(parent, (action) => this.#previewKey(action));
    this.#diff = new DiffPane(parent, {
      extensions: (path) => this.#diffExtensions(path),
      theme: () => this.#effectiveTheme(),
      onAction: (action) => this.#diffAction(action),
    });
    if (initial.project !== undefined) {
      try {
        this.openProject(initial.project.files, initial.project.active, initial.project.starts, { caret });
      } catch (error) {
        warn(`opengrindConfig.project: ${error.message}`);
      }
    }
    // The caret a starter opens with is news to the app, whose status row shows its line and column.
    if (caret !== null && !this.#project) this.#reportCursor();
    this.#applyDocumentTheme();
    prefersDark.addEventListener("change", () => {
      if (this.#settings.theme === "system") this.#reconfigure("theme", this.#themeExtension());
      this.#applyDocumentTheme();
    });
  }

  /**
   * Replaces the whole document and clears undo history: this is "load a document", so
   * Cmd+Z must not bring back the previous problem's code. Clears line highlights. Sends
   * no `change` or `activity` message (Swift knows what it set), and a `cursor` with where the caret went.
   * @param {string} text
   * @param {{caret?: "start" | "end" | {line: number, column: number}}} [options] Where the caret goes: `"start"` for a fresh
   *   starter (where its code goes, `caret.js`), `"end"` for code of the person's own, a place they left it; left out, the top.
   * @returns {number} The new document version. Swift should ignore `change` messages
   *   with a lower version: they were sent before this call landed.
   */
  setCode(text, options) {
    if (typeof text !== "string") throw new TypeError(`code must be a string, got ${typeof text}`);
    const { caret } = checkCodeOptions(options);
    this.#reporter.discardPendingChange();
    this.#project = null;
    this.#starts = null;
    this.#closeDiff();
    this.#previews.clear();
    this.#applyPreview();
    this.#version += 1;
    this.#view.setState(this.#createState(text, this.#settings.language, caret));
    if (caret !== null) this.#view.dispatch({ effects: EditorView.scrollIntoView(this.#view.state.selection.main.head, { y: "center" }) });
    this.#reportCursor();
    return this.#version;
  }

  /**
   * Replaces the whole document as one edit, for Reset to starter code: ⌘Z brings the old text back. Unlike `setCode` it is the
   * person's edit, so it sends `change` and `activity` as typing does.
   * @param {string} text
   * @param {{caret?: "start" | "end" | {line: number, column: number}}} [options] As `setCode`'s; left out, the caret goes to the top.
   */
  replaceCode(text, options) {
    if (typeof text !== "string") throw new TypeError(`code must be a string, got ${typeof text}`);
    const { caret } = checkCodeOptions(options);
    if (this.#project) throw new Error("replaceCode is for a single document");
    const state = this.#view.state;
    this.#view.dispatch({ changes: { from: 0, to: state.doc.length, insert: text }, userEvent: "input.replace", scrollIntoView: true });
    const selection = caretSelection(this.#view.state, this.#settings.language, caret);
    this.#view.dispatch({ selection, effects: EditorView.scrollIntoView(selection.main.head, { y: "center" }) });
  }

  /**
   * Loads a project: one document per file, each with its own undo history, cursor and scroll.
   * Like `setCode`, this replaces everything and sends no `change`.
   * @param {{path: string, code: string}[]} files
   * @param {string} active The file to show.
   * @param {{path: string, code: string}[] | null} [starts] Each file's text when the room started, for the change marks and the
   *   diff; a file not in it is new. Left out, no file is marked.
   * @param {{caret?: "start" | "end" | {line: number, column: number}}} [options] Where the caret goes in the active file, as
   *   `setCode`'s; left out, the top. Placing it is no edit: the file's text and its change marks are as they were.
   * @returns {number} The new document version.
   */
  openProject(files, active, starts = null, options = undefined) {
    const { caret } = checkCodeOptions(options);
    this.#reporter.discardPendingChange();
    this.#closeDiff();
    this.#starts = startsMap(starts);
    const project = new ProjectDocuments((code, path) => this.#createFileState(code, path), () => this.#settingsGeneration);
    project.replaceAll(files, active);
    if (caret !== null) {
      const entry = project.entry(active);
      entry.state = entry.state.update({ selection: caretSelection(entry.state, languageForPath(active), caret) }).state;
    }
    this.#project = project;
    this.#previews.clear();
    this.#version += 1;
    this.#view.setState(project.entry(active).state);
    if (caret !== null) this.#view.dispatch({ effects: EditorView.scrollIntoView(this.#view.state.selection.main.head, { y: "center" }) });
    this.#applyPreview();
    this.#reportCursor();
    return this.#version;
  }

  /** @returns {Record<string, string>} Every file of the project, as it is now. */
  getFiles() {
    return this.#requireProject().texts(this.#view.state);
  }

  /** The file on screen, or null for a single document. */
  getActiveFile() {
    return this.#project?.active ?? null;
  }

  /** Shows a file, with its undo history, cursor and scroll as they were left. */
  showFile(path) {
    const project = this.#requireProject();
    const entry = project.entry(path);
    if (path === project.active) return;
    if (this.#diff.path !== path) this.#closeDiff();
    // A pending change belongs to the file being left, and carries its path.
    this.#reporter.flushChange();
    // A file read as text keeps its source's scroll from when the source was last on screen: the hidden editor has none.
    const reading = this.#preview.element.classList.contains("og-shown");
    project.store(project.active, this.#view.state, reading ? project.entry(project.active).scroll : this.#view.scrollSnapshot());
    project.active = path;
    this.#view.setState(this.#caughtUp(entry, path));
    if (entry.scroll) this.#view.dispatch({ effects: entry.scroll });
    this.#applyPreview();
    this.#reportCursor();
  }

  /** Adds a file without showing it. */
  addFile(path, code) {
    this.#requireProject().add(path, code);
    this.#symbols.recount(this.#view);
  }

  /** Drops a file. Show another one first if it is on screen. */
  removeFile(path) {
    this.#requireProject().remove(path);
    this.#previews.drop(path);
    this.#symbols.recount(this.#view);
    if (this.#diff.path === path) this.#closeDiff();
  }

  /** Keeps the file's document (undo and all) under a new name, in the new name's language. */
  renameFile(from, to) {
    const project = this.#requireProject();
    this.#reporter.flushChange();
    const wasActive = project.active === from;
    const entry = project.rename(from, to);
    this.#previews.rename(from, to, languageForPath(to) === "markdown");
    if (wasActive) this.#applyPreview();
    const language = languageSupport(languageForPath(to));
    if (this.#diff.path === from) this.#closeDiff();
    const effect = [this.#compartments.language.reconfigure(language), ...this.#startEffect(to)];
    if (wasActive) {
      this.#view.dispatch({ effects: effect });
      this.#reportCursor();
    } else {
      entry.state = entry.state.update({ effects: effect }).state;
    }
    this.#symbols.recount(this.#view);
  }

  /** Replaces one file's text as an edit: undo brings the old text back. */
  setFileText(path, code) {
    if (typeof code !== "string") throw new TypeError(`code must be a string, got ${typeof code}`);
    const project = this.#requireProject();
    const entry = project.entry(path);
    const replace = (state) => ({ changes: { from: 0, to: state.doc.length, insert: code } });
    if (path === project.active) {
      this.#view.dispatch(replace(this.#view.state));
    } else {
      entry.state = entry.state.update(replace(entry.state)).state;
      this.#version += 1;
      // The file on screen may use what changed: its count lines follow.
      this.#symbols.recount(this.#view);
    }
  }

  /**
   * Opens a file at a line and marks it, for an error the candidate clicked: the one time the
   * editor moves on its own, because they asked it to. Lines outside the file go to the nearest.
   * A null path is the single document, which has no files.
   * @param {string | null} path
   * @param {number} line 1-based.
   */
  revealLine(path, line) {
    if (this.#project || (path !== null && path !== undefined)) {
      this.#showSource(path);
      this.showFile(path);
    }
    const doc = this.#view.state.doc;
    const number = Math.min(Math.max(1, Math.trunc(line) || 1), doc.lines);
    const target = doc.line(number);
    this.#view.dispatch({
      selection: { anchor: target.from },
      effects: [EditorView.scrollIntoView(target.from, { y: "center" }), setHighlights.of({ kind: "error", lines: [number] })],
    });
    this.#view.focus();
  }

  /**
   * Opens a file with whole lines selected and in view, for a citation the candidate clicked. Lines outside the file go to the
   * nearest. No highlight: the selection is the mark, and a cited line is no error.
   * @param {string} path
   * @param {number} first 1-based.
   * @param {number} last 1-based.
   */
  selectLines(path, first, last) {
    this.#showSource(path);
    this.showFile(path);
    const doc = this.#view.state.doc;
    const clamp = (n) => Math.min(Math.max(1, Math.trunc(n) || 1), doc.lines);
    const from = doc.line(clamp(first));
    const to = doc.line(Math.max(clamp(last), from.number));
    this.#view.dispatch({
      selection: { anchor: from.from, head: to.to },
      effects: EditorView.scrollIntoView(from.from, { y: "center" }),
    });
    this.#view.focus();
  }

  /**
   * Opens a file with one Search view hit selected and in view, for a result the candidate clicked. No highlight: the
   * selection is the mark.
   * @param {string} path
   * @param {number} line 1-based.
   * @param {number} column UTF-16 offset in the line.
   * @param {number} length
   * @param {string | null} [text] The name that was there (Find usages, a jump): if edits moved it, its nearest occurrence is selected.
   */
  selectMatch(path, line, column, length, text = null) {
    this.#showSource(path);
    this.showFile(path);
    const range = matchRange(this.#view.state.doc, line, column, length, text);
    this.#view.dispatch({ selection: range, effects: EditorView.scrollIntoView(range.anchor, { y: "center" }) });
    this.#view.focus();
  }

  /** Opens the find panel, as ⌘F does, from the app's Find button. */
  openFind() {
    if (this.#project) this.#showSource(this.#project.active);
    this.#view.focus();
    openSearchPanel(this.#view);
  }

  /**
   * Opens a file with the lines an assistant reply cited in view and tinted, for a citation the
   * candidate clicked. The tint goes when they edit or move the cursor out of it; it is no
   * selection and no error. No lines (`first` null) opens the file and marks nothing. Lines outside
   * the file go to the nearest.
   * @param {string} path
   * @param {number | null} first 1-based.
   * @param {number | null} last 1-based.
   */
  revealRange(path, first, last) {
    this.#showSource(path);
    this.showFile(path);
    this.#project?.updateInactive((state) => state.update({ effects: setCitedRange.of(null) }).state);
    const doc = this.#view.state.doc;
    // No lines, or lines past the file's end (a stale citation): the file opens and nothing is marked.
    const lines = first === null || first === undefined ? null : clampLines(doc, first, last ?? first);
    if (!lines) {
      this.#view.dispatch({ effects: setCitedRange.of(null) });
      this.#view.focus();
      return;
    }
    this.#scrollToLines(lines, { selection: { anchor: doc.line(lines.first).from }, effects: [setCitedRange.of(lines)] });
    this.#view.focus();
  }

  /**
   * The teacher points at lines while explaining the code: the file comes forward (a project's; `path` null for a single
   * document) with the lines in view and tinted in the accent, in place of the lines pointed at before, in any file. The mark
   * stays until the next lines, `setCode` or a new project; no lines (`first` null) takes it away. Unlike a citation it moves
   * neither the cursor nor the focus: the learner is listening, not editing. Lines outside the file go to the nearest; lines past
   * its end mark nothing.
   * @param {string | null} path
   * @param {number | null} first 1-based.
   * @param {number | null} last 1-based.
   */
  pointAt(path, first, last) {
    const clear = clearHighlights.of("info");
    this.#view.dispatch({ effects: clear });
    this.#project?.updateInactive((state) => state.update({ effects: clear }).state);
    if (this.#project && path !== null && path !== undefined) {
      this.#showSource(path);
      this.showFile(path);
    }
    const doc = this.#view.state.doc;
    const lines = first === null || first === undefined ? null : clampLines(doc, first, last ?? first);
    if (!lines) return;
    const numbers = Array.from({ length: lines.last - lines.first + 1 }, (_, i) => lines.first + i);
    this.#scrollToLines(lines, { effects: [setHighlights.of({ kind: "info", lines: numbers })] });
  }

  /**
   * Dispatches `spec` with the first of `lines` brought near the top, since a range reads from its start; then, once the lines
   * are drawn and their wrapped height is known, centres them if they fit on screen.
   * @param {{first: number, last: number}} lines
   * @param {{selection?: object, effects: object[]}} spec
   */
  #scrollToLines(lines, spec) {
    const doc = this.#view.state.doc;
    const from = doc.line(lines.first);
    const to = doc.line(lines.last);
    this.#view.dispatch({ ...spec, effects: [...spec.effects, EditorView.scrollIntoView(from.from, { y: "start", yMargin: 24 })] });
    this.#view.requestMeasure({
      read: (view) => view.lineBlockAt(to.to).bottom - view.lineBlockAt(from.from).top <= view.scrollDOM.clientHeight - 48,
      // A view can't take a transaction while it measures, so the centring waits for the next turn.
      write: (fits, view) => {
        if (!fits) return;
        setTimeout(() => {
          if (view.state.doc !== doc) return;
          view.dispatch({ effects: EditorView.scrollIntoView(EditorSelection.range(from.from, to.to), { y: "center" }) });
        }, 0);
      },
    });
  }

  /** The current document text. */
  getCode() {
    return this.#view.state.doc.toString();
  }

  /** The current document version: incremented by every edit and every `setCode`. */
  getVersion() {
    return this.#version;
  }

  /** @param {"python" | "cpp" | "java" | "javascript"} id */
  setLanguage(id) {
    this.#settings.language = checkLanguage(id);
    // A project's file keeps the language its name gives it.
    this.#reconfigure("language", languageSupport(this.#project ? languageForPath(this.#project.active) : id));
  }

  /**
   * Spaces per indent, from Settings: Tab, auto-indent and the indent guides follow it.
   * @param {2 | 4} size
   */
  setIndentSize(size) {
    this.#settings.indentSize = checkIndentSize(size);
    this.#reconfigure("indent", indentExtension(this.#settings.indentSize));
  }

  /** Read-only keeps selection and copy working but rejects edits. @param {boolean} readOnly */
  setReadOnly(readOnly) {
    this.#settings.readOnly = checkBoolean("readOnly", readOnly);
    this.#reconfigure("readOnly", EditorState.readOnly.of(this.#settings.readOnly));
  }

  /**
   * The Autocomplete switch: a list of words from the open document(s) and the language's keywords. Off, the editor is as it was.
   * @param {boolean} enabled
   */
  setAutocomplete(enabled) {
    this.#settings.autocomplete = checkBoolean("autocomplete", enabled);
    this.#reconfigure("autocomplete", this.#autocompleteExtension());
  }

  /** @param {"light" | "dark" | "system"} name */
  setTheme(name) {
    this.#settings.theme = checkThemeName(name);
    this.#reconfigure("theme", this.#themeExtension());
    this.#applyDocumentTheme();
  }

  /**
   * The app's colour theme: the caret, current line, selection and the bars on marked lines
   * take its accent, in the editor's light or dark.
   * @param {{light: object, dark: object}} accent As `checkAccent` takes it.
   */
  setAccent(accent) {
    this.#settings.accent = checkAccent(accent);
    this.#reconfigure("theme", this.#themeExtension());
  }

  /**
   * @param {number} px Clamped to the supported range.
   * @returns {number} The size actually applied.
   */
  setFontSize(px) {
    this.#settings.fontSize = checkFontSize(px);
    this.#reconfigure("fontSize", fontSizeExtension(this.#settings.fontSize));
    return this.#settings.fontSize;
  }

  /** @param {boolean} enabled */
  setVimMode(enabled) {
    this.#settings.vimMode = checkBoolean("vim mode", enabled);
    this.#reconfigure("vim", this.#vimExtension());
  }

  focus() {
    if (this.#diff.path !== null) this.#diff.element.focus();
    else if (this.#preview.element.classList.contains("og-shown")) this.#preview.element.focus();
    else this.#view.focus();
  }

  /**
   * Shows a project file as read text, the HTML the app rendered from it, in place of its source while it is on screen; null
   * shows its source again. The app renders it again from the file's text each time it asks, so edits made in the source show.
   * @param {string} path
   * @param {string | null} html
   */
  setPreview(path, html) {
    this.#requireProject().entry(path);
    this.#previews.set(path, html);
    if (path === this.#project.active) this.#applyPreview();
  }

  /** @returns {string[]} The files shown as read text. */
  getPreviews() {
    return this.#project ? this.#previews.paths : [];
  }

  /**
   * Shows a file's changes against its start over the editor, read-only, until `closeDiff`, another file is shown or a line in one
   * is asked for. Its bar's Revert sends `revert`; its close button and Esc close it and send `diffClosed`.
   * @param {string} path A project file, or a deleted one (`current` null).
   * @param {string | null} start Null for a file the person made.
   * @param {string | null} [current] The file's text now; left out, the project's own.
   */
  showDiff(path, start, current) {
    const project = this.#requireProject();
    if (typeof path !== "string" || path.length === 0) throw new TypeError(`path must be a non-empty string, got ${JSON.stringify(path)}`);
    if (start !== null && typeof start !== "string") throw new TypeError(`start must be a string or null, got ${typeof start}`);
    let now = current ?? null;
    if (current === undefined) now = project.has(path) ? this.getFiles()[path] : null;
    this.#reporter.flushChange();
    this.#diff.show(path, start, now);
    this.#diff.element.focus();
  }

  /** Closes the diff, if one is shown. */
  closeDiff() {
    this.#closeDiff();
  }

  /** @returns {{path: string, mode: "unified" | "split"} | null} The diff on screen. */
  getDiff() {
    return this.#diff.path === null ? null : { path: this.#diff.path, mode: this.#diff.mode };
  }

  /** @param {"unified" | "split"} mode */
  setDiffMode(mode) {
    this.#diff.setMode(mode);
  }

  /**
   * Highlights whole lines, replacing earlier highlights of the same kind. Lines outside
   * the document are ignored (the code may have changed since Swift computed them).
   * Highlights follow their lines through edits and stay until cleared or `setCode`.
   * @param {number[]} lines 1-based line numbers.
   * @param {"error" | "info"} kind
   */
  highlightLines(lines, kind) {
    if (!Array.isArray(lines)) throw new TypeError(`lines must be an array of line numbers, got ${typeof lines}`);
    checkHighlightKind(kind);
    this.#view.dispatch({ effects: setHighlights.of({ kind, lines }) });
  }

  /** Removes highlights of one kind, or all of them when `kind` is omitted. @param {"error" | "info"} [kind] */
  clearHighlights(kind) {
    if (kind !== undefined) checkHighlightKind(kind);
    const effect = clearHighlights.of(kind ?? null);
    this.#view.dispatch({ effects: effect });
    this.#project?.updateInactive((state) => state.update({ effects: effect }).state);
  }

  /** Names as links (Go to definition, Find usages, the count lines) on or off: on for a room with a file tree. @param {boolean} enabled */
  setSymbols(enabled) {
    this.#symbols.setEnabled(checkBoolean("symbols", enabled), this.#view);
  }

  /** Go to definition at the cursor, as F12 does, for the app's menu. */
  goToDefinition() {
    return this.#symbols.goToDefinition(this.#view);
  }

  /** Find usages at the cursor, as Shift+F12 does, for the app's menu. */
  findUsages() {
    return this.#symbols.findUsages(this.#view);
  }

  /** Closes the diff and tells the app, which keeps its Changes list's selection right. */
  #closeDiff() {
    const path = this.#diff?.path ?? null;
    if (!this.#diff?.hide()) return;
    this.#post({ type: "diffClosed", path });
    if (this.#diff.element.contains(this.#diff.element.ownerDocument.activeElement)) this.focus();
  }

  #diffAction({ type, path }) {
    if (type === "revert") this.#post({ type: "revert", path });
    else this.#closeDiff();
  }

  /** The diff's editors read as the file does here: its language, the theme and the font size. */
  #diffExtensions(path) {
    return [languageSupport(languageForPath(path)), this.#themeExtension(), fontSizeExtension(this.#settings.fontSize)];
  }

  /** Sets a file's start for its change marks: its text, or null for a new file. Nothing when the project came without starts. */
  #startEffect(path) {
    if (!this.#starts) return [];
    return [setChangeStart.of(this.#starts.has(path) ? this.#starts.get(path) : null)];
  }

  #requireProject() {
    if (!this.#project) throw new Error("no project is open");
    return this.#project;
  }

  #createFileState(code, path) {
    const state = this.#createState(code, languageForPath(path));
    return this.#starts ? state.update({ effects: this.#startEffect(path) }).state : state;
  }

  /** The file's state with any setting that changed while it was off screen. */
  #caughtUp(entry, path) {
    if (entry.generation === this.#settingsGeneration) return entry.state;
    const c = this.#compartments;
    const s = this.#settings;
    entry.generation = this.#settingsGeneration;
    entry.state = entry.state.update({
      effects: [
        c.vim.reconfigure(this.#vimExtension()),
        c.autocomplete.reconfigure(this.#autocompleteExtension()),
        c.language.reconfigure(languageSupport(languageForPath(path))),
        c.theme.reconfigure(this.#themeExtension()),
        c.fontSize.reconfigure(fontSizeExtension(s.fontSize)),
        c.readOnly.reconfigure(EditorState.readOnly.of(s.readOnly)),
        c.indent.reconfigure(indentExtension(s.indentSize)),
      ],
    }).state;
    return entry.state;
  }

  /** A line of the file is about to be shown or selected, which only its source can do. */
  #showSource(path) {
    this.#closeDiff();
    if (this.#previews.drop(path) && path === this.#project?.active) this.#applyPreview();
  }

  /** The read text over the editor while the file on screen has some, and the editor itself otherwise. */
  #applyPreview() {
    const path = this.#project?.active ?? null;
    const html = this.#previews.html(path);
    const { element, content } = this.#preview;
    const shown = element.classList.contains("og-shown");
    // The reading text's scroll stays with its file, as the source's does.
    if (shown && this.#previewShown.path !== null && this.#previewShown.path !== path) this.#previews.keepScroll(this.#previewShown.path, element.scrollTop);
    if (html === null) {
      if (!shown) return;
      if (this.#previewShown.path === path) this.#previews.keepScroll(path, element.scrollTop);
      const hadFocus = element.contains(element.ownerDocument.activeElement);
      element.classList.remove("og-shown");
      this.#view.dom.style.removeProperty("display");
      this.#previewShown = { path: null, html: null };
      this.#view.requestMeasure();
      if (hadFocus) this.#view.focus();
      return;
    }
    if (this.#previewShown.path !== path || this.#previewShown.html !== html) {
      // The HTML is the app's renderer's, which escapes the file's text.
      content.innerHTML = html;
      const restore = this.#previewShown.path !== path;
      this.#previewShown = { path, html };
      element.classList.add("og-shown");
      if (restore) element.scrollTop = this.#previews.scroll(path);
    }
    const hadFocus = this.#view.hasFocus;
    element.classList.add("og-shown");
    // Hidden, not covered: keys typed now must not edit a file nobody can see. CodeMirror styles its own display as important.
    this.#view.dom.style.setProperty("display", "none", "important");
    if (hadFocus) element.focus();
  }

  /** ⌘F or ⌘↩ in the reading text: Find shows the source first and tells the app, which keeps its switch right; Run runs. */
  #previewKey(action) {
    if (action === "run") {
      this.#reporter.runRequested();
      return;
    }
    const path = this.#project?.active;
    if (!path) return;
    this.#showSource(path);
    this.#post({ type: "source", path });
    this.openFind();
  }

  #reportCursor() {
    const state = this.#view.state;
    const head = state.selection.main.head;
    const line = state.doc.lineAt(head);
    this.#reporter.cursorMoved(line.number, head - line.from + 1, this.#project?.active, selectedLines(state.doc, state.selection.main));
  }

  /** A fresh state for `doc`, with the caret where `caret` asks (`caret.js`); null puts it at the top. */
  #createState(doc, language = this.#settings.language, caret = null) {
    const s = this.#settings;
    const c = this.#compartments;
    const state = EditorState.create({
      doc,
      extensions: [
        // Vim's key handler must see keys before the other keymaps.
        c.vim.of(this.#vimExtension()),
        // Off by default: with it off the editor has no completion at all.
        c.autocomplete.of(this.#autocompleteExtension()),
        Prec.highest(
          keymap.of([
            {
              key: "Mod-Enter",
              run: () => {
                this.#reporter.runRequested();
                return true;
              },
            },
          ]),
        ),
        lineNumbers(),
        changeMarks,
        highlightActiveLineGutter(),
        highlightSpecialChars(),
        history(),
        drawSelection(),
        dropCursor(),
        EditorState.allowMultipleSelections.of(true),
        indentOnInput(),
        bracketMatching(),
        closeBrackets(),
        rectangularSelection(),
        crosshairCursor(),
        highlightActiveLine(),
        indentGuides,
        highlightSelectionMatches(),
        c.indent.of(indentExtension(s.indentSize)),
        keymap.of(editorBindings()),
        highlightField,
        citedRangeExtension,
        this.#symbols.extension,
        c.language.of(languageSupport(language)),
        c.theme.of(this.#themeExtension()),
        c.fontSize.of(fontSizeExtension(s.fontSize)),
        c.readOnly.of(EditorState.readOnly.of(s.readOnly)),
        EditorView.contentAttributes.of({ "aria-label": "Code editor" }),
        EditorView.lineWrapping,
        EditorView.updateListener.of((update) => this.#updated(update)),
      ],
    });
    return caret === null ? state : state.update({ selection: caretSelection(state, language, caret) }).state;
  }

  #updated(update) {
    // setCode swaps the whole state without an update, so every document change seen
    // here came from the candidate: typing, paste, undo, a Vim command.
    if (update.docChanged) {
      this.#version += 1;
      this.#reporter.userEdited();
      const pasted = [];
      for (const tr of update.transactions) {
        if (!tr.isUserEvent("input.paste")) continue;
        tr.changes.iterChanges((_fromA, _toA, _fromB, _toB, inserted) => pasted.push(inserted.toString()));
      }
      if (pasted.length > 0) this.#reporter.pasted(pasted.join("\n"));
    }
    if (update.docChanged || update.selectionSet) this.#reportCursor();
  }

  #reconfigure(name, extension) {
    this.#settingsGeneration += 1;
    this.#view.dispatch({ effects: this.#compartments[name].reconfigure(extension) });
    // The file on screen has this setting now; the others catch up when shown.
    if (this.#project) this.#project.entry(this.#project.active).generation = this.#settingsGeneration;
    this.#diff.refresh();
  }

  #effectiveTheme() {
    const name = this.#settings.theme;
    if (name !== "system") return name;
    return this.#prefersDark.matches ? "dark" : "light";
  }

  #themeExtension() {
    return themeExtension(this.#effectiveTheme(), this.#settings.accent);
  }

  /** The suggestion list while the switch is on: words of the open file and the project's others, and the language's keywords. */
  #autocompleteExtension() {
    return this.#settings.autocomplete ? autocompleteExtension(() => this.#otherDocuments()) : [];
  }

  /** The documents of the project's files other than the one on screen. */
  #otherDocuments() {
    if (!this.#project) return [];
    const active = this.#project.active;
    return [...this.#project.docs(this.#view.state)].filter(([path]) => path !== active).map(([, doc]) => doc);
  }

  #vimExtension() {
    return this.#settings.vimMode ? vim({ status: true }) : [];
  }

  // The page background behind and around the editor (and the scrollbars, through
  // color-scheme) has to match the editor, or resizing the window flashes white.
  #applyDocumentTheme() {
    const root = this.#view.dom.ownerDocument.documentElement;
    const theme = this.#effectiveTheme();
    root.dataset.theme = theme;
    root.style.colorScheme = theme;
  }
}
