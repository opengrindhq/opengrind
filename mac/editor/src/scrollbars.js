// Thin scroll bars that fade, for every web view in the app (the editor, the statement page,
// the board): a ~6 px thumb in the app's ink with no track, shown while a scroller scrolls
// or while the pointer is near its edge, and faded out a second after. macOS gives
// permanent legacy scroll bars when a mouse is connected and "Show scroll bars" is
// Automatic; this draws what a trackpad would. docs/mac/ui.md § Scroll bars has the reasoning.
//
// Built on its own into Resources/Editor/scrollbars.js, which the app injects into each web
// view (WebScrollbars.swift) rather than each page including it. Self-contained: it adds
// its own stylesheet and touches nothing but classes on the elements that scroll.
//
// WebKit quirk this works around: a class change on the scroller doesn't restyle its
// `::-webkit-scrollbar-thumb` (the thumb keeps its old colour), but a change to a custom
// property the thumb inherits does, and a registered property can transition. So the
// classes set `--opengrind-scrollbar-shown` (0 or 1) and the thumb's alpha is multiplied by it.

/** The real clock, the shape `systemClock` in reporter.js has (not imported: this file is built on its own). */
const systemClock = Object.freeze({
  setTimeout: (fn, ms) => setTimeout(fn, ms),
  clearTimeout: (id) => clearTimeout(id),
});

/** Timing and geometry, in milliseconds and CSS pixels. */
export const SCROLLBAR_TIMING = Object.freeze({
  /** How long the thumb stays after the last scroll, or after the pointer leaves the edge. */
  lingerMs: 1000,
  /** How close to a scroller's right (or bottom) edge the pointer shows its thumb. */
  edgePx: 16,
});

/** Classes the script sets; the stylesheet reads them. */
export const SCROLLBAR_CLASSES = Object.freeze({
  /** Set once on anything that has scrolled or been approached; carries the fade. */
  scroller: "opengrind-scroller",
  scrolling: "opengrind-scrolling",
  near: "opengrind-scroll-edge",
});

/** `data-opengrind-scrollbars="always"` on the root keeps every thumb visible. */
export const ALWAYS_ATTRIBUTE = "data-opengrind-scrollbars";

const { scroller, scrolling, near } = SCROLLBAR_CLASSES;

// The ink is the app's glyph colour (Palette.glyph3 at rest). The page follows the theme
// through `data-theme` where it has one (the editor) and `prefers-color-scheme` otherwise.
const light = "--opengrind-scrollbar-ink: 20 24 52; --opengrind-scrollbar-alpha: 0.26; --opengrind-scrollbar-alpha-hover: 0.44;";
const dark = "--opengrind-scrollbar-ink: 255 255 255; --opengrind-scrollbar-alpha: 0.24; --opengrind-scrollbar-alpha-hover: 0.42;";

export const SCROLLBAR_CSS = `
@property --opengrind-scrollbar-shown { syntax: "<number>"; inherits: true; initial-value: 0; }
:root { ${light} }
@media (prefers-color-scheme: dark) { :root { ${dark} } }
:root[data-theme="light"] { ${light} }
:root[data-theme="dark"] { ${dark} }
* { --opengrind-scrollbar-shown: 0; }
.${scroller} { transition: --opengrind-scrollbar-shown 0.3s ease-in; }
.${scroller}.${scrolling}, .${scroller}.${near}, :root[${ALWAYS_ATTRIBUTE}="always"], :root[${ALWAYS_ATTRIBUTE}="always"] * {
  --opengrind-scrollbar-shown: 1; transition-duration: 0.1s;
}
::-webkit-scrollbar { width: 10px; height: 10px; background: transparent; }
::-webkit-scrollbar-track, ::-webkit-scrollbar-corner { background: transparent; }
::-webkit-scrollbar-thumb {
  min-height: 28px; min-width: 28px; border: 2px solid transparent; border-radius: 5px; background-clip: padding-box;
  background-color: rgb(var(--opengrind-scrollbar-ink) / calc(var(--opengrind-scrollbar-alpha) * var(--opengrind-scrollbar-shown)));
}
::-webkit-scrollbar-thumb:hover, ::-webkit-scrollbar-thumb:active {
  border-width: 1px;
  background-color: rgb(var(--opengrind-scrollbar-ink) / calc(var(--opengrind-scrollbar-alpha-hover) * var(--opengrind-scrollbar-shown)));
}
`;

/**
 * Whether the point (x, y) is within `edgePx` of a scroll bar a box would have: its right
 * edge when it scrolls vertically, its bottom edge when it scrolls horizontally.
 * @param {{left: number, top: number, right: number, bottom: number}} rect
 * @param {{vertical: boolean, horizontal: boolean}} axes
 */
export function nearScrollEdge(rect, x, y, axes, edgePx = SCROLLBAR_TIMING.edgePx) {
  if (x < rect.left || x > rect.right || y < rect.top || y > rect.bottom) return false;
  return (axes.vertical && rect.right - x <= edgePx) || (axes.horizontal && rect.bottom - y <= edgePx);
}

/**
 * Which ways an element scrolls: its content overflows and its style lets it scroll. The
 * sizes are read first, so most elements under the pointer cost no style lookup.
 */
function scrollAxes(win, element, isRoot) {
  const vertical = element.scrollHeight > element.clientHeight + 1;
  const horizontal = element.scrollWidth > element.clientWidth + 1;
  if (isRoot || (!vertical && !horizontal)) return { vertical, horizontal };
  const style = win.getComputedStyle(element);
  const scrolls = (value) => value === "auto" || value === "scroll";
  return { vertical: vertical && scrolls(style.overflowY), horizontal: horizontal && scrolls(style.overflowX) };
}

/**
 * Installs the stylesheet and the listeners on `win`'s document.
 * @param {Window} win
 * @param {{always?: boolean, clock?: typeof systemClock, timing?: typeof SCROLLBAR_TIMING}} options
 *   `always`: the system says "Always show scroll bars", so thumbs stay visible.
 * @returns {{dispose(): void}}
 */
export function installScrollbars(win, { always = false, clock = systemClock, timing = SCROLLBAR_TIMING } = {}) {
  const doc = win.document;
  const root = doc.documentElement;
  const style = doc.createElement("style");
  style.textContent = SCROLLBAR_CSS;
  (doc.head ?? root).append(style);
  if (always) root.setAttribute(ALWAYS_ATTRIBUTE, "always");

  const timers = new Map();
  /** Shows `element`'s thumb now and hides it `lingerMs` after the last call. */
  const touch = (element) => {
    element.classList.add(scroller, scrolling);
    clock.clearTimeout(timers.get(element));
    timers.set(
      element,
      clock.setTimeout(() => {
        timers.delete(element);
        element.classList.remove(scrolling);
      }, timing.lingerMs),
    );
  };

  const onScroll = (event) => {
    const target = event.target === doc ? (doc.scrollingElement ?? root) : event.target;
    if (target?.classList) touch(target);
  };

  // The innermost scroller whose bar the pointer is near: walk out from what's under it.
  let edge = null;
  const setEdge = (element) => {
    if (element === edge) return;
    if (edge) {
      edge.classList.remove(near);
      touch(edge);
    }
    edge = element;
    edge?.classList.add(scroller, near);
  };
  const onMouseMove = (event) => {
    let found = null;
    for (let element = event.target; element && element.nodeType === 1; element = element.parentElement) {
      const isRoot = element === root || element === doc.body;
      const box = isRoot ? (doc.scrollingElement ?? root) : element;
      const axes = scrollAxes(win, box, isRoot);
      if (axes.vertical || axes.horizontal) {
        const rect = isRoot
          ? { left: 0, top: 0, right: win.innerWidth, bottom: win.innerHeight }
          : element.getBoundingClientRect();
        if (nearScrollEdge(rect, event.clientX, event.clientY, axes, timing.edgePx)) {
          found = box;
          break;
        }
      }
      if (isRoot) break;
    }
    setEdge(found);
  };
  const onMouseLeave = () => setEdge(null);

  const capture = { capture: true, passive: true };
  doc.addEventListener("scroll", onScroll, capture);
  doc.addEventListener("mousemove", onMouseMove, capture);
  root.addEventListener("mouseleave", onMouseLeave, capture);

  return {
    dispose() {
      doc.removeEventListener("scroll", onScroll, capture);
      doc.removeEventListener("mousemove", onMouseMove, capture);
      root.removeEventListener("mouseleave", onMouseLeave, capture);
      for (const id of timers.values()) clock.clearTimeout(id);
      timers.clear();
      style.remove();
    },
  };
}
