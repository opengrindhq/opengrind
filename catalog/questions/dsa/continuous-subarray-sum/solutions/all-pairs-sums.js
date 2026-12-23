/**
 * @param {number[]} nums
 * @param {number} k
 * @return {boolean}
 */
function checkSubarraySum(nums, k) {
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        let total = 0;
        for (let end = start; end < n; end++) {
            total += nums[end];  // the sum of the run from start to end
            const remainder = total % k;
            if (end > start && remainder === 0) return true;
        }
    }
    return false;
}
