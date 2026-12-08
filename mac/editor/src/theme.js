// Light and dark themes in the app's "Signal" palette (docs/mac/ui.md): the background is the
// room's editor panel exactly, and the cursor, current line and selection use the app's
// accent, so the editor reads as part of the app rather than a web page in it. The accent is
// the app's colour theme: it comes in the starting config and through `setAccent`, and the
// colours made from it are worked out here. Every syntax colour is at least 4.5:1 on its
// background.

import { HighlightStyle, syntaxHighlighting } from "@codemirror/language";
import { EditorView } from "@codemirror/view";
import { tags as t } from "@lezer/highlight";

import { symbolStyles } from "./symbolNav.js";

/** Theme names accepted by `setTheme`. "system" follows the web view's appearance. */
export const THEME_NAMES = Object.freeze(["light", "dark", "system"]);

/** Font size bounds in CSS pixels; requests outside are clamped. */
export const FONT_SIZE = Object.freeze({ min: 9, max: 36, default: 14 });

// The system monospace font (SF Mono on macOS), then fallbacks for a plain browser.
export const MONO = 'ui-monospace, "SF Mono", SFMono-Regular, Menlo, Monaco, monospace';
export const UI = '-apple-system, BlinkMacSystemFont, "Helvetica Neue", sans-serif';

/**
 * The accent for each appearance, from the app's colour theme (`stroke`: lines and the caret,
 * `text`: small marks on the panel, `tint`: the wash whose colour the see-through accents
 * borrow). What the page uses before the app speaks, and when the app sends nothing: the
 * app's default theme, so a page opened outside the app looks as the app does by default.
 */
export const DEFAULT_ACCENT = Object.freeze({
  light: Object.freeze({ stroke: "#5146F5", text: "#4B3FE6", tint: "rgba(81, 70, 245, 0.09)" }),
  dark: Object.freeze({ stroke: "#8F86FF", text: "#A098FF", tint: "rgba(118, 106, 255, 0.14)" }),
});

const ACCENT_TONES = ["stroke", "text", "tint"];

/** `#RRGGBB` or `rgba(r, g, b, a)` as [r, g, b] (0-255), or null. */
function rgbOf(css) {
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
 * Throws a TypeError unless `accent` has `light` and `dark`, each with a `stroke`, `text` and
 * `tint` colour written as `#RRGGBB` or `rgba(r, g, b, a)`. Returns it as a plain copy.
 * @param {unknown} accent
 */
export function checkAccent(accent) {
  const bad = (what) => new TypeError(`accent: ${what}; expected {light, dark}, each {stroke, text, tint} as #RRGGBB or rgba(...)`);
  if (accent === null || typeof accent !== "object") throw bad(`got ${JSON.stringify(accent)}`);
  const copy = {};
  for (const appearance of ["light", "dark"]) {
    const tones = accent[appearance];
    if (tones === null || typeof tones !== "object") throw bad(`${appearance} is missing`);
    copy[appearance] = {};
    for (const tone of ACCENT_TONES) {
      if (typeof tones[tone] !== "string" || rgbOf(tones[tone]) === null) throw bad(`${appearance}.${tone} is ${JSON.stringify(tones[tone])}`);
      copy[appearance][tone] = tones[tone].trim();
    }
  }
  return copy;
}

const hex2 = (n) => Math.round(n).toString(16).padStart(2, "0");

/**
 * The palette's accent colours for one appearance. The see-through ones take the tint's colour
 * (which, in dark, is the brighter accent the panel needs); the selection is that colour mixed
 * into the background, since a selection sits behind text and has to stay opaque.
 * @param {{stroke: string, text: string, tint: string}} tones
 * @param {"light" | "dark"} name
 */
function accentColours(tones, name) {
  const dark = name === "dark";
  const [r, g, b] = rgbOf(tones.tint);
  const over = (alpha) => `rgba(${r}, ${g}, ${b}, ${alpha})`;
  const [br, bg, bb] = rgbOf(palettes[name].background);
  const mix = (f) => `#${hex2(br + (r - br) * f)}${hex2(bg + (g - bg) * f)}${hex2(bb + (b - bb) * f)}`;
  return {
    activeLine: over(dark ? 0.08 : 0.06),
    selection: mix(dark ? 0.365 : 0.22),
    cursor: tones.stroke,
    matchingBracket: over(dark ? 0.28 : 0.16),
    selectionMatch: over(dark ? 0.18 : 0.1),
    focusRing: over(dark ? 0.55 : 0.45),
    info: over(dark ? 0.16 : 0.1),
    infoBar: dark ? tones.text : tones.stroke,
  };
}

export const palettes = {
  light: {
    // The room's editor panel (Palette.panel): the editor is the panel, not a box on it.
    background: "#ffffff",
    text: "#15161d",
    // 5.1:1: the interviewer refers to code by line number.
    gutterText: "#6b6f7e",
    indentGuide: "rgba(20, 24, 52, 0.075)",
    selectionBlurred: "#e6e7ee",
    nonMatchingBracket: "rgba(240, 70, 60, 0.22)",
    searchMatch: "rgba(255, 196, 0, 0.36)",
    searchMatchSelected: "rgba(255, 149, 0, 0.55)",
    panel: "#f6f7fa",
    panelBorder: "#e2e3ea",
    field: "#ffffff",
    fieldBorder: "#d0d2db",
    error: "rgba(240, 70, 60, 0.11)",
    errorBar: "#be3329",
    syntax: {
      // Violet, not the action indigo: the accent keeps one meaning.
      keyword: "#6a3fd8",
      string: "#a6470f",
      comment: "#6e7384",
      number: "#a6470f",
      type: "#9c3584",
      typeDeclaration: "#0b6e94",
      function: "#0b7fa8",
      functionDeclaration: "#0b6e94",
      property: "#0b7fa8",
      preprocessor: "#7a5200",
      annotation: "#7a5200",
      invalid: "#be3329",
    },
  },
  dark: {
    background: "#131419",
    text: "#ecedf2",
    gutterText: "#838696",
    indentGuide: "rgba(255, 255, 255, 0.065)",
    selectionBlurred: "#2a2b35",
    nonMatchingBracket: "rgba(255, 90, 80, 0.30)",
    searchMatch: "rgba(255, 214, 10, 0.24)",
    searchMatchSelected: "rgba(255, 159, 10, 0.48)",
    panel: "#1a1b22",
    panelBorder: "#2a2b35",
    field: "#0f1014",
    fieldBorder: "#33343f",
    error: "rgba(255, 90, 80, 0.16)",
    errorBar: "#ff8077",
    syntax: {
      keyword: "#b3a8ff",
      string: "#f0a868",
      comment: "#7f8396",
      number: "#f0a868",
      type: "#f08bd0",
      typeDeclaration: "#5cc8f2",
      function: "#5cc8f2",
      functionDeclaration: "#7dd3f7",
      property: "#8fd0e8",
      preprocessor: "#f2b65a",
      annotation: "#f2b65a",
      invalid: "#ff8077",
    },
  },
};

function editorTheme(p, dark) {
  return EditorView.theme(
    {
      "&": { color: p.text, backgroundColor: p.background, height: "100%" },
      "&.cm-focused": { outline: "none" },
      // The design's 15/26, as a ratio so it follows the font-size setting.
      ".cm-scroller": { fontFamily: MONO, lineHeight: "1.733", fontVariantLigatures: "none" },
      // Room for the app's toolbar row above and its floating control dock below.
      ".cm-content": { caretColor: p.cursor, padding: "18px 0 112px", "--opengrind-indent-guide": p.indentGuide },
      ".cm-line": { padding: "0 16px 0 0" },
      ".cm-cursor, .cm-dropCursor": { borderLeftColor: p.cursor, borderLeftWidth: "2px" },
      "& > .cm-scroller > .cm-selectionLayer .cm-selectionBackground": { backgroundColor: p.selectionBlurred },
      "&.cm-focused > .cm-scroller > .cm-selectionLayer .cm-selectionBackground": { backgroundColor: p.selection },
      ".cm-content ::selection": { backgroundColor: p.selection },
      ".cm-activeLine": { backgroundColor: p.activeLine },
      ".cm-gutters": { backgroundColor: p.background, color: p.gutterText, border: "none" },
      // A 56 px gutter: numbers right-aligned, 22 px clear of the code.
      ".cm-lineNumbers .cm-gutterElement": { padding: "0 22px 0 0", minWidth: "34px", boxSizing: "content-box" },
      // The current line is tinted across the gutter too, and its number is in the text colour.
      ".cm-activeLineGutter": { backgroundColor: p.activeLine, color: p.text },
      ".cm-matchingBracket, &.cm-focused .cm-matchingBracket": { backgroundColor: p.matchingBracket, color: "inherit" },
      ".cm-nonmatchingBracket, &.cm-focused .cm-nonmatchingBracket": { backgroundColor: p.nonMatchingBracket },
      ".cm-searchMatch": { backgroundColor: p.searchMatch, borderRadius: "2px" },
      ".cm-searchMatch.cm-searchMatch-selected": { backgroundColor: p.searchMatchSelected },
      ".cm-selectionMatch": { backgroundColor: p.selectionMatch },

      // A highlighted row is tinted across gutter and code, with one bar at the far left.
      ".cm-line.cm-opengrind-error": { backgroundColor: p.error },
      ".cm-line.cm-opengrind-info": { backgroundColor: p.info },
      ".cm-gutterElement.cm-opengrind-error": {
        color: p.errorBar,
        backgroundColor: p.error,
        boxShadow: `inset 3px 0 0 ${p.errorBar}`,
        fontWeight: "600",
      },
      ".cm-gutterElement.cm-opengrind-info": {
        color: p.infoBar,
        backgroundColor: p.info,
        boxShadow: `inset 3px 0 0 ${p.infoBar}`,
        fontWeight: "600",
      },

      // Search panel and Vim status line: system UI font, native-looking controls.
      ".cm-panels": { backgroundColor: p.panel, color: p.text, fontFamily: UI, fontSize: "12px" },
      ".cm-panels.cm-panels-bottom": { borderTop: `1px solid ${p.panelBorder}` },
      ".cm-panels.cm-panels-top": { borderBottom: `1px solid ${p.panelBorder}` },
      ".cm-panel.cm-search": { padding: "6px 28px 6px 10px" },
      ".cm-panel.cm-search label": { fontSize: "12px" },
      ".cm-panel.cm-search [name=close]": { color: p.gutterText, fontSize: "16px", right: "8px", top: "4px" },
      ".cm-textfield": {
        backgroundColor: p.field,
        color: p.text,
        border: `1px solid ${p.fieldBorder}`,
        borderRadius: "5px",
        padding: "3px 6px",
        fontFamily: UI,
        fontSize: "12px",
        outline: "none",
      },
      ".cm-textfield:focus": { boxShadow: `0 0 0 3px ${p.focusRing}`, borderColor: "transparent" },
      ".cm-button": {
        backgroundImage: "none",
        backgroundColor: p.field,
        color: p.text,
        border: `1px solid ${p.fieldBorder}`,
        borderRadius: "5px",
        padding: "2px 10px",
        fontFamily: UI,
        fontSize: "12px",
      },
      ".cm-button:active": { backgroundImage: "none", backgroundColor: p.selectionBlurred },
      // The Autocomplete switch's list: the panel's colours, the code's font, the selection's colour for the chosen row.
      ".cm-tooltip.cm-tooltip-autocomplete": {
        backgroundColor: p.panel,
        color: p.text,
        border: `1px solid ${p.panelBorder}`,
        borderRadius: "8px",
        padding: "3px",
        boxShadow: dark ? "0 6px 20px rgba(0, 0, 0, 0.45)" : "0 6px 20px rgba(20, 24, 52, 0.14)",
      },
      ".cm-tooltip.cm-tooltip-autocomplete > ul": { fontFamily: MONO, fontSize: "13px", maxHeight: "14em" },
      ".cm-tooltip.cm-tooltip-autocomplete > ul > li": { padding: "2px 10px", borderRadius: "5px", lineHeight: "1.5" },
      ".cm-tooltip.cm-tooltip-autocomplete > ul > li[aria-selected]": { backgroundColor: p.selection, color: p.text },
      ".cm-completionMatchedText": { textDecoration: "none", fontWeight: "700", color: p.infoBar },
      ".cm-vim-panel": { fontFamily: MONO, fontSize: "12px", padding: "2px 10px", minHeight: "1.5em" },
      ".cm-vim-panel input": { color: p.text, fontFamily: MONO },
      ...symbolStyles(p),
    },
    { dark },
  );
}

function highlightStyle(s) {
  return HighlightStyle.define([
    { tag: [t.keyword, t.self, t.null, t.bool, t.atom, t.standard(t.typeName)], color: s.keyword, fontWeight: "600" },
    { tag: [t.string, t.escape, t.regexp], color: s.string },
    { tag: t.comment, color: s.comment },
    { tag: [t.number, t.literal], color: s.number },
    { tag: [t.typeName, t.className, t.namespace], color: s.type },
    { tag: [t.definition(t.typeName), t.definition(t.className)], color: s.typeDeclaration },
    { tag: [t.function(t.variableName), t.function(t.propertyName)], color: s.function },
    { tag: t.function(t.definition(t.variableName)), color: s.functionDeclaration },
    { tag: t.propertyName, color: s.property },
    { tag: [t.processingInstruction, t.meta, t.special(t.name)], color: s.preprocessor },
    { tag: t.annotation, color: s.annotation },
    { tag: t.invalid, color: s.invalid },
  ]);
}

/** The whole palette for "light" or "dark" in this accent. */
export function paletteFor(name, accent = DEFAULT_ACCENT) {
  return { ...palettes[name], ...accentColours(accent[name], name) };
}

const themes = new Map();

/**
 * The editor theme and syntax colours for "light" or "dark", in the app's accent.
 * @param {"light" | "dark"} name
 * @param {object} [accent] As `checkAccent` takes it; the default accent when left out.
 */
export function themeExtension(name, accent = DEFAULT_ACCENT) {
  const key = `${name}|${ACCENT_TONES.map((t) => accent[name][t]).join("|")}`;
  let theme = themes.get(key);
  if (!theme) {
    const palette = paletteFor(name, accent);
    theme = [editorTheme(palette, name === "dark"), syntaxHighlighting(highlightStyle(palette.syntax))];
    themes.set(key, theme);
  }
  return theme;
}

/**
 * Throws a TypeError naming the accepted values unless `name` is a theme name.
 * @param {unknown} name
 * @returns {string}
 */
export function checkThemeName(name) {
  if (typeof name !== "string" || !THEME_NAMES.includes(name)) {
    throw new TypeError(`unknown theme ${JSON.stringify(name)}; expected one of ${THEME_NAMES.join(", ")}`);
  }
  return name;
}

/**
 * Clamps a requested font size to the supported range, or throws a TypeError for a
 * value that is not a finite number.
 * @param {unknown} px
 * @returns {number}
 */
export function checkFontSize(px) {
  if (typeof px !== "number" || !Number.isFinite(px)) {
    throw new TypeError(`font size must be a finite number of pixels, got ${JSON.stringify(px)}`);
  }
  return Math.min(FONT_SIZE.max, Math.max(FONT_SIZE.min, px));
}

/**
 * The font-size part of the theme. Kept separate so changing the size only swaps this
 * small extension, and set on the scroller (not the whole editor) so the search panel
 * keeps its UI-sized font.
 * @param {number} px
 */
export function fontSizeExtension(px) {
  return EditorView.theme({ ".cm-scroller": { fontSize: `${px}px` } });
}
