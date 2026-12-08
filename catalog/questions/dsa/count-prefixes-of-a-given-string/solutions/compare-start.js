/**
 * @param {string[]} words
 * @param {string} s
 * @return {number}
 */
function countPrefixes(words, s) {
    return words.filter((word) => s.startsWith(word)).length;
}
