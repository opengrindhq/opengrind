// The one measurer: widths from the shipped fonts' advances, never from the platform.

import assert from "node:assert/strict";
import { describe, test } from "node:test";

import METRICS from "../../../src/engine/layout/metrics.json" with { type: "json" };
import STYLE from "../../../src/engine/layout/style.json" with { type: "json" };
import { makeMeasure, measure } from "../../../src/engine/layout/measure.js";

const ROLES = Object.keys(METRICS.fonts);
const SIZES = Object.values(STYLE.sizes);
const PRINTABLE = Array.from({ length: 0x7f - 0x20 }, (_, i) => String.fromCodePoint(0x20 + i));
/** A code point no font draws: the last of a private use plane. */
const UNDRAWN = String.fromCodePoint(0x10fffd);

function covered(role) {
  const set = new Set();
  for (const run of METRICS.fonts[role].runs) {
    const n = Array.isArray(run[1]) ? run[1].length : run[1];
    for (let i = 0; i < n; i += 1) set.add(run[0] + i);
  }
  return set;
}

describe("metrics.json", () => {
  test("names the two roles style.json has line heights for", () => {
    assert.deepEqual(ROLES.sort(), Object.keys(STYLE.lineHeight).sort());
  });

  test("runs are in order, don't overlap, and hold whole advances", () => {
    for (const role of ROLES) {
      let next = -1;
      for (const run of METRICS.fonts[role].runs) {
        assert.ok(run[0] > next, `${role}: run at ${run[0]} overlaps`);
        const advances = Array.isArray(run[1]) ? run[1] : Array(run[1]).fill(run[2]);
        assert.ok(advances.length > 0 && advances.every((a) => Number.isInteger(a) && a >= 0), `${role}: run at ${run[0]}`);
        next = run[0] + advances.length - 1;
      }
    }
  });

  test("every printable ASCII character is drawn by both fonts", () => {
    for (const role of ROLES) {
      const set = covered(role);
      for (const ch of PRINTABLE) assert.ok(set.has(ch.codePointAt(0)), `${role} lacks ${JSON.stringify(ch)}`);
      assert.ok(!set.has(UNDRAWN.codePointAt(0)));
    }
  });
});

describe("measure.text", () => {
  test("is ceil(sum of advances × size × slack), and one line high", () => {
    for (const role of ROLES) {
      const { unitsPerEm } = METRICS.fonts[role];
      for (const size of SIZES) {
        const one = measure.text(UNDRAWN, { font: role, size });
        assert.equal(one.w, Math.ceil(STYLE.unknownAdvance * size * STYLE.slack - 1e-9), "an undrawn character is one em");
        assert.equal(one.h, Math.ceil(size * STYLE.lineHeight[role] - 1e-9));
        assert.equal(measure.text("", { font: role, size }).w, 0);
        const two = measure.text(UNDRAWN + UNDRAWN, { font: role, size });
        assert.equal(two.w, Math.ceil(2 * STYLE.unknownAdvance * size * STYLE.slack - 1e-9));
        assert.ok(unitsPerEm > 0);
      }
    }
  });

  test("grows with the text and never shrinks when a character is added", () => {
    for (const role of ROLES) {
      let text = "";
      let last = 0;
      for (const ch of PRINTABLE) {
        text += ch;
        const { w } = measure.text(text, { font: role, size: STYLE.sizes.words });
        assert.ok(w >= last, `${role}: ${JSON.stringify(text)}`);
        last = w;
      }
    }
  });

  test("a text the fonts can't draw is sized wide, not guessed", () => {
    for (const role of ROLES) {
      const drawn = measure.text("ab", { font: role, size: 20 }).w;
      const undrawn = measure.text(UNDRAWN + UNDRAWN, { font: role, size: 20 }).w;
      assert.ok(undrawn > drawn, role);
    }
  });

  test("mono gives every printable character one width", () => {
    const widths = new Set(PRINTABLE.map((ch) => measure.text(ch.repeat(10), { font: "mono", size: 16 }).w));
    assert.equal(widths.size, 1);
  });

  test("counts characters by code point, not UTF-16 unit", () => {
    const pair = measure.text(UNDRAWN, { font: "hand", size: 20 }).w;
    assert.equal(pair, measure.text("\u{10FFFC}", { font: "hand", size: 20 }).w);
  });

  test("an unknown font role throws", () => {
    assert.throws(() => measure.text("a", { font: "bold", size: 12 }));
  });
});

describe("measure.wrap", () => {
  const sample = "one two three four five six seven eight nine ten eleven twelve";

  test("keeps every word, breaks only at spaces, and stays within max", () => {
    for (const role of ROLES) {
      for (const max of [40, 120, 300, 10_000]) {
        const lines = measure.wrap(sample, { font: role, size: 16, max });
        assert.equal(lines.join(" "), sample);
        for (const line of lines) {
          const fits = measure.text(line, { font: role, size: 16 }).w <= max;
          assert.ok(fits || !line.includes(" "), `${role} ${max}: ${JSON.stringify(line)}`);
        }
      }
    }
  });

  /** Greedy filling, the line count the wrap must keep and the widest line it must not pass. */
  const greedy = (str, max) => {
    const out = [];
    for (const word of str.split(" ")) {
      const longer = out.length ? `${out[out.length - 1]} ${word}` : word;
      if (out.length && measure.text(longer, { font: "hand", size: 16 }).w <= max) out[out.length - 1] = longer;
      else out.push(word);
    }
    return out;
  };
  const w = (line) => measure.text(line, { font: "hand", size: 16 }).w;

  test("takes as few lines as greedy filling, none wider than greedy's widest", () => {
    for (const max of [60, 90, 120, 200, 300]) {
      const lines = measure.wrap(sample, { font: "hand", size: 16, max });
      const filled = greedy(sample, max);
      assert.equal(lines.length, filled.length, `max ${max}`);
      assert.ok(Math.max(...lines.map(w)) <= Math.max(...filled.map(w)), `max ${max}`);
    }
  });

  test("balances the lines: no short last word the line before could take", () => {
    // Greedy filling leaves "in" alone: the balanced lines share the words out.
    const words = "the reading is kept in";
    const max = w("the reading is kept") + 1;
    assert.deepEqual(greedy(words, max), ["the reading is kept", "in"]);
    const lines = measure.wrap(words, { font: "hand", size: 16, max });
    assert.equal(lines.length, 2);
    assert.ok(lines[1].split(" ").length >= 2, JSON.stringify(lines));
    assert.ok(Math.max(...lines.map(w)) < w("the reading is kept"));
  });

  test("keeps runs of spaces and the empty text", () => {
    assert.deepEqual(measure.wrap("", { font: "hand", size: 16, max: 50 }), [""]);
    assert.equal(measure.wrap("a  b", { font: "hand", size: 16, max: 10_000 })[0], "a  b");
  });
});

describe("makeMeasure", () => {
  test("takes other metrics and style, as a test of a layout may", () => {
    const fixed = makeMeasure({
      metrics: { fonts: { hand: { unitsPerEm: 10, runs: [[32, 95, 6]] }, mono: { unitsPerEm: 10, runs: [[32, 95, 6]] } } },
      style: { ...STYLE, slack: 1, unknownAdvance: 1 },
    });
    assert.equal(fixed.text("abcd", { font: "hand", size: 10 }).w, 24);
    assert.equal(fixed.text(UNDRAWN, { font: "mono", size: 10 }).w, 10);
  });
});
