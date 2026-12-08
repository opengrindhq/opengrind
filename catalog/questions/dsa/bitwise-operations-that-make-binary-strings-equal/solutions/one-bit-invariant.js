/**
 * @param {string} s
 * @param {string} target
 * @return {boolean}
 */
function makeStringsEqual(s, target) {
    if (s === target) return true;
    return s.includes("1") && target.includes("1");
}
