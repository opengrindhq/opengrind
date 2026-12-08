/**
 * @param {string} digits
 * @return {number}
 */
function firstRepeatedDigit(digits) {
    const seen = new Set();
    for (const ch of digits) {
        if (seen.has(ch)) return Number(ch);
        seen.add(ch);
    }
    return -1;
}
