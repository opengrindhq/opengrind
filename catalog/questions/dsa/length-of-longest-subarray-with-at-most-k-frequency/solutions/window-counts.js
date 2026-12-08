/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxSubarrayLength(nums, k) {
    const counts = new Map();
    let left = 0, best = 0;
    for (let right = 0; right < nums.length; right++) {
        counts.set(nums[right], (counts.get(nums[right]) || 0) + 1);
        // Only the value just added can be over k, so shrink until it is back to k.
        while (counts.get(nums[right]) > k) {
            counts.set(nums[left], counts.get(nums[left]) - 1);
            left++;
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}
