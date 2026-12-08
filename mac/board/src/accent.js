// The app's colour theme on the board. The app sends the accent for each appearance (as the editor
// gets it); this works out what the page needs from it: the stylesheet that restyles Excalidraw's
// chrome, and nothing of the interviewer's ink, which is no theme's. Pure, so it is
// unit-tested in Node. Nothing here names a theme.

import { PANEL } from "./theme.js";

/**
 * The accent for each appearance. What the page uses before the app speaks, and when the app sends
 * nothing: the app's default theme, as opengrind.css has it, so the board opened outside the app
 * looks as the app does by default.
 */
export const DEFAULT_ACCENT = Object.freeze({
  light: Object.freeze({
    accent: "#5146F5", text: "#4B3FE6", tint: "rgba(81, 70, 245, 0.09)", ring: "rgba(81, 70, 245, 0.35)", stroke: "#5146F5",
  }),
  dark: Object.freeze({
    accent: "#5B4FFF", text: "#A098FF", tint: "rgba(118, 106, 255, 0.14)", ring: "rgba(118, 106, 255, 0.45)", stroke: "#8F86FF",
  }),
});

const TONES = ["accent", "text", "tint", "ring", "stroke"];

/** `#RRGGBB` or `rgba(r, g, b, a)` as [r, g, b] (0-255), or null. */
export function rgbOf(css) {
  const text = String(css).trim();
  const hex = /^#([0-9a-f]{6})$/i.exec(text);
  if (hex) {
    const n = parseInt(hex[1], 16);
    return [(n >> 16) & 255, (n >> 8) & 255, n & 255];
  }
  const rgba = /^rgba?\(\s*(\d{1,3})\s*,\s*(\d{1,3})\s*,\s*(\d{1,3})\s*(?:,\s*[\d.]+\s*)?\)$/.exec(text);
  if (rgba && [1, 2, 3].every((i) => Number(rgba[i]) <= 255)) return [1, 2, 3].map((i) => Number(rgba[i]));
  return null;
}

/**
 * Throws a TypeError unless `accent` has `light` and `dark`, each with `accent`, `text`, `tint`, `ring`
 * and `stroke` colours written as `#RRGGBB` or `rgba(r, g, b, a)`. Returns a plain copy.
 * @param {unknown} accent
 */
export function checkAccent(accent) {
  const bad = (what) => new TypeError(`accent: ${what}; expected {light, dark}, each {${TONES.join(", ")}} as #RRGGBB or rgba(...)`);
  if (accent === null || typeof accent !== "object") throw bad(`got ${JSON.stringify(accent)}`);
  const copy = {};
  for (const appearance of ["light", "dark"]) {
    const tones = accent[appearance];
    if (tones === null || typeof tones !== "object") throw bad(`${appearance} is missing`);
    copy[appearance] = {};
    for (const tone of TONES) {
      if (typeof tones[tone] !== "string" || rgbOf(tones[tone]) === null) throw bad(`${appearance}.${tone} is ${JSON.stringify(tones[tone])}`);
      copy[appearance][tone] = tones[tone].trim();
    }
  }
  return copy;
}

/** `a` moved `f` of the way to `b`, channel by channel. */
const mix = (a, b, f) => a.map((v, i) => v * (1 - f) + b[i] * f);
const hex = (rgb) => `#${rgb.map((v) => Math.round(Math.min(255, Math.max(0, v))).toString(16).padStart(2, "0")).join("")}`;
const WHITE = [255, 255, 255];
const BLACK = [0, 0, 0];

/**
 * The rules that give Excalidraw's chrome this accent, to follow board.css (opengrind.css): the same
 * variables, for the light board and for the dark one. Opaque colours are the accent mixed into the
 * panel behind them, as the stylesheet's own were.
 * @param {ReturnType<typeof checkAccent>} accent
 */
export function accentCss(accent) {
  const { light: l, dark: d } = accent;
  const lt = rgbOf(l.tint);
  const dt = rgbOf(d.tint);
  const dp = rgbOf(PANEL.dark);
  const lightDarker = hex(mix(WHITE, lt, 0.19));
  const darkDarker = hex(mix(dp, dt, 0.34));
  const darkText = rgbOf(d.text);
  const darkest = hex(mix(darkText, WHITE, 0.2));
  return `
.excalidraw {
  --opengrind-accent: ${l.accent};
  --opengrind-accent-text: ${l.text};
  --opengrind-accent-tint: ${hex(mix(WHITE, lt, 0.108))};
  --opengrind-accent-ring: ${l.ring};
  --color-primary-darker: ${l.text};
  --color-primary-darkest: ${hex(mix(rgbOf(l.text), BLACK, 0.08))};
  --color-primary-hover: ${l.text};
  --color-primary-light-darker: ${lightDarker};
  --color-brand-hover: ${l.text};
  --color-brand-active: ${hex(mix(rgbOf(l.text), BLACK, 0.08))};
  --color-slider-track: ${lightDarker};
}
.excalidraw.theme--dark {
  --opengrind-accent: ${d.accent};
  --opengrind-accent-text: ${d.text};
  --opengrind-accent-tint: ${hex(mix(dp, dt, 0.235))};
  --opengrind-accent-ring: ${d.ring};
  --color-primary: ${d.stroke};
  --color-primary-darker: ${d.text};
  --color-primary-darkest: ${darkest};
  --color-primary-hover: ${d.text};
  --color-primary-light-darker: ${darkDarker};
  --color-surface-primary-container: ${darkDarker};
  --color-brand-hover: ${d.text};
  --color-brand-active: ${darkest};
  --color-on-primary-container: ${hex(mix(darkText, WHITE, 0.43))};
  --color-slider-track: ${darkDarker};
  --color-slider-thumb: ${d.stroke};
  /* The canvas is drawn through the dark filter, so this is the light stroke: it comes out as the ink does. */
  --color-selection: ${l.stroke};
  --select-highlight-color: ${d.stroke};
}
`;
}

/** The pen-tip dot's colour as "r, g, b": the interviewer's ink, which is no theme's (the overlay is not filtered, so dark uses the lighter indigo). */
export function penDotColour(dark) {
  return rgbOf(dark ? DEFAULT_ACCENT.dark.text : DEFAULT_ACCENT.light.stroke).join(", ");
}
