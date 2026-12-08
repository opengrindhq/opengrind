/**
 * @param {number[]} nums
 * @return {number}
 */
function maxDistinctPairSum(nums) {
    let first = Math.max(nums[0], nums[1]);
    let second = Math.min(nums[0], nums[1]);
    for (let i = 2; i < nums.length; i++) {
        const x = nums[i];
        if (x > first) {
            second = first;
            first = x;
        } else if (x > second) {
            second = x;
        }
    }
    return first + second;
}
