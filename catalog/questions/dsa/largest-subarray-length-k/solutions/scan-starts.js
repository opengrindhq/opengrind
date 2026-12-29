/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function largestSubarray(nums, k) {
    const last = nums.length - k; // the last start with room for k numbers
    let best = 0;
    for (let start = 1; start <= last; start++) {
        // No value repeats, so the first numbers of two windows always differ.
        if (nums[start] > nums[best]) best = start;
    }
    return nums.slice(best, best + k);
}
