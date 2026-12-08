/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minIncrementOperations(nums, k) {
    const n = nums.length;
    // best[i]: the least cost when entry i is raised to k and every run of three ending before it is covered.
    const best = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        const cost = Math.max(0, k - nums[i]);
        best[i] = i <= 2 ? cost : cost + Math.min(best[i - 1], best[i - 2], best[i - 3]);
    }
    return Math.min(best[n - 3], best[n - 2], best[n - 1]);
}
