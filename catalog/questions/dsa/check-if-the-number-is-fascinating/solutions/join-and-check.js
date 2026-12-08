/**
 * @param {number} n
 * @return {boolean}
 */
function isFascinating(n) {
    const joined = `${n}${2 * n}${3 * n}`;
    if (joined.length !== 9 || joined.includes("0")) {
        return false;
    }
    return new Set(joined).size === 9;
}
