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
        if (first[letter] < 0 || last[letter] - first[letter] < 2) continue;
        // Each letter that can sit between the two ends counts once.
        const seen = new Set(s.slice(first[letter] + 1, last[letter]));
        total += seen.size;
    }
    return total;
}
