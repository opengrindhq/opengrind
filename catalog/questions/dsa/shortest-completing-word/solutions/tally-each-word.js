/**
 * @param {string} licensePlate
 * @param {string[]} words
 * @return {string}
 */
function shortestCompletingWord(licensePlate, words) {
    const need = new Array(26).fill(0); // how many of each letter the plate has
    for (const ch of licensePlate) {
        const letter = ch.toLowerCase();
        if (letter >= "a" && letter <= "z") {
            need[letter.charCodeAt(0) - 97]++;
        }
    }
    let best = null;
    for (const word of words) {
        // Only a strictly shorter word can replace the best, so the first word of each length wins.
        const shorter = best === null || word.length < best.length;
        if (!shorter) {
            continue;
        }
        const have = new Array(26).fill(0); // how many of each letter this word has
        for (const letter of word) {
            have[letter.charCodeAt(0) - 97]++;
        }
        const completes = have.every((count, i) => count >= need[i]);
        if (completes) {
            best = word;
        }
    }
    return best;
}
