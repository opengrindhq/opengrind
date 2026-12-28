/**
 * @param {string[]} words
 * @return {number}
 */
function countPrefixSuffixPairs(words) {
    let total = 0;
    for (let i = 0; i < words.length - 1; i++) {
        for (let j = i + 1; j < words.length; j++) {
            const earlier = words[i], later = words[j];
            const starts = later.startsWith(earlier);
            const ends = later.endsWith(earlier);
            if (starts && ends) total++;
        }
    }
    return total;
}
