/**
 * @param {number[]} candies
 * @param {number} k
 * @return {number}
 */
function uniqueFlavorsAfterSharing(candies, k) {
    const kept = new Map();
    for (const c of candies) kept.set(c, (kept.get(c) || 0) + 1);
    let distinct = kept.size;
    // Give away the first block, candies 0 to k - 1.
    for (let i = 0; i < k; i++) {
        const c = candies[i];
        kept.set(c, kept.get(c) - 1);
        if (kept.get(c) === 0) distinct--;
    }
    let best = distinct;
    for (let start = 1; start <= candies.length - k; start++) {
        // The candy just behind the block comes back.
        const back = candies[start - 1];
        if (kept.get(back) === 0) distinct++;
        kept.set(back, kept.get(back) + 1);
        // The candy at the front of the block is given away.
        const front = candies[start + k - 1];
        kept.set(front, kept.get(front) - 1);
        const remaining = kept.get(front);
        if (remaining === 0) distinct--;
        best = Math.max(best, distinct);
    }
    return best;
}
