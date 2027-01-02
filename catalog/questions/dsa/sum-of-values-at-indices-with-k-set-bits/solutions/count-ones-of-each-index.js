/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function sumIndicesWithKSetBits(nums, k) {
    let total = 0;
    for (let i = 0; i < nums.length; i++) {
        let ones = 0;
        for (let x = i; x > 0; x &= x - 1) { // clears the lowest one
            ones++;
        }
        if (ones === k) {
            total += nums[i];
        }
    }
    return total;
}
