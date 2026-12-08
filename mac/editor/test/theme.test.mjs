import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { DEFAULT_ACCENT, FONT_SIZE, THEME_NAMES, checkAccent, checkFontSize, checkThemeName, paletteFor, themeExtension } from "../src/theme.js";

describe("theme", () => {
  test("light and dark exist; system is accepted as a setting", () => {
    assert.deepEqual(THEME_NAMES, ["light", "dark", "system"]);
    assert.ok(themeExtension("light"));
    assert.ok(themeExtension("dark"));
    assert.notEqual(themeExtension("light"), themeExtension("dark"));
  });

  test("unknown theme names are rejected", () => {
    assert.equal(checkThemeName("dark"), "dark");
    assert.throws(() => checkThemeName("Dark"), /unknown theme "Dark"/);
    assert.throws(() => checkThemeName(null), TypeError);
  });

  test("font sizes are clamped, non-numbers rejected", () => {
    assert.equal(checkFontSize(15), 15);
    assert.equal(checkFontSize(13.5), 13.5);
    assert.equal(checkFontSize(2), FONT_SIZE.min);
    assert.equal(checkFontSize(500), FONT_SIZE.max);
    assert.throws(() => checkFontSize("14"), TypeError);
    assert.throws(() => checkFontSize(Number.NaN), TypeError);
    assert.throws(() => checkFontSize(Number.POSITIVE_INFINITY), TypeError);
  });
});

describe("accent", () => {
  // The values the palette had before the accent came from the app, written out here as they were.
  const before = {
    light: {
      activeLine: "rgba(81, 70, 245, 0.06)", selection: "#d9d6fe", cursor: "#5146f5", matchingBracket: "rgba(81, 70, 245, 0.16)",
      selectionMatch: "rgba(81, 70, 245, 0.1)", focusRing: "rgba(81, 70, 245, 0.45)", info: "rgba(81, 70, 245, 0.1)", infoBar: "#5146f5",
    },
    dark: {
      activeLine: "rgba(118, 106, 255, 0.08)", selection: "#37336e", cursor: "#8e85ff", matchingBracket: "rgba(118, 106, 255, 0.28)",
      selectionMatch: "rgba(118, 106, 255, 0.18)", focusRing: "rgba(118, 106, 255, 0.55)", info: "rgba(118, 106, 255, 0.16)", infoBar: "#a098ff",
    },
  };
  const channels = (css) => (css.startsWith("#") ? [1, 3, 5].map((i) => parseInt(css.slice(i, i + 2), 16)) : css.match(/[\d.]+/g).map(Number));

  test("the default accent gives the colours the editor always had (within a shade of a channel)", () => {
    for (const name of ["light", "dark"]) {
      const palette = paletteFor(name);
      for (const [key, was] of Object.entries(before[name])) {
        const now = channels(palette[key]);
        const old = channels(was);
        assert.equal(now.length, old.length, `${name} ${key}: ${palette[key]} vs ${was}`);
        now.forEach((n, i) => assert.ok(Math.abs(n - old[i]) <= 1.01, `${name} ${key}: ${palette[key]} vs ${was}`));
      }
    }
  });

  test("another accent reaches every accent colour and nothing else", () => {
    const green = {
      light: { stroke: "#0A7A40", text: "#08733A", tint: "rgba(10, 122, 64, 0.09)" },
      dark: { stroke: "#3CC47A", text: "#5ED69A", tint: "rgba(30, 170, 100, 0.15)" },
    };
    for (const name of ["light", "dark"]) {
      const was = paletteFor(name);
      const now = paletteFor(name, green);
      const changed = Object.keys(was).filter((k) => k !== "syntax" && was[k] !== now[k]).sort();
      assert.deepEqual(changed, Object.keys(before[name]).sort());
      assert.deepEqual(now.syntax, was.syntax);
      assert.equal(now.cursor, green[name].stroke);
    }
    assert.notEqual(themeExtension("dark", green), themeExtension("dark"));
    assert.equal(themeExtension("dark", green), themeExtension("dark", structuredClone(green)), "the same accent is built once");
  });

  test("a bad accent is rejected, naming what is wrong", () => {
    assert.deepEqual(checkAccent(DEFAULT_ACCENT), DEFAULT_ACCENT);
    assert.throws(() => checkAccent(null), /accent/);
    assert.throws(() => checkAccent({ light: DEFAULT_ACCENT.light }), /dark is missing/);
    assert.throws(() => checkAccent({ ...DEFAULT_ACCENT, dark: { ...DEFAULT_ACCENT.dark, tint: "indigo" } }), /dark.tint is "indigo"/);
    assert.throws(() => checkAccent({ ...DEFAULT_ACCENT, light: { ...DEFAULT_ACCENT.light, stroke: "#12345" } }), /light.stroke/);
  });
});
