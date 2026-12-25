/**
 * @param {number} n
 * @return {number}
 */
function alternateDigitSum(n) {
    let total = 0;
    let sign = 1;
    for (const digit of String(n)) {
        const term = sign * Number(digit);
        total += term;
        sign = -sign;
    }
    return total;
}
