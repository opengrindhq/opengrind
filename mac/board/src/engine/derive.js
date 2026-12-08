// data.derive: formulas over the single numbers under data.given (formats/figure.json numbers.derive).
//
// The language is the solution's formula language, as the reference runs it (jobs/verify/system_design.py evaluate):
// names, + - * / ** % //, parentheses, a sign, and a few functions. A formula holds no number of its own. Any formula that
// fails (a number in it, an unknown name, a division by nothing, anything else) leaves every derived value out, as the
// reference's states do.

/** The units a formula may name: system_design.BUILTINS. */
const BUILTINS = { KB: 1e3, MB: 1e6, GB: 1e9, TB: 1e12, PB: 1e15, HOUR: 3600, DAY: 86400, MONTH: 2592000, YEAR: 31536000 };

class Bad extends Error {}
const bad = (why) => {
  throw new Bad(why);
};

/** A whole number from a function that Python would refuse past the doubles: ceil, floor and round of no finite number. */
const whole = (x) => (Number.isFinite(x) ? x : bad("no finite number"));

/**
 * Python's round: halves go to the even neighbour; places must be a whole number. With places, the double's exact
 * decimal value is rounded, as Python does, so 2.675 (a little under, as a double) goes to 2.67.
 */
function roundHalfEven(x, digits) {
  whole(x);
  if (digits !== undefined) {
    if (!Number.isSafeInteger(digits)) bad("round's places are a whole number");
    if (digits < 0) {
      const f = 10 ** -digits;
      return roundHalfEven(x / f) * f;
    }
    if (Math.abs(x) >= 1e21 || digits >= 100) return x;
    // toFixed rounds the exact value, a tie upward; an exact tie goes to the even neighbour instead.
    const [units, exact] = Math.abs(x).toFixed(100).split(".");
    if (exact[digits] === "5" && /^0*$/.test(exact.slice(digits + 1))) {
      const kept = `${units}${exact.slice(0, digits)}`;
      const down = Number(`${units}.${exact.slice(0, digits)}`);
      return Math.sign(x) * (Number(kept.at(-1)) % 2 === 0 ? down : Number(Math.abs(x).toFixed(digits)));
    }
    return Number(x.toFixed(digits));
  }
  const r = Math.round(x);
  return Math.abs(x % 1) === 0.5 && r % 2 !== 0 ? r - 1 : r;
}

/** Python's float divmod: the remainder from fmod takes the divisor's sign, and the quotient is that exact division floored. */
function floorDivide(a, b) {
  let mod = a % b;
  let div = (a - mod) / b;
  if (mod !== 0) {
    if ((b < 0) !== (mod < 0)) {
      mod += b;
      div -= 1;
    }
  } else mod = b < 0 ? -0 : 0;
  if (div === 0) return [a / b < 0 ? -0 : 0, mod];
  let floored = Math.floor(div);
  if (div - floored > 0.5) floored += 1;
  return [floored, mod];
}

const FUNCTIONS = {
  ceil: (x) => whole(Math.ceil(x)),
  floor: (x) => whole(Math.floor(x)),
  min: (...a) => (a.length < 2 ? bad("min needs two") : Math.min(...a)),
  max: (...a) => (a.length < 2 ? bad("max needs two") : Math.max(...a)),
  sqrt: (x) => (x < 0 ? bad("math domain") : Math.sqrt(x)),
  log2: (x) => (x <= 0 ? bad("math domain") : Math.log2(x)),
  round: roundHalfEven,
};

const TOKEN = / *(?:(\*\*|\/\/|[-+*/%(),])|([A-Za-z_]\w*)|(\d+(?:\.\d*)?|\.\d+))/y;

/** A formula is one line: names, operators, parentheses and commas, spaces between them and none first (figure.json numbers.derive). */
function tokens(text) {
  if (!/^[A-Za-z0-9_.+\-*/%(), ]*$/.test(text) || text.startsWith(" ") || /, *\)/.test(text)) bad("not a formula on one line");
  const out = [];
  TOKEN.lastIndex = 0;
  while (TOKEN.lastIndex < text.length) {
    if (/^ *$/.test(text.slice(TOKEN.lastIndex))) break;
    const m = TOKEN.exec(text);
    if (!m) bad("not a formula");
    if (m[3] !== undefined) bad("a number of its own");
    out.push(m[1] ?? m[2]);
  }
  return out;
}

/** One formula's value over names. Throws when the reference would refuse it. */
function evaluate(text, names) {
  const list = tokens(text);
  let i = 0;
  const peek = () => list[i];
  const take = (t) => (list[i] === t ? (i++, true) : false);
  const isName = (t) => typeof t === "string" && /^[A-Za-z_]/.test(t);
  const binary = (op, a, b) => {
    if ((op === "/" || op === "//" || op === "%") && b === 0) bad("divides by nothing");
    if (op === "+") return a + b;
    if (op === "-") return a - b;
    if (op === "*") return a * b;
    if (op === "/") return a / b;
    if (op === "//") return floorDivide(a, b)[0];
    if (op === "%") return floorDivide(a, b)[1];
    if (Math.abs(b) > 64) bad("exponent too large");
    // Python refuses a power past the doubles, and one that would be a complex number.
    const p = a ** b;
    return Number.isFinite(p) || !Number.isFinite(a) ? p : bad("no finite number");
  };
  const sum = () => {
    let a = term();
    while (peek() === "+" || peek() === "-") a = binary(list[i++], a, term());
    return a;
  };
  const term = () => {
    let a = unary();
    while (["*", "/", "//", "%"].includes(peek())) a = binary(list[i++], a, unary());
    return a;
  };
  const unary = () => {
    if (take("-")) return -unary();
    if (take("+")) return unary();
    return power();
  };
  const power = () => {
    const a = atom();
    return take("**") ? binary("**", a, unary()) : a;
  };
  const atom = () => {
    const t = list[i++];
    if (t === "(") {
      const v = sum();
      if (!take(")")) bad("an open parenthesis");
      return v;
    }
    if (!isName(t)) bad("not a formula");
    if (take("(")) {
      if (!Object.hasOwn(FUNCTIONS, t)) bad(`not allowed: ${t}`);
      const args = [];
      if (!take(")")) {
        do args.push(sum());
        while (take(","));
        if (!take(")")) bad("an open parenthesis");
      }
      return FUNCTIONS[t](...args);
    }
    if (!Object.hasOwn(names, t)) bad(`unknown name ${t}`);
    return names[t];
  };
  const value = sum();
  if (i !== list.length) bad("not a formula");
  if (!Number.isFinite(value)) bad("no number");
  return value;
}

/** What data.derive works out from data.given, by name; {} when any formula fails. */
export function derived(data) {
  const names = { ...BUILTINS };
  for (const [name, value] of Object.entries(data?.given ?? {})) if (typeof value === "number") names[name] = value;
  const out = {};
  try {
    for (const entry of data?.derive ?? []) out[entry.name] = names[entry.name] = evaluate(entry.formula, names);
  } catch (error) {
    if (error instanceof Bad) return {};
    throw error;
  }
  return out;
}
