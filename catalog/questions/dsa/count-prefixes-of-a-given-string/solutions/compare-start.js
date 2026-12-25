/**
 * @param {string[]} words
 * @param {string} s
 * @return {number}
 */
function countPrefixes(words, s) {
    let count = 0;
    for (let i = 0; i < words.length; i++) {
        const word = words[i];
        // True only when every letter of word agrees with the front of s. A longer word is never a prefix.
        if (s.startsWith(word)) {
            count++;
        }
    }
    return count;
}
