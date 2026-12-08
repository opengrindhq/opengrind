/**
 * @param {number[]} nums
 * @param {number[]} target
 * @return {number}
 */
function minimumOperations(nums, target) {
    let total = 0, prev = 0;
    for (let i = 0; i < nums.length; i++) {
        const d = target[i] - nums[i];
        total += Math.abs(d - prev);
        prev = d;
    }
    total += Math.abs(prev);
    return total / 2;
}
