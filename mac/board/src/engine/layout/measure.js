// The one measurer of text. Widths come from metrics.json, the advances of the fonts that ship,
// never from the platform, so a layout is the same in node, on the Mac and on Windows.
//
// A character the font can't draw takes style.json's unknownAdvance (an em), so a text the fonts
// can't draw comes out wide and is refused as too big or clipped rather than guessed. Kerning is
// left out; style.json's slack covers it and any small difference in the renderer.

import METRICS from "./metrics.json" with { type: "json" };
import STYLE from "./style.json" with { type: "json" };

/** Advances by code point, in font units, for each font role of `metrics`. */
function tables(metrics) {
  const out = {};
  for (const [role, font] of Object.entries(metrics.fonts)) {
    const advances = new Map();
    for (const run of font.runs) {
      if (Array.isArray(run[1])) run[1].forEach((advance, i) => advances.set(run[0] + i, advance));
      else for (let i = 0; i < run[1]; i += 1) advances.set(run[0] + i, run[2]);
    }
    out[role] = { unitsPerEm: font.unitsPerEm, advances };
  }
  return out;
}

/** A ceiling that a sum of floating-point parts landing just above a whole number doesn't push up. */
const up = (value) => Math.max(0, Math.ceil(value - 1e-9));

/**
 * A measurer over `metrics` and `style`. A test of a layout may pass its own (for example a
 * fixed-width one) as long as it has the same two functions.
 */
export function makeMeasure({ metrics = METRICS, style = STYLE } = {}) {
  const fonts = tables(metrics);
  const font = (role) => {
    const found = fonts[role];
    if (!found) throw new Error(`measure: no font role ${JSON.stringify(role)}`);
    return found;
  };
  const lineHeight = (role) => {
    const value = style.lineHeight[role];
    if (typeof value !== "number") throw new Error(`measure: style.json has no line height for ${JSON.stringify(role)}`);
    return value;
  };

  /** One line: {w, h}. w = ceil(sum of advances × size × slack). */
  function text(str, { font: role, size }) {
    const { unitsPerEm, advances } = font(role);
    const unknown = style.unknownAdvance * unitsPerEm;
    let units = 0;
    for (const ch of String(str)) units += advances.get(ch.codePointAt(0)) ?? unknown;
    return { w: up((units * size * style.slack) / unitsPerEm), h: up(size * lineHeight(role)) };
  }

  /**
   * Lines no wider than `max`, broken at the space character. The space a line breaks at is dropped;
   * every other character is kept. A word wider than `max` stands on a line of its own. As few lines
   * as greedy filling takes, balanced: the widest line as narrow as it can be, then the lines as
   * even as they can be, so the last line never holds one short word the others could share.
   */
  function wrap(str, { font: role, size, max }) {
    const words = String(str).split(" ");
    const greedy = [];
    let line = null;
    for (const word of words) {
      if (line === null) {
        line = word;
        continue;
      }
      const longer = `${line} ${word}`;
      if (text(longer, { font: role, size }).w <= max) line = longer;
      else {
        greedy.push(line);
        line = word;
      }
    }
    greedy.push(line ?? "");
    if (greedy.length < 2) return greedy;
    return balanced(words, greedy.length, { font: role, size, max }) ?? greedy;
  }

  /**
   * The words in exactly n lines, each within max unless it is one word: first the narrowest widest
   * line, then the least sum of squared room left on each line. null when there is no such split.
   */
  function balanced(words, n, font) {
    const k = words.length;
    const width = [];
    for (let i = 0; i < k; i += 1) {
      width.push([]);
      let joined = null;
      for (let j = i; j < k; j += 1) {
        joined = joined === null ? words[j] : `${joined} ${words[j]}`;
        const w = text(joined, font).w;
        width[i].push(j === i || w <= font.max ? w : Infinity);
        if (w > font.max && j > i) break;
      }
    }
    const lineW = (i, j) => (j - i < width[i].length ? width[i][j - i] : Infinity);
    // A word wider than max on a line of its own is no line to narrow: it counts as max.
    const cost = (i, j) => Math.min(lineW(i, j), font.max);
    // widest[l][i]: the narrowest widest line of words i.. in l lines.
    const widest = Array.from({ length: n + 1 }, () => new Array(k + 1).fill(Infinity));
    widest[0][k] = 0;
    for (let l = 1; l <= n; l += 1) {
      for (let i = k - 1; i >= 0; i -= 1) {
        for (let j = i; j < k && lineW(i, j) < Infinity; j += 1) {
          const rest = widest[l - 1][j + 1];
          if (rest < Infinity) widest[l][i] = Math.min(widest[l][i], Math.max(cost(i, j), rest));
        }
      }
    }
    const top = widest[n][0];
    if (top === Infinity) return null;
    // Then the most even lines within that width.
    const ragged = Array.from({ length: n + 1 }, () => new Array(k + 1).fill(Infinity));
    const next = Array.from({ length: n + 1 }, () => new Array(k + 1).fill(-1));
    ragged[0][k] = 0;
    for (let l = 1; l <= n; l += 1) {
      for (let i = k - 1; i >= 0; i -= 1) {
        for (let j = i; j < k && lineW(i, j) < Infinity; j += 1) {
          if (cost(i, j) > top) break;
          const rest = ragged[l - 1][j + 1];
          const value = rest + (top - cost(i, j)) ** 2;
          if (rest < Infinity && value < ragged[l][i]) [ragged[l][i], next[l][i]] = [value, j];
        }
      }
    }
    const lines = [];
    for (let l = n, i = 0; l > 0; l -= 1) {
      const j = next[l][i];
      lines.push(words.slice(i, j + 1).join(" "));
      i = j + 1;
    }
    return lines;
  }

  return { text, wrap };
}

/** The measurer over the shipped fonts. */
export const measure = makeMeasure();
