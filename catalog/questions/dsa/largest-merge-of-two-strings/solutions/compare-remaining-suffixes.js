/**
 * @param {string} word1
 * @param {string} word2
 * @return {string}
 */
function largestMerge(word1, word2) {
    let i = 0, j = 0;
    const merged = [];
    while (i < word1.length && j < word2.length) {
        // What is left of each word. The larger one, as a whole string, gives the next letter.
        const rest1 = word1.slice(i);
        const rest2 = word2.slice(j);
        if (rest1 > rest2) merged.push(word1[i++]);
        else merged.push(word2[j++]);
    }
    const leftover = word1.slice(i) + word2.slice(j);
    merged.push(leftover);
    return merged.join("");
}
