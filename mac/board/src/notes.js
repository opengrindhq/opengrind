// The notes column of a lesson (formats/figure.json engine.column), and the map's inset at its top (engine.map).
//
// A column at the board's right, its own share of the board: the view's free area ends at its edge (view.js freeArea's
// right), so it never covers a figure. Each line the teacher writes goes at its foot under the heading of the step it was
// written in, wiped in as a pen writes. Lines keep one size. When a new group starts, every earlier one folds to its heading
// and the new one is open; a click on a heading opens or folds it, and it stays so until the next group starts. If the open
// lines still don't fit, the oldest open groups fold too, never the last one or one the learner opened. The map's inset is a picture of
// the map's shapes, its lit part in the accent, with what is lit in words under it; a click brings the map back into view.
// Plain DOM, outside React: nothing here redraws Excalidraw.

/** The column's share of the board's width, and its least and largest width, in CSS px. */
export const NOTES_SHARE = 0.24;
export const NOTES_LEAST = 170;
export const NOTES_MOST = 320;

/** The column's width on a board `width` px wide. */
export const notesWidth = (width) => Math.round(Math.min(NOTES_MOST, Math.max(NOTES_LEAST, width * NOTES_SHARE)));

/**
 * Which groups are folded after the column's groups change from `before` to `after` (each a list of groups with lines):
 * one flag per group, or null when the folds stand as they were.
 * A new group folds every earlier one and opens itself; fewer groups or lines (a lesson started again) start afresh, the
 * same way; lines added to the last group change nothing.
 */
export function foldsAfter(before, after) {
  const lines = (groups) => groups.reduce((n, g) => n + g.lines.length, 0);
  const restarted = after.length < before.length || lines(after) < lines(before);
  if (!restarted && after.length === before.length) return null;
  return after.map((_, i) => i < after.length - 1);
}

const el = (tag, cls, text) => {
  const node = document.createElement(tag);
  if (cls) node.className = cls;
  if (text !== undefined) node.textContent = text;
  return node;
};

export class NotesColumn {
  #root;
  #map;
  #picture;
  #here;
  #list;
  #groups = [];
  /** One flag per group: folded by the rule or by the learner's click. */
  #folded = [];
  /** The groups the learner opened since the last group started: the overflow never folds them. */
  #opened = new Set();
  #onChange;

  /**
   * @param {HTMLElement} parent
   * @param {{onChange: () => void, onMap: () => void}} hooks onChange when the column shows, hides or changes width;
   *   onMap when the inset is clicked
   */
  constructor(parent, { onChange = () => {}, onMap = () => {} } = {}) {
    this.#onChange = onChange;
    this.#root = el("aside", "og-notes");
    this.#root.hidden = true;
    this.#root.setAttribute("aria-label", "Notes");
    this.#map = el("button", "og-notes__map");
    this.#map.type = "button";
    this.#map.hidden = true;
    this.#map.title = "Show the whole map";
    this.#map.addEventListener("click", () => onMap());
    this.#picture = el("div", "og-notes__picture");
    this.#here = el("div", "og-notes__here");
    this.#map.append(this.#picture, this.#here);
    this.#list = el("div", "og-notes__list");
    this.#root.append(this.#map, this.#list);
    parent.append(this.#root);
  }

  /** The column's width on the board now, in CSS px: 0 while it is hidden. */
  get width() {
    return this.#root.hidden ? 0 : this.#root.getBoundingClientRect().width;
  }

  /** The column's box on the board, [left, top, right, bottom], or null while hidden. */
  get rect() {
    if (this.#root.hidden) return null;
    const r = this.#root.getBoundingClientRect();
    return [r.left, r.top, r.right, r.bottom];
  }

  /** The board's width changed: the column's share follows it. */
  resize(boardWidth) {
    this.#root.style.width = `${notesWidth(boardWidth)}px`;
    this.#fold();
  }

  /** The column's groups as the engine holds them: [{title, lines}]; lines past those shown are new and wiped in. */
  set(groups) {
    const previous = this.#groups;
    const before = previous.reduce((n, g) => n + g.lines.length, 0);
    this.#groups = (groups ?? []).filter((g) => g.lines.length);
    const total = this.#groups.reduce((n, g) => n + g.lines.length, 0);
    const folded = foldsAfter(previous, this.#groups);
    if (folded) {
      this.#folded = folded;
      this.#opened.clear();
    }
    this.#list.replaceChildren();
    let k = 0;
    this.#groups.forEach((group, i) => {
      const box = el("section", "og-notes__group");
      if (group.title) {
        const head = el("button", "og-notes__head", group.title);
        head.type = "button";
        head.addEventListener("click", () => {
          const fold = box.dataset.folded !== "true";
          this.#folded[i] = fold;
          if (fold) this.#opened.delete(i);
          else this.#opened.add(i);
          box.dataset.folded = String(fold);
        });
        box.append(head);
      }
      const lines = el("ol", "og-notes__lines");
      for (const line of group.lines) {
        // A number keeps its unit on its line: "30 TB" never breaks between them.
        const item = el("li", k >= before && total > before ? "og-notes__line og-notes__line--new" : "og-notes__line", line.replace(/(\d)\s+(?=[A-Za-z%$€£¥]{1,4}\b)/g, "$1\u00a0"));
        lines.append(item);
        k += 1;
      }
      box.append(lines);
      this.#list.append(box);
    });
    this.#visibility();
    this.#fold();
  }

  /** The map's inset: a canvas of its shapes and what is lit, or null to take it away. */
  inset(canvas, words) {
    if (!canvas) {
      if (this.#map.hidden) return;
      this.#map.hidden = true;
      this.#picture.replaceChildren();
    } else {
      this.#picture.replaceChildren(canvas);
      this.#here.textContent = words;
      this.#map.hidden = false;
    }
    this.#visibility();
    this.#fold();
  }

  /** The inset pulses once, the laser's stand-in when a point lands on the map while it stands small here. */
  pulse() {
    if (this.#map.hidden) return;
    this.#map.classList.remove("og-notes__map--pulse");
    void this.#map.offsetWidth;
    this.#map.classList.add("og-notes__map--pulse");
  }

  /** The room the inset's picture may take, in CSS px: the column less its padding and the inset's own (opengrind.css). */
  insetRoom() {
    const width = notesWidth(this.#root.parentElement?.getBoundingClientRect().width ?? 900) - 40;
    return { width, height: Math.round(Math.min(width * 0.7, 180)) };
  }

  #visibility() {
    const hidden = this.#groups.length === 0 && this.#map.hidden;
    if (hidden === this.#root.hidden) return;
    this.#root.hidden = hidden;
    this.#onChange();
  }

  /** Sets each group's fold; if the open lines still don't fit, folds the oldest open groups, never the last one or one the
   *  learner opened; then shows the foot. */
  #fold() {
    if (this.#root.hidden) return;
    const boxes = [...this.#list.children];
    boxes.forEach((box, i) => {
      box.dataset.folded = String(Boolean(this.#folded[i]) && Boolean(box.querySelector(".og-notes__head")));
    });
    for (let i = 0; i < boxes.length - 1 && this.#list.scrollHeight > this.#list.clientHeight + 1; i++) {
      if (!this.#opened.has(i) && boxes[i].querySelector(".og-notes__head")) boxes[i].dataset.folded = "true";
    }
    this.#list.scrollTop = this.#list.scrollHeight;
  }
}
