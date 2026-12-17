/**
 * @param {number[]} nums
 * @return {number}
 */
function rob(nums) {
    // The most coins from shop i and every shop after it.
    function bestFrom(i) {
        if (i >= nums.length) {
            return 0;
        }
        const rest = bestFrom(i + 2);  // robbing shop i rules out shop i + 1
        const take = nums[i] + rest;
        const skip = bestFrom(i + 1);
        const best = Math.max(take, skip);
        return best;
    }
    return bestFrom(0);
}
