/**
 * @param {number} dividend
 * @param {number} divisor
 * @return {number}
 */
function divide(dividend, divisor) {
    const negative = (dividend < 0) !== (divisor < 0);
    let a = Math.abs(dividend);
    const b = Math.abs(divisor);
    let quotient = 0;
    while (a >= b) {
        a -= b;
        quotient += 1;
    }
    const answer = negative && quotient !== 0 ? -quotient : quotient;
    return Math.max(-2147483648, Math.min(2147483647, answer));
}
