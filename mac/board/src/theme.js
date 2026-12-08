// Light and dark, as the app names them. The board's chrome is restyled in opengrind.css with the
// app's "Signal" tokens (docs/mac/ui.md); this file holds what the script needs to know.

/** Theme names accepted by `setTheme`. "system" follows the web view's appearance. */
export const THEME_NAMES = Object.freeze(["light", "dark", "system"]);

/**
 * The room's editor panel (`Palette.panel`): the board is the panel, as the editor is, rather
 * than a white sheet on it. The canvas itself is transparent, so this is what shows.
 */
export const PANEL = Object.freeze({ light: "#ffffff", dark: "#131419" });

/** Returns `name` if it is a known theme name; throws otherwise. */
export function checkThemeName(name) {
  if (typeof name !== "string") throw new TypeError("theme must be a string");
  if (!THEME_NAMES.includes(name)) throw new TypeError(`unknown theme "${name}"; expected ${THEME_NAMES.join(", ")}`);
  return name;
}

/** "light" or "dark" for a theme setting, resolving "system" with the page's colour scheme. */
export function resolveTheme(name, prefersDark) {
  if (name === "system") return prefersDark ? "dark" : "light";
  return name;
}
