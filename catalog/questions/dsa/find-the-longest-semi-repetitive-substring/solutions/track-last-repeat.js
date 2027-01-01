/**
 * @param {string} s
 * @return {number}
 */
function longestSemiRepetitiveSubstring(s) {
    let best = 1, start = 0, lastRepeat = -1;
    for (let end = 1; end < s.length; end++) {
        if (s[end] === s[end - 1]) {
            if (lastRepeat !== -1) {
                // Two repeats is one too many: keep only the older repeat's second digit.
                start = lastRepeat;
            }
            lastRepeat = end;
        }
        const length = end - start + 1;
        best = Math.max(best, length);
    }
    return best;
}
