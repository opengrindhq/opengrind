/**
 * @param {string} s
 * @return {string[]}
 */
function duplicateCharacters(s) {
    const counts = new Map();
    for (const ch of s) counts.set(ch, (counts.get(ch) || 0) + 1);
    const result = [];
    for (const [ch, n] of counts) {
        if (n > 1) result.push(ch + " " + n);
    }
    return result;
}
