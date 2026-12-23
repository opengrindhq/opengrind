/**
 * @param {number[]} nums
 * @param {number} limit
 * @return {number}
 */
function longestSubarray(nums, limit) {
    let best = 0;
    for (let start = 0; start < nums.length; start++) {
        let low = nums[start];
        let high = nums[start];
        let length = 0; // the longest run from this start that fits
        for (let end = start; end < nums.length; end++) {
            low = Math.min(low, nums[end]);
            high = Math.max(high, nums[end]);
            const spread = high - low;
            if (spread > limit) {
                break; // every longer run holds these two values too
            }
            length = end - start + 1;
        }
        best = Math.max(best, length);
    }
    return best;
}
