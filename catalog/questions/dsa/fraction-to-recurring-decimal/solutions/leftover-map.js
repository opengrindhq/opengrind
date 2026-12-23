/**
 * @param {number} numerator
 * @param {number} denominator
 * @return {string}
 */
function fractionToDecimal(numerator, denominator) {
  if (numerator === 0) return "0";
  const sign = (numerator < 0) !== (denominator < 0) ? "-" : "";
  const num = Math.abs(numerator);
  const den = Math.abs(denominator);
  const whole = Math.floor(num / den);
  let leftover = num % den;
  if (leftover === 0) return sign + whole;
  const digits = [];
  const position = new Map();
  while (leftover !== 0 && !position.has(leftover)) {
    position.set(leftover, digits.length);
    const amount = leftover * 10;
    const digit = Math.floor(amount / den);
    digits.push(digit);
    leftover = amount % den;
  }
  let decimal = digits.join("");
  if (leftover !== 0) {
    const start = position.get(leftover);
    decimal = decimal.slice(0, start) + "(" + decimal.slice(start) + ")";
  }
  return sign + whole + "." + decimal;
}
