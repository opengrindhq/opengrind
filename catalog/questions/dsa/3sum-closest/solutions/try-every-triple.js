function threeSumClosest(nums, target) {
    const n = nums.length;
    let best = 0, bestGap = Infinity;
    for (let i = 0; i < n - 2; i++) {
        for (let j = i + 1; j < n - 1; j++) {
            for (let k = j + 1; k < n; k++) {
                const total = nums[i] + nums[j] + nums[k];
                const gap = Math.abs(total - target);
                if (gap < bestGap) {
                    best = total;
                    bestGap = gap;
                }
            }
        }
    }
    return best;
}
