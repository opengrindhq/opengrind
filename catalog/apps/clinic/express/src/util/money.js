// Money is a whole number of cents, so that adding never drifts the way floating point does. Every computed amount
// goes through here so that the rounding rule lives in one place: half up, to the cent.

const ZERO = 0;

const RoundingMode = Object.freeze({
  // A half goes away from zero: 0.125 -> 0.13.
  HALF_UP: 'HALF_UP',
  // A half goes to the even neighbour: 0.125 -> 0.12, 0.135 -> 0.14.
  HALF_EVEN: 'HALF_EVEN',
});

/** `numerator / denominator` as a whole number, rounded by `mode`. The denominator is positive. */
function divide(numerator, denominator, mode) {
  const sign = numerator < 0 ? -1 : 1;
  const n = Math.abs(numerator);
  const quotient = Math.floor(n / denominator);
  const twice = 2 * (n - quotient * denominator);
  let rounded = quotient;
  if (twice > denominator) rounded += 1;
  else if (twice === denominator) rounded += mode === RoundingMode.HALF_EVEN ? quotient % 2 : 1;
  return sign * rounded + 0;
}

const AMOUNT = /^([+-]?)(\d*)(?:\.(\d*))?$/;

/** A number or a decimal string as cents, rounded half up; null or undefined is zero. Throws on anything else. */
function of(amount) {
  if (amount == null) return ZERO;
  const parts = decimalParts(amount);
  if (!parts) throw new TypeError(`not an amount: ${amount}`);
  const { sign, whole, fraction } = parts;
  const digits = BigInt(whole + fraction.padEnd(2, '0').slice(0, 2));
  const rest = fraction.slice(2);
  let cents = Number(digits);
  if (rest && rest[0] >= '5') cents += 1;
  return sign * cents + 0;
}

/** The sign, whole digits and fraction digits of a decimal number or string, or null. */
function decimalParts(amount) {
  let text;
  if (typeof amount === 'number') {
    if (!Number.isFinite(amount)) return null;
    // The shortest text that reads back as the same number, as people wrote it: 8.245, not 8.24499999.
    text = String(amount);
    if (text.includes('e')) text = Math.abs(amount) < 1 ? amount.toFixed(20) : null;
  } else if (typeof amount === 'string') {
    text = amount.trim();
  }
  const found = text != null && AMOUNT.exec(text);
  if (!found || (found[2] === '' && !found[3])) return null;
  return { sign: found[1] === '-' ? -1 : 1, whole: found[2] || '0', fraction: found[3] || '' };
}

function times(unitPrice, quantity) {
  return unitPrice * quantity;
}

/** `percent`% of `amount`, rounded to the cent. */
function percentOf(amount, percent) {
  if (percent === 0) return ZERO;
  return divide(amount * percent, 100, RoundingMode.HALF_UP);
}

function total(amounts) {
  return amounts.reduce((sum, amount) => sum + amount, ZERO);
}

/** How the API writes an amount in cents: `"36.00"`. None is `"0.00"`. */
function text(cents) {
  const sign = cents < 0 ? '-' : '';
  const abs = Math.abs(cents ?? ZERO);
  return `${sign}${Math.floor(abs / 100)}.${String(abs % 100).padStart(2, '0')}`;
}

module.exports = { ZERO, RoundingMode, divide, of, decimalParts, times, percentOf, total, text };
