/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minSpaceWastedKResizing(nums, k) {
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
    const cost = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(0));
    for (let s = 0; s < n; s++) {
        let largest = 0;
        for (let e = s + 1; e <= n; e++) {
            largest = Math.max(largest, nums[e - 1]);
            cost[s][e] = largest * (e - s) - (prefix[e] - prefix[s]);
        }
    }
    const INF = 1e18;
    let best = new Array(n + 1).fill(INF);
    best[0] = 0;
    for (let round = 0; round < Math.min(k + 1, n); round++) {
        const next = best.slice();
        for (let e = 1; e <= n; e++) {
            for (let s = 0; s < e; s++) {
                next[e] = Math.min(next[e], best[s] + cost[s][e]);
            }
        }
        best = next;
    }
    return best[n];
}
