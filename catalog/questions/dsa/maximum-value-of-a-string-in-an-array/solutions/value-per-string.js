/**
 * @param {string[]} strs
 * @return {number}
 */
function maximumValue(strs) {
    let best = 0;
    for (const s of strs) {
        const value = /^[0-9]+$/.test(s) ? parseInt(s, 10) : s.length;
        best = Math.max(best, value);
    }
    return best;
}
