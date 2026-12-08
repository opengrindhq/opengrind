function largestSubarray(nums, k) {
    let best = 0;
    for (let i = 1; i <= nums.length - k; i++) {
        if (nums[i] > nums[best]) best = i;
    }
    return nums.slice(best, best + k);
}
