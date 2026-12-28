/**
 * @param {string[]} words
 * @return {number}
 */
function countPrefixSuffixPairs(words) {
    let total = 0;
    for (let i = 0; i < words.length - 1; i++) {
        for (let j = i + 1; j < words.length; j++) {
            const earlier = words[i], later = words[j];
            // Where the earlier word would begin if it ended the later one. Below 0, it doesn't fit.
            const tail = later.length - earlier.length;
            const starts = later.startsWith(earlier);
            const ends = later.endsWith(earlier);
            if (starts && ends) total++;
        }
    }
    return total;
}
