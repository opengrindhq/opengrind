function maximumScore(nums, k) {
    const n = nums.length;
    let left = k, right = k;
    let low = nums[k];
    let best = low;
    while (left > 0 || right < n - 1) {
        // A missing neighbour counts as smaller than any value, so the other side is taken.
        const leftValue = left > 0 ? nums[left - 1] : -1;
        const rightValue = right < n - 1 ? nums[right + 1] : -1;
        if (leftValue >= rightValue) {
            left--;
            low = Math.min(low, nums[left]);
        } else {
            right++;
            low = Math.min(low, nums[right]);
        }
        const width = right - left + 1;
        const score = low * width;
        best = Math.max(best, score);
    }
    return best;
}
