/**
 * @param {string} s
 * @param {string} t
 * @return {number}
 */
function longestNearMatch(s, t) {
    const isVowel = c => 'aeiou'.includes(c);
    const n = s.length, m = t.length;
    let best = 0;
    // Each shift is one way to line the strings up: s[i] faces t[i - shift].
    for (let shift = -(m - 1); shift < n; shift++) {
        const lo = Math.max(0, shift), hi = Math.min(n, m + shift);
        let left = lo;  // where the window starts in s
        let soft = -1;  // where the window's one allowed mismatch is, or -1
        for (let i = lo; i < hi; i++) {
            const j = i - shift;
            const x = s[i], y = t[j];
            if (x !== y) {
                if (isVowel(x) !== isVowel(y)) {
                    left = i + 1;  // no match may hold this pair
                    soft = -1;
                } else {
                    if (soft >= left) left = soft + 1;  // drop only the older mismatch
                    soft = i;
                }
            }
            const length = i + 1 - left;
            best = Math.max(best, length);
        }
    }
    return best;
}
