/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minMaxSubarraySum(nums, k) {
    const n = nums.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let low = nums[start], high = nums[start];
        for (let end = start; end < Math.min(n, start + k); end++) {
            const value = nums[end];
            low = Math.min(low, value);
            high = Math.max(high, value);
            const added = high + low;
            total += added;
        }
    }
    return total;
}
