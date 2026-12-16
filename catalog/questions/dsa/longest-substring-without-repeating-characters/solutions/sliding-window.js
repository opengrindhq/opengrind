/**
 * @param {string} s
 * @return {number}
 */
function lengthOfLongestSubstring(s) {
    const lastSeen = new Map();
    let best = 0, left = 0;
    for (let right = 0; right < s.length; right++) {
        const ch = s[right];
        const old = lastSeen.has(ch) ? lastSeen.get(ch) : -1; // where this character was last, or -1 if it is new
        if (old >= left) {
            left = old + 1;
        }
        lastSeen.set(ch, right);
        const length = right - left + 1;
        best = Math.max(best, length);
    }
    return best;
}
