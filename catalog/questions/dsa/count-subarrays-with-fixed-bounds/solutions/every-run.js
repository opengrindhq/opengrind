function countSubarrays(nums, minK, maxK) {
    let total = 0;
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        let low = nums[start], high = nums[start];
        for (let end = start; end < n; end++) {
            low = Math.min(low, nums[end]);
            high = Math.max(high, nums[end]);
            if (low === minK && high === maxK) total++;
        }
    }
    return total;
}
