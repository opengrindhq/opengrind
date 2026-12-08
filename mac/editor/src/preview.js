// A Markdown file's read mode: the app renders the file (the same renderer as the statement page) and hands the page the HTML,
// which is shown over the editor while that file is on screen. The page keeps which files are in read mode and their HTML;
// the app decides when a file goes into or out of it. The rules are in `PreviewStore`, which has no DOM and is tested in Node
// (test/preview.test.mjs).

import { MONO, UI, palettes } from "./theme.js";

/** Which project files are shown as read text, with the HTML each one shows. */
export class PreviewStore {
  /** @type {Map<string, string>} */
  #html = new Map();
  /** Where each file's reading text was scrolled to, kept while it shows its source too. @type {Map<string, number>} */
  #scroll = new Map();

  /** @param {string} path @param {string | null} html Null shows the file's source again. */
  set(path, html) {
    if (typeof path !== "string" || path.length === 0) throw new TypeError(`path must be a non-empty string, got ${JSON.stringify(path)}`);
    if (html === null || html === undefined) {
      this.#html.delete(path);
      return;
    }
    if (typeof html !== "string") throw new TypeError(`html must be a string or null, got ${typeof html}`);
    this.#html.set(path, html);
  }

  /** The HTML shown for `path`, or null when its source is shown. */
  html(path) {
    return path === null || path === undefined ? null : (this.#html.get(path) ?? null);
  }

  /** Back to source: a line in it is about to be shown or selected. Returns whether it was in read mode. */
  drop(path) {
    return this.#html.delete(path);
  }

  /** Where the file's reading text is scrolled to (0 before it was shown). */
  scroll(path) {
    return this.#scroll.get(path) ?? 0;
  }

  keepScroll(path, top) {
    if (typeof path === "string") this.#scroll.set(path, top);
  }

  /** The read mode follows a renamed file while it is still Markdown. */
  rename(from, to, isMarkdown) {
    const html = this.#html.get(from);
    const scroll = this.#scroll.get(from);
    this.#html.delete(from);
    this.#scroll.delete(from);
    if (!isMarkdown) return;
    if (html !== undefined) this.#html.set(to, html);
    if (scroll !== undefined) this.#scroll.set(to, scroll);
  }

  clear() {
    this.#html.clear();
    this.#scroll.clear();
  }

  get paths() {
    return [...this.#html.keys()];
  }
}

const SANS = `${UI.replace(', sans-serif', '')}, "Segoe UI Variable Text", "Segoe UI", sans-serif`;
const CODE = MONO.replace(", monospace", ', "Cascadia Mono", Consolas, monospace');

function colours(name) {
  const p = palettes[name];
  const s = p.syntax;
  const dark = name === "dark";
  return `
    --og-pv-text: ${p.text};
    --og-pv-muted: ${p.gutterText};
    --og-pv-line: ${p.panelBorder};
    --og-pv-code-bg: ${p.panel};
    --og-pv-inline-bg: ${dark ? "rgba(255, 255, 255, 0.07)" : "rgba(20, 24, 52, 0.055)"};
    --og-pv-row: ${dark ? "rgba(255, 255, 255, 0.025)" : "rgba(20, 24, 52, 0.022)"};
    --og-tok-k: ${s.keyword};
    --og-tok-s: ${s.string};
    --og-tok-c: ${s.comment};
    --og-tok-t: ${s.type};
    --og-tok-f: ${s.function};
    --og-tok-p: ${s.preprocessor};`;
}

/**
 * The read mode's styles, light and dark, keyed off the page's `data-theme` as the editor's are. Reading width, the system
 * font, and room at the bottom for the app's control dock, as the editor's content has.
 */
export const PREVIEW_CSS = `
  .og-preview { ${colours("light")} }
  :root[data-theme="dark"] .og-preview { ${colours("dark")} }
  .og-preview {
    position: absolute; inset: 0; overflow: auto; display: none;
    background: var(--opengrind-background); color: var(--og-pv-text);
    font: 15px/1.6 ${SANS}; -webkit-font-smoothing: antialiased; outline: none;
    user-select: text; -webkit-user-select: text; cursor: text;
  }
  .og-preview.og-shown { display: block; }
  .og-preview > .og-read { max-width: 760px; margin: 0 auto; padding: 22px 32px 112px; }
  .og-preview .og-read > :first-child { margin-top: 0; }
  .og-preview h2, .og-preview h3, .og-preview h4, .og-preview h5 { line-height: 1.3; margin: 1.6em 0 0.5em; font-weight: 650; }
  .og-preview h2 { font-size: 1.6em; padding-bottom: 0.3em; border-bottom: 1px solid var(--og-pv-line); }
  .og-preview h3 { font-size: 1.25em; padding-bottom: 0.25em; border-bottom: 1px solid var(--og-pv-line); }
  .og-preview h4 { font-size: 1.05em; }
  .og-preview h5 { font-size: 0.95em; color: var(--og-pv-muted); }
  .og-preview p, .og-preview ul, .og-preview ol, .og-preview blockquote, .og-preview pre, .og-preview .table { margin: 0 0 0.9em; }
  .og-preview ul, .og-preview ol { padding-left: 1.6em; }
  .og-preview li { margin: 0.2em 0; }
  .og-preview li > p { margin: 0.2em 0; }
  .og-preview strong { font-weight: 650; }
  .og-preview a { color: inherit; text-decoration: underline; text-decoration-color: var(--og-pv-muted); cursor: text; }
  .og-preview hr { border: none; border-top: 1px solid var(--og-pv-line); margin: 1.6em 0; }
  .og-preview blockquote { padding: 0 1em; border-left: 3px solid var(--og-pv-line); color: var(--og-pv-muted); }
  .og-preview code { font-family: ${CODE}; font-size: 0.86em; font-variant-ligatures: none; }
  .og-preview :not(pre) > code { background: var(--og-pv-inline-bg); padding: 0.12em 0.35em; border-radius: 4px; }
  .og-preview pre {
    background: var(--og-pv-code-bg); border: 1px solid var(--og-pv-line); border-radius: 8px;
    padding: 12px 14px; overflow-x: auto; line-height: 1.55;
  }
  .og-preview pre code { font-size: 13px; white-space: pre; }
  .og-preview .table { overflow-x: auto; }
  .og-preview table { border-collapse: collapse; font-size: 0.92em; }
  .og-preview th, .og-preview td { border: 1px solid var(--og-pv-line); padding: 6px 10px; text-align: left; vertical-align: top; }
  .og-preview th { font-weight: 650; background: var(--og-pv-code-bg); }
  .og-preview tbody tr:nth-child(even) td { background: var(--og-pv-row); }
  .og-preview .center { text-align: center; }
  .og-preview .right { text-align: right; }
  .og-preview .tok-k { color: var(--og-tok-k); font-weight: 600; }
  .og-preview .tok-s, .og-preview .tok-n { color: var(--og-tok-s); }
  .og-preview .tok-c { color: var(--og-tok-c); }
  .og-preview .tok-t { color: var(--og-tok-t); }
  .og-preview .tok-f { color: var(--og-tok-f); }
  .og-preview .tok-p { color: var(--og-tok-p); }
`;

/**
 * What a key pressed in the reading text asks for: the editor's own Find and Run keys (⌘F and ⌘↩ on a Mac, Ctrl elsewhere), which
 * CodeMirror would handle but can't see while it is hidden. Null for any other key, which reading text leaves to the page.
 * @param {{key: string, metaKey: boolean, ctrlKey: boolean, altKey: boolean, shiftKey: boolean}} event
 * @param {boolean} mac
 * @returns {"find" | "run" | null}
 */
export function previewKeyAction(event, mac) {
  const mod = mac ? event.metaKey && !event.ctrlKey : event.ctrlKey && !event.metaKey;
  if (!mod || event.altKey || event.shiftKey) return null;
  if (event.key === "f" || event.key === "F") return "find";
  if (event.key === "Enter") return "run";
  return null;
}

/**
 * The element read mode shows in, over the editor in `parent`. Links are text: no click, middle-click or drag follows one.
 * @param {HTMLElement} parent
 * @param {(action: "find" | "run") => void} onKey The editor's Find and Run keys pressed in it.
 */
export function createPreviewElement(parent, onKey = () => {}) {
  const document = parent.ownerDocument;
  const style = document.createElement("style");
  style.textContent = PREVIEW_CSS;
  document.head.appendChild(style);
  const element = document.createElement("div");
  element.className = "og-preview";
  element.tabIndex = -1;
  element.setAttribute("role", "document");
  element.setAttribute("aria-label", "Formatted file");
  const onLink = (event) => {
    if (event.target instanceof Element && event.target.closest("a")) event.preventDefault();
  };
  for (const type of ["click", "auxclick", "dragstart"]) element.addEventListener(type, onLink);
  const mac = /Mac/.test(document.defaultView?.navigator?.platform ?? "");
  element.addEventListener("keydown", (event) => {
    const action = previewKeyAction(event, mac);
    if (!action) return;
    event.preventDefault();
    onKey(action);
  });
  const content = document.createElement("div");
  content.className = "og-read";
  element.appendChild(content);
  parent.appendChild(element);
  return { element, content };
}
