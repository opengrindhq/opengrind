function hasSubsequenceWithSum(nums, k) {
    const n = nums.length;
    for (let mask = 0; mask < (1 << n); mask++) {
        // Each bit of mask says whether that number is in the group.
        let total = 0;
        for (let i = 0; i < n; i++) {
            if (mask >> i & 1) total += nums[i];
        }
        if (total === k) return true;
    }
    return false;
}
