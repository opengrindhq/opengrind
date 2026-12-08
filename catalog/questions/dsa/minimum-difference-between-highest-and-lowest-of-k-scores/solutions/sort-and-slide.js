function minimumDifference(nums, k) {
    if (k <= 1) return 0;
    nums.sort((a, b) => a - b);
    let best = nums[k - 1] - nums[0];
    for (let i = 1; i + k - 1 < nums.length; i++) {
        const diff = nums[i + k - 1] - nums[i];
        if (diff < best) {
            best = diff;
        }
    }
    return best;
}
