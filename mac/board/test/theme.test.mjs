import assert from "node:assert/strict";
import { describe, test } from "node:test";

import { PANEL, THEME_NAMES, checkThemeName, resolveTheme } from "../src/theme.js";

describe("theme", () => {
  test("light, dark and system", () => {
    assert.deepEqual(THEME_NAMES, ["light", "dark", "system"]);
    assert.equal(checkThemeName("dark"), "dark");
    assert.throws(() => checkThemeName("Dark"), /unknown theme "Dark"/);
    assert.throws(() => checkThemeName(1), TypeError);
  });

  test("system follows the page's colour scheme", () => {
    assert.equal(resolveTheme("system", true), "dark");
    assert.equal(resolveTheme("system", false), "light");
    assert.equal(resolveTheme("light", true), "light");
  });

  test("the panel colours are the room's (Palette.panel)", () => {
    assert.deepEqual({ ...PANEL }, { light: "#ffffff", dark: "#131419" });
  });
});
