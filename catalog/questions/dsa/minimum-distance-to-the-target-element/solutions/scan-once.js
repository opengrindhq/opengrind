/**
 * @param {number[]} nums
 * @param {number} target
 * @param {number} start
 * @return {number}
 */
function getMinDistance(nums, target, start) {
    let best = Infinity;
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] === target) {
            best = Math.min(best, Math.abs(i - start));
        }
    }
    return best;
}
