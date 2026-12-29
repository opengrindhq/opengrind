/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} numOperations
 * @return {number}
 */
function maxFrequency(nums, k, numOperations) {
    // Each number, and the lowest and highest value it can be moved to.
    const targets = new Set();
    for (const v of nums) {
        targets.add(v - k);
        targets.add(v);
        targets.add(v + k);
    }

    let best = 0;
    for (const target of targets) {
        let same = 0, reachable = 0;
        for (const v of nums) {
            const gap = Math.abs(v - target);
            if (gap === 0) same++;
            if (gap <= k) reachable++;
        }
        const moved = Math.min(numOperations, reachable - same);
        const total = same + moved;
        best = Math.max(best, total);
    }
    return best;
}
