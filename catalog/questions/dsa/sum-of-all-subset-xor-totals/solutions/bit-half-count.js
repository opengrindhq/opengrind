/**
 * @param {number[]} nums
 * @return {number}
 */
function subsetXORSum(nums) {
    let combined = 0;
    for (const x of nums) {
        combined |= x;
    }
    return combined * 2 ** (nums.length - 1);
}
