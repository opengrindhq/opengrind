/**
 * @param {number[]} nums
 * @param {number[]} queries
 * @return {number[]}
 */
function minOperations(nums, queries) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + values[i];
    const total = prefix[n];
    return queries.map((target) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] <= target) lo = mid + 1; else hi = mid;
        }
        const k = lo;
        const below = target * k - prefix[k];
        const above = (total - prefix[k]) - target * (n - k);
        return below + above;
    });
}
