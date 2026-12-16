/**
 * @param {string} s
 * @return {number}
 */
function lengthOfLongestSubstring(s) {
    let best = 0;
    const n = s.length;
    for (let start = 0; start < n; start++) {
        const seen = new Set();
        let end = start;
        while (end < n && !seen.has(s[end])) {
            seen.add(s[end]);
            end++;
        }
        best = Math.max(best, end - start);
    }
    return best;
}
