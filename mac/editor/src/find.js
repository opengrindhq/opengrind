// The app's ways into finding text: the find panel from a button, and a hit the Search view listed. Pure, so it is unit-tested.

/**
 * Where a Search view hit is in `doc`: its line (1-based) and its offset and length in that line, in UTF-16 units as the app
 * counts them. A line past the end goes to the last; a hit past the line's end is cut at it.
 * @param {import("@codemirror/state").Text} doc
 * @param {number} line
 * @param {number} column
 * @param {number} length
 * @param {string | null} [text] The name that was there, for a place that may have moved since (see `nameRange`).
 * @returns {{ anchor: number, head: number }}
 */
export function matchRange(doc, line, column, length, text = null) {
  if (typeof text === "string" && text.length > 0) return nameRange(doc, line, column, length, text);
  return plainRange(doc, line, column, length);
}

const wordChar = /[\w$]/;

/**
 * A place that was a name (a use Find usages listed, a jump's end): the name where it was, or, when edits have moved it, its nearest
 * whole-word occurrence in the file, nearest line first. With none left, the place as it was given.
 */
function nameRange(doc, line, column, length, text) {
  const given = plainRange(doc, line, column, text.length);
  const holds = (from) =>
    doc.sliceString(from, from + text.length) === text &&
    !wordChar.test(doc.sliceString(from - 1, from)) &&
    !wordChar.test(doc.sliceString(from + text.length, from + text.length + 1));
  const select = (from) => ({ anchor: from, head: from + Math.min(Math.max(0, Math.trunc(length) || 0), text.length) });
  if (holds(given.anchor)) return select(given.anchor);
  const whole = doc.toString();
  const target = doc.line(Math.min(Math.max(1, Math.trunc(line) || 1), doc.lines));
  let best = null;
  for (let at = whole.indexOf(text); at !== -1; at = whole.indexOf(text, at + 1)) {
    if (!holds(at)) continue;
    const distance = Math.abs(doc.lineAt(at).number - target.number) * 1e6 + Math.abs(at - given.anchor);
    if (!best || distance < best.distance) best = { at, distance };
  }
  return best ? select(best.at) : plainRange(doc, line, column, length);
}

function plainRange(doc, line, column, length) {
  const number = Math.min(Math.max(1, Math.trunc(line) || 1), doc.lines);
  const target = doc.line(number);
  const from = Math.min(target.from + Math.max(0, Math.trunc(column) || 0), target.to);
  const to = Math.min(from + Math.max(0, Math.trunc(length) || 0), target.to);
  return { anchor: from, head: to };
}
