/**
 * @param {string} s
 * @param {string} t
 * @return {character}
 */
function findTheDifference(s, t) {
    // A letter that appears in both strings cancels itself out under XOR, leaving only the extra letter.
    let acc = 0;
    for (const ch of s + t) acc ^= ch.charCodeAt(0);
    return String.fromCharCode(acc);
}
