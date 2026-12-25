/**
 * @param {string[]} words
 * @param {string[]} letters
 * @param {number[]} score
 * @return {number}
 */
function maxScoreWords(words, letters, score) {
    const available = new Array(26).fill(0);
    for (const ch of letters) {
        available[ch.charCodeAt(0) - 97]++;
    }
    const n = words.length;
    let best = 0;
    for (let mask = 0; mask < (1 << n); mask++) { // each bit of mask says whether one word is written
        const need = new Array(26).fill(0);
        let total = 0;
        for (let i = 0; i < n; i++) {
            if (mask >> i & 1) {
                for (const ch of words[i]) {
                    need[ch.charCodeAt(0) - 97]++;
                    total += score[ch.charCodeAt(0) - 97];
                }
            }
        }
        const fits = need.every((count, k) => count <= available[k]);
        if (fits) {
            best = Math.max(best, total);
        }
    }
    return best;
}
