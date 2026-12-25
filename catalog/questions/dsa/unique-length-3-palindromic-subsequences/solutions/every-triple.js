/**
 * @param {string} s
 * @return {number}
 */
function countPalindromicSubsequence(s) {
    const found = new Set();
    const n = s.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j + 1; k < n; k++) {
                if (s[i] === s[k]) found.add(s[i] + s[j] + s[k]);
            }
        }
    }
    return found.size;
}
