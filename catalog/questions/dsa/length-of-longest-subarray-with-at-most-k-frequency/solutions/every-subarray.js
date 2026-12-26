/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxSubarrayLength(nums, k) {
    let best = 0;
    for (let start = 0; start < nums.length; start++) {
        const counts = new Map();
        for (let end = start; end < nums.length; end++) {
            const value = nums[end];
            counts.set(value, (counts.get(value) || 0) + 1);
            if (counts.get(value) > k) break;
            const length = end - start + 1;
            best = Math.max(best, length);
        }
    }
    return best;
}
