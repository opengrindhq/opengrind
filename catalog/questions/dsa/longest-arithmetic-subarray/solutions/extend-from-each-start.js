function longestArithmeticSubarray(nums) {
    let best = 0;
    const n = nums.length;
    for (let start = 0; start < n - 1; start++) {
        const step = nums[start + 1] - nums[start];
        let end = start + 2;
        while (end < n && nums[end] - nums[end - 1] === step) {
            end++;
        }
        const length = end - start; // the value at end is the first one left out
        best = Math.max(best, length);
    }
    return best;
}
