function minCost(nums, k) {
    const n = nums.length;
    const best = new Array(n + 1).fill(Infinity);
    best[0] = 0;
    for (let start = 0; start < n; start++) {
        const counts = new Array(n).fill(0);
        let repeated = 0;
        for (let end = start; end < n; end++) {
            const v = nums[end];
            counts[v]++;
            if (counts[v] === 2) {
                repeated += 2;
            } else if (counts[v] > 2) {
                repeated += 1;
            }
            const cost = best[start] + k + repeated;
            if (cost < best[end + 1]) best[end + 1] = cost;
        }
    }
    return best[n];
}
