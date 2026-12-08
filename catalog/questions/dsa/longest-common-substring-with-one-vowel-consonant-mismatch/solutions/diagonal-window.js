/**
 * @param {string} s
 * @param {string} t
 * @return {number}
 */
function longestNearMatch(s, t) {
    const vowel = c => 'aeiou'.includes(c);
    const n = s.length, m = t.length;
    let best = 0;
    for (let shift = -(m - 1); shift < n; shift++) {
        const lo = Math.max(0, shift), hi = Math.min(n, m + shift);
        let left = lo, soft = -1;
        for (let i = lo; i < hi; i++) {
            const x = s[i], y = t[i - shift];
            if (x !== y) {
                if (vowel(x) !== vowel(y)) {
                    left = i + 1;
                    soft = -1;
                    continue;
                }
                if (soft >= left) left = soft + 1;
                soft = i;
            }
            best = Math.max(best, i + 1 - left);
        }
    }
    return best;
}
