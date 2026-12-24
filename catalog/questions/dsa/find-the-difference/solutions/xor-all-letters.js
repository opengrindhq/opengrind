/**
 * @param {string} s
 * @param {string} t
 * @return {character}
 */
function findTheDifference(s, t) {
    // Two copies of a letter flip the same bits twice, so only the added letter's code is left.
    let result = 0;
    for (const letter of s) {
        const code = letter.charCodeAt(0);
        result ^= code;
    }
    for (const letter of t) {
        const code = letter.charCodeAt(0);
        result ^= code;
    }
    return String.fromCharCode(result);
}
