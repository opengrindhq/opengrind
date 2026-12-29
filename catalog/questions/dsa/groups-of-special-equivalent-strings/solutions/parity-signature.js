/**
 * @param {string[]} words
 * @return {number}
 */
function numSpecialEquivGroups(words) {
    const keys = new Set();
    for (const word of words) {
        const even = [];
        const odd = [];
        for (let i = 0; i < word.length; i++) {
            (i % 2 === 0 ? even : odd).push(word[i]);
        }
        const key = even.sort().join("") + "|" + odd.sort().join("");
        keys.add(key);
    }
    return keys.size;
}
