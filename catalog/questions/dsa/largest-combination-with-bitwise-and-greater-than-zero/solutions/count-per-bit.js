/**
 * @param {number[]} candidates
 * @return {number}
 */
function largestCombination(candidates) {
    let best = 0;
    // Every value is at most 10^7, which needs bits 0 to 23.
    for (let bit = 0; bit < 24; bit++) {
        let count = 0;
        for (const x of candidates) {
            if ((x >> bit) & 1) count++;
        }
        best = Math.max(best, count);
    }
    return best;
}
