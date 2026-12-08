// A file's changes against its start, read-only, over the editor: one column with the old lines shown above the new ("unified"),
// or the start and the file side by side. The app asks for it (`showDiff`) from its Changes list; the pane's own bar switches the
// layout, asks the app to revert the file (`revert`, which the app confirms) and closes (`diffClosed`). The pure parts
// (`checkDiffMode`, `diffTitle`) are tested in Node (test/diffView.test.mjs).

import { MergeView, unifiedMergeView } from "@codemirror/merge";
import { EditorState } from "@codemirror/state";
import { EditorView, lineNumbers } from "@codemirror/view";

import { CHANGE_COLOURS } from "./changeMarks.js";
import { UI, palettes } from "./theme.js";

export const DIFF_MODES = Object.freeze(["unified", "split"]);

/** @param {unknown} mode @returns {"unified" | "split"} */
export function checkDiffMode(mode) {
  if (!DIFF_MODES.includes(mode)) throw new TypeError(`unknown diff layout ${JSON.stringify(mode)}; expected one of ${DIFF_MODES.join(", ")}`);
  return mode;
}

/**
 * What the bar says about the file: its name, its folder, and whether it is new, deleted or changed.
 * @param {string} path
 * @param {string | null} start Null for a file the person made.
 * @param {string | null} current Null for a file the person deleted.
 */
export function diffTitle(path, start, current) {
  const cut = path.lastIndexOf("/");
  const name = cut < 0 ? path : path.slice(cut + 1);
  const folder = cut < 0 ? "" : path.slice(0, cut);
  const kind = start === null ? "New file" : current === null ? "Deleted" : "Changed";
  return { name, folder, kind, canRevert: !(start === null && current === null) };
}

function hex(colour, alpha) {
  const n = parseInt(colour.slice(1), 16);
  return `rgba(${(n >> 16) & 255}, ${(n >> 8) & 255}, ${n & 255}, ${alpha})`;
}

/** The diff's colours over the editor's theme: the tree's green and red, as tints. */
function diffTheme(name) {
  const dark = name === "dark";
  const c = CHANGE_COLOURS[name];
  const p = palettes[name];
  return EditorView.theme(
    {
      "&.cm-merge-b .cm-changedLine, & .cm-inlineChangedLine": { backgroundColor: hex(c.added, dark ? 0.13 : 0.1) },
      "&.cm-merge-a .cm-changedLine, & .cm-deletedChunk": { backgroundColor: hex(c.deleted, dark ? 0.13 : 0.08) },
      "&.cm-merge-b .cm-changedText": { background: hex(c.added, dark ? 0.3 : 0.24) },
      "&.cm-merge-a .cm-changedText, & .cm-deletedChunk .cm-deletedText": { background: hex(c.deleted, dark ? 0.32 : 0.22) },
      "&.cm-merge-b .cm-changedLineGutter": { background: c.added },
      "&.cm-merge-a .cm-changedLineGutter, & .cm-deletedLineGutter": { background: c.deleted },
      // The old lines line up with the new.
      ".cm-deletedChunk": { paddingLeft: "0" },
      ".cm-collapsedLines": { color: p.gutterText, background: p.panel, fontFamily: UI, fontSize: "12px", padding: "4px 10px" },
      // The bar is above, so the content needs no room for the app's toolbar; the dock is still below.
      ".cm-content": { paddingTop: "10px" },
    },
    { dark },
  );
}

function barColours(name) {
  const p = palettes[name];
  const dark = name === "dark";
  return `
    --og-df-text: ${p.text};
    --og-df-muted: ${p.gutterText};
    --og-df-line: ${p.panelBorder};
    --og-df-bar: ${p.panel};
    --og-df-field: ${p.field};
    --og-df-field-line: ${p.fieldBorder};
    --og-df-on: ${dark ? "rgba(255, 255, 255, 0.1)" : "rgba(20, 24, 52, 0.07)"};
    --og-df-added: ${CHANGE_COLOURS[name].added};
    --og-df-deleted: ${CHANGE_COLOURS[name].deleted};
    --og-df-modified: ${CHANGE_COLOURS[name].modified};`;
}

export const DIFF_CSS = `
  .og-diff { ${barColours("light")} }
  :root[data-theme="dark"] .og-diff { ${barColours("dark")} }
  .og-diff {
    position: absolute; inset: 0; display: none; flex-direction: column; z-index: 5;
    background: var(--opengrind-background); color: var(--og-df-text); font: 12px ${UI}; outline: none;
  }
  .og-diff.og-shown { display: flex; }
  .og-diff-bar {
    flex: none; display: flex; align-items: center; gap: 8px; height: 38px; padding: 0 10px 0 14px;
    border-bottom: 1px solid var(--og-df-line); background: var(--og-df-bar);
  }
  .og-diff-kind { font-weight: 600; font-size: 11px; padding: 2px 7px; border-radius: 9px; color: var(--og-df-modified); background: color-mix(in srgb, var(--og-df-modified) 14%, transparent); }
  .og-diff-kind[data-kind="New file"] { color: var(--og-df-added); background: color-mix(in srgb, var(--og-df-added) 14%, transparent); }
  .og-diff-kind[data-kind="Deleted"] { color: var(--og-df-deleted); background: color-mix(in srgb, var(--og-df-deleted) 14%, transparent); }
  .og-diff-name { font-weight: 600; font-size: 12.5px; white-space: nowrap; }
  .og-diff-folder { color: var(--og-df-muted); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; direction: rtl; text-align: left; min-width: 0; flex: 0 1 auto; }
  .og-diff-space { flex: 1 1 0; }
  .og-diff-switch { display: flex; border: 1px solid var(--og-df-field-line); border-radius: 6px; overflow: hidden; flex: none; }
  .og-diff button {
    font: inherit; color: var(--og-df-text); background: var(--og-df-field); border: none; padding: 4px 10px; cursor: default;
    white-space: nowrap;
  }
  .og-diff-switch button + button { border-left: 1px solid var(--og-df-field-line); }
  .og-diff-switch button[aria-pressed="true"] { background: var(--og-df-on); font-weight: 600; }
  .og-diff-switch button[aria-pressed="false"] { color: var(--og-df-muted); }
  .og-diff-revert { border: 1px solid var(--og-df-field-line) !important; border-radius: 6px; flex: none; }
  .og-diff-close { width: 26px; height: 26px; padding: 0 !important; border-radius: 6px; font-size: 15px !important; color: var(--og-df-muted) !important; background: transparent !important; flex: none; }
  .og-diff-close:hover, .og-diff-revert:hover { background: var(--og-df-on) !important; }
  .og-diff-body { flex: 1 1 0; min-height: 0; position: relative; }
  .og-diff-body > .cm-editor { height: 100%; }
  .og-diff-body > .cm-mergeView { height: 100%; }
  .og-diff-labels { display: flex; flex: none; border-bottom: 1px solid var(--og-df-line); color: var(--og-df-muted); font-size: 11px; }
  .og-diff-labels > div { flex: 1 1 0; padding: 4px 14px; }
  .og-diff-labels > div + div { border-left: 1px solid var(--og-df-line); }
  .og-diff-empty { padding: 28px; color: var(--og-df-muted); font-size: 13px; }
`;

/**
 * The pane over the editor in `parent`. It builds its own read-only editors each time it is shown, in the editor's settings.
 */
export class DiffPane {
  element;
  #body;
  #labels;
  #bar;
  #views = [];
  #shown = null;
  #mode = "unified";
  #extensions;
  #onAction;

  /**
   * @param {HTMLElement} parent
   * @param {object} options
   * @param {(path: string) => import("@codemirror/state").Extension} options.extensions The editor's language, theme and font for a file.
   * @param {() => "light" | "dark"} options.theme The editor's light or dark now.
   * @param {(action: {type: "revert" | "close", path: string}) => void} options.onAction
   */
  constructor(parent, { extensions, theme, onAction }) {
    this.#extensions = (path) => [extensions(path), diffTheme(theme())];
    this.#onAction = onAction;
    const document = parent.ownerDocument;
    const style = document.createElement("style");
    style.textContent = DIFF_CSS;
    document.head.appendChild(style);
    const element = document.createElement("div");
    element.className = "og-diff";
    element.tabIndex = -1;
    element.setAttribute("role", "region");
    element.setAttribute("aria-label", "Changes in the file");
    element.addEventListener("keydown", (event) => {
      if (event.key !== "Escape") return;
      event.preventDefault();
      this.#act("close");
    });
    this.#bar = document.createElement("div");
    this.#bar.className = "og-diff-bar";
    this.#labels = document.createElement("div");
    this.#labels.className = "og-diff-labels";
    this.#body = document.createElement("div");
    this.#body.className = "og-diff-body";
    element.append(this.#bar, this.#labels, this.#body);
    parent.appendChild(element);
    this.element = element;
  }

  /** The file whose diff is on screen, or null. */
  get path() {
    return this.#shown?.path ?? null;
  }

  get mode() {
    return this.#mode;
  }

  /**
   * @param {string} path
   * @param {string | null} start
   * @param {string | null} current
   */
  show(path, start, current) {
    this.#shown = { path, start, current };
    this.#render();
    this.element.classList.add("og-shown");
  }

  /** @returns {boolean} Whether it was on screen. */
  hide() {
    if (!this.#shown) return false;
    this.#shown = null;
    this.element.classList.remove("og-shown");
    this.#destroyViews();
    return true;
  }

  setMode(mode) {
    this.#mode = checkDiffMode(mode);
    if (this.#shown) this.#render();
  }

  /** The editor's settings changed: the diff takes them. */
  refresh() {
    if (this.#shown) this.#render();
  }

  #act(type) {
    const path = this.path;
    if (path !== null) this.#onAction({ type, path });
  }

  #destroyViews() {
    for (const view of this.#views) view.destroy();
    this.#views = [];
    this.#body.replaceChildren();
  }

  #render() {
    const { path, start, current } = this.#shown;
    const document = this.element.ownerDocument;
    const title = diffTitle(path, start, current);
    const make = (tag, className, text) => {
      const node = document.createElement(tag);
      if (className) node.className = className;
      if (text !== undefined) node.textContent = text;
      return node;
    };
    const kind = make("span", "og-diff-kind", title.kind);
    kind.dataset.kind = title.kind;
    const name = make("span", "og-diff-name", title.name);
    const folder = make("span", "og-diff-folder", title.folder);
    folder.title = path;
    const modes = make("div", "og-diff-switch");
    modes.setAttribute("role", "group");
    modes.setAttribute("aria-label", "Layout");
    for (const [mode, label] of [["unified", "Unified"], ["split", "Side by side"]]) {
      const button = make("button", "", label);
      button.type = "button";
      button.setAttribute("aria-pressed", String(mode === this.#mode));
      button.addEventListener("click", () => this.setMode(mode));
      modes.appendChild(button);
    }
    const parts = [kind, name, folder, make("span", "og-diff-space"), modes];
    if (title.canRevert) {
      const revert = make("button", "og-diff-revert", start === null ? "Delete file" : "Revert file");
      revert.type = "button";
      revert.title = start === null ? "Delete this new file" : "Put this file back as it started";
      revert.addEventListener("click", () => this.#act("revert"));
      parts.push(revert);
    }
    const close = make("button", "og-diff-close", "✕");
    close.type = "button";
    close.title = "Close the diff (Esc)";
    close.setAttribute("aria-label", "Close the diff");
    close.addEventListener("click", () => this.#act("close"));
    parts.push(close);
    this.#bar.replaceChildren(...parts);

    this.#destroyViews();
    const before = start ?? "";
    const after = current ?? "";
    const extensions = () => [lineNumbers(), EditorState.readOnly.of(true), EditorView.lineWrapping, this.#extensions(path)];
    const collapse = { margin: 3, minSize: 6 };
    if (this.#mode === "split") {
      this.#labels.replaceChildren(make("div", "", start === null ? "Start (no file)" : "Start"), make("div", "", current === null ? "Now (deleted)" : "Now"));
      this.#labels.style.display = "";
      const merge = new MergeView({
        a: { doc: before, extensions: extensions() },
        b: { doc: after, extensions: extensions() },
        parent: this.#body,
        gutter: true,
        highlightChanges: true,
        collapseUnchanged: collapse,
      });
      this.#views = [merge];
    } else {
      this.#labels.replaceChildren();
      this.#labels.style.display = "none";
      const view = new EditorView({
        state: EditorState.create({
          doc: after,
          extensions: [
            extensions(),
            unifiedMergeView({ original: before, mergeControls: false, gutter: true, syntaxHighlightDeletions: true, collapseUnchanged: collapse }),
          ],
        }),
        parent: this.#body,
      });
      this.#views = [view];
    }
  }
}
