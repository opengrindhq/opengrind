/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} numOperations
 * @return {number}
 */
function maxFrequency(nums, k, numOperations) {
    const values = [...nums].sort((a, b) => a - b);

    // First index whose value is at least x.
    const lowerBound = (x) => {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    // First index whose value is greater than x.
    const upperBound = (x) => {
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] <= x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };

    // Each number, and the lowest and highest value it can be moved to.
    const targets = new Set();
    for (const v of values) {
        targets.add(v - k);
        targets.add(v);
        targets.add(v + k);
    }

    let best = 0;
    for (const target of targets) {
        const low = target - k, high = target + k;
        const first = lowerBound(low); // where the values in reach begin
        const past = upperBound(high); // just after the last value in reach
        const reachable = past - first;
        const same = upperBound(target) - lowerBound(target);
        const moved = Math.min(numOperations, reachable - same);
        const total = same + moved;
        best = Math.max(best, total);
    }
    return best;
}
