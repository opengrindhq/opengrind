function kthLargestSubarraySum(nums, k) {
    const sums = [];
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            // Forget the last sum and add this run from its first element.
            const size = end - start + 1;
            let total = 0;
            for (let offset = 0; offset < size; offset++) {
                total += nums[start + offset];
            }
            sums.push(total);
        }
    }
    sums.sort((a, b) => a - b);
    const place = sums.length - k;
    return sums[place];
}
