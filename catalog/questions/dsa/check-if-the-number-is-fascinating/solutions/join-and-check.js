/**
 * @param {number} n
 * @return {boolean}
 */
function isFascinating(n) {
    const doubled = 2 * n;
    const tripled = 3 * n;
    const joined = `${n}${doubled}${tripled}`;
    if (joined.length !== 9) {
        return false;
    }
    const seen = new Set();
    for (const digit of joined) {
        if (digit === "0" || seen.has(digit)) {
            return false;
        }
        seen.add(digit);
    }
    return true;
}
