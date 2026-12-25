/**
 * @param {number[]} nums
 * @return {number}
 */
function partitionDisjoint(nums) {
    const n = nums.length;
    // Try each left length in turn, and measure the left and right parts from scratch.
    for (let k = 1; k < n; k++) {
        let leftMax = nums[0];
        for (let j = 1; j < k; j++) leftMax = Math.max(leftMax, nums[j]);
        let rightMin = nums[k];
        for (let j = k + 1; j < n; j++) rightMin = Math.min(rightMin, nums[j]);
        if (leftMax <= rightMin) return k;
    }
    return n;
}
