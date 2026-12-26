/**
 * @param {number[]} nums
 * @return {number}
 */
function subsetXORSum(nums) {
    const half = 1 << (nums.length - 1);  // half the number of subsets
    let combined = 0;
    for (const x of nums) {
        combined |= x;
    }
    return combined * half;
}
