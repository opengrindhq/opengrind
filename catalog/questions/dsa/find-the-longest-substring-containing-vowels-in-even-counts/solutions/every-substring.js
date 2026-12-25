/**
 * @param {string} s
 * @return {number}
 */
function findTheLongestSubstring(s) {
    const bitOf = { a: 1, e: 2, i: 4, o: 8, u: 16 };
    let best = 0;
    for (let start = 0; start < s.length; start++) {
        let state = 0; // one bit per vowel: 1 when its count in this substring is odd
        for (let end = start; end < s.length; end++) {
            state ^= bitOf[s[end]] || 0; // a consonant changes nothing
            const length = end - start + 1;
            if (state === 0) best = Math.max(best, length);
        }
    }
    return best;
}
