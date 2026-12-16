/**
 * @param {string} s
 * @return {number}
 */
function lengthOfLongestSubstring(s) {
    let best = 0;
    const n = s.length;
    for (let start = 0; start < n; start++) {
        for (let end = start + 1; end <= n; end++) {
            const piece = s.slice(start, end);
            if (new Set(piece).size === piece.length) {
                best = Math.max(best, piece.length);
            }
        }
    }
    return best;
}
