// The longest palindrome that letters start to end can make, skipping any. 0 when there are no letters.
function longestInside(s, start, end) {
    if (start > end) return 0;
    const n = s.length;
    let under = new Array(n).fill(0);
    for (let a = end; a >= start; a--) {
        const row = new Array(n).fill(0);
        row[a] = 1;
        for (let b = a + 1; b <= end; b++) {
            if (s[a] === s[b]) row[b] = under[b - 1] + 2;
            else row[b] = Math.max(under[b], row[b - 1]);
        }
        under = row;
    }
    return under[end];
}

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
    for (let i = 0; i < split; i++) {
        for (let j = split; j < n; j++) {
            const first = s[i], last = s[j];
            if (first === last) {
                const middle = longestInside(s, i + 1, j - 1);
                const length = middle + 2;
                best = Math.max(best, length);
            }
        }
    }
    return best;
}
