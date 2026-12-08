/**
 * @param {string} licensePlate
 * @param {string[]} words
 * @return {string}
 */
function shortestCompletingWord(licensePlate, words) {
    const need = new Array(26).fill(0);
    for (const ch of licensePlate.toLowerCase()) {
        if (ch >= "a" && ch <= "z") {
            need[ch.charCodeAt(0) - 97]++;
        }
    }
    let best = null;
    for (const word of words) {
        // Only a strictly shorter word can replace the answer, so the first word of each length wins.
        if (best !== null && word.length >= best.length) {
            continue;
        }
        const have = new Array(26).fill(0);
        for (const ch of word) {
            have[ch.charCodeAt(0) - 97]++;
        }
        if (have.every((n, i) => n >= need[i])) {
            best = word;
        }
    }
    return best;
}
