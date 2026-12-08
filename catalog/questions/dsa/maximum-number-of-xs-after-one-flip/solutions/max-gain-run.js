/**
 * @param {string} s
 * @return {number}
 */
function maxXsAfterFlip(s) {
    let total = 0;
    for (const c of s) if (c === 'X') total++;
    let best = -1000000000, cur = 0;
    for (const c of s) {
        const v = c === 'Y' ? 1 : -1;
        cur = Math.max(cur + v, v);
        best = Math.max(best, cur);
    }
    return total + best;
}
