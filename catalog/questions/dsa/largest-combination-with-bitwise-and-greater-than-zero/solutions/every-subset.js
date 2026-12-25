/**
 * @param {number[]} candidates
 * @return {number}
 */
function largestCombination(candidates) {
    // Try every non-empty group of entries, and keep the largest one whose AND is above 0.
    const n = candidates.length;
    const groups = 2 ** n;
    let best = 0;
    for (let mask = 1; mask < groups; mask++) {
        let acc = -1;
        let size = 0;
        for (let i = 0; i < n; i++) {
            if ((mask >> i) & 1) {
                acc &= candidates[i];
                size++;
            }
        }
        if (acc > 0 && size > best) best = size;
    }
    return best;
}
