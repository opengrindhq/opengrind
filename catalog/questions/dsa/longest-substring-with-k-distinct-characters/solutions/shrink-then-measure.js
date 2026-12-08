/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function longestExactDistinct(s, k) {
    const counts = new Map();
    let left = 0, best = 0;
    for (let right = 0; right < s.length; right++) {
        const c = s[right];
        counts.set(c, (counts.get(c) || 0) + 1);
        while (counts.size > k) {
            const out = s[left];
            const n = counts.get(out) - 1;
            if (n === 0) counts.delete(out); else counts.set(out, n);
            left++;
        }
        if (counts.size === k) best = Math.max(best, right - left + 1);
    }
    return best;
}
