function kthLargestSubarraySum(nums, k) {
    const sums = [];
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        let total = 0;
        for (let end = start; end < n; end++) {
            total += nums[end];
            sums.push(total);
        }
    }
    sums.sort((a, b) => a - b);
    const place = sums.length - k;
    return sums[place];
}
