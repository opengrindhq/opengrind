/**
 * @param {string[]} words
 * @param {string} word1
 * @param {string} word2
 * @return {number}
 */
function shortestWordDistance(words, word1, word2) {
    let best = words.length, last1 = -1, last2 = -1;
    for (let i = 0; i < words.length; i++) {
        const word = words[i];
        if (word === word1 && word === word2) {
            if (last1 !== -1) {
                const gap = i - last1;
                best = Math.min(best, gap);
            }
            last1 = i;
        } else if (word === word1) {
            last1 = i;
            if (last2 !== -1) {
                const gap = i - last2;
                best = Math.min(best, gap);
            }
        } else if (word === word2) {
            last2 = i;
            if (last1 !== -1) {
                const gap = i - last1;
                best = Math.min(best, gap);
            }
        }
    }
    return best;
}
