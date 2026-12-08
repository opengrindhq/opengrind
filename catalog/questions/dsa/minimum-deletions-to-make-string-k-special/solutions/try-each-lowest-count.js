/**
 * @param {string} word
 * @param {number} k
 * @return {number}
 */
function minimumDeletions(word, k) {
    const freq = new Array(26).fill(0);
    for (const ch of word) {
        freq[ch.charCodeAt(0) - 97]++;
    }
    let best = word.length;
    for (const low of freq) {
        if (low === 0) continue;
        let cost = 0;
        for (const c of freq) {
            if (c === 0) continue;
            cost += c < low ? c : Math.max(0, c - low - k);
        }
        best = Math.min(best, cost);
    }
    return best;
}
