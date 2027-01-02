function maximumTotalCost(nums) {
    const n = nums.length;
    const best = new Array(n + 1).fill(-Infinity);  // best[i]: largest total for the first i elements
    best[0] = 0;
    for (let start = 0; start < n; start++) {
        const before = best[start];
        let cost = 0;
        for (let end = start; end < n; end++) {
            const place = end - start;
            cost += place % 2 === 0 ? nums[end] : -nums[end];
            const total = before + cost;
            const taken = end + 1;
            const old = best[taken];
            best[taken] = Math.max(old, total);
        }
    }
    return best[n];
}
