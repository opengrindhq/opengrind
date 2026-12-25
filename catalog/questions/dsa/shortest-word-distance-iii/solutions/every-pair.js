/**
 * @param {string[]} words
 * @param {string} word1
 * @param {string} word2
 * @return {number}
 */
function shortestWordDistance(words, word1, word2) {
    const places1 = [], places2 = [];
    for (let i = 0; i < words.length; i++) {
        if (words[i] === word1) places1.push(i);
        if (words[i] === word2) places2.push(i);
    }
    let best = words.length;
    for (const place1 of places1) {
        for (const place2 of places2) {
            if (place1 !== place2) {
                const gap = Math.abs(place1 - place2);
                best = Math.min(best, gap);
            }
        }
    }
    return best;
}
