// The parts an address names in one resolved figure (package P3), by formats/figure.json address.
//
// The grammar comes from the format files: the tokens of figure.json address and cues.json, filled into
// each other as the reference's expand() does. Nothing here is a pattern of its own but the split of an
// address into its target's alternatives, which the token target lists in this order.

import { cues as CUES, figure as RULES } from "./formats.js";
import { refuse, caught } from "./values.js";

const TOKENS = { ...RULES.address.tokens, ...CUES.tokens };

/** A pattern with <token> names filled in, however deep they nest. */
export function expand(pattern, tokens = TOKENS) {
  for (let i = 0; i < 8; i++) {
    let n = 0;
    pattern = pattern.replace(/<([a-z]+)>/g, (_, name) => {
      n += 1;
      if (!Object.hasOwn(tokens, name)) throw new Error(`no token ${name}`);
      return tokens[name];
    });
    if (!n) return pattern;
  }
  throw new Error(`tokens nest too deep in ${pattern}`);
}

const whole = (source) => new RegExp(`^(?:${source})$`, "u");
const ADDRESS = whole(expand("<address>"));
const STORED = whole(expand(RULES.address.stored));
const LIVE = whole(expand("(?:<id>:)?<live>"));
const ID = whole(expand("<id>"));
const INT = whole(expand("<int>"));
const WORDS = whole(expand("<words>"));
const ALL = "all";

/** Words folded for comparing: figure.json address.wordsMatch. */
export function keyOf(text) {
  return text.toLowerCase().replace(/[-_]/g, " ").replace(/ +/g, " ").replace(/^ +| +$/g, "");
}

const LETTER_OR_DIGIT = /[\p{L}\p{N}]/u;

/** Whether folded words stand in a folded text as whole words: no letter or digit on either side. */
export function wholeWord(words, text) {
  if (!words) return false;
  for (let from = text.indexOf(words); from >= 0; from = text.indexOf(words, from + 1)) {
    const before = [...text.slice(0, from)].pop();
    const after = [...text.slice(from + words.length)][0];
    if (!(before && LETTER_OR_DIGIT.test(before)) && !(after && LETTER_OR_DIGIT.test(after))) return true;
  }
  return false;
}

/** The value at a JSON pointer. */
export function at(node, pointer) {
  for (const piece of pointer.split("/").slice(1)) {
    if (node === undefined || node === null) return undefined;
    node = node[piece.replace(/~1/g, "/").replace(/~0/g, "~")];
  }
  return node;
}

/** A part's own words: its names written in double quotes (the reference's part_words). */
export function textsOf(resolved, part) {
  return part.names.filter((n) => n.length > 1 && n.startsWith('"') && n.endsWith('"')).map((n) => n.slice(1, -1));
}

/** One address, read by the grammar: a run's address, or the figure before its colon and the target. */
function parse(address) {
  if (typeof address !== "string") return null;
  if (STORED.test(address) || (LIVE.test(address) && address.includes("@"))) return { kind: "run" };
  if (!ADDRESS.test(address)) return null;
  const colon = address.startsWith('"') ? null : /^([a-z][a-z0-9]*(?:-[a-z0-9]+)*):/.exec(address);
  if (colon && address.split('"')[0].includes(":")) return { figure: colon[1], target: address.slice(colon[0].length) };
  return { figure: null, target: address };
}

/**
 * Words matched against parts: figure.json address.wordsMatch. An exact match of the whole text, then the
 * shortest text that holds the words as whole words. Two parts that tie on those are ambiguous, and refused
 * naming them, unless one holds the other.
 */
function byWords(parts, words, near, stored) {
  const want = keyOf(words);
  const size = (t) => [...t].length;
  let tied = parts.filter((p) => textsOf(null, p).some((w) => keyOf(w) === want));
  if (!tied.length) {
    const inside = [];
    for (const p of parts) {
      const hits = textsOf(null, p).map(keyOf).filter((w) => wholeWord(want, w));
      if (hits.length) inside.push([Math.min(...hits.map(size)), p]);
    }
    if (!inside.length) return null;
    const shortest = Math.min(...inside.map(([n]) => n));
    tied = inside.filter(([n]) => n === shortest).map(([, p]) => p);
  }
  // Words that more than one part says are refused, naming the parts, never guessed (figure.json address.wordsMatch). A part
  // inside another that says them too is the same place, the outer one.
  if (tied.length > 1) {
    const keys = new Set(tied.map((p) => p.key));
    const outer = tied.filter((p) => !tied.some((q) => q !== p && keys.has(q.key) && insideOf(parts, p, q.key)));
    if (outer.length > 1 || stored) {
      const named = outer.map((p) => p.names.find((n) => typeof n === "string" && !n.startsWith('"')) ?? p.key).slice(0, 4);
      refuse("ambiguous", `"${words}"`, `more than one part says "${words}": name one, as ${named.join(" or ")}`);
    }
    tied = outer;
  }
  return [tied[0].key];
}

/**
 * The addresses that work on a figure, for a refusal's hint (figure.json address.search): its parts' ids, its positions or
 * cells, its messages, a few of its words to quote, and all.
 */
export function hasText(parts) {
  const names = parts.flatMap((p) => p.names).filter((n) => typeof n === "string");
  const out = [...new Set(names.filter((n) => ID.test(n)))].sort().slice(0, 6);
  const numbers = [...new Set(names.filter((n) => /^\d+$/.test(n)).map(Number))].sort((a, b) => a - b);
  if (numbers.length) out.push(numbers.length > 1 ? `positions ${numbers[0]} to ${numbers.at(-1)}` : `position ${numbers[0]}`);
  const cells = names.filter((n) => /^\d+\/\d+$/.test(n)).map((n) => n.split("/").map(Number));
  if (cells.length) out.push(`cells 0/0 to ${Math.max(...cells.map((c) => c[0]))}/${Math.max(...cells.map((c) => c[1]))}, a row as r/*, a column as */c`);
  const messages = [...new Set(names.filter((n) => /^#\d+$/.test(n)).map((n) => Number(n.slice(1))))].sort((a, b) => a - b);
  if (messages.length) out.push(`messages #${messages[0]} to #${messages.at(-1)}`);
  const words = [];
  for (const part of parts) {
    for (const w of textsOf(null, part)) if (part.kind !== "title" && !words.includes(w) && w.length > 0 && [...w].length <= 30 && words.length < 4) words.push(w);
  }
  return `it answers to ${[...out, ...words.map((w) => `"${w}"`), "all"].join(", ")}`;
}

/** The parts of one figure of a scene, by its id, or every part; null for a figure the scene does not hold. */
function memberParts(resolved, member) {
  const figures = resolved.figure.figures;
  if (member === null || !Array.isArray(figures)) return resolved.parts;
  const i = figures.findIndex((f) => f.id === member);
  if (i < 0) return null;
  return resolved.parts.filter((p) => p.path.startsWith(`/figures/${i}/`));
}

/** The form of one figure of a scene, or the figure's own. */
function memberForm(resolved, member) {
  const fig = resolved.figure;
  if (!Array.isArray(fig.figures)) return fig.form;
  return fig.figures.find((f) => f.id === member)?.form ?? null;
}

/**
 * The part keys an address names in one resolved figure, or {refuse}. near orders part keys nearest the
 * laser's last place first, for the third tie-break of words. stored refuses words two parts answer to
 * equally, as a stored figure's mark must.
 */
export function addressed(resolved, address, { near = [], stored = false } = {}) {
  return caught(() => keys(resolved, address, near, stored));
}

function keys(resolved, address, near, stored) {
  const read = parse(address);
  if (!read) refuse("bad-target", address, `${address} is not an address`);
  if (read.kind === "run") refuse("unbound-name", "data.run", "this board has no run: name a part, not a variable of the run");
  const fig = resolved.figure;
  const scene = Array.isArray(fig.figures);
  let member = null;
  if (read.figure !== null && read.figure !== fig.id) {
    if (!scene) refuse("bad-target", address, `${address} names the figure ${read.figure}, and this is ${fig.id}`);
    member = read.figure;
  }
  let target = read.target;
  if (!ADDRESS.test(target)) refuse("bad-target", address, `not an address: ${address}`);
  // The figure's own id, or in a scene one of its figures', where no part answers to it, is that figure whole (address.targets).
  const answers = (name) => resolved.parts.some((q) => q.names.includes(name) || q.key === name);
  if (member === null && target === fig.id && !answers(target)) target = ALL;
  else if (member === null && scene && fig.figures.some((f) => f.id === target) && !answers(target)) [member, target] = [target, ALL];
  const parts = memberParts(resolved, member);
  if (!parts) refuse("bad-target", address, `the scene has no figure named ${member}`);
  // In a scene with no figure named, each of its figures in turn answers, then the scene's own title.
  const candidates = member !== null || !scene ? [[parts, memberForm(resolved, member)]] : fig.figures.map((f) => [memberParts(resolved, f.id), f.form]);
  if (member === null && scene) candidates.push([resolved.parts.filter((p) => !p.path.startsWith("/figures/")), null]);
  let last = null;
  for (const [ps, form] of candidates) {
    const got = caught(() => oneTarget(ps, form, target, address, near, stored));
    if (got.refuse) {
      last = got.refuse;
      continue;
    }
    if (got.length) return got;
  }
  if (last) refuse(last.code, last.at, last.hint);
  refuse("bad-target", address, `nothing answers to ${address}; ${hasText(parts)}`);
}

const RUN = /^(\d+)\.\.(\d+)$/;

/** The keys one target names among the parts of one figure (figure.json address.targets). */
function oneTarget(parts, form, target, address, near, stored) {
  const named = (name) => parts.filter((p) => p.names.includes(name)).map((p) => p.key);
  if (target === ALL) return parts.map((p) => p.key);
  if (target.startsWith('"')) {
    const got = byWords(parts, target.slice(1, -1), near, stored);
    if (!got) refuse("bad-target", address, `nothing says ${target}; ${hasText(parts)}`);
    return got;
  }
  let m;
  if ((m = RUN.exec(target)) || /^\d+$/.test(target)) {
    const [a, b] = m ? [Number(m[1]), Number(m[2])] : [Number(target), Number(target)];
    if (form === "grid") refuse("bad-target", address, `a grid has no bare position: write a cell as row/column, a row as ${a}/* or a column as */${a}; ${hasText(parts)}`);
    if (a > b) refuse("bad-target", address, `${target} runs backwards; ${hasText(parts)}`);
    const out = [];
    for (let n = a; n <= b; n++) {
      const got = named(String(n));
      if (!got.length) refuse("bad-target", address, `there is no position ${n}; ${hasText(parts)}`);
      for (const k of got) if (!out.includes(k)) out.push(k);
    }
    return out;
  }
  if (target === "*/*") return parts.filter((p) => p.kind === "gridcell").map((p) => p.key);
  // A run of cells in a row (2/3..5) or a column (3..5/2): each cell, in order (figure.json address.targets.position).
  if ((m = /^(\d+)\/(\d+)\.\.(\d+)$/.exec(target)) || (m = /^(\d+)\.\.(\d+)\/(\d+)$/.exec(target))) {
    const inRow = target.indexOf("/") < target.indexOf("..");
    const [fixed, a, b] = inRow ? [m[1], Number(m[2]), Number(m[3])] : [m[3], Number(m[1]), Number(m[2])];
    // A run that ends just before it starts is empty, as one filled from the run's values may be: it names nothing.
    if (a > b + 1) refuse("bad-target", address, `${target} runs backwards; ${hasText(parts)}`);
    const out = [];
    for (let n = a; n <= b; n++) {
      const got = named(inRow ? `${fixed}/${n}` : `${n}/${fixed}`);
      if (!got.length) refuse("bad-target", address, `the grid has no ${inRow ? `${fixed}/${n}` : `${n}/${fixed}`}; ${hasText(parts)}`);
      out.push(...got);
    }
    return out;
  }
  if (/^(?:\d+|\*)\/(?:\d+|\*)$/.test(target)) {
    const got = named(target);
    if (!got.length) refuse("bad-target", address, `the grid has no ${target}; ${hasText(parts)}`);
    return got;
  }
  if (target.startsWith("#")) {
    const got = named(target);
    if (!got.length) refuse("bad-target", address, `there is no message ${target}; ${hasText(parts)}`);
    return got;
  }
  if (target.includes(">")) {
    const got = named(target);
    if (!got.length) refuse("bad-target", address, `no line runs ${target}; ${hasText(parts)}`);
    return got.slice(0, 1);
  }
  if ((m = /^([a-z][a-z0-9]*(?:-[a-z0-9]+)*)\.(.+)$/.exec(target))) {
    const [, outer, inner] = m;
    if (!named(outer).length && !parts.some((p) => p.key === outer)) refuse("bad-target", address, `no part is named ${outer}; ${hasText(parts)}`);
    const range = RUN.exec(inner);
    if (range) {
      const out = [];
      for (let n = Number(range[1]); n <= Number(range[2]); n++) {
        const got = named(`${outer}.${n}`);
        if (!got.length) refuse("bad-target", address, `${outer} has no position ${n}; ${hasText(parts)}`);
        out.push(...got);
      }
      return out;
    }
    if (inner.startsWith('"')) {
      const outerKey = named(outer)[0] ?? outer;
      const got = byWords(parts.filter((p) => insideOf(parts, p, outerKey)), inner.slice(1, -1), near, stored);
      if (!got) refuse("bad-target", address, `nothing in ${outer} says ${inner}; ${hasText(parts)}`);
      return got;
    }
    const got = named(target);
    if (!got.length) refuse("bad-target", address, `${outer} has no ${inner}; ${hasText(parts)}`);
    return got;
  }
  const got = named(target);
  if (got.length) return got;
  // An id no part has, that a part's own words are in another case (a node named in capitals): that part (wordsMatch).
  const want = keyOf(target);
  const same = parts.filter((p) => p.names.some((n) => n.startsWith('"') && keyOf(n.slice(1, -1)) === want));
  if (!stored && same.length === 1) return [same[0].key];
  refuse("bad-target", address, `no part is named ${target}; ${hasText(parts)}`);
}

/** Whether a part sits inside another, however deep. */
function insideOf(parts, part, outerKey) {
  const byKey = new Map(parts.map((p) => [p.key, p]));
  let up = part.parent;
  const seen = new Set();
  while (up && !seen.has(up)) {
    if (up === outerKey) return true;
    seen.add(up);
    up = byKey.get(up)?.parent;
  }
  return false;
}

/** Whether an address is read by the grammar. */
export const isAddress = (address) => parse(address) !== null;

/** The figure an address names before its colon, or null. */
export function figureOf(address) {
  const read = parse(address);
  return read && read.kind !== "run" ? read.figure : null;
}

/** An address with the figure before its colon taken off. */
export function targetOf(address) {
  const figure = figureOf(address);
  return figure ? address.slice(figure.length + 1) : address;
}

export { ID };
