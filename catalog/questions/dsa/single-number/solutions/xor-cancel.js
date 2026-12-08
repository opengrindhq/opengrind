/**
 * @param {number[]} nums
 * @return {number}
 */
function singleNumber(nums) {
    let result = 0;
    for (const value of nums) result ^= value;
    return result;
}
