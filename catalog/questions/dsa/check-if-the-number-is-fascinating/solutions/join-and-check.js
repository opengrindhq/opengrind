/**
 * @param {number} n
 * @return {boolean}
 */
function isFascinating(n) {
    let joined = "";
    for (let times = 1; times <= 3; times++) {
        const multiple = times * n;
        joined += String(multiple);
    }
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
