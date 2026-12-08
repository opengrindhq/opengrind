/**
 * @param {number} n
 * @return {number}
 */
function alternateDigitSum(n) {
    let total = 0;
    let sign = 1;
    for (const digit of String(n)) {
        total += sign * Number(digit);
        sign = -sign;
    }
    return total;
}
