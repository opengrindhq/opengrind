function maxSum(nums, m, k) {
    // counts holds how many times each value is in the window; its size is the number of distinct values.
    const counts = new Map();
    let window = 0, best = 0;
    for (let i = 0; i < nums.length; i++) {
        counts.set(nums[i], (counts.get(nums[i]) || 0) + 1);
        window += nums[i];
        if (i >= k) {
            const y = nums[i - k];
            window -= y;
            const left = counts.get(y) - 1;
            if (left === 0) counts.delete(y);
            else counts.set(y, left);
        }
        if (i >= k - 1 && counts.size >= m) best = Math.max(best, window);
    }
    return best;
}
