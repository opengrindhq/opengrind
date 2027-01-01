/**
 * @param {string} s
 * @return {number}
 */
function longestSemiRepetitiveSubstring(s) {
    const n = s.length;
    let best = 1;
    for (let start = 0; start < n; start++) {
        let length = 0;  // the longest allowed window from this start
        for (let end = start; end < n; end++) {
            let repeats = 0;
            for (let k = start + 1; k <= end; k++) {
                if (s[k] === s[k - 1]) {
                    repeats++;
                }
            }
            if (repeats <= 1) {
                length = end - start + 1;
            }
        }
        best = Math.max(best, length);
    }
    return best;
}
