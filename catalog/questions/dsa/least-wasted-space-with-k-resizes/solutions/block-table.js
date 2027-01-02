/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minSpaceWastedKResizing(nums, k) {
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
    // cost[s][e]: waste when the times s to e - 1 share one size, the largest need among them.
    const cost = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(0));
    for (let s = 0; s < n; s++) {
        let largest = 0;
        for (let e = s + 1; e <= n; e++) {
            largest = Math.max(largest, nums[e - 1]);
            cost[s][e] = largest * (e - s) - (prefix[e] - prefix[s]);
        }
    }
    const INF = Infinity;
    // best[e]: least waste for the first e times, with one resize fewer than this row allows.
    let best = new Array(n + 1).fill(INF);
    best[0] = 0;
    for (let resizes = 0; resizes < Math.min(k + 1, n); resizes++) {
        const row = new Array(n + 1).fill(0);
        for (let e = 1; e <= n; e++) {
            // The last stretch runs from time s to time e - 1. Try every start, and keep the best as cut.
            const totals = new Array(e).fill(INF);
            let cut = 0;
            for (let s = 0; s < e; s++) {
                if (best[s] < INF) totals[s] = best[s] + cost[s][e];
                if (totals[s] < totals[cut]) cut = s;
            }
            row[e] = totals[cut];
        }
        best = row;
    }
    return best[n];
}
