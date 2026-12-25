function countKDifference(nums, k) {
    const n = nums.length;
    let pairs = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const gap = Math.abs(nums[i] - nums[j]);
            if (gap === k) pairs++;
        }
    }
    return pairs;
}
