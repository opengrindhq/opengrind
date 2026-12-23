/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function maxSlidingWindow(nums, k) {
    const result = [];
    for (let start = 0; start + k <= nums.length; start++) {
        const end = start + k - 1;
        let best = start; // position of the largest number seen in this window
        for (let i = start + 1; i <= end; i++) {
            if (nums[i] > nums[best]) best = i;
        }
        result.push(nums[best]);
    }
    return result;
}
