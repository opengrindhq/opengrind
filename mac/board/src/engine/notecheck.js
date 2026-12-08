// What a note's own numbers say, checked before it is drawn (figure.json engine.note, refusal bad-number). Only what can be
// checked exactly is refused: a product or sum written out whose result is wrong, a working that corrects itself inside the
// note, and a variable of the run on the board given a number other than its value at the run's step. Ordinary words, and
// numbers that no rule here reads, are never refused.

const NUMBER = String.raw`(?:\d{1,3}(?:,\d{3})+|\d+)(?:\.\d+)?`;
/** An operator between two numbers: × * · + need no space; x and the minus signs need one each side, as a range or a dash has none. */
const OPERATOR = String.raw`(?:\s*[×*·+]\s*|\s+[xX\-−–]\s+)`;
const SUM = `${NUMBER}(?:${OPERATOR}${NUMBER})+`;
/** A magnitude word or letter after a result (2B, 2.5M, 3k, 2 million): the result is not a plain number, so it is not read. */
const MAGNITUDE = String.raw`\s*(?:thousand|million|billion|trillion|bn|[kKmMbB])\b`;
/**
 * A sum, then =, then its result: a result that starts a longer sum, or is cut short by a digit, a percent sign or a letter
 * (2B, 3k, 1e9), or is followed by a magnitude word (2 million), is not read.
 */
const STATEMENT = new RegExp(String.raw`(${SUM})\s*=\s*(-?${NUMBER})(?![\d.]*\d)(?![%÷/^\p{L}])(?!${MAGNITUDE})(?!\s*[×*·+÷/^]|\s+[xX\-−–]\s+\d)`, "gu");
/** A sum cut off by an ellipsis. */
const TRAILS = new RegExp(String.raw`(${SUM})\s*(?:\.\.\.|…)`, "u");
const SUM_AT = new RegExp(SUM, "u");
const SPLIT = new RegExp(`(${OPERATOR})`, "u");

const plain = (text) => Number(text.replaceAll(",", ""));
const places = (text) => text.split(".")[1]?.length ?? 0;
/** A sum without its spaces, every product sign one: two writings of one sum compare equal. */
const compact = (sum) => sum.replace(/\s+/g, "").replace(/[*·xX]/g, "×").replace(/[−–]/g, "-");

/** The value of a sum: products first, then sums and differences, left to right. */
function valueOf(sum) {
  const parts = sum.split(SPLIT);
  const terms = [plain(parts[0])];
  const adds = [];
  for (let i = 1; i < parts.length; i += 2) {
    const sign = parts[i].trim();
    const next = plain(parts[i + 1]);
    if (sign === "+" || sign === "-" || sign === "−" || sign === "–") {
      adds.push(sign === "+");
      terms.push(next);
    } else terms[terms.length - 1] *= next;
  }
  return terms.slice(1).reduce((total, term, i) => (adds[i] ? total + term : total - term), terms[0]);
}

/** Whether the text before a sum leaves it a sum of its own: not the tail of a longer one, a bracketed one or a word's end. */
function standsAlone(text, at) {
  if (at > 0 && /[\w.)\]^,]/u.test(text[at - 1])) return false;
  return !/[×*·+÷/^(\-−–]$/u.test(text.slice(0, at).trimEnd());
}

/** The first sum written out with a result that is not its value, or null. */
function wrongSum(words) {
  for (const found of words.matchAll(STATEMENT)) {
    if (!standsAlone(words, found.index)) continue;
    const [, sum, said] = found;
    const value = valueOf(sum);
    // A sum with a decimal is right to the place its result is written to: 2.3 × 1.1 = 2.5.
    const right = sum.includes(".") || said.includes(".") ? Math.abs(value - plain(said)) <= 0.5 * 10 ** -places(said) + 1e-9 : value === plain(said);
    if (!right) return { sum: sum.replace(/\s+/g, " "), said, value: String(Number(value.toFixed(6))) };
  }
  return null;
}

/** A working that is cut off and written again: a sum before an ellipsis, then another sum after it. */
function correction(words) {
  const cut = TRAILS.exec(words);
  if (!cut) return null;
  const after = SUM_AT.exec(words.slice(cut.index + cut[0].length));
  if (!after || compact(after[0]) === compact(cut[1])) return null;
  return { first: cut[1].replace(/\s+/g, " "), second: after[0].replace(/\s+/g, " ") };
}

/** Words that, before a variable, make the number after it a past or coming value, not the value now. */
const NOT_NOW = /\b(?:next|then|will|would|becomes?|if|after|was|were|before|old|from|until)\b/iu;
/** Names too common as words, or that index something the note may mean another of, to be read as a variable. */
const NOT_VARIABLES = new Set(["the", "and", "for", "not", "now", "new", "old", "was", "one", "two", "all", "any", "row", "col", "idx", "index", "column"]);
/** What may stand between a variable's name and its number and keep the number the name's value. */
const BETWEEN = String.raw`(?:\s*[=:]{1,2}\s*|\s+(?:is now|is still|is|now|still|stays at|stays|stay|at|so far|equals)\s+|\s+)`;

/** The first variable named with a number that is not its value, or null. `values` is name to number. */
function wrongValue(words, values) {
  for (const [name, value] of values) {
    if ([...name].length < 3 || NOT_VARIABLES.has(name.toLowerCase())) continue;
    const escaped = name.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");
    const read = new RegExp(
      String.raw`(?<![\w.\-])${escaped}(?![\w.\-])${BETWEEN}(-?\d+(?:\.\d+)?)(?![\d.]*\d)(?![A-Za-z%°])(?!\s*(?:[×*·+÷/^%=<>≤≥≠≈]|→|->|\.\.\.|…|[xX\-−–]\s|to\b))`,
      "giu",
    );
    for (const found of words.matchAll(read)) {
      const clause = words.slice(0, found.index).split(/[,;.:()→]|->/u).pop();
      if (NOT_NOW.test(clause)) continue;
      if (Number(found[1]) !== value) return { name, said: found[1], value: String(value) };
    }
  }
  return null;
}

/**
 * What is wrong with a note's numbers, as a refusal {code, hint}, or null when nothing the rules can check is wrong.
 * @param {string} words the note's words, lines joined by line breaks
 * @param {Map<string, number>} values the numbers of the run's variables at its step now (empty with no run on the board)
 * @param {string} where the run's step now, in words, for the hint
 */
export function checkNote(words, values = new Map(), where = "") {
  const text = String(words ?? "");
  const sum = wrongSum(text);
  if (sum) return { code: "bad-number", hint: `${sum.sum} = ${sum.said} is not right: ${sum.sum} is ${sum.value}; write the working as it comes out, or leave it out` };
  const again = correction(text);
  if (again) return { code: "bad-number", hint: `the note corrects itself (${again.first}... then ${again.second}): write the working that stands, once, with no ellipsis` };
  const value = wrongValue(text, values);
  if (value) return { code: "bad-number", hint: `the run has ${value.name} at ${value.value}${where ? ` ${where}` : ""}, and the note says ${value.said}: write the value the run line gives` };
  return null;
}
