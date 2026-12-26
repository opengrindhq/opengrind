function maximumDifference(nums) {
    let best = -1;
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const difference = nums[j] - nums[i];
            if (difference > 0) {  // nums[i] < nums[j]
                best = Math.max(best, difference);
            }
        }
    }
    return best;
}
