/**
 * @param {string} word1
 * @param {string} word2
 * @return {string}
 */
function largestMerge(word1, word2) {
    let i = 0, j = 0;
    const merged = [];
    while (i < word1.length && j < word2.length) {
        // The next letter comes from whichever remaining string is larger as a whole.
        if (word1.slice(i) > word2.slice(j)) merged.push(word1[i++]);
        else merged.push(word2[j++]);
    }
    merged.push(word1.slice(i), word2.slice(j));
    return merged.join("");
}
