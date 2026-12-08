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

    const targets = new Set();
    for (const v of values) {
        targets.add(v - k);
        targets.add(v);
        targets.add(v + k);
    }

    let best = 0;
    for (const target of targets) {
        const same = upperBound(target) - lowerBound(target);
        const reachable = upperBound(target + k) - lowerBound(target - k);
        best = Math.max(best, same + Math.min(numOperations, reachable - same));
    }
    return best;
}
