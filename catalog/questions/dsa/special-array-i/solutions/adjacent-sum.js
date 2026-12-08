/**
 * @param {number[]} nums
 * @return {boolean}
 */
function isArraySpecial(nums) {
    for (let i = 1; i < nums.length; i++) {
        // Two whole numbers have different parity exactly when their sum is odd.
        if ((nums[i - 1] + nums[i]) % 2 === 0) return false;
    }
    return true;
}
