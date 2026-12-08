/**
 * @param {number} dividend
 * @param {number} divisor
 * @return {number}
 */
function divide(dividend, divisor) {
    const negative = (dividend < 0) !== (divisor < 0);
    let a = Math.abs(dividend);
    const b = Math.abs(divisor);
    // Doubled copies of the divisor that still fit, each with how many divisors it holds.
    const chunks = [];
    for (let value = b, count = 1; value <= a; value += value, count += count) {
        chunks.push([value, count]);
    }
    let quotient = 0;
    for (let i = chunks.length - 1; i >= 0; i--) {
        const [value, count] = chunks[i];
        if (a >= value) {
            a -= value;
            quotient += count;
        }
    }
    if (negative && quotient !== 0) quotient = -quotient;
    return Math.max(-2147483648, Math.min(2147483647, quotient));
}
