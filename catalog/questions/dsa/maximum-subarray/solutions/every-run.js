/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSubArray(nums) {
    const n = nums.length;
    let best = nums[0];
    for (let start = 0; start < n; start++) {
        let total = 0;
        for (let end = start; end < n; end++) {
            total += nums[end];  // the run from start to end
            best = Math.max(best, total);
        }
    }
    return best;
}
