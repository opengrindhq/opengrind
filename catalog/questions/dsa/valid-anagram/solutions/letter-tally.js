/**
 * @param {string} s
 * @param {string} t
 * @return {boolean}
 */
function isAnagram(s, t) {
    const tally = new Array(26).fill(0);
    for (const letter of s) {
        tally[letter.charCodeAt(0) - 97]++;
    }
    for (const letter of t) {
        tally[letter.charCodeAt(0) - 97]--;
    }
    return tally.every((count) => count === 0);
}
