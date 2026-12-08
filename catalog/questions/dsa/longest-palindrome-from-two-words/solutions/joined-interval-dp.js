/**
 * @param {string} word1
 * @param {string} word2
 * @return {number}
 */
function longestPalindrome(word1, word2) {
    const split = word1.length;
    const s = word1 + word2;
    const n = s.length;
    let best = 0;
    let below = new Array(n).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const row = new Array(n).fill(0);
        row[i] = 1;
        for (let j = i + 1; j < n; j++) {
            if (s[i] === s[j]) {
                row[j] = below[j - 1] + 2;
                // Only a pair with its left letter in word1 and its right letter in word2 may score.
                if (i < split && split <= j && row[j] > best) best = row[j];
            } else {
                row[j] = Math.max(below[j], row[j - 1]);
            }
        }
        below = row;
    }
    return best;
}
