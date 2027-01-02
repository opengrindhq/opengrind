/**
 * @param {string} s
 * @param {string} pattern
 * @return {number}
 */
function minStartingIndex(s, pattern) {
    const n = s.length, m = pattern.length;
    for (let start = 0; start + m <= n; start++) {
        let first = m; // where the first different letter is; m while there is none
        let k = 0;
        while (k < m) {
            if (s[start + k] !== pattern[k]) {
                if (first < m) break; // a second difference: this start fails
                first = k;
            }
            k++;
        }
        if (k === m) return start;
    }
    return -1;
}
