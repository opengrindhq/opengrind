/**
 * @param {number[]} nums
 * @return {number}
 */
function maxScore(nums) {
    let total = 0;
    let smallest = Infinity;
    for (const x of nums) {
        total += x;
        smallest = Math.min(smallest, x);
    }
    if (nums.length % 2 === 1) {
        return total - smallest;
    }
    let bestPair = nums[0] + nums[1];
    for (let i = 1; i + 1 < nums.length; i++) {
        bestPair = Math.min(bestPair, nums[i] + nums[i + 1]);
    }
    return total - bestPair;
}
