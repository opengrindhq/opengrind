// Entry point: builds the editor, publishes `window.opengrind`, and tells Swift it is ready.
// The contract (API, messages, ordering rules) is documented in docs/mac/modules/editor.md.

import { createPoster } from "./bridge.js";
import { OpenGrindEditor } from "./editor.js";

const post = createPoster(window);

// WKWebView swallows page errors unless the inspector is open, so report them to Swift.
window.addEventListener("error", (event) => {
  post({ type: "error", message: String(event.message), source: event.filename ?? "", line: event.lineno ?? 0 });
});
window.addEventListener("unhandledrejection", (event) => {
  post({ type: "error", message: String(event.reason), source: "", line: 0 });
});

const editor = new OpenGrindEditor({
  parent: document.getElementById("editor"),
  post,
  prefersDark: window.matchMedia("(prefers-color-scheme: dark)"),
  // Optional starting state, e.g. injected by a WKUserScript at document start, so the
  // first frame already has the right theme, font size and code.
  initial: window.opengrindConfig ?? {},
  warn: (message) => {
    console.warn(message);
    post({ type: "error", message, source: "opengrindConfig", line: 0 });
  },
});

/**
 * The API Swift calls through `callAsyncJavaScript` / `evaluateJavaScript`.
 * Invalid arguments throw a TypeError, which reaches Swift as a JavaScript exception.
 */
window.opengrind = Object.freeze({
  setCode: (text, options) => editor.setCode(text, options),
  replaceCode: (text, options) => editor.replaceCode(text, options),
  openProject: (files, active, starts, options) => editor.openProject(files, active, starts, options),
  getFiles: () => editor.getFiles(),
  getActiveFile: () => editor.getActiveFile(),
  showFile: (path) => editor.showFile(path),
  addFile: (path, code) => editor.addFile(path, code),
  removeFile: (path) => editor.removeFile(path),
  renameFile: (from, to) => editor.renameFile(from, to),
  setFileText: (path, code) => editor.setFileText(path, code),
  revealLine: (path, line) => editor.revealLine(path, line),
  selectLines: (path, first, last) => editor.selectLines(path, first, last),
  selectMatch: (path, line, column, length, text) => editor.selectMatch(path, line, column, length, text),
  openFind: () => editor.openFind(),
  revealRange: (path, first, last) => editor.revealRange(path, first, last),
  pointAt: (path, first, last) => editor.pointAt(path, first, last),
  setPreview: (path, html) => editor.setPreview(path, html),
  getPreviews: () => editor.getPreviews(),
  showDiff: (path, start, current) => editor.showDiff(path, start, current),
  closeDiff: () => editor.closeDiff(),
  getDiff: () => editor.getDiff(),
  setDiffMode: (mode) => editor.setDiffMode(mode),
  getCode: () => editor.getCode(),
  getVersion: () => editor.getVersion(),
  setLanguage: (id) => editor.setLanguage(id),
  setReadOnly: (readOnly) => editor.setReadOnly(readOnly),
  setTheme: (name) => editor.setTheme(name),
  setAccent: (accent) => editor.setAccent(accent),
  setFontSize: (px) => editor.setFontSize(px),
  setVimMode: (enabled) => editor.setVimMode(enabled),
  setAutocomplete: (enabled) => editor.setAutocomplete(enabled),
  setIndentSize: (size) => editor.setIndentSize(size),
  focus: () => editor.focus(),
  highlightLines: (lines, kind) => editor.highlightLines(lines, kind),
  clearHighlights: (kind) => editor.clearHighlights(kind),
  setSymbols: (enabled) => editor.setSymbols(enabled),
  goToDefinition: () => editor.goToDefinition(),
  findUsages: () => editor.findUsages(),
});

post({ type: "ready" });
