/**
 * @param {string} s
 * @return {number}
 */
function findTheLongestSubstring(s) {
    const bitOf = { a: 1, e: 2, i: 4, o: 8, u: 16 };
    const firstSeen = new Array(32).fill(-1);
    firstSeen[0] = 0;
    let state = 0, best = 0;
    for (let position = 1; position <= s.length; position++) {
        state ^= bitOf[s[position - 1]] || 0;
        if (firstSeen[state] >= 0) {
            best = Math.max(best, position - firstSeen[state]);
        } else {
            firstSeen[state] = position;
        }
    }
    return best;
}
