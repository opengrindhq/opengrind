/**
 * @param {number[]} lengths
 * @param {number} k
 * @param {number} m
 * @return {number}
 */
function maxScore(lengths, k, m) {
    const n = lengths.length;
    // best[i] is the best score for the first i words, the ones before word i.
    const best = new Array(n + 1).fill(-Infinity);
    best[0] = 0;
    for (let end = 1; end <= n; end++) {
        let width = -1;  // the first word added brings no blank with it
        for (let start = end - 1; start >= 0; start--) {
            width += lengths[start] + 1;  // one more word at the front, and a blank
            const spare = k - width;
            if (spare < 0) break;  // more words only make the row wider
            const points = spare <= m ? 1 : -1;
            const total = best[start] + points;
            if (total > best[end]) best[end] = total;
        }
    }
    return best[n];
}
