/**
 * @param {number[]} weights
 * @param {number} days
 * @return {number}
 */
function shipWithinDays(weights, days) {
    let lo = 0;
    let total = 0;
    for (const w of weights) {
        lo = Math.max(lo, w);
        total += w;
    }
    let hi = total;
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);
        // Count the days that greedy loading needs at capacity mid.
        let used = 1, load = 0;
        for (const w of weights) {
            if (load + w > mid) {
                used++;
                load = 0;
            }
            load += w;
        }
        if (used <= days) {
            hi = mid;  // mid fits, so every larger capacity does too; mid may still be the smallest
        } else {
            lo = mid + 1;  // mid needs too many days, so every smaller capacity does too
        }
    }
    return lo;
}
