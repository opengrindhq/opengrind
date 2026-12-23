/**
 * @param {string} s1
 * @param {string} s2
 * @return {boolean}
 */
function checkInclusion(s1, s2) {
    const size = s1.length, n = s2.length;
    const target = s1.split("").sort().join("");
    for (let start = 0; start <= n - size; start++) {
        const block = s2.slice(start, start + size).split("").sort().join("");
        if (block === target) return true;
    }
    return false;
}
