/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumSum(nums) {
    const n = nums.length;
    const none = Infinity;
    const smallestAfter = new Array(n + 1).fill(none);
    for (let k = n - 1; k >= 0; k--) {
        smallestAfter[k] = Math.min(nums[k], smallestAfter[k + 1]);
    }
    let best = none, smallestBefore = none;
    for (let j = 0; j < n; j++) {
        if (smallestBefore < nums[j] && smallestAfter[j + 1] < nums[j]) {
            best = Math.min(best, smallestBefore + nums[j] + smallestAfter[j + 1]);
        }
        smallestBefore = Math.min(smallestBefore, nums[j]);
    }
    return best === none ? -1 : best;
}
