/**
 * @param {string[]} words
 * @return {number}
 */
function numSpecialEquivGroups(words) {
    const keys = new Set();
    for (const w of words) {
        const even = [];
        const odd = [];
        for (let i = 0; i < w.length; i++) {
            (i % 2 === 0 ? even : odd).push(w[i]);
        }
        keys.add(even.sort().join("") + "|" + odd.sort().join(""));
    }
    return keys.size;
}
