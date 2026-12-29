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
        const cap = low + k; // the most copies any letter may keep
        let removed = 0;
        let trimmed = 0;
        for (const c of freq) {
            if (c < low) {
                removed += c; // too rare to keep: delete the whole letter
            } else {
                trimmed += Math.max(0, c - cap); // trim down to the cap
            }
        }
        const cost = removed + trimmed;
        best = Math.min(best, cost);
    }
    return best;
}
