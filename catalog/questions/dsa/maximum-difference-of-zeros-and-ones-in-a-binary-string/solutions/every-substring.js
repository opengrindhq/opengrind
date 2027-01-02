/**
 * @param {string} s
 * @return {number}
 */
function maxDiff(s) {
    const n = s.length;
    let best = -n;  // the lowest score a substring can have
    for (let start = 0; start < n; start++) {
        let score = 0;
        for (let end = start; end < n; end++) {
            const worth = s[end] === '0' ? 1 : -1;
            score += worth;  // the substring from start to end
            best = Math.max(best, score);
        }
    }
    return best;
}
