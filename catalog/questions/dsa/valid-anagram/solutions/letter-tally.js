/**
 * @param {string} s
 * @param {string} t
 * @return {boolean}
 */
function isAnagram(s, t) {
    const tally = new Array(26).fill(0); // one slot for each letter, a to z
    for (const letter of s) {
        const slot = letter.charCodeAt(0) - 97;
        tally[slot]++; // s has one more of this letter
    }
    for (const letter of t) {
        const slot = letter.charCodeAt(0) - 97;
        tally[slot]--; // t takes one of this letter back
    }
    return tally.every((count) => count === 0);
}
