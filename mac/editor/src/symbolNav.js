// Moving through a project's code by its names, as an IDE does: Go to definition (F12, Cmd- or Ctrl-click), Find usages (Shift+F12), a
// quiet "N usages" line above each class, method and function, and Back and Forward (Ctrl+- and Ctrl+Shift+-) through the jumps. The page
// works out where a name points (`symbols.js`); the app moves there and keeps the history, so the tab row, the tree and the work log
// follow. Off until the app turns it on for a room with a file tree.

import { Prec, StateEffect, StateField } from "@codemirror/state";
import { Decoration, EditorView, ViewPlugin, WidgetType, keymap, showTooltip } from "@codemirror/view";

import { SymbolIndex, declarationStart, locate } from "./symbols.js";

/** A pause in typing this long counts the uses again. */
export const RECOUNT_DELAY_MS = 600;
/** No count lines on a file longer than this: the work would show in typing. */
export const MAX_COUNTED_LENGTH = 200_000;
/** The most uses one Find usages sends. */
export const MAX_USAGES = 2000;

const isMac = typeof navigator !== "undefined" && /Mac|iPhone|iPad/.test(navigator.platform ?? "");

/** "3 usages", "1 usage", "No usages". */
export function usageLabel(count) {
  if (count === 0) return "No usages";
  return `${count} ${count === 1 ? "usage" : "usages"}`;
}

const setLenses = StateEffect.define();
const setPicker = StateEffect.define();
const setLink = StateEffect.define();

/**
 * The count lines of the file on screen: block widgets above each counted declaration, moved with edits until they are counted again.
 */
const lensField = StateField.define({
  create: () => Decoration.none,
  update(value, tr) {
    let next = value.map(tr.changes);
    for (const effect of tr.effects) if (effect.is(setLenses)) next = effect.value;
    return next;
  },
  provide: (field) => EditorView.decorations.from(field),
});

/** The pick list of several declarations, or a short note, under the name; gone at the next edit or cursor move. */
const pickerField = StateField.define({
  create: () => null,
  update(value, tr) {
    for (const effect of tr.effects) if (effect.is(setPicker)) return effect.value;
    if (value && (tr.docChanged || tr.selection)) return null;
    return value;
  },
  provide: (field) => showTooltip.compute([field], (state) => {
    const picker = state.field(field);
    return picker ? { pos: picker.pos, above: false, strictSide: false, arrow: false, create: (view) => pickerTooltip(view, picker) } : null;
  }),
});

/** The name under the pointer while Cmd (Ctrl) is held: underlined, as a link is. */
const linkField = StateField.define({
  create: () => Decoration.none,
  update(value, tr) {
    for (const effect of tr.effects) if (effect.is(setLink)) {
      const range = effect.value;
      return range ? Decoration.set([linkMark.range(range.from, range.to)]) : Decoration.none;
    }
    return tr.docChanged ? Decoration.none : value;
  },
  provide: (field) => EditorView.decorations.from(field),
});

const linkMark = Decoration.mark({ class: "cm-og-symbol-link" });

class UsagesWidget extends WidgetType {
  /** @param {ProjectSymbols} symbols @param {number} count @param {number} indent columns @param {number} delta the name's offset from the line's start */
  constructor(symbols, count, indent, delta) {
    super();
    this.symbols = symbols;
    this.count = count;
    this.indent = indent;
    this.delta = delta;
  }

  eq(other) {
    return other.count === this.count && other.indent === this.indent && other.delta === this.delta;
  }

  toDOM(view) {
    const row = document.createElement("div");
    row.className = "cm-og-usages";
    row.style.paddingLeft = `${this.indent}ch`;
    const button = document.createElement("span");
    button.className = "cm-og-usages-link";
    button.textContent = usageLabel(this.count);
    button.title = "Find usages (Shift+F12)";
    button.addEventListener("mousedown", (event) => event.preventDefault());
    button.addEventListener("click", (event) => {
      event.preventDefault();
      const lineStart = view.posAtDOM(row);
      this.symbols.findUsages(view, Math.min(lineStart + this.delta, view.state.doc.length));
    });
    row.appendChild(button);
    return row;
  }

  ignoreEvent() {
    return true;
  }
}

function pickerTooltip(view, picker) {
  const dom = document.createElement("div");
  dom.className = "cm-og-picker";
  if (picker.message) {
    dom.classList.add("cm-og-picker-note");
    dom.textContent = picker.message;
    return { dom };
  }
  const title = document.createElement("div");
  title.className = "cm-og-picker-title";
  title.textContent = `${picker.items.length} declarations of ${picker.name}`;
  dom.appendChild(title);
  picker.items.forEach((item, index) => {
    const row = document.createElement("div");
    row.className = "cm-og-picker-row";
    if (index === picker.selected) row.classList.add("cm-og-picker-selected");
    const what = document.createElement("span");
    what.className = "cm-og-picker-name";
    what.textContent = item.container ? `${item.container}.${item.name}` : item.name;
    const kind = document.createElement("span");
    kind.className = "cm-og-picker-kind";
    kind.textContent = item.kind;
    const where = document.createElement("span");
    where.className = "cm-og-picker-where";
    where.textContent = `${item.path.slice(item.path.lastIndexOf("/") + 1)}:${item.line}`;
    where.title = item.path;
    row.append(what, kind, where);
    row.addEventListener("mousedown", (event) => {
      event.preventDefault();
      picker.choose(view, index);
    });
    dom.appendChild(row);
  });
  return { dom };
}

/**
 * The project's symbols for one editor: the index, kept in step with the open documents when asked, and the editor extension that
 * offers them. One per page; the extension goes into every file's state.
 */
export class ProjectSymbols {
  #index = new SymbolIndex();
  #enabled = false;
  #docs;
  #active;
  #post;

  /**
   * @param {object} options
   * @param {() => Map<string, import("@codemirror/state").Text> | null} options.docs Every file's document; null when no project is open.
   * @param {() => string | null} options.active The file on screen.
   * @param {(message: object) => void} options.post
   */
  constructor({ docs, active, post }) {
    this.#docs = docs;
    this.#active = active;
    this.#post = post;
    this.extension = [lensField, pickerField, linkField, this.#keys(), this.#mouse(), this.#recounter()];
  }

  get enabled() {
    return this.#enabled && this.#docs() !== null;
  }

  /** Turns names into links for a room with a file tree, and off again. */
  setEnabled(enabled, view) {
    this.#enabled = enabled;
    view.dispatch({ effects: [setPicker.of(null), setLink.of(null)] });
    view.plugin(this.recounterPlugin)?.schedule(0);
  }

  /** Another file was added, removed, renamed or rewritten: the count lines on screen are counted again after a pause. */
  recount(view) {
    view.plugin(this.recounterPlugin)?.schedule(RECOUNT_DELAY_MS);
  }

  /** The index with every file as it is now. */
  index() {
    const docs = this.#docs();
    if (docs) this.#index.sync([...docs].map(([path, doc]) => [path, { key: doc, text: () => doc.toString() }]));
    return this.#index;
  }

  /**
   * Go to definition at `pos`: one declaration is opened, several are offered in a list, and on a declaration itself its usages are
   * found instead. False when names aren't on, so the key does what it otherwise would.
   */
  goToDefinition(view, pos = view.state.selection.main.head) {
    if (!this.enabled) return false;
    const path = this.#active();
    const index = this.index();
    const found = index.definitions(path, pos);
    if (!found) return this.#note(view, pos, "No name here to go to");
    if (found.declaration && found.targets.length === 0) return this.findUsages(view, pos);
    if (found.targets.length === 0) return this.#note(view, pos, `No declaration of ${found.name} in the project`);
    const items = found.targets.map((target) => {
      const symbols = index.file(target.path);
      const where = symbols ? locate(symbols, target.from) : { line: 1, column: 0 };
      return { ...target, line: where.line, column: where.column };
    });
    // The file on screen first, then by path, keeping the index's order (classes first) within a file.
    items.sort((a, b) => Number(b.path === path) - Number(a.path === path) || a.path.localeCompare(b.path));
    if (items.length === 1) {
      this.#jump(view, items[0], found);
      return true;
    }
    const picker = {
      pos: found.from,
      name: found.name,
      items,
      selected: 0,
      choose: (v, index) => {
        v.dispatch({ effects: setPicker.of(null) });
        this.#jump(v, items[index], found);
      },
    };
    view.dispatch({ effects: setPicker.of(picker) });
    return true;
  }

  /** Find usages at `pos`: every use of the name, sent to the app's Search view. */
  findUsages(view, pos = view.state.selection.main.head) {
    if (!this.enabled) return false;
    const path = this.#active();
    const index = this.index();
    const found = index.usages(path, pos);
    if (!found) return this.#note(view, pos, "No name here to find");
    view.dispatch({ effects: setPicker.of(null) });
    const hits = found.hits.slice(0, MAX_USAGES).map((hit) => {
      const where = locate(index.file(hit.path), hit.from);
      return { path: hit.path, line: where.line, column: where.column, length: hit.to - hit.from, text: where.text };
    });
    this.#post({ type: "usages", name: found.name, hits });
    return true;
  }

  /** The count lines for the file on screen, as decorations of `state`. */
  lenses(state) {
    const path = this.#active();
    if (!this.enabled || !path || state.doc.length > MAX_COUNTED_LENGTH) return Decoration.none;
    const index = this.index();
    const symbols = index.file(path);
    if (!symbols) return Decoration.none;
    const counts = index.counts();
    const widgets = [];
    let lastLine = -1;
    for (const declaration of index.counted(path)) {
      const start = declarationStart(symbols, declaration);
      if (start > state.doc.length) continue;
      const line = state.doc.lineAt(start);
      if (line.number === lastLine) continue;
      lastLine = line.number;
      const indent = /^[ \t]*/.exec(line.text)[0].replace(/\t/g, "    ").length;
      const widget = new UsagesWidget(this, counts.get(declaration.name) ?? 0, indent, declaration.from - line.from);
      widgets.push(Decoration.widget({ widget, block: true, side: -1 }).range(line.from));
    }
    return Decoration.set(widgets, true);
  }

  /**
   * Sends the jump: where it goes and where it left from (the start of the name it was asked on), each with its name, so the app can
   * find either again if edits move it before Back or Forward come to it.
   */
  #jump(view, target, found) {
    const line = view.state.doc.lineAt(found.from);
    const to = { type: "definition", path: target.path, line: target.line, column: target.column, length: target.to - target.from };
    if (target.kind !== "module") to.name = target.name;
    this.#post({ ...to, from: { path: this.#active(), line: line.number, column: found.from - line.from, name: found.name } });
  }

  #note(view, pos, message) {
    const picker = { pos, message };
    view.dispatch({ effects: setPicker.of(picker) });
    setTimeout(() => {
      if (view.state.field(pickerField, false) === picker) view.dispatch({ effects: setPicker.of(null) });
    }, 2500);
    return true;
  }

  #keys() {
    const picker = (view) => view.state.field(pickerField, false);
    const move = (by) => (view) => {
      const p = picker(view);
      if (!p?.items) return false;
      view.dispatch({ effects: setPicker.of({ ...p, selected: (p.selected + by + p.items.length) % p.items.length }) });
      return true;
    };
    const history = (type) => () => {
      if (!this.enabled) return false;
      this.#post({ type });
      return true;
    };
    return Prec.highest(
      keymap.of([
        { key: "ArrowDown", run: move(1) },
        { key: "ArrowUp", run: move(-1) },
        {
          key: "Enter",
          run: (view) => {
            const p = picker(view);
            if (!p?.items) return false;
            p.choose(view, p.selected);
            return true;
          },
        },
        {
          key: "Escape",
          run: (view) => {
            if (!picker(view)) return false;
            view.dispatch({ effects: setPicker.of(null) });
            return true;
          },
        },
        { key: "F12", run: (view) => this.goToDefinition(view) },
        { key: "Shift-F12", run: (view) => this.findUsages(view) },
        { key: "Ctrl--", run: history("back") },
        { key: "Ctrl-Shift--", run: history("forward") },
      ]),
    );
  }

  #mouse() {
    const modifier = (event) => (isMac ? event.metaKey && !event.ctrlKey : event.ctrlKey && !event.metaKey) && !event.altKey && !event.shiftKey;
    const clearLink = (view) => {
      if (view.state.field(linkField, false)?.size) view.dispatch({ effects: setLink.of(null) });
    };
    return Prec.highest(
      EditorView.domEventHandlers({
        mousedown: (event, view) => {
          if (event.button !== 0 || !modifier(event) || !this.enabled) return false;
          const pos = view.posAtCoords({ x: event.clientX, y: event.clientY });
          if (pos === null) return false;
          const symbols = this.index().file(this.#active());
          if (!symbols || !this.index().definitions(this.#active(), pos)) return false;
          event.preventDefault();
          // The click was kept from the editor, which then wouldn't have the keyboard for the pick list.
          view.focus();
          view.dispatch({ selection: { anchor: pos } });
          this.goToDefinition(view, pos);
          return true;
        },
        mousemove: (event, view) => {
          if (!modifier(event) || !this.enabled) {
            clearLink(view);
            return false;
          }
          const pos = view.posAtCoords({ x: event.clientX, y: event.clientY });
          const found = pos === null ? null : this.index().definitions(this.#active(), pos);
          const current = view.state.field(linkField, false);
          if (!found) {
            clearLink(view);
          } else {
            let same = false;
            current?.between(found.from, found.to, (from, to) => {
              if (from === found.from && to === found.to) same = true;
            });
            if (!same) view.dispatch({ effects: setLink.of({ from: found.from, to: found.to }) });
          }
          return false;
        },
        keyup: (event, view) => {
          if (event.key === "Meta" || event.key === "Control") clearLink(view);
          return false;
        },
        mouseleave: (_event, view) => {
          clearLink(view);
          return false;
        },
        // A right-click outside the selection puts the cursor where it was, so the menu's Go to definition and Find usages act there.
        contextmenu: (event, view) => {
          if (!this.enabled) return false;
          const pos = view.posAtCoords({ x: event.clientX, y: event.clientY });
          const main = view.state.selection.main;
          if (pos !== null && (pos < main.from || pos > main.to)) view.dispatch({ selection: { anchor: pos } });
          return false;
        },
      }),
    );
  }

  /** Counts again a moment after the last edit, and at once when a file is shown or names are turned on. */
  #recounter() {
    const symbols = this;
    this.recounterPlugin = ViewPlugin.fromClass(
      class {
        timer = null;
        constructor(view) {
          this.view = view;
          this.schedule(0);
        }
        update(update) {
          if (update.docChanged) this.schedule(RECOUNT_DELAY_MS);
        }
        schedule(delay) {
          clearTimeout(this.timer);
          this.timer = setTimeout(() => {
            this.timer = null;
            const lenses = symbols.lenses(this.view.state);
            const now = this.view.state.field(lensField, false);
            if (lenses.size === 0 && (!now || now.size === 0)) return;
            this.view.dispatch({ effects: setLenses.of(lenses) });
          }, delay);
        }
        destroy() {
          clearTimeout(this.timer);
        }
      },
    );
    return this.recounterPlugin;
  }
}

/** The styles of the count lines, the links and the pick list, in the editor's palette `p`. */
export function symbolStyles(p) {
  return {
    ".cm-og-usages": { fontFamily: "inherit", fontSize: "0.72em", lineHeight: "1.6", color: p.gutterText, userSelect: "none", paddingTop: "2px" },
    ".cm-og-usages-link": { cursor: "pointer", fontFamily: "-apple-system, BlinkMacSystemFont, \"Segoe UI Variable Text\", \"Segoe UI\", sans-serif" },
    ".cm-og-usages-link:hover": { color: p.infoBar, textDecoration: "underline" },
    ".cm-og-symbol-link": { textDecoration: "underline", textDecorationColor: p.cursor, cursor: "pointer" },
    ".cm-tooltip.cm-og-picker": {
      backgroundColor: p.panel,
      color: p.text,
      border: `1px solid ${p.panelBorder}`,
      borderRadius: "8px",
      padding: "4px",
      minWidth: "280px",
      maxWidth: "520px",
      fontFamily: "-apple-system, BlinkMacSystemFont, \"Segoe UI Variable Text\", \"Segoe UI\", sans-serif",
      fontSize: "12px",
      boxShadow: "0 6px 20px rgba(0, 0, 0, 0.18)",
    },
    ".cm-og-picker-note": { padding: "5px 9px", color: p.gutterText },
    ".cm-og-picker-title": { padding: "3px 8px 5px", color: p.gutterText, fontSize: "11px" },
    ".cm-og-picker-row": { display: "flex", gap: "8px", alignItems: "baseline", padding: "4px 8px", borderRadius: "5px", cursor: "pointer" },
    ".cm-og-picker-row:hover": { backgroundColor: p.activeLine },
    ".cm-og-picker-selected, .cm-og-picker-selected:hover": { backgroundColor: p.selection },
    ".cm-og-picker-name": { fontFamily: "inherit", fontWeight: "600", whiteSpace: "nowrap" },
    ".cm-og-picker-kind": { color: p.gutterText, fontSize: "11px" },
    ".cm-og-picker-where": { marginLeft: "auto", color: p.gutterText, whiteSpace: "nowrap", overflow: "hidden", textOverflow: "ellipsis" },
  };
}
