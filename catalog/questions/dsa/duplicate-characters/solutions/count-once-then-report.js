/**
 * @param {string} s
 * @return {string[]}
 */
function duplicateCharacters(s) {
    // A Map keeps its keys in the order they were added. A plain object would put digits first.
    const counts = new Map();
    for (const ch of s) counts.set(ch, (counts.get(ch) || 0) + 1);
    const result = [];
    for (const [ch, n] of counts) {
        if (n > 1) result.push(ch + " " + n);
    }
    return result;
}
