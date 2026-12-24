/**
 * @param {number[][]} pairs
 * @return {number}
 */
function findLongestChain(pairs) {
    const ordered = [...pairs].sort((x, y) => x[1] - y[1]);
    const n = ordered.length;
    let best = 0;
    // Each mask from 1 to 2^n - 1 names one set: bit i says whether ordered[i] is in it.
    for (let mask = 1; mask < 2 ** n; mask++) {
        const picked = ordered.filter((_, i) => Math.floor(mask / 2 ** i) % 2 === 1);
        const size = picked.length;
        const isChain = picked.every((p, k) => k === 0 || picked[k - 1][1] < p[0]);
        if (isChain) best = Math.max(best, size);
    }
    return best;
}
