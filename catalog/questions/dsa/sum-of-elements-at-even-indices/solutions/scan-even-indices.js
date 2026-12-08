/**
 * @param {number[]} nums
 * @return {number}
 */
function sumEvenIndices(nums) {
    let total = 0;
    for (let i = 0; i < nums.length; i += 2) total += nums[i];
    return total;
}
