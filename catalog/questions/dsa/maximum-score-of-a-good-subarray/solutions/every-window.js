function maximumScore(nums, k) {
    const n = nums.length;
    let best = 0;
    for (let left = 0; left <= k; left++) {
        let low = nums[left];
        for (let i = left; i < k; i++) {
            low = Math.min(low, nums[i]);
        }
        for (let right = k; right < n; right++) {
            low = Math.min(low, nums[right]);
            const width = right - left + 1;
            const score = low * width;
            best = Math.max(best, score);
        }
    }
    return best;
}
