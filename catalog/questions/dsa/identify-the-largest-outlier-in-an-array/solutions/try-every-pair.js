function getLargestOutlier(nums) {
    let total = 0;
    for (const x of nums) total += x;
    const n = nums.length;
    let best = null;
    for (let a = 0; a < n; a++) {
        for (let b = 0; b < n; b++) {
            if (a === b) continue;
            // The sum element is nums[a], the outlier is nums[b], and everything else must add up to nums[a].
            const rest = total - nums[a] - nums[b];
            if (rest === nums[a]) {
                if (best === null || nums[b] > best) best = nums[b];
            }
        }
    }
    return best;
}
