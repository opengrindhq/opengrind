/**
 * @param {string[]} words
 * @param {string} word1
 * @param {string} word2
 * @return {number}
 */
function shortestWordDistance(words, word1, word2) {
    let best = words.length, last1 = -1, last2 = -1;
    for (let i = 0; i < words.length; i++) {
        if (words[i] === word1 && words[i] === word2) {
            if (last1 !== -1) best = Math.min(best, i - last1);
            last1 = i;
        } else if (words[i] === word1) {
            last1 = i;
            if (last2 !== -1) best = Math.min(best, i - last2);
        } else if (words[i] === word2) {
            last2 = i;
            if (last1 !== -1) best = Math.min(best, i - last1);
        }
    }
    return best;
}
