import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { describe, test } from "node:test";

import { DEFAULT_ACCENT, accentCss, checkAccent, penDotColour, rgbOf } from "../src/accent.js";
import { TONES } from "../src/engine/ink.js";
import { INK, base } from "../src/ink.js";

const css = readFileSync(new URL("../src/opengrind.css", import.meta.url), "utf8");

/** `--name: value` pairs of the rule that opens with `selector {`, the first one in opengrind.css or in `text`. */
function variables(text, selector) {
  const start = text.indexOf(`${selector} {`);
  assert.ok(start >= 0, `${selector} not found`);
  const body = text.slice(start, text.indexOf("\n}", start));
  return Object.fromEntries([...body.matchAll(/(--[\w-]+):\s*([^;]+);/g)].map((m) => [m[1], m[2].trim()]));
}

const green = {
  light: { accent: "#0A7A40", text: "#08733A", tint: "rgba(10, 122, 64, 0.09)", ring: "rgba(10, 122, 64, 0.35)", stroke: "#0A7A40" },
  dark: { accent: "#0B8A4A", text: "#5ED69A", tint: "rgba(30, 170, 100, 0.15)", ring: "rgba(40, 180, 110, 0.45)", stroke: "#3CC47A" },
};

const near = (a, b, tolerance) => rgbOf(a).every((v, i) => Math.abs(v - rgbOf(b)[i]) <= tolerance);

describe("accent for the board", () => {
  test("the default accent gives the chrome opengrind.css has (a few shades of a channel at most)", () => {
    const made = accentCss(DEFAULT_ACCENT);
    for (const [selector, mine] of [[".excalidraw", ".excalidraw"], [".excalidraw.theme--dark", ".excalidraw.theme--dark"]]) {
      const was = variables(css, selector);
      const now = variables(made, mine);
      assert.ok(Object.keys(now).length >= 10, `${selector}: ${Object.keys(now).length} variables`);
      for (const [name, value] of Object.entries(now)) {
        const old = was[name];
        assert.ok(old !== undefined, `${selector} ${name} is not in opengrind.css`);
        // Excalidraw's own dark value, a darker indigo the filter turns light; the accent's light stroke does the same for any
        // accent, and for the default it shows a little less light (#a197ff, not #b4b0ff).
        if (name === "--color-selection" && selector !== ".excalidraw") {
          assert.equal(value, DEFAULT_ACCENT.light.stroke);
          continue;
        }
        // A variable that points at another is checked through the one it points at.
        const resolved = old.startsWith("var(") ? was[old.slice(4, -1)] ?? variables(css, ".excalidraw")[old.slice(4, -1)] : old;
        if (rgbOf(resolved) === null) assert.equal(value, resolved, `${selector} ${name}`);
        else assert.ok(near(value, resolved, 14), `${selector} ${name}: ${value} vs ${resolved}`);
      }
    }
  });

  test("another accent changes every one of those variables", () => {
    const was = accentCss(DEFAULT_ACCENT);
    const now = accentCss(green);
    for (const selector of [".excalidraw", ".excalidraw.theme--dark"]) {
      const a = variables(was, selector);
      const b = variables(now, selector);
      assert.deepEqual(Object.keys(b), Object.keys(a));
      for (const name of Object.keys(a)) assert.notEqual(b[name], a[name], `${selector} ${name} stayed ${a[name]}`);
    }
    assert.ok(!/#5146f5|#5b4fff|#a098ff|rgba\(81, 70|rgba\(118, 106/i.test(now), "nothing of the default's is left");
  });


  test("the interviewer's ink is the same indigo in every theme, and the chrome is not", () => {
    assert.deepEqual({ ...INK }, { stroke: "#5146f5", muted: "#8a84f6", tint: "#dedbfd", wash: "#efedfe" });
    assert.throws(() => { "use strict"; INK.stroke = "#0a7a40"; }, TypeError, "nothing can recolour it");
    assert.equal(TONES.ink.stroke, "#5146f5");
    assert.equal(TONES.accent.fill, "#dedbfd");
    assert.equal({ ...base }.strokeColor, "#5146f5");
    assert.equal(TONES.good.stroke, "#2f9e44");
    const chrome = accentCss(green);
    assert.ok(chrome.includes("#0A7A40") && chrome.includes("#5ED69A"), "the chrome follows the accent");
    for (const ink of Object.values(INK)) assert.ok(!chrome.toLowerCase().includes(ink), `the accent's css has no ${ink}`);
  });

  test("the pen-tip dot is the interviewer's indigo, light on the dark panel, whatever the accent", () => {
    assert.equal(penDotColour(false), "81, 70, 245");
    assert.equal(penDotColour(true), rgbOf(DEFAULT_ACCENT.dark.text).join(", "));
  });

  test("a bad accent is rejected, naming what is wrong", () => {
    assert.deepEqual(checkAccent(green), green);
    assert.throws(() => checkAccent(undefined), /accent/);
    assert.throws(() => checkAccent({ light: green.light }), /dark is missing/);
    assert.throws(() => checkAccent({ ...green, dark: { ...green.dark, ring: "blue" } }), /dark.ring is "blue"/);
    assert.throws(() => checkAccent({ ...green, light: { ...green.light, stroke: undefined } }), /light.stroke/);
  });
});
