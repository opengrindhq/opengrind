/**
 * @param {string} s
 * @return {number}
 */
function findTheLongestSubstring(s) {
    const bitOf = { a: 1, e: 2, i: 4, o: 8, u: 16 };
    const firstSeen = new Array(32).fill(-1); // state -> the shortest prefix that has it
    firstSeen[0] = 0; // the empty prefix has state 0
    let state = 0; // one bit per vowel: 1 when its count so far is odd
    let best = 0;
    for (let position = 1; position <= s.length; position++) {
        state ^= bitOf[s[position - 1]] || 0; // a consonant changes nothing
        if (firstSeen[state] >= 0) {
            const before = firstSeen[state];
            const length = position - before;
            best = Math.max(best, length);
        } else {
            firstSeen[state] = position; // only the first, never a later one
        }
    }
    return best;
}
