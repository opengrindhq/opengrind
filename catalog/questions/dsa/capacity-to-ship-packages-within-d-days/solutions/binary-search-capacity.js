/**
 * @param {number[]} weights
 * @param {number} days
 * @return {number}
 */
function shipWithinDays(weights, days) {
    let lo = 0;
    let hi = 0;
    for (const w of weights) {
        lo = Math.max(lo, w);
        hi += w;
    }
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);
        let used = 1, load = 0;
        for (const w of weights) {
            if (load + w > mid) {
                used++;
                load = 0;
            }
            load += w;
        }
        if (used <= days) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
