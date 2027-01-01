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
    let under = new Array(n).fill(0); // the row for the stretches that start one letter later
    for (let i = n - 1; i >= 0; i--) {
        const first = s[i];
        const row = new Array(n).fill(0);
        row[i] = 1;
        for (let j = i + 1; j < n; j++) {
            const last = s[j];
            if (first === last) {
                const inside = under[j - 1];
                row[j] = inside + 2;
            } else {
                // Both ends can't stay: drop the first (below) or the last (left).
                const below = under[j], left = row[j - 1];
                row[j] = Math.max(below, left);
            }
            // Only a pair with its first letter in word1 and its last in word2 may score.
            const scores = first === last && i < split && split <= j;
            if (scores && row[j] > best) best = row[j];
        }
        under = row;
    }
    return best;
}
