/**
 * @param {string} s
 * @return {string}
 */
function lastSubstring(s) {
    const n = s.length;
    // i is the best start so far, j is the challenger, and k is how many letters from them have matched.
    let i = 0, j = 1, k = 0;
    while (j + k < n) {
        const a = s[i + k], b = s[j + k];
        if (a === b) {
            k++;
            continue;
        }
        if (a < b) {
            i = Math.max(i + k + 1, j);
        } else {
            j = j + k + 1;
        }
        if (i === j) j++;
        k = 0;
    }
    return s.slice(i);
}
