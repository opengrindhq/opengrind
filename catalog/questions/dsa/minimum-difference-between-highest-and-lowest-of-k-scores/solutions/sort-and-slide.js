function minimumDifference(nums, k) {
    if (k <= 1) return 0;
    nums.sort((a, b) => a - b);
    let best = nums[k - 1] - nums[0];
    for (let i = 1; i + k - 1 < nums.length; i++) {
        const end = i + k - 1;
        const spread = nums[end] - nums[i];
        if (spread < best) {
            best = spread;
        }
    }
    return best;
}
