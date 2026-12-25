/**
 * @param {string} s
 * @return {number}
 */
function countPalindromicSubsequence(s) {
    const first = new Array(26).fill(-1), last = new Array(26).fill(-1);
    for (let i = 0; i < s.length; i++) {
        const letter = s.charCodeAt(i) - 97;
        if (first[letter] < 0) first[letter] = i;
        last[letter] = i;
    }
    let total = 0;
    for (let letter = 0; letter < 26; letter++) {
        const start = first[letter], end = last[letter];
        const middles = new Set();
        if (end - start >= 2) {
            // Each letter that can sit between the two ends counts once.
            for (let i = start + 1; i < end; i++) middles.add(s[i]);
        }
        const count = middles.size;
        total += count;
    }
    return total;
}
