/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function splitArray(nums, k) {
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        prefix[i + 1] = prefix[i] + nums[i];
    }
    const INF = Infinity;
    // best[i]: smallest largest-part sum for the first i numbers, using the parts counted so far.
    let best = new Array(n + 1).fill(INF);
    best[0] = 0;
    for (let count = 1; count <= k; count++) {
        // fewer: the same scores with one part fewer.
        const fewer = best;
        best = new Array(n + 1).fill(INF);
        for (let i = 1; i <= n; i++) {
            // The last part starts at nums[p], after the first p numbers.
            for (let p = 0; p < i; p++) {
                const front = fewer[p];
                const last = prefix[i] - prefix[p];
                const score = Math.max(front, last);
                best[i] = Math.min(best[i], score);
            }
        }
    }
    return best[n];
}
