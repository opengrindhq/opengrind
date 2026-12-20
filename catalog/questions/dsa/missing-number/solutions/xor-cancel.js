/**
 * @param {number[]} nums
 * @return {number}
 */
function missingNumber(nums) {
    let result = nums.length; // n: the one number from 0 to n that is no index
    for (let i = 0; i < nums.length; i++) {
        const v = nums[i];
        result ^= i ^ v; // a number met twice cancels itself out
    }
    return result;
}
