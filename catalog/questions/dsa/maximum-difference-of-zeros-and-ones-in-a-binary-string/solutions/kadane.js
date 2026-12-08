/**
 * @param {string} s
 * @return {number}
 */
function maxDiff(s) {
    let cur = s[0] === '0' ? 1 : -1;
    let best = cur;
    for (let i = 1; i < s.length; i++) {
        const step = s[i] === '0' ? 1 : -1;
        cur = Math.max(step, cur + step);
        best = Math.max(best, cur);
    }
    return best;
}
