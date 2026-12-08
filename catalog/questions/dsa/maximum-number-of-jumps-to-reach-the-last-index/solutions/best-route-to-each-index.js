/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function maximumJumps(nums, target) {
    const n = nums.length;
    const jumps = new Array(n).fill(-1);
    jumps[0] = 0;
    for (let j = 1; j < n; j++) {
        for (let i = 0; i < j; i++) {
            if (jumps[i] >= 0 && Math.abs(nums[j] - nums[i]) <= target) {
                jumps[j] = Math.max(jumps[j], jumps[i] + 1);
            }
        }
    }
    return jumps[n - 1];
}
